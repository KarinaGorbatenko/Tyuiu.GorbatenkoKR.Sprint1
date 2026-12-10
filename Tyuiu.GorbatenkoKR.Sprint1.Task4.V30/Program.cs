using Tyuiu.GorbatenkoKR.Sprint1.Task4.V30.Lib;
// See https://aka.ms/new-console-template for more information

class Program
{
    static void Main(string[] args)
    {
        DataService ds = new DataService();
        Console.WriteLine("********************************************************");
        Console.WriteLine("* Спринт #1"                                             );
        Console.WriteLine("* Тема: Базовые навыки работы в C#"                      );
        Console.WriteLine("* Задание #1.4"                                          );
        Console.WriteLine("* Вариант #30"                                           );
        Console.WriteLine("* Выполнила: Горбатенко К. Р. | ИСПБ-26-1"               );
        Console.WriteLine("********************************************************");
        Console.WriteLine("* УСЛОВИЕ:"                                              );
        Console.WriteLine("* Вычислить выражение по формуле:"                       );
        Console.WriteLine("* (x + y^3) / e^(2 - y)"                                 );
        Console.WriteLine("* Ответ округлить до 3 знаков после запятой."            );
        Console.WriteLine("********************************************************");
        Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:"                                      );
        Console.WriteLine("Формула: (x + y^3) / e^(2 - y)");

        Console.Write("Введите x: "                                                 );
        double x = Convert.ToDouble(Console.ReadLine());

        Console.Write("Введите y: "                                                 );
        double y = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("********************************************************");
        Console.WriteLine("* РЕЗУЛЬТАТ:"                                            );
        Console.WriteLine("********************************************************");

        double result = ds.Calculate(x, y);

        Console.WriteLine("Ответ = " + result.ToString("F3")                        );

        Console.WriteLine("********************************************************");

        Console.ReadKey();
    }
}

