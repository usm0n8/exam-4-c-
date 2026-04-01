using System;

namespace exam_4;

public class Library : ILibrary
{
    List<Book> books = [];
    int cnt = 0;
    public void AddBook(Book book)
    {
        cnt++;
        book.Id = cnt;
        books.Add(book);
    }

    public void DeleteBook(Book book)
    {
        foreach (var item in books)
        {
            if(item.Id == book.Id)
            {
                books.Remove(item);
                return;
            }
        }
        System.Console.WriteLine("Not found!");
    }

    public void DisplayBook()
    {
        
        foreach (var item in books)
        {
            System.Console.WriteLine(item.Id + " " + item.Author + " " + item.Tittle);
        }
    }

    public void SearchBookByAuthor(string author)
    {
        foreach (var item in books)
        {
            if(item.Author == author)
            {
                System.Console.WriteLine(item.Id + " " + item.Tittle);
            }
        }
    }

    public void SearchBookByTittle(string tittle)
    {
        foreach (var item in books)
        {
            if(item.Tittle == tittle)
            {
                System.Console.WriteLine(item.Id + " " + item.Author);
            }
        }
    }

    public void UpdateBook(Book book)
    {
        foreach (var item in books)
        {
            if(item.Id == book.Id)
            {
                item.Author = book.Author;
                item.Tittle = book.Tittle;
                return;
            }
        }
    }
}
