namespace Cirreum.Exceptions;

/// <summary>
/// An exception thrown when a client receives an exception from an api call.
/// </summary>
/// <param name="exceptionModel">The error returned by the api.</param>
/// <remarks>
/// <para>
/// The message is the model's <see cref="ExceptionModel.Detail"/>, or its
/// <see cref="ExceptionModel.Title"/> when there is no detail.
/// </para>
/// </remarks>
public class ApiException(ExceptionModel exceptionModel) : Exception(GetMessage(exceptionModel)) {

	/// <summary>
	/// Gets the <see cref="ExceptionModel"/> for the error.
	/// </summary>
	public ExceptionModel Model { get; init; } = exceptionModel;

	/// <summary>
	/// Gets the <see cref="ExceptionModel.Title"/> for the error.
	/// </summary>
	public string Title {
		get {
			return this.Model.Title ?? "Unknown Error";
		}
	}

	/// <summary>
	/// Gets the <see cref="ExceptionModel.Failures"/> for the error.
	/// </summary>
	public List<FailureModel> Failures {
		get {
			return [.. this.Model.Failures];
		}
	}

	private static string GetMessage(ExceptionModel model) =>
		!string.IsNullOrWhiteSpace(model.Detail) ? model.Detail
		: !string.IsNullOrWhiteSpace(model.Title) ? model.Title
		: "Unknown Error";

}