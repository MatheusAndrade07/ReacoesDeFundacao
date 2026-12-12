using System.Xml.Linq;
using ReacaoDeFundacao.Models;
using ReacaoDeFundacao.Services;
using Xunit;

namespace ReacaoDeFundacao.Tests;

public sealed class XmlParserServiceTests
{
    [Fact]
    public void ReadsSignedForcesAndKeepsExplicitZero()
    {
        var reaction = Assert.Single(Parse(" -1.25 kN ", "2.5E+1", "0 kN"));

        Assert.Equal(-1.25, reaction.LongForce);
        Assert.Equal(25, reaction.TranForce);
        Assert.Equal(0, reaction.VertForce);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(" ")]
    [InlineData("ilegível")]
    [InlineData("1kN2")]
    [InlineData("1,25")]
    [InlineData("1E400")]
    [InlineData("NaN")]
    public void RejectsInvalidForceWithFieldNodeAndLoadCase(string? force)
    {
        var error = Assert.Throws<InvalidDataException>(() => Parse("0", force, "1"));

        Assert.Contains("tran_force", error.Message);
        Assert.Contains("AP-03", error.Message);
        Assert.Contains("Vento A", error.Message);
    }

    private static List<ReactionData> Parse(string longitudinal, string? transverse, string vertical)
    {
        var row = new XElement("summary_of_joint_support_reactions_for_all_load_cases",
            new XElement("joint_label", "AP-03"),
            new XElement("load_case", "Vento A"),
            new XElement("long_force", longitudinal),
            transverse is null ? null : new XElement("tran_force", transverse),
            new XElement("vert_force", vertical));
        var path = Path.GetTempFileName();
        try
        {
            new XDocument(new XElement("report", row)).Save(path);
            return new XmlParserService().ParseFile(path);
        }
        finally
        {
            File.Delete(path);
        }
    }
}
