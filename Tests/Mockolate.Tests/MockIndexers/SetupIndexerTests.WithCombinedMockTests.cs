namespace Mockolate.Tests.MockIndexers;

public sealed partial class SetupIndexerTests
{
	public sealed class WithCombinedMockTests
	{
		[Test]
		public async Task WithDistinctReturnTypesAndSameKeyTypes_ShouldNotCollide()
		{
			IDarkChocolateIndexer sut = IDarkChocolateIndexer.CreateMock().Implementing<IMilkChocolateIndexer>().Implementing<IWhiteChocolateIndexer>();
			IMilkChocolateIndexer milkView = (IMilkChocolateIndexer)sut;
			IWhiteChocolateIndexer whiteView = (IWhiteChocolateIndexer)sut;

			sut[1] = "foo";
			milkView[1] = 42;
			whiteView[1] = 43;

			await That(sut[1]).IsEqualTo("foo");
			await That(milkView[1]).IsEqualTo(42);
			await That(whiteView[1]).IsEqualTo(43);
		}

		[Test]
		public async Task WithVirtualClassIndexerAndExplicitInterfaceIndexerOfSameSignature_ShouldNotCollide()
		{
			BaseWithVirtualIndexer sut = BaseWithVirtualIndexer.CreateMock().Implementing<IExplicitIndexer>();
			IExplicitIndexer explicitView = (IExplicitIndexer)sut;

			sut[1] = 100;
			explicitView[1] = 200;

			await That(sut[1]).IsEqualTo(100);
			await That(explicitView[1]).IsEqualTo(200);
		}

		public class BaseWithVirtualIndexer
		{
			public virtual int this[int x]
			{
				get => 0;
				set { }
			}
		}

		public interface IExplicitIndexer
		{
			int this[int x] { get; set; }
		}

		public interface IDarkChocolateIndexer
		{
			string this[int x] { get; set; }
		}

		public interface IMilkChocolateIndexer
		{
			int this[int x] { get; set; }
		}

		public interface IWhiteChocolateIndexer
		{
			int this[int x] { get; set; }
		}
	}
}
