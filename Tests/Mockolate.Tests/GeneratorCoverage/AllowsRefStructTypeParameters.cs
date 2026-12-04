#if NET10_0_OR_GREATER
using System;

namespace Mockolate.Tests.GeneratorCoverage;

/// <summary>
///     Methods with a type parameter that allows ref structs. As a parameter type it is as restricted as a ref struct
///     (CS9244 as a type argument of the regular setup types), so the method uses the ref struct setup; as a return
///     type the mock has no place to keep the value, so the method throws or forwards to the base class. As a type
///     argument of another type (<c>Action&lt;T&gt;</c>) it needs no special handling.
/// </summary>
public interface IAllowsRefStructTypeParameters
{
	void Consume<T>(T value) where T : allows ref struct;
	int Measure<T>(T value, int offset) where T : allows ref struct;
	bool TryCompare<T, TOther>(T value, TOther other) where T : allows ref struct where TOther : allows ref struct;
	int Constrained<T>(T value) where T : IDisposable, allows ref struct;
	void ConsumeNullable<T>(T? value) where T : allows ref struct;
	void Produce<T>(out T value) where T : allows ref struct;
	void Mutate<T>(ref T value) where T : allows ref struct;
	void Inspect<T>(ref readonly T value) where T : allows ref struct;
	int Consume5<T>(T value, int second, int third, int fourth, int fifth) where T : allows ref struct;
	void WithParams<T>(T value, params int[] indices) where T : allows ref struct;
	void Invoke<T>(Action<T> callback) where T : allows ref struct;
	T Create<T>() where T : allows ref struct;
	T Echo<T>(T value) where T : allows ref struct;
	ref T GetReference<T>() where T : allows ref struct;
	int GetCount();
}

/// <inheritdoc cref="IAllowsRefStructTypeParameters" />
public ref struct DisposablePacket : IDisposable
{
	public void Dispose()
	{
		// Nothing to dispose.
	}
}

/// <inheritdoc cref="IAllowsRefStructTypeParameters" />
public abstract class AllowsRefStructTypeParametersBase
{
	public abstract void Consume<T>(T value) where T : allows ref struct;
	public virtual int Measure<T>(T value) where T : allows ref struct => 1;
	public virtual T Echo<T>(T value) where T : allows ref struct => value;
	protected abstract T Create<T>() where T : allows ref struct;
	protected abstract int Count<T>(T value) where T : allows ref struct;

	public T CallCreate<T>() where T : allows ref struct => Create<T>();
	public int CallCount<T>(T value) where T : allows ref struct => Count(value);
}
#endif
