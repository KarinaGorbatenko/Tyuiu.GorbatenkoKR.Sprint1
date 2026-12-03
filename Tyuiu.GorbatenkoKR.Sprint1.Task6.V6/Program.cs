using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Tyuiu.GorbatenkoKR.Sprint1.Task6.V6.Lib;
// See https://aka.ms/new-console-template for more information


    class Program

{

    static void Main(string[] args)

    {
        Console.Title = "Спринт #1 | Выполнила: Горбатенко К. Р. | ИСПБ-26-1";

        Console.WriteLine("********************************************************");
        Console.WriteLine("* Спринт #1");
        Console.WriteLine("* Тема: Работа со строками Класс String");
        Console.WriteLine("* Задание #1.6");
        Console.WriteLine("* Вариант #6");
        Console.WriteLine("* Выполнила: Горбатенко К. Р. | ИСПБ-26-1");
        Console.WriteLine("********************************************************");
        Console.WriteLine("* УСЛОВИЕ:");
        Console.WriteLine("* Пользователь вводит текст. Напечатать все слова,");
        Console.WriteLine("* удалив из них первую букву.");
        Console.WriteLine("********************************************************");
        Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:");
        Console.WriteLine("Текст, введенный пользователем");
        Console.WriteLine("********************************************************");

        DataService ds = new DataService();

        Console.WriteLine("Введите строку:");
        string str = Console.ReadLine() ?? "";

        Console.WriteLine("********************************************************");
        Console.WriteLine("* РЕЗУЛЬТАТ:");
        Console.WriteLine("********************************************************");

        Console.WriteLine(ds.DeleteFirstLetter(str));

        Console.ReadKey();
    }


}


