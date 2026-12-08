using NUnit.Framework;

namespace RichTextConverter.Tests;

[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
public class ConversionTests
{
    private readonly RichTextConverter _converter = new();

    [TestCase("color: #AB12CD", "<#AB12CD>x</color>")]
    [TestCase("color: #aB12CD99", "<#aB12CD99>x</color>")]
    [TestCase("background-color: #AB12CD", "<mark=#AB12CD80>x</mark=#AB12CD80>")]
    [TestCase("background-color: #AB12CD99", "<mark=#AB12CD99>x</mark=#AB12CD99>")]
    public void ConvertsHexColors(string style, string expected)
    {
        Assert.That(_converter.ConvertToUnityRichText($"<span style=\"{style}\">x</span>", "en"), Is.EqualTo(expected));
    }

    [Test]
    public void PreservesTrimmedLinkTargetAndNestedFormatting()
    {
        var result = _converter.ConvertToUnityRichText("<a href=\" https://example.org/Path?key=Aa \" ><strong>open</strong></a>", "en");
        Assert.That(result, Is.EqualTo("<#1677ff><link=\"https://example.org/Path?key=Aa\"><b>open</b></link></color>"));
    }

    [TestCase("", "error - []")]
    [TestCase("short", "error - [short]")]
    [TestCase("012345678901234567890123456789", "error - [012345678901234567890123456789]")]
    [TestCase("0123456789012345678901234567890", "error - [012345678901234567890123456789...]")]
    public void FormatsErrorContext(string context, string expected)
    {
        Assert.That(new RichTextException("error", context).ToString(), Is.EqualTo(expected));
    }

    [Test]
    public void LastRegisteredHandlerOverridesBuiltin()
    {
        _converter.AddNodeHandlers(new KeyValuePair<string, INodeHandler>[]
        {
            new("strong", new TransTagNodeHandler()),
            new("strong", new UnWrapNodeHandler())
        });
        Assert.That(_converter.ConvertToUnityRichText("<b><strong>x</strong></b>", "en"), Is.EqualTo("<b>x</b>"));
    }
}
