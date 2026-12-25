using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Web;
using System.Web.SessionState;

namespace myasp.Handlers
{
    public class Captcha : IHttpHandler, IRequiresSessionState
    {
        private const string Characters = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        private static readonly Random RandomSource = new Random();

        public bool IsReusable
        {
            get { return false; }
        }

        public void ProcessRequest(HttpContext context)
        {
            context.Response.Clear();
            context.Response.Buffer = true;
            context.Response.ContentType = "image/jpeg";
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            context.Response.Cache.SetNoStore();
            context.Response.Expires = -1;

            string code = CreateCode(4);
            context.Session["LoginCaptcha"] = code;

            using (var bitmap = new Bitmap(136, 46))
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                graphics.Clear(Color.FromArgb(242, 247, 252));
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                Color[] lineColors =
                {
                    Color.FromArgb(180, 197, 230),
                    Color.FromArgb(173, 216, 230),
                    Color.FromArgb(205, 193, 232)
                };
                Color[] textColors =
                {
                    Color.FromArgb(35, 90, 160),
                    Color.FromArgb(45, 125, 145),
                    Color.FromArgb(86, 65, 160),
                    Color.FromArgb(37, 108, 105)
                };

                lock (RandomSource)
                {
                    for (int i = 0; i < 5; i++)
                    {
                        using (var pen = new Pen(lineColors[RandomSource.Next(lineColors.Length)], 1.4f))
                        {
                            graphics.DrawLine(
                                pen,
                                RandomSource.Next(0, 35),
                                RandomSource.Next(2, 44),
                                RandomSource.Next(100, 136),
                                RandomSource.Next(2, 44));
                        }
                    }
                }

                using (var font = new Font("Arial", 25f, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Pixel))
                {
                    for (int i = 0; i < code.Length; i++)
                    {
                        float angle;
                        float x = 13f + i * 28f;
                        float y = 9f;
                        lock (RandomSource)
                        {
                            angle = RandomSource.Next(-24, 25);
                            y += RandomSource.Next(-3, 5);
                            using (var brush = new SolidBrush(textColors[i % textColors.Length]))
                            {
                                graphics.TranslateTransform(x + 10, y + 12);
                                graphics.RotateTransform(angle);
                                graphics.DrawString(code[i].ToString(), font, brush, -10, -12);
                                graphics.ResetTransform();
                            }
                        }
                    }
                }

                lock (RandomSource)
                {
                    for (int i = 0; i < 55; i++)
                    {
                        bitmap.SetPixel(RandomSource.Next(136), RandomSource.Next(46), Color.FromArgb(165, 190, 220));
                    }
                }

                bitmap.Save(context.Response.OutputStream, ImageFormat.Jpeg);
            }
        }

        private static string CreateCode(int length)
        {
            var chars = new char[length];
            lock (RandomSource)
            {
                for (int i = 0; i < length; i++)
                {
                    chars[i] = Characters[RandomSource.Next(Characters.Length)];
                }
            }

            return new string(chars);
        }
    }
}
