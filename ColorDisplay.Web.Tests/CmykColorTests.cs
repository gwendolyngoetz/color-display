using System;
using Xunit;
using Shouldly;
using ColorDisplay.Web.DataModels;

namespace ColorDisplay.Web.tests
{
    public class cmyk_color_should
    {
        [Theory]
        [InlineData(0, 1, 1, 0)]
        [InlineData(0, 0, 0, 1)]
        [InlineData(0, 0, 0, 0)]
        [InlineData(0.412, 0.536, 0, 0.4)]
        public void create_from_cmyk_numbers(double c, double m, double y, double k)
        {
            var cmykColor = new CmykColor(c, m, y, k);

            cmykColor.C.ShouldBe(c);
            cmykColor.M.ShouldBe(m);
            cmykColor.Y.ShouldBe(y);
            cmykColor.K.ShouldBe(k);
        }

        [Theory]
        [InlineData(0, 1, 1, 0, "cmyk(0%, 100%, 100%, 0%)")]
        [InlineData(0, 0, 0, 1, "cmyk(0%, 0%, 0%, 100%)")]
        [InlineData(0, 0, 0, 0, "cmyk(0%, 0%, 0%, 0%)")]
        [InlineData(0.41176, 0.53595, 0, 0.4, "cmyk(41.2%, 53.6%, 0%, 40%)")]
        public void format_color_string(double c, double m, double y, double k, string expected)
        {
            var cmykColor = new CmykColor(c, m, y, k);

            cmykColor.ColorString.ShouldBe(expected);
        }

        [Theory]
        [InlineData(255, 0, 0, "cmyk(0%, 100%, 100%, 0%)")]
        [InlineData(0, 255, 0, "cmyk(100%, 0%, 100%, 0%)")]
        [InlineData(0, 0, 255, "cmyk(100%, 100%, 0%, 0%)")]
        [InlineData(0, 0, 0, "cmyk(0%, 0%, 0%, 100%)")]
        [InlineData(255, 255, 255, "cmyk(0%, 0%, 0%, 0%)")]
        [InlineData(90, 71, 153, "cmyk(41.2%, 53.6%, 0%, 40%)")]
        public void create_from_rgb_color(int r, int g, int b, string expected)
        {
            var cmykColor = new CmykColor(new RgbColor(r, g, b));

            cmykColor.ColorString.ShouldBe(expected);
        }

        [Theory]
        [InlineData(0, 1, 1, 0, 255, 0, 0)]
        [InlineData(1, 0, 1, 0, 0, 255, 0)]
        [InlineData(1, 1, 0, 0, 0, 0, 255)]
        [InlineData(0, 0, 0, 1, 0, 0, 0)]
        [InlineData(0, 0, 0, 0, 255, 255, 255)]
        [InlineData(1, 0, 0, 0, 0, 255, 255)]
        [InlineData(0.412, 0.536, 0, 0.4, 90, 71, 153)]
        public void convert_cmyk_to_rgb(double c, double m, double y, double k, int r, int g, int b)
        {
            var cmykColor = new CmykColor(c, m, y, k);
            var rgbColor = cmykColor.ToRgb();

            rgbColor.R.ShouldBe(r);
            rgbColor.G.ShouldBe(g);
            rgbColor.B.ShouldBe(b);
        }

        [Theory]
        [InlineData("cmyk(41.2%, 53.6%, 0%, 40%)", 0.412, 0.536, 0, 0.4)]
        [InlineData("CMYK(41.2%, 53.6%, 0%, 40%)", 0.412, 0.536, 0, 0.4)]
        [InlineData("cmyk(41.2, 53.6, 0, 40)", 0.412, 0.536, 0, 0.4)]
        [InlineData("cmyk(0.412, 0.536, 0, 0.4)", 0.412, 0.536, 0, 0.4)]
        [InlineData("cmyk(41.2% 53.6% 0% 40%)", 0.412, 0.536, 0, 0.4)]
        [InlineData("cmyk(0%, 0%, 0%, 100%)", 0, 0, 0, 1)]
        [InlineData("cmyk(0, 0, 0, 1)", 0, 0, 0, 1)]
        [InlineData("cmyk(0%, 100%, 100%, 0%)", 0, 1, 1, 0)]
        public void parse_cmyk_string_to_parts(string cmykColorString, double c, double m, double y, double k)
        {
            var cmykColor = CmykColor.Parse(cmykColorString);

            cmykColor.C.ShouldBe(c, 0.0001);
            cmykColor.M.ShouldBe(m, 0.0001);
            cmykColor.Y.ShouldBe(y, 0.0001);
            cmykColor.K.ShouldBe(k, 0.0001);
        }

        [Theory]
        [InlineData("")]
        [InlineData("cmyk(10%, 20%, 30%)")]
        [InlineData("cmyk(a, b, c, d)")]
        public void throw_on_invalid_cmyk_string(string cmykColorString)
        {
            Should.Throw<FormatException>(() => CmykColor.Parse(cmykColorString));
        }
    }
}
