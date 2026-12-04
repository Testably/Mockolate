---
description: Set up, raise and verify protected virtual members of class mocks and non-public members of interface mocks.
---

# Protected members

Class mocks can also set up and verify protected virtual and abstract members. They work like public members, but are
reached through `Mock.SetupProtected`, `Mock.RaiseProtected` and `Mock.VerifyProtected`:

```csharp
public abstract class ChocolateDispenser
{
    protected virtual bool DispenseInternal(string type, int amount) => true;
    protected virtual int InternalStock { get; set; }
    protected virtual int this[int slot] { get => 0; set { } }
}

ChocolateDispenser dispenser = ChocolateDispenser.CreateMock();
```

## Setup

```csharp
// Set up a protected method
dispenser.Mock.SetupProtected.DispenseInternal("Dark", It.IsAny<int>())
    .Returns(true);

// Set up a protected property
dispenser.Mock.SetupProtected.InternalStock.InitializeWith(100);
```

All setup options of [methods](../05-setup/01-methods.md), [properties](../05-setup/02-properties.md) and
[indexers](../05-setup/03-indexers.md) are available.

## Verification

```csharp
// A protected method was called
dispenser.Mock.VerifyProtected.DispenseInternal("Dark", It.IsAny<int>()).Once();

// A protected property was read and set
dispenser.Mock.VerifyProtected.InternalStock.Got().AtLeastOnce();
dispenser.Mock.VerifyProtected.InternalStock.Set(100).Once();

// A protected indexer was read and set
dispenser.Mock.VerifyProtected[0].Got().Once();
dispenser.Mock.VerifyProtected[0].Set(42).Once();
```

All [verification options](../07-verify-interactions.md) work the same as for public members.

## Generic methods for any type argument

`Mock.SetupProtectedGeneric` and `Mock.VerifyProtectedGeneric` set up and verify protected generic methods for any type argument, like `SetupGeneric` and `VerifyGeneric` do for public ones (see [Generic methods](../06-parameter-matching.md#generic-methods)):

```csharp
public abstract class ChocolateRecipe
{
    protected virtual void AddIngredient<T>(T ingredient) { }
}

ChocolateRecipe recipe = ChocolateRecipe.CreateMock();
recipe.Mock.SetupProtectedGeneric.AddIngredient(It.IsAny<string>()).Throws<InvalidOperationException>();

await That(recipe.Mock.VerifyProtectedGeneric.AddIngredient(Match.AnyParameters())).Never();
```

## Non-public interface members

Interfaces can declare `protected`, `protected internal`, `private protected` and `internal` members. A class can implement such a member only explicitly, so the mock implements the abstract ones explicitly. Members that are `protected`, `protected internal` or `private protected` are set up, raised and verified through `Mock.SetupProtected`, `Mock.RaiseProtected` and `Mock.VerifyProtected`, `internal` members through `Mock.Setup` and `Mock.Verify`, and static abstract members through `Mock.SetupStatic` and `Mock.VerifyStatic`:

```csharp
public interface IChocolateDispenser
{
    protected int Stock(string type);

    sealed bool CanDispense(string type, int amount) => Stock(type) >= amount;
}

[Test]
public async Task CanDispense_ShouldCheckTheStock()
{
    IChocolateDispenser dispenser = IChocolateDispenser.CreateMock();
    dispenser.Mock.SetupProtected.Stock("Dark").Returns(5);

    bool canDispense = dispenser.CanDispense("Dark", 3);

    await That(canDispense).IsTrue();
    await That(dispenser.Mock.VerifyProtected.Stock("Dark")).Once();
}
```

A non-public member with a default implementation keeps it, because the explicit implementation of the mock could not call the default implementation. When a derived interface declares the member abstract again, or the interface inherits two default implementations of which neither is more specific, there is none to keep, and the mock implements the member like an abstract one (see [Interface members with a default implementation](../03-create-mocks.md)). An abstract `internal` or `private protected` member of an interface from another assembly cannot be implemented unless that assembly grants your test assembly `InternalsVisibleTo`, so [Mockolate0002](../10-analyzers.md#mockolate0002) reports the interface.
