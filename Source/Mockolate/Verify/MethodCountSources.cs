using System;
using Mockolate.Interactions;
using Mockolate.Internals;
using Mockolate.Parameters;

namespace Mockolate.Verify;

/// <summary>
///     Allocation-free count source backed by a parameterless method records. It is also the verification result,
///     so a fast-path verification allocates a single object.
/// </summary>
#if !DEBUG
[System.Diagnostics.DebuggerNonUserCode]
#endif
internal sealed class Method0CountSource<TVerify> : VerificationResult<TVerify>.IgnoreParameters, IMethodRecordCountSource
{
	private readonly MethodRecords _records;

	public Method0CountSource(TVerify verify, IMockInteractions interactions, MethodRecords records,
		string methodName, object? expectationArgument, Func<object?, object?, string> expectationFactory)
		: base(verify, interactions, records, methodName, expectationArgument, expectationFactory)
	{
		_records = records;
	}

	public int Count() => _records.ConsumeAll();
	public int CountAll() => _records.ConsumeAll();
	public bool Matches(IInteraction interaction) => true;
}

/// <summary>
///     Allocation-free count source backed by a property getter records.
/// </summary>
#if !DEBUG
[System.Diagnostics.DebuggerNonUserCode]
#endif
internal sealed class PropertyGetterCountSource<TVerify> : VerificationResult<TVerify>, IRecordCountSource
{
	private readonly PropertyGetterRecords _records;

	public PropertyGetterCountSource(TVerify verify, IMockInteractions interactions, PropertyGetterRecords records,
		object? expectationArgument, Func<object?, object?, string> expectationFactory)
		: base(verify, interactions, records, expectationArgument, expectationFactory)
	{
		_records = records;
	}

	public int Count() => _records.ConsumeAll();
	public bool Matches(IInteraction interaction) => true;
}

/// <summary>
///     Allocation-free count source backed by a property setter records and a typed value matcher.
/// </summary>
#if !DEBUG
[System.Diagnostics.DebuggerNonUserCode]
#endif
internal sealed class PropertySetterCountSource<TVerify, T> : VerificationResult<TVerify>, IRecordCountSource
{
	private readonly PropertySetterRecords<T> _records;

	public PropertySetterCountSource(TVerify verify, IMockInteractions interactions, PropertySetterRecords<T> records,
		IParameterMatch<T> match, object? expectationArgument, Func<object?, object?, string> expectationFactory)
		: base(verify, interactions, records, expectationArgument, expectationFactory)
	{
		_records = records;
		Value = match;
	}

	public IParameterMatch<T> Value { get; }

	public int Count() => _records.ConsumeMatching(Value);

	public bool Matches(IInteraction interaction)
		=> interaction is PropertySetterAccess<T> p && Value.Matches(p.Value);
}

/// <summary>
///     Allocation-free count source backed by an event subscribe/unsubscribe records.
/// </summary>
#if !DEBUG
[System.Diagnostics.DebuggerNonUserCode]
#endif
internal sealed class EventCountSource<TVerify> : VerificationResult<TVerify>, IRecordCountSource
{
	private readonly EventRecords _records;

	public EventCountSource(TVerify verify, IMockInteractions interactions, EventRecords records,
		object? expectationArgument, Func<object?, object?, string> expectationFactory)
		: base(verify, interactions, records, expectationArgument, expectationFactory)
	{
		_records = records;
	}

	public int Count() => _records.ConsumeAll();
	public bool Matches(IInteraction interaction) => true;
}
