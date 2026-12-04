using System.Linq;
using System.Threading.Tasks;
using Verifier = Mockolate.Analyzers.Tests.Verifiers.CSharpAnalyzerVerifier<Mockolate.Analyzers.MockDataSourceAnalyzer>;

namespace Mockolate.Analyzers.Tests;

public sealed partial class MockDataSourceAnalyzerTests
{
	private const string TypeArgumentReason =
		"a type argument or array element is obsolete, experimental, a ref struct, a pointer, nested in a generic type or an interface with static abstract members";

	private const string DataAttribute = """
	                                     [System.AttributeUsage(System.AttributeTargets.All)]
	                                     public class DataAttribute : System.Attribute, Mockolate.Internals.IMockDataSource;

	                                     public sealed class DerivedDataAttribute : DataAttribute;

	                                     [System.AttributeUsage(System.AttributeTargets.All)]
	                                     public sealed class OtherAttribute : System.Attribute;
	                                     """;

	private const string ValueProviders = """
	                                      [Mockolate.ProvidesValuesFor(typeof(int), typeof(long))]
	                                      public sealed class MaxAttribute : System.Attribute, Mockolate.IParameterValueProvider
	                                      {
	                                          public object? ProvideValue(Mockolate.ParameterValueContext context) => null;
	                                      }

	                                      [Mockolate.ProvidesValuesFor(typeof(string))]
	                                      public class NameAttribute : System.Attribute, Mockolate.IParameterValueProvider
	                                      {
	                                          public object? ProvideValue(Mockolate.ParameterValueContext context) => null;
	                                      }

	                                      public sealed class DerivedNameAttribute : NameAttribute;

	                                      public sealed class AnyAttribute : System.Attribute, Mockolate.IParameterValueProvider
	                                      {
	                                          public object? ProvideValue(Mockolate.ParameterValueContext context) => null;
	                                      }

	                                      public sealed class TypedAttribute : System.Attribute, Mockolate.IParameterValueProvider<int>
	                                      {
	                                          public int ProvideValue(Mockolate.ParameterValueContext context) => 1;
	                                      }

	                                      public sealed class TypedListsAttribute : System.Attribute, Mockolate.IParameterValueProvider<System.Collections.Generic.List<string>>
	                                      {
	                                          public System.Collections.Generic.List<string> ProvideValue(Mockolate.ParameterValueContext context) => [];
	                                      }

	                                      [Mockolate.ProvidesValuesFor(typeof(long))]
	                                      public sealed class TypedAndDeclaredAttribute : System.Attribute, Mockolate.IParameterValueProvider<int>
	                                      {
	                                          public int ProvideValue(Mockolate.ParameterValueContext context) => 1;
	                                      }

	                                      public sealed class TypedObjectAttribute : System.Attribute, Mockolate.IParameterValueProvider<object>
	                                      {
	                                          public object ProvideValue(Mockolate.ParameterValueContext context) => 1;
	                                      }

	                                      public sealed class TypedObjectsAttribute : System.Attribute, Mockolate.IParameterValueProvider<object?[]>
	                                      {
	                                          public object?[] ProvideValue(Mockolate.ParameterValueContext context) => [1,];
	                                      }

	                                      public sealed class TypedComparableAttribute : System.Attribute, Mockolate.IParameterValueProvider<System.IComparable>
	                                      {
	                                          public System.IComparable ProvideValue(Mockolate.ParameterValueContext context) => 1;
	                                      }

	                                      [Mockolate.ProvidesValuesFor(typeof(System.Collections.Generic.List<>))]
	                                      public sealed class TypedEnumerableAsListsAttribute : System.Attribute, Mockolate.IParameterValueProvider<System.Collections.IEnumerable>
	                                      {
	                                          public System.Collections.IEnumerable ProvideValue(Mockolate.ParameterValueContext context) => new System.Collections.Generic.List<int>();
	                                      }

	                                      [Mockolate.ProvidesValuesFor(typeof(System.Collections.Generic.List<>))]
	                                      public sealed class TypedNumbersAsListsAttribute : System.Attribute, Mockolate.IParameterValueProvider<System.Collections.Generic.IEnumerable<int>>
	                                      {
	                                          public System.Collections.Generic.IEnumerable<int> ProvideValue(Mockolate.ParameterValueContext context) => new System.Collections.Generic.List<int>();
	                                      }

	                                      public sealed class NotComparable;

	                                      [Mockolate.ProvidesValuesFor(typeof(int))]
	                                      public sealed class TypedObjectNarrowedAttribute : System.Attribute, Mockolate.IParameterValueProvider<object>
	                                      {
	                                          public object ProvideValue(Mockolate.ParameterValueContext context) => 1;
	                                      }

	                                      [Mockolate.ProvidesValuesFor(typeof(int[]))]
	                                      public sealed class NumbersAttribute : System.Attribute, Mockolate.IParameterValueProvider
	                                      {
	                                          public object? ProvideValue(Mockolate.ParameterValueContext context) => null;
	                                      }

	                                      [Mockolate.ProvidesValuesFor(typeof(System.Collections.Generic.List<>))]
	                                      public sealed class ListsAttribute : System.Attribute, Mockolate.IParameterValueProvider
	                                      {
	                                          public object? ProvideValue(Mockolate.ParameterValueContext context) => null;
	                                      }

	                                      [Mockolate.ProvidesValuesFor(typeof(System.Collections.Generic.KeyValuePair<,>))]
	                                      public sealed class PairsAttribute : System.Attribute, Mockolate.IParameterValueProvider
	                                      {
	                                          public object? ProvideValue(Mockolate.ParameterValueContext context) => null;
	                                      }

	                                      [Mockolate.ProvidesValuesFor]
	                                      public sealed class NoTypesAttribute : System.Attribute, Mockolate.IParameterValueProvider
	                                      {
	                                          public object? ProvideValue(Mockolate.ParameterValueContext context) => null;
	                                      }

	                                      [Mockolate.ProvidesValuesFor(null)]
	                                      public sealed class NullTypesAttribute : System.Attribute, Mockolate.IParameterValueProvider
	                                      {
	                                          public object? ProvideValue(Mockolate.ParameterValueContext context) => null;
	                                      }
	                                      """;

	/// <summary>
	///     Collections of their own type or of one of their base types or interfaces, like the <c>JToken</c> and
	///     <c>JArray</c> of Newtonsoft.Json or the <c>JsonNode</c> and <c>JsonArray</c> of System.Text.Json.
	/// </summary>
	private const string SelfCollections = """
	                                       public class Node : IEnumerable<Node>
	                                       {
	                                           public IEnumerator<Node> GetEnumerator() => null!;
	                                           System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => null!;
	                                       }

	                                       public sealed class NodeArray : Node;

	                                       public sealed class Bundle : Node, IEnumerable<KeyValuePair<string, Node>>
	                                       {
	                                           public new IEnumerator<KeyValuePair<string, Node>> GetEnumerator() => null!;
	                                       }

	                                       public abstract class Value;

	                                       public sealed class ValueArray : Value, IEnumerable<Value?>
	                                       {
	                                           public IEnumerator<Value?> GetEnumerator() => null!;
	                                           System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => null!;
	                                       }

	                                       public class Entry : List<string>;

	                                       public sealed class EntryList : Entry, IEnumerable<Entry>
	                                       {
	                                           public new IEnumerator<Entry> GetEnumerator() => null!;
	                                       }

	                                       public sealed class Disposables : List<System.IDisposable>, System.IDisposable
	                                       {
	                                           public void Dispose() { }
	                                       }

	                                       public interface IItem : IEnumerable<IItem>;

	                                       public sealed class Folder : IItem
	                                       {
	                                           public IEnumerator<IItem> GetEnumerator() => null!;
	                                           System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => null!;
	                                       }

	                                       public sealed class Tree<T> : IEnumerable<Tree<T>>
	                                       {
	                                           public IEnumerator<Tree<T>> GetEnumerator() => null!;
	                                           System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => null!;
	                                       }

	                                       public struct Cell : IEnumerable<Cell>
	                                       {
	                                           public IEnumerator<Cell> GetEnumerator() => null!;
	                                           System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => null!;
	                                       }
	                                       """;

	/// <summary>
	///     Declared in the source, because the referenced Mockolate assembly binds <c>typeof</c> arguments to another
	///     <c>System.Type</c> in the test compilation.
	/// </summary>
	private const string ValueProviderTypes = """
	                                          namespace Mockolate
	                                          {
	                                              public interface IParameterValueProvider
	                                              {
	                                                  object? ProvideValue(Mockolate.ParameterValueContext context);
	                                              }

	                                              public interface IParameterValueProvider<out T> : IParameterValueProvider
	                                              {
	                                                  new T ProvideValue(Mockolate.ParameterValueContext context);
	                                                  object? IParameterValueProvider.ProvideValue(Mockolate.ParameterValueContext context) => ProvideValue(context);
	                                              }

	                                              [System.AttributeUsage(System.AttributeTargets.Class)]
	                                              public sealed class ProvidesValuesForAttribute(params System.Type[]? types) : System.Attribute;
	                                          }
	                                          """;

	private const string Markers = """
	                               namespace Mockolate.Integrations
	                               {
	                                   public abstract class AsDefaultParameterAttribute : System.Attribute;
	                                   public abstract class NotSharedParameterAttribute : System.Attribute;
	                                   public sealed class AsDefaultAttribute(params System.Type[] types) : AsDefaultParameterAttribute;
	                                   public sealed class AsDefaultAttribute<T1> : AsDefaultParameterAttribute;
	                                   public sealed class AsDefaultAttribute<T1, T2> : AsDefaultParameterAttribute;
	                                   public sealed class NotSharedAttribute : NotSharedParameterAttribute;
	                                   public abstract class DeferredParameterAttribute : System.Attribute;
	                                   public sealed class DeferredAttribute : DeferredParameterAttribute;
	                                   public abstract class ValueFromParameterAttribute(string memberName) : System.Attribute;
	                                   public sealed class ValueFromAttribute(string memberName) : ValueFromParameterAttribute(memberName);
	                               }
	                               """;

	[Test]
	public async Task WhenParametersCanBeCreated_ShouldNotBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			$$"""
			  #nullable enable
			  namespace MyCode
			  {
			      public interface IDep { int Get(); }
			      public interface IProtectedDep { protected int Get(); int Count { get; protected set; } }
			      public abstract class AbstractDep { public abstract int Get(); }
			      public delegate int Callback(int value);
			      public class Svc(IDep dep, string name);
			      public record Rec(IDep Dep);
			      public struct Value;
			      public enum Kind { A, }

			      public class Tests
			      {
			          [Data]
			          public void Test(IDep a, AbstractDep b, Callback c, Svc d, Rec e, Value f, Kind g, string h,
			              int i, System.Type j, System.Collections.Generic.List<int> k, IDep[] l, IDep? m, IProtectedDep n) { }
			      }

			      {{DataAttribute}}
			  }
			  """
		);

	[Test]
	public async Task WhenParametersCannotBeCreated_ShouldBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			$$"""
			  #nullable enable
			  namespace MyCode
			  {
			      public interface IGen<T> { T Get(); }
			      public abstract record AbstractRecord;
			      public sealed class Generic<T>;
			      public class Ambiguous { public Ambiguous(int a) { } public Ambiguous(string b) { } }
			      [System.Obsolete("old")]
			      public class Old;
			      public class Outer<T> { public class Inner; }

			      public class Tests<TClass>
			      {
			          [Data]
			          private void Test<TMethod>(TMethod {|#0:a|}, IGen<TClass> {|#1:b|}, AbstractRecord {|#2:c|},
			              Generic<int> {|#3:d|}, Ambiguous {|#4:e|}, Hidden {|#5:f|}, Outer<int>.Inner {|#6:g|}) { }

			  #pragma warning disable CS0612
			          [Data]
			          private void Obsolete(Old {|#7:a|}) { }
			  #pragma warning restore CS0612

			          private interface Hidden { }
			      }

			      {{DataAttribute}}
			  }
			  """,
			Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(0)
				.WithArguments("a", "TMethod", "it is a type parameter"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(1)
				.WithArguments("b", "MyCode.IGen<TClass>", "its type arguments contain a type parameter"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(2)
				.WithArguments("c", "MyCode.AbstractRecord", "it cannot be mocked (type is a record)"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(3)
				.WithArguments("d", "MyCode.Generic<int>", "it is a generic class"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(4)
				.WithArguments("e", "MyCode.Ambiguous",
					"it has no single accessible constructor with the most parameters or marked with [ActivatorUtilitiesConstructor] that Mockolate can call"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(5)
				.WithArguments("f", "MyCode.Tests<TClass>.Hidden", "it is not accessible from the generated code"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(6)
				.WithArguments("g", "MyCode.Outer<int>.Inner", "it is nested in a generic type"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(7)
				.WithArguments("a", "MyCode.Old", "it is obsolete or experimental")
		);

	[Test]
	public async Task WhenEveryAttributeSuppliesTheValue_ShouldNotBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			"""
			#nullable enable
			namespace MyCode
			{
			    public sealed class Generic<T>;

			    public class Tests
			    {
			        [ArgsData(null)]
			        [ArgsData(null, null)]
			        public void Test(Generic<int>? a, Generic<int>? {|#0:b|}) { }
			    }

			    [System.AttributeUsage(System.AttributeTargets.Method, AllowMultiple = true)]
			    public sealed class ArgsDataAttribute : System.Attribute, Mockolate.Internals.IMockDataSource
			    {
			        public ArgsDataAttribute(params object?[]? arguments) { }
			    }
			}
			""",
			Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(0)
				.WithArguments("b", "MyCode.Generic<int>?", "it is a generic class")
		);

	[Test]
	[Arguments("[ArgsData(new object[] { null, null, })]", 2)]
	[Arguments("[ArgsData][ArgsData(null)]", 0)]
	[Arguments("[OtherData(true)]", 0)]
	[Arguments("[ArgsData(null)][OtherData(true)]", 0)]
	[Arguments("[MixedData(true, null, null)]", 0)]
	[Arguments("[TagsData(\"a\", \"b\")]", 0)]
	[Arguments("[ArgsData(new[] { \"a\", \"b\", })]", 2)]
	[Arguments("[ArgsData(new object[] { new[] { \"a\", \"b\", }, })]", 1)]
	[Arguments("[ArgsData(new int[] { 1, 2, })]", 1)]
	[Arguments("[ArrayData(new object[] { null, null, })]", 0)]
	public async Task WhenAttributesSupplySomeValues_ShouldOnlyFlagTheOthers(string attributes, int supplied)
	{
		string[] names = ["a", "b", "c",];
		await Verifier.VerifyAnalyzerAsync(
			$$"""
			  #nullable enable
			  namespace MyCode
			  {
			      public sealed class Generic<T>;

			      public class Tests
			      {
			          {{attributes}}
			          public void Test({{string.Join(", ", names.Select((name, index) => index < supplied ? $"Generic<int>? {name}" : $"Generic<int>? {{|#{index}:{name}|}}"))}}) { }
			      }

			      [System.AttributeUsage(System.AttributeTargets.Method, AllowMultiple = true)]
			      public sealed class ArgsDataAttribute : System.Attribute, Mockolate.Internals.IMockDataSource
			      {
			          public ArgsDataAttribute(params object?[]? arguments) { }
			      }

			      [System.AttributeUsage(System.AttributeTargets.Method, AllowMultiple = true)]
			      public sealed class OtherDataAttribute : System.Attribute, Mockolate.Internals.IMockDataSource
			      {
			          public OtherDataAttribute(bool strict) { }
			      }

			      [System.AttributeUsage(System.AttributeTargets.Method, AllowMultiple = true)]
			      public sealed class MixedDataAttribute : System.Attribute, Mockolate.Internals.IMockDataSource
			      {
			          public MixedDataAttribute(bool strict, params object?[]? arguments) { }
			      }

			      [System.AttributeUsage(System.AttributeTargets.Method, AllowMultiple = true)]
			      public sealed class TagsDataAttribute : System.Attribute, Mockolate.Internals.IMockDataSource
			      {
			          public TagsDataAttribute(params string[] tags) { }
			      }

			      [System.AttributeUsage(System.AttributeTargets.Method, AllowMultiple = true)]
			      public sealed class ArrayDataAttribute : System.Attribute, Mockolate.Internals.IMockDataSource
			      {
			          public ArrayDataAttribute(object?[]? arguments) { }
			      }
			  }
			  """,
			names.Select((name, index) => (name, index)).Where(parameter => parameter.index >= supplied)
				.Select(parameter => Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule)
					.WithLocation(parameter.index).WithArguments(parameter.name, "MyCode.Generic<int>?", "it is a generic class"))
				.ToArray());
	}

	[Test]
	public async Task WhenTypeIsNotAccessible_ShouldBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			$$"""
			  namespace MyCode
			  {
			      public class Tests
			      {
			          [Data]
			          private void Test(Hidden {|#0:a|}) { }

			          private interface Hidden { }
			      }

			      {{DataAttribute}}
			  }
			  """,
			Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(0)
				.WithArguments("a", "MyCode.Tests.Hidden", "it is not accessible from the generated code")
		);

	[Test]
	public async Task WhenAttributeIsOnConstructorTypeOrDerived_ShouldBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			$$"""
			  namespace MyCode
			  {
			      public abstract record AbstractRecord;

			      public class ConstructorTests
			      {
			          [Data]
			          public ConstructorTests(AbstractRecord {|#0:a|}) { }
			      }

			      [Data]
			      public class TypeTests(AbstractRecord {|#1:b|});

			      public class DerivedTests
			      {
			          [DerivedData]
			          public void Test(AbstractRecord {|#2:c|}) { }
			      }

			      {{DataAttribute}}
			  }
			  """,
			Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(0)
				.WithArguments("a", "MyCode.AbstractRecord", "it cannot be mocked (type is a record)"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(1)
				.WithArguments("b", "MyCode.AbstractRecord", "it cannot be mocked (type is a record)"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(2)
				.WithArguments("c", "MyCode.AbstractRecord", "it cannot be mocked (type is a record)")
		);

	[Test]
	public async Task WhenMockedTypeCannotBeMocked_ShouldBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			$$"""
			  namespace MyCode
			  {
			      public abstract class WithParameter { protected WithParameter(int value) { } }
			      public abstract class WithTie { protected WithTie(int value) { } protected WithTie(string text) { } }
			      public abstract class WithPrivate { private WithPrivate() { } }
			      public abstract class WithProtected { protected WithProtected() { } }
			      public interface IStatic { static abstract int Create(); }
			      [System.Obsolete("old")]
			      public interface IOld { }

			      public class Tests
			      {
			  #pragma warning disable CS0612, CS0618
			          [Data]
			          public void Test(WithParameter a, WithTie {|#0:t|}, WithPrivate {|#1:b|}, WithProtected c, IStatic {|#2:d|},
			              IOld {|#3:e|}) { }
			  #pragma warning restore CS0612, CS0618
			      }

			      {{DataAttribute}}
			  }
			  """,
			Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(0)
				.WithArguments("t", "MyCode.WithTie", "its mock needs an accessible constructor marked with [ActivatorUtilitiesConstructor], one that can be called without arguments, or a single one with the most parameters, which CreateMock() fills"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(1)
				.WithArguments("b", "MyCode.WithPrivate", "its mock needs an accessible constructor marked with [ActivatorUtilitiesConstructor], one that can be called without arguments, or a single one with the most parameters, which CreateMock() fills"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(2)
				.WithArguments("d", "MyCode.IStatic", "it has static abstract members"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(3)
				.WithArguments("e", "MyCode.IOld", "it is obsolete or experimental")
		);

	[Test]
	public async Task WhenMockedTypeHasAConstructorTheGeneratorSelects_ShouldNotBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			$$"""
			  namespace Microsoft.Extensions.DependencyInjection
			  {
			      [System.AttributeUsage(System.AttributeTargets.Constructor)]
			      public sealed class ActivatorUtilitiesConstructorAttribute : System.Attribute { }
			  }

			  namespace MyCode
			  {
			      public abstract class WithMarkedTie
			      {
			          protected WithMarkedTie(int value) { }
			          [Microsoft.Extensions.DependencyInjection.ActivatorUtilitiesConstructor]
			          protected WithMarkedTie(string text) { }
			      }
			      public abstract class WithInternal { internal WithInternal(int value) { } }
			      public abstract class WithPrivateProtected { private protected WithPrivateProtected(int value) { } }
			      public abstract class WithObsoleteMarked
			      {
			          protected WithObsoleteMarked() { }
			          [System.Obsolete("old")]
			          [Microsoft.Extensions.DependencyInjection.ActivatorUtilitiesConstructor]
			          protected WithObsoleteMarked(int value = 1) { }
			      }
			      public class SealedLike
			      {
			          public SealedLike(int value) { }
			          [Microsoft.Extensions.DependencyInjection.ActivatorUtilitiesConstructor]
			          public SealedLike(string text) { }
			      }

			      public class Tests
			      {
			          [Data]
			          public void Test(WithMarkedTie a, WithInternal b, WithPrivateProtected c, SealedLike d,
			              WithObsoleteMarked e) { }
			      }

			      {{DataAttribute}}
			  }
			  """
		);

	[Test]
	[Arguments("internal", true, false)]
	[Arguments("internal", false, true)]
	[Arguments("private protected", true, false)]
	[Arguments("private protected", false, true)]
	[Arguments("private", true, true)]
	public async Task WhenMockedTypeOfReferencedAssemblyHasOnlyANonPublicConstructor_ShouldFollowInternalsVisibleTo(
		string accessibility, bool internalsVisibleToTestProject, bool isFlagged)
	{
		string internalsVisibleTo = internalsVisibleToTestProject
			? """[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("TestProject")]"""
			: "";
		await Verifier.VerifyAnalyzerWithReferencedProjectAsync(
			$$"""
			  namespace MyCode
			  {
			      public class Tests
			      {
			          [Data]
			          public void Test(Ext.WithConstructor {|#0:a|}) { }
			      }

			      {{DataAttribute}}
			  }
			  """,
			$$"""
			  {{internalsVisibleTo}}
			  namespace Ext
			  {
			      public interface IDep { int Get(); }
			      public abstract class WithConstructor { {{accessibility}} WithConstructor(IDep dep) { } }
			  }
			  """,
			isFlagged
				?
				[
					Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(0)
						.WithArguments("a", "Ext.WithConstructor",
							"its mock needs an accessible constructor marked with [ActivatorUtilitiesConstructor], one that can be called without arguments, or a single one with the most parameters, which CreateMock() fills"),
				]
				: []);
	}

	[Test]
	public async Task WhenAttributeIsOnPartialMethodOrPrimaryConstructor_ShouldBeFlaggedOnce() => await Verifier
		.VerifyAnalyzerAsync(
			$$"""
			  namespace MyCode
			  {
			      public abstract record AbstractRecord;

			      public partial class Tests
			      {
			          [Data]
			          public partial void Test(AbstractRecord {|#0:a|});

			          public partial void Test(AbstractRecord a) { }
			      }

			      [method: Data]
			      public class PrimaryTests(AbstractRecord {|#1:b|});

			      [Data]
			      public class BothTests
			      {
			          [Data]
			          public BothTests(AbstractRecord {|#2:c|}) { }
			      }

			      {{DataAttribute}}
			  }
			  """,
			Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(0)
				.WithArguments("a", "MyCode.AbstractRecord", "it cannot be mocked (type is a record)"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(1)
				.WithArguments("b", "MyCode.AbstractRecord", "it cannot be mocked (type is a record)"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(2)
				.WithArguments("c", "MyCode.AbstractRecord", "it cannot be mocked (type is a record)")
		);

	[Test]
	public async Task WhenMockCannotImplementAMember_ShouldBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			$$"""
			  namespace MyCode
			  {
			      public abstract class WithInternal { internal WithInternal() { } }
			      public abstract class WithOptional { protected WithOptional(int value = 1) { } }
			      public delegate ref int RefCallback(ref int value);
			      public interface IRefProperty { ref System.Span<int> Value { get; } }
			      public ref struct Buffer { }
			      public interface IRefStruct { Buffer Get(); }
			      public interface ICreateMock { int CreateMock(); }
			      public abstract class HidingBase { public static int CreateMock() => 0; }
			      public abstract class InheritsHiding : HidingBase { public abstract int Get(); }
			      public abstract class FieldBase { public static int CreateMock; }
			      public abstract class InheritsField : FieldBase { public abstract int Get(); }
			      public abstract class DelegateBase { public System.Func<int>? CreateMock; }
			      public abstract class InheritsDelegate : DelegateBase { public abstract int Get(); }
			      public abstract class EventBase { public event System.Action? CreateMock; }
			      public abstract class InheritsEvent : EventBase { public abstract int Get(); }

			      public class Tests
			      {
			          [Data]
			          public void Test(WithInternal a, WithOptional b, RefCallback {|#1:c|}, IRefProperty {|#2:d|},
			              IRefStruct {|#3:e|}, ICreateMock {|#4:f|}, InheritsHiding {|#5:g|}, InheritsField h,
			              InheritsDelegate {|#6:i|}, InheritsEvent {|#7:j|}) { }
			      }

			      {{DataAttribute}}
			  }
			  """,
			Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(1)
				.WithArguments("c", "MyCode.RefCallback", "its mock cannot implement the member 'MyCode.RefCallback.Invoke(ref int)'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(2)
				.WithArguments("d", "MyCode.IRefProperty", "its mock cannot implement the member 'MyCode.IRefProperty.Value'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(3)
				.WithArguments("e", "MyCode.IRefStruct", "its mock cannot implement the member 'MyCode.IRefStruct.Get()'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(4)
				.WithArguments("f", "MyCode.ICreateMock", "it has a member named CreateMock, which would hide the generated extension"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(5)
				.WithArguments("g", "MyCode.InheritsHiding", "it has a member named CreateMock, which would hide the generated extension"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(6)
				.WithArguments("i", "MyCode.InheritsDelegate", "it has a member named CreateMock, which would hide the generated extension"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(7)
				.WithArguments("j", "MyCode.InheritsEvent", "it has a member named CreateMock, which would hide the generated extension")
		);

	[Test]
	public async Task WhenMockCannotImplementAMemberWithAPointerTypeOrARefStructReturnedByReference_ShouldBeFlagged()
		=> await Verifier
			.VerifyAnalyzerAsync(
				$$"""
				  namespace MyCode
				  {
				      public interface ISpanByReference { ref System.Span<int> Get(); }
				      public unsafe delegate void PointerHandler(int* value);
				      public abstract class WithPointerEvent { public virtual event PointerHandler? Changed { add { } remove { } } }
				      public interface IPointerHandlerUser { PointerHandler Get(); }

				      public class Tests
				      {
				          [Data]
				          public void Test(ISpanByReference {|#0:a|}, WithPointerEvent {|#1:b|}, IPointerHandlerUser c) { }
				      }

				      {{DataAttribute}}
				  }
				  """,
				Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(0)
					.WithArguments("a", "MyCode.ISpanByReference", "its mock cannot implement the member 'MyCode.ISpanByReference.Get()'"),
				Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(1)
					.WithArguments("b", "MyCode.WithPointerEvent", "its mock cannot implement the member 'MyCode.WithPointerEvent.Changed'")
			);

	[Test]
	public async Task WhenTypeArgumentOrArrayElementIsUnusable_ShouldBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			$$"""
			  namespace MyCode
			  {
			      public interface IGen<T> { T Get(); }
			      [System.Obsolete("old")]
			      public class Old;
			      public class Outer<T> { public class Inner; }

			      public class Tests
			      {
			  #pragma warning disable CS0612, CS0618
			          [Data]
			          public void Test(IGen<Old> {|#0:a|}, IGen<Outer<int>.Inner> {|#1:b|}, Old[] {|#2:c|}) { }
			  #pragma warning restore CS0612, CS0618
			      }

			      {{DataAttribute}}
			  }
			  """,
			Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(0)
				.WithArguments("a", "MyCode.IGen<MyCode.Old>", TypeArgumentReason),
			Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(1)
				.WithArguments("b", "MyCode.IGen<MyCode.Outer<int>.Inner>", TypeArgumentReason),
			Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(2)
				.WithArguments("c", "MyCode.Old[]", TypeArgumentReason)
		);

	[Test]
	public async Task WhenMemberIsSealedOrTheSelectedConstructorIsUsable_ShouldNotBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			$$"""
			  namespace MyCode
			  {
			      public abstract class Base { public abstract ref System.Span<int> Value { get; } }
			      public abstract class Derived : Base
			      {
			          public sealed override ref System.Span<int> Value => throw new System.NotSupportedException();
			      }
			      public abstract class SelectsUsable
			      {
			          protected SelectsUsable() { }
			          [System.Obsolete("old", true)] protected SelectsUsable(int value = 0) { }
			      }

			      public class Tests
			      {
			          [Data]
			          public void Test(Derived a, SelectsUsable b) { }
			      }

			      {{DataAttribute}}
			  }
			  """
		);

	[Test]
	public async Task WhenTheSelectedConstructorIsObsolete_ShouldBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			$$"""
			  namespace MyCode
			  {
			      public abstract class SelectsObsolete
			      {
			          [System.Obsolete("old", true)] protected SelectsObsolete() { }
			          protected SelectsObsolete(int value = 0) { }
			      }

			      public class Tests
			      {
			          [Data]
			          public void Test(SelectsObsolete {|#0:a|}) { }
			      }

			      {{DataAttribute}}
			  }
			  """,
			Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(0)
				.WithArguments("a", "MyCode.SelectsObsolete", "its mock needs an accessible constructor marked with [ActivatorUtilitiesConstructor], one that can be called without arguments, or a single one with the most parameters, which CreateMock() fills")
		);

	[Test]
	public async Task WhenAttributeIsNoMockDataSource_ShouldNotBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			$$"""
			  namespace MyCode
			  {
			      public abstract record AbstractRecord;

			      public class Tests
			      {
			          [Other]
			          public void Test(AbstractRecord a) { }
			      }

			      {{DataAttribute}}
			  }
			  """
		);

	[Test]
	public async Task WhenDeferredFuncCreatesATypeThatCannotBeCreated_ShouldBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			$$"""
			  #nullable enable
			  namespace MyCode
			  {
			      using System;
			      using Mockolate.Integrations;

			      public interface IDep { int Get(); }
			      public sealed class Generic<T>;
			      public class Svc(IDep dep);

			      public class Tests
			      {
			          [Data]
			          public void Test([Deferred] Func<Generic<int>> {|#0:a|}, Func<Generic<int>> b) { }

			          [Data]
			          public void Valid([Deferred] Func<Svc> a, [Deferred] Func<IDep> b, [Deferred] Func<int> c) { }
			      }

			      {{DataAttribute}}
			  }

			  {{Markers}}
			  """,
			Verifier.Diagnostic(MockDataSourceAnalyzer.UnsupportedParameterRule).WithLocation(0)
				.WithArguments("a", "MyCode.Generic<int>", "it is a generic class")
		);

	[Test]
	public async Task WhenDeferredParameterIsNoFuncOrAlsoAsDefaultOrNotShared_ShouldBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			$$"""
			  #nullable enable
			  namespace MyCode
			  {
			      using System;
			      using Mockolate.Integrations;

			      public interface IDep { int Get(); }

			      public class Tests
			      {
			          [Data]
			          public void Test([Deferred] IDep {|#0:a|}, [Deferred] Func<int, IDep> {|#1:b|},
			              [Deferred, AsDefault] Func<IDep> {|#2:c|}, [Deferred, NotShared] Func<IDep> {|#3:d|}) { }

			          [Other]
			          public void NoDataSource([Deferred] IDep a) { }
			      }

			      {{DataAttribute}}
			  }

			  {{Markers}}
			  """,
			Verifier.Diagnostic(MockDataSourceAnalyzer.DeferredParameterRule).WithLocation(0)
				.WithArguments("a", "is not a Func<T>"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.DeferredParameterRule).WithLocation(1)
				.WithArguments("b", "is not a Func<T>"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.DeferredParameterRule).WithLocation(2)
				.WithArguments("c", "is also marked [AsDefault]"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.DeferredParameterRule).WithLocation(3)
				.WithArguments("d", "is also marked [NotShared], which has no effect")
		);

	[Test]
	public async Task WhenValueFromNamesAValidMember_ShouldNotBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			$$"""
			  #nullable enable
			  namespace MyCode
			  {
			      using Mockolate.Integrations;

			      public interface IDep { int Get(); }
			      public sealed class Generic<T>;
			      public sealed class Rule { public required string Code { get; init; } }

			      public class BaseTests
			      {
			          protected static IDep InheritedDep => null!;
			          protected const int InheritedLimit = 3;
			          protected static int EventHidden => 1;
			      }

			      public class Tests : BaseTests
			      {
			          [Data]
			          public void Test([ValueFrom(nameof(CreateRule))] Rule a, [ValueFrom(nameof(GenericValue))] Generic<int> b,
			              [ValueFrom(nameof(InheritedDep))] IDep c, [ValueFrom(nameof(Number))] int? d,
			              [ValueFrom(nameof(Boxed))] object e, [ValueFrom(nameof(CreateRule))] Rule? f,
			              [AsDefault, ValueFrom(nameof(InheritedDep))] IDep g,
			              [NotShared, ValueFrom(nameof(GenericValue))] Generic<int> h,
			              [ValueFrom(nameof(Limit))] int i, [ValueFrom(nameof(Name))] string j,
			              [ValueFrom(nameof(Price))] decimal k, [ValueFrom(nameof(Comparison))] System.StringComparison l,
			              [ValueFrom(nameof(InheritedLimit))] int? m, [ValueFrom(nameof(NoName))] string? n,
			              [ValueFrom(nameof(EventHidden))] int o) { }

			          public static new event System.Action? EventHidden;
			          private const int Limit = 1;
			          private const string Name = "name";
			          private const decimal Price = 1.5m;
			          private const System.StringComparison Comparison = System.StringComparison.Ordinal;
			          private const string? NoName = null;
			          private static Rule CreateRule() => new() { Code = "a", };
			          private static Rule CreateRule(int value) => new() { Code = "b", };
			          private static Generic<int> GenericValue => new();
			          private static int Number => 1;
			          private static int Boxed => 1;
			      }

			      {{DataAttribute}}
			  }

			  {{Markers}}
			  """
		);

	[Test]
	public async Task WhenValueFromNamesAnInvalidMember_ShouldBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			$$"""
			  #nullable enable
			  namespace MyCode
			  {
			      using System;
			      using Mockolate.Integrations;

			      public interface IDep { int Get(); }

			      public class BaseTests
			      {
			          private static IDep PrivateBaseDep => null!;
			          protected static IDep PrivateGetterDep { private get => null!; set { } }
			          protected static IDep HiddenDep => null!;
			          private const int PrivateBaseLimit = 1;
			          protected const int HiddenLimit = 1;
			          protected static IDep FieldHiddenDep => null!;
			      }

			      public class Tests : BaseTests
			      {
			          [Data]
			          public void Test([ValueFrom("Missing")] IDep {|#0:a|}, [ValueFrom(nameof(Field))] IDep {|#1:b|},
			              [ValueFrom(nameof(Instance))] IDep {|#2:c|}, [ValueFrom(nameof(Text))] IDep {|#3:d|},
			              [ValueFrom(nameof(WithParameter))] IDep {|#4:e|}, [ValueFrom("PrivateBaseDep")] IDep {|#5:f|},
			              [ValueFrom(nameof(Nothing))] IDep {|#6:g|}, [ValueFrom(nameof(Dep)), Deferred] Func<IDep> {|#7:h|},
			              [ValueFrom("PrivateGetterDep")] IDep {|#8:i|}, [ValueFrom(nameof(HiddenDep))] IDep {|#9:j|},
			              [ValueFrom(nameof(Limit))] IDep {|#10:k|}, [ValueFrom("PrivateBaseLimit")] int {|#11:l|},
			              [ValueFrom(nameof(Limit))] long {|#12:m|}, [ValueFrom(nameof(InstanceField))] int {|#13:n|},
			              [ValueFrom(nameof(HiddenLimit))] int {|#14:o|}, [ValueFrom(nameof(FieldHiddenDep))] IDep {|#15:p|},
			              [ValueFrom(nameof(ReadonlyPrice))] decimal {|#16:q|}) { }

			          private const int Limit = 1;
			          private readonly int InstanceField = 1;
			          private static new readonly int HiddenLimit = 5;
			          private static new readonly IDep FieldHiddenDep = null!;
			          private static readonly decimal ReadonlyPrice = 1.5m;

			          private new IDep HiddenDep => null!;

			          [Other]
			          public void NoDataSource([ValueFrom("Missing")] IDep a) { }

			          public static readonly IDep Field = null!;
			          private IDep Instance => null!;
			          private static string Text => "";
			          private static IDep WithParameter(int value) => null!;
			          private static void Nothing() { }
			          private static IDep Dep => null!;
			      }

			      {{DataAttribute}}
			  }

			  {{Markers}}
			  """,
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueFromParameterRule).WithLocation(0)
				.WithArguments("a", "names no constant, static property or parameterless static method 'Missing' of 'MyCode.Tests'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueFromParameterRule).WithLocation(1)
				.WithArguments("b", "names the field 'Field' of 'MyCode.Tests', which is not constant; use a property or method, so that each test case gets a new value"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueFromParameterRule).WithLocation(2)
				.WithArguments("c", "names 'Instance', which is not static"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueFromParameterRule).WithLocation(3)
				.WithArguments("d", "names 'Text' of type 'string', which is not assignable to 'MyCode.IDep'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueFromParameterRule).WithLocation(4)
				.WithArguments("e", "names no constant, static property or parameterless static method 'WithParameter' of 'MyCode.Tests'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueFromParameterRule).WithLocation(5)
				.WithArguments("f", "names no constant, static property or parameterless static method 'PrivateBaseDep' of 'MyCode.Tests'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueFromParameterRule).WithLocation(6)
				.WithArguments("g", "names 'Nothing' of type 'void', which is not assignable to 'MyCode.IDep'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueFromParameterRule).WithLocation(7)
				.WithArguments("h", "is also marked [Deferred]"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueFromParameterRule).WithLocation(8)
				.WithArguments("i", "names no constant, static property or parameterless static method 'PrivateGetterDep' of 'MyCode.Tests'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueFromParameterRule).WithLocation(9)
				.WithArguments("j", "names 'HiddenDep', which is not static"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueFromParameterRule).WithLocation(10)
				.WithArguments("k", "names 'Limit' of type 'int', which is not assignable to 'MyCode.IDep'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueFromParameterRule).WithLocation(11)
				.WithArguments("l", "names no constant, static property or parameterless static method 'PrivateBaseLimit' of 'MyCode.Tests'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueFromParameterRule).WithLocation(12)
				.WithArguments("m", "names 'Limit' of type 'int', which is not assignable to 'long'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueFromParameterRule).WithLocation(13)
				.WithArguments("n", "names the field 'InstanceField' of 'MyCode.Tests', which is not constant; use a property or method, so that each test case gets a new value"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueFromParameterRule).WithLocation(14)
				.WithArguments("o", "names the field 'HiddenLimit' of 'MyCode.Tests', which is not constant; use a property or method, so that each test case gets a new value"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueFromParameterRule).WithLocation(15)
				.WithArguments("p", "names the field 'FieldHiddenDep' of 'MyCode.Tests', which is not constant; use a property or method, so that each test case gets a new value"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueFromParameterRule).WithLocation(16)
				.WithArguments("q", "names the field 'ReadonlyPrice' of 'MyCode.Tests', which is not constant; use a property or method, so that each test case gets a new value")
		);

	[Test]
	public async Task WhenValueFromParameterGetsAGivenArgument_ShouldBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			$$"""
			  #nullable enable
			  namespace MyCode
			  {
			      using Mockolate.Integrations;

			      public class Tests
			      {
			          [ArgsData(1)]
			          [ArgsData]
			          public void Test([ValueFrom("Missing")] int {|#0:a|}, [ValueFrom(nameof(Number))] int b) { }

			          private static int Number => 1;
			      }

			      [ArgsData(1)]
			      public class ClassTests
			      {
			          public ClassTests([ValueFrom(nameof(Number))] int {|#1:a|}, [ValueFrom(nameof(Number))] int b) { }

			          private static int Number => 1;
			      }

			      [System.AttributeUsage(System.AttributeTargets.Method | System.AttributeTargets.Class, AllowMultiple = true)]
			      public sealed class ArgsDataAttribute : System.Attribute, Mockolate.Internals.IMockDataSource
			      {
			          public ArgsDataAttribute(params object?[]? arguments) { }
			      }
			  }

			  {{Markers}}
			  """,
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueFromParameterRule).WithLocation(0)
				.WithArguments("a", "gets a given argument of the attribute, which replaces the value"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueFromParameterRule).WithLocation(1)
				.WithArguments("a", "gets a given argument of the attribute, which replaces the value")
		);

	[Test]
	public async Task WhenValueFromNamesACollectionOfTheParameterType_ShouldNotBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			$$"""
			  #nullable enable
			  namespace MyCode
			  {
			      using Mockolate.Integrations;

			      public interface IDep { int Get(); }

			      public class Tests
			      {
			          [Data]
			          public void Test([ValueFrom(nameof(Numbers))] int a, [ValueFrom(nameof(Deps))] IDep b,
			              [ValueFrom(nameof(Numbers))] int[] c, [ValueFrom(nameof(Numbers))] System.Collections.Generic.IEnumerable<int> d,
			              [ValueFrom(nameof(Numbers))] int? e, [ValueFrom(nameof(Untyped))] int f, [ValueFrom(nameof(Grid))] int g,
			              [ValueFrom(nameof(Both))] string h) { }

			          private static int[] Numbers => [1,];
			          private static System.Collections.ArrayList Untyped => new() { 1, };
			          private static int[,] Grid => new int[1, 1];
			          private static TwoEnumerables Both => new();
			          private static System.Collections.Generic.List<IDep> Deps => [];
			      }

			      public sealed class TwoEnumerables : System.Collections.Generic.IEnumerable<int>, System.Collections.Generic.IEnumerable<string>
			      {
			          System.Collections.Generic.IEnumerator<int> System.Collections.Generic.IEnumerable<int>.GetEnumerator() => null!;
			          System.Collections.Generic.IEnumerator<string> System.Collections.Generic.IEnumerable<string>.GetEnumerator() => null!;
			          System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => null!;
			      }

			      {{DataAttribute}}
			  }

			  {{Markers}}
			  """
		);

	[Test]
	public async Task WhenValueFromNamesACollectionOfAnotherType_ShouldBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			$$"""
			  #nullable enable
			  namespace MyCode
			  {
			      using Mockolate.Integrations;

			      public class Tests
			      {
			          [Data]
			          public void Test([ValueFrom(nameof(Texts))] int {|#0:a|}, [ValueFrom(nameof(Numbers))] long {|#1:b|}) { }

			          private static string[] Texts => ["x",];
			          private static int[] Numbers => [1,];
			      }

			      {{DataAttribute}}
			  }

			  {{Markers}}
			  """,
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueFromParameterRule).WithLocation(0)
				.WithArguments("a", "names 'Texts' of type 'string[]', which is not assignable to 'int'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueFromParameterRule).WithLocation(1)
				.WithArguments("b", "names 'Numbers' of type 'int[]', which is not assignable to 'long'")
		);

	[Test]
	public async Task WhenValueFromCollectionCanBeTakenWholeAndByElement_ShouldBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			$$"""
			  #nullable enable
			  namespace MyCode
			  {
			      using System.Collections.Generic;
			      using Mockolate.Integrations;

			      public class Tests
			      {
			          [Data]
			          public void Test([ValueFrom(nameof(Numbers))] object {|#0:a|}, [ValueFrom(nameof(NullableNumbers))] object? {|#1:b|},
			              [ValueFrom(nameof(List))] dynamic {|#2:c|}, [ValueFrom(nameof(Untyped))] object {|#3:d|},
			              [ValueFrom(nameof(Objects))] object {|#4:e|}, [ValueFrom(nameof(Nested))] System.Collections.IEnumerable {|#5:f|},
			              [ValueFrom(nameof(NestedTexts))] object[] {|#6:g|}, [ValueFrom(nameof(Sequence))] object {|#7:h|},
			              [ValueFrom(nameof(Texts))] object {|#8:i|}, [ValueFrom(nameof(Grid))] object {|#9:j|},
			              [ValueFrom(nameof(Numbers)), Deferred] object {|#11:l|}) { }

			          [Data]
			          public void Generic<T>([ValueFrom(nameof(Numbers))] T {|#12:a|}, [ValueFrom(nameof(Nested))] T[] {|#13:b|},
			              [ValueFrom(nameof(Nested))] IEnumerable<T> {|#14:c|}, [ValueFrom(nameof(NullableNumbers))] T? {|#15:d|},
			              [ValueFrom(nameof(Text))] List<T> {|#16:e|}) { }

			          [Data]
			          public void Constrained<TEnumerable, TClass, TStruct, TNew>([ValueFrom(nameof(Nested))] TEnumerable {|#17:a|},
			              [ValueFrom(nameof(Nested))] TClass {|#18:b|}, [ValueFrom(nameof(Numbers))] TStruct {|#19:c|},
			              [ValueFrom(nameof(Numbers))] TNew {|#20:d|}, [ValueFrom(nameof(Lists))] List<TClass> {|#21:e|},
			              [ValueFrom(nameof(Enumerable))] object {|#22:f|})
			              where TEnumerable : System.Collections.IEnumerable
			              where TClass : class
			              where TStruct : struct
			              where TNew : new() { }

			          [Data]
			          public void MoreConstrained<TUnmanaged, TComparable, TStruct, TNew>(
			              [ValueFrom(nameof(Numbers))] TUnmanaged {|#23:a|}, [ValueFrom(nameof(Numbers))] TComparable {|#24:b|},
			              [ValueFrom(nameof(Number))] TStruct? c, [ValueFrom(nameof(Arrays))] TNew d)
			              where TUnmanaged : unmanaged
			              where TComparable : System.IComparable<TComparable>
			              where TStruct : struct
			              where TNew : new() { }

			          private static int Number => 1;
			          private static List<int[]> Arrays => [];
			          private static List<int>[] Lists => [];
			          private static System.Collections.IEnumerable Enumerable => new int[0];

			          [ArgsData(1)]
			          public void Given([ValueFrom(nameof(Numbers))] object {|#10:a|}) { }

			          [Data]
			          public void UntypedArray<T>([ValueFrom(nameof(Untyped))] T[] {|#25:a|}) { }

			          private static string Text => "";

			          private static int[] Numbers => [1,];
			          private static int[]? NullableNumbers => null;
			          private static List<int> List => [];
			          private static System.Collections.ArrayList Untyped => new();
			          private static object?[] Objects => [1, null,];
			          private static int[][] Nested => [];
			          private static string[][] NestedTexts => [];
			          private static IEnumerable<int> Sequence => [];
			          private static string[] Texts => [];
			          private static int[,] Grid => new int[1, 1];
			      }

			      [Data]
			      public class ClassTests
			      {
			          public ClassTests([ValueFrom(nameof(Numbers))] object {|#26:a|}) { }

			          private static int[] Numbers => [1,];
			      }

			      [System.AttributeUsage(System.AttributeTargets.Method)]
			      public sealed class ArgsDataAttribute : System.Attribute, Mockolate.Internals.IMockDataSource
			      {
			          public ArgsDataAttribute(params object?[]? arguments) { }
			      }

			      {{DataAttribute}}
			  }

			  {{Markers}}
			  """,
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(0).WithArguments("a", "int[]"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(1).WithArguments("b", "int[]?"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(2)
				.WithArguments("c", "System.Collections.Generic.List<int>"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(3)
				.WithArguments("d", "System.Collections.ArrayList"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(4).WithArguments("e", "object?[]"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(5).WithArguments("f", "int[][]"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(6).WithArguments("g", "string[][]"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(7)
				.WithArguments("h", "System.Collections.Generic.IEnumerable<int>"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(8).WithArguments("i", "string[]"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(9).WithArguments("j", "int[*,*]"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueFromParameterRule).WithLocation(10)
				.WithArguments("a", "gets a given argument of the attribute, which replaces the value"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueFromParameterRule).WithLocation(11).WithArguments("l", "is also marked [Deferred]"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(12).WithArguments("a", "int[]"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(13).WithArguments("b", "int[][]"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(14).WithArguments("c", "int[][]"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(15).WithArguments("d", "int[]?"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueFromParameterRule).WithLocation(16)
				.WithArguments("e", "names 'Text' of type 'string', which is not assignable to 'System.Collections.Generic.List<T>'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(17).WithArguments("a", "int[][]"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(18).WithArguments("b", "int[][]"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueFromParameterRule).WithLocation(19)
				.WithArguments("c", "names 'Numbers' of type 'int[]', which is not assignable to 'TStruct'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueFromParameterRule).WithLocation(20)
				.WithArguments("d", "names 'Numbers' of type 'int[]', which is not assignable to 'TNew'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueFromParameterRule).WithLocation(21)
				.WithArguments("e", "names 'Lists' of type 'System.Collections.Generic.List<int>[]', which is not assignable to 'System.Collections.Generic.List<TClass>'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(22)
				.WithArguments("f", "System.Collections.IEnumerable"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueFromParameterRule).WithLocation(23)
				.WithArguments("a", "names 'Numbers' of type 'int[]', which is not assignable to 'TUnmanaged'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(24).WithArguments("b", "int[]"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueFromParameterRule).WithLocation(25)
				.WithArguments("a", "names 'Untyped' of type 'System.Collections.ArrayList', which is not assignable to 'T[]'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(26).WithArguments("a", "int[]")
		);

	[Test]
	public async Task WhenValueFromCollectionCanBeTakenOnlyWholeOrOnlyByElement_ShouldNotBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			$$"""
			  #nullable enable
			  namespace MyCode
			  {
			      using System.Collections.Generic;
			      using Mockolate.Integrations;

			      public class Tests
			      {
			          [Data]
			          public void Test([ValueFrom(nameof(Boxed))] object a, [ValueFrom(nameof(Name))] object b,
			              [ValueFrom(nameof(Nested))] object[] c, [ValueFrom(nameof(Name))] System.IComparable d,
			              [ValueFrom(nameof(Name))] IEnumerable<char> e, [ValueFrom(nameof(Numbers))] int f,
			              [ValueFrom(nameof(Nested))] int[] g, [ValueFrom(nameof(Numbers))] IEnumerable<int> h) { }

			          [Data]
			          public void Generic<T>([ValueFrom(nameof(Number))] T a, [ValueFrom(nameof(Numbers))] T[] b,
			              [ValueFrom(nameof(Numbers))] IEnumerable<T> c, [ValueFrom(nameof(Name))] T e) { }

			          [Data]
			          public void Constrained<TClass>([ValueFrom(nameof(Numbers))] TClass b,
			              [ValueFrom(nameof(NullableBag))] object c)
			              where TClass : class { }

			          private static Bag? NullableBag => null;
			          private static object Boxed => 1;
			          private static string Name => "name";
			          private static int Number => 1;
			          private static int[] Numbers => [1,];
			          private static int[][] Nested => [];
			      }

			      public struct Bag : IEnumerable<int>
			      {
			          public IEnumerator<int> GetEnumerator() => null!;
			          System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => null!;
			      }

			      [Data]
			      public class ClassTests<TClass>
			      {
			          public ClassTests([ValueFrom(nameof(Numbers))] TClass a, [ValueFrom(nameof(Numbers))] List<TClass> b,
			              [ValueFrom(nameof(Numbers))] Holder<TClass>.Inner c) { }

			          private static int[] Numbers => [1,];
			      }

			      public class Holder<T>
			      {
			          public class Inner;
			      }

			      {{DataAttribute}}
			  }

			  {{Markers}}
			  """
		);

	[Test]
	public async Task WhenValueProviderProvidesTheParameterType_ShouldNotBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			$$"""
			  #nullable enable
			  namespace MyCode
			  {
			      using System;
			      using Mockolate.Integrations;

			      public interface IDep { int Get(); }

			      public class Tests
			      {
			          [Data]
			          public void Test([Max] int a, [Max] long? b, [Max] object c, [Name] string? d,
			              [DerivedName] IComparable e, [Any] IDep f, [AsDefault, Any] IDep g, [NotShared, Max] int h,
			              [Lists] System.Collections.Generic.List<int> i,
			              [Lists] System.Collections.Generic.IEnumerable<string> j, [Lists] System.Collections.Generic.List<string> k,
			              [NoTypes] IDep l, [NullTypes] IDep m,
			              [Pairs] System.Collections.Generic.KeyValuePair<string, int>? n, [Pairs] dynamic o,
			              [Numbers] int p, [Numbers] int[] q, [Typed] int r, [Typed] object s, [TypedLists] string t,
			              [TypedLists] System.Collections.Generic.IEnumerable<string> u, [TypedObject] int v,
			              [TypedObjects] int w, [TypedObjectNarrowed] int x, [Typed] IComparable y, [TypedNumbersAsLists] int z) { }

			          [Data]
			          public void Generic<T>([Max] T value, [Max] System.Collections.Generic.List<T> values) { }

			          [Other]
			          public void NoDataSource([Max] string a, [Max, Any] int b) { }
			      }

			      {{ValueProviders}}

			      {{DataAttribute}}
			  }

			  {{Markers}}

			  {{ValueProviderTypes}}
			  """
		);

	[Test]
	public async Task WhenValueProviderIsInvalid_ShouldBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			$$"""
			  #nullable enable
			  namespace MyCode
			  {
			      using System;
			      using Mockolate.Integrations;

			      public interface IDep { int Get(); }

			      public class Tests
			      {
			          [Data]
			          public void Test([Max] string {|#0:a|}, [DerivedName] int {|#1:b|}, [Max, Any] int {|#2:c|},
			              [Any, ValueFrom(nameof(Number))] int {|#3:d|}, [Any, Deferred] Func<IDep> {|#4:e|},
			              [Lists] System.Collections.Generic.Dictionary<int, int> {|#6:f|}, [Typed] string {|#7:g|},
			              [TypedLists] int {|#8:h|}, [TypedAndDeclared] long {|#9:i|}, [TypedObjectNarrowed] string {|#10:j|},
			              [TypedComparable] NotComparable {|#11:k|}, [TypedEnumerableAsLists] int {|#12:l|},
			              [TypedNumbersAsLists] System.Collections.Generic.List<string> {|#13:m|}) { }

			          private static int Number => 1;
			      }

			      [ArgsData(1)]
			      public class ClassTests
			      {
			          public ClassTests([Any] int {|#5:a|}, [Any] int b) { }
			      }

			      [System.AttributeUsage(System.AttributeTargets.Method | System.AttributeTargets.Class, AllowMultiple = true)]
			      public sealed class ArgsDataAttribute : System.Attribute, Mockolate.Internals.IMockDataSource
			      {
			          public ArgsDataAttribute(params object?[]? arguments) { }
			      }

			      {{ValueProviders}}

			      {{DataAttribute}}
			  }

			  {{Markers}}

			  {{ValueProviderTypes}}
			  """,
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueProviderParameterRule).WithLocation(0)
				.WithArguments("a", "has the value provider 'MyCode.MaxAttribute', which provides only values of type 'int', 'long'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueProviderParameterRule).WithLocation(1)
				.WithArguments("b", "has the value provider 'MyCode.DerivedNameAttribute', which provides only values of type 'string'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueProviderParameterRule).WithLocation(2)
				.WithArguments("c", "has more than one value provider or [ValueFrom]"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueProviderParameterRule).WithLocation(3)
				.WithArguments("d", "has more than one value provider or [ValueFrom]"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueProviderParameterRule).WithLocation(4)
				.WithArguments("e", "has a value provider and is also marked [Deferred]"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueProviderParameterRule).WithLocation(5)
				.WithArguments("a", "gets a given argument of the attribute, which replaces the value of its value provider"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueProviderParameterRule).WithLocation(6)
				.WithArguments("f", "has the value provider 'MyCode.ListsAttribute', which provides only values of type 'System.Collections.Generic.List<>'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueProviderParameterRule).WithLocation(7)
				.WithArguments("g", "has the value provider 'MyCode.TypedAttribute', which provides only values of type 'int'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueProviderParameterRule).WithLocation(8)
				.WithArguments("h", "has the value provider 'MyCode.TypedListsAttribute', which provides only values of type 'System.Collections.Generic.List<string>'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueProviderParameterRule).WithLocation(9)
				.WithArguments("i", "has the value provider 'MyCode.TypedAndDeclaredAttribute', which provides only values of type 'int'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueProviderParameterRule).WithLocation(10)
				.WithArguments("j", "has the value provider 'MyCode.TypedObjectNarrowedAttribute', which provides only values of type 'int'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueProviderParameterRule).WithLocation(11)
				.WithArguments("k", "has the value provider 'MyCode.TypedComparableAttribute', which provides only values of type 'System.IComparable'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueProviderParameterRule).WithLocation(12)
				.WithArguments("l", "has the value provider 'MyCode.TypedEnumerableAsListsAttribute', which provides only values of type 'System.Collections.Generic.List<>'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueProviderParameterRule).WithLocation(13)
				.WithArguments("m", "has the value provider 'MyCode.TypedNumbersAsListsAttribute', which provides only values of type 'System.Collections.Generic.IEnumerable<int>'")
		);

	[Test]
	public async Task WhenValueProviderCollectionCanBeTakenWholeAndByElement_ShouldBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			$$"""
			  #nullable enable
			  namespace MyCode
			  {
			      using System.Collections.Generic;
			      using Mockolate.Integrations;

			      public struct Bag : IEnumerable<int>
			      {
			          public IEnumerator<int> GetEnumerator() => null!;
			          System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => null!;
			      }

			      public sealed class TypedNumbersAttribute : System.Attribute, Mockolate.IParameterValueProvider<int[]>
			      {
			          public int[] ProvideValue(System.Reflection.ParameterInfo parameter) => [];
			      }

			      public sealed class TypedBagAttribute : System.Attribute, Mockolate.IParameterValueProvider<Bag?>
			      {
			          public Bag? ProvideValue(System.Reflection.ParameterInfo parameter) => null;
			      }

			      [Mockolate.ProvidesValuesFor(typeof(int), typeof(int[]))]
			      public sealed class MixedAttribute : System.Attribute, Mockolate.IParameterValueProvider
			      {
			          public object? ProvideValue(System.Reflection.ParameterInfo parameter) => null;
			      }

			      [Mockolate.ProvidesValuesFor(typeof(int[]))]
			      public sealed class TypedObjectAsNumbersAttribute : System.Attribute, Mockolate.IParameterValueProvider<object>
			      {
			          public object ProvideValue(System.Reflection.ParameterInfo parameter) => new int[0];
			      }

			      public class Tests
			      {
			          [Data]
			          public void Test([TypedNumbers] object {|#0:a|}, [Numbers] object? {|#1:b|}, [Lists] object {|#2:c|},
			              [TypedObjects] object {|#3:d|}, [TypedEnumerableAsLists] object {|#4:e|}, [Mixed] object {|#5:f|},
			              [TypedBag] object {|#6:g|}, [TypedNumbers, Max] object {|#7:h|},
			              [TypedObjectAsNumbers] object {|#11:i|}, [Lists] System.Collections.IEnumerable {|#13:j|}) { }

			          [Data]
			          public void Generic<T>([TypedNumbers] T {|#8:a|}, [Numbers] T {|#9:b|}, [Lists] T {|#10:c|},
			              [Lists] List<T> {|#12:d|}) { }
			      }

			      {{ValueProviders}}

			      {{DataAttribute}}
			  }

			  {{Markers}}

			  {{ValueProviderTypes}}
			  """,
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(0).WithArguments("a", "int[]"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(1).WithArguments("b", "int[]"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(2)
				.WithArguments("c", "System.Collections.Generic.List<>"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(3).WithArguments("d", "object?[]"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(4)
				.WithArguments("e", "System.Collections.Generic.List<>"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(5).WithArguments("f", "int[]"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(6).WithArguments("g", "MyCode.Bag?"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.ValueProviderParameterRule).WithLocation(7)
				.WithArguments("h", "has more than one value provider or [ValueFrom]"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(8).WithArguments("a", "int[]"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(9).WithArguments("b", "int[]"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(10)
				.WithArguments("c", "System.Collections.Generic.List<>"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(11).WithArguments("i", "int[]"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(12)
				.WithArguments("d", "System.Collections.Generic.List<>"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(13)
				.WithArguments("j", "System.Collections.Generic.List<>")
		);

	[Test]
	public async Task WhenValueProviderCollectionCanBeTakenOnlyWholeOrOnlyByElement_ShouldNotBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			$$"""
			  #nullable enable
			  namespace MyCode
			  {
			      using System.Collections.Generic;
			      using Mockolate.Integrations;

			      public sealed class TypedNumbersAttribute : System.Attribute, Mockolate.IParameterValueProvider<int[]>
			      {
			          public int[] ProvideValue(System.Reflection.ParameterInfo parameter) => [];
			      }

			      public class Tests
			      {
			          [Data]
			          public void Test([Any] object a, [TypedObject] object b, [Max] object c, [Name] object d,
			              [TypedNumbers] int e, [TypedNumbers] int[] f, [Lists] List<int> g, [Numbers] int h,
			              [TypedLists] IEnumerable<string> i) { }

			          [Data]
			          public void Generic<T>([Any] T a, [Max] T b, [Name] T c, [TypedNumbers] T[] d) { }

			          [Data]
			          public void Constrained<TStruct>([TypedNumbers] TStruct a) where TStruct : struct { }
			      }

			      [Data]
			      public class ClassTests<TClass>
			      {
			          public ClassTests([TypedNumbers] TClass a, [Lists] TClass b) { }
			      }

			      {{ValueProviders}}

			      {{DataAttribute}}
			  }

			  {{Markers}}

			  {{ValueProviderTypes}}
			  """
		);

	[Test]
	public async Task WhenValueCollectionIsDeclaredAsACollectionOfItsOwnType_ShouldNotBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			$$"""
			  #nullable enable
			  namespace MyCode
			  {
			      using System.Collections.Generic;
			      using Mockolate.Integrations;

			      {{SelfCollections}}

			      public sealed class TypedNodeAttribute : System.Attribute, Mockolate.IParameterValueProvider<Node>
			      {
			          public Node ProvideValue(Mockolate.ParameterValueContext context) => new();
			      }

			      public sealed class TypedNodeArrayAttribute : System.Attribute, Mockolate.IParameterValueProvider<NodeArray>
			      {
			          public NodeArray ProvideValue(Mockolate.ParameterValueContext context) => new();
			      }

			      public sealed class TypedCellAttribute : System.Attribute, Mockolate.IParameterValueProvider<Cell?>
			      {
			          public Cell? ProvideValue(Mockolate.ParameterValueContext context) => null;
			      }

			      [Mockolate.ProvidesValuesFor(typeof(Node), typeof(ValueArray))]
			      public sealed class NodesAttribute : System.Attribute, Mockolate.IParameterValueProvider
			      {
			          public object? ProvideValue(Mockolate.ParameterValueContext context) => null;
			      }

			      [Mockolate.ProvidesValuesFor(typeof(Tree<>))]
			      public sealed class TreesAttribute : System.Attribute, Mockolate.IParameterValueProvider
			      {
			          public object? ProvideValue(Mockolate.ParameterValueContext context) => null;
			      }

			      public class Tests
			      {
			          [Data]
			          public void ValueFrom([ValueFrom(nameof(Root))] Node a, [ValueFrom(nameof(Nodes))] Node b,
			              [ValueFrom(nameof(Values))] Value c, [ValueFrom(nameof(Root))] object d,
			              [ValueFrom(nameof(Nodes))] IEnumerable<Node> e, [ValueFrom(nameof(Item))] IItem f,
			              [ValueFrom(nameof(Folder))] IItem g, [ValueFrom(nameof(Numbers))] Tree<int> h,
			              [ValueFrom(nameof(Numbers))] object i, [ValueFrom(nameof(Cell))] Cell j,
			              [ValueFrom(nameof(Cell))] System.ValueType k, [ValueFrom(nameof(Values))] Value? l,
			              [ValueFrom(nameof(Bundle))] object m, [ValueFrom(nameof(Bundle))] KeyValuePair<string, Node> n,
			              [ValueFrom(nameof(Entries))] Entry o, [ValueFrom(nameof(Disposables))] System.IDisposable p) { }

			          [Data]
			          public void Provider([TypedNode] Node a, [TypedNode] object b, [TypedNodeArray] Node c,
			              [TypedNodeArray] IEnumerable<Node> d, [TypedCell] object e, [TypedCell] Cell? f, [Nodes] Node g,
			              [Nodes] object h, [Nodes] Value i, [Trees] object j, [Trees] System.Collections.IEnumerable k) { }

			          [Data]
			          public void Generic<T>([ValueFrom(nameof(Root))] T a, [ValueFrom(nameof(Nodes))] IEnumerable<T> b,
			              [TypedNode] T c, [Nodes] T d, [Trees] T e) { }

			          private static Node Root => new();
			          private static NodeArray Nodes => new();
			          private static ValueArray Values => new();
			          private static IItem Item => new Folder();
			          private static Folder Folder => new();
			          private static Tree<int> Numbers => new();
			          private static Cell Cell => default;
			          private static Bundle Bundle => new();
			          private static EntryList Entries => new();
			          private static Disposables Disposables => new();
			      }

			      {{DataAttribute}}
			  }

			  {{Markers}}

			  {{ValueProviderTypes}}
			  """
		);

	[Test]
	public async Task WhenValueCollectionOnlyFitsItsElementsByATypeArgumentOrAsObject_ShouldBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			$$"""
			  #nullable enable
			  namespace MyCode
			  {
			      using System.Collections;
			      using System.Collections.Generic;
			      using Mockolate.Integrations;

			      {{SelfCollections}}

			      public sealed class Objects : List<object>;

			      public sealed class DynamicList : List<dynamic>;

			      public sealed class RowSet : List<IEnumerable<object>>;

			      public sealed class Batches : List<IEnumerable>;

			      public sealed class Wrapper<T> : List<T>, System.IDisposable
			      {
			          public void Dispose() { }
			      }

			      public interface IVariant<out T> : IEnumerable<IVariant<object>> where T : class;

			      public sealed class TypedListsAsObjectsAttribute : System.Attribute, Mockolate.IParameterValueProvider<List<object>>
			      {
			          public List<object> ProvideValue(Mockolate.ParameterValueContext context) => [];
			      }

			      public sealed class TypedNodeArraysAttribute : System.Attribute, Mockolate.IParameterValueProvider<Node[]>
			      {
			          public Node[] ProvideValue(Mockolate.ParameterValueContext context) => [];
			      }

			      public class Tests
			      {
			          [Data]
			          public void ValueFrom([ValueFrom(nameof(Numbers))] object {|#0:a|},
			              [ValueFrom(nameof(ObjectList))] object {|#1:b|}, [ValueFrom(nameof(Rows))] object[] {|#2:c|},
			              [ValueFrom(nameof(Enumerables))] IEnumerable {|#3:d|}, [ValueFrom(nameof(Objects))] object {|#4:e|},
			              [ValueFrom(nameof(Sequences))] IEnumerable<object> {|#5:f|},
			              [ValueFrom(nameof(NodeArrays))] object {|#6:g|}, [ValueFrom(nameof(NodeArrays))] IEnumerable<Node> {|#7:h|},
			              [ValueFrom(nameof(Dynamics))] object {|#8:i|}, [ValueFrom(nameof(RowSets))] IEnumerable<object> {|#11:j|},
			              [ValueFrom(nameof(Batches))] IEnumerable {|#12:k|},
			              [ValueFrom(nameof(Wrappers))] System.IDisposable {|#13:l|},
			              [ValueFrom(nameof(Variants))] object {|#14:m|}) { }

			          [Data]
			          public void Provider([TypedListsAsObjects] object {|#9:a|}, [TypedNodeArrays] object {|#10:b|}) { }

			          private static int[] Numbers => [];
			          private static List<object> ObjectList => [];
			          private static object[][] Rows => [];
			          private static List<IEnumerable> Enumerables => [];
			          private static Objects Objects => [];
			          private static IEnumerable<IEnumerable<object>> Sequences => [];
			          private static Node[] NodeArrays => [];
			          private static DynamicList Dynamics => [];
			          private static RowSet RowSets => [];
			          private static Batches Batches => [];
			          private static Wrapper<System.IDisposable> Wrappers => [];
			          private static IVariant<string> Variants => null!;
			      }

			      {{DataAttribute}}
			  }

			  {{Markers}}

			  {{ValueProviderTypes}}
			  """,
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(0).WithArguments("a", "int[]"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(1)
				.WithArguments("b", "System.Collections.Generic.List<object>"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(2).WithArguments("c", "object[][]"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(3)
				.WithArguments("d", "System.Collections.Generic.List<System.Collections.IEnumerable>"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(4).WithArguments("e", "MyCode.Objects"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(5)
				.WithArguments("f", "System.Collections.Generic.IEnumerable<System.Collections.Generic.IEnumerable<object>>"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(6).WithArguments("g", "MyCode.Node[]"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(7).WithArguments("h", "MyCode.Node[]"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(8)
				.WithArguments("i", "MyCode.DynamicList"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(9)
				.WithArguments("a", "System.Collections.Generic.List<object>"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(10).WithArguments("b", "MyCode.Node[]"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(11).WithArguments("j", "MyCode.RowSet"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(12).WithArguments("k", "MyCode.Batches"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(13)
				.WithArguments("l", "MyCode.Wrapper<System.IDisposable>"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AmbiguousValueCollectionRule).WithLocation(14)
				.WithArguments("m", "MyCode.IVariant<string>")
		);

	[Test]
	public async Task WhenAsDefaultParametersHaveTheSameTypeOrAreNotShared_ShouldBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			$$"""
			  #nullable enable
			  namespace MyCode
			  {
			      using Mockolate.Integrations;

			      public interface IDep { }

			      public class Tests
			      {
			          [Data]
			          public void Test([AsDefault] IDep a, [AsDefault] IDep? {|#0:b|}, [AsDefault, NotShared] int {|#1:c|}) { }

			          [Data]
			          public void Valid([AsDefault] IDep a, [AsDefault] int b, [AsDefault] int? c, [NotShared] IDep d) { }

			          [Other]
			          public void NoDataSource([AsDefault] IDep a, [AsDefault] IDep b) { }
			      }

			      {{DataAttribute}}
			  }

			  {{Markers}}
			  """,
			Verifier.Diagnostic(MockDataSourceAnalyzer.AsDefaultParameterRule).WithLocation(0)
				.WithArguments("b", "is used for 'MyCode.IDep' like the [AsDefault] parameter 'a'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AsDefaultParameterRule).WithLocation(1)
				.WithArguments("c", "is also marked [NotShared]")
		);

	[Test]
	public async Task WhenAsDefaultParametersShareADeclaredType_ShouldBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			$$"""
			  #nullable enable
			  namespace MyCode
			  {
			      using Mockolate.Integrations;

			      public interface IDep { }
			      public interface IOther { }
			      public sealed class Fake : IDep, IOther { }

			      public class Tests
			      {
			          [Data]
			          public void SameDeclaredType([AsDefault(typeof(IDep))] Fake a, [AsDefault<IOther, IDep>] Fake {|#0:b|}) { }

			          [Data]
			          public void DeclaredTypeOfAnother([AsDefault] IDep a, [AsDefault<IDep>] Fake {|#1:b|}) { }

			          [Data]
			          public void SameOwnType([AsDefault] Fake a, [AsDefault(typeof(IDep))] Fake {|#2:b|}) { }

			          [Data]
			          public void Valid([AsDefault(typeof(IDep))] Fake a, [AsDefault<IOther>] IOther? b, IDep c) { }
			      }

			      {{DataAttribute}}
			  }

			  {{Markers}}
			  """,
			Verifier.Diagnostic(MockDataSourceAnalyzer.AsDefaultParameterRule).WithLocation(0)
				.WithArguments("b", "is used for 'MyCode.Fake' like the [AsDefault] parameter 'a'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AsDefaultParameterRule).WithLocation(1)
				.WithArguments("b", "is used for 'MyCode.IDep' like the [AsDefault] parameter 'a'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AsDefaultParameterRule).WithLocation(2)
				.WithArguments("b", "is used for 'MyCode.Fake' like the [AsDefault] parameter 'a'")
		);

	[Test]
	public async Task WhenAsDefaultParameterIsNotAssignableToADeclaredType_ShouldBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			$$"""
			  #nullable enable
			  namespace MyCode
			  {
			      using Mockolate.Integrations;

			      public interface IDep { }
			      public sealed class Fake : IDep { }

			      public class Tests
			      {
			          [Data]
			          public void Test([AsDefault(typeof(IDep), typeof(string))] Fake {|#0:a|}, [AsDefault<IDep>] int {|#1:b|},
			              [AsDefault<long?>] int {|#2:c|}, [AsDefault<System.IComparable>] int? {|#3:d|},
			              [AsDefault(typeof(IDep), null)] Fake {|#4:e|}) { }

			          [Data]
			          public void Valid([AsDefault(typeof(IDep), typeof(object))] Fake a,
			              [AsDefault<System.IComparable>] int b, [AsDefault(typeof(long?))] long c,
			              [AsDefault(null)] string d) { }

			          [Data]
			          public void ValidNullable([AsDefault<object>] int? a) { }

			          [Data]
			          public void ValidNullableValueType([AsDefault<System.ValueType>] int? a) { }

			          [Data]
			          public void ValidForeignAttribute([AsDefault, Other.Foreign(typeof(string))] IDep a) { }
			      }

			      {{DataAttribute}}
			  }

			  namespace Other
			  {
			      public abstract class AsDefaultParameterAttribute : System.Attribute;

			      public sealed class ForeignAttribute : AsDefaultParameterAttribute
			      {
			          public ForeignAttribute(System.Type type) { }
			      }
			  }

			  {{Markers}}
			  """,
			Verifier.Diagnostic(MockDataSourceAnalyzer.AsDefaultParameterRule).WithLocation(0)
				.WithArguments("a", "is not assignable to 'string'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AsDefaultParameterRule).WithLocation(1)
				.WithArguments("b", "is not assignable to 'MyCode.IDep'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AsDefaultParameterRule).WithLocation(2)
				.WithArguments("c", "is not assignable to 'long?'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AsDefaultParameterRule).WithLocation(3)
				.WithArguments("d", "is not assignable to 'System.IComparable'"),
			Verifier.Diagnostic(MockDataSourceAnalyzer.AsDefaultParameterRule).WithLocation(4)
				.WithArguments("e", "is not assignable to 'null'")
		);
}
