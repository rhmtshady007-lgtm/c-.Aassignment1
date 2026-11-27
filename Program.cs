using System;
class program
{
    static void Main(string[] args)
    {
        //1
        int pages = 464;
        if (pages > 300)
        {
            Console.WriteLine("Long Book");
        }
        else
        {
            Console.WriteLine("Short Book");
        }
        //2
        bool isAvaliable = true;
        if (pages > 300 && isAvaliable)
        {
            Console.WriteLine("You can borrow this book");
        }
        //3
        string title = "Refactoring";
        switch (title)
        {
            case "clean code":
                Console.WriteLine("Great choice!");
                break;
            case "Refactoring":
                Console.WriteLine("Nice pick!");
                break;
            default:
                Console.WriteLine("Never heard of it");
                break;
        }
        //4
        string sizeLable = pages > 300 ?
            "Long Book" : "Short Book";
        Console.WriteLine(sizeLable);
        string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
        //5
        for (int i = 0; i < books.Length; i++)
        {
            Console.WriteLine((i + 1) + ". " + books[i]);
        }
        //6
        int j = 0;
        while (j < books.Length)
        {
            Console.WriteLine(books[j]);
            j++;
        }
        //7
        int k = 0;
        do
        {
            Console.WriteLine("checking book...");
            k++;
        }
        while (k < 3);
        //8
        foreach (string book in books)
        {
            Console.WriteLine(book);
        }
        //9
        for (int c = 0; c < books.Length; c++)
        {
            if (books[c] == "Refactoring")
            {
                break;
            }
            Console.WriteLine(books[c]);
        }
        //10
        for (int x = 0; x < books.Length; x++)
        {
            if (books[x] == "The Pragmatic Programmer")
            {
                continue;
            }
        }
        //11
        void PrintFirstBook()
        {
            if (books.Length == 0)
            {
                return;
            }
            Console.WriteLine(books[0]);
        }
    }
}
