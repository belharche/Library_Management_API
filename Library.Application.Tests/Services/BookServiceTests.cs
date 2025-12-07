using Library.Application.DTOs;
using Library.Application.Services;
using Library.Domain.Entities;
using Library.Domain.Interfaces;
using Moq;
using Xunit;

namespace Library.Application.Tests.Services;

public class BookServiceTests
{

    private readonly Mock<IBookRepository> _repositoryMock;
    private readonly BookService _service;

    public BookServiceTests()
    {
        _repositoryMock = new Mock<IBookRepository>();
        _service = new BookService(_repositoryMock.Object);
    }

    [Fact]
    public async Task CreateAsync_ShouldAddBookAndReturnId()
    {
        // Arrange
        var dto = new CreateBookDto
        ("Test Book",
        "Test Author",
            9.99,
            5,
            "1234567890"
        );

        Book? addedBook = null;
        _repositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Book>()))
            .Callback<Book>(b => addedBook = b)
            .Returns(Task.CompletedTask);

        // Act
        var resultId = await _service.CreateAsync(dto);

        // Assert
        Assert.NotEqual(Guid.Empty, resultId);
        Assert.NotNull(addedBook);
        Assert.Equal(dto.Title, addedBook!.Title);
        Assert.Equal(dto.Author, addedBook.Author);
        Assert.Equal(dto.Price, addedBook.Price);
        Assert.Equal(dto.CopiesAvailable, addedBook.CopiesAvailable);
        Assert.Equal(dto.ISBN, addedBook.ISBN);
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateExistingBook()
    {
        // Arrange
        var existingBook = new Book("Old Title", "Old Author", 5.0, 2, "1111111111");

        _repositoryMock
            .Setup(r => r.GetByIdAsync(existingBook.Id))
            .ReturnsAsync(existingBook);

        _repositoryMock
            .Setup(r => r.UpdateAsync(It.IsAny<Book>()))
            .Returns(Task.CompletedTask);

        var updateDto = new UpdateBookDto
        (existingBook.Id,
            "New Title",
            "New Author",
            10.0,
            5,
            "2222222222"
        );
        // Act
        await _service.UpdateAsync(updateDto);

        // Assert
        Assert.Equal("New Title", existingBook.Title);
        Assert.Equal("New Author", existingBook.Author);
        Assert.Equal(10.0, existingBook.Price);
        Assert.Equal(5, existingBook.CopiesAvailable);
        Assert.Equal("2222222222", existingBook.ISBN);
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrowKeyNotFoundException()
    {
        // Arrange
        var updateDto = new UpdateBookDto
        (Guid.NewGuid(),
            "New Title",
            "New Author",
            10.0,
            5,
            "2222222222"
        );

        _repositoryMock
            .Setup(r => r.GetByIdAsync(updateDto.Id))
            .ReturnsAsync((Book?)null);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.UpdateAsync(updateDto));
    }
}
