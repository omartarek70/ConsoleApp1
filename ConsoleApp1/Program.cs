namespace ConsoleApp1
{
    using System;

    namespace Session2Assignment
    {
        // Book class used across all questions
        class Book
        {
            public string Title { get; set; }
            public int Pages { get; set; }

            public Book(string title, int pages)
            {
                Title = title;
                Pages = pages;
            }

            public override string ToString()
            {
                return $"Book: {Title}, {Pages} pages";
            }
        }

        class Program
        {
            static void Main(string[] args)
            {
                Q1();
                Q2();
                Q3();
                Q4();
                Q5();
                Q6();
                Q7();
                Q8();
                Q9();
                Q10();
                Q11();
                Q12();
                Q13();
                Q14();
                Q15();
            }

            // Q1: Book stored in an object variable, printed
            static void Q1()
            {
                Console.WriteLine("---- Q1 ----");
                object book = new Book("Clean Code", 464);
                Console.WriteLine(book); // calls ToString() automatically
            }

            // Q2: ToString(), Equals(), GetHashCode(), GetType()
            static void Q2()
            {
                Console.WriteLine("---- Q2 ----");
                Book book = new Book("Clean Code", 464);

                Console.WriteLine(book.ToString());
                Console.WriteLine(book.Equals(book));   
                Console.WriteLine(book.GetHashCode());
                Console.WriteLine(book.GetType());
            }

            // Q3: compile-time error explanation
            static void Q3()
            {
                Console.WriteLine("---- Q3 ----");
                
                int pages = 464; 
                Console.WriteLine(pages);
            }

            // Q4: try/catch/finally with division by zero
            static void Q4()
            {
                Console.WriteLine("---- Q4 ----");
                int denominator = 0;
                try
                {
                    int result = 10 / denominator;
                    Console.WriteLine(result);
                }
                catch (DivideByZeroException)
                {
                    Console.WriteLine("Cannot divide by zero");
                }
                finally
                {
                    Console.WriteLine("Done");
                }
            }

            // Q5: implicit conversion int -> double
            static void Q5()
            {
                Console.WriteLine("---- Q5 ----");
                int pages = 300;
                double pagesAsDouble = pages; 
                Console.WriteLine(pagesAsDouble);
            }

            // Q6: explicit cast double -> int
            static void Q6()
            {
                Console.WriteLine("---- Q6 ----");
                double price = 49.99;
                int priceAsInt = (int)price; 
                Console.WriteLine(priceAsInt);
            }

            // Q7: Convert class
            static void Q7()
            {
                Console.WriteLine("---- Q7 ----");
                string pagesText = "464";
                int pages = Convert.ToInt32(pagesText);
                Console.WriteLine(pages);
            }

            // Q8: int.Parse() and int.TryParse()
            static void Q8()
            {
                Console.WriteLine("---- Q8 ----");
                string yearText = "2023";
                int year = int.Parse(yearText);
                Console.WriteLine(year);

                string badText = "abc";
                if (int.TryParse(badText, out int value))
                {
                    Console.WriteLine(value);
                }
                else
                {
                    Console.WriteLine("Invalid number");
                }
            }

            // Q9: int -> string using ToString(), then GetType()
            static void Q9()
            {
                Console.WriteLine("---- Q9 ----");
                int pages = 464;
                string pagesText = pages.ToString();
                Console.WriteLine(pagesText);
                Console.WriteLine(pagesText.GetType());
            }

            // Q10: boxing and unboxing
            static void Q10()
            {
                Console.WriteLine("---- Q10 ----");
                int copies = 100;
                object boxed = copies;        
                int unboxed = (int)boxed;     
                Console.WriteLine(boxed);
                Console.WriteLine(unboxed);
            }

            // Q11: nullable int
            static void Q11()
            {
                Console.WriteLine("---- Q11 ----");
                int? year = null;
                Console.WriteLine(year.HasValue);
                year = 2023;
                Console.WriteLine(year.Value);
            }

            // Q12: nullable string
            static void Q12()
            {
                Console.WriteLine("---- Q12 ----");
                string? reviewer = null;
                Console.WriteLine(reviewer == null);
            }

            // Q13: null-conditional operator ?.
            static void Q13()
            {
                Console.WriteLine("---- Q13 ----");
                Book? book = null;
                string? title = book?.Title; 
                Console.WriteLine(title);
            }

            // Q14: ?? and ??=
            static void Q14()
            {
                Console.WriteLine("---- Q14 ----");
                Book? book = null;
                string? title = book?.Title;

                Console.WriteLine(title ?? "Untitled"); 
                title ??= "Untitled";                  
                Console.WriteLine(title);
            }

            // Q15: null-forgiving operator !
            static void Q15()
            {
                Console.WriteLine("---- Q15 ----");
                string? name = "omartarek";
                string confirmedName = name!; 
                Console.WriteLine(confirmedName);
            }
        }
    }
}
