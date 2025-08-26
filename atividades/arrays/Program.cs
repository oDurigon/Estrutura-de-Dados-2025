// See https://aka.ms/new-console-template for more information
using System.Globalization;

Console.WriteLine("Hello, World!");

Console.WriteLine(" ");
Console.WriteLine("informe seu nome: ");

// -> ? <- operador de nullable indica que a variável pode receber valor nulo
string? name = Console.ReadLine();
Console.WriteLine($"seja bem vindo {name}");

//declarando um vetor sem inicialização

int[] numbers;

//inicializando o vetor 

numbers = new int[5];
int[] numbers2 = new int[5];

numbers2 = new int[5];

numbers2[0] = 1;
numbers2[1] = 2;
numbers2[2] = 3;
numbers2[3] = 4;
numbers2[4] = 5;

int[] numbers3 = new int[] { 1, 2, 3, 4, 5 };

int[] numbers4 = { 1, 2, 3, 4, 5 };

string[] months = new string[12];
for (int i = 1; i <= 12; i++)
{
    DateTime firstday =
    new DateTime(DateTime.Now.Year, i, 1);

    string monthname = firstday.ToString("MMMM");
    CultureInfo.CreateSpecificCulture("en-US");

    months[i - 1] = monthname;

}

foreach (var month in months)
{
    Console.WriteLine(month);
}

// array mult-dimensional 
// 2 dimensões

int[,] numbers52 = new int[5, 2];

// 3 dimensões

int[,,] numbers53 = new int[5, 2, 3];


//inicializando matriz valorada

int[,] numbers5 = new int[5, 2];

