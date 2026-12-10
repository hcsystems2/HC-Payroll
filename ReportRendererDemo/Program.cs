using System;
using System.Data;
using System.IO;
using ReportRenderer.Models;
using ReportRenderer.Rendering;

namespace ReportRendererDemo;

public class Program
{
    public static void Main(string[] args)
    {
        if (args.Length > 0 && args[0] == "--batch")
        {
            BatchVerify.Run(
                @"C:\Users\Home Cartel\Downloads\MainSystem\Decompiled Payroll App",
                @"C:\Users\Home Cartel\Downloads\MainSystem\Decompiled Payroll App\ReportRendererDemo\batch-output");
            return;
        }

        string layoutPath = @"C:\Users\Home Cartel\Downloads\MainSystem\Decompiled Payroll App\Payroll_App.crpIncomeTaxAnnual1Right.layout.json";
        string outPath = "crpIncomeTaxAnnual1Right.pdf";

        var layout = LayoutLoader.Load(layoutPath);
        var data = BuildSampleData();

        var engine = new ReportRenderEngine(layout, data);
        var pdf = engine.Render();
        pdf.Save(outPath);

        Console.WriteLine($"Rendered -> {Path.GetFullPath(outPath)}");
    }

    private static DataSet BuildSampleData()
    {
        var ds = new DataSet();

        var employee = new DataTable("Employee");
        employee.Columns.Add("code", typeof(double));
        employee.Columns.Add("last_name", typeof(string));
        employee.Columns.Add("first_name", typeof(string));
        employee.Columns.Add("middle_name", typeof(string));
        employee.Columns.Add("suffix", typeof(string));
        employee.Rows.Add(1.0, "Dela Cruz", "Juan", "Santos", "");
        employee.Rows.Add(2.0, "Reyes", "Maria", "Garcia", "");

        var rpAlphalist = new DataTable("RPAlphalist71");
        string[] cols =
        {
            "employee_code", "PVNT13THMonth", "PVNTDeMinimis", "PVNTContribution", "PVNTOtherForm",
            "PVTBasicSalary", "PVT13THMonth", "PVTOtherForm", "PTax_Withheld",
            "NT13THMonth", "NTDeMinimis", "NTContribution", "NTOtherForm",
            "TBasicSalary", "T13THMonth", "TOtherForm", "Tax_Due", "Tax_Withheld"
        };
        foreach (var c in cols) rpAlphalist.Columns.Add(c, typeof(double));

        rpAlphalist.Rows.Add(1.0,
            5000.0, 1000.0, 2000.0, 0.0,
            120000.0, 10000.0, 0.0, 8000.0,
            4166.67, 500.0, 1200.0, 0.0,
            180000.0, 15000.0, 0.0, 18000.0, 10000.0);

        rpAlphalist.Rows.Add(2.0,
            0.0, 0.0, 0.0, 0.0,
            0.0, 0.0, 0.0, 0.0,
            4166.67, 500.0, 1200.0, 0.0,
            150000.0, 12500.0, 0.0, 12000.0, 9000.0);

        ds.Tables.Add(employee);
        ds.Tables.Add(rpAlphalist);
        return ds;
    }
}
