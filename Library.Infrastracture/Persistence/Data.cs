using Library.Domain.Entities;
using System;
using System.Collections.Generic;

namespace Library.Infrastructure.Persistence;

public static class Data
{
    public static List<Book> Books = new()
    {
        new Book(
            title: "The Great Gatsby",
            author: "F. Scott Fitzgerald",
            price: 10.99,
            copiesAvailable: 5,
            isbn: "9780743273565"
        ),
        new Book(
            title: "To Kill a Mockingbird",
            author: "Harper Lee",
            price: 12.99,
            copiesAvailable: 3,
            isbn: "9780061120084"
        ),
        new Book(
            title: "1984",
            author: "George Orwell",
            price: 9.99,
            copiesAvailable: 4,
            isbn: "9780451524935"
        )
    };
}
