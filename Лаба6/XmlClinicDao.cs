using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using BusinessObjects;

namespace DataObjects
{
    public interface IClinicDao
    {
        List<MedicalEmployee> FetchStaff();
        List<HospitalPatient> FetchPatients();
        void UpsertPatient(HospitalPatient patient);
        MedicalCard FetchCard(string patientId);
        void UpsertCard(MedicalCard card);
    }

    [XmlRoot("ClinicStorageRoot")]
    public class ClinicXmlSnapshot
    {
        public List<MedicalEmployee> StaffList { get; set; } = new List<MedicalEmployee>();
        public List<HospitalPatient> PatientList { get; set; } = new List<HospitalPatient>();
        public List<MedicalCard> CardList { get; set; } = new List<MedicalCard>();
    }

    public class XmlClinicDao : IClinicDao
    {
        private readonly string _storageFile = "clinic_registry.xml";
        private ClinicXmlSnapshot _snapshot;

        public XmlClinicDao()
        {
            ReadFromFile();
        }

        private XmlSerializer BuildSerializer()
        {
            Type[] knownTypes = new Type[]
            {
                typeof(InjectionOrder),
                typeof(TabletOrder),
                typeof(ExaminationOrder),
                typeof(TherapyOrder)
            };
            return new XmlSerializer(typeof(ClinicXmlSnapshot), knownTypes);
        }

        private void WriteToFile()
        {
            XmlSerializer serializer = BuildSerializer();
            using (StreamWriter stream = new StreamWriter(_storageFile))
            {
                serializer.Serialize(stream, _snapshot);
            }
        }

        private void PopulateDefaultStaff()
        {
            _snapshot.StaffList.Add(new MedicalEmployee { Name = "Волков П.А. (Дежурный врач)", Position = EmployeePosition.DutyPhysician });
            _snapshot.StaffList.Add(new MedicalEmployee { Name = "Морозова Н.И. (Кардиолог)", Position = EmployeePosition.WardPhysician, AssignedWard = HospitalWard.Cardiology });
            _snapshot.StaffList.Add(new MedicalEmployee { Name = "Лебедев К.С. (Хирург)", Position = EmployeePosition.WardPhysician, AssignedWard = HospitalWard.Surgery });
            _snapshot.StaffList.Add(new MedicalEmployee { Name = "Новикова Т.В. (Невролог)", Position = EmployeePosition.WardPhysician, AssignedWard = HospitalWard.Neurology });
            _snapshot.StaffList.Add(new MedicalEmployee { Name = "Медсестра Зайцева Е.А.", Position = EmployeePosition.MedicalNurse });
        }

        private void ReadFromFile()
        {
            if (!File.Exists(_storageFile))
            {
                _snapshot = new ClinicXmlSnapshot();
                PopulateDefaultStaff();
                WriteToFile();
                return;
            }

            XmlSerializer serializer = BuildSerializer();
            using (StreamReader stream = new StreamReader(_storageFile))
            {
                _snapshot = (ClinicXmlSnapshot)serializer.Deserialize(stream);
            }
        }

        public List<MedicalEmployee> FetchStaff()
        {
            return _snapshot.StaffList;
        }

        public List<HospitalPatient> FetchPatients()
        {
            return _snapshot.PatientList;
        }

        public MedicalCard FetchCard(string patientId)
        {
            for (int i = 0; i < _snapshot.CardList.Count; i++)
            {
                if (_snapshot.CardList[i].OwnerPatientId == patientId)
                {
                    return _snapshot.CardList[i];
                }
            }
            return null;
        }

        public void UpsertPatient(HospitalPatient patient)
        {
            for (int i = 0; i < _snapshot.PatientList.Count; i++)
            {
                if (_snapshot.PatientList[i].PatientId == patient.PatientId)
                {
                    _snapshot.PatientList.RemoveAt(i);
                    break;
                }
            }

            _snapshot.PatientList.Add(patient);
            WriteToFile();
        }

        public void UpsertCard(MedicalCard card)
        {
            for (int i = 0; i < _snapshot.CardList.Count; i++)
            {
                if (_snapshot.CardList[i].OwnerPatientId == card.OwnerPatientId)
                {
                    _snapshot.CardList.RemoveAt(i);
                    break;
                }
            }

            _snapshot.CardList.Add(card);
            WriteToFile();
        }
    }
}
