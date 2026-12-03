using Tyuiu.GorbatenkoKR.Sprint1.Task5.V2.Lib;
// See https://aka.ms/new-console-template for more information
 class Program
{
    static void Main(string[] args)
    {
        Console.Title = ("Спринт #1 | Task5 | Variant 2"                        );

        Console.WriteLine("****************************************************");
        Console.WriteLine("* Спринт #1                                        *");
        Console.WriteLine("* Тема: Преобразование типов и класс Convert       *");
        Console.WriteLine("* Задание #5                                       *");
        Console.WriteLine("* Вариант #2                                       *");
        Console.WriteLine("* Выполнила: Горбатенко К. Р.                      *");
        Console.WriteLine("****************************************************");

        Console.WriteLine("* УСЛОВИЕ:");
        Console.WriteLine("* Дана температура в градусах Фаренгейта.");
        Console.WriteLine("* Перевести температуру в градусы Цельсия.");
        Console.WriteLine("* Ответ привести к целому с помощью Convert.");
        Console.WriteLine("****************************************************");

        Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:");
        Console.WriteLine("Температура в градусах Фаренгейта");

        Console.Write("Введите температуру в Фаренгейтах: ");
        double temp = Convert.ToDouble(Console.ReadLine());

        DataService ds = new DataService();
        int res = ds.FahrenheitToСelsius(temp);

        Console.WriteLine("****************************************************");
        Console.WriteLine("* РЕЗУЛЬТАТ:");
        Console.WriteLine("****************************************************");
        Console.WriteLine("Ответ = " + res);
        Console.WriteLine("****************************************************");

        Console.ReadKey();
    }
}