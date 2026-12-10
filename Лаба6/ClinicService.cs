using System;
using System.Collections.Generic;
using BusinessObjects;
using DataObjects;

namespace ServiceLayer
{
    public interface IClinicService
    {
        List<HospitalPatient> GetAllPatients();
        List<MedicalEmployee> GetAllEmployees();
        MedicalCard GetCardForPatient(string patientId);
        void RegisterHospitalization(HospitalPatient patient, string examSummary);
        void LinkAttendingDoctor(string patientId, string doctorId);
        void PrescribeOrder(string patientId, MedicalOrder order);
        void PerformOrder(string patientId, string orderId, MedicalEmployee performer);
        EpicrisisReport ReleasePatient(string patientId);
    }

    public class ClinicService : IClinicService
    {
        private readonly IClinicDao _clinicDao;

        public ClinicService()
        {
            _clinicDao = new XmlClinicDao();
        }

        public List<HospitalPatient> GetAllPatients()
        {
            return _clinicDao.FetchPatients();
        }

        public List<MedicalEmployee> GetAllEmployees()
        {
            return _clinicDao.FetchStaff();
        }

        public MedicalCard GetCardForPatient(string patientId)
        {
            return _clinicDao.FetchCard(patientId);
        }

        private HospitalPatient LocatePatient(string patientId)
        {
            List<HospitalPatient> list = _clinicDao.FetchPatients();
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].PatientId == patientId)
                {
                    return list[i];
                }
            }
            return null;
        }

        public void RegisterHospitalization(HospitalPatient patient, string examSummary)
        {
            if (!patient.ValidateAll())
            {
                throw new ArgumentException(string.Join("\n", patient.ValidationErrors));
            }

            _clinicDao.UpsertPatient(patient);

            MedicalCard card = new MedicalCard
            {
                OwnerPatientId = patient.PatientId,
                InitialExamSummary = examSummary
            };
            _clinicDao.UpsertCard(card);
        }

        public void LinkAttendingDoctor(string patientId, string doctorId)
        {
            HospitalPatient patient = LocatePatient(patientId);
            if (patient == null)
            {
                throw new Exception("Указанный пациент не найден в базе.");
            }

            patient.DoctorId = doctorId;
            _clinicDao.UpsertPatient(patient);
        }

        public void PrescribeOrder(string patientId, MedicalOrder order)
        {
            if (!order.ValidateAll())
            {
                throw new ArgumentException(string.Join("\n", order.ValidationErrors));
            }

            MedicalCard card = _clinicDao.FetchCard(patientId);
            if (card == null)
            {
                throw new Exception("Медицинская карта пациента отсутствует.");
            }

            card.Orders.Add(order);
            _clinicDao.UpsertCard(card);
        }

        public void PerformOrder(string patientId, string orderId, MedicalEmployee performer)
        {
            MedicalCard card = _clinicDao.FetchCard(patientId);
            if (card == null)
            {
                throw new Exception("Медицинская карта не найдена.");
            }

            MedicalOrder foundOrder = null;
            for (int i = 0; i < card.Orders.Count; i++)
            {
                if (card.Orders[i].OrderId == orderId)
                {
                    foundOrder = card.Orders[i];
                    break;
                }
            }

            if (foundOrder == null)
            {
                throw new Exception("Назначение не обнаружено в карте.");
            }

            if (foundOrder.Done)
            {
                throw new InvalidOperationException("Данное назначение уже выполнено ранее.");
            }

            foundOrder.CompleteOrder(performer);
            _clinicDao.UpsertCard(card);
        }

        public EpicrisisReport ReleasePatient(string patientId)
        {
            HospitalPatient patient = LocatePatient(patientId);
            if (patient == null)
            {
                throw new Exception("Пациент не найден.");
            }

            MedicalCard card = _clinicDao.FetchCard(patientId);

            patient.ReleaseDate = DateTime.Now;
            _clinicDao.UpsertPatient(patient);

            List<string> doneList = new List<string>();
            if (card != null)
            {
                for (int i = 0; i < card.Orders.Count; i++)
                {
                    MedicalOrder item = card.Orders[i];
                    if (item.Done)
                    {
                        doneList.Add($"{item.FormatSummary()} — Исполнитель: {item.PerformerName} ({item.CompletedAt:g})");
                    }
                }
            }

            return new EpicrisisReport
            {
                FullName = patient.Name,
                Age = patient.YearsOld,
                InitialDiagnosis = patient.PrimaryDiagnosis,
                HospitalizationPeriod = $"{patient.ArrivalDate:dd.MM.yyyy} - {patient.ReleaseDate:dd.MM.yyyy}",
                FinishedOrders = doneList
            };
        }
    }
}
