namespace Cirreum.Exceptions.Tests;

public sealed class ResultMatchingTests {

	[Fact]
	public void Failure_matches_by_its_exception_type() {
		Describe(Result<int>.Success(7)).Should().Be("7");
		Describe(new NotFoundException(7)).Should().Be("missing");
		Describe(new ConflictException("busy")).Should().Be("busy");
	}

	private static string Describe(Result<int> result) => result switch {
		int value => value.ToString(),
		NotFoundException => "missing",
		Exception error => error.Message,
	};
}
