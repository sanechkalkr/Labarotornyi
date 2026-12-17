using System;

Console.WriteLine("Привет, мир!");
Console.WriteLine("Моя первая программа на C#");

Console.Write("Введите свое имя:");
string? name = Console.ReadLine();

Console.WriteLine($"Привет, {name}!");

int a = 10;
int b = 20;
Console.WriteLine($"Сумма чисел: {a+b}");