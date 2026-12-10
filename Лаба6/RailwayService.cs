using System;
using System.Collections.Generic;
using BusinessObjects;
using DataObjects;

namespace ServiceLayer
{
    public interface IRailwayService
    {
        List<PassengerTrain> GetAllTrains();
        PassengerTrain GetTrain(string trainId);
        void CreateTrain(PassengerTrain train);
        void RemoveTrain(string trainId);
        void AttachRollingStock(string trainId, RollingStock unit);
        void DetachRollingStock(string trainId, int unitIndex);
        TrainTotalsReport CalculateTotals(string trainId);
        void SortCarriagesByComfort(string trainId, bool ascending);
        List<PassengerCarriage> FindCarriagesByPassengerRange(string trainId, int minPassengers, int maxPassengers);
    }

    public class RailwayService : IRailwayService
    {
        private readonly IRailwayDao _railwayDao;

        public RailwayService()
        {
            _railwayDao = new XmlRailwayDao();
        }

        public List<PassengerTrain> GetAllTrains()
        {
            return _railwayDao.FetchTrains();
        }

        public PassengerTrain GetTrain(string trainId)
        {
            return _railwayDao.FetchTrainById(trainId);
        }

        public void CreateTrain(PassengerTrain train)
        {
            if (!train.ValidateAll())
            {
                throw new ArgumentException(string.Join("\n", train.ValidationErrors));
            }

            _railwayDao.UpsertTrain(train);
        }

        public void RemoveTrain(string trainId)
        {
            PassengerTrain train = _railwayDao.FetchTrainById(trainId);
            if (train == null)
            {
                throw new Exception("Поезд не найден.");
            }

            _railwayDao.DeleteTrain(trainId);
        }

        public void AttachRollingStock(string trainId, RollingStock unit)
        {
            if (!unit.ValidateAll())
            {
                throw new ArgumentException(string.Join("\n", unit.ValidationErrors));
            }

            PassengerTrain train = _railwayDao.FetchTrainById(trainId);
            if (train == null)
            {
                throw new Exception("Поезд не найден.");
            }

            string normalizedNew = unit.RegistrationNumber.Trim().ToUpper();
            for (int i = 0; i < train.Composition.Count; i++)
            {
                if (train.Composition[i].RegistrationNumber.Trim().ToUpper() == normalizedNew)
                {
                    throw new ArgumentException($"Единица с номером «{unit.RegistrationNumber}» уже есть в составе этого поезда.");
                }
            }

            unit.RegistrationNumber = unit.RegistrationNumber.Trim();
            train.Composition.Add(unit);
            _railwayDao.UpsertTrain(train);
        }

        public void DetachRollingStock(string trainId, int unitIndex)
        {
            PassengerTrain train = _railwayDao.FetchTrainById(trainId);
            if (train == null)
            {
                throw new Exception("Поезд не найден.");
            }

            if (unitIndex < 0 || unitIndex >= train.Composition.Count)
            {
                throw new ArgumentException("Выберите единицу состава для отцепки.");
            }

            train.Composition.RemoveAt(unitIndex);
            _railwayDao.UpsertTrain(train);
        }

        public TrainTotalsReport CalculateTotals(string trainId)
        {
            PassengerTrain train = _railwayDao.FetchTrainById(trainId);
            if (train == null)
            {
                throw new Exception("Поезд не найден.");
            }

            int passengersSum = 0;
            int baggageSum = 0;

            for (int i = 0; i < train.Composition.Count; i++)
            {
                RollingStock item = train.Composition[i];
                if (item is PassengerCarriage passengerCar)
                {
                    passengersSum += passengerCar.PassengersCount;
                    baggageSum += passengerCar.BaggageUnits;
                }
                else if (item is BaggageCarriage baggageCar)
                {
                    baggageSum += baggageCar.BaggageUnits;
                }
            }

            return new TrainTotalsReport
            {
                RouteTitle = train.RouteTitle,
                TotalPassengers = passengersSum,
                TotalBaggage = baggageSum,
                CarriagesCount = train.Composition.Count
            };
        }

        public void SortCarriagesByComfort(string trainId, bool ascending)
        {
            PassengerTrain train = _railwayDao.FetchTrainById(trainId);
            if (train == null)
            {
                throw new Exception("Поезд не найден.");
            }

            List<RollingStock> otherUnits = new List<RollingStock>();
            List<PassengerCarriage> passengerCars = new List<PassengerCarriage>();

            for (int i = 0; i < train.Composition.Count; i++)
            {
                if (train.Composition[i] is PassengerCarriage pc)
                {
                    passengerCars.Add(pc);
                }
                else
                {
                    otherUnits.Add(train.Composition[i]);
                }
            }

            for (int i = 0; i < passengerCars.Count - 1; i++)
            {
                for (int j = 0; j < passengerCars.Count - i - 1; j++)
                {
                    int currentLevel = (int)passengerCars[j].Comfort;
                    int nextLevel = (int)passengerCars[j + 1].Comfort;
                    bool needSwap = ascending ? (currentLevel > nextLevel) : (currentLevel < nextLevel);

                    if (needSwap)
                    {
                        PassengerCarriage temp = passengerCars[j];
                        passengerCars[j] = passengerCars[j + 1];
                        passengerCars[j + 1] = temp;
                    }
                }
            }

            List<RollingStock> sortedComposition = new List<RollingStock>();
            for (int i = 0; i < otherUnits.Count; i++)
            {
                if (otherUnits[i] is Locomotive)
                {
                    sortedComposition.Add(otherUnits[i]);
                }
            }

            for (int i = 0; i < passengerCars.Count; i++)
            {
                sortedComposition.Add(passengerCars[i]);
            }

            for (int i = 0; i < otherUnits.Count; i++)
            {
                if (!(otherUnits[i] is Locomotive))
                {
                    sortedComposition.Add(otherUnits[i]);
                }
            }

            train.Composition = sortedComposition;
            _railwayDao.UpsertTrain(train);
        }

        public List<PassengerCarriage> FindCarriagesByPassengerRange(string trainId, int minPassengers, int maxPassengers)
        {
            if (minPassengers > maxPassengers)
            {
                throw new ArgumentException("Минимальное число пассажиров не может превышать максимальное.");
            }

            PassengerTrain train = _railwayDao.FetchTrainById(trainId);
            if (train == null)
            {
                throw new Exception("Поезд не найден.");
            }

            List<PassengerCarriage> matched = new List<PassengerCarriage>();
            for (int i = 0; i < train.Composition.Count; i++)
            {
                if (train.Composition[i] is PassengerCarriage pc)
                {
                    if (pc.PassengersCount >= minPassengers && pc.PassengersCount <= maxPassengers)
                    {
                        matched.Add(pc);
                    }
                }
            }
            return matched;
        }
    }
}
