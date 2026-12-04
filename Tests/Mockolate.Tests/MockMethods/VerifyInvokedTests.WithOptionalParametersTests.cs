using Mockolate.Exceptions;
using Mockolate.Tests.GeneratorCoverage;
using Mockolate.Verify;

namespace Mockolate.Tests.MockMethods;

public sealed partial class VerifyInvokedTests
{
	public sealed class WithOptionalParametersTests
	{
		[Test]
		public async Task WithExplicitNull_ShouldCountTheDeclaredDefault()
		{
			IOptionalMethodParameters sut = IOptionalMethodParameters.CreateMock();
			sut.Count(1, 0);
			sut.Count(1);
			sut.Name(1, null);
			sut.Name(1);
			sut.NullableCount(1, null);
			sut.NullableCount(1);

			await That(sut.Mock.Verify.Count(It.IsAny<int>(), null)).Once()
				.Because("an explicit null for an optional parameter stands for its declared default, as a left-out argument");
			await That(sut.Mock.Verify.Name(It.IsAny<int>(), null)).Once();
			await That(sut.Mock.Verify.NullableCount(It.IsAny<int>(), null)).Once();
		}

		[Test]
		public async Task WithNullValueNextToValues_ShouldCountTheDeclaredDefault()
		{
			IOptionalMethodParameters sut = IOptionalMethodParameters.CreateMock();
			sut.Name(1, null);
			sut.Name(1);
			sut.Name(1);
			string? name = null;

			await That(sut.Mock.Verify.Name(1, name)).Twice();
			await That(sut.Mock.Verify.Name(1, null)).Twice();
		}

		[Test]
		public async Task WithIsNullMatcher_ShouldCountNull()
		{
			IOptionalMethodParameters sut = IOptionalMethodParameters.CreateMock();
			sut.Name(1, null);
			sut.Name(1);
			sut.Name(1);

			await That(sut.Mock.Verify.Name(It.IsAny<int>(), It.IsNull<string?>())).Once();
		}

		[Test]
		public async Task WithExplicitNull_WhenFailing_ShouldShowTheDeclaredDefault()
		{
			IOptionalMethodParameters sut = IOptionalMethodParameters.CreateMock();

			void Act()
				=> sut.Mock.Verify.Name(It.IsAny<int>(), null).Once();

			await That(Act).Throws<MockVerificationException>()
				.WithMessage("Expected that mock invoked method Name(It.IsAny<int>(), \"x\") exactly once, but it never did.");
		}

		[Test]
		public async Task WithOmittedParameter_ShouldOnlyCountTheDeclaredDefault()
		{
			IOptionalMethodParameters sut = IOptionalMethodParameters.CreateMock();
			sut.Count(1);
			sut.Count(1, 6);

			await That(sut.Mock.Verify.Count(It.IsAny<int>())).Once();
			await That(sut.Mock.Verify.Count(1)).Once();
			await That(sut.Mock.Verify.Count(1).AnyParameters()).Twice();
		}

		[Test]
		public async Task WithOmittedParameter_WhenFailing_ShouldShowTheDeclaredDefault()
		{
			IOptionalMethodParameters sut = IOptionalMethodParameters.CreateMock();

			void Act()
				=> sut.Mock.Verify.Name(It.IsAny<int>()).Once();

			await That(Act).Throws<MockVerificationException>()
				.WithMessage("Expected that mock invoked method Name(It.IsAny<int>(), \"x\") exactly once, but it never did.");
		}

		[Test]
		public async Task AllOptional_WithoutArgumentsOrWithNull_ShouldCountTheDeclaredDefault()
		{
			IOptionalMethodParameters sut = IOptionalMethodParameters.CreateMock();
			sut.AllOptional();
			sut.AllOptional(0);

			await That(sut.Mock.Verify.AllOptional()).Once();
			await That(sut.Mock.Verify.AllOptional(null)).Once();
		}

		[Test]
		public async Task Generic_WithExplicitNullOrOmittedParameter_ShouldCountTheDeclaredDefault()
		{
			IOptionalMethodParameters sut = IOptionalMethodParameters.CreateMock();
			sut.Generic("a", 0);
			sut.Generic("a");
			sut.Generic("a");

			await That(sut.Mock.Verify.Generic<string>(It.IsAny<string>(), null)).Twice();
			await That(sut.Mock.Verify.Generic<string>(It.IsAny<string>())).Twice();
			await That(sut.Mock.VerifyGeneric.Generic(It.IsAny<string>(), null)).Twice();
		}

		[Test]
		public async Task Six_WithExplicitNullOrOmittedParameter_ShouldCountTheDeclaredDefault()
		{
			IOptionalMethodParameters sut = IOptionalMethodParameters.CreateMock();
			sut.Six(1, 2, 3, 4, 5, null);
			sut.Six(1, 2, 3, 4, 5);
			sut.Six(1, 2, 3, 4, 5);

			await That(sut.Mock.Verify.Six(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(),
				It.IsAny<int>(), null)).Twice();
			await That(sut.Mock.Verify.Six(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(),
				It.IsAny<int>())).Twice();
			await That(sut.Mock.Verify.Six(1, 2, 3, 4, 5)).Twice();
		}

		[Test]
		public async Task Delegate_WithExplicitNullOrOmittedParameter_ShouldCountTheDeclaredDefault()
		{
			OptionalParametersDelegate sut = OptionalParametersDelegate.CreateMock();
			sut(1, null);
			sut(1);
			sut(1);

			await That(sut.Mock.Verify(It.IsAny<int>(), null)).Twice();
			await That(sut.Mock.Verify(It.IsAny<int>())).Twice();
		}

		[Test]
		public async Task SiblingOverload_WithExplicitNull_ShouldCountTheDeclaredDefault()
		{
			IOptionalMethodParameters sut = IOptionalMethodParameters.CreateMock();
			sut.WithSibling(1, 5);
			sut.WithSibling(1, 0);

			await That(sut.Mock.Verify.WithSibling(It.IsAny<int>(), null)).Once();
			await That(sut.Mock.Verify.WithSibling(It.IsAny<int>(), 0)).Once();
		}

		[Test]
		public async Task Indexer_WithExplicitNullKey_ShouldCountTheDeclaredDefault()
		{
			IOptionalMethodParameters sut = IOptionalMethodParameters.CreateMock();
			_ = sut[1];
			_ = sut[1, 0];
			sut[1, 5] = 2;
			_ = sut["a", null];
			_ = sut["a"];

			await That(sut.Mock.Verify[It.IsAny<int>(), null].Got()).Once();
			await That(sut.Mock.Verify[It.IsAny<int>(), null].Set(It.IsAny<int>())).Once();
			await That(sut.Mock.Verify[It.IsAny<string>(), null, null].Got()).Once();
			await That(sut.Mock.Verify[It.IsAny<string>(), It.IsNull<string?>(), It.IsAny<int>()].Got()).Once();
		}

		[Test]
		public async Task Indexer_WithExplicitNullKey_WhenFailing_ShouldShowTheDeclaredDefault()
		{
			IOptionalMethodParameters sut = IOptionalMethodParameters.CreateMock();

			void Act()
				=> sut.Mock.Verify[It.IsAny<int>(), null].Got().Once();

			await That(Act).Throws<MockVerificationException>()
				.WithMessage("Expected that mock got indexer [It.IsAny<int>(), 5] exactly once, but it never did.");
		}
	}
}
