// See https://aka.ms/new-console-template for more information
using Tyuiu.GorbatenkoKR.Sprint1.Task0.V7.Lib;
DataService ds = new DataService();

Console.Title = "Спринт #1 | Выполнила: Горбатенко К. Р. | ИСПБ-26-1";

Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #1                                                               *");
Console.WriteLine("* Тема: Базовые навыки работы в C#                                        *");
Console.WriteLine("* Задание #1.0                                                              *");
Console.WriteLine("* Вариант #7                                                              *");
Console.WriteLine("* Выполнила: Горбатенко К. Р. | ИСПБ-26-1                           *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                *");
Console.WriteLine("* Написать программу, которая вычисляет выражение 18/6*2 - (4-3)            *");
Console.WriteLine("* и печатает результат на экране.                                         *");
Console.WriteLine("*                                                                         *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* 18/6*2 - (4-3)                                                            *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");


Console.WriteLine(ds.Calculate());

Console.ReadLine();
