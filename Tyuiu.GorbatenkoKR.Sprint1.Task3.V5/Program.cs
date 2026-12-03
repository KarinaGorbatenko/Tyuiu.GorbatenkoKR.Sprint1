// See https://aka.ms/new-console-template for more information
using Tyuiu.GorbatenkoKR.Sprint1.Task3.V5.Lib;
internal class Program
{
    static void Main(string[] args)
    {
        Console.Title = "Спринт #1 | Выполнила: Горбатенко К. Р. | ИСПБ-26-1";

        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #1                                                               *");
        Console.WriteLine("* Тема: Операторы составного присваивания                                 *");
        Console.WriteLine("* Задание #1.3                                                            *");
        Console.WriteLine("* Вариант #5                                                              *");
        Console.WriteLine("* Выполнила: Горбатенко К. Р. | ИСПБ-26-1                                 *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* УСЛОВИЕ:                                                                *");
        Console.WriteLine("* Вычислить расстояние между населенными пунктами по карте.               *");
        Console.WriteLine("* Ответ округлить до 3 знаков после запятой.                              *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
        Console.WriteLine("***************************************************************************");

        double scale = 120;
        double distance = 3.5;

        Console.WriteLine("Масштаб карты: " + scale);
        Console.WriteLine("Расстояние на карте: " + distance);

        distance *= scale;

        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
        Console.WriteLine("***************************************************************************");

        Console.WriteLine("Расстояние = " + Math.Round(distance, 3) + " км");

        Console.ReadKey();
    }
}
