using System.IO;
using Newtonsoft.Json;

namespace ReportRenderer.Models;

public static class LayoutLoader
{
    public static ReportLayout Load(string path)
    {
        var json = File.ReadAllText(path);
        return JsonConvert.DeserializeObject<ReportLayout>(json);
    }
}
