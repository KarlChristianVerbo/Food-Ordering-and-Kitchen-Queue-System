using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using Food_Ordering_and_Kitchen_Queue_System.Models;

namespace Food_Ordering_and_Kitchen_Queue_System.Helpers
{
    /// <summary>Prepares the pictures of the menu items for the database and for the screen.</summary>
    public static class MenuPhoto
    {
        private const int OrientationTag = 0x0112;
        private static readonly Size StoredSize = new Size(400, 300);
        private static readonly Size ThumbnailSize = new Size(56, 42);

        /// <summary>
        /// Reads a picture file and makes it smaller, because a photo of a phone is several
        /// megabytes and would make the menu slow.
        /// </summary>
        public static byte[] FromFile(string path)
        {
            try
            {
                using (var stream = new MemoryStream(File.ReadAllBytes(path)))
                using (Image original = Image.FromStream(stream))
                {
                    TurnUpright(original);
                    double scale = Math.Min(1, GetScale(original.Size, StoredSize));
                    var size = new Size(
                        Math.Max(1, (int)(original.Width * scale)), Math.Max(1, (int)(original.Height * scale)));
                    using (Bitmap small = Draw(original, size))
                    using (var result = new MemoryStream())
                    using (var quality = new EncoderParameters(1))
                    {
                        quality.Param[0] = new EncoderParameter(Encoder.Quality, 85L);
                        small.Save(result, ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid), quality);
                        return result.ToArray();
                    }
                }
            }
            catch (Exception error) when (error is ArgumentException || error is OutOfMemoryException
                || error is System.Runtime.InteropServices.ExternalException)
            {
                // Windows reports a file that is not a picture with one of these errors.
                throw new BusinessRuleException("This file cannot be opened as a picture. Please choose a JPG, PNG, BMP or GIF file.");
            }
        }

        /// <summary>The picture for the screen, or a "No picture" image.</summary>
        public static Image ToImage(byte[] photo)
        {
            return photo == null ? CreatePlaceholder(new Size(200, 150), 14F) : Decode(photo, image => Draw(image, image.Size));
        }

        /// <summary>The small picture for a row of a list.</summary>
        public static Image ToThumbnail(byte[] photo)
        {
            return photo == null
                ? CreatePlaceholder(ThumbnailSize, 7F)
                : Decode(photo, image => Draw(image, ThumbnailSize));
        }

        private static Image Decode(byte[] photo, Func<Image, Image> convert)
        {
            using (var stream = new MemoryStream(photo))
            using (Image image = Image.FromStream(stream))
            {
                return convert(image);
            }
        }

        /// <summary>Draws the whole picture in the middle of the given size, without stretching it.</summary>
        private static Bitmap Draw(Image image, Size size)
        {
            double scale = GetScale(image.Size, size);
            var width = (int)Math.Round(image.Width * scale);
            var height = (int)Math.Round(image.Height * scale);
            var result = new Bitmap(size.Width, size.Height);
            using (Graphics graphics = Graphics.FromImage(result))
            using (var edges = new ImageAttributes())
            {
                graphics.Clear(Color.White);
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                edges.SetWrapMode(WrapMode.TileFlipXY);
                graphics.DrawImage(image,
                    new Rectangle((size.Width - width) / 2, (size.Height - height) / 2, width, height),
                    0, 0, image.Width, image.Height, GraphicsUnit.Pixel, edges);
            }
            return result;
        }

        private static double GetScale(Size from, Size to)
        {
            return Math.Min((double)to.Width / from.Width, (double)to.Height / from.Height);
        }

        private static Image CreatePlaceholder(Size size, float fontSize)
        {
            var result = new Bitmap(size.Width, size.Height);
            using (Graphics graphics = Graphics.FromImage(result))
            using (var font = new Font("Georgia", fontSize))
            using (var center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                graphics.Clear(Color.WhiteSmoke);
                graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                graphics.DrawString("No\npicture", font, Brushes.Gray, new RectangleF(PointF.Empty, size), center);
            }
            return result;
        }

        /// <summary>Phones save a photo sideways, together with a note on how to turn it.</summary>
        private static void TurnUpright(Image image)
        {
            if (!image.PropertyIdList.Contains(OrientationTag))
            {
                return;
            }

            switch (image.GetPropertyItem(OrientationTag).Value[0])
            {
                case 2: image.RotateFlip(RotateFlipType.RotateNoneFlipX); break;
                case 3: image.RotateFlip(RotateFlipType.Rotate180FlipNone); break;
                case 4: image.RotateFlip(RotateFlipType.Rotate180FlipX); break;
                case 5: image.RotateFlip(RotateFlipType.Rotate90FlipX); break;
                case 6: image.RotateFlip(RotateFlipType.Rotate90FlipNone); break;
                case 7: image.RotateFlip(RotateFlipType.Rotate270FlipX); break;
                case 8: image.RotateFlip(RotateFlipType.Rotate270FlipNone); break;
            }
        }
    }
}
