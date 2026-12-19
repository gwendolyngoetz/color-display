using Xunit;
using Shouldly;
using ColorDisplay.Web.DataModel;
using ColorDisplay.Web.DataModels;
using ColorDisplay.Web.Models;

namespace ColorDisplay.Web.tests
{
    public class color_view_model_should
    {
        [Theory]
        [InlineData("5a4799")]
        [InlineData("rgb(90, 71, 153)")]
        [InlineData("hsl(253.9, 36.6%, 43.9%)")]
        [InlineData("hsl(253.9°, 36.6%, 43.9%)")]
        [InlineData("hsl(253.9, 36.6, 43.9)")]
        [InlineData("cmyk(41.2%, 53.6%, 0%, 40%)")]
        [InlineData("cmyk(41.2, 53.6, 0, 40)")]
        public void colorloader_rgb_colorstring_is_correct(string colorString)
        {
            var color = ColorLoader.Instance.GetColor(colorString);
            color.Color.RGB.R.ShouldBe(90);
            color.Color.RGB.G.ShouldBe(71);
            color.Color.RGB.B.ShouldBe(153);
            color.Color.RGB.ColorString.ShouldBe("rgb(90, 71, 153)");
            color.Color.Hex.ColorString.ShouldBe("5a4799");
            color.Color.HSL.ColorString.ShouldBe("hsl(253.9&deg;, 36.6%, 43.9%)");
            color.Color.CMYK.ColorString.ShouldBe("cmyk(41.2%, 53.6%, 0%, 40%)");
        }

        [Theory]
        [InlineData("5a4799")]
        [InlineData("rgb(90, 71, 153)")]
        [InlineData("hsl(253.9, 36.6%, 43.9%)")]
        [InlineData("cmyk(41.2%, 53.6%, 0%, 40%)")]
        public void colorviewmodel_rgbcolorstring_is_correct(string colorString)
        {
            var color = ColorLoader.Instance.GetColor(colorString);
            var view = new ColorViewModel(color);
            view.HexColor.ShouldBe("5a4799");
            view.RgbColorString.ShouldBe("rgb(90, 71, 153)");
            view.HslColorString.ShouldBe("hsl(253.9&deg;, 36.6%, 43.9%)");
            view.CmykColorString.ShouldBe("cmyk(41.2%, 53.6%, 0%, 40%)");
        }

        [Theory]
        [InlineData("rgb(90, 71, 153)")]
        public void rgbcolor_colorstring_is_correct(string colorString)
        {
           var rgbColor = RgbColor.Parse(colorString);
           rgbColor.ColorString.ShouldBe("rgb(90, 71, 153)");
        }
    }
}
