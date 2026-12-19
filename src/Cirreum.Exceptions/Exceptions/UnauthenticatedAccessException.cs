namespace Cirreum.Exceptions;

using System;

/// <summary>
/// Exception thrown when an operation fails due to an unauthenticated user.
/// </summary>
public class UnauthenticatedAccessException : Exception {

	/// <summary>
	/// Construct a new instance using the specified message.
	/// </summary>
	/// <param name="message">The reason for the exception.</param>
	public UnauthenticatedAccessException(string message)
		: base(message) {
	}

	/// <summary>
	/// Construct a new instance using the specified message and cause.
	/// </summary>
	/// <param name="message">The reason for the exception.</param>
	/// <param name="inner">The exception that is the cause of the current exception.</param>
	public UnauthenticatedAccessException(string message, Exception inner)
		: base(message, inner) {
	}

}
