namespace BookStore.Tests;

public interface IBookCollection
{
    int Count { get; }

    void Add(Book book);
}