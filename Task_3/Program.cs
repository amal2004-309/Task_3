using System.Drawing;
using System.Runtime.InteropServices;

namespace Task_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question_1

            //Question 01
            //Given int pages = 464;, write an if / else statement that
            //prints “Long Book” if pages is greater than 300, otherwise prints “Short
            //Book”.

            int pages = 464;
                if (pages > 300)
                {
                    Console.WriteLine("Long Book");
                }
                else
                {
                    Console.WriteLine("Short Book");
                }


            #endregion


            #region Question_2

            //Question 02
            //Given int pages = 464; and bool isAvailable = true;, print
            //“You can borrow this book” only if pages is greater than 300 and
            //isAvailable is true.Use the && operator.

            int pages2 = 464;
            bool isAvailable = true;
            if (pages2 >300 && isAvailable)
                   {
                            Console.WriteLine("You can borrow this book");
                   }

            #endregion



            #region Question_3

            /*
                Question 03
                Given string title = “Refactoring”;, write a switch
                statement that prints: - “Great choice!” if the title is “Clean Code” -
                “Nice pick!” if it’s “Refactoring” - “Never heard of it” for anything
                else.
             */

            string title = "Refactoring";

            switch(title)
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
            #endregion


            #region Question_4

            /*
                Question 04 
                Given string[] books = { “Clean Code”, “The Pragmatic
                Programmer”, “Refactoring” };, use a for loop to print each book with
                its position number, like: 1. Clean Code

            */

            string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

            for (int i = 0; i < books.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {books[i]}");
            }

            #endregion


            #region Question_5

            /*
                Question 05
                Using the same books array, use a while loop to print every
                book title.
             */

            string[] books1 = { "Clean Code", "The Pragmatic Programmer", "Refactoring" }; // length of array is 3
            int j = 0;
            while (j < books1.Length)
            {
                Console.WriteLine($"{j + 1}. {books1[j]}");
                j++;
            }

            #endregion

            #region Question_6

            /*
                Question 06
                 Write a do-while loop that prints “Checking book…” exactly 3
                times.
             */

            int k = 0;
            do
            {
                Console.WriteLine("Checking book...");    //Print "Checking book..." exactly 3 times
                k++;
            } while (k < 3);

            #endregion


            #region Question_7

            /*
      
                Question 07
                Using the same books array, use a foreach loop to print
                every book title
                    
             */

            string[] books2 = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

            foreach (var item in books)
                {
                Console.WriteLine(item);      
                }

            #endregion


            #region Question_8

            /*
                Question 08
                Using the same books array, loop through it and print each
                title, but stop completely (break) once you reach “Refactoring”.
             */

            string[] books3 = { "Clean Code", "The Pragmatic Programmer", "Refactoring"};
            
            foreach (var item in books3)
            {
                Console.WriteLine(item);
                if (item == "Refactoring")
                {
                    break;
                }
            }

            #endregion


            #region Question_9

            /*   
                Question 09
                 Using the same books array, print every title except “The
                Pragmatic Programmer” (skip it with continue, don’t stop the loop( 
             */


            string[] books4 = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

            foreach (var item in books4)
            {
                if (item == "The Pragmatic Programmer")
                {
                    continue;
                }
                Console.WriteLine(item);
            }

            #endregion
        }
    }
}
