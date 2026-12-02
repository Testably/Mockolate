using System.Collections;
using System.Collections.Generic;

namespace Mockolate.Frameworks.TestHelpers.Domain;

/// <summary>
///     A box that contains boxes, so it is a collection of its own type, like the <c>JToken</c> of Newtonsoft.Json.
/// </summary>
public class ChocolateBox(params ChocolateBox[] boxes) : IEnumerable<ChocolateBox>
{
	public IEnumerator<ChocolateBox> GetEnumerator() => ((IEnumerable<ChocolateBox>)boxes).GetEnumerator();

	IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

/// <summary>
///     A box that inherits being a collection of its base type, like the <c>JArray</c> of Newtonsoft.Json.
/// </summary>
public sealed class GiftBox(params ChocolateBox[] boxes) : ChocolateBox(boxes);

/// <summary>
///     A sweet that is no collection, like the <c>JsonNode</c> of System.Text.Json.
/// </summary>
public class Praline;

/// <summary>
///     A sweet that is a collection of its base type, like the <c>JsonArray</c> of System.Text.Json.
/// </summary>
public sealed class PralineBox(params Praline?[] pralines) : Praline, IEnumerable<Praline?>
{
	public IEnumerator<Praline?> GetEnumerator() => ((IEnumerable<Praline?>)pralines).GetEnumerator();

	IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
