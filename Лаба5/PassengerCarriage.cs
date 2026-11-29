using System;

public abstract class PassengerCarriage : RollingStock
{
    public int PassengerCount { get; }
    public int MaxPassengerCapacity { get; }
    public double BaggageWeightKg { get; }
    public abstract ComfortLevel Comfort { get; }

    protected PassengerCarriage(
        string serialNumber,
        double weightTons,
        int passengerCount,
        int maxCapacity,
        double baggageWeightKg) : base(serialNumber, weightTons)
    {
        if (maxCapacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxCapacity));
        if (passengerCount < 0 || passengerCount > maxCapacity)
            throw new ArgumentOutOfRangeException(nameof(passengerCount), "Некорректное число пассажиров.");
        if (baggageWeightKg < 0)
            throw new ArgumentOutOfRangeException(nameof(baggageWeightKg));

        MaxPassengerCapacity = maxCapacity;
        PassengerCount = passengerCount;
        BaggageWeightKg = baggageWeightKg;
    }

    public override string GetSpecifications()
    {
        return $"Комфорт: {Comfort}, Пассажиры: {PassengerCount}/{MaxPassengerCapacity}, Багаж: {BaggageWeightKg} кг";
    }
}