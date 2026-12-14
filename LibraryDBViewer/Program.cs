using LibraryDBViewer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

var config = new ConfigurationBuilder()
    .AddUserSecrets<Program>()
    .Build();

string connectionString = config.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not found.");

var options = new DbContextOptionsBuilder<LibraryContext>()
    .UseSqlServer(connectionString)
    .Options;

using var db = new LibraryContext(options);
var query = db.Books.Count();

Console.WriteLine($"Antal böcker: {query}");

// 1. Alla böcker i bokstavsordning

var books = db.Books
    .OrderBy(b => b.Title)
    .ToList();

foreach (var book in books)
{
    Console.WriteLine($"Titel: {book.Title}");
}

// 2. WHERE Alla böcker som är publicerade efter 1970

var booksAfter1970 = db.Books
    .Where(b => b.PublishedYear > 1970);

Console.WriteLine(booksAfter1970.ToQueryString()); // Visar SQL-frågan som genereras av LINQ

// 3. Välj ut kolumner (Title, År) från alla böcker
var titles = db.Books
    .Where(b => b.PublishedYear > 1970)
    .Select(b => new { b.Title, b.PublishedYear })
    .ToList();

// 4. JOIN - Hämta alla böcker med författarnamn
var booksWithAuthors = db.Books
    .Include(book => book.Author) // Använd Include för att ladda författardata
    .Select(book => new { book.Title, AuthorName = book.Author.Name }); // Använd Select för att välja ut de kolumner du vill ha

Console.WriteLine(booksWithAuthors.ToQueryString());

// 5. JOIN - Hämta alla pågående lån med boktitel och låntagarens namn
var activeLoans = db.Loans
    .Include(l => l.Book)
    .Include(l => l.Borrower)
    .Where(l => l.ReturnedDate == null)
    .Select(l => new { l.Book.Title, BorrowerName = l.Borrower.Name });

Console.WriteLine(activeLoans.ToQueryString());