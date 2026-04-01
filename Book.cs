using System;

namespace exam_4;

public class Book
{
    public int Id { get; set; }
    public string? Tittle { get; set; }
    public string? Author { get; set; }
    public Book(int id, string tittle, string author)
    {
        Id = id;
        Tittle = tittle;
        Author = author;
    }
    public Book(string tittle, string author)
    {
        Tittle = tittle;
        Author = author;
    }
}
