using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;
using Verifier = Mockolate.Analyzers.Tests.Verifiers.CSharpAnalyzerVerifier<Mockolate.Analyzers.AdapterShapeAnalyzer>;

namespace Mockolate.Analyzers.Tests;

public sealed class AdapterShapeAnalyzerTests
{
	private static string Cache(string cacheEntryMembers) => $$"""
	                                                         namespace Microsoft.Extensions.Primitives
	                                                         {
	                                                         	public interface IChangeToken { }
	                                                         }

	                                                         namespace Microsoft.Extensions.Caching.Memory
	                                                         {
	                                                         	using System;
	                                                         	using System.Collections.Generic;
	                                                         	using Microsoft.Extensions.Primitives;

	                                                         	public enum CacheItemPriority { Low, Normal, }
	                                                         	public class PostEvictionCallbackRegistration { }

	                                                         	public interface ICacheEntry : IDisposable
	                                                         	{
	                                                         		object Key { get; }
	                                                         		object? Value { get; set; }
	                                                         		DateTimeOffset? AbsoluteExpiration { get; set; }
	                                                         		TimeSpan? AbsoluteExpirationRelativeToNow { get; set; }
	                                                         		TimeSpan? SlidingExpiration { get; set; }
	                                                         		IList<IChangeToken> ExpirationTokens { get; }
	                                                         		IList<PostEvictionCallbackRegistration> PostEvictionCallbacks { get; }
	                                                         		CacheItemPriority Priority { get; set; }
	                                                         		{{cacheEntryMembers}}
	                                                         	}

	                                                         	public class MemoryCacheEntryOptions
	                                                         	{
	                                                         		public DateTimeOffset? AbsoluteExpiration { get; set; }
	                                                         		public TimeSpan? AbsoluteExpirationRelativeToNow { get; set; }
	                                                         		public TimeSpan? SlidingExpiration { get; set; }
	                                                         		public CacheItemPriority Priority { get; set; }
	                                                         		public long? Size { get; set; }
	                                                         	}

	                                                         	public interface IMemoryCache : IDisposable
	                                                         	{
	                                                         		bool TryGetValue(object key, out object? value);
	                                                         		ICacheEntry CreateEntry(object key);
	                                                         		void Remove(object key);
	                                                         	}
	                                                         }

	                                                         namespace Mockolate
	                                                         {
	                                                         	internal static class MockExtensionsForIMemoryCache
	                                                         	{
	                                                         		extension(Microsoft.Extensions.Caching.Memory.IMemoryCache mock)
	                                                         		{
	                                                         			public static Microsoft.Extensions.Caching.Memory.IMemoryCache CreateMock() => default!;
	                                                         		}
	                                                         	}

	                                                         	internal static class MockExtensionsForIFoo
	                                                         	{
	                                                         		extension(MyCode.IFoo mock)
	                                                         		{
	                                                         			public static MyCode.IFoo CreateMock() => default!;
	                                                         			public MyCode.IFoo Implementing<TInterface>() => default!;
	                                                         		}
	                                                         	}
	                                                         }

	                                                         namespace MyCode
	                                                         {
	                                                         	using Microsoft.Extensions.Caching.Memory;
	                                                         	using Mockolate;

	                                                         	public interface IFoo { }

	                                                         	public class MyClass
	                                                         	{
	                                                         		public void MyTest()
	                                                         		{
	                                                         			_ = IMemoryCache.{|#0:CreateMock|}();
	                                                         			_ = IFoo.CreateMock().{|#1:Implementing<IMemoryCache>|}();
	                                                         		}
	                                                         	}
	                                                         }
	                                                         """;

	[Test]
	public async Task WhenTheCacheEntryHasTheExpectedShape_ShouldNotBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			Cache("long? Size { get; set; }").Replace("{|#0:CreateMock|}", "CreateMock")
				.Replace("{|#1:Implementing<IMemoryCache>|}", "Implementing<IMemoryCache>"));

	[Test]
	[Arguments("")]
	[Arguments("long? Size { get; set; } bool IsExpired { get; }")]
	[Arguments("int Size { get; set; }")]
	public async Task WhenTheCacheEntryHasAnUnexpectedShape_ShouldBeReported(string cacheEntryMembers) => await Verifier
		.VerifyAnalyzerAsync(
			Cache(cacheEntryMembers),
			new DiagnosticResult("Mockolate0018", DiagnosticSeverity.Info)
				.WithLocation(0).WithArguments("IMemoryCache", "TestProject 0.0.0.0"),
			new DiagnosticResult("Mockolate0018", DiagnosticSeverity.Info)
				.WithLocation(1).WithArguments("IMemoryCache", "TestProject 0.0.0.0"));
}
