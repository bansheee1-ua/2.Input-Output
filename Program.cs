using System;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

Console.Write("Введіть рік: ");
int year = Convert.ToInt32(Console.ReadLine());

if (year % 400 == 0 || (year % 4 == 0 && year % 100 != 0))
{
    Console.WriteLine("Рік високосний");
}
else
{
    Console.WriteLine("Рік не високосний");
}
