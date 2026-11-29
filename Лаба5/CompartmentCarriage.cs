public class CompartmentCarriage : PassengerCarriage
{
    public override ComfortLevel Comfort => ComfortLevel.Standard;
    public bool HasAirConditioning { get; }

    public CompartmentCarriage(string serialNumber, double weightTons, int passengerCount, double baggageWeightKg, bool hasAirConditioning = true)
        : base(serialNumber, weightTons, passengerCount, 36, baggageWeightKg)
    {
        HasAirConditioning = hasAirConditioning;
    }

    public override string GetSpecifications()
    {
        string acStatus = HasAirConditioning ? "Да" : "Нет";
        return $"Купейный вагон (Кондиционер: {acStatus}) | {base.GetSpecifications()}";
    }
}
