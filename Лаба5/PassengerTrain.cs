using System;
using System.Collections.Generic;

public class PassengerTrain
{
    public string TrainNumber { get; }
    public string Route { get; }
    public Locomotive Locomotive { get; }

    private readonly List<PassengerCarriage> _carriages;
    public IReadOnlyList<PassengerCarriage> Carriages => _carriages.AsReadOnly();

    public PassengerTrain(string trainNumber, string route, Locomotive locomotive, List<PassengerCarriage> carriages)
    {
        TrainNumber = trainNumber ?? throw new ArgumentNullException(nameof(trainNumber));
        Route = route ?? throw new ArgumentNullException(nameof(route));
        Locomotive = locomotive ?? throw new ArgumentNullException(nameof(locomotive));
        _carriages = carriages != null ? new List<PassengerCarriage>(carriages) : new List<PassengerCarriage>();
    }

    public int GetTotalPassengers()
    {
        int total = 0;
        for (int i = 0; i < _carriages.Count; i++)
        {
            total += _carriages[i].PassengerCount;
        }
        return total;
    }

    public double GetTotalBaggageWeight()
    {
        double total = 0;
        for (int i = 0; i < _carriages.Count; i++)
        {
            total += _carriages[i].BaggageWeightKg;
        }
        return total;
    }

    public void SortCarriagesByComfort(bool ascending = true)
    {
        for (int i = 0; i < _carriages.Count - 1; i++)
        {
            for (int j = 0; j < _carriages.Count - i - 1; j++)
            {
                bool shouldSwap = ascending
                    ? _carriages[j].Comfort > _carriages[j + 1].Comfort
                    : _carriages[j].Comfort < _carriages[j + 1].Comfort;

                if (shouldSwap)
                {
                    PassengerCarriage temp = _carriages[j];
                    _carriages[j] = _carriages[j + 1];
                    _carriages[j + 1] = temp;
                }
            }
        }
    }

    public List<PassengerCarriage> FindCarriagesByPassengerRange(int minPassengers, int maxPassengers)
    {
        if (minPassengers > maxPassengers)
            throw new ArgumentException("Минимальное значение не может превышать максимальное.");

        List<PassengerCarriage> result = new List<PassengerCarriage>();
        for (int i = 0; i < _carriages.Count; i++)
        {
            int count = _carriages[i].PassengerCount;
            if (count >= minPassengers && count <= maxPassengers)
            {
                result.Add(_carriages[i]);
            }
        }
        return result;
    }
}
