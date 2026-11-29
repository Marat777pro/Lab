public class ReservedSeatCarriage : PassengerCarriage
{
    public override ComfortLevel Comfort => ComfortLevel.Economy;
    public bool HasSideBunks { get; }

    public ReservedSeatCarriage(string serialNumber, double weightTons, int passengerCount, double baggageWeightKg, bool hasSideBunks = true)
        : base(serialNumber, weightTons, passengerCount, 54, baggageWeightKg)
    {
        HasSideBunks = hasSideBunks;
    }

    public override string GetSpecifications()
    {
        return $"Плацкартный вагон | {base.GetSpecifications()}";
    }
}
