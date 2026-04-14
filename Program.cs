using System;
namespace ErsteUebung
{
    class Program
    {
        public static void Main(String[] args)
        {
            Console.WriteLine("Please enter your age: "); 
            string input = Console.ReadLine();

            if(int.TryParse(input, out int age))
            {
            Console.WriteLine("Your age is : " + age);

            }
            else
            {
                Console.WriteLine("Invaild input! Please enter a number!");
            }

        }
    }
}