namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //    #region Assignment_1
            //    // Q1
            //    string yearText = "2023";
            //        int yearInt = int.Parse(yearText);
            //    Console.WriteLine(yearInt);
            //    string badText = "abc";
            //       if (int.TryParse(badText, out int result)) {
            //        Console.WriteLine($"Done{result}");
            //    }else { Console.WriteLine(badText); }

            //    //Q2
            //    int page = 464;
            //    string pageText = page.ToString();
            //    Console.WriteLine(pageText.GetType());

            //    //Q3
            //    int copies = 100;
            //    object objCopies = copies;
            //    Console.WriteLine(objCopies);
            //    int intCopies = (int)objCopies;
            //    Console.WriteLine(intCopies);

            //    //Q4
            //    int? year = null;
            //    Console.WriteLine(year.HasValue);
            //    year = 2023;
            //    Console.WriteLine(year.HasValue);
            //    Console.WriteLine(year.Value);

            //    //Q5
            //    string? review = null;
            //    Console.WriteLine(review == null);
            //    Console.WriteLine("hello");
            //    //Q6


            //Book? book = null;
            //string? title = book?.Title;
            //Console.WriteLine($"title = {title}");

            //    //Q7
            //    Console.WriteLine(title ?? "untitled");
            //    title ??= "untitled";
            //    Console.WriteLine(title);

            //    //Q8
            //    string? name = "Ahmed";
            //    string confirmedName = name!;
            //    Console.WriteLine(confirmedName);


            //    #endregion

            #region Assignment_2
            //Q1
            int pages = 464;
            bool isAvailable = true;
            if (pages > 300 && isAvailable)
            {
                Console.WriteLine("You can borrow this book");
            }

            //Q2
            string title = "Refactoring";
            switch (title)
            {
                case "Clean Code":
                    Console.WriteLine("Great choice!");
                    break;
                case "Refactoring":
                    Console.WriteLine("Nice pick!");
                    break;
                default:
                    Console.WriteLine("Never heard of it");
                    break;
            }

            //Q3

            string sizeLabel = pages > 300 ? "Long Book" : "Short Book";
            Console.WriteLine(sizeLabel);

            //Q4

            string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
            for (int i = 0; i < books.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {books[i]}");
            }

            //Q5

            int index = 0;
            while (index < books.Length)
            {
                Console.WriteLine(books[index]);
                index++;
            }

            //Q6
            int count = 0;
            do
            {
                Console.WriteLine("Checking book...");
                count++;
            }
            while (count < 3);


            //Q7
            foreach (string book in books)
            {
                Console.WriteLine(book);

            }


            //Q8
            for (int i = 0; i < books.Length; i++)
            {
                if (books[i] == "Refactoring")
                {
                    break;
                }
                Console.WriteLine(books[i]);

            }

            //Q9
            for (int i = 0; i < books.Length; i++)
            {
                if (books[i] == "The Pragmatic Programmer")
                {
                    continue;
                }
                Console.WriteLine(books[i]);
            }

            //Q10
            PrintFirstBook();
            #endregion

        }
        static void PrintFirstBook()
        {
            string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

            if (books.Length == 0)
            {
                return;
            }

            Console.WriteLine(books[0]);
        }

    }

    class Book
    {
        public string? Title { get; set; }
    }

}
