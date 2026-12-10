using System.Text;

namespace Mockolate.SourceGenerators.Sources;

internal static partial class SourceTemplates
{
	/// <summary>
	///     Creates the static <c>Mock</c> class with the <c>CreateMock</c> extension methods to create new mocks.
	/// </summary>
	public static string MockClass()
	{
		StringBuilder sb = InitializeBuilder();

		sb.AppendLine("""
		              namespace Mockolate;

		              #nullable enable
		              /// <summary>
		              ///     Create new mocks by calling the static <c>T.CreateMock()</c> method on your type <c>T</c>.
		              /// </summary>
		              /// <remarks>
		              ///     You can also provide a <see cref="global::Mockolate.MockBehavior"/> parameter to customize how the mock should behave in certain scenarios.<br />
		              ///     If your type is a class without a default constructor, you can provide constructor parameters by passing an <c>object?[]?</c> to the corresponding <c>CreateMock(...)</c> overload.
		              /// </remarks>
		              """);
		AppendDebuggerNonUserCode(sb, "");
		sb.AppendLine("""
		              [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
		              [global::Microsoft.CodeAnalysis.Embedded]
		              internal static partial class Mock
		              {
		              	/// <summary>
		              	///     This interface should never be used. If it is, this is an indication that the Mockolate source generator did not run correctly or that the used type is not mockable.
		              	/// </summary>
		              	/// <remarks>
		              	///     The source generator creates overloads with correct return values.
		              	/// </remarks>
		              	internal interface IMockGenerationDidNotRun {}

		              	/// <summary>
		              	///     Create a new mock of <typeparamref name="T" /> with the default <see cref="global::Mockolate.MockBehavior" />.
		              	/// </summary>
		              	/// <typeparam name="T">Type to mock, which can be an interface or a class.</typeparam>
		              	/// <remarks>
		              	///     Any interface type can be used for mocking, but for classes, only abstract and virtual members can be mocked.
		              	/// </remarks>
		              	extension<T>(T _)
		              	{
		              		/// <summary>
		              		///     Fallback <c>CreateMock</c> that is only resolved when the Mockolate source generator did not run or when
		              		///     <typeparamref name="T" /> is not mockable. Calling it always throws a <see cref="global::Mockolate.Exceptions.MockException" />.
		              		/// </summary>
		              		/// <param name="mockBehavior">Ignored; reserved for the generator-emitted overload.</param>
		              		/// <returns>This method never returns - it always throws.</returns>
		              		/// <remarks>
		              		///     The source generator emits a concrete <c>CreateMock</c> overload per mockable type with the same shape.
		              		///     If you see this fallback resolved in your IDE, the generator did not run for <typeparamref name="T" />;
		              		///     run a clean build (for example <c>dotnet clean &amp;&amp; dotnet build</c>) and verify that the type is mockable.
		              		/// </remarks>
		              		/// <exception cref="global::Mockolate.Exceptions.MockException">Always thrown: the source generator did not run or <typeparamref name="T" /> is not mockable.</exception>
		              		public static global::Mockolate.Mock.IMockGenerationDidNotRun CreateMock(global::Mockolate.MockBehavior? mockBehavior = null)
		              		{
		              			throw new global::Mockolate.Exceptions.MockException($"This method should not be called directly. Either '{typeof(T)}' is not mockable or the source generator did not run correctly.");
		              		}

		              		/// <summary>
		              		///     Fallback <c>CreateMock</c> that is only resolved when the Mockolate source generator did not run or when
		              		///     <typeparamref name="T" /> is not mockable. Calling it always throws a <see cref="global::Mockolate.Exceptions.MockException" />.
		              		/// </summary>
		              		/// <param name="mockBehavior">Ignored; reserved for the generator-emitted overload.</param>
		              		/// <param name="constructorParameters">Ignored; reserved for the generator-emitted overload.</param>
		              		/// <returns>This method never returns - it always throws.</returns>
		              		/// <remarks>
		              		///     The source generator emits a concrete <c>CreateMock</c> overload per mockable type with the same shape.
		              		///     If you see this fallback resolved in your IDE, the generator did not run for <typeparamref name="T" />;
		              		///     run a clean build (for example <c>dotnet clean &amp;&amp; dotnet build</c>) and verify that the type is mockable.
		              		/// </remarks>
		              		/// <exception cref="global::Mockolate.Exceptions.MockException">Always thrown: the source generator did not run or <typeparamref name="T" /> is not mockable.</exception>
		              		public static global::Mockolate.Mock.IMockGenerationDidNotRun CreateMock(global::Mockolate.MockBehavior? mockBehavior, object?[]? constructorParameters)
		              		{
		              			throw new global::Mockolate.Exceptions.MockException($"This method should not be called directly. Either '{typeof(T)}' is not mockable or the source generator did not run correctly.");
		              		}

		              		/// <summary>
		              		///     Fallback <c>CreateMock</c> that is only resolved when the Mockolate source generator did not run or when
		              		///     <typeparamref name="T" /> is not mockable. Calling it always throws a <see cref="global::Mockolate.Exceptions.MockException" />.
		              		/// </summary>
		              		/// <param name="constructorParameters">Ignored; reserved for the generator-emitted overload.</param>
		              		/// <returns>This method never returns - it always throws.</returns>
		              		/// <remarks>
		              		///     The source generator emits a concrete <c>CreateMock</c> overload per mockable type with the same shape.
		              		///     If you see this fallback resolved in your IDE, the generator did not run for <typeparamref name="T" />;
		              		///     run a clean build (for example <c>dotnet clean &amp;&amp; dotnet build</c>) and verify that the type is mockable.
		              		/// </remarks>
		              		/// <exception cref="global::Mockolate.Exceptions.MockException">Always thrown: the source generator did not run or <typeparamref name="T" /> is not mockable.</exception>
		              		public static global::Mockolate.Mock.IMockGenerationDidNotRun CreateMock(object?[]? constructorParameters)
		              		{
		              			throw new global::Mockolate.Exceptions.MockException($"This method should not be called directly. Either '{typeof(T)}' is not mockable or the source generator did not run correctly.");
		              		}
		              	}

		              	extension(global::Mockolate.Mock.IMockGenerationDidNotRun _)
		              	{
		              		/// <summary>
		              		///     Fallback <c>Implementing</c> that is only resolved when the Mockolate source generator did not run or when
		              		///     <typeparamref name="TInterface" /> is not mockable. Calling it always throws a <see cref="global::Mockolate.Exceptions.MockException" />.
		              		/// </summary>
		              		/// <typeparam name="TInterface">Additional interface the mock should implement.</typeparam>
		              		/// <returns>This method never returns - it always throws.</returns>
		              		/// <remarks>
		              		///     The source generator emits a concrete <c>Implementing</c> overload per mockable type with the same shape.
		              		///     If you see this fallback resolved in your IDE, the generator did not run for <typeparamref name="TInterface" />;
		              		///     run a clean build (for example <c>dotnet clean &amp;&amp; dotnet build</c>) and verify that the type is mockable.
		              		/// </remarks>
		              		/// <exception cref="global::Mockolate.Exceptions.MockException">Always thrown: the source generator did not run or <typeparamref name="TInterface" /> is not mockable.</exception>
		              		public global::Mockolate.Mock.IMockGenerationDidNotRun Implementing<TInterface>() where TInterface : class
		              		{
		              			throw new global::Mockolate.Exceptions.MockException($"This method should not be called directly. Either '{typeof(TInterface)}' is not mockable or the source generator did not run correctly.");
		              		}
		              	}

		              }

		              /// <summary>
		              ///     Adapts an <see cref="global::Mockolate.Parameters.IParameter" /> (non-generic) to
		              ///     <see cref="global::Mockolate.Parameters.IParameterMatch{T}" /> so that covariant parameter
		              ///     references (e.g. an <c>IParameter&lt;Derived&gt;</c> passed through an <c>IParameter&lt;Base&gt;</c>
		              ///     slot) can still be invoked at setup/verify time. Only allocated when the direct
		              ///     <see cref="global::Mockolate.Parameters.IParameterMatch{T}" /> cast fails. Shared by every
		              ///     generated mock file.
		              /// </summary>
		              [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
		              [global::Microsoft.CodeAnalysis.Embedded]
		              internal sealed class CovariantParameterAdapter<T>(global::Mockolate.Parameters.IParameter inner) : global::Mockolate.Parameters.IParameterMatch<T>
		              {
		              	public bool Matches(T value) => inner.Matches(value);
		              	public void InvokeCallbacks(T value) => inner.InvokeCallbacks(value);
		              	public override string? ToString() => inner.ToString();

		              	public static global::Mockolate.Parameters.IParameterMatch<T> Wrap(global::Mockolate.Parameters.IParameter<T> parameter)
		              		=> parameter is global::Mockolate.Parameters.IParameterMatch<T> direct
		              			? direct
		              			: new CovariantParameterAdapter<T>(parameter);
		              }
		              #nullable disable
		              """);
		return sb.ToString();
	}
}
