namespace Mockolate.Tests.GeneratorCoverage;

/// <summary>
///     A request that is also a command, for the overloads of <see cref="IAnyTypeCommandSenderTypeParameterFirst" />.
/// </summary>
public interface IAnyTypeCommand;

/// <summary>
///     Overloads that share a setup for any type argument, whose parameter is a type parameter in one and only partly
///     depends on a type argument in the other, with the type parameter declared first.
/// </summary>
public interface IAnyTypeCommandSenderTypeParameterFirst
{
	void Send<TRequest>(TRequest request) where TRequest : IAnyTypeCommand;
	void Send<TResponse>(IAnyTypeRequest<TResponse> request);
}

/// <summary>
///     As <see cref="IAnyTypeCommandSenderTypeParameterFirst" />, in the order of MediatR's <c>ISender</c>.
/// </summary>
public interface IAnyTypeCommandSenderRequestFirst
{
	void Send<TResponse>(IAnyTypeRequest<TResponse> request);
	void Send<TRequest>(TRequest request) where TRequest : IAnyTypeCommand;
}

/// <summary>
///     Overloads that share a setup for any type argument, whose parameter depends on a type argument in one but not in
///     the other, with the independent one declared first.
/// </summary>
public interface IAnyTypeOverloadedIndependentFirst
{
	void Overloaded<T>(object value);
	void Overloaded<T>(T value);
}

/// <summary>
///     Overloads that share a setup for any type argument, where one recognizes its calls by more parameter types than
///     the other, with the one that recognizes fewer declared first.
/// </summary>
public interface IAnyTypeAddEnumerableFirst
{
	void Add<T>(string key, System.Collections.Generic.IEnumerable<T> value);
	void Add<T>(string key, T value);
}

/// <summary>
///     As <see cref="IAnyTypeAddEnumerableFirst" />, with the other order.
/// </summary>
public interface IAnyTypeAddTypeParameterFirst
{
	void Add<T>(string key, T value);
	void Add<T>(string key, System.Collections.Generic.IEnumerable<T> value);
}
