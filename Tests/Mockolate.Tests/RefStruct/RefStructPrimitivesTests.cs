#if NET9_0_OR_GREATER
using System.Collections.Generic;
using Mockolate.Interactions;
using Mockolate.Parameters;
using Mockolate.Setup;
using Mockolate.Tests.TestHelpers.RefStruct;

namespace Mockolate.Tests.RefStruct;

/// <summary>
///     Low-level unit coverage for the ref-struct primitives (matchers, setup types, the
///     <see cref="RefStructMethodInvocation" /> interaction).
///     End-to-end coverage through the generator lives in <see cref="GeneratedPacketSinkTests" />,
///     which uses the <see cref="Packet" /> ref struct defined alongside it.
/// </summary>
public sealed partial class RefStructPrimitivesTests
{
	public sealed class MatcherTests
	{
		[Test]
		public async Task IsAnyRefStruct_ShouldMatchAnyValue()
		{
			IParameter<Packet> sut = It.IsAnyRefStruct<Packet>();

			bool result = ((IParameterMatch<Packet>)sut).Matches(new Packet(1, []));

			await That(result).IsTrue();
		}

		[Test]
		public async Task ToString_WithIsAnyRefStruct_ShouldIncludeTheTypeName()
		{
			IParameter<Packet> sut = It.IsAnyRefStruct<Packet>();

			string? result = sut.ToString();

			await That(result).IsEqualTo("It.IsAnyRefStruct<Packet>()");
		}

		[Test]
		public async Task IsRefStruct_WithPredicate_ShouldFilterById()
		{
			IParameter<Packet> sut = It.IsRefStruct<Packet>(p => p.Id > 100);
			IParameterMatch<Packet> match = (IParameterMatch<Packet>)sut;

			bool high = match.Matches(new Packet(500, []));
			bool low = match.Matches(new Packet(1, []));

			await That(high).IsTrue();
			await That(low).IsFalse();
		}

		[Test]
		public async Task IsRefStruct_WithPredicateOnTheSpanPayload_ShouldMatchWhenThePredicateHolds()
		{
			// Demonstrates the predicate can read into the ref struct's inline Span, which is the
			// whole reason ref-struct parameters exist. A non-ref-struct matcher could never do this
			// because the Span couldn't flow through the parameter type.
			IParameter<Packet> sut = It.IsRefStruct<Packet>(p =>
				p.Payload.Length > 0 && p.Payload[0] == 0xFF);
			IParameterMatch<Packet> match = (IParameterMatch<Packet>)sut;

			byte[] hit = [0xFF, 0x01];
			byte[] miss = [0x00, 0x01];

			bool matchedHit = match.Matches(new Packet(1, hit));
			bool matchedMiss = match.Matches(new Packet(1, miss));

			await That(matchedHit).IsTrue();
			await That(matchedMiss).IsFalse();
		}

		[Test]
		public async Task IsAnyRefStruct_WithNullObject_ShouldReturnFalse()
		{
			IParameter sut = It.IsAnyRefStruct<Packet>();

			bool result = sut.Matches(null);

			await That(result).IsFalse()
				.Because(
					"the non-generic IParameter.Matches(object?) is the covariance-safe fallback and is deliberately inert for ref-struct matchers, as the boxed path can never be a ref struct");
		}
	}

	public sealed class InteractionTests
	{
		[Test]
		public async Task ToString_With1Parameter_ShouldDescribeTheInvocation()
		{
			RefStructMethodInvocation invocation = new("Consume", "packet");

			string? rendered = invocation.ToString();

			await That(rendered).IsEqualTo("invoke method Consume(packet: <ref struct>)");
		}

		[Test]
		public async Task ToString_With3Parameters_ShouldDescribeTheInvocation()
		{
			RefStructMethodInvocation invocation = new("Encode", "left", "right", "scratch");

			string? rendered = invocation.ToString();

			await That(rendered).IsEqualTo(
				"invoke method Encode(left: <ref struct>, right: <ref struct>, scratch: <ref struct>)");
		}
	}

	public sealed class MultiAritySetupTests
	{
		[Test]
		public async Task Matches_With2Parameters_ShouldRequireAllMatchersToMatch()
		{
			RefStructVoidMethodSetup<Packet, Packet> setup = new(
				"Encode",
				(IParameterMatch<Packet>)It.IsRefStruct<Packet>(p => p.Id == 1),
				(IParameterMatch<Packet>)It.IsRefStruct<Packet>(p => p.Id == 2));

			bool bothMatch = setup.Matches(new Packet(1, []), new Packet(2, []));
			bool firstOnly = setup.Matches(new Packet(1, []), new Packet(99, []));
			bool secondOnly = setup.Matches(new Packet(99, []), new Packet(2, []));

			await That(bothMatch).IsTrue();
			await That(firstOnly).IsFalse();
			await That(secondOnly).IsFalse();
		}

		[Test]
		public async Task Invoke_With2Parameters_ShouldThrowTheConfiguredException()
		{
			RefStructVoidMethodSetup<Packet, Packet> setup = new("Encode");
			((IRefStructVoidMethodSetup<Packet, Packet>)setup)
				.Throws<InvalidOperationException>();

			void Act() => setup.Invoke(new Packet(1, []), new Packet(2, []));

			await That(Act).Throws<InvalidOperationException>();
		}

		[Test]
		public async Task Matches_With3Parameters_ShouldTreatAMissingMatcherAsAnyValue()
		{
			RefStructVoidMethodSetup<Packet, Packet, Packet> setup = new(
				"Fold",
				It.IsRefStruct<Packet>(p => p.Id == 1) as IParameterMatch<Packet>,
				null,
				It.IsRefStruct<Packet>(p => p.Id == 3) as IParameterMatch<Packet>);

			bool match = setup.Matches(
				new Packet(1, []), new Packet(99, []), new Packet(3, []));
			bool miss = setup.Matches(
				new Packet(2, []), new Packet(99, []), new Packet(3, []));

			await That(match).IsTrue();
			await That(miss).IsFalse();
		}

		[Test]
		public async Task Invoke_With4ParametersAndThrowsCallback_ShouldThrowTheExceptionOfTheCallback()
		{
			RefStructVoidMethodSetup<Packet, Packet, Packet, Packet> setup =
				new("Merge");
			((IRefStructVoidMethodSetup<Packet, Packet, Packet, Packet>)setup)
				.Throws(() => new NotSupportedException("arity-4"));

			void Act() => setup.Invoke(
				new Packet(1, []), new Packet(2, []),
				new Packet(3, []), new Packet(4, []));

			await That(Act).Throws<NotSupportedException>().WithMessage("arity-4");
		}
	}

	public sealed class ReturnSetupTests
	{
		[Test]
		public async Task Returns_With1Parameter_ShouldReturnTheConfiguredValue()
		{
			RefStructReturnMethodSetup<int, Packet> setup = new(
				"TryParse", It.IsAnyRefStruct<Packet>() as IParameterMatch<Packet>);
			((IRefStructReturnMethodSetup<int, Packet>)setup).Returns(42);

			int result = setup.Invoke(new Packet(1, []));

			await That(result).IsEqualTo(42);
		}

		[Test]
		public async Task Returns_With1ParameterAndCallback_ShouldInvokeTheCallbackOnEveryCall()
		{
			int calls = 0;
			RefStructReturnMethodSetup<int, Packet> setup = new("TryParse");
			((IRefStructReturnMethodSetup<int, Packet>)setup)
				.Returns(() => ++calls);

			int first = setup.Invoke(new Packet(1, []));
			int second = setup.Invoke(new Packet(2, []));

			await That(first).IsEqualTo(1);
			await That(second).IsEqualTo(2);
		}

		[Test]
		public async Task Invoke_With1Parameter_WhenNoReturnIsConfigured_ShouldUseTheDefaultFactory()
		{
			RefStructReturnMethodSetup<string, Packet> setup = new("Decode");

			string result = setup.Invoke(new Packet(1, []), static () => "fallback");

			await That(result).IsEqualTo("fallback");
		}

		[Test]
		public async Task Throws_With1Parameter_ShouldTakePrecedenceOverReturns()
		{
			RefStructReturnMethodSetup<int, Packet> setup = new("TryParse");
			((IRefStructReturnMethodSetup<int, Packet>)setup)
				.Returns(42)
				.Throws<InvalidOperationException>();

			void Act() => setup.Invoke(new Packet(1, []));

			await That(Act).Throws<InvalidOperationException>();
		}

		[Test]
		public async Task HasReturnValue_With1Parameter_ShouldOnlyBeTrueAfterReturns()
		{
			RefStructReturnMethodSetup<int, Packet> setup = new("TryParse");
			bool before = setup.HasReturnValue;

			((IRefStructReturnMethodSetup<int, Packet>)setup).Returns(7);

			await That(before).IsFalse();
			await That(setup.HasReturnValue).IsTrue();
		}

		[Test]
		public async Task Matches_With2Parameters_ShouldRequireAllMatchersToMatch()
		{
			RefStructReturnMethodSetup<bool, Packet, Packet> setup = new(
				"Compare",
				It.IsRefStruct<Packet>(p => p.Id == 1) as IParameterMatch<Packet>,
				It.IsRefStruct<Packet>(p => p.Id == 2) as IParameterMatch<Packet>);
			((IRefStructReturnMethodSetup<bool, Packet, Packet>)setup).Returns(true);

			bool match = setup.Matches(new Packet(1, []), new Packet(2, []));
			bool miss = setup.Matches(new Packet(1, []), new Packet(99, []));

			await That(match).IsTrue();
			await That(miss).IsFalse();
		}

		[Test]
		public async Task Invoke_With3Parameters_ShouldReturnTheConfiguredValue()
		{
			RefStructReturnMethodSetup<string, Packet, Packet, Packet> setup =
				new("Blend");
			((IRefStructReturnMethodSetup<string, Packet, Packet, Packet>)setup)
				.Returns("blended");

			string result = setup.Invoke(
				new Packet(1, []), new Packet(2, []), new Packet(3, []));

			await That(result).IsEqualTo("blended");
		}

		[Test]
		public async Task Throws_With4Parameters_ShouldTakePrecedenceOverReturns()
		{
			RefStructReturnMethodSetup<int, Packet, Packet, Packet, Packet> setup =
				new("Combine");
			((IRefStructReturnMethodSetup<int, Packet, Packet, Packet, Packet>)setup)
				.Returns(99)
				.Throws(new NotSupportedException());

			void Act() => setup.Invoke(
				new Packet(1, []), new Packet(2, []),
				new Packet(3, []), new Packet(4, []));

			await That(Act).Throws<NotSupportedException>();
		}
	}

	public sealed class IndexerGetterSetupTests
	{
		[Test]
		public async Task Returns_With1Key_ShouldReturnTheConfiguredValue()
		{
			RefStructIndexerGetterSetup<int, Packet> setup = new(
				"get_Item", It.IsAnyRefStruct<Packet>() as IParameterMatch<Packet>);
			((IRefStructIndexerGetterSetup<int, Packet>)setup).Returns(7);

			int result = setup.Invoke(new Packet(1, []));

			await That(result).IsEqualTo(7);
		}

		[Test]
		public async Task Matches_With1Key_ShouldOnlyMatchWhenThePredicateHolds()
		{
			RefStructIndexerGetterSetup<string, Packet> setup = new(
				"get_Item",
				It.IsRefStruct<Packet>(p => p.Id == 42) as IParameterMatch<Packet>);
			((IRefStructIndexerGetterSetup<string, Packet>)setup).Returns("hit");

			bool matchesHit = setup.Matches(new Packet(42, []));
			bool matchesMiss = setup.Matches(new Packet(7, []));

			await That(matchesHit).IsTrue();
			await That(matchesMiss).IsFalse();
		}

		[Test]
		public async Task Invoke_With1Key_WhenNoReturnIsConfigured_ShouldUseTheDefaultFactory()
		{
			RefStructIndexerGetterSetup<string, Packet> setup = new("get_Item");

			string result = setup.Invoke(new Packet(1, []), static () => "fallback");

			await That(result).IsEqualTo("fallback");
		}

		[Test]
		public async Task Throws_With1Key_ShouldTakePrecedenceOverReturns()
		{
			RefStructIndexerGetterSetup<int, Packet> setup = new("get_Item");
			((IRefStructIndexerGetterSetup<int, Packet>)setup)
				.Returns(42)
				.Throws<KeyNotFoundException>();

			void Act() => setup.Invoke(new Packet(1, []));

			await That(Act).Throws<KeyNotFoundException>();
		}

		[Test]
		public async Task Matches_With2Keys_ShouldRequireAllMatchersToMatch()
		{
			RefStructIndexerGetterSetup<int, Packet, Packet> setup = new(
				"get_Item",
				It.IsRefStruct<Packet>(p => p.Id == 1) as IParameterMatch<Packet>,
				It.IsRefStruct<Packet>(p => p.Id == 2) as IParameterMatch<Packet>);

			bool bothMatch = setup.Matches(new Packet(1, []), new Packet(2, []));
			bool secondOnly = setup.Matches(new Packet(99, []), new Packet(2, []));

			await That(bothMatch).IsTrue();
			await That(secondOnly).IsFalse();
		}

		[Test]
		public async Task Returns_With4KeysAndCallback_ShouldReturnTheCallbackResult()
		{
			RefStructIndexerGetterSetup<string, Packet, Packet, Packet, Packet>
				setup = new("get_Item");
			((IRefStructIndexerGetterSetup<string, Packet, Packet, Packet, Packet>)
				setup).Returns(() => "lazy");

			string result = setup.Invoke(
				new Packet(1, []), new Packet(2, []),
				new Packet(3, []), new Packet(4, []));

			await That(result).IsEqualTo("lazy");
		}
	}
}
#endif
