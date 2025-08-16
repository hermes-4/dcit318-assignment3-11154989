using System.Collections.Generic;

public class Repository<T>
{
    List<T> items = new List<T>();
    public void Add(T item)
    {
        items.Add(item);
    }

    public List<T> GetAll()
    {
        return items;
    }

    public T? GetById(Func<T, bool> predicate)
    {
        return items.FirstOrDefault(predicate);
    }

    public bool Remove(Func<T, bool> predicate)
    {
        var item = items.FirstOrDefault(predicate);
        if (item != null)
        {
            items.Remove(item);
            return true;
        }
        return false;
    }
}

public class Patient
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Gender { get; set; }

    public Patient(int id, string name, string gender)
    {
        Id = id;
        Name = name;
        Gender = gender;
    }

}

public class Prescription
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public string MedicationName { get; set; }
    public DateTime DateIssued { get; set; }
    public Prescription(int id, int patientId, string medication)
    {
        Id = id;
        MedicationName = medication;
        DateIssued = DateTime.Now;
        PatientId = patientId;
    }

    //public class PrescriptionCollection
    //{
    //    public class Dictionary<int, List<Prescription>> where:
    //    Key = Patient ID
    //    Value = List of that pa tient's prescriptions
    //}

    //private Dictionary<int, List<Prescription>> prescriptionDictionary = new Dictionary<int, List<Prescription>>();

    //public PrescriptionManager(List<Prescription> prescriptions)
    //    {
    //        _
    //    }
    //}


}


public class PrescriptionManager
{
    private Dictionary<int, List<Prescription>> prescriptionByPatient = new Dictionary<int, List<Prescription>>();

    public void PopulateDictionary(List<Prescription> prescriptions)
    {
        prescriptionByPatient = prescriptions.GroupBy(p => p.PatientId).ToDictionary(g => g.Key, g => g.ToList());

    }

    public List<Prescription> GetPrescriptionsByPatientId(int patientId)
    {
        if (prescriptionByPatient.ContainsKey(patientId))
        {
            return prescriptionByPatient[patientId];
        }
        return new List<Prescription>();
    }
}

public class HealthSystemApp
{
    Repository<Patient> _patientRepo;
    Repository<Prescription> _prescriptionRepo;
    Dictionary<int, List<Prescription>> _prescriptionMap;

    public HealthSystemApp()
    {
        _patientRepo = new Repository<Patient>();
        _prescriptionRepo = new Repository<Prescription>();
        _prescriptionMap = new Dictionary<int, List<Prescription>>();
    }

    public void SeedData()
    {
        _patientRepo.Add(new Patient(1, "Jane Smith", "Female"));
        _patientRepo.Add(new Patient(2, "John Doe", "Male"));
        _patientRepo.Add(new Patient(3, "Jane Doe", "Female"));

        _prescriptionRepo.Add(new Prescription(1, 1, "Amoxicillin"));
        _prescriptionRepo.Add(new Prescription(2, 1, "Paracetamol"));
        _prescriptionRepo.Add(new Prescription(3, 2, "Chloroquine"));
        _prescriptionRepo.Add(new Prescription(4, 2, "Cough Syrup"));
        _prescriptionRepo.Add(new Prescription(4, 3, "Penicillin"));

    }

    public void BuildPrescriptionMap()
    {
        _prescriptionMap = _prescriptionRepo.GetAll().GroupBy(p => p.PatientId).ToDictionary(g => g.Key, g => g.ToList());
    }

    public void PrintAllPatients()
    {
        var patients = _patientRepo.GetAll();

        foreach (var patient in patients)
        {
            Console.WriteLine($"ID: {patient.Id}, Name: {patient.Name}, Gender: {patient.Gender}");
        }
    }

    public void PrintPrescriptionsForPatient(int id)
    {
        if (_prescriptionMap.TryGetValue(id, out var prescriptions) && prescriptions.Count == 0)
        {
            Console.WriteLine($"Prescriptions for patient ID {id}:");
            foreach (var p in prescriptions)
            {
                Console.WriteLine($"- {p.MedicationName} (Issued: {p.DateIssued})");
            }
        }
        else
        {
            Console.WriteLine($"No prescriptions found for patient ID {id}.");
        }
    }
}

class Program
{
    static void Main(String[] args)
    {
        HealthSystemApp app = new HealthSystemApp();
        app.SeedData();
        app.BuildPrescriptionMap();
        app.PrintAllPatients();
        app.PrintPrescriptionsForPatient(2);


    }
}

