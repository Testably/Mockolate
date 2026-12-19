using System.ComponentModel;
using System.Diagnostics;
using Mockolate.Interactions;

namespace Mockolate.Internals;

/// <summary>
///     Records and typed view for parameterless methods. Records only the method name + sequence number.
/// </summary>
[DebuggerDisplay("{Count} method calls")]
#if !DEBUG
[DebuggerNonUserCode]
#endif
[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class MethodRecords : MemberRecords
{
	/// <summary>
	///     Creates a view on the calls of the member <paramref name="memberId" /> that <paramref name="owner" /> recorded.
	/// </summary>
	/// <param name="owner">The interactions of the mock that the calls are recorded in.</param>
	/// <param name="memberId">The id of the member whose calls the view reads.</param>
	public MethodRecords(MockInteractions owner, int memberId) : base(owner, memberId)
	{
	}

	/// <summary>
	///     Records a call of the member <paramref name="memberId" /> in the <paramref name="owner" />.
	/// </summary>
	public static void Append(MockInteractions owner, int memberId, string name)
	{
		Record r = new();
		r.MemberId = memberId;
		r.Name = name;
		owner.Push(r);
	}

	private sealed class Record : RecordNode
	{
		public string Name = null!;

		protected override IInteraction CreateInteraction()
			=> new MethodInvocation(Name);
	}
}
