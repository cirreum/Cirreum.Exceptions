namespace Cirreum.Exceptions;

using System;

/// <summary>
/// An exception thrown when an entity being updated is stale.
/// </summary>
public class ConcurrencyException : Exception {

	/// <summary>
	/// Default constructor.
	/// </summary>
	public ConcurrencyException() {
	}

	/// <summary>
	/// Construct a new instance using the specified message.
	/// </summary>
	/// <param name="entityId">The id of the entity that had the error.</param>
	public ConcurrencyException(string entityId)
		: base(GetMessage(entityId)) {
	}

	/// <summary>
	/// Construct a new instance for the specified entity and cause.
	/// </summary>
	/// <param name="entityId">The id of the entity that had the error.</param>
	/// <param name="inner">The exception that is the cause of the current exception.</param>
	public ConcurrencyException(string entityId, Exception inner)
		: base(GetMessage(entityId), inner) {
	}

	private static string GetMessage(string entityId) =>
		$"Item '{entityId}' has changed and could not be modified.";

}