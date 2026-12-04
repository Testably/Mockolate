#if !NETFRAMEWORK
using System;

namespace Mockolate.Tests.GeneratorCoverage;

/// <summary>
///     Interface members that are not public. A class can only implement them explicitly, so the mock implements the
///     abstract ones explicitly and sets up the protected ones through <c>SetupProtected</c>. The members with a default
///     implementation keep it. The sealed members give the tests access to the protected ones.
/// </summary>
public interface INonPublicMembers
{
	protected int Calculate(int value);
	protected internal string Name { get; set; }
	private protected int this[int index] { get; }
	protected event EventHandler? Changed;
	internal int Count { get; }
	int Total { get; protected set; }

	protected int Fallback() => 42;
	private int Helper() => DefaultCount - 2;
	internal int DefaultCount => 3;

	sealed int InvokeCalculate(int value) => Calculate(value);
	sealed string InvokeName() => Name;
	sealed int InvokeIndexer(int index) => this[index];
	sealed void Subscribe(EventHandler handler) => Changed += handler;
	sealed void SetTotal(int value) => Total = value;
	sealed int InvokeFallback() => Fallback();
	sealed int InvokeHelper() => Helper();
}

/// <summary>
///     A static abstract interface member that is not public.
/// </summary>
public interface INonPublicStaticMembers
{
	protected static abstract int Create(int value);
}
#endif
