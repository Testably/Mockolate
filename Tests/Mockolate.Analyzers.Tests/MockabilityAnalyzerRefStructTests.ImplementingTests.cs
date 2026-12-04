using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;
using Verifier = Mockolate.Analyzers.Tests.Verifiers.CSharpAnalyzerVerifier<Mockolate.Analyzers.MockabilityAnalyzer>;

namespace Mockolate.Analyzers.Tests;

public sealed partial class MockabilityAnalyzerRefStructTests
{
	public sealed class ImplementingTests
	{
		[Test]
		[Arguments("Packet Produce();", "Produce", "methods returning a non-span ref struct are not supported")]
		[Arguments("Packet Current { get; }", "Current", "properties of a non-span ref struct type are not supported")]
		[Arguments("ref System.Span<int> GetBuffer();", "GetBuffer",
			"methods returning a ref struct by reference are not supported")]
		public async Task WhenInterfaceHasUnsupportedRefStructMember_ShouldBeFlaggedAtTypeArgument(string member,
			string memberName, string issue) => await Verifier
			.VerifyAnalyzerAsync(
				$$"""
				  {{GeneratedPrefix("MyNamespace.IMyService", true)}}

				  namespace MyNamespace
				  {
				  	public readonly ref struct Packet(int id) { public int Id { get; } = id; }

				  	public interface IMyService
				  	{
				  		void Run();
				  	}

				  	public interface IPacketSource
				  	{
				  		{{member}}
				  	}

				  	public class MyClass
				  	{
				  		public void MyTest()
				  		{
				  			IMyService.CreateMock().Implementing<{|#0:IPacketSource|}>();
				  		}
				  	}
				  }
				  """,
				new DiagnosticResult("Mockolate0003", DiagnosticSeverity.Warning)
					.WithLocation(0)
					.WithArguments("MyNamespace.IPacketSource", memberName, issue)
			);

		[Test]
		public async Task WhenInterfaceHasNoUnsupportedRefStructMember_ShouldNotBeFlagged() => await Verifier
			.VerifyAnalyzerAsync(
				$$"""
				  {{GeneratedPrefix("MyNamespace.IMyService", true)}}

				  namespace MyNamespace
				  {
				  	public readonly ref struct Packet(int id) { public int Id { get; } = id; }

				  	public interface IMyService
				  	{
				  		void Run();
				  	}

				  	public interface IPacketSink
				  	{
				  		void Consume(Packet packet);
				  		System.Span<int> GetBuffer();
				  	}

				  	public class MyClass
				  	{
				  		public void MyTest()
				  		{
				  			IMyService.CreateMock().Implementing<IPacketSink>();
				  		}
				  	}
				  }
				  """
			);

		[Test]
		public async Task WhenMockedClassImplementsMemberNonVirtually_ShouldOnlyBeFlaggedAtTypeArgument() => await Verifier
			.VerifyAnalyzerAsync(
				$$"""
				  {{GeneratedPrefix("MyNamespace.PacketFactory", true)}}

				  namespace MyNamespace
				  {
				  	public readonly ref struct Packet(int id) { public int Id { get; } = id; }

				  	public interface IPacketFactory
				  	{
				  		Packet Produce();
				  	}

				  	public class PacketFactory : IPacketFactory
				  	{
				  		// The class mock cannot override it, but the combination re-implements the interface.
				  		public Packet Produce() => default;
				  	}

				  	public class MyClass
				  	{
				  		public void MyTest()
				  		{
				  			PacketFactory.CreateMock().Implementing<{|#0:IPacketFactory|}>();
				  		}
				  	}
				  }
				  """,
				new DiagnosticResult("Mockolate0003", DiagnosticSeverity.Warning)
					.WithLocation(0)
					.WithArguments("MyNamespace.IPacketFactory", "Produce",
						"methods returning a non-span ref struct are not supported")
			);

		[Test]
		public async Task WhenMockedClassImplementsMemberVirtually_ShouldNotBeFlagged() => await Verifier
			.VerifyAnalyzerAsync(
				$$"""
				  {{GeneratedPrefix("MyNamespace.PacketFactory", true)}}

				  namespace MyNamespace
				  {
				  	public readonly ref struct Packet(int id) { public int Id { get; } = id; }

				  	public interface IPacketFactory
				  	{
				  		Packet Produce();
				  	}

				  	public class PacketFactory : IPacketFactory
				  	{
				  		// The class mock forwards it to the base implementation, and the combination keeps that override.
				  		public virtual Packet Produce() => default;
				  	}

				  	public class MyClass
				  	{
				  		public void MyTest()
				  		{
				  			PacketFactory.CreateMock().Implementing<IPacketFactory>();
				  		}
				  	}
				  }
				  """
			);

		[Test]
		public async Task WhenMockedInterfaceAlreadyHasMember_ShouldOnlyBeFlaggedAtMockedType() => await Verifier
			.VerifyAnalyzerAsync(
				$$"""
				  {{GeneratedPrefix("MyNamespace.IDerivedFactory", true)}}

				  namespace MyNamespace
				  {
				  	public readonly ref struct Packet(int id) { public int Id { get; } = id; }

				  	public interface IPacketFactory
				  	{
				  		Packet Produce();
				  	}

				  	public interface IDerivedFactory : IPacketFactory
				  	{
				  		void Run();
				  	}

				  	public class MyClass
				  	{
				  		public void MyTest()
				  		{
				  			{|#0:IDerivedFactory|}.CreateMock().Implementing<IPacketFactory>();
				  		}
				  	}
				  }
				  """,
				new DiagnosticResult("Mockolate0003", DiagnosticSeverity.Warning)
					.WithLocation(0)
					.WithArguments("MyNamespace.IDerivedFactory", "Produce",
						"methods returning a non-span ref struct are not supported")
			);

		[Test]
		public async Task WhenEarlierInterfaceInChainAlreadyHasMember_ShouldOnlyBeFlaggedAtEarlierTypeArgument() =>
			await Verifier
				.VerifyAnalyzerAsync(
					$$"""
					  {{GeneratedPrefix("MyNamespace.IMyService", true)}}

					  namespace MyNamespace
					  {
					  	public readonly ref struct Packet(int id) { public int Id { get; } = id; }

					  	public interface IMyService
					  	{
					  		void Run();
					  	}

					  	public interface IPacketFactory
					  	{
					  		Packet Produce();
					  	}

					  	public interface IDerivedFactory : IPacketFactory
					  	{
					  		void Reset();
					  	}

					  	public class MyClass
					  	{
					  		public void MyTest()
					  		{
					  			IMyService.CreateMock().Implementing<{|#0:IPacketFactory|}>().Implementing<IDerivedFactory>();
					  		}
					  	}
					  }
					  """,
					new DiagnosticResult("Mockolate0003", DiagnosticSeverity.Warning)
						.WithLocation(0)
						.WithArguments("MyNamespace.IPacketFactory", "Produce",
							"methods returning a non-span ref struct are not supported")
				);

		[Test]
		public async Task WhenEarlierInterfaceHasMemberWithSameSignature_ShouldFlagTheOtherMember() => await Verifier
			.VerifyAnalyzerAsync(
				$$"""
				  {{GeneratedPrefix("MyNamespace.IMyService", true)}}

				  namespace MyNamespace
				  {
				  	public readonly ref struct Packet(int id) { public int Id { get; } = id; }

				  	public interface IMyService
				  	{
				  		void Run();
				  	}

				  	public interface IPacketFactory
				  	{
				  		Packet Produce();
				  	}

				  	public interface IOtherPacketFactory
				  	{
				  		Packet Produce();
				  	}

				  	public interface ICombinedFactory : IPacketFactory, IOtherPacketFactory
				  	{
				  	}

				  	public class MyClass
				  	{
				  		public void MyTest()
				  		{
				  			IMyService.CreateMock().Implementing<{|#0:IPacketFactory|}>().Implementing<{|#1:ICombinedFactory|}>();
				  		}
				  	}
				  }
				  """,
				new DiagnosticResult("Mockolate0003", DiagnosticSeverity.Warning)
					.WithLocation(0)
					.WithArguments("MyNamespace.IPacketFactory", "Produce",
						"methods returning a non-span ref struct are not supported"),
				new DiagnosticResult("Mockolate0003", DiagnosticSeverity.Warning)
					.WithLocation(1)
					.WithArguments("MyNamespace.ICombinedFactory", "Produce",
						"methods returning a non-span ref struct are not supported")
			);

		[Test]
		public async Task WhenMockedClassUsesDefaultImplementation_ShouldBeFlaggedAtTypeArgument() => await Verifier
			.VerifyAnalyzerAsync(
				$$"""
				  {{GeneratedPrefix("MyNamespace.PacketFactory", true)}}

				  namespace MyNamespace
				  {
				  	public readonly ref struct Packet(int id) { public int Id { get; } = id; }

				  	public interface IPacketFactory
				  	{
				  		Packet Produce() => default;
				  	}

				  	public class PacketFactory : IPacketFactory
				  	{
				  	}

				  	public class MyClass
				  	{
				  		public void MyTest()
				  		{
				  			PacketFactory.CreateMock().Implementing<{|#0:IPacketFactory|}>();
				  		}
				  	}
				  }
				  """,
				new DiagnosticResult("Mockolate0003", DiagnosticSeverity.Warning)
					.WithLocation(0)
					.WithArguments("MyNamespace.IPacketFactory", "Produce",
						"methods returning a non-span ref struct are not supported")
			);
	}
}
