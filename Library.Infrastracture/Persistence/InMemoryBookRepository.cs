using Library.Domain.Entities;
using Library.Domain.Interfaces;

namespace Library.Infrastructure.Persistence;

public class InMemoryBookRepository : IBookRepository
{
    private readonly List<Book> _store = Data.Books;

    public Task AddAsync(Book book)
    {
        _store.Add(book);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id)
    {
        var existing = _store.FirstOrDefault(b => b.Id == id);
        if (existing != null)
            _store.Remove(existing);
        return Task.CompletedTask;
    }

    public Task<List<Book>> GetAllAsync()
    {
        return Task.FromResult(_store.Select(b => b).ToList());
    }

    public Task<Book?> GetByIdAsync(Guid id)
    {
        var book = _store.FirstOrDefault(b => b.Id == id);
        return Task.FromResult(book);
    }

    public Task UpdateAsync(Book book)
    {
        var existing = _store.FirstOrDefault(b => b.Id == book.Id);
        if (existing != null)
        {
            existing.Update(book.Title, book.Author, book.Price, book.CopiesAvailable, book.ISBN);
        }
        return Task.CompletedTask;
    }

    public Task<List<Book>> SearchAsync(string query)
    {
        var results = _store
            .Where(b => b.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                        b.Author.Contains(query, StringComparison.OrdinalIgnoreCase)
                ).ToList();

        return Task.FromResult(results);
    }
}
