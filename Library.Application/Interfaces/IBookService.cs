using Library.Application.DTOs;

namespace Library.Application.Interfaces;

public interface IBookService
{
    Task<List<BookDto>> GetAllAsync();
    Task<BookDto?> GetByIdAsync(Guid id);
    Task<Guid> CreateAsync(CreateBookDto dto);
    Task UpdateAsync(UpdateBookDto dto);
    Task DeleteAsync(Guid id);
    Task<List<BookDto>> SearchAsync(string query);
}
