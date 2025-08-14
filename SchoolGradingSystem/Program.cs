#nullable enable
using SchoolGradingSystem.Services;
using SchoolGradingSystem.Exceptions;

namespace SchoolGradingSystem
{
    public static class Program
    {
        public static void Main()
        {
            var processor = new StudentResultProcessor();

            string inputFilePath = "students.txt";
            string outputFilePath = "report.txt";

            try
            {
                var students = processor.ReadStudentsFromFile(inputFilePath);
                processor.WriteReportToFile(students, outputFilePath);

                Console.WriteLine("Report generated successfully!");
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"[Error] Input file not found: {ex.Message}");
            }
            catch (InvalidScoreFormatException ex)
            {
                Console.WriteLine($"[Error] {ex.Message}");
            }
            catch (MissingFieldException ex)
            {
                Console.WriteLine($"[Error] {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Unexpected Error] {ex.Message}");
            }
        }
    }
}
