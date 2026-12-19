using System.ComponentModel;

namespace Mockolate.Internals;

/// <summary>
///     The type arguments of a call of a generic method, created once per closed method, so that recording a call
///     does not allocate them.
/// </summary>
/// <remarks>
///     This type is public only so that generated code can use it; it is not intended to be used directly.
/// </remarks>
[EditorBrowsable(EditorBrowsableState.Never)]
public static partial class TypeArguments
{
}
