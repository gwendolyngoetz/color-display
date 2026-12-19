using System;
using System.Globalization;

namespace ColorDisplay.Web.DataModels
{
    public class CmykColor
    {
        public double C { get; }
        public double M { get; }
        public double Y { get; }
        public double K { get; }

        public string ColorString => ToCmykColorString();

        public CmykColor(double c, double m, double y, double k)
        {
            C = c;
            M = m;
            Y = y;
            K = k;
        }

        public CmykColor(RgbColor rgbColor)
        {
            var converted = RgbToCmyk(rgbColor);
            C = converted.c;
            M = converted.m;
            Y = converted.y;
            K = converted.k;
        }

        public string ToCmykColorString()
        {
            var c = Math.Round(C * 100, 1);
            var m = Math.Round(M * 100, 1);
            var y = Math.Round(Y * 100, 1);
            var k = Math.Round(K * 100, 1);

            return $"cmyk({c}%, {m}%, {y}%, {k}%)";
        }

        internal static (double c, double m, double y, double k) RgbToCmyk(RgbColor rgbColor)
        {
            double r = rgbColor.R / 255.0;
            double g = rgbColor.G / 255.0;
            double b = rgbColor.B / 255.0;

            double k = 1.0 - Math.Max(Math.Max(r, g), b);

            if (k >= 1.0)
            {
                return (0.0, 0.0, 0.0, 1.0);
            }

            double c = (1.0 - r - k) / (1.0 - k);
            double m = (1.0 - g - k) / (1.0 - k);
            double y = (1.0 - b - k) / (1.0 - k);

            return (c, m, y, k);
        }

        public RgbColor ToRgb()
        {
            double c = Math.Clamp(C, 0.0, 1.0);
            double m = Math.Clamp(M, 0.0, 1.0);
            double y = Math.Clamp(Y, 0.0, 1.0);
            double k = Math.Clamp(K, 0.0, 1.0);

            int r = Math.Clamp((int)Math.Round(255.0 * (1.0 - c) * (1.0 - k)), 0, 255);
            int g = Math.Clamp((int)Math.Round(255.0 * (1.0 - m) * (1.0 - k)), 0, 255);
            int b = Math.Clamp((int)Math.Round(255.0 * (1.0 - y) * (1.0 - k)), 0, 255);

            return new RgbColor(r, g, b);
        }

        public static (double c, double m, double y, double k) GetCmykFromColorString(string cmykColorString)
        {
            if (string.IsNullOrWhiteSpace(cmykColorString))
            {
                throw new FormatException("CMYK color string cannot be empty.");
            }

            var cleaned = cmykColorString.Trim();
            if (cleaned.StartsWith("cmyk(", StringComparison.OrdinalIgnoreCase))
            {
                cleaned = cleaned.Substring(5);
            }

            if (cleaned.EndsWith(")"))
            {
                cleaned = cleaned.Substring(0, cleaned.Length - 1);
            }

            var parts = cleaned.Contains(',')
                ? cleaned.Split(',', StringSplitOptions.RemoveEmptyEntries)
                : cleaned.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length != 4)
            {
                throw new FormatException($"Invalid CMYK color string: '{cmykColorString}'.");
            }

            bool hasPercent = false;
            var values = new double[4];

            for (int i = 0; i < 4; i++)
            {
                var part = parts[i].Trim();
                if (part.EndsWith("%"))
                {
                    hasPercent = true;
                    part = part.Substring(0, part.Length - 1).Trim();
                }

                values[i] = double.Parse(part, CultureInfo.InvariantCulture);
            }

            if (hasPercent || values[0] > 1.0 || values[1] > 1.0 || values[2] > 1.0 || values[3] > 1.0)
            {
                for (int i = 0; i < 4; i++)
                {
                    values[i] /= 100.0;
                }
            }

            return (values[0], values[1], values[2], values[3]);
        }

        public static CmykColor Parse(string cmykColorString)
        {
            var (c, m, y, k) = GetCmykFromColorString(cmykColorString);
            return new CmykColor(c, m, y, k);
        }
    }
}
