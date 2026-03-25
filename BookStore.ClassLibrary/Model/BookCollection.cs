namespace BookStore.Tests;

public class BookCollection : IBookCollection
{
    List<Book> _books = new List<Book>();

    public int Count => _books.Count;

    void IBookCollection.Add(Book book)
    {

        _books.Add(book);
    }

    IEnumerable<Book> Books() => new List<Book>(_books);

}