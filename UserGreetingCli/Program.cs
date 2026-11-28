using System;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

Console.Write("Введіть ваше ім'я: ");
string? userName = Console.ReadLine()?.Trim();

if (string.IsNullOrEmpty(userName))
{
    userName = "Гість";
}

Console.WriteLine($"Вітаю {userName}!");
