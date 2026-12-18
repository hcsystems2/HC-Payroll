using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace Payroll_App;

[Serializable]
[DesignerCategory("code")]
[ToolboxItem(true)]
[XmlSchemaProvider("GetTypedDataSetSchema")]
[XmlRoot("DSReportAlphalist")]
[HelpKeyword("vs.data.DataSet")]
public class DSReportAlphalist : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void EmployeeRowChangeEventHandler(object sender, EmployeeRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void RPAlphalist71RowChangeEventHandler(object sender, RPAlphalist71RowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void EmployeeCalendarRowChangeEventHandler(object sender, EmployeeCalendarRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void RPAlphalist74RowChangeEventHandler(object sender, RPAlphalist74RowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void RPAlphalist75RowChangeEventHandler(object sender, RPAlphalist75RowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void RPAlphalist73RowChangeEventHandler(object sender, RPAlphalist73RowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void RPAlphalist1RowChangeEventHandler(object sender, RPAlphalist1RowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void RPAlphalist2RowChangeEventHandler(object sender, RPAlphalist2RowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class EmployeeDataTable : TypedTableBase<EmployeeRow>
	{
		private DataColumn columncode;

		private DataColumn columnlast_name;

		private DataColumn columnfirst_name;

		private DataColumn columnmiddle_name;

		private DataColumn columnsuffix;

		private DataColumn columnpagibig;

		private DataColumn columnphilhealth;

		private DataColumn columnsss;

		private DataColumn columntin;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn codeColumn => columncode;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn last_nameColumn => columnlast_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn first_nameColumn => columnfirst_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn middle_nameColumn => columnmiddle_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn suffixColumn => columnsuffix;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn pagibigColumn => columnpagibig;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn philhealthColumn => columnphilhealth;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn sssColumn => columnsss;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn tinColumn => columntin;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EmployeeRow this[int index] => (EmployeeRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EmployeeRowChangeEventHandler EmployeeRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EmployeeRowChangeEventHandler EmployeeRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EmployeeRowChangeEventHandler EmployeeRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EmployeeRowChangeEventHandler EmployeeRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EmployeeDataTable()
		{
			TableName = "Employee";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal EmployeeDataTable(DataTable table)
		{
			TableName = table.TableName;
			if (table.CaseSensitive != table.DataSet.CaseSensitive)
			{
				CaseSensitive = table.CaseSensitive;
			}
			if (Operators.CompareString(table.Locale.ToString(), table.DataSet.Locale.ToString(), TextCompare: false) != 0)
			{
				Locale = table.Locale;
			}
			if (Operators.CompareString(table.Namespace, table.DataSet.Namespace, TextCompare: false) != 0)
			{
				Namespace = table.Namespace;
			}
			Prefix = table.Prefix;
			MinimumCapacity = table.MinimumCapacity;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected EmployeeDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddEmployeeRow(EmployeeRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EmployeeRow AddEmployeeRow(double code, string last_name, string first_name, string middle_name, string suffix, string pagibig, string philhealth, string sss, string tin)
		{
			EmployeeRow employeeRow = (EmployeeRow)NewRow();
			object[] itemArray = new object[9] { code, last_name, first_name, middle_name, suffix, pagibig, philhealth, sss, tin };
			employeeRow.ItemArray = itemArray;
			Rows.Add(employeeRow);
			return employeeRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EmployeeRow FindBycode(double code)
		{
			return (EmployeeRow)Rows.Find(new object[1] { code });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataTable Clone()
		{
			EmployeeDataTable employeeDataTable = (EmployeeDataTable)base.Clone();
			employeeDataTable.InitVars();
			return employeeDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new EmployeeDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columncode = Columns["code"];
			columnlast_name = Columns["last_name"];
			columnfirst_name = Columns["first_name"];
			columnmiddle_name = Columns["middle_name"];
			columnsuffix = Columns["suffix"];
			columnpagibig = Columns["pagibig"];
			columnphilhealth = Columns["philhealth"];
			columnsss = Columns["sss"];
			columntin = Columns["tin"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columncode = new DataColumn("code", typeof(double), null, MappingType.Element);
			Columns.Add(columncode);
			columnlast_name = new DataColumn("last_name", typeof(string), null, MappingType.Element);
			Columns.Add(columnlast_name);
			columnfirst_name = new DataColumn("first_name", typeof(string), null, MappingType.Element);
			Columns.Add(columnfirst_name);
			columnmiddle_name = new DataColumn("middle_name", typeof(string), null, MappingType.Element);
			Columns.Add(columnmiddle_name);
			columnsuffix = new DataColumn("suffix", typeof(string), null, MappingType.Element);
			Columns.Add(columnsuffix);
			columnpagibig = new DataColumn("pagibig", typeof(string), null, MappingType.Element);
			Columns.Add(columnpagibig);
			columnphilhealth = new DataColumn("philhealth", typeof(string), null, MappingType.Element);
			Columns.Add(columnphilhealth);
			columnsss = new DataColumn("sss", typeof(string), null, MappingType.Element);
			Columns.Add(columnsss);
			columntin = new DataColumn("tin", typeof(string), null, MappingType.Element);
			Columns.Add(columntin);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columncode }, isPrimaryKey: true));
			columncode.AllowDBNull = false;
			columncode.Unique = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EmployeeRow NewEmployeeRow()
		{
			return (EmployeeRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new EmployeeRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(EmployeeRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (EmployeeRowChanged != null)
			{
				EmployeeRowChanged?.Invoke(this, new EmployeeRowChangeEvent((EmployeeRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (EmployeeRowChanging != null)
			{
				EmployeeRowChanging?.Invoke(this, new EmployeeRowChangeEvent((EmployeeRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (EmployeeRowDeleted != null)
			{
				EmployeeRowDeleted?.Invoke(this, new EmployeeRowChangeEvent((EmployeeRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (EmployeeRowDeleting != null)
			{
				EmployeeRowDeleting?.Invoke(this, new EmployeeRowChangeEvent((EmployeeRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveEmployeeRow(EmployeeRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportAlphalist dSReportAlphalist = new DSReportAlphalist();
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
			xmlSchemaAny.MinOccurs = 0m;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
			xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
			xmlSchemaAny2.MinOccurs = 1m;
			xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny2);
			XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
			xmlSchemaAttribute.Name = "namespace";
			xmlSchemaAttribute.FixedValue = dSReportAlphalist.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "EmployeeDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportAlphalist.GetSchemaSerializable();
			if (xs.Contains(schemaSerializable.TargetNamespace))
			{
				MemoryStream memoryStream = new MemoryStream();
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					schemaSerializable.Write(memoryStream);
					IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
					while (enumerator.MoveNext())
					{
						XmlSchema xmlSchema = (XmlSchema)enumerator.Current;
						memoryStream2.SetLength(0L);
						xmlSchema.Write(memoryStream2);
						if (memoryStream.Length == memoryStream2.Length)
						{
							memoryStream.Position = 0L;
							memoryStream2.Position = 0L;
							while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
							{
							}
							if (memoryStream.Position == memoryStream.Length)
							{
								return xmlSchemaComplexType;
							}
						}
					}
				}
				finally
				{
					memoryStream?.Close();
					memoryStream2?.Close();
				}
			}
			xs.Add(schemaSerializable);
			return xmlSchemaComplexType;
		}
	}

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class RPAlphalist71DataTable : TypedTableBase<RPAlphalist71Row>
	{
		private DataColumn columnemployee_code;

		private DataColumn columnNT13THMonth;

		private DataColumn columnNTDeMinimis;

		private DataColumn columnNTContribution;

		private DataColumn columnNTOtherForm;

		private DataColumn columnTBasicSalary;

		private DataColumn columnT13THMonth;

		private DataColumn columnTOtherForm;

		private DataColumn columnTax_Due;

		private DataColumn columnTax_Withheld;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NT13THMonthColumn => columnNT13THMonth;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NTDeMinimisColumn => columnNTDeMinimis;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NTContributionColumn => columnNTContribution;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NTOtherFormColumn => columnNTOtherForm;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TBasicSalaryColumn => columnTBasicSalary;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn T13THMonthColumn => columnT13THMonth;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TOtherFormColumn => columnTOtherForm;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Tax_DueColumn => columnTax_Due;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Tax_WithheldColumn => columnTax_Withheld;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist71Row this[int index] => (RPAlphalist71Row)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RPAlphalist71RowChangeEventHandler RPAlphalist71RowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RPAlphalist71RowChangeEventHandler RPAlphalist71RowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RPAlphalist71RowChangeEventHandler RPAlphalist71RowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RPAlphalist71RowChangeEventHandler RPAlphalist71RowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist71DataTable()
		{
			TableName = "RPAlphalist71";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal RPAlphalist71DataTable(DataTable table)
		{
			TableName = table.TableName;
			if (table.CaseSensitive != table.DataSet.CaseSensitive)
			{
				CaseSensitive = table.CaseSensitive;
			}
			if (Operators.CompareString(table.Locale.ToString(), table.DataSet.Locale.ToString(), TextCompare: false) != 0)
			{
				Locale = table.Locale;
			}
			if (Operators.CompareString(table.Namespace, table.DataSet.Namespace, TextCompare: false) != 0)
			{
				Namespace = table.Namespace;
			}
			Prefix = table.Prefix;
			MinimumCapacity = table.MinimumCapacity;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected RPAlphalist71DataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddRPAlphalist71Row(RPAlphalist71Row row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist71Row AddRPAlphalist71Row(long employee_code, double NT13THMonth, double NTDeMinimis, double NTContribution, double NTOtherForm, double TBasicSalary, double T13THMonth, double TOtherForm, double Tax_Due, double Tax_Withheld)
		{
			RPAlphalist71Row rPAlphalist71Row = (RPAlphalist71Row)NewRow();
			object[] itemArray = new object[10] { employee_code, NT13THMonth, NTDeMinimis, NTContribution, NTOtherForm, TBasicSalary, T13THMonth, TOtherForm, Tax_Due, Tax_Withheld };
			rPAlphalist71Row.ItemArray = itemArray;
			Rows.Add(rPAlphalist71Row);
			return rPAlphalist71Row;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataTable Clone()
		{
			RPAlphalist71DataTable rPAlphalist71DataTable = (RPAlphalist71DataTable)base.Clone();
			rPAlphalist71DataTable.InitVars();
			return rPAlphalist71DataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new RPAlphalist71DataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnemployee_code = Columns["employee_code"];
			columnNT13THMonth = Columns["NT13THMonth"];
			columnNTDeMinimis = Columns["NTDeMinimis"];
			columnNTContribution = Columns["NTContribution"];
			columnNTOtherForm = Columns["NTOtherForm"];
			columnTBasicSalary = Columns["TBasicSalary"];
			columnT13THMonth = Columns["T13THMonth"];
			columnTOtherForm = Columns["TOtherForm"];
			columnTax_Due = Columns["Tax_Due"];
			columnTax_Withheld = Columns["Tax_Withheld"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnemployee_code = new DataColumn("employee_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columnNT13THMonth = new DataColumn("NT13THMonth", typeof(double), null, MappingType.Element);
			Columns.Add(columnNT13THMonth);
			columnNTDeMinimis = new DataColumn("NTDeMinimis", typeof(double), null, MappingType.Element);
			Columns.Add(columnNTDeMinimis);
			columnNTContribution = new DataColumn("NTContribution", typeof(double), null, MappingType.Element);
			Columns.Add(columnNTContribution);
			columnNTOtherForm = new DataColumn("NTOtherForm", typeof(double), null, MappingType.Element);
			Columns.Add(columnNTOtherForm);
			columnTBasicSalary = new DataColumn("TBasicSalary", typeof(double), null, MappingType.Element);
			Columns.Add(columnTBasicSalary);
			columnT13THMonth = new DataColumn("T13THMonth", typeof(double), null, MappingType.Element);
			Columns.Add(columnT13THMonth);
			columnTOtherForm = new DataColumn("TOtherForm", typeof(double), null, MappingType.Element);
			Columns.Add(columnTOtherForm);
			columnTax_Due = new DataColumn("Tax_Due", typeof(double), null, MappingType.Element);
			Columns.Add(columnTax_Due);
			columnTax_Withheld = new DataColumn("Tax_Withheld", typeof(double), null, MappingType.Element);
			Columns.Add(columnTax_Withheld);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist71Row NewRPAlphalist71Row()
		{
			return (RPAlphalist71Row)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new RPAlphalist71Row(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(RPAlphalist71Row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (RPAlphalist71RowChanged != null)
			{
				RPAlphalist71RowChanged?.Invoke(this, new RPAlphalist71RowChangeEvent((RPAlphalist71Row)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (RPAlphalist71RowChanging != null)
			{
				RPAlphalist71RowChanging?.Invoke(this, new RPAlphalist71RowChangeEvent((RPAlphalist71Row)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (RPAlphalist71RowDeleted != null)
			{
				RPAlphalist71RowDeleted?.Invoke(this, new RPAlphalist71RowChangeEvent((RPAlphalist71Row)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (RPAlphalist71RowDeleting != null)
			{
				RPAlphalist71RowDeleting?.Invoke(this, new RPAlphalist71RowChangeEvent((RPAlphalist71Row)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveRPAlphalist71Row(RPAlphalist71Row row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportAlphalist dSReportAlphalist = new DSReportAlphalist();
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
			xmlSchemaAny.MinOccurs = 0m;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
			xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
			xmlSchemaAny2.MinOccurs = 1m;
			xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny2);
			XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
			xmlSchemaAttribute.Name = "namespace";
			xmlSchemaAttribute.FixedValue = dSReportAlphalist.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "RPAlphalist71DataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportAlphalist.GetSchemaSerializable();
			if (xs.Contains(schemaSerializable.TargetNamespace))
			{
				MemoryStream memoryStream = new MemoryStream();
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					schemaSerializable.Write(memoryStream);
					IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
					while (enumerator.MoveNext())
					{
						XmlSchema xmlSchema = (XmlSchema)enumerator.Current;
						memoryStream2.SetLength(0L);
						xmlSchema.Write(memoryStream2);
						if (memoryStream.Length == memoryStream2.Length)
						{
							memoryStream.Position = 0L;
							memoryStream2.Position = 0L;
							while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
							{
							}
							if (memoryStream.Position == memoryStream.Length)
							{
								return xmlSchemaComplexType;
							}
						}
					}
				}
				finally
				{
					memoryStream?.Close();
					memoryStream2?.Close();
				}
			}
			xs.Add(schemaSerializable);
			return xmlSchemaComplexType;
		}
	}

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class EmployeeCalendarDataTable : TypedTableBase<EmployeeCalendarRow>
	{
		private DataColumn columncode;

		private DataColumn columnfrom_date;

		private DataColumn columnto_date;

		private DataColumn columnlast_name;

		private DataColumn columnfirst_name;

		private DataColumn columnmiddle_name;

		private DataColumn columnsuffix;

		private DataColumn columneemr;

		private DataColumn columnsalary;

		private DataColumn columnsalary_type;

		private DataColumn columnmwe;

		private DataColumn columnregion;

		private DataColumn columnnationality;

		private DataColumn columnreason_separation;

		private DataColumn columnemployment_status;

		private DataColumn columnseparated;

		private DataColumn columnprevious_employment;

		private DataColumn columnref_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn codeColumn => columncode;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn from_dateColumn => columnfrom_date;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn to_dateColumn => columnto_date;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn last_nameColumn => columnlast_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn first_nameColumn => columnfirst_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn middle_nameColumn => columnmiddle_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn suffixColumn => columnsuffix;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn eemrColumn => columneemr;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn salaryColumn => columnsalary;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn salary_typeColumn => columnsalary_type;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn mweColumn => columnmwe;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn regionColumn => columnregion;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn nationalityColumn => columnnationality;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn reason_separationColumn => columnreason_separation;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn employment_statusColumn => columnemployment_status;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn separatedColumn => columnseparated;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn previous_employmentColumn => columnprevious_employment;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ref_codeColumn => columnref_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EmployeeCalendarRow this[int index] => (EmployeeCalendarRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EmployeeCalendarRowChangeEventHandler EmployeeCalendarRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EmployeeCalendarRowChangeEventHandler EmployeeCalendarRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EmployeeCalendarRowChangeEventHandler EmployeeCalendarRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event EmployeeCalendarRowChangeEventHandler EmployeeCalendarRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EmployeeCalendarDataTable()
		{
			TableName = "EmployeeCalendar";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal EmployeeCalendarDataTable(DataTable table)
		{
			TableName = table.TableName;
			if (table.CaseSensitive != table.DataSet.CaseSensitive)
			{
				CaseSensitive = table.CaseSensitive;
			}
			if (Operators.CompareString(table.Locale.ToString(), table.DataSet.Locale.ToString(), TextCompare: false) != 0)
			{
				Locale = table.Locale;
			}
			if (Operators.CompareString(table.Namespace, table.DataSet.Namespace, TextCompare: false) != 0)
			{
				Namespace = table.Namespace;
			}
			Prefix = table.Prefix;
			MinimumCapacity = table.MinimumCapacity;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected EmployeeCalendarDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddEmployeeCalendarRow(EmployeeCalendarRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EmployeeCalendarRow AddEmployeeCalendarRow(double code, DateTime from_date, DateTime to_date, string last_name, string first_name, string middle_name, string suffix, decimal eemr, decimal salary, string salary_type, string mwe, string _region, string nationality, string reason_separation, string employment_status, string separated, string previous_employment, long ref_code)
		{
			EmployeeCalendarRow employeeCalendarRow = (EmployeeCalendarRow)NewRow();
			object[] itemArray = new object[18]
			{
				code, from_date, to_date, last_name, first_name, middle_name, suffix, eemr, salary, salary_type,
				mwe, _region, nationality, reason_separation, employment_status, separated, previous_employment, ref_code
			};
			employeeCalendarRow.ItemArray = itemArray;
			Rows.Add(employeeCalendarRow);
			return employeeCalendarRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EmployeeCalendarRow FindBycode(double code)
		{
			return (EmployeeCalendarRow)Rows.Find(new object[1] { code });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataTable Clone()
		{
			EmployeeCalendarDataTable employeeCalendarDataTable = (EmployeeCalendarDataTable)base.Clone();
			employeeCalendarDataTable.InitVars();
			return employeeCalendarDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new EmployeeCalendarDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columncode = Columns["code"];
			columnfrom_date = Columns["from_date"];
			columnto_date = Columns["to_date"];
			columnlast_name = Columns["last_name"];
			columnfirst_name = Columns["first_name"];
			columnmiddle_name = Columns["middle_name"];
			columnsuffix = Columns["suffix"];
			columneemr = Columns["eemr"];
			columnsalary = Columns["salary"];
			columnsalary_type = Columns["salary_type"];
			columnmwe = Columns["mwe"];
			columnregion = Columns["region"];
			columnnationality = Columns["nationality"];
			columnreason_separation = Columns["reason_separation"];
			columnemployment_status = Columns["employment_status"];
			columnseparated = Columns["separated"];
			columnprevious_employment = Columns["previous_employment"];
			columnref_code = Columns["ref_code"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columncode = new DataColumn("code", typeof(double), null, MappingType.Element);
			Columns.Add(columncode);
			columnfrom_date = new DataColumn("from_date", typeof(DateTime), null, MappingType.Element);
			Columns.Add(columnfrom_date);
			columnto_date = new DataColumn("to_date", typeof(DateTime), null, MappingType.Element);
			Columns.Add(columnto_date);
			columnlast_name = new DataColumn("last_name", typeof(string), null, MappingType.Element);
			Columns.Add(columnlast_name);
			columnfirst_name = new DataColumn("first_name", typeof(string), null, MappingType.Element);
			Columns.Add(columnfirst_name);
			columnmiddle_name = new DataColumn("middle_name", typeof(string), null, MappingType.Element);
			Columns.Add(columnmiddle_name);
			columnsuffix = new DataColumn("suffix", typeof(string), null, MappingType.Element);
			Columns.Add(columnsuffix);
			columneemr = new DataColumn("eemr", typeof(decimal), null, MappingType.Element);
			Columns.Add(columneemr);
			columnsalary = new DataColumn("salary", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnsalary);
			columnsalary_type = new DataColumn("salary_type", typeof(string), null, MappingType.Element);
			Columns.Add(columnsalary_type);
			columnmwe = new DataColumn("mwe", typeof(string), null, MappingType.Element);
			Columns.Add(columnmwe);
			columnregion = new DataColumn("region", typeof(string), null, MappingType.Element);
			columnregion.ExtendedProperties.Add("Generator_ColumnPropNameInTable", "regionColumn");
			columnregion.ExtendedProperties.Add("Generator_ColumnVarNameInTable", "columnregion");
			columnregion.ExtendedProperties.Add("Generator_UserColumnName", "region");
			Columns.Add(columnregion);
			columnnationality = new DataColumn("nationality", typeof(string), null, MappingType.Element);
			Columns.Add(columnnationality);
			columnreason_separation = new DataColumn("reason_separation", typeof(string), null, MappingType.Element);
			Columns.Add(columnreason_separation);
			columnemployment_status = new DataColumn("employment_status", typeof(string), null, MappingType.Element);
			Columns.Add(columnemployment_status);
			columnseparated = new DataColumn("separated", typeof(string), null, MappingType.Element);
			Columns.Add(columnseparated);
			columnprevious_employment = new DataColumn("previous_employment", typeof(string), null, MappingType.Element);
			Columns.Add(columnprevious_employment);
			columnref_code = new DataColumn("ref_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnref_code);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columncode }, isPrimaryKey: true));
			columncode.AllowDBNull = false;
			columncode.Unique = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EmployeeCalendarRow NewEmployeeCalendarRow()
		{
			return (EmployeeCalendarRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new EmployeeCalendarRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(EmployeeCalendarRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (EmployeeCalendarRowChanged != null)
			{
				EmployeeCalendarRowChanged?.Invoke(this, new EmployeeCalendarRowChangeEvent((EmployeeCalendarRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (EmployeeCalendarRowChanging != null)
			{
				EmployeeCalendarRowChanging?.Invoke(this, new EmployeeCalendarRowChangeEvent((EmployeeCalendarRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (EmployeeCalendarRowDeleted != null)
			{
				EmployeeCalendarRowDeleted?.Invoke(this, new EmployeeCalendarRowChangeEvent((EmployeeCalendarRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (EmployeeCalendarRowDeleting != null)
			{
				EmployeeCalendarRowDeleting?.Invoke(this, new EmployeeCalendarRowChangeEvent((EmployeeCalendarRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveEmployeeCalendarRow(EmployeeCalendarRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportAlphalist dSReportAlphalist = new DSReportAlphalist();
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
			xmlSchemaAny.MinOccurs = 0m;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
			xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
			xmlSchemaAny2.MinOccurs = 1m;
			xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny2);
			XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
			xmlSchemaAttribute.Name = "namespace";
			xmlSchemaAttribute.FixedValue = dSReportAlphalist.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "EmployeeCalendarDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportAlphalist.GetSchemaSerializable();
			if (xs.Contains(schemaSerializable.TargetNamespace))
			{
				MemoryStream memoryStream = new MemoryStream();
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					schemaSerializable.Write(memoryStream);
					IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
					while (enumerator.MoveNext())
					{
						XmlSchema xmlSchema = (XmlSchema)enumerator.Current;
						memoryStream2.SetLength(0L);
						xmlSchema.Write(memoryStream2);
						if (memoryStream.Length == memoryStream2.Length)
						{
							memoryStream.Position = 0L;
							memoryStream2.Position = 0L;
							while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
							{
							}
							if (memoryStream.Position == memoryStream.Length)
							{
								return xmlSchemaComplexType;
							}
						}
					}
				}
				finally
				{
					memoryStream?.Close();
					memoryStream2?.Close();
				}
			}
			xs.Add(schemaSerializable);
			return xmlSchemaComplexType;
		}
	}

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class RPAlphalist74DataTable : TypedTableBase<RPAlphalist74Row>
	{
		private DataColumn columnemployee_code;

		private DataColumn columnPVNT13THMonth;

		private DataColumn columnPVNTDeMinimis;

		private DataColumn columnPVNTContribution;

		private DataColumn columnPVNTOtherForm;

		private DataColumn columnPVTBasicSalary;

		private DataColumn columnPVT13THMonth;

		private DataColumn columnPVTOtherForm;

		private DataColumn columnPTax_Withheld;

		private DataColumn columnNT13THMonth;

		private DataColumn columnNTDeMinimis;

		private DataColumn columnNTContribution;

		private DataColumn columnNTOtherForm;

		private DataColumn columnTBasicSalary;

		private DataColumn columnT13THMonth;

		private DataColumn columnTOtherForm;

		private DataColumn columnTax_Due;

		private DataColumn columnTax_Withheld;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVNT13THMonthColumn => columnPVNT13THMonth;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVNTDeMinimisColumn => columnPVNTDeMinimis;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVNTContributionColumn => columnPVNTContribution;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVNTOtherFormColumn => columnPVNTOtherForm;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVTBasicSalaryColumn => columnPVTBasicSalary;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVT13THMonthColumn => columnPVT13THMonth;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVTOtherFormColumn => columnPVTOtherForm;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PTax_WithheldColumn => columnPTax_Withheld;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NT13THMonthColumn => columnNT13THMonth;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NTDeMinimisColumn => columnNTDeMinimis;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NTContributionColumn => columnNTContribution;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NTOtherFormColumn => columnNTOtherForm;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TBasicSalaryColumn => columnTBasicSalary;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn T13THMonthColumn => columnT13THMonth;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TOtherFormColumn => columnTOtherForm;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Tax_DueColumn => columnTax_Due;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Tax_WithheldColumn => columnTax_Withheld;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist74Row this[int index] => (RPAlphalist74Row)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RPAlphalist74RowChangeEventHandler RPAlphalist74RowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RPAlphalist74RowChangeEventHandler RPAlphalist74RowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RPAlphalist74RowChangeEventHandler RPAlphalist74RowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RPAlphalist74RowChangeEventHandler RPAlphalist74RowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist74DataTable()
		{
			TableName = "RPAlphalist74";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal RPAlphalist74DataTable(DataTable table)
		{
			TableName = table.TableName;
			if (table.CaseSensitive != table.DataSet.CaseSensitive)
			{
				CaseSensitive = table.CaseSensitive;
			}
			if (Operators.CompareString(table.Locale.ToString(), table.DataSet.Locale.ToString(), TextCompare: false) != 0)
			{
				Locale = table.Locale;
			}
			if (Operators.CompareString(table.Namespace, table.DataSet.Namespace, TextCompare: false) != 0)
			{
				Namespace = table.Namespace;
			}
			Prefix = table.Prefix;
			MinimumCapacity = table.MinimumCapacity;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected RPAlphalist74DataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddRPAlphalist74Row(RPAlphalist74Row row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist74Row AddRPAlphalist74Row(long employee_code, double PVNT13THMonth, double PVNTDeMinimis, double PVNTContribution, double PVNTOtherForm, double PVTBasicSalary, double PVT13THMonth, double PVTOtherForm, double PTax_Withheld, double NT13THMonth, double NTDeMinimis, double NTContribution, double NTOtherForm, double TBasicSalary, double T13THMonth, double TOtherForm, double Tax_Due, double Tax_Withheld)
		{
			RPAlphalist74Row rPAlphalist74Row = (RPAlphalist74Row)NewRow();
			object[] itemArray = new object[18]
			{
				employee_code, PVNT13THMonth, PVNTDeMinimis, PVNTContribution, PVNTOtherForm, PVTBasicSalary, PVT13THMonth, PVTOtherForm, PTax_Withheld, NT13THMonth,
				NTDeMinimis, NTContribution, NTOtherForm, TBasicSalary, T13THMonth, TOtherForm, Tax_Due, Tax_Withheld
			};
			rPAlphalist74Row.ItemArray = itemArray;
			Rows.Add(rPAlphalist74Row);
			return rPAlphalist74Row;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataTable Clone()
		{
			RPAlphalist74DataTable rPAlphalist74DataTable = (RPAlphalist74DataTable)base.Clone();
			rPAlphalist74DataTable.InitVars();
			return rPAlphalist74DataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new RPAlphalist74DataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnemployee_code = Columns["employee_code"];
			columnPVNT13THMonth = Columns["PVNT13THMonth"];
			columnPVNTDeMinimis = Columns["PVNTDeMinimis"];
			columnPVNTContribution = Columns["PVNTContribution"];
			columnPVNTOtherForm = Columns["PVNTOtherForm"];
			columnPVTBasicSalary = Columns["PVTBasicSalary"];
			columnPVT13THMonth = Columns["PVT13THMonth"];
			columnPVTOtherForm = Columns["PVTOtherForm"];
			columnPTax_Withheld = Columns["PTax_Withheld"];
			columnNT13THMonth = Columns["NT13THMonth"];
			columnNTDeMinimis = Columns["NTDeMinimis"];
			columnNTContribution = Columns["NTContribution"];
			columnNTOtherForm = Columns["NTOtherForm"];
			columnTBasicSalary = Columns["TBasicSalary"];
			columnT13THMonth = Columns["T13THMonth"];
			columnTOtherForm = Columns["TOtherForm"];
			columnTax_Due = Columns["Tax_Due"];
			columnTax_Withheld = Columns["Tax_Withheld"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnemployee_code = new DataColumn("employee_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columnPVNT13THMonth = new DataColumn("PVNT13THMonth", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVNT13THMonth);
			columnPVNTDeMinimis = new DataColumn("PVNTDeMinimis", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVNTDeMinimis);
			columnPVNTContribution = new DataColumn("PVNTContribution", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVNTContribution);
			columnPVNTOtherForm = new DataColumn("PVNTOtherForm", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVNTOtherForm);
			columnPVTBasicSalary = new DataColumn("PVTBasicSalary", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVTBasicSalary);
			columnPVT13THMonth = new DataColumn("PVT13THMonth", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVT13THMonth);
			columnPVTOtherForm = new DataColumn("PVTOtherForm", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVTOtherForm);
			columnPTax_Withheld = new DataColumn("PTax_Withheld", typeof(double), null, MappingType.Element);
			Columns.Add(columnPTax_Withheld);
			columnNT13THMonth = new DataColumn("NT13THMonth", typeof(double), null, MappingType.Element);
			Columns.Add(columnNT13THMonth);
			columnNTDeMinimis = new DataColumn("NTDeMinimis", typeof(double), null, MappingType.Element);
			Columns.Add(columnNTDeMinimis);
			columnNTContribution = new DataColumn("NTContribution", typeof(double), null, MappingType.Element);
			Columns.Add(columnNTContribution);
			columnNTOtherForm = new DataColumn("NTOtherForm", typeof(double), null, MappingType.Element);
			Columns.Add(columnNTOtherForm);
			columnTBasicSalary = new DataColumn("TBasicSalary", typeof(double), null, MappingType.Element);
			Columns.Add(columnTBasicSalary);
			columnT13THMonth = new DataColumn("T13THMonth", typeof(double), null, MappingType.Element);
			Columns.Add(columnT13THMonth);
			columnTOtherForm = new DataColumn("TOtherForm", typeof(double), null, MappingType.Element);
			Columns.Add(columnTOtherForm);
			columnTax_Due = new DataColumn("Tax_Due", typeof(double), null, MappingType.Element);
			Columns.Add(columnTax_Due);
			columnTax_Withheld = new DataColumn("Tax_Withheld", typeof(double), null, MappingType.Element);
			Columns.Add(columnTax_Withheld);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist74Row NewRPAlphalist74Row()
		{
			return (RPAlphalist74Row)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new RPAlphalist74Row(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(RPAlphalist74Row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (RPAlphalist74RowChanged != null)
			{
				RPAlphalist74RowChanged?.Invoke(this, new RPAlphalist74RowChangeEvent((RPAlphalist74Row)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (RPAlphalist74RowChanging != null)
			{
				RPAlphalist74RowChanging?.Invoke(this, new RPAlphalist74RowChangeEvent((RPAlphalist74Row)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (RPAlphalist74RowDeleted != null)
			{
				RPAlphalist74RowDeleted?.Invoke(this, new RPAlphalist74RowChangeEvent((RPAlphalist74Row)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (RPAlphalist74RowDeleting != null)
			{
				RPAlphalist74RowDeleting?.Invoke(this, new RPAlphalist74RowChangeEvent((RPAlphalist74Row)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveRPAlphalist74Row(RPAlphalist74Row row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportAlphalist dSReportAlphalist = new DSReportAlphalist();
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
			xmlSchemaAny.MinOccurs = 0m;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
			xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
			xmlSchemaAny2.MinOccurs = 1m;
			xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny2);
			XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
			xmlSchemaAttribute.Name = "namespace";
			xmlSchemaAttribute.FixedValue = dSReportAlphalist.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "RPAlphalist74DataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportAlphalist.GetSchemaSerializable();
			if (xs.Contains(schemaSerializable.TargetNamespace))
			{
				MemoryStream memoryStream = new MemoryStream();
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					schemaSerializable.Write(memoryStream);
					IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
					while (enumerator.MoveNext())
					{
						XmlSchema xmlSchema = (XmlSchema)enumerator.Current;
						memoryStream2.SetLength(0L);
						xmlSchema.Write(memoryStream2);
						if (memoryStream.Length == memoryStream2.Length)
						{
							memoryStream.Position = 0L;
							memoryStream2.Position = 0L;
							while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
							{
							}
							if (memoryStream.Position == memoryStream.Length)
							{
								return xmlSchemaComplexType;
							}
						}
					}
				}
				finally
				{
					memoryStream?.Close();
					memoryStream2?.Close();
				}
			}
			xs.Add(schemaSerializable);
			return xmlSchemaComplexType;
		}
	}

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class RPAlphalist75DataTable : TypedTableBase<RPAlphalist75Row>
	{
		private DataColumn columnemployee_code;

		private DataColumn columnPVNTBasic;

		private DataColumn columnPVNTHoliday;

		private DataColumn columnPVNTOvertime;

		private DataColumn columnPVNTND;

		private DataColumn columnPVNTHazard;

		private DataColumn columnPVNT13THMonth;

		private DataColumn columnPVNTDeMinimis;

		private DataColumn columnPVNTContribution;

		private DataColumn columnPVNTOtherForm;

		private DataColumn columnPVT13THMonth;

		private DataColumn columnPVTOtherForm;

		private DataColumn columnBasicDay;

		private DataColumn columnBasicMonth;

		private DataColumn columnBasicYear;

		private DataColumn columnNTHoliday;

		private DataColumn columnNTOvertime;

		private DataColumn columnNTND;

		private DataColumn columnNTHazard;

		private DataColumn columnNT13THMonth;

		private DataColumn columnNTDeMinimis;

		private DataColumn columnNTContribution;

		private DataColumn columnNTOtherForm;

		private DataColumn columnT13THMonth;

		private DataColumn columnTOtherForm;

		private DataColumn columnTax_Due;

		private DataColumn columnPTax_Withheld;

		private DataColumn columnTax_Withheld;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVNTBasicColumn => columnPVNTBasic;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVNTHolidayColumn => columnPVNTHoliday;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVNTOvertimeColumn => columnPVNTOvertime;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVNTNDColumn => columnPVNTND;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVNTHazardColumn => columnPVNTHazard;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVNT13THMonthColumn => columnPVNT13THMonth;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVNTDeMinimisColumn => columnPVNTDeMinimis;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVNTContributionColumn => columnPVNTContribution;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVNTOtherFormColumn => columnPVNTOtherForm;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVT13THMonthColumn => columnPVT13THMonth;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVTOtherFormColumn => columnPVTOtherForm;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn BasicDayColumn => columnBasicDay;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn BasicMonthColumn => columnBasicMonth;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn BasicYearColumn => columnBasicYear;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NTHolidayColumn => columnNTHoliday;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NTOvertimeColumn => columnNTOvertime;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NTNDColumn => columnNTND;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NTHazardColumn => columnNTHazard;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NT13THMonthColumn => columnNT13THMonth;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NTDeMinimisColumn => columnNTDeMinimis;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NTContributionColumn => columnNTContribution;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NTOtherFormColumn => columnNTOtherForm;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn T13THMonthColumn => columnT13THMonth;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TOtherFormColumn => columnTOtherForm;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Tax_DueColumn => columnTax_Due;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PTax_WithheldColumn => columnPTax_Withheld;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Tax_WithheldColumn => columnTax_Withheld;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist75Row this[int index] => (RPAlphalist75Row)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RPAlphalist75RowChangeEventHandler RPAlphalist75RowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RPAlphalist75RowChangeEventHandler RPAlphalist75RowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RPAlphalist75RowChangeEventHandler RPAlphalist75RowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RPAlphalist75RowChangeEventHandler RPAlphalist75RowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist75DataTable()
		{
			TableName = "RPAlphalist75";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal RPAlphalist75DataTable(DataTable table)
		{
			TableName = table.TableName;
			if (table.CaseSensitive != table.DataSet.CaseSensitive)
			{
				CaseSensitive = table.CaseSensitive;
			}
			if (Operators.CompareString(table.Locale.ToString(), table.DataSet.Locale.ToString(), TextCompare: false) != 0)
			{
				Locale = table.Locale;
			}
			if (Operators.CompareString(table.Namespace, table.DataSet.Namespace, TextCompare: false) != 0)
			{
				Namespace = table.Namespace;
			}
			Prefix = table.Prefix;
			MinimumCapacity = table.MinimumCapacity;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected RPAlphalist75DataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddRPAlphalist75Row(RPAlphalist75Row row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist75Row AddRPAlphalist75Row(long employee_code, double PVNTBasic, double PVNTHoliday, double PVNTOvertime, double PVNTND, double PVNTHazard, double PVNT13THMonth, double PVNTDeMinimis, double PVNTContribution, double PVNTOtherForm, double PVT13THMonth, double PVTOtherForm, double BasicDay, double BasicMonth, double BasicYear, double NTHoliday, double NTOvertime, double NTND, double NTHazard, double NT13THMonth, double NTDeMinimis, double NTContribution, double NTOtherForm, double T13THMonth, double TOtherForm, double Tax_Due, double PTax_Withheld, double Tax_Withheld)
		{
			RPAlphalist75Row rPAlphalist75Row = (RPAlphalist75Row)NewRow();
			object[] itemArray = new object[28]
			{
				employee_code, PVNTBasic, PVNTHoliday, PVNTOvertime, PVNTND, PVNTHazard, PVNT13THMonth, PVNTDeMinimis, PVNTContribution, PVNTOtherForm,
				PVT13THMonth, PVTOtherForm, BasicDay, BasicMonth, BasicYear, NTHoliday, NTOvertime, NTND, NTHazard, NT13THMonth,
				NTDeMinimis, NTContribution, NTOtherForm, T13THMonth, TOtherForm, Tax_Due, PTax_Withheld, Tax_Withheld
			};
			rPAlphalist75Row.ItemArray = itemArray;
			Rows.Add(rPAlphalist75Row);
			return rPAlphalist75Row;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataTable Clone()
		{
			RPAlphalist75DataTable rPAlphalist75DataTable = (RPAlphalist75DataTable)base.Clone();
			rPAlphalist75DataTable.InitVars();
			return rPAlphalist75DataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new RPAlphalist75DataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnemployee_code = Columns["employee_code"];
			columnPVNTBasic = Columns["PVNTBasic"];
			columnPVNTHoliday = Columns["PVNTHoliday"];
			columnPVNTOvertime = Columns["PVNTOvertime"];
			columnPVNTND = Columns["PVNTND"];
			columnPVNTHazard = Columns["PVNTHazard"];
			columnPVNT13THMonth = Columns["PVNT13THMonth"];
			columnPVNTDeMinimis = Columns["PVNTDeMinimis"];
			columnPVNTContribution = Columns["PVNTContribution"];
			columnPVNTOtherForm = Columns["PVNTOtherForm"];
			columnPVT13THMonth = Columns["PVT13THMonth"];
			columnPVTOtherForm = Columns["PVTOtherForm"];
			columnBasicDay = Columns["BasicDay"];
			columnBasicMonth = Columns["BasicMonth"];
			columnBasicYear = Columns["BasicYear"];
			columnNTHoliday = Columns["NTHoliday"];
			columnNTOvertime = Columns["NTOvertime"];
			columnNTND = Columns["NTND"];
			columnNTHazard = Columns["NTHazard"];
			columnNT13THMonth = Columns["NT13THMonth"];
			columnNTDeMinimis = Columns["NTDeMinimis"];
			columnNTContribution = Columns["NTContribution"];
			columnNTOtherForm = Columns["NTOtherForm"];
			columnT13THMonth = Columns["T13THMonth"];
			columnTOtherForm = Columns["TOtherForm"];
			columnTax_Due = Columns["Tax_Due"];
			columnPTax_Withheld = Columns["PTax_Withheld"];
			columnTax_Withheld = Columns["Tax_Withheld"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnemployee_code = new DataColumn("employee_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columnPVNTBasic = new DataColumn("PVNTBasic", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVNTBasic);
			columnPVNTHoliday = new DataColumn("PVNTHoliday", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVNTHoliday);
			columnPVNTOvertime = new DataColumn("PVNTOvertime", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVNTOvertime);
			columnPVNTND = new DataColumn("PVNTND", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVNTND);
			columnPVNTHazard = new DataColumn("PVNTHazard", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVNTHazard);
			columnPVNT13THMonth = new DataColumn("PVNT13THMonth", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVNT13THMonth);
			columnPVNTDeMinimis = new DataColumn("PVNTDeMinimis", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVNTDeMinimis);
			columnPVNTContribution = new DataColumn("PVNTContribution", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVNTContribution);
			columnPVNTOtherForm = new DataColumn("PVNTOtherForm", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVNTOtherForm);
			columnPVT13THMonth = new DataColumn("PVT13THMonth", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVT13THMonth);
			columnPVTOtherForm = new DataColumn("PVTOtherForm", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVTOtherForm);
			columnBasicDay = new DataColumn("BasicDay", typeof(double), null, MappingType.Element);
			Columns.Add(columnBasicDay);
			columnBasicMonth = new DataColumn("BasicMonth", typeof(double), null, MappingType.Element);
			Columns.Add(columnBasicMonth);
			columnBasicYear = new DataColumn("BasicYear", typeof(double), null, MappingType.Element);
			Columns.Add(columnBasicYear);
			columnNTHoliday = new DataColumn("NTHoliday", typeof(double), null, MappingType.Element);
			Columns.Add(columnNTHoliday);
			columnNTOvertime = new DataColumn("NTOvertime", typeof(double), null, MappingType.Element);
			Columns.Add(columnNTOvertime);
			columnNTND = new DataColumn("NTND", typeof(double), null, MappingType.Element);
			Columns.Add(columnNTND);
			columnNTHazard = new DataColumn("NTHazard", typeof(double), null, MappingType.Element);
			Columns.Add(columnNTHazard);
			columnNT13THMonth = new DataColumn("NT13THMonth", typeof(double), null, MappingType.Element);
			Columns.Add(columnNT13THMonth);
			columnNTDeMinimis = new DataColumn("NTDeMinimis", typeof(double), null, MappingType.Element);
			Columns.Add(columnNTDeMinimis);
			columnNTContribution = new DataColumn("NTContribution", typeof(double), null, MappingType.Element);
			Columns.Add(columnNTContribution);
			columnNTOtherForm = new DataColumn("NTOtherForm", typeof(double), null, MappingType.Element);
			Columns.Add(columnNTOtherForm);
			columnT13THMonth = new DataColumn("T13THMonth", typeof(double), null, MappingType.Element);
			Columns.Add(columnT13THMonth);
			columnTOtherForm = new DataColumn("TOtherForm", typeof(double), null, MappingType.Element);
			Columns.Add(columnTOtherForm);
			columnTax_Due = new DataColumn("Tax_Due", typeof(double), null, MappingType.Element);
			Columns.Add(columnTax_Due);
			columnPTax_Withheld = new DataColumn("PTax_Withheld", typeof(double), null, MappingType.Element);
			Columns.Add(columnPTax_Withheld);
			columnTax_Withheld = new DataColumn("Tax_Withheld", typeof(double), null, MappingType.Element);
			Columns.Add(columnTax_Withheld);
			columnBasicDay.Caption = "PVNTBasic";
			columnBasicMonth.Caption = "PVNTBasic";
			columnBasicYear.Caption = "PVNTBasic";
			columnNTHoliday.Caption = "PVNTHoliday";
			columnNTOvertime.Caption = "PVNTOvertime";
			columnNTND.Caption = "PVNTND";
			columnNTHazard.Caption = "PVNTHazard";
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist75Row NewRPAlphalist75Row()
		{
			return (RPAlphalist75Row)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new RPAlphalist75Row(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(RPAlphalist75Row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (RPAlphalist75RowChanged != null)
			{
				RPAlphalist75RowChanged?.Invoke(this, new RPAlphalist75RowChangeEvent((RPAlphalist75Row)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (RPAlphalist75RowChanging != null)
			{
				RPAlphalist75RowChanging?.Invoke(this, new RPAlphalist75RowChangeEvent((RPAlphalist75Row)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (RPAlphalist75RowDeleted != null)
			{
				RPAlphalist75RowDeleted?.Invoke(this, new RPAlphalist75RowChangeEvent((RPAlphalist75Row)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (RPAlphalist75RowDeleting != null)
			{
				RPAlphalist75RowDeleting?.Invoke(this, new RPAlphalist75RowChangeEvent((RPAlphalist75Row)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveRPAlphalist75Row(RPAlphalist75Row row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportAlphalist dSReportAlphalist = new DSReportAlphalist();
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
			xmlSchemaAny.MinOccurs = 0m;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
			xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
			xmlSchemaAny2.MinOccurs = 1m;
			xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny2);
			XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
			xmlSchemaAttribute.Name = "namespace";
			xmlSchemaAttribute.FixedValue = dSReportAlphalist.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "RPAlphalist75DataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportAlphalist.GetSchemaSerializable();
			if (xs.Contains(schemaSerializable.TargetNamespace))
			{
				MemoryStream memoryStream = new MemoryStream();
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					schemaSerializable.Write(memoryStream);
					IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
					while (enumerator.MoveNext())
					{
						XmlSchema xmlSchema = (XmlSchema)enumerator.Current;
						memoryStream2.SetLength(0L);
						xmlSchema.Write(memoryStream2);
						if (memoryStream.Length == memoryStream2.Length)
						{
							memoryStream.Position = 0L;
							memoryStream2.Position = 0L;
							while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
							{
							}
							if (memoryStream.Position == memoryStream.Length)
							{
								return xmlSchemaComplexType;
							}
						}
					}
				}
				finally
				{
					memoryStream?.Close();
					memoryStream2?.Close();
				}
			}
			xs.Add(schemaSerializable);
			return xmlSchemaComplexType;
		}
	}

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class RPAlphalist73DataTable : TypedTableBase<RPAlphalist73Row>
	{
		private DataColumn columnemployee_code;

		private DataColumn columnNT13THMonth;

		private DataColumn columnNTDeMinimis;

		private DataColumn columnNTContribution;

		private DataColumn columnNTOtherForm;

		private DataColumn columnTBasicSalary;

		private DataColumn columnT13THMonth;

		private DataColumn columnTOtherForm;

		private DataColumn columnTax_Due;

		private DataColumn columnTax_Withheld;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NT13THMonthColumn => columnNT13THMonth;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NTDeMinimisColumn => columnNTDeMinimis;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NTContributionColumn => columnNTContribution;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NTOtherFormColumn => columnNTOtherForm;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TBasicSalaryColumn => columnTBasicSalary;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn T13THMonthColumn => columnT13THMonth;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TOtherFormColumn => columnTOtherForm;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Tax_DueColumn => columnTax_Due;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Tax_WithheldColumn => columnTax_Withheld;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist73Row this[int index] => (RPAlphalist73Row)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RPAlphalist73RowChangeEventHandler RPAlphalist73RowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RPAlphalist73RowChangeEventHandler RPAlphalist73RowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RPAlphalist73RowChangeEventHandler RPAlphalist73RowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RPAlphalist73RowChangeEventHandler RPAlphalist73RowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist73DataTable()
		{
			TableName = "RPAlphalist73";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal RPAlphalist73DataTable(DataTable table)
		{
			TableName = table.TableName;
			if (table.CaseSensitive != table.DataSet.CaseSensitive)
			{
				CaseSensitive = table.CaseSensitive;
			}
			if (Operators.CompareString(table.Locale.ToString(), table.DataSet.Locale.ToString(), TextCompare: false) != 0)
			{
				Locale = table.Locale;
			}
			if (Operators.CompareString(table.Namespace, table.DataSet.Namespace, TextCompare: false) != 0)
			{
				Namespace = table.Namespace;
			}
			Prefix = table.Prefix;
			MinimumCapacity = table.MinimumCapacity;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected RPAlphalist73DataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddRPAlphalist73Row(RPAlphalist73Row row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist73Row AddRPAlphalist73Row(long employee_code, double NT13THMonth, double NTDeMinimis, double NTContribution, double NTOtherForm, double TBasicSalary, double T13THMonth, double TOtherForm, double Tax_Due, double Tax_Withheld)
		{
			RPAlphalist73Row rPAlphalist73Row = (RPAlphalist73Row)NewRow();
			object[] itemArray = new object[10] { employee_code, NT13THMonth, NTDeMinimis, NTContribution, NTOtherForm, TBasicSalary, T13THMonth, TOtherForm, Tax_Due, Tax_Withheld };
			rPAlphalist73Row.ItemArray = itemArray;
			Rows.Add(rPAlphalist73Row);
			return rPAlphalist73Row;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataTable Clone()
		{
			RPAlphalist73DataTable rPAlphalist73DataTable = (RPAlphalist73DataTable)base.Clone();
			rPAlphalist73DataTable.InitVars();
			return rPAlphalist73DataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new RPAlphalist73DataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnemployee_code = Columns["employee_code"];
			columnNT13THMonth = Columns["NT13THMonth"];
			columnNTDeMinimis = Columns["NTDeMinimis"];
			columnNTContribution = Columns["NTContribution"];
			columnNTOtherForm = Columns["NTOtherForm"];
			columnTBasicSalary = Columns["TBasicSalary"];
			columnT13THMonth = Columns["T13THMonth"];
			columnTOtherForm = Columns["TOtherForm"];
			columnTax_Due = Columns["Tax_Due"];
			columnTax_Withheld = Columns["Tax_Withheld"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnemployee_code = new DataColumn("employee_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columnNT13THMonth = new DataColumn("NT13THMonth", typeof(double), null, MappingType.Element);
			Columns.Add(columnNT13THMonth);
			columnNTDeMinimis = new DataColumn("NTDeMinimis", typeof(double), null, MappingType.Element);
			Columns.Add(columnNTDeMinimis);
			columnNTContribution = new DataColumn("NTContribution", typeof(double), null, MappingType.Element);
			Columns.Add(columnNTContribution);
			columnNTOtherForm = new DataColumn("NTOtherForm", typeof(double), null, MappingType.Element);
			Columns.Add(columnNTOtherForm);
			columnTBasicSalary = new DataColumn("TBasicSalary", typeof(double), null, MappingType.Element);
			Columns.Add(columnTBasicSalary);
			columnT13THMonth = new DataColumn("T13THMonth", typeof(double), null, MappingType.Element);
			Columns.Add(columnT13THMonth);
			columnTOtherForm = new DataColumn("TOtherForm", typeof(double), null, MappingType.Element);
			Columns.Add(columnTOtherForm);
			columnTax_Due = new DataColumn("Tax_Due", typeof(double), null, MappingType.Element);
			Columns.Add(columnTax_Due);
			columnTax_Withheld = new DataColumn("Tax_Withheld", typeof(double), null, MappingType.Element);
			Columns.Add(columnTax_Withheld);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist73Row NewRPAlphalist73Row()
		{
			return (RPAlphalist73Row)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new RPAlphalist73Row(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(RPAlphalist73Row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (RPAlphalist73RowChanged != null)
			{
				RPAlphalist73RowChanged?.Invoke(this, new RPAlphalist73RowChangeEvent((RPAlphalist73Row)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (RPAlphalist73RowChanging != null)
			{
				RPAlphalist73RowChanging?.Invoke(this, new RPAlphalist73RowChangeEvent((RPAlphalist73Row)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (RPAlphalist73RowDeleted != null)
			{
				RPAlphalist73RowDeleted?.Invoke(this, new RPAlphalist73RowChangeEvent((RPAlphalist73Row)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (RPAlphalist73RowDeleting != null)
			{
				RPAlphalist73RowDeleting?.Invoke(this, new RPAlphalist73RowChangeEvent((RPAlphalist73Row)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveRPAlphalist73Row(RPAlphalist73Row row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportAlphalist dSReportAlphalist = new DSReportAlphalist();
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
			xmlSchemaAny.MinOccurs = 0m;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
			xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
			xmlSchemaAny2.MinOccurs = 1m;
			xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny2);
			XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
			xmlSchemaAttribute.Name = "namespace";
			xmlSchemaAttribute.FixedValue = dSReportAlphalist.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "RPAlphalist73DataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportAlphalist.GetSchemaSerializable();
			if (xs.Contains(schemaSerializable.TargetNamespace))
			{
				MemoryStream memoryStream = new MemoryStream();
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					schemaSerializable.Write(memoryStream);
					IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
					while (enumerator.MoveNext())
					{
						XmlSchema xmlSchema = (XmlSchema)enumerator.Current;
						memoryStream2.SetLength(0L);
						xmlSchema.Write(memoryStream2);
						if (memoryStream.Length == memoryStream2.Length)
						{
							memoryStream.Position = 0L;
							memoryStream2.Position = 0L;
							while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
							{
							}
							if (memoryStream.Position == memoryStream.Length)
							{
								return xmlSchemaComplexType;
							}
						}
					}
				}
				finally
				{
					memoryStream?.Close();
					memoryStream2?.Close();
				}
			}
			xs.Add(schemaSerializable);
			return xmlSchemaComplexType;
		}
	}

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class RPAlphalist1DataTable : TypedTableBase<RPAlphalist1Row>
	{
		private DataColumn columnemployee_code;

		private DataColumn columnPVNT13THMonth;

		private DataColumn columnPVNTDeMinimis;

		private DataColumn columnPVNTContribution;

		private DataColumn columnPVNTOtherForm;

		private DataColumn columnPVTBasicSalary;

		private DataColumn columnPVT13THMonth;

		private DataColumn columnPVTOtherForm;

		private DataColumn columnPTax_Withheld;

		private DataColumn columnNTHoliday;

		private DataColumn columnNTOvertime;

		private DataColumn columnNTND;

		private DataColumn columnNTHazard;

		private DataColumn columnNTBasicSalary;

		private DataColumn columnNT13THMonth;

		private DataColumn columnNTDeMinimis;

		private DataColumn columnNTContribution;

		private DataColumn columnNTOtherForm;

		private DataColumn columnTBasicSalary;

		private DataColumn columnT13THMonth;

		private DataColumn columnTOtherForm;

		private DataColumn columnTax_Due;

		private DataColumn columnTax_Withheld;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVNT13THMonthColumn => columnPVNT13THMonth;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVNTDeMinimisColumn => columnPVNTDeMinimis;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVNTContributionColumn => columnPVNTContribution;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVNTOtherFormColumn => columnPVNTOtherForm;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVTBasicSalaryColumn => columnPVTBasicSalary;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVT13THMonthColumn => columnPVT13THMonth;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVTOtherFormColumn => columnPVTOtherForm;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PTax_WithheldColumn => columnPTax_Withheld;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NTHolidayColumn => columnNTHoliday;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NTOvertimeColumn => columnNTOvertime;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NTNDColumn => columnNTND;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NTHazardColumn => columnNTHazard;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NTBasicSalaryColumn => columnNTBasicSalary;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NT13THMonthColumn => columnNT13THMonth;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NTDeMinimisColumn => columnNTDeMinimis;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NTContributionColumn => columnNTContribution;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NTOtherFormColumn => columnNTOtherForm;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TBasicSalaryColumn => columnTBasicSalary;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn T13THMonthColumn => columnT13THMonth;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TOtherFormColumn => columnTOtherForm;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Tax_DueColumn => columnTax_Due;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Tax_WithheldColumn => columnTax_Withheld;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist1Row this[int index] => (RPAlphalist1Row)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RPAlphalist1RowChangeEventHandler RPAlphalist1RowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RPAlphalist1RowChangeEventHandler RPAlphalist1RowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RPAlphalist1RowChangeEventHandler RPAlphalist1RowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RPAlphalist1RowChangeEventHandler RPAlphalist1RowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist1DataTable()
		{
			TableName = "RPAlphalist1";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal RPAlphalist1DataTable(DataTable table)
		{
			TableName = table.TableName;
			if (table.CaseSensitive != table.DataSet.CaseSensitive)
			{
				CaseSensitive = table.CaseSensitive;
			}
			if (Operators.CompareString(table.Locale.ToString(), table.DataSet.Locale.ToString(), TextCompare: false) != 0)
			{
				Locale = table.Locale;
			}
			if (Operators.CompareString(table.Namespace, table.DataSet.Namespace, TextCompare: false) != 0)
			{
				Namespace = table.Namespace;
			}
			Prefix = table.Prefix;
			MinimumCapacity = table.MinimumCapacity;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected RPAlphalist1DataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddRPAlphalist1Row(RPAlphalist1Row row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist1Row AddRPAlphalist1Row(long employee_code, double PVNT13THMonth, double PVNTDeMinimis, double PVNTContribution, double PVNTOtherForm, double PVTBasicSalary, double PVT13THMonth, double PVTOtherForm, double PTax_Withheld, double NTHoliday, double NTOvertime, double NTND, double NTHazard, double NTBasicSalary, double NT13THMonth, double NTDeMinimis, double NTContribution, double NTOtherForm, double TBasicSalary, double T13THMonth, double TOtherForm, double Tax_Due, double Tax_Withheld)
		{
			RPAlphalist1Row rPAlphalist1Row = (RPAlphalist1Row)NewRow();
			object[] itemArray = new object[23]
			{
				employee_code, PVNT13THMonth, PVNTDeMinimis, PVNTContribution, PVNTOtherForm, PVTBasicSalary, PVT13THMonth, PVTOtherForm, PTax_Withheld, NTHoliday,
				NTOvertime, NTND, NTHazard, NTBasicSalary, NT13THMonth, NTDeMinimis, NTContribution, NTOtherForm, TBasicSalary, T13THMonth,
				TOtherForm, Tax_Due, Tax_Withheld
			};
			rPAlphalist1Row.ItemArray = itemArray;
			Rows.Add(rPAlphalist1Row);
			return rPAlphalist1Row;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataTable Clone()
		{
			RPAlphalist1DataTable rPAlphalist1DataTable = (RPAlphalist1DataTable)base.Clone();
			rPAlphalist1DataTable.InitVars();
			return rPAlphalist1DataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new RPAlphalist1DataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnemployee_code = Columns["employee_code"];
			columnPVNT13THMonth = Columns["PVNT13THMonth"];
			columnPVNTDeMinimis = Columns["PVNTDeMinimis"];
			columnPVNTContribution = Columns["PVNTContribution"];
			columnPVNTOtherForm = Columns["PVNTOtherForm"];
			columnPVTBasicSalary = Columns["PVTBasicSalary"];
			columnPVT13THMonth = Columns["PVT13THMonth"];
			columnPVTOtherForm = Columns["PVTOtherForm"];
			columnPTax_Withheld = Columns["PTax_Withheld"];
			columnNTHoliday = Columns["NTHoliday"];
			columnNTOvertime = Columns["NTOvertime"];
			columnNTND = Columns["NTND"];
			columnNTHazard = Columns["NTHazard"];
			columnNTBasicSalary = Columns["NTBasicSalary"];
			columnNT13THMonth = Columns["NT13THMonth"];
			columnNTDeMinimis = Columns["NTDeMinimis"];
			columnNTContribution = Columns["NTContribution"];
			columnNTOtherForm = Columns["NTOtherForm"];
			columnTBasicSalary = Columns["TBasicSalary"];
			columnT13THMonth = Columns["T13THMonth"];
			columnTOtherForm = Columns["TOtherForm"];
			columnTax_Due = Columns["Tax_Due"];
			columnTax_Withheld = Columns["Tax_Withheld"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnemployee_code = new DataColumn("employee_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columnPVNT13THMonth = new DataColumn("PVNT13THMonth", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVNT13THMonth);
			columnPVNTDeMinimis = new DataColumn("PVNTDeMinimis", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVNTDeMinimis);
			columnPVNTContribution = new DataColumn("PVNTContribution", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVNTContribution);
			columnPVNTOtherForm = new DataColumn("PVNTOtherForm", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVNTOtherForm);
			columnPVTBasicSalary = new DataColumn("PVTBasicSalary", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVTBasicSalary);
			columnPVT13THMonth = new DataColumn("PVT13THMonth", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVT13THMonth);
			columnPVTOtherForm = new DataColumn("PVTOtherForm", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVTOtherForm);
			columnPTax_Withheld = new DataColumn("PTax_Withheld", typeof(double), null, MappingType.Element);
			Columns.Add(columnPTax_Withheld);
			columnNTHoliday = new DataColumn("NTHoliday", typeof(double), null, MappingType.Element);
			Columns.Add(columnNTHoliday);
			columnNTOvertime = new DataColumn("NTOvertime", typeof(double), null, MappingType.Element);
			Columns.Add(columnNTOvertime);
			columnNTND = new DataColumn("NTND", typeof(double), null, MappingType.Element);
			Columns.Add(columnNTND);
			columnNTHazard = new DataColumn("NTHazard", typeof(double), null, MappingType.Element);
			Columns.Add(columnNTHazard);
			columnNTBasicSalary = new DataColumn("NTBasicSalary", typeof(double), null, MappingType.Element);
			Columns.Add(columnNTBasicSalary);
			columnNT13THMonth = new DataColumn("NT13THMonth", typeof(double), null, MappingType.Element);
			Columns.Add(columnNT13THMonth);
			columnNTDeMinimis = new DataColumn("NTDeMinimis", typeof(double), null, MappingType.Element);
			Columns.Add(columnNTDeMinimis);
			columnNTContribution = new DataColumn("NTContribution", typeof(double), null, MappingType.Element);
			Columns.Add(columnNTContribution);
			columnNTOtherForm = new DataColumn("NTOtherForm", typeof(double), null, MappingType.Element);
			Columns.Add(columnNTOtherForm);
			columnTBasicSalary = new DataColumn("TBasicSalary", typeof(double), null, MappingType.Element);
			Columns.Add(columnTBasicSalary);
			columnT13THMonth = new DataColumn("T13THMonth", typeof(double), null, MappingType.Element);
			Columns.Add(columnT13THMonth);
			columnTOtherForm = new DataColumn("TOtherForm", typeof(double), null, MappingType.Element);
			Columns.Add(columnTOtherForm);
			columnTax_Due = new DataColumn("Tax_Due", typeof(double), null, MappingType.Element);
			Columns.Add(columnTax_Due);
			columnTax_Withheld = new DataColumn("Tax_Withheld", typeof(double), null, MappingType.Element);
			Columns.Add(columnTax_Withheld);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist1Row NewRPAlphalist1Row()
		{
			return (RPAlphalist1Row)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new RPAlphalist1Row(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(RPAlphalist1Row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (RPAlphalist1RowChanged != null)
			{
				RPAlphalist1RowChanged?.Invoke(this, new RPAlphalist1RowChangeEvent((RPAlphalist1Row)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (RPAlphalist1RowChanging != null)
			{
				RPAlphalist1RowChanging?.Invoke(this, new RPAlphalist1RowChangeEvent((RPAlphalist1Row)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (RPAlphalist1RowDeleted != null)
			{
				RPAlphalist1RowDeleted?.Invoke(this, new RPAlphalist1RowChangeEvent((RPAlphalist1Row)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (RPAlphalist1RowDeleting != null)
			{
				RPAlphalist1RowDeleting?.Invoke(this, new RPAlphalist1RowChangeEvent((RPAlphalist1Row)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveRPAlphalist1Row(RPAlphalist1Row row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportAlphalist dSReportAlphalist = new DSReportAlphalist();
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
			xmlSchemaAny.MinOccurs = 0m;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
			xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
			xmlSchemaAny2.MinOccurs = 1m;
			xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny2);
			XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
			xmlSchemaAttribute.Name = "namespace";
			xmlSchemaAttribute.FixedValue = dSReportAlphalist.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "RPAlphalist1DataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportAlphalist.GetSchemaSerializable();
			if (xs.Contains(schemaSerializable.TargetNamespace))
			{
				MemoryStream memoryStream = new MemoryStream();
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					schemaSerializable.Write(memoryStream);
					IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
					while (enumerator.MoveNext())
					{
						XmlSchema xmlSchema = (XmlSchema)enumerator.Current;
						memoryStream2.SetLength(0L);
						xmlSchema.Write(memoryStream2);
						if (memoryStream.Length == memoryStream2.Length)
						{
							memoryStream.Position = 0L;
							memoryStream2.Position = 0L;
							while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
							{
							}
							if (memoryStream.Position == memoryStream.Length)
							{
								return xmlSchemaComplexType;
							}
						}
					}
				}
				finally
				{
					memoryStream?.Close();
					memoryStream2?.Close();
				}
			}
			xs.Add(schemaSerializable);
			return xmlSchemaComplexType;
		}
	}

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class RPAlphalist2DataTable : TypedTableBase<RPAlphalist2Row>
	{
		private DataColumn columnemployee_code;

		private DataColumn columnPVNTBasic;

		private DataColumn columnPVNTHoliday;

		private DataColumn columnPVNTOvertime;

		private DataColumn columnPVNTND;

		private DataColumn columnPVNTHazard;

		private DataColumn columnPVNT13THMonth;

		private DataColumn columnPVNTDeMinimis;

		private DataColumn columnPVNTContribution;

		private DataColumn columnPVNTOtherForm;

		private DataColumn columnPVT13THMonth;

		private DataColumn columnPVTOtherForm;

		private DataColumn columnBasicDay;

		private DataColumn columnBasicMonth;

		private DataColumn columnBasicYear;

		private DataColumn columnNTHoliday;

		private DataColumn columnNTOvertime;

		private DataColumn columnNTND;

		private DataColumn columnNTHazard;

		private DataColumn columnNTBasicSalary;

		private DataColumn columnNT13THMonth;

		private DataColumn columnNTDeMinimis;

		private DataColumn columnNTContribution;

		private DataColumn columnNTOtherForm;

		private DataColumn columnT13THMonth;

		private DataColumn columnTOtherForm;

		private DataColumn columnTax_Due;

		private DataColumn columnPTax_Withheld;

		private DataColumn columnTax_Withheld;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVNTBasicColumn => columnPVNTBasic;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVNTHolidayColumn => columnPVNTHoliday;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVNTOvertimeColumn => columnPVNTOvertime;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVNTNDColumn => columnPVNTND;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVNTHazardColumn => columnPVNTHazard;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVNT13THMonthColumn => columnPVNT13THMonth;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVNTDeMinimisColumn => columnPVNTDeMinimis;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVNTContributionColumn => columnPVNTContribution;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVNTOtherFormColumn => columnPVNTOtherForm;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVT13THMonthColumn => columnPVT13THMonth;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PVTOtherFormColumn => columnPVTOtherForm;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn BasicDayColumn => columnBasicDay;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn BasicMonthColumn => columnBasicMonth;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn BasicYearColumn => columnBasicYear;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NTHolidayColumn => columnNTHoliday;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NTOvertimeColumn => columnNTOvertime;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NTNDColumn => columnNTND;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NTHazardColumn => columnNTHazard;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NTBasicSalaryColumn => columnNTBasicSalary;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NT13THMonthColumn => columnNT13THMonth;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NTDeMinimisColumn => columnNTDeMinimis;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NTContributionColumn => columnNTContribution;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NTOtherFormColumn => columnNTOtherForm;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn T13THMonthColumn => columnT13THMonth;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TOtherFormColumn => columnTOtherForm;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Tax_DueColumn => columnTax_Due;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PTax_WithheldColumn => columnPTax_Withheld;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Tax_WithheldColumn => columnTax_Withheld;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist2Row this[int index] => (RPAlphalist2Row)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RPAlphalist2RowChangeEventHandler RPAlphalist2RowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RPAlphalist2RowChangeEventHandler RPAlphalist2RowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RPAlphalist2RowChangeEventHandler RPAlphalist2RowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RPAlphalist2RowChangeEventHandler RPAlphalist2RowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist2DataTable()
		{
			TableName = "RPAlphalist2";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal RPAlphalist2DataTable(DataTable table)
		{
			TableName = table.TableName;
			if (table.CaseSensitive != table.DataSet.CaseSensitive)
			{
				CaseSensitive = table.CaseSensitive;
			}
			if (Operators.CompareString(table.Locale.ToString(), table.DataSet.Locale.ToString(), TextCompare: false) != 0)
			{
				Locale = table.Locale;
			}
			if (Operators.CompareString(table.Namespace, table.DataSet.Namespace, TextCompare: false) != 0)
			{
				Namespace = table.Namespace;
			}
			Prefix = table.Prefix;
			MinimumCapacity = table.MinimumCapacity;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected RPAlphalist2DataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddRPAlphalist2Row(RPAlphalist2Row row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist2Row AddRPAlphalist2Row(long employee_code, double PVNTBasic, double PVNTHoliday, double PVNTOvertime, double PVNTND, double PVNTHazard, double PVNT13THMonth, double PVNTDeMinimis, double PVNTContribution, double PVNTOtherForm, double PVT13THMonth, double PVTOtherForm, double BasicDay, double BasicMonth, double BasicYear, double NTHoliday, double NTOvertime, double NTND, double NTHazard, double NTBasicSalary, double NT13THMonth, double NTDeMinimis, double NTContribution, double NTOtherForm, double T13THMonth, double TOtherForm, double Tax_Due, double PTax_Withheld, double Tax_Withheld)
		{
			RPAlphalist2Row rPAlphalist2Row = (RPAlphalist2Row)NewRow();
			object[] itemArray = new object[29]
			{
				employee_code, PVNTBasic, PVNTHoliday, PVNTOvertime, PVNTND, PVNTHazard, PVNT13THMonth, PVNTDeMinimis, PVNTContribution, PVNTOtherForm,
				PVT13THMonth, PVTOtherForm, BasicDay, BasicMonth, BasicYear, NTHoliday, NTOvertime, NTND, NTHazard, NTBasicSalary,
				NT13THMonth, NTDeMinimis, NTContribution, NTOtherForm, T13THMonth, TOtherForm, Tax_Due, PTax_Withheld, Tax_Withheld
			};
			rPAlphalist2Row.ItemArray = itemArray;
			Rows.Add(rPAlphalist2Row);
			return rPAlphalist2Row;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataTable Clone()
		{
			RPAlphalist2DataTable rPAlphalist2DataTable = (RPAlphalist2DataTable)base.Clone();
			rPAlphalist2DataTable.InitVars();
			return rPAlphalist2DataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new RPAlphalist2DataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnemployee_code = Columns["employee_code"];
			columnPVNTBasic = Columns["PVNTBasic"];
			columnPVNTHoliday = Columns["PVNTHoliday"];
			columnPVNTOvertime = Columns["PVNTOvertime"];
			columnPVNTND = Columns["PVNTND"];
			columnPVNTHazard = Columns["PVNTHazard"];
			columnPVNT13THMonth = Columns["PVNT13THMonth"];
			columnPVNTDeMinimis = Columns["PVNTDeMinimis"];
			columnPVNTContribution = Columns["PVNTContribution"];
			columnPVNTOtherForm = Columns["PVNTOtherForm"];
			columnPVT13THMonth = Columns["PVT13THMonth"];
			columnPVTOtherForm = Columns["PVTOtherForm"];
			columnBasicDay = Columns["BasicDay"];
			columnBasicMonth = Columns["BasicMonth"];
			columnBasicYear = Columns["BasicYear"];
			columnNTHoliday = Columns["NTHoliday"];
			columnNTOvertime = Columns["NTOvertime"];
			columnNTND = Columns["NTND"];
			columnNTHazard = Columns["NTHazard"];
			columnNTBasicSalary = Columns["NTBasicSalary"];
			columnNT13THMonth = Columns["NT13THMonth"];
			columnNTDeMinimis = Columns["NTDeMinimis"];
			columnNTContribution = Columns["NTContribution"];
			columnNTOtherForm = Columns["NTOtherForm"];
			columnT13THMonth = Columns["T13THMonth"];
			columnTOtherForm = Columns["TOtherForm"];
			columnTax_Due = Columns["Tax_Due"];
			columnPTax_Withheld = Columns["PTax_Withheld"];
			columnTax_Withheld = Columns["Tax_Withheld"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnemployee_code = new DataColumn("employee_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columnPVNTBasic = new DataColumn("PVNTBasic", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVNTBasic);
			columnPVNTHoliday = new DataColumn("PVNTHoliday", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVNTHoliday);
			columnPVNTOvertime = new DataColumn("PVNTOvertime", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVNTOvertime);
			columnPVNTND = new DataColumn("PVNTND", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVNTND);
			columnPVNTHazard = new DataColumn("PVNTHazard", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVNTHazard);
			columnPVNT13THMonth = new DataColumn("PVNT13THMonth", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVNT13THMonth);
			columnPVNTDeMinimis = new DataColumn("PVNTDeMinimis", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVNTDeMinimis);
			columnPVNTContribution = new DataColumn("PVNTContribution", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVNTContribution);
			columnPVNTOtherForm = new DataColumn("PVNTOtherForm", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVNTOtherForm);
			columnPVT13THMonth = new DataColumn("PVT13THMonth", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVT13THMonth);
			columnPVTOtherForm = new DataColumn("PVTOtherForm", typeof(double), null, MappingType.Element);
			Columns.Add(columnPVTOtherForm);
			columnBasicDay = new DataColumn("BasicDay", typeof(double), null, MappingType.Element);
			Columns.Add(columnBasicDay);
			columnBasicMonth = new DataColumn("BasicMonth", typeof(double), null, MappingType.Element);
			Columns.Add(columnBasicMonth);
			columnBasicYear = new DataColumn("BasicYear", typeof(double), null, MappingType.Element);
			Columns.Add(columnBasicYear);
			columnNTHoliday = new DataColumn("NTHoliday", typeof(double), null, MappingType.Element);
			Columns.Add(columnNTHoliday);
			columnNTOvertime = new DataColumn("NTOvertime", typeof(double), null, MappingType.Element);
			Columns.Add(columnNTOvertime);
			columnNTND = new DataColumn("NTND", typeof(double), null, MappingType.Element);
			Columns.Add(columnNTND);
			columnNTHazard = new DataColumn("NTHazard", typeof(double), null, MappingType.Element);
			Columns.Add(columnNTHazard);
			columnNTBasicSalary = new DataColumn("NTBasicSalary", typeof(double), null, MappingType.Element);
			Columns.Add(columnNTBasicSalary);
			columnNT13THMonth = new DataColumn("NT13THMonth", typeof(double), null, MappingType.Element);
			Columns.Add(columnNT13THMonth);
			columnNTDeMinimis = new DataColumn("NTDeMinimis", typeof(double), null, MappingType.Element);
			Columns.Add(columnNTDeMinimis);
			columnNTContribution = new DataColumn("NTContribution", typeof(double), null, MappingType.Element);
			Columns.Add(columnNTContribution);
			columnNTOtherForm = new DataColumn("NTOtherForm", typeof(double), null, MappingType.Element);
			Columns.Add(columnNTOtherForm);
			columnT13THMonth = new DataColumn("T13THMonth", typeof(double), null, MappingType.Element);
			Columns.Add(columnT13THMonth);
			columnTOtherForm = new DataColumn("TOtherForm", typeof(double), null, MappingType.Element);
			Columns.Add(columnTOtherForm);
			columnTax_Due = new DataColumn("Tax_Due", typeof(double), null, MappingType.Element);
			Columns.Add(columnTax_Due);
			columnPTax_Withheld = new DataColumn("PTax_Withheld", typeof(double), null, MappingType.Element);
			Columns.Add(columnPTax_Withheld);
			columnTax_Withheld = new DataColumn("Tax_Withheld", typeof(double), null, MappingType.Element);
			Columns.Add(columnTax_Withheld);
			columnBasicDay.Caption = "PVNTBasic";
			columnBasicMonth.Caption = "PVNTBasic";
			columnBasicYear.Caption = "PVNTBasic";
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist2Row NewRPAlphalist2Row()
		{
			return (RPAlphalist2Row)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new RPAlphalist2Row(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(RPAlphalist2Row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (RPAlphalist2RowChanged != null)
			{
				RPAlphalist2RowChanged?.Invoke(this, new RPAlphalist2RowChangeEvent((RPAlphalist2Row)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (RPAlphalist2RowChanging != null)
			{
				RPAlphalist2RowChanging?.Invoke(this, new RPAlphalist2RowChangeEvent((RPAlphalist2Row)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (RPAlphalist2RowDeleted != null)
			{
				RPAlphalist2RowDeleted?.Invoke(this, new RPAlphalist2RowChangeEvent((RPAlphalist2Row)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (RPAlphalist2RowDeleting != null)
			{
				RPAlphalist2RowDeleting?.Invoke(this, new RPAlphalist2RowChangeEvent((RPAlphalist2Row)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveRPAlphalist2Row(RPAlphalist2Row row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportAlphalist dSReportAlphalist = new DSReportAlphalist();
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
			xmlSchemaAny.MinOccurs = 0m;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
			xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
			xmlSchemaAny2.MinOccurs = 1m;
			xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny2);
			XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
			xmlSchemaAttribute.Name = "namespace";
			xmlSchemaAttribute.FixedValue = dSReportAlphalist.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "RPAlphalist2DataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportAlphalist.GetSchemaSerializable();
			if (xs.Contains(schemaSerializable.TargetNamespace))
			{
				MemoryStream memoryStream = new MemoryStream();
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					schemaSerializable.Write(memoryStream);
					IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
					while (enumerator.MoveNext())
					{
						XmlSchema xmlSchema = (XmlSchema)enumerator.Current;
						memoryStream2.SetLength(0L);
						xmlSchema.Write(memoryStream2);
						if (memoryStream.Length == memoryStream2.Length)
						{
							memoryStream.Position = 0L;
							memoryStream2.Position = 0L;
							while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
							{
							}
							if (memoryStream.Position == memoryStream.Length)
							{
								return xmlSchemaComplexType;
							}
						}
					}
				}
				finally
				{
					memoryStream?.Close();
					memoryStream2?.Close();
				}
			}
			xs.Add(schemaSerializable);
			return xmlSchemaComplexType;
		}
	}

	public class EmployeeRow : DataRow
	{
		private EmployeeDataTable tableEmployee;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double code
		{
			get
			{
				return Conversions.ToDouble(base[tableEmployee.codeColumn]);
			}
			set
			{
				base[tableEmployee.codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string last_name
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee.last_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'last_name' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.last_nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string first_name
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee.first_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'first_name' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.first_nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string middle_name
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee.middle_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'middle_name' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.middle_nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string suffix
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee.suffixColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'suffix' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.suffixColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string pagibig
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee.pagibigColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'pagibig' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.pagibigColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string philhealth
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee.philhealthColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'philhealth' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.philhealthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string sss
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee.sssColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'sss' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.sssColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string tin
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee.tinColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'tin' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.tinColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal EmployeeRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEmployee = (EmployeeDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Islast_nameNull()
		{
			return IsNull(tableEmployee.last_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setlast_nameNull()
		{
			base[tableEmployee.last_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isfirst_nameNull()
		{
			return IsNull(tableEmployee.first_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setfirst_nameNull()
		{
			base[tableEmployee.first_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Ismiddle_nameNull()
		{
			return IsNull(tableEmployee.middle_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setmiddle_nameNull()
		{
			base[tableEmployee.middle_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IssuffixNull()
		{
			return IsNull(tableEmployee.suffixColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetsuffixNull()
		{
			base[tableEmployee.suffixColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IspagibigNull()
		{
			return IsNull(tableEmployee.pagibigColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetpagibigNull()
		{
			base[tableEmployee.pagibigColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsphilhealthNull()
		{
			return IsNull(tableEmployee.philhealthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetphilhealthNull()
		{
			base[tableEmployee.philhealthColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IssssNull()
		{
			return IsNull(tableEmployee.sssColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetsssNull()
		{
			base[tableEmployee.sssColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IstinNull()
		{
			return IsNull(tableEmployee.tinColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SettinNull()
		{
			base[tableEmployee.tinColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class RPAlphalist71Row : DataRow
	{
		private RPAlphalist71DataTable tableRPAlphalist71;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public long employee_code
		{
			get
			{
				try
				{
					return Conversions.ToLong(base[tableRPAlphalist71.employee_codeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'employee_code' in table 'RPAlphalist71' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist71.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NT13THMonth
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist71.NT13THMonthColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NT13THMonth' in table 'RPAlphalist71' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist71.NT13THMonthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NTDeMinimis
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist71.NTDeMinimisColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTDeMinimis' in table 'RPAlphalist71' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist71.NTDeMinimisColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NTContribution
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist71.NTContributionColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTContribution' in table 'RPAlphalist71' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist71.NTContributionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NTOtherForm
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist71.NTOtherFormColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTOtherForm' in table 'RPAlphalist71' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist71.NTOtherFormColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TBasicSalary
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist71.TBasicSalaryColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'TBasicSalary' in table 'RPAlphalist71' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist71.TBasicSalaryColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double T13THMonth
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist71.T13THMonthColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'T13THMonth' in table 'RPAlphalist71' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist71.T13THMonthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TOtherForm
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist71.TOtherFormColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'TOtherForm' in table 'RPAlphalist71' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist71.TOtherFormColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double Tax_Due
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist71.Tax_DueColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Tax_Due' in table 'RPAlphalist71' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist71.Tax_DueColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double Tax_Withheld
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist71.Tax_WithheldColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Tax_Withheld' in table 'RPAlphalist71' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist71.Tax_WithheldColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal RPAlphalist71Row(DataRowBuilder rb)
			: base(rb)
		{
			tableRPAlphalist71 = (RPAlphalist71DataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isemployee_codeNull()
		{
			return IsNull(tableRPAlphalist71.employee_codeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setemployee_codeNull()
		{
			base[tableRPAlphalist71.employee_codeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNT13THMonthNull()
		{
			return IsNull(tableRPAlphalist71.NT13THMonthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNT13THMonthNull()
		{
			base[tableRPAlphalist71.NT13THMonthColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNTDeMinimisNull()
		{
			return IsNull(tableRPAlphalist71.NTDeMinimisColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTDeMinimisNull()
		{
			base[tableRPAlphalist71.NTDeMinimisColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNTContributionNull()
		{
			return IsNull(tableRPAlphalist71.NTContributionColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTContributionNull()
		{
			base[tableRPAlphalist71.NTContributionColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNTOtherFormNull()
		{
			return IsNull(tableRPAlphalist71.NTOtherFormColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTOtherFormNull()
		{
			base[tableRPAlphalist71.NTOtherFormColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTBasicSalaryNull()
		{
			return IsNull(tableRPAlphalist71.TBasicSalaryColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTBasicSalaryNull()
		{
			base[tableRPAlphalist71.TBasicSalaryColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsT13THMonthNull()
		{
			return IsNull(tableRPAlphalist71.T13THMonthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetT13THMonthNull()
		{
			base[tableRPAlphalist71.T13THMonthColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTOtherFormNull()
		{
			return IsNull(tableRPAlphalist71.TOtherFormColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTOtherFormNull()
		{
			base[tableRPAlphalist71.TOtherFormColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTax_DueNull()
		{
			return IsNull(tableRPAlphalist71.Tax_DueColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTax_DueNull()
		{
			base[tableRPAlphalist71.Tax_DueColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTax_WithheldNull()
		{
			return IsNull(tableRPAlphalist71.Tax_WithheldColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTax_WithheldNull()
		{
			base[tableRPAlphalist71.Tax_WithheldColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class EmployeeCalendarRow : DataRow
	{
		private EmployeeCalendarDataTable tableEmployeeCalendar;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double code
		{
			get
			{
				return Conversions.ToDouble(base[tableEmployeeCalendar.codeColumn]);
			}
			set
			{
				base[tableEmployeeCalendar.codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime from_date
		{
			get
			{
				try
				{
					return Conversions.ToDate(base[tableEmployeeCalendar.from_dateColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'from_date' in table 'EmployeeCalendar' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployeeCalendar.from_dateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime to_date
		{
			get
			{
				try
				{
					return Conversions.ToDate(base[tableEmployeeCalendar.to_dateColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'to_date' in table 'EmployeeCalendar' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployeeCalendar.to_dateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string last_name
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployeeCalendar.last_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'last_name' in table 'EmployeeCalendar' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployeeCalendar.last_nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string first_name
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployeeCalendar.first_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'first_name' in table 'EmployeeCalendar' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployeeCalendar.first_nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string middle_name
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployeeCalendar.middle_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'middle_name' in table 'EmployeeCalendar' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployeeCalendar.middle_nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string suffix
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployeeCalendar.suffixColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'suffix' in table 'EmployeeCalendar' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployeeCalendar.suffixColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal eemr
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableEmployeeCalendar.eemrColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'eemr' in table 'EmployeeCalendar' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployeeCalendar.eemrColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal salary
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableEmployeeCalendar.salaryColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'salary' in table 'EmployeeCalendar' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployeeCalendar.salaryColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string salary_type
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployeeCalendar.salary_typeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'salary_type' in table 'EmployeeCalendar' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployeeCalendar.salary_typeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string mwe
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployeeCalendar.mweColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'mwe' in table 'EmployeeCalendar' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployeeCalendar.mweColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string _region
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployeeCalendar.regionColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'region' in table 'EmployeeCalendar' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployeeCalendar.regionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string nationality
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployeeCalendar.nationalityColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'nationality' in table 'EmployeeCalendar' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployeeCalendar.nationalityColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string reason_separation
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployeeCalendar.reason_separationColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'reason_separation' in table 'EmployeeCalendar' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployeeCalendar.reason_separationColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string employment_status
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployeeCalendar.employment_statusColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'employment_status' in table 'EmployeeCalendar' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployeeCalendar.employment_statusColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string separated
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployeeCalendar.separatedColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'separated' in table 'EmployeeCalendar' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployeeCalendar.separatedColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string previous_employment
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployeeCalendar.previous_employmentColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'previous_employment' in table 'EmployeeCalendar' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployeeCalendar.previous_employmentColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public long ref_code
		{
			get
			{
				try
				{
					return Conversions.ToLong(base[tableEmployeeCalendar.ref_codeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'ref_code' in table 'EmployeeCalendar' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployeeCalendar.ref_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal EmployeeCalendarRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEmployeeCalendar = (EmployeeCalendarDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isfrom_dateNull()
		{
			return IsNull(tableEmployeeCalendar.from_dateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setfrom_dateNull()
		{
			base[tableEmployeeCalendar.from_dateColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isto_dateNull()
		{
			return IsNull(tableEmployeeCalendar.to_dateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setto_dateNull()
		{
			base[tableEmployeeCalendar.to_dateColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Islast_nameNull()
		{
			return IsNull(tableEmployeeCalendar.last_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setlast_nameNull()
		{
			base[tableEmployeeCalendar.last_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isfirst_nameNull()
		{
			return IsNull(tableEmployeeCalendar.first_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setfirst_nameNull()
		{
			base[tableEmployeeCalendar.first_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Ismiddle_nameNull()
		{
			return IsNull(tableEmployeeCalendar.middle_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setmiddle_nameNull()
		{
			base[tableEmployeeCalendar.middle_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IssuffixNull()
		{
			return IsNull(tableEmployeeCalendar.suffixColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetsuffixNull()
		{
			base[tableEmployeeCalendar.suffixColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IseemrNull()
		{
			return IsNull(tableEmployeeCalendar.eemrColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SeteemrNull()
		{
			base[tableEmployeeCalendar.eemrColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IssalaryNull()
		{
			return IsNull(tableEmployeeCalendar.salaryColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetsalaryNull()
		{
			base[tableEmployeeCalendar.salaryColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Issalary_typeNull()
		{
			return IsNull(tableEmployeeCalendar.salary_typeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setsalary_typeNull()
		{
			base[tableEmployeeCalendar.salary_typeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsmweNull()
		{
			return IsNull(tableEmployeeCalendar.mweColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetmweNull()
		{
			base[tableEmployeeCalendar.mweColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Is_regionNull()
		{
			return IsNull(tableEmployeeCalendar.regionColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Set_regionNull()
		{
			base[tableEmployeeCalendar.regionColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsnationalityNull()
		{
			return IsNull(tableEmployeeCalendar.nationalityColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetnationalityNull()
		{
			base[tableEmployeeCalendar.nationalityColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isreason_separationNull()
		{
			return IsNull(tableEmployeeCalendar.reason_separationColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setreason_separationNull()
		{
			base[tableEmployeeCalendar.reason_separationColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isemployment_statusNull()
		{
			return IsNull(tableEmployeeCalendar.employment_statusColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setemployment_statusNull()
		{
			base[tableEmployeeCalendar.employment_statusColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsseparatedNull()
		{
			return IsNull(tableEmployeeCalendar.separatedColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetseparatedNull()
		{
			base[tableEmployeeCalendar.separatedColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isprevious_employmentNull()
		{
			return IsNull(tableEmployeeCalendar.previous_employmentColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setprevious_employmentNull()
		{
			base[tableEmployeeCalendar.previous_employmentColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isref_codeNull()
		{
			return IsNull(tableEmployeeCalendar.ref_codeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setref_codeNull()
		{
			base[tableEmployeeCalendar.ref_codeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class RPAlphalist74Row : DataRow
	{
		private RPAlphalist74DataTable tableRPAlphalist74;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public long employee_code
		{
			get
			{
				try
				{
					return Conversions.ToLong(base[tableRPAlphalist74.employee_codeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'employee_code' in table 'RPAlphalist74' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist74.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVNT13THMonth
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist74.PVNT13THMonthColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVNT13THMonth' in table 'RPAlphalist74' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist74.PVNT13THMonthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVNTDeMinimis
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist74.PVNTDeMinimisColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVNTDeMinimis' in table 'RPAlphalist74' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist74.PVNTDeMinimisColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVNTContribution
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist74.PVNTContributionColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVNTContribution' in table 'RPAlphalist74' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist74.PVNTContributionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVNTOtherForm
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist74.PVNTOtherFormColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVNTOtherForm' in table 'RPAlphalist74' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist74.PVNTOtherFormColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVTBasicSalary
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist74.PVTBasicSalaryColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVTBasicSalary' in table 'RPAlphalist74' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist74.PVTBasicSalaryColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVT13THMonth
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist74.PVT13THMonthColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVT13THMonth' in table 'RPAlphalist74' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist74.PVT13THMonthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVTOtherForm
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist74.PVTOtherFormColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVTOtherForm' in table 'RPAlphalist74' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist74.PVTOtherFormColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PTax_Withheld
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist74.PTax_WithheldColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PTax_Withheld' in table 'RPAlphalist74' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist74.PTax_WithheldColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NT13THMonth
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist74.NT13THMonthColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NT13THMonth' in table 'RPAlphalist74' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist74.NT13THMonthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NTDeMinimis
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist74.NTDeMinimisColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTDeMinimis' in table 'RPAlphalist74' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist74.NTDeMinimisColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NTContribution
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist74.NTContributionColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTContribution' in table 'RPAlphalist74' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist74.NTContributionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NTOtherForm
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist74.NTOtherFormColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTOtherForm' in table 'RPAlphalist74' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist74.NTOtherFormColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TBasicSalary
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist74.TBasicSalaryColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'TBasicSalary' in table 'RPAlphalist74' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist74.TBasicSalaryColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double T13THMonth
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist74.T13THMonthColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'T13THMonth' in table 'RPAlphalist74' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist74.T13THMonthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TOtherForm
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist74.TOtherFormColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'TOtherForm' in table 'RPAlphalist74' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist74.TOtherFormColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double Tax_Due
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist74.Tax_DueColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Tax_Due' in table 'RPAlphalist74' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist74.Tax_DueColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double Tax_Withheld
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist74.Tax_WithheldColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Tax_Withheld' in table 'RPAlphalist74' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist74.Tax_WithheldColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal RPAlphalist74Row(DataRowBuilder rb)
			: base(rb)
		{
			tableRPAlphalist74 = (RPAlphalist74DataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isemployee_codeNull()
		{
			return IsNull(tableRPAlphalist74.employee_codeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setemployee_codeNull()
		{
			base[tableRPAlphalist74.employee_codeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVNT13THMonthNull()
		{
			return IsNull(tableRPAlphalist74.PVNT13THMonthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVNT13THMonthNull()
		{
			base[tableRPAlphalist74.PVNT13THMonthColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVNTDeMinimisNull()
		{
			return IsNull(tableRPAlphalist74.PVNTDeMinimisColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVNTDeMinimisNull()
		{
			base[tableRPAlphalist74.PVNTDeMinimisColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVNTContributionNull()
		{
			return IsNull(tableRPAlphalist74.PVNTContributionColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVNTContributionNull()
		{
			base[tableRPAlphalist74.PVNTContributionColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVNTOtherFormNull()
		{
			return IsNull(tableRPAlphalist74.PVNTOtherFormColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVNTOtherFormNull()
		{
			base[tableRPAlphalist74.PVNTOtherFormColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVTBasicSalaryNull()
		{
			return IsNull(tableRPAlphalist74.PVTBasicSalaryColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVTBasicSalaryNull()
		{
			base[tableRPAlphalist74.PVTBasicSalaryColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVT13THMonthNull()
		{
			return IsNull(tableRPAlphalist74.PVT13THMonthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVT13THMonthNull()
		{
			base[tableRPAlphalist74.PVT13THMonthColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVTOtherFormNull()
		{
			return IsNull(tableRPAlphalist74.PVTOtherFormColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVTOtherFormNull()
		{
			base[tableRPAlphalist74.PVTOtherFormColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPTax_WithheldNull()
		{
			return IsNull(tableRPAlphalist74.PTax_WithheldColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPTax_WithheldNull()
		{
			base[tableRPAlphalist74.PTax_WithheldColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNT13THMonthNull()
		{
			return IsNull(tableRPAlphalist74.NT13THMonthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNT13THMonthNull()
		{
			base[tableRPAlphalist74.NT13THMonthColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNTDeMinimisNull()
		{
			return IsNull(tableRPAlphalist74.NTDeMinimisColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTDeMinimisNull()
		{
			base[tableRPAlphalist74.NTDeMinimisColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNTContributionNull()
		{
			return IsNull(tableRPAlphalist74.NTContributionColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTContributionNull()
		{
			base[tableRPAlphalist74.NTContributionColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNTOtherFormNull()
		{
			return IsNull(tableRPAlphalist74.NTOtherFormColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTOtherFormNull()
		{
			base[tableRPAlphalist74.NTOtherFormColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTBasicSalaryNull()
		{
			return IsNull(tableRPAlphalist74.TBasicSalaryColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTBasicSalaryNull()
		{
			base[tableRPAlphalist74.TBasicSalaryColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsT13THMonthNull()
		{
			return IsNull(tableRPAlphalist74.T13THMonthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetT13THMonthNull()
		{
			base[tableRPAlphalist74.T13THMonthColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTOtherFormNull()
		{
			return IsNull(tableRPAlphalist74.TOtherFormColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTOtherFormNull()
		{
			base[tableRPAlphalist74.TOtherFormColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTax_DueNull()
		{
			return IsNull(tableRPAlphalist74.Tax_DueColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTax_DueNull()
		{
			base[tableRPAlphalist74.Tax_DueColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTax_WithheldNull()
		{
			return IsNull(tableRPAlphalist74.Tax_WithheldColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTax_WithheldNull()
		{
			base[tableRPAlphalist74.Tax_WithheldColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class RPAlphalist75Row : DataRow
	{
		private RPAlphalist75DataTable tableRPAlphalist75;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public long employee_code
		{
			get
			{
				try
				{
					return Conversions.ToLong(base[tableRPAlphalist75.employee_codeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'employee_code' in table 'RPAlphalist75' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist75.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVNTBasic
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist75.PVNTBasicColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVNTBasic' in table 'RPAlphalist75' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist75.PVNTBasicColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVNTHoliday
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist75.PVNTHolidayColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVNTHoliday' in table 'RPAlphalist75' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist75.PVNTHolidayColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVNTOvertime
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist75.PVNTOvertimeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVNTOvertime' in table 'RPAlphalist75' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist75.PVNTOvertimeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVNTND
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist75.PVNTNDColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVNTND' in table 'RPAlphalist75' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist75.PVNTNDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVNTHazard
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist75.PVNTHazardColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVNTHazard' in table 'RPAlphalist75' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist75.PVNTHazardColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVNT13THMonth
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist75.PVNT13THMonthColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVNT13THMonth' in table 'RPAlphalist75' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist75.PVNT13THMonthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVNTDeMinimis
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist75.PVNTDeMinimisColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVNTDeMinimis' in table 'RPAlphalist75' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist75.PVNTDeMinimisColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVNTContribution
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist75.PVNTContributionColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVNTContribution' in table 'RPAlphalist75' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist75.PVNTContributionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVNTOtherForm
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist75.PVNTOtherFormColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVNTOtherForm' in table 'RPAlphalist75' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist75.PVNTOtherFormColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVT13THMonth
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist75.PVT13THMonthColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVT13THMonth' in table 'RPAlphalist75' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist75.PVT13THMonthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVTOtherForm
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist75.PVTOtherFormColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVTOtherForm' in table 'RPAlphalist75' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist75.PVTOtherFormColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double BasicDay
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist75.BasicDayColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'BasicDay' in table 'RPAlphalist75' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist75.BasicDayColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double BasicMonth
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist75.BasicMonthColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'BasicMonth' in table 'RPAlphalist75' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist75.BasicMonthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double BasicYear
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist75.BasicYearColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'BasicYear' in table 'RPAlphalist75' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist75.BasicYearColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NTHoliday
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist75.NTHolidayColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTHoliday' in table 'RPAlphalist75' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist75.NTHolidayColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NTOvertime
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist75.NTOvertimeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTOvertime' in table 'RPAlphalist75' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist75.NTOvertimeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NTND
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist75.NTNDColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTND' in table 'RPAlphalist75' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist75.NTNDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NTHazard
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist75.NTHazardColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTHazard' in table 'RPAlphalist75' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist75.NTHazardColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NT13THMonth
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist75.NT13THMonthColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NT13THMonth' in table 'RPAlphalist75' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist75.NT13THMonthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NTDeMinimis
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist75.NTDeMinimisColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTDeMinimis' in table 'RPAlphalist75' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist75.NTDeMinimisColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NTContribution
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist75.NTContributionColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTContribution' in table 'RPAlphalist75' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist75.NTContributionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NTOtherForm
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist75.NTOtherFormColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTOtherForm' in table 'RPAlphalist75' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist75.NTOtherFormColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double T13THMonth
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist75.T13THMonthColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'T13THMonth' in table 'RPAlphalist75' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist75.T13THMonthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TOtherForm
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist75.TOtherFormColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'TOtherForm' in table 'RPAlphalist75' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist75.TOtherFormColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double Tax_Due
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist75.Tax_DueColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Tax_Due' in table 'RPAlphalist75' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist75.Tax_DueColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PTax_Withheld
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist75.PTax_WithheldColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PTax_Withheld' in table 'RPAlphalist75' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist75.PTax_WithheldColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double Tax_Withheld
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist75.Tax_WithheldColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Tax_Withheld' in table 'RPAlphalist75' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist75.Tax_WithheldColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal RPAlphalist75Row(DataRowBuilder rb)
			: base(rb)
		{
			tableRPAlphalist75 = (RPAlphalist75DataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isemployee_codeNull()
		{
			return IsNull(tableRPAlphalist75.employee_codeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setemployee_codeNull()
		{
			base[tableRPAlphalist75.employee_codeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVNTBasicNull()
		{
			return IsNull(tableRPAlphalist75.PVNTBasicColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVNTBasicNull()
		{
			base[tableRPAlphalist75.PVNTBasicColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVNTHolidayNull()
		{
			return IsNull(tableRPAlphalist75.PVNTHolidayColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVNTHolidayNull()
		{
			base[tableRPAlphalist75.PVNTHolidayColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVNTOvertimeNull()
		{
			return IsNull(tableRPAlphalist75.PVNTOvertimeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVNTOvertimeNull()
		{
			base[tableRPAlphalist75.PVNTOvertimeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVNTNDNull()
		{
			return IsNull(tableRPAlphalist75.PVNTNDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVNTNDNull()
		{
			base[tableRPAlphalist75.PVNTNDColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVNTHazardNull()
		{
			return IsNull(tableRPAlphalist75.PVNTHazardColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVNTHazardNull()
		{
			base[tableRPAlphalist75.PVNTHazardColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVNT13THMonthNull()
		{
			return IsNull(tableRPAlphalist75.PVNT13THMonthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVNT13THMonthNull()
		{
			base[tableRPAlphalist75.PVNT13THMonthColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVNTDeMinimisNull()
		{
			return IsNull(tableRPAlphalist75.PVNTDeMinimisColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVNTDeMinimisNull()
		{
			base[tableRPAlphalist75.PVNTDeMinimisColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVNTContributionNull()
		{
			return IsNull(tableRPAlphalist75.PVNTContributionColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVNTContributionNull()
		{
			base[tableRPAlphalist75.PVNTContributionColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVNTOtherFormNull()
		{
			return IsNull(tableRPAlphalist75.PVNTOtherFormColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVNTOtherFormNull()
		{
			base[tableRPAlphalist75.PVNTOtherFormColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVT13THMonthNull()
		{
			return IsNull(tableRPAlphalist75.PVT13THMonthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVT13THMonthNull()
		{
			base[tableRPAlphalist75.PVT13THMonthColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVTOtherFormNull()
		{
			return IsNull(tableRPAlphalist75.PVTOtherFormColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVTOtherFormNull()
		{
			base[tableRPAlphalist75.PVTOtherFormColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsBasicDayNull()
		{
			return IsNull(tableRPAlphalist75.BasicDayColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetBasicDayNull()
		{
			base[tableRPAlphalist75.BasicDayColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsBasicMonthNull()
		{
			return IsNull(tableRPAlphalist75.BasicMonthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetBasicMonthNull()
		{
			base[tableRPAlphalist75.BasicMonthColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsBasicYearNull()
		{
			return IsNull(tableRPAlphalist75.BasicYearColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetBasicYearNull()
		{
			base[tableRPAlphalist75.BasicYearColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNTHolidayNull()
		{
			return IsNull(tableRPAlphalist75.NTHolidayColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTHolidayNull()
		{
			base[tableRPAlphalist75.NTHolidayColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNTOvertimeNull()
		{
			return IsNull(tableRPAlphalist75.NTOvertimeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTOvertimeNull()
		{
			base[tableRPAlphalist75.NTOvertimeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNTNDNull()
		{
			return IsNull(tableRPAlphalist75.NTNDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTNDNull()
		{
			base[tableRPAlphalist75.NTNDColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNTHazardNull()
		{
			return IsNull(tableRPAlphalist75.NTHazardColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTHazardNull()
		{
			base[tableRPAlphalist75.NTHazardColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNT13THMonthNull()
		{
			return IsNull(tableRPAlphalist75.NT13THMonthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNT13THMonthNull()
		{
			base[tableRPAlphalist75.NT13THMonthColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNTDeMinimisNull()
		{
			return IsNull(tableRPAlphalist75.NTDeMinimisColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTDeMinimisNull()
		{
			base[tableRPAlphalist75.NTDeMinimisColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNTContributionNull()
		{
			return IsNull(tableRPAlphalist75.NTContributionColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTContributionNull()
		{
			base[tableRPAlphalist75.NTContributionColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNTOtherFormNull()
		{
			return IsNull(tableRPAlphalist75.NTOtherFormColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTOtherFormNull()
		{
			base[tableRPAlphalist75.NTOtherFormColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsT13THMonthNull()
		{
			return IsNull(tableRPAlphalist75.T13THMonthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetT13THMonthNull()
		{
			base[tableRPAlphalist75.T13THMonthColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTOtherFormNull()
		{
			return IsNull(tableRPAlphalist75.TOtherFormColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTOtherFormNull()
		{
			base[tableRPAlphalist75.TOtherFormColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTax_DueNull()
		{
			return IsNull(tableRPAlphalist75.Tax_DueColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTax_DueNull()
		{
			base[tableRPAlphalist75.Tax_DueColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPTax_WithheldNull()
		{
			return IsNull(tableRPAlphalist75.PTax_WithheldColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPTax_WithheldNull()
		{
			base[tableRPAlphalist75.PTax_WithheldColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTax_WithheldNull()
		{
			return IsNull(tableRPAlphalist75.Tax_WithheldColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTax_WithheldNull()
		{
			base[tableRPAlphalist75.Tax_WithheldColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class RPAlphalist73Row : DataRow
	{
		private RPAlphalist73DataTable tableRPAlphalist73;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public long employee_code
		{
			get
			{
				try
				{
					return Conversions.ToLong(base[tableRPAlphalist73.employee_codeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'employee_code' in table 'RPAlphalist73' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist73.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NT13THMonth
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist73.NT13THMonthColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NT13THMonth' in table 'RPAlphalist73' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist73.NT13THMonthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NTDeMinimis
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist73.NTDeMinimisColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTDeMinimis' in table 'RPAlphalist73' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist73.NTDeMinimisColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NTContribution
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist73.NTContributionColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTContribution' in table 'RPAlphalist73' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist73.NTContributionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NTOtherForm
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist73.NTOtherFormColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTOtherForm' in table 'RPAlphalist73' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist73.NTOtherFormColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TBasicSalary
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist73.TBasicSalaryColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'TBasicSalary' in table 'RPAlphalist73' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist73.TBasicSalaryColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double T13THMonth
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist73.T13THMonthColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'T13THMonth' in table 'RPAlphalist73' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist73.T13THMonthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TOtherForm
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist73.TOtherFormColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'TOtherForm' in table 'RPAlphalist73' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist73.TOtherFormColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double Tax_Due
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist73.Tax_DueColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Tax_Due' in table 'RPAlphalist73' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist73.Tax_DueColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double Tax_Withheld
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist73.Tax_WithheldColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Tax_Withheld' in table 'RPAlphalist73' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist73.Tax_WithheldColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal RPAlphalist73Row(DataRowBuilder rb)
			: base(rb)
		{
			tableRPAlphalist73 = (RPAlphalist73DataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isemployee_codeNull()
		{
			return IsNull(tableRPAlphalist73.employee_codeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setemployee_codeNull()
		{
			base[tableRPAlphalist73.employee_codeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNT13THMonthNull()
		{
			return IsNull(tableRPAlphalist73.NT13THMonthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNT13THMonthNull()
		{
			base[tableRPAlphalist73.NT13THMonthColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNTDeMinimisNull()
		{
			return IsNull(tableRPAlphalist73.NTDeMinimisColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTDeMinimisNull()
		{
			base[tableRPAlphalist73.NTDeMinimisColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNTContributionNull()
		{
			return IsNull(tableRPAlphalist73.NTContributionColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTContributionNull()
		{
			base[tableRPAlphalist73.NTContributionColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNTOtherFormNull()
		{
			return IsNull(tableRPAlphalist73.NTOtherFormColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTOtherFormNull()
		{
			base[tableRPAlphalist73.NTOtherFormColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTBasicSalaryNull()
		{
			return IsNull(tableRPAlphalist73.TBasicSalaryColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTBasicSalaryNull()
		{
			base[tableRPAlphalist73.TBasicSalaryColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsT13THMonthNull()
		{
			return IsNull(tableRPAlphalist73.T13THMonthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetT13THMonthNull()
		{
			base[tableRPAlphalist73.T13THMonthColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTOtherFormNull()
		{
			return IsNull(tableRPAlphalist73.TOtherFormColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTOtherFormNull()
		{
			base[tableRPAlphalist73.TOtherFormColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTax_DueNull()
		{
			return IsNull(tableRPAlphalist73.Tax_DueColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTax_DueNull()
		{
			base[tableRPAlphalist73.Tax_DueColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTax_WithheldNull()
		{
			return IsNull(tableRPAlphalist73.Tax_WithheldColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTax_WithheldNull()
		{
			base[tableRPAlphalist73.Tax_WithheldColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class RPAlphalist1Row : DataRow
	{
		private RPAlphalist1DataTable tableRPAlphalist1;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public long employee_code
		{
			get
			{
				try
				{
					return Conversions.ToLong(base[tableRPAlphalist1.employee_codeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'employee_code' in table 'RPAlphalist1' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist1.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVNT13THMonth
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist1.PVNT13THMonthColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVNT13THMonth' in table 'RPAlphalist1' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist1.PVNT13THMonthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVNTDeMinimis
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist1.PVNTDeMinimisColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVNTDeMinimis' in table 'RPAlphalist1' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist1.PVNTDeMinimisColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVNTContribution
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist1.PVNTContributionColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVNTContribution' in table 'RPAlphalist1' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist1.PVNTContributionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVNTOtherForm
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist1.PVNTOtherFormColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVNTOtherForm' in table 'RPAlphalist1' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist1.PVNTOtherFormColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVTBasicSalary
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist1.PVTBasicSalaryColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVTBasicSalary' in table 'RPAlphalist1' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist1.PVTBasicSalaryColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVT13THMonth
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist1.PVT13THMonthColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVT13THMonth' in table 'RPAlphalist1' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist1.PVT13THMonthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVTOtherForm
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist1.PVTOtherFormColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVTOtherForm' in table 'RPAlphalist1' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist1.PVTOtherFormColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PTax_Withheld
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist1.PTax_WithheldColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PTax_Withheld' in table 'RPAlphalist1' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist1.PTax_WithheldColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NTHoliday
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist1.NTHolidayColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTHoliday' in table 'RPAlphalist1' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist1.NTHolidayColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NTOvertime
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist1.NTOvertimeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTOvertime' in table 'RPAlphalist1' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist1.NTOvertimeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NTND
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist1.NTNDColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTND' in table 'RPAlphalist1' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist1.NTNDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NTHazard
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist1.NTHazardColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTHazard' in table 'RPAlphalist1' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist1.NTHazardColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NTBasicSalary
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist1.NTBasicSalaryColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTBasicSalary' in table 'RPAlphalist1' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist1.NTBasicSalaryColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NT13THMonth
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist1.NT13THMonthColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NT13THMonth' in table 'RPAlphalist1' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist1.NT13THMonthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NTDeMinimis
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist1.NTDeMinimisColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTDeMinimis' in table 'RPAlphalist1' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist1.NTDeMinimisColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NTContribution
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist1.NTContributionColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTContribution' in table 'RPAlphalist1' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist1.NTContributionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NTOtherForm
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist1.NTOtherFormColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTOtherForm' in table 'RPAlphalist1' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist1.NTOtherFormColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TBasicSalary
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist1.TBasicSalaryColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'TBasicSalary' in table 'RPAlphalist1' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist1.TBasicSalaryColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double T13THMonth
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist1.T13THMonthColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'T13THMonth' in table 'RPAlphalist1' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist1.T13THMonthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TOtherForm
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist1.TOtherFormColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'TOtherForm' in table 'RPAlphalist1' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist1.TOtherFormColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double Tax_Due
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist1.Tax_DueColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Tax_Due' in table 'RPAlphalist1' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist1.Tax_DueColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double Tax_Withheld
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist1.Tax_WithheldColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Tax_Withheld' in table 'RPAlphalist1' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist1.Tax_WithheldColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal RPAlphalist1Row(DataRowBuilder rb)
			: base(rb)
		{
			tableRPAlphalist1 = (RPAlphalist1DataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isemployee_codeNull()
		{
			return IsNull(tableRPAlphalist1.employee_codeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setemployee_codeNull()
		{
			base[tableRPAlphalist1.employee_codeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVNT13THMonthNull()
		{
			return IsNull(tableRPAlphalist1.PVNT13THMonthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVNT13THMonthNull()
		{
			base[tableRPAlphalist1.PVNT13THMonthColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVNTDeMinimisNull()
		{
			return IsNull(tableRPAlphalist1.PVNTDeMinimisColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVNTDeMinimisNull()
		{
			base[tableRPAlphalist1.PVNTDeMinimisColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVNTContributionNull()
		{
			return IsNull(tableRPAlphalist1.PVNTContributionColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVNTContributionNull()
		{
			base[tableRPAlphalist1.PVNTContributionColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVNTOtherFormNull()
		{
			return IsNull(tableRPAlphalist1.PVNTOtherFormColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVNTOtherFormNull()
		{
			base[tableRPAlphalist1.PVNTOtherFormColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVTBasicSalaryNull()
		{
			return IsNull(tableRPAlphalist1.PVTBasicSalaryColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVTBasicSalaryNull()
		{
			base[tableRPAlphalist1.PVTBasicSalaryColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVT13THMonthNull()
		{
			return IsNull(tableRPAlphalist1.PVT13THMonthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVT13THMonthNull()
		{
			base[tableRPAlphalist1.PVT13THMonthColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVTOtherFormNull()
		{
			return IsNull(tableRPAlphalist1.PVTOtherFormColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVTOtherFormNull()
		{
			base[tableRPAlphalist1.PVTOtherFormColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPTax_WithheldNull()
		{
			return IsNull(tableRPAlphalist1.PTax_WithheldColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPTax_WithheldNull()
		{
			base[tableRPAlphalist1.PTax_WithheldColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNTHolidayNull()
		{
			return IsNull(tableRPAlphalist1.NTHolidayColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTHolidayNull()
		{
			base[tableRPAlphalist1.NTHolidayColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNTOvertimeNull()
		{
			return IsNull(tableRPAlphalist1.NTOvertimeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTOvertimeNull()
		{
			base[tableRPAlphalist1.NTOvertimeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNTNDNull()
		{
			return IsNull(tableRPAlphalist1.NTNDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTNDNull()
		{
			base[tableRPAlphalist1.NTNDColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNTHazardNull()
		{
			return IsNull(tableRPAlphalist1.NTHazardColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTHazardNull()
		{
			base[tableRPAlphalist1.NTHazardColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNTBasicSalaryNull()
		{
			return IsNull(tableRPAlphalist1.NTBasicSalaryColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTBasicSalaryNull()
		{
			base[tableRPAlphalist1.NTBasicSalaryColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNT13THMonthNull()
		{
			return IsNull(tableRPAlphalist1.NT13THMonthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNT13THMonthNull()
		{
			base[tableRPAlphalist1.NT13THMonthColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNTDeMinimisNull()
		{
			return IsNull(tableRPAlphalist1.NTDeMinimisColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTDeMinimisNull()
		{
			base[tableRPAlphalist1.NTDeMinimisColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNTContributionNull()
		{
			return IsNull(tableRPAlphalist1.NTContributionColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTContributionNull()
		{
			base[tableRPAlphalist1.NTContributionColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNTOtherFormNull()
		{
			return IsNull(tableRPAlphalist1.NTOtherFormColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTOtherFormNull()
		{
			base[tableRPAlphalist1.NTOtherFormColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTBasicSalaryNull()
		{
			return IsNull(tableRPAlphalist1.TBasicSalaryColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTBasicSalaryNull()
		{
			base[tableRPAlphalist1.TBasicSalaryColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsT13THMonthNull()
		{
			return IsNull(tableRPAlphalist1.T13THMonthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetT13THMonthNull()
		{
			base[tableRPAlphalist1.T13THMonthColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTOtherFormNull()
		{
			return IsNull(tableRPAlphalist1.TOtherFormColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTOtherFormNull()
		{
			base[tableRPAlphalist1.TOtherFormColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTax_DueNull()
		{
			return IsNull(tableRPAlphalist1.Tax_DueColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTax_DueNull()
		{
			base[tableRPAlphalist1.Tax_DueColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTax_WithheldNull()
		{
			return IsNull(tableRPAlphalist1.Tax_WithheldColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTax_WithheldNull()
		{
			base[tableRPAlphalist1.Tax_WithheldColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class RPAlphalist2Row : DataRow
	{
		private RPAlphalist2DataTable tableRPAlphalist2;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public long employee_code
		{
			get
			{
				try
				{
					return Conversions.ToLong(base[tableRPAlphalist2.employee_codeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'employee_code' in table 'RPAlphalist2' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist2.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVNTBasic
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist2.PVNTBasicColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVNTBasic' in table 'RPAlphalist2' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist2.PVNTBasicColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVNTHoliday
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist2.PVNTHolidayColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVNTHoliday' in table 'RPAlphalist2' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist2.PVNTHolidayColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVNTOvertime
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist2.PVNTOvertimeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVNTOvertime' in table 'RPAlphalist2' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist2.PVNTOvertimeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVNTND
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist2.PVNTNDColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVNTND' in table 'RPAlphalist2' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist2.PVNTNDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVNTHazard
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist2.PVNTHazardColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVNTHazard' in table 'RPAlphalist2' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist2.PVNTHazardColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVNT13THMonth
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist2.PVNT13THMonthColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVNT13THMonth' in table 'RPAlphalist2' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist2.PVNT13THMonthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVNTDeMinimis
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist2.PVNTDeMinimisColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVNTDeMinimis' in table 'RPAlphalist2' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist2.PVNTDeMinimisColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVNTContribution
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist2.PVNTContributionColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVNTContribution' in table 'RPAlphalist2' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist2.PVNTContributionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVNTOtherForm
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist2.PVNTOtherFormColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVNTOtherForm' in table 'RPAlphalist2' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist2.PVNTOtherFormColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVT13THMonth
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist2.PVT13THMonthColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVT13THMonth' in table 'RPAlphalist2' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist2.PVT13THMonthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PVTOtherForm
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist2.PVTOtherFormColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PVTOtherForm' in table 'RPAlphalist2' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist2.PVTOtherFormColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double BasicDay
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist2.BasicDayColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'BasicDay' in table 'RPAlphalist2' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist2.BasicDayColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double BasicMonth
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist2.BasicMonthColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'BasicMonth' in table 'RPAlphalist2' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist2.BasicMonthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double BasicYear
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist2.BasicYearColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'BasicYear' in table 'RPAlphalist2' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist2.BasicYearColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NTHoliday
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist2.NTHolidayColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTHoliday' in table 'RPAlphalist2' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist2.NTHolidayColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NTOvertime
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist2.NTOvertimeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTOvertime' in table 'RPAlphalist2' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist2.NTOvertimeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NTND
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist2.NTNDColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTND' in table 'RPAlphalist2' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist2.NTNDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NTHazard
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist2.NTHazardColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTHazard' in table 'RPAlphalist2' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist2.NTHazardColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NTBasicSalary
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist2.NTBasicSalaryColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTBasicSalary' in table 'RPAlphalist2' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist2.NTBasicSalaryColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NT13THMonth
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist2.NT13THMonthColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NT13THMonth' in table 'RPAlphalist2' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist2.NT13THMonthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NTDeMinimis
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist2.NTDeMinimisColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTDeMinimis' in table 'RPAlphalist2' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist2.NTDeMinimisColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NTContribution
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist2.NTContributionColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTContribution' in table 'RPAlphalist2' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist2.NTContributionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double NTOtherForm
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist2.NTOtherFormColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTOtherForm' in table 'RPAlphalist2' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist2.NTOtherFormColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double T13THMonth
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist2.T13THMonthColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'T13THMonth' in table 'RPAlphalist2' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist2.T13THMonthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double TOtherForm
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist2.TOtherFormColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'TOtherForm' in table 'RPAlphalist2' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist2.TOtherFormColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double Tax_Due
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist2.Tax_DueColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Tax_Due' in table 'RPAlphalist2' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist2.Tax_DueColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double PTax_Withheld
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist2.PTax_WithheldColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PTax_Withheld' in table 'RPAlphalist2' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist2.PTax_WithheldColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public double Tax_Withheld
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableRPAlphalist2.Tax_WithheldColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Tax_Withheld' in table 'RPAlphalist2' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPAlphalist2.Tax_WithheldColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal RPAlphalist2Row(DataRowBuilder rb)
			: base(rb)
		{
			tableRPAlphalist2 = (RPAlphalist2DataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isemployee_codeNull()
		{
			return IsNull(tableRPAlphalist2.employee_codeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setemployee_codeNull()
		{
			base[tableRPAlphalist2.employee_codeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVNTBasicNull()
		{
			return IsNull(tableRPAlphalist2.PVNTBasicColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVNTBasicNull()
		{
			base[tableRPAlphalist2.PVNTBasicColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVNTHolidayNull()
		{
			return IsNull(tableRPAlphalist2.PVNTHolidayColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVNTHolidayNull()
		{
			base[tableRPAlphalist2.PVNTHolidayColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVNTOvertimeNull()
		{
			return IsNull(tableRPAlphalist2.PVNTOvertimeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVNTOvertimeNull()
		{
			base[tableRPAlphalist2.PVNTOvertimeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVNTNDNull()
		{
			return IsNull(tableRPAlphalist2.PVNTNDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVNTNDNull()
		{
			base[tableRPAlphalist2.PVNTNDColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVNTHazardNull()
		{
			return IsNull(tableRPAlphalist2.PVNTHazardColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVNTHazardNull()
		{
			base[tableRPAlphalist2.PVNTHazardColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVNT13THMonthNull()
		{
			return IsNull(tableRPAlphalist2.PVNT13THMonthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVNT13THMonthNull()
		{
			base[tableRPAlphalist2.PVNT13THMonthColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVNTDeMinimisNull()
		{
			return IsNull(tableRPAlphalist2.PVNTDeMinimisColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVNTDeMinimisNull()
		{
			base[tableRPAlphalist2.PVNTDeMinimisColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVNTContributionNull()
		{
			return IsNull(tableRPAlphalist2.PVNTContributionColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVNTContributionNull()
		{
			base[tableRPAlphalist2.PVNTContributionColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVNTOtherFormNull()
		{
			return IsNull(tableRPAlphalist2.PVNTOtherFormColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVNTOtherFormNull()
		{
			base[tableRPAlphalist2.PVNTOtherFormColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVT13THMonthNull()
		{
			return IsNull(tableRPAlphalist2.PVT13THMonthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVT13THMonthNull()
		{
			base[tableRPAlphalist2.PVT13THMonthColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPVTOtherFormNull()
		{
			return IsNull(tableRPAlphalist2.PVTOtherFormColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPVTOtherFormNull()
		{
			base[tableRPAlphalist2.PVTOtherFormColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsBasicDayNull()
		{
			return IsNull(tableRPAlphalist2.BasicDayColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetBasicDayNull()
		{
			base[tableRPAlphalist2.BasicDayColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsBasicMonthNull()
		{
			return IsNull(tableRPAlphalist2.BasicMonthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetBasicMonthNull()
		{
			base[tableRPAlphalist2.BasicMonthColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsBasicYearNull()
		{
			return IsNull(tableRPAlphalist2.BasicYearColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetBasicYearNull()
		{
			base[tableRPAlphalist2.BasicYearColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNTHolidayNull()
		{
			return IsNull(tableRPAlphalist2.NTHolidayColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTHolidayNull()
		{
			base[tableRPAlphalist2.NTHolidayColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNTOvertimeNull()
		{
			return IsNull(tableRPAlphalist2.NTOvertimeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTOvertimeNull()
		{
			base[tableRPAlphalist2.NTOvertimeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNTNDNull()
		{
			return IsNull(tableRPAlphalist2.NTNDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTNDNull()
		{
			base[tableRPAlphalist2.NTNDColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNTHazardNull()
		{
			return IsNull(tableRPAlphalist2.NTHazardColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTHazardNull()
		{
			base[tableRPAlphalist2.NTHazardColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNTBasicSalaryNull()
		{
			return IsNull(tableRPAlphalist2.NTBasicSalaryColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTBasicSalaryNull()
		{
			base[tableRPAlphalist2.NTBasicSalaryColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNT13THMonthNull()
		{
			return IsNull(tableRPAlphalist2.NT13THMonthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNT13THMonthNull()
		{
			base[tableRPAlphalist2.NT13THMonthColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNTDeMinimisNull()
		{
			return IsNull(tableRPAlphalist2.NTDeMinimisColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTDeMinimisNull()
		{
			base[tableRPAlphalist2.NTDeMinimisColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNTContributionNull()
		{
			return IsNull(tableRPAlphalist2.NTContributionColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTContributionNull()
		{
			base[tableRPAlphalist2.NTContributionColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNTOtherFormNull()
		{
			return IsNull(tableRPAlphalist2.NTOtherFormColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTOtherFormNull()
		{
			base[tableRPAlphalist2.NTOtherFormColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsT13THMonthNull()
		{
			return IsNull(tableRPAlphalist2.T13THMonthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetT13THMonthNull()
		{
			base[tableRPAlphalist2.T13THMonthColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTOtherFormNull()
		{
			return IsNull(tableRPAlphalist2.TOtherFormColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTOtherFormNull()
		{
			base[tableRPAlphalist2.TOtherFormColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTax_DueNull()
		{
			return IsNull(tableRPAlphalist2.Tax_DueColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTax_DueNull()
		{
			base[tableRPAlphalist2.Tax_DueColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPTax_WithheldNull()
		{
			return IsNull(tableRPAlphalist2.PTax_WithheldColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPTax_WithheldNull()
		{
			base[tableRPAlphalist2.PTax_WithheldColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTax_WithheldNull()
		{
			return IsNull(tableRPAlphalist2.Tax_WithheldColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTax_WithheldNull()
		{
			base[tableRPAlphalist2.Tax_WithheldColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class EmployeeRowChangeEvent : EventArgs
	{
		private EmployeeRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EmployeeRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EmployeeRowChangeEvent(EmployeeRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class RPAlphalist71RowChangeEvent : EventArgs
	{
		private RPAlphalist71Row eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist71Row Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist71RowChangeEvent(RPAlphalist71Row row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class EmployeeCalendarRowChangeEvent : EventArgs
	{
		private EmployeeCalendarRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EmployeeCalendarRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public EmployeeCalendarRowChangeEvent(EmployeeCalendarRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class RPAlphalist74RowChangeEvent : EventArgs
	{
		private RPAlphalist74Row eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist74Row Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist74RowChangeEvent(RPAlphalist74Row row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class RPAlphalist75RowChangeEvent : EventArgs
	{
		private RPAlphalist75Row eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist75Row Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist75RowChangeEvent(RPAlphalist75Row row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class RPAlphalist73RowChangeEvent : EventArgs
	{
		private RPAlphalist73Row eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist73Row Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist73RowChangeEvent(RPAlphalist73Row row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class RPAlphalist1RowChangeEvent : EventArgs
	{
		private RPAlphalist1Row eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist1Row Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist1RowChangeEvent(RPAlphalist1Row row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class RPAlphalist2RowChangeEvent : EventArgs
	{
		private RPAlphalist2Row eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist2Row Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPAlphalist2RowChangeEvent(RPAlphalist2Row row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private EmployeeDataTable tableEmployee;

	private RPAlphalist71DataTable tableRPAlphalist71;

	private EmployeeCalendarDataTable tableEmployeeCalendar;

	private RPAlphalist74DataTable tableRPAlphalist74;

	private RPAlphalist75DataTable tableRPAlphalist75;

	private RPAlphalist73DataTable tableRPAlphalist73;

	private RPAlphalist1DataTable tableRPAlphalist1;

	private RPAlphalist2DataTable tableRPAlphalist2;

	private SchemaSerializationMode _schemaSerializationMode;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public EmployeeDataTable Employee => tableEmployee;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public RPAlphalist71DataTable RPAlphalist71 => tableRPAlphalist71;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public EmployeeCalendarDataTable EmployeeCalendar => tableEmployeeCalendar;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public RPAlphalist74DataTable RPAlphalist74 => tableRPAlphalist74;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public RPAlphalist75DataTable RPAlphalist75 => tableRPAlphalist75;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public RPAlphalist73DataTable RPAlphalist73 => tableRPAlphalist73;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public RPAlphalist1DataTable RPAlphalist1 => tableRPAlphalist1;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public RPAlphalist2DataTable RPAlphalist2 => tableRPAlphalist2;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	public override SchemaSerializationMode SchemaSerializationMode
	{
		get
		{
			return _schemaSerializationMode;
		}
		set
		{
			_schemaSerializationMode = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public new DataTableCollection Tables => base.Tables;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public new DataRelationCollection Relations => base.Relations;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public DSReportAlphalist()
	{
		_schemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		BeginInit();
		InitClass();
		CollectionChangeEventHandler value = SchemaChanged;
		base.Tables.CollectionChanged += value;
		base.Relations.CollectionChanged += value;
		EndInit();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected DSReportAlphalist(SerializationInfo info, StreamingContext context)
		: base(info, context, ConstructSchema: false)
	{
		_schemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		if (IsBinarySerialized(info, context))
		{
			InitVars(initTable: false);
			CollectionChangeEventHandler value = SchemaChanged;
			Tables.CollectionChanged += value;
			Relations.CollectionChanged += value;
			return;
		}
		string s = Conversions.ToString(info.GetValue("XmlSchema", typeof(string)));
		if (DetermineSchemaSerializationMode(info, context) == SchemaSerializationMode.IncludeSchema)
		{
			DataSet dataSet = new DataSet();
			dataSet.ReadXmlSchema(new XmlTextReader(new StringReader(s)));
			if (dataSet.Tables["Employee"] != null)
			{
				base.Tables.Add(new EmployeeDataTable(dataSet.Tables["Employee"]));
			}
			if (dataSet.Tables["RPAlphalist71"] != null)
			{
				base.Tables.Add(new RPAlphalist71DataTable(dataSet.Tables["RPAlphalist71"]));
			}
			if (dataSet.Tables["EmployeeCalendar"] != null)
			{
				base.Tables.Add(new EmployeeCalendarDataTable(dataSet.Tables["EmployeeCalendar"]));
			}
			if (dataSet.Tables["RPAlphalist74"] != null)
			{
				base.Tables.Add(new RPAlphalist74DataTable(dataSet.Tables["RPAlphalist74"]));
			}
			if (dataSet.Tables["RPAlphalist75"] != null)
			{
				base.Tables.Add(new RPAlphalist75DataTable(dataSet.Tables["RPAlphalist75"]));
			}
			if (dataSet.Tables["RPAlphalist73"] != null)
			{
				base.Tables.Add(new RPAlphalist73DataTable(dataSet.Tables["RPAlphalist73"]));
			}
			if (dataSet.Tables["RPAlphalist1"] != null)
			{
				base.Tables.Add(new RPAlphalist1DataTable(dataSet.Tables["RPAlphalist1"]));
			}
			if (dataSet.Tables["RPAlphalist2"] != null)
			{
				base.Tables.Add(new RPAlphalist2DataTable(dataSet.Tables["RPAlphalist2"]));
			}
			DataSetName = dataSet.DataSetName;
			Prefix = dataSet.Prefix;
			Namespace = dataSet.Namespace;
			Locale = dataSet.Locale;
			CaseSensitive = dataSet.CaseSensitive;
			EnforceConstraints = dataSet.EnforceConstraints;
			Merge(dataSet, preserveChanges: false, MissingSchemaAction.Add);
			InitVars();
		}
		else
		{
			ReadXmlSchema(new XmlTextReader(new StringReader(s)));
		}
		GetSerializationData(info, context);
		CollectionChangeEventHandler value2 = SchemaChanged;
		base.Tables.CollectionChanged += value2;
		Relations.CollectionChanged += value2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override void InitializeDerivedDataSet()
	{
		BeginInit();
		InitClass();
		EndInit();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public override DataSet Clone()
	{
		DSReportAlphalist dSReportAlphalist = (DSReportAlphalist)base.Clone();
		dSReportAlphalist.InitVars();
		dSReportAlphalist.SchemaSerializationMode = SchemaSerializationMode;
		return dSReportAlphalist;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override bool ShouldSerializeTables()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override bool ShouldSerializeRelations()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override void ReadXmlSerializable(XmlReader reader)
	{
		if (DetermineSchemaSerializationMode(reader) == SchemaSerializationMode.IncludeSchema)
		{
			Reset();
			DataSet dataSet = new DataSet();
			dataSet.ReadXml(reader);
			if (dataSet.Tables["Employee"] != null)
			{
				base.Tables.Add(new EmployeeDataTable(dataSet.Tables["Employee"]));
			}
			if (dataSet.Tables["RPAlphalist71"] != null)
			{
				base.Tables.Add(new RPAlphalist71DataTable(dataSet.Tables["RPAlphalist71"]));
			}
			if (dataSet.Tables["EmployeeCalendar"] != null)
			{
				base.Tables.Add(new EmployeeCalendarDataTable(dataSet.Tables["EmployeeCalendar"]));
			}
			if (dataSet.Tables["RPAlphalist74"] != null)
			{
				base.Tables.Add(new RPAlphalist74DataTable(dataSet.Tables["RPAlphalist74"]));
			}
			if (dataSet.Tables["RPAlphalist75"] != null)
			{
				base.Tables.Add(new RPAlphalist75DataTable(dataSet.Tables["RPAlphalist75"]));
			}
			if (dataSet.Tables["RPAlphalist73"] != null)
			{
				base.Tables.Add(new RPAlphalist73DataTable(dataSet.Tables["RPAlphalist73"]));
			}
			if (dataSet.Tables["RPAlphalist1"] != null)
			{
				base.Tables.Add(new RPAlphalist1DataTable(dataSet.Tables["RPAlphalist1"]));
			}
			if (dataSet.Tables["RPAlphalist2"] != null)
			{
				base.Tables.Add(new RPAlphalist2DataTable(dataSet.Tables["RPAlphalist2"]));
			}
			DataSetName = dataSet.DataSetName;
			Prefix = dataSet.Prefix;
			Namespace = dataSet.Namespace;
			Locale = dataSet.Locale;
			CaseSensitive = dataSet.CaseSensitive;
			EnforceConstraints = dataSet.EnforceConstraints;
			Merge(dataSet, preserveChanges: false, MissingSchemaAction.Add);
			InitVars();
		}
		else
		{
			ReadXml(reader);
			InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override XmlSchema GetSchemaSerializable()
	{
		MemoryStream memoryStream = new MemoryStream();
		WriteXmlSchema(new XmlTextWriter(memoryStream, null));
		memoryStream.Position = 0L;
		return XmlSchema.Read(new XmlTextReader(memoryStream), null);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	internal void InitVars()
	{
		InitVars(initTable: true);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	internal void InitVars(bool initTable)
	{
		tableEmployee = (EmployeeDataTable)base.Tables["Employee"];
		if (initTable && tableEmployee != null)
		{
			tableEmployee.InitVars();
		}
		tableRPAlphalist71 = (RPAlphalist71DataTable)base.Tables["RPAlphalist71"];
		if (initTable && tableRPAlphalist71 != null)
		{
			tableRPAlphalist71.InitVars();
		}
		tableEmployeeCalendar = (EmployeeCalendarDataTable)base.Tables["EmployeeCalendar"];
		if (initTable && tableEmployeeCalendar != null)
		{
			tableEmployeeCalendar.InitVars();
		}
		tableRPAlphalist74 = (RPAlphalist74DataTable)base.Tables["RPAlphalist74"];
		if (initTable && tableRPAlphalist74 != null)
		{
			tableRPAlphalist74.InitVars();
		}
		tableRPAlphalist75 = (RPAlphalist75DataTable)base.Tables["RPAlphalist75"];
		if (initTable && tableRPAlphalist75 != null)
		{
			tableRPAlphalist75.InitVars();
		}
		tableRPAlphalist73 = (RPAlphalist73DataTable)base.Tables["RPAlphalist73"];
		if (initTable && tableRPAlphalist73 != null)
		{
			tableRPAlphalist73.InitVars();
		}
		tableRPAlphalist1 = (RPAlphalist1DataTable)base.Tables["RPAlphalist1"];
		if (initTable && tableRPAlphalist1 != null)
		{
			tableRPAlphalist1.InitVars();
		}
		tableRPAlphalist2 = (RPAlphalist2DataTable)base.Tables["RPAlphalist2"];
		if (initTable && tableRPAlphalist2 != null)
		{
			tableRPAlphalist2.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		DataSetName = "DSReportAlphalist";
		Prefix = "";
		Namespace = "http://tempuri.org/DSReportAlphalist.xsd";
		EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableEmployee = new EmployeeDataTable();
		base.Tables.Add(tableEmployee);
		tableRPAlphalist71 = new RPAlphalist71DataTable();
		base.Tables.Add(tableRPAlphalist71);
		tableEmployeeCalendar = new EmployeeCalendarDataTable();
		base.Tables.Add(tableEmployeeCalendar);
		tableRPAlphalist74 = new RPAlphalist74DataTable();
		base.Tables.Add(tableRPAlphalist74);
		tableRPAlphalist75 = new RPAlphalist75DataTable();
		base.Tables.Add(tableRPAlphalist75);
		tableRPAlphalist73 = new RPAlphalist73DataTable();
		base.Tables.Add(tableRPAlphalist73);
		tableRPAlphalist1 = new RPAlphalist1DataTable();
		base.Tables.Add(tableRPAlphalist1);
		tableRPAlphalist2 = new RPAlphalist2DataTable();
		base.Tables.Add(tableRPAlphalist2);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeEmployee()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeRPAlphalist71()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeEmployeeCalendar()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeRPAlphalist74()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeRPAlphalist75()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeRPAlphalist73()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeRPAlphalist1()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeRPAlphalist2()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void SchemaChanged(object sender, CollectionChangeEventArgs e)
	{
		if (e.Action == CollectionChangeAction.Remove)
		{
			InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public static XmlSchemaComplexType GetTypedDataSetSchema(XmlSchemaSet xs)
	{
		DSReportAlphalist dSReportAlphalist = new DSReportAlphalist();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = dSReportAlphalist.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = dSReportAlphalist.GetSchemaSerializable();
		if (xs.Contains(schemaSerializable.TargetNamespace))
		{
			MemoryStream memoryStream = new MemoryStream();
			MemoryStream memoryStream2 = new MemoryStream();
			try
			{
				schemaSerializable.Write(memoryStream);
				IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
				while (enumerator.MoveNext())
				{
					XmlSchema xmlSchema = (XmlSchema)enumerator.Current;
					memoryStream2.SetLength(0L);
					xmlSchema.Write(memoryStream2);
					if (memoryStream.Length == memoryStream2.Length)
					{
						memoryStream.Position = 0L;
						memoryStream2.Position = 0L;
						while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
						{
						}
						if (memoryStream.Position == memoryStream.Length)
						{
							return xmlSchemaComplexType;
						}
					}
				}
			}
			finally
			{
				memoryStream?.Close();
				memoryStream2?.Close();
			}
		}
		xs.Add(schemaSerializable);
		return xmlSchemaComplexType;
	}
}
