// Kaue Tavares Barbosa
using System;

byte valor1;
short valor2;
int valor3;
long valor4;
float valor5;

Console.Write("Digite o primeiro valor (byte): ");
valor1 = byte.Parse(Console.ReadLine());

Console.Write("Digite o segundo valor (short): ");
valor2 = short.Parse(Console.ReadLine());

Console.Write("Digite o terceiro valor (int): ");
valor3 = int.Parse(Console.ReadLine());

Console.Write("Digite o quarto valor (long): ");
valor4 = long.Parse(Console.ReadLine());

Console.Write("Digite o quinto valor (float): ");
valor5 = float.Parse(Console.ReadLine());

double soma = valor1 + valor2 + valor3 + valor4 + valor5;
decimal media = (decimal)soma / 5;
int parteInteira = (int)media;
char caractere = (char)parteInteira;

Console.WriteLine();
Console.WriteLine($"Soma: {soma}");
Console.WriteLine($"Média: {media}");
Console.WriteLine($"Parte Inteira: {parteInteira}");
Console.WriteLine($"Carácter: {caractere}");