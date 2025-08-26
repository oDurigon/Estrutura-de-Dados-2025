using System;
class Program
{
    public static void Main()
    {
        int fatorial, num;
        Console.Write("Coloque um numero para fatoriar: ");

        // take input from user 
        num = Convert.ToInt32(Console.ReadLine());

        Program obj = new Program();

        // calling recursive function   
        fatorial = obj.factorial(num);

        Console.WriteLine("Fatorial de {0} é {1}.", num, fatorial);
    }

    // recursive function 
    public int factorial(int num)
    {
        // termination condition
        if (num == 0)
            return 1;
        else
            // recursive call
            return num * factorial(num - 1);
    }
}