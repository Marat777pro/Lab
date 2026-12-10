using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using BusinessObjects;

namespace DataObjects
{
    public interface IRailwayDao
    {
        List<PassengerTrain> FetchTrains();
        PassengerTrain FetchTrainById(string trainId);
        void UpsertTrain(PassengerTrain train);
        void DeleteTrain(string trainId);
    }

    [XmlRoot("RailwayDepotStorage")]
    public class RailwayXmlSnapshot
    {
        public List<PassengerTrain> Trains { get; set; } = new List<PassengerTrain>();
    }

    public class XmlRailwayDao : IRailwayDao
    {
        private readonly string _storageFile = "railway_depot.xml";
        private RailwayXmlSnapshot _snapshot;

        public XmlRailwayDao()
        {
            ReadFromFile();
        }

        private XmlSerializer BuildSerializer()
        {
            Type[] knownTypes = new Type[]
            {
                typeof(Locomotive),
                typeof(EconomyCarriage),
                typeof(CompartmentCarriage),
                typeof(LuxuryCarriage),
                typeof(BaggageCarriage)
            };
            return new XmlSerializer(typeof(RailwayXmlSnapshot), knownTypes);
        }

        private void WriteToFile()
        {
            XmlSerializer serializer = BuildSerializer();
            using (StreamWriter stream = new StreamWriter(_storageFile))
            {
                serializer.Serialize(stream, _snapshot);
            }
        }

        private void SeedDefaultTrain()
        {
            PassengerTrain defaultTrain = new PassengerTrain { RouteTitle = "№001 Минск — Гродно" };
            defaultTrain.Composition.Add(new Locomotive { RegistrationNumber = "ТЭП70-015", TareWeightTons = 135, PowerKw = 2942 });
            defaultTrain.Composition.Add(new EconomyCarriage { RegistrationNumber = "014-21045", TareWeightTons = 54, PassengersCount = 48, BaggageUnits = 62 });
            defaultTrain.Composition.Add(new LuxuryCarriage { RegistrationNumber = "014-10012", TareWeightTons = 58, PassengersCount = 14, BaggageUnits = 25, IncludesMeals = true });
            defaultTrain.Composition.Add(new CompartmentCarriage { RegistrationNumber = "014-32089", TareWeightTons = 56, PassengersCount = 30, BaggageUnits = 45, HasAirConditioning = true });
            defaultTrain.Composition.Add(new BaggageCarriage { RegistrationNumber = "014-90004", TareWeightTons = 49, BaggageUnits = 180 });
            _snapshot.Trains.Add(defaultTrain);
        }

        private void ReadFromFile()
        {
            if (!File.Exists(_storageFile))
            {
                _snapshot = new RailwayXmlSnapshot();
                SeedDefaultTrain();
                WriteToFile();
                return;
            }

            XmlSerializer serializer = BuildSerializer();
            using (StreamReader stream = new StreamReader(_storageFile))
            {
                _snapshot = (RailwayXmlSnapshot)serializer.Deserialize(stream);
            }
        }

        public List<PassengerTrain> FetchTrains()
        {
            return _snapshot.Trains;
        }

        public PassengerTrain FetchTrainById(string trainId)
        {
            for (int i = 0; i < _snapshot.Trains.Count; i++)
            {
                if (_snapshot.Trains[i].TrainId == trainId)
                {
                    return _snapshot.Trains[i];
                }
            }
            return null;
        }

        public void UpsertTrain(PassengerTrain train)
        {
            for (int i = 0; i < _snapshot.Trains.Count; i++)
            {
                if (_snapshot.Trains[i].TrainId == train.TrainId)
                {
                    _snapshot.Trains.RemoveAt(i);
                    break;
                }
            }

            _snapshot.Trains.Add(train);
            WriteToFile();
        }

        public void DeleteTrain(string trainId)
        {
            for (int i = 0; i < _snapshot.Trains.Count; i++)
            {
                if (_snapshot.Trains[i].TrainId == trainId)
                {
                    _snapshot.Trains.RemoveAt(i);
                    WriteToFile();
                    break;
                }
            }
        }
    }
}
