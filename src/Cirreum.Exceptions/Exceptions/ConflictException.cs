namespace Cirreum.Exceptions;

using System;

/// <summary>
/// The application Conflict exception.
/// </summary>
public class ConflictException : Exception {

	/// <summary>
	/// Construct a new instance using the specified message.
	/// </summary>
	/// <param name="message">The message describing the conflict.</param>
	public ConflictException(string message)
		: base(message) {
	}

	/// <summary>
	/// Construct a new instance using the specified message and cause.
	/// </summary>
	/// <param name="message">The message describing the conflict.</param>
	/// <param name="inner">The exception that is the cause of the current exception.</param>
	public ConflictException(string message, Exception inner)
		: base(message, inner) {
	}

}
