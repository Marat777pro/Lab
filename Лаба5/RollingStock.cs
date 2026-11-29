using System;

public abstract class RollingStock
{
    public string SerialNumber { get; }
    public double WeightTons { get; }

    protected RollingStock(string serialNumber, double weightTons)
    {
        if (string.IsNullOrWhiteSpace(serialNumber))
            throw new ArgumentException("Серийный номер не может быть пустым.", nameof(serialNumber));
        if (weightTons <= 0)
            throw new ArgumentOutOfRangeException(nameof(weightTons), "Вес должен быть положительным.");

        SerialNumber = serialNumber;
        WeightTons = weightTons;
    }

    public abstract string GetSpecifications();

    public override string ToString()
    {
        return $"[{SerialNumber}] {GetSpecifications()} (Вес: {WeightTons} т)";
    }
}