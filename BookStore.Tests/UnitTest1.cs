namespace BookStore.Tests;

public class Tests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void AddBook_ShouldAddBookToInternalList_WhenBookIsValid()
    {
        //Arrange
        IBookCollection bookCollection = new BookCollection();
        Book validBook = new Book("H.C. Andersens samlede eventyr", 250);
        
        //Act
        bookCollection.Add(validBook);

        //Assert
        Assert.That(bookCollection.Count == 1, $"The book '{validBook.Title}' was not added");

    }
    
    [Test]
    public void AddBook_ShouldRejectBook_WhenBookIsInValid()
    {
        Assert.Pass();
    }

}