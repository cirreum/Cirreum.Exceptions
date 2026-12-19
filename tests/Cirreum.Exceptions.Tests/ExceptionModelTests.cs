namespace Cirreum.Exceptions.Tests;

using System.Text.Json;

public sealed class ExceptionModelTests {

	private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);

	[Fact]
	public void Null_failures_read_as_empty() {
		var model = JsonSerializer.Deserialize<ExceptionModel>("""{"status":400,"failures":null}""", Web)!;

		model.Failures.Should().BeEmpty();
		new ApiException(model).Failures.Should().BeEmpty();
	}

	[Fact]
	public void Problem_details_round_trip() {
		const string json = """{"title":"Invalid","status":422,"failures":[{"propertyName":"Name","errorMessage":"Required","severity":"Warning"}],"traceId":"abc"}""";

		var model = JsonSerializer.Deserialize<ExceptionModel>(json, Web)!;
		var again = JsonSerializer.Deserialize<ExceptionModel>(JsonSerializer.Serialize(model, Web), Web)!;

		again.Status.Should().Be(422);
		again.Failures.Should().Equal(new FailureModel {
			PropertyName = "Name",
			ErrorMessage = "Required",
			Severity = FailureSeverity.Warning
		});
		again.Extensions!["traceId"].GetString().Should().Be("abc");
	}
}
