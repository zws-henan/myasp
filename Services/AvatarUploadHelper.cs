using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Web;

namespace myasp.Services
{
    public class AvatarSaveResult
    {
        public bool Success { get; set; }

        public string RelativeUrl { get; set; }

        public string ErrorMessage { get; set; }
    }

    public static class AvatarUploadHelper
    {
        private const int MaxBytes = 2 * 1024 * 1024;

        public static AvatarSaveResult SaveAvatar(HttpPostedFile file, string sitePhysicalPath, string existingImageUrl = null)
        {
            if (file == null || file.ContentLength == 0)
            {
                return new AvatarSaveResult
                {
                    Success = true,
                    RelativeUrl = string.IsNullOrWhiteSpace(existingImageUrl) ? UserSession.DefaultAvatar : existingImageUrl
                };
            }

            if (file.ContentLength > MaxBytes)
            {
                return Fail("头像大小不能超过 2MB。");
            }

            string extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            string canonicalExtension;
            ImageFormat imageFormat;
            switch (extension)
            {
                case ".jpg":
                case ".jpeg":
                    canonicalExtension = ".jpg";
                    imageFormat = ImageFormat.Jpeg;
                    break;
                case ".png":
                    canonicalExtension = ".png";
                    imageFormat = ImageFormat.Png;
                    break;
                case ".gif":
                    canonicalExtension = ".gif";
                    imageFormat = ImageFormat.Gif;
                    break;
                default:
                    return Fail("头像只支持 jpg、png、gif 格式。");
            }

            string contentType = (file.ContentType ?? string.Empty).ToLowerInvariant();
            if (contentType != "image/jpeg" && contentType != "image/png" && contentType != "image/gif")
            {
                return Fail("上传文件的 MIME 类型必须是 jpg、png 或 gif 图片。");
            }

            string dayFolder = DateTime.Now.ToString("yyyyMMdd");
            string relativeDirectory = "Uploads/" + dayFolder;
            string physicalDirectory = Path.Combine(sitePhysicalPath, "Uploads", dayFolder);
            Directory.CreateDirectory(physicalDirectory);

            string fileName = Guid.NewGuid().ToString("N") + canonicalExtension;
            string physicalPath = Path.Combine(physicalDirectory, fileName);

            try
            {
                using (var source = Image.FromStream(file.InputStream, true, true))
                {
                    if (source.Width < 1 || source.Height < 1)
                    {
                        return Fail("图片尺寸无效，请更换头像图片。");
                    }

                    var pixelFormat = imageFormat == ImageFormat.Png
                        ? PixelFormat.Format32bppArgb
                        : PixelFormat.Format24bppRgb;

                    using (var canvas = new Bitmap(source.Width, source.Height, pixelFormat))
                    using (Graphics graphics = Graphics.FromImage(canvas))
                    {
                        graphics.Clear(Color.White);
                        graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                        graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                        graphics.DrawImage(source, 0, 0, source.Width, source.Height);
                        DrawWatermark(graphics, canvas.Width, canvas.Height);
                        canvas.Save(physicalPath, imageFormat);
                    }
                }

                return new AvatarSaveResult
                {
                    Success = true,
                    RelativeUrl = relativeDirectory + "/" + fileName
                };
            }
            catch (OutOfMemoryException)
            {
                DeleteQuietly(physicalPath);
                return Fail("上传的文件不是有效图片，请重新选择。");
            }
            catch (ArgumentException)
            {
                DeleteQuietly(physicalPath);
                return Fail("图片内容无法解析，请更换 jpg、png 或 gif 图片。");
            }
        }

        private static void DrawWatermark(Graphics graphics, int width, int height)
        {
            const string text = "河南科技大学";
            float fontSize = Math.Max(12f, Math.Min(34f, width / 18f));
            Font font;
            try
            {
                font = new Font("Microsoft YaHei", fontSize, FontStyle.Bold, GraphicsUnit.Pixel);
            }
            catch (ArgumentException)
            {
                font = new Font(FontFamily.GenericSansSerif, fontSize, FontStyle.Bold, GraphicsUnit.Pixel);
            }

            using (font)
            using (var shadowBrush = new SolidBrush(Color.FromArgb(150, 0, 0, 0)))
            using (var textBrush = new SolidBrush(Color.FromArgb(235, 255, 255, 255)))
            {
                SizeF textSize = graphics.MeasureString(text, font);
                float x = Math.Max(4f, width - textSize.Width - 12f);
                float y = Math.Max(4f, height - textSize.Height - 12f);
                graphics.DrawString(text, font, shadowBrush, x + 1.5f, y + 1.5f);
                graphics.DrawString(text, font, textBrush, x, y);
            }
        }

        private static void DeleteQuietly(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch
            {
            }
        }

        private static AvatarSaveResult Fail(string message)
        {
            return new AvatarSaveResult
            {
                Success = false,
                ErrorMessage = message
            };
        }
    }
}
