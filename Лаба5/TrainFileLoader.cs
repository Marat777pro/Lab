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
            string recordType = parts.Trim().ToUpperInvariant();

            switch (recordType)
            {
                case "TRAIN":
                    builder.SetRouteInfo(parts, parts);
                    break;

                case "LOCO":
                    Locomotive loco = new Locomotive(
                        parts,
                        double.Parse(parts, CultureInfo.InvariantCulture),
                        int.Parse(parts),
                        parts);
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
        string type = parts;
        string serial = parts;
        double weight = double.Parse(parts, CultureInfo.InvariantCulture);
        int passengers = int.Parse(parts);
        double baggage = double.Parse(parts, CultureInfo.InvariantCulture);
        bool extraFeature = bool.Parse(parts);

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
