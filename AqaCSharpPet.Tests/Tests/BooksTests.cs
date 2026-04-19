using AqaCSharpPet.Tests.Clients;
using AqaCSharpPet.Tests.Helpers;
using FluentAssertions;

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
}