namespace Cirreum.Exceptions.Tests;

public sealed class ApiExceptionTests {

	[Fact]
	public void Message_is_the_detail() {
		var exception = new ApiException(new ExceptionModel { Title = "Not Found", Detail = "Order 7 was not found." });

		exception.Message.Should().Be("Order 7 was not found.");
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData(" ")]
	public void Message_is_the_title_when_there_is_no_detail(string? detail) {
		var exception = new ApiException(new ExceptionModel { Title = "Not Found", Detail = detail });

		exception.Message.Should().Be("Not Found");
	}

	[Fact]
	public void Message_is_readable_when_there_is_neither_detail_nor_title() {
		new ApiException(new ExceptionModel()).Message.Should().Be("Unknown Error");
	}
}
