using Tyuiu.GorbatenkoKR.Sprint1.Task7.V22.Lib;
// See https://aka.ms/new-console-template for more information
class Program
{
    static void Main(string[] args)
    {
        Console.Title = "Спринт #1 | Выполнила: Горбатенко К. Р. | ИСПБ-26-1";
        DataService ds = new DataService();

        Console.WriteLine("************************************************************");
        Console.WriteLine("* Спринт #1                                                *");
        Console.WriteLine("* Тема: Добавление к решению итоговых проектов по спринту  *");
        Console.WriteLine("* Задание #7                                               *");
        Console.WriteLine("* Вариант #22                                              *");
        Console.WriteLine("* Выполнила: Горбатенко К. Р. | ИСПБ-26-1                  *");
        Console.WriteLine("************************************************************");
        Console.WriteLine("* УСЛОВИЕ:                                                 *");
        Console.WriteLine("* Вычислить математическое выражение по исходным данным.   *");
        Console.WriteLine("* Ответ округлить до 3 знаков после запятой.               *");
        Console.WriteLine("************************************************************");
        Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                         *");
        Console.WriteLine("************************************************************");
        Console.WriteLine("* Формула:                                                  ");
        Console.WriteLine(" z = (1 - tan(x))^(ctg(x)) + cos(x - y)                     ");
        Console.WriteLine("************************************************************");
        
        Console.WriteLine("Введите значение x:");
        double x = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите значение y:");
        double y = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("************************************************************");
        Console.WriteLine("* РЕЗУЛЬТАТ:                                               *");
        Console.WriteLine("************************************************************");

        Console.WriteLine("z = " + Math.Round(ds.Calculate(x, y), 3));

        Console.WriteLine("************************************************************");

        Console.ReadKey();
    }
}
