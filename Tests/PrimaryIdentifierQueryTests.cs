using Solidsoft.Reply.Gs1DigitalLinkLib;

namespace Gs1DigitalLinkToolkitTests;

public class PrimaryIdentifierQueryTests {
    [Theory]
    [InlineData("(00)195201234567891232(02)09520123456788(37)25(10)ABC123", "https://g.be/00/195201234567891232?02=09520123456788&37=25&10=ABC123")]
    [InlineData("0019520123456789123202095201234567883725\u001d10ABC123", "https://g.be/00/195201234567891232?02=09520123456788&37=25&10=ABC123")]
    [InlineData("(01)09520123456788(8004)9520614141234567", "https://g.be/01/09520123456788?8004=9520614141234567")]
    [InlineData("010952012345678880049520614141234567", "https://g.be/01/09520123456788?8004=9520614141234567")]
    [InlineData("(8004)9520614141234567(01)09520123456788", "https://g.be/8004/9520614141234567?01=09520123456788")]
    [InlineData("(00)195201234567891232(10)ABC&+123", "https://g.be/00/195201234567891232?10=ABC%26%2B123")]
    [InlineData("(01)09520123456788(10)ABC123(8004)9520614141234567", "https://g.be/01/09520123456788/10/ABC123?8004=9520614141234567")]
    public void ToGs1DigitalLinkPreservesAisOutsidePrimaryPath(string elementString, string expectedUri) {
        var digitalLink = elementString.ToGs1DigitalLink(uriStem: "https://g.be");

        Assert.Equal(expectedUri, digitalLink.Value);
    }

    [Theory]
    [InlineData(DigitalLinkForm.Uncompressed, false)]
    [InlineData(DigitalLinkForm.PartiallyCompressed, false)]
    [InlineData(DigitalLinkForm.PartiallyCompressed, true)]
    [InlineData(DigitalLinkForm.Compressed, false)]
    [InlineData(DigitalLinkForm.Compressed, true)]
    public void ConversionRoundTripPreservesAllAis(DigitalLinkForm form, bool useOptimisations) {
        Dictionary<string, string>[] examples = [
            new() { ["00"] = "195201234567891232", ["02"] = "09520123456788", ["37"] = "25", ["10"] = "ABC123" },
            new() { ["01"] = "09520123456788", ["8004"] = "9520614141234567" },
            new() { ["01"] = "09520123456788", ["10"] = "ABC123", ["8004"] = "9520614141234567" },
            new() { ["8004"] = "9520614141234567", ["01"] = "09520123456788" }
        ];

        foreach (var expected in examples) {
            var digitalLink = expected.ToGs1DigitalLink(uriStem: "https://g.be", digitalLinkForm: form, useOptimisations: useOptimisations);
            if (form != DigitalLinkForm.Compressed) {
                var primary = expected.First();
                Assert.StartsWith($"https://g.be/{primary.Key}/{primary.Value}", digitalLink.Value);
                Assert.StartsWith($"({primary.Key}){primary.Value}", digitalLink.ToGs1ElementString(brackets: true).Value);
            }

            var actual = digitalLink.ToGs1DigitalLinkData().Gs1AIs;
            var bracketed = digitalLink.ToGs1ElementString(brackets: true);
            var bracketedData = bracketed.ToGs1DigitalLinkData().Gs1AIs;
            var unbracketed = digitalLink.ToGs1ElementString();
            var unbracketedData = unbracketed.ToGs1DigitalLinkData().Gs1AIs;

            Assert.Equal(expected.Count, actual.Count);
            Assert.Equal(expected.Count, bracketedData.Count);
            Assert.Equal(expected.Count, unbracketedData.Count);
            foreach (var ai in expected) {
                Assert.Equal(ai.Value, actual[ai.Key]);
                Assert.Equal(ai.Value, bracketedData[ai.Key]);
                Assert.Equal(ai.Value, unbracketedData[ai.Key]);
            }
        }
    }

    [Theory]
    [InlineData("(00)195201234567891232(02)09520123456788(37)25(10)ABC123", "https://g.be/sscc/195201234567891232?02=09520123456788&37=25&10=ABC123")]
    [InlineData("(01)09520123456788(8004)9520614141234567", "https://g.be/gtin/09520123456788?8004=9520614141234567")]
    public void LegacyShortNamesPreserveAisOutsidePrimaryPath(string elementString, string expectedUri) {
#pragma warning disable CS0618
        var digitalLink = elementString.ToGs1DigitalLinkWithShortNames(uriStem: "https://g.be");
#pragma warning restore CS0618

        Assert.Equal(expectedUri, digitalLink.Value);
    }
}
