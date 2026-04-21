using AqaCSharpPet.Tests.Clients;
using AqaCSharpPet.Tests.Helpers;
using FluentAssertions;
using System.Linq;

namespace AqaCSharpPet.Tests.Tests;

[TestFixture]
public class BooksTests
{
    private BooksClient _booksClient = null!;

    [SetUp]
    public void Setup()
    {
        var httpClient = ApiClientFactory.Create();
        _booksClient = new BooksClient(httpClient);
    }

    [Test]
    public async Task GetBookId_ShouldReturnBookWithCorrectId()
    {
        const int bookId = 1;

        var book = await _booksClient.GetBookByIdAsync(bookId);

        book.Should().NotBeNull();
        book!.Id.Should().Be(bookId);
        book.Title.Should().NotBeNullOrWhiteSpace();
    }

    [Test]
    public async Task GetAllBooks_ShouldReturnNonEmptyBooksList()
    {
        var books = await _booksClient.GetAllBooksAsync();

        books.Should().NotBeNull();
        books.Should().NotBeEmpty();

        var firstBook = books.First();

        firstBook.Id.Should().BeGreaterThan(0);
        firstBook.Title.Should().NotBeNull();
        firstBook.Publisher.Should().NotBeNull();
    }
}