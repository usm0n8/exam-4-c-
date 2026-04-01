using System;

namespace exam_4;

public interface ILibrary
{
    abstract void AddBook(Book book);
    abstract void DisplayBook();
    abstract void UpdateBook(Book book);
    abstract void DeleteBook(Book book);
    abstract void SearchBookByTittle(string tittle);
    abstract void SearchBookByAuthor(string author);
}
