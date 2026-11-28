using System.Collections.Generic;
using Mockolate.Interactions;
using Mockolate.Parameters;
using Mockolate.Setup;

namespace Mockolate.Internal.Tests.Setup;

public sealed partial class MethodSetupMatchesTests
{
	private static MockRegistry CreateRegistry()
		=> new(MockBehavior.Default, new MockInteractions(0));

	private sealed class RecordingParametersMatch(bool result) : IParameters, IParametersMatch
	{
		public List<object?[]> Received { get; } = new();

		public bool Matches(ReadOnlySpan<object?> values)
		{
			Received.Add(values.ToArray());
			return result;
		}
	}

	private sealed class RecordingNamedParametersMatch(bool result) : IParameters, INamedParametersMatch
	{
		public List<(string, object?)[]> Received { get; } = new();

		public bool Matches(ReadOnlySpan<(string, object?)> values)
		{
			Received.Add(values.ToArray());
			return result;
		}
	}

	public sealed class ReturnMethodSetupTests
	{
		[Test]
		public async Task ToString_WithoutParameters_ShouldReturnMethodSignature()
		{
			ReturnMethodSetup<int>.WithParameterCollection setup = new(new MockRegistry(MockBehavior.Default, new MockInteractions(0)), "Foo");

			string result = setup.ToString();

			await That(result).IsEqualTo("int Foo()");
		}

		public sealed class OneParameterTests
		{
			[Test]
			public async Task Matches_WithINamedParametersMatch_ShouldForwardNamedParameterValue()
			{
				RecordingNamedParametersMatch matcher = new(true);
				ReturnMethodSetup<int, string>.WithParameters setup =
					new(CreateRegistry(), "M", matcher, "p1");

				bool result = setup.Matches("hello");

				await That(result).IsTrue();
				await That(matcher.Received).HasCount(1);
				await That(matcher.Received[0]).IsEqualTo(new[]
				{
					("p1", (object?)"hello"),
				});
			}

			[Test]
			public async Task Matches_WithIParametersMatch_ShouldForwardSingleParameterValue()
			{
				RecordingParametersMatch matcher = new(true);
				ReturnMethodSetup<int, string>.WithParameters setup =
					new(CreateRegistry(), "M", matcher, "p1");

				bool result = setup.Matches("hello");

				await That(result).IsTrue();
				await That(matcher.Received).HasCount(1);
				await That(matcher.Received[0]).IsEqualTo(new object?[]
				{
					"hello",
				});
			}

			[Test]
			public async Task Matches_WithUnknownIParameters_ShouldReturnTrue()
			{
				ReturnMethodSetup<int, string>.WithParameters setup =
					new(CreateRegistry(), "M", Match.AnyParameters(), "p1");

				bool result = setup.Matches("anything");

				await That(result).IsTrue();
			}

			[Test]
			public async Task MatchesInteraction_WithNonMethodInvocationOfT1_ShouldReturnFalse()
			{
				ReturnMethodSetup<int, string>.WithParameters setup =
					new(CreateRegistry(), "M", Match.AnyParameters(), "p1");

				bool result = ((IVerifiableMethodSetup)setup).Matches(new MethodInvocation("M"));

				await That(result).IsFalse();
			}

			[Test]
			public async Task ToString_WithAnyParameters_ShouldReturnMethodSignature()
			{
				ReturnMethodSetup<int, string>.WithParameters setup = new(new MockRegistry(MockBehavior.Default, new MockInteractions(0)), "Foo", Match.AnyParameters(), "p1");

				string result = setup.ToString();

				await That(result).IsEqualTo("int Foo(Match.AnyParameters())");
			}

			[Test]
			public async Task ToString_ShouldReturnMethodSignature()
			{
				ReturnMethodSetup<int, string>.WithParameterCollection setup = new(new MockRegistry(MockBehavior.Default, new MockInteractions(0)), "Foo", (IParameterMatch<string>)It.IsAny<string>());

				string result = setup.ToString();

				await That(result).IsEqualTo("int Foo(It.IsAny<string>())");
			}
		}

		public sealed class TwoParametersTests
		{
			[Test]
			public async Task Matches_WithINamedParametersMatch_ShouldForwardBothNamedParameterValues()
			{
				RecordingNamedParametersMatch matcher = new(true);
				ReturnMethodSetup<int, string, int>.WithParameters setup =
					new(CreateRegistry(), "M", matcher, "p1", "p2");

				bool result = setup.Matches("a", 1);

				await That(result).IsTrue();
				await That(matcher.Received).HasCount(1);
				await That(matcher.Received[0]).IsEqualTo(new[]
				{
					("p1", "a"), ("p2", (object?)1),
				});
			}

			[Test]
			public async Task Matches_WithIParametersMatch_ShouldForwardBothParameterValues()
			{
				RecordingParametersMatch matcher = new(true);
				ReturnMethodSetup<int, string, int>.WithParameters setup =
					new(CreateRegistry(), "M", matcher, "p1", "p2");

				bool result = setup.Matches("a", 1);

				await That(result).IsTrue();
				await That(matcher.Received).HasCount(1);
				await That(matcher.Received[0]).IsEqualTo(new object?[]
				{
					"a", 1,
				});
			}

			[Test]
			public async Task Matches_WithUnknownIParameters_ShouldReturnTrue()
			{
				ReturnMethodSetup<int, string, int>.WithParameters setup =
					new(CreateRegistry(), "M", Match.AnyParameters(), "p1", "p2");

				bool result = setup.Matches("a", 1);

				await That(result).IsTrue();
			}

			[Test]
			public async Task MatchesInteraction_WithNonMethodInvocationOfT1AndT2_ShouldReturnFalse()
			{
				ReturnMethodSetup<int, string, int>.WithParameters setup =
					new(CreateRegistry(), "M", Match.AnyParameters(), "p1", "p2");

				bool result = ((IVerifiableMethodSetup)setup).Matches(new MethodInvocation("M"));

				await That(result).IsFalse();
			}

			[Test]
			public async Task ToString_WithAnyParameters_ShouldReturnMethodSignature()
			{
				ReturnMethodSetup<int, string, long>.WithParameters setup = new(new MockRegistry(MockBehavior.Default, new MockInteractions(0)), "Foo", Match.AnyParameters(), "p1", "p2");

				string result = setup.ToString();

				await That(result).IsEqualTo("int Foo(Match.AnyParameters())");
			}

			[Test]
			public async Task ToString_ShouldReturnMethodSignature()
			{
				ReturnMethodSetup<int, string, long>.WithParameterCollection setup = new(new MockRegistry(MockBehavior.Default, new MockInteractions(0)), "Foo",
					(IParameterMatch<string>)It.IsAny<string>(),
					(IParameterMatch<long>)It.IsAny<long>());

				string result = setup.ToString();

				await That(result).IsEqualTo("int Foo(It.IsAny<string>(), It.IsAny<long>())");
			}
		}

		public sealed class ThreeParametersTests
		{
			[Test]
			public async Task Matches_WithINamedParametersMatch_ShouldForwardAllNamedParameterValues()
			{
				RecordingNamedParametersMatch matcher = new(true);
				ReturnMethodSetup<int, string, int, double>.WithParameters setup =
					new(CreateRegistry(), "M", matcher, "p1", "p2", "p3");

				bool result = setup.Matches("a", 1, 2.5);

				await That(result).IsTrue();
				await That(matcher.Received).HasCount(1);
				await That(matcher.Received[0]).IsEqualTo(new[]
				{
					("p1", "a"), ("p2", 1), ("p3", (object?)2.5),
				});
			}

			[Test]
			public async Task Matches_WithIParametersMatch_ShouldForwardAllParameterValues()
			{
				RecordingParametersMatch matcher = new(true);
				ReturnMethodSetup<int, string, int, double>.WithParameters setup =
					new(CreateRegistry(), "M", matcher, "p1", "p2", "p3");

				bool result = setup.Matches("a", 1, 2.5);

				await That(result).IsTrue();
				await That(matcher.Received).HasCount(1);
				await That(matcher.Received[0]).IsEqualTo(new object?[]
				{
					"a", 1, 2.5,
				});
			}

			[Test]
			public async Task Matches_WithUnknownIParameters_ShouldReturnTrue()
			{
				ReturnMethodSetup<int, string, int, double>.WithParameters setup =
					new(CreateRegistry(), "M", Match.AnyParameters(), "p1", "p2", "p3");

				bool result = setup.Matches("a", 1, 2.5);

				await That(result).IsTrue();
			}

			[Test]
			public async Task MatchesInteraction_WithNonMethodInvocationOfT1T2T3_ShouldReturnFalse()
			{
				ReturnMethodSetup<int, string, int, double>.WithParameters setup =
					new(CreateRegistry(), "M", Match.AnyParameters(), "p1", "p2", "p3");

				bool result = ((IVerifiableMethodSetup)setup).Matches(new MethodInvocation("M"));

				await That(result).IsFalse();
			}

			[Test]
			public async Task ToString_WithAnyParameters_ShouldReturnMethodSignature()
			{
				ReturnMethodSetup<int, string, long, int>.WithParameters setup = new(new MockRegistry(MockBehavior.Default, new MockInteractions(0)), "Foo", Match.AnyParameters(), "p1", "p2", "p3");

				string result = setup.ToString();

				await That(result).IsEqualTo("int Foo(Match.AnyParameters())");
			}

			[Test]
			public async Task ToString_ShouldReturnMethodSignature()
			{
				ReturnMethodSetup<int, string, long, int>.WithParameterCollection setup = new(new MockRegistry(MockBehavior.Default, new MockInteractions(0)), "Foo",
					(IParameterMatch<string>)It.IsAny<string>(),
					(IParameterMatch<long>)It.IsAny<long>(),
					(IParameterMatch<int>)It.IsAny<int>());

				string result = setup.ToString();

				await That(result).IsEqualTo("int Foo(It.IsAny<string>(), It.IsAny<long>(), It.IsAny<int>())");
			}
		}

		public sealed class FourParametersTests
		{
			[Test]
			public async Task Matches_WithINamedParametersMatch_ShouldForwardAllNamedParameterValues()
			{
				RecordingNamedParametersMatch matcher = new(true);
				ReturnMethodSetup<int, string, int, double, bool>.WithParameters setup =
					new(CreateRegistry(), "M", matcher, "p1", "p2", "p3", "p4");

				bool result = setup.Matches("a", 1, 2.5, true);

				await That(result).IsTrue();
				await That(matcher.Received).HasCount(1);
				await That(matcher.Received[0]).IsEqualTo(new[]
				{
					("p1", "a"), ("p2", 1), ("p3", 2.5), ("p4", (object?)true),
				});
			}

			[Test]
			public async Task Matches_WithIParametersMatch_ShouldForwardAllParameterValues()
			{
				RecordingParametersMatch matcher = new(true);
				ReturnMethodSetup<int, string, int, double, bool>.WithParameters setup =
					new(CreateRegistry(), "M", matcher, "p1", "p2", "p3", "p4");

				bool result = setup.Matches("a", 1, 2.5, true);

				await That(result).IsTrue();
				await That(matcher.Received).HasCount(1);
				await That(matcher.Received[0]).IsEqualTo(new object?[]
				{
					"a", 1, 2.5, true,
				});
			}

			[Test]
			public async Task Matches_WithUnknownIParameters_ShouldReturnTrue()
			{
				ReturnMethodSetup<int, string, int, double, bool>.WithParameters setup =
					new(CreateRegistry(), "M", Match.AnyParameters(), "p1", "p2", "p3", "p4");

				bool result = setup.Matches("a", 1, 2.5, true);

				await That(result).IsTrue();
			}

			[Test]
			public async Task MatchesInteraction_WithNonMethodInvocationOfT1T2T3T4_ShouldReturnFalse()
			{
				ReturnMethodSetup<int, string, int, double, bool>.WithParameters setup =
					new(CreateRegistry(), "M", Match.AnyParameters(), "p1", "p2", "p3", "p4");

				bool result = ((IVerifiableMethodSetup)setup).Matches(new MethodInvocation("M"));

				await That(result).IsFalse();
			}

			[Test]
			public async Task ToString_WithAnyParameters_ShouldReturnMethodSignature()
			{
				ReturnMethodSetup<int, string, long, int, int>.WithParameters setup = new(new MockRegistry(MockBehavior.Default, new MockInteractions(0)), "Foo", Match.AnyParameters(), "p1", "p2", "p3", "p4");

				string result = setup.ToString();

				await That(result).IsEqualTo("int Foo(Match.AnyParameters())");
			}

			[Test]
			public async Task ToString_ShouldReturnMethodSignature()
			{
				ReturnMethodSetup<int, string, long, int, int>.WithParameterCollection setup = new(new MockRegistry(MockBehavior.Default, new MockInteractions(0)), "Foo",
					(IParameterMatch<string>)It.IsAny<string>(),
					(IParameterMatch<long>)It.IsAny<long>(),
					(IParameterMatch<int>)It.IsAny<int>(),
					(IParameterMatch<int>)It.IsAny<int>());

				string result = setup.ToString();

				await That(result)
					.IsEqualTo(
						"int Foo(It.IsAny<string>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())");
			}
		}
	}

	public sealed class VoidMethodSetupTests
	{
		[Test]
		public async Task ToString_WithoutParameters_ShouldReturnMethodSignature()
		{
			VoidMethodSetup.WithParameterCollection setup = new(new MockRegistry(MockBehavior.Default, new MockInteractions(0)), "Foo");

			string result = setup.ToString();

			await That(result).IsEqualTo("void Foo()");
		}

		public sealed class OneParameterTests
		{
			[Test]
			public async Task Matches_WithINamedParametersMatch_ShouldForwardNamedParameterValue()
			{
				RecordingNamedParametersMatch matcher = new(true);
				VoidMethodSetup<string>.WithParameters setup =
					new(CreateRegistry(), "M", matcher, "p1");

				bool result = setup.Matches("hello");

				await That(result).IsTrue();
				await That(matcher.Received).HasCount(1);
				await That(matcher.Received[0]).IsEqualTo(new[]
				{
					("p1", (object?)"hello"),
				});
			}

			[Test]
			public async Task Matches_WithIParametersMatch_ShouldForwardSingleParameterValue()
			{
				RecordingParametersMatch matcher = new(true);
				VoidMethodSetup<string>.WithParameters setup =
					new(CreateRegistry(), "M", matcher, "p1");

				bool result = setup.Matches("hello");

				await That(result).IsTrue();
				await That(matcher.Received).HasCount(1);
				await That(matcher.Received[0]).IsEqualTo(new object?[]
				{
					"hello",
				});
			}

			[Test]
			public async Task Matches_WithUnknownIParameters_ShouldReturnTrue()
			{
				VoidMethodSetup<string>.WithParameters setup =
					new(CreateRegistry(), "M", Match.AnyParameters(), "p1");

				bool result = setup.Matches("anything");

				await That(result).IsTrue();
			}

			[Test]
			public async Task MatchesInteraction_WithNonMethodInvocationOfT1_ShouldReturnFalse()
			{
				VoidMethodSetup<string>.WithParameters setup =
					new(CreateRegistry(), "M", Match.AnyParameters(), "p1");

				bool result = ((IVerifiableMethodSetup)setup).Matches(new MethodInvocation("M"));

				await That(result).IsFalse();
			}

			[Test]
			public async Task ToString_WithAnyParameters_ShouldReturnMethodSignature()
			{
				VoidMethodSetup<string>.WithParameters setup = new(new MockRegistry(MockBehavior.Default, new MockInteractions(0)), "Foo", Match.AnyParameters(), "p1");

				string result = setup.ToString();

				await That(result).IsEqualTo("void Foo(Match.AnyParameters())");
			}

			[Test]
			public async Task ToString_ShouldReturnMethodSignature()
			{
				VoidMethodSetup<string>.WithParameterCollection setup = new(new MockRegistry(MockBehavior.Default, new MockInteractions(0)), "Foo",
					(IParameterMatch<string>)It.IsAny<string>());

				string result = setup.ToString();

				await That(result).IsEqualTo("void Foo(It.IsAny<string>())");
			}
		}

		public sealed class TwoParametersTests
		{
			[Test]
			public async Task Matches_WithINamedParametersMatch_ShouldForwardBothNamedParameterValues()
			{
				RecordingNamedParametersMatch matcher = new(true);
				VoidMethodSetup<string, int>.WithParameters setup =
					new(CreateRegistry(), "M", matcher, "p1", "p2");

				bool result = setup.Matches("a", 1);

				await That(result).IsTrue();
				await That(matcher.Received).HasCount(1);
				await That(matcher.Received[0]).IsEqualTo(new[]
				{
					("p1", "a"), ("p2", (object?)1),
				});
			}

			[Test]
			public async Task Matches_WithIParametersMatch_ShouldForwardBothParameterValues()
			{
				RecordingParametersMatch matcher = new(true);
				VoidMethodSetup<string, int>.WithParameters setup =
					new(CreateRegistry(), "M", matcher, "p1", "p2");

				bool result = setup.Matches("a", 1);

				await That(result).IsTrue();
				await That(matcher.Received).HasCount(1);
				await That(matcher.Received[0]).IsEqualTo(new object?[]
				{
					"a", 1,
				});
			}

			[Test]
			public async Task Matches_WithUnknownIParameters_ShouldReturnTrue()
			{
				VoidMethodSetup<string, int>.WithParameters setup =
					new(CreateRegistry(), "M", Match.AnyParameters(), "p1", "p2");

				bool result = setup.Matches("a", 1);

				await That(result).IsTrue();
			}

			[Test]
			public async Task MatchesInteraction_WithNonMethodInvocationOfT1AndT2_ShouldReturnFalse()
			{
				VoidMethodSetup<string, int>.WithParameters setup =
					new(CreateRegistry(), "M", Match.AnyParameters(), "p1", "p2");

				bool result = ((IVerifiableMethodSetup)setup).Matches(new MethodInvocation("M"));

				await That(result).IsFalse();
			}

			[Test]
			public async Task ToString_WithAnyParameters_ShouldReturnMethodSignature()
			{
				VoidMethodSetup<string, long>.WithParameters setup = new(new MockRegistry(MockBehavior.Default, new MockInteractions(0)), "Foo", Match.AnyParameters(), "p1", "p2");

				string result = setup.ToString();

				await That(result).IsEqualTo("void Foo(Match.AnyParameters())");
			}

			[Test]
			public async Task ToString_ShouldReturnMethodSignature()
			{
				VoidMethodSetup<string, long>.WithParameterCollection setup = new(new MockRegistry(MockBehavior.Default, new MockInteractions(0)), "Foo",
					(IParameterMatch<string>)It.IsAny<string>(),
					(IParameterMatch<long>)It.IsAny<long>());

				string result = setup.ToString();

				await That(result).IsEqualTo("void Foo(It.IsAny<string>(), It.IsAny<long>())");
			}
		}

		public sealed class ThreeParametersTests
		{
			[Test]
			public async Task Matches_WithINamedParametersMatch_ShouldForwardAllNamedParameterValues()
			{
				RecordingNamedParametersMatch matcher = new(true);
				VoidMethodSetup<string, int, double>.WithParameters setup =
					new(CreateRegistry(), "M", matcher, "p1", "p2", "p3");

				bool result = setup.Matches("a", 1, 2.5);

				await That(result).IsTrue();
				await That(matcher.Received).HasCount(1);
				await That(matcher.Received[0]).IsEqualTo(new[]
				{
					("p1", "a"), ("p2", 1), ("p3", (object?)2.5),
				});
			}

			[Test]
			public async Task Matches_WithIParametersMatch_ShouldForwardAllParameterValues()
			{
				RecordingParametersMatch matcher = new(true);
				VoidMethodSetup<string, int, double>.WithParameters setup =
					new(CreateRegistry(), "M", matcher, "p1", "p2", "p3");

				bool result = setup.Matches("a", 1, 2.5);

				await That(result).IsTrue();
				await That(matcher.Received).HasCount(1);
				await That(matcher.Received[0]).IsEqualTo(new object?[]
				{
					"a", 1, 2.5,
				});
			}

			[Test]
			public async Task Matches_WithUnknownIParameters_ShouldReturnTrue()
			{
				VoidMethodSetup<string, int, double>.WithParameters setup =
					new(CreateRegistry(), "M", Match.AnyParameters(), "p1", "p2", "p3");

				bool result = setup.Matches("a", 1, 2.5);

				await That(result).IsTrue();
			}

			[Test]
			public async Task MatchesInteraction_WithNonMethodInvocationOfT1T2T3_ShouldReturnFalse()
			{
				VoidMethodSetup<string, int, double>.WithParameters setup =
					new(CreateRegistry(), "M", Match.AnyParameters(), "p1", "p2", "p3");

				bool result = ((IVerifiableMethodSetup)setup).Matches(new MethodInvocation("M"));

				await That(result).IsFalse();
			}

			[Test]
			public async Task ToString_WithAnyParameters_ShouldReturnMethodSignature()
			{
				VoidMethodSetup<string, long, int>.WithParameters setup = new(new MockRegistry(MockBehavior.Default, new MockInteractions(0)), "Foo", Match.AnyParameters(), "p1", "p2", "p3");

				string result = setup.ToString();

				await That(result).IsEqualTo("void Foo(Match.AnyParameters())");
			}

			[Test]
			public async Task ToString_ShouldReturnMethodSignature()
			{
				VoidMethodSetup<string, long, int>.WithParameterCollection setup = new(new MockRegistry(MockBehavior.Default, new MockInteractions(0)), "Foo",
					(IParameterMatch<string>)It.IsAny<string>(),
					(IParameterMatch<long>)It.IsAny<long>(),
					(IParameterMatch<int>)It.IsAny<int>());

				string result = setup.ToString();

				await That(result).IsEqualTo("void Foo(It.IsAny<string>(), It.IsAny<long>(), It.IsAny<int>())");
			}
		}

		public sealed class FourParametersTests
		{
			[Test]
			public async Task Matches_WithINamedParametersMatch_ShouldForwardAllNamedParameterValues()
			{
				RecordingNamedParametersMatch matcher = new(true);
				VoidMethodSetup<string, int, double, bool>.WithParameters setup =
					new(CreateRegistry(), "M", matcher, "p1", "p2", "p3", "p4");

				bool result = setup.Matches("a", 1, 2.5, true);

				await That(result).IsTrue();
				await That(matcher.Received).HasCount(1);
				await That(matcher.Received[0]).IsEqualTo(new[]
				{
					("p1", "a"), ("p2", 1), ("p3", 2.5), ("p4", (object?)true),
				});
			}

			[Test]
			public async Task Matches_WithIParametersMatch_ShouldForwardAllParameterValues()
			{
				RecordingParametersMatch matcher = new(true);
				VoidMethodSetup<string, int, double, bool>.WithParameters setup =
					new(CreateRegistry(), "M", matcher, "p1", "p2", "p3", "p4");

				bool result = setup.Matches("a", 1, 2.5, true);

				await That(result).IsTrue();
				await That(matcher.Received).HasCount(1);
				await That(matcher.Received[0]).IsEqualTo(new object?[]
				{
					"a", 1, 2.5, true,
				});
			}

			[Test]
			public async Task Matches_WithUnknownIParameters_ShouldReturnTrue()
			{
				VoidMethodSetup<string, int, double, bool>.WithParameters setup =
					new(CreateRegistry(), "M", Match.AnyParameters(), "p1", "p2", "p3", "p4");

				bool result = setup.Matches("a", 1, 2.5, true);

				await That(result).IsTrue();
			}

			[Test]
			public async Task MatchesInteraction_WithNonMethodInvocationOfT1T2T3T4_ShouldReturnFalse()
			{
				VoidMethodSetup<string, int, double, bool>.WithParameters setup =
					new(CreateRegistry(), "M", Match.AnyParameters(), "p1", "p2", "p3", "p4");

				bool result = ((IVerifiableMethodSetup)setup).Matches(new MethodInvocation("M"));

				await That(result).IsFalse();
			}

			[Test]
			public async Task ToString_WithAnyParameters_ShouldReturnMethodSignature()
			{
				VoidMethodSetup<string, long, int, int>.WithParameters setup = new(new MockRegistry(MockBehavior.Default, new MockInteractions(0)), "Foo", Match.AnyParameters(), "p1", "p2", "p3", "p4");

				string result = setup.ToString();

				await That(result).IsEqualTo("void Foo(Match.AnyParameters())");
			}

			[Test]
			public async Task ToString_ShouldReturnMethodSignature()
			{
				VoidMethodSetup<string, long, int, int>.WithParameterCollection setup = new(new MockRegistry(MockBehavior.Default, new MockInteractions(0)), "Foo",
					(IParameterMatch<string>)It.IsAny<string>(),
					(IParameterMatch<long>)It.IsAny<long>(),
					(IParameterMatch<int>)It.IsAny<int>(),
					(IParameterMatch<int>)It.IsAny<int>());

				string result = setup.ToString();

				await That(result)
					.IsEqualTo(
						"void Foo(It.IsAny<string>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())");
			}
		}
	}
}
