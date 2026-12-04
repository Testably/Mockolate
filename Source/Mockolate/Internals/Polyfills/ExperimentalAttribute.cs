#if !NET8_0_OR_GREATER
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// ReSharper disable once CheckNamespace
namespace System.Diagnostics.CodeAnalysis
{
	/// <summary>
	///     Indicates that an API is experimental and it may change in the future.
	/// </summary>
	/// <remarks>
	///     The C# compiler recognizes the attribute by its full name, also when it is internal to the referenced assembly,
	///     so a consumer of the .NET Standard build gets the diagnostic as well.
	/// </remarks>
	[AttributeUsage(AttributeTargets.Assembly |
	                AttributeTargets.Module |
	                AttributeTargets.Class |
	                AttributeTargets.Struct |
	                AttributeTargets.Enum |
	                AttributeTargets.Constructor |
	                AttributeTargets.Method |
	                AttributeTargets.Property |
	                AttributeTargets.Field |
	                AttributeTargets.Event |
	                AttributeTargets.Interface |
	                AttributeTargets.Delegate, Inherited = false)]
	[ExcludeFromCodeCoverage]
#if !DEBUG
	[DebuggerNonUserCode]
#endif
	internal sealed class ExperimentalAttribute : Attribute
	{
		/// <summary>
		///     Initializes a new instance of the <see cref="ExperimentalAttribute" /> class.
		/// </summary>
		/// <param name="diagnosticId">The ID that the compiler uses when it reports a use of the API.</param>
		public ExperimentalAttribute(string diagnosticId)
		{
			DiagnosticId = diagnosticId;
		}

		/// <summary>
		///     Gets the ID that the compiler uses when it reports a use of the API.
		/// </summary>
		public string DiagnosticId { get; }

		/// <summary>
		///     Gets or sets the URL for the documentation of the diagnostic; <c>{0}</c> is replaced by the <see cref="DiagnosticId" />.
		/// </summary>
		public string? UrlFormat { get; set; }
	}
}
#endif
