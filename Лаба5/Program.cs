using System;
using System.Collections.Generic;
using System.Text;

internal class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        try
        {
            ITrainBuilder builder = new PassengerTrainBuilder();
            PassengerTrain train = TrainFileLoader.LoadFromFile("train_config.txt", builder);

            Console.WriteLine($"Поезд №{train.TrainNumber} ({train.Route})");
            Console.WriteLine($"Тяга: {train.Locomotive}\n");

            Console.WriteLine("--- Исходный состав ---");
            PrintCarriages(train.Carriages);

            Console.WriteLine($"\nОбщее число пассажиров: {train.GetTotalPassengers()} чел.");
            Console.WriteLine($"Общий вес багажа: {train.GetTotalBaggageWeight():F1} кг\n");

            train.SortCarriagesByComfort(false);
            Console.WriteLine("--- Состав после сортировки по комфортности (от высшего к низшему) ---");
            PrintCarriages(train.Carriages);

            int minPass = 20;
            int maxPass = 40;
            Console.WriteLine($"\n--- Вагоны с числом пассажиров от {minPass} до {maxPass} ---");
            List<PassengerCarriage> filtered = train.FindCarriagesByPassengerRange(minPass, maxPass);
            PrintCarriages(filtered);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при формировании состава: {ex.Message}");
        }
    }

    private static void PrintCarriages(IReadOnlyList<PassengerCarriage> carriages)
    {
        for (int i = 0; i < carriages.Count; i++)
        {
            Console.WriteLine($"  • {carriages[i]}");
        }
    }
}
