public interface ITrainBuilder
{
    ITrainBuilder SetRouteInfo(string trainNumber, string route);
    ITrainBuilder AttachLocomotive(Locomotive locomotive);
    ITrainBuilder AddCarriage(PassengerCarriage carriage);
    PassengerTrain Build();
}
