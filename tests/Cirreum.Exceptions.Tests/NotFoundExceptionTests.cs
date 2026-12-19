namespace Cirreum.Exceptions.Tests;

public sealed class NotFoundExceptionTests {

	[Fact]
	public void Message_names_the_keys() {
		new NotFoundException().Message.Should().Be("Item was not found.");
		new NotFoundException(7).Message.Should().Be("Item 7 was not found.");
		new NotFoundException("a", "b").Message.Should().Be("Items (a and b) were not found.");
		new NotFoundException("a", 2, "c").Message.Should().Be("Items (a, 2, and c) were not found.");
	}

	[Fact]
	public void Keys_are_exposed_as_error_state() {
		((IErrorState)new NotFoundException("a", 2)).State.Should().ContainKey("keys").WhoseValue.Should().Be("a, 2");
		((IErrorState)new NotFoundException()).State.Should().BeEmpty();
	}
}
