namespace ConsoleApp13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Assignment
            {
                // Q1: Create a one-dimensional array double[] prices with the values
                // 25.5, 40.0, 33.75. Print the second price (index 1).
                double[] prices = { 25.5, 40.0, 33.75 };
                Console.WriteLine(prices[1]);                // Output: 40


                // Q2: Create a 2x2 multidimensional array int[,] shelfCopies where shelf 0 has 3, 5
                // copies and shelf 1 has 1, 4 copies. Print the number of copies on shelf 1, slot 0.
                int[,] shelfCopies = { { 3, 5 }, { 1, 4 } };
                Console.WriteLine(shelfCopies[1, 0]);        // Output: 1


                // Q3: Write a method called PrintWelcomeMessage that takes no parameters
                // and prints "Welcome to the Library!". Call it from Main.
                static void PrintWelcomeMessage()
                {
                    Console.WriteLine("Welcome to the Library!");
                }
                PrintWelcomeMessage();                       // Output: Welcome to the Library!


                // Q4: Write a method PrintBookTitle(string title) that prints "Book title: " + title.
                // Call it with "Clean Code".
                static void PrintBookTitle(string title)
                {
                    Console.WriteLine("Book title: " + title);
                }
                PrintBookTitle("Clean Code");                // Output: Book title: Clean Code


                // Q5: Write a method AddBonusPages(int pages) that adds 50 to pages.
                // Call it with a variable int pages = 400; and print pages afterward.
                // What do you expect to see, and why?
                static void AddBonusPages(int pages)
                {
                    pages += 50;
                }
                int pages = 400;
                AddBonusPages(pages);
                Console.WriteLine(pages);                    // Output: 400
                // Why? int is a value type, so it is passed by value (a copy).
                // The method changes the copy only, the original stays 400.


                // Q6: Write a method ApplyDiscount(double[] prices) that subtracts 5 from prices[0].
                // Call it with double[] prices = { 25.5, 40.0 }; and print prices[0] afterward.
                // What do you expect to see, and why?
                static void ApplyDiscount(double[] prices)
                {
                    prices[0] -= 5;
                }
                double[] discountPrices = { 25.5, 40.0 };
                ApplyDiscount(discountPrices);
                Console.WriteLine(discountPrices[0]);        // Output: 20.5
                // Why? Arrays are reference types. The method receives a copy of the reference,
                // but it points to the SAME array in memory, so the original array changes.


                // Q7: Rewrite the method from question 5 as AddBonusPagesByRef(ref int pages) using ref.
                // Call it and print pages afterward. How is the result different from question 5?
                static void AddBonusPagesByRef(ref int pages)
                {
                    pages += 50;
                }
                AddBonusPagesByRef(ref pages);
                Console.WriteLine(pages);                    // Output: 450
                // Difference from Q5: with ref the method works on the original variable itself,
                // not a copy, so 400 + 50 = 450.


                // Q8: Write a method ReplaceArray(ref double[] prices) that replaces prices entirely
                // with a new array { 10.0, 12.5, 15.0 }.
                // Call it with your prices array and print prices.Length afterward.
                static void ReplaceArray(ref double[] prices)
                {
                    prices = new double[] { 10.0, 12.5, 15.0 };
                }
                ReplaceArray(ref prices);
                Console.WriteLine(prices.Length);            // Output: 3
                // With ref, the caller's variable now points to the new array.
                // Without ref, only the local copy of the reference would change.


                // Q9: Write a method bool TryGetPrice(string title, out double price) that returns true
                // and sets price to 25.5 if title is "Clean Code", otherwise returns false and sets price to 0.
                // Call it and print the price if found.
                static bool TryGetPrice(string title, out double price)
                {
                    if (title == "Clean Code")
                    {
                        price = 25.5;
                        return true;
                    }
                    price = 0;
                    return false;
                }
                if (TryGetPrice("Clean Code", out double foundPrice))
                {
                    Console.WriteLine(foundPrice);           // Output: 25.5
                }


                // Q10: Write a method PrintBookInfo(string title, int pages = 300) where pages is optional.
                // Call it once with only a title, and once passing both a title and pages.
                static void PrintBookInfo(string title, int pages = 300)
                {
                    Console.WriteLine($"Title: {title}, Pages: {pages}");
                }
                PrintBookInfo("Clean Code");                 // Output: Title: Clean Code, Pages: 300
                PrintBookInfo("Clean Code", 464);            // Output: Title: Clean Code, Pages: 464


                // Q11: Using the PrintBookInfo method from the question above, call it by naming
                // the parameters, passing pages before title.
                PrintBookInfo(pages: 464, title: "Clean Code");  // Output: Title: Clean Code, Pages: 464


                // Q12: Write a method PrintAllTitles(params string[] titles) that prints each title
                // on its own line. Call it with three book titles.
                static void PrintAllTitles(params string[] titles)
                {
                    foreach (string t in titles)
                    {
                        Console.WriteLine(t);
                    }
                }
                PrintAllTitles("Clean Code", "The Pragmatic Programmer", "Refactoring");
                // Output:
                // Clean Code
                // The Pragmatic Programmer
                // Refactoring
            }
            #endregion
        }
    }
}
