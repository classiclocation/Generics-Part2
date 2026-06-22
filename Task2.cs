using System;
using System.Collections.Generic;

class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public string Genre { get; set; }
    public int Year { get; set; }

    public void Show()
    {
        Console.WriteLine(Title + " | " + Author + " | " +
                          Genre + " | " + Year);
    }
}

class Program
{
    static Book ReadBook()
    {
        Book book = new Book();

        Console.Write("Title: ");
        book.Title = Console.ReadLine();

        Console.Write("Author: ");
        book.Author = Console.ReadLine();

        Console.Write("Genre: ");
        book.Genre = Console.ReadLine();

        Console.Write("Year: ");
        book.Year = int.Parse(Console.ReadLine());

        return book;
    }

    static LinkedListNode<Book> GetNode(LinkedList<Book> books, int index)
    {
        LinkedListNode<Book> node = books.First;

        for (int i = 0; i < index; i++)
        {
            node = node.Next;
        }

        return node;
    }

    static void ShowAll(LinkedList<Book> books)
    {
        if (books.Count == 0)
        {
            Console.WriteLine("Empty");
            return;
        }

        int number = 1;

        foreach (Book book in books)
        {
            Console.Write(number + ". ");
            book.Show();
            number++;
        }
    }

    static void Search(LinkedList<Book> books)
    {
        Console.WriteLine("1 Title | 2 Author | 3 Genre | 4 Year");
        Console.Write("Field: ");
        int field = int.Parse(Console.ReadLine());

        Console.Write("Value: ");
        string value = Console.ReadLine();
        bool found = false;

        foreach (Book book in books)
        {
            bool match = false;

            if (field == 1 && book.Title.ToLower().Contains(value.ToLower()))
            {
                match = true;
            }
            else if (field == 2 && book.Author.ToLower().Contains(value.ToLower()))
            {
                match = true;
            }
            else if (field == 3 && book.Genre.ToLower().Contains(value.ToLower()))
            {
                match = true;
            }
            else if (field == 4 && book.Year == int.Parse(value))
            {
                match = true;
            }

            if (match)
            {
                book.Show();
                found = true;
            }
        }

        if (found == false)
        {
            Console.WriteLine("Not found");
        }
    }

    static void RemoveByTitle(LinkedList<Book> books)
    {
        Console.Write("Title: ");
        string title = Console.ReadLine();
        LinkedListNode<Book> node = books.First;

        while (node != null)
        {
            if (node.Value.Title.ToLower() == title.ToLower())
            {
                books.Remove(node);
                Console.WriteLine("Removed");
                return;
            }

            node = node.Next;
        }

        Console.WriteLine("Not found");
    }

    static void Main()
    {
        LinkedList<Book> books = new LinkedList<Book>();
        int choice = -1;

        while (choice != 0)
        {
            Console.WriteLine("\n1 Add end | 2 Add start | 3 Add position");
            Console.WriteLine("4 Remove title | 5 Edit | 6 Search | 7 Show");
            Console.WriteLine("8 Remove start | 9 Remove end | 10 Remove position");
            Console.WriteLine("0 Exit");
            Console.Write("Choice: ");
            choice = int.Parse(Console.ReadLine());

            if (choice == 1)
            {
                books.AddLast(ReadBook());
            }
            else if (choice == 2)
            {
                books.AddFirst(ReadBook());
            }
            else if (choice == 3)
            {
                Console.Write("Position: ");
                int position = int.Parse(Console.ReadLine());

                if (position >= 1 && position <= books.Count + 1)
                {
                    Book book = ReadBook();

                    if (position == 1)
                    {
                        books.AddFirst(book);
                    }
                    else if (position == books.Count + 1)
                    {
                        books.AddLast(book);
                    }
                    else
                    {
                        books.AddBefore(GetNode(books, position - 1), book);
                    }
                }
            }
            else if (choice == 4)
            {
                RemoveByTitle(books);
            }
            else if (choice == 5)
            {
                ShowAll(books);
                Console.Write("Number: ");
                int number = int.Parse(Console.ReadLine());

                if (number >= 1 && number <= books.Count)
                {
                    GetNode(books, number - 1).Value = ReadBook();
                }
            }
            else if (choice == 6)
            {
                Search(books);
            }
            else if (choice == 7)
            {
                ShowAll(books);
            }
            else if (choice == 8 && books.Count > 0)
            {
                books.RemoveFirst();
            }
            else if (choice == 9 && books.Count > 0)
            {
                books.RemoveLast();
            }
            else if (choice == 10)
            {
                ShowAll(books);
                Console.Write("Number: ");
                int number = int.Parse(Console.ReadLine());

                if (number >= 1 && number <= books.Count)
                {
                    books.Remove(GetNode(books, number - 1));
                }
            }
        }
    }
}
