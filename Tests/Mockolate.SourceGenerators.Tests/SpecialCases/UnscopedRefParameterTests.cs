namespace Mockolate.SourceGenerators.Tests.SpecialCases;

public sealed partial class UnscopedRefParameterTests
{
	private const string Attribute = "[global::System.Diagnostics.CodeAnalysis.UnscopedRef] ";

	[Test]
	[Arguments("Span<int> Get([UnscopedRef] ref int value);", $"Span<int> Get({Attribute}ref int value)")]
	[Arguments("ReadOnlySpan<int> Get([UnscopedRef] in int value);", $"ReadOnlySpan<int> Get({Attribute}in int value)")]
	[Arguments("ref int Get([UnscopedRef] ref int value);", $"ref int Get({Attribute}ref int value)")]
	[Arguments("ref int Get([UnscopedRef] out int value);", $"ref int Get({Attribute}out int value)")]
	[Arguments("Span<int> Get(int index, [UnscopedRef] ref int value);",
		$"Span<int> Get(int index, {Attribute}ref int value)")]
	public async Task WithInterfaceMethod_ShouldRepeatTheAttribute(string method, string expected)
	{
		GeneratorResult result = Generator.Run($$"""
		                                         #nullable enable
		                                         using System;
		                                         using System.Diagnostics.CodeAnalysis;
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
		                                             {{method}}
		                                         }
		                                         """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains(expected);
	}

	[Test]
	public async Task WithClassMethod_ShouldRepeatTheAttribute()
	{
		GeneratorResult result = Generator.Run("""
		                                       #nullable enable
		                                       using System;
		                                       using System.Diagnostics.CodeAnalysis;
		                                       using Mockolate;

		                                       namespace MyCode;

		                                       public class Program
		                                       {
		                                           public static void Main(string[] args)
		                                           {
		                                               _ = MyBase.CreateMock();
		                                           }
		                                       }

		                                       public abstract class MyBase
		                                       {
		                                           public virtual Span<int> Get([UnscopedRef] ref int value) => new(ref value);
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.MyBase.g.cs").WhoseValue
			.Contains($"override global::System.Span<int> Get({Attribute}ref int value)");
	}

	[Test]
	public async Task WithDelegate_ShouldRepeatTheAttribute()
	{
		GeneratorResult result = Generator.Run("""
		                                       #nullable enable
		                                       using System;
		                                       using System.Diagnostics.CodeAnalysis;
		                                       using Mockolate;

		                                       namespace MyCode;

		                                       public class Program
		                                       {
		                                           public static void Main(string[] args)
		                                           {
		                                               _ = Reader.CreateMock();
		                                           }
		                                       }

		                                       public delegate Span<int> Reader([UnscopedRef] ref int value);
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.Reader.g.cs").WhoseValue
			.Contains($"Invoke({Attribute}ref int value)");
	}
}
