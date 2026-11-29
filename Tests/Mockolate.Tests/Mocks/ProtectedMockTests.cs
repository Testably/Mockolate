namespace Mockolate.Tests.Mocks;

public sealed partial class ProtectedMockTests
{
	[Test]
	public async Task Event_ShouldSupportRaisingAndVerification()
	{
		int callCount = 0;
		ChocolateRecipe sut = ChocolateRecipe.CreateMock();
		ChocolateRecipe.RecipeChangedHandler handler = (_, _) => callCount++;

		sut.RegisterChanged(handler);
		sut.Mock.RaiseProtected.Changed(this, EventArgs.Empty);

		await That(sut.Mock.VerifyProtected.Changed.Subscribed()).Once();
		await That(sut.Mock.VerifyProtected.Changed.Unsubscribed()).Never();
		sut.UnregisterChanged(handler);
		await That(sut.Mock.VerifyProtected.Changed.Unsubscribed()).Once();
		await That(callCount).IsEqualTo(1);
	}

	[Test]
	public async Task Method_ShouldSupportSetupAndVerification()
	{
		ChocolateRecipe sut = ChocolateRecipe.CreateMock();

		sut.Mock.SetupProtected.Prepare(It.IsAny<string>())
			.Returns(v => $"Hello, {v}!");

		string result = sut.InvokePrepare("foo");

		await That(sut.Mock.VerifyProtected.Prepare(It.Is("foo"))).Once();
		await That(result).IsEqualTo("Hello, foo!");
	}

	[Test]
	public async Task Property_ShouldSupportSetupAndVerification()
	{
		ChocolateRecipe sut = ChocolateRecipe.CreateMock();

		sut.Mock.SetupProtected.SecretIngredients.InitializeWith(42);

		int result = sut.GetSecretIngredients();

		await That(sut.Mock.VerifyProtected.SecretIngredients.Got()).Once();
		await That(result).IsEqualTo(42);
	}

	[Test]
	public async Task IndexerGetter_ShouldSupportSetupAndVerification()
	{
		int callCount = 0;
		ChocolateRecipe sut = ChocolateRecipe.CreateMock();

		sut.Mock.SetupProtected[It.IsAny<int>()].InitializeWith(42).OnGet.Do(() => callCount++);

		int result = sut.GetStep(3);

		await That(sut.Mock.VerifyProtected[It.Is(3)].Got()).Once();
		await That(result).IsEqualTo(42);
		await That(callCount).IsEqualTo(1);
	}

	[Test]
	public async Task IndexerSetter_ShouldSupportSetupAndVerification()
	{
		int callCount = 0;
		ChocolateRecipe sut = ChocolateRecipe.CreateMock();

		sut.Mock.SetupProtected[It.IsAny<int>()].OnSet.Do(() => callCount++);

		sut.SetStep(3, 4);

		await That(sut.Mock.VerifyProtected[It.Is(3)].Set(It.Is(4))).Once();
		await That(sut.GetStep(3)).IsEqualTo(4);
		await That(callCount).IsEqualTo(1);
	}

	[Test]
	public async Task WithOnlyProtectedVirtualMembers_ShouldUseTheBaseImplementationUntilSetUp()
	{
		OnlyProtectedVirtualMembersService sut = OnlyProtectedVirtualMembersService.CreateMock();

		bool result1 = sut.DoValidate(-1);

		sut.Mock.SetupProtected.Validate(It.IsAny<int>()).Returns(true);

		bool result2 = sut.DoValidate(-1);

		await That(result1).IsFalse();
		await That(result2).IsTrue();
	}

	[Test]
	public async Task Create_WithSetups_ShouldSupportProtectedMembers()
	{
		ChocolateRecipe sut = ChocolateRecipe.CreateMock(setup => setup.Protected.SecretIngredients.InitializeWith(42));

		int result = sut.GetSecretIngredients();

		await That(sut.Mock.VerifyProtected.SecretIngredients.Got()).Once();
		await That(result).IsEqualTo(42);
	}

	public abstract class OnlyProtectedVirtualMembersService
	{
		public bool DoValidate(int value)
			=> Validate(value);

		protected virtual bool Validate(int value)
			=> value > 0;
	}

#pragma warning disable CS0067 // Event is never used
#pragma warning disable CA1070 // Do not declare event fields as virtual
	public abstract class ChocolateRecipe
	{
		public delegate void RecipeChangedHandler(object? sender, EventArgs e);

		protected virtual int SecretIngredients { get; set; }

		protected abstract int this[int step] { get; set; }

		protected virtual event RecipeChangedHandler? Changed;
		protected abstract string Prepare(string ingredient);

		public int GetSecretIngredients()
			=> SecretIngredients;

		public int GetStep(int step)
			=> this[step];

		public void SetStep(int step, int value)
			=> this[step] = value;

		public string InvokePrepare(string ingredient)
			=> Prepare(ingredient);

		public void RegisterChanged(RecipeChangedHandler callback)
			=> Changed += callback;

		public void UnregisterChanged(RecipeChangedHandler callback)
			=> Changed -= callback;
	}
#pragma warning restore CA1070 // Do not declare event fields as virtual
#pragma warning restore CS0067 // Event is never used
}
