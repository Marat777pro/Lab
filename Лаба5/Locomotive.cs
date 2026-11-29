using System;

public class Locomotive : RollingStock
{
    public int HorsePower { get; }
    public string EngineType { get; }

    public Locomotive(string serialNumber, double weightTons, int horsePower, string engineType)
        : base(serialNumber, weightTons)
    {
        if (horsePower <= 0)
            throw new ArgumentOutOfRangeException(nameof(horsePower));

        HorsePower = horsePower;
        EngineType = engineType ?? throw new ArgumentNullException(nameof(engineType));
    }

    public override string GetSpecifications()
    {
        return $"Локомотив ({EngineType}, {HorsePower} л.с.)";
    }
}
