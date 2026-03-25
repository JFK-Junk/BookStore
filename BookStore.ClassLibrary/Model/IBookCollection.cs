namespace BookStore.Tests;

public interface IBookCollection
{
    int Count { get; }

    public void Add(Book validBook);
}