using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FliptheCoin
{
    internal class Program
    {
        enum Coin
        {
            head,
            tail
        }
        static void Main(string[] args)
        {
            Console.Title = "Flip the Coin";

            Random random = new Random();
            //string[] coin = { "Head", "Tail" };

            Console.Write("Enter your guess (head/ tail) or '#' to exit: ");
            string input = Console.ReadLine().ToLower();
            while(input != "#")
            {
                Coin flipped = (Coin)random.Next(2);
                //using enum to flip the coin
                if (Enum.TryParse(input, true, out Coin guess))
                {
                    string result = flipped == guess ? "CCongratulations! You got the right one!" : $"Aww! It's {flipped}. Try again next time!";
                    Console.WriteLine(result);
                    Console.Write("Enter your guess (head/ tail) or '#' to exit: ");
                    input = Console.ReadLine().ToLower();
                }
                else
                {
                    Console.WriteLine("Hey, enter only head or tail");
                    Console.Write("Enter your guess (head/ tail) or '#' to exit: ");
                    input = Console.ReadLine().ToLower();
                }

                //this below using array
                //string flippedCoin = coin[flip];
                //check input if head or tail
                //if (input == "head" || input == "tail")
                //{
                //    string result = flippedCoin.ToLower() == input ? "Congratulations! You got the right one!" : $"Aww! It's {flippedCoin}. Try again next time!";
                //    Console.WriteLine(result);
                //    Console.Write("Enter your guess (head/ tail) or '#' to exit: ");
                //    input = Console.ReadLine().ToLower();
                //}
                //else
                //{
                //    Console.WriteLine("Hey, enter only head or tail");
                //    Console.Write("Enter your guess (head/ tail) or '#' to exit: ");
                //    input = Console.ReadLine().ToLower();
                //}
            }
        }
    }
}
