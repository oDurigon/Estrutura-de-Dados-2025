Console.WriteLine("Enter the length of the fibonacci series: ");
int length = Convert.ToInt32(Console.ReadLine());
for (int i = 0; i < length; i++)
{
    Console.Write("{0} ", FibonacciSeries(i));
}
Console.ReadLine();

static int FibonacciSeries(int n)
{
    if (n == 0) return 0; //retorno o primeiro numero de fibonacci
    if (n == 1) return 1; //retorno o segundo numero de fibonacci
    return FibonacciSeries(n - 1) + FibonacciSeries(n - 2);
}

static int factorial(int num)
{
    if (num == 0)
        return 1;
    else
        return num * factorial(num - 1);
}
