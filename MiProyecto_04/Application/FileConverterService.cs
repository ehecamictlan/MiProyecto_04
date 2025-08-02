using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace MiProyecto_04.Application
{
    public class FileConverterService
    {
        public static string ConvertToBase64(Stream fileStream, int width = 256)
        {
            if (fileStream == null)
                throw new ArgumentNullException(nameof(fileStream));
            if (width <= 0)
                throw new ArgumentException("Width debe ser mayor que cero.", nameof(width));

            using var resizedStream = ResizeImage(fileStream, width);
            var bytes = resizedStream.ToArray();
            // Se puede especificar el tipo MIME si se conoce (ejemplo: "image/png")
            return "data:image/png;base64," + Convert.ToBase64String(bytes);
        }

        private static MemoryStream ResizeImage(Stream originalStream, int width)
        {
            originalStream.Position = 0;
            using var image = Image.FromStream(originalStream);

            int height = image.Height * width / image.Width;

            using var thumbnail = new Bitmap(width, height);
            using (var graphics = Graphics.FromImage(thumbnail))
            {
                graphics.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;

                graphics.DrawImage(image, 0, 0, width, height);
            }

            var ms = new MemoryStream();
            // Guardar en formato PNG para evitar problemas con RawFormat
            thumbnail.Save(ms, ImageFormat.Png);
            ms.Position = 0;
            return ms;
        }
    }
}
