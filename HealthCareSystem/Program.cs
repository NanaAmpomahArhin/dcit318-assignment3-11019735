#nullable enable
namespace HealthSystem
{
    public static class Program
    {
        public static void Main()
        {
            var app = new HealthSystemApp();

            app.SeedData();
            app.BuildPrescriptionMap();

            app.PrintAllPatients();

            app.PrintPrescriptionsForPatient(1);
        }
    }
}
