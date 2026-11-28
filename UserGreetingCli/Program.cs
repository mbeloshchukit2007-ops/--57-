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

Console.Write("Введіть ваш вік: ");
if (int.TryParse(Console.ReadLine(), out int age) && age >= 0)
{
    string status = age >= 18 ? "повнолітній користувач" : "неповнолітній користувач";
    Console.WriteLine($"Користувач: {userName}, вік: {age} ({status}).");
}
else
{
    Console.WriteLine($"Користувач: {userName}, некоректне значення віку.");
}
