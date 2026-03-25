namespace BookStore.Tests;

public class BookCollection : IBookCollection
{
    public int Count => throw new NotImplementedException();

    void IBookCollection.Add(Book validBook)
    {
        throw new NotImplementedException();
    }
}