using System;
using System.Collections.Generic;

public class PassengerTrainBuilder : ITrainBuilder
{
    private string _trainNumber = "000";
    private string _route = "Не указан";
    private Locomotive _locomotive;
    private readonly List<PassengerCarriage> _carriages = new List<PassengerCarriage>();

    public ITrainBuilder SetRouteInfo(string trainNumber, string route)
    {
        _trainNumber = trainNumber;
        _route = route;
        return this;
    }

    public ITrainBuilder AttachLocomotive(Locomotive locomotive)
    {
        _locomotive = locomotive;
        return this;
    }

    public ITrainBuilder AddCarriage(PassengerCarriage carriage)
    {
        _carriages.Add(carriage);
        return this;
    }

    public PassengerTrain Build()
    {
        if (_locomotive == null)
            throw new InvalidOperationException("Невозможно сформировать поезд без локомотива.");
        if (_carriages.Count == 0)
            throw new InvalidOperationException("В пассажирском поезде должен быть хотя бы один вагон.");

        return new PassengerTrain(_trainNumber, _route, _locomotive, _carriages);
    }
}
