using System.Globalization;
using System.Text;

namespace VerifyChain.Helper
{
    public class ImageHelper
    {
        private readonly IWebHostEnvironment _environment;


        public ImageHelper(IWebHostEnvironment environment)
        {
            _environment = environment;
        }


        public async Task<string> UploadAndGetPDFUrl(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is null or empty.");

            
            if (!file.ContentType.Equals("application/pdf", StringComparison.OrdinalIgnoreCase) &&
                !Path.GetExtension(file.FileName).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Only PDF files are allowed.");
            }

            // Calculate current year-week folder, e.g., 2025-32
            var calendar = CultureInfo.InvariantCulture.Calendar;
            var week = calendar.GetWeekOfYear(DateTime.UtcNow, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
            var folderName = $"{DateTime.UtcNow.Year}-{week:D2}";

            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", folderName);

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Return the URL relative to the wwwroot folder
            var urlPath = $"/uploads/{folderName}/{uniqueFileName}";
            return urlPath;
        }
    }
}
