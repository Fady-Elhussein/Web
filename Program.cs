using ConsoleApp5;

namespace ConsoleApp5
{
    internal class Program
    {   delegate bool pradicate(Books books);
        static bool greaterThan200(Books books) => books.Price > 200;
        static bool StartwithA(Books books) => books.Title.StartsWith("A");


        static bool EndtwithC(Books books) => books.Title.EndsWith("C");
        static int CountBooks(List<Books> books, pradicate pradicate)
        {
            int count = 0;
            foreach (var book in books)
            {
                if (pradicate(book))
                {
                    count++;
                }
            }
            return count;
        }

        static void Main(string[] args)
        {


            List<Books> books = new List<Books>()
            {
                new Books{Title="Book1", Price=100},
                new Books{Title="Book2", Price=200},
                new Books{Title="Book3", Price=300},
                new Books{Title="Aook4", Price=400},
                new Books{Title="Book5", Price=500},
            };


            pradicate greaterThan = greaterThan200;
            pradicate StartWithA1 = StartwithA;
            pradicate end = EndtwithC;

            Console.WriteLine(CountBooks(books, (Books books) => books.Price > 200));
            Console.WriteLine(CountBooks(books, (Books books) => books.Title.StartsWith("A")));
         Console.WriteLine( CountBooks(books, StartWithA1));
         Console.WriteLine( CountBooks(books,EndtwithC));



            var x = new
            {
                Name = "John",
                Age = 30
            };
                         Console.WriteLine($"Name: {x.Name}, Age: {x.Age}");






        }




    }
}












