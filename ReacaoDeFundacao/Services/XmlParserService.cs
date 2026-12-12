using System.Globalization;
using System.Xml.Linq;
using ReacaoDeFundacao.Models;

namespace ReacaoDeFundacao.Services;

public class XmlParserService
{
    public List<ReactionData> ParseFile(string filePath)
    {
        var document = XDocument.Load(filePath);
        var reactions = new List<ReactionData>();

        foreach (var row in document.Descendants("summary_of_joint_support_reactions_for_all_load_cases"))
        {
            if (row.Element("joint_label") is not { } jointLabel) continue;

            var loadCase = (string?)row.Element("load_case") ?? "";
            reactions.Add(new ReactionData
            {
                LoadCase = loadCase,
                JointLabel = jointLabel.Value,
                LongForce = ReadForce(row, "long_force", jointLabel.Value, loadCase),
                TranForce = ReadForce(row, "tran_force", jointLabel.Value, loadCase),
                VertForce = ReadForce(row, "vert_force", jointLabel.Value, loadCase),
                DisplayText = $"{jointLabel.Value} - (Case: {loadCase})"
            });
        }

        return reactions;
    }

    private static double ReadForce(XElement row, string field, string jointLabel, string loadCase)
    {
        var text = ((string?)row.Element(field))?.Trim();
        if (text?.EndsWith("kN", StringComparison.Ordinal) == true)
            text = text[..^2].TrimEnd();

        if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var force)
            && double.IsFinite(force))
            return force;

        throw new InvalidDataException(
            $"Força inválida em '{field}', nó '{jointLabel}', hipótese '{loadCase}'. Informe um número em kN com ponto decimal.");
    }
}
