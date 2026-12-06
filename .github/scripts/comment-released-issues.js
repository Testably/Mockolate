// Comments "This is addressed in release ..." on the pull requests and issues of a release and labels them.
//
// Called from .github/workflows/comment-release.yml through actions/github-script. Every request is sent one after
// the other, because sending them in parallel trips GitHub's secondary rate limit on large releases (4.3 had 184
// commits). The skip label makes a re-run safe: an item that already has it is neither commented nor labelled again.
// An item is labelled before it is commented, so a run cancelled between the two leaves it labelled without a comment.

const COMMIT_BATCH_SIZE = 25;
const WRITE_DELAY_MS = 1000;
const CLOSING_KEYWORDS = /\b(?:close[sd]?|fix(?:e[sd])?|resolve[sd]?)\s*:?\s+#(\d+)\b/gi;

module.exports = async ({ github, context, core, tag, commentTemplate, label, skipLabel }) => {
	const { owner, repo } = context.repo;
	const repository = `${owner}/${repo}`.toLowerCase();
	const sleep = (ms) => new Promise((resolve) => setTimeout(resolve, ms));
	const hasLabel = (labels, name) => labels.some((l) => (typeof l === "string" ? l : l.name) === name);

	let release;
	try {
		({ data: release } = await github.rest.repos.getReleaseByTag({ owner, repo, tag }));
	} catch (error) {
		if (error.status === 404) {
			core.setFailed(`There is no GitHub release for ${tag}. Create it, then run the "Comment release" workflow for ${tag}.`);
			return;
		}
		throw error;
	}
	if (release.draft || release.prerelease) {
		core.info(`Skip ${tag}, as it is a draft or a pre-release.`);
		return;
	}

	const releases = await github.paginate(github.rest.repos.listReleases, { owner, repo, per_page: 100 });
	const prior = releases
		.filter((r) => !r.draft && !r.prerelease && r.id !== release.id && r.published_at < release.published_at)
		.sort((a, b) => b.published_at.localeCompare(a.published_at))[0];
	if (!prior) {
		core.info(`Skip ${tag}, as it is the first release.`);
		return;
	}

	const commits = [];
	for (let page = 1; ; page++) {
		const { data } = await github.rest.repos.compareCommitsWithBasehead({
			owner, repo, basehead: `${prior.tag_name}...${release.tag_name}`, per_page: 100, page,
		});
		commits.push(...data.commits);
		if (data.commits.length < 100 || commits.length >= data.total_commits) {
			break;
		}
	}
	core.info(`Found ${commits.length} commits in ${prior.tag_name}...${release.tag_name}.`);

	const { data: repoInfo } = await github.rest.repos.get({ owner, repo });
	const defaultBranch = repoInfo.default_branch;

	// number -> labels, or null when the labels still have to be read (issue referenced only in a commit message)
	const targets = new Map();
	const addTarget = (number, labels) => {
		if (!targets.has(number) || targets.get(number) === null) {
			targets.set(number, labels);
		}
	};

	const labelsFragment = "labels(first: 20) { nodes { name } }";
	for (let i = 0; i < commits.length; i += COMMIT_BATCH_SIZE) {
		const batch = commits.slice(i, i + COMMIT_BATCH_SIZE);
		const fields = batch.map((commit, index) => `
			c${index}: object(oid: "${commit.sha}") {
				... on Commit {
					associatedPullRequests(first: 5) {
						nodes {
							number
							mergedAt
							baseRefName
							${labelsFragment}
							closingIssuesReferences(first: 10) {
								nodes { number repository { nameWithOwner } ${labelsFragment} }
							}
						}
					}
				}
			}`).join("\n");
		const result = await github.graphql(
			`query($owner: String!, $repo: String!) { repository(owner: $owner, name: $repo) { ${fields} } }`,
			{ owner, repo });

		batch.forEach((commit, index) => {
			const pullRequests = result.repository[`c${index}`]?.associatedPullRequests?.nodes ?? [];
			for (const pr of pullRequests) {
				// A commit can also belong to open or unrelated pull requests that branched off after it.
				if (!pr.mergedAt || pr.baseRefName !== defaultBranch) {
					continue;
				}
				addTarget(pr.number, pr.labels.nodes.map((l) => l.name));
				for (const issue of pr.closingIssuesReferences.nodes) {
					if (issue.repository.nameWithOwner.toLowerCase() === repository) {
						addTarget(issue.number, issue.labels.nodes.map((l) => l.name));
					}
				}
			}
			for (const match of commit.commit.message.matchAll(CLOSING_KEYWORDS)) {
				addTarget(Number(match[1]), null);
			}
		});
	}

	const releaseLabel = release.name || release.tag_name;
	const body = commentTemplate.trim()
		.replaceAll("{release_link}", `[${releaseLabel}](${release.html_url})`)
		.replaceAll("{release_name}", releaseLabel)
		.replaceAll("{release_tag}", release.tag_name);

	const commented = [];
	const skipped = [];
	const notFound = [];
	const failed = [];
	for (const number of [...targets.keys()].sort((a, b) => a - b)) {
		try {
			let labels = targets.get(number);
			if (labels === null) {
				try {
					const { data: issue } = await github.rest.issues.get({ owner, repo, issue_number: number });
					labels = issue.labels;
				} catch (error) {
					if (error.status === 404 || error.status === 410) {
						// e.g. "fixes #N" in a commit message that refers to a deleted issue
						notFound.push(number);
						continue;
					}
					throw error;
				}
			}
			if (skipLabel && hasLabel(labels, skipLabel)) {
				skipped.push(number);
				continue;
			}
			// Label first: once the comment is posted, a re-run must skip the item, so it must already be labelled.
			if (label) {
				await github.rest.issues.addLabels({ owner, repo, issue_number: number, labels: [label] });
				await sleep(WRITE_DELAY_MS);
			}
			try {
				await github.rest.issues.createComment({ owner, repo, issue_number: number, body });
			} catch (error) {
				if (label) {
					// Without the comment, a re-run must not skip the item.
					await github.rest.issues.removeLabel({ owner, repo, issue_number: number, name: label }).catch(() => {});
				}
				throw error;
			}
			await sleep(WRITE_DELAY_MS);
			commented.push(number);
			core.info(`Commented on #${number}.`);
		} catch (error) {
			failed.push(number);
			core.warning(`Could not comment on #${number}: ${error.message}`);
		}
	}

	const list = (numbers) => numbers.length ? numbers.map((n) => `#${n}`).join(", ") : "none";
	await core.summary
		.addHeading(`Release comments for ${release.tag_name}`, 3)
		.addRaw(`Commented: ${list(commented)}<br>Already labelled "${skipLabel}": ${list(skipped)}<br>Not found: ${list(notFound)}<br>Failed: ${list(failed)}`, true)
		.write();
	if (failed.length) {
		core.setFailed(`Could not comment on ${list(failed)}. Run the "Comment release" workflow for ${release.tag_name} again; items that were commented already are skipped.`);
	}
};
