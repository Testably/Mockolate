using Microsoft.CodeAnalysis;

namespace Mockolate.SourceGenerators.Tests.SpecialCases;

public sealed partial class RefStructSpanReturnTests
{
	[Test]
	[Arguments("Span<int> Get(Packet packet);", "RefStructReturnMethodSetup<global::Mockolate.Setup.SpanWrapper<int>, global::MyCode.Packet>")]
	[Arguments("ReadOnlySpan<int> Get(Packet packet);",
		"RefStructReturnMethodSetup<global::Mockolate.Setup.ReadOnlySpanWrapper<int>, global::MyCode.Packet>")]
	[Arguments("Span<int> Get(scoped Packet packet);", "RefStructReturnMethodSetup<global::Mockolate.Setup.SpanWrapper<int>, global::MyCode.Packet>")]
	[Arguments("ReadOnlySpan<char> Get(Packet packet, Span<int> span, int count);",
		"RefStructReturnMethodSetup<global::Mockolate.Setup.ReadOnlySpanWrapper<char>, global::MyCode.Packet, global::System.Span<int>, int>")]
	[Arguments("Span<int> Get(Packet p1, Packet p2, Packet p3, Packet p4, Packet p5);",
		"RefStructReturnMethodSetup<global::Mockolate.Setup.SpanWrapper<int>, global::MyCode.Packet, global::MyCode.Packet, global::MyCode.Packet, global::MyCode.Packet, global::MyCode.Packet>")]
	[Arguments("Span<int> this[Packet key] { get; }", "RefStructIndexerGetterSetup<global::Mockolate.Setup.SpanWrapper<int>, global::MyCode.Packet>")]
	[Arguments("ReadOnlySpan<int> this[Packet key] { set; }",
		"RefStructIndexerSetterSetup<global::Mockolate.Setup.ReadOnlySpanWrapper<int>, global::MyCode.Packet>")]
	[Arguments("Span<int> this[Packet key] { get; set; }", "RefStructIndexerSetup<global::Mockolate.Setup.SpanWrapper<int>, global::MyCode.Packet>")]
	public async Task WithInterface_ShouldWrapTheSpan(string member, string expected)
	{
		GeneratorResult result = Generator.Run([$$"""
		                                          #nullable enable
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

		                                          public ref struct Packet { public int Id; }

		                                          public interface IFoo
		                                          {
		                                              {{member}}
		                                          }
		                                          """,], DocumentationMode.Parse, ["NET9_0_OR_GREATER",]);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains(expected);
	}

	[Test]
	public async Task WithClass_ShouldWrapTheSpan()
	{
		GeneratorResult result = Generator.Run(["""
		                                        #nullable enable
		                                        using System;
		                                        using Mockolate;

		                                        namespace MyCode;

		                                        public class Program
		                                        {
		                                            public static void Main(string[] args)
		                                            {
		                                                _ = MyBase.CreateMock();
		                                            }
		                                        }

		                                        public ref struct Packet { public int Id; }

		                                        public abstract class MyBase
		                                        {
		                                            public virtual Span<int> Get(Packet packet) => default;
		                                        }
		                                        """,], DocumentationMode.Parse, ["NET9_0_OR_GREATER",]);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.MyBase.g.cs").WhoseValue
			.Contains("RefStructReturnMethodSetup<global::Mockolate.Setup.SpanWrapper<int>, global::MyCode.Packet>");
	}
}
