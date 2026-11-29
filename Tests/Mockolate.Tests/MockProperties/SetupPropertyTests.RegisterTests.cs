using Mockolate.Exceptions;

namespace Mockolate.Tests.MockProperties;

public sealed partial class SetupPropertyTests
{
	public sealed class RegisterTests
	{
		[Test]
		public async Task WithThrowWhenNotSetup_WhenNotRegistered_ShouldThrowMockNotSetupException()
		{
			IPropertyService mock = IPropertyService.CreateMock(MockBehavior.Default.ThrowingWhenNotSetup());

			void Act()
			{
				mock.Label = "1";
			}

			await That(Act).Throws<MockNotSetupException>()
				.WithMessage(
					"The property 'global::Mockolate.Tests.MockProperties.SetupPropertyTests.IPropertyService.Label' was accessed without prior setup.");
		}

		[Test]
		public async Task WithThrowWhenNotSetup_WhenRegistered_ShouldStoreValuesWithoutThrowing()
		{
			IPropertyService sut = IPropertyService.CreateMock(MockBehavior.Default.ThrowingWhenNotSetup());

			sut.Mock.Setup.Label.Register();

			string? initialResult = sut.Label;
			sut.Label = "foo";
			string? otherResult = sut.Label;

			await That(initialResult).IsEmpty();
			await That(otherResult).IsEqualTo("foo");
		}
	}
}
