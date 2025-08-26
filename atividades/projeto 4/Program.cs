using System;
namespace RecursionDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            int x = 10;
            fun1(x);
            Console.ReadKey();
        }
        static void fun1(int n)
        {
            if (n > 0)
            {
                fun1(n - 1);
                Console.Write($"{n} ");
               
            }
        }
    }
}