using System.Collections.Generic;
using Newtonsoft.Json;

namespace ReportRenderer.Models;

public class ReportLayout
{
    public string SourceFile { get; set; }
    public List<TableRef> Tables { get; set; } = new();
    public List<FormulaDef> Formulas { get; set; } = new();
    public List<ParameterDef> Parameters { get; set; } = new();
    public string RecordSelectionFormula { get; set; }
    public List<GroupDef> Groups { get; set; } = new();
    public List<ReportSection> Sections { get; set; } = new();
}

public class TableRef
{
    public string Name { get; set; }
    public string Location { get; set; }
}

public class FormulaDef
{
    public string Name { get; set; }
    public string Text { get; set; }
}

public class ParameterDef
{
    public string Name { get; set; }
    public string Text { get; set; }
}

public class GroupDef
{
    public string ConditionField { get; set; }
}

public class ReportSection
{
    public string Name { get; set; }
    public string Kind { get; set; }

    [JsonProperty("height")]
    public string HeightRaw { get; set; }

    [JsonIgnore]
    public double Height => ParseNum(HeightRaw);

    public List<ReportObject> Objects { get; set; } = new();

    internal static double ParseNum(string s) =>
        double.TryParse(s, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var v) ? v : 0;
}

public class ReportObject
{
    public string Name { get; set; }
    public string Kind { get; set; }

    [JsonProperty("left")]
    public string LeftRaw { get; set; }
    [JsonProperty("top")]
    public string TopRaw { get; set; }
    [JsonProperty("width")]
    public string WidthRaw { get; set; }
    [JsonProperty("height")]
    public string HeightRaw { get; set; }

    [JsonIgnore] public double Left => ReportSection.ParseNum(LeftRaw);
    [JsonIgnore] public double Top => ReportSection.ParseNum(TopRaw);
    [JsonIgnore] public double Width => ReportSection.ParseNum(WidthRaw);
    [JsonIgnore] public double Height => ReportSection.ParseNum(HeightRaw);

    public string Text { get; set; }
    public string DataSource { get; set; }
    public string FieldName { get; set; }
}
