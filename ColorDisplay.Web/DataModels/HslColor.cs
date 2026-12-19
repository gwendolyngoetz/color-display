using System;
using System.Globalization;

namespace ColorDisplay.Web.DataModels
{
    public class HslColor 
    {
        public double H { get; }
        public double S { get; }
        public double L { get; }

        public string ColorString => ToHslColorString();

        public string ToHslColorString()
        {
            var h = Math.Round(H, 1);
            var s = Math.Round(S * 100, 1);
            var l = Math.Round(L * 100, 1);

            return $"hsl({h}&deg;, {s}%, {l}%)";
        }

        public HslColor(double h, double s, double l)
        {
            H = h;
            S = s;
            L = l;
        }

        public HslColor(RgbColor rgbColor)
        {
            var converted = RgbToHsl(rgbColor);
            H = converted.h;
            S = converted.s;
            L = converted.l;
        }

        public RgbColor ToRgb()
        {
            double h = H % 360.0;
            if (h < 0)
            {
                h += 360.0;
            }

            double s = Math.Clamp(S, 0.0, 1.0);
            double l = Math.Clamp(L, 0.0, 1.0);

            double r, g, b;

            if (s == 0)
            {
                r = g = b = l;
            }
            else
            {
                double c = (1.0 - Math.Abs(2.0 * l - 1.0)) * s;
                double x = c * (1.0 - Math.Abs((h / 60.0) % 2.0 - 1.0));
                double m = l - c / 2.0;

                if (h < 60)
                {
                    r = c; g = x; b = 0;
                }
                else if (h < 120)
                {
                    r = x; g = c; b = 0;
                }
                else if (h < 180)
                {
                    r = 0; g = c; b = x;
                }
                else if (h < 240)
                {
                    r = 0; g = x; b = c;
                }
                else if (h < 300)
                {
                    r = x; g = 0; b = c;
                }
                else
                {
                    r = c; g = 0; b = x;
                }

                r += m;
                g += m;
                b += m;
            }

            return new RgbColor(
                Math.Clamp((int)Math.Round(r * 255.0), 0, 255),
                Math.Clamp((int)Math.Round(g * 255.0), 0, 255),
                Math.Clamp((int)Math.Round(b * 255.0), 0, 255)
            );
        }

        public static (double h, double s, double l) GetHslFromColorString(string hslColorString)
        {
            if (string.IsNullOrWhiteSpace(hslColorString))
            {
                throw new FormatException("HSL color string cannot be empty.");
            }

            var cleaned = hslColorString.Trim();
            if (cleaned.StartsWith("hsl(", StringComparison.OrdinalIgnoreCase))
            {
                cleaned = cleaned.Substring(4);
            }

            if (cleaned.EndsWith(")"))
            {
                cleaned = cleaned.Substring(0, cleaned.Length - 1);
            }

            var parts = cleaned.Contains(',')
                ? cleaned.Split(',', StringSplitOptions.RemoveEmptyEntries)
                : cleaned.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length != 3)
            {
                throw new FormatException($"Invalid HSL color string: '{hslColorString}'.");
            }

            var hPart = parts[0]
                .Replace("&deg;", "", StringComparison.OrdinalIgnoreCase)
                .Replace("deg", "", StringComparison.OrdinalIgnoreCase)
                .Replace("°", "")
                .Trim();

            var h = double.Parse(hPart, CultureInfo.InvariantCulture);

            var sPart = parts[1].Trim();
            var lPart = parts[2].Trim();

            bool hasPercent = false;
            if (sPart.EndsWith("%"))
            {
                hasPercent = true;
                sPart = sPart.Substring(0, sPart.Length - 1).Trim();
            }

            if (lPart.EndsWith("%"))
            {
                hasPercent = true;
                lPart = lPart.Substring(0, lPart.Length - 1).Trim();
            }

            var s = double.Parse(sPart, CultureInfo.InvariantCulture);
            var l = double.Parse(lPart, CultureInfo.InvariantCulture);

            if (hasPercent || s > 1.0 || l > 1.0)
            {
                s /= 100.0;
                l /= 100.0;
            }

            return (h, s, l);
        }

        public static HslColor Parse(string hslColorString)
        {
            var (h, s, l) = GetHslFromColorString(hslColorString);
            return new HslColor(h, s, l);
        }

        internal (double h, double s, double l) RgbToHsl(RgbColor rgbColor)
        {
            double hue = default;
            double saturation = default;
            double lightness = default;

            double r = (rgbColor.R / 255.0);
            double g = (rgbColor.G / 255.0);
            double b = (rgbColor.B / 255.0);

            double min = Math.Min(Math.Min(r, g), b);
            double max = Math.Max(Math.Max(r, g), b);
            double delta = max - min;

            lightness = (max + min) / 2;

            if (delta == 0)
            {
                hue = 0;
                saturation = 0.0;
            }
            else
            {
                saturation = (lightness <= 0.5) ? (delta / (max + min)) : (delta / (2.0 - max - min));
                
                if (r == max)
                {
                    hue = ((g - b) / 6) / delta;
                }
                else if (g == max)
                {
                    hue = (1.0 / 3) + ((b - r) / 6) / delta;
                }
                else
                {
                    hue = (2.0 / 3) + ((r - g) / 6) / delta;
                }

                if (hue < 0)
                {
                    hue += 1;
                }

                if (hue > 1)
                {
                    hue -= 1;
                }
            
                hue = Math.Round(hue * 360, 1);
            }

            return (hue, saturation, lightness);
        }
    }
}
