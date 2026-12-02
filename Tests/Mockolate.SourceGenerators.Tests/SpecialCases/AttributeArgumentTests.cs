using System.Globalization;
using Microsoft.CodeAnalysis;

namespace Mockolate.SourceGenerators.Tests.SpecialCases;

public sealed partial class AttributeArgumentTests
{
	[Test]
	[Arguments("@\"\\d+\"", "\"\\\\d+\"")]
	[Arguments("@\"C:\\temp\\new\"", "\"C:\\\\temp\\\\new\"")]
	[Arguments("\"a\\nb\\r\\tc\\0d\"", "\"a\\nb\\r\\tc\\0d\"")]
	[Arguments("\"a\\\"b'c\"", "\"a\\\"b'c\"")]
	[Arguments("\"{0}\\u2028\"", "\"{0}\\u2028\"")]
	[Arguments("\"\"", "\"\"")]
	[Arguments("'\\''", "'\\''")]
	[Arguments("'\"'", "'\"'")]
	[Arguments("'\\\\'", "'\\\\'")]
	[Arguments("'\\n'", "'\\n'")]
	[Arguments("'\\0'", "'\\0'")]
	[Arguments("char.MaxValue", "'\\uffff'")]
	public async Task StringOrCharacter_ShouldBeEscaped(string argument, string expected)
	{
		GeneratorResult result = Generate($"[Marker({argument})]");

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains($"[global::MyCode.Marker((object){expected})]");
	}

	[Test]
	[Arguments("double.NaN", "double.NaN")]
	[Arguments("double.PositiveInfinity", "double.PositiveInfinity")]
	[Arguments("double.NegativeInfinity", "double.NegativeInfinity")]
	[Arguments("double.MaxValue", "1.7976931348623157E+308D")]
	[Arguments("double.Epsilon", "4.94065645841247E-324D")]
	[Arguments("0.1 + 0.2", "0.30000000000000004D")]
	[Arguments("float.Epsilon", "1.401298E-45F")]
	[Arguments("1.0000001F", "1.0000001F")]
	[Arguments("1D", "1D")]
	[Arguments("-0D", "-0D")]
	[Arguments("-1.5", "-1.5D")]
	[Arguments("0.84551240822557006", "0.8455124082255701D")]
	[Arguments("-0F", "-0F")]
	[Arguments("float.NaN", "float.NaN")]
	[Arguments("float.PositiveInfinity", "float.PositiveInfinity")]
	[Arguments("float.NegativeInfinity", "float.NegativeInfinity")]
	[Arguments("float.MinValue", "-3.4028235E+38F")]
	[Arguments("1F", "1F")]
	[Arguments("true", "true")]
	[Arguments("byte.MaxValue", "(byte)255")]
	[Arguments("sbyte.MinValue", "(sbyte)-128")]
	[Arguments("short.MinValue", "(short)-32768")]
	[Arguments("ushort.MaxValue", "(ushort)65535")]
	[Arguments("int.MinValue", "-2147483648")]
	[Arguments("uint.MaxValue", "4294967295u")]
	[Arguments("long.MinValue", "-9223372036854775808L")]
	[Arguments("long.MaxValue", "9223372036854775807L")]
	[Arguments("ulong.MaxValue", "18446744073709551615uL")]
	public async Task NumberOrBoolean_ShouldKeepItsTypeAndValue(string argument, string expected)
	{
		GeneratorResult result = Generate($"[Marker({argument})]");

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains($"[global::MyCode.Marker((object){expected})]");
	}

	[Test]
	[Arguments("Level.Negative", "(global::MyCode.Level)(-5)")]
	[Arguments("Level.None", "(global::MyCode.Level)0")]
	[Arguments("(Level)42", "(global::MyCode.Level)42")]
	[Arguments("Flags.First | Flags.Third", "(global::MyCode.Flags)5")]
	[Arguments("LongLevel.Lowest", "(global::MyCode.LongLevel)(-9223372036854775808)")]
	[Arguments("ULongLevel.Highest", "(global::MyCode.ULongLevel)18446744073709551615")]
	[Arguments("SByteLevel.Lowest", "(global::MyCode.SByteLevel)(-128)")]
	[Arguments("Container<int>.NestedLevel.Negative", "(global::MyCode.Container<int>.NestedLevel)(-1)")]
	public async Task Enum_ShouldBeCastFromItsUnderlyingValue(string argument, string expected)
	{
		GeneratorResult result = Generate($"[Marker({argument})]");

		await That(result.Diagnostics).IsEmpty()
			.Because("the cast of a negative value needs parentheses (CS0075)");
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains($"[global::MyCode.Marker((object){expected})]");
	}

	[Test]
	[Arguments("typeof(int)", "typeof(int)")]
	[Arguments("typeof(int?)", "typeof(int?)")]
	[Arguments("typeof(Nullable<>)", "typeof(global::System.Nullable<>)")]
	[Arguments("typeof(string[])", "typeof(string[])")]
	[Arguments("typeof(int[,][])", "typeof(int[,][])")]
	[Arguments("typeof(void)", "typeof(void)")]
	[Arguments("typeof(List<>)", "typeof(global::System.Collections.Generic.List<>)")]
	[Arguments("typeof(Dictionary<,>)", "typeof(global::System.Collections.Generic.Dictionary<,>)")]
	[Arguments("typeof(Dictionary<string, List<int?>>)",
		"typeof(global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<int?>>)")]
	[Arguments("typeof(Container<>.Nested)", "typeof(global::MyCode.Container<>.Nested)")]
	[Arguments("typeof(Container<>.Nested<>)", "typeof(global::MyCode.Container<>.Nested<>)")]
	[Arguments("typeof(Container<string>.Nested<int[]>)", "typeof(global::MyCode.Container<string>.Nested<int[]>)")]
	[Arguments("typeof(@class)", "typeof(global::MyCode.@class)")]
	public async Task Type_ShouldBeFullyQualified(string argument, string expected)
	{
		GeneratorResult result = Generate($"[Marker({argument})]");

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains($"[global::MyCode.Marker((object){expected})]");
	}

	[Test]
	[Arguments("Named = new[] { 1, -2, }", "Named = new int[]{1, -2}")]
	[Arguments(
		"Named = new object[] { 1, (short)-2, 3L, 4D, \"a\\\\b\", '\\'', null, typeof(List<>), Level.Negative, new[] { \"\\t\", }, }",
		"Named = new object[]{1, (short)-2, 3L, 4D, \"a\\\\b\", '\\'', (object)null, typeof(global::System.Collections.Generic.List<>), (global::MyCode.Level)(-5), new string[]{\"\\t\"}}")]
	[Arguments("Named = new object[0]", "Named = new object[]{}")]
	[Arguments("Types = new[] { typeof(List<>), typeof(int), }",
		"Types = new global::System.Type[]{typeof(global::System.Collections.Generic.List<>), typeof(int)}")]
	[Arguments("Types = new Type[0]", "Types = new global::System.Type[]{}")]
	[Arguments("Levels = new[] { Level.Negative, (Level)42, }",
		"Levels = new global::MyCode.Level[]{(global::MyCode.Level)(-5), (global::MyCode.Level)42}")]
	[Arguments("Texts = new[] { @\"\\d+\", null, }", "Texts = new string[]{\"\\\\d+\", (string)null}")]
	public async Task Array_ShouldSerializeEachElementByItsKind(string arguments, string expected)
	{
		GeneratorResult result = Generate($"[Marker({arguments})]");

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains($"[global::MyCode.Marker({expected})]");
	}

	[Test]
	[Arguments("1, 2D, \"a\"", "new object[]{1, 2D, \"a\"}")]
	[Arguments("", "new object[]{}")]
	[Arguments("null", "(object[])null")]
	public async Task ParamsArray_ShouldBeRepeatedAsArray(string arguments, string expected)
	{
		GeneratorResult result = Generate($"[ParamsMarker({arguments})]");

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains($"[global::MyCode.ParamsMarker({expected})]");
	}

	[Test]
	[Arguments("(string)null", "(string)null")]
	[Arguments("(Type)null", "(global::System.Type)null")]
	[Arguments("(object)null", "(object)null")]
	[Arguments("Types = null, Levels = null",
		"Types = (global::System.Type[])null, Levels = (global::MyCode.Level[])null")]
	public async Task Null_ShouldBeCastToItsType(string arguments, string expected)
	{
		GeneratorResult result = Generate($"[OverloadedMarker({arguments})]");

		await That(result.Diagnostics).IsEmpty()
			.Because("an untyped null is ambiguous between the constructors that take a string, a Type or an object (CS0121)");
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains($"[global::MyCode.OverloadedMarker({expected})]");
	}

	[Test]
	[Arguments("(object)1", "(object)1")]
	[Arguments("(object)-1.5", "(object)-1.5D")]
	[Arguments("(object)\"x\"", "(object)\"x\"")]
	[Arguments("(object)Level.Negative", "(object)(global::MyCode.Level)(-5)")]
	[Arguments("(object)typeof(int)", "(object)typeof(int)")]
	[Arguments("(object)new[] { 1, 2, }", "(object)new int[]{1, 2}")]
	[Arguments("1", "1")]
	[Arguments("\"x\"", "\"x\"")]
	[Arguments("Level.Negative", "(global::MyCode.Level)(-5)")]
	[Arguments("typeof(int)", "typeof(int)")]
	[Arguments("new[] { 1, 2, }", "new int[]{1, 2}")]
	public async Task WithOverloadedConstructors_ShouldSelectTheSameConstructor(string argument, string expected)
	{
		GeneratorResult result = Generate($"[OverloadedMarker({argument})]");

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains($"[global::MyCode.OverloadedMarker({expected})]")
			.Because("only a value for the constructor that takes an object is cast to object");
	}

	[Test]
	[Arguments("sv-SE")]
	[Arguments("nb-NO")]
	[Arguments("fi-FI")]
	public async Task WhenTheCurrentCultureFormatsNumbersDifferently_ShouldUseTheInvariantCulture(string cultureName)
	{
		CultureInfo currentCulture = CultureInfo.CurrentCulture;
		GeneratorResult result;
		try
		{
			CultureInfo.CurrentCulture = new CultureInfo(cultureName);
			result = Generate(
				"[Marker(-1.5, Named = new object[] { (sbyte)-1, (short)-2, -3, -4L, -5.5F, Level.Negative, 1234567.5, })]");
		}
		finally
		{
			CultureInfo.CurrentCulture = currentCulture;
		}

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains(
				"[global::MyCode.Marker((object)-1.5D, Named = new object[]{(sbyte)-1, (short)-2, -3, -4L, -5.5F, (global::MyCode.Level)(-5), 1234567.5D})]");
	}

	[Test]
	[Arguments("typeof(Hidden)")]
	[Arguments("typeof(System.Collections.Generic.List<Hidden>)")]
	[Arguments("typeof(Hidden[])")]
	[Arguments("HiddenLevel.Value")]
	[Arguments("new object[] { 1, typeof(Hidden), }")]
	[Arguments("new[] { HiddenLevel.Value, }")]
	[Arguments("1, Named = typeof(Hidden)")]
	[Arguments("typeof(HiddenGeneric<>)")]
	public async Task WhenTheArgumentNamesATypeThatIsNotAccessible_ShouldSkipOnlyThisAttribute(string arguments)
	{
		MetadataReference external = ExternalAssembly.Compile($$"""
		                                                        using System;

		                                                        namespace External;

		                                                        public abstract class MyBase
		                                                        {
		                                                            [Marker("first")]
		                                                            [Marker({{arguments}})]
		                                                            [Marker("last")]
		                                                            public abstract void MyMethod();
		                                                        }

		                                                        [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
		                                                        public class MarkerAttribute : Attribute
		                                                        {
		                                                            public MarkerAttribute(object value) { }
		                                                            public object Named { get; set; }
		                                                        }

		                                                        internal class Hidden { }

		                                                        internal class HiddenGeneric<T> { }

		                                                        internal enum HiddenLevel { Value, }
		                                                        """);

		GeneratorResult result = Generator.RunWithReferences("""
		                                                     using Mockolate;

		                                                     namespace MyCode;

		                                                     public class Program
		                                                     {
		                                                         public static void Main(string[] args)
		                                                         {
		                                                             _ = External.MyBase.CreateMock();
		                                                         }
		                                                     }
		                                                     """, [external,]);

		await That(result.Diagnostics).IsEmpty()
			.Because("the generated code cannot name a type that is internal to another assembly (CS0122)");
		await That(result.Sources).ContainsKey("Mock.MyBase.g.cs").WhoseValue
			.Contains("""
			          		[global::External.Marker((object)"first")]
			          		[global::External.Marker((object)"last")]
			          		public override void MyMethod()
			          """).IgnoringNewlineStyle();
	}

	[Test]
	[Arguments("typeof(FileHidden)")]
	[Arguments("FileLevel.Value")]
	[Arguments("new[] { typeof(FileHidden), }")]
	[Arguments("typeof(List<FileHidden>)")]
	public async Task WhenTheArgumentNamesAFileLocalType_ShouldSkipTheAttribute(string argument)
	{
		GeneratorResult result = Generate($"[Marker({argument})]");

		await That(result.Diagnostics).IsEmpty()
			.Because("a file-local type has no name in the generated file (CS0234)");
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.DoesNotContain("global::MyCode.Marker");
	}

	[Test]
	[Arguments("1m")]
	[Arguments("typeof(Missing)")]
	[Arguments("1, 2")]
	public async Task WhenTheAttributeDoesNotCompile_ShouldSkipTheAttribute(string arguments)
	{
		GeneratorResult result = Generate($"[Marker({arguments})]");

		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.DoesNotContain("global::MyCode.Marker");
		await That(result.Diagnostics).All().Satisfy(diagnostic => !diagnostic.Contains(".g.cs"))
			.Because("an attribute without a valid constructor call cannot be repeated");
	}

	[Test]
	public async Task WhenTheAttributeComesFromAnotherAssembly_ShouldRepeatTheArguments()
	{
		MetadataReference external = ExternalAssembly.Compile("""
		                                                      using System;
		                                                      using System.Collections.Generic;

		                                                      namespace External;

		                                                      public interface IMyService
		                                                      {
		                                                          [Marker(@"\d+")]
		                                                          [Marker('\'')]
		                                                          [Marker(double.NaN)]
		                                                          [Marker((short)-1)]
		                                                          [Marker(Level.Negative)]
		                                                          [Marker(typeof(List<>))]
		                                                          [Marker((object)null)]
		                                                          [Marker((string)null)]
		                                                          [Marker(new object[] { -1, "a\nb", null, typeof(int?), Level.Negative, })]
		                                                          [Marker(1, Named = new[] { Level.Negative, }, Types = null)]
		                                                          void MyMethod();
		                                                      }

		                                                      public interface IMyFactory
		                                                      {
		                                                          IMyService Create();
		                                                      }

		                                                      [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
		                                                      public class MarkerAttribute : Attribute
		                                                      {
		                                                          public MarkerAttribute(object value) { }
		                                                          public MarkerAttribute(string text) { }
		                                                          public MarkerAttribute(Type type) { }
		                                                          public object Named { get; set; }
		                                                          public Type[] Types { get; set; }
		                                                      }

		                                                      public enum Level { Negative = -5, }
		                                                      """);

		GeneratorResult result = Generator.RunWithReferences("""
		                                                     using Mockolate;

		                                                     namespace MyCode;

		                                                     public class Program
		                                                     {
		                                                         public static void Main(string[] args)
		                                                         {
		                                                             _ = External.IMyFactory.CreateMock();
		                                                         }
		                                                     }
		                                                     """, [external,]);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IMyService.g.cs").WhoseValue
			.Contains("""
			          		[global::External.Marker("\\d+")]
			          		[global::External.Marker((object)'\'')]
			          		[global::External.Marker((object)double.NaN)]
			          		[global::External.Marker((object)(short)-1)]
			          		[global::External.Marker((object)(global::External.Level)(-5))]
			          		[global::External.Marker(typeof(global::System.Collections.Generic.List<>))]
			          		[global::External.Marker((object)null)]
			          		[global::External.Marker((string)null)]
			          		[global::External.Marker((object)new object[]{-1, "a\nb", (string)null, typeof(int?), (global::External.Level)(-5)})]
			          		[global::External.Marker((object)1, Named = new global::External.Level[]{(global::External.Level)(-5)}, Types = (global::System.Type[])null)]
			          		public void MyMethod()
			          """).IgnoringNewlineStyle()
			.Because("the mock of the auto-mocked return type repeats the attributes that are read from metadata");
	}

	[Test]
	public async Task NamedArgument_WhenItsNameIsAKeyword_ShouldBeEscaped()
	{
		GeneratorResult result = Generator.Run("""
		                                       using System;
		                                       using Mockolate;

		                                       namespace MyCode;

		                                       public class Program
		                                       {
		                                           public static void Main(string[] args)
		                                           {
		                                               _ = IFoo.CreateMock();
		                                           }
		                                       }

		                                       public interface IFoo
		                                       {
		                                           [Marker(@event = 1, @class = 2)]
		                                           void MyMethod();
		                                       }

		                                       public class MarkerAttribute : Attribute
		                                       {
		                                           public int @event { get; set; }
		                                           public int @class;
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains("[global::MyCode.Marker(@event = 1, @class = 2)]");
	}

	[Test]
	public async Task WhenTheArgumentNamesAProtectedTypeOfABaseInterface_ShouldKeepTheAttribute()
	{
		GeneratorResult result = Generator.Run("""
		                                       using System;
		                                       using Mockolate;

		                                       namespace MyCode;

		                                       public class Program
		                                       {
		                                           public static void Main(string[] args)
		                                           {
		                                               _ = IDerived.CreateMock();
		                                           }
		                                       }

		                                       public interface IBase
		                                       {
		                                           protected enum Level { Negative = -1, }
		                                           protected class Nested { }
		                                       }

		                                       public interface IDerived : IBase
		                                       {
		                                           [Marker(Level.Negative)]
		                                           [Marker(typeof(Nested))]
		                                           void MyMethod();
		                                       }

		                                       [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
		                                       public class MarkerAttribute : Attribute
		                                       {
		                                           public MarkerAttribute(object value) { }
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IDerived.g.cs").WhoseValue
			.Contains("""
			          		[global::MyCode.Marker((object)(global::MyCode.IBase.Level)(-1))]
			          		[global::MyCode.Marker((object)typeof(global::MyCode.IBase.Nested))]
			          		public void MyMethod()
			          """).IgnoringNewlineStyle();
	}

	[Test]
	public async Task WhenTheArgumentNamesAProtectedTypeOfTheMockedClass_ShouldKeepTheAttribute()
	{
		GeneratorResult result = Generator.Run("""
		                                       using System;
		                                       using Mockolate;

		                                       namespace MyCode;

		                                       public class Program
		                                       {
		                                           public static void Main(string[] args)
		                                           {
		                                               _ = MyDerived.CreateMock();
		                                           }
		                                       }

		                                       public abstract class MyBase
		                                       {
		                                           protected class Nested { }
		                                           protected enum Level { Negative = -1, }
		                                           private protected enum PrivateProtectedLevel { Value, }
		                                           private enum PrivateLevel { Value, }

		                                           [Marker(typeof(Nested))]
		                                           [Marker(Level.Negative)]
		                                           [Marker(new[] { PrivateProtectedLevel.Value, })]
		                                           [Marker(PrivateLevel.Value)]
		                                           public abstract void MyMethod();
		                                       }

		                                       public abstract class MyDerived : MyBase
		                                       {
		                                       }

		                                       [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
		                                       public class MarkerAttribute : Attribute
		                                       {
		                                           public MarkerAttribute(object value) { }
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.MyDerived.g.cs").WhoseValue
			.Contains("""
			          		[global::MyCode.Marker((object)typeof(global::MyCode.MyBase.Nested))]
			          		[global::MyCode.Marker((object)(global::MyCode.MyBase.Level)(-1))]
			          		[global::MyCode.Marker((object)new global::MyCode.MyBase.PrivateProtectedLevel[]{(global::MyCode.MyBase.PrivateProtectedLevel)0})]
			          		public override void MyMethod()
			          """).IgnoringNewlineStyle()
			.Because("the mock derives from the class, but cannot name its private types");
	}

	[Test]
	public async Task WhenTheConstructorIsNotAccessible_ShouldSkipOnlyThisAttribute()
	{
		MetadataReference external = ExternalAssembly.Compile("""
		                                                      using System;

		                                                      namespace External;

		                                                      public abstract class MyBase
		                                                      {
		                                                          [Marker("first")]
		                                                          [Marker(5)]
		                                                          [Marker("last")]
		                                                          public abstract void MyMethod();
		                                                      }

		                                                      [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
		                                                      public class MarkerAttribute : Attribute
		                                                      {
		                                                          public MarkerAttribute(string value) { }
		                                                          internal MarkerAttribute(int value) { }
		                                                      }
		                                                      """);

		GeneratorResult result = Generator.RunWithReferences("""
		                                                     using Mockolate;

		                                                     namespace MyCode;

		                                                     public class Program
		                                                     {
		                                                         public static void Main(string[] args)
		                                                         {
		                                                             _ = External.MyBase.CreateMock();
		                                                         }
		                                                     }
		                                                     """, [external,]);

		await That(result.Diagnostics).IsEmpty()
			.Because("the generated code cannot call a constructor that is internal to another assembly");
		await That(result.Sources).ContainsKey("Mock.MyBase.g.cs").WhoseValue
			.Contains("""
			          		[global::External.Marker("first")]
			          		[global::External.Marker("last")]
			          		public override void MyMethod()
			          """).IgnoringNewlineStyle();
	}

	[Test]
	public async Task WhenTheArgumentNamesAnInternalTypeOfTheSameAssembly_ShouldKeepTheAttribute()
	{
		GeneratorResult result = Generate("[Marker(typeof(Hidden), Named = HiddenLevel.Value)]");

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains("[global::MyCode.Marker((object)typeof(global::MyCode.Hidden), Named = (global::MyCode.HiddenLevel)0)]");
	}

	private static GeneratorResult Generate(string attribute)
		=> Generator.Run($$"""
		                   using System;
		                   using System.Collections.Generic;
		                   using Mockolate;

		                   namespace MyCode;

		                   public class Program
		                   {
		                       public static void Main(string[] args)
		                       {
		                           _ = IFoo.CreateMock();
		                       }
		                   }

		                   public interface IFoo
		                   {
		                       {{attribute}}
		                       void MyMethod();
		                   }

		                   [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
		                   public class MarkerAttribute : Attribute
		                   {
		                       public MarkerAttribute() { }
		                       public MarkerAttribute(object value) { }
		                       public object Named { get; set; }
		                       public Type[] Types { get; set; }
		                       public Level[] Levels { get; set; }
		                       public string[] Texts { get; set; }
		                   }

		                   [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
		                   public class OverloadedMarkerAttribute : Attribute
		                   {
		                       public OverloadedMarkerAttribute() { }
		                       public OverloadedMarkerAttribute(object value) { }
		                       public OverloadedMarkerAttribute(string text) { }
		                       public OverloadedMarkerAttribute(Type type) { }
		                       public OverloadedMarkerAttribute(int number) { }
		                       public OverloadedMarkerAttribute(Level level) { }
		                       public OverloadedMarkerAttribute(int[] numbers) { }
		                       public Type[] Types { get; set; }
		                       public Level[] Levels { get; set; }
		                   }

		                   [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
		                   public class ParamsMarkerAttribute : Attribute
		                   {
		                       public ParamsMarkerAttribute(params object[] values) { }
		                   }

		                   public enum Level { Negative = -5, None = 0, }

		                   [Flags]
		                   public enum Flags { First = 1, Second = 2, Third = 4, }

		                   public enum LongLevel : long { Lowest = long.MinValue, }

		                   public enum ULongLevel : ulong { Highest = ulong.MaxValue, }

		                   public enum SByteLevel : sbyte { Lowest = sbyte.MinValue, }

		                   public class Container<T>
		                   {
		                       public enum NestedLevel { Negative = -1, }
		                       public class Nested { }
		                       public class Nested<TNested> { }
		                   }

		                   public class @class { }

		                   internal class Hidden { }

		                   internal enum HiddenLevel { Value, }

		                   file class FileHidden { }

		                   file enum FileLevel { Value, }
		                   """);
}
