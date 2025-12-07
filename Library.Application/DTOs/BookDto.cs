using System.ComponentModel.DataAnnotations;

namespace Library.Application.DTOs;

public record BookDto
(
  Guid Id,
  string Title,
  string Author,
  double Price,
  int CopiesAvailable,
  string? ISBN
  );

public record CreateBookDto
(
  string Title,
  string Author,
  double Price,
  int CopiesAvailable,
  string? ISBN
)
{
  public void Validate()
  {
    if (string.IsNullOrWhiteSpace(Title))
      throw new ValidationException("Title is required.");

    if (string.IsNullOrWhiteSpace(Author))
      throw new ValidationException("Author is required.");

    if (Price <= 0)
      throw new ValidationException("Price must be greater than zero.");

    if (CopiesAvailable < 0)
      throw new ValidationException("CopiesAvailable cannot be negative.");
  }
}

public record UpdateBookDto
(
  Guid Id,
  string Title,
  string Author,
  double Price,
  int CopiesAvailable,
  string? ISBN
)
{
  public void Validate()
  {
    if (Id == Guid.Empty)
      throw new ValidationException("Id is required.");

    if (string.IsNullOrWhiteSpace(Title))
      throw new ValidationException("Title is required.");

    if (string.IsNullOrWhiteSpace(Author))
      throw new ValidationException("Author is required.");

    if (Price <= 0)
      throw new ValidationException("Price must be greater than zero.");

    if (CopiesAvailable < 0)
      throw new ValidationException("CopiesAvailable cannot be negative.");
  }
}