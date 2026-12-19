using Microsoft.AspNetCore.Razor.TagHelpers;

namespace DemoApp.TagHelpers;

[HtmlTargetElement("span", Attributes = "time-format")]
public class ClockTagHelper : TagHelper
{
    public string TimeFormat { get; set; }

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        string text = DateTime.Now.ToString(TimeFormat);
        output.Content.SetContent(text);
    }
}