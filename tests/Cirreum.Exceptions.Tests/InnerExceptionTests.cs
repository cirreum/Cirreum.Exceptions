namespace Cirreum.Exceptions.Tests;

public sealed class InnerExceptionTests {

	private static readonly Exception Cause = new InvalidOperationException("cause");

	public static TheoryData<Exception, string> Exceptions => new() {
		{ new AlreadyExistsException("message", Cause), "message" },
		{ new BadRequestException("message", Cause), "message" },
		{ new ConcurrencyException("7", Cause), "Item '7' has changed and could not be modified." },
		{ new ConflictException("message", Cause), "message" },
		{ new ForbiddenAccessException("message", Cause), "message" },
		{ new UnauthenticatedAccessException("message", Cause), "message" }
	};

	[Theory]
	[MemberData(nameof(Exceptions), DisableDiscoveryEnumeration = true)]
	public void Cause_is_kept(Exception exception, string message) {
		exception.InnerException.Should().BeSameAs(Cause);
		exception.Message.Should().Be(message);
	}
}
