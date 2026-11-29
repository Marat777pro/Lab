using System;
using System.Globalization;
using System.IO;

public static class TrainFileLoader
{
    public static PassengerTrain LoadFromFile(string filePath, ITrainBuilder builder)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException("Файл конфигурации поезда не найден.", filePath);

        string[] lines = File.ReadAllLines(filePath);
        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                continue;

            string[] parts = line.Split(';');
            string recordType = parts[0].Trim().ToUpperInvariant();

            switch (recordType)
            {
                case "TRAIN":
                    builder.SetRouteInfo(parts[1], parts[2]);
                    break;

                case "LOCO":
                    Locomotive loco = new Locomotive(
                        parts[1],
                        double.Parse(parts[2], CultureInfo.InvariantCulture),
                        int.Parse(parts[3]),
                        parts[4]);
                    builder.AttachLocomotive(loco);
                    break;

                case "CARRIAGE":
                    builder.AddCarriage(ParseCarriage(parts));
                    break;
            }
        }

        return builder.Build();
    }

    private static PassengerCarriage ParseCarriage(string[] parts)
    {
        string type = parts[1];
        string serial = parts[2];
        double weight = double.Parse(parts[3], CultureInfo.InvariantCulture);
        int passengers = int.Parse(parts[4]);
        double baggage = double.Parse(parts[5], CultureInfo.InvariantCulture);
        bool extraFeature = bool.Parse(parts[6]);

        switch (type)
        {
            case "ReservedSeat":
                return new ReservedSeatCarriage(serial, weight, passengers, baggage, extraFeature);
            case "Compartment":
                return new CompartmentCarriage(serial, weight, passengers, baggage, extraFeature);
            case "Luxury":
                return new LuxuryCarriage(serial, weight, passengers, baggage, extraFeature);
            default:
                throw new NotSupportedException($"Неизвестный тип вагона: {type}");
        }
    }
}
