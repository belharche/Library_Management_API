using Library.Application.DTOs;
using Library.Application.Exceptions;
using Library.Application.Interfaces;
using Library.Domain.Entities;
using Library.Domain.Interfaces;

namespace Library.Application.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _repository;

    public BookService(IBookRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> CreateAsync(CreateBookDto dto)
    {
        // Validate the DTO First
        dto.Validate();

        var book = new Book(
                    dto.Title,
                    dto.Author,
                    dto.Price,
                    dto.CopiesAvailable,
                    dto.ISBN
                );

        await _repository.AddAsync(book);
        return book.Id;
    }

    public async Task DeleteAsync(Guid id) => await _repository.DeleteAsync(id);

    public async Task<List<BookDto>> GetAllAsync()
    {
        var books = await _repository.GetAllAsync();

        return books.Select(b => new BookDto(
                                        b.Id,
                                        b.Title,
                                        b.Author,
                                        b.Price,
                                        b.CopiesAvailable,
                                        b.ISBN
                                    )).ToList();
    }

    public async Task<BookDto?> GetByIdAsync(Guid id)
    {
        var book = await _repository.GetByIdAsync(id);

        if (book is null)
            throw new BookNotFoundException($"Book with ID {id} not found.");

        return new BookDto(
                    book.Id,
                    book.Title,
                    book.Author,
                    book.Price,
                    book.CopiesAvailable,
                    book.ISBN
                );
    }

    public async Task UpdateAsync(UpdateBookDto dto)
    {
        var book = await _repository.GetByIdAsync(dto.Id);
        if (book is null) throw new BookNotFoundException("Book not found.");

        book.Update(
            dto.Title,
            dto.Author,
            dto.Price,
            dto.CopiesAvailable,
            dto.ISBN
        );

        await _repository.UpdateAsync(book);
    }

    public async Task<List<BookDto>> SearchAsync(string query)
    {
        var books = await _repository.SearchAsync(query);

        return books.Select(b => new BookDto(
                                        b.Id,
                                        b.Title,
                                        b.Author,
                                        b.Price,
                                        b.CopiesAvailable,
                                        b.ISBN
                                    )).ToList();
    }
}
