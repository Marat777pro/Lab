using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using BusinessObjects.BusinessRules;

namespace BusinessObjects
{
    public enum ComfortTier
    {
        Economy = 1,
        Compartment = 2,
        Luxury = 3
    }

    [XmlInclude(typeof(Locomotive))]
    [XmlInclude(typeof(PassengerCarriage))]
    [XmlInclude(typeof(EconomyCarriage))]
    [XmlInclude(typeof(CompartmentCarriage))]
    [XmlInclude(typeof(LuxuryCarriage))]
    [XmlInclude(typeof(BaggageCarriage))]
    public abstract class RollingStock : DomainEntity
    {
        public string UnitId { get; set; }
        public string RegistrationNumber { get; set; }
        public double TareWeightTons { get; set; }

        protected RollingStock()
        {
            UnitId = Guid.NewGuid().ToString();
            RegisterRule(new NotEmptyRule(nameof(RegistrationNumber), "Регистрационный номер единицы состава обязателен."));
            RegisterRule(new RegexRule(nameof(RegistrationNumber), @"^[А-Яа-яA-Za-z0-9\-]{3,15}$", "Номер должен содержать 3–15 символов (буквы, цифры или дефис)."));
            RegisterRule(new NumberRangeRule(nameof(TareWeightTons), 10, 200, "Масса вагона должна быть от 10 до 200 тонн."));
        }

        public abstract string GetUnitInfo();
    }

    public class Locomotive : RollingStock
    {
        public int PowerKw { get; set; }

        public Locomotive()
        {
            RegisterRule(new NumberRangeRule(nameof(PowerKw), 500, 15000, "Мощность локомотива должна быть от 500 до 15000 кВт."));
        }

        public override string GetUnitInfo()
        {
            return $"[Локомотив] №{RegistrationNumber} | Мощность: {PowerKw} кВт | Вес: {TareWeightTons} т";
        }
    }

    public abstract class PassengerCarriage : RollingStock
    {
        public int PassengersCount { get; set; }
        public int BaggageUnits { get; set; }
        public ComfortTier Comfort { get; set; }

        protected PassengerCarriage()
        {
            RegisterRule(new NumberRangeRule(nameof(PassengersCount), 0, 120, "Число пассажиров должно быть от 0 до 120."));
            RegisterRule(new NumberRangeRule(nameof(BaggageUnits), 0, 500, "Количество мест багажа должно быть от 0 до 500."));
        }

        public override string GetUnitInfo()
        {
            return $"[Вагон: {Comfort}] №{RegistrationNumber} | Пассажиров: {PassengersCount} | Багаж: {BaggageUnits} ед. | Комфорт: {(int)Comfort}";
        }
    }

    public class EconomyCarriage : PassengerCarriage
    {
        public EconomyCarriage()
        {
            Comfort = ComfortTier.Economy;
            RegisterRule(new NumberRangeRule(nameof(PassengersCount), 0, 54, "В плацкартном вагоне максимум 54 пассажира."));
        }
    }

    public class CompartmentCarriage : PassengerCarriage
    {
        public bool HasAirConditioning { get; set; }

        public CompartmentCarriage()
        {
            Comfort = ComfortTier.Compartment;
            RegisterRule(new NumberRangeRule(nameof(PassengersCount), 0, 36, "В купейном вагоне максимум 36 пассажиров."));
        }

        public override string GetUnitInfo()
        {
            string ac = HasAirConditioning ? "Кондиционер: Да" : "Кондиционер: Нет";
            return $"{base.GetUnitInfo()} | {ac}";
        }
    }

    public class LuxuryCarriage : PassengerCarriage
    {
        public bool IncludesMeals { get; set; }

        public LuxuryCarriage()
        {
            Comfort = ComfortTier.Luxury;
            RegisterRule(new NumberRangeRule(nameof(PassengersCount), 0, 18, "В вагоне СВ максимум 18 пассажиров."));
        }

        public override string GetUnitInfo()
        {
            string meals = IncludesMeals ? "Питание включено" : "Без питания";
            return $"{base.GetUnitInfo()} | {meals}";
        }
    }

    public class BaggageCarriage : RollingStock
    {
        public int BaggageUnits { get; set; }

        public BaggageCarriage()
        {
            RegisterRule(new NumberRangeRule(nameof(BaggageUnits), 0, 1000, "Вместимость багажного вагона от 0 до 1000 мест."));
        }

        public override string GetUnitInfo()
        {
            return $"[Багажный вагон] №{RegistrationNumber} | Багаж: {BaggageUnits} ед. | Вес: {TareWeightTons} т";
        }
    }

    public class PassengerTrain : DomainEntity
    {
        public string TrainId { get; set; }
        public string RouteTitle { get; set; }
        public List<RollingStock> Composition { get; set; } = new List<RollingStock>();

        public PassengerTrain()
        {
            TrainId = Guid.NewGuid().ToString();
            RegisterRule(new NotEmptyRule(nameof(RouteTitle), "Название маршрута поезда обязательно."));
        }

        public override string ToString()
        {
            return $"{RouteTitle} (единиц в составе: {Composition.Count})";
        }
    }

    public class TrainTotalsReport
    {
        public string RouteTitle { get; set; }
        public int TotalPassengers { get; set; }
        public int TotalBaggage { get; set; }
        public int CarriagesCount { get; set; }
    }
}
