using System;
using Mockolate.Tests.GeneratorCoverage;

namespace Mockolate.Tests.GeneratorShapes;

#pragma warning disable Mockolate0003 // Ref-struct usage is not supported on this compilation
public sealed partial class RefStructRefReturnTests
{
	private const string Reason = "*methods returning a ref struct by reference are not supported*";

	[Test]
	public async Task WithInterface_ShouldThrowNotSupported()
	{
		IRefStructRefReturns sut = IRefStructRefReturns.CreateMock();

		void Act() => _ = sut.GetSpan();

		await That(Act).Throws<NotSupportedException>().WithMessage(Reason).AsWildcard();
	}

	[Test]
	public async Task WithInterface_WhenReturningARefReadonly_ShouldThrowNotSupported()
	{
		IRefStructRefReturns sut = IRefStructRefReturns.CreateMock();

		void Act() => _ = sut.PeekSpan();

		await That(Act).Throws<NotSupportedException>().WithMessage(Reason).AsWildcard();
	}

	[Test]
	public async Task WithInterface_WhenTheSpanUsesAMethodTypeParameter_ShouldThrowNotSupported()
	{
		IRefStructRefReturns sut = IRefStructRefReturns.CreateMock();

		void ActGet() => _ = sut.GetSpan<string>();
		void ActPeek() => _ = sut.PeekSpan<int>(1);

		await That(ActGet).Throws<NotSupportedException>().WithMessage(Reason).AsWildcard();
		await That(ActPeek).Throws<NotSupportedException>().WithMessage(Reason).AsWildcard();
	}

	[Test]
	public async Task WithInterface_WhenTheMethodHasSpanParameters_ShouldThrowNotSupported()
	{
		IRefStructRefReturns sut = IRefStructRefReturns.CreateMock();

		void Act()
		{
			Span<int> first = new([1,]);
			Span<int> second = new([2,]);
			_ = sut.Select(ref first, ref second);
		}

		await That(Act).Throws<NotSupportedException>().WithMessage(Reason).AsWildcard();
	}

	[Test]
	public async Task WithInterface_ShouldStillSetUpAndVerifyTheOtherMembers()
	{
		IRefStructRefReturns sut = IRefStructRefReturns.CreateMock();
		sut.Mock.Setup.GetCount().Returns(3);

		int result = sut.GetCount();

		await That(result).IsEqualTo(3);
		await That(sut.Mock.Verify.GetCount()).Once();
	}

	[Test]
	public async Task WithClass_WhenAbstract_ShouldThrowNotSupported()
	{
		RefStructRefReturnsBase sut = RefStructRefReturnsBase.CreateMock();

		void ActPublic() => _ = sut.GetSpan();
		void ActProtected() => _ = sut.CallPeekSpan<int>();

		await That(ActPublic).Throws<NotSupportedException>().WithMessage(Reason).AsWildcard();
		await That(ActProtected).Throws<NotSupportedException>().WithMessage(Reason).AsWildcard();
	}

	[Test]
	public async Task WithClass_WhenVirtual_ShouldThrowNotSupported()
	{
		RefStructRefReturnsBase sut = RefStructRefReturnsBase.CreateMock();

		void Act()
		{
			Span<int> span = new([1,]);
			_ = sut.Select(ref span);
		}

		void ActGeneric()
		{
			Span<string> span = new(["a",]);
			_ = sut.Select(ref span);
		}

		await That(Act).Throws<NotSupportedException>().WithMessage(Reason).AsWildcard()
			.Because("the mock does not forward a by-ref return to the base class");
		await That(ActGeneric).Throws<NotSupportedException>().WithMessage(Reason).AsWildcard();
	}

	[Test]
	public async Task WithClass_ShouldStillSetUpAndVerifyTheOtherMembers()
	{
		RefStructRefReturnsBase sut = RefStructRefReturnsBase.CreateMock();
		sut.Mock.Setup.GetCount().Returns(3);

		int result = sut.GetCount();

		await That(result).IsEqualTo(3);
		await That(sut.Mock.Verify.GetCount()).Once();
	}

	[Test]
	public async Task WithDelegate_ShouldThrowNotSupported()
	{
		RefStructRefReturnDelegate sut = RefStructRefReturnDelegate.CreateMock();

		void Act() => _ = sut();

		await That(Act).Throws<NotSupportedException>().WithMessage(Reason).AsWildcard();
	}

	[Test]
	public async Task WithGenericDelegate_ShouldThrowNotSupported()
	{
		RefStructRefReturnDelegate<string> sut = RefStructRefReturnDelegate<string>.CreateMock();

		void Act() => _ = sut(1);

		await That(Act).Throws<NotSupportedException>().WithMessage(Reason).AsWildcard();
	}
}
#pragma warning restore Mockolate0003
