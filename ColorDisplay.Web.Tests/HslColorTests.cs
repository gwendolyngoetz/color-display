using System;
using Xunit;
using Shouldly;
using ColorDisplay.Web.DataModels;

namespace ColorDisplay.Web.tests
{
    public class hsl_color_should
    {
        [Theory]
        [InlineData(255, 0,   0)]
        [InlineData(0,   0,   0)]
        [InlineData(255, 255, 255)]
        public void create_from_hsl_numbers(double h, double s, double l)
        {
            var hslColor = new HslColor(h, s, l);

            hslColor.H.ShouldBe(h);
            hslColor.S.ShouldBe(s);
            hslColor.L.ShouldBe(l);
        }

        [Theory]
        [InlineData(255, 0,   0)]
        [InlineData(0,   0,   0)]
        [InlineData(255, 255, 255)]
        public void format_color_string(double h, double s, double l)
        {
            var hslColor = new HslColor(h, s, l);

            hslColor.ColorString.ShouldBe($"hsl({h}&deg;, {s*100}%, {l*100}%)");
        }

        [Theory]
        [InlineData(0, 1, 0.5, 255, 0, 0)]
        [InlineData(120, 1, 0.5, 0, 255, 0)]
        [InlineData(240, 1, 0.5, 0, 0, 255)]
        [InlineData(0, 0, 0, 0, 0, 0)]
        [InlineData(0, 0, 1, 255, 255, 255)]
        [InlineData(253.9, 0.366, 0.439, 90, 71, 153)]
        [InlineData(193.9, 0.366, 0.439, 71, 134, 153)]
        [InlineData(-120, 1, 0.5, 0, 0, 255)]
        [InlineData(480, 1, 0.5, 0, 255, 0)]
        public void convert_hsl_to_rgb(double h, double s, double l, int r, int g, int b)
        {
            var hslColor = new HslColor(h, s, l);
            var rgbColor = hslColor.ToRgb();

            rgbColor.R.ShouldBe(r);
            rgbColor.G.ShouldBe(g);
            rgbColor.B.ShouldBe(b);
        }

        [Theory]
        [InlineData("hsl(253.9, 36.6%, 43.9%)", 253.9, 0.366, 0.439)]
        [InlineData("HSL(253.9, 36.6%, 43.9%)", 253.9, 0.366, 0.439)]
        [InlineData("hsl(253.9°, 36.6%, 43.9%)", 253.9, 0.366, 0.439)]
        [InlineData("hsl(253.9deg, 36.6%, 43.9%)", 253.9, 0.366, 0.439)]
        [InlineData("hsl(253.9&deg;, 36.6%, 43.9%)", 253.9, 0.366, 0.439)]
        [InlineData("hsl(253.9, 36.6, 43.9)", 253.9, 0.366, 0.439)]
        [InlineData("hsl(253.9, 0.366, 0.439)", 253.9, 0.366, 0.439)]
        [InlineData("hsl(253.9 36.6% 43.9%)", 253.9, 0.366, 0.439)]
        [InlineData("hsl(0, 100%, 50%)", 0, 1, 0.5)]
        [InlineData("hsl(0, 1, 0.5)", 0, 1, 0.5)]
        public void parse_hsl_string_to_parts(string hslColorString, double h, double s, double l)
        {
            var hslColor = HslColor.Parse(hslColorString);

            hslColor.H.ShouldBe(h, 0.0001);
            hslColor.S.ShouldBe(s, 0.0001);
            hslColor.L.ShouldBe(l, 0.0001);
        }

        [Theory]
        [InlineData("")]
        [InlineData("hsl(253.9, 36.6%)")]
        [InlineData("hsl(a, b, c)")]
        public void throw_on_invalid_hsl_string(string hslColorString)
        {
            Should.Throw<FormatException>(() => HslColor.Parse(hslColorString));
        }
    }
}
