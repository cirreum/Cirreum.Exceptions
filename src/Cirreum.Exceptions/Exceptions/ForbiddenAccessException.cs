namespace Cirreum.Exceptions;

using System;

/// <summary>
/// Exception thrown when an operation fails authorization.
/// </summary>
public class ForbiddenAccessException : Exception {

	/// <summary>
	/// Construct a new instance using the specified message.
	/// </summary>
	/// <param name="message">The reason for the exception.</param>
	public ForbiddenAccessException(string message)
		: base(message) {
	}

	/// <summary>
	/// Construct a new instance using the specified message and cause.
	/// </summary>
	/// <param name="message">The reason for the exception.</param>
	/// <param name="inner">The exception that is the cause of the current exception.</param>
	public ForbiddenAccessException(string message, Exception inner)
		: base(message, inner) {
	}

}
