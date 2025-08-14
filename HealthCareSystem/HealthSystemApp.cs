#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace HealthSystem
{
    public class HealthSystemApp
    {
        private readonly Repository<Patient> _patientRepo = new();
        private readonly Repository<Prescription> _prescriptionRepo = new();

        private readonly Dictionary<int, List<Prescription>> _prescriptionMap = new();

        public void SeedData()
        {
            _patientRepo.Add(new Patient(1, "Ama Mensah", 29, "Female"));
            _patientRepo.Add(new Patient(2, "Kofi Asare", 41, "Male"));
            _patientRepo.Add(new Patient(3, "Akosua Boadu", 35, "Female"));

            _prescriptionRepo.Add(new Prescription(101, 1, "Amoxicillin 500mg", DateTime.Today.AddDays(-14)));
            _prescriptionRepo.Add(new Prescription(102, 1, "Paracetamol 1g", DateTime.Today.AddDays(-7)));
            _prescriptionRepo.Add(new Prescription(103, 2, "Ibuprofen 400mg", DateTime.Today.AddDays(-3)));
            _prescriptionRepo.Add(new Prescription(104, 3, "Folic Acid 5mg", DateTime.Today.AddDays(-21)));
            _prescriptionRepo.Add(new Prescription(105, 3, "Iron Supplement", DateTime.Today.AddDays(-1)));
        }

        public void BuildPrescriptionMap()
        {
            _prescriptionMap.Clear();
            foreach (var rx in _prescriptionRepo.GetAll())
            {
                if (!_prescriptionMap.TryGetValue(rx.PatientId, out var bucket))
                {
                    bucket = new List<Prescription>();
                    _prescriptionMap[rx.PatientId] = bucket;
                }
                bucket.Add(rx);
            }
        }

        public void PrintAllPatients()
        {
            Console.WriteLine("== Patients ==");
            foreach (var p in _patientRepo.GetAll())
                Console.WriteLine(p);
            Console.WriteLine();
        }

        public List<Prescription> GetPrescriptionsByPatientId(int patientId)
        {
            return _prescriptionMap.TryGetValue(patientId, out var list)
                ? new List<Prescription>(list)
                : new List<Prescription>();
        }

        public void PrintPrescriptionsForPatient(int id)
        {
            Console.WriteLine($"== Prescriptions for PatientId {id} ==");
            var prescriptions = GetPrescriptionsByPatientId(id);
            if (prescriptions.Count == 0)
            {
                Console.WriteLine("No prescriptions found.");
            }
            else
            {
                foreach (var rx in prescriptions.OrderByDescending(r => r.DateIssued))
                    Console.WriteLine(rx);
            }
            Console.WriteLine();
        }
    }
}
