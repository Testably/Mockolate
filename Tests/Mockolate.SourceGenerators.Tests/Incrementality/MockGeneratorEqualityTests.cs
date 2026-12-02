using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Mockolate.SourceGenerators.Entities;
using Attribute = Mockolate.SourceGenerators.Entities.Attribute;

namespace Mockolate.SourceGenerators.Tests.Incrementality;

/// <summary>
///     Direct coverage for the <c>Equals</c>/<c>GetHashCode</c> implementations on
///     <see cref="RefStructAggregate" /> and <see cref="NamedMock" />. Roslyn's incremental
///     generator pipeline does invoke these (during cache lookup), but coverage instrumentation
///     of those internal Roslyn calls is unreliable; these unit tests pin the contract.
/// </summary>
public sealed partial class MockGeneratorEqualityTests
{
	public sealed class AttributeTests
	{
		[Test]
		[Arguments("""[Marker(@"\d+")]""", """[Marker(@"\d")]""")]
		[Arguments("[Marker(-1)]", "[Marker(-1L)]")]
		[Arguments("[Marker(1D)]", "[Marker(1F)]")]
		[Arguments("[Marker(typeof(int))]", "[Marker(typeof(int?))]")]
		[Arguments("[Marker(new[] { 1, 2, })]", "[Marker(new[] { 1, 3, })]")]
		[Arguments("[Marker(Named = 1)]", "[Marker(Named = 2)]")]
		[Arguments("[Marker(Named = 1)]", "[Marker(Other = 1)]")]
		[Arguments("[Marker(1)]", "[Marker(Named = 1)]")]
		public async Task Equals_WithDifferingArguments_ShouldBeFalse(string left, string right)
		{
			Attribute a = CreateAttribute(left);
			Attribute b = CreateAttribute(right);

			await That(a.Equals(b)).IsFalse();
		}

		[Test]
		[Arguments("""[Marker(@"\d+", Named = "a\nb")]""")]
		[Arguments("[Marker(new object[] { -1, 'x', double.NaN, typeof(int), DayOfWeek.Monday, null, }, Named = new[] { typeof(string), })]")]
		public async Task Equals_WithEqualArguments_ShouldBeTrue(string attribute)
		{
			Attribute a = CreateAttribute(attribute);
			Attribute b = CreateAttribute(attribute);

			await That(a.Equals(b)).IsTrue()
				.Because("the attributes come from different compilations, as in two runs of the incremental generator");
			await That(a.GetHashCode()).IsEqualTo(b.GetHashCode());
		}

		private static Attribute CreateAttribute(string attribute)
		{
			SyntaxTree tree = CSharpSyntaxTree.ParseText($$"""
			                                               using System;

			                                               public interface IFoo
			                                               {
			                                                   {{attribute}}
			                                                   void MyMethod();
			                                               }

			                                               public class MarkerAttribute : Attribute
			                                               {
			                                                   public MarkerAttribute() { }
			                                                   public MarkerAttribute(object value) { }
			                                                   public object Named { get; set; }
			                                                   public object Other { get; set; }
			                                               }
			                                               """);
			CSharpCompilation compilation = CSharpCompilation.Create(
				"TestAssembly",
				[tree,],
				[MetadataReference.CreateFromFile(typeof(object).Assembly.Location),],
				new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
			AttributeData attributeData = compilation.GetTypeByMetadataName("IFoo")!
				.GetMembers("MyMethod")[0].GetAttributes()[0];
			return new Attribute(attributeData);
		}
	}

	public sealed class LoggerMockNamesTests
	{
		[Test]
		public async Task Equals_WithEqualContent_ShouldBeTrue()
		{
			LoggerMockNames a = new("ILogger",
				new EquatableArray<(string CategoryType, string Name)>([("global::MyCode.A", "ILogger_A"),]));
			LoggerMockNames b = new("ILogger",
				new EquatableArray<(string CategoryType, string Name)>([("global::MyCode.A", "ILogger_A"),]));

			await That(a.Equals(b)).IsTrue();
			await That(a.GetHashCode()).IsEqualTo(b.GetHashCode());
		}

		[Test]
		public async Task Equals_WithDifferingLoggerName_ShouldBeFalse()
		{
			LoggerMockNames a = new("ILogger", new EquatableArray<(string CategoryType, string Name)>([]));
			LoggerMockNames b = new("ILogger_1", new EquatableArray<(string CategoryType, string Name)>([]));

			await That(a.Equals(b)).IsFalse();
		}

		[Test]
		public async Task Equals_WithDifferingCategoryLoggers_ShouldBeFalse()
		{
			LoggerMockNames a = new("ILogger",
				new EquatableArray<(string CategoryType, string Name)>([("global::MyCode.A", "ILogger_A"),]));
			LoggerMockNames b = new("ILogger",
				new EquatableArray<(string CategoryType, string Name)>([("global::MyCode.B", "ILogger_B"),]));

			await That(a.Equals(b)).IsFalse();
		}
	}

	public sealed class MockClassConstructorDependenciesTests
	{
		[Test]
		public async Task Equals_WithEqualDependencies_ShouldBeTrue()
		{
			MockClass a = CreateMockClass("public interface IFoo { void M(); }");
			MockClass b = CreateMockClass("public interface IFoo { void M(); }");

			await That(a.Equals(b)).IsTrue();
			await That(a.GetHashCode()).IsEqualTo(b.GetHashCode());
		}

		[Test]
		public async Task Equals_WithDifferingMockability_ShouldBeFalse()
		{
			MockClass a = CreateMockClass("public interface IFoo { void M(); }");
			MockClass b = CreateMockClass("public interface IFoo { [System.Obsolete] void M(); }");

			await That(a.ConstructorDependencies!.Value.AsArray()[0].MockTypeFullName).IsEqualTo("global::A.IFoo");
			await That(b.ConstructorDependencies!.Value.AsArray()[0].MockTypeFullName).IsNull();
			await That(a.Equals(b)).IsFalse();
		}

		private static MockClass CreateMockClass(string dependency)
		{
			CSharpCompilation compilation = CSharpCompilation.Create("test",
				[
					CSharpSyntaxTree.ParseText($$"""
					                             namespace A;
					                             {{dependency}}
					                             public class Svc { public Svc(IFoo foo, int count) { } }
					                             """),
				],
				[MetadataReference.CreateFromFile(typeof(object).Assembly.Location),]);
			return new MockClass([compilation.GetTypeByMetadataName("A.Svc")!,], compilation);
		}
	}

	public sealed class DataSourceCreationTests
	{
		[Test]
		public async Task Equals_WithEqualContent_ShouldBeTrue()
		{
			DataSourceCreation a = Create("global::A.Sut", "string");
			DataSourceCreation b = Create("global::A.Sut", "string");

			await That(a.Equals(b)).IsTrue();
			await That(a.GetHashCode()).IsEqualTo(b.GetHashCode());
		}

		[Test]
		public async Task Equals_WithDifferingClass_ShouldBeFalse()
		{
			DataSourceCreation a = Create("global::A.Sut", "string");
			DataSourceCreation b = Create("global::B.Sut", "string");

			await That(a.Equals(b)).IsFalse();
		}

		[Test]
		public async Task Equals_WithDifferingParameter_ShouldBeFalse()
		{
			DataSourceCreation a = Create("global::A.Sut", "string");
			DataSourceCreation b = Create("global::A.Sut", "int");

			await That(a.Equals(b)).IsFalse();
		}

		[Test]
		public async Task Equals_WithDifferingIsCreatable_ShouldBeFalse()
		{
			DataSourceCreation a = Create("global::A.Sut", "string");
			DataSourceCreation b = Create("global::A.Sut", "string", isCreatable: true);

			await That(a.Equals(b)).IsFalse();
		}

		[Test]
		public async Task Equals_WithDifferingMockedType_ShouldBeFalse()
		{
			DataSourceCreation a = Create("global::A.Sut", "string");
			DataSourceCreation b = Create("global::A.Sut", "string", mockedType: "global::A.IOther");

			await That(a.Equals(b)).IsFalse();
		}

		[Test]
		public async Task Equals_WithDifferingValueType_ShouldBeFalse()
		{
			DataSourceCreation a = Create("global::A.Sut", "string");
			DataSourceCreation b = Create("global::A.Sut", "string", valueType: "long");

			await That(a.Equals(b)).IsFalse();
		}

		[Test]
		public async Task Equals_WithDifferingDeferredType_ShouldBeFalse()
		{
			DataSourceCreation a = Create("global::A.Sut", "string");
			DataSourceCreation b = Create("global::A.Sut", "string", deferredType: "global::A.Other");

			await That(a.Equals(b)).IsFalse();
		}

		[Test]
		public async Task Equals_WithDifferingValueFromClass_ShouldBeFalse()
		{
			DataSourceCreation a = Create("global::A.Sut", "string");
			DataSourceCreation b = Create("global::A.Sut", "string", valueFromClass: "\"A.OtherTests\", \"A\"");

			await That(a.Equals(b)).IsFalse();
		}

		[Test]
		public async Task Equals_WithDifferingIsMockedLast_ShouldBeFalse()
		{
			DataSourceCreation a = Create("global::A.Sut", "string");
			DataSourceCreation b = Create("global::A.Sut", "string", isMockedLast: true);

			await That(a.Equals(b)).IsFalse();
		}

		[Test]
		public async Task Equals_WithDifferingLocation_ShouldBeFalse()
		{
			DataSourceCreation a = Create("global::A.Sut", "string");
			DataSourceCreation b = Create("global::A.Sut", "string", start: 5);

			await That(a.Equals(b)).IsFalse();
		}

		[Test]
		public async Task Equals_WithDifferingIsMock_ShouldBeFalse()
		{
			DataSourceCreation a = Create("global::A.Sut", "string");
			DataSourceCreation b = Create("global::A.Sut", "string", isMock: true);

			await That(a.Equals(b)).IsFalse();
		}

		private static DataSourceCreation Create(string className, string parameterType, bool isCreatable = false,
			bool isMockedLast = false, string mockedType = "global::A.IDependency", string valueType = "int",
			int start = 1, bool isMock = false, string deferredType = "global::A.Sut",
			string valueFromClass = "\"A.Tests\", \"A\"")
			=> new(
				new EquatableArray<DataSourceClass>([
					new DataSourceClass(className, new EquatableArray<DataSourceParameter>([
						new DataSourceParameter(parameterType, "value", false, isMockedLast, false, null, isCreatable, false),
					]), isMock),
				]),
				new EquatableArray<string>([mockedType,]),
				new EquatableArray<string>(["global::System.IServiceProvider",]),
				new EquatableArray<string>([valueType,]),
				new EquatableArray<string>([deferredType,]),
				new EquatableArray<string>([valueFromClass,]),
				new EquatableArray<MockClass>([]),
				new CreateMockLocation("File.cs", start, 2));
	}

	public sealed class DataSourceMemberCandidateTests
	{
		[Test]
		public async Task Equals_WithEqualContent_ShouldBeTrue()
		{
			DataSourceMemberCandidate a = new(new EquatableArray<string>(["Test", "Data",]), new CreateMockLocation("File.cs", 1, 2));
			DataSourceMemberCandidate b = new(new EquatableArray<string>(["Test", "Data",]), new CreateMockLocation("File.cs", 1, 2));

			await That(a.Equals(b)).IsTrue();
			await That(a.GetHashCode()).IsEqualTo(b.GetHashCode());
		}

		[Test]
		public async Task Equals_WithDifferingAttributeNames_ShouldBeFalse()
		{
			DataSourceMemberCandidate a = new(new EquatableArray<string>(["Test",]), new CreateMockLocation("File.cs", 1, 2));
			DataSourceMemberCandidate b = new(new EquatableArray<string>(["Data",]), new CreateMockLocation("File.cs", 1, 2));

			await That(a.Equals(b)).IsFalse();
		}

		[Test]
		public async Task Equals_WithDifferingLocation_ShouldBeFalse()
		{
			DataSourceMemberCandidate a = new(new EquatableArray<string>(["Test",]), new CreateMockLocation("File.cs", 1, 2));
			DataSourceMemberCandidate b = new(new EquatableArray<string>(["Test",]), new CreateMockLocation("File.cs", 5, 2));

			await That(a.Equals(b)).IsFalse();
		}
	}

	public sealed class RefStructAggregateTests
	{
		[Test]
		public async Task Equals_WithObjectOfAnotherType_ShouldBeFalse()
		{
			RefStructAggregate a = new(
				new EquatableArray<MethodSetupKey>([]),
				new EquatableArray<RefStructIndexerSetup>([]));

			// ReSharper disable once SuspiciousTypeConversion.Global
			await That(a.Equals("not an aggregate")).IsFalse();
		}

		[Test]
		public async Task Equals_WithDifferingIndexerSetups_ShouldBeFalse()
		{
			RefStructAggregate a = new(
				new EquatableArray<MethodSetupKey>([]),
				new EquatableArray<RefStructIndexerSetup>([new RefStructIndexerSetup(5, true, false),]));
			RefStructAggregate b = new(
				new EquatableArray<MethodSetupKey>([]),
				new EquatableArray<RefStructIndexerSetup>([new RefStructIndexerSetup(5, false, true),]));

			await That(a.Equals(b)).IsFalse();
		}

		[Test]
		public async Task Equals_WithDifferingMethodSetups_ShouldBeFalse()
		{
			RefStructAggregate a = new(
				new EquatableArray<MethodSetupKey>([new MethodSetupKey(5, false),]),
				new EquatableArray<RefStructIndexerSetup>([]));
			RefStructAggregate b = new(
				new EquatableArray<MethodSetupKey>([new MethodSetupKey(6, false),]),
				new EquatableArray<RefStructIndexerSetup>([]));

			await That(a.Equals(b)).IsFalse();
			await That(a.Equals((object)b)).IsFalse();
		}

		[Test]
		public async Task Equals_WithEqualMethodAndIndexerSetups_ShouldBeTrue()
		{
			RefStructAggregate a = new(
				new EquatableArray<MethodSetupKey>([new MethodSetupKey(5, false), new MethodSetupKey(6, true),]),
				new EquatableArray<RefStructIndexerSetup>([new RefStructIndexerSetup(5, true, false),]));
			RefStructAggregate b = new(
				new EquatableArray<MethodSetupKey>([new MethodSetupKey(5, false), new MethodSetupKey(6, true),]),
				new EquatableArray<RefStructIndexerSetup>([new RefStructIndexerSetup(5, true, false),]));

			await That(a.Equals(b)).IsTrue();
			await That(a.Equals((object)b)).IsTrue();
			await That(a.GetHashCode()).IsEqualTo(b.GetHashCode());
		}

		[Test]
		public async Task Equals_WithNull_ShouldBeFalse()
		{
			RefStructAggregate a = new(
				new EquatableArray<MethodSetupKey>([]),
				new EquatableArray<RefStructIndexerSetup>([]));

			await That(a.Equals(null)).IsFalse();
			await That(a!.Equals((object?)null)).IsFalse();
		}
	}

	public sealed class NamedMockTests
	{
		[Test]
		public async Task Equals_WithDifferingAdditionalClasses_ShouldBeFalse()
		{
			MockClass mc = CreateMockClass();
			NamedMock a = new("F", "P", mc,
				new EquatableArray<NamedClass>([new NamedClass("A", mc),]));
			NamedMock b = new("F", "P", mc,
				new EquatableArray<NamedClass>([new NamedClass("B", mc),]));

			await That(a.Equals(b)).IsFalse();
		}

		[Test]
		public async Task Equals_WithAdditionalClassesNullOnOnlyOneSide_ShouldBeFalse()
		{
			MockClass mc = CreateMockClass();
			NamedMock withAdditional = new("F", "P", mc,
				new EquatableArray<NamedClass>([new NamedClass("X", mc),]));
			NamedMock withNull = new("F", "P", mc, null);

			await That(withAdditional.Equals(withNull)).IsFalse();
			await That(withNull.Equals(withAdditional)).IsFalse();
		}

		[Test]
		public async Task Equals_WithAdditionalClassesNullOnBothSides_ShouldBeTrue()
		{
			MockClass mc = CreateMockClass();
			NamedMock a = new("F", "P", mc, null);
			NamedMock b = new("F", "P", mc, null);

			await That(a.Equals(b)).IsTrue();
		}

		[Test]
		public async Task Equals_WithDifferingFileName_ShouldBeFalse()
		{
			MockClass mc = CreateMockClass();
			NamedMock a = new("File1", "Parent", mc, null);
			NamedMock b = new("File2", "Parent", mc, null);

			await That(a.Equals(b)).IsFalse();
		}

		[Test]
		public async Task Equals_WithDifferingMockClass_ShouldBeFalse()
		{
			MockClass mcA = CreateMockClass();
			MockClass mcB = CreateMockClass(
				"public interface IBar { void M(); }",
				"IBar");
			NamedMock a = new("File", "Parent", mcA, null);
			NamedMock b = new("File", "Parent", mcB, null);

			await That(a.Equals(b)).IsFalse();
		}

		[Test]
		public async Task Equals_WithDifferingParentName_ShouldBeFalse()
		{
			MockClass mc = CreateMockClass();
			NamedMock a = new("File", "Parent1", mc, null);
			NamedMock b = new("File", "Parent2", mc, null);

			await That(a.Equals(b)).IsFalse();
		}

		[Test]
		public async Task Equals_WithEqualContent_ShouldBeTrue()
		{
			MockClass mc = CreateMockClass();
			NamedMock a = new("File1", "Parent1", mc, null);
			NamedMock b = new("File1", "Parent1", mc, null);

			await That(a.Equals(b)).IsTrue();
			await That(a.Equals((object)b)).IsTrue();
			await That(a.GetHashCode()).IsEqualTo(b.GetHashCode());
		}

		[Test]
		public async Task Equals_WithNull_ShouldBeFalse()
		{
			MockClass mc = CreateMockClass();
			NamedMock a = new("F", "P", mc, null);

			await That(a.Equals(null)).IsFalse();
			await That(a!.Equals((object?)null)).IsFalse();
		}

		[Test]
		public async Task GetHashCode_WithAdditionalClassesNullOnOnlyOneSide_ShouldDiffer()
		{
			MockClass mc = CreateMockClass();
			NamedMock withAdditional = new("F", "P", mc,
				new EquatableArray<NamedClass>([new NamedClass("X", mc),]));
			NamedMock withNull = new("F", "P", mc, null);

			await That(withAdditional.GetHashCode()).IsNotEqualTo(withNull.GetHashCode())
				.Because("AdditionalClasses takes part in the hash code");
		}

		private static MockClass CreateMockClass(string source = "public interface IFoo { void M(); }",
			string typeName = "IFoo")
		{
			SyntaxTree tree = CSharpSyntaxTree.ParseText(source);
			CSharpCompilation compilation = CSharpCompilation.Create("test",
				[tree,],
				[MetadataReference.CreateFromFile(typeof(object).Assembly.Location),]);
			INamedTypeSymbol symbol = compilation.GetTypeByMetadataName(typeName)!;
			return new MockClass([symbol,], compilation);
		}
	}
}
