public class LuxuryCarriage : PassengerCarriage
{
    public override ComfortLevel Comfort => ComfortLevel.FirstClass;
    public bool IncludesMeals { get; }

    public LuxuryCarriage(string serialNumber, double weightTons, int passengerCount, double baggageWeightKg, bool includesMeals = true)
        : base(serialNumber, weightTons, passengerCount, 18, baggageWeightKg)
    {
        IncludesMeals = includesMeals;
    }

    public override string GetSpecifications()
    {
        string mealStatus = IncludesMeals ? "Включено" : "Нет";
        return $"Вагон СВ (Питание: {mealStatus}) | {base.GetSpecifications()}";
    }
}
