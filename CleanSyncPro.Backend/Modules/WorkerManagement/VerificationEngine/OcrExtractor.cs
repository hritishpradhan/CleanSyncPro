using System.Text;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.VerificationEngine
{
    public class OcrExtractor
    {
        public string ExtractTextFromStream(Stream imageStream)
        {
            // Simulate OCR by converting byte array to a mock string
            var text = new StringBuilder();

            using var reader = new BinaryReader(imageStream);
            byte[] buffer = reader.ReadBytes(64); // Just simulate reading some content

            text.AppendLine("[OCR SIMULATION]");
            text.AppendLine("Extracted Name: John Doe");
            text.AppendLine("ID Number: 123456789");
            text.AppendLine("DOB: 01/01/1990");

            return text.ToString();
        }
    }
}
