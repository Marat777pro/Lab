using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using BusinessObjects.BusinessRules;

namespace BusinessObjects
{
	public enum HospitalWard
	{
		Cardiology,
		Surgery,
		Neurology
	}

	public enum EmployeePosition
	{
		DutyPhysician,
		WardPhysician,
		MedicalNurse
	}

	public class MedicalEmployee : DomainEntity
	{
		public string EmployeeId { get; set; }
		public string Name { get; set; }
		public EmployeePosition Position { get; set; }
		public HospitalWard? AssignedWard { get; set; }

		public MedicalEmployee()
		{
			EmployeeId = Guid.NewGuid().ToString();
			RegisterRule(new NotEmptyRule(nameof(Name), "Необходимо указать ФИО сотрудника."));
		}

		public override string ToString()
		{
			return $"{Name} [{Position}]";
		}
	}

	public class HospitalPatient : DomainEntity
	{
		public string PatientId { get; set; }
		public string Name { get; set; }
		public int YearsOld { get; set; }
		public string PrimaryDiagnosis { get; set; }
		public HospitalWard Ward { get; set; }
		public string DoctorId { get; set; }
		public DateTime ArrivalDate { get; set; }
		public DateTime? ReleaseDate { get; set; }

		public bool IsReleased
		{
			get { return ReleaseDate.HasValue; }
		}

        public HospitalPatient()
        {
            PatientId = Guid.NewGuid().ToString();
            ArrivalDate = DateTime.Now;
            RegisterRule(new NotEmptyRule(nameof(Name), "ФИО пациента обязательно для заполнения."));
            RegisterRule(new NumberRangeRule(nameof(YearsOld), 1, 120, "Возраст пациента должен быть от 1 до 120 лет."));
            RegisterRule(new NotEmptyRule(nameof(PrimaryDiagnosis), "Необходимо указать первичный диагноз."));
        }

        public override string ToString()
		{
			return $"{Name}, {YearsOld} лет ({Ward})";
		}
	}

    [XmlInclude(typeof(InjectionOrder))]
    [XmlInclude(typeof(TabletOrder))]
    [XmlInclude(typeof(ExaminationOrder))]
    [XmlInclude(typeof(TherapyOrder))]
    public abstract class MedicalOrder : DomainEntity
	{
		public string OrderId { get; set; }
		public string Description { get; set; }
		public bool Done { get; set; }
		public string PerformerName { get; set; }
		public DateTime? CompletedAt { get; set; }

		protected MedicalOrder()
		{
			OrderId = Guid.NewGuid().ToString();
			RegisterRule(new NotEmptyRule(nameof(Description), "Описание назначения не может быть пустым."));
		}

		public abstract string FormatSummary();
		public abstract bool IsAllowedFor(MedicalEmployee employee);

		public void CompleteOrder(MedicalEmployee employee)
		{
			if (!IsAllowedFor(employee))
			{
				throw new InvalidOperationException($"Должность {employee.Position} не допускает выполнение этого назначения.");
			}

			Done = true;
			PerformerName = employee.Name;
			CompletedAt = DateTime.Now;
		}
	}

	public class InjectionOrder : MedicalOrder
	{
		public int Amount { get; set; }

		public InjectionOrder()
		{
			RegisterRule(new GreaterThanZeroRule(nameof(Amount), "Количество инъекций должно быть больше 0."));
		}

		public override bool IsAllowedFor(MedicalEmployee employee)
		{
			return employee.Position == EmployeePosition.MedicalNurse;
		}

		public override string FormatSummary()
		{
			return $"Инъекция: {Description} (количество: {Amount})";
		}
	}

	public class TabletOrder : MedicalOrder
	{
		public string DoseInfo { get; set; }
		public int DurationDays { get; set; }

		public TabletOrder()
		{
			RegisterRule(new NotEmptyRule(nameof(DoseInfo), "Необходимо указать дозировку."));
			RegisterRule(new GreaterThanZeroRule(nameof(DurationDays), "Длительность приема должна быть больше 0 дней."));
		}

		public override bool IsAllowedFor(MedicalEmployee employee)
		{
			return employee.Position == EmployeePosition.MedicalNurse;
		}

		public override string FormatSummary()
		{
			return $"Таблетки: {Description}, доза: {DoseInfo}, курс: {DurationDays} дн.";
		}
	}

	public class ExaminationOrder : MedicalOrder
	{
		public override bool IsAllowedFor(MedicalEmployee employee)
		{
			return employee.Position == EmployeePosition.WardPhysician || employee.Position == EmployeePosition.DutyPhysician;
		}

		public override string FormatSummary()
		{
			return $"Диагностика: {Description}";
		}
	}

	public class TherapyOrder : MedicalOrder
	{
		public override bool IsAllowedFor(MedicalEmployee employee)
		{
			return employee.Position == EmployeePosition.WardPhysician || employee.Position == EmployeePosition.DutyPhysician;
		}

		public override string FormatSummary()
		{
			return $"Профилактика: {Description}";
		}
	}

	public class MedicalCard : DomainEntity
	{
		public string OwnerPatientId { get; set; }
		public string InitialExamSummary { get; set; }
		public List<MedicalOrder> Orders { get; set; } = new List<MedicalOrder>();
	}

	public class EpicrisisReport
	{
		public string FullName { get; set; }
		public int Age { get; set; }
		public string HospitalizationPeriod { get; set; }
		public string InitialDiagnosis { get; set; }
		public List<string> FinishedOrders { get; set; } = new List<string>();
	}
}
