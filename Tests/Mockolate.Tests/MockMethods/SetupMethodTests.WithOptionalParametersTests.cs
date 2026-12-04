using System.Collections.Generic;
using Mockolate.Tests.GeneratorCoverage;

namespace Mockolate.Tests.MockMethods;

public sealed partial class SetupMethodTests
{
	public sealed class WithOptionalParametersTests
	{
		[Test]
		public async Task WithExplicitNull_ShouldMatchTheDeclaredDefault()
		{
			IOptionalMethodParameters sut = IOptionalMethodParameters.CreateMock();
			sut.Mock.Setup.Count(It.IsAny<int>(), null).Returns(1);
			sut.Mock.Setup.Name(It.IsAny<int>(), null).Returns(2);
			sut.Mock.Setup.NullableCount(It.IsAny<int>(), null).Returns(3);

			int[] results =
			[
				sut.Count(1), sut.Count(1, 5), sut.Count(1, 0),
				sut.Name(1), sut.Name(1, "x"), sut.Name(1, null),
				sut.NullableCount(1), sut.NullableCount(1, 5), sut.NullableCount(1, null),
			];

			await That(results).IsEqualTo([1, 1, 0, 2, 2, 0, 3, 3, 0,])
				.Because("an explicit null for an optional parameter stands for its declared default, as a left-out argument");
		}

		[Test]
		public async Task WithNullValueNextToValues_ShouldMatchTheDeclaredDefault()
		{
			IOptionalMethodParameters sut = IOptionalMethodParameters.CreateMock();
			string? name = null;
			int? count = null;
			sut.Mock.Setup.Name(1, name).Returns(1);
			sut.Mock.Setup.NullableCount(1, count).Returns(2);

			int[] results = [sut.Name(1), sut.Name(1, null), sut.NullableCount(1), sut.NullableCount(1, null),];

			await That(results).IsEqualTo([1, 0, 2, 0,]);
		}

		[Test]
		public async Task WithExplicitNullForNullDefault_ShouldMatchNull()
		{
			IOptionalMethodParameters sut = IOptionalMethodParameters.CreateMock();
			sut.Mock.Setup.NullName(It.IsAny<int>(), null).Returns(1);

			int[] results = [sut.NullName(1), sut.NullName(1, null), sut.NullName(1, "y"),];

			await That(results).IsEqualTo([1, 1, 0,]);
		}

		[Test]
		public async Task WithIsNullMatcher_ShouldMatchNullInsteadOfTheDeclaredDefault()
		{
			IOptionalMethodParameters sut = IOptionalMethodParameters.CreateMock();
			sut.Mock.Setup.Name(It.IsAny<int>(), It.IsNull<string?>()).Returns(1);
			sut.Mock.Setup.NullableCount(It.IsAny<int>(), It.IsNull<int?>()).Returns(2);

			int[] results = [sut.Name(1, null), sut.Name(1), sut.NullableCount(1, null), sut.NullableCount(1),];

			await That(results).IsEqualTo([1, 0, 2, 0,]);
		}

		[Test]
		public async Task WithOmittedParameter_ShouldOnlyMatchTheDeclaredDefault()
		{
			IOptionalMethodParameters sut = IOptionalMethodParameters.CreateMock();
			sut.Mock.Setup.Count(It.IsAny<int>()).Returns(1);
			sut.Mock.Setup.Name(It.IsAny<int>()).Returns(2);

			int[] results = [sut.Count(1), sut.Count(1, 0), sut.Name(1), sut.Name(1, null),];

			await That(results).IsEqualTo([1, 0, 2, 0,]);
		}

		[Test]
		public async Task WithOmittedParameterAfterValue_ShouldKeepAnyParameters()
		{
			IOptionalMethodParameters sut = IOptionalMethodParameters.CreateMock();
			sut.Mock.Setup.Count(2).AnyParameters().Returns(2);
			sut.Mock.Setup.Count(1).Returns(1);

			int[] results = [sut.Count(1), sut.Count(1, 0), sut.Count(3, 0),];

			await That(results).IsEqualTo([1, 2, 2,]);
		}

		[Test]
		public async Task AllOptional_WithoutArgumentsOrWithNull_ShouldMatchTheDeclaredDefault()
		{
			IOptionalMethodParameters sut = IOptionalMethodParameters.CreateMock();
			sut.Mock.Setup.AllOptional().Returns(1);
			sut.Mock.Setup.AllOptional(null).Returns(2);

			int[] results = [sut.AllOptional(), sut.AllOptional(0),];

			await That(results).IsEqualTo([2, 0,])
				.Because("a lone null for an optional parameter stands for its declared default, not for any parameters");
		}

		[Test]
		public async Task ObjectParameter_WithOmittedParameter_ShouldTreatMatchersAsMatchers()
		{
			IOptionalMethodParameters sut = IOptionalMethodParameters.CreateMock();
			sut.Mock.Setup.WithObject(It.IsAny<string>()).Returns(1);

			int[] results = [sut.WithObject("a"), sut.WithObject(1), sut.WithObject("a", 6),];

			await That(results).IsEqualTo([1, 0, 0,])
				.Because("a matcher for an object parameter must not bind to the overload that takes it as a value");
		}

		[Test]
		public async Task VoidMethod_WithExplicitNullOrOmittedParameter_ShouldMatchTheDeclaredDefault()
		{
			IOptionalMethodParameters sut = IOptionalMethodParameters.CreateMock();
			List<string> calls = [];
			sut.Mock.Setup.VoidMethod(It.IsAny<int>(), null).Do(() => calls.Add("null"));
			sut.Mock.Setup.VoidMethod(It.IsAny<int>()).Do(() => calls.Add("omitted"));

			sut.VoidMethod(1, 0);
			sut.VoidMethod(1);
			sut.VoidMethod(1, 6);

			await That(calls).IsEqualTo(["omitted",])
				.Because("the later setup for the same arguments wins");
		}

		[Test]
		public async Task Generic_WithExplicitNullOrOmittedParameter_ShouldMatchTheDeclaredDefault()
		{
			IOptionalMethodParameters sut = IOptionalMethodParameters.CreateMock();
			sut.Mock.Setup.Generic<string>(It.IsAny<string>(), null).Returns(1);

			int[] results = [sut.Generic("a", 0), sut.Generic("a"), sut.Generic("a", 6),];

			await That(results).IsEqualTo([0, 1, 0,]);
		}

		[Test]
		public async Task GenericForAnyTypeArgument_WithExplicitNull_ShouldMatchTheDeclaredDefault()
		{
			IOptionalMethodParameters sut = IOptionalMethodParameters.CreateMock();
			List<int> received = [];
			sut.Mock.SetupGeneric.Generic(It.IsAny<string>(), null).Do(() => received.Add(1));

			sut.Generic("a", 0);
			sut.Generic("a");

			await That(received).IsEqualTo([1,]);
		}

		[Test]
		public async Task Six_WithExplicitNullOrOmittedParameter_ShouldMatchTheDeclaredDefault()
		{
			IOptionalMethodParameters sut = IOptionalMethodParameters.CreateMock();
			sut.Mock.Setup.Six(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(),
				null).Returns(1);
			sut.Mock.Setup.Six(1, 2, 3, 4, 5).Returns(3);

			int[] results =
			[
				sut.Six(1, 2, 3, 4, 0, null), sut.Six(1, 2, 3, 4, 0), sut.Six(1, 2, 3, 4, 5), sut.Six(1, 2, 3, 4, 5, null),
			];

			await That(results).IsEqualTo([0, 1, 3, 0,]);
		}

		[Test]
		public async Task SeveralOptional_WithExplicitNull_ShouldMatchTheDeclaredDefaults()
		{
			IOptionalMethodParameters sut = IOptionalMethodParameters.CreateMock();
			sut.Mock.Setup.SeveralOptional(It.IsAny<int>(), null, null).Returns(1);

			int[] results =
			[
				sut.SeveralOptional(1), sut.SeveralOptional(1, 0), sut.SeveralOptional(1, 5, null),
			];

			await That(results).IsEqualTo([1, 0, 0,]);
		}

		[Test]
		public async Task Delegate_WithExplicitNullOrOmittedParameter_ShouldMatchTheDeclaredDefault()
		{
			OptionalParametersDelegate sut = OptionalParametersDelegate.CreateMock();
			sut.Mock.Setup(It.IsAny<int>(), null).Returns(1);

			int[] results = [sut(1, null), sut(1), sut(1, "x"), sut(1, "y"),];

			await That(results).IsEqualTo([0, 1, 1, 0,]);
		}

		[Test]
		public async Task SiblingOverload_WithExplicitNull_ShouldMatchTheDeclaredDefault()
		{
			IOptionalMethodParameters sut = IOptionalMethodParameters.CreateMock();
			sut.Mock.Setup.WithSibling(It.IsAny<int>(), null).Returns(1);

			int[] results = [sut.WithSibling(1, 5), sut.WithSibling(1, 0),];

			await That(results).IsEqualTo([1, 0,]);
		}

		[Test]
		public async Task Indexer_WithExplicitNullKey_ShouldMatchTheDeclaredDefault()
		{
			IOptionalMethodParameters sut = IOptionalMethodParameters.CreateMock();
			sut.Mock.Setup[It.IsAny<int>(), null].Returns(1);
			sut.Mock.Setup[It.IsAny<string>(), null, null].Returns("a");

			int[] results = [sut[1], sut[1, 5], sut[1, 0],];
			string[] texts = [sut["a"], sut["a", "dark", 1], sut["a", null, 1], sut["a", "dark", 0],];

			await That(results).IsEqualTo([1, 1, 0,]);
			await That(texts).IsEqualTo(["a", "a", "", "",]);
		}

		[Test]
		public async Task Indexer_WithNullValueKey_ShouldMatchTheDeclaredDefault()
		{
			IOptionalMethodParameters sut = IOptionalMethodParameters.CreateMock();
			string? flavor = null;
			sut.Mock.Setup["a", flavor, 1].Returns("a");

			string[] texts = [sut["a"], sut["a", null],];

			await That(texts).IsEqualTo(["a", "",]);
		}
	}
}
