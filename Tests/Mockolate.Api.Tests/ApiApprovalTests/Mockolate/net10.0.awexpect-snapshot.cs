[assembly: System.Reflection.AssemblyMetadata("IsAotCompatible", "True")]
[assembly: System.Reflection.AssemblyMetadata("IsTrimmable", "True")]
[assembly: System.Reflection.AssemblyMetadata("RepositoryUrl", "https://github.com/Testably/Mockolate.git")]
[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Mockolate.Internal.Tests, PublicKey=0024000004800000940000000602000000240000525341310004000001000100917b2e28a0dcd1de99a208f70383c300caa03729b1f9cdad97cb11a127f822aa36aad08225cc24312de1fadf3aeafc7ab6c2c4b588d5e88c2b61f0a56e02df1b6aa11d0c3e4ee6675f24b20dbd75ee4fc229f82b0eeeafe1a5bc376d5e5f9a5c4320267921d9a962cc5f58ccc94e7127db3119bafedfb76fd3a7b1f2d22155ac")]
[assembly: System.Runtime.Versioning.TargetFramework(".NETCoreApp,Version=v10.0", FrameworkDisplayName = ".NET 10.0")]
namespace Mockolate
{
    public sealed class ConstructorArguments
    {
        public T Get<T>() { }
        public T Get<T>(string parameterName) { }
    }
    public class DefaultValueFactory
    {
        protected DefaultValueFactory() { }
        public DefaultValueFactory(System.Func<System.Type, bool> predicate, System.Func<System.Type, object?[], object?> generator) { }
        public virtual bool CanGenerateValue(System.Type type) { }
        public virtual object? GenerateValue(System.Type type, params object?[] parameters) { }
    }
    public static class HttpClientExtensions
    {
        extension(Mockolate.Setup.IMockSetup<System.Net.Http.HttpClient> setup)
        {
            public Mockolate.Setup.IReturnMethodSetup<System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage>, System.Net.Http.HttpRequestMessage, System.Threading.CancellationToken> DeleteAsync(Mockolate.Parameters.IParameter<System.Uri?> requestUri) { }
            public Mockolate.Setup.IReturnMethodSetup<System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage>, System.Net.Http.HttpRequestMessage, System.Threading.CancellationToken> DeleteAsync(Mockolate.Parameters.IParameter<System.Uri?> requestUri, Mockolate.Parameters.IParameter<System.Threading.CancellationToken> cancellationToken) { }
            public Mockolate.Setup.IReturnMethodSetup<System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage>, System.Net.Http.HttpRequestMessage, System.Threading.CancellationToken> DeleteAsync(Mockolate.Parameters.IParameter<string?> requestUri) { }
            public Mockolate.Setup.IReturnMethodSetup<System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage>, System.Net.Http.HttpRequestMessage, System.Threading.CancellationToken> DeleteAsync(Mockolate.Parameters.IParameter<string?> requestUri, Mockolate.Parameters.IParameter<System.Threading.CancellationToken> cancellationToken) { }
            public Mockolate.Setup.IReturnMethodSetup<System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage>, System.Net.Http.HttpRequestMessage, System.Threading.CancellationToken> GetAsync(Mockolate.Parameters.IParameter<System.Uri?> requestUri) { }
            public Mockolate.Setup.IReturnMethodSetup<System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage>, System.Net.Http.HttpRequestMessage, System.Threading.CancellationToken> GetAsync(Mockolate.Parameters.IParameter<System.Uri?> requestUri, Mockolate.Parameters.IParameter<System.Threading.CancellationToken> cancellationToken) { }
            public Mockolate.Setup.IReturnMethodSetup<System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage>, System.Net.Http.HttpRequestMessage, System.Threading.CancellationToken> GetAsync(Mockolate.Parameters.IParameter<string?> requestUri) { }
            public Mockolate.Setup.IReturnMethodSetup<System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage>, System.Net.Http.HttpRequestMessage, System.Threading.CancellationToken> GetAsync(Mockolate.Parameters.IParameter<string?> requestUri, Mockolate.Parameters.IParameter<System.Threading.CancellationToken> cancellationToken) { }
            public Mockolate.Setup.IReturnMethodSetup<System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage>, System.Net.Http.HttpRequestMessage, System.Threading.CancellationToken> PatchAsync(Mockolate.Parameters.IParameter<System.Uri?> requestUri, Mockolate.Parameters.IParameter<System.Net.Http.HttpContent?> content, Mockolate.Parameters.IParameter<System.Threading.CancellationToken> cancellationToken) { }
            public Mockolate.Setup.IReturnMethodSetup<System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage>, System.Net.Http.HttpRequestMessage, System.Threading.CancellationToken> PatchAsync(Mockolate.Parameters.IParameter<System.Uri?> requestUri, Mockolate.Parameters.IParameter<System.Net.Http.HttpContent?>? content = null) { }
            public Mockolate.Setup.IReturnMethodSetup<System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage>, System.Net.Http.HttpRequestMessage, System.Threading.CancellationToken> PatchAsync(Mockolate.Parameters.IParameter<string?> requestUri, Mockolate.Parameters.IParameter<System.Net.Http.HttpContent?> content, Mockolate.Parameters.IParameter<System.Threading.CancellationToken> cancellationToken) { }
            public Mockolate.Setup.IReturnMethodSetup<System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage>, System.Net.Http.HttpRequestMessage, System.Threading.CancellationToken> PatchAsync(Mockolate.Parameters.IParameter<string?> requestUri, Mockolate.Parameters.IParameter<System.Net.Http.HttpContent?>? content = null) { }
            public Mockolate.Setup.IReturnMethodSetup<System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage>, System.Net.Http.HttpRequestMessage, System.Threading.CancellationToken> PostAsync(Mockolate.Parameters.IParameter<System.Uri?> requestUri, Mockolate.Parameters.IParameter<System.Net.Http.HttpContent?> content, Mockolate.Parameters.IParameter<System.Threading.CancellationToken> cancellationToken) { }
            public Mockolate.Setup.IReturnMethodSetup<System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage>, System.Net.Http.HttpRequestMessage, System.Threading.CancellationToken> PostAsync(Mockolate.Parameters.IParameter<System.Uri?> requestUri, Mockolate.Parameters.IParameter<System.Net.Http.HttpContent?>? content = null) { }
            public Mockolate.Setup.IReturnMethodSetup<System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage>, System.Net.Http.HttpRequestMessage, System.Threading.CancellationToken> PostAsync(Mockolate.Parameters.IParameter<string?> requestUri, Mockolate.Parameters.IParameter<System.Net.Http.HttpContent?> content, Mockolate.Parameters.IParameter<System.Threading.CancellationToken> cancellationToken) { }
            public Mockolate.Setup.IReturnMethodSetup<System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage>, System.Net.Http.HttpRequestMessage, System.Threading.CancellationToken> PostAsync(Mockolate.Parameters.IParameter<string?> requestUri, Mockolate.Parameters.IParameter<System.Net.Http.HttpContent?>? content = null) { }
            public Mockolate.Setup.IReturnMethodSetup<System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage>, System.Net.Http.HttpRequestMessage, System.Threading.CancellationToken> PutAsync(Mockolate.Parameters.IParameter<System.Uri?> requestUri, Mockolate.Parameters.IParameter<System.Net.Http.HttpContent?> content, Mockolate.Parameters.IParameter<System.Threading.CancellationToken> cancellationToken) { }
            public Mockolate.Setup.IReturnMethodSetup<System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage>, System.Net.Http.HttpRequestMessage, System.Threading.CancellationToken> PutAsync(Mockolate.Parameters.IParameter<System.Uri?> requestUri, Mockolate.Parameters.IParameter<System.Net.Http.HttpContent?>? content = null) { }
            public Mockolate.Setup.IReturnMethodSetup<System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage>, System.Net.Http.HttpRequestMessage, System.Threading.CancellationToken> PutAsync(Mockolate.Parameters.IParameter<string?> requestUri, Mockolate.Parameters.IParameter<System.Net.Http.HttpContent?> content, Mockolate.Parameters.IParameter<System.Threading.CancellationToken> cancellationToken) { }
            public Mockolate.Setup.IReturnMethodSetup<System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage>, System.Net.Http.HttpRequestMessage, System.Threading.CancellationToken> PutAsync(Mockolate.Parameters.IParameter<string?> requestUri, Mockolate.Parameters.IParameter<System.Net.Http.HttpContent?>? content = null) { }
            public Mockolate.Setup.IReturnMethodSetup<System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage>, System.Net.Http.HttpRequestMessage, System.Threading.CancellationToken> SendAsync(Mockolate.Parameters.IParameter<System.Net.Http.HttpRequestMessage> request) { }
        }
        extension(Mockolate.Setup.IReturnMethodSetup<System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage>, System.Net.Http.HttpRequestMessage, System.Threading.CancellationToken> setup)
        {
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage>, System.Net.Http.HttpRequestMessage, System.Threading.CancellationToken> ReturnsAsync(System.Net.HttpStatusCode statusCode) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage>, System.Net.Http.HttpRequestMessage, System.Threading.CancellationToken> ReturnsAsync(System.Net.HttpStatusCode statusCode, System.Net.Http.HttpContent content) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage>, System.Net.Http.HttpRequestMessage, System.Threading.CancellationToken> ReturnsAsync(System.Net.HttpStatusCode statusCode, byte[] bytes) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage>, System.Net.Http.HttpRequestMessage, System.Threading.CancellationToken> ReturnsAsync(System.Net.HttpStatusCode statusCode, byte[] bytes, string mediaType) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage>, System.Net.Http.HttpRequestMessage, System.Threading.CancellationToken> ReturnsAsync(System.Net.HttpStatusCode statusCode, string content) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage>, System.Net.Http.HttpRequestMessage, System.Threading.CancellationToken> ReturnsAsync(System.Net.HttpStatusCode statusCode, string content, string mediaType) { }
        }
        extension<TVerify>(TVerify verify) where TVerify : class, Mockolate.Verify.IMockVerify<System.Net.Http.HttpClient>
        {
            public Mockolate.Verify.VerificationResult<TVerify> DeleteAsync(Mockolate.Parameters.IParameter<System.Uri?> requestUri) { }
            public Mockolate.Verify.VerificationResult<TVerify> DeleteAsync(Mockolate.Parameters.IParameter<System.Uri?> requestUri, Mockolate.Parameters.IParameter<System.Threading.CancellationToken> cancellationToken) { }
            public Mockolate.Verify.VerificationResult<TVerify> DeleteAsync(Mockolate.Parameters.IParameter<string?> requestUri) { }
            public Mockolate.Verify.VerificationResult<TVerify> DeleteAsync(Mockolate.Parameters.IParameter<string?> requestUri, Mockolate.Parameters.IParameter<System.Threading.CancellationToken> cancellationToken) { }
            public Mockolate.Verify.VerificationResult<TVerify> GetAsync(Mockolate.Parameters.IParameter<System.Uri?> requestUri) { }
            public Mockolate.Verify.VerificationResult<TVerify> GetAsync(Mockolate.Parameters.IParameter<System.Uri?> requestUri, Mockolate.Parameters.IParameter<System.Threading.CancellationToken> cancellationToken) { }
            public Mockolate.Verify.VerificationResult<TVerify> GetAsync(Mockolate.Parameters.IParameter<string?> requestUri) { }
            public Mockolate.Verify.VerificationResult<TVerify> GetAsync(Mockolate.Parameters.IParameter<string?> requestUri, Mockolate.Parameters.IParameter<System.Threading.CancellationToken> cancellationToken) { }
            public Mockolate.Verify.VerificationResult<TVerify> PatchAsync(Mockolate.Parameters.IParameter<System.Uri?> requestUri, Mockolate.Parameters.IParameter<System.Net.Http.HttpContent?> content, Mockolate.Parameters.IParameter<System.Threading.CancellationToken> cancellationToken) { }
            public Mockolate.Verify.VerificationResult<TVerify> PatchAsync(Mockolate.Parameters.IParameter<System.Uri?> requestUri, Mockolate.Parameters.IParameter<System.Net.Http.HttpContent?>? content = null) { }
            public Mockolate.Verify.VerificationResult<TVerify> PatchAsync(Mockolate.Parameters.IParameter<string?> requestUri, Mockolate.Parameters.IParameter<System.Net.Http.HttpContent?> content, Mockolate.Parameters.IParameter<System.Threading.CancellationToken> cancellationToken) { }
            public Mockolate.Verify.VerificationResult<TVerify> PatchAsync(Mockolate.Parameters.IParameter<string?> requestUri, Mockolate.Parameters.IParameter<System.Net.Http.HttpContent?>? content = null) { }
            public Mockolate.Verify.VerificationResult<TVerify> PostAsync(Mockolate.Parameters.IParameter<System.Uri?> requestUri, Mockolate.Parameters.IParameter<System.Net.Http.HttpContent?> content, Mockolate.Parameters.IParameter<System.Threading.CancellationToken> cancellationToken) { }
            public Mockolate.Verify.VerificationResult<TVerify> PostAsync(Mockolate.Parameters.IParameter<System.Uri?> requestUri, Mockolate.Parameters.IParameter<System.Net.Http.HttpContent?>? content = null) { }
            public Mockolate.Verify.VerificationResult<TVerify> PostAsync(Mockolate.Parameters.IParameter<string?> requestUri, Mockolate.Parameters.IParameter<System.Net.Http.HttpContent?> content, Mockolate.Parameters.IParameter<System.Threading.CancellationToken> cancellationToken) { }
            public Mockolate.Verify.VerificationResult<TVerify> PostAsync(Mockolate.Parameters.IParameter<string?> requestUri, Mockolate.Parameters.IParameter<System.Net.Http.HttpContent?>? content = null) { }
            public Mockolate.Verify.VerificationResult<TVerify> PutAsync(Mockolate.Parameters.IParameter<System.Uri?> requestUri, Mockolate.Parameters.IParameter<System.Net.Http.HttpContent?> content, Mockolate.Parameters.IParameter<System.Threading.CancellationToken> cancellationToken) { }
            public Mockolate.Verify.VerificationResult<TVerify> PutAsync(Mockolate.Parameters.IParameter<System.Uri?> requestUri, Mockolate.Parameters.IParameter<System.Net.Http.HttpContent?>? content = null) { }
            public Mockolate.Verify.VerificationResult<TVerify> PutAsync(Mockolate.Parameters.IParameter<string?> requestUri, Mockolate.Parameters.IParameter<System.Net.Http.HttpContent?> content, Mockolate.Parameters.IParameter<System.Threading.CancellationToken> cancellationToken) { }
            public Mockolate.Verify.VerificationResult<TVerify> PutAsync(Mockolate.Parameters.IParameter<string?> requestUri, Mockolate.Parameters.IParameter<System.Net.Http.HttpContent?>? content = null) { }
        }
    }
    public interface IDefaultValueGenerator
    {
        object? GenerateValue(System.Type type, params object?[] parameters);
    }
    public interface IInteractiveMock<out T>
    {
    }
    public interface IMock
    {
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        Mockolate.Internals.MockRegistry MockRegistry { get; }
        string ToString();
    }
    public interface IMockBehaviorAccess
    {
        Mockolate.MockBehavior Set<T>(T value);
        bool TryGet<T>([System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T value);
        bool TryGetConstructorParameters<T>([System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out object?[]? parameters);
    }
    public interface IParameterValueProvider
    {
        int? CountValues(Mockolate.ParameterValueContext context) { }
        object? ProvideValue(Mockolate.ParameterValueContext context);
    }
    public interface IParameterValueProvider<out T> : Mockolate.IParameterValueProvider
    {
        T ProvideValue(Mockolate.ParameterValueContext context);
    }
    public class It
    {
        public static Mockolate.It.IContainsParameter<T> Contains<T>(T item, [System.Runtime.CompilerServices.CallerArgumentExpression("item")] string doNotPopulateThisValue = "") { }
        public static Mockolate.It.IIsParameter<T> Is<T>(T value, [System.Runtime.CompilerServices.CallerArgumentExpression("value")] string doNotPopulateThisValue = "") { }
        public static Mockolate.Parameters.IParameterWithCallback<T> IsAny<T>() { }
        public static Mockolate.Parameters.IOutParameter<T> IsAnyOut<T>() { }
        public static Mockolate.Parameters.IOutParameter<Mockolate.Setup.ReadOnlySpanWrapper<T>> IsAnyOutReadOnlySpan<T>() { }
        public static Mockolate.Parameters.IOutRefStructParameter<T> IsAnyOutRefStruct<T>() where T : allows ref struct { }
        public static Mockolate.Parameters.IOutParameter<Mockolate.Setup.SpanWrapper<T>> IsAnyOutSpan<T>() { }
        public static Mockolate.Parameters.IVerifyReadOnlySpanParameter<T> IsAnyReadOnlySpan<T>() { }
        public static Mockolate.Parameters.IRefParameter<T> IsAnyRef<T>() { }
        public static Mockolate.Parameters.IRefParameter<Mockolate.Setup.ReadOnlySpanWrapper<T>> IsAnyRefReadOnlySpan<T>() { }
        public static Mockolate.Parameters.IRefRefStructParameter<T> IsAnyRefRefStruct<T>() where T : allows ref struct { }
        public static Mockolate.Parameters.IRefParameter<Mockolate.Setup.SpanWrapper<T>> IsAnyRefSpan<T>() { }
        public static Mockolate.Parameters.IParameter<T> IsAnyRefStruct<T>() where T : allows ref struct { }
        public static Mockolate.Parameters.IVerifySpanParameter<T> IsAnySpan<T>() { }
        public static Mockolate.Parameters.IParameterWithCallback<bool> IsFalse() { }
        public static Mockolate.It.IInRangeParameter<T> IsInRange<T>(T minimum, T maximum, [System.Runtime.CompilerServices.CallerArgumentExpression("minimum")] string doNotPopulateThisValue1 = "", [System.Runtime.CompilerServices.CallerArgumentExpression("maximum")] string doNotPopulateThisValue2 = "") where T : System.IComparable<T> { }
        public static Mockolate.It.IIsNotParameter<T> IsNot<T>(T value, [System.Runtime.CompilerServices.CallerArgumentExpression("value")] string doNotPopulateThisValue = "") { }
        public static Mockolate.Parameters.IParameterWithCallback<T> IsNotNull<T>() { }
        public static Mockolate.It.IIsNotOneOfParameter<T> IsNotOneOf<T>(params System.Collections.Generic.IEnumerable<T> values) { }
        public static Mockolate.Parameters.IParameterWithCallback<T> IsNull<T>() { }
        public static Mockolate.It.IIsOneOfParameter<T> IsOneOf<T>(params System.Collections.Generic.IEnumerable<T> values) { }
        public static Mockolate.Parameters.IOutParameter<T> IsOut<T>(System.Func<T> setter, [System.Runtime.CompilerServices.CallerArgumentExpression("setter")] string doNotPopulateThisValue = "") { }
        [System.Runtime.CompilerServices.OverloadResolutionPriority(-1)]
        public static Mockolate.Parameters.IOutRefStructParameter<T> IsOut<T>(Mockolate.RefStructFactory<T> setter, [System.Runtime.CompilerServices.CallerArgumentExpression("setter")] string doNotPopulateThisValue = "") where T : allows ref struct { }
        public static Mockolate.Parameters.IVerifyOutParameter<T> IsOut<T>() { }
        public static Mockolate.Parameters.IOutParameter<Mockolate.Setup.ReadOnlySpanWrapper<T>> IsOutReadOnlySpan<T>(System.Func<Mockolate.Setup.ReadOnlySpanWrapper<T>> setter, [System.Runtime.CompilerServices.CallerArgumentExpression("setter")] string doNotPopulateThisValue = "") { }
        public static Mockolate.Parameters.IOutParameter<Mockolate.Setup.SpanWrapper<T>> IsOutSpan<T>(System.Func<Mockolate.Setup.SpanWrapper<T>> setter, [System.Runtime.CompilerServices.CallerArgumentExpression("setter")] string doNotPopulateThisValue = "") { }
        public static Mockolate.Parameters.IVerifyReadOnlySpanParameter<T> IsReadOnlySpan<T>(System.Func<T[], bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") { }
        public static Mockolate.Parameters.IRefParameter<T> IsRef<T>(System.Func<T, T> setter, [System.Runtime.CompilerServices.CallerArgumentExpression("setter")] string doNotPopulateThisValue = "") { }
        public static Mockolate.Parameters.IRefParameter<T> IsRef<T>(System.Func<T, bool> predicate, System.Func<T, T> setter, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue1 = "", [System.Runtime.CompilerServices.CallerArgumentExpression("setter")] string doNotPopulateThisValue2 = "") { }
        public static Mockolate.Parameters.IRefParameter<T> IsRef<T>(System.Func<T, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") { }
        [System.Runtime.CompilerServices.OverloadResolutionPriority(-1)]
        public static Mockolate.Parameters.IRefRefStructParameter<T> IsRef<T>(Mockolate.RefStructPredicate<T> predicate, Mockolate.RefStructTransform<T> setter, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue1 = "", [System.Runtime.CompilerServices.CallerArgumentExpression("setter")] string doNotPopulateThisValue2 = "") where T : allows ref struct { }
        [System.Runtime.CompilerServices.OverloadResolutionPriority(-1)]
        public static Mockolate.Parameters.IRefRefStructParameter<T> IsRef<T>(Mockolate.RefStructPredicate<T> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where T : allows ref struct { }
        [System.Runtime.CompilerServices.OverloadResolutionPriority(-1)]
        public static Mockolate.Parameters.IRefRefStructParameter<T> IsRef<T>(Mockolate.RefStructTransform<T> setter, [System.Runtime.CompilerServices.CallerArgumentExpression("setter")] string doNotPopulateThisValue = "") where T : allows ref struct { }
        public static Mockolate.Parameters.IVerifyRefParameter<T> IsRef<T>() { }
        public static Mockolate.Parameters.IRefParameter<Mockolate.Setup.ReadOnlySpanWrapper<T>> IsRefReadOnlySpan<T>(System.Func<Mockolate.Setup.ReadOnlySpanWrapper<T>, Mockolate.Setup.ReadOnlySpanWrapper<T>> setter, [System.Runtime.CompilerServices.CallerArgumentExpression("setter")] string doNotPopulateThisValue = "") { }
        public static Mockolate.Parameters.IRefParameter<Mockolate.Setup.ReadOnlySpanWrapper<T>> IsRefReadOnlySpan<T>(System.Func<Mockolate.Setup.ReadOnlySpanWrapper<T>, bool> predicate, System.Func<Mockolate.Setup.ReadOnlySpanWrapper<T>, Mockolate.Setup.ReadOnlySpanWrapper<T>> setter, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue1 = "", [System.Runtime.CompilerServices.CallerArgumentExpression("setter")] string doNotPopulateThisValue2 = "") { }
        public static Mockolate.Parameters.IRefParameter<Mockolate.Setup.ReadOnlySpanWrapper<T>> IsRefReadOnlySpan<T>(System.Func<Mockolate.Setup.ReadOnlySpanWrapper<T>, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") { }
        public static Mockolate.Parameters.IRefParameter<Mockolate.Setup.SpanWrapper<T>> IsRefSpan<T>(System.Func<Mockolate.Setup.SpanWrapper<T>, Mockolate.Setup.SpanWrapper<T>> setter, [System.Runtime.CompilerServices.CallerArgumentExpression("setter")] string doNotPopulateThisValue = "") { }
        public static Mockolate.Parameters.IRefParameter<Mockolate.Setup.SpanWrapper<T>> IsRefSpan<T>(System.Func<Mockolate.Setup.SpanWrapper<T>, bool> predicate, System.Func<Mockolate.Setup.SpanWrapper<T>, Mockolate.Setup.SpanWrapper<T>> setter, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue1 = "", [System.Runtime.CompilerServices.CallerArgumentExpression("setter")] string doNotPopulateThisValue2 = "") { }
        public static Mockolate.Parameters.IRefParameter<Mockolate.Setup.SpanWrapper<T>> IsRefSpan<T>(System.Func<Mockolate.Setup.SpanWrapper<T>, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") { }
        public static Mockolate.Parameters.IParameter<T> IsRefStruct<T>(Mockolate.RefStructPredicate<T> predicate) where T : allows ref struct { }
        public static Mockolate.Parameters.IParameter<T> IsRefStructBy<T, TProjected>(Mockolate.RefStructProjection<T, TProjected> projection) where T : allows ref struct where TProjected : notnull { }
        public static Mockolate.Parameters.IParameter<T> IsRefStructBy<T, TProjected>(Mockolate.RefStructProjection<T, TProjected> projection, System.Func<TProjected, bool> projectedPredicate) where T : allows ref struct where TProjected : notnull { }
        public static Mockolate.Parameters.IVerifySpanParameter<T> IsSpan<T>(System.Func<T[], bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") { }
        public static Mockolate.Parameters.IParameterWithCallback<bool> IsTrue() { }
        public static Mockolate.It.IParameterMatches Matches(string pattern) { }
        public static Mockolate.Parameters.IParameterWithCallback<T> Satisfies<T>(System.Func<T, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") { }
        public static Mockolate.It.ISequenceEqualsParameter<T> SequenceEquals<T>(params System.Collections.Generic.IEnumerable<T> values) { }
        public interface IContainsParameter<T> : Mockolate.Parameters.IParameter, Mockolate.Parameters.IParameter<System.Collections.Generic.HashSet<T>>, Mockolate.Parameters.IParameter<System.Collections.Generic.ICollection<T>>, Mockolate.Parameters.IParameter<System.Collections.Generic.IEnumerable<T>>, Mockolate.Parameters.IParameter<System.Collections.Generic.IList<T>>, Mockolate.Parameters.IParameter<System.Collections.Generic.IReadOnlyCollection<T>>, Mockolate.Parameters.IParameter<System.Collections.Generic.IReadOnlyList<T>>, Mockolate.Parameters.IParameter<System.Collections.Generic.ISet<T>>, Mockolate.Parameters.IParameter<System.Collections.Generic.List<T>>, Mockolate.Parameters.IParameter<System.Collections.Generic.Queue<T>>, Mockolate.Parameters.IParameter<System.Collections.Generic.Stack<T>>, Mockolate.Parameters.IParameter<T[]>
        {
            Mockolate.It.IContainsParameter<T> Using(System.Collections.Generic.IEqualityComparer<T> comparer, [System.Runtime.CompilerServices.CallerArgumentExpression("comparer")] string doNotPopulateThisValue = "");
        }
        public interface IInRangeParameter<out T> : Mockolate.Parameters.IParameter, Mockolate.Parameters.IParameter<out T>, Mockolate.Parameters.IParameterWithCallback<out T>
        {
            Mockolate.Parameters.IParameterWithCallback<out T> Exclusive();
            Mockolate.Parameters.IParameterWithCallback<out T> Inclusive();
        }
        public interface IIsNotOneOfParameter<out T> : Mockolate.Parameters.IParameter, Mockolate.Parameters.IParameter<out T>, Mockolate.Parameters.IParameterWithCallback<out T>
        {
            Mockolate.It.IIsNotOneOfParameter<out T> Using(System.Collections.Generic.IEqualityComparer<out T> comparer, [System.Runtime.CompilerServices.CallerArgumentExpression("comparer")] string doNotPopulateThisValue = "");
        }
        public interface IIsNotParameter<out T> : Mockolate.Parameters.IParameter, Mockolate.Parameters.IParameter<out T>, Mockolate.Parameters.IParameterWithCallback<out T>
        {
            Mockolate.It.IIsNotParameter<out T> Using(System.Collections.Generic.IEqualityComparer<out T> comparer, [System.Runtime.CompilerServices.CallerArgumentExpression("comparer")] string doNotPopulateThisValue = "");
        }
        public interface IIsOneOfParameter<out T> : Mockolate.Parameters.IParameter, Mockolate.Parameters.IParameter<out T>, Mockolate.Parameters.IParameterWithCallback<out T>
        {
            Mockolate.It.IIsOneOfParameter<out T> Using(System.Collections.Generic.IEqualityComparer<out T> comparer, [System.Runtime.CompilerServices.CallerArgumentExpression("comparer")] string doNotPopulateThisValue = "");
        }
        public interface IIsParameter<out T> : Mockolate.Parameters.IParameter, Mockolate.Parameters.IParameter<out T>, Mockolate.Parameters.IParameterWithCallback<out T>
        {
            Mockolate.It.IIsParameter<out T> Using(System.Collections.Generic.IEqualityComparer<out T> comparer, [System.Runtime.CompilerServices.CallerArgumentExpression("comparer")] string doNotPopulateThisValue = "");
        }
        public interface IParameterMatches : Mockolate.Parameters.IParameter, Mockolate.Parameters.IParameter<string>, Mockolate.Parameters.IParameterWithCallback<string>
        {
            Mockolate.It.IParameterMatches AsRegex(System.Text.RegularExpressions.RegexOptions options = System.Text.RegularExpressions.RegexOptions.None, System.TimeSpan? timeout = null, [System.Runtime.CompilerServices.CallerArgumentExpression("options")] string doNotPopulateThisValue1 = "", [System.Runtime.CompilerServices.CallerArgumentExpression("timeout")] string doNotPopulateThisValue2 = "");
            Mockolate.It.IParameterMatches CaseSensitive(bool caseSensitive = true);
        }
        public interface ISequenceEqualsParameter<T> : Mockolate.Parameters.IParameter, Mockolate.Parameters.IParameter<System.Collections.Generic.ICollection<T>>, Mockolate.Parameters.IParameter<System.Collections.Generic.IEnumerable<T>>, Mockolate.Parameters.IParameter<System.Collections.Generic.IList<T>>, Mockolate.Parameters.IParameter<System.Collections.Generic.IReadOnlyCollection<T>>, Mockolate.Parameters.IParameter<System.Collections.Generic.IReadOnlyList<T>>, Mockolate.Parameters.IParameter<System.Collections.Generic.List<T>>, Mockolate.Parameters.IParameter<System.Collections.Generic.Queue<T>>, Mockolate.Parameters.IParameter<System.Collections.Generic.Stack<T>>, Mockolate.Parameters.IParameter<T[]>
        {
            Mockolate.It.ISequenceEqualsParameter<T> Using(System.Collections.Generic.IEqualityComparer<T> comparer, [System.Runtime.CompilerServices.CallerArgumentExpression("comparer")] string doNotPopulateThisValue = "");
        }
    }
    public class Match
    {
        public static Mockolate.Parameters.IParameters AnyParameters() { }
        public static Mockolate.Parameters.IParameters Parameters(System.Func<object?[], bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") { }
        public static Mockolate.Parameters.IDefaultEventParameters WithDefaultParameters() { }
    }
    public record MockBehavior : Mockolate.IMockBehaviorAccess, System.IEquatable<Mockolate.MockBehavior>
    {
        protected MockBehavior(Mockolate.MockBehavior original) { }
        public MockBehavior(Mockolate.IDefaultValueGenerator defaultValue) { }
        public Mockolate.IDefaultValueGenerator DefaultValue { get; }
        protected virtual System.Type EqualityContract { get; }
        public bool SkipAutoMocking { get; init; }
        public bool SkipBaseClass { get; init; }
        public bool SkipInteractionRecording { get; init; }
        public bool ThrowWhenNotSetup { get; init; }
        public override bool Equals(object? obj) { }
        public virtual bool Equals(Mockolate.MockBehavior? other) { }
        public override int GetHashCode() { }
        protected virtual bool PrintMembers(System.Text.StringBuilder builder) { }
        public Mockolate.MockBehavior SkippingAutoMocking(bool skipAutoMocking = true) { }
        public Mockolate.MockBehavior SkippingBaseClass(bool skipBaseClass = true) { }
        public Mockolate.MockBehavior SkippingInteractionRecording(bool skipInteractionRecording = true) { }
        public Mockolate.MockBehavior ThrowingWhenNotSetup(bool throwWhenNotSetup = true) { }
        public override string ToString() { }
        public Mockolate.MockBehavior UseConstructorParametersFor<T>(System.Func<object?[]> parameters) { }
        public Mockolate.MockBehavior UseConstructorParametersFor<T>(params object?[] parameters) { }
        public Mockolate.MockBehavior WithDefaultValueFor(params Mockolate.DefaultValueFactory[] defaultValueFactories) { }
        public Mockolate.MockBehavior WithDefaultValueFor<T>(System.Func<T> factory) { }
        public Mockolate.MockBehavior WithDefaultValueGenerator(Mockolate.IDefaultValueGenerator defaultValueGenerator) { }
        public static bool operator ==(Mockolate.MockBehavior? left, Mockolate.MockBehavior? right) { }
        public static bool operator !=(Mockolate.MockBehavior? left, Mockolate.MockBehavior? right) { }
    }
    public static class ParameterExtensions
    {
        extension(Mockolate.It.IIsParameter<System.DateTime> parameter)
        {
            public Mockolate.Parameters.IParameterWithCallback<System.DateTime> Within(System.TimeSpan tolerance, [System.Runtime.CompilerServices.CallerArgumentExpression("tolerance")] string doNotPopulateThisValue = "") { }
        }
        extension(Mockolate.It.IIsParameter<System.DateTime?> parameter)
        {
            public Mockolate.Parameters.IParameterWithCallback<System.DateTime?> Within(System.TimeSpan tolerance, [System.Runtime.CompilerServices.CallerArgumentExpression("tolerance")] string doNotPopulateThisValue = "") { }
        }
        extension(Mockolate.It.IIsParameter<System.DateTimeOffset> parameter)
        {
            public Mockolate.Parameters.IParameterWithCallback<System.DateTimeOffset> Within(System.TimeSpan tolerance, [System.Runtime.CompilerServices.CallerArgumentExpression("tolerance")] string doNotPopulateThisValue = "") { }
        }
        extension(Mockolate.It.IIsParameter<System.DateTimeOffset?> parameter)
        {
            public Mockolate.Parameters.IParameterWithCallback<System.DateTimeOffset?> Within(System.TimeSpan tolerance, [System.Runtime.CompilerServices.CallerArgumentExpression("tolerance")] string doNotPopulateThisValue = "") { }
        }
        extension(Mockolate.It.IIsParameter<System.TimeSpan> parameter)
        {
            public Mockolate.Parameters.IParameterWithCallback<System.TimeSpan> Within(System.TimeSpan tolerance, [System.Runtime.CompilerServices.CallerArgumentExpression("tolerance")] string doNotPopulateThisValue = "") { }
        }
        extension(Mockolate.It.IIsParameter<System.TimeSpan?> parameter)
        {
            public Mockolate.Parameters.IParameterWithCallback<System.TimeSpan?> Within(System.TimeSpan tolerance, [System.Runtime.CompilerServices.CallerArgumentExpression("tolerance")] string doNotPopulateThisValue = "") { }
        }
        extension(Mockolate.It.IIsParameter<decimal> parameter)
        {
            public Mockolate.Parameters.IParameterWithCallback<decimal> Within(decimal tolerance, [System.Runtime.CompilerServices.CallerArgumentExpression("tolerance")] string doNotPopulateThisValue = "") { }
        }
        extension(Mockolate.It.IIsParameter<decimal?> parameter)
        {
            public Mockolate.Parameters.IParameterWithCallback<decimal?> Within(decimal tolerance, [System.Runtime.CompilerServices.CallerArgumentExpression("tolerance")] string doNotPopulateThisValue = "") { }
        }
        extension(Mockolate.It.IIsParameter<double> parameter)
        {
            public Mockolate.Parameters.IParameterWithCallback<double> Within(double tolerance, [System.Runtime.CompilerServices.CallerArgumentExpression("tolerance")] string doNotPopulateThisValue = "") { }
        }
        extension(Mockolate.It.IIsParameter<double?> parameter)
        {
            public Mockolate.Parameters.IParameterWithCallback<double?> Within(double tolerance, [System.Runtime.CompilerServices.CallerArgumentExpression("tolerance")] string doNotPopulateThisValue = "") { }
        }
        extension(Mockolate.It.IIsParameter<float> parameter)
        {
            public Mockolate.Parameters.IParameterWithCallback<float> Within(float tolerance, [System.Runtime.CompilerServices.CallerArgumentExpression("tolerance")] string doNotPopulateThisValue = "") { }
        }
        extension(Mockolate.It.IIsParameter<float?> parameter)
        {
            public Mockolate.Parameters.IParameterWithCallback<float?> Within(float tolerance, [System.Runtime.CompilerServices.CallerArgumentExpression("tolerance")] string doNotPopulateThisValue = "") { }
        }
        extension<T>(Mockolate.Parameters.IOutParameter<T> parameter)
        {
            public Mockolate.Parameters.IOutParameter<T> Monitor(out Mockolate.Parameters.IParameterMonitor<T> monitor) { }
        }
        extension<T>(Mockolate.Parameters.IParameterWithCallback<T> parameter)
        {
            public Mockolate.Parameters.IParameterWithCallback<T> Monitor(out Mockolate.Parameters.IParameterMonitor<T> monitor) { }
        }
        extension<T>(Mockolate.Parameters.IRefParameter<T> parameter)
        {
            public Mockolate.Parameters.IRefParameter<T> Monitor(out Mockolate.Parameters.IParameterMonitor<T> monitor) { }
        }
    }
    public sealed class ParameterValueContext
    {
        public ParameterValueContext(System.Reflection.ParameterInfo parameter) { }
        public System.Reflection.ParameterInfo Parameter { get; }
    }
    [System.AttributeUsage(System.AttributeTargets.Class)]
    public sealed class ProvidesValuesForAttribute : System.Attribute
    {
        public ProvidesValuesForAttribute(params System.Type[]? types) { }
        public System.Type[] Types { get; }
    }
    public delegate T RefStructFactory<out T>() where T : allows ref struct;
    public delegate bool RefStructPredicate<in T>(T value) where T : allows ref struct;
    public delegate TProjected RefStructProjection<in T, out TProjected>(T value) where T : allows ref struct;
    public delegate T RefStructTransform<T>(T value) where T : allows ref struct;
    public static class ReturnsThrowsAsyncExtensions
    {
        extension<TReturn, T1, T2, T3, T4>(Mockolate.Setup.IReturnMethodSetup<System.Threading.Tasks.Task<TReturn>, T1, T2, T3, T4> setup)
        {
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.Task<TReturn>, T1, T2, T3, T4> ReturnsAsync(System.Func<TReturn> callback) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.Task<TReturn>, T1, T2, T3, T4> ReturnsAsync(TReturn returnValue) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.Task<TReturn>, T1, T2, T3, T4> ThrowsAsync(System.Exception exception) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.Task<TReturn>, T1, T2, T3, T4> ThrowsAsync(System.Func<System.Exception> callback) { }
        }
        extension<TReturn, T1, T2, T3>(Mockolate.Setup.IReturnMethodSetup<System.Threading.Tasks.Task<TReturn>, T1, T2, T3> setup)
        {
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.Task<TReturn>, T1, T2, T3> ReturnsAsync(System.Func<TReturn> callback) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.Task<TReturn>, T1, T2, T3> ReturnsAsync(TReturn returnValue) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.Task<TReturn>, T1, T2, T3> ThrowsAsync(System.Exception exception) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.Task<TReturn>, T1, T2, T3> ThrowsAsync(System.Func<System.Exception> callback) { }
        }
        extension<TReturn, T1, T2>(Mockolate.Setup.IReturnMethodSetup<System.Threading.Tasks.Task<TReturn>, T1, T2> setup)
        {
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.Task<TReturn>, T1, T2> ReturnsAsync(System.Func<TReturn> callback) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.Task<TReturn>, T1, T2> ReturnsAsync(TReturn returnValue) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.Task<TReturn>, T1, T2> ThrowsAsync(System.Exception exception) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.Task<TReturn>, T1, T2> ThrowsAsync(System.Func<System.Exception> callback) { }
        }
        extension<TReturn, T1>(Mockolate.Setup.IReturnMethodSetup<System.Threading.Tasks.Task<TReturn>, T1> setup)
        {
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.Task<TReturn>, T1> ReturnsAsync(System.Func<TReturn> callback) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.Task<TReturn>, T1> ReturnsAsync(TReturn returnValue) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.Task<TReturn>, T1> ThrowsAsync(System.Exception exception) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.Task<TReturn>, T1> ThrowsAsync(System.Func<System.Exception> callback) { }
        }
        extension<TReturn>(Mockolate.Setup.IReturnMethodSetup<System.Threading.Tasks.Task<TReturn>> setup)
        {
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.Task<TReturn>> ReturnsAsync(System.Func<TReturn> callback) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.Task<TReturn>> ReturnsAsync(TReturn returnValue) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.Task<TReturn>> ThrowsAsync(System.Exception exception) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.Task<TReturn>> ThrowsAsync(System.Func<System.Exception> callback) { }
        }
        extension<TReturn, T1, T2, T3, T4>(Mockolate.Setup.IReturnMethodSetup<System.Threading.Tasks.ValueTask<TReturn>, T1, T2, T3, T4> setup)
        {
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.ValueTask<TReturn>, T1, T2, T3, T4> ReturnsAsync(System.Func<TReturn> callback) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.ValueTask<TReturn>, T1, T2, T3, T4> ReturnsAsync(TReturn returnValue) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.ValueTask<TReturn>, T1, T2, T3, T4> ThrowsAsync(System.Exception exception) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.ValueTask<TReturn>, T1, T2, T3, T4> ThrowsAsync(System.Func<System.Exception> callback) { }
        }
        extension<TReturn, T1, T2, T3>(Mockolate.Setup.IReturnMethodSetup<System.Threading.Tasks.ValueTask<TReturn>, T1, T2, T3> setup)
        {
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.ValueTask<TReturn>, T1, T2, T3> ReturnsAsync(System.Func<TReturn> callback) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.ValueTask<TReturn>, T1, T2, T3> ReturnsAsync(TReturn returnValue) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.ValueTask<TReturn>, T1, T2, T3> ThrowsAsync(System.Exception exception) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.ValueTask<TReturn>, T1, T2, T3> ThrowsAsync(System.Func<System.Exception> callback) { }
        }
        extension<TReturn, T1, T2>(Mockolate.Setup.IReturnMethodSetup<System.Threading.Tasks.ValueTask<TReturn>, T1, T2> setup)
        {
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.ValueTask<TReturn>, T1, T2> ReturnsAsync(System.Func<TReturn> callback) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.ValueTask<TReturn>, T1, T2> ReturnsAsync(TReturn returnValue) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.ValueTask<TReturn>, T1, T2> ThrowsAsync(System.Exception exception) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.ValueTask<TReturn>, T1, T2> ThrowsAsync(System.Func<System.Exception> callback) { }
        }
        extension<TReturn, T1>(Mockolate.Setup.IReturnMethodSetup<System.Threading.Tasks.ValueTask<TReturn>, T1> setup)
        {
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.ValueTask<TReturn>, T1> ReturnsAsync(System.Func<TReturn> callback) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.ValueTask<TReturn>, T1> ReturnsAsync(TReturn returnValue) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.ValueTask<TReturn>, T1> ThrowsAsync(System.Exception exception) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.ValueTask<TReturn>, T1> ThrowsAsync(System.Func<System.Exception> callback) { }
        }
        extension<TReturn>(Mockolate.Setup.IReturnMethodSetup<System.Threading.Tasks.ValueTask<TReturn>> setup)
        {
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.ValueTask<TReturn>> ReturnsAsync(System.Func<TReturn> callback) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.ValueTask<TReturn>> ReturnsAsync(TReturn returnValue) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.ValueTask<TReturn>> ThrowsAsync(System.Exception exception) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.ValueTask<TReturn>> ThrowsAsync(System.Func<System.Exception> callback) { }
        }
        extension<TReturn, T1, T2, T3, T4>(Mockolate.Setup.IReturnMethodSetupWithCallback<System.Threading.Tasks.Task<TReturn>, T1, T2, T3, T4> setup)
        {
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.Task<TReturn>, T1, T2, T3, T4> ReturnsAsync(System.Func<T1, T2, T3, T4, TReturn> callback) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.Task<TReturn>, T1, T2, T3, T4> ThrowsAsync(System.Func<T1, T2, T3, T4, System.Exception> callback) { }
        }
        extension<TReturn, T1, T2, T3>(Mockolate.Setup.IReturnMethodSetupWithCallback<System.Threading.Tasks.Task<TReturn>, T1, T2, T3> setup)
        {
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.Task<TReturn>, T1, T2, T3> ReturnsAsync(System.Func<T1, T2, T3, TReturn> callback) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.Task<TReturn>, T1, T2, T3> ThrowsAsync(System.Func<T1, T2, T3, System.Exception> callback) { }
        }
        extension<TReturn, T1, T2>(Mockolate.Setup.IReturnMethodSetupWithCallback<System.Threading.Tasks.Task<TReturn>, T1, T2> setup)
        {
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.Task<TReturn>, T1, T2> ReturnsAsync(System.Func<T1, T2, TReturn> callback) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.Task<TReturn>, T1, T2> ThrowsAsync(System.Func<T1, T2, System.Exception> callback) { }
        }
        extension<TReturn, T1>(Mockolate.Setup.IReturnMethodSetupWithCallback<System.Threading.Tasks.Task<TReturn>, T1> setup)
        {
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.Task<TReturn>, T1> ReturnsAsync(System.Func<T1, TReturn> callback) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.Task<TReturn>, T1> ThrowsAsync(System.Func<T1, System.Exception> callback) { }
        }
        extension<TReturn, T1, T2, T3, T4>(Mockolate.Setup.IReturnMethodSetupWithCallback<System.Threading.Tasks.ValueTask<TReturn>, T1, T2, T3, T4> setup)
        {
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.ValueTask<TReturn>, T1, T2, T3, T4> ReturnsAsync(System.Func<T1, T2, T3, T4, TReturn> callback) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.ValueTask<TReturn>, T1, T2, T3, T4> ThrowsAsync(System.Func<T1, T2, T3, T4, System.Exception> callback) { }
        }
        extension<TReturn, T1, T2, T3>(Mockolate.Setup.IReturnMethodSetupWithCallback<System.Threading.Tasks.ValueTask<TReturn>, T1, T2, T3> setup)
        {
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.ValueTask<TReturn>, T1, T2, T3> ReturnsAsync(System.Func<T1, T2, T3, TReturn> callback) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.ValueTask<TReturn>, T1, T2, T3> ThrowsAsync(System.Func<T1, T2, T3, System.Exception> callback) { }
        }
        extension<TReturn, T1, T2>(Mockolate.Setup.IReturnMethodSetupWithCallback<System.Threading.Tasks.ValueTask<TReturn>, T1, T2> setup)
        {
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.ValueTask<TReturn>, T1, T2> ReturnsAsync(System.Func<T1, T2, TReturn> callback) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.ValueTask<TReturn>, T1, T2> ThrowsAsync(System.Func<T1, T2, System.Exception> callback) { }
        }
        extension<TReturn, T1>(Mockolate.Setup.IReturnMethodSetupWithCallback<System.Threading.Tasks.ValueTask<TReturn>, T1> setup)
        {
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.ValueTask<TReturn>, T1> ReturnsAsync(System.Func<T1, TReturn> callback) { }
            public Mockolate.Setup.IReturnMethodSetupReturnBuilder<System.Threading.Tasks.ValueTask<TReturn>, T1> ThrowsAsync(System.Func<T1, System.Exception> callback) { }
        }
    }
    public static class SetupExtensions
    {
        extension(Mockolate.Setup.IEventSubscriptionSetupCallbackWhenBuilder setup)
        {
            public void Forever() { }
            public Mockolate.Setup.IEventSetup OnlyOnce() { }
        }
        extension(Mockolate.Setup.IEventUnsubscriptionSetupCallbackWhenBuilder setup)
        {
            public void Forever() { }
            public Mockolate.Setup.IEventSetup OnlyOnce() { }
        }
        extension(Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder setup)
        {
            public Mockolate.Setup.IGenericMethodSetup OnlyOnce() { }
        }
        extension<T1, T2, T3, T4>(Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3, T4> setup)
        {
            public Mockolate.Setup.IGenericMethodSetup<T1, T2, T3, T4> OnlyOnce() { }
        }
        extension<T1, T2, T3>(Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3> setup)
        {
            public Mockolate.Setup.IGenericMethodSetup<T1, T2, T3> OnlyOnce() { }
        }
        extension<T1, T2>(Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder<T1, T2> setup)
        {
            public Mockolate.Setup.IGenericMethodSetup<T1, T2> OnlyOnce() { }
        }
        extension<T1>(Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder<T1> setup)
        {
            public Mockolate.Setup.IGenericMethodSetup<T1> OnlyOnce() { }
        }
        extension(Mockolate.Setup.IGenericMethodSetupReturnWhenBuilder setup)
        {
            public Mockolate.Setup.IGenericMethodSetup OnlyOnce() { }
        }
        extension<T1, T2, T3, T4>(Mockolate.Setup.IGenericMethodSetupReturnWhenBuilder<T1, T2, T3, T4> setup)
        {
            public Mockolate.Setup.IGenericMethodSetup<T1, T2, T3, T4> OnlyOnce() { }
        }
        extension<T1, T2, T3>(Mockolate.Setup.IGenericMethodSetupReturnWhenBuilder<T1, T2, T3> setup)
        {
            public Mockolate.Setup.IGenericMethodSetup<T1, T2, T3> OnlyOnce() { }
        }
        extension<T1, T2>(Mockolate.Setup.IGenericMethodSetupReturnWhenBuilder<T1, T2> setup)
        {
            public Mockolate.Setup.IGenericMethodSetup<T1, T2> OnlyOnce() { }
        }
        extension<T1>(Mockolate.Setup.IGenericMethodSetupReturnWhenBuilder<T1> setup)
        {
            public Mockolate.Setup.IGenericMethodSetup<T1> OnlyOnce() { }
        }
        extension<TValue, T1, T2, T3, T4>(Mockolate.Setup.IIndexerGetterOnlySetupCallbackWhenBuilder<TValue, T1, T2, T3, T4> setup)
        {
            public Mockolate.Setup.IIndexerGetterOnlySetup<TValue, T1, T2, T3, T4> OnlyOnce() { }
        }
        extension<TValue, T1, T2, T3>(Mockolate.Setup.IIndexerGetterOnlySetupCallbackWhenBuilder<TValue, T1, T2, T3> setup)
        {
            public Mockolate.Setup.IIndexerGetterOnlySetup<TValue, T1, T2, T3> OnlyOnce() { }
        }
        extension<TValue, T1, T2>(Mockolate.Setup.IIndexerGetterOnlySetupCallbackWhenBuilder<TValue, T1, T2> setup)
        {
            public Mockolate.Setup.IIndexerGetterOnlySetup<TValue, T1, T2> OnlyOnce() { }
        }
        extension<TValue, T1>(Mockolate.Setup.IIndexerGetterOnlySetupCallbackWhenBuilder<TValue, T1> setup)
        {
            public Mockolate.Setup.IIndexerGetterOnlySetup<TValue, T1> OnlyOnce() { }
        }
        extension<TValue, T1, T2, T3, T4>(Mockolate.Setup.IIndexerGetterOnlySetupReturnWhenBuilder<TValue, T1, T2, T3, T4> setup)
        {
            public void Forever() { }
            public Mockolate.Setup.IIndexerGetterOnlySetup<TValue, T1, T2, T3, T4> OnlyOnce() { }
        }
        extension<TValue, T1, T2, T3>(Mockolate.Setup.IIndexerGetterOnlySetupReturnWhenBuilder<TValue, T1, T2, T3> setup)
        {
            public void Forever() { }
            public Mockolate.Setup.IIndexerGetterOnlySetup<TValue, T1, T2, T3> OnlyOnce() { }
        }
        extension<TValue, T1, T2>(Mockolate.Setup.IIndexerGetterOnlySetupReturnWhenBuilder<TValue, T1, T2> setup)
        {
            public void Forever() { }
            public Mockolate.Setup.IIndexerGetterOnlySetup<TValue, T1, T2> OnlyOnce() { }
        }
        extension<TValue, T1>(Mockolate.Setup.IIndexerGetterOnlySetupReturnWhenBuilder<TValue, T1> setup)
        {
            public void Forever() { }
            public Mockolate.Setup.IIndexerGetterOnlySetup<TValue, T1> OnlyOnce() { }
        }
        extension<TValue, T1, T2, T3, T4>(Mockolate.Setup.IIndexerGetterSetupCallbackWhenBuilder<TValue, T1, T2, T3, T4> setup)
        {
            public Mockolate.Setup.IIndexerSetup<TValue, T1, T2, T3, T4> OnlyOnce() { }
        }
        extension<TValue, T1, T2, T3>(Mockolate.Setup.IIndexerGetterSetupCallbackWhenBuilder<TValue, T1, T2, T3> setup)
        {
            public Mockolate.Setup.IIndexerSetup<TValue, T1, T2, T3> OnlyOnce() { }
        }
        extension<TValue, T1, T2>(Mockolate.Setup.IIndexerGetterSetupCallbackWhenBuilder<TValue, T1, T2> setup)
        {
            public Mockolate.Setup.IIndexerSetup<TValue, T1, T2> OnlyOnce() { }
        }
        extension<TValue, T1>(Mockolate.Setup.IIndexerGetterSetupCallbackWhenBuilder<TValue, T1> setup)
        {
            public Mockolate.Setup.IIndexerSetup<TValue, T1> OnlyOnce() { }
        }
        extension<TValue, T1, T2, T3, T4>(Mockolate.Setup.IIndexerSetterOnlySetupCallbackWhenBuilder<TValue, T1, T2, T3, T4> setup)
        {
            public Mockolate.Setup.IIndexerSetterOnlySetup<TValue, T1, T2, T3, T4> OnlyOnce() { }
        }
        extension<TValue, T1, T2, T3>(Mockolate.Setup.IIndexerSetterOnlySetupCallbackWhenBuilder<TValue, T1, T2, T3> setup)
        {
            public Mockolate.Setup.IIndexerSetterOnlySetup<TValue, T1, T2, T3> OnlyOnce() { }
        }
        extension<TValue, T1, T2>(Mockolate.Setup.IIndexerSetterOnlySetupCallbackWhenBuilder<TValue, T1, T2> setup)
        {
            public Mockolate.Setup.IIndexerSetterOnlySetup<TValue, T1, T2> OnlyOnce() { }
        }
        extension<TValue, T1>(Mockolate.Setup.IIndexerSetterOnlySetupCallbackWhenBuilder<TValue, T1> setup)
        {
            public Mockolate.Setup.IIndexerSetterOnlySetup<TValue, T1> OnlyOnce() { }
        }
        extension<TValue, T1, T2, T3, T4>(Mockolate.Setup.IIndexerSetterSetupCallbackWhenBuilder<TValue, T1, T2, T3, T4> setup)
        {
            public Mockolate.Setup.IIndexerSetup<TValue, T1, T2, T3, T4> OnlyOnce() { }
        }
        extension<TValue, T1, T2, T3>(Mockolate.Setup.IIndexerSetterSetupCallbackWhenBuilder<TValue, T1, T2, T3> setup)
        {
            public Mockolate.Setup.IIndexerSetup<TValue, T1, T2, T3> OnlyOnce() { }
        }
        extension<TValue, T1, T2>(Mockolate.Setup.IIndexerSetterSetupCallbackWhenBuilder<TValue, T1, T2> setup)
        {
            public Mockolate.Setup.IIndexerSetup<TValue, T1, T2> OnlyOnce() { }
        }
        extension<TValue, T1>(Mockolate.Setup.IIndexerSetterSetupCallbackWhenBuilder<TValue, T1> setup)
        {
            public Mockolate.Setup.IIndexerSetup<TValue, T1> OnlyOnce() { }
        }
        extension<TValue, T1, T2, T3, T4>(Mockolate.Setup.IIndexerSetupReturnWhenBuilder<TValue, T1, T2, T3, T4> setup)
        {
            public void Forever() { }
            public Mockolate.Setup.IIndexerSetup<TValue, T1, T2, T3, T4> OnlyOnce() { }
        }
        extension<TValue, T1, T2, T3>(Mockolate.Setup.IIndexerSetupReturnWhenBuilder<TValue, T1, T2, T3> setup)
        {
            public void Forever() { }
            public Mockolate.Setup.IIndexerSetup<TValue, T1, T2, T3> OnlyOnce() { }
        }
        extension<TValue, T1, T2>(Mockolate.Setup.IIndexerSetupReturnWhenBuilder<TValue, T1, T2> setup)
        {
            public void Forever() { }
            public Mockolate.Setup.IIndexerSetup<TValue, T1, T2> OnlyOnce() { }
        }
        extension<TValue, T1>(Mockolate.Setup.IIndexerSetupReturnWhenBuilder<TValue, T1> setup)
        {
            public void Forever() { }
            public Mockolate.Setup.IIndexerSetup<TValue, T1> OnlyOnce() { }
        }
        extension<T>(Mockolate.Setup.IPropertyGetterOnlySetupCallbackWhenBuilder<T> setup)
        {
            public Mockolate.Setup.IPropertyGetterOnlySetup<T> OnlyOnce() { }
        }
        extension<T>(Mockolate.Setup.IPropertyGetterOnlySetupReturnWhenBuilder<T> setup)
        {
            public void Forever() { }
            public Mockolate.Setup.IPropertyGetterOnlySetup<T> OnlyOnce() { }
        }
        extension<T>(Mockolate.Setup.IPropertyGetterSetupCallbackWhenBuilder<T> setup)
        {
            public Mockolate.Setup.IPropertySetup<T> OnlyOnce() { }
        }
        extension<T>(Mockolate.Setup.IPropertySetterOnlySetupCallbackWhenBuilder<T> setup)
        {
            public Mockolate.Setup.IPropertySetterOnlySetup<T> OnlyOnce() { }
        }
        extension<T>(Mockolate.Setup.IPropertySetterSetupCallbackWhenBuilder<T> setup)
        {
            public Mockolate.Setup.IPropertySetup<T> OnlyOnce() { }
        }
        extension<T>(Mockolate.Setup.IPropertySetupReturnWhenBuilder<T> setup)
        {
            public void Forever() { }
            public Mockolate.Setup.IPropertySetup<T> OnlyOnce() { }
        }
        extension<TReturn, T1, T2, T3, T4>(Mockolate.Setup.IReturnMethodSetupCallbackWhenBuilder<TReturn, T1, T2, T3, T4> setup)
        {
            public Mockolate.Setup.IReturnMethodSetup<TReturn, T1, T2, T3, T4> OnlyOnce() { }
        }
        extension<TReturn, T1, T2, T3>(Mockolate.Setup.IReturnMethodSetupCallbackWhenBuilder<TReturn, T1, T2, T3> setup)
        {
            public Mockolate.Setup.IReturnMethodSetup<TReturn, T1, T2, T3> OnlyOnce() { }
        }
        extension<TReturn, T1, T2>(Mockolate.Setup.IReturnMethodSetupCallbackWhenBuilder<TReturn, T1, T2> setup)
        {
            public Mockolate.Setup.IReturnMethodSetup<TReturn, T1, T2> OnlyOnce() { }
        }
        extension<TReturn, T1>(Mockolate.Setup.IReturnMethodSetupCallbackWhenBuilder<TReturn, T1> setup)
        {
            public Mockolate.Setup.IReturnMethodSetup<TReturn, T1> OnlyOnce() { }
        }
        extension<TReturn>(Mockolate.Setup.IReturnMethodSetupCallbackWhenBuilder<TReturn> setup)
        {
            public Mockolate.Setup.IReturnMethodSetup<TReturn> OnlyOnce() { }
        }
        extension<TReturn, T1, T2, T3, T4>(Mockolate.Setup.IReturnMethodSetupReturnWhenBuilder<TReturn, T1, T2, T3, T4> setup)
        {
            public void Forever() { }
            public Mockolate.Setup.IReturnMethodSetup<TReturn, T1, T2, T3, T4> OnlyOnce() { }
        }
        extension<TReturn, T1, T2, T3>(Mockolate.Setup.IReturnMethodSetupReturnWhenBuilder<TReturn, T1, T2, T3> setup)
        {
            public void Forever() { }
            public Mockolate.Setup.IReturnMethodSetup<TReturn, T1, T2, T3> OnlyOnce() { }
        }
        extension<TReturn, T1, T2>(Mockolate.Setup.IReturnMethodSetupReturnWhenBuilder<TReturn, T1, T2> setup)
        {
            public void Forever() { }
            public Mockolate.Setup.IReturnMethodSetup<TReturn, T1, T2> OnlyOnce() { }
        }
        extension<TReturn, T1>(Mockolate.Setup.IReturnMethodSetupReturnWhenBuilder<TReturn, T1> setup)
        {
            public void Forever() { }
            public Mockolate.Setup.IReturnMethodSetup<TReturn, T1> OnlyOnce() { }
        }
        extension<TReturn>(Mockolate.Setup.IReturnMethodSetupReturnWhenBuilder<TReturn> setup)
        {
            public void Forever() { }
            public Mockolate.Setup.IReturnMethodSetup<TReturn> OnlyOnce() { }
        }
        extension(Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder setup)
        {
            public Mockolate.Setup.IVoidMethodSetup OnlyOnce() { }
        }
        extension<T1, T2, T3, T4>(Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<T1, T2, T3, T4> setup)
        {
            public Mockolate.Setup.IVoidMethodSetup<T1, T2, T3, T4> OnlyOnce() { }
        }
        extension<T1, T2, T3>(Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<T1, T2, T3> setup)
        {
            public Mockolate.Setup.IVoidMethodSetup<T1, T2, T3> OnlyOnce() { }
        }
        extension<T1, T2>(Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<T1, T2> setup)
        {
            public Mockolate.Setup.IVoidMethodSetup<T1, T2> OnlyOnce() { }
        }
        extension<T1>(Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<T1> setup)
        {
            public Mockolate.Setup.IVoidMethodSetup<T1> OnlyOnce() { }
        }
        extension(Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder setup)
        {
            public void Forever() { }
            public Mockolate.Setup.IVoidMethodSetup OnlyOnce() { }
        }
        extension<T1, T2, T3, T4>(Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<T1, T2, T3, T4> setup)
        {
            public void Forever() { }
            public Mockolate.Setup.IVoidMethodSetup<T1, T2, T3, T4> OnlyOnce() { }
        }
        extension<T1, T2, T3>(Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<T1, T2, T3> setup)
        {
            public void Forever() { }
            public Mockolate.Setup.IVoidMethodSetup<T1, T2, T3> OnlyOnce() { }
        }
        extension<T1, T2>(Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<T1, T2> setup)
        {
            public void Forever() { }
            public Mockolate.Setup.IVoidMethodSetup<T1, T2> OnlyOnce() { }
        }
        extension<T1>(Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<T1> setup)
        {
            public void Forever() { }
            public Mockolate.Setup.IVoidMethodSetup<T1> OnlyOnce() { }
        }
    }
}
namespace Mockolate.Exceptions
{
    public class MockException : System.Exception
    {
        public MockException(string message) { }
        public MockException(string message, System.Exception innerException) { }
    }
    public class MockNotSetupException : Mockolate.Exceptions.MockException
    {
        public MockNotSetupException(string message) { }
        public MockNotSetupException(string message, System.Exception innerException) { }
    }
    public class MockVerificationException : Mockolate.Exceptions.MockException
    {
        public MockVerificationException(string message) { }
        public MockVerificationException(string message, System.Exception innerException) { }
    }
    public class MockVerificationTimeoutException : Mockolate.Exceptions.MockVerificationException
    {
        public MockVerificationTimeoutException(System.TimeSpan? timeout, System.Exception innerException) { }
        public System.TimeSpan? Timeout { get; }
    }
}
namespace Mockolate.Interactions
{
    [System.Diagnostics.DebuggerDisplay("{ToString()}")]
    public class EventSubscription : Mockolate.Interactions.IInteraction
    {
        public EventSubscription(string name, object? target, System.Reflection.MethodInfo method) { }
        public System.Reflection.MethodInfo Method { get; }
        public string Name { get; }
        public object? Target { get; }
        public override string ToString() { }
    }
    [System.Diagnostics.DebuggerDisplay("{ToString()}")]
    public class EventUnsubscription : Mockolate.Interactions.IInteraction
    {
        public EventUnsubscription(string name, object? target, System.Reflection.MethodInfo method) { }
        public System.Reflection.MethodInfo Method { get; }
        public string Name { get; }
        public object? Target { get; }
        public override string ToString() { }
    }
    public interface IInteraction
    {
    }
    public interface IMethodInteraction : Mockolate.Interactions.IInteraction
    {
        string Name { get; }
    }
    public interface IMockInteractions : System.Collections.Generic.IEnumerable<Mockolate.Interactions.IInteraction>, System.Collections.Generic.IReadOnlyCollection<Mockolate.Interactions.IInteraction>, System.Collections.IEnumerable
    {
        bool SkipInteractionRecording { get; }
        event System.EventHandler? InteractionAdded;
        event System.EventHandler? OnClearing;
        void Clear();
        System.Collections.Generic.IReadOnlyCollection<Mockolate.Interactions.IInteraction> GetUnverifiedInteractions();
        TInteraction RegisterInteraction<TInteraction>(TInteraction interaction) where TInteraction : Mockolate.Interactions.IInteraction;
    }
    public abstract class IndexerAccess : Mockolate.Interactions.IInteraction
    {
        protected IndexerAccess() { }
        public abstract int ParameterCount { get; }
        public abstract object? GetParameterValueAt(int index);
        public void StoreValue<T>(T value) { }
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected abstract Mockolate.Internals.IndexerValueStorage? TraverseStorage(Mockolate.Internals.IndexerValueStorage? storage, bool createMissing);
        public bool TryFindStoredValue<T>(out T value) { }
    }
    [System.Diagnostics.DebuggerDisplay("{ToString()}")]
    public class IndexerGetterAccess<T1> : Mockolate.Interactions.IndexerAccess
    {
        public IndexerGetterAccess(T1 parameter1) { }
        public T1 Parameter1 { get; }
        public override int ParameterCount { get; }
        public override object? GetParameterValueAt(int index) { }
        public override string ToString() { }
        protected override Mockolate.Internals.IndexerValueStorage? TraverseStorage(Mockolate.Internals.IndexerValueStorage? storage, bool createMissing) { }
    }
    [System.Diagnostics.DebuggerDisplay("{ToString()}")]
    public class IndexerGetterAccess<T1, T2> : Mockolate.Interactions.IndexerAccess
    {
        public IndexerGetterAccess(T1 parameter1, T2 parameter2) { }
        public T1 Parameter1 { get; }
        public T2 Parameter2 { get; }
        public override int ParameterCount { get; }
        public override object? GetParameterValueAt(int index) { }
        public override string ToString() { }
        protected override Mockolate.Internals.IndexerValueStorage? TraverseStorage(Mockolate.Internals.IndexerValueStorage? storage, bool createMissing) { }
    }
    [System.Diagnostics.DebuggerDisplay("{ToString()}")]
    public class IndexerGetterAccess<T1, T2, T3> : Mockolate.Interactions.IndexerAccess
    {
        public IndexerGetterAccess(T1 parameter1, T2 parameter2, T3 parameter3) { }
        public T1 Parameter1 { get; }
        public T2 Parameter2 { get; }
        public T3 Parameter3 { get; }
        public override int ParameterCount { get; }
        public override object? GetParameterValueAt(int index) { }
        public override string ToString() { }
        protected override Mockolate.Internals.IndexerValueStorage? TraverseStorage(Mockolate.Internals.IndexerValueStorage? storage, bool createMissing) { }
    }
    [System.Diagnostics.DebuggerDisplay("{ToString()}")]
    public class IndexerGetterAccess<T1, T2, T3, T4> : Mockolate.Interactions.IndexerAccess
    {
        public IndexerGetterAccess(T1 parameter1, T2 parameter2, T3 parameter3, T4 parameter4) { }
        public T1 Parameter1 { get; }
        public T2 Parameter2 { get; }
        public T3 Parameter3 { get; }
        public T4 Parameter4 { get; }
        public override int ParameterCount { get; }
        public override object? GetParameterValueAt(int index) { }
        public override string ToString() { }
        protected override Mockolate.Internals.IndexerValueStorage? TraverseStorage(Mockolate.Internals.IndexerValueStorage? storage, bool createMissing) { }
    }
    [System.Diagnostics.DebuggerDisplay("{ToString()}")]
    public class IndexerSetterAccess<T1, TValue> : Mockolate.Interactions.IndexerAccess
    {
        public IndexerSetterAccess(T1 parameter1, TValue value) { }
        public T1 Parameter1 { get; }
        public override int ParameterCount { get; }
        public TValue TypedValue { get; }
        public override object? GetParameterValueAt(int index) { }
        public override string ToString() { }
        protected override Mockolate.Internals.IndexerValueStorage? TraverseStorage(Mockolate.Internals.IndexerValueStorage? storage, bool createMissing) { }
    }
    [System.Diagnostics.DebuggerDisplay("{ToString()}")]
    public class IndexerSetterAccess<T1, T2, TValue> : Mockolate.Interactions.IndexerAccess
    {
        public IndexerSetterAccess(T1 parameter1, T2 parameter2, TValue value) { }
        public T1 Parameter1 { get; }
        public T2 Parameter2 { get; }
        public override int ParameterCount { get; }
        public TValue TypedValue { get; }
        public override object? GetParameterValueAt(int index) { }
        public override string ToString() { }
        protected override Mockolate.Internals.IndexerValueStorage? TraverseStorage(Mockolate.Internals.IndexerValueStorage? storage, bool createMissing) { }
    }
    [System.Diagnostics.DebuggerDisplay("{ToString()}")]
    public class IndexerSetterAccess<T1, T2, T3, TValue> : Mockolate.Interactions.IndexerAccess
    {
        public IndexerSetterAccess(T1 parameter1, T2 parameter2, T3 parameter3, TValue value) { }
        public T1 Parameter1 { get; }
        public T2 Parameter2 { get; }
        public T3 Parameter3 { get; }
        public override int ParameterCount { get; }
        public TValue TypedValue { get; }
        public override object? GetParameterValueAt(int index) { }
        public override string ToString() { }
        protected override Mockolate.Internals.IndexerValueStorage? TraverseStorage(Mockolate.Internals.IndexerValueStorage? storage, bool createMissing) { }
    }
    [System.Diagnostics.DebuggerDisplay("{ToString()}")]
    public class IndexerSetterAccess<T1, T2, T3, T4, TValue> : Mockolate.Interactions.IndexerAccess
    {
        public IndexerSetterAccess(T1 parameter1, T2 parameter2, T3 parameter3, T4 parameter4, TValue value) { }
        public T1 Parameter1 { get; }
        public T2 Parameter2 { get; }
        public T3 Parameter3 { get; }
        public T4 Parameter4 { get; }
        public override int ParameterCount { get; }
        public TValue TypedValue { get; }
        public override object? GetParameterValueAt(int index) { }
        public override string ToString() { }
        protected override Mockolate.Internals.IndexerValueStorage? TraverseStorage(Mockolate.Internals.IndexerValueStorage? storage, bool createMissing) { }
    }
    public static class MethodInteractionExtensions
    {
        extension(Mockolate.Interactions.IMethodInteraction interaction)
        {
            public System.Collections.Generic.IReadOnlyList<System.Type> GetTypeArguments() { }
        }
    }
    [System.Diagnostics.DebuggerDisplay("{ToString()}")]
    public class MethodInvocation : Mockolate.Interactions.IInteraction, Mockolate.Interactions.IMethodInteraction, Mockolate.Internals.IMethodInvocationParameters, Mockolate.Internals.IMethodInvocationTypeArguments
    {
        public MethodInvocation(string name) { }
        public MethodInvocation(string name, System.Collections.Generic.IReadOnlyList<System.Type> typeArguments) { }
        public string Name { get; }
        public override string ToString() { }
    }
    [System.Diagnostics.DebuggerDisplay("{ToString()}")]
    public class MethodInvocation<T1> : Mockolate.Interactions.IInteraction, Mockolate.Interactions.IMethodInteraction, Mockolate.Internals.IMethodInvocationParameters, Mockolate.Internals.IMethodInvocationTypeArguments
    {
        public MethodInvocation(string name, System.Collections.Generic.IReadOnlyList<System.Type> typeArguments, T1 parameter1) { }
        public MethodInvocation(string name, T1 parameter1) { }
        public string Name { get; }
        public T1 Parameter1 { get; }
        public override string ToString() { }
    }
    [System.Diagnostics.DebuggerDisplay("{ToString()}")]
    public class MethodInvocation<T1, T2> : Mockolate.Interactions.IInteraction, Mockolate.Interactions.IMethodInteraction, Mockolate.Internals.IMethodInvocationParameters, Mockolate.Internals.IMethodInvocationTypeArguments
    {
        public MethodInvocation(string name, System.Collections.Generic.IReadOnlyList<System.Type> typeArguments, T1 parameter1, T2 parameter2) { }
        public MethodInvocation(string name, T1 parameter1, T2 parameter2) { }
        public string Name { get; }
        public T1 Parameter1 { get; }
        public T2 Parameter2 { get; }
        public override string ToString() { }
    }
    [System.Diagnostics.DebuggerDisplay("{ToString()}")]
    public class MethodInvocation<T1, T2, T3> : Mockolate.Interactions.IInteraction, Mockolate.Interactions.IMethodInteraction, Mockolate.Internals.IMethodInvocationParameters, Mockolate.Internals.IMethodInvocationTypeArguments
    {
        public MethodInvocation(string name, System.Collections.Generic.IReadOnlyList<System.Type> typeArguments, T1 parameter1, T2 parameter2, T3 parameter3) { }
        public MethodInvocation(string name, T1 parameter1, T2 parameter2, T3 parameter3) { }
        public string Name { get; }
        public T1 Parameter1 { get; }
        public T2 Parameter2 { get; }
        public T3 Parameter3 { get; }
        public override string ToString() { }
    }
    [System.Diagnostics.DebuggerDisplay("{ToString()}")]
    public class MethodInvocation<T1, T2, T3, T4> : Mockolate.Interactions.IInteraction, Mockolate.Interactions.IMethodInteraction, Mockolate.Internals.IMethodInvocationParameters, Mockolate.Internals.IMethodInvocationTypeArguments
    {
        public MethodInvocation(string name, System.Collections.Generic.IReadOnlyList<System.Type> typeArguments, T1 parameter1, T2 parameter2, T3 parameter3, T4 parameter4) { }
        public MethodInvocation(string name, T1 parameter1, T2 parameter2, T3 parameter3, T4 parameter4) { }
        public string Name { get; }
        public T1 Parameter1 { get; }
        public T2 Parameter2 { get; }
        public T3 Parameter3 { get; }
        public T4 Parameter4 { get; }
        public override string ToString() { }
    }
    [System.Diagnostics.DebuggerDisplay("{ToString()}")]
    public abstract class PropertyAccess : Mockolate.Interactions.IInteraction
    {
        protected PropertyAccess(string propertyName) { }
        public string Name { get; }
    }
    [System.Diagnostics.DebuggerDisplay("{ToString()}")]
    public class PropertyGetterAccess : Mockolate.Interactions.PropertyAccess
    {
        public PropertyGetterAccess(string propertyName) { }
        public override string ToString() { }
    }
    [System.Diagnostics.DebuggerDisplay("{ToString()}")]
    public class PropertySetterAccess<T> : Mockolate.Interactions.PropertyAccess
    {
        public PropertySetterAccess(string propertyName, T value) { }
        public T Value { get; }
        public override string ToString() { }
    }
    [System.Diagnostics.DebuggerDisplay("{ToString()}")]
    public sealed class RefStructMethodInvocation : Mockolate.Interactions.IInteraction, Mockolate.Interactions.IMethodInteraction, Mockolate.Internals.IMethodInvocationTypeArguments
    {
        public RefStructMethodInvocation(string name, System.Collections.Generic.IReadOnlyList<System.Type> typeArguments, params string[] parameterNames) { }
        public RefStructMethodInvocation(string name, params string[] parameterNames) { }
        public string Name { get; }
        public System.Collections.Generic.IReadOnlyList<string> ParameterNames { get; }
        public override string ToString() { }
    }
}
namespace Mockolate.Monitor
{
    public abstract class MockMonitor
    {
        protected MockMonitor(Mockolate.Interactions.IMockInteractions mockInteractions) { }
        protected Mockolate.Interactions.IMockInteractions Interactions { get; }
        public System.IDisposable Run() { }
        protected void UpdateInteractions() { }
    }
    public sealed class MockMonitor<T> : Mockolate.Monitor.MockMonitor
    {
        public MockMonitor(Mockolate.Interactions.IMockInteractions interactions, System.Func<Mockolate.Interactions.IMockInteractions, T> verify) { }
        public T Verify { get; }
    }
}
namespace Mockolate.Parameters
{
    public interface IDefaultEventParameters
    {
    }
    public interface INamedParametersMatch
    {
        bool Matches(System.ReadOnlySpan<(string, object?)> values);
    }
    public interface IOutParameter<T>
    {
        Mockolate.Parameters.IOutParameter<T> Do(System.Action<T> callback);
        bool TryGetValue(out T value);
    }
    public interface IOutRefStructParameter<T> where T : allows ref struct
    {
        bool TryGetValue(out T value);
    }
    public interface IParameter
    {
        void InvokeCallbacks(object? value);
        bool Matches(object? value);
    }
    public interface IParameter<out T> : Mockolate.Parameters.IParameter where T : allows ref struct
    {
    }
    public interface IParameterMatch<in T> where T : allows ref struct
    {
        void InvokeCallbacks(T value);
        bool Matches(T value);
    }
    public interface IParameterMonitor<out T>
    {
        System.Collections.Generic.IReadOnlyList<out T> Values { get; }
    }
    public interface IParameterWithCallback<out T> : Mockolate.Parameters.IParameter, Mockolate.Parameters.IParameter<out T>
    {
        Mockolate.Parameters.IParameterWithCallback<out T> Do(System.Action<out T> callback);
    }
    public interface IParameters
    {
    }
    public interface IParametersMatch
    {
        bool Matches(System.ReadOnlySpan<object?> values);
    }
    public interface IReadOnlySpanParameter<T> : Mockolate.Parameters.IParameter, Mockolate.Parameters.IParameter<Mockolate.Setup.ReadOnlySpanWrapper<T>>, Mockolate.Parameters.IParameterWithCallback<Mockolate.Setup.ReadOnlySpanWrapper<T>>
    {
    }
    public interface IRefParameter<T>
    {
        Mockolate.Parameters.IRefParameter<T> Do(System.Action<T> callback);
        T GetValue(T value);
    }
    public interface IRefRefStructParameter<T> where T : allows ref struct
    {
        T GetValue(T value);
    }
    public interface IRefStructProjectionMatch<in T> : Mockolate.Parameters.IParameterMatch<in T> where T : allows ref struct
    {
        object Project(T value);
    }
    public interface IRefStructProjectionMatch<in T, TProjected> : Mockolate.Parameters.IParameterMatch<in T>, Mockolate.Parameters.IRefStructProjectionMatch<in T> where T : allows ref struct where TProjected : notnull
    {
        TProjected Project(T value);
    }
    public interface ISpanParameter<T> : Mockolate.Parameters.IParameter, Mockolate.Parameters.IParameter<Mockolate.Setup.SpanWrapper<T>>, Mockolate.Parameters.IParameterWithCallback<Mockolate.Setup.SpanWrapper<T>>
    {
    }
    public interface IVerifyOutParameter<out T> where T : allows ref struct
    {
    }
    public interface IVerifyReadOnlySpanParameter<T> : Mockolate.Parameters.IParameter, Mockolate.Parameters.IParameter<Mockolate.Setup.ReadOnlySpanWrapper<T>>, Mockolate.Parameters.IParameterWithCallback<Mockolate.Setup.ReadOnlySpanWrapper<T>>, Mockolate.Parameters.IReadOnlySpanParameter<T>
    {
    }
    public interface IVerifyRefParameter<T> where T : allows ref struct
    {
    }
    public interface IVerifySpanParameter<T> : Mockolate.Parameters.IParameter, Mockolate.Parameters.IParameter<Mockolate.Setup.SpanWrapper<T>>, Mockolate.Parameters.IParameterWithCallback<Mockolate.Setup.SpanWrapper<T>>, Mockolate.Parameters.ISpanParameter<T>
    {
    }
}
namespace Mockolate.Setup
{
    public class Callback
    {
        public Callback() { }
        protected bool HasForSpecified { get; }
        protected bool RunInParallel { get; }
        protected bool CheckInvocations(int invocationCount) { }
        protected bool CheckMatching(int matchingCount) { }
        public void For(int times) { }
        public void InParallel() { }
        protected bool IsActive(int matchingCount) { }
        public void Only(int times) { }
        public void When(System.Func<int, bool> predicate) { }
    }
    public class Callback<TDelegate> : Mockolate.Setup.Callback where TDelegate : System.Delegate
    {
        public Callback(TDelegate @delegate) { }
        public bool Invoke<TState, TReturn>(ref int index, TState state, System.Func<int, TDelegate, TState, TReturn> callback, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out TReturn? returnValue) { }
        public bool Invoke<TState>(bool wasInvoked, ref int index, TState state, System.Action<int, TDelegate, TState> callback) { }
        public bool Invoke<TState>(ref int index, TState state, System.Action<int, TDelegate, TState> callback) { }
    }
    [System.Diagnostics.DebuggerDisplay("{ToString()}")]
    public class EventSetup : Mockolate.Setup.IEventSetup, Mockolate.Setup.IEventSubscriptionSetup, Mockolate.Setup.IEventSubscriptionSetupCallbackBuilder, Mockolate.Setup.IEventSubscriptionSetupCallbackWhenBuilder, Mockolate.Setup.IEventSubscriptionSetupParallelCallbackBuilder, Mockolate.Setup.IEventUnsubscriptionSetup, Mockolate.Setup.IEventUnsubscriptionSetupCallbackBuilder, Mockolate.Setup.IEventUnsubscriptionSetupCallbackWhenBuilder, Mockolate.Setup.IEventUnsubscriptionSetupParallelCallbackBuilder
    {
        public EventSetup(Mockolate.Internals.MockRegistry mockRegistry, string name) { }
        public string Name { get; }
        public Mockolate.Setup.IEventSubscriptionSetup OnSubscribed { get; }
        public Mockolate.Setup.IEventUnsubscriptionSetup OnUnsubscribed { get; }
        public override string ToString() { }
    }
    public interface IEventSetup
    {
        Mockolate.Setup.IEventSubscriptionSetup OnSubscribed { get; }
        Mockolate.Setup.IEventUnsubscriptionSetup OnUnsubscribed { get; }
    }
    public interface IEventSubscriptionSetup
    {
        Mockolate.Setup.IEventSubscriptionSetupCallbackBuilder Do(System.Action callback);
        Mockolate.Setup.IEventSubscriptionSetupCallbackBuilder Do(System.Action<object?, System.Reflection.MethodInfo> callback);
        Mockolate.Setup.IEventSubscriptionSetupParallelCallbackBuilder TransitionTo(string scenario);
    }
    public interface IEventSubscriptionSetupCallbackBuilder : Mockolate.Setup.IEventSetup, Mockolate.Setup.IEventSubscriptionSetupCallbackWhenBuilder, Mockolate.Setup.IEventSubscriptionSetupParallelCallbackBuilder
    {
        Mockolate.Setup.IEventSubscriptionSetupParallelCallbackBuilder InParallel();
    }
    public interface IEventSubscriptionSetupCallbackWhenBuilder : Mockolate.Setup.IEventSetup
    {
        Mockolate.Setup.IEventSubscriptionSetupCallbackWhenBuilder For(int times);
        Mockolate.Setup.IEventSetup Only(int times);
    }
    public interface IEventSubscriptionSetupParallelCallbackBuilder : Mockolate.Setup.IEventSetup, Mockolate.Setup.IEventSubscriptionSetupCallbackWhenBuilder
    {
        Mockolate.Setup.IEventSubscriptionSetupCallbackWhenBuilder When(System.Func<int, bool> predicate);
    }
    public interface IEventUnsubscriptionSetup
    {
        Mockolate.Setup.IEventUnsubscriptionSetupCallbackBuilder Do(System.Action callback);
        Mockolate.Setup.IEventUnsubscriptionSetupCallbackBuilder Do(System.Action<object?, System.Reflection.MethodInfo> callback);
        Mockolate.Setup.IEventUnsubscriptionSetupParallelCallbackBuilder TransitionTo(string scenario);
    }
    public interface IEventUnsubscriptionSetupCallbackBuilder : Mockolate.Setup.IEventSetup, Mockolate.Setup.IEventUnsubscriptionSetupCallbackWhenBuilder, Mockolate.Setup.IEventUnsubscriptionSetupParallelCallbackBuilder
    {
        Mockolate.Setup.IEventUnsubscriptionSetupParallelCallbackBuilder InParallel();
    }
    public interface IEventUnsubscriptionSetupCallbackWhenBuilder : Mockolate.Setup.IEventSetup
    {
        Mockolate.Setup.IEventUnsubscriptionSetupCallbackWhenBuilder For(int times);
        Mockolate.Setup.IEventSetup Only(int times);
    }
    public interface IEventUnsubscriptionSetupParallelCallbackBuilder : Mockolate.Setup.IEventSetup, Mockolate.Setup.IEventUnsubscriptionSetupCallbackWhenBuilder
    {
        Mockolate.Setup.IEventUnsubscriptionSetupCallbackWhenBuilder When(System.Func<int, bool> predicate);
    }
    public interface IGenericMethodSetup : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup
    {
        Mockolate.Setup.IGenericMethodSetupCallbackBuilder Do(System.Action callback);
        Mockolate.Setup.IGenericMethodSetupCallbackBuilder Do(System.Action<int> callback);
        Mockolate.Setup.IGenericMethodSetup DoesNotThrow();
        Mockolate.Setup.IGenericMethodSetup SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IGenericMethodSetupReturnBuilder Throws(System.Exception exception);
        Mockolate.Setup.IGenericMethodSetupReturnBuilder Throws(System.Func<System.Exception> callback);
        Mockolate.Setup.IGenericMethodSetupReturnBuilder Throws<TException>() where TException : System.Exception, new();
        Mockolate.Setup.IGenericMethodSetupParallelCallbackBuilder TransitionTo(string scenario);
    }
    public interface IGenericMethodSetup<out T1> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1>
    {
        Mockolate.Setup.IGenericMethodSetupCallbackBuilder<out T1> Do(System.Action callback);
        Mockolate.Setup.IGenericMethodSetupCallbackBuilder<out T1> Do(System.Action<int, out T1> callback);
        Mockolate.Setup.IGenericMethodSetupCallbackBuilder<out T1> Do(System.Action<out T1> callback);
        Mockolate.Setup.IGenericMethodSetup<out T1> DoesNotThrow();
        Mockolate.Setup.IGenericMethodSetup<out T1> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IGenericMethodSetupReturnBuilder<out T1> Throws(System.Exception exception);
        Mockolate.Setup.IGenericMethodSetupReturnBuilder<out T1> Throws(System.Func<System.Exception> callback);
        Mockolate.Setup.IGenericMethodSetupReturnBuilder<out T1> Throws(System.Func<out T1, System.Exception> callback);
        Mockolate.Setup.IGenericMethodSetupReturnBuilder<out T1> Throws<TException>() where TException : System.Exception, new();
        Mockolate.Setup.IGenericMethodSetupParallelCallbackBuilder<out T1> TransitionTo(string scenario);
    }
    public interface IGenericMethodSetup<out T1, out T2> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2>
    {
        Mockolate.Setup.IGenericMethodSetupCallbackBuilder<out T1, out T2> Do(System.Action callback);
        Mockolate.Setup.IGenericMethodSetupCallbackBuilder<out T1, out T2> Do(System.Action<int, out T1, out T2> callback);
        Mockolate.Setup.IGenericMethodSetupCallbackBuilder<out T1, out T2> Do(System.Action<out T1, out T2> callback);
        Mockolate.Setup.IGenericMethodSetup<out T1, out T2> DoesNotThrow();
        Mockolate.Setup.IGenericMethodSetup<out T1, out T2> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IGenericMethodSetupReturnBuilder<out T1, out T2> Throws(System.Exception exception);
        Mockolate.Setup.IGenericMethodSetupReturnBuilder<out T1, out T2> Throws(System.Func<System.Exception> callback);
        Mockolate.Setup.IGenericMethodSetupReturnBuilder<out T1, out T2> Throws(System.Func<out T1, out T2, System.Exception> callback);
        Mockolate.Setup.IGenericMethodSetupReturnBuilder<out T1, out T2> Throws<TException>() where TException : System.Exception, new();
        Mockolate.Setup.IGenericMethodSetupParallelCallbackBuilder<out T1, out T2> TransitionTo(string scenario);
    }
    public interface IGenericMethodSetup<out T1, out T2, out T3> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2, out T3>
    {
        Mockolate.Setup.IGenericMethodSetupCallbackBuilder<out T1, out T2, out T3> Do(System.Action callback);
        Mockolate.Setup.IGenericMethodSetupCallbackBuilder<out T1, out T2, out T3> Do(System.Action<int, out T1, out T2, out T3> callback);
        Mockolate.Setup.IGenericMethodSetupCallbackBuilder<out T1, out T2, out T3> Do(System.Action<out T1, out T2, out T3> callback);
        Mockolate.Setup.IGenericMethodSetup<out T1, out T2, out T3> DoesNotThrow();
        Mockolate.Setup.IGenericMethodSetup<out T1, out T2, out T3> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IGenericMethodSetupReturnBuilder<out T1, out T2, out T3> Throws(System.Exception exception);
        Mockolate.Setup.IGenericMethodSetupReturnBuilder<out T1, out T2, out T3> Throws(System.Func<System.Exception> callback);
        Mockolate.Setup.IGenericMethodSetupReturnBuilder<out T1, out T2, out T3> Throws(System.Func<out T1, out T2, out T3, System.Exception> callback);
        Mockolate.Setup.IGenericMethodSetupReturnBuilder<out T1, out T2, out T3> Throws<TException>() where TException : System.Exception, new();
        Mockolate.Setup.IGenericMethodSetupParallelCallbackBuilder<out T1, out T2, out T3> TransitionTo(string scenario);
    }
    public interface IGenericMethodSetup<out T1, out T2, out T3, out T4> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3, out T4>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IGenericMethodSetupCallbackBuilder<out T1, out T2, out T3, out T4> Do(System.Action callback);
        Mockolate.Setup.IGenericMethodSetupCallbackBuilder<out T1, out T2, out T3, out T4> Do(System.Action<int, out T1, out T2, out T3, out T4> callback);
        Mockolate.Setup.IGenericMethodSetupCallbackBuilder<out T1, out T2, out T3, out T4> Do(System.Action<out T1, out T2, out T3, out T4> callback);
        Mockolate.Setup.IGenericMethodSetup<out T1, out T2, out T3, out T4> DoesNotThrow();
        Mockolate.Setup.IGenericMethodSetup<out T1, out T2, out T3, out T4> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IGenericMethodSetupReturnBuilder<out T1, out T2, out T3, out T4> Throws(System.Exception exception);
        Mockolate.Setup.IGenericMethodSetupReturnBuilder<out T1, out T2, out T3, out T4> Throws(System.Func<System.Exception> callback);
        Mockolate.Setup.IGenericMethodSetupReturnBuilder<out T1, out T2, out T3, out T4> Throws(System.Func<out T1, out T2, out T3, out T4, System.Exception> callback);
        Mockolate.Setup.IGenericMethodSetupReturnBuilder<out T1, out T2, out T3, out T4> Throws<TException>() where TException : System.Exception, new();
        Mockolate.Setup.IGenericMethodSetupParallelCallbackBuilder<out T1, out T2, out T3, out T4> TransitionTo(string scenario);
    }
    public interface IGenericMethodSetupCallbackBuilder : Mockolate.Setup.IGenericMethodSetup, Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder, Mockolate.Setup.IGenericMethodSetupParallelCallbackBuilder, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup, Mockolate.Setup.IVoidMethodSetupCallbackBuilder, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder, Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder
    {
        Mockolate.Setup.IGenericMethodSetupParallelCallbackBuilder InParallel();
    }
    public interface IGenericMethodSetupCallbackBuilder<out T1> : Mockolate.Setup.IGenericMethodSetup<out T1>, Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder<out T1>, Mockolate.Setup.IGenericMethodSetupParallelCallbackBuilder<out T1>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1>, Mockolate.Setup.IVoidMethodSetupCallbackBuilder<out T1>, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<out T1>, Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder<out T1>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1>
    {
        Mockolate.Setup.IGenericMethodSetupParallelCallbackBuilder<out T1> InParallel();
    }
    public interface IGenericMethodSetupCallbackBuilder<out T1, out T2> : Mockolate.Setup.IGenericMethodSetup<out T1, out T2>, Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder<out T1, out T2>, Mockolate.Setup.IGenericMethodSetupParallelCallbackBuilder<out T1, out T2>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2>, Mockolate.Setup.IVoidMethodSetupCallbackBuilder<out T1, out T2>, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<out T1, out T2>, Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder<out T1, out T2>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2>
    {
        Mockolate.Setup.IGenericMethodSetupParallelCallbackBuilder<out T1, out T2> InParallel();
    }
    public interface IGenericMethodSetupCallbackBuilder<out T1, out T2, out T3> : Mockolate.Setup.IGenericMethodSetup<out T1, out T2, out T3>, Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder<out T1, out T2, out T3>, Mockolate.Setup.IGenericMethodSetupParallelCallbackBuilder<out T1, out T2, out T3>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3>, Mockolate.Setup.IVoidMethodSetupCallbackBuilder<out T1, out T2, out T3>, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<out T1, out T2, out T3>, Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder<out T1, out T2, out T3>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2, out T3>
    {
        Mockolate.Setup.IGenericMethodSetupParallelCallbackBuilder<out T1, out T2, out T3> InParallel();
    }
    public interface IGenericMethodSetupCallbackBuilder<out T1, out T2, out T3, out T4> : Mockolate.Setup.IGenericMethodSetup<out T1, out T2, out T3, out T4>, Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder<out T1, out T2, out T3, out T4>, Mockolate.Setup.IGenericMethodSetupParallelCallbackBuilder<out T1, out T2, out T3, out T4>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3, out T4>, Mockolate.Setup.IVoidMethodSetupCallbackBuilder<out T1, out T2, out T3, out T4>, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<out T1, out T2, out T3, out T4>, Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder<out T1, out T2, out T3, out T4>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IGenericMethodSetupParallelCallbackBuilder<out T1, out T2, out T3, out T4> InParallel();
    }
    public interface IGenericMethodSetupCallbackWhenBuilder : Mockolate.Setup.IGenericMethodSetup, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder
    {
        Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder For(int times);
        Mockolate.Setup.IGenericMethodSetup Only(int times);
    }
    public interface IGenericMethodSetupCallbackWhenBuilder<out T1> : Mockolate.Setup.IGenericMethodSetup<out T1>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1>, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<out T1>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1>
    {
        Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder<out T1> For(int times);
        Mockolate.Setup.IGenericMethodSetup<out T1> Only(int times);
    }
    public interface IGenericMethodSetupCallbackWhenBuilder<out T1, out T2> : Mockolate.Setup.IGenericMethodSetup<out T1, out T2>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2>, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<out T1, out T2>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2>
    {
        Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder<out T1, out T2> For(int times);
        Mockolate.Setup.IGenericMethodSetup<out T1, out T2> Only(int times);
    }
    public interface IGenericMethodSetupCallbackWhenBuilder<out T1, out T2, out T3> : Mockolate.Setup.IGenericMethodSetup<out T1, out T2, out T3>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3>, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<out T1, out T2, out T3>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2, out T3>
    {
        Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder<out T1, out T2, out T3> For(int times);
        Mockolate.Setup.IGenericMethodSetup<out T1, out T2, out T3> Only(int times);
    }
    public interface IGenericMethodSetupCallbackWhenBuilder<out T1, out T2, out T3, out T4> : Mockolate.Setup.IGenericMethodSetup<out T1, out T2, out T3, out T4>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3, out T4>, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<out T1, out T2, out T3, out T4>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder<out T1, out T2, out T3, out T4> For(int times);
        Mockolate.Setup.IGenericMethodSetup<out T1, out T2, out T3, out T4> Only(int times);
    }
    public interface IGenericMethodSetupParallelCallbackBuilder : Mockolate.Setup.IGenericMethodSetup, Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder, Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder
    {
        Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder When(System.Func<int, bool> predicate);
    }
    public interface IGenericMethodSetupParallelCallbackBuilder<out T1> : Mockolate.Setup.IGenericMethodSetup<out T1>, Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder<out T1>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1>, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<out T1>, Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder<out T1>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1>
    {
        Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder<out T1> When(System.Func<int, bool> predicate);
    }
    public interface IGenericMethodSetupParallelCallbackBuilder<out T1, out T2> : Mockolate.Setup.IGenericMethodSetup<out T1, out T2>, Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder<out T1, out T2>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2>, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<out T1, out T2>, Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder<out T1, out T2>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2>
    {
        Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder<out T1, out T2> When(System.Func<int, bool> predicate);
    }
    public interface IGenericMethodSetupParallelCallbackBuilder<out T1, out T2, out T3> : Mockolate.Setup.IGenericMethodSetup<out T1, out T2, out T3>, Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder<out T1, out T2, out T3>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3>, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<out T1, out T2, out T3>, Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder<out T1, out T2, out T3>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2, out T3>
    {
        Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder<out T1, out T2, out T3> When(System.Func<int, bool> predicate);
    }
    public interface IGenericMethodSetupParallelCallbackBuilder<out T1, out T2, out T3, out T4> : Mockolate.Setup.IGenericMethodSetup<out T1, out T2, out T3, out T4>, Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder<out T1, out T2, out T3, out T4>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3, out T4>, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<out T1, out T2, out T3, out T4>, Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder<out T1, out T2, out T3, out T4>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder<out T1, out T2, out T3, out T4> When(System.Func<int, bool> predicate);
    }
    public interface IGenericMethodSetupReturnBuilder : Mockolate.Setup.IGenericMethodSetup, Mockolate.Setup.IGenericMethodSetupReturnWhenBuilder, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup, Mockolate.Setup.IVoidMethodSetupReturnBuilder, Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder
    {
        Mockolate.Setup.IGenericMethodSetupReturnWhenBuilder When(System.Func<int, bool> predicate);
    }
    public interface IGenericMethodSetupReturnBuilder<out T1> : Mockolate.Setup.IGenericMethodSetup<out T1>, Mockolate.Setup.IGenericMethodSetupReturnWhenBuilder<out T1>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1>, Mockolate.Setup.IVoidMethodSetupReturnBuilder<out T1>, Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<out T1>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1>
    {
        Mockolate.Setup.IGenericMethodSetupReturnWhenBuilder<out T1> When(System.Func<int, bool> predicate);
    }
    public interface IGenericMethodSetupReturnBuilder<out T1, out T2> : Mockolate.Setup.IGenericMethodSetup<out T1, out T2>, Mockolate.Setup.IGenericMethodSetupReturnWhenBuilder<out T1, out T2>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2>, Mockolate.Setup.IVoidMethodSetupReturnBuilder<out T1, out T2>, Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<out T1, out T2>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2>
    {
        Mockolate.Setup.IGenericMethodSetupReturnWhenBuilder<out T1, out T2> When(System.Func<int, bool> predicate);
    }
    public interface IGenericMethodSetupReturnBuilder<out T1, out T2, out T3> : Mockolate.Setup.IGenericMethodSetup<out T1, out T2, out T3>, Mockolate.Setup.IGenericMethodSetupReturnWhenBuilder<out T1, out T2, out T3>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3>, Mockolate.Setup.IVoidMethodSetupReturnBuilder<out T1, out T2, out T3>, Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<out T1, out T2, out T3>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2, out T3>
    {
        Mockolate.Setup.IGenericMethodSetupReturnWhenBuilder<out T1, out T2, out T3> When(System.Func<int, bool> predicate);
    }
    public interface IGenericMethodSetupReturnBuilder<out T1, out T2, out T3, out T4> : Mockolate.Setup.IGenericMethodSetup<out T1, out T2, out T3, out T4>, Mockolate.Setup.IGenericMethodSetupReturnWhenBuilder<out T1, out T2, out T3, out T4>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3, out T4>, Mockolate.Setup.IVoidMethodSetupReturnBuilder<out T1, out T2, out T3, out T4>, Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<out T1, out T2, out T3, out T4>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IGenericMethodSetupReturnWhenBuilder<out T1, out T2, out T3, out T4> When(System.Func<int, bool> predicate);
    }
    public interface IGenericMethodSetupReturnWhenBuilder : Mockolate.Setup.IGenericMethodSetup, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup, Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder
    {
        Mockolate.Setup.IGenericMethodSetupReturnWhenBuilder For(int times);
        Mockolate.Setup.IGenericMethodSetup Only(int times);
    }
    public interface IGenericMethodSetupReturnWhenBuilder<out T1> : Mockolate.Setup.IGenericMethodSetup<out T1>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1>, Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<out T1>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1>
    {
        Mockolate.Setup.IGenericMethodSetupReturnWhenBuilder<out T1> For(int times);
        Mockolate.Setup.IGenericMethodSetup<out T1> Only(int times);
    }
    public interface IGenericMethodSetupReturnWhenBuilder<out T1, out T2> : Mockolate.Setup.IGenericMethodSetup<out T1, out T2>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2>, Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<out T1, out T2>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2>
    {
        Mockolate.Setup.IGenericMethodSetupReturnWhenBuilder<out T1, out T2> For(int times);
        Mockolate.Setup.IGenericMethodSetup<out T1, out T2> Only(int times);
    }
    public interface IGenericMethodSetupReturnWhenBuilder<out T1, out T2, out T3> : Mockolate.Setup.IGenericMethodSetup<out T1, out T2, out T3>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3>, Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<out T1, out T2, out T3>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2, out T3>
    {
        Mockolate.Setup.IGenericMethodSetupReturnWhenBuilder<out T1, out T2, out T3> For(int times);
        Mockolate.Setup.IGenericMethodSetup<out T1, out T2, out T3> Only(int times);
    }
    public interface IGenericMethodSetupReturnWhenBuilder<out T1, out T2, out T3, out T4> : Mockolate.Setup.IGenericMethodSetup<out T1, out T2, out T3, out T4>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3, out T4>, Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<out T1, out T2, out T3, out T4>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IGenericMethodSetupReturnWhenBuilder<out T1, out T2, out T3, out T4> For(int times);
        Mockolate.Setup.IGenericMethodSetup<out T1, out T2, out T3, out T4> Only(int times);
    }
    public interface IIndexerGetterOnlyGetterSetup<TValue, out T1>
    {
        Mockolate.Setup.IIndexerGetterOnlySetupCallbackBuilder<TValue, out T1> Do(System.Action callback);
        Mockolate.Setup.IIndexerGetterOnlySetupCallbackBuilder<TValue, out T1> Do(System.Action<int, out T1, TValue> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupCallbackBuilder<TValue, out T1> Do(System.Action<out T1, TValue> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupCallbackBuilder<TValue, out T1> Do(System.Action<out T1> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupParallelCallbackBuilder<TValue, out T1> TransitionTo(string scenario);
    }
    public interface IIndexerGetterOnlyGetterSetup<TValue, out T1, out T2>
    {
        Mockolate.Setup.IIndexerGetterOnlySetupCallbackBuilder<TValue, out T1, out T2> Do(System.Action callback);
        Mockolate.Setup.IIndexerGetterOnlySetupCallbackBuilder<TValue, out T1, out T2> Do(System.Action<int, out T1, out T2, TValue> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupCallbackBuilder<TValue, out T1, out T2> Do(System.Action<out T1, out T2, TValue> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupCallbackBuilder<TValue, out T1, out T2> Do(System.Action<out T1, out T2> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupParallelCallbackBuilder<TValue, out T1, out T2> TransitionTo(string scenario);
    }
    public interface IIndexerGetterOnlyGetterSetup<TValue, out T1, out T2, out T3>
    {
        Mockolate.Setup.IIndexerGetterOnlySetupCallbackBuilder<TValue, out T1, out T2, out T3> Do(System.Action callback);
        Mockolate.Setup.IIndexerGetterOnlySetupCallbackBuilder<TValue, out T1, out T2, out T3> Do(System.Action<int, out T1, out T2, out T3, TValue> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupCallbackBuilder<TValue, out T1, out T2, out T3> Do(System.Action<out T1, out T2, out T3, TValue> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupCallbackBuilder<TValue, out T1, out T2, out T3> Do(System.Action<out T1, out T2, out T3> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupParallelCallbackBuilder<TValue, out T1, out T2, out T3> TransitionTo(string scenario);
    }
    public interface IIndexerGetterOnlyGetterSetup<TValue, out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IIndexerGetterOnlySetupCallbackBuilder<TValue, out T1, out T2, out T3, out T4> Do(System.Action callback);
        Mockolate.Setup.IIndexerGetterOnlySetupCallbackBuilder<TValue, out T1, out T2, out T3, out T4> Do(System.Action<int, out T1, out T2, out T3, out T4, TValue> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupCallbackBuilder<TValue, out T1, out T2, out T3, out T4> Do(System.Action<out T1, out T2, out T3, out T4, TValue> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupCallbackBuilder<TValue, out T1, out T2, out T3, out T4> Do(System.Action<out T1, out T2, out T3, out T4> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupParallelCallbackBuilder<TValue, out T1, out T2, out T3, out T4> TransitionTo(string scenario);
    }
    public interface IIndexerGetterOnlySetup<TValue, out T1>
    {
        Mockolate.Setup.IIndexerGetterOnlyGetterSetup<TValue, out T1> OnGet { get; }
        Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1> InitializeWith(System.Func<out T1, TValue> valueGenerator);
        Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1> InitializeWith(TValue value);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1> Returns(System.Func<TValue> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1> Returns(System.Func<out T1, TValue, TValue> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1> Returns(System.Func<out T1, TValue> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1> Returns(TValue returnValue);
        Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1> Throws(System.Exception exception);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1> Throws(System.Func<System.Exception> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1> Throws(System.Func<out T1, System.Exception> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1> Throws(System.Func<out T1, TValue, System.Exception> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1> Throws<TException>() where TException : System.Exception, new();
    }
    public interface IIndexerGetterOnlySetup<TValue, out T1, out T2>
    {
        Mockolate.Setup.IIndexerGetterOnlyGetterSetup<TValue, out T1, out T2> OnGet { get; }
        Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1, out T2> InitializeWith(System.Func<out T1, out T2, TValue> valueGenerator);
        Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1, out T2> InitializeWith(TValue value);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1, out T2> Returns(System.Func<TValue> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1, out T2> Returns(System.Func<out T1, out T2, TValue, TValue> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1, out T2> Returns(System.Func<out T1, out T2, TValue> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1, out T2> Returns(TValue returnValue);
        Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1, out T2> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1, out T2> Throws(System.Exception exception);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1, out T2> Throws(System.Func<System.Exception> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1, out T2> Throws(System.Func<out T1, out T2, System.Exception> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1, out T2> Throws(System.Func<out T1, out T2, TValue, System.Exception> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1, out T2> Throws<TException>() where TException : System.Exception, new();
    }
    public interface IIndexerGetterOnlySetup<TValue, out T1, out T2, out T3>
    {
        Mockolate.Setup.IIndexerGetterOnlyGetterSetup<TValue, out T1, out T2, out T3> OnGet { get; }
        Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1, out T2, out T3> InitializeWith(System.Func<out T1, out T2, out T3, TValue> valueGenerator);
        Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1, out T2, out T3> InitializeWith(TValue value);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1, out T2, out T3> Returns(System.Func<TValue> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1, out T2, out T3> Returns(System.Func<out T1, out T2, out T3, TValue, TValue> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1, out T2, out T3> Returns(System.Func<out T1, out T2, out T3, TValue> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1, out T2, out T3> Returns(TValue returnValue);
        Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1, out T2, out T3> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1, out T2, out T3> Throws(System.Exception exception);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1, out T2, out T3> Throws(System.Func<System.Exception> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1, out T2, out T3> Throws(System.Func<out T1, out T2, out T3, System.Exception> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1, out T2, out T3> Throws(System.Func<out T1, out T2, out T3, TValue, System.Exception> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1, out T2, out T3> Throws<TException>() where TException : System.Exception, new();
    }
    public interface IIndexerGetterOnlySetup<TValue, out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IIndexerGetterOnlyGetterSetup<TValue, out T1, out T2, out T3, out T4> OnGet { get; }
        Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1, out T2, out T3, out T4> InitializeWith(System.Func<out T1, out T2, out T3, out T4, TValue> valueGenerator);
        Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1, out T2, out T3, out T4> InitializeWith(TValue value);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1, out T2, out T3, out T4> Returns(System.Func<TValue> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1, out T2, out T3, out T4> Returns(System.Func<out T1, out T2, out T3, out T4, TValue, TValue> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1, out T2, out T3, out T4> Returns(System.Func<out T1, out T2, out T3, out T4, TValue> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1, out T2, out T3, out T4> Returns(TValue returnValue);
        Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1, out T2, out T3, out T4> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1, out T2, out T3, out T4> Throws(System.Exception exception);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1, out T2, out T3, out T4> Throws(System.Func<System.Exception> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1, out T2, out T3, out T4> Throws(System.Func<out T1, out T2, out T3, out T4, System.Exception> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1, out T2, out T3, out T4> Throws(System.Func<out T1, out T2, out T3, out T4, TValue, System.Exception> callback);
        Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, out T1, out T2, out T3, out T4> Throws<TException>() where TException : System.Exception, new();
    }
    public interface IIndexerGetterOnlySetupCallbackBuilder<TValue, out T1> : Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1>, Mockolate.Setup.IIndexerGetterOnlySetupCallbackWhenBuilder<TValue, out T1>, Mockolate.Setup.IIndexerGetterOnlySetupParallelCallbackBuilder<TValue, out T1>
    {
        Mockolate.Setup.IIndexerGetterOnlySetupParallelCallbackBuilder<TValue, out T1> InParallel();
    }
    public interface IIndexerGetterOnlySetupCallbackBuilder<TValue, out T1, out T2> : Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1, out T2>, Mockolate.Setup.IIndexerGetterOnlySetupCallbackWhenBuilder<TValue, out T1, out T2>, Mockolate.Setup.IIndexerGetterOnlySetupParallelCallbackBuilder<TValue, out T1, out T2>
    {
        Mockolate.Setup.IIndexerGetterOnlySetupParallelCallbackBuilder<TValue, out T1, out T2> InParallel();
    }
    public interface IIndexerGetterOnlySetupCallbackBuilder<TValue, out T1, out T2, out T3> : Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1, out T2, out T3>, Mockolate.Setup.IIndexerGetterOnlySetupCallbackWhenBuilder<TValue, out T1, out T2, out T3>, Mockolate.Setup.IIndexerGetterOnlySetupParallelCallbackBuilder<TValue, out T1, out T2, out T3>
    {
        Mockolate.Setup.IIndexerGetterOnlySetupParallelCallbackBuilder<TValue, out T1, out T2, out T3> InParallel();
    }
    public interface IIndexerGetterOnlySetupCallbackBuilder<TValue, out T1, out T2, out T3, out T4> : Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1, out T2, out T3, out T4>, Mockolate.Setup.IIndexerGetterOnlySetupCallbackWhenBuilder<TValue, out T1, out T2, out T3, out T4>, Mockolate.Setup.IIndexerGetterOnlySetupParallelCallbackBuilder<TValue, out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IIndexerGetterOnlySetupParallelCallbackBuilder<TValue, out T1, out T2, out T3, out T4> InParallel();
    }
    public interface IIndexerGetterOnlySetupCallbackWhenBuilder<TValue, out T1> : Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1>
    {
        Mockolate.Setup.IIndexerGetterOnlySetupCallbackWhenBuilder<TValue, out T1> For(int times);
        Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1> Only(int times);
    }
    public interface IIndexerGetterOnlySetupCallbackWhenBuilder<TValue, out T1, out T2> : Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1, out T2>
    {
        Mockolate.Setup.IIndexerGetterOnlySetupCallbackWhenBuilder<TValue, out T1, out T2> For(int times);
        Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1, out T2> Only(int times);
    }
    public interface IIndexerGetterOnlySetupCallbackWhenBuilder<TValue, out T1, out T2, out T3> : Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1, out T2, out T3>
    {
        Mockolate.Setup.IIndexerGetterOnlySetupCallbackWhenBuilder<TValue, out T1, out T2, out T3> For(int times);
        Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1, out T2, out T3> Only(int times);
    }
    public interface IIndexerGetterOnlySetupCallbackWhenBuilder<TValue, out T1, out T2, out T3, out T4> : Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IIndexerGetterOnlySetupCallbackWhenBuilder<TValue, out T1, out T2, out T3, out T4> For(int times);
        Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1, out T2, out T3, out T4> Only(int times);
    }
    public interface IIndexerGetterOnlySetupParallelCallbackBuilder<TValue, out T1> : Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1>, Mockolate.Setup.IIndexerGetterOnlySetupCallbackWhenBuilder<TValue, out T1>
    {
        Mockolate.Setup.IIndexerGetterOnlySetupCallbackWhenBuilder<TValue, out T1> When(System.Func<int, bool> predicate);
    }
    public interface IIndexerGetterOnlySetupParallelCallbackBuilder<TValue, out T1, out T2> : Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1, out T2>, Mockolate.Setup.IIndexerGetterOnlySetupCallbackWhenBuilder<TValue, out T1, out T2>
    {
        Mockolate.Setup.IIndexerGetterOnlySetupCallbackWhenBuilder<TValue, out T1, out T2> When(System.Func<int, bool> predicate);
    }
    public interface IIndexerGetterOnlySetupParallelCallbackBuilder<TValue, out T1, out T2, out T3> : Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1, out T2, out T3>, Mockolate.Setup.IIndexerGetterOnlySetupCallbackWhenBuilder<TValue, out T1, out T2, out T3>
    {
        Mockolate.Setup.IIndexerGetterOnlySetupCallbackWhenBuilder<TValue, out T1, out T2, out T3> When(System.Func<int, bool> predicate);
    }
    public interface IIndexerGetterOnlySetupParallelCallbackBuilder<TValue, out T1, out T2, out T3, out T4> : Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1, out T2, out T3, out T4>, Mockolate.Setup.IIndexerGetterOnlySetupCallbackWhenBuilder<TValue, out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IIndexerGetterOnlySetupCallbackWhenBuilder<TValue, out T1, out T2, out T3, out T4> When(System.Func<int, bool> predicate);
    }
    public interface IIndexerGetterOnlySetupReturnBuilder<TValue, out T1> : Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1>, Mockolate.Setup.IIndexerGetterOnlySetupReturnWhenBuilder<TValue, out T1>
    {
        Mockolate.Setup.IIndexerGetterOnlySetupReturnWhenBuilder<TValue, out T1> When(System.Func<int, bool> predicate);
    }
    public interface IIndexerGetterOnlySetupReturnBuilder<TValue, out T1, out T2> : Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1, out T2>, Mockolate.Setup.IIndexerGetterOnlySetupReturnWhenBuilder<TValue, out T1, out T2>
    {
        Mockolate.Setup.IIndexerGetterOnlySetupReturnWhenBuilder<TValue, out T1, out T2> When(System.Func<int, bool> predicate);
    }
    public interface IIndexerGetterOnlySetupReturnBuilder<TValue, out T1, out T2, out T3> : Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1, out T2, out T3>, Mockolate.Setup.IIndexerGetterOnlySetupReturnWhenBuilder<TValue, out T1, out T2, out T3>
    {
        Mockolate.Setup.IIndexerGetterOnlySetupReturnWhenBuilder<TValue, out T1, out T2, out T3> When(System.Func<int, bool> predicate);
    }
    public interface IIndexerGetterOnlySetupReturnBuilder<TValue, out T1, out T2, out T3, out T4> : Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1, out T2, out T3, out T4>, Mockolate.Setup.IIndexerGetterOnlySetupReturnWhenBuilder<TValue, out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IIndexerGetterOnlySetupReturnWhenBuilder<TValue, out T1, out T2, out T3, out T4> When(System.Func<int, bool> predicate);
    }
    public interface IIndexerGetterOnlySetupReturnWhenBuilder<TValue, out T1> : Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1>
    {
        Mockolate.Setup.IIndexerGetterOnlySetupReturnWhenBuilder<TValue, out T1> For(int times);
        Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1> Only(int times);
    }
    public interface IIndexerGetterOnlySetupReturnWhenBuilder<TValue, out T1, out T2> : Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1, out T2>
    {
        Mockolate.Setup.IIndexerGetterOnlySetupReturnWhenBuilder<TValue, out T1, out T2> For(int times);
        Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1, out T2> Only(int times);
    }
    public interface IIndexerGetterOnlySetupReturnWhenBuilder<TValue, out T1, out T2, out T3> : Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1, out T2, out T3>
    {
        Mockolate.Setup.IIndexerGetterOnlySetupReturnWhenBuilder<TValue, out T1, out T2, out T3> For(int times);
        Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1, out T2, out T3> Only(int times);
    }
    public interface IIndexerGetterOnlySetupReturnWhenBuilder<TValue, out T1, out T2, out T3, out T4> : Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IIndexerGetterOnlySetupReturnWhenBuilder<TValue, out T1, out T2, out T3, out T4> For(int times);
        Mockolate.Setup.IIndexerGetterOnlySetup<TValue, out T1, out T2, out T3, out T4> Only(int times);
    }
    public interface IIndexerGetterSetup<TValue, out T1>
    {
        Mockolate.Setup.IIndexerGetterSetupCallbackBuilder<TValue, out T1> Do(System.Action callback);
        Mockolate.Setup.IIndexerGetterSetupParallelCallbackBuilder<TValue, out T1> TransitionTo(string scenario);
    }
    public interface IIndexerGetterSetup<TValue, out T1, out T2>
    {
        Mockolate.Setup.IIndexerGetterSetupCallbackBuilder<TValue, out T1, out T2> Do(System.Action callback);
        Mockolate.Setup.IIndexerGetterSetupParallelCallbackBuilder<TValue, out T1, out T2> TransitionTo(string scenario);
    }
    public interface IIndexerGetterSetup<TValue, out T1, out T2, out T3>
    {
        Mockolate.Setup.IIndexerGetterSetupCallbackBuilder<TValue, out T1, out T2, out T3> Do(System.Action callback);
        Mockolate.Setup.IIndexerGetterSetupParallelCallbackBuilder<TValue, out T1, out T2, out T3> TransitionTo(string scenario);
    }
    public interface IIndexerGetterSetup<TValue, out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IIndexerGetterSetupCallbackBuilder<TValue, out T1, out T2, out T3, out T4> Do(System.Action callback);
        Mockolate.Setup.IIndexerGetterSetupParallelCallbackBuilder<TValue, out T1, out T2, out T3, out T4> TransitionTo(string scenario);
    }
    public interface IIndexerGetterSetupCallbackBuilder<TValue, out T1> : Mockolate.Setup.IIndexerGetterSetupCallbackWhenBuilder<TValue, out T1>, Mockolate.Setup.IIndexerGetterSetupParallelCallbackBuilder<TValue, out T1>, Mockolate.Setup.IIndexerSetup<TValue, out T1>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, out T1>
    {
        Mockolate.Setup.IIndexerGetterSetupParallelCallbackBuilder<TValue, out T1> InParallel();
    }
    public interface IIndexerGetterSetupCallbackBuilder<TValue, out T1, out T2> : Mockolate.Setup.IIndexerGetterSetupCallbackWhenBuilder<TValue, out T1, out T2>, Mockolate.Setup.IIndexerGetterSetupParallelCallbackBuilder<TValue, out T1, out T2>, Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, out T1, out T2>
    {
        Mockolate.Setup.IIndexerGetterSetupParallelCallbackBuilder<TValue, out T1, out T2> InParallel();
    }
    public interface IIndexerGetterSetupCallbackBuilder<TValue, out T1, out T2, out T3> : Mockolate.Setup.IIndexerGetterSetupCallbackWhenBuilder<TValue, out T1, out T2, out T3>, Mockolate.Setup.IIndexerGetterSetupParallelCallbackBuilder<TValue, out T1, out T2, out T3>, Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2, out T3>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, out T1, out T2, out T3>
    {
        Mockolate.Setup.IIndexerGetterSetupParallelCallbackBuilder<TValue, out T1, out T2, out T3> InParallel();
    }
    public interface IIndexerGetterSetupCallbackBuilder<TValue, out T1, out T2, out T3, out T4> : Mockolate.Setup.IIndexerGetterSetupCallbackWhenBuilder<TValue, out T1, out T2, out T3, out T4>, Mockolate.Setup.IIndexerGetterSetupParallelCallbackBuilder<TValue, out T1, out T2, out T3, out T4>, Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2, out T3, out T4>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IIndexerGetterSetupParallelCallbackBuilder<TValue, out T1, out T2, out T3, out T4> InParallel();
    }
    public interface IIndexerGetterSetupCallbackWhenBuilder<TValue, out T1> : Mockolate.Setup.IIndexerSetup<TValue, out T1>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, out T1>
    {
        Mockolate.Setup.IIndexerGetterSetupCallbackWhenBuilder<TValue, out T1> For(int times);
        Mockolate.Setup.IIndexerSetup<TValue, out T1> Only(int times);
    }
    public interface IIndexerGetterSetupCallbackWhenBuilder<TValue, out T1, out T2> : Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, out T1, out T2>
    {
        Mockolate.Setup.IIndexerGetterSetupCallbackWhenBuilder<TValue, out T1, out T2> For(int times);
        Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2> Only(int times);
    }
    public interface IIndexerGetterSetupCallbackWhenBuilder<TValue, out T1, out T2, out T3> : Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2, out T3>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, out T1, out T2, out T3>
    {
        Mockolate.Setup.IIndexerGetterSetupCallbackWhenBuilder<TValue, out T1, out T2, out T3> For(int times);
        Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2, out T3> Only(int times);
    }
    public interface IIndexerGetterSetupCallbackWhenBuilder<TValue, out T1, out T2, out T3, out T4> : Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2, out T3, out T4>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IIndexerGetterSetupCallbackWhenBuilder<TValue, out T1, out T2, out T3, out T4> For(int times);
        Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2, out T3, out T4> Only(int times);
    }
    public interface IIndexerGetterSetupParallelCallbackBuilder<TValue, out T1> : Mockolate.Setup.IIndexerGetterSetupCallbackWhenBuilder<TValue, out T1>, Mockolate.Setup.IIndexerSetup<TValue, out T1>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, out T1>
    {
        Mockolate.Setup.IIndexerGetterSetupCallbackWhenBuilder<TValue, out T1> When(System.Func<int, bool> predicate);
    }
    public interface IIndexerGetterSetupParallelCallbackBuilder<TValue, out T1, out T2> : Mockolate.Setup.IIndexerGetterSetupCallbackWhenBuilder<TValue, out T1, out T2>, Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, out T1, out T2>
    {
        Mockolate.Setup.IIndexerGetterSetupCallbackWhenBuilder<TValue, out T1, out T2> When(System.Func<int, bool> predicate);
    }
    public interface IIndexerGetterSetupParallelCallbackBuilder<TValue, out T1, out T2, out T3> : Mockolate.Setup.IIndexerGetterSetupCallbackWhenBuilder<TValue, out T1, out T2, out T3>, Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2, out T3>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, out T1, out T2, out T3>
    {
        Mockolate.Setup.IIndexerGetterSetupCallbackWhenBuilder<TValue, out T1, out T2, out T3> When(System.Func<int, bool> predicate);
    }
    public interface IIndexerGetterSetupParallelCallbackBuilder<TValue, out T1, out T2, out T3, out T4> : Mockolate.Setup.IIndexerGetterSetupCallbackWhenBuilder<TValue, out T1, out T2, out T3, out T4>, Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2, out T3, out T4>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IIndexerGetterSetupCallbackWhenBuilder<TValue, out T1, out T2, out T3, out T4> When(System.Func<int, bool> predicate);
    }
    public interface IIndexerGetterSetupWithCallback<TValue, out T1> : Mockolate.Setup.IIndexerGetterSetup<TValue, out T1>
    {
        Mockolate.Setup.IIndexerGetterSetupCallbackBuilder<TValue, out T1> Do(System.Action<int, out T1, TValue> callback);
        Mockolate.Setup.IIndexerGetterSetupCallbackBuilder<TValue, out T1> Do(System.Action<out T1, TValue> callback);
        Mockolate.Setup.IIndexerGetterSetupCallbackBuilder<TValue, out T1> Do(System.Action<out T1> callback);
    }
    public interface IIndexerGetterSetupWithCallback<TValue, out T1, out T2> : Mockolate.Setup.IIndexerGetterSetup<TValue, out T1, out T2>
    {
        Mockolate.Setup.IIndexerGetterSetupCallbackBuilder<TValue, out T1, out T2> Do(System.Action<int, out T1, out T2, TValue> callback);
        Mockolate.Setup.IIndexerGetterSetupCallbackBuilder<TValue, out T1, out T2> Do(System.Action<out T1, out T2, TValue> callback);
        Mockolate.Setup.IIndexerGetterSetupCallbackBuilder<TValue, out T1, out T2> Do(System.Action<out T1, out T2> callback);
    }
    public interface IIndexerGetterSetupWithCallback<TValue, out T1, out T2, out T3> : Mockolate.Setup.IIndexerGetterSetup<TValue, out T1, out T2, out T3>
    {
        Mockolate.Setup.IIndexerGetterSetupCallbackBuilder<TValue, out T1, out T2, out T3> Do(System.Action<int, out T1, out T2, out T3, TValue> callback);
        Mockolate.Setup.IIndexerGetterSetupCallbackBuilder<TValue, out T1, out T2, out T3> Do(System.Action<out T1, out T2, out T3, TValue> callback);
        Mockolate.Setup.IIndexerGetterSetupCallbackBuilder<TValue, out T1, out T2, out T3> Do(System.Action<out T1, out T2, out T3> callback);
    }
    public interface IIndexerGetterSetupWithCallback<TValue, out T1, out T2, out T3, out T4> : Mockolate.Setup.IIndexerGetterSetup<TValue, out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IIndexerGetterSetupCallbackBuilder<TValue, out T1, out T2, out T3, out T4> Do(System.Action<int, out T1, out T2, out T3, out T4, TValue> callback);
        Mockolate.Setup.IIndexerGetterSetupCallbackBuilder<TValue, out T1, out T2, out T3, out T4> Do(System.Action<out T1, out T2, out T3, out T4, TValue> callback);
        Mockolate.Setup.IIndexerGetterSetupCallbackBuilder<TValue, out T1, out T2, out T3, out T4> Do(System.Action<out T1, out T2, out T3, out T4> callback);
    }
    public interface IIndexerSetterOnlySetterSetup<TValue, out T1>
    {
        Mockolate.Setup.IIndexerSetterOnlySetupCallbackBuilder<TValue, out T1> Do(System.Action callback);
        Mockolate.Setup.IIndexerSetterOnlySetupCallbackBuilder<TValue, out T1> Do(System.Action<TValue> callback);
        Mockolate.Setup.IIndexerSetterOnlySetupCallbackBuilder<TValue, out T1> Do(System.Action<int, out T1, TValue> callback);
        Mockolate.Setup.IIndexerSetterOnlySetupCallbackBuilder<TValue, out T1> Do(System.Action<out T1, TValue> callback);
        Mockolate.Setup.IIndexerSetterOnlySetupParallelCallbackBuilder<TValue, out T1> TransitionTo(string scenario);
    }
    public interface IIndexerSetterOnlySetterSetup<TValue, out T1, out T2>
    {
        Mockolate.Setup.IIndexerSetterOnlySetupCallbackBuilder<TValue, out T1, out T2> Do(System.Action callback);
        Mockolate.Setup.IIndexerSetterOnlySetupCallbackBuilder<TValue, out T1, out T2> Do(System.Action<TValue> callback);
        Mockolate.Setup.IIndexerSetterOnlySetupCallbackBuilder<TValue, out T1, out T2> Do(System.Action<int, out T1, out T2, TValue> callback);
        Mockolate.Setup.IIndexerSetterOnlySetupCallbackBuilder<TValue, out T1, out T2> Do(System.Action<out T1, out T2, TValue> callback);
        Mockolate.Setup.IIndexerSetterOnlySetupParallelCallbackBuilder<TValue, out T1, out T2> TransitionTo(string scenario);
    }
    public interface IIndexerSetterOnlySetterSetup<TValue, out T1, out T2, out T3>
    {
        Mockolate.Setup.IIndexerSetterOnlySetupCallbackBuilder<TValue, out T1, out T2, out T3> Do(System.Action callback);
        Mockolate.Setup.IIndexerSetterOnlySetupCallbackBuilder<TValue, out T1, out T2, out T3> Do(System.Action<TValue> callback);
        Mockolate.Setup.IIndexerSetterOnlySetupCallbackBuilder<TValue, out T1, out T2, out T3> Do(System.Action<int, out T1, out T2, out T3, TValue> callback);
        Mockolate.Setup.IIndexerSetterOnlySetupCallbackBuilder<TValue, out T1, out T2, out T3> Do(System.Action<out T1, out T2, out T3, TValue> callback);
        Mockolate.Setup.IIndexerSetterOnlySetupParallelCallbackBuilder<TValue, out T1, out T2, out T3> TransitionTo(string scenario);
    }
    public interface IIndexerSetterOnlySetterSetup<TValue, out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IIndexerSetterOnlySetupCallbackBuilder<TValue, out T1, out T2, out T3, out T4> Do(System.Action callback);
        Mockolate.Setup.IIndexerSetterOnlySetupCallbackBuilder<TValue, out T1, out T2, out T3, out T4> Do(System.Action<TValue> callback);
        Mockolate.Setup.IIndexerSetterOnlySetupCallbackBuilder<TValue, out T1, out T2, out T3, out T4> Do(System.Action<int, out T1, out T2, out T3, out T4, TValue> callback);
        Mockolate.Setup.IIndexerSetterOnlySetupCallbackBuilder<TValue, out T1, out T2, out T3, out T4> Do(System.Action<out T1, out T2, out T3, out T4, TValue> callback);
        Mockolate.Setup.IIndexerSetterOnlySetupParallelCallbackBuilder<TValue, out T1, out T2, out T3, out T4> TransitionTo(string scenario);
    }
    public interface IIndexerSetterOnlySetup<TValue, out T1>
    {
        Mockolate.Setup.IIndexerSetterOnlySetterSetup<TValue, out T1> OnSet { get; }
        Mockolate.Setup.IIndexerSetterOnlySetup<TValue, out T1> SkippingBaseClass(bool skipBaseClass = true);
    }
    public interface IIndexerSetterOnlySetup<TValue, out T1, out T2>
    {
        Mockolate.Setup.IIndexerSetterOnlySetterSetup<TValue, out T1, out T2> OnSet { get; }
        Mockolate.Setup.IIndexerSetterOnlySetup<TValue, out T1, out T2> SkippingBaseClass(bool skipBaseClass = true);
    }
    public interface IIndexerSetterOnlySetup<TValue, out T1, out T2, out T3>
    {
        Mockolate.Setup.IIndexerSetterOnlySetterSetup<TValue, out T1, out T2, out T3> OnSet { get; }
        Mockolate.Setup.IIndexerSetterOnlySetup<TValue, out T1, out T2, out T3> SkippingBaseClass(bool skipBaseClass = true);
    }
    public interface IIndexerSetterOnlySetup<TValue, out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IIndexerSetterOnlySetterSetup<TValue, out T1, out T2, out T3, out T4> OnSet { get; }
        Mockolate.Setup.IIndexerSetterOnlySetup<TValue, out T1, out T2, out T3, out T4> SkippingBaseClass(bool skipBaseClass = true);
    }
    public interface IIndexerSetterOnlySetupCallbackBuilder<TValue, out T1> : Mockolate.Setup.IIndexerSetterOnlySetup<TValue, out T1>, Mockolate.Setup.IIndexerSetterOnlySetupCallbackWhenBuilder<TValue, out T1>, Mockolate.Setup.IIndexerSetterOnlySetupParallelCallbackBuilder<TValue, out T1>
    {
        Mockolate.Setup.IIndexerSetterOnlySetupParallelCallbackBuilder<TValue, out T1> InParallel();
    }
    public interface IIndexerSetterOnlySetupCallbackBuilder<TValue, out T1, out T2> : Mockolate.Setup.IIndexerSetterOnlySetup<TValue, out T1, out T2>, Mockolate.Setup.IIndexerSetterOnlySetupCallbackWhenBuilder<TValue, out T1, out T2>, Mockolate.Setup.IIndexerSetterOnlySetupParallelCallbackBuilder<TValue, out T1, out T2>
    {
        Mockolate.Setup.IIndexerSetterOnlySetupParallelCallbackBuilder<TValue, out T1, out T2> InParallel();
    }
    public interface IIndexerSetterOnlySetupCallbackBuilder<TValue, out T1, out T2, out T3> : Mockolate.Setup.IIndexerSetterOnlySetup<TValue, out T1, out T2, out T3>, Mockolate.Setup.IIndexerSetterOnlySetupCallbackWhenBuilder<TValue, out T1, out T2, out T3>, Mockolate.Setup.IIndexerSetterOnlySetupParallelCallbackBuilder<TValue, out T1, out T2, out T3>
    {
        Mockolate.Setup.IIndexerSetterOnlySetupParallelCallbackBuilder<TValue, out T1, out T2, out T3> InParallel();
    }
    public interface IIndexerSetterOnlySetupCallbackBuilder<TValue, out T1, out T2, out T3, out T4> : Mockolate.Setup.IIndexerSetterOnlySetup<TValue, out T1, out T2, out T3, out T4>, Mockolate.Setup.IIndexerSetterOnlySetupCallbackWhenBuilder<TValue, out T1, out T2, out T3, out T4>, Mockolate.Setup.IIndexerSetterOnlySetupParallelCallbackBuilder<TValue, out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IIndexerSetterOnlySetupParallelCallbackBuilder<TValue, out T1, out T2, out T3, out T4> InParallel();
    }
    public interface IIndexerSetterOnlySetupCallbackWhenBuilder<TValue, out T1> : Mockolate.Setup.IIndexerSetterOnlySetup<TValue, out T1>
    {
        Mockolate.Setup.IIndexerSetterOnlySetupCallbackWhenBuilder<TValue, out T1> For(int times);
        Mockolate.Setup.IIndexerSetterOnlySetup<TValue, out T1> Only(int times);
    }
    public interface IIndexerSetterOnlySetupCallbackWhenBuilder<TValue, out T1, out T2> : Mockolate.Setup.IIndexerSetterOnlySetup<TValue, out T1, out T2>
    {
        Mockolate.Setup.IIndexerSetterOnlySetupCallbackWhenBuilder<TValue, out T1, out T2> For(int times);
        Mockolate.Setup.IIndexerSetterOnlySetup<TValue, out T1, out T2> Only(int times);
    }
    public interface IIndexerSetterOnlySetupCallbackWhenBuilder<TValue, out T1, out T2, out T3> : Mockolate.Setup.IIndexerSetterOnlySetup<TValue, out T1, out T2, out T3>
    {
        Mockolate.Setup.IIndexerSetterOnlySetupCallbackWhenBuilder<TValue, out T1, out T2, out T3> For(int times);
        Mockolate.Setup.IIndexerSetterOnlySetup<TValue, out T1, out T2, out T3> Only(int times);
    }
    public interface IIndexerSetterOnlySetupCallbackWhenBuilder<TValue, out T1, out T2, out T3, out T4> : Mockolate.Setup.IIndexerSetterOnlySetup<TValue, out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IIndexerSetterOnlySetupCallbackWhenBuilder<TValue, out T1, out T2, out T3, out T4> For(int times);
        Mockolate.Setup.IIndexerSetterOnlySetup<TValue, out T1, out T2, out T3, out T4> Only(int times);
    }
    public interface IIndexerSetterOnlySetupParallelCallbackBuilder<TValue, out T1> : Mockolate.Setup.IIndexerSetterOnlySetup<TValue, out T1>, Mockolate.Setup.IIndexerSetterOnlySetupCallbackWhenBuilder<TValue, out T1>
    {
        Mockolate.Setup.IIndexerSetterOnlySetupCallbackWhenBuilder<TValue, out T1> When(System.Func<int, bool> predicate);
    }
    public interface IIndexerSetterOnlySetupParallelCallbackBuilder<TValue, out T1, out T2> : Mockolate.Setup.IIndexerSetterOnlySetup<TValue, out T1, out T2>, Mockolate.Setup.IIndexerSetterOnlySetupCallbackWhenBuilder<TValue, out T1, out T2>
    {
        Mockolate.Setup.IIndexerSetterOnlySetupCallbackWhenBuilder<TValue, out T1, out T2> When(System.Func<int, bool> predicate);
    }
    public interface IIndexerSetterOnlySetupParallelCallbackBuilder<TValue, out T1, out T2, out T3> : Mockolate.Setup.IIndexerSetterOnlySetup<TValue, out T1, out T2, out T3>, Mockolate.Setup.IIndexerSetterOnlySetupCallbackWhenBuilder<TValue, out T1, out T2, out T3>
    {
        Mockolate.Setup.IIndexerSetterOnlySetupCallbackWhenBuilder<TValue, out T1, out T2, out T3> When(System.Func<int, bool> predicate);
    }
    public interface IIndexerSetterOnlySetupParallelCallbackBuilder<TValue, out T1, out T2, out T3, out T4> : Mockolate.Setup.IIndexerSetterOnlySetup<TValue, out T1, out T2, out T3, out T4>, Mockolate.Setup.IIndexerSetterOnlySetupCallbackWhenBuilder<TValue, out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IIndexerSetterOnlySetupCallbackWhenBuilder<TValue, out T1, out T2, out T3, out T4> When(System.Func<int, bool> predicate);
    }
    public interface IIndexerSetterSetup<TValue, out T1>
    {
        Mockolate.Setup.IIndexerSetterSetupCallbackBuilder<TValue, out T1> Do(System.Action callback);
        Mockolate.Setup.IIndexerSetterSetupCallbackBuilder<TValue, out T1> Do(System.Action<TValue> callback);
        Mockolate.Setup.IIndexerSetterSetupParallelCallbackBuilder<TValue, out T1> TransitionTo(string scenario);
    }
    public interface IIndexerSetterSetup<TValue, out T1, out T2>
    {
        Mockolate.Setup.IIndexerSetterSetupCallbackBuilder<TValue, out T1, out T2> Do(System.Action callback);
        Mockolate.Setup.IIndexerSetterSetupCallbackBuilder<TValue, out T1, out T2> Do(System.Action<TValue> callback);
        Mockolate.Setup.IIndexerSetterSetupParallelCallbackBuilder<TValue, out T1, out T2> TransitionTo(string scenario);
    }
    public interface IIndexerSetterSetup<TValue, out T1, out T2, out T3>
    {
        Mockolate.Setup.IIndexerSetterSetupCallbackBuilder<TValue, out T1, out T2, out T3> Do(System.Action callback);
        Mockolate.Setup.IIndexerSetterSetupCallbackBuilder<TValue, out T1, out T2, out T3> Do(System.Action<TValue> callback);
        Mockolate.Setup.IIndexerSetterSetupParallelCallbackBuilder<TValue, out T1, out T2, out T3> TransitionTo(string scenario);
    }
    public interface IIndexerSetterSetup<TValue, out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IIndexerSetterSetupCallbackBuilder<TValue, out T1, out T2, out T3, out T4> Do(System.Action callback);
        Mockolate.Setup.IIndexerSetterSetupCallbackBuilder<TValue, out T1, out T2, out T3, out T4> Do(System.Action<TValue> callback);
        Mockolate.Setup.IIndexerSetterSetupParallelCallbackBuilder<TValue, out T1, out T2, out T3, out T4> TransitionTo(string scenario);
    }
    public interface IIndexerSetterSetupCallbackBuilder<TValue, out T1> : Mockolate.Setup.IIndexerSetterSetupCallbackWhenBuilder<TValue, out T1>, Mockolate.Setup.IIndexerSetterSetupParallelCallbackBuilder<TValue, out T1>, Mockolate.Setup.IIndexerSetup<TValue, out T1>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, out T1>
    {
        Mockolate.Setup.IIndexerSetterSetupParallelCallbackBuilder<TValue, out T1> InParallel();
    }
    public interface IIndexerSetterSetupCallbackBuilder<TValue, out T1, out T2> : Mockolate.Setup.IIndexerSetterSetupCallbackWhenBuilder<TValue, out T1, out T2>, Mockolate.Setup.IIndexerSetterSetupParallelCallbackBuilder<TValue, out T1, out T2>, Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, out T1, out T2>
    {
        Mockolate.Setup.IIndexerSetterSetupParallelCallbackBuilder<TValue, out T1, out T2> InParallel();
    }
    public interface IIndexerSetterSetupCallbackBuilder<TValue, out T1, out T2, out T3> : Mockolate.Setup.IIndexerSetterSetupCallbackWhenBuilder<TValue, out T1, out T2, out T3>, Mockolate.Setup.IIndexerSetterSetupParallelCallbackBuilder<TValue, out T1, out T2, out T3>, Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2, out T3>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, out T1, out T2, out T3>
    {
        Mockolate.Setup.IIndexerSetterSetupParallelCallbackBuilder<TValue, out T1, out T2, out T3> InParallel();
    }
    public interface IIndexerSetterSetupCallbackBuilder<TValue, out T1, out T2, out T3, out T4> : Mockolate.Setup.IIndexerSetterSetupCallbackWhenBuilder<TValue, out T1, out T2, out T3, out T4>, Mockolate.Setup.IIndexerSetterSetupParallelCallbackBuilder<TValue, out T1, out T2, out T3, out T4>, Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2, out T3, out T4>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IIndexerSetterSetupParallelCallbackBuilder<TValue, out T1, out T2, out T3, out T4> InParallel();
    }
    public interface IIndexerSetterSetupCallbackWhenBuilder<TValue, out T1> : Mockolate.Setup.IIndexerSetup<TValue, out T1>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, out T1>
    {
        Mockolate.Setup.IIndexerSetterSetupCallbackWhenBuilder<TValue, out T1> For(int times);
        Mockolate.Setup.IIndexerSetup<TValue, out T1> Only(int times);
    }
    public interface IIndexerSetterSetupCallbackWhenBuilder<TValue, out T1, out T2> : Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, out T1, out T2>
    {
        Mockolate.Setup.IIndexerSetterSetupCallbackWhenBuilder<TValue, out T1, out T2> For(int times);
        Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2> Only(int times);
    }
    public interface IIndexerSetterSetupCallbackWhenBuilder<TValue, out T1, out T2, out T3> : Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2, out T3>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, out T1, out T2, out T3>
    {
        Mockolate.Setup.IIndexerSetterSetupCallbackWhenBuilder<TValue, out T1, out T2, out T3> For(int times);
        Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2, out T3> Only(int times);
    }
    public interface IIndexerSetterSetupCallbackWhenBuilder<TValue, out T1, out T2, out T3, out T4> : Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2, out T3, out T4>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IIndexerSetterSetupCallbackWhenBuilder<TValue, out T1, out T2, out T3, out T4> For(int times);
        Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2, out T3, out T4> Only(int times);
    }
    public interface IIndexerSetterSetupParallelCallbackBuilder<TValue, out T1> : Mockolate.Setup.IIndexerSetterSetupCallbackWhenBuilder<TValue, out T1>, Mockolate.Setup.IIndexerSetup<TValue, out T1>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, out T1>
    {
        Mockolate.Setup.IIndexerSetterSetupCallbackWhenBuilder<TValue, out T1> When(System.Func<int, bool> predicate);
    }
    public interface IIndexerSetterSetupParallelCallbackBuilder<TValue, out T1, out T2> : Mockolate.Setup.IIndexerSetterSetupCallbackWhenBuilder<TValue, out T1, out T2>, Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, out T1, out T2>
    {
        Mockolate.Setup.IIndexerSetterSetupCallbackWhenBuilder<TValue, out T1, out T2> When(System.Func<int, bool> predicate);
    }
    public interface IIndexerSetterSetupParallelCallbackBuilder<TValue, out T1, out T2, out T3> : Mockolate.Setup.IIndexerSetterSetupCallbackWhenBuilder<TValue, out T1, out T2, out T3>, Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2, out T3>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, out T1, out T2, out T3>
    {
        Mockolate.Setup.IIndexerSetterSetupCallbackWhenBuilder<TValue, out T1, out T2, out T3> When(System.Func<int, bool> predicate);
    }
    public interface IIndexerSetterSetupParallelCallbackBuilder<TValue, out T1, out T2, out T3, out T4> : Mockolate.Setup.IIndexerSetterSetupCallbackWhenBuilder<TValue, out T1, out T2, out T3, out T4>, Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2, out T3, out T4>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IIndexerSetterSetupCallbackWhenBuilder<TValue, out T1, out T2, out T3, out T4> When(System.Func<int, bool> predicate);
    }
    public interface IIndexerSetterSetupWithCallback<TValue, out T1> : Mockolate.Setup.IIndexerSetterSetup<TValue, out T1>
    {
        Mockolate.Setup.IIndexerSetterSetupCallbackBuilder<TValue, out T1> Do(System.Action<int, out T1, TValue> callback);
        Mockolate.Setup.IIndexerSetterSetupCallbackBuilder<TValue, out T1> Do(System.Action<out T1, TValue> callback);
    }
    public interface IIndexerSetterSetupWithCallback<TValue, out T1, out T2> : Mockolate.Setup.IIndexerSetterSetup<TValue, out T1, out T2>
    {
        Mockolate.Setup.IIndexerSetterSetupCallbackBuilder<TValue, out T1, out T2> Do(System.Action<int, out T1, out T2, TValue> callback);
        Mockolate.Setup.IIndexerSetterSetupCallbackBuilder<TValue, out T1, out T2> Do(System.Action<out T1, out T2, TValue> callback);
    }
    public interface IIndexerSetterSetupWithCallback<TValue, out T1, out T2, out T3> : Mockolate.Setup.IIndexerSetterSetup<TValue, out T1, out T2, out T3>
    {
        Mockolate.Setup.IIndexerSetterSetupCallbackBuilder<TValue, out T1, out T2, out T3> Do(System.Action<int, out T1, out T2, out T3, TValue> callback);
        Mockolate.Setup.IIndexerSetterSetupCallbackBuilder<TValue, out T1, out T2, out T3> Do(System.Action<out T1, out T2, out T3, TValue> callback);
    }
    public interface IIndexerSetterSetupWithCallback<TValue, out T1, out T2, out T3, out T4> : Mockolate.Setup.IIndexerSetterSetup<TValue, out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IIndexerSetterSetupCallbackBuilder<TValue, out T1, out T2, out T3, out T4> Do(System.Action<int, out T1, out T2, out T3, out T4, TValue> callback);
        Mockolate.Setup.IIndexerSetterSetupCallbackBuilder<TValue, out T1, out T2, out T3, out T4> Do(System.Action<out T1, out T2, out T3, out T4, TValue> callback);
    }
    public interface IIndexerSetup<TValue, out T1>
    {
        Mockolate.Setup.IIndexerGetterSetupWithCallback<TValue, out T1> OnGet { get; }
        Mockolate.Setup.IIndexerSetterSetupWithCallback<TValue, out T1> OnSet { get; }
        Mockolate.Setup.IIndexerSetup<TValue, out T1> InitializeWith(TValue value);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1> Returns(System.Func<TValue> callback);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1> Returns(TValue returnValue);
        Mockolate.Setup.IIndexerSetup<TValue, out T1> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1> Throws(System.Exception exception);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1> Throws(System.Func<System.Exception> callback);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1> Throws<TException>() where TException : System.Exception, new();
    }
    public interface IIndexerSetup<TValue, out T1, out T2>
    {
        Mockolate.Setup.IIndexerGetterSetupWithCallback<TValue, out T1, out T2> OnGet { get; }
        Mockolate.Setup.IIndexerSetterSetupWithCallback<TValue, out T1, out T2> OnSet { get; }
        Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2> InitializeWith(TValue value);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1, out T2> Returns(System.Func<TValue> callback);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1, out T2> Returns(TValue returnValue);
        Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1, out T2> Throws(System.Exception exception);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1, out T2> Throws(System.Func<System.Exception> callback);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1, out T2> Throws<TException>() where TException : System.Exception, new();
    }
    public interface IIndexerSetup<TValue, out T1, out T2, out T3>
    {
        Mockolate.Setup.IIndexerGetterSetupWithCallback<TValue, out T1, out T2, out T3> OnGet { get; }
        Mockolate.Setup.IIndexerSetterSetupWithCallback<TValue, out T1, out T2, out T3> OnSet { get; }
        Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2, out T3> InitializeWith(TValue value);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1, out T2, out T3> Returns(System.Func<TValue> callback);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1, out T2, out T3> Returns(TValue returnValue);
        Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2, out T3> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1, out T2, out T3> Throws(System.Exception exception);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1, out T2, out T3> Throws(System.Func<System.Exception> callback);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1, out T2, out T3> Throws<TException>() where TException : System.Exception, new();
    }
    public interface IIndexerSetup<TValue, out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IIndexerGetterSetupWithCallback<TValue, out T1, out T2, out T3, out T4> OnGet { get; }
        Mockolate.Setup.IIndexerSetterSetupWithCallback<TValue, out T1, out T2, out T3, out T4> OnSet { get; }
        Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2, out T3, out T4> InitializeWith(TValue value);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1, out T2, out T3, out T4> Returns(System.Func<TValue> callback);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1, out T2, out T3, out T4> Returns(TValue returnValue);
        Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2, out T3, out T4> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1, out T2, out T3, out T4> Throws(System.Exception exception);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1, out T2, out T3, out T4> Throws(System.Func<System.Exception> callback);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1, out T2, out T3, out T4> Throws<TException>() where TException : System.Exception, new();
    }
    public interface IIndexerSetupReturnBuilder<TValue, out T1> : Mockolate.Setup.IIndexerSetup<TValue, out T1>, Mockolate.Setup.IIndexerSetupReturnWhenBuilder<TValue, out T1>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, out T1>
    {
        Mockolate.Setup.IIndexerSetupReturnWhenBuilder<TValue, out T1> When(System.Func<int, bool> predicate);
    }
    public interface IIndexerSetupReturnBuilder<TValue, out T1, out T2> : Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2>, Mockolate.Setup.IIndexerSetupReturnWhenBuilder<TValue, out T1, out T2>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, out T1, out T2>
    {
        Mockolate.Setup.IIndexerSetupReturnWhenBuilder<TValue, out T1, out T2> When(System.Func<int, bool> predicate);
    }
    public interface IIndexerSetupReturnBuilder<TValue, out T1, out T2, out T3> : Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2, out T3>, Mockolate.Setup.IIndexerSetupReturnWhenBuilder<TValue, out T1, out T2, out T3>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, out T1, out T2, out T3>
    {
        Mockolate.Setup.IIndexerSetupReturnWhenBuilder<TValue, out T1, out T2, out T3> When(System.Func<int, bool> predicate);
    }
    public interface IIndexerSetupReturnBuilder<TValue, out T1, out T2, out T3, out T4> : Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2, out T3, out T4>, Mockolate.Setup.IIndexerSetupReturnWhenBuilder<TValue, out T1, out T2, out T3, out T4>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IIndexerSetupReturnWhenBuilder<TValue, out T1, out T2, out T3, out T4> When(System.Func<int, bool> predicate);
    }
    public interface IIndexerSetupReturnWhenBuilder<TValue, out T1> : Mockolate.Setup.IIndexerSetup<TValue, out T1>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, out T1>
    {
        Mockolate.Setup.IIndexerSetupReturnWhenBuilder<TValue, out T1> For(int times);
        Mockolate.Setup.IIndexerSetup<TValue, out T1> Only(int times);
    }
    public interface IIndexerSetupReturnWhenBuilder<TValue, out T1, out T2> : Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, out T1, out T2>
    {
        Mockolate.Setup.IIndexerSetupReturnWhenBuilder<TValue, out T1, out T2> For(int times);
        Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2> Only(int times);
    }
    public interface IIndexerSetupReturnWhenBuilder<TValue, out T1, out T2, out T3> : Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2, out T3>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, out T1, out T2, out T3>
    {
        Mockolate.Setup.IIndexerSetupReturnWhenBuilder<TValue, out T1, out T2, out T3> For(int times);
        Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2, out T3> Only(int times);
    }
    public interface IIndexerSetupReturnWhenBuilder<TValue, out T1, out T2, out T3, out T4> : Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2, out T3, out T4>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IIndexerSetupReturnWhenBuilder<TValue, out T1, out T2, out T3, out T4> For(int times);
        Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2, out T3, out T4> Only(int times);
    }
    public interface IIndexerSetupWithCallback<TValue, out T1> : Mockolate.Setup.IIndexerSetup<TValue, out T1>
    {
        Mockolate.Setup.IIndexerSetup<TValue, out T1> InitializeWith(System.Func<out T1, TValue> valueGenerator);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1> Returns(System.Func<out T1, TValue, TValue> callback);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1> Returns(System.Func<out T1, TValue> callback);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1> Throws(System.Func<out T1, System.Exception> callback);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1> Throws(System.Func<out T1, TValue, System.Exception> callback);
    }
    public interface IIndexerSetupWithCallback<TValue, out T1, out T2> : Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2>
    {
        Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2> InitializeWith(System.Func<out T1, out T2, TValue> valueGenerator);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1, out T2> Returns(System.Func<out T1, out T2, TValue, TValue> callback);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1, out T2> Returns(System.Func<out T1, out T2, TValue> callback);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1, out T2> Throws(System.Func<out T1, out T2, System.Exception> callback);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1, out T2> Throws(System.Func<out T1, out T2, TValue, System.Exception> callback);
    }
    public interface IIndexerSetupWithCallback<TValue, out T1, out T2, out T3> : Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2, out T3>
    {
        Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2, out T3> InitializeWith(System.Func<out T1, out T2, out T3, TValue> valueGenerator);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1, out T2, out T3> Returns(System.Func<out T1, out T2, out T3, TValue, TValue> callback);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1, out T2, out T3> Returns(System.Func<out T1, out T2, out T3, TValue> callback);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1, out T2, out T3> Throws(System.Func<out T1, out T2, out T3, System.Exception> callback);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1, out T2, out T3> Throws(System.Func<out T1, out T2, out T3, TValue, System.Exception> callback);
    }
    public interface IIndexerSetupWithCallback<TValue, out T1, out T2, out T3, out T4> : Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IIndexerSetup<TValue, out T1, out T2, out T3, out T4> InitializeWith(System.Func<out T1, out T2, out T3, out T4, TValue> valueGenerator);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1, out T2, out T3, out T4> Returns(System.Func<out T1, out T2, out T3, out T4, TValue, TValue> callback);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1, out T2, out T3, out T4> Returns(System.Func<out T1, out T2, out T3, out T4, TValue> callback);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1, out T2, out T3, out T4> Throws(System.Func<out T1, out T2, out T3, out T4, System.Exception> callback);
        Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, out T1, out T2, out T3, out T4> Throws(System.Func<out T1, out T2, out T3, out T4, TValue, System.Exception> callback);
    }
    public interface IInteractiveIndexerSetup : Mockolate.Setup.ISetup
    {
        bool Matches(Mockolate.Interactions.IndexerAccess indexerAccess);
        bool? SkipBaseClass();
    }
    public interface IInteractivePropertySetup : Mockolate.Setup.ISetup
    {
        void InitializeWith(object? value);
        TResult InvokeGetter<TResult>(Mockolate.Interactions.IInteraction? invocation, Mockolate.MockBehavior behavior, System.Func<TResult> defaultValueGenerator);
        void InvokeSetter<T>(Mockolate.Interactions.IInteraction? invocation, T value, Mockolate.MockBehavior behavior);
        bool Matches(Mockolate.Interactions.PropertyAccess propertyAccess);
        bool? SkipBaseClass();
    }
    public interface IMethodSetup : Mockolate.Setup.ISetup
    {
        string Name { get; }
    }
    public interface IMockSetup<out T> : Mockolate.IInteractiveMock<out T>
    {
    }
    public interface IPropertyGetterOnlyGetterSetup<T>
    {
        Mockolate.Setup.IPropertyGetterOnlySetupCallbackBuilder<T> Do(System.Action callback);
        Mockolate.Setup.IPropertyGetterOnlySetupCallbackBuilder<T> Do(System.Action<T> callback);
        Mockolate.Setup.IPropertyGetterOnlySetupCallbackBuilder<T> Do(System.Action<int, T> callback);
        Mockolate.Setup.IPropertyGetterOnlySetupParallelCallbackBuilder<T> TransitionTo(string scenario);
    }
    public interface IPropertyGetterOnlySetup<T>
    {
        Mockolate.Setup.IPropertyGetterOnlyGetterSetup<T> OnGet { get; }
        Mockolate.Setup.IPropertyGetterOnlySetup<T> InitializeWith(T value);
        Mockolate.Setup.IPropertyGetterOnlySetup<T> Register();
        Mockolate.Setup.IPropertyGetterOnlySetupReturnBuilder<T> Returns(System.Func<T, T> callback);
        Mockolate.Setup.IPropertyGetterOnlySetupReturnBuilder<T> Returns(System.Func<T> callback);
        Mockolate.Setup.IPropertyGetterOnlySetupReturnBuilder<T> Returns(T returnValue);
        Mockolate.Setup.IPropertyGetterOnlySetup<T> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IPropertyGetterOnlySetupReturnBuilder<T> Throws(System.Exception exception);
        Mockolate.Setup.IPropertyGetterOnlySetupReturnBuilder<T> Throws(System.Func<System.Exception> callback);
        Mockolate.Setup.IPropertyGetterOnlySetupReturnBuilder<T> Throws(System.Func<T, System.Exception> callback);
        Mockolate.Setup.IPropertyGetterOnlySetupReturnBuilder<T> Throws<TException>() where TException : System.Exception, new();
    }
    public interface IPropertyGetterOnlySetupCallbackBuilder<T> : Mockolate.Setup.IPropertyGetterOnlySetup<T>, Mockolate.Setup.IPropertyGetterOnlySetupCallbackWhenBuilder<T>, Mockolate.Setup.IPropertyGetterOnlySetupParallelCallbackBuilder<T>
    {
        Mockolate.Setup.IPropertyGetterOnlySetupParallelCallbackBuilder<T> InParallel();
    }
    public interface IPropertyGetterOnlySetupCallbackWhenBuilder<T> : Mockolate.Setup.IPropertyGetterOnlySetup<T>
    {
        Mockolate.Setup.IPropertyGetterOnlySetupCallbackWhenBuilder<T> For(int times);
        Mockolate.Setup.IPropertyGetterOnlySetup<T> Only(int times);
    }
    public interface IPropertyGetterOnlySetupParallelCallbackBuilder<T> : Mockolate.Setup.IPropertyGetterOnlySetup<T>, Mockolate.Setup.IPropertyGetterOnlySetupCallbackWhenBuilder<T>
    {
        Mockolate.Setup.IPropertyGetterOnlySetupCallbackWhenBuilder<T> When(System.Func<int, bool> predicate);
    }
    public interface IPropertyGetterOnlySetupReturnBuilder<T> : Mockolate.Setup.IPropertyGetterOnlySetup<T>, Mockolate.Setup.IPropertyGetterOnlySetupReturnWhenBuilder<T>
    {
        Mockolate.Setup.IPropertyGetterOnlySetupReturnWhenBuilder<T> When(System.Func<int, bool> predicate);
    }
    public interface IPropertyGetterOnlySetupReturnWhenBuilder<T> : Mockolate.Setup.IPropertyGetterOnlySetup<T>
    {
        Mockolate.Setup.IPropertyGetterOnlySetupReturnWhenBuilder<T> For(int times);
        Mockolate.Setup.IPropertyGetterOnlySetup<T> Only(int times);
    }
    public interface IPropertyGetterSetup<T>
    {
        Mockolate.Setup.IPropertyGetterSetupCallbackBuilder<T> Do(System.Action callback);
        Mockolate.Setup.IPropertyGetterSetupCallbackBuilder<T> Do(System.Action<T> callback);
        Mockolate.Setup.IPropertyGetterSetupCallbackBuilder<T> Do(System.Action<int, T> callback);
        Mockolate.Setup.IPropertyGetterSetupParallelCallbackBuilder<T> TransitionTo(string scenario);
    }
    public interface IPropertyGetterSetupCallbackBuilder<T> : Mockolate.Setup.IPropertyGetterSetupCallbackWhenBuilder<T>, Mockolate.Setup.IPropertyGetterSetupParallelCallbackBuilder<T>, Mockolate.Setup.IPropertySetup<T>
    {
        Mockolate.Setup.IPropertyGetterSetupParallelCallbackBuilder<T> InParallel();
    }
    public interface IPropertyGetterSetupCallbackWhenBuilder<T> : Mockolate.Setup.IPropertySetup<T>
    {
        Mockolate.Setup.IPropertyGetterSetupCallbackWhenBuilder<T> For(int times);
        Mockolate.Setup.IPropertySetup<T> Only(int times);
    }
    public interface IPropertyGetterSetupParallelCallbackBuilder<T> : Mockolate.Setup.IPropertyGetterSetupCallbackWhenBuilder<T>, Mockolate.Setup.IPropertySetup<T>
    {
        Mockolate.Setup.IPropertyGetterSetupCallbackWhenBuilder<T> When(System.Func<int, bool> predicate);
    }
    public interface IPropertySetterOnlySetterSetup<T>
    {
        Mockolate.Setup.IPropertySetterOnlySetupCallbackBuilder<T> Do(System.Action callback);
        Mockolate.Setup.IPropertySetterOnlySetupCallbackBuilder<T> Do(System.Action<T> callback);
        Mockolate.Setup.IPropertySetterOnlySetupCallbackBuilder<T> Do(System.Action<int, T> callback);
        Mockolate.Setup.IPropertySetterOnlySetupParallelCallbackBuilder<T> TransitionTo(string scenario);
    }
    public interface IPropertySetterOnlySetup<T>
    {
        Mockolate.Setup.IPropertySetterOnlySetterSetup<T> OnSet { get; }
        Mockolate.Setup.IPropertySetterOnlySetup<T> Register();
        Mockolate.Setup.IPropertySetterOnlySetup<T> SkippingBaseClass(bool skipBaseClass = true);
    }
    public interface IPropertySetterOnlySetupCallbackBuilder<T> : Mockolate.Setup.IPropertySetterOnlySetup<T>, Mockolate.Setup.IPropertySetterOnlySetupCallbackWhenBuilder<T>, Mockolate.Setup.IPropertySetterOnlySetupParallelCallbackBuilder<T>
    {
        Mockolate.Setup.IPropertySetterOnlySetupParallelCallbackBuilder<T> InParallel();
    }
    public interface IPropertySetterOnlySetupCallbackWhenBuilder<T> : Mockolate.Setup.IPropertySetterOnlySetup<T>
    {
        Mockolate.Setup.IPropertySetterOnlySetupCallbackWhenBuilder<T> For(int times);
        Mockolate.Setup.IPropertySetterOnlySetup<T> Only(int times);
    }
    public interface IPropertySetterOnlySetupParallelCallbackBuilder<T> : Mockolate.Setup.IPropertySetterOnlySetup<T>, Mockolate.Setup.IPropertySetterOnlySetupCallbackWhenBuilder<T>
    {
        Mockolate.Setup.IPropertySetterOnlySetupCallbackWhenBuilder<T> When(System.Func<int, bool> predicate);
    }
    public interface IPropertySetterSetup<T>
    {
        Mockolate.Setup.IPropertySetterSetupCallbackBuilder<T> Do(System.Action callback);
        Mockolate.Setup.IPropertySetterSetupCallbackBuilder<T> Do(System.Action<T> callback);
        Mockolate.Setup.IPropertySetterSetupCallbackBuilder<T> Do(System.Action<int, T> callback);
        Mockolate.Setup.IPropertySetterSetupParallelCallbackBuilder<T> TransitionTo(string scenario);
    }
    public interface IPropertySetterSetupCallbackBuilder<T> : Mockolate.Setup.IPropertySetterSetupCallbackWhenBuilder<T>, Mockolate.Setup.IPropertySetterSetupParallelCallbackBuilder<T>, Mockolate.Setup.IPropertySetup<T>
    {
        Mockolate.Setup.IPropertySetterSetupParallelCallbackBuilder<T> InParallel();
    }
    public interface IPropertySetterSetupCallbackWhenBuilder<T> : Mockolate.Setup.IPropertySetup<T>
    {
        Mockolate.Setup.IPropertySetterSetupCallbackWhenBuilder<T> For(int times);
        Mockolate.Setup.IPropertySetup<T> Only(int times);
    }
    public interface IPropertySetterSetupParallelCallbackBuilder<T> : Mockolate.Setup.IPropertySetterSetupCallbackWhenBuilder<T>, Mockolate.Setup.IPropertySetup<T>
    {
        Mockolate.Setup.IPropertySetterSetupCallbackWhenBuilder<T> When(System.Func<int, bool> predicate);
    }
    public interface IPropertySetup<T>
    {
        Mockolate.Setup.IPropertyGetterSetup<T> OnGet { get; }
        Mockolate.Setup.IPropertySetterSetup<T> OnSet { get; }
        Mockolate.Setup.IPropertySetup<T> InitializeWith(T value);
        Mockolate.Setup.IPropertySetup<T> Register();
        Mockolate.Setup.IPropertySetupReturnBuilder<T> Returns(System.Func<T, T> callback);
        Mockolate.Setup.IPropertySetupReturnBuilder<T> Returns(System.Func<T> callback);
        Mockolate.Setup.IPropertySetupReturnBuilder<T> Returns(T returnValue);
        Mockolate.Setup.IPropertySetup<T> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IPropertySetupReturnBuilder<T> Throws(System.Exception exception);
        Mockolate.Setup.IPropertySetupReturnBuilder<T> Throws(System.Func<System.Exception> callback);
        Mockolate.Setup.IPropertySetupReturnBuilder<T> Throws(System.Func<T, System.Exception> callback);
        Mockolate.Setup.IPropertySetupReturnBuilder<T> Throws<TException>() where TException : System.Exception, new();
    }
    public interface IPropertySetupReturnBuilder<T> : Mockolate.Setup.IPropertySetup<T>, Mockolate.Setup.IPropertySetupReturnWhenBuilder<T>
    {
        Mockolate.Setup.IPropertySetupReturnWhenBuilder<T> When(System.Func<int, bool> predicate);
    }
    public interface IPropertySetupReturnWhenBuilder<T> : Mockolate.Setup.IPropertySetup<T>
    {
        Mockolate.Setup.IPropertySetupReturnWhenBuilder<T> For(int times);
        Mockolate.Setup.IPropertySetup<T> Only(int times);
    }
    public interface IRefStructIndexerGetterSetup<TValue, T> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup where T : allows ref struct
    {
        Mockolate.Setup.IRefStructIndexerGetterSetup<TValue, T> Returns(System.Func<TValue> returnFactory);
        Mockolate.Setup.IRefStructIndexerGetterSetup<TValue, T> Returns(TValue returnValue);
        Mockolate.Setup.IRefStructIndexerGetterSetup<TValue, T> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IRefStructIndexerGetterSetup<TValue, T> Throws(System.Exception exception);
        Mockolate.Setup.IRefStructIndexerGetterSetup<TValue, T> Throws(System.Func<System.Exception> exceptionFactory);
        Mockolate.Setup.IRefStructIndexerGetterSetup<TValue, T> Throws<TException>() where TException : System.Exception, new();
    }
    public interface IRefStructIndexerGetterSetup<TValue, T1, T2> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup where T1 : allows ref struct where T2 : allows ref struct
    {
        Mockolate.Setup.IRefStructIndexerGetterSetup<TValue, T1, T2> Returns(System.Func<TValue> returnFactory);
        Mockolate.Setup.IRefStructIndexerGetterSetup<TValue, T1, T2> Returns(TValue returnValue);
        Mockolate.Setup.IRefStructIndexerGetterSetup<TValue, T1, T2> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IRefStructIndexerGetterSetup<TValue, T1, T2> Throws(System.Exception exception);
        Mockolate.Setup.IRefStructIndexerGetterSetup<TValue, T1, T2> Throws(System.Func<System.Exception> exceptionFactory);
        Mockolate.Setup.IRefStructIndexerGetterSetup<TValue, T1, T2> Throws<TException>() where TException : System.Exception, new();
    }
    public interface IRefStructIndexerGetterSetup<TValue, T1, T2, T3> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup where T1 : allows ref struct where T2 : allows ref struct where T3 : allows ref struct
    {
        Mockolate.Setup.IRefStructIndexerGetterSetup<TValue, T1, T2, T3> Returns(System.Func<TValue> returnFactory);
        Mockolate.Setup.IRefStructIndexerGetterSetup<TValue, T1, T2, T3> Returns(TValue returnValue);
        Mockolate.Setup.IRefStructIndexerGetterSetup<TValue, T1, T2, T3> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IRefStructIndexerGetterSetup<TValue, T1, T2, T3> Throws(System.Exception exception);
        Mockolate.Setup.IRefStructIndexerGetterSetup<TValue, T1, T2, T3> Throws(System.Func<System.Exception> exceptionFactory);
        Mockolate.Setup.IRefStructIndexerGetterSetup<TValue, T1, T2, T3> Throws<TException>() where TException : System.Exception, new();
    }
    public interface IRefStructIndexerGetterSetup<TValue, T1, T2, T3, T4> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup where T1 : allows ref struct where T2 : allows ref struct where T3 : allows ref struct where T4 : allows ref struct
    {
        Mockolate.Setup.IRefStructIndexerGetterSetup<TValue, T1, T2, T3, T4> Returns(System.Func<TValue> returnFactory);
        Mockolate.Setup.IRefStructIndexerGetterSetup<TValue, T1, T2, T3, T4> Returns(TValue returnValue);
        Mockolate.Setup.IRefStructIndexerGetterSetup<TValue, T1, T2, T3, T4> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IRefStructIndexerGetterSetup<TValue, T1, T2, T3, T4> Throws(System.Exception exception);
        Mockolate.Setup.IRefStructIndexerGetterSetup<TValue, T1, T2, T3, T4> Throws(System.Func<System.Exception> exceptionFactory);
        Mockolate.Setup.IRefStructIndexerGetterSetup<TValue, T1, T2, T3, T4> Throws<TException>() where TException : System.Exception, new();
    }
    public interface IRefStructIndexerSetterSetup<TValue, T> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup where T : allows ref struct
    {
        Mockolate.Setup.IRefStructIndexerSetterSetup<TValue, T> OnSet(System.Action<TValue> callback);
        Mockolate.Setup.IRefStructIndexerSetterSetup<TValue, T> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IRefStructIndexerSetterSetup<TValue, T> Throws(System.Exception exception);
        Mockolate.Setup.IRefStructIndexerSetterSetup<TValue, T> Throws(System.Func<System.Exception> exceptionFactory);
        Mockolate.Setup.IRefStructIndexerSetterSetup<TValue, T> Throws<TException>() where TException : System.Exception, new();
    }
    public interface IRefStructIndexerSetterSetup<TValue, T1, T2> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup where T1 : allows ref struct where T2 : allows ref struct
    {
        Mockolate.Setup.IRefStructIndexerSetterSetup<TValue, T1, T2> OnSet(System.Action<TValue> callback);
        Mockolate.Setup.IRefStructIndexerSetterSetup<TValue, T1, T2> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IRefStructIndexerSetterSetup<TValue, T1, T2> Throws(System.Exception exception);
        Mockolate.Setup.IRefStructIndexerSetterSetup<TValue, T1, T2> Throws(System.Func<System.Exception> exceptionFactory);
        Mockolate.Setup.IRefStructIndexerSetterSetup<TValue, T1, T2> Throws<TException>() where TException : System.Exception, new();
    }
    public interface IRefStructIndexerSetterSetup<TValue, T1, T2, T3> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup where T1 : allows ref struct where T2 : allows ref struct where T3 : allows ref struct
    {
        Mockolate.Setup.IRefStructIndexerSetterSetup<TValue, T1, T2, T3> OnSet(System.Action<TValue> callback);
        Mockolate.Setup.IRefStructIndexerSetterSetup<TValue, T1, T2, T3> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IRefStructIndexerSetterSetup<TValue, T1, T2, T3> Throws(System.Exception exception);
        Mockolate.Setup.IRefStructIndexerSetterSetup<TValue, T1, T2, T3> Throws(System.Func<System.Exception> exceptionFactory);
        Mockolate.Setup.IRefStructIndexerSetterSetup<TValue, T1, T2, T3> Throws<TException>() where TException : System.Exception, new();
    }
    public interface IRefStructIndexerSetterSetup<TValue, T1, T2, T3, T4> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup where T1 : allows ref struct where T2 : allows ref struct where T3 : allows ref struct where T4 : allows ref struct
    {
        Mockolate.Setup.IRefStructIndexerSetterSetup<TValue, T1, T2, T3, T4> OnSet(System.Action<TValue> callback);
        Mockolate.Setup.IRefStructIndexerSetterSetup<TValue, T1, T2, T3, T4> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IRefStructIndexerSetterSetup<TValue, T1, T2, T3, T4> Throws(System.Exception exception);
        Mockolate.Setup.IRefStructIndexerSetterSetup<TValue, T1, T2, T3, T4> Throws(System.Func<System.Exception> exceptionFactory);
        Mockolate.Setup.IRefStructIndexerSetterSetup<TValue, T1, T2, T3, T4> Throws<TException>() where TException : System.Exception, new();
    }
    public interface IRefStructIndexerSetup<TValue, T> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup where T : allows ref struct
    {
        Mockolate.Setup.IRefStructIndexerSetup<TValue, T> OnSet(System.Action<TValue> callback);
        Mockolate.Setup.IRefStructIndexerSetup<TValue, T> Returns(System.Func<TValue> returnFactory);
        Mockolate.Setup.IRefStructIndexerSetup<TValue, T> Returns(TValue returnValue);
        Mockolate.Setup.IRefStructIndexerSetup<TValue, T> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IRefStructIndexerSetup<TValue, T> Throws(System.Exception exception);
        Mockolate.Setup.IRefStructIndexerSetup<TValue, T> Throws(System.Func<System.Exception> exceptionFactory);
        Mockolate.Setup.IRefStructIndexerSetup<TValue, T> Throws<TException>() where TException : System.Exception, new();
    }
    public interface IRefStructIndexerSetup<TValue, T1, T2> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup where T1 : allows ref struct where T2 : allows ref struct
    {
        Mockolate.Setup.IRefStructIndexerSetup<TValue, T1, T2> OnSet(System.Action<TValue> callback);
        Mockolate.Setup.IRefStructIndexerSetup<TValue, T1, T2> Returns(System.Func<TValue> returnFactory);
        Mockolate.Setup.IRefStructIndexerSetup<TValue, T1, T2> Returns(TValue returnValue);
        Mockolate.Setup.IRefStructIndexerSetup<TValue, T1, T2> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IRefStructIndexerSetup<TValue, T1, T2> Throws(System.Exception exception);
        Mockolate.Setup.IRefStructIndexerSetup<TValue, T1, T2> Throws(System.Func<System.Exception> exceptionFactory);
        Mockolate.Setup.IRefStructIndexerSetup<TValue, T1, T2> Throws<TException>() where TException : System.Exception, new();
    }
    public interface IRefStructIndexerSetup<TValue, T1, T2, T3> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup where T1 : allows ref struct where T2 : allows ref struct where T3 : allows ref struct
    {
        Mockolate.Setup.IRefStructIndexerSetup<TValue, T1, T2, T3> OnSet(System.Action<TValue> callback);
        Mockolate.Setup.IRefStructIndexerSetup<TValue, T1, T2, T3> Returns(System.Func<TValue> returnFactory);
        Mockolate.Setup.IRefStructIndexerSetup<TValue, T1, T2, T3> Returns(TValue returnValue);
        Mockolate.Setup.IRefStructIndexerSetup<TValue, T1, T2, T3> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IRefStructIndexerSetup<TValue, T1, T2, T3> Throws(System.Exception exception);
        Mockolate.Setup.IRefStructIndexerSetup<TValue, T1, T2, T3> Throws(System.Func<System.Exception> exceptionFactory);
        Mockolate.Setup.IRefStructIndexerSetup<TValue, T1, T2, T3> Throws<TException>() where TException : System.Exception, new();
    }
    public interface IRefStructIndexerSetup<TValue, T1, T2, T3, T4> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup where T1 : allows ref struct where T2 : allows ref struct where T3 : allows ref struct where T4 : allows ref struct
    {
        Mockolate.Setup.IRefStructIndexerSetup<TValue, T1, T2, T3, T4> OnSet(System.Action<TValue> callback);
        Mockolate.Setup.IRefStructIndexerSetup<TValue, T1, T2, T3, T4> Returns(System.Func<TValue> returnFactory);
        Mockolate.Setup.IRefStructIndexerSetup<TValue, T1, T2, T3, T4> Returns(TValue returnValue);
        Mockolate.Setup.IRefStructIndexerSetup<TValue, T1, T2, T3, T4> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IRefStructIndexerSetup<TValue, T1, T2, T3, T4> Throws(System.Exception exception);
        Mockolate.Setup.IRefStructIndexerSetup<TValue, T1, T2, T3, T4> Throws(System.Func<System.Exception> exceptionFactory);
        Mockolate.Setup.IRefStructIndexerSetup<TValue, T1, T2, T3, T4> Throws<TException>() where TException : System.Exception, new();
    }
    public interface IRefStructReturnMethodSetup<TReturn, T> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup where T : allows ref struct
    {
        Mockolate.Setup.IRefStructReturnMethodSetup<TReturn, T> Returns(System.Func<TReturn> returnFactory);
        Mockolate.Setup.IRefStructReturnMethodSetup<TReturn, T> Returns(TReturn returnValue);
        Mockolate.Setup.IRefStructReturnMethodSetup<TReturn, T> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IRefStructReturnMethodSetup<TReturn, T> Throws(System.Exception exception);
        Mockolate.Setup.IRefStructReturnMethodSetup<TReturn, T> Throws(System.Func<System.Exception> exceptionFactory);
        Mockolate.Setup.IRefStructReturnMethodSetup<TReturn, T> Throws<TException>() where TException : System.Exception, new();
    }
    public interface IRefStructReturnMethodSetup<TReturn, T1, T2> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup where T1 : allows ref struct where T2 : allows ref struct
    {
        Mockolate.Setup.IRefStructReturnMethodSetup<TReturn, T1, T2> Returns(System.Func<TReturn> returnFactory);
        Mockolate.Setup.IRefStructReturnMethodSetup<TReturn, T1, T2> Returns(TReturn returnValue);
        Mockolate.Setup.IRefStructReturnMethodSetup<TReturn, T1, T2> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IRefStructReturnMethodSetup<TReturn, T1, T2> Throws(System.Exception exception);
        Mockolate.Setup.IRefStructReturnMethodSetup<TReturn, T1, T2> Throws(System.Func<System.Exception> exceptionFactory);
        Mockolate.Setup.IRefStructReturnMethodSetup<TReturn, T1, T2> Throws<TException>() where TException : System.Exception, new();
    }
    public interface IRefStructReturnMethodSetup<TReturn, T1, T2, T3> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup where T1 : allows ref struct where T2 : allows ref struct where T3 : allows ref struct
    {
        Mockolate.Setup.IRefStructReturnMethodSetup<TReturn, T1, T2, T3> Returns(System.Func<TReturn> returnFactory);
        Mockolate.Setup.IRefStructReturnMethodSetup<TReturn, T1, T2, T3> Returns(TReturn returnValue);
        Mockolate.Setup.IRefStructReturnMethodSetup<TReturn, T1, T2, T3> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IRefStructReturnMethodSetup<TReturn, T1, T2, T3> Throws(System.Exception exception);
        Mockolate.Setup.IRefStructReturnMethodSetup<TReturn, T1, T2, T3> Throws(System.Func<System.Exception> exceptionFactory);
        Mockolate.Setup.IRefStructReturnMethodSetup<TReturn, T1, T2, T3> Throws<TException>() where TException : System.Exception, new();
    }
    public interface IRefStructReturnMethodSetup<TReturn, T1, T2, T3, T4> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup where T1 : allows ref struct where T2 : allows ref struct where T3 : allows ref struct where T4 : allows ref struct
    {
        Mockolate.Setup.IRefStructReturnMethodSetup<TReturn, T1, T2, T3, T4> Returns(System.Func<TReturn> returnFactory);
        Mockolate.Setup.IRefStructReturnMethodSetup<TReturn, T1, T2, T3, T4> Returns(TReturn returnValue);
        Mockolate.Setup.IRefStructReturnMethodSetup<TReturn, T1, T2, T3, T4> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IRefStructReturnMethodSetup<TReturn, T1, T2, T3, T4> Throws(System.Exception exception);
        Mockolate.Setup.IRefStructReturnMethodSetup<TReturn, T1, T2, T3, T4> Throws(System.Func<System.Exception> exceptionFactory);
        Mockolate.Setup.IRefStructReturnMethodSetup<TReturn, T1, T2, T3, T4> Throws<TException>() where TException : System.Exception, new();
    }
    public interface IRefStructVoidMethodSetup<T> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup where T : allows ref struct
    {
        Mockolate.Setup.IRefStructVoidMethodSetup<T> DoesNotThrow();
        Mockolate.Setup.IRefStructVoidMethodSetup<T> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IRefStructVoidMethodSetup<T> Throws(System.Exception exception);
        Mockolate.Setup.IRefStructVoidMethodSetup<T> Throws(System.Func<System.Exception> exceptionFactory);
        Mockolate.Setup.IRefStructVoidMethodSetup<T> Throws<TException>() where TException : System.Exception, new();
    }
    public interface IRefStructVoidMethodSetup<T1, T2> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup where T1 : allows ref struct where T2 : allows ref struct
    {
        Mockolate.Setup.IRefStructVoidMethodSetup<T1, T2> DoesNotThrow();
        Mockolate.Setup.IRefStructVoidMethodSetup<T1, T2> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IRefStructVoidMethodSetup<T1, T2> Throws(System.Exception exception);
        Mockolate.Setup.IRefStructVoidMethodSetup<T1, T2> Throws(System.Func<System.Exception> exceptionFactory);
        Mockolate.Setup.IRefStructVoidMethodSetup<T1, T2> Throws<TException>() where TException : System.Exception, new();
    }
    public interface IRefStructVoidMethodSetup<T1, T2, T3> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup where T1 : allows ref struct where T2 : allows ref struct where T3 : allows ref struct
    {
        Mockolate.Setup.IRefStructVoidMethodSetup<T1, T2, T3> DoesNotThrow();
        Mockolate.Setup.IRefStructVoidMethodSetup<T1, T2, T3> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IRefStructVoidMethodSetup<T1, T2, T3> Throws(System.Exception exception);
        Mockolate.Setup.IRefStructVoidMethodSetup<T1, T2, T3> Throws(System.Func<System.Exception> exceptionFactory);
        Mockolate.Setup.IRefStructVoidMethodSetup<T1, T2, T3> Throws<TException>() where TException : System.Exception, new();
    }
    public interface IRefStructVoidMethodSetup<T1, T2, T3, T4> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup where T1 : allows ref struct where T2 : allows ref struct where T3 : allows ref struct where T4 : allows ref struct
    {
        Mockolate.Setup.IRefStructVoidMethodSetup<T1, T2, T3, T4> DoesNotThrow();
        Mockolate.Setup.IRefStructVoidMethodSetup<T1, T2, T3, T4> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IRefStructVoidMethodSetup<T1, T2, T3, T4> Throws(System.Exception exception);
        Mockolate.Setup.IRefStructVoidMethodSetup<T1, T2, T3, T4> Throws(System.Func<System.Exception> exceptionFactory);
        Mockolate.Setup.IRefStructVoidMethodSetup<T1, T2, T3, T4> Throws<TException>() where TException : System.Exception, new();
    }
    public interface IReturnMethodSetup<in TReturn> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetupCallbackBuilder<in TReturn> Do(System.Action callback);
        Mockolate.Setup.IReturnMethodSetupCallbackBuilder<in TReturn> Do(System.Action<int> callback);
        Mockolate.Setup.IReturnMethodSetupReturnBuilder<in TReturn> Returns(System.Func<in TReturn> callback);
        Mockolate.Setup.IReturnMethodSetupReturnBuilder<in TReturn> Returns(TReturn returnValue);
        Mockolate.Setup.IReturnMethodSetup<in TReturn> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IReturnMethodSetupReturnBuilder<in TReturn> Throws(System.Exception exception);
        Mockolate.Setup.IReturnMethodSetupReturnBuilder<in TReturn> Throws(System.Func<System.Exception> callback);
        Mockolate.Setup.IReturnMethodSetupReturnBuilder<in TReturn> Throws<TException>() where TException : System.Exception, new();
        Mockolate.Setup.IReturnMethodSetupParallelCallbackBuilder<in TReturn> TransitionTo(string scenario);
    }
    public interface IReturnMethodSetup<in TReturn, out T1> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetupCallbackBuilder<in TReturn, out T1> Do(System.Action callback);
        Mockolate.Setup.IReturnMethodSetupReturnBuilder<in TReturn, out T1> Returns(System.Func<in TReturn> callback);
        Mockolate.Setup.IReturnMethodSetupReturnBuilder<in TReturn, out T1> Returns(TReturn returnValue);
        Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IReturnMethodSetupReturnBuilder<in TReturn, out T1> Throws(System.Exception exception);
        Mockolate.Setup.IReturnMethodSetupReturnBuilder<in TReturn, out T1> Throws(System.Func<System.Exception> callback);
        Mockolate.Setup.IReturnMethodSetupReturnBuilder<in TReturn, out T1> Throws<TException>() where TException : System.Exception, new();
        Mockolate.Setup.IReturnMethodSetupParallelCallbackBuilder<in TReturn, out T1> TransitionTo(string scenario);
    }
    public interface IReturnMethodSetup<in TReturn, out T1, out T2> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetupCallbackBuilder<in TReturn, out T1, out T2> Do(System.Action callback);
        Mockolate.Setup.IReturnMethodSetupReturnBuilder<in TReturn, out T1, out T2> Returns(System.Func<in TReturn> callback);
        Mockolate.Setup.IReturnMethodSetupReturnBuilder<in TReturn, out T1, out T2> Returns(TReturn returnValue);
        Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1, out T2> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IReturnMethodSetupReturnBuilder<in TReturn, out T1, out T2> Throws(System.Exception exception);
        Mockolate.Setup.IReturnMethodSetupReturnBuilder<in TReturn, out T1, out T2> Throws(System.Func<System.Exception> callback);
        Mockolate.Setup.IReturnMethodSetupReturnBuilder<in TReturn, out T1, out T2> Throws<TException>() where TException : System.Exception, new();
        Mockolate.Setup.IReturnMethodSetupParallelCallbackBuilder<in TReturn, out T1, out T2> TransitionTo(string scenario);
    }
    public interface IReturnMethodSetup<in TReturn, out T1, out T2, out T3> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetupCallbackBuilder<in TReturn, out T1, out T2, out T3> Do(System.Action callback);
        Mockolate.Setup.IReturnMethodSetupReturnBuilder<in TReturn, out T1, out T2, out T3> Returns(System.Func<in TReturn> callback);
        Mockolate.Setup.IReturnMethodSetupReturnBuilder<in TReturn, out T1, out T2, out T3> Returns(TReturn returnValue);
        Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1, out T2, out T3> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IReturnMethodSetupReturnBuilder<in TReturn, out T1, out T2, out T3> Throws(System.Exception exception);
        Mockolate.Setup.IReturnMethodSetupReturnBuilder<in TReturn, out T1, out T2, out T3> Throws(System.Func<System.Exception> callback);
        Mockolate.Setup.IReturnMethodSetupReturnBuilder<in TReturn, out T1, out T2, out T3> Throws<TException>() where TException : System.Exception, new();
        Mockolate.Setup.IReturnMethodSetupParallelCallbackBuilder<in TReturn, out T1, out T2, out T3> TransitionTo(string scenario);
    }
    public interface IReturnMethodSetup<in TReturn, out T1, out T2, out T3, out T4> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetupCallbackBuilder<in TReturn, out T1, out T2, out T3, out T4> Do(System.Action callback);
        Mockolate.Setup.IReturnMethodSetupReturnBuilder<in TReturn, out T1, out T2, out T3, out T4> Returns(System.Func<in TReturn> callback);
        Mockolate.Setup.IReturnMethodSetupReturnBuilder<in TReturn, out T1, out T2, out T3, out T4> Returns(TReturn returnValue);
        Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1, out T2, out T3, out T4> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IReturnMethodSetupReturnBuilder<in TReturn, out T1, out T2, out T3, out T4> Throws(System.Exception exception);
        Mockolate.Setup.IReturnMethodSetupReturnBuilder<in TReturn, out T1, out T2, out T3, out T4> Throws(System.Func<System.Exception> callback);
        Mockolate.Setup.IReturnMethodSetupReturnBuilder<in TReturn, out T1, out T2, out T3, out T4> Throws<TException>() where TException : System.Exception, new();
        Mockolate.Setup.IReturnMethodSetupParallelCallbackBuilder<in TReturn, out T1, out T2, out T3, out T4> TransitionTo(string scenario);
    }
    public interface IReturnMethodSetupCallbackBuilder<in TReturn> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<in TReturn>, Mockolate.Setup.IReturnMethodSetupCallbackWhenBuilder<in TReturn>, Mockolate.Setup.IReturnMethodSetupParallelCallbackBuilder<in TReturn>, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetupParallelCallbackBuilder<in TReturn> InParallel();
    }
    public interface IReturnMethodSetupCallbackBuilder<in TReturn, out T1> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1>, Mockolate.Setup.IReturnMethodSetupCallbackWhenBuilder<in TReturn, out T1>, Mockolate.Setup.IReturnMethodSetupParallelCallbackBuilder<in TReturn, out T1>, Mockolate.Setup.IReturnMethodSetupWithCallback<in TReturn, out T1>, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetupParallelCallbackBuilder<in TReturn, out T1> InParallel();
    }
    public interface IReturnMethodSetupCallbackBuilder<in TReturn, out T1, out T2> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1, out T2>, Mockolate.Setup.IReturnMethodSetupCallbackWhenBuilder<in TReturn, out T1, out T2>, Mockolate.Setup.IReturnMethodSetupParallelCallbackBuilder<in TReturn, out T1, out T2>, Mockolate.Setup.IReturnMethodSetupWithCallback<in TReturn, out T1, out T2>, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetupParallelCallbackBuilder<in TReturn, out T1, out T2> InParallel();
    }
    public interface IReturnMethodSetupCallbackBuilder<in TReturn, out T1, out T2, out T3> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1, out T2, out T3>, Mockolate.Setup.IReturnMethodSetupCallbackWhenBuilder<in TReturn, out T1, out T2, out T3>, Mockolate.Setup.IReturnMethodSetupParallelCallbackBuilder<in TReturn, out T1, out T2, out T3>, Mockolate.Setup.IReturnMethodSetupWithCallback<in TReturn, out T1, out T2, out T3>, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetupParallelCallbackBuilder<in TReturn, out T1, out T2, out T3> InParallel();
    }
    public interface IReturnMethodSetupCallbackBuilder<in TReturn, out T1, out T2, out T3, out T4> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1, out T2, out T3, out T4>, Mockolate.Setup.IReturnMethodSetupCallbackWhenBuilder<in TReturn, out T1, out T2, out T3, out T4>, Mockolate.Setup.IReturnMethodSetupParallelCallbackBuilder<in TReturn, out T1, out T2, out T3, out T4>, Mockolate.Setup.IReturnMethodSetupWithCallback<in TReturn, out T1, out T2, out T3, out T4>, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetupParallelCallbackBuilder<in TReturn, out T1, out T2, out T3, out T4> InParallel();
    }
    public interface IReturnMethodSetupCallbackWhenBuilder<in TReturn> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<in TReturn>, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetupCallbackWhenBuilder<in TReturn> For(int times);
        Mockolate.Setup.IReturnMethodSetup<in TReturn> Only(int times);
    }
    public interface IReturnMethodSetupCallbackWhenBuilder<in TReturn, out T1> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1>, Mockolate.Setup.IReturnMethodSetupWithCallback<in TReturn, out T1>, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetupCallbackWhenBuilder<in TReturn, out T1> For(int times);
        Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1> Only(int times);
    }
    public interface IReturnMethodSetupCallbackWhenBuilder<in TReturn, out T1, out T2> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1, out T2>, Mockolate.Setup.IReturnMethodSetupWithCallback<in TReturn, out T1, out T2>, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetupCallbackWhenBuilder<in TReturn, out T1, out T2> For(int times);
        Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1, out T2> Only(int times);
    }
    public interface IReturnMethodSetupCallbackWhenBuilder<in TReturn, out T1, out T2, out T3> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1, out T2, out T3>, Mockolate.Setup.IReturnMethodSetupWithCallback<in TReturn, out T1, out T2, out T3>, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetupCallbackWhenBuilder<in TReturn, out T1, out T2, out T3> For(int times);
        Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1, out T2, out T3> Only(int times);
    }
    public interface IReturnMethodSetupCallbackWhenBuilder<in TReturn, out T1, out T2, out T3, out T4> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1, out T2, out T3, out T4>, Mockolate.Setup.IReturnMethodSetupWithCallback<in TReturn, out T1, out T2, out T3, out T4>, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetupCallbackWhenBuilder<in TReturn, out T1, out T2, out T3, out T4> For(int times);
        Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1, out T2, out T3, out T4> Only(int times);
    }
    public interface IReturnMethodSetupParallelCallbackBuilder<in TReturn> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<in TReturn>, Mockolate.Setup.IReturnMethodSetupCallbackWhenBuilder<in TReturn>, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetupCallbackWhenBuilder<in TReturn> When(System.Func<int, bool> predicate);
    }
    public interface IReturnMethodSetupParallelCallbackBuilder<in TReturn, out T1> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1>, Mockolate.Setup.IReturnMethodSetupCallbackWhenBuilder<in TReturn, out T1>, Mockolate.Setup.IReturnMethodSetupWithCallback<in TReturn, out T1>, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetupCallbackWhenBuilder<in TReturn, out T1> When(System.Func<int, bool> predicate);
    }
    public interface IReturnMethodSetupParallelCallbackBuilder<in TReturn, out T1, out T2> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1, out T2>, Mockolate.Setup.IReturnMethodSetupCallbackWhenBuilder<in TReturn, out T1, out T2>, Mockolate.Setup.IReturnMethodSetupWithCallback<in TReturn, out T1, out T2>, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetupCallbackWhenBuilder<in TReturn, out T1, out T2> When(System.Func<int, bool> predicate);
    }
    public interface IReturnMethodSetupParallelCallbackBuilder<in TReturn, out T1, out T2, out T3> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1, out T2, out T3>, Mockolate.Setup.IReturnMethodSetupCallbackWhenBuilder<in TReturn, out T1, out T2, out T3>, Mockolate.Setup.IReturnMethodSetupWithCallback<in TReturn, out T1, out T2, out T3>, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetupCallbackWhenBuilder<in TReturn, out T1, out T2, out T3> When(System.Func<int, bool> predicate);
    }
    public interface IReturnMethodSetupParallelCallbackBuilder<in TReturn, out T1, out T2, out T3, out T4> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1, out T2, out T3, out T4>, Mockolate.Setup.IReturnMethodSetupCallbackWhenBuilder<in TReturn, out T1, out T2, out T3, out T4>, Mockolate.Setup.IReturnMethodSetupWithCallback<in TReturn, out T1, out T2, out T3, out T4>, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetupCallbackWhenBuilder<in TReturn, out T1, out T2, out T3, out T4> When(System.Func<int, bool> predicate);
    }
    public interface IReturnMethodSetupParameterIgnorer<in TReturn, out T1> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1>, Mockolate.Setup.IReturnMethodSetupWithCallback<in TReturn, out T1>, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1> AnyParameters();
    }
    public interface IReturnMethodSetupParameterIgnorer<in TReturn, out T1, out T2> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1, out T2>, Mockolate.Setup.IReturnMethodSetupWithCallback<in TReturn, out T1, out T2>, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1, out T2> AnyParameters();
    }
    public interface IReturnMethodSetupParameterIgnorer<in TReturn, out T1, out T2, out T3> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1, out T2, out T3>, Mockolate.Setup.IReturnMethodSetupWithCallback<in TReturn, out T1, out T2, out T3>, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1, out T2, out T3> AnyParameters();
    }
    public interface IReturnMethodSetupParameterIgnorer<in TReturn, out T1, out T2, out T3, out T4> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1, out T2, out T3, out T4>, Mockolate.Setup.IReturnMethodSetupWithCallback<in TReturn, out T1, out T2, out T3, out T4>, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1, out T2, out T3, out T4> AnyParameters();
    }
    public interface IReturnMethodSetupReturnBuilder<in TReturn> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<in TReturn>, Mockolate.Setup.IReturnMethodSetupReturnWhenBuilder<in TReturn>, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetupReturnWhenBuilder<in TReturn> When(System.Func<int, bool> predicate);
    }
    public interface IReturnMethodSetupReturnBuilder<in TReturn, out T1> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1>, Mockolate.Setup.IReturnMethodSetupReturnWhenBuilder<in TReturn, out T1>, Mockolate.Setup.IReturnMethodSetupWithCallback<in TReturn, out T1>, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetupReturnWhenBuilder<in TReturn, out T1> When(System.Func<int, bool> predicate);
    }
    public interface IReturnMethodSetupReturnBuilder<in TReturn, out T1, out T2> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1, out T2>, Mockolate.Setup.IReturnMethodSetupReturnWhenBuilder<in TReturn, out T1, out T2>, Mockolate.Setup.IReturnMethodSetupWithCallback<in TReturn, out T1, out T2>, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetupReturnWhenBuilder<in TReturn, out T1, out T2> When(System.Func<int, bool> predicate);
    }
    public interface IReturnMethodSetupReturnBuilder<in TReturn, out T1, out T2, out T3> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1, out T2, out T3>, Mockolate.Setup.IReturnMethodSetupReturnWhenBuilder<in TReturn, out T1, out T2, out T3>, Mockolate.Setup.IReturnMethodSetupWithCallback<in TReturn, out T1, out T2, out T3>, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetupReturnWhenBuilder<in TReturn, out T1, out T2, out T3> When(System.Func<int, bool> predicate);
    }
    public interface IReturnMethodSetupReturnBuilder<in TReturn, out T1, out T2, out T3, out T4> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1, out T2, out T3, out T4>, Mockolate.Setup.IReturnMethodSetupReturnWhenBuilder<in TReturn, out T1, out T2, out T3, out T4>, Mockolate.Setup.IReturnMethodSetupWithCallback<in TReturn, out T1, out T2, out T3, out T4>, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetupReturnWhenBuilder<in TReturn, out T1, out T2, out T3, out T4> When(System.Func<int, bool> predicate);
    }
    public interface IReturnMethodSetupReturnWhenBuilder<in TReturn> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<in TReturn>, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetupReturnWhenBuilder<in TReturn> For(int times);
        Mockolate.Setup.IReturnMethodSetup<in TReturn> Only(int times);
    }
    public interface IReturnMethodSetupReturnWhenBuilder<in TReturn, out T1> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1>, Mockolate.Setup.IReturnMethodSetupWithCallback<in TReturn, out T1>, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetupReturnWhenBuilder<in TReturn, out T1> For(int times);
        Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1> Only(int times);
    }
    public interface IReturnMethodSetupReturnWhenBuilder<in TReturn, out T1, out T2> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1, out T2>, Mockolate.Setup.IReturnMethodSetupWithCallback<in TReturn, out T1, out T2>, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetupReturnWhenBuilder<in TReturn, out T1, out T2> For(int times);
        Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1, out T2> Only(int times);
    }
    public interface IReturnMethodSetupReturnWhenBuilder<in TReturn, out T1, out T2, out T3> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1, out T2, out T3>, Mockolate.Setup.IReturnMethodSetupWithCallback<in TReturn, out T1, out T2, out T3>, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetupReturnWhenBuilder<in TReturn, out T1, out T2, out T3> For(int times);
        Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1, out T2, out T3> Only(int times);
    }
    public interface IReturnMethodSetupReturnWhenBuilder<in TReturn, out T1, out T2, out T3, out T4> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1, out T2, out T3, out T4>, Mockolate.Setup.IReturnMethodSetupWithCallback<in TReturn, out T1, out T2, out T3, out T4>, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetupReturnWhenBuilder<in TReturn, out T1, out T2, out T3, out T4> For(int times);
        Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1, out T2, out T3, out T4> Only(int times);
    }
    public interface IReturnMethodSetupWithCallback<in TReturn, out T1> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1>, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetupCallbackBuilder<in TReturn, out T1> Do(System.Action<int, out T1> callback);
        Mockolate.Setup.IReturnMethodSetupCallbackBuilder<in TReturn, out T1> Do(System.Action<out T1> callback);
        Mockolate.Setup.IReturnMethodSetupReturnBuilder<in TReturn, out T1> Returns(System.Func<out T1, in TReturn> callback);
        Mockolate.Setup.IReturnMethodSetupReturnBuilder<in TReturn, out T1> Throws(System.Func<out T1, System.Exception> callback);
    }
    public interface IReturnMethodSetupWithCallback<in TReturn, out T1, out T2> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1, out T2>, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetupCallbackBuilder<in TReturn, out T1, out T2> Do(System.Action<int, out T1, out T2> callback);
        Mockolate.Setup.IReturnMethodSetupCallbackBuilder<in TReturn, out T1, out T2> Do(System.Action<out T1, out T2> callback);
        Mockolate.Setup.IReturnMethodSetupReturnBuilder<in TReturn, out T1, out T2> Returns(System.Func<out T1, out T2, in TReturn> callback);
        Mockolate.Setup.IReturnMethodSetupReturnBuilder<in TReturn, out T1, out T2> Throws(System.Func<out T1, out T2, System.Exception> callback);
    }
    public interface IReturnMethodSetupWithCallback<in TReturn, out T1, out T2, out T3> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1, out T2, out T3>, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetupCallbackBuilder<in TReturn, out T1, out T2, out T3> Do(System.Action<int, out T1, out T2, out T3> callback);
        Mockolate.Setup.IReturnMethodSetupCallbackBuilder<in TReturn, out T1, out T2, out T3> Do(System.Action<out T1, out T2, out T3> callback);
        Mockolate.Setup.IReturnMethodSetupReturnBuilder<in TReturn, out T1, out T2, out T3> Returns(System.Func<out T1, out T2, out T3, in TReturn> callback);
        Mockolate.Setup.IReturnMethodSetupReturnBuilder<in TReturn, out T1, out T2, out T3> Throws(System.Func<out T1, out T2, out T3, System.Exception> callback);
    }
    public interface IReturnMethodSetupWithCallback<in TReturn, out T1, out T2, out T3, out T4> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<in TReturn, out T1, out T2, out T3, out T4>, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IReturnMethodSetupCallbackBuilder<in TReturn, out T1, out T2, out T3, out T4> Do(System.Action<int, out T1, out T2, out T3, out T4> callback);
        Mockolate.Setup.IReturnMethodSetupCallbackBuilder<in TReturn, out T1, out T2, out T3, out T4> Do(System.Action<out T1, out T2, out T3, out T4> callback);
        Mockolate.Setup.IReturnMethodSetupReturnBuilder<in TReturn, out T1, out T2, out T3, out T4> Returns(System.Func<out T1, out T2, out T3, out T4, in TReturn> callback);
        Mockolate.Setup.IReturnMethodSetupReturnBuilder<in TReturn, out T1, out T2, out T3, out T4> Throws(System.Func<out T1, out T2, out T3, out T4, System.Exception> callback);
    }
    public interface ISetup
    {
    }
    public interface IVerifiableMethodSetup
    {
        bool Matches(Mockolate.Interactions.IMethodInteraction interaction);
    }
    public interface IVoidMethodSetup : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IVoidMethodSetupCallbackBuilder Do(System.Action callback);
        Mockolate.Setup.IVoidMethodSetupCallbackBuilder Do(System.Action<int> callback);
        Mockolate.Setup.IVoidMethodSetup DoesNotThrow();
        Mockolate.Setup.IVoidMethodSetup SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IVoidMethodSetupReturnBuilder Throws(System.Exception exception);
        Mockolate.Setup.IVoidMethodSetupReturnBuilder Throws(System.Func<System.Exception> callback);
        Mockolate.Setup.IVoidMethodSetupReturnBuilder Throws<TException>() where TException : System.Exception, new();
        Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder TransitionTo(string scenario);
    }
    public interface IVoidMethodSetup<out T1> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IVoidMethodSetupCallbackBuilder<out T1> Do(System.Action callback);
        Mockolate.Setup.IVoidMethodSetup<out T1> DoesNotThrow();
        Mockolate.Setup.IVoidMethodSetup<out T1> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IVoidMethodSetupReturnBuilder<out T1> Throws(System.Exception exception);
        Mockolate.Setup.IVoidMethodSetupReturnBuilder<out T1> Throws(System.Func<System.Exception> callback);
        Mockolate.Setup.IVoidMethodSetupReturnBuilder<out T1> Throws<TException>() where TException : System.Exception, new();
        Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder<out T1> TransitionTo(string scenario);
    }
    public interface IVoidMethodSetup<out T1, out T2> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IVoidMethodSetupCallbackBuilder<out T1, out T2> Do(System.Action callback);
        Mockolate.Setup.IVoidMethodSetup<out T1, out T2> DoesNotThrow();
        Mockolate.Setup.IVoidMethodSetup<out T1, out T2> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IVoidMethodSetupReturnBuilder<out T1, out T2> Throws(System.Exception exception);
        Mockolate.Setup.IVoidMethodSetupReturnBuilder<out T1, out T2> Throws(System.Func<System.Exception> callback);
        Mockolate.Setup.IVoidMethodSetupReturnBuilder<out T1, out T2> Throws<TException>() where TException : System.Exception, new();
        Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder<out T1, out T2> TransitionTo(string scenario);
    }
    public interface IVoidMethodSetup<out T1, out T2, out T3> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IVoidMethodSetupCallbackBuilder<out T1, out T2, out T3> Do(System.Action callback);
        Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3> DoesNotThrow();
        Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IVoidMethodSetupReturnBuilder<out T1, out T2, out T3> Throws(System.Exception exception);
        Mockolate.Setup.IVoidMethodSetupReturnBuilder<out T1, out T2, out T3> Throws(System.Func<System.Exception> callback);
        Mockolate.Setup.IVoidMethodSetupReturnBuilder<out T1, out T2, out T3> Throws<TException>() where TException : System.Exception, new();
        Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder<out T1, out T2, out T3> TransitionTo(string scenario);
    }
    public interface IVoidMethodSetup<out T1, out T2, out T3, out T4> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup
    {
        Mockolate.Setup.IVoidMethodSetupCallbackBuilder<out T1, out T2, out T3, out T4> Do(System.Action callback);
        Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3, out T4> DoesNotThrow();
        Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3, out T4> SkippingBaseClass(bool skipBaseClass = true);
        Mockolate.Setup.IVoidMethodSetupReturnBuilder<out T1, out T2, out T3, out T4> Throws(System.Exception exception);
        Mockolate.Setup.IVoidMethodSetupReturnBuilder<out T1, out T2, out T3, out T4> Throws(System.Func<System.Exception> callback);
        Mockolate.Setup.IVoidMethodSetupReturnBuilder<out T1, out T2, out T3, out T4> Throws<TException>() where TException : System.Exception, new();
        Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder<out T1, out T2, out T3, out T4> TransitionTo(string scenario);
    }
    public interface IVoidMethodSetupCallbackBuilder : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder, Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder
    {
        Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder InParallel();
    }
    public interface IVoidMethodSetupCallbackBuilder<out T1> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1>, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<out T1>, Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder<out T1>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1>
    {
        Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder<out T1> InParallel();
    }
    public interface IVoidMethodSetupCallbackBuilder<out T1, out T2> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2>, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<out T1, out T2>, Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder<out T1, out T2>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2>
    {
        Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder<out T1, out T2> InParallel();
    }
    public interface IVoidMethodSetupCallbackBuilder<out T1, out T2, out T3> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3>, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<out T1, out T2, out T3>, Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder<out T1, out T2, out T3>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2, out T3>
    {
        Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder<out T1, out T2, out T3> InParallel();
    }
    public interface IVoidMethodSetupCallbackBuilder<out T1, out T2, out T3, out T4> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3, out T4>, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<out T1, out T2, out T3, out T4>, Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder<out T1, out T2, out T3, out T4>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder<out T1, out T2, out T3, out T4> InParallel();
    }
    public interface IVoidMethodSetupCallbackWhenBuilder : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup
    {
        Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder For(int times);
        Mockolate.Setup.IVoidMethodSetup Only(int times);
    }
    public interface IVoidMethodSetupCallbackWhenBuilder<out T1> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1>
    {
        Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<out T1> For(int times);
        Mockolate.Setup.IVoidMethodSetup<out T1> Only(int times);
    }
    public interface IVoidMethodSetupCallbackWhenBuilder<out T1, out T2> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2>
    {
        Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<out T1, out T2> For(int times);
        Mockolate.Setup.IVoidMethodSetup<out T1, out T2> Only(int times);
    }
    public interface IVoidMethodSetupCallbackWhenBuilder<out T1, out T2, out T3> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2, out T3>
    {
        Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<out T1, out T2, out T3> For(int times);
        Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3> Only(int times);
    }
    public interface IVoidMethodSetupCallbackWhenBuilder<out T1, out T2, out T3, out T4> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3, out T4>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<out T1, out T2, out T3, out T4> For(int times);
        Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3, out T4> Only(int times);
    }
    public interface IVoidMethodSetupParallelCallbackBuilder : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder
    {
        Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder When(System.Func<int, bool> predicate);
    }
    public interface IVoidMethodSetupParallelCallbackBuilder<out T1> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1>, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<out T1>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1>
    {
        Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<out T1> When(System.Func<int, bool> predicate);
    }
    public interface IVoidMethodSetupParallelCallbackBuilder<out T1, out T2> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2>, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<out T1, out T2>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2>
    {
        Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<out T1, out T2> When(System.Func<int, bool> predicate);
    }
    public interface IVoidMethodSetupParallelCallbackBuilder<out T1, out T2, out T3> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3>, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<out T1, out T2, out T3>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2, out T3>
    {
        Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<out T1, out T2, out T3> When(System.Func<int, bool> predicate);
    }
    public interface IVoidMethodSetupParallelCallbackBuilder<out T1, out T2, out T3, out T4> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3, out T4>, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<out T1, out T2, out T3, out T4>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<out T1, out T2, out T3, out T4> When(System.Func<int, bool> predicate);
    }
    public interface IVoidMethodSetupParameterIgnorer<out T1> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1>
    {
        Mockolate.Setup.IVoidMethodSetup<out T1> AnyParameters();
    }
    public interface IVoidMethodSetupParameterIgnorer<out T1, out T2> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2>
    {
        Mockolate.Setup.IVoidMethodSetup<out T1, out T2> AnyParameters();
    }
    public interface IVoidMethodSetupParameterIgnorer<out T1, out T2, out T3> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2, out T3>
    {
        Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3> AnyParameters();
    }
    public interface IVoidMethodSetupParameterIgnorer<out T1, out T2, out T3, out T4> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3, out T4>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3, out T4> AnyParameters();
    }
    public interface IVoidMethodSetupReturnBuilder : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup, Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder
    {
        Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder When(System.Func<int, bool> predicate);
    }
    public interface IVoidMethodSetupReturnBuilder<out T1> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1>, Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<out T1>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1>
    {
        Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<out T1> When(System.Func<int, bool> predicate);
    }
    public interface IVoidMethodSetupReturnBuilder<out T1, out T2> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2>, Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<out T1, out T2>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2>
    {
        Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<out T1, out T2> When(System.Func<int, bool> predicate);
    }
    public interface IVoidMethodSetupReturnBuilder<out T1, out T2, out T3> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3>, Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<out T1, out T2, out T3>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2, out T3>
    {
        Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<out T1, out T2, out T3> When(System.Func<int, bool> predicate);
    }
    public interface IVoidMethodSetupReturnBuilder<out T1, out T2, out T3, out T4> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3, out T4>, Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<out T1, out T2, out T3, out T4>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<out T1, out T2, out T3, out T4> When(System.Func<int, bool> predicate);
    }
    public interface IVoidMethodSetupReturnWhenBuilder : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup
    {
        Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder For(int times);
        Mockolate.Setup.IVoidMethodSetup Only(int times);
    }
    public interface IVoidMethodSetupReturnWhenBuilder<out T1> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1>
    {
        Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<out T1> For(int times);
        Mockolate.Setup.IVoidMethodSetup<out T1> Only(int times);
    }
    public interface IVoidMethodSetupReturnWhenBuilder<out T1, out T2> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2>
    {
        Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<out T1, out T2> For(int times);
        Mockolate.Setup.IVoidMethodSetup<out T1, out T2> Only(int times);
    }
    public interface IVoidMethodSetupReturnWhenBuilder<out T1, out T2, out T3> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2, out T3>
    {
        Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<out T1, out T2, out T3> For(int times);
        Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3> Only(int times);
    }
    public interface IVoidMethodSetupReturnWhenBuilder<out T1, out T2, out T3, out T4> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3, out T4>, Mockolate.Setup.IVoidMethodSetupWithCallback<out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<out T1, out T2, out T3, out T4> For(int times);
        Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3, out T4> Only(int times);
    }
    public interface IVoidMethodSetupWithCallback<out T1> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1>
    {
        Mockolate.Setup.IVoidMethodSetupCallbackBuilder<out T1> Do(System.Action<int, out T1> callback);
        Mockolate.Setup.IVoidMethodSetupCallbackBuilder<out T1> Do(System.Action<out T1> callback);
        Mockolate.Setup.IVoidMethodSetupReturnBuilder<out T1> Throws(System.Func<out T1, System.Exception> callback);
    }
    public interface IVoidMethodSetupWithCallback<out T1, out T2> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2>
    {
        Mockolate.Setup.IVoidMethodSetupCallbackBuilder<out T1, out T2> Do(System.Action<int, out T1, out T2> callback);
        Mockolate.Setup.IVoidMethodSetupCallbackBuilder<out T1, out T2> Do(System.Action<out T1, out T2> callback);
        Mockolate.Setup.IVoidMethodSetupReturnBuilder<out T1, out T2> Throws(System.Func<out T1, out T2, System.Exception> callback);
    }
    public interface IVoidMethodSetupWithCallback<out T1, out T2, out T3> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3>
    {
        Mockolate.Setup.IVoidMethodSetupCallbackBuilder<out T1, out T2, out T3> Do(System.Action<int, out T1, out T2, out T3> callback);
        Mockolate.Setup.IVoidMethodSetupCallbackBuilder<out T1, out T2, out T3> Do(System.Action<out T1, out T2, out T3> callback);
        Mockolate.Setup.IVoidMethodSetupReturnBuilder<out T1, out T2, out T3> Throws(System.Func<out T1, out T2, out T3, System.Exception> callback);
    }
    public interface IVoidMethodSetupWithCallback<out T1, out T2, out T3, out T4> : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<out T1, out T2, out T3, out T4>
    {
        Mockolate.Setup.IVoidMethodSetupCallbackBuilder<out T1, out T2, out T3, out T4> Do(System.Action<int, out T1, out T2, out T3, out T4> callback);
        Mockolate.Setup.IVoidMethodSetupCallbackBuilder<out T1, out T2, out T3, out T4> Do(System.Action<out T1, out T2, out T3, out T4> callback);
        Mockolate.Setup.IVoidMethodSetupReturnBuilder<out T1, out T2, out T3, out T4> Throws(System.Func<out T1, out T2, out T3, out T4, System.Exception> callback);
    }
    public abstract class IndexerSetup : Mockolate.Setup.IInteractiveIndexerSetup, Mockolate.Setup.ISetup
    {
        protected IndexerSetup(Mockolate.Internals.MockRegistry mockRegistry) { }
        public abstract TResult GetResult<TResult>(Mockolate.Interactions.IndexerAccess access, Mockolate.MockBehavior behavior, System.Func<Mockolate.MockBehavior, TResult> defaultValueGenerator);
        public abstract TResult GetResult<TResult>(Mockolate.Interactions.IndexerAccess access, Mockolate.MockBehavior behavior, System.Func<TResult> defaultValueGenerator);
        public abstract TResult GetResult<TResult>(Mockolate.Interactions.IndexerAccess access, Mockolate.MockBehavior behavior, TResult baseValue);
        protected abstract bool MatchesAccess(Mockolate.Interactions.IndexerAccess access);
        public abstract void SetResult<TResult>(Mockolate.Interactions.IndexerAccess access, Mockolate.MockBehavior behavior, TResult value);
        public abstract bool? SkipBaseClass();
        protected void TransitionScenario(string scenario) { }
        protected static string FormatType(System.Type type) { }
        protected static bool TryCast<T>([System.Diagnostics.CodeAnalysis.NotNullWhen(false)] object? value, out T result, Mockolate.MockBehavior behavior) { }
    }
    public class IndexerSetup<TValue, T1> : Mockolate.Setup.IndexerSetup, Mockolate.Setup.IIndexerGetterOnlyGetterSetup<TValue, T1>, Mockolate.Setup.IIndexerGetterOnlySetup<TValue, T1>, Mockolate.Setup.IIndexerGetterOnlySetupCallbackBuilder<TValue, T1>, Mockolate.Setup.IIndexerGetterOnlySetupCallbackWhenBuilder<TValue, T1>, Mockolate.Setup.IIndexerGetterOnlySetupParallelCallbackBuilder<TValue, T1>, Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, T1>, Mockolate.Setup.IIndexerGetterOnlySetupReturnWhenBuilder<TValue, T1>, Mockolate.Setup.IIndexerGetterSetup<TValue, T1>, Mockolate.Setup.IIndexerGetterSetupCallbackBuilder<TValue, T1>, Mockolate.Setup.IIndexerGetterSetupCallbackWhenBuilder<TValue, T1>, Mockolate.Setup.IIndexerGetterSetupParallelCallbackBuilder<TValue, T1>, Mockolate.Setup.IIndexerGetterSetupWithCallback<TValue, T1>, Mockolate.Setup.IIndexerSetterOnlySetterSetup<TValue, T1>, Mockolate.Setup.IIndexerSetterOnlySetup<TValue, T1>, Mockolate.Setup.IIndexerSetterOnlySetupCallbackBuilder<TValue, T1>, Mockolate.Setup.IIndexerSetterOnlySetupCallbackWhenBuilder<TValue, T1>, Mockolate.Setup.IIndexerSetterOnlySetupParallelCallbackBuilder<TValue, T1>, Mockolate.Setup.IIndexerSetterSetup<TValue, T1>, Mockolate.Setup.IIndexerSetterSetupCallbackBuilder<TValue, T1>, Mockolate.Setup.IIndexerSetterSetupCallbackWhenBuilder<TValue, T1>, Mockolate.Setup.IIndexerSetterSetupParallelCallbackBuilder<TValue, T1>, Mockolate.Setup.IIndexerSetterSetupWithCallback<TValue, T1>, Mockolate.Setup.IIndexerSetup<TValue, T1>, Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1>, Mockolate.Setup.IIndexerSetupReturnWhenBuilder<TValue, T1>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, T1>
    {
        public IndexerSetup(Mockolate.Internals.MockRegistry mockRegistry, Mockolate.Parameters.IParameterMatch<T1> parameter1) { }
        public Mockolate.Setup.IIndexerGetterSetupWithCallback<TValue, T1> OnGet { get; }
        public Mockolate.Setup.IIndexerSetterSetupWithCallback<TValue, T1> OnSet { get; }
        public override TResult GetResult<TResult>(Mockolate.Interactions.IndexerAccess access, Mockolate.MockBehavior behavior, System.Func<Mockolate.MockBehavior, TResult> defaultValueGenerator) { }
        public override TResult GetResult<TResult>(Mockolate.Interactions.IndexerAccess access, Mockolate.MockBehavior behavior, System.Func<TResult> defaultValueGenerator) { }
        public override TResult GetResult<TResult>(Mockolate.Interactions.IndexerAccess access, Mockolate.MockBehavior behavior, TResult baseValue) { }
        public Mockolate.Setup.IIndexerSetup<TValue, T1> InitializeWith(System.Func<T1, TValue> valueGenerator) { }
        public Mockolate.Setup.IIndexerSetupWithCallback<TValue, T1> InitializeWith(TValue value) { }
        public virtual bool Matches(T1 p1) { }
        public virtual bool Matches(T1 p1, TValue value) { }
        protected override bool MatchesAccess(Mockolate.Interactions.IndexerAccess access) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1> Returns(System.Func<T1, TValue, TValue> callback) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1> Returns(System.Func<T1, TValue> callback) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1> Returns(System.Func<TValue> callback) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1> Returns(TValue returnValue) { }
        public override void SetResult<TResult>(Mockolate.Interactions.IndexerAccess access, Mockolate.MockBehavior behavior, TResult value) { }
        public override bool? SkipBaseClass() { }
        public Mockolate.Setup.IIndexerSetup<TValue, T1> SkippingBaseClass(bool skipBaseClass = true) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1> Throws(System.Exception exception) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1> Throws(System.Func<System.Exception> callback) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1> Throws(System.Func<T1, System.Exception> callback) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1> Throws(System.Func<T1, TValue, System.Exception> callback) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1> Throws<TException>() where TException : System.Exception, new() { }
        public override string ToString() { }
    }
    public class IndexerSetup<TValue, T1, T2> : Mockolate.Setup.IndexerSetup, Mockolate.Setup.IIndexerGetterOnlyGetterSetup<TValue, T1, T2>, Mockolate.Setup.IIndexerGetterOnlySetup<TValue, T1, T2>, Mockolate.Setup.IIndexerGetterOnlySetupCallbackBuilder<TValue, T1, T2>, Mockolate.Setup.IIndexerGetterOnlySetupCallbackWhenBuilder<TValue, T1, T2>, Mockolate.Setup.IIndexerGetterOnlySetupParallelCallbackBuilder<TValue, T1, T2>, Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, T1, T2>, Mockolate.Setup.IIndexerGetterOnlySetupReturnWhenBuilder<TValue, T1, T2>, Mockolate.Setup.IIndexerGetterSetup<TValue, T1, T2>, Mockolate.Setup.IIndexerGetterSetupCallbackBuilder<TValue, T1, T2>, Mockolate.Setup.IIndexerGetterSetupCallbackWhenBuilder<TValue, T1, T2>, Mockolate.Setup.IIndexerGetterSetupParallelCallbackBuilder<TValue, T1, T2>, Mockolate.Setup.IIndexerGetterSetupWithCallback<TValue, T1, T2>, Mockolate.Setup.IIndexerSetterOnlySetterSetup<TValue, T1, T2>, Mockolate.Setup.IIndexerSetterOnlySetup<TValue, T1, T2>, Mockolate.Setup.IIndexerSetterOnlySetupCallbackBuilder<TValue, T1, T2>, Mockolate.Setup.IIndexerSetterOnlySetupCallbackWhenBuilder<TValue, T1, T2>, Mockolate.Setup.IIndexerSetterOnlySetupParallelCallbackBuilder<TValue, T1, T2>, Mockolate.Setup.IIndexerSetterSetup<TValue, T1, T2>, Mockolate.Setup.IIndexerSetterSetupCallbackBuilder<TValue, T1, T2>, Mockolate.Setup.IIndexerSetterSetupCallbackWhenBuilder<TValue, T1, T2>, Mockolate.Setup.IIndexerSetterSetupParallelCallbackBuilder<TValue, T1, T2>, Mockolate.Setup.IIndexerSetterSetupWithCallback<TValue, T1, T2>, Mockolate.Setup.IIndexerSetup<TValue, T1, T2>, Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1, T2>, Mockolate.Setup.IIndexerSetupReturnWhenBuilder<TValue, T1, T2>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, T1, T2>
    {
        public IndexerSetup(Mockolate.Internals.MockRegistry mockRegistry, Mockolate.Parameters.IParameterMatch<T1> parameter1, Mockolate.Parameters.IParameterMatch<T2> parameter2) { }
        public Mockolate.Setup.IIndexerGetterSetupWithCallback<TValue, T1, T2> OnGet { get; }
        public Mockolate.Setup.IIndexerSetterSetupWithCallback<TValue, T1, T2> OnSet { get; }
        public override TResult GetResult<TResult>(Mockolate.Interactions.IndexerAccess access, Mockolate.MockBehavior behavior, System.Func<Mockolate.MockBehavior, TResult> defaultValueGenerator) { }
        public override TResult GetResult<TResult>(Mockolate.Interactions.IndexerAccess access, Mockolate.MockBehavior behavior, System.Func<TResult> defaultValueGenerator) { }
        public override TResult GetResult<TResult>(Mockolate.Interactions.IndexerAccess access, Mockolate.MockBehavior behavior, TResult baseValue) { }
        public Mockolate.Setup.IIndexerSetup<TValue, T1, T2> InitializeWith(System.Func<T1, T2, TValue> valueGenerator) { }
        public Mockolate.Setup.IIndexerSetupWithCallback<TValue, T1, T2> InitializeWith(TValue value) { }
        public virtual bool Matches(T1 p1, T2 p2) { }
        public virtual bool Matches(T1 p1, T2 p2, TValue value) { }
        protected override bool MatchesAccess(Mockolate.Interactions.IndexerAccess access) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1, T2> Returns(System.Func<T1, T2, TValue, TValue> callback) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1, T2> Returns(System.Func<T1, T2, TValue> callback) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1, T2> Returns(System.Func<TValue> callback) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1, T2> Returns(TValue returnValue) { }
        public override void SetResult<TResult>(Mockolate.Interactions.IndexerAccess access, Mockolate.MockBehavior behavior, TResult value) { }
        public override bool? SkipBaseClass() { }
        public Mockolate.Setup.IIndexerSetup<TValue, T1, T2> SkippingBaseClass(bool skipBaseClass = true) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1, T2> Throws(System.Exception exception) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1, T2> Throws(System.Func<System.Exception> callback) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1, T2> Throws(System.Func<T1, T2, System.Exception> callback) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1, T2> Throws(System.Func<T1, T2, TValue, System.Exception> callback) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1, T2> Throws<TException>() where TException : System.Exception, new() { }
        public override string ToString() { }
    }
    public class IndexerSetup<TValue, T1, T2, T3> : Mockolate.Setup.IndexerSetup, Mockolate.Setup.IIndexerGetterOnlyGetterSetup<TValue, T1, T2, T3>, Mockolate.Setup.IIndexerGetterOnlySetup<TValue, T1, T2, T3>, Mockolate.Setup.IIndexerGetterOnlySetupCallbackBuilder<TValue, T1, T2, T3>, Mockolate.Setup.IIndexerGetterOnlySetupCallbackWhenBuilder<TValue, T1, T2, T3>, Mockolate.Setup.IIndexerGetterOnlySetupParallelCallbackBuilder<TValue, T1, T2, T3>, Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, T1, T2, T3>, Mockolate.Setup.IIndexerGetterOnlySetupReturnWhenBuilder<TValue, T1, T2, T3>, Mockolate.Setup.IIndexerGetterSetup<TValue, T1, T2, T3>, Mockolate.Setup.IIndexerGetterSetupCallbackBuilder<TValue, T1, T2, T3>, Mockolate.Setup.IIndexerGetterSetupCallbackWhenBuilder<TValue, T1, T2, T3>, Mockolate.Setup.IIndexerGetterSetupParallelCallbackBuilder<TValue, T1, T2, T3>, Mockolate.Setup.IIndexerGetterSetupWithCallback<TValue, T1, T2, T3>, Mockolate.Setup.IIndexerSetterOnlySetterSetup<TValue, T1, T2, T3>, Mockolate.Setup.IIndexerSetterOnlySetup<TValue, T1, T2, T3>, Mockolate.Setup.IIndexerSetterOnlySetupCallbackBuilder<TValue, T1, T2, T3>, Mockolate.Setup.IIndexerSetterOnlySetupCallbackWhenBuilder<TValue, T1, T2, T3>, Mockolate.Setup.IIndexerSetterOnlySetupParallelCallbackBuilder<TValue, T1, T2, T3>, Mockolate.Setup.IIndexerSetterSetup<TValue, T1, T2, T3>, Mockolate.Setup.IIndexerSetterSetupCallbackBuilder<TValue, T1, T2, T3>, Mockolate.Setup.IIndexerSetterSetupCallbackWhenBuilder<TValue, T1, T2, T3>, Mockolate.Setup.IIndexerSetterSetupParallelCallbackBuilder<TValue, T1, T2, T3>, Mockolate.Setup.IIndexerSetterSetupWithCallback<TValue, T1, T2, T3>, Mockolate.Setup.IIndexerSetup<TValue, T1, T2, T3>, Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1, T2, T3>, Mockolate.Setup.IIndexerSetupReturnWhenBuilder<TValue, T1, T2, T3>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, T1, T2, T3>
    {
        public IndexerSetup(Mockolate.Internals.MockRegistry mockRegistry, Mockolate.Parameters.IParameterMatch<T1> parameter1, Mockolate.Parameters.IParameterMatch<T2> parameter2, Mockolate.Parameters.IParameterMatch<T3> parameter3) { }
        public Mockolate.Setup.IIndexerGetterSetupWithCallback<TValue, T1, T2, T3> OnGet { get; }
        public Mockolate.Setup.IIndexerSetterSetupWithCallback<TValue, T1, T2, T3> OnSet { get; }
        public override TResult GetResult<TResult>(Mockolate.Interactions.IndexerAccess access, Mockolate.MockBehavior behavior, System.Func<Mockolate.MockBehavior, TResult> defaultValueGenerator) { }
        public override TResult GetResult<TResult>(Mockolate.Interactions.IndexerAccess access, Mockolate.MockBehavior behavior, System.Func<TResult> defaultValueGenerator) { }
        public override TResult GetResult<TResult>(Mockolate.Interactions.IndexerAccess access, Mockolate.MockBehavior behavior, TResult baseValue) { }
        public Mockolate.Setup.IIndexerSetup<TValue, T1, T2, T3> InitializeWith(System.Func<T1, T2, T3, TValue> valueGenerator) { }
        public Mockolate.Setup.IIndexerSetupWithCallback<TValue, T1, T2, T3> InitializeWith(TValue value) { }
        public virtual bool Matches(T1 p1, T2 p2, T3 p3) { }
        public virtual bool Matches(T1 p1, T2 p2, T3 p3, TValue value) { }
        protected override bool MatchesAccess(Mockolate.Interactions.IndexerAccess access) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1, T2, T3> Returns(System.Func<T1, T2, T3, TValue, TValue> callback) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1, T2, T3> Returns(System.Func<T1, T2, T3, TValue> callback) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1, T2, T3> Returns(System.Func<TValue> callback) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1, T2, T3> Returns(TValue returnValue) { }
        public override void SetResult<TResult>(Mockolate.Interactions.IndexerAccess access, Mockolate.MockBehavior behavior, TResult value) { }
        public override bool? SkipBaseClass() { }
        public Mockolate.Setup.IIndexerSetup<TValue, T1, T2, T3> SkippingBaseClass(bool skipBaseClass = true) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1, T2, T3> Throws(System.Exception exception) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1, T2, T3> Throws(System.Func<System.Exception> callback) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1, T2, T3> Throws(System.Func<T1, T2, T3, System.Exception> callback) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1, T2, T3> Throws(System.Func<T1, T2, T3, TValue, System.Exception> callback) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1, T2, T3> Throws<TException>() where TException : System.Exception, new() { }
        public override string ToString() { }
    }
    public class IndexerSetup<TValue, T1, T2, T3, T4> : Mockolate.Setup.IndexerSetup, Mockolate.Setup.IIndexerGetterOnlyGetterSetup<TValue, T1, T2, T3, T4>, Mockolate.Setup.IIndexerGetterOnlySetup<TValue, T1, T2, T3, T4>, Mockolate.Setup.IIndexerGetterOnlySetupCallbackBuilder<TValue, T1, T2, T3, T4>, Mockolate.Setup.IIndexerGetterOnlySetupCallbackWhenBuilder<TValue, T1, T2, T3, T4>, Mockolate.Setup.IIndexerGetterOnlySetupParallelCallbackBuilder<TValue, T1, T2, T3, T4>, Mockolate.Setup.IIndexerGetterOnlySetupReturnBuilder<TValue, T1, T2, T3, T4>, Mockolate.Setup.IIndexerGetterOnlySetupReturnWhenBuilder<TValue, T1, T2, T3, T4>, Mockolate.Setup.IIndexerGetterSetup<TValue, T1, T2, T3, T4>, Mockolate.Setup.IIndexerGetterSetupCallbackBuilder<TValue, T1, T2, T3, T4>, Mockolate.Setup.IIndexerGetterSetupCallbackWhenBuilder<TValue, T1, T2, T3, T4>, Mockolate.Setup.IIndexerGetterSetupParallelCallbackBuilder<TValue, T1, T2, T3, T4>, Mockolate.Setup.IIndexerGetterSetupWithCallback<TValue, T1, T2, T3, T4>, Mockolate.Setup.IIndexerSetterOnlySetterSetup<TValue, T1, T2, T3, T4>, Mockolate.Setup.IIndexerSetterOnlySetup<TValue, T1, T2, T3, T4>, Mockolate.Setup.IIndexerSetterOnlySetupCallbackBuilder<TValue, T1, T2, T3, T4>, Mockolate.Setup.IIndexerSetterOnlySetupCallbackWhenBuilder<TValue, T1, T2, T3, T4>, Mockolate.Setup.IIndexerSetterOnlySetupParallelCallbackBuilder<TValue, T1, T2, T3, T4>, Mockolate.Setup.IIndexerSetterSetup<TValue, T1, T2, T3, T4>, Mockolate.Setup.IIndexerSetterSetupCallbackBuilder<TValue, T1, T2, T3, T4>, Mockolate.Setup.IIndexerSetterSetupCallbackWhenBuilder<TValue, T1, T2, T3, T4>, Mockolate.Setup.IIndexerSetterSetupParallelCallbackBuilder<TValue, T1, T2, T3, T4>, Mockolate.Setup.IIndexerSetterSetupWithCallback<TValue, T1, T2, T3, T4>, Mockolate.Setup.IIndexerSetup<TValue, T1, T2, T3, T4>, Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1, T2, T3, T4>, Mockolate.Setup.IIndexerSetupReturnWhenBuilder<TValue, T1, T2, T3, T4>, Mockolate.Setup.IIndexerSetupWithCallback<TValue, T1, T2, T3, T4>
    {
        public IndexerSetup(Mockolate.Internals.MockRegistry mockRegistry, Mockolate.Parameters.IParameterMatch<T1> parameter1, Mockolate.Parameters.IParameterMatch<T2> parameter2, Mockolate.Parameters.IParameterMatch<T3> parameter3, Mockolate.Parameters.IParameterMatch<T4> parameter4) { }
        public Mockolate.Setup.IIndexerGetterSetupWithCallback<TValue, T1, T2, T3, T4> OnGet { get; }
        public Mockolate.Setup.IIndexerSetterSetupWithCallback<TValue, T1, T2, T3, T4> OnSet { get; }
        public override TResult GetResult<TResult>(Mockolate.Interactions.IndexerAccess access, Mockolate.MockBehavior behavior, System.Func<Mockolate.MockBehavior, TResult> defaultValueGenerator) { }
        public override TResult GetResult<TResult>(Mockolate.Interactions.IndexerAccess access, Mockolate.MockBehavior behavior, System.Func<TResult> defaultValueGenerator) { }
        public override TResult GetResult<TResult>(Mockolate.Interactions.IndexerAccess access, Mockolate.MockBehavior behavior, TResult baseValue) { }
        public Mockolate.Setup.IIndexerSetup<TValue, T1, T2, T3, T4> InitializeWith(System.Func<T1, T2, T3, T4, TValue> valueGenerator) { }
        public Mockolate.Setup.IIndexerSetupWithCallback<TValue, T1, T2, T3, T4> InitializeWith(TValue value) { }
        public virtual bool Matches(T1 p1, T2 p2, T3 p3, T4 p4) { }
        public virtual bool Matches(T1 p1, T2 p2, T3 p3, T4 p4, TValue value) { }
        protected override bool MatchesAccess(Mockolate.Interactions.IndexerAccess access) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1, T2, T3, T4> Returns(System.Func<T1, T2, T3, T4, TValue, TValue> callback) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1, T2, T3, T4> Returns(System.Func<T1, T2, T3, T4, TValue> callback) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1, T2, T3, T4> Returns(System.Func<TValue> callback) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1, T2, T3, T4> Returns(TValue returnValue) { }
        public override void SetResult<TResult>(Mockolate.Interactions.IndexerAccess access, Mockolate.MockBehavior behavior, TResult value) { }
        public override bool? SkipBaseClass() { }
        public Mockolate.Setup.IIndexerSetup<TValue, T1, T2, T3, T4> SkippingBaseClass(bool skipBaseClass = true) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1, T2, T3, T4> Throws(System.Exception exception) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1, T2, T3, T4> Throws(System.Func<System.Exception> callback) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1, T2, T3, T4> Throws(System.Func<T1, T2, T3, T4, System.Exception> callback) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1, T2, T3, T4> Throws(System.Func<T1, T2, T3, T4, TValue, System.Exception> callback) { }
        public Mockolate.Setup.IIndexerSetupReturnBuilder<TValue, T1, T2, T3, T4> Throws<TException>() where TException : System.Exception, new() { }
        public override string ToString() { }
    }
    public abstract class MethodSetup : Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVerifiableMethodSetup
    {
        protected MethodSetup(string name) { }
        public string Name { get; }
        protected abstract bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction);
        protected static string FormatLiteralValue<T>(T value) { }
        protected static string FormatType(System.Type type) { }
    }
    public abstract class PropertySetup : Mockolate.Setup.IInteractivePropertySetup, Mockolate.Setup.ISetup
    {
        protected PropertySetup() { }
        public abstract string Name { get; }
        protected abstract bool? GetSkipBaseClass();
        protected abstract void InitializeValue(object? value);
        protected abstract TResult InvokeGetter<TResult>(Mockolate.MockBehavior behavior, System.Func<TResult> defaultValueGenerator);
        protected abstract void InvokeSetter<TValue>(TValue value, Mockolate.MockBehavior behavior);
        protected abstract bool Matches(Mockolate.Interactions.PropertyAccess propertyAccess);
    }
    public class PropertySetup<T> : Mockolate.Setup.PropertySetup, Mockolate.Setup.IPropertyGetterOnlyGetterSetup<T>, Mockolate.Setup.IPropertyGetterOnlySetup<T>, Mockolate.Setup.IPropertyGetterOnlySetupCallbackBuilder<T>, Mockolate.Setup.IPropertyGetterOnlySetupCallbackWhenBuilder<T>, Mockolate.Setup.IPropertyGetterOnlySetupParallelCallbackBuilder<T>, Mockolate.Setup.IPropertyGetterOnlySetupReturnBuilder<T>, Mockolate.Setup.IPropertyGetterOnlySetupReturnWhenBuilder<T>, Mockolate.Setup.IPropertyGetterSetup<T>, Mockolate.Setup.IPropertyGetterSetupCallbackBuilder<T>, Mockolate.Setup.IPropertyGetterSetupCallbackWhenBuilder<T>, Mockolate.Setup.IPropertyGetterSetupParallelCallbackBuilder<T>, Mockolate.Setup.IPropertySetterOnlySetterSetup<T>, Mockolate.Setup.IPropertySetterOnlySetup<T>, Mockolate.Setup.IPropertySetterOnlySetupCallbackBuilder<T>, Mockolate.Setup.IPropertySetterOnlySetupCallbackWhenBuilder<T>, Mockolate.Setup.IPropertySetterOnlySetupParallelCallbackBuilder<T>, Mockolate.Setup.IPropertySetterSetup<T>, Mockolate.Setup.IPropertySetterSetupCallbackBuilder<T>, Mockolate.Setup.IPropertySetterSetupCallbackWhenBuilder<T>, Mockolate.Setup.IPropertySetterSetupParallelCallbackBuilder<T>, Mockolate.Setup.IPropertySetup<T>, Mockolate.Setup.IPropertySetupReturnBuilder<T>, Mockolate.Setup.IPropertySetupReturnWhenBuilder<T>
    {
        public PropertySetup(Mockolate.Internals.MockRegistry mockRegistry, string name) { }
        public override string Name { get; }
        public Mockolate.Setup.IPropertyGetterSetup<T> OnGet { get; }
        public Mockolate.Setup.IPropertySetterSetup<T> OnSet { get; }
        protected override bool? GetSkipBaseClass() { }
        protected override void InitializeValue(object? value) { }
        public Mockolate.Setup.IPropertySetup<T> InitializeWith(T value) { }
        protected override TResult InvokeGetter<TResult>(Mockolate.MockBehavior behavior, System.Func<TResult> defaultValueGenerator) { }
        protected override void InvokeSetter<TValue>(TValue value, Mockolate.MockBehavior behavior) { }
        protected override bool Matches(Mockolate.Interactions.PropertyAccess propertyAccess) { }
        public Mockolate.Setup.IPropertySetup<T> Register() { }
        public Mockolate.Setup.IPropertySetupReturnBuilder<T> Returns(System.Func<T, T> callback) { }
        public Mockolate.Setup.IPropertySetupReturnBuilder<T> Returns(System.Func<T> callback) { }
        public Mockolate.Setup.IPropertySetupReturnBuilder<T> Returns(T returnValue) { }
        public Mockolate.Setup.IPropertySetup<T> SkippingBaseClass(bool skipBaseClass = true) { }
        public Mockolate.Setup.IPropertySetupReturnBuilder<T> Throws(System.Exception exception) { }
        public Mockolate.Setup.IPropertySetupReturnBuilder<T> Throws(System.Func<System.Exception> callback) { }
        public Mockolate.Setup.IPropertySetupReturnBuilder<T> Throws(System.Func<T, System.Exception> callback) { }
        public Mockolate.Setup.IPropertySetupReturnBuilder<T> Throws<TException>() where TException : System.Exception, new() { }
        public override string ToString() { }
    }
    public class ReadOnlySpanWrapper<T>
    {
        public ReadOnlySpanWrapper(System.ReadOnlySpan<T> span) { }
        public T[] ReadOnlySpanValues { get; }
        public override bool Equals(object? obj) { }
        public override int GetHashCode() { }
        public override string ToString() { }
        public static implicit operator Mockolate.Setup.ReadOnlySpanWrapper<T>(System.ReadOnlySpan<T> span) { }
        public static implicit operator System.ReadOnlySpan<T>(Mockolate.Setup.ReadOnlySpanWrapper<T>? wrapper) { }
    }
    public sealed class RefStructIndexerGetterSetup<TValue, T> : Mockolate.Setup.MethodSetup, Mockolate.Setup.IMethodSetup, Mockolate.Setup.IRefStructIndexerGetterSetup<TValue, T>, Mockolate.Setup.ISetup where T : allows ref struct
    {
        public RefStructIndexerGetterSetup(string name, Mockolate.Parameters.IParameterMatch<T>? matcher = null) { }
        public bool HasReturnValue { get; }
        public TValue Invoke(T value, System.Func<TValue>? defaultFactory = null) { }
        public bool Matches(T value) { }
        protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        public bool SkipBaseClass(Mockolate.MockBehavior behavior) { }
        public override string ToString() { }
    }
    public sealed class RefStructIndexerGetterSetup<TValue, T1, T2> : Mockolate.Setup.MethodSetup, Mockolate.Setup.IMethodSetup, Mockolate.Setup.IRefStructIndexerGetterSetup<TValue, T1, T2>, Mockolate.Setup.ISetup where T1 : allows ref struct where T2 : allows ref struct
    {
        public RefStructIndexerGetterSetup(string name, Mockolate.Parameters.IParameterMatch<T1>? matcher1 = null, Mockolate.Parameters.IParameterMatch<T2>? matcher2 = null) { }
        public bool HasReturnValue { get; }
        public TValue Invoke(T1 value1, T2 value2, object? rawKey1 = null, object? rawKey2 = null, System.Func<TValue>? defaultFactory = null) { }
        public bool Matches(T1 value1, T2 value2) { }
        protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        public bool SkipBaseClass(Mockolate.MockBehavior behavior) { }
        public override string ToString() { }
    }
    public sealed class RefStructIndexerGetterSetup<TValue, T1, T2, T3> : Mockolate.Setup.MethodSetup, Mockolate.Setup.IMethodSetup, Mockolate.Setup.IRefStructIndexerGetterSetup<TValue, T1, T2, T3>, Mockolate.Setup.ISetup where T1 : allows ref struct where T2 : allows ref struct where T3 : allows ref struct
    {
        public RefStructIndexerGetterSetup(string name, Mockolate.Parameters.IParameterMatch<T1>? matcher1 = null, Mockolate.Parameters.IParameterMatch<T2>? matcher2 = null, Mockolate.Parameters.IParameterMatch<T3>? matcher3 = null) { }
        public bool HasReturnValue { get; }
        public TValue Invoke(T1 value1, T2 value2, T3 value3, object? rawKey1 = null, object? rawKey2 = null, object? rawKey3 = null, System.Func<TValue>? defaultFactory = null) { }
        public bool Matches(T1 value1, T2 value2, T3 value3) { }
        protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        public bool SkipBaseClass(Mockolate.MockBehavior behavior) { }
        public override string ToString() { }
    }
    public sealed class RefStructIndexerGetterSetup<TValue, T1, T2, T3, T4> : Mockolate.Setup.MethodSetup, Mockolate.Setup.IMethodSetup, Mockolate.Setup.IRefStructIndexerGetterSetup<TValue, T1, T2, T3, T4>, Mockolate.Setup.ISetup where T1 : allows ref struct where T2 : allows ref struct where T3 : allows ref struct where T4 : allows ref struct
    {
        public RefStructIndexerGetterSetup(string name, Mockolate.Parameters.IParameterMatch<T1>? matcher1 = null, Mockolate.Parameters.IParameterMatch<T2>? matcher2 = null, Mockolate.Parameters.IParameterMatch<T3>? matcher3 = null, Mockolate.Parameters.IParameterMatch<T4>? matcher4 = null) { }
        public bool HasReturnValue { get; }
        public TValue Invoke(T1 value1, T2 value2, T3 value3, T4 value4, object? rawKey1 = null, object? rawKey2 = null, object? rawKey3 = null, object? rawKey4 = null, System.Func<TValue>? defaultFactory = null) { }
        public bool Matches(T1 value1, T2 value2, T3 value3, T4 value4) { }
        protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        public bool SkipBaseClass(Mockolate.MockBehavior behavior) { }
        public override string ToString() { }
    }
    public sealed class RefStructIndexerSetterSetup<TValue, T> : Mockolate.Setup.MethodSetup, Mockolate.Setup.IMethodSetup, Mockolate.Setup.IRefStructIndexerSetterSetup<TValue, T>, Mockolate.Setup.ISetup where T : allows ref struct
    {
        public RefStructIndexerSetterSetup(string name, Mockolate.Parameters.IParameterMatch<T>? matcher = null) { }
        public void Invoke(T key, TValue value) { }
        public bool Matches(T value) { }
        protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        public bool SkipBaseClass(Mockolate.MockBehavior behavior) { }
        public override string ToString() { }
    }
    public sealed class RefStructIndexerSetterSetup<TValue, T1, T2> : Mockolate.Setup.MethodSetup, Mockolate.Setup.IMethodSetup, Mockolate.Setup.IRefStructIndexerSetterSetup<TValue, T1, T2>, Mockolate.Setup.ISetup where T1 : allows ref struct where T2 : allows ref struct
    {
        public RefStructIndexerSetterSetup(string name, Mockolate.Parameters.IParameterMatch<T1>? matcher1 = null, Mockolate.Parameters.IParameterMatch<T2>? matcher2 = null) { }
        public void Invoke(T1 k1, T2 k2, TValue value, object? rawKey1 = null, object? rawKey2 = null) { }
        public bool Matches(T1 value1, T2 value2) { }
        protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        public bool SkipBaseClass(Mockolate.MockBehavior behavior) { }
        public override string ToString() { }
    }
    public sealed class RefStructIndexerSetterSetup<TValue, T1, T2, T3> : Mockolate.Setup.MethodSetup, Mockolate.Setup.IMethodSetup, Mockolate.Setup.IRefStructIndexerSetterSetup<TValue, T1, T2, T3>, Mockolate.Setup.ISetup where T1 : allows ref struct where T2 : allows ref struct where T3 : allows ref struct
    {
        public RefStructIndexerSetterSetup(string name, Mockolate.Parameters.IParameterMatch<T1>? matcher1 = null, Mockolate.Parameters.IParameterMatch<T2>? matcher2 = null, Mockolate.Parameters.IParameterMatch<T3>? matcher3 = null) { }
        public void Invoke(T1 k1, T2 k2, T3 k3, TValue value, object? rawKey1 = null, object? rawKey2 = null, object? rawKey3 = null) { }
        public bool Matches(T1 value1, T2 value2, T3 value3) { }
        protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        public bool SkipBaseClass(Mockolate.MockBehavior behavior) { }
        public override string ToString() { }
    }
    public sealed class RefStructIndexerSetterSetup<TValue, T1, T2, T3, T4> : Mockolate.Setup.MethodSetup, Mockolate.Setup.IMethodSetup, Mockolate.Setup.IRefStructIndexerSetterSetup<TValue, T1, T2, T3, T4>, Mockolate.Setup.ISetup where T1 : allows ref struct where T2 : allows ref struct where T3 : allows ref struct where T4 : allows ref struct
    {
        public RefStructIndexerSetterSetup(string name, Mockolate.Parameters.IParameterMatch<T1>? matcher1 = null, Mockolate.Parameters.IParameterMatch<T2>? matcher2 = null, Mockolate.Parameters.IParameterMatch<T3>? matcher3 = null, Mockolate.Parameters.IParameterMatch<T4>? matcher4 = null) { }
        public void Invoke(T1 k1, T2 k2, T3 k3, T4 k4, TValue value, object? rawKey1 = null, object? rawKey2 = null, object? rawKey3 = null, object? rawKey4 = null) { }
        public bool Matches(T1 value1, T2 value2, T3 value3, T4 value4) { }
        protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        public bool SkipBaseClass(Mockolate.MockBehavior behavior) { }
        public override string ToString() { }
    }
    public sealed class RefStructIndexerSetup<TValue, T> : Mockolate.Setup.MethodSetup, Mockolate.Setup.IMethodSetup, Mockolate.Setup.IRefStructIndexerSetup<TValue, T>, Mockolate.Setup.ISetup where T : allows ref struct
    {
        public RefStructIndexerSetup(string getterName, string setterName, Mockolate.Parameters.IParameterMatch<T>? matcher = null) { }
        public Mockolate.Setup.RefStructIndexerGetterSetup<TValue, T> Getter { get; }
        public Mockolate.Setup.RefStructIndexerSetterSetup<TValue, T> Setter { get; }
        protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
    }
    public sealed class RefStructIndexerSetup<TValue, T1, T2> : Mockolate.Setup.MethodSetup, Mockolate.Setup.IMethodSetup, Mockolate.Setup.IRefStructIndexerSetup<TValue, T1, T2>, Mockolate.Setup.ISetup where T1 : allows ref struct where T2 : allows ref struct
    {
        public RefStructIndexerSetup(string getterName, string setterName, Mockolate.Parameters.IParameterMatch<T1>? matcher1 = null, Mockolate.Parameters.IParameterMatch<T2>? matcher2 = null) { }
        public Mockolate.Setup.RefStructIndexerGetterSetup<TValue, T1, T2> Getter { get; }
        public Mockolate.Setup.RefStructIndexerSetterSetup<TValue, T1, T2> Setter { get; }
        protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
    }
    public sealed class RefStructIndexerSetup<TValue, T1, T2, T3> : Mockolate.Setup.MethodSetup, Mockolate.Setup.IMethodSetup, Mockolate.Setup.IRefStructIndexerSetup<TValue, T1, T2, T3>, Mockolate.Setup.ISetup where T1 : allows ref struct where T2 : allows ref struct where T3 : allows ref struct
    {
        public RefStructIndexerSetup(string getterName, string setterName, Mockolate.Parameters.IParameterMatch<T1>? matcher1 = null, Mockolate.Parameters.IParameterMatch<T2>? matcher2 = null, Mockolate.Parameters.IParameterMatch<T3>? matcher3 = null) { }
        public Mockolate.Setup.RefStructIndexerGetterSetup<TValue, T1, T2, T3> Getter { get; }
        public Mockolate.Setup.RefStructIndexerSetterSetup<TValue, T1, T2, T3> Setter { get; }
        protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
    }
    public sealed class RefStructIndexerSetup<TValue, T1, T2, T3, T4> : Mockolate.Setup.MethodSetup, Mockolate.Setup.IMethodSetup, Mockolate.Setup.IRefStructIndexerSetup<TValue, T1, T2, T3, T4>, Mockolate.Setup.ISetup where T1 : allows ref struct where T2 : allows ref struct where T3 : allows ref struct where T4 : allows ref struct
    {
        public RefStructIndexerSetup(string getterName, string setterName, Mockolate.Parameters.IParameterMatch<T1>? matcher1 = null, Mockolate.Parameters.IParameterMatch<T2>? matcher2 = null, Mockolate.Parameters.IParameterMatch<T3>? matcher3 = null, Mockolate.Parameters.IParameterMatch<T4>? matcher4 = null) { }
        public Mockolate.Setup.RefStructIndexerGetterSetup<TValue, T1, T2, T3, T4> Getter { get; }
        public Mockolate.Setup.RefStructIndexerSetterSetup<TValue, T1, T2, T3, T4> Setter { get; }
        protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
    }
    public sealed class RefStructReturnMethodSetup<TReturn, T> : Mockolate.Setup.MethodSetup, Mockolate.Setup.IMethodSetup, Mockolate.Setup.IRefStructReturnMethodSetup<TReturn, T>, Mockolate.Setup.ISetup where T : allows ref struct
    {
        public RefStructReturnMethodSetup(string name, Mockolate.Parameters.IParameterMatch<T>? matcher = null) { }
        public bool HasReturnValue { get; }
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public Mockolate.Parameters.IParameterMatch<T>? GetMatcher1() { }
        public TReturn Invoke(T value, System.Func<TReturn>? defaultFactory = null) { }
        public bool Matches(T value) { }
        protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        public bool SkipBaseClass(Mockolate.MockBehavior behavior) { }
        public override string ToString() { }
    }
    public sealed class RefStructReturnMethodSetup<TReturn, T1, T2> : Mockolate.Setup.MethodSetup, Mockolate.Setup.IMethodSetup, Mockolate.Setup.IRefStructReturnMethodSetup<TReturn, T1, T2>, Mockolate.Setup.ISetup where T1 : allows ref struct where T2 : allows ref struct
    {
        public RefStructReturnMethodSetup(string name, Mockolate.Parameters.IParameterMatch<T1>? matcher1 = null, Mockolate.Parameters.IParameterMatch<T2>? matcher2 = null) { }
        public bool HasReturnValue { get; }
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public Mockolate.Parameters.IParameterMatch<T1>? GetMatcher1() { }
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public Mockolate.Parameters.IParameterMatch<T2>? GetMatcher2() { }
        public TReturn Invoke(T1 value1, T2 value2, System.Func<TReturn>? defaultFactory = null) { }
        public bool Matches(T1 value1, T2 value2) { }
        protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        public bool SkipBaseClass(Mockolate.MockBehavior behavior) { }
        public override string ToString() { }
    }
    public sealed class RefStructReturnMethodSetup<TReturn, T1, T2, T3> : Mockolate.Setup.MethodSetup, Mockolate.Setup.IMethodSetup, Mockolate.Setup.IRefStructReturnMethodSetup<TReturn, T1, T2, T3>, Mockolate.Setup.ISetup where T1 : allows ref struct where T2 : allows ref struct where T3 : allows ref struct
    {
        public RefStructReturnMethodSetup(string name, Mockolate.Parameters.IParameterMatch<T1>? matcher1 = null, Mockolate.Parameters.IParameterMatch<T2>? matcher2 = null, Mockolate.Parameters.IParameterMatch<T3>? matcher3 = null) { }
        public bool HasReturnValue { get; }
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public Mockolate.Parameters.IParameterMatch<T1>? GetMatcher1() { }
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public Mockolate.Parameters.IParameterMatch<T2>? GetMatcher2() { }
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public Mockolate.Parameters.IParameterMatch<T3>? GetMatcher3() { }
        public TReturn Invoke(T1 value1, T2 value2, T3 value3, System.Func<TReturn>? defaultFactory = null) { }
        public bool Matches(T1 value1, T2 value2, T3 value3) { }
        protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        public bool SkipBaseClass(Mockolate.MockBehavior behavior) { }
        public override string ToString() { }
    }
    public sealed class RefStructReturnMethodSetup<TReturn, T1, T2, T3, T4> : Mockolate.Setup.MethodSetup, Mockolate.Setup.IMethodSetup, Mockolate.Setup.IRefStructReturnMethodSetup<TReturn, T1, T2, T3, T4>, Mockolate.Setup.ISetup where T1 : allows ref struct where T2 : allows ref struct where T3 : allows ref struct where T4 : allows ref struct
    {
        public RefStructReturnMethodSetup(string name, Mockolate.Parameters.IParameterMatch<T1>? matcher1 = null, Mockolate.Parameters.IParameterMatch<T2>? matcher2 = null, Mockolate.Parameters.IParameterMatch<T3>? matcher3 = null, Mockolate.Parameters.IParameterMatch<T4>? matcher4 = null) { }
        public bool HasReturnValue { get; }
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public Mockolate.Parameters.IParameterMatch<T1>? GetMatcher1() { }
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public Mockolate.Parameters.IParameterMatch<T2>? GetMatcher2() { }
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public Mockolate.Parameters.IParameterMatch<T3>? GetMatcher3() { }
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public Mockolate.Parameters.IParameterMatch<T4>? GetMatcher4() { }
        public TReturn Invoke(T1 value1, T2 value2, T3 value3, T4 value4, System.Func<TReturn>? defaultFactory = null) { }
        public bool Matches(T1 value1, T2 value2, T3 value3, T4 value4) { }
        protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        public bool SkipBaseClass(Mockolate.MockBehavior behavior) { }
        public override string ToString() { }
    }
    public sealed class RefStructVoidMethodSetup<T> : Mockolate.Setup.MethodSetup, Mockolate.Setup.IMethodSetup, Mockolate.Setup.IRefStructVoidMethodSetup<T>, Mockolate.Setup.ISetup where T : allows ref struct
    {
        public RefStructVoidMethodSetup(string name, Mockolate.Parameters.IParameterMatch<T>? matcher = null) { }
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public Mockolate.Parameters.IParameterMatch<T>? GetMatcher1() { }
        public void Invoke(T value) { }
        public bool Matches(T value) { }
        protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        public bool SkipBaseClass(Mockolate.MockBehavior behavior) { }
        public override string ToString() { }
    }
    public sealed class RefStructVoidMethodSetup<T1, T2> : Mockolate.Setup.MethodSetup, Mockolate.Setup.IMethodSetup, Mockolate.Setup.IRefStructVoidMethodSetup<T1, T2>, Mockolate.Setup.ISetup where T1 : allows ref struct where T2 : allows ref struct
    {
        public RefStructVoidMethodSetup(string name, Mockolate.Parameters.IParameterMatch<T1>? matcher1 = null, Mockolate.Parameters.IParameterMatch<T2>? matcher2 = null) { }
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public Mockolate.Parameters.IParameterMatch<T1>? GetMatcher1() { }
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public Mockolate.Parameters.IParameterMatch<T2>? GetMatcher2() { }
        public void Invoke(T1 value1, T2 value2) { }
        public bool Matches(T1 value1, T2 value2) { }
        protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        public bool SkipBaseClass(Mockolate.MockBehavior behavior) { }
        public override string ToString() { }
    }
    public sealed class RefStructVoidMethodSetup<T1, T2, T3> : Mockolate.Setup.MethodSetup, Mockolate.Setup.IMethodSetup, Mockolate.Setup.IRefStructVoidMethodSetup<T1, T2, T3>, Mockolate.Setup.ISetup where T1 : allows ref struct where T2 : allows ref struct where T3 : allows ref struct
    {
        public RefStructVoidMethodSetup(string name, Mockolate.Parameters.IParameterMatch<T1>? matcher1 = null, Mockolate.Parameters.IParameterMatch<T2>? matcher2 = null, Mockolate.Parameters.IParameterMatch<T3>? matcher3 = null) { }
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public Mockolate.Parameters.IParameterMatch<T1>? GetMatcher1() { }
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public Mockolate.Parameters.IParameterMatch<T2>? GetMatcher2() { }
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public Mockolate.Parameters.IParameterMatch<T3>? GetMatcher3() { }
        public void Invoke(T1 value1, T2 value2, T3 value3) { }
        public bool Matches(T1 value1, T2 value2, T3 value3) { }
        protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        public bool SkipBaseClass(Mockolate.MockBehavior behavior) { }
        public override string ToString() { }
    }
    public sealed class RefStructVoidMethodSetup<T1, T2, T3, T4> : Mockolate.Setup.MethodSetup, Mockolate.Setup.IMethodSetup, Mockolate.Setup.IRefStructVoidMethodSetup<T1, T2, T3, T4>, Mockolate.Setup.ISetup where T1 : allows ref struct where T2 : allows ref struct where T3 : allows ref struct where T4 : allows ref struct
    {
        public RefStructVoidMethodSetup(string name, Mockolate.Parameters.IParameterMatch<T1>? matcher1 = null, Mockolate.Parameters.IParameterMatch<T2>? matcher2 = null, Mockolate.Parameters.IParameterMatch<T3>? matcher3 = null, Mockolate.Parameters.IParameterMatch<T4>? matcher4 = null) { }
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public Mockolate.Parameters.IParameterMatch<T1>? GetMatcher1() { }
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public Mockolate.Parameters.IParameterMatch<T2>? GetMatcher2() { }
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public Mockolate.Parameters.IParameterMatch<T3>? GetMatcher3() { }
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public Mockolate.Parameters.IParameterMatch<T4>? GetMatcher4() { }
        public void Invoke(T1 value1, T2 value2, T3 value3, T4 value4) { }
        public bool Matches(T1 value1, T2 value2, T3 value3, T4 value4) { }
        protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        public bool SkipBaseClass(Mockolate.MockBehavior behavior) { }
        public override string ToString() { }
    }
    public abstract class ReturnMethodSetup<TReturn> : Mockolate.Setup.MethodSetup, Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<TReturn>, Mockolate.Setup.IReturnMethodSetupCallbackBuilder<TReturn>, Mockolate.Setup.IReturnMethodSetupCallbackWhenBuilder<TReturn>, Mockolate.Setup.IReturnMethodSetupParallelCallbackBuilder<TReturn>, Mockolate.Setup.IReturnMethodSetupReturnBuilder<TReturn>, Mockolate.Setup.IReturnMethodSetupReturnWhenBuilder<TReturn>, Mockolate.Setup.ISetup
    {
        protected ReturnMethodSetup(Mockolate.Internals.MockRegistry mockRegistry, string name) { }
        public bool HasReturnCallbacks { get; }
        public abstract bool Matches();
        protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        public bool SkipBaseClass(Mockolate.MockBehavior behavior) { }
        public virtual void TriggerCallbacks() { }
        public bool TryGetReturnValue(out TReturn returnValue) { }
        public class WithParameterCollection : Mockolate.Setup.ReturnMethodSetup<TReturn>
        {
            public WithParameterCollection(Mockolate.Internals.MockRegistry mockRegistry, string name) { }
            public override bool Matches() { }
            public override string ToString() { }
        }
    }
    public abstract class ReturnMethodSetup<TReturn, T1> : Mockolate.Setup.MethodSetup, Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<TReturn, T1>, Mockolate.Setup.IReturnMethodSetupCallbackBuilder<TReturn, T1>, Mockolate.Setup.IReturnMethodSetupCallbackWhenBuilder<TReturn, T1>, Mockolate.Setup.IReturnMethodSetupParallelCallbackBuilder<TReturn, T1>, Mockolate.Setup.IReturnMethodSetupReturnBuilder<TReturn, T1>, Mockolate.Setup.IReturnMethodSetupReturnWhenBuilder<TReturn, T1>, Mockolate.Setup.IReturnMethodSetupWithCallback<TReturn, T1>, Mockolate.Setup.ISetup
    {
        protected ReturnMethodSetup(Mockolate.Internals.MockRegistry mockRegistry, string name) { }
        public bool HasReturnCallbacks { get; }
        public abstract bool Matches(T1 p1Value);
        protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        public bool SkipBaseClass(Mockolate.MockBehavior behavior) { }
        public virtual void TriggerCallbacks(T1 parameter1) { }
        public bool TryGetReturnValue(T1 p1, out TReturn returnValue) { }
        public class WithLiteralValues : Mockolate.Setup.ReturnMethodSetup<TReturn, T1>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<TReturn, T1>, Mockolate.Setup.IReturnMethodSetupParameterIgnorer<TReturn, T1>, Mockolate.Setup.IReturnMethodSetupWithCallback<TReturn, T1>, Mockolate.Setup.ISetup
        {
            public WithLiteralValues(Mockolate.Internals.MockRegistry mockRegistry, string name, T1 value1) { }
            public override bool Matches(T1 p1Value) { }
            public override string ToString() { }
        }
        public class WithParameterCollection : Mockolate.Setup.ReturnMethodSetup<TReturn, T1>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<TReturn, T1>, Mockolate.Setup.IReturnMethodSetupParameterIgnorer<TReturn, T1>, Mockolate.Setup.IReturnMethodSetupWithCallback<TReturn, T1>, Mockolate.Setup.ISetup
        {
            public WithParameterCollection(Mockolate.Internals.MockRegistry mockRegistry, string name, Mockolate.Parameters.IParameterMatch<T1> parameter1) { }
            public Mockolate.Parameters.IParameterMatch<T1> Parameter1 { get; }
            public override bool Matches(T1 p1Value) { }
            public override string ToString() { }
            public override void TriggerCallbacks(T1 parameter1) { }
        }
        public class WithParameters : Mockolate.Setup.ReturnMethodSetup<TReturn, T1>
        {
            public WithParameters(Mockolate.Internals.MockRegistry mockRegistry, string name, Mockolate.Parameters.IParameters parameters, string parameterName1) { }
            public override bool Matches(T1 p1Value) { }
            public override string ToString() { }
        }
    }
    public abstract class ReturnMethodSetup<TReturn, T1, T2> : Mockolate.Setup.MethodSetup, Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<TReturn, T1, T2>, Mockolate.Setup.IReturnMethodSetupCallbackBuilder<TReturn, T1, T2>, Mockolate.Setup.IReturnMethodSetupCallbackWhenBuilder<TReturn, T1, T2>, Mockolate.Setup.IReturnMethodSetupParallelCallbackBuilder<TReturn, T1, T2>, Mockolate.Setup.IReturnMethodSetupReturnBuilder<TReturn, T1, T2>, Mockolate.Setup.IReturnMethodSetupReturnWhenBuilder<TReturn, T1, T2>, Mockolate.Setup.IReturnMethodSetupWithCallback<TReturn, T1, T2>, Mockolate.Setup.ISetup
    {
        protected ReturnMethodSetup(Mockolate.Internals.MockRegistry mockRegistry, string name) { }
        public bool HasReturnCallbacks { get; }
        public abstract bool Matches(T1 p1Value, T2 p2Value);
        protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        public bool SkipBaseClass(Mockolate.MockBehavior behavior) { }
        public virtual void TriggerCallbacks(T1 parameter1, T2 parameter2) { }
        public bool TryGetReturnValue(T1 p1, T2 p2, out TReturn returnValue) { }
        public class WithLiteralValues : Mockolate.Setup.ReturnMethodSetup<TReturn, T1, T2>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<TReturn, T1, T2>, Mockolate.Setup.IReturnMethodSetupParameterIgnorer<TReturn, T1, T2>, Mockolate.Setup.IReturnMethodSetupWithCallback<TReturn, T1, T2>, Mockolate.Setup.ISetup
        {
            public WithLiteralValues(Mockolate.Internals.MockRegistry mockRegistry, string name, T1 value1, T2 value2) { }
            public override bool Matches(T1 p1Value, T2 p2Value) { }
            public override string ToString() { }
        }
        public class WithParameterCollection : Mockolate.Setup.ReturnMethodSetup<TReturn, T1, T2>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<TReturn, T1, T2>, Mockolate.Setup.IReturnMethodSetupParameterIgnorer<TReturn, T1, T2>, Mockolate.Setup.IReturnMethodSetupWithCallback<TReturn, T1, T2>, Mockolate.Setup.ISetup
        {
            public WithParameterCollection(Mockolate.Internals.MockRegistry mockRegistry, string name, Mockolate.Parameters.IParameterMatch<T1> parameter1, Mockolate.Parameters.IParameterMatch<T2> parameter2) { }
            public Mockolate.Parameters.IParameterMatch<T1> Parameter1 { get; }
            public Mockolate.Parameters.IParameterMatch<T2> Parameter2 { get; }
            public override bool Matches(T1 p1Value, T2 p2Value) { }
            public override string ToString() { }
            public override void TriggerCallbacks(T1 parameter1, T2 parameter2) { }
        }
        public class WithParameters : Mockolate.Setup.ReturnMethodSetup<TReturn, T1, T2>
        {
            public WithParameters(Mockolate.Internals.MockRegistry mockRegistry, string name, Mockolate.Parameters.IParameters parameters, string parameterName1, string parameterName2) { }
            public override bool Matches(T1 p1Value, T2 p2Value) { }
            public override string ToString() { }
        }
    }
    public abstract class ReturnMethodSetup<TReturn, T1, T2, T3> : Mockolate.Setup.MethodSetup, Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<TReturn, T1, T2, T3>, Mockolate.Setup.IReturnMethodSetupCallbackBuilder<TReturn, T1, T2, T3>, Mockolate.Setup.IReturnMethodSetupCallbackWhenBuilder<TReturn, T1, T2, T3>, Mockolate.Setup.IReturnMethodSetupParallelCallbackBuilder<TReturn, T1, T2, T3>, Mockolate.Setup.IReturnMethodSetupReturnBuilder<TReturn, T1, T2, T3>, Mockolate.Setup.IReturnMethodSetupReturnWhenBuilder<TReturn, T1, T2, T3>, Mockolate.Setup.IReturnMethodSetupWithCallback<TReturn, T1, T2, T3>, Mockolate.Setup.ISetup
    {
        protected ReturnMethodSetup(Mockolate.Internals.MockRegistry mockRegistry, string name) { }
        public bool HasReturnCallbacks { get; }
        public abstract bool Matches(T1 p1Value, T2 p2Value, T3 p3Value);
        protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        public bool SkipBaseClass(Mockolate.MockBehavior behavior) { }
        public virtual void TriggerCallbacks(T1 parameter1, T2 parameter2, T3 parameter3) { }
        public bool TryGetReturnValue(T1 p1, T2 p2, T3 p3, out TReturn returnValue) { }
        public class WithLiteralValues : Mockolate.Setup.ReturnMethodSetup<TReturn, T1, T2, T3>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<TReturn, T1, T2, T3>, Mockolate.Setup.IReturnMethodSetupParameterIgnorer<TReturn, T1, T2, T3>, Mockolate.Setup.IReturnMethodSetupWithCallback<TReturn, T1, T2, T3>, Mockolate.Setup.ISetup
        {
            public WithLiteralValues(Mockolate.Internals.MockRegistry mockRegistry, string name, T1 value1, T2 value2, T3 value3) { }
            public override bool Matches(T1 p1Value, T2 p2Value, T3 p3Value) { }
            public override string ToString() { }
        }
        public class WithParameterCollection : Mockolate.Setup.ReturnMethodSetup<TReturn, T1, T2, T3>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<TReturn, T1, T2, T3>, Mockolate.Setup.IReturnMethodSetupParameterIgnorer<TReturn, T1, T2, T3>, Mockolate.Setup.IReturnMethodSetupWithCallback<TReturn, T1, T2, T3>, Mockolate.Setup.ISetup
        {
            public WithParameterCollection(Mockolate.Internals.MockRegistry mockRegistry, string name, Mockolate.Parameters.IParameterMatch<T1> parameter1, Mockolate.Parameters.IParameterMatch<T2> parameter2, Mockolate.Parameters.IParameterMatch<T3> parameter3) { }
            public Mockolate.Parameters.IParameterMatch<T1> Parameter1 { get; }
            public Mockolate.Parameters.IParameterMatch<T2> Parameter2 { get; }
            public Mockolate.Parameters.IParameterMatch<T3> Parameter3 { get; }
            public override bool Matches(T1 p1Value, T2 p2Value, T3 p3Value) { }
            public override string ToString() { }
            public override void TriggerCallbacks(T1 parameter1, T2 parameter2, T3 parameter3) { }
        }
        public class WithParameters : Mockolate.Setup.ReturnMethodSetup<TReturn, T1, T2, T3>
        {
            public WithParameters(Mockolate.Internals.MockRegistry mockRegistry, string name, Mockolate.Parameters.IParameters parameters, string parameterName1, string parameterName2, string parameterName3) { }
            public override bool Matches(T1 p1Value, T2 p2Value, T3 p3Value) { }
            public override string ToString() { }
        }
    }
    public abstract class ReturnMethodSetup<TReturn, T1, T2, T3, T4> : Mockolate.Setup.MethodSetup, Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<TReturn, T1, T2, T3, T4>, Mockolate.Setup.IReturnMethodSetupCallbackBuilder<TReturn, T1, T2, T3, T4>, Mockolate.Setup.IReturnMethodSetupCallbackWhenBuilder<TReturn, T1, T2, T3, T4>, Mockolate.Setup.IReturnMethodSetupParallelCallbackBuilder<TReturn, T1, T2, T3, T4>, Mockolate.Setup.IReturnMethodSetupReturnBuilder<TReturn, T1, T2, T3, T4>, Mockolate.Setup.IReturnMethodSetupReturnWhenBuilder<TReturn, T1, T2, T3, T4>, Mockolate.Setup.IReturnMethodSetupWithCallback<TReturn, T1, T2, T3, T4>, Mockolate.Setup.ISetup
    {
        protected ReturnMethodSetup(Mockolate.Internals.MockRegistry mockRegistry, string name) { }
        public bool HasReturnCallbacks { get; }
        public abstract bool Matches(T1 p1Value, T2 p2Value, T3 p3Value, T4 p4Value);
        protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        public bool SkipBaseClass(Mockolate.MockBehavior behavior) { }
        public virtual void TriggerCallbacks(T1 parameter1, T2 parameter2, T3 parameter3, T4 parameter4) { }
        public bool TryGetReturnValue(T1 p1, T2 p2, T3 p3, T4 p4, out TReturn returnValue) { }
        public class WithLiteralValues : Mockolate.Setup.ReturnMethodSetup<TReturn, T1, T2, T3, T4>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<TReturn, T1, T2, T3, T4>, Mockolate.Setup.IReturnMethodSetupParameterIgnorer<TReturn, T1, T2, T3, T4>, Mockolate.Setup.IReturnMethodSetupWithCallback<TReturn, T1, T2, T3, T4>, Mockolate.Setup.ISetup
        {
            public WithLiteralValues(Mockolate.Internals.MockRegistry mockRegistry, string name, T1 value1, T2 value2, T3 value3, T4 value4) { }
            public override bool Matches(T1 p1Value, T2 p2Value, T3 p3Value, T4 p4Value) { }
            public override string ToString() { }
        }
        public class WithParameterCollection : Mockolate.Setup.ReturnMethodSetup<TReturn, T1, T2, T3, T4>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.IReturnMethodSetup<TReturn, T1, T2, T3, T4>, Mockolate.Setup.IReturnMethodSetupParameterIgnorer<TReturn, T1, T2, T3, T4>, Mockolate.Setup.IReturnMethodSetupWithCallback<TReturn, T1, T2, T3, T4>, Mockolate.Setup.ISetup
        {
            public WithParameterCollection(Mockolate.Internals.MockRegistry mockRegistry, string name, Mockolate.Parameters.IParameterMatch<T1> parameter1, Mockolate.Parameters.IParameterMatch<T2> parameter2, Mockolate.Parameters.IParameterMatch<T3> parameter3, Mockolate.Parameters.IParameterMatch<T4> parameter4) { }
            public Mockolate.Parameters.IParameterMatch<T1> Parameter1 { get; }
            public Mockolate.Parameters.IParameterMatch<T2> Parameter2 { get; }
            public Mockolate.Parameters.IParameterMatch<T3> Parameter3 { get; }
            public Mockolate.Parameters.IParameterMatch<T4> Parameter4 { get; }
            public override bool Matches(T1 p1Value, T2 p2Value, T3 p3Value, T4 p4Value) { }
            public override string ToString() { }
            public override void TriggerCallbacks(T1 parameter1, T2 parameter2, T3 parameter3, T4 parameter4) { }
        }
        public class WithParameters : Mockolate.Setup.ReturnMethodSetup<TReturn, T1, T2, T3, T4>
        {
            public WithParameters(Mockolate.Internals.MockRegistry mockRegistry, string name, Mockolate.Parameters.IParameters parameters, string parameterName1, string parameterName2, string parameterName3, string parameterName4) { }
            public override bool Matches(T1 p1Value, T2 p2Value, T3 p3Value, T4 p4Value) { }
            public override string ToString() { }
        }
    }
    public class SpanWrapper<T>
    {
        public SpanWrapper(System.Span<T> span) { }
        public T[] SpanValues { get; }
        public override bool Equals(object? obj) { }
        public override int GetHashCode() { }
        public override string ToString() { }
        public static implicit operator Mockolate.Setup.SpanWrapper<T>(System.Span<T> span) { }
        public static implicit operator System.Span<T>(Mockolate.Setup.SpanWrapper<T>? wrapper) { }
    }
    public abstract class VoidMethodSetup : Mockolate.Setup.MethodSetup, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup, Mockolate.Setup.IVoidMethodSetupCallbackBuilder, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder, Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder, Mockolate.Setup.IVoidMethodSetupReturnBuilder, Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder
    {
        protected VoidMethodSetup(Mockolate.Internals.MockRegistry mockRegistry, string name) { }
        public abstract bool Matches();
        protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        public bool SkipBaseClass(Mockolate.MockBehavior behavior) { }
        public void TriggerCallbacks() { }
        public class WithParameterCollection : Mockolate.Setup.VoidMethodSetup
        {
            public WithParameterCollection(Mockolate.Internals.MockRegistry mockRegistry, string name) { }
            public override bool Matches() { }
            public override string ToString() { }
        }
        public class WithParameterCollectionForAnyTypeArguments : Mockolate.Setup.VoidMethodSetup.WithParameterCollection, Mockolate.Internals.IMethodSetupForAnyTypeArguments, Mockolate.Setup.IGenericMethodSetup, Mockolate.Setup.IGenericMethodSetupCallbackBuilder, Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder, Mockolate.Setup.IGenericMethodSetupParallelCallbackBuilder, Mockolate.Setup.IGenericMethodSetupReturnBuilder, Mockolate.Setup.IGenericMethodSetupReturnWhenBuilder, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVerifiableMethodSetup, Mockolate.Setup.IVoidMethodSetup, Mockolate.Setup.IVoidMethodSetupCallbackBuilder, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder, Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder, Mockolate.Setup.IVoidMethodSetupReturnBuilder, Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder
        {
            public WithParameterCollectionForAnyTypeArguments(Mockolate.Internals.MockRegistry mockRegistry, string name) { }
            protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        }
    }
    public abstract class VoidMethodSetup<T1> : Mockolate.Setup.MethodSetup, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<T1>, Mockolate.Setup.IVoidMethodSetupCallbackBuilder<T1>, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<T1>, Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder<T1>, Mockolate.Setup.IVoidMethodSetupReturnBuilder<T1>, Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<T1>, Mockolate.Setup.IVoidMethodSetupWithCallback<T1>
    {
        protected VoidMethodSetup(Mockolate.Internals.MockRegistry mockRegistry, string name) { }
        public abstract bool Matches(T1 p1Value);
        protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        public bool SkipBaseClass(Mockolate.MockBehavior behavior) { }
        public virtual void TriggerCallbacks(T1 parameter1) { }
        public class WithLiteralValues : Mockolate.Setup.VoidMethodSetup<T1>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<T1>, Mockolate.Setup.IVoidMethodSetupParameterIgnorer<T1>, Mockolate.Setup.IVoidMethodSetupWithCallback<T1>
        {
            public WithLiteralValues(Mockolate.Internals.MockRegistry mockRegistry, string name, T1 value1) { }
            public override bool Matches(T1 p1Value) { }
            public override string ToString() { }
        }
        public class WithParameterCollection : Mockolate.Setup.VoidMethodSetup<T1>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<T1>, Mockolate.Setup.IVoidMethodSetupParameterIgnorer<T1>, Mockolate.Setup.IVoidMethodSetupWithCallback<T1>
        {
            public WithParameterCollection(Mockolate.Internals.MockRegistry mockRegistry, string name, Mockolate.Parameters.IParameterMatch<T1> parameter1) { }
            public Mockolate.Parameters.IParameterMatch<T1> Parameter1 { get; }
            public override bool Matches(T1 p1Value) { }
            public override string ToString() { }
            public override void TriggerCallbacks(T1 parameter1) { }
        }
        public class WithParameterCollectionForAnyTypeArguments : Mockolate.Setup.VoidMethodSetup<T1>.WithParameterCollection, Mockolate.Internals.IMethodSetupForAnyTypeArguments, Mockolate.Setup.IGenericMethodSetup<T1>, Mockolate.Setup.IGenericMethodSetupCallbackBuilder<T1>, Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder<T1>, Mockolate.Setup.IGenericMethodSetupParallelCallbackBuilder<T1>, Mockolate.Setup.IGenericMethodSetupReturnBuilder<T1>, Mockolate.Setup.IGenericMethodSetupReturnWhenBuilder<T1>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVerifiableMethodSetup, Mockolate.Setup.IVoidMethodSetup<T1>, Mockolate.Setup.IVoidMethodSetupCallbackBuilder<T1>, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<T1>, Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder<T1>, Mockolate.Setup.IVoidMethodSetupReturnBuilder<T1>, Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<T1>, Mockolate.Setup.IVoidMethodSetupWithCallback<T1>
        {
            public WithParameterCollectionForAnyTypeArguments(Mockolate.Internals.MockRegistry mockRegistry, string name, System.Func<Mockolate.Internals.IMethodInvocationParameters, bool>? isCallOf, Mockolate.Parameters.IParameterMatch<T1> parameter1) { }
            protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        }
        public class WithParameters : Mockolate.Setup.VoidMethodSetup<T1>
        {
            public WithParameters(Mockolate.Internals.MockRegistry mockRegistry, string name, Mockolate.Parameters.IParameters parameters, string parameterName1) { }
            public override bool Matches(T1 p1Value) { }
            public override string ToString() { }
        }
        public class WithParametersForAnyTypeArguments : Mockolate.Setup.VoidMethodSetup<T1>.WithParameters, Mockolate.Internals.IMethodSetupForAnyTypeArguments, Mockolate.Setup.IGenericMethodSetup<T1>, Mockolate.Setup.IGenericMethodSetupCallbackBuilder<T1>, Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder<T1>, Mockolate.Setup.IGenericMethodSetupParallelCallbackBuilder<T1>, Mockolate.Setup.IGenericMethodSetupReturnBuilder<T1>, Mockolate.Setup.IGenericMethodSetupReturnWhenBuilder<T1>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVerifiableMethodSetup, Mockolate.Setup.IVoidMethodSetup<T1>, Mockolate.Setup.IVoidMethodSetupCallbackBuilder<T1>, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<T1>, Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder<T1>, Mockolate.Setup.IVoidMethodSetupReturnBuilder<T1>, Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<T1>, Mockolate.Setup.IVoidMethodSetupWithCallback<T1>
        {
            public WithParametersForAnyTypeArguments(Mockolate.Internals.MockRegistry mockRegistry, string name, System.Func<Mockolate.Internals.IMethodInvocationParameters, bool>? isCallOf, Mockolate.Parameters.IParameters parameters, string parameterName1) { }
            protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        }
    }
    public abstract class VoidMethodSetup<T1, T2> : Mockolate.Setup.MethodSetup, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<T1, T2>, Mockolate.Setup.IVoidMethodSetupCallbackBuilder<T1, T2>, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<T1, T2>, Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder<T1, T2>, Mockolate.Setup.IVoidMethodSetupReturnBuilder<T1, T2>, Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<T1, T2>, Mockolate.Setup.IVoidMethodSetupWithCallback<T1, T2>
    {
        protected VoidMethodSetup(Mockolate.Internals.MockRegistry mockRegistry, string name) { }
        public abstract bool Matches(T1 p1Value, T2 p2Value);
        protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        public bool SkipBaseClass(Mockolate.MockBehavior behavior) { }
        public virtual void TriggerCallbacks(T1 parameter1, T2 parameter2) { }
        public class WithLiteralValues : Mockolate.Setup.VoidMethodSetup<T1, T2>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<T1, T2>, Mockolate.Setup.IVoidMethodSetupParameterIgnorer<T1, T2>, Mockolate.Setup.IVoidMethodSetupWithCallback<T1, T2>
        {
            public WithLiteralValues(Mockolate.Internals.MockRegistry mockRegistry, string name, T1 value1, T2 value2) { }
            public override bool Matches(T1 p1Value, T2 p2Value) { }
            public override string ToString() { }
        }
        public class WithParameterCollection : Mockolate.Setup.VoidMethodSetup<T1, T2>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<T1, T2>, Mockolate.Setup.IVoidMethodSetupParameterIgnorer<T1, T2>, Mockolate.Setup.IVoidMethodSetupWithCallback<T1, T2>
        {
            public WithParameterCollection(Mockolate.Internals.MockRegistry mockRegistry, string name, Mockolate.Parameters.IParameterMatch<T1> parameter1, Mockolate.Parameters.IParameterMatch<T2> parameter2) { }
            public Mockolate.Parameters.IParameterMatch<T1> Parameter1 { get; }
            public Mockolate.Parameters.IParameterMatch<T2> Parameter2 { get; }
            public override bool Matches(T1 p1Value, T2 p2Value) { }
            public override string ToString() { }
            public override void TriggerCallbacks(T1 parameter1, T2 parameter2) { }
        }
        public class WithParameterCollectionForAnyTypeArguments : Mockolate.Setup.VoidMethodSetup<T1, T2>.WithParameterCollection, Mockolate.Internals.IMethodSetupForAnyTypeArguments, Mockolate.Setup.IGenericMethodSetup<T1, T2>, Mockolate.Setup.IGenericMethodSetupCallbackBuilder<T1, T2>, Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder<T1, T2>, Mockolate.Setup.IGenericMethodSetupParallelCallbackBuilder<T1, T2>, Mockolate.Setup.IGenericMethodSetupReturnBuilder<T1, T2>, Mockolate.Setup.IGenericMethodSetupReturnWhenBuilder<T1, T2>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVerifiableMethodSetup, Mockolate.Setup.IVoidMethodSetup<T1, T2>, Mockolate.Setup.IVoidMethodSetupCallbackBuilder<T1, T2>, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<T1, T2>, Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder<T1, T2>, Mockolate.Setup.IVoidMethodSetupReturnBuilder<T1, T2>, Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<T1, T2>, Mockolate.Setup.IVoidMethodSetupWithCallback<T1, T2>
        {
            public WithParameterCollectionForAnyTypeArguments(Mockolate.Internals.MockRegistry mockRegistry, string name, System.Func<Mockolate.Internals.IMethodInvocationParameters, bool>? isCallOf, Mockolate.Parameters.IParameterMatch<T1> parameter1, Mockolate.Parameters.IParameterMatch<T2> parameter2) { }
            protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        }
        public class WithParameters : Mockolate.Setup.VoidMethodSetup<T1, T2>
        {
            public WithParameters(Mockolate.Internals.MockRegistry mockRegistry, string name, Mockolate.Parameters.IParameters parameters, string parameterName1, string parameterName2) { }
            public override bool Matches(T1 p1Value, T2 p2Value) { }
            public override string ToString() { }
        }
        public class WithParametersForAnyTypeArguments : Mockolate.Setup.VoidMethodSetup<T1, T2>.WithParameters, Mockolate.Internals.IMethodSetupForAnyTypeArguments, Mockolate.Setup.IGenericMethodSetup<T1, T2>, Mockolate.Setup.IGenericMethodSetupCallbackBuilder<T1, T2>, Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder<T1, T2>, Mockolate.Setup.IGenericMethodSetupParallelCallbackBuilder<T1, T2>, Mockolate.Setup.IGenericMethodSetupReturnBuilder<T1, T2>, Mockolate.Setup.IGenericMethodSetupReturnWhenBuilder<T1, T2>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVerifiableMethodSetup, Mockolate.Setup.IVoidMethodSetup<T1, T2>, Mockolate.Setup.IVoidMethodSetupCallbackBuilder<T1, T2>, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<T1, T2>, Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder<T1, T2>, Mockolate.Setup.IVoidMethodSetupReturnBuilder<T1, T2>, Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<T1, T2>, Mockolate.Setup.IVoidMethodSetupWithCallback<T1, T2>
        {
            public WithParametersForAnyTypeArguments(Mockolate.Internals.MockRegistry mockRegistry, string name, System.Func<Mockolate.Internals.IMethodInvocationParameters, bool>? isCallOf, Mockolate.Parameters.IParameters parameters, string parameterName1, string parameterName2) { }
            protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        }
    }
    public abstract class VoidMethodSetup<T1, T2, T3> : Mockolate.Setup.MethodSetup, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<T1, T2, T3>, Mockolate.Setup.IVoidMethodSetupCallbackBuilder<T1, T2, T3>, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<T1, T2, T3>, Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder<T1, T2, T3>, Mockolate.Setup.IVoidMethodSetupReturnBuilder<T1, T2, T3>, Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<T1, T2, T3>, Mockolate.Setup.IVoidMethodSetupWithCallback<T1, T2, T3>
    {
        protected VoidMethodSetup(Mockolate.Internals.MockRegistry mockRegistry, string name) { }
        public abstract bool Matches(T1 p1Value, T2 p2Value, T3 p3Value);
        protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        public bool SkipBaseClass(Mockolate.MockBehavior behavior) { }
        public virtual void TriggerCallbacks(T1 parameter1, T2 parameter2, T3 parameter3) { }
        public class WithLiteralValues : Mockolate.Setup.VoidMethodSetup<T1, T2, T3>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<T1, T2, T3>, Mockolate.Setup.IVoidMethodSetupParameterIgnorer<T1, T2, T3>, Mockolate.Setup.IVoidMethodSetupWithCallback<T1, T2, T3>
        {
            public WithLiteralValues(Mockolate.Internals.MockRegistry mockRegistry, string name, T1 value1, T2 value2, T3 value3) { }
            public override bool Matches(T1 p1Value, T2 p2Value, T3 p3Value) { }
            public override string ToString() { }
        }
        public class WithParameterCollection : Mockolate.Setup.VoidMethodSetup<T1, T2, T3>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<T1, T2, T3>, Mockolate.Setup.IVoidMethodSetupParameterIgnorer<T1, T2, T3>, Mockolate.Setup.IVoidMethodSetupWithCallback<T1, T2, T3>
        {
            public WithParameterCollection(Mockolate.Internals.MockRegistry mockRegistry, string name, Mockolate.Parameters.IParameterMatch<T1> parameter1, Mockolate.Parameters.IParameterMatch<T2> parameter2, Mockolate.Parameters.IParameterMatch<T3> parameter3) { }
            public Mockolate.Parameters.IParameterMatch<T1> Parameter1 { get; }
            public Mockolate.Parameters.IParameterMatch<T2> Parameter2 { get; }
            public Mockolate.Parameters.IParameterMatch<T3> Parameter3 { get; }
            public override bool Matches(T1 p1Value, T2 p2Value, T3 p3Value) { }
            public override string ToString() { }
            public override void TriggerCallbacks(T1 parameter1, T2 parameter2, T3 parameter3) { }
        }
        public class WithParameterCollectionForAnyTypeArguments : Mockolate.Setup.VoidMethodSetup<T1, T2, T3>.WithParameterCollection, Mockolate.Internals.IMethodSetupForAnyTypeArguments, Mockolate.Setup.IGenericMethodSetup<T1, T2, T3>, Mockolate.Setup.IGenericMethodSetupCallbackBuilder<T1, T2, T3>, Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3>, Mockolate.Setup.IGenericMethodSetupParallelCallbackBuilder<T1, T2, T3>, Mockolate.Setup.IGenericMethodSetupReturnBuilder<T1, T2, T3>, Mockolate.Setup.IGenericMethodSetupReturnWhenBuilder<T1, T2, T3>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVerifiableMethodSetup, Mockolate.Setup.IVoidMethodSetup<T1, T2, T3>, Mockolate.Setup.IVoidMethodSetupCallbackBuilder<T1, T2, T3>, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<T1, T2, T3>, Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder<T1, T2, T3>, Mockolate.Setup.IVoidMethodSetupReturnBuilder<T1, T2, T3>, Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<T1, T2, T3>, Mockolate.Setup.IVoidMethodSetupWithCallback<T1, T2, T3>
        {
            public WithParameterCollectionForAnyTypeArguments(Mockolate.Internals.MockRegistry mockRegistry, string name, System.Func<Mockolate.Internals.IMethodInvocationParameters, bool>? isCallOf, Mockolate.Parameters.IParameterMatch<T1> parameter1, Mockolate.Parameters.IParameterMatch<T2> parameter2, Mockolate.Parameters.IParameterMatch<T3> parameter3) { }
            protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        }
        public class WithParameters : Mockolate.Setup.VoidMethodSetup<T1, T2, T3>
        {
            public WithParameters(Mockolate.Internals.MockRegistry mockRegistry, string name, Mockolate.Parameters.IParameters parameters, string parameterName1, string parameterName2, string parameterName3) { }
            public override bool Matches(T1 p1Value, T2 p2Value, T3 p3Value) { }
            public override string ToString() { }
        }
        public class WithParametersForAnyTypeArguments : Mockolate.Setup.VoidMethodSetup<T1, T2, T3>.WithParameters, Mockolate.Internals.IMethodSetupForAnyTypeArguments, Mockolate.Setup.IGenericMethodSetup<T1, T2, T3>, Mockolate.Setup.IGenericMethodSetupCallbackBuilder<T1, T2, T3>, Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3>, Mockolate.Setup.IGenericMethodSetupParallelCallbackBuilder<T1, T2, T3>, Mockolate.Setup.IGenericMethodSetupReturnBuilder<T1, T2, T3>, Mockolate.Setup.IGenericMethodSetupReturnWhenBuilder<T1, T2, T3>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVerifiableMethodSetup, Mockolate.Setup.IVoidMethodSetup<T1, T2, T3>, Mockolate.Setup.IVoidMethodSetupCallbackBuilder<T1, T2, T3>, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<T1, T2, T3>, Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder<T1, T2, T3>, Mockolate.Setup.IVoidMethodSetupReturnBuilder<T1, T2, T3>, Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<T1, T2, T3>, Mockolate.Setup.IVoidMethodSetupWithCallback<T1, T2, T3>
        {
            public WithParametersForAnyTypeArguments(Mockolate.Internals.MockRegistry mockRegistry, string name, System.Func<Mockolate.Internals.IMethodInvocationParameters, bool>? isCallOf, Mockolate.Parameters.IParameters parameters, string parameterName1, string parameterName2, string parameterName3) { }
            protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        }
    }
    public abstract class VoidMethodSetup<T1, T2, T3, T4> : Mockolate.Setup.MethodSetup, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<T1, T2, T3, T4>, Mockolate.Setup.IVoidMethodSetupCallbackBuilder<T1, T2, T3, T4>, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<T1, T2, T3, T4>, Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder<T1, T2, T3, T4>, Mockolate.Setup.IVoidMethodSetupReturnBuilder<T1, T2, T3, T4>, Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<T1, T2, T3, T4>, Mockolate.Setup.IVoidMethodSetupWithCallback<T1, T2, T3, T4>
    {
        protected VoidMethodSetup(Mockolate.Internals.MockRegistry mockRegistry, string name) { }
        public abstract bool Matches(T1 p1Value, T2 p2Value, T3 p3Value, T4 p4Value);
        protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        public bool SkipBaseClass(Mockolate.MockBehavior behavior) { }
        public virtual void TriggerCallbacks(T1 parameter1, T2 parameter2, T3 parameter3, T4 parameter4) { }
        public class WithLiteralValues : Mockolate.Setup.VoidMethodSetup<T1, T2, T3, T4>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<T1, T2, T3, T4>, Mockolate.Setup.IVoidMethodSetupParameterIgnorer<T1, T2, T3, T4>, Mockolate.Setup.IVoidMethodSetupWithCallback<T1, T2, T3, T4>
        {
            public WithLiteralValues(Mockolate.Internals.MockRegistry mockRegistry, string name, T1 value1, T2 value2, T3 value3, T4 value4) { }
            public override bool Matches(T1 p1Value, T2 p2Value, T3 p3Value, T4 p4Value) { }
            public override string ToString() { }
        }
        public class WithParameterCollection : Mockolate.Setup.VoidMethodSetup<T1, T2, T3, T4>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVoidMethodSetup<T1, T2, T3, T4>, Mockolate.Setup.IVoidMethodSetupParameterIgnorer<T1, T2, T3, T4>, Mockolate.Setup.IVoidMethodSetupWithCallback<T1, T2, T3, T4>
        {
            public WithParameterCollection(Mockolate.Internals.MockRegistry mockRegistry, string name, Mockolate.Parameters.IParameterMatch<T1> parameter1, Mockolate.Parameters.IParameterMatch<T2> parameter2, Mockolate.Parameters.IParameterMatch<T3> parameter3, Mockolate.Parameters.IParameterMatch<T4> parameter4) { }
            public Mockolate.Parameters.IParameterMatch<T1> Parameter1 { get; }
            public Mockolate.Parameters.IParameterMatch<T2> Parameter2 { get; }
            public Mockolate.Parameters.IParameterMatch<T3> Parameter3 { get; }
            public Mockolate.Parameters.IParameterMatch<T4> Parameter4 { get; }
            public override bool Matches(T1 p1Value, T2 p2Value, T3 p3Value, T4 p4Value) { }
            public override string ToString() { }
            public override void TriggerCallbacks(T1 parameter1, T2 parameter2, T3 parameter3, T4 parameter4) { }
        }
        public class WithParameterCollectionForAnyTypeArguments : Mockolate.Setup.VoidMethodSetup<T1, T2, T3, T4>.WithParameterCollection, Mockolate.Internals.IMethodSetupForAnyTypeArguments, Mockolate.Setup.IGenericMethodSetup<T1, T2, T3, T4>, Mockolate.Setup.IGenericMethodSetupCallbackBuilder<T1, T2, T3, T4>, Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3, T4>, Mockolate.Setup.IGenericMethodSetupParallelCallbackBuilder<T1, T2, T3, T4>, Mockolate.Setup.IGenericMethodSetupReturnBuilder<T1, T2, T3, T4>, Mockolate.Setup.IGenericMethodSetupReturnWhenBuilder<T1, T2, T3, T4>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVerifiableMethodSetup, Mockolate.Setup.IVoidMethodSetup<T1, T2, T3, T4>, Mockolate.Setup.IVoidMethodSetupCallbackBuilder<T1, T2, T3, T4>, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<T1, T2, T3, T4>, Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder<T1, T2, T3, T4>, Mockolate.Setup.IVoidMethodSetupReturnBuilder<T1, T2, T3, T4>, Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<T1, T2, T3, T4>, Mockolate.Setup.IVoidMethodSetupWithCallback<T1, T2, T3, T4>
        {
            public WithParameterCollectionForAnyTypeArguments(Mockolate.Internals.MockRegistry mockRegistry, string name, System.Func<Mockolate.Internals.IMethodInvocationParameters, bool>? isCallOf, Mockolate.Parameters.IParameterMatch<T1> parameter1, Mockolate.Parameters.IParameterMatch<T2> parameter2, Mockolate.Parameters.IParameterMatch<T3> parameter3, Mockolate.Parameters.IParameterMatch<T4> parameter4) { }
            protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        }
        public class WithParameters : Mockolate.Setup.VoidMethodSetup<T1, T2, T3, T4>
        {
            public WithParameters(Mockolate.Internals.MockRegistry mockRegistry, string name, Mockolate.Parameters.IParameters parameters, string parameterName1, string parameterName2, string parameterName3, string parameterName4) { }
            public override bool Matches(T1 p1Value, T2 p2Value, T3 p3Value, T4 p4Value) { }
            public override string ToString() { }
        }
        public class WithParametersForAnyTypeArguments : Mockolate.Setup.VoidMethodSetup<T1, T2, T3, T4>.WithParameters, Mockolate.Internals.IMethodSetupForAnyTypeArguments, Mockolate.Setup.IGenericMethodSetup<T1, T2, T3, T4>, Mockolate.Setup.IGenericMethodSetupCallbackBuilder<T1, T2, T3, T4>, Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3, T4>, Mockolate.Setup.IGenericMethodSetupParallelCallbackBuilder<T1, T2, T3, T4>, Mockolate.Setup.IGenericMethodSetupReturnBuilder<T1, T2, T3, T4>, Mockolate.Setup.IGenericMethodSetupReturnWhenBuilder<T1, T2, T3, T4>, Mockolate.Setup.IMethodSetup, Mockolate.Setup.ISetup, Mockolate.Setup.IVerifiableMethodSetup, Mockolate.Setup.IVoidMethodSetup<T1, T2, T3, T4>, Mockolate.Setup.IVoidMethodSetupCallbackBuilder<T1, T2, T3, T4>, Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<T1, T2, T3, T4>, Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder<T1, T2, T3, T4>, Mockolate.Setup.IVoidMethodSetupReturnBuilder<T1, T2, T3, T4>, Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<T1, T2, T3, T4>, Mockolate.Setup.IVoidMethodSetupWithCallback<T1, T2, T3, T4>
        {
            public WithParametersForAnyTypeArguments(Mockolate.Internals.MockRegistry mockRegistry, string name, System.Func<Mockolate.Internals.IMethodInvocationParameters, bool>? isCallOf, Mockolate.Parameters.IParameters parameters, string parameterName1, string parameterName2, string parameterName3, string parameterName4) { }
            protected override bool MatchesInteraction(Mockolate.Interactions.IMethodInteraction interaction) { }
        }
    }
}
namespace Mockolate.Verify
{
    public interface IAsyncVerificationResult : Mockolate.Verify.IVerificationResult
    {
        System.Threading.Tasks.Task<bool> VerifyAsync(System.Func<Mockolate.Interactions.IInteraction[], bool> predicate);
        System.Threading.Tasks.Task<bool> VerifyAsync(System.Func<Mockolate.Interactions.IInteraction[], bool> predicate, System.Threading.CancellationToken cancellationToken);
    }
    public interface IMockVerify<out T> : Mockolate.IInteractiveMock<out T>
    {
    }
    public interface IVerificationResult
    {
        string Expectation { get; }
        Mockolate.Interactions.IMockInteractions Interactions { get; }
        bool Verify(System.Func<Mockolate.Interactions.IInteraction[], bool> predicate);
    }
    public interface IVerificationResult<out TVerify>
    {
        TVerify Object { get; }
    }
    public class VerificationEventResult<TSubject>
    {
        public VerificationEventResult(TSubject subject, Mockolate.Internals.MockRegistry mockRegistry, int subscribeMemberId, int unsubscribeMemberId, string name) { }
        public Mockolate.Verify.VerificationResult<TSubject> Subscribed() { }
        public Mockolate.Verify.VerificationResult<TSubject> Unsubscribed() { }
    }
    public class VerificationIndexerGetterResult<TSubject, T1>
    {
        public VerificationIndexerGetterResult(TSubject subject, Mockolate.Internals.MockRegistry mockRegistry, int getMemberId, Mockolate.Parameters.IParameterMatch<T1> match1, System.Func<string> parametersDescription) { }
        public Mockolate.Verify.VerificationResult<TSubject> Got() { }
    }
    public class VerificationIndexerGetterResult<TSubject, T1, T2>
    {
        public VerificationIndexerGetterResult(TSubject subject, Mockolate.Internals.MockRegistry mockRegistry, int getMemberId, Mockolate.Parameters.IParameterMatch<T1> match1, Mockolate.Parameters.IParameterMatch<T2> match2, System.Func<string> parametersDescription) { }
        public Mockolate.Verify.VerificationResult<TSubject> Got() { }
    }
    public class VerificationIndexerGetterResult<TSubject, T1, T2, T3>
    {
        public VerificationIndexerGetterResult(TSubject subject, Mockolate.Internals.MockRegistry mockRegistry, int getMemberId, Mockolate.Parameters.IParameterMatch<T1> match1, Mockolate.Parameters.IParameterMatch<T2> match2, Mockolate.Parameters.IParameterMatch<T3> match3, System.Func<string> parametersDescription) { }
        public Mockolate.Verify.VerificationResult<TSubject> Got() { }
    }
    public class VerificationIndexerGetterResult<TSubject, T1, T2, T3, T4>
    {
        public VerificationIndexerGetterResult(TSubject subject, Mockolate.Internals.MockRegistry mockRegistry, int getMemberId, Mockolate.Parameters.IParameterMatch<T1> match1, Mockolate.Parameters.IParameterMatch<T2> match2, Mockolate.Parameters.IParameterMatch<T3> match3, Mockolate.Parameters.IParameterMatch<T4> match4, System.Func<string> parametersDescription) { }
        public Mockolate.Verify.VerificationResult<TSubject> Got() { }
    }
    public class VerificationIndexerResult<TSubject, TParameter>
    {
        public VerificationIndexerResult(TSubject subject, Mockolate.Internals.MockRegistry mockRegistry, int getMemberId, int setMemberId, System.Func<Mockolate.Interactions.IInteraction, bool> gotPredicate, System.Func<Mockolate.Interactions.IInteraction, Mockolate.Parameters.IParameterMatch<TParameter>, bool> setPredicate, System.Func<string> parametersDescription) { }
        public virtual Mockolate.Verify.VerificationResult<TSubject> Got() { }
        public virtual Mockolate.Verify.VerificationResult<TSubject> Set(Mockolate.Parameters.IParameter<TParameter> value) { }
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public virtual Mockolate.Verify.VerificationResult<TSubject> Set(TParameter value, [System.Runtime.CompilerServices.CallerArgumentExpression("value")] string doNotPopulateThisValue = "") { }
    }
    public sealed class VerificationIndexerResult<TSubject, T1, TParameter> : Mockolate.Verify.VerificationIndexerResult<TSubject, TParameter>
    {
        public VerificationIndexerResult(TSubject subject, Mockolate.Internals.MockRegistry mockRegistry, int getMemberId, int setMemberId, Mockolate.Parameters.IParameterMatch<T1> match1, System.Func<string> parametersDescription) { }
        public override Mockolate.Verify.VerificationResult<TSubject> Got() { }
        public override Mockolate.Verify.VerificationResult<TSubject> Set(Mockolate.Parameters.IParameter<TParameter> value) { }
        public override Mockolate.Verify.VerificationResult<TSubject> Set(TParameter value, [System.Runtime.CompilerServices.CallerArgumentExpression("value")] string doNotPopulateThisValue = "") { }
    }
    public sealed class VerificationIndexerResult<TSubject, T1, T2, TParameter> : Mockolate.Verify.VerificationIndexerResult<TSubject, TParameter>
    {
        public VerificationIndexerResult(TSubject subject, Mockolate.Internals.MockRegistry mockRegistry, int getMemberId, int setMemberId, Mockolate.Parameters.IParameterMatch<T1> match1, Mockolate.Parameters.IParameterMatch<T2> match2, System.Func<string> parametersDescription) { }
        public override Mockolate.Verify.VerificationResult<TSubject> Got() { }
        public override Mockolate.Verify.VerificationResult<TSubject> Set(Mockolate.Parameters.IParameter<TParameter> value) { }
        public override Mockolate.Verify.VerificationResult<TSubject> Set(TParameter value, [System.Runtime.CompilerServices.CallerArgumentExpression("value")] string doNotPopulateThisValue = "") { }
    }
    public sealed class VerificationIndexerResult<TSubject, T1, T2, T3, TParameter> : Mockolate.Verify.VerificationIndexerResult<TSubject, TParameter>
    {
        public VerificationIndexerResult(TSubject subject, Mockolate.Internals.MockRegistry mockRegistry, int getMemberId, int setMemberId, Mockolate.Parameters.IParameterMatch<T1> match1, Mockolate.Parameters.IParameterMatch<T2> match2, Mockolate.Parameters.IParameterMatch<T3> match3, System.Func<string> parametersDescription) { }
        public override Mockolate.Verify.VerificationResult<TSubject> Got() { }
        public override Mockolate.Verify.VerificationResult<TSubject> Set(Mockolate.Parameters.IParameter<TParameter> value) { }
        public override Mockolate.Verify.VerificationResult<TSubject> Set(TParameter value, [System.Runtime.CompilerServices.CallerArgumentExpression("value")] string doNotPopulateThisValue = "") { }
    }
    public sealed class VerificationIndexerResult<TSubject, T1, T2, T3, T4, TParameter> : Mockolate.Verify.VerificationIndexerResult<TSubject, TParameter>
    {
        public VerificationIndexerResult(TSubject subject, Mockolate.Internals.MockRegistry mockRegistry, int getMemberId, int setMemberId, Mockolate.Parameters.IParameterMatch<T1> match1, Mockolate.Parameters.IParameterMatch<T2> match2, Mockolate.Parameters.IParameterMatch<T3> match3, Mockolate.Parameters.IParameterMatch<T4> match4, System.Func<string> parametersDescription) { }
        public override Mockolate.Verify.VerificationResult<TSubject> Got() { }
        public override Mockolate.Verify.VerificationResult<TSubject> Set(Mockolate.Parameters.IParameter<TParameter> value) { }
        public override Mockolate.Verify.VerificationResult<TSubject> Set(TParameter value, [System.Runtime.CompilerServices.CallerArgumentExpression("value")] string doNotPopulateThisValue = "") { }
    }
    public class VerificationIndexerSetterResult<TSubject, T1, TParameter>
    {
        public VerificationIndexerSetterResult(TSubject subject, Mockolate.Internals.MockRegistry mockRegistry, int setMemberId, Mockolate.Parameters.IParameterMatch<T1> match1, System.Func<string> parametersDescription) { }
        public Mockolate.Verify.VerificationResult<TSubject> Set(Mockolate.Parameters.IParameter<TParameter> value) { }
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public Mockolate.Verify.VerificationResult<TSubject> Set(TParameter value, [System.Runtime.CompilerServices.CallerArgumentExpression("value")] string doNotPopulateThisValue = "") { }
    }
    public class VerificationIndexerSetterResult<TSubject, T1, T2, TParameter>
    {
        public VerificationIndexerSetterResult(TSubject subject, Mockolate.Internals.MockRegistry mockRegistry, int setMemberId, Mockolate.Parameters.IParameterMatch<T1> match1, Mockolate.Parameters.IParameterMatch<T2> match2, System.Func<string> parametersDescription) { }
        public Mockolate.Verify.VerificationResult<TSubject> Set(Mockolate.Parameters.IParameter<TParameter> value) { }
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public Mockolate.Verify.VerificationResult<TSubject> Set(TParameter value, [System.Runtime.CompilerServices.CallerArgumentExpression("value")] string doNotPopulateThisValue = "") { }
    }
    public class VerificationIndexerSetterResult<TSubject, T1, T2, T3, TParameter>
    {
        public VerificationIndexerSetterResult(TSubject subject, Mockolate.Internals.MockRegistry mockRegistry, int setMemberId, Mockolate.Parameters.IParameterMatch<T1> match1, Mockolate.Parameters.IParameterMatch<T2> match2, Mockolate.Parameters.IParameterMatch<T3> match3, System.Func<string> parametersDescription) { }
        public Mockolate.Verify.VerificationResult<TSubject> Set(Mockolate.Parameters.IParameter<TParameter> value) { }
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public Mockolate.Verify.VerificationResult<TSubject> Set(TParameter value, [System.Runtime.CompilerServices.CallerArgumentExpression("value")] string doNotPopulateThisValue = "") { }
    }
    public class VerificationIndexerSetterResult<TSubject, T1, T2, T3, T4, TParameter>
    {
        public VerificationIndexerSetterResult(TSubject subject, Mockolate.Internals.MockRegistry mockRegistry, int setMemberId, Mockolate.Parameters.IParameterMatch<T1> match1, Mockolate.Parameters.IParameterMatch<T2> match2, Mockolate.Parameters.IParameterMatch<T3> match3, Mockolate.Parameters.IParameterMatch<T4> match4, System.Func<string> parametersDescription) { }
        public Mockolate.Verify.VerificationResult<TSubject> Set(Mockolate.Parameters.IParameter<TParameter> value) { }
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public Mockolate.Verify.VerificationResult<TSubject> Set(TParameter value, [System.Runtime.CompilerServices.CallerArgumentExpression("value")] string doNotPopulateThisValue = "") { }
    }
    public class VerificationPropertyGetterResult<TSubject>
    {
        public VerificationPropertyGetterResult(TSubject subject, Mockolate.Internals.MockRegistry mockRegistry, int getMemberId, string propertyName) { }
        public Mockolate.Verify.VerificationResult<TSubject> Got() { }
    }
    public class VerificationPropertyResult<TSubject, TParameter>
    {
        public VerificationPropertyResult(TSubject subject, Mockolate.Internals.MockRegistry mockRegistry, int getMemberId, int setMemberId, string propertyName) { }
        public Mockolate.Verify.VerificationResult<TSubject> Got() { }
        public Mockolate.Verify.VerificationResult<TSubject> Set(Mockolate.Parameters.IParameter<TParameter> value) { }
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public Mockolate.Verify.VerificationResult<TSubject> Set(TParameter value, [System.Runtime.CompilerServices.CallerArgumentExpression("value")] string doNotPopulateThisValue = "") { }
    }
    public class VerificationPropertySetterResult<TSubject, TParameter>
    {
        public VerificationPropertySetterResult(TSubject subject, Mockolate.Internals.MockRegistry mockRegistry, int setMemberId, string propertyName) { }
        public Mockolate.Verify.VerificationResult<TSubject> Set(Mockolate.Parameters.IParameter<TParameter> value) { }
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public Mockolate.Verify.VerificationResult<TSubject> Set(TParameter value, [System.Runtime.CompilerServices.CallerArgumentExpression("value")] string doNotPopulateThisValue = "") { }
    }
    public class VerificationResult<TVerify> : Mockolate.Verify.IVerificationResult, Mockolate.Verify.IVerificationResult<TVerify>
    {
        public virtual Mockolate.Verify.VerificationResult<TVerify> WithCancellation(System.Threading.CancellationToken cancellationToken) { }
        public virtual Mockolate.Verify.VerificationResult<TVerify> Within(System.TimeSpan timeout) { }
        public class IgnoreParameters : Mockolate.Verify.VerificationResult<TVerify>
        {
            public Mockolate.Verify.VerificationResult<TVerify> AnyParameters() { }
        }
    }
    public static class VerificationResultExtensions
    {
        extension<TMock>(Mockolate.Verify.VerificationResult<TMock> verificationResult)
        {
            public void AtLeast(int times) { }
            public void AtLeastOnce() { }
            public void AtLeastTwice() { }
            public void AtMost(int times) { }
            public void AtMostOnce() { }
            public void AtMostTwice() { }
            public void Between(int minimum, int maximum) { }
            public void Exactly(int times) { }
            public void Never() { }
            public void Once() { }
            public void Then(Mockolate.Verify.IVerificationResult next, params Mockolate.Verify.IVerificationResult[] more) { }
            public void Then(params System.Func<TMock, Mockolate.Verify.VerificationResult<TMock>>[] orderedChecks) { }
            public void Times(System.Func<int, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") { }
            public void Twice() { }
        }
    }
}
namespace Mockolate.Web
{
    public class HttpFormDataValue
    {
        public HttpFormDataValue(string value) { }
        public virtual bool Matches(string parameterValue) { }
        public override string ToString() { }
        public static implicit operator Mockolate.Web.HttpFormDataValue(string value) { }
    }
    public class HttpHeaderValue
    {
        public HttpHeaderValue(string value) { }
        public virtual bool Matches(string headerValue) { }
        public override string ToString() { }
        public static implicit operator Mockolate.Web.HttpHeaderValue(string value) { }
    }
    public class HttpQueryParameterValue
    {
        public HttpQueryParameterValue(string value) { }
        public virtual bool Matches(string parameterValue) { }
        public override string ToString() { }
        public static implicit operator Mockolate.Web.HttpQueryParameterValue(string value) { }
    }
    public static class ItExtensions
    {
        extension(Mockolate.It _)
        {
            public static Mockolate.Web.ItExtensions.IHttpContentParameter IsHttpContent() { }
            public static Mockolate.Web.ItExtensions.IHttpContentParameter IsHttpContent(string mediaType) { }
            public static Mockolate.Web.ItExtensions.IHttpRequestMessageParameter IsHttpRequestMessage(System.Net.Http.HttpMethod? method = null) { }
            public static Mockolate.Web.ItExtensions.IUriParameter IsUri(string? pattern = null) { }
        }
        extension(Mockolate.Web.ItExtensions.IHttpContentParameter parameter)
        {
            public Mockolate.Web.ItExtensions.IHttpContentParameter WithBytes(byte[] bytes) { }
            public Mockolate.Web.ItExtensions.IFormDataContentParameter WithFormData(params System.Collections.Generic.IEnumerable<(string Key, Mockolate.Web.HttpFormDataValue Value)> values) { }
            public Mockolate.Web.ItExtensions.IFormDataContentParameter WithFormData(string key, Mockolate.Web.HttpFormDataValue value) { }
            public Mockolate.Web.ItExtensions.IFormDataContentParameter WithFormData(string values) { }
            public Mockolate.Web.ItExtensions.IStringContentBodyParameter WithString(string expected) { }
            public Mockolate.Web.ItExtensions.IStringContentBodyMatchingParameter WithStringMatching(string pattern) { }
        }
        extension<TParameter>(Mockolate.Web.ItExtensions.IHttpHeaderParameter<TParameter> parameter)
        {
            public TParameter WithHeaders(string headers) { }
            public TParameter WithHeaders(string name, Mockolate.Web.HttpHeaderValue value) { }
        }
        public abstract class HttpContentParameterWrapper : Mockolate.Parameters.IParameter, Mockolate.Parameters.IParameter<System.Net.Http.HttpContent?>, Mockolate.Parameters.IParameterMatch<System.Net.Http.HttpContent?>, Mockolate.Parameters.IParameterWithCallback<System.Net.Http.HttpContent?>, Mockolate.Web.ItExtensions.IHttpContentParameter, Mockolate.Web.ItExtensions.IHttpHeaderParameter<Mockolate.Web.ItExtensions.IHttpContentHeaderParameter>
        {
            protected HttpContentParameterWrapper(Mockolate.Web.ItExtensions.IHttpContentParameter parameter, System.Func<string> parameterString) { }
            public Mockolate.Parameters.IParameterWithCallback<System.Net.Http.HttpContent?> Do(System.Action<System.Net.Http.HttpContent?> callback) { }
            public void InvokeCallbacks(System.Net.Http.HttpContent? value) { }
            public bool Matches(System.Net.Http.HttpContent? value) { }
            public override string ToString() { }
            public Mockolate.Web.ItExtensions.IHttpContentParameter WithBytes(System.Func<byte[], bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") { }
            public Mockolate.Web.ItExtensions.IHttpContentHeaderParameter WithHeaders(params System.Collections.Generic.IEnumerable<(string Name, Mockolate.Web.HttpHeaderValue Value)> headers) { }
            public Mockolate.Web.ItExtensions.IHttpContentParameter WithMediaType(string? mediaType) { }
            public Mockolate.Web.ItExtensions.IHttpContentParameter WithString(System.Func<string, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") { }
        }
        public interface IFormDataContentParameter : Mockolate.Parameters.IParameter, Mockolate.Parameters.IParameter<System.Net.Http.HttpContent?>, Mockolate.Parameters.IParameterWithCallback<System.Net.Http.HttpContent?>, Mockolate.Web.ItExtensions.IHttpContentParameter, Mockolate.Web.ItExtensions.IHttpHeaderParameter<Mockolate.Web.ItExtensions.IHttpContentHeaderParameter>
        {
            Mockolate.Web.ItExtensions.IFormDataContentParameter Exactly();
        }
        public interface IHttpContentHeaderParameter : Mockolate.Parameters.IParameter, Mockolate.Parameters.IParameter<System.Net.Http.HttpContent?>, Mockolate.Parameters.IParameterWithCallback<System.Net.Http.HttpContent?>, Mockolate.Web.ItExtensions.IHttpContentParameter, Mockolate.Web.ItExtensions.IHttpHeaderParameter<Mockolate.Web.ItExtensions.IHttpContentHeaderParameter>
        {
            Mockolate.Web.ItExtensions.IHttpContentParameter IncludingRequestHeaders();
        }
        public interface IHttpContentParameter : Mockolate.Parameters.IParameter, Mockolate.Parameters.IParameter<System.Net.Http.HttpContent?>, Mockolate.Parameters.IParameterWithCallback<System.Net.Http.HttpContent?>, Mockolate.Web.ItExtensions.IHttpHeaderParameter<Mockolate.Web.ItExtensions.IHttpContentHeaderParameter>
        {
            Mockolate.Web.ItExtensions.IHttpContentParameter WithBytes(System.Func<byte[], bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "");
            Mockolate.Web.ItExtensions.IHttpContentParameter WithMediaType(string? mediaType);
            Mockolate.Web.ItExtensions.IHttpContentParameter WithString(System.Func<string, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "");
        }
        public interface IHttpHeaderParameter<out TParameter>
        {
            TParameter WithHeaders(params System.Collections.Generic.IEnumerable<(string Name, Mockolate.Web.HttpHeaderValue Value)> headers);
        }
        public interface IHttpRequestMessageParameter : Mockolate.Parameters.IParameter, Mockolate.Parameters.IParameter<System.Net.Http.HttpRequestMessage>, Mockolate.Parameters.IParameterWithCallback<System.Net.Http.HttpRequestMessage>, Mockolate.Web.ItExtensions.IHttpHeaderParameter<Mockolate.Web.ItExtensions.IHttpRequestMessageParameter>, Mockolate.Web.ItExtensions.IHttpRequestMessageParameter<Mockolate.Web.ItExtensions.IHttpRequestMessageParameter>
        {
        }
        public interface IHttpRequestMessageParameter<out TParameter> : Mockolate.Parameters.IParameter, Mockolate.Parameters.IParameter<System.Net.Http.HttpRequestMessage>, Mockolate.Parameters.IParameterWithCallback<System.Net.Http.HttpRequestMessage>, Mockolate.Web.ItExtensions.IHttpHeaderParameter<out TParameter>
        {
            TParameter WhoseContentIs(System.Action<Mockolate.Web.ItExtensions.IHttpContentParameter> configureContent);
            TParameter WhoseContentIs(string mediaType, System.Action<Mockolate.Web.ItExtensions.IHttpContentParameter>? configureContent = null);
            TParameter WhoseUriIs(System.Action<Mockolate.Web.ItExtensions.IUriParameter> configureUri);
            TParameter WhoseUriIs(string uri, System.Action<Mockolate.Web.ItExtensions.IUriParameter>? configureUri = null);
        }
        public interface IStringContentBodyMatchingParameter : Mockolate.Parameters.IParameter, Mockolate.Parameters.IParameter<System.Net.Http.HttpContent?>, Mockolate.Parameters.IParameterWithCallback<System.Net.Http.HttpContent?>, Mockolate.Web.ItExtensions.IHttpContentParameter, Mockolate.Web.ItExtensions.IHttpHeaderParameter<Mockolate.Web.ItExtensions.IHttpContentHeaderParameter>, Mockolate.Web.ItExtensions.IStringContentBodyParameter
        {
            Mockolate.Web.ItExtensions.IStringContentBodyParameter AsRegex(System.Text.RegularExpressions.RegexOptions options = System.Text.RegularExpressions.RegexOptions.None, System.TimeSpan? timeout = null);
        }
        public interface IStringContentBodyParameter : Mockolate.Parameters.IParameter, Mockolate.Parameters.IParameter<System.Net.Http.HttpContent?>, Mockolate.Parameters.IParameterWithCallback<System.Net.Http.HttpContent?>, Mockolate.Web.ItExtensions.IHttpContentParameter, Mockolate.Web.ItExtensions.IHttpHeaderParameter<Mockolate.Web.ItExtensions.IHttpContentHeaderParameter>
        {
            Mockolate.Web.ItExtensions.IStringContentBodyParameter Exactly();
            Mockolate.Web.ItExtensions.IStringContentBodyParameter IgnoringCase();
        }
        public interface IUriParameter : Mockolate.Parameters.IParameter, Mockolate.Parameters.IParameter<System.Uri?>, Mockolate.Parameters.IParameterWithCallback<System.Uri?>
        {
            Mockolate.Web.ItExtensions.IUriParameter ForHttp();
            Mockolate.Web.ItExtensions.IUriParameter ForHttps();
            Mockolate.Web.ItExtensions.IUriParameter WithHost(string hostPattern);
            Mockolate.Web.ItExtensions.IUriParameter WithPath(string pathPattern);
            Mockolate.Web.ItExtensions.IUriParameter WithPort(int port);
            Mockolate.Web.ItExtensions.IUriParameter WithQuery(params System.Collections.Generic.IEnumerable<(string Key, Mockolate.Web.HttpQueryParameterValue Value)> parameters);
            Mockolate.Web.ItExtensions.IUriParameter WithQuery(string key, Mockolate.Web.HttpQueryParameterValue value);
            Mockolate.Web.ItExtensions.IUriParameter WithQuery(string queryString);
        }
    }
}

