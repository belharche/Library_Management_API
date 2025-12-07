namespace Library.Domain.Entities;

public class Book
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Author { get; private set; } = string.Empty;
    public string? ISBN { get; private set; }
    public double Price { get; private set; }
    public int CopiesAvailable { get; private set; }

    public Book(string title, string author, double price, int copiesAvailable, string? isbn = null)
    {
        Id = Guid.NewGuid();
        Title = title;
        Author = author;
        Price = price;
        CopiesAvailable = copiesAvailable;
        ISBN = isbn;
    }

    public void Update(string title, string author, double price, int copiesAvailable, string? isbn = null)
    {
        Title = title;
        Author = author;
        Price = price;
        CopiesAvailable = copiesAvailable;
        ISBN = isbn;
    }
}
