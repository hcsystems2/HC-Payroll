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
[XmlRoot("DSReportListing")]
[HelpKeyword("vs.data.DataSet")]
public class DSReportListing : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void BenefitRowChangeEventHandler(object sender, BenefitRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void AdjustmentRowChangeEventHandler(object sender, AdjustmentRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void Employee_SummaryRowChangeEventHandler(object sender, Employee_SummaryRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void Employee_Salary_RateRowChangeEventHandler(object sender, Employee_Salary_RateRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void Employee_EmploymentRowChangeEventHandler(object sender, Employee_EmploymentRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void Employee_DeMinimis_BenefitRowChangeEventHandler(object sender, Employee_DeMinimis_BenefitRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void UtilityRowChangeEventHandler(object sender, UtilityRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void ItemRowChangeEventHandler(object sender, ItemRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void Employee_NameRowChangeEventHandler(object sender, Employee_NameRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void Employee_DeMinimis_Per_DayRowChangeEventHandler(object sender, Employee_DeMinimis_Per_DayRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void Employee_DeMinimis_Per_SemiRowChangeEventHandler(object sender, Employee_DeMinimis_Per_SemiRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void Employee_DeMinimis_Per_MonthRowChangeEventHandler(object sender, Employee_DeMinimis_Per_MonthRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void Employee_ReferenceRowChangeEventHandler(object sender, Employee_ReferenceRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void Employee_DeMinimis_Per_Day_RatioRowChangeEventHandler(object sender, Employee_DeMinimis_Per_Day_RatioRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void Employee_DeMinimis_Per_Holiday_RatioRowChangeEventHandler(object sender, Employee_DeMinimis_Per_Holiday_RatioRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void Employee_Benefit_Per_DayRowChangeEventHandler(object sender, Employee_Benefit_Per_DayRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void Employee_Benefit_Per_Day_RatioRowChangeEventHandler(object sender, Employee_Benefit_Per_Day_RatioRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void Employee_Benefit_Per_SemiRowChangeEventHandler(object sender, Employee_Benefit_Per_SemiRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void Employee_Benefit_Per_MonthRowChangeEventHandler(object sender, Employee_Benefit_Per_MonthRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void Employee_Benefit_Per_Holiday_RatioRowChangeEventHandler(object sender, Employee_Benefit_Per_Holiday_RatioRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void Employee_Benefit_UO_Per_DayRowChangeEventHandler(object sender, Employee_Benefit_UO_Per_DayRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void Employee_Benefit_UO_Per_Day_RatioRowChangeEventHandler(object sender, Employee_Benefit_UO_Per_Day_RatioRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void Employee_Benefit_UO_Per_MonthRowChangeEventHandler(object sender, Employee_Benefit_UO_Per_MonthRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void Employee_Benefit_UO_Per_SemiRowChangeEventHandler(object sender, Employee_Benefit_UO_Per_SemiRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void Employee_Benefit_UO_Per_Holiday_RatioRowChangeEventHandler(object sender, Employee_Benefit_UO_Per_Holiday_RatioRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class BenefitDataTable : TypedTableBase<BenefitRow>
	{
		private DataColumn columncode;

		private DataColumn columnname;

		private DataColumn columntype;

		private DataColumn columntype_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn codeColumn => columncode;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn nameColumn => columnname;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn typeColumn => columntype;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn type_nameColumn => columntype_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public BenefitRow this[int index] => (BenefitRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event BenefitRowChangeEventHandler BenefitRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event BenefitRowChangeEventHandler BenefitRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event BenefitRowChangeEventHandler BenefitRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event BenefitRowChangeEventHandler BenefitRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public BenefitDataTable()
		{
			TableName = "Benefit";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal BenefitDataTable(DataTable table)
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected BenefitDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddBenefitRow(BenefitRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public BenefitRow AddBenefitRow(long code, string name, string type, string type_name)
		{
			BenefitRow benefitRow = (BenefitRow)NewRow();
			object[] itemArray = new object[4] { code, name, type, type_name };
			benefitRow.ItemArray = itemArray;
			Rows.Add(benefitRow);
			return benefitRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public BenefitRow FindBycode(long code)
		{
			return (BenefitRow)Rows.Find(new object[1] { code });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			BenefitDataTable benefitDataTable = (BenefitDataTable)base.Clone();
			benefitDataTable.InitVars();
			return benefitDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new BenefitDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columncode = Columns["code"];
			columnname = Columns["name"];
			columntype = Columns["type"];
			columntype_name = Columns["type_name"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columncode = new DataColumn("code", typeof(long), null, MappingType.Element);
			Columns.Add(columncode);
			columnname = new DataColumn("name", typeof(string), null, MappingType.Element);
			Columns.Add(columnname);
			columntype = new DataColumn("type", typeof(string), null, MappingType.Element);
			Columns.Add(columntype);
			columntype_name = new DataColumn("type_name", typeof(string), null, MappingType.Element);
			Columns.Add(columntype_name);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columncode }, isPrimaryKey: true));
			columncode.AllowDBNull = false;
			columncode.Unique = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public BenefitRow NewBenefitRow()
		{
			return (BenefitRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new BenefitRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(BenefitRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (BenefitRowChanged != null)
			{
				BenefitRowChanged?.Invoke(this, new BenefitRowChangeEvent((BenefitRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (BenefitRowChanging != null)
			{
				BenefitRowChanging?.Invoke(this, new BenefitRowChangeEvent((BenefitRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (BenefitRowDeleted != null)
			{
				BenefitRowDeleted?.Invoke(this, new BenefitRowChangeEvent((BenefitRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (BenefitRowDeleting != null)
			{
				BenefitRowDeleting?.Invoke(this, new BenefitRowChangeEvent((BenefitRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveBenefitRow(BenefitRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportListing dSReportListing = new DSReportListing();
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
			xmlSchemaAttribute.FixedValue = dSReportListing.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "BenefitDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportListing.GetSchemaSerializable();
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
	public class AdjustmentDataTable : TypedTableBase<AdjustmentRow>
	{
		private DataColumn columncode;

		private DataColumn columnname;

		private DataColumn columntype;

		private DataColumn columntype_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn codeColumn => columncode;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn nameColumn => columnname;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn typeColumn => columntype;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn type_nameColumn => columntype_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public AdjustmentRow this[int index] => (AdjustmentRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event AdjustmentRowChangeEventHandler AdjustmentRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event AdjustmentRowChangeEventHandler AdjustmentRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event AdjustmentRowChangeEventHandler AdjustmentRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event AdjustmentRowChangeEventHandler AdjustmentRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public AdjustmentDataTable()
		{
			TableName = "Adjustment";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal AdjustmentDataTable(DataTable table)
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected AdjustmentDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddAdjustmentRow(AdjustmentRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public AdjustmentRow AddAdjustmentRow(long code, string name, string type, string type_name)
		{
			AdjustmentRow adjustmentRow = (AdjustmentRow)NewRow();
			object[] itemArray = new object[4] { code, name, type, type_name };
			adjustmentRow.ItemArray = itemArray;
			Rows.Add(adjustmentRow);
			return adjustmentRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public AdjustmentRow FindBycode(long code)
		{
			return (AdjustmentRow)Rows.Find(new object[1] { code });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			AdjustmentDataTable adjustmentDataTable = (AdjustmentDataTable)base.Clone();
			adjustmentDataTable.InitVars();
			return adjustmentDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new AdjustmentDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columncode = Columns["code"];
			columnname = Columns["name"];
			columntype = Columns["type"];
			columntype_name = Columns["type_name"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columncode = new DataColumn("code", typeof(long), null, MappingType.Element);
			Columns.Add(columncode);
			columnname = new DataColumn("name", typeof(string), null, MappingType.Element);
			Columns.Add(columnname);
			columntype = new DataColumn("type", typeof(string), null, MappingType.Element);
			Columns.Add(columntype);
			columntype_name = new DataColumn("type_name", typeof(string), null, MappingType.Element);
			Columns.Add(columntype_name);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columncode }, isPrimaryKey: true));
			columncode.AllowDBNull = false;
			columncode.Unique = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public AdjustmentRow NewAdjustmentRow()
		{
			return (AdjustmentRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new AdjustmentRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(AdjustmentRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (AdjustmentRowChanged != null)
			{
				AdjustmentRowChanged?.Invoke(this, new AdjustmentRowChangeEvent((AdjustmentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (AdjustmentRowChanging != null)
			{
				AdjustmentRowChanging?.Invoke(this, new AdjustmentRowChangeEvent((AdjustmentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (AdjustmentRowDeleted != null)
			{
				AdjustmentRowDeleted?.Invoke(this, new AdjustmentRowChangeEvent((AdjustmentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (AdjustmentRowDeleting != null)
			{
				AdjustmentRowDeleting?.Invoke(this, new AdjustmentRowChangeEvent((AdjustmentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveAdjustmentRow(AdjustmentRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportListing dSReportListing = new DSReportListing();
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
			xmlSchemaAttribute.FixedValue = dSReportListing.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "AdjustmentDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportListing.GetSchemaSerializable();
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
	public class Employee_SummaryDataTable : TypedTableBase<Employee_SummaryRow>
	{
		private DataColumn columncode;

		private DataColumn columncompany_id;

		private DataColumn columnlast_name;

		private DataColumn columnfirst_name;

		private DataColumn columnmiddle_name;

		private DataColumn columnsuffix;

		private DataColumn columngender;

		private DataColumn columnbirthdate;

		private DataColumn columncivil_status;

		private DataColumn columnalias;

		private DataColumn columnphone;

		private DataColumn columnemail;

		private DataColumn columnprovince;

		private DataColumn columncity;

		private DataColumn columnstreet;

		private DataColumn columnemergency_name;

		private DataColumn columnemergency_relation;

		private DataColumn columnemergency_phone;

		private DataColumn columnemergency_address;

		private DataColumn columnatm_no;

		private DataColumn columntin;

		private DataColumn columnsss;

		private DataColumn columnphilhealth;

		private DataColumn columnpagibig;

		private DataColumn columnunifed;

		private DataColumn columndriver;

		private DataColumn columnpicture_path;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn codeColumn => columncode;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn company_idColumn => columncompany_id;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn last_nameColumn => columnlast_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn first_nameColumn => columnfirst_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn middle_nameColumn => columnmiddle_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn suffixColumn => columnsuffix;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn genderColumn => columngender;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn birthdateColumn => columnbirthdate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn civil_statusColumn => columncivil_status;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn aliasColumn => columnalias;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn phoneColumn => columnphone;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn emailColumn => columnemail;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn provinceColumn => columnprovince;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn cityColumn => columncity;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn streetColumn => columnstreet;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn emergency_nameColumn => columnemergency_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn emergency_relationColumn => columnemergency_relation;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn emergency_phoneColumn => columnemergency_phone;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn emergency_addressColumn => columnemergency_address;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn atm_noColumn => columnatm_no;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn tinColumn => columntin;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn sssColumn => columnsss;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn philhealthColumn => columnphilhealth;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn pagibigColumn => columnpagibig;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn unifedColumn => columnunifed;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn driverColumn => columndriver;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn picture_pathColumn => columnpicture_path;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_SummaryRow this[int index] => (Employee_SummaryRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_SummaryRowChangeEventHandler Employee_SummaryRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_SummaryRowChangeEventHandler Employee_SummaryRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_SummaryRowChangeEventHandler Employee_SummaryRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_SummaryRowChangeEventHandler Employee_SummaryRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_SummaryDataTable()
		{
			TableName = "Employee_Summary";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_SummaryDataTable(DataTable table)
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected Employee_SummaryDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddEmployee_SummaryRow(Employee_SummaryRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_SummaryRow AddEmployee_SummaryRow(long code, string company_id, string last_name, string first_name, string middle_name, string suffix, string gender, DateTime birthdate, string civil_status, string _alias, string phone, string email, string province, string city, string street, string emergency_name, string emergency_relation, string emergency_phone, string emergency_address, string atm_no, string tin, string sss, string philhealth, string pagibig, string unifed, string driver, string picture_path)
		{
			Employee_SummaryRow employee_SummaryRow = (Employee_SummaryRow)NewRow();
			object[] itemArray = new object[27]
			{
				code, company_id, last_name, first_name, middle_name, suffix, gender, birthdate, civil_status, _alias,
				phone, email, province, city, street, emergency_name, emergency_relation, emergency_phone, emergency_address, atm_no,
				tin, sss, philhealth, pagibig, unifed, driver, picture_path
			};
			employee_SummaryRow.ItemArray = itemArray;
			Rows.Add(employee_SummaryRow);
			return employee_SummaryRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_SummaryRow FindBycode(long code)
		{
			return (Employee_SummaryRow)Rows.Find(new object[1] { code });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			Employee_SummaryDataTable employee_SummaryDataTable = (Employee_SummaryDataTable)base.Clone();
			employee_SummaryDataTable.InitVars();
			return employee_SummaryDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new Employee_SummaryDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columncode = Columns["code"];
			columncompany_id = Columns["company_id"];
			columnlast_name = Columns["last_name"];
			columnfirst_name = Columns["first_name"];
			columnmiddle_name = Columns["middle_name"];
			columnsuffix = Columns["suffix"];
			columngender = Columns["gender"];
			columnbirthdate = Columns["birthdate"];
			columncivil_status = Columns["civil_status"];
			columnalias = Columns["alias"];
			columnphone = Columns["phone"];
			columnemail = Columns["email"];
			columnprovince = Columns["province"];
			columncity = Columns["city"];
			columnstreet = Columns["street"];
			columnemergency_name = Columns["emergency_name"];
			columnemergency_relation = Columns["emergency_relation"];
			columnemergency_phone = Columns["emergency_phone"];
			columnemergency_address = Columns["emergency_address"];
			columnatm_no = Columns["atm_no"];
			columntin = Columns["tin"];
			columnsss = Columns["sss"];
			columnphilhealth = Columns["philhealth"];
			columnpagibig = Columns["pagibig"];
			columnunifed = Columns["unifed"];
			columndriver = Columns["driver"];
			columnpicture_path = Columns["picture_path"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columncode = new DataColumn("code", typeof(long), null, MappingType.Element);
			Columns.Add(columncode);
			columncompany_id = new DataColumn("company_id", typeof(string), null, MappingType.Element);
			Columns.Add(columncompany_id);
			columnlast_name = new DataColumn("last_name", typeof(string), null, MappingType.Element);
			Columns.Add(columnlast_name);
			columnfirst_name = new DataColumn("first_name", typeof(string), null, MappingType.Element);
			Columns.Add(columnfirst_name);
			columnmiddle_name = new DataColumn("middle_name", typeof(string), null, MappingType.Element);
			Columns.Add(columnmiddle_name);
			columnsuffix = new DataColumn("suffix", typeof(string), null, MappingType.Element);
			Columns.Add(columnsuffix);
			columngender = new DataColumn("gender", typeof(string), null, MappingType.Element);
			Columns.Add(columngender);
			columnbirthdate = new DataColumn("birthdate", typeof(DateTime), null, MappingType.Element);
			Columns.Add(columnbirthdate);
			columncivil_status = new DataColumn("civil_status", typeof(string), null, MappingType.Element);
			Columns.Add(columncivil_status);
			columnalias = new DataColumn("alias", typeof(string), null, MappingType.Element);
			columnalias.ExtendedProperties.Add("Generator_ColumnPropNameInTable", "aliasColumn");
			columnalias.ExtendedProperties.Add("Generator_ColumnVarNameInTable", "columnalias");
			columnalias.ExtendedProperties.Add("Generator_UserColumnName", "alias");
			Columns.Add(columnalias);
			columnphone = new DataColumn("phone", typeof(string), null, MappingType.Element);
			Columns.Add(columnphone);
			columnemail = new DataColumn("email", typeof(string), null, MappingType.Element);
			Columns.Add(columnemail);
			columnprovince = new DataColumn("province", typeof(string), null, MappingType.Element);
			Columns.Add(columnprovince);
			columncity = new DataColumn("city", typeof(string), null, MappingType.Element);
			Columns.Add(columncity);
			columnstreet = new DataColumn("street", typeof(string), null, MappingType.Element);
			Columns.Add(columnstreet);
			columnemergency_name = new DataColumn("emergency_name", typeof(string), null, MappingType.Element);
			Columns.Add(columnemergency_name);
			columnemergency_relation = new DataColumn("emergency_relation", typeof(string), null, MappingType.Element);
			Columns.Add(columnemergency_relation);
			columnemergency_phone = new DataColumn("emergency_phone", typeof(string), null, MappingType.Element);
			Columns.Add(columnemergency_phone);
			columnemergency_address = new DataColumn("emergency_address", typeof(string), null, MappingType.Element);
			Columns.Add(columnemergency_address);
			columnatm_no = new DataColumn("atm_no", typeof(string), null, MappingType.Element);
			Columns.Add(columnatm_no);
			columntin = new DataColumn("tin", typeof(string), null, MappingType.Element);
			Columns.Add(columntin);
			columnsss = new DataColumn("sss", typeof(string), null, MappingType.Element);
			Columns.Add(columnsss);
			columnphilhealth = new DataColumn("philhealth", typeof(string), null, MappingType.Element);
			Columns.Add(columnphilhealth);
			columnpagibig = new DataColumn("pagibig", typeof(string), null, MappingType.Element);
			Columns.Add(columnpagibig);
			columnunifed = new DataColumn("unifed", typeof(string), null, MappingType.Element);
			Columns.Add(columnunifed);
			columndriver = new DataColumn("driver", typeof(string), null, MappingType.Element);
			Columns.Add(columndriver);
			columnpicture_path = new DataColumn("picture_path", typeof(string), null, MappingType.Element);
			Columns.Add(columnpicture_path);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columncode }, isPrimaryKey: true));
			columncode.AllowDBNull = false;
			columncode.Unique = true;
			columnlast_name.Caption = "name";
			columnfirst_name.Caption = "type";
			columnmiddle_name.Caption = "type_name";
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_SummaryRow NewEmployee_SummaryRow()
		{
			return (Employee_SummaryRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new Employee_SummaryRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(Employee_SummaryRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (Employee_SummaryRowChanged != null)
			{
				Employee_SummaryRowChanged?.Invoke(this, new Employee_SummaryRowChangeEvent((Employee_SummaryRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (Employee_SummaryRowChanging != null)
			{
				Employee_SummaryRowChanging?.Invoke(this, new Employee_SummaryRowChangeEvent((Employee_SummaryRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (Employee_SummaryRowDeleted != null)
			{
				Employee_SummaryRowDeleted?.Invoke(this, new Employee_SummaryRowChangeEvent((Employee_SummaryRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (Employee_SummaryRowDeleting != null)
			{
				Employee_SummaryRowDeleting?.Invoke(this, new Employee_SummaryRowChangeEvent((Employee_SummaryRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveEmployee_SummaryRow(Employee_SummaryRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportListing dSReportListing = new DSReportListing();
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
			xmlSchemaAttribute.FixedValue = dSReportListing.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "Employee_SummaryDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportListing.GetSchemaSerializable();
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
	public class Employee_Salary_RateDataTable : TypedTableBase<Employee_Salary_RateRow>
	{
		private DataColumn columnemployee_code;

		private DataColumn columndate;

		private DataColumn columntype;

		private DataColumn columneemr;

		private DataColumn columnsalary;

		private DataColumn columncola;

		private DataColumn columnmwe;

		private DataColumn columnregion;

		private DataColumn columndepartment;

		private DataColumn columncompany_position;

		private DataColumn columngrouping_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn dateColumn => columndate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn typeColumn => columntype;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn eemrColumn => columneemr;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn salaryColumn => columnsalary;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn colaColumn => columncola;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn mweColumn => columnmwe;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn regionColumn => columnregion;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn departmentColumn => columndepartment;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn company_positionColumn => columncompany_position;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn grouping_nameColumn => columngrouping_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Salary_RateRow this[int index] => (Employee_Salary_RateRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Salary_RateRowChangeEventHandler Employee_Salary_RateRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Salary_RateRowChangeEventHandler Employee_Salary_RateRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Salary_RateRowChangeEventHandler Employee_Salary_RateRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Salary_RateRowChangeEventHandler Employee_Salary_RateRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Salary_RateDataTable()
		{
			TableName = "Employee_Salary_Rate";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_Salary_RateDataTable(DataTable table)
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected Employee_Salary_RateDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddEmployee_Salary_RateRow(Employee_Salary_RateRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Salary_RateRow AddEmployee_Salary_RateRow(long employee_code, DateTime _date, string type, decimal eemr, decimal salary, decimal cola, string mwe, string _region, string department, string company_position, string grouping_name)
		{
			Employee_Salary_RateRow employee_Salary_RateRow = (Employee_Salary_RateRow)NewRow();
			object[] itemArray = new object[11]
			{
				employee_code, _date, type, eemr, salary, cola, mwe, _region, department, company_position,
				grouping_name
			};
			employee_Salary_RateRow.ItemArray = itemArray;
			Rows.Add(employee_Salary_RateRow);
			return employee_Salary_RateRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Salary_RateRow FindByemployee_code_date(long employee_code, DateTime _date)
		{
			return (Employee_Salary_RateRow)Rows.Find(new object[2] { employee_code, _date });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			Employee_Salary_RateDataTable employee_Salary_RateDataTable = (Employee_Salary_RateDataTable)base.Clone();
			employee_Salary_RateDataTable.InitVars();
			return employee_Salary_RateDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new Employee_Salary_RateDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columnemployee_code = Columns["employee_code"];
			columndate = Columns["date"];
			columntype = Columns["type"];
			columneemr = Columns["eemr"];
			columnsalary = Columns["salary"];
			columncola = Columns["cola"];
			columnmwe = Columns["mwe"];
			columnregion = Columns["region"];
			columndepartment = Columns["department"];
			columncompany_position = Columns["company_position"];
			columngrouping_name = Columns["grouping_name"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columnemployee_code = new DataColumn("employee_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columndate = new DataColumn("date", typeof(DateTime), null, MappingType.Element);
			columndate.ExtendedProperties.Add("Generator_ColumnPropNameInTable", "dateColumn");
			columndate.ExtendedProperties.Add("Generator_ColumnVarNameInTable", "columndate");
			columndate.ExtendedProperties.Add("Generator_UserColumnName", "date");
			Columns.Add(columndate);
			columntype = new DataColumn("type", typeof(string), null, MappingType.Element);
			Columns.Add(columntype);
			columneemr = new DataColumn("eemr", typeof(decimal), null, MappingType.Element);
			Columns.Add(columneemr);
			columnsalary = new DataColumn("salary", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnsalary);
			columncola = new DataColumn("cola", typeof(decimal), null, MappingType.Element);
			Columns.Add(columncola);
			columnmwe = new DataColumn("mwe", typeof(string), null, MappingType.Element);
			Columns.Add(columnmwe);
			columnregion = new DataColumn("region", typeof(string), null, MappingType.Element);
			columnregion.ExtendedProperties.Add("Generator_ColumnPropNameInTable", "regionColumn");
			columnregion.ExtendedProperties.Add("Generator_ColumnVarNameInTable", "columnregion");
			columnregion.ExtendedProperties.Add("Generator_UserColumnName", "region");
			Columns.Add(columnregion);
			columndepartment = new DataColumn("department", typeof(string), null, MappingType.Element);
			Columns.Add(columndepartment);
			columncompany_position = new DataColumn("company_position", typeof(string), null, MappingType.Element);
			Columns.Add(columncompany_position);
			columngrouping_name = new DataColumn("grouping_name", typeof(string), null, MappingType.Element);
			Columns.Add(columngrouping_name);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[2] { columnemployee_code, columndate }, isPrimaryKey: true));
			columnemployee_code.AllowDBNull = false;
			columnemployee_code.Caption = "code";
			columndate.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Salary_RateRow NewEmployee_Salary_RateRow()
		{
			return (Employee_Salary_RateRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new Employee_Salary_RateRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(Employee_Salary_RateRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (Employee_Salary_RateRowChanged != null)
			{
				Employee_Salary_RateRowChanged?.Invoke(this, new Employee_Salary_RateRowChangeEvent((Employee_Salary_RateRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (Employee_Salary_RateRowChanging != null)
			{
				Employee_Salary_RateRowChanging?.Invoke(this, new Employee_Salary_RateRowChangeEvent((Employee_Salary_RateRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (Employee_Salary_RateRowDeleted != null)
			{
				Employee_Salary_RateRowDeleted?.Invoke(this, new Employee_Salary_RateRowChangeEvent((Employee_Salary_RateRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (Employee_Salary_RateRowDeleting != null)
			{
				Employee_Salary_RateRowDeleting?.Invoke(this, new Employee_Salary_RateRowChangeEvent((Employee_Salary_RateRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveEmployee_Salary_RateRow(Employee_Salary_RateRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportListing dSReportListing = new DSReportListing();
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
			xmlSchemaAttribute.FixedValue = dSReportListing.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "Employee_Salary_RateDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportListing.GetSchemaSerializable();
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
	public class Employee_EmploymentDataTable : TypedTableBase<Employee_EmploymentRow>
	{
		private DataColumn columnemployee_code;

		private DataColumn columnstart_date;

		private DataColumn columnend_date;

		private DataColumn columntype;

		private DataColumn columnstatus;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn start_dateColumn => columnstart_date;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn end_dateColumn => columnend_date;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn typeColumn => columntype;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn statusColumn => columnstatus;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_EmploymentRow this[int index] => (Employee_EmploymentRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_EmploymentRowChangeEventHandler Employee_EmploymentRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_EmploymentRowChangeEventHandler Employee_EmploymentRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_EmploymentRowChangeEventHandler Employee_EmploymentRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_EmploymentRowChangeEventHandler Employee_EmploymentRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_EmploymentDataTable()
		{
			TableName = "Employee_Employment";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_EmploymentDataTable(DataTable table)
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected Employee_EmploymentDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddEmployee_EmploymentRow(Employee_EmploymentRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_EmploymentRow AddEmployee_EmploymentRow(long employee_code, DateTime start_date, DateTime end_date, string type, string status)
		{
			Employee_EmploymentRow employee_EmploymentRow = (Employee_EmploymentRow)NewRow();
			object[] itemArray = new object[5] { employee_code, start_date, end_date, type, status };
			employee_EmploymentRow.ItemArray = itemArray;
			Rows.Add(employee_EmploymentRow);
			return employee_EmploymentRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_EmploymentRow FindByemployee_codestart_date(long employee_code, DateTime start_date)
		{
			return (Employee_EmploymentRow)Rows.Find(new object[2] { employee_code, start_date });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			Employee_EmploymentDataTable employee_EmploymentDataTable = (Employee_EmploymentDataTable)base.Clone();
			employee_EmploymentDataTable.InitVars();
			return employee_EmploymentDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new Employee_EmploymentDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columnemployee_code = Columns["employee_code"];
			columnstart_date = Columns["start_date"];
			columnend_date = Columns["end_date"];
			columntype = Columns["type"];
			columnstatus = Columns["status"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columnemployee_code = new DataColumn("employee_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columnstart_date = new DataColumn("start_date", typeof(DateTime), null, MappingType.Element);
			Columns.Add(columnstart_date);
			columnend_date = new DataColumn("end_date", typeof(DateTime), null, MappingType.Element);
			Columns.Add(columnend_date);
			columntype = new DataColumn("type", typeof(string), null, MappingType.Element);
			Columns.Add(columntype);
			columnstatus = new DataColumn("status", typeof(string), null, MappingType.Element);
			Columns.Add(columnstatus);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[2] { columnemployee_code, columnstart_date }, isPrimaryKey: true));
			columnemployee_code.AllowDBNull = false;
			columnstart_date.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_EmploymentRow NewEmployee_EmploymentRow()
		{
			return (Employee_EmploymentRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new Employee_EmploymentRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(Employee_EmploymentRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (Employee_EmploymentRowChanged != null)
			{
				Employee_EmploymentRowChanged?.Invoke(this, new Employee_EmploymentRowChangeEvent((Employee_EmploymentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (Employee_EmploymentRowChanging != null)
			{
				Employee_EmploymentRowChanging?.Invoke(this, new Employee_EmploymentRowChangeEvent((Employee_EmploymentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (Employee_EmploymentRowDeleted != null)
			{
				Employee_EmploymentRowDeleted?.Invoke(this, new Employee_EmploymentRowChangeEvent((Employee_EmploymentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (Employee_EmploymentRowDeleting != null)
			{
				Employee_EmploymentRowDeleting?.Invoke(this, new Employee_EmploymentRowChangeEvent((Employee_EmploymentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveEmployee_EmploymentRow(Employee_EmploymentRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportListing dSReportListing = new DSReportListing();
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
			xmlSchemaAttribute.FixedValue = dSReportListing.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "Employee_EmploymentDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportListing.GetSchemaSerializable();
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
	public class Employee_DeMinimis_BenefitDataTable : TypedTableBase<Employee_DeMinimis_BenefitRow>
	{
		private DataColumn columnemployee_code;

		private DataColumn columnfrom_date;

		private DataColumn columnto_date;

		private DataColumn columnbenefit_name;

		private DataColumn columnamount;

		private DataColumn columnpay_period;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn from_dateColumn => columnfrom_date;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn to_dateColumn => columnto_date;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn benefit_nameColumn => columnbenefit_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn amountColumn => columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn pay_periodColumn => columnpay_period;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_BenefitRow this[int index] => (Employee_DeMinimis_BenefitRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_DeMinimis_BenefitRowChangeEventHandler Employee_DeMinimis_BenefitRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_DeMinimis_BenefitRowChangeEventHandler Employee_DeMinimis_BenefitRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_DeMinimis_BenefitRowChangeEventHandler Employee_DeMinimis_BenefitRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_DeMinimis_BenefitRowChangeEventHandler Employee_DeMinimis_BenefitRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_BenefitDataTable()
		{
			TableName = "Employee_DeMinimis_Benefit";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_DeMinimis_BenefitDataTable(DataTable table)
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected Employee_DeMinimis_BenefitDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddEmployee_DeMinimis_BenefitRow(Employee_DeMinimis_BenefitRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_BenefitRow AddEmployee_DeMinimis_BenefitRow(long employee_code, DateTime from_date, DateTime to_date, string benefit_name, decimal amount, string pay_period)
		{
			Employee_DeMinimis_BenefitRow employee_DeMinimis_BenefitRow = (Employee_DeMinimis_BenefitRow)NewRow();
			object[] itemArray = new object[6] { employee_code, from_date, to_date, benefit_name, amount, pay_period };
			employee_DeMinimis_BenefitRow.ItemArray = itemArray;
			Rows.Add(employee_DeMinimis_BenefitRow);
			return employee_DeMinimis_BenefitRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_BenefitRow FindByemployee_codefrom_date(long employee_code, DateTime from_date)
		{
			return (Employee_DeMinimis_BenefitRow)Rows.Find(new object[2] { employee_code, from_date });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			Employee_DeMinimis_BenefitDataTable employee_DeMinimis_BenefitDataTable = (Employee_DeMinimis_BenefitDataTable)base.Clone();
			employee_DeMinimis_BenefitDataTable.InitVars();
			return employee_DeMinimis_BenefitDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new Employee_DeMinimis_BenefitDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columnemployee_code = Columns["employee_code"];
			columnfrom_date = Columns["from_date"];
			columnto_date = Columns["to_date"];
			columnbenefit_name = Columns["benefit_name"];
			columnamount = Columns["amount"];
			columnpay_period = Columns["pay_period"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columnemployee_code = new DataColumn("employee_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columnfrom_date = new DataColumn("from_date", typeof(DateTime), null, MappingType.Element);
			Columns.Add(columnfrom_date);
			columnto_date = new DataColumn("to_date", typeof(DateTime), null, MappingType.Element);
			Columns.Add(columnto_date);
			columnbenefit_name = new DataColumn("benefit_name", typeof(string), null, MappingType.Element);
			Columns.Add(columnbenefit_name);
			columnamount = new DataColumn("amount", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnamount);
			columnpay_period = new DataColumn("pay_period", typeof(string), null, MappingType.Element);
			Columns.Add(columnpay_period);
			Constraints.Add(new UniqueConstraint("Constraint11", new DataColumn[1] { columnemployee_code }, isPrimaryKey: false));
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[2] { columnemployee_code, columnfrom_date }, isPrimaryKey: true));
			columnemployee_code.AllowDBNull = false;
			columnemployee_code.Unique = true;
			columnfrom_date.AllowDBNull = false;
			columnbenefit_name.Caption = "type";
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_BenefitRow NewEmployee_DeMinimis_BenefitRow()
		{
			return (Employee_DeMinimis_BenefitRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new Employee_DeMinimis_BenefitRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(Employee_DeMinimis_BenefitRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (Employee_DeMinimis_BenefitRowChanged != null)
			{
				Employee_DeMinimis_BenefitRowChanged?.Invoke(this, new Employee_DeMinimis_BenefitRowChangeEvent((Employee_DeMinimis_BenefitRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (Employee_DeMinimis_BenefitRowChanging != null)
			{
				Employee_DeMinimis_BenefitRowChanging?.Invoke(this, new Employee_DeMinimis_BenefitRowChangeEvent((Employee_DeMinimis_BenefitRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (Employee_DeMinimis_BenefitRowDeleted != null)
			{
				Employee_DeMinimis_BenefitRowDeleted?.Invoke(this, new Employee_DeMinimis_BenefitRowChangeEvent((Employee_DeMinimis_BenefitRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (Employee_DeMinimis_BenefitRowDeleting != null)
			{
				Employee_DeMinimis_BenefitRowDeleting?.Invoke(this, new Employee_DeMinimis_BenefitRowChangeEvent((Employee_DeMinimis_BenefitRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveEmployee_DeMinimis_BenefitRow(Employee_DeMinimis_BenefitRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportListing dSReportListing = new DSReportListing();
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
			xmlSchemaAttribute.FixedValue = dSReportListing.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "Employee_DeMinimis_BenefitDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportListing.GetSchemaSerializable();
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
	public class UtilityDataTable : TypedTableBase<UtilityRow>
	{
		private DataColumn columnlogo_path;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn logo_pathColumn => columnlogo_path;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public UtilityRow this[int index] => (UtilityRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event UtilityRowChangeEventHandler UtilityRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event UtilityRowChangeEventHandler UtilityRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event UtilityRowChangeEventHandler UtilityRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event UtilityRowChangeEventHandler UtilityRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public UtilityDataTable()
		{
			TableName = "Utility";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal UtilityDataTable(DataTable table)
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected UtilityDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddUtilityRow(UtilityRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public UtilityRow AddUtilityRow(string logo_path)
		{
			UtilityRow utilityRow = (UtilityRow)NewRow();
			object[] itemArray = new object[1] { logo_path };
			utilityRow.ItemArray = itemArray;
			Rows.Add(utilityRow);
			return utilityRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			UtilityDataTable utilityDataTable = (UtilityDataTable)base.Clone();
			utilityDataTable.InitVars();
			return utilityDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new UtilityDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columnlogo_path = Columns["logo_path"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columnlogo_path = new DataColumn("logo_path", typeof(string), null, MappingType.Element);
			Columns.Add(columnlogo_path);
			columnlogo_path.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public UtilityRow NewUtilityRow()
		{
			return (UtilityRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new UtilityRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(UtilityRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (UtilityRowChanged != null)
			{
				UtilityRowChanged?.Invoke(this, new UtilityRowChangeEvent((UtilityRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (UtilityRowChanging != null)
			{
				UtilityRowChanging?.Invoke(this, new UtilityRowChangeEvent((UtilityRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (UtilityRowDeleted != null)
			{
				UtilityRowDeleted?.Invoke(this, new UtilityRowChangeEvent((UtilityRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (UtilityRowDeleting != null)
			{
				UtilityRowDeleting?.Invoke(this, new UtilityRowChangeEvent((UtilityRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveUtilityRow(UtilityRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportListing dSReportListing = new DSReportListing();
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
			xmlSchemaAttribute.FixedValue = dSReportListing.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "UtilityDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportListing.GetSchemaSerializable();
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
	public class ItemDataTable : TypedTableBase<ItemRow>
	{
		private DataColumn columncode;

		private DataColumn columnname;

		private DataColumn columnunit_measure;

		private DataColumn columncost;

		private DataColumn columninactive;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn codeColumn => columncode;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn nameColumn => columnname;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn unit_measureColumn => columnunit_measure;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn costColumn => columncost;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn inactiveColumn => columninactive;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public ItemRow this[int index] => (ItemRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event ItemRowChangeEventHandler ItemRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event ItemRowChangeEventHandler ItemRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event ItemRowChangeEventHandler ItemRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event ItemRowChangeEventHandler ItemRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public ItemDataTable()
		{
			TableName = "Item";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal ItemDataTable(DataTable table)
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected ItemDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddItemRow(ItemRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public ItemRow AddItemRow(long code, string name, string unit_measure, double cost, string inactive)
		{
			ItemRow itemRow = (ItemRow)NewRow();
			object[] itemArray = new object[5] { code, name, unit_measure, cost, inactive };
			itemRow.ItemArray = itemArray;
			Rows.Add(itemRow);
			return itemRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public ItemRow FindBycode(long code)
		{
			return (ItemRow)Rows.Find(new object[1] { code });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			ItemDataTable itemDataTable = (ItemDataTable)base.Clone();
			itemDataTable.InitVars();
			return itemDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ItemDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columncode = Columns["code"];
			columnname = Columns["name"];
			columnunit_measure = Columns["unit_measure"];
			columncost = Columns["cost"];
			columninactive = Columns["inactive"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columncode = new DataColumn("code", typeof(long), null, MappingType.Element);
			Columns.Add(columncode);
			columnname = new DataColumn("name", typeof(string), null, MappingType.Element);
			Columns.Add(columnname);
			columnunit_measure = new DataColumn("unit_measure", typeof(string), null, MappingType.Element);
			Columns.Add(columnunit_measure);
			columncost = new DataColumn("cost", typeof(double), null, MappingType.Element);
			Columns.Add(columncost);
			columninactive = new DataColumn("inactive", typeof(string), null, MappingType.Element);
			Columns.Add(columninactive);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columncode }, isPrimaryKey: true));
			columncode.AllowDBNull = false;
			columncode.Unique = true;
			ExtendedProperties.Add("Generator_RowClassName", "ItemRow");
			ExtendedProperties.Add("Generator_RowEvArgName", "ItemRowChangeEvent");
			ExtendedProperties.Add("Generator_RowEvHandlerName", "ItemRowChangeEventHandler");
			ExtendedProperties.Add("Generator_TableClassName", "ItemDataTable");
			ExtendedProperties.Add("Generator_TablePropName", "Item");
			ExtendedProperties.Add("Generator_TableVarName", "tableItem");
			ExtendedProperties.Add("Generator_UserTableName", "Item");
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public ItemRow NewItemRow()
		{
			return (ItemRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ItemRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ItemRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (ItemRowChanged != null)
			{
				ItemRowChanged?.Invoke(this, new ItemRowChangeEvent((ItemRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (ItemRowChanging != null)
			{
				ItemRowChanging?.Invoke(this, new ItemRowChangeEvent((ItemRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (ItemRowDeleted != null)
			{
				ItemRowDeleted?.Invoke(this, new ItemRowChangeEvent((ItemRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (ItemRowDeleting != null)
			{
				ItemRowDeleting?.Invoke(this, new ItemRowChangeEvent((ItemRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveItemRow(ItemRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportListing dSReportListing = new DSReportListing();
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
			xmlSchemaAttribute.FixedValue = dSReportListing.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ItemDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportListing.GetSchemaSerializable();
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
	public class Employee_NameDataTable : TypedTableBase<Employee_NameRow>
	{
		private DataColumn columncode;

		private DataColumn columncompany_id;

		private DataColumn columnlast_name;

		private DataColumn columnfirst_name;

		private DataColumn columnmiddle_name;

		private DataColumn columnsuffix;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn codeColumn => columncode;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn company_idColumn => columncompany_id;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn last_nameColumn => columnlast_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn first_nameColumn => columnfirst_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn middle_nameColumn => columnmiddle_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn suffixColumn => columnsuffix;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_NameRow this[int index] => (Employee_NameRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_NameRowChangeEventHandler Employee_NameRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_NameRowChangeEventHandler Employee_NameRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_NameRowChangeEventHandler Employee_NameRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_NameRowChangeEventHandler Employee_NameRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_NameDataTable()
		{
			TableName = "Employee_Name";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_NameDataTable(DataTable table)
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected Employee_NameDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddEmployee_NameRow(Employee_NameRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_NameRow AddEmployee_NameRow(long code, string company_id, string last_name, string first_name, string middle_name, string suffix)
		{
			Employee_NameRow employee_NameRow = (Employee_NameRow)NewRow();
			object[] itemArray = new object[6] { code, company_id, last_name, first_name, middle_name, suffix };
			employee_NameRow.ItemArray = itemArray;
			Rows.Add(employee_NameRow);
			return employee_NameRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_NameRow FindBycode(long code)
		{
			return (Employee_NameRow)Rows.Find(new object[1] { code });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			Employee_NameDataTable employee_NameDataTable = (Employee_NameDataTable)base.Clone();
			employee_NameDataTable.InitVars();
			return employee_NameDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new Employee_NameDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columncode = Columns["code"];
			columncompany_id = Columns["company_id"];
			columnlast_name = Columns["last_name"];
			columnfirst_name = Columns["first_name"];
			columnmiddle_name = Columns["middle_name"];
			columnsuffix = Columns["suffix"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columncode = new DataColumn("code", typeof(long), null, MappingType.Element);
			Columns.Add(columncode);
			columncompany_id = new DataColumn("company_id", typeof(string), null, MappingType.Element);
			Columns.Add(columncompany_id);
			columnlast_name = new DataColumn("last_name", typeof(string), null, MappingType.Element);
			Columns.Add(columnlast_name);
			columnfirst_name = new DataColumn("first_name", typeof(string), null, MappingType.Element);
			Columns.Add(columnfirst_name);
			columnmiddle_name = new DataColumn("middle_name", typeof(string), null, MappingType.Element);
			Columns.Add(columnmiddle_name);
			columnsuffix = new DataColumn("suffix", typeof(string), null, MappingType.Element);
			Columns.Add(columnsuffix);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columncode }, isPrimaryKey: true));
			columncode.AllowDBNull = false;
			columncode.Unique = true;
			columnlast_name.Caption = "name";
			columnfirst_name.Caption = "type";
			columnmiddle_name.Caption = "type_name";
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_NameRow NewEmployee_NameRow()
		{
			return (Employee_NameRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new Employee_NameRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(Employee_NameRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (Employee_NameRowChanged != null)
			{
				Employee_NameRowChanged?.Invoke(this, new Employee_NameRowChangeEvent((Employee_NameRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (Employee_NameRowChanging != null)
			{
				Employee_NameRowChanging?.Invoke(this, new Employee_NameRowChangeEvent((Employee_NameRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (Employee_NameRowDeleted != null)
			{
				Employee_NameRowDeleted?.Invoke(this, new Employee_NameRowChangeEvent((Employee_NameRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (Employee_NameRowDeleting != null)
			{
				Employee_NameRowDeleting?.Invoke(this, new Employee_NameRowChangeEvent((Employee_NameRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveEmployee_NameRow(Employee_NameRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportListing dSReportListing = new DSReportListing();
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
			xmlSchemaAttribute.FixedValue = dSReportListing.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "Employee_NameDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportListing.GetSchemaSerializable();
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
	public class Employee_DeMinimis_Per_DayDataTable : TypedTableBase<Employee_DeMinimis_Per_DayRow>
	{
		private DataColumn columnemployee_code;

		private DataColumn columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn amountColumn => columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_DayRow this[int index] => (Employee_DeMinimis_Per_DayRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_DeMinimis_Per_DayRowChangeEventHandler Employee_DeMinimis_Per_DayRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_DeMinimis_Per_DayRowChangeEventHandler Employee_DeMinimis_Per_DayRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_DeMinimis_Per_DayRowChangeEventHandler Employee_DeMinimis_Per_DayRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_DeMinimis_Per_DayRowChangeEventHandler Employee_DeMinimis_Per_DayRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_DayDataTable()
		{
			TableName = "Employee_DeMinimis_Per_Day";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_DeMinimis_Per_DayDataTable(DataTable table)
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected Employee_DeMinimis_Per_DayDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddEmployee_DeMinimis_Per_DayRow(Employee_DeMinimis_Per_DayRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_DayRow AddEmployee_DeMinimis_Per_DayRow(long employee_code, double amount)
		{
			Employee_DeMinimis_Per_DayRow employee_DeMinimis_Per_DayRow = (Employee_DeMinimis_Per_DayRow)NewRow();
			object[] itemArray = new object[2] { employee_code, amount };
			employee_DeMinimis_Per_DayRow.ItemArray = itemArray;
			Rows.Add(employee_DeMinimis_Per_DayRow);
			return employee_DeMinimis_Per_DayRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_DayRow FindByemployee_code(long employee_code)
		{
			return (Employee_DeMinimis_Per_DayRow)Rows.Find(new object[1] { employee_code });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			Employee_DeMinimis_Per_DayDataTable employee_DeMinimis_Per_DayDataTable = (Employee_DeMinimis_Per_DayDataTable)base.Clone();
			employee_DeMinimis_Per_DayDataTable.InitVars();
			return employee_DeMinimis_Per_DayDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new Employee_DeMinimis_Per_DayDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columnemployee_code = Columns["employee_code"];
			columnamount = Columns["amount"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columnemployee_code = new DataColumn("employee_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columnamount = new DataColumn("amount", typeof(double), null, MappingType.Element);
			Columns.Add(columnamount);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnemployee_code }, isPrimaryKey: true));
			columnemployee_code.AllowDBNull = false;
			columnemployee_code.Unique = true;
			columnemployee_code.Caption = "code";
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_DayRow NewEmployee_DeMinimis_Per_DayRow()
		{
			return (Employee_DeMinimis_Per_DayRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new Employee_DeMinimis_Per_DayRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(Employee_DeMinimis_Per_DayRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (Employee_DeMinimis_Per_DayRowChanged != null)
			{
				Employee_DeMinimis_Per_DayRowChanged?.Invoke(this, new Employee_DeMinimis_Per_DayRowChangeEvent((Employee_DeMinimis_Per_DayRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (Employee_DeMinimis_Per_DayRowChanging != null)
			{
				Employee_DeMinimis_Per_DayRowChanging?.Invoke(this, new Employee_DeMinimis_Per_DayRowChangeEvent((Employee_DeMinimis_Per_DayRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (Employee_DeMinimis_Per_DayRowDeleted != null)
			{
				Employee_DeMinimis_Per_DayRowDeleted?.Invoke(this, new Employee_DeMinimis_Per_DayRowChangeEvent((Employee_DeMinimis_Per_DayRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (Employee_DeMinimis_Per_DayRowDeleting != null)
			{
				Employee_DeMinimis_Per_DayRowDeleting?.Invoke(this, new Employee_DeMinimis_Per_DayRowChangeEvent((Employee_DeMinimis_Per_DayRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveEmployee_DeMinimis_Per_DayRow(Employee_DeMinimis_Per_DayRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportListing dSReportListing = new DSReportListing();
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
			xmlSchemaAttribute.FixedValue = dSReportListing.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "Employee_DeMinimis_Per_DayDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportListing.GetSchemaSerializable();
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
	public class Employee_DeMinimis_Per_SemiDataTable : TypedTableBase<Employee_DeMinimis_Per_SemiRow>
	{
		private DataColumn columnemployee_code;

		private DataColumn columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn amountColumn => columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_SemiRow this[int index] => (Employee_DeMinimis_Per_SemiRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_DeMinimis_Per_SemiRowChangeEventHandler Employee_DeMinimis_Per_SemiRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_DeMinimis_Per_SemiRowChangeEventHandler Employee_DeMinimis_Per_SemiRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_DeMinimis_Per_SemiRowChangeEventHandler Employee_DeMinimis_Per_SemiRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_DeMinimis_Per_SemiRowChangeEventHandler Employee_DeMinimis_Per_SemiRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_SemiDataTable()
		{
			TableName = "Employee_DeMinimis_Per_Semi";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_DeMinimis_Per_SemiDataTable(DataTable table)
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected Employee_DeMinimis_Per_SemiDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddEmployee_DeMinimis_Per_SemiRow(Employee_DeMinimis_Per_SemiRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_SemiRow AddEmployee_DeMinimis_Per_SemiRow(long employee_code, double amount)
		{
			Employee_DeMinimis_Per_SemiRow employee_DeMinimis_Per_SemiRow = (Employee_DeMinimis_Per_SemiRow)NewRow();
			object[] itemArray = new object[2] { employee_code, amount };
			employee_DeMinimis_Per_SemiRow.ItemArray = itemArray;
			Rows.Add(employee_DeMinimis_Per_SemiRow);
			return employee_DeMinimis_Per_SemiRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_SemiRow FindByemployee_code(long employee_code)
		{
			return (Employee_DeMinimis_Per_SemiRow)Rows.Find(new object[1] { employee_code });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			Employee_DeMinimis_Per_SemiDataTable employee_DeMinimis_Per_SemiDataTable = (Employee_DeMinimis_Per_SemiDataTable)base.Clone();
			employee_DeMinimis_Per_SemiDataTable.InitVars();
			return employee_DeMinimis_Per_SemiDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new Employee_DeMinimis_Per_SemiDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columnemployee_code = Columns["employee_code"];
			columnamount = Columns["amount"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columnemployee_code = new DataColumn("employee_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columnamount = new DataColumn("amount", typeof(double), null, MappingType.Element);
			Columns.Add(columnamount);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnemployee_code }, isPrimaryKey: true));
			columnemployee_code.AllowDBNull = false;
			columnemployee_code.Unique = true;
			columnemployee_code.Caption = "code";
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_SemiRow NewEmployee_DeMinimis_Per_SemiRow()
		{
			return (Employee_DeMinimis_Per_SemiRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new Employee_DeMinimis_Per_SemiRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(Employee_DeMinimis_Per_SemiRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (Employee_DeMinimis_Per_SemiRowChanged != null)
			{
				Employee_DeMinimis_Per_SemiRowChanged?.Invoke(this, new Employee_DeMinimis_Per_SemiRowChangeEvent((Employee_DeMinimis_Per_SemiRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (Employee_DeMinimis_Per_SemiRowChanging != null)
			{
				Employee_DeMinimis_Per_SemiRowChanging?.Invoke(this, new Employee_DeMinimis_Per_SemiRowChangeEvent((Employee_DeMinimis_Per_SemiRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (Employee_DeMinimis_Per_SemiRowDeleted != null)
			{
				Employee_DeMinimis_Per_SemiRowDeleted?.Invoke(this, new Employee_DeMinimis_Per_SemiRowChangeEvent((Employee_DeMinimis_Per_SemiRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (Employee_DeMinimis_Per_SemiRowDeleting != null)
			{
				Employee_DeMinimis_Per_SemiRowDeleting?.Invoke(this, new Employee_DeMinimis_Per_SemiRowChangeEvent((Employee_DeMinimis_Per_SemiRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveEmployee_DeMinimis_Per_SemiRow(Employee_DeMinimis_Per_SemiRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportListing dSReportListing = new DSReportListing();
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
			xmlSchemaAttribute.FixedValue = dSReportListing.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "Employee_DeMinimis_Per_SemiDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportListing.GetSchemaSerializable();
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
	public class Employee_DeMinimis_Per_MonthDataTable : TypedTableBase<Employee_DeMinimis_Per_MonthRow>
	{
		private DataColumn columnemployee_code;

		private DataColumn columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn amountColumn => columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_MonthRow this[int index] => (Employee_DeMinimis_Per_MonthRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_DeMinimis_Per_MonthRowChangeEventHandler Employee_DeMinimis_Per_MonthRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_DeMinimis_Per_MonthRowChangeEventHandler Employee_DeMinimis_Per_MonthRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_DeMinimis_Per_MonthRowChangeEventHandler Employee_DeMinimis_Per_MonthRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_DeMinimis_Per_MonthRowChangeEventHandler Employee_DeMinimis_Per_MonthRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_MonthDataTable()
		{
			TableName = "Employee_DeMinimis_Per_Month";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_DeMinimis_Per_MonthDataTable(DataTable table)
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected Employee_DeMinimis_Per_MonthDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddEmployee_DeMinimis_Per_MonthRow(Employee_DeMinimis_Per_MonthRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_MonthRow AddEmployee_DeMinimis_Per_MonthRow(long employee_code, double amount)
		{
			Employee_DeMinimis_Per_MonthRow employee_DeMinimis_Per_MonthRow = (Employee_DeMinimis_Per_MonthRow)NewRow();
			object[] itemArray = new object[2] { employee_code, amount };
			employee_DeMinimis_Per_MonthRow.ItemArray = itemArray;
			Rows.Add(employee_DeMinimis_Per_MonthRow);
			return employee_DeMinimis_Per_MonthRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_MonthRow FindByemployee_code(long employee_code)
		{
			return (Employee_DeMinimis_Per_MonthRow)Rows.Find(new object[1] { employee_code });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			Employee_DeMinimis_Per_MonthDataTable employee_DeMinimis_Per_MonthDataTable = (Employee_DeMinimis_Per_MonthDataTable)base.Clone();
			employee_DeMinimis_Per_MonthDataTable.InitVars();
			return employee_DeMinimis_Per_MonthDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new Employee_DeMinimis_Per_MonthDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columnemployee_code = Columns["employee_code"];
			columnamount = Columns["amount"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columnemployee_code = new DataColumn("employee_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columnamount = new DataColumn("amount", typeof(double), null, MappingType.Element);
			Columns.Add(columnamount);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnemployee_code }, isPrimaryKey: true));
			columnemployee_code.AllowDBNull = false;
			columnemployee_code.Unique = true;
			columnemployee_code.Caption = "code";
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_MonthRow NewEmployee_DeMinimis_Per_MonthRow()
		{
			return (Employee_DeMinimis_Per_MonthRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new Employee_DeMinimis_Per_MonthRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(Employee_DeMinimis_Per_MonthRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (Employee_DeMinimis_Per_MonthRowChanged != null)
			{
				Employee_DeMinimis_Per_MonthRowChanged?.Invoke(this, new Employee_DeMinimis_Per_MonthRowChangeEvent((Employee_DeMinimis_Per_MonthRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (Employee_DeMinimis_Per_MonthRowChanging != null)
			{
				Employee_DeMinimis_Per_MonthRowChanging?.Invoke(this, new Employee_DeMinimis_Per_MonthRowChangeEvent((Employee_DeMinimis_Per_MonthRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (Employee_DeMinimis_Per_MonthRowDeleted != null)
			{
				Employee_DeMinimis_Per_MonthRowDeleted?.Invoke(this, new Employee_DeMinimis_Per_MonthRowChangeEvent((Employee_DeMinimis_Per_MonthRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (Employee_DeMinimis_Per_MonthRowDeleting != null)
			{
				Employee_DeMinimis_Per_MonthRowDeleting?.Invoke(this, new Employee_DeMinimis_Per_MonthRowChangeEvent((Employee_DeMinimis_Per_MonthRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveEmployee_DeMinimis_Per_MonthRow(Employee_DeMinimis_Per_MonthRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportListing dSReportListing = new DSReportListing();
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
			xmlSchemaAttribute.FixedValue = dSReportListing.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "Employee_DeMinimis_Per_MonthDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportListing.GetSchemaSerializable();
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
	public class Employee_ReferenceDataTable : TypedTableBase<Employee_ReferenceRow>
	{
		private DataColumn columnemployee_code;

		private DataColumn columnother_company_no;

		private DataColumn columnmembership_no;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn other_company_noColumn => columnother_company_no;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn membership_noColumn => columnmembership_no;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_ReferenceRow this[int index] => (Employee_ReferenceRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_ReferenceRowChangeEventHandler Employee_ReferenceRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_ReferenceRowChangeEventHandler Employee_ReferenceRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_ReferenceRowChangeEventHandler Employee_ReferenceRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_ReferenceRowChangeEventHandler Employee_ReferenceRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_ReferenceDataTable()
		{
			TableName = "Employee_Reference";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_ReferenceDataTable(DataTable table)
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected Employee_ReferenceDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddEmployee_ReferenceRow(Employee_ReferenceRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_ReferenceRow AddEmployee_ReferenceRow(long employee_code, long other_company_no, string membership_no)
		{
			Employee_ReferenceRow employee_ReferenceRow = (Employee_ReferenceRow)NewRow();
			object[] itemArray = new object[3] { employee_code, other_company_no, membership_no };
			employee_ReferenceRow.ItemArray = itemArray;
			Rows.Add(employee_ReferenceRow);
			return employee_ReferenceRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_ReferenceRow FindByemployee_codeother_company_no(long employee_code, long other_company_no)
		{
			return (Employee_ReferenceRow)Rows.Find(new object[2] { employee_code, other_company_no });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			Employee_ReferenceDataTable employee_ReferenceDataTable = (Employee_ReferenceDataTable)base.Clone();
			employee_ReferenceDataTable.InitVars();
			return employee_ReferenceDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new Employee_ReferenceDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columnemployee_code = Columns["employee_code"];
			columnother_company_no = Columns["other_company_no"];
			columnmembership_no = Columns["membership_no"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columnemployee_code = new DataColumn("employee_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columnother_company_no = new DataColumn("other_company_no", typeof(long), null, MappingType.Element);
			Columns.Add(columnother_company_no);
			columnmembership_no = new DataColumn("membership_no", typeof(string), null, MappingType.Element);
			Columns.Add(columnmembership_no);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[2] { columnemployee_code, columnother_company_no }, isPrimaryKey: true));
			columnemployee_code.AllowDBNull = false;
			columnother_company_no.AllowDBNull = false;
			columnother_company_no.Caption = "start_date";
			columnmembership_no.Caption = "end_date";
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_ReferenceRow NewEmployee_ReferenceRow()
		{
			return (Employee_ReferenceRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new Employee_ReferenceRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(Employee_ReferenceRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (Employee_ReferenceRowChanged != null)
			{
				Employee_ReferenceRowChanged?.Invoke(this, new Employee_ReferenceRowChangeEvent((Employee_ReferenceRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (Employee_ReferenceRowChanging != null)
			{
				Employee_ReferenceRowChanging?.Invoke(this, new Employee_ReferenceRowChangeEvent((Employee_ReferenceRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (Employee_ReferenceRowDeleted != null)
			{
				Employee_ReferenceRowDeleted?.Invoke(this, new Employee_ReferenceRowChangeEvent((Employee_ReferenceRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (Employee_ReferenceRowDeleting != null)
			{
				Employee_ReferenceRowDeleting?.Invoke(this, new Employee_ReferenceRowChangeEvent((Employee_ReferenceRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveEmployee_ReferenceRow(Employee_ReferenceRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportListing dSReportListing = new DSReportListing();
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
			xmlSchemaAttribute.FixedValue = dSReportListing.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "Employee_ReferenceDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportListing.GetSchemaSerializable();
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
	public class Employee_DeMinimis_Per_Day_RatioDataTable : TypedTableBase<Employee_DeMinimis_Per_Day_RatioRow>
	{
		private DataColumn columnemployee_code;

		private DataColumn columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn amountColumn => columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_Day_RatioRow this[int index] => (Employee_DeMinimis_Per_Day_RatioRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_DeMinimis_Per_Day_RatioRowChangeEventHandler Employee_DeMinimis_Per_Day_RatioRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_DeMinimis_Per_Day_RatioRowChangeEventHandler Employee_DeMinimis_Per_Day_RatioRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_DeMinimis_Per_Day_RatioRowChangeEventHandler Employee_DeMinimis_Per_Day_RatioRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_DeMinimis_Per_Day_RatioRowChangeEventHandler Employee_DeMinimis_Per_Day_RatioRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_Day_RatioDataTable()
		{
			TableName = "Employee_DeMinimis_Per_Day_Ratio";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_DeMinimis_Per_Day_RatioDataTable(DataTable table)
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected Employee_DeMinimis_Per_Day_RatioDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddEmployee_DeMinimis_Per_Day_RatioRow(Employee_DeMinimis_Per_Day_RatioRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_Day_RatioRow AddEmployee_DeMinimis_Per_Day_RatioRow(long employee_code, double amount)
		{
			Employee_DeMinimis_Per_Day_RatioRow employee_DeMinimis_Per_Day_RatioRow = (Employee_DeMinimis_Per_Day_RatioRow)NewRow();
			object[] itemArray = new object[2] { employee_code, amount };
			employee_DeMinimis_Per_Day_RatioRow.ItemArray = itemArray;
			Rows.Add(employee_DeMinimis_Per_Day_RatioRow);
			return employee_DeMinimis_Per_Day_RatioRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_Day_RatioRow FindByemployee_code(long employee_code)
		{
			return (Employee_DeMinimis_Per_Day_RatioRow)Rows.Find(new object[1] { employee_code });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			Employee_DeMinimis_Per_Day_RatioDataTable employee_DeMinimis_Per_Day_RatioDataTable = (Employee_DeMinimis_Per_Day_RatioDataTable)base.Clone();
			employee_DeMinimis_Per_Day_RatioDataTable.InitVars();
			return employee_DeMinimis_Per_Day_RatioDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new Employee_DeMinimis_Per_Day_RatioDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columnemployee_code = Columns["employee_code"];
			columnamount = Columns["amount"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columnemployee_code = new DataColumn("employee_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columnamount = new DataColumn("amount", typeof(double), null, MappingType.Element);
			Columns.Add(columnamount);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnemployee_code }, isPrimaryKey: true));
			columnemployee_code.AllowDBNull = false;
			columnemployee_code.Unique = true;
			columnemployee_code.Caption = "code";
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_Day_RatioRow NewEmployee_DeMinimis_Per_Day_RatioRow()
		{
			return (Employee_DeMinimis_Per_Day_RatioRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new Employee_DeMinimis_Per_Day_RatioRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(Employee_DeMinimis_Per_Day_RatioRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (Employee_DeMinimis_Per_Day_RatioRowChanged != null)
			{
				Employee_DeMinimis_Per_Day_RatioRowChanged?.Invoke(this, new Employee_DeMinimis_Per_Day_RatioRowChangeEvent((Employee_DeMinimis_Per_Day_RatioRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (Employee_DeMinimis_Per_Day_RatioRowChanging != null)
			{
				Employee_DeMinimis_Per_Day_RatioRowChanging?.Invoke(this, new Employee_DeMinimis_Per_Day_RatioRowChangeEvent((Employee_DeMinimis_Per_Day_RatioRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (Employee_DeMinimis_Per_Day_RatioRowDeleted != null)
			{
				Employee_DeMinimis_Per_Day_RatioRowDeleted?.Invoke(this, new Employee_DeMinimis_Per_Day_RatioRowChangeEvent((Employee_DeMinimis_Per_Day_RatioRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (Employee_DeMinimis_Per_Day_RatioRowDeleting != null)
			{
				Employee_DeMinimis_Per_Day_RatioRowDeleting?.Invoke(this, new Employee_DeMinimis_Per_Day_RatioRowChangeEvent((Employee_DeMinimis_Per_Day_RatioRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveEmployee_DeMinimis_Per_Day_RatioRow(Employee_DeMinimis_Per_Day_RatioRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportListing dSReportListing = new DSReportListing();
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
			xmlSchemaAttribute.FixedValue = dSReportListing.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "Employee_DeMinimis_Per_Day_RatioDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportListing.GetSchemaSerializable();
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
	public class Employee_DeMinimis_Per_Holiday_RatioDataTable : TypedTableBase<Employee_DeMinimis_Per_Holiday_RatioRow>
	{
		private DataColumn columnemployee_code;

		private DataColumn columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn amountColumn => columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_Holiday_RatioRow this[int index] => (Employee_DeMinimis_Per_Holiday_RatioRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_DeMinimis_Per_Holiday_RatioRowChangeEventHandler Employee_DeMinimis_Per_Holiday_RatioRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_DeMinimis_Per_Holiday_RatioRowChangeEventHandler Employee_DeMinimis_Per_Holiday_RatioRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_DeMinimis_Per_Holiday_RatioRowChangeEventHandler Employee_DeMinimis_Per_Holiday_RatioRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_DeMinimis_Per_Holiday_RatioRowChangeEventHandler Employee_DeMinimis_Per_Holiday_RatioRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_Holiday_RatioDataTable()
		{
			TableName = "Employee_DeMinimis_Per_Holiday_Ratio";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_DeMinimis_Per_Holiday_RatioDataTable(DataTable table)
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected Employee_DeMinimis_Per_Holiday_RatioDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddEmployee_DeMinimis_Per_Holiday_RatioRow(Employee_DeMinimis_Per_Holiday_RatioRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_Holiday_RatioRow AddEmployee_DeMinimis_Per_Holiday_RatioRow(long employee_code, double amount)
		{
			Employee_DeMinimis_Per_Holiday_RatioRow employee_DeMinimis_Per_Holiday_RatioRow = (Employee_DeMinimis_Per_Holiday_RatioRow)NewRow();
			object[] itemArray = new object[2] { employee_code, amount };
			employee_DeMinimis_Per_Holiday_RatioRow.ItemArray = itemArray;
			Rows.Add(employee_DeMinimis_Per_Holiday_RatioRow);
			return employee_DeMinimis_Per_Holiday_RatioRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_Holiday_RatioRow FindByemployee_code(long employee_code)
		{
			return (Employee_DeMinimis_Per_Holiday_RatioRow)Rows.Find(new object[1] { employee_code });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			Employee_DeMinimis_Per_Holiday_RatioDataTable employee_DeMinimis_Per_Holiday_RatioDataTable = (Employee_DeMinimis_Per_Holiday_RatioDataTable)base.Clone();
			employee_DeMinimis_Per_Holiday_RatioDataTable.InitVars();
			return employee_DeMinimis_Per_Holiday_RatioDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new Employee_DeMinimis_Per_Holiday_RatioDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columnemployee_code = Columns["employee_code"];
			columnamount = Columns["amount"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columnemployee_code = new DataColumn("employee_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columnamount = new DataColumn("amount", typeof(double), null, MappingType.Element);
			Columns.Add(columnamount);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnemployee_code }, isPrimaryKey: true));
			columnemployee_code.AllowDBNull = false;
			columnemployee_code.Unique = true;
			columnemployee_code.Caption = "code";
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_Holiday_RatioRow NewEmployee_DeMinimis_Per_Holiday_RatioRow()
		{
			return (Employee_DeMinimis_Per_Holiday_RatioRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new Employee_DeMinimis_Per_Holiday_RatioRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(Employee_DeMinimis_Per_Holiday_RatioRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (Employee_DeMinimis_Per_Holiday_RatioRowChanged != null)
			{
				Employee_DeMinimis_Per_Holiday_RatioRowChanged?.Invoke(this, new Employee_DeMinimis_Per_Holiday_RatioRowChangeEvent((Employee_DeMinimis_Per_Holiday_RatioRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (Employee_DeMinimis_Per_Holiday_RatioRowChanging != null)
			{
				Employee_DeMinimis_Per_Holiday_RatioRowChanging?.Invoke(this, new Employee_DeMinimis_Per_Holiday_RatioRowChangeEvent((Employee_DeMinimis_Per_Holiday_RatioRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (Employee_DeMinimis_Per_Holiday_RatioRowDeleted != null)
			{
				Employee_DeMinimis_Per_Holiday_RatioRowDeleted?.Invoke(this, new Employee_DeMinimis_Per_Holiday_RatioRowChangeEvent((Employee_DeMinimis_Per_Holiday_RatioRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (Employee_DeMinimis_Per_Holiday_RatioRowDeleting != null)
			{
				Employee_DeMinimis_Per_Holiday_RatioRowDeleting?.Invoke(this, new Employee_DeMinimis_Per_Holiday_RatioRowChangeEvent((Employee_DeMinimis_Per_Holiday_RatioRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveEmployee_DeMinimis_Per_Holiday_RatioRow(Employee_DeMinimis_Per_Holiday_RatioRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportListing dSReportListing = new DSReportListing();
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
			xmlSchemaAttribute.FixedValue = dSReportListing.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "Employee_DeMinimis_Per_Holiday_RatioDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportListing.GetSchemaSerializable();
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
	public class Employee_Benefit_Per_DayDataTable : TypedTableBase<Employee_Benefit_Per_DayRow>
	{
		private DataColumn columnemployee_code;

		private DataColumn columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn amountColumn => columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_DayRow this[int index] => (Employee_Benefit_Per_DayRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_Per_DayRowChangeEventHandler Employee_Benefit_Per_DayRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_Per_DayRowChangeEventHandler Employee_Benefit_Per_DayRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_Per_DayRowChangeEventHandler Employee_Benefit_Per_DayRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_Per_DayRowChangeEventHandler Employee_Benefit_Per_DayRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_DayDataTable()
		{
			TableName = "Employee_Benefit_Per_Day";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_Benefit_Per_DayDataTable(DataTable table)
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected Employee_Benefit_Per_DayDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddEmployee_Benefit_Per_DayRow(Employee_Benefit_Per_DayRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_DayRow AddEmployee_Benefit_Per_DayRow(long employee_code, double amount)
		{
			Employee_Benefit_Per_DayRow employee_Benefit_Per_DayRow = (Employee_Benefit_Per_DayRow)NewRow();
			object[] itemArray = new object[2] { employee_code, amount };
			employee_Benefit_Per_DayRow.ItemArray = itemArray;
			Rows.Add(employee_Benefit_Per_DayRow);
			return employee_Benefit_Per_DayRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_DayRow FindByemployee_code(long employee_code)
		{
			return (Employee_Benefit_Per_DayRow)Rows.Find(new object[1] { employee_code });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			Employee_Benefit_Per_DayDataTable employee_Benefit_Per_DayDataTable = (Employee_Benefit_Per_DayDataTable)base.Clone();
			employee_Benefit_Per_DayDataTable.InitVars();
			return employee_Benefit_Per_DayDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new Employee_Benefit_Per_DayDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columnemployee_code = Columns["employee_code"];
			columnamount = Columns["amount"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columnemployee_code = new DataColumn("employee_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columnamount = new DataColumn("amount", typeof(double), null, MappingType.Element);
			Columns.Add(columnamount);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnemployee_code }, isPrimaryKey: true));
			columnemployee_code.AllowDBNull = false;
			columnemployee_code.Unique = true;
			columnemployee_code.Caption = "code";
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_DayRow NewEmployee_Benefit_Per_DayRow()
		{
			return (Employee_Benefit_Per_DayRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new Employee_Benefit_Per_DayRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(Employee_Benefit_Per_DayRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (Employee_Benefit_Per_DayRowChanged != null)
			{
				Employee_Benefit_Per_DayRowChanged?.Invoke(this, new Employee_Benefit_Per_DayRowChangeEvent((Employee_Benefit_Per_DayRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (Employee_Benefit_Per_DayRowChanging != null)
			{
				Employee_Benefit_Per_DayRowChanging?.Invoke(this, new Employee_Benefit_Per_DayRowChangeEvent((Employee_Benefit_Per_DayRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (Employee_Benefit_Per_DayRowDeleted != null)
			{
				Employee_Benefit_Per_DayRowDeleted?.Invoke(this, new Employee_Benefit_Per_DayRowChangeEvent((Employee_Benefit_Per_DayRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (Employee_Benefit_Per_DayRowDeleting != null)
			{
				Employee_Benefit_Per_DayRowDeleting?.Invoke(this, new Employee_Benefit_Per_DayRowChangeEvent((Employee_Benefit_Per_DayRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveEmployee_Benefit_Per_DayRow(Employee_Benefit_Per_DayRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportListing dSReportListing = new DSReportListing();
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
			xmlSchemaAttribute.FixedValue = dSReportListing.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "Employee_Benefit_Per_DayDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportListing.GetSchemaSerializable();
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
	public class Employee_Benefit_Per_Day_RatioDataTable : TypedTableBase<Employee_Benefit_Per_Day_RatioRow>
	{
		private DataColumn columnemployee_code;

		private DataColumn columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn amountColumn => columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_Day_RatioRow this[int index] => (Employee_Benefit_Per_Day_RatioRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_Per_Day_RatioRowChangeEventHandler Employee_Benefit_Per_Day_RatioRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_Per_Day_RatioRowChangeEventHandler Employee_Benefit_Per_Day_RatioRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_Per_Day_RatioRowChangeEventHandler Employee_Benefit_Per_Day_RatioRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_Per_Day_RatioRowChangeEventHandler Employee_Benefit_Per_Day_RatioRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_Day_RatioDataTable()
		{
			TableName = "Employee_Benefit_Per_Day_Ratio";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_Benefit_Per_Day_RatioDataTable(DataTable table)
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected Employee_Benefit_Per_Day_RatioDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddEmployee_Benefit_Per_Day_RatioRow(Employee_Benefit_Per_Day_RatioRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_Day_RatioRow AddEmployee_Benefit_Per_Day_RatioRow(long employee_code, double amount)
		{
			Employee_Benefit_Per_Day_RatioRow employee_Benefit_Per_Day_RatioRow = (Employee_Benefit_Per_Day_RatioRow)NewRow();
			object[] itemArray = new object[2] { employee_code, amount };
			employee_Benefit_Per_Day_RatioRow.ItemArray = itemArray;
			Rows.Add(employee_Benefit_Per_Day_RatioRow);
			return employee_Benefit_Per_Day_RatioRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_Day_RatioRow FindByemployee_code(long employee_code)
		{
			return (Employee_Benefit_Per_Day_RatioRow)Rows.Find(new object[1] { employee_code });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			Employee_Benefit_Per_Day_RatioDataTable employee_Benefit_Per_Day_RatioDataTable = (Employee_Benefit_Per_Day_RatioDataTable)base.Clone();
			employee_Benefit_Per_Day_RatioDataTable.InitVars();
			return employee_Benefit_Per_Day_RatioDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new Employee_Benefit_Per_Day_RatioDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columnemployee_code = Columns["employee_code"];
			columnamount = Columns["amount"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columnemployee_code = new DataColumn("employee_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columnamount = new DataColumn("amount", typeof(double), null, MappingType.Element);
			Columns.Add(columnamount);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnemployee_code }, isPrimaryKey: true));
			columnemployee_code.AllowDBNull = false;
			columnemployee_code.Unique = true;
			columnemployee_code.Caption = "code";
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_Day_RatioRow NewEmployee_Benefit_Per_Day_RatioRow()
		{
			return (Employee_Benefit_Per_Day_RatioRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new Employee_Benefit_Per_Day_RatioRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(Employee_Benefit_Per_Day_RatioRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (Employee_Benefit_Per_Day_RatioRowChanged != null)
			{
				Employee_Benefit_Per_Day_RatioRowChanged?.Invoke(this, new Employee_Benefit_Per_Day_RatioRowChangeEvent((Employee_Benefit_Per_Day_RatioRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (Employee_Benefit_Per_Day_RatioRowChanging != null)
			{
				Employee_Benefit_Per_Day_RatioRowChanging?.Invoke(this, new Employee_Benefit_Per_Day_RatioRowChangeEvent((Employee_Benefit_Per_Day_RatioRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (Employee_Benefit_Per_Day_RatioRowDeleted != null)
			{
				Employee_Benefit_Per_Day_RatioRowDeleted?.Invoke(this, new Employee_Benefit_Per_Day_RatioRowChangeEvent((Employee_Benefit_Per_Day_RatioRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (Employee_Benefit_Per_Day_RatioRowDeleting != null)
			{
				Employee_Benefit_Per_Day_RatioRowDeleting?.Invoke(this, new Employee_Benefit_Per_Day_RatioRowChangeEvent((Employee_Benefit_Per_Day_RatioRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveEmployee_Benefit_Per_Day_RatioRow(Employee_Benefit_Per_Day_RatioRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportListing dSReportListing = new DSReportListing();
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
			xmlSchemaAttribute.FixedValue = dSReportListing.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "Employee_Benefit_Per_Day_RatioDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportListing.GetSchemaSerializable();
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
	public class Employee_Benefit_Per_SemiDataTable : TypedTableBase<Employee_Benefit_Per_SemiRow>
	{
		private DataColumn columnemployee_code;

		private DataColumn columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn amountColumn => columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_SemiRow this[int index] => (Employee_Benefit_Per_SemiRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_Per_SemiRowChangeEventHandler Employee_Benefit_Per_SemiRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_Per_SemiRowChangeEventHandler Employee_Benefit_Per_SemiRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_Per_SemiRowChangeEventHandler Employee_Benefit_Per_SemiRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_Per_SemiRowChangeEventHandler Employee_Benefit_Per_SemiRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_SemiDataTable()
		{
			TableName = "Employee_Benefit_Per_Semi";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_Benefit_Per_SemiDataTable(DataTable table)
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected Employee_Benefit_Per_SemiDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddEmployee_Benefit_Per_SemiRow(Employee_Benefit_Per_SemiRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_SemiRow AddEmployee_Benefit_Per_SemiRow(long employee_code, double amount)
		{
			Employee_Benefit_Per_SemiRow employee_Benefit_Per_SemiRow = (Employee_Benefit_Per_SemiRow)NewRow();
			object[] itemArray = new object[2] { employee_code, amount };
			employee_Benefit_Per_SemiRow.ItemArray = itemArray;
			Rows.Add(employee_Benefit_Per_SemiRow);
			return employee_Benefit_Per_SemiRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_SemiRow FindByemployee_code(long employee_code)
		{
			return (Employee_Benefit_Per_SemiRow)Rows.Find(new object[1] { employee_code });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			Employee_Benefit_Per_SemiDataTable employee_Benefit_Per_SemiDataTable = (Employee_Benefit_Per_SemiDataTable)base.Clone();
			employee_Benefit_Per_SemiDataTable.InitVars();
			return employee_Benefit_Per_SemiDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new Employee_Benefit_Per_SemiDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columnemployee_code = Columns["employee_code"];
			columnamount = Columns["amount"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columnemployee_code = new DataColumn("employee_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columnamount = new DataColumn("amount", typeof(double), null, MappingType.Element);
			Columns.Add(columnamount);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnemployee_code }, isPrimaryKey: true));
			columnemployee_code.AllowDBNull = false;
			columnemployee_code.Unique = true;
			columnemployee_code.Caption = "code";
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_SemiRow NewEmployee_Benefit_Per_SemiRow()
		{
			return (Employee_Benefit_Per_SemiRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new Employee_Benefit_Per_SemiRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(Employee_Benefit_Per_SemiRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (Employee_Benefit_Per_SemiRowChanged != null)
			{
				Employee_Benefit_Per_SemiRowChanged?.Invoke(this, new Employee_Benefit_Per_SemiRowChangeEvent((Employee_Benefit_Per_SemiRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (Employee_Benefit_Per_SemiRowChanging != null)
			{
				Employee_Benefit_Per_SemiRowChanging?.Invoke(this, new Employee_Benefit_Per_SemiRowChangeEvent((Employee_Benefit_Per_SemiRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (Employee_Benefit_Per_SemiRowDeleted != null)
			{
				Employee_Benefit_Per_SemiRowDeleted?.Invoke(this, new Employee_Benefit_Per_SemiRowChangeEvent((Employee_Benefit_Per_SemiRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (Employee_Benefit_Per_SemiRowDeleting != null)
			{
				Employee_Benefit_Per_SemiRowDeleting?.Invoke(this, new Employee_Benefit_Per_SemiRowChangeEvent((Employee_Benefit_Per_SemiRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveEmployee_Benefit_Per_SemiRow(Employee_Benefit_Per_SemiRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportListing dSReportListing = new DSReportListing();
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
			xmlSchemaAttribute.FixedValue = dSReportListing.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "Employee_Benefit_Per_SemiDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportListing.GetSchemaSerializable();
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
	public class Employee_Benefit_Per_MonthDataTable : TypedTableBase<Employee_Benefit_Per_MonthRow>
	{
		private DataColumn columnemployee_code;

		private DataColumn columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn amountColumn => columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_MonthRow this[int index] => (Employee_Benefit_Per_MonthRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_Per_MonthRowChangeEventHandler Employee_Benefit_Per_MonthRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_Per_MonthRowChangeEventHandler Employee_Benefit_Per_MonthRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_Per_MonthRowChangeEventHandler Employee_Benefit_Per_MonthRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_Per_MonthRowChangeEventHandler Employee_Benefit_Per_MonthRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_MonthDataTable()
		{
			TableName = "Employee_Benefit_Per_Month";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_Benefit_Per_MonthDataTable(DataTable table)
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected Employee_Benefit_Per_MonthDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddEmployee_Benefit_Per_MonthRow(Employee_Benefit_Per_MonthRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_MonthRow AddEmployee_Benefit_Per_MonthRow(long employee_code, double amount)
		{
			Employee_Benefit_Per_MonthRow employee_Benefit_Per_MonthRow = (Employee_Benefit_Per_MonthRow)NewRow();
			object[] itemArray = new object[2] { employee_code, amount };
			employee_Benefit_Per_MonthRow.ItemArray = itemArray;
			Rows.Add(employee_Benefit_Per_MonthRow);
			return employee_Benefit_Per_MonthRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_MonthRow FindByemployee_code(long employee_code)
		{
			return (Employee_Benefit_Per_MonthRow)Rows.Find(new object[1] { employee_code });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			Employee_Benefit_Per_MonthDataTable employee_Benefit_Per_MonthDataTable = (Employee_Benefit_Per_MonthDataTable)base.Clone();
			employee_Benefit_Per_MonthDataTable.InitVars();
			return employee_Benefit_Per_MonthDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new Employee_Benefit_Per_MonthDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columnemployee_code = Columns["employee_code"];
			columnamount = Columns["amount"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columnemployee_code = new DataColumn("employee_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columnamount = new DataColumn("amount", typeof(double), null, MappingType.Element);
			Columns.Add(columnamount);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnemployee_code }, isPrimaryKey: true));
			columnemployee_code.AllowDBNull = false;
			columnemployee_code.Unique = true;
			columnemployee_code.Caption = "code";
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_MonthRow NewEmployee_Benefit_Per_MonthRow()
		{
			return (Employee_Benefit_Per_MonthRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new Employee_Benefit_Per_MonthRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(Employee_Benefit_Per_MonthRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (Employee_Benefit_Per_MonthRowChanged != null)
			{
				Employee_Benefit_Per_MonthRowChanged?.Invoke(this, new Employee_Benefit_Per_MonthRowChangeEvent((Employee_Benefit_Per_MonthRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (Employee_Benefit_Per_MonthRowChanging != null)
			{
				Employee_Benefit_Per_MonthRowChanging?.Invoke(this, new Employee_Benefit_Per_MonthRowChangeEvent((Employee_Benefit_Per_MonthRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (Employee_Benefit_Per_MonthRowDeleted != null)
			{
				Employee_Benefit_Per_MonthRowDeleted?.Invoke(this, new Employee_Benefit_Per_MonthRowChangeEvent((Employee_Benefit_Per_MonthRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (Employee_Benefit_Per_MonthRowDeleting != null)
			{
				Employee_Benefit_Per_MonthRowDeleting?.Invoke(this, new Employee_Benefit_Per_MonthRowChangeEvent((Employee_Benefit_Per_MonthRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveEmployee_Benefit_Per_MonthRow(Employee_Benefit_Per_MonthRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportListing dSReportListing = new DSReportListing();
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
			xmlSchemaAttribute.FixedValue = dSReportListing.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "Employee_Benefit_Per_MonthDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportListing.GetSchemaSerializable();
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
	public class Employee_Benefit_Per_Holiday_RatioDataTable : TypedTableBase<Employee_Benefit_Per_Holiday_RatioRow>
	{
		private DataColumn columnemployee_code;

		private DataColumn columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn amountColumn => columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_Holiday_RatioRow this[int index] => (Employee_Benefit_Per_Holiday_RatioRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_Per_Holiday_RatioRowChangeEventHandler Employee_Benefit_Per_Holiday_RatioRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_Per_Holiday_RatioRowChangeEventHandler Employee_Benefit_Per_Holiday_RatioRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_Per_Holiday_RatioRowChangeEventHandler Employee_Benefit_Per_Holiday_RatioRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_Per_Holiday_RatioRowChangeEventHandler Employee_Benefit_Per_Holiday_RatioRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_Holiday_RatioDataTable()
		{
			TableName = "Employee_Benefit_Per_Holiday_Ratio";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_Benefit_Per_Holiday_RatioDataTable(DataTable table)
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected Employee_Benefit_Per_Holiday_RatioDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddEmployee_Benefit_Per_Holiday_RatioRow(Employee_Benefit_Per_Holiday_RatioRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_Holiday_RatioRow AddEmployee_Benefit_Per_Holiday_RatioRow(long employee_code, double amount)
		{
			Employee_Benefit_Per_Holiday_RatioRow employee_Benefit_Per_Holiday_RatioRow = (Employee_Benefit_Per_Holiday_RatioRow)NewRow();
			object[] itemArray = new object[2] { employee_code, amount };
			employee_Benefit_Per_Holiday_RatioRow.ItemArray = itemArray;
			Rows.Add(employee_Benefit_Per_Holiday_RatioRow);
			return employee_Benefit_Per_Holiday_RatioRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_Holiday_RatioRow FindByemployee_code(long employee_code)
		{
			return (Employee_Benefit_Per_Holiday_RatioRow)Rows.Find(new object[1] { employee_code });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			Employee_Benefit_Per_Holiday_RatioDataTable employee_Benefit_Per_Holiday_RatioDataTable = (Employee_Benefit_Per_Holiday_RatioDataTable)base.Clone();
			employee_Benefit_Per_Holiday_RatioDataTable.InitVars();
			return employee_Benefit_Per_Holiday_RatioDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new Employee_Benefit_Per_Holiday_RatioDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columnemployee_code = Columns["employee_code"];
			columnamount = Columns["amount"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columnemployee_code = new DataColumn("employee_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columnamount = new DataColumn("amount", typeof(double), null, MappingType.Element);
			Columns.Add(columnamount);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnemployee_code }, isPrimaryKey: true));
			columnemployee_code.AllowDBNull = false;
			columnemployee_code.Unique = true;
			columnemployee_code.Caption = "code";
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_Holiday_RatioRow NewEmployee_Benefit_Per_Holiday_RatioRow()
		{
			return (Employee_Benefit_Per_Holiday_RatioRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new Employee_Benefit_Per_Holiday_RatioRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(Employee_Benefit_Per_Holiday_RatioRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (Employee_Benefit_Per_Holiday_RatioRowChanged != null)
			{
				Employee_Benefit_Per_Holiday_RatioRowChanged?.Invoke(this, new Employee_Benefit_Per_Holiday_RatioRowChangeEvent((Employee_Benefit_Per_Holiday_RatioRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (Employee_Benefit_Per_Holiday_RatioRowChanging != null)
			{
				Employee_Benefit_Per_Holiday_RatioRowChanging?.Invoke(this, new Employee_Benefit_Per_Holiday_RatioRowChangeEvent((Employee_Benefit_Per_Holiday_RatioRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (Employee_Benefit_Per_Holiday_RatioRowDeleted != null)
			{
				Employee_Benefit_Per_Holiday_RatioRowDeleted?.Invoke(this, new Employee_Benefit_Per_Holiday_RatioRowChangeEvent((Employee_Benefit_Per_Holiday_RatioRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (Employee_Benefit_Per_Holiday_RatioRowDeleting != null)
			{
				Employee_Benefit_Per_Holiday_RatioRowDeleting?.Invoke(this, new Employee_Benefit_Per_Holiday_RatioRowChangeEvent((Employee_Benefit_Per_Holiday_RatioRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveEmployee_Benefit_Per_Holiday_RatioRow(Employee_Benefit_Per_Holiday_RatioRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportListing dSReportListing = new DSReportListing();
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
			xmlSchemaAttribute.FixedValue = dSReportListing.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "Employee_Benefit_Per_Holiday_RatioDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportListing.GetSchemaSerializable();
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
	public class Employee_Benefit_UO_Per_DayDataTable : TypedTableBase<Employee_Benefit_UO_Per_DayRow>
	{
		private DataColumn columnemployee_code;

		private DataColumn columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn amountColumn => columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_DayRow this[int index] => (Employee_Benefit_UO_Per_DayRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_UO_Per_DayRowChangeEventHandler Employee_Benefit_UO_Per_DayRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_UO_Per_DayRowChangeEventHandler Employee_Benefit_UO_Per_DayRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_UO_Per_DayRowChangeEventHandler Employee_Benefit_UO_Per_DayRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_UO_Per_DayRowChangeEventHandler Employee_Benefit_UO_Per_DayRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_DayDataTable()
		{
			TableName = "Employee_Benefit_UO_Per_Day";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_Benefit_UO_Per_DayDataTable(DataTable table)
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected Employee_Benefit_UO_Per_DayDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddEmployee_Benefit_UO_Per_DayRow(Employee_Benefit_UO_Per_DayRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_DayRow AddEmployee_Benefit_UO_Per_DayRow(long employee_code, double amount)
		{
			Employee_Benefit_UO_Per_DayRow employee_Benefit_UO_Per_DayRow = (Employee_Benefit_UO_Per_DayRow)NewRow();
			object[] itemArray = new object[2] { employee_code, amount };
			employee_Benefit_UO_Per_DayRow.ItemArray = itemArray;
			Rows.Add(employee_Benefit_UO_Per_DayRow);
			return employee_Benefit_UO_Per_DayRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_DayRow FindByemployee_code(long employee_code)
		{
			return (Employee_Benefit_UO_Per_DayRow)Rows.Find(new object[1] { employee_code });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			Employee_Benefit_UO_Per_DayDataTable employee_Benefit_UO_Per_DayDataTable = (Employee_Benefit_UO_Per_DayDataTable)base.Clone();
			employee_Benefit_UO_Per_DayDataTable.InitVars();
			return employee_Benefit_UO_Per_DayDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new Employee_Benefit_UO_Per_DayDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columnemployee_code = Columns["employee_code"];
			columnamount = Columns["amount"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columnemployee_code = new DataColumn("employee_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columnamount = new DataColumn("amount", typeof(double), null, MappingType.Element);
			Columns.Add(columnamount);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnemployee_code }, isPrimaryKey: true));
			columnemployee_code.AllowDBNull = false;
			columnemployee_code.Unique = true;
			columnemployee_code.Caption = "code";
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_DayRow NewEmployee_Benefit_UO_Per_DayRow()
		{
			return (Employee_Benefit_UO_Per_DayRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new Employee_Benefit_UO_Per_DayRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(Employee_Benefit_UO_Per_DayRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (Employee_Benefit_UO_Per_DayRowChanged != null)
			{
				Employee_Benefit_UO_Per_DayRowChanged?.Invoke(this, new Employee_Benefit_UO_Per_DayRowChangeEvent((Employee_Benefit_UO_Per_DayRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (Employee_Benefit_UO_Per_DayRowChanging != null)
			{
				Employee_Benefit_UO_Per_DayRowChanging?.Invoke(this, new Employee_Benefit_UO_Per_DayRowChangeEvent((Employee_Benefit_UO_Per_DayRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (Employee_Benefit_UO_Per_DayRowDeleted != null)
			{
				Employee_Benefit_UO_Per_DayRowDeleted?.Invoke(this, new Employee_Benefit_UO_Per_DayRowChangeEvent((Employee_Benefit_UO_Per_DayRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (Employee_Benefit_UO_Per_DayRowDeleting != null)
			{
				Employee_Benefit_UO_Per_DayRowDeleting?.Invoke(this, new Employee_Benefit_UO_Per_DayRowChangeEvent((Employee_Benefit_UO_Per_DayRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveEmployee_Benefit_UO_Per_DayRow(Employee_Benefit_UO_Per_DayRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportListing dSReportListing = new DSReportListing();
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
			xmlSchemaAttribute.FixedValue = dSReportListing.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "Employee_Benefit_UO_Per_DayDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportListing.GetSchemaSerializable();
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
	public class Employee_Benefit_UO_Per_Day_RatioDataTable : TypedTableBase<Employee_Benefit_UO_Per_Day_RatioRow>
	{
		private DataColumn columnemployee_code;

		private DataColumn columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn amountColumn => columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_Day_RatioRow this[int index] => (Employee_Benefit_UO_Per_Day_RatioRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_UO_Per_Day_RatioRowChangeEventHandler Employee_Benefit_UO_Per_Day_RatioRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_UO_Per_Day_RatioRowChangeEventHandler Employee_Benefit_UO_Per_Day_RatioRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_UO_Per_Day_RatioRowChangeEventHandler Employee_Benefit_UO_Per_Day_RatioRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_UO_Per_Day_RatioRowChangeEventHandler Employee_Benefit_UO_Per_Day_RatioRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_Day_RatioDataTable()
		{
			TableName = "Employee_Benefit_UO_Per_Day_Ratio";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_Benefit_UO_Per_Day_RatioDataTable(DataTable table)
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected Employee_Benefit_UO_Per_Day_RatioDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddEmployee_Benefit_UO_Per_Day_RatioRow(Employee_Benefit_UO_Per_Day_RatioRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_Day_RatioRow AddEmployee_Benefit_UO_Per_Day_RatioRow(long employee_code, double amount)
		{
			Employee_Benefit_UO_Per_Day_RatioRow employee_Benefit_UO_Per_Day_RatioRow = (Employee_Benefit_UO_Per_Day_RatioRow)NewRow();
			object[] itemArray = new object[2] { employee_code, amount };
			employee_Benefit_UO_Per_Day_RatioRow.ItemArray = itemArray;
			Rows.Add(employee_Benefit_UO_Per_Day_RatioRow);
			return employee_Benefit_UO_Per_Day_RatioRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_Day_RatioRow FindByemployee_code(long employee_code)
		{
			return (Employee_Benefit_UO_Per_Day_RatioRow)Rows.Find(new object[1] { employee_code });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			Employee_Benefit_UO_Per_Day_RatioDataTable employee_Benefit_UO_Per_Day_RatioDataTable = (Employee_Benefit_UO_Per_Day_RatioDataTable)base.Clone();
			employee_Benefit_UO_Per_Day_RatioDataTable.InitVars();
			return employee_Benefit_UO_Per_Day_RatioDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new Employee_Benefit_UO_Per_Day_RatioDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columnemployee_code = Columns["employee_code"];
			columnamount = Columns["amount"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columnemployee_code = new DataColumn("employee_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columnamount = new DataColumn("amount", typeof(double), null, MappingType.Element);
			Columns.Add(columnamount);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnemployee_code }, isPrimaryKey: true));
			columnemployee_code.AllowDBNull = false;
			columnemployee_code.Unique = true;
			columnemployee_code.Caption = "code";
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_Day_RatioRow NewEmployee_Benefit_UO_Per_Day_RatioRow()
		{
			return (Employee_Benefit_UO_Per_Day_RatioRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new Employee_Benefit_UO_Per_Day_RatioRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(Employee_Benefit_UO_Per_Day_RatioRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (Employee_Benefit_UO_Per_Day_RatioRowChanged != null)
			{
				Employee_Benefit_UO_Per_Day_RatioRowChanged?.Invoke(this, new Employee_Benefit_UO_Per_Day_RatioRowChangeEvent((Employee_Benefit_UO_Per_Day_RatioRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (Employee_Benefit_UO_Per_Day_RatioRowChanging != null)
			{
				Employee_Benefit_UO_Per_Day_RatioRowChanging?.Invoke(this, new Employee_Benefit_UO_Per_Day_RatioRowChangeEvent((Employee_Benefit_UO_Per_Day_RatioRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (Employee_Benefit_UO_Per_Day_RatioRowDeleted != null)
			{
				Employee_Benefit_UO_Per_Day_RatioRowDeleted?.Invoke(this, new Employee_Benefit_UO_Per_Day_RatioRowChangeEvent((Employee_Benefit_UO_Per_Day_RatioRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (Employee_Benefit_UO_Per_Day_RatioRowDeleting != null)
			{
				Employee_Benefit_UO_Per_Day_RatioRowDeleting?.Invoke(this, new Employee_Benefit_UO_Per_Day_RatioRowChangeEvent((Employee_Benefit_UO_Per_Day_RatioRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveEmployee_Benefit_UO_Per_Day_RatioRow(Employee_Benefit_UO_Per_Day_RatioRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportListing dSReportListing = new DSReportListing();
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
			xmlSchemaAttribute.FixedValue = dSReportListing.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "Employee_Benefit_UO_Per_Day_RatioDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportListing.GetSchemaSerializable();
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
	public class Employee_Benefit_UO_Per_MonthDataTable : TypedTableBase<Employee_Benefit_UO_Per_MonthRow>
	{
		private DataColumn columnemployee_code;

		private DataColumn columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn amountColumn => columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_MonthRow this[int index] => (Employee_Benefit_UO_Per_MonthRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_UO_Per_MonthRowChangeEventHandler Employee_Benefit_UO_Per_MonthRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_UO_Per_MonthRowChangeEventHandler Employee_Benefit_UO_Per_MonthRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_UO_Per_MonthRowChangeEventHandler Employee_Benefit_UO_Per_MonthRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_UO_Per_MonthRowChangeEventHandler Employee_Benefit_UO_Per_MonthRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_MonthDataTable()
		{
			TableName = "Employee_Benefit_UO_Per_Month";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_Benefit_UO_Per_MonthDataTable(DataTable table)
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected Employee_Benefit_UO_Per_MonthDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddEmployee_Benefit_UO_Per_MonthRow(Employee_Benefit_UO_Per_MonthRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_MonthRow AddEmployee_Benefit_UO_Per_MonthRow(long employee_code, double amount)
		{
			Employee_Benefit_UO_Per_MonthRow employee_Benefit_UO_Per_MonthRow = (Employee_Benefit_UO_Per_MonthRow)NewRow();
			object[] itemArray = new object[2] { employee_code, amount };
			employee_Benefit_UO_Per_MonthRow.ItemArray = itemArray;
			Rows.Add(employee_Benefit_UO_Per_MonthRow);
			return employee_Benefit_UO_Per_MonthRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_MonthRow FindByemployee_code(long employee_code)
		{
			return (Employee_Benefit_UO_Per_MonthRow)Rows.Find(new object[1] { employee_code });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			Employee_Benefit_UO_Per_MonthDataTable employee_Benefit_UO_Per_MonthDataTable = (Employee_Benefit_UO_Per_MonthDataTable)base.Clone();
			employee_Benefit_UO_Per_MonthDataTable.InitVars();
			return employee_Benefit_UO_Per_MonthDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new Employee_Benefit_UO_Per_MonthDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columnemployee_code = Columns["employee_code"];
			columnamount = Columns["amount"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columnemployee_code = new DataColumn("employee_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columnamount = new DataColumn("amount", typeof(double), null, MappingType.Element);
			Columns.Add(columnamount);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnemployee_code }, isPrimaryKey: true));
			columnemployee_code.AllowDBNull = false;
			columnemployee_code.Unique = true;
			columnemployee_code.Caption = "code";
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_MonthRow NewEmployee_Benefit_UO_Per_MonthRow()
		{
			return (Employee_Benefit_UO_Per_MonthRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new Employee_Benefit_UO_Per_MonthRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(Employee_Benefit_UO_Per_MonthRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (Employee_Benefit_UO_Per_MonthRowChanged != null)
			{
				Employee_Benefit_UO_Per_MonthRowChanged?.Invoke(this, new Employee_Benefit_UO_Per_MonthRowChangeEvent((Employee_Benefit_UO_Per_MonthRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (Employee_Benefit_UO_Per_MonthRowChanging != null)
			{
				Employee_Benefit_UO_Per_MonthRowChanging?.Invoke(this, new Employee_Benefit_UO_Per_MonthRowChangeEvent((Employee_Benefit_UO_Per_MonthRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (Employee_Benefit_UO_Per_MonthRowDeleted != null)
			{
				Employee_Benefit_UO_Per_MonthRowDeleted?.Invoke(this, new Employee_Benefit_UO_Per_MonthRowChangeEvent((Employee_Benefit_UO_Per_MonthRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (Employee_Benefit_UO_Per_MonthRowDeleting != null)
			{
				Employee_Benefit_UO_Per_MonthRowDeleting?.Invoke(this, new Employee_Benefit_UO_Per_MonthRowChangeEvent((Employee_Benefit_UO_Per_MonthRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveEmployee_Benefit_UO_Per_MonthRow(Employee_Benefit_UO_Per_MonthRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportListing dSReportListing = new DSReportListing();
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
			xmlSchemaAttribute.FixedValue = dSReportListing.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "Employee_Benefit_UO_Per_MonthDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportListing.GetSchemaSerializable();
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
	public class Employee_Benefit_UO_Per_SemiDataTable : TypedTableBase<Employee_Benefit_UO_Per_SemiRow>
	{
		private DataColumn columnemployee_code;

		private DataColumn columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn amountColumn => columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_SemiRow this[int index] => (Employee_Benefit_UO_Per_SemiRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_UO_Per_SemiRowChangeEventHandler Employee_Benefit_UO_Per_SemiRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_UO_Per_SemiRowChangeEventHandler Employee_Benefit_UO_Per_SemiRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_UO_Per_SemiRowChangeEventHandler Employee_Benefit_UO_Per_SemiRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_UO_Per_SemiRowChangeEventHandler Employee_Benefit_UO_Per_SemiRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_SemiDataTable()
		{
			TableName = "Employee_Benefit_UO_Per_Semi";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_Benefit_UO_Per_SemiDataTable(DataTable table)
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected Employee_Benefit_UO_Per_SemiDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddEmployee_Benefit_UO_Per_SemiRow(Employee_Benefit_UO_Per_SemiRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_SemiRow AddEmployee_Benefit_UO_Per_SemiRow(long employee_code, double amount)
		{
			Employee_Benefit_UO_Per_SemiRow employee_Benefit_UO_Per_SemiRow = (Employee_Benefit_UO_Per_SemiRow)NewRow();
			object[] itemArray = new object[2] { employee_code, amount };
			employee_Benefit_UO_Per_SemiRow.ItemArray = itemArray;
			Rows.Add(employee_Benefit_UO_Per_SemiRow);
			return employee_Benefit_UO_Per_SemiRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_SemiRow FindByemployee_code(long employee_code)
		{
			return (Employee_Benefit_UO_Per_SemiRow)Rows.Find(new object[1] { employee_code });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			Employee_Benefit_UO_Per_SemiDataTable employee_Benefit_UO_Per_SemiDataTable = (Employee_Benefit_UO_Per_SemiDataTable)base.Clone();
			employee_Benefit_UO_Per_SemiDataTable.InitVars();
			return employee_Benefit_UO_Per_SemiDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new Employee_Benefit_UO_Per_SemiDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columnemployee_code = Columns["employee_code"];
			columnamount = Columns["amount"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columnemployee_code = new DataColumn("employee_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columnamount = new DataColumn("amount", typeof(double), null, MappingType.Element);
			Columns.Add(columnamount);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnemployee_code }, isPrimaryKey: true));
			columnemployee_code.AllowDBNull = false;
			columnemployee_code.Unique = true;
			columnemployee_code.Caption = "code";
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_SemiRow NewEmployee_Benefit_UO_Per_SemiRow()
		{
			return (Employee_Benefit_UO_Per_SemiRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new Employee_Benefit_UO_Per_SemiRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(Employee_Benefit_UO_Per_SemiRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (Employee_Benefit_UO_Per_SemiRowChanged != null)
			{
				Employee_Benefit_UO_Per_SemiRowChanged?.Invoke(this, new Employee_Benefit_UO_Per_SemiRowChangeEvent((Employee_Benefit_UO_Per_SemiRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (Employee_Benefit_UO_Per_SemiRowChanging != null)
			{
				Employee_Benefit_UO_Per_SemiRowChanging?.Invoke(this, new Employee_Benefit_UO_Per_SemiRowChangeEvent((Employee_Benefit_UO_Per_SemiRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (Employee_Benefit_UO_Per_SemiRowDeleted != null)
			{
				Employee_Benefit_UO_Per_SemiRowDeleted?.Invoke(this, new Employee_Benefit_UO_Per_SemiRowChangeEvent((Employee_Benefit_UO_Per_SemiRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (Employee_Benefit_UO_Per_SemiRowDeleting != null)
			{
				Employee_Benefit_UO_Per_SemiRowDeleting?.Invoke(this, new Employee_Benefit_UO_Per_SemiRowChangeEvent((Employee_Benefit_UO_Per_SemiRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveEmployee_Benefit_UO_Per_SemiRow(Employee_Benefit_UO_Per_SemiRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportListing dSReportListing = new DSReportListing();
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
			xmlSchemaAttribute.FixedValue = dSReportListing.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "Employee_Benefit_UO_Per_SemiDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportListing.GetSchemaSerializable();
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
	public class Employee_Benefit_UO_Per_Holiday_RatioDataTable : TypedTableBase<Employee_Benefit_UO_Per_Holiday_RatioRow>
	{
		private DataColumn columnemployee_code;

		private DataColumn columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn amountColumn => columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_Holiday_RatioRow this[int index] => (Employee_Benefit_UO_Per_Holiday_RatioRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_UO_Per_Holiday_RatioRowChangeEventHandler Employee_Benefit_UO_Per_Holiday_RatioRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_UO_Per_Holiday_RatioRowChangeEventHandler Employee_Benefit_UO_Per_Holiday_RatioRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_UO_Per_Holiday_RatioRowChangeEventHandler Employee_Benefit_UO_Per_Holiday_RatioRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Benefit_UO_Per_Holiday_RatioRowChangeEventHandler Employee_Benefit_UO_Per_Holiday_RatioRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_Holiday_RatioDataTable()
		{
			TableName = "Employee_Benefit_UO_Per_Holiday_Ratio";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_Benefit_UO_Per_Holiday_RatioDataTable(DataTable table)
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected Employee_Benefit_UO_Per_Holiday_RatioDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddEmployee_Benefit_UO_Per_Holiday_RatioRow(Employee_Benefit_UO_Per_Holiday_RatioRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_Holiday_RatioRow AddEmployee_Benefit_UO_Per_Holiday_RatioRow(long employee_code, double amount)
		{
			Employee_Benefit_UO_Per_Holiday_RatioRow employee_Benefit_UO_Per_Holiday_RatioRow = (Employee_Benefit_UO_Per_Holiday_RatioRow)NewRow();
			object[] itemArray = new object[2] { employee_code, amount };
			employee_Benefit_UO_Per_Holiday_RatioRow.ItemArray = itemArray;
			Rows.Add(employee_Benefit_UO_Per_Holiday_RatioRow);
			return employee_Benefit_UO_Per_Holiday_RatioRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_Holiday_RatioRow FindByemployee_code(long employee_code)
		{
			return (Employee_Benefit_UO_Per_Holiday_RatioRow)Rows.Find(new object[1] { employee_code });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			Employee_Benefit_UO_Per_Holiday_RatioDataTable employee_Benefit_UO_Per_Holiday_RatioDataTable = (Employee_Benefit_UO_Per_Holiday_RatioDataTable)base.Clone();
			employee_Benefit_UO_Per_Holiday_RatioDataTable.InitVars();
			return employee_Benefit_UO_Per_Holiday_RatioDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new Employee_Benefit_UO_Per_Holiday_RatioDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columnemployee_code = Columns["employee_code"];
			columnamount = Columns["amount"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columnemployee_code = new DataColumn("employee_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columnamount = new DataColumn("amount", typeof(double), null, MappingType.Element);
			Columns.Add(columnamount);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnemployee_code }, isPrimaryKey: true));
			columnemployee_code.AllowDBNull = false;
			columnemployee_code.Unique = true;
			columnemployee_code.Caption = "code";
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_Holiday_RatioRow NewEmployee_Benefit_UO_Per_Holiday_RatioRow()
		{
			return (Employee_Benefit_UO_Per_Holiday_RatioRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new Employee_Benefit_UO_Per_Holiday_RatioRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(Employee_Benefit_UO_Per_Holiday_RatioRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (Employee_Benefit_UO_Per_Holiday_RatioRowChanged != null)
			{
				Employee_Benefit_UO_Per_Holiday_RatioRowChanged?.Invoke(this, new Employee_Benefit_UO_Per_Holiday_RatioRowChangeEvent((Employee_Benefit_UO_Per_Holiday_RatioRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (Employee_Benefit_UO_Per_Holiday_RatioRowChanging != null)
			{
				Employee_Benefit_UO_Per_Holiday_RatioRowChanging?.Invoke(this, new Employee_Benefit_UO_Per_Holiday_RatioRowChangeEvent((Employee_Benefit_UO_Per_Holiday_RatioRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (Employee_Benefit_UO_Per_Holiday_RatioRowDeleted != null)
			{
				Employee_Benefit_UO_Per_Holiday_RatioRowDeleted?.Invoke(this, new Employee_Benefit_UO_Per_Holiday_RatioRowChangeEvent((Employee_Benefit_UO_Per_Holiday_RatioRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (Employee_Benefit_UO_Per_Holiday_RatioRowDeleting != null)
			{
				Employee_Benefit_UO_Per_Holiday_RatioRowDeleting?.Invoke(this, new Employee_Benefit_UO_Per_Holiday_RatioRowChangeEvent((Employee_Benefit_UO_Per_Holiday_RatioRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveEmployee_Benefit_UO_Per_Holiday_RatioRow(Employee_Benefit_UO_Per_Holiday_RatioRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportListing dSReportListing = new DSReportListing();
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
			xmlSchemaAttribute.FixedValue = dSReportListing.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "Employee_Benefit_UO_Per_Holiday_RatioDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportListing.GetSchemaSerializable();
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

	public class BenefitRow : DataRow
	{
		private BenefitDataTable tableBenefit;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long code
		{
			get
			{
				return Conversions.ToLong(base[tableBenefit.codeColumn]);
			}
			set
			{
				base[tableBenefit.codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string name
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableBenefit.nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'name' in table 'Benefit' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableBenefit.nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string type
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableBenefit.typeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'type' in table 'Benefit' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableBenefit.typeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string type_name
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableBenefit.type_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'type_name' in table 'Benefit' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableBenefit.type_nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal BenefitRow(DataRowBuilder rb)
			: base(rb)
		{
			tableBenefit = (BenefitDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsnameNull()
		{
			return IsNull(tableBenefit.nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetnameNull()
		{
			base[tableBenefit.nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IstypeNull()
		{
			return IsNull(tableBenefit.typeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SettypeNull()
		{
			base[tableBenefit.typeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Istype_nameNull()
		{
			return IsNull(tableBenefit.type_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Settype_nameNull()
		{
			base[tableBenefit.type_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class AdjustmentRow : DataRow
	{
		private AdjustmentDataTable tableAdjustment;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long code
		{
			get
			{
				return Conversions.ToLong(base[tableAdjustment.codeColumn]);
			}
			set
			{
				base[tableAdjustment.codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string name
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableAdjustment.nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'name' in table 'Adjustment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAdjustment.nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string type
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableAdjustment.typeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'type' in table 'Adjustment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAdjustment.typeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string type_name
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableAdjustment.type_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'type_name' in table 'Adjustment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAdjustment.type_nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal AdjustmentRow(DataRowBuilder rb)
			: base(rb)
		{
			tableAdjustment = (AdjustmentDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsnameNull()
		{
			return IsNull(tableAdjustment.nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetnameNull()
		{
			base[tableAdjustment.nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IstypeNull()
		{
			return IsNull(tableAdjustment.typeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SettypeNull()
		{
			base[tableAdjustment.typeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Istype_nameNull()
		{
			return IsNull(tableAdjustment.type_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Settype_nameNull()
		{
			base[tableAdjustment.type_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class Employee_SummaryRow : DataRow
	{
		private Employee_SummaryDataTable tableEmployee_Summary;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long code
		{
			get
			{
				return Conversions.ToLong(base[tableEmployee_Summary.codeColumn]);
			}
			set
			{
				base[tableEmployee_Summary.codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string company_id
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Summary.company_idColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'company_id' in table 'Employee_Summary' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Summary.company_idColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string last_name
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Summary.last_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'last_name' in table 'Employee_Summary' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Summary.last_nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string first_name
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Summary.first_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'first_name' in table 'Employee_Summary' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Summary.first_nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string middle_name
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Summary.middle_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'middle_name' in table 'Employee_Summary' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Summary.middle_nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string suffix
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Summary.suffixColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'suffix' in table 'Employee_Summary' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Summary.suffixColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string gender
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Summary.genderColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'gender' in table 'Employee_Summary' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Summary.genderColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DateTime birthdate
		{
			get
			{
				try
				{
					return Conversions.ToDate(base[tableEmployee_Summary.birthdateColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'birthdate' in table 'Employee_Summary' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Summary.birthdateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string civil_status
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Summary.civil_statusColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'civil_status' in table 'Employee_Summary' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Summary.civil_statusColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string _alias
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Summary.aliasColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'alias' in table 'Employee_Summary' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Summary.aliasColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string phone
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Summary.phoneColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'phone' in table 'Employee_Summary' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Summary.phoneColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string email
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Summary.emailColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'email' in table 'Employee_Summary' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Summary.emailColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string province
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Summary.provinceColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'province' in table 'Employee_Summary' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Summary.provinceColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string city
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Summary.cityColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'city' in table 'Employee_Summary' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Summary.cityColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string street
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Summary.streetColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'street' in table 'Employee_Summary' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Summary.streetColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string emergency_name
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Summary.emergency_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'emergency_name' in table 'Employee_Summary' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Summary.emergency_nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string emergency_relation
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Summary.emergency_relationColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'emergency_relation' in table 'Employee_Summary' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Summary.emergency_relationColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string emergency_phone
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Summary.emergency_phoneColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'emergency_phone' in table 'Employee_Summary' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Summary.emergency_phoneColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string emergency_address
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Summary.emergency_addressColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'emergency_address' in table 'Employee_Summary' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Summary.emergency_addressColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string atm_no
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Summary.atm_noColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'atm_no' in table 'Employee_Summary' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Summary.atm_noColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string tin
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Summary.tinColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'tin' in table 'Employee_Summary' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Summary.tinColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string sss
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Summary.sssColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'sss' in table 'Employee_Summary' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Summary.sssColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string philhealth
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Summary.philhealthColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'philhealth' in table 'Employee_Summary' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Summary.philhealthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string pagibig
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Summary.pagibigColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'pagibig' in table 'Employee_Summary' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Summary.pagibigColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string unifed
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Summary.unifedColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'unifed' in table 'Employee_Summary' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Summary.unifedColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string driver
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Summary.driverColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'driver' in table 'Employee_Summary' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Summary.driverColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string picture_path
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Summary.picture_pathColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'picture_path' in table 'Employee_Summary' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Summary.picture_pathColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_SummaryRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEmployee_Summary = (Employee_SummaryDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Iscompany_idNull()
		{
			return IsNull(tableEmployee_Summary.company_idColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setcompany_idNull()
		{
			base[tableEmployee_Summary.company_idColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Islast_nameNull()
		{
			return IsNull(tableEmployee_Summary.last_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setlast_nameNull()
		{
			base[tableEmployee_Summary.last_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isfirst_nameNull()
		{
			return IsNull(tableEmployee_Summary.first_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setfirst_nameNull()
		{
			base[tableEmployee_Summary.first_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Ismiddle_nameNull()
		{
			return IsNull(tableEmployee_Summary.middle_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setmiddle_nameNull()
		{
			base[tableEmployee_Summary.middle_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IssuffixNull()
		{
			return IsNull(tableEmployee_Summary.suffixColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetsuffixNull()
		{
			base[tableEmployee_Summary.suffixColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsgenderNull()
		{
			return IsNull(tableEmployee_Summary.genderColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetgenderNull()
		{
			base[tableEmployee_Summary.genderColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsbirthdateNull()
		{
			return IsNull(tableEmployee_Summary.birthdateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetbirthdateNull()
		{
			base[tableEmployee_Summary.birthdateColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Iscivil_statusNull()
		{
			return IsNull(tableEmployee_Summary.civil_statusColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setcivil_statusNull()
		{
			base[tableEmployee_Summary.civil_statusColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Is_aliasNull()
		{
			return IsNull(tableEmployee_Summary.aliasColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Set_aliasNull()
		{
			base[tableEmployee_Summary.aliasColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsphoneNull()
		{
			return IsNull(tableEmployee_Summary.phoneColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetphoneNull()
		{
			base[tableEmployee_Summary.phoneColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsemailNull()
		{
			return IsNull(tableEmployee_Summary.emailColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetemailNull()
		{
			base[tableEmployee_Summary.emailColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsprovinceNull()
		{
			return IsNull(tableEmployee_Summary.provinceColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetprovinceNull()
		{
			base[tableEmployee_Summary.provinceColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IscityNull()
		{
			return IsNull(tableEmployee_Summary.cityColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetcityNull()
		{
			base[tableEmployee_Summary.cityColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsstreetNull()
		{
			return IsNull(tableEmployee_Summary.streetColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetstreetNull()
		{
			base[tableEmployee_Summary.streetColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isemergency_nameNull()
		{
			return IsNull(tableEmployee_Summary.emergency_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setemergency_nameNull()
		{
			base[tableEmployee_Summary.emergency_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isemergency_relationNull()
		{
			return IsNull(tableEmployee_Summary.emergency_relationColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setemergency_relationNull()
		{
			base[tableEmployee_Summary.emergency_relationColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isemergency_phoneNull()
		{
			return IsNull(tableEmployee_Summary.emergency_phoneColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setemergency_phoneNull()
		{
			base[tableEmployee_Summary.emergency_phoneColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isemergency_addressNull()
		{
			return IsNull(tableEmployee_Summary.emergency_addressColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setemergency_addressNull()
		{
			base[tableEmployee_Summary.emergency_addressColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isatm_noNull()
		{
			return IsNull(tableEmployee_Summary.atm_noColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setatm_noNull()
		{
			base[tableEmployee_Summary.atm_noColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IstinNull()
		{
			return IsNull(tableEmployee_Summary.tinColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SettinNull()
		{
			base[tableEmployee_Summary.tinColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IssssNull()
		{
			return IsNull(tableEmployee_Summary.sssColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetsssNull()
		{
			base[tableEmployee_Summary.sssColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsphilhealthNull()
		{
			return IsNull(tableEmployee_Summary.philhealthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetphilhealthNull()
		{
			base[tableEmployee_Summary.philhealthColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IspagibigNull()
		{
			return IsNull(tableEmployee_Summary.pagibigColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetpagibigNull()
		{
			base[tableEmployee_Summary.pagibigColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsunifedNull()
		{
			return IsNull(tableEmployee_Summary.unifedColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetunifedNull()
		{
			base[tableEmployee_Summary.unifedColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsdriverNull()
		{
			return IsNull(tableEmployee_Summary.driverColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetdriverNull()
		{
			base[tableEmployee_Summary.driverColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Ispicture_pathNull()
		{
			return IsNull(tableEmployee_Summary.picture_pathColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setpicture_pathNull()
		{
			base[tableEmployee_Summary.picture_pathColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class Employee_Salary_RateRow : DataRow
	{
		private Employee_Salary_RateDataTable tableEmployee_Salary_Rate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long employee_code
		{
			get
			{
				return Conversions.ToLong(base[tableEmployee_Salary_Rate.employee_codeColumn]);
			}
			set
			{
				base[tableEmployee_Salary_Rate.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DateTime _date
		{
			get
			{
				return Conversions.ToDate(base[tableEmployee_Salary_Rate.dateColumn]);
			}
			set
			{
				base[tableEmployee_Salary_Rate.dateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string type
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Salary_Rate.typeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'type' in table 'Employee_Salary_Rate' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Salary_Rate.typeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal eemr
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableEmployee_Salary_Rate.eemrColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'eemr' in table 'Employee_Salary_Rate' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Salary_Rate.eemrColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal salary
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableEmployee_Salary_Rate.salaryColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'salary' in table 'Employee_Salary_Rate' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Salary_Rate.salaryColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal cola
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableEmployee_Salary_Rate.colaColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'cola' in table 'Employee_Salary_Rate' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Salary_Rate.colaColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string mwe
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Salary_Rate.mweColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'mwe' in table 'Employee_Salary_Rate' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Salary_Rate.mweColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string _region
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Salary_Rate.regionColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'region' in table 'Employee_Salary_Rate' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Salary_Rate.regionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string department
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Salary_Rate.departmentColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'department' in table 'Employee_Salary_Rate' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Salary_Rate.departmentColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string company_position
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Salary_Rate.company_positionColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'company_position' in table 'Employee_Salary_Rate' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Salary_Rate.company_positionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string grouping_name
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Salary_Rate.grouping_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'grouping_name' in table 'Employee_Salary_Rate' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Salary_Rate.grouping_nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_Salary_RateRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEmployee_Salary_Rate = (Employee_Salary_RateDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IstypeNull()
		{
			return IsNull(tableEmployee_Salary_Rate.typeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SettypeNull()
		{
			base[tableEmployee_Salary_Rate.typeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IseemrNull()
		{
			return IsNull(tableEmployee_Salary_Rate.eemrColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SeteemrNull()
		{
			base[tableEmployee_Salary_Rate.eemrColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IssalaryNull()
		{
			return IsNull(tableEmployee_Salary_Rate.salaryColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetsalaryNull()
		{
			base[tableEmployee_Salary_Rate.salaryColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IscolaNull()
		{
			return IsNull(tableEmployee_Salary_Rate.colaColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetcolaNull()
		{
			base[tableEmployee_Salary_Rate.colaColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsmweNull()
		{
			return IsNull(tableEmployee_Salary_Rate.mweColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetmweNull()
		{
			base[tableEmployee_Salary_Rate.mweColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Is_regionNull()
		{
			return IsNull(tableEmployee_Salary_Rate.regionColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Set_regionNull()
		{
			base[tableEmployee_Salary_Rate.regionColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsdepartmentNull()
		{
			return IsNull(tableEmployee_Salary_Rate.departmentColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetdepartmentNull()
		{
			base[tableEmployee_Salary_Rate.departmentColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Iscompany_positionNull()
		{
			return IsNull(tableEmployee_Salary_Rate.company_positionColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setcompany_positionNull()
		{
			base[tableEmployee_Salary_Rate.company_positionColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isgrouping_nameNull()
		{
			return IsNull(tableEmployee_Salary_Rate.grouping_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setgrouping_nameNull()
		{
			base[tableEmployee_Salary_Rate.grouping_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class Employee_EmploymentRow : DataRow
	{
		private Employee_EmploymentDataTable tableEmployee_Employment;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long employee_code
		{
			get
			{
				return Conversions.ToLong(base[tableEmployee_Employment.employee_codeColumn]);
			}
			set
			{
				base[tableEmployee_Employment.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DateTime start_date
		{
			get
			{
				return Conversions.ToDate(base[tableEmployee_Employment.start_dateColumn]);
			}
			set
			{
				base[tableEmployee_Employment.start_dateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DateTime end_date
		{
			get
			{
				try
				{
					return Conversions.ToDate(base[tableEmployee_Employment.end_dateColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'end_date' in table 'Employee_Employment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Employment.end_dateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string type
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Employment.typeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'type' in table 'Employee_Employment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Employment.typeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string status
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Employment.statusColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'status' in table 'Employee_Employment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Employment.statusColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_EmploymentRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEmployee_Employment = (Employee_EmploymentDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isend_dateNull()
		{
			return IsNull(tableEmployee_Employment.end_dateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setend_dateNull()
		{
			base[tableEmployee_Employment.end_dateColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IstypeNull()
		{
			return IsNull(tableEmployee_Employment.typeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SettypeNull()
		{
			base[tableEmployee_Employment.typeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsstatusNull()
		{
			return IsNull(tableEmployee_Employment.statusColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetstatusNull()
		{
			base[tableEmployee_Employment.statusColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class Employee_DeMinimis_BenefitRow : DataRow
	{
		private Employee_DeMinimis_BenefitDataTable tableEmployee_DeMinimis_Benefit;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long employee_code
		{
			get
			{
				return Conversions.ToLong(base[tableEmployee_DeMinimis_Benefit.employee_codeColumn]);
			}
			set
			{
				base[tableEmployee_DeMinimis_Benefit.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DateTime from_date
		{
			get
			{
				return Conversions.ToDate(base[tableEmployee_DeMinimis_Benefit.from_dateColumn]);
			}
			set
			{
				base[tableEmployee_DeMinimis_Benefit.from_dateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DateTime to_date
		{
			get
			{
				try
				{
					return Conversions.ToDate(base[tableEmployee_DeMinimis_Benefit.to_dateColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'to_date' in table 'Employee_DeMinimis_Benefit' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_DeMinimis_Benefit.to_dateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string benefit_name
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_DeMinimis_Benefit.benefit_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'benefit_name' in table 'Employee_DeMinimis_Benefit' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_DeMinimis_Benefit.benefit_nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal amount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableEmployee_DeMinimis_Benefit.amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'amount' in table 'Employee_DeMinimis_Benefit' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_DeMinimis_Benefit.amountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string pay_period
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_DeMinimis_Benefit.pay_periodColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'pay_period' in table 'Employee_DeMinimis_Benefit' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_DeMinimis_Benefit.pay_periodColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_DeMinimis_BenefitRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEmployee_DeMinimis_Benefit = (Employee_DeMinimis_BenefitDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isto_dateNull()
		{
			return IsNull(tableEmployee_DeMinimis_Benefit.to_dateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setto_dateNull()
		{
			base[tableEmployee_DeMinimis_Benefit.to_dateColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isbenefit_nameNull()
		{
			return IsNull(tableEmployee_DeMinimis_Benefit.benefit_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setbenefit_nameNull()
		{
			base[tableEmployee_DeMinimis_Benefit.benefit_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsamountNull()
		{
			return IsNull(tableEmployee_DeMinimis_Benefit.amountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetamountNull()
		{
			base[tableEmployee_DeMinimis_Benefit.amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Ispay_periodNull()
		{
			return IsNull(tableEmployee_DeMinimis_Benefit.pay_periodColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setpay_periodNull()
		{
			base[tableEmployee_DeMinimis_Benefit.pay_periodColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class UtilityRow : DataRow
	{
		private UtilityDataTable tableUtility;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string logo_path
		{
			get
			{
				return Conversions.ToString(base[tableUtility.logo_pathColumn]);
			}
			set
			{
				base[tableUtility.logo_pathColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal UtilityRow(DataRowBuilder rb)
			: base(rb)
		{
			tableUtility = (UtilityDataTable)Table;
		}
	}

	public class ItemRow : DataRow
	{
		private ItemDataTable tableItem;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long code
		{
			get
			{
				return Conversions.ToLong(base[tableItem.codeColumn]);
			}
			set
			{
				base[tableItem.codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string name
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableItem.nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'name' in table 'Item' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableItem.nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string unit_measure
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableItem.unit_measureColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'unit_measure' in table 'Item' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableItem.unit_measureColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public double cost
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableItem.costColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'cost' in table 'Item' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableItem.costColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string inactive
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableItem.inactiveColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'inactive' in table 'Item' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableItem.inactiveColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal ItemRow(DataRowBuilder rb)
			: base(rb)
		{
			tableItem = (ItemDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsnameNull()
		{
			return IsNull(tableItem.nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetnameNull()
		{
			base[tableItem.nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isunit_measureNull()
		{
			return IsNull(tableItem.unit_measureColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setunit_measureNull()
		{
			base[tableItem.unit_measureColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IscostNull()
		{
			return IsNull(tableItem.costColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetcostNull()
		{
			base[tableItem.costColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsinactiveNull()
		{
			return IsNull(tableItem.inactiveColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetinactiveNull()
		{
			base[tableItem.inactiveColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class Employee_NameRow : DataRow
	{
		private Employee_NameDataTable tableEmployee_Name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long code
		{
			get
			{
				return Conversions.ToLong(base[tableEmployee_Name.codeColumn]);
			}
			set
			{
				base[tableEmployee_Name.codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string company_id
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Name.company_idColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'company_id' in table 'Employee_Name' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Name.company_idColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string last_name
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Name.last_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'last_name' in table 'Employee_Name' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Name.last_nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string first_name
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Name.first_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'first_name' in table 'Employee_Name' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Name.first_nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string middle_name
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Name.middle_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'middle_name' in table 'Employee_Name' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Name.middle_nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string suffix
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Name.suffixColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'suffix' in table 'Employee_Name' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Name.suffixColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_NameRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEmployee_Name = (Employee_NameDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Iscompany_idNull()
		{
			return IsNull(tableEmployee_Name.company_idColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setcompany_idNull()
		{
			base[tableEmployee_Name.company_idColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Islast_nameNull()
		{
			return IsNull(tableEmployee_Name.last_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setlast_nameNull()
		{
			base[tableEmployee_Name.last_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isfirst_nameNull()
		{
			return IsNull(tableEmployee_Name.first_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setfirst_nameNull()
		{
			base[tableEmployee_Name.first_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Ismiddle_nameNull()
		{
			return IsNull(tableEmployee_Name.middle_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setmiddle_nameNull()
		{
			base[tableEmployee_Name.middle_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IssuffixNull()
		{
			return IsNull(tableEmployee_Name.suffixColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetsuffixNull()
		{
			base[tableEmployee_Name.suffixColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class Employee_DeMinimis_Per_DayRow : DataRow
	{
		private Employee_DeMinimis_Per_DayDataTable tableEmployee_DeMinimis_Per_Day;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long employee_code
		{
			get
			{
				return Conversions.ToLong(base[tableEmployee_DeMinimis_Per_Day.employee_codeColumn]);
			}
			set
			{
				base[tableEmployee_DeMinimis_Per_Day.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public double amount
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableEmployee_DeMinimis_Per_Day.amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'amount' in table 'Employee_DeMinimis_Per_Day' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_DeMinimis_Per_Day.amountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_DeMinimis_Per_DayRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEmployee_DeMinimis_Per_Day = (Employee_DeMinimis_Per_DayDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsamountNull()
		{
			return IsNull(tableEmployee_DeMinimis_Per_Day.amountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetamountNull()
		{
			base[tableEmployee_DeMinimis_Per_Day.amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class Employee_DeMinimis_Per_SemiRow : DataRow
	{
		private Employee_DeMinimis_Per_SemiDataTable tableEmployee_DeMinimis_Per_Semi;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long employee_code
		{
			get
			{
				return Conversions.ToLong(base[tableEmployee_DeMinimis_Per_Semi.employee_codeColumn]);
			}
			set
			{
				base[tableEmployee_DeMinimis_Per_Semi.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public double amount
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableEmployee_DeMinimis_Per_Semi.amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'amount' in table 'Employee_DeMinimis_Per_Semi' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_DeMinimis_Per_Semi.amountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_DeMinimis_Per_SemiRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEmployee_DeMinimis_Per_Semi = (Employee_DeMinimis_Per_SemiDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsamountNull()
		{
			return IsNull(tableEmployee_DeMinimis_Per_Semi.amountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetamountNull()
		{
			base[tableEmployee_DeMinimis_Per_Semi.amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class Employee_DeMinimis_Per_MonthRow : DataRow
	{
		private Employee_DeMinimis_Per_MonthDataTable tableEmployee_DeMinimis_Per_Month;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long employee_code
		{
			get
			{
				return Conversions.ToLong(base[tableEmployee_DeMinimis_Per_Month.employee_codeColumn]);
			}
			set
			{
				base[tableEmployee_DeMinimis_Per_Month.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public double amount
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableEmployee_DeMinimis_Per_Month.amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'amount' in table 'Employee_DeMinimis_Per_Month' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_DeMinimis_Per_Month.amountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_DeMinimis_Per_MonthRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEmployee_DeMinimis_Per_Month = (Employee_DeMinimis_Per_MonthDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsamountNull()
		{
			return IsNull(tableEmployee_DeMinimis_Per_Month.amountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetamountNull()
		{
			base[tableEmployee_DeMinimis_Per_Month.amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class Employee_ReferenceRow : DataRow
	{
		private Employee_ReferenceDataTable tableEmployee_Reference;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long employee_code
		{
			get
			{
				return Conversions.ToLong(base[tableEmployee_Reference.employee_codeColumn]);
			}
			set
			{
				base[tableEmployee_Reference.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long other_company_no
		{
			get
			{
				return Conversions.ToLong(base[tableEmployee_Reference.other_company_noColumn]);
			}
			set
			{
				base[tableEmployee_Reference.other_company_noColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string membership_no
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Reference.membership_noColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'membership_no' in table 'Employee_Reference' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Reference.membership_noColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_ReferenceRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEmployee_Reference = (Employee_ReferenceDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Ismembership_noNull()
		{
			return IsNull(tableEmployee_Reference.membership_noColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setmembership_noNull()
		{
			base[tableEmployee_Reference.membership_noColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class Employee_DeMinimis_Per_Day_RatioRow : DataRow
	{
		private Employee_DeMinimis_Per_Day_RatioDataTable tableEmployee_DeMinimis_Per_Day_Ratio;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long employee_code
		{
			get
			{
				return Conversions.ToLong(base[tableEmployee_DeMinimis_Per_Day_Ratio.employee_codeColumn]);
			}
			set
			{
				base[tableEmployee_DeMinimis_Per_Day_Ratio.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public double amount
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableEmployee_DeMinimis_Per_Day_Ratio.amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'amount' in table 'Employee_DeMinimis_Per_Day_Ratio' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_DeMinimis_Per_Day_Ratio.amountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_DeMinimis_Per_Day_RatioRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEmployee_DeMinimis_Per_Day_Ratio = (Employee_DeMinimis_Per_Day_RatioDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsamountNull()
		{
			return IsNull(tableEmployee_DeMinimis_Per_Day_Ratio.amountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetamountNull()
		{
			base[tableEmployee_DeMinimis_Per_Day_Ratio.amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class Employee_DeMinimis_Per_Holiday_RatioRow : DataRow
	{
		private Employee_DeMinimis_Per_Holiday_RatioDataTable tableEmployee_DeMinimis_Per_Holiday_Ratio;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long employee_code
		{
			get
			{
				return Conversions.ToLong(base[tableEmployee_DeMinimis_Per_Holiday_Ratio.employee_codeColumn]);
			}
			set
			{
				base[tableEmployee_DeMinimis_Per_Holiday_Ratio.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public double amount
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableEmployee_DeMinimis_Per_Holiday_Ratio.amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'amount' in table 'Employee_DeMinimis_Per_Holiday_Ratio' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_DeMinimis_Per_Holiday_Ratio.amountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_DeMinimis_Per_Holiday_RatioRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEmployee_DeMinimis_Per_Holiday_Ratio = (Employee_DeMinimis_Per_Holiday_RatioDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsamountNull()
		{
			return IsNull(tableEmployee_DeMinimis_Per_Holiday_Ratio.amountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetamountNull()
		{
			base[tableEmployee_DeMinimis_Per_Holiday_Ratio.amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class Employee_Benefit_Per_DayRow : DataRow
	{
		private Employee_Benefit_Per_DayDataTable tableEmployee_Benefit_Per_Day;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long employee_code
		{
			get
			{
				return Conversions.ToLong(base[tableEmployee_Benefit_Per_Day.employee_codeColumn]);
			}
			set
			{
				base[tableEmployee_Benefit_Per_Day.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public double amount
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableEmployee_Benefit_Per_Day.amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'amount' in table 'Employee_Benefit_Per_Day' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Benefit_Per_Day.amountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_Benefit_Per_DayRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEmployee_Benefit_Per_Day = (Employee_Benefit_Per_DayDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsamountNull()
		{
			return IsNull(tableEmployee_Benefit_Per_Day.amountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetamountNull()
		{
			base[tableEmployee_Benefit_Per_Day.amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class Employee_Benefit_Per_Day_RatioRow : DataRow
	{
		private Employee_Benefit_Per_Day_RatioDataTable tableEmployee_Benefit_Per_Day_Ratio;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long employee_code
		{
			get
			{
				return Conversions.ToLong(base[tableEmployee_Benefit_Per_Day_Ratio.employee_codeColumn]);
			}
			set
			{
				base[tableEmployee_Benefit_Per_Day_Ratio.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public double amount
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableEmployee_Benefit_Per_Day_Ratio.amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'amount' in table 'Employee_Benefit_Per_Day_Ratio' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Benefit_Per_Day_Ratio.amountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_Benefit_Per_Day_RatioRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEmployee_Benefit_Per_Day_Ratio = (Employee_Benefit_Per_Day_RatioDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsamountNull()
		{
			return IsNull(tableEmployee_Benefit_Per_Day_Ratio.amountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetamountNull()
		{
			base[tableEmployee_Benefit_Per_Day_Ratio.amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class Employee_Benefit_Per_SemiRow : DataRow
	{
		private Employee_Benefit_Per_SemiDataTable tableEmployee_Benefit_Per_Semi;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long employee_code
		{
			get
			{
				return Conversions.ToLong(base[tableEmployee_Benefit_Per_Semi.employee_codeColumn]);
			}
			set
			{
				base[tableEmployee_Benefit_Per_Semi.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public double amount
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableEmployee_Benefit_Per_Semi.amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'amount' in table 'Employee_Benefit_Per_Semi' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Benefit_Per_Semi.amountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_Benefit_Per_SemiRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEmployee_Benefit_Per_Semi = (Employee_Benefit_Per_SemiDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsamountNull()
		{
			return IsNull(tableEmployee_Benefit_Per_Semi.amountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetamountNull()
		{
			base[tableEmployee_Benefit_Per_Semi.amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class Employee_Benefit_Per_MonthRow : DataRow
	{
		private Employee_Benefit_Per_MonthDataTable tableEmployee_Benefit_Per_Month;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long employee_code
		{
			get
			{
				return Conversions.ToLong(base[tableEmployee_Benefit_Per_Month.employee_codeColumn]);
			}
			set
			{
				base[tableEmployee_Benefit_Per_Month.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public double amount
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableEmployee_Benefit_Per_Month.amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'amount' in table 'Employee_Benefit_Per_Month' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Benefit_Per_Month.amountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_Benefit_Per_MonthRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEmployee_Benefit_Per_Month = (Employee_Benefit_Per_MonthDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsamountNull()
		{
			return IsNull(tableEmployee_Benefit_Per_Month.amountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetamountNull()
		{
			base[tableEmployee_Benefit_Per_Month.amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class Employee_Benefit_Per_Holiday_RatioRow : DataRow
	{
		private Employee_Benefit_Per_Holiday_RatioDataTable tableEmployee_Benefit_Per_Holiday_Ratio;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long employee_code
		{
			get
			{
				return Conversions.ToLong(base[tableEmployee_Benefit_Per_Holiday_Ratio.employee_codeColumn]);
			}
			set
			{
				base[tableEmployee_Benefit_Per_Holiday_Ratio.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public double amount
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableEmployee_Benefit_Per_Holiday_Ratio.amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'amount' in table 'Employee_Benefit_Per_Holiday_Ratio' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Benefit_Per_Holiday_Ratio.amountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_Benefit_Per_Holiday_RatioRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEmployee_Benefit_Per_Holiday_Ratio = (Employee_Benefit_Per_Holiday_RatioDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsamountNull()
		{
			return IsNull(tableEmployee_Benefit_Per_Holiday_Ratio.amountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetamountNull()
		{
			base[tableEmployee_Benefit_Per_Holiday_Ratio.amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class Employee_Benefit_UO_Per_DayRow : DataRow
	{
		private Employee_Benefit_UO_Per_DayDataTable tableEmployee_Benefit_UO_Per_Day;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long employee_code
		{
			get
			{
				return Conversions.ToLong(base[tableEmployee_Benefit_UO_Per_Day.employee_codeColumn]);
			}
			set
			{
				base[tableEmployee_Benefit_UO_Per_Day.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public double amount
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableEmployee_Benefit_UO_Per_Day.amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'amount' in table 'Employee_Benefit_UO_Per_Day' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Benefit_UO_Per_Day.amountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_Benefit_UO_Per_DayRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEmployee_Benefit_UO_Per_Day = (Employee_Benefit_UO_Per_DayDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsamountNull()
		{
			return IsNull(tableEmployee_Benefit_UO_Per_Day.amountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetamountNull()
		{
			base[tableEmployee_Benefit_UO_Per_Day.amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class Employee_Benefit_UO_Per_Day_RatioRow : DataRow
	{
		private Employee_Benefit_UO_Per_Day_RatioDataTable tableEmployee_Benefit_UO_Per_Day_Ratio;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long employee_code
		{
			get
			{
				return Conversions.ToLong(base[tableEmployee_Benefit_UO_Per_Day_Ratio.employee_codeColumn]);
			}
			set
			{
				base[tableEmployee_Benefit_UO_Per_Day_Ratio.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public double amount
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableEmployee_Benefit_UO_Per_Day_Ratio.amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'amount' in table 'Employee_Benefit_UO_Per_Day_Ratio' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Benefit_UO_Per_Day_Ratio.amountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_Benefit_UO_Per_Day_RatioRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEmployee_Benefit_UO_Per_Day_Ratio = (Employee_Benefit_UO_Per_Day_RatioDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsamountNull()
		{
			return IsNull(tableEmployee_Benefit_UO_Per_Day_Ratio.amountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetamountNull()
		{
			base[tableEmployee_Benefit_UO_Per_Day_Ratio.amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class Employee_Benefit_UO_Per_MonthRow : DataRow
	{
		private Employee_Benefit_UO_Per_MonthDataTable tableEmployee_Benefit_UO_Per_Month;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long employee_code
		{
			get
			{
				return Conversions.ToLong(base[tableEmployee_Benefit_UO_Per_Month.employee_codeColumn]);
			}
			set
			{
				base[tableEmployee_Benefit_UO_Per_Month.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public double amount
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableEmployee_Benefit_UO_Per_Month.amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'amount' in table 'Employee_Benefit_UO_Per_Month' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Benefit_UO_Per_Month.amountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_Benefit_UO_Per_MonthRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEmployee_Benefit_UO_Per_Month = (Employee_Benefit_UO_Per_MonthDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsamountNull()
		{
			return IsNull(tableEmployee_Benefit_UO_Per_Month.amountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetamountNull()
		{
			base[tableEmployee_Benefit_UO_Per_Month.amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class Employee_Benefit_UO_Per_SemiRow : DataRow
	{
		private Employee_Benefit_UO_Per_SemiDataTable tableEmployee_Benefit_UO_Per_Semi;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long employee_code
		{
			get
			{
				return Conversions.ToLong(base[tableEmployee_Benefit_UO_Per_Semi.employee_codeColumn]);
			}
			set
			{
				base[tableEmployee_Benefit_UO_Per_Semi.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public double amount
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableEmployee_Benefit_UO_Per_Semi.amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'amount' in table 'Employee_Benefit_UO_Per_Semi' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Benefit_UO_Per_Semi.amountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_Benefit_UO_Per_SemiRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEmployee_Benefit_UO_Per_Semi = (Employee_Benefit_UO_Per_SemiDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsamountNull()
		{
			return IsNull(tableEmployee_Benefit_UO_Per_Semi.amountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetamountNull()
		{
			base[tableEmployee_Benefit_UO_Per_Semi.amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class Employee_Benefit_UO_Per_Holiday_RatioRow : DataRow
	{
		private Employee_Benefit_UO_Per_Holiday_RatioDataTable tableEmployee_Benefit_UO_Per_Holiday_Ratio;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long employee_code
		{
			get
			{
				return Conversions.ToLong(base[tableEmployee_Benefit_UO_Per_Holiday_Ratio.employee_codeColumn]);
			}
			set
			{
				base[tableEmployee_Benefit_UO_Per_Holiday_Ratio.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public double amount
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableEmployee_Benefit_UO_Per_Holiday_Ratio.amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'amount' in table 'Employee_Benefit_UO_Per_Holiday_Ratio' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Benefit_UO_Per_Holiday_Ratio.amountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_Benefit_UO_Per_Holiday_RatioRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEmployee_Benefit_UO_Per_Holiday_Ratio = (Employee_Benefit_UO_Per_Holiday_RatioDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsamountNull()
		{
			return IsNull(tableEmployee_Benefit_UO_Per_Holiday_Ratio.amountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetamountNull()
		{
			base[tableEmployee_Benefit_UO_Per_Holiday_Ratio.amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class BenefitRowChangeEvent : EventArgs
	{
		private BenefitRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public BenefitRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public BenefitRowChangeEvent(BenefitRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class AdjustmentRowChangeEvent : EventArgs
	{
		private AdjustmentRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public AdjustmentRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public AdjustmentRowChangeEvent(AdjustmentRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class Employee_SummaryRowChangeEvent : EventArgs
	{
		private Employee_SummaryRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_SummaryRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_SummaryRowChangeEvent(Employee_SummaryRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class Employee_Salary_RateRowChangeEvent : EventArgs
	{
		private Employee_Salary_RateRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Salary_RateRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Salary_RateRowChangeEvent(Employee_Salary_RateRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class Employee_EmploymentRowChangeEvent : EventArgs
	{
		private Employee_EmploymentRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_EmploymentRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_EmploymentRowChangeEvent(Employee_EmploymentRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class Employee_DeMinimis_BenefitRowChangeEvent : EventArgs
	{
		private Employee_DeMinimis_BenefitRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_BenefitRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_BenefitRowChangeEvent(Employee_DeMinimis_BenefitRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class UtilityRowChangeEvent : EventArgs
	{
		private UtilityRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public UtilityRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public UtilityRowChangeEvent(UtilityRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class ItemRowChangeEvent : EventArgs
	{
		private ItemRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public ItemRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public ItemRowChangeEvent(ItemRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class Employee_NameRowChangeEvent : EventArgs
	{
		private Employee_NameRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_NameRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_NameRowChangeEvent(Employee_NameRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class Employee_DeMinimis_Per_DayRowChangeEvent : EventArgs
	{
		private Employee_DeMinimis_Per_DayRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_DayRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_DayRowChangeEvent(Employee_DeMinimis_Per_DayRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class Employee_DeMinimis_Per_SemiRowChangeEvent : EventArgs
	{
		private Employee_DeMinimis_Per_SemiRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_SemiRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_SemiRowChangeEvent(Employee_DeMinimis_Per_SemiRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class Employee_DeMinimis_Per_MonthRowChangeEvent : EventArgs
	{
		private Employee_DeMinimis_Per_MonthRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_MonthRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_MonthRowChangeEvent(Employee_DeMinimis_Per_MonthRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class Employee_ReferenceRowChangeEvent : EventArgs
	{
		private Employee_ReferenceRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_ReferenceRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_ReferenceRowChangeEvent(Employee_ReferenceRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class Employee_DeMinimis_Per_Day_RatioRowChangeEvent : EventArgs
	{
		private Employee_DeMinimis_Per_Day_RatioRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_Day_RatioRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_Day_RatioRowChangeEvent(Employee_DeMinimis_Per_Day_RatioRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class Employee_DeMinimis_Per_Holiday_RatioRowChangeEvent : EventArgs
	{
		private Employee_DeMinimis_Per_Holiday_RatioRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_Holiday_RatioRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_DeMinimis_Per_Holiday_RatioRowChangeEvent(Employee_DeMinimis_Per_Holiday_RatioRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class Employee_Benefit_Per_DayRowChangeEvent : EventArgs
	{
		private Employee_Benefit_Per_DayRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_DayRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_DayRowChangeEvent(Employee_Benefit_Per_DayRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class Employee_Benefit_Per_Day_RatioRowChangeEvent : EventArgs
	{
		private Employee_Benefit_Per_Day_RatioRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_Day_RatioRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_Day_RatioRowChangeEvent(Employee_Benefit_Per_Day_RatioRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class Employee_Benefit_Per_SemiRowChangeEvent : EventArgs
	{
		private Employee_Benefit_Per_SemiRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_SemiRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_SemiRowChangeEvent(Employee_Benefit_Per_SemiRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class Employee_Benefit_Per_MonthRowChangeEvent : EventArgs
	{
		private Employee_Benefit_Per_MonthRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_MonthRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_MonthRowChangeEvent(Employee_Benefit_Per_MonthRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class Employee_Benefit_Per_Holiday_RatioRowChangeEvent : EventArgs
	{
		private Employee_Benefit_Per_Holiday_RatioRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_Holiday_RatioRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_Per_Holiday_RatioRowChangeEvent(Employee_Benefit_Per_Holiday_RatioRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class Employee_Benefit_UO_Per_DayRowChangeEvent : EventArgs
	{
		private Employee_Benefit_UO_Per_DayRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_DayRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_DayRowChangeEvent(Employee_Benefit_UO_Per_DayRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class Employee_Benefit_UO_Per_Day_RatioRowChangeEvent : EventArgs
	{
		private Employee_Benefit_UO_Per_Day_RatioRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_Day_RatioRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_Day_RatioRowChangeEvent(Employee_Benefit_UO_Per_Day_RatioRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class Employee_Benefit_UO_Per_MonthRowChangeEvent : EventArgs
	{
		private Employee_Benefit_UO_Per_MonthRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_MonthRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_MonthRowChangeEvent(Employee_Benefit_UO_Per_MonthRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class Employee_Benefit_UO_Per_SemiRowChangeEvent : EventArgs
	{
		private Employee_Benefit_UO_Per_SemiRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_SemiRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_SemiRowChangeEvent(Employee_Benefit_UO_Per_SemiRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class Employee_Benefit_UO_Per_Holiday_RatioRowChangeEvent : EventArgs
	{
		private Employee_Benefit_UO_Per_Holiday_RatioRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_Holiday_RatioRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Benefit_UO_Per_Holiday_RatioRowChangeEvent(Employee_Benefit_UO_Per_Holiday_RatioRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private BenefitDataTable tableBenefit;

	private AdjustmentDataTable tableAdjustment;

	private Employee_SummaryDataTable tableEmployee_Summary;

	private Employee_Salary_RateDataTable tableEmployee_Salary_Rate;

	private Employee_EmploymentDataTable tableEmployee_Employment;

	private Employee_DeMinimis_BenefitDataTable tableEmployee_DeMinimis_Benefit;

	private UtilityDataTable tableUtility;

	private ItemDataTable tableItem;

	private Employee_NameDataTable tableEmployee_Name;

	private Employee_DeMinimis_Per_DayDataTable tableEmployee_DeMinimis_Per_Day;

	private Employee_DeMinimis_Per_SemiDataTable tableEmployee_DeMinimis_Per_Semi;

	private Employee_DeMinimis_Per_MonthDataTable tableEmployee_DeMinimis_Per_Month;

	private Employee_ReferenceDataTable tableEmployee_Reference;

	private Employee_DeMinimis_Per_Day_RatioDataTable tableEmployee_DeMinimis_Per_Day_Ratio;

	private Employee_DeMinimis_Per_Holiday_RatioDataTable tableEmployee_DeMinimis_Per_Holiday_Ratio;

	private Employee_Benefit_Per_DayDataTable tableEmployee_Benefit_Per_Day;

	private Employee_Benefit_Per_Day_RatioDataTable tableEmployee_Benefit_Per_Day_Ratio;

	private Employee_Benefit_Per_SemiDataTable tableEmployee_Benefit_Per_Semi;

	private Employee_Benefit_Per_MonthDataTable tableEmployee_Benefit_Per_Month;

	private Employee_Benefit_Per_Holiday_RatioDataTable tableEmployee_Benefit_Per_Holiday_Ratio;

	private Employee_Benefit_UO_Per_DayDataTable tableEmployee_Benefit_UO_Per_Day;

	private Employee_Benefit_UO_Per_Day_RatioDataTable tableEmployee_Benefit_UO_Per_Day_Ratio;

	private Employee_Benefit_UO_Per_MonthDataTable tableEmployee_Benefit_UO_Per_Month;

	private Employee_Benefit_UO_Per_SemiDataTable tableEmployee_Benefit_UO_Per_Semi;

	private Employee_Benefit_UO_Per_Holiday_RatioDataTable tableEmployee_Benefit_UO_Per_Holiday_Ratio;

	private SchemaSerializationMode _schemaSerializationMode;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public BenefitDataTable Benefit => tableBenefit;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public AdjustmentDataTable Adjustment => tableAdjustment;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public Employee_SummaryDataTable Employee_Summary => tableEmployee_Summary;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public Employee_Salary_RateDataTable Employee_Salary_Rate => tableEmployee_Salary_Rate;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public Employee_EmploymentDataTable Employee_Employment => tableEmployee_Employment;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public Employee_DeMinimis_BenefitDataTable Employee_DeMinimis_Benefit => tableEmployee_DeMinimis_Benefit;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public UtilityDataTable Utility => tableUtility;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public ItemDataTable Item => tableItem;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public Employee_NameDataTable Employee_Name => tableEmployee_Name;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public Employee_DeMinimis_Per_DayDataTable Employee_DeMinimis_Per_Day => tableEmployee_DeMinimis_Per_Day;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public Employee_DeMinimis_Per_SemiDataTable Employee_DeMinimis_Per_Semi => tableEmployee_DeMinimis_Per_Semi;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public Employee_DeMinimis_Per_MonthDataTable Employee_DeMinimis_Per_Month => tableEmployee_DeMinimis_Per_Month;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public Employee_ReferenceDataTable Employee_Reference => tableEmployee_Reference;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public Employee_DeMinimis_Per_Day_RatioDataTable Employee_DeMinimis_Per_Day_Ratio => tableEmployee_DeMinimis_Per_Day_Ratio;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public Employee_DeMinimis_Per_Holiday_RatioDataTable Employee_DeMinimis_Per_Holiday_Ratio => tableEmployee_DeMinimis_Per_Holiday_Ratio;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public Employee_Benefit_Per_DayDataTable Employee_Benefit_Per_Day => tableEmployee_Benefit_Per_Day;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public Employee_Benefit_Per_Day_RatioDataTable Employee_Benefit_Per_Day_Ratio => tableEmployee_Benefit_Per_Day_Ratio;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public Employee_Benefit_Per_SemiDataTable Employee_Benefit_Per_Semi => tableEmployee_Benefit_Per_Semi;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public Employee_Benefit_Per_MonthDataTable Employee_Benefit_Per_Month => tableEmployee_Benefit_Per_Month;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public Employee_Benefit_Per_Holiday_RatioDataTable Employee_Benefit_Per_Holiday_Ratio => tableEmployee_Benefit_Per_Holiday_Ratio;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public Employee_Benefit_UO_Per_DayDataTable Employee_Benefit_UO_Per_Day => tableEmployee_Benefit_UO_Per_Day;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public Employee_Benefit_UO_Per_Day_RatioDataTable Employee_Benefit_UO_Per_Day_Ratio => tableEmployee_Benefit_UO_Per_Day_Ratio;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public Employee_Benefit_UO_Per_MonthDataTable Employee_Benefit_UO_Per_Month => tableEmployee_Benefit_UO_Per_Month;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public Employee_Benefit_UO_Per_SemiDataTable Employee_Benefit_UO_Per_Semi => tableEmployee_Benefit_UO_Per_Semi;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public Employee_Benefit_UO_Per_Holiday_RatioDataTable Employee_Benefit_UO_Per_Holiday_Ratio => tableEmployee_Benefit_UO_Per_Holiday_Ratio;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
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
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public new DataTableCollection Tables => base.Tables;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public new DataRelationCollection Relations => base.Relations;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public DSReportListing()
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
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	protected DSReportListing(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["Benefit"] != null)
			{
				base.Tables.Add(new BenefitDataTable(dataSet.Tables["Benefit"]));
			}
			if (dataSet.Tables["Adjustment"] != null)
			{
				base.Tables.Add(new AdjustmentDataTable(dataSet.Tables["Adjustment"]));
			}
			if (dataSet.Tables["Employee_Summary"] != null)
			{
				base.Tables.Add(new Employee_SummaryDataTable(dataSet.Tables["Employee_Summary"]));
			}
			if (dataSet.Tables["Employee_Salary_Rate"] != null)
			{
				base.Tables.Add(new Employee_Salary_RateDataTable(dataSet.Tables["Employee_Salary_Rate"]));
			}
			if (dataSet.Tables["Employee_Employment"] != null)
			{
				base.Tables.Add(new Employee_EmploymentDataTable(dataSet.Tables["Employee_Employment"]));
			}
			if (dataSet.Tables["Employee_DeMinimis_Benefit"] != null)
			{
				base.Tables.Add(new Employee_DeMinimis_BenefitDataTable(dataSet.Tables["Employee_DeMinimis_Benefit"]));
			}
			if (dataSet.Tables["Utility"] != null)
			{
				base.Tables.Add(new UtilityDataTable(dataSet.Tables["Utility"]));
			}
			if (dataSet.Tables["Item"] != null)
			{
				base.Tables.Add(new ItemDataTable(dataSet.Tables["Item"]));
			}
			if (dataSet.Tables["Employee_Name"] != null)
			{
				base.Tables.Add(new Employee_NameDataTable(dataSet.Tables["Employee_Name"]));
			}
			if (dataSet.Tables["Employee_DeMinimis_Per_Day"] != null)
			{
				base.Tables.Add(new Employee_DeMinimis_Per_DayDataTable(dataSet.Tables["Employee_DeMinimis_Per_Day"]));
			}
			if (dataSet.Tables["Employee_DeMinimis_Per_Semi"] != null)
			{
				base.Tables.Add(new Employee_DeMinimis_Per_SemiDataTable(dataSet.Tables["Employee_DeMinimis_Per_Semi"]));
			}
			if (dataSet.Tables["Employee_DeMinimis_Per_Month"] != null)
			{
				base.Tables.Add(new Employee_DeMinimis_Per_MonthDataTable(dataSet.Tables["Employee_DeMinimis_Per_Month"]));
			}
			if (dataSet.Tables["Employee_Reference"] != null)
			{
				base.Tables.Add(new Employee_ReferenceDataTable(dataSet.Tables["Employee_Reference"]));
			}
			if (dataSet.Tables["Employee_DeMinimis_Per_Day_Ratio"] != null)
			{
				base.Tables.Add(new Employee_DeMinimis_Per_Day_RatioDataTable(dataSet.Tables["Employee_DeMinimis_Per_Day_Ratio"]));
			}
			if (dataSet.Tables["Employee_DeMinimis_Per_Holiday_Ratio"] != null)
			{
				base.Tables.Add(new Employee_DeMinimis_Per_Holiday_RatioDataTable(dataSet.Tables["Employee_DeMinimis_Per_Holiday_Ratio"]));
			}
			if (dataSet.Tables["Employee_Benefit_Per_Day"] != null)
			{
				base.Tables.Add(new Employee_Benefit_Per_DayDataTable(dataSet.Tables["Employee_Benefit_Per_Day"]));
			}
			if (dataSet.Tables["Employee_Benefit_Per_Day_Ratio"] != null)
			{
				base.Tables.Add(new Employee_Benefit_Per_Day_RatioDataTable(dataSet.Tables["Employee_Benefit_Per_Day_Ratio"]));
			}
			if (dataSet.Tables["Employee_Benefit_Per_Semi"] != null)
			{
				base.Tables.Add(new Employee_Benefit_Per_SemiDataTable(dataSet.Tables["Employee_Benefit_Per_Semi"]));
			}
			if (dataSet.Tables["Employee_Benefit_Per_Month"] != null)
			{
				base.Tables.Add(new Employee_Benefit_Per_MonthDataTable(dataSet.Tables["Employee_Benefit_Per_Month"]));
			}
			if (dataSet.Tables["Employee_Benefit_Per_Holiday_Ratio"] != null)
			{
				base.Tables.Add(new Employee_Benefit_Per_Holiday_RatioDataTable(dataSet.Tables["Employee_Benefit_Per_Holiday_Ratio"]));
			}
			if (dataSet.Tables["Employee_Benefit_UO_Per_Day"] != null)
			{
				base.Tables.Add(new Employee_Benefit_UO_Per_DayDataTable(dataSet.Tables["Employee_Benefit_UO_Per_Day"]));
			}
			if (dataSet.Tables["Employee_Benefit_UO_Per_Day_Ratio"] != null)
			{
				base.Tables.Add(new Employee_Benefit_UO_Per_Day_RatioDataTable(dataSet.Tables["Employee_Benefit_UO_Per_Day_Ratio"]));
			}
			if (dataSet.Tables["Employee_Benefit_UO_Per_Month"] != null)
			{
				base.Tables.Add(new Employee_Benefit_UO_Per_MonthDataTable(dataSet.Tables["Employee_Benefit_UO_Per_Month"]));
			}
			if (dataSet.Tables["Employee_Benefit_UO_Per_Semi"] != null)
			{
				base.Tables.Add(new Employee_Benefit_UO_Per_SemiDataTable(dataSet.Tables["Employee_Benefit_UO_Per_Semi"]));
			}
			if (dataSet.Tables["Employee_Benefit_UO_Per_Holiday_Ratio"] != null)
			{
				base.Tables.Add(new Employee_Benefit_UO_Per_Holiday_RatioDataTable(dataSet.Tables["Employee_Benefit_UO_Per_Holiday_Ratio"]));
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
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	protected override void InitializeDerivedDataSet()
	{
		BeginInit();
		InitClass();
		EndInit();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public override DataSet Clone()
	{
		DSReportListing dSReportListing = (DSReportListing)base.Clone();
		dSReportListing.InitVars();
		dSReportListing.SchemaSerializationMode = SchemaSerializationMode;
		return dSReportListing;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	protected override bool ShouldSerializeTables()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	protected override bool ShouldSerializeRelations()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	protected override void ReadXmlSerializable(XmlReader reader)
	{
		if (DetermineSchemaSerializationMode(reader) == SchemaSerializationMode.IncludeSchema)
		{
			Reset();
			DataSet dataSet = new DataSet();
			dataSet.ReadXml(reader);
			if (dataSet.Tables["Benefit"] != null)
			{
				base.Tables.Add(new BenefitDataTable(dataSet.Tables["Benefit"]));
			}
			if (dataSet.Tables["Adjustment"] != null)
			{
				base.Tables.Add(new AdjustmentDataTable(dataSet.Tables["Adjustment"]));
			}
			if (dataSet.Tables["Employee_Summary"] != null)
			{
				base.Tables.Add(new Employee_SummaryDataTable(dataSet.Tables["Employee_Summary"]));
			}
			if (dataSet.Tables["Employee_Salary_Rate"] != null)
			{
				base.Tables.Add(new Employee_Salary_RateDataTable(dataSet.Tables["Employee_Salary_Rate"]));
			}
			if (dataSet.Tables["Employee_Employment"] != null)
			{
				base.Tables.Add(new Employee_EmploymentDataTable(dataSet.Tables["Employee_Employment"]));
			}
			if (dataSet.Tables["Employee_DeMinimis_Benefit"] != null)
			{
				base.Tables.Add(new Employee_DeMinimis_BenefitDataTable(dataSet.Tables["Employee_DeMinimis_Benefit"]));
			}
			if (dataSet.Tables["Utility"] != null)
			{
				base.Tables.Add(new UtilityDataTable(dataSet.Tables["Utility"]));
			}
			if (dataSet.Tables["Item"] != null)
			{
				base.Tables.Add(new ItemDataTable(dataSet.Tables["Item"]));
			}
			if (dataSet.Tables["Employee_Name"] != null)
			{
				base.Tables.Add(new Employee_NameDataTable(dataSet.Tables["Employee_Name"]));
			}
			if (dataSet.Tables["Employee_DeMinimis_Per_Day"] != null)
			{
				base.Tables.Add(new Employee_DeMinimis_Per_DayDataTable(dataSet.Tables["Employee_DeMinimis_Per_Day"]));
			}
			if (dataSet.Tables["Employee_DeMinimis_Per_Semi"] != null)
			{
				base.Tables.Add(new Employee_DeMinimis_Per_SemiDataTable(dataSet.Tables["Employee_DeMinimis_Per_Semi"]));
			}
			if (dataSet.Tables["Employee_DeMinimis_Per_Month"] != null)
			{
				base.Tables.Add(new Employee_DeMinimis_Per_MonthDataTable(dataSet.Tables["Employee_DeMinimis_Per_Month"]));
			}
			if (dataSet.Tables["Employee_Reference"] != null)
			{
				base.Tables.Add(new Employee_ReferenceDataTable(dataSet.Tables["Employee_Reference"]));
			}
			if (dataSet.Tables["Employee_DeMinimis_Per_Day_Ratio"] != null)
			{
				base.Tables.Add(new Employee_DeMinimis_Per_Day_RatioDataTable(dataSet.Tables["Employee_DeMinimis_Per_Day_Ratio"]));
			}
			if (dataSet.Tables["Employee_DeMinimis_Per_Holiday_Ratio"] != null)
			{
				base.Tables.Add(new Employee_DeMinimis_Per_Holiday_RatioDataTable(dataSet.Tables["Employee_DeMinimis_Per_Holiday_Ratio"]));
			}
			if (dataSet.Tables["Employee_Benefit_Per_Day"] != null)
			{
				base.Tables.Add(new Employee_Benefit_Per_DayDataTable(dataSet.Tables["Employee_Benefit_Per_Day"]));
			}
			if (dataSet.Tables["Employee_Benefit_Per_Day_Ratio"] != null)
			{
				base.Tables.Add(new Employee_Benefit_Per_Day_RatioDataTable(dataSet.Tables["Employee_Benefit_Per_Day_Ratio"]));
			}
			if (dataSet.Tables["Employee_Benefit_Per_Semi"] != null)
			{
				base.Tables.Add(new Employee_Benefit_Per_SemiDataTable(dataSet.Tables["Employee_Benefit_Per_Semi"]));
			}
			if (dataSet.Tables["Employee_Benefit_Per_Month"] != null)
			{
				base.Tables.Add(new Employee_Benefit_Per_MonthDataTable(dataSet.Tables["Employee_Benefit_Per_Month"]));
			}
			if (dataSet.Tables["Employee_Benefit_Per_Holiday_Ratio"] != null)
			{
				base.Tables.Add(new Employee_Benefit_Per_Holiday_RatioDataTable(dataSet.Tables["Employee_Benefit_Per_Holiday_Ratio"]));
			}
			if (dataSet.Tables["Employee_Benefit_UO_Per_Day"] != null)
			{
				base.Tables.Add(new Employee_Benefit_UO_Per_DayDataTable(dataSet.Tables["Employee_Benefit_UO_Per_Day"]));
			}
			if (dataSet.Tables["Employee_Benefit_UO_Per_Day_Ratio"] != null)
			{
				base.Tables.Add(new Employee_Benefit_UO_Per_Day_RatioDataTable(dataSet.Tables["Employee_Benefit_UO_Per_Day_Ratio"]));
			}
			if (dataSet.Tables["Employee_Benefit_UO_Per_Month"] != null)
			{
				base.Tables.Add(new Employee_Benefit_UO_Per_MonthDataTable(dataSet.Tables["Employee_Benefit_UO_Per_Month"]));
			}
			if (dataSet.Tables["Employee_Benefit_UO_Per_Semi"] != null)
			{
				base.Tables.Add(new Employee_Benefit_UO_Per_SemiDataTable(dataSet.Tables["Employee_Benefit_UO_Per_Semi"]));
			}
			if (dataSet.Tables["Employee_Benefit_UO_Per_Holiday_Ratio"] != null)
			{
				base.Tables.Add(new Employee_Benefit_UO_Per_Holiday_RatioDataTable(dataSet.Tables["Employee_Benefit_UO_Per_Holiday_Ratio"]));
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
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	protected override XmlSchema GetSchemaSerializable()
	{
		MemoryStream memoryStream = new MemoryStream();
		WriteXmlSchema(new XmlTextWriter(memoryStream, null));
		memoryStream.Position = 0L;
		return XmlSchema.Read(new XmlTextReader(memoryStream), null);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	internal void InitVars()
	{
		InitVars(initTable: true);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	internal void InitVars(bool initTable)
	{
		tableBenefit = (BenefitDataTable)base.Tables["Benefit"];
		if (initTable && tableBenefit != null)
		{
			tableBenefit.InitVars();
		}
		tableAdjustment = (AdjustmentDataTable)base.Tables["Adjustment"];
		if (initTable && tableAdjustment != null)
		{
			tableAdjustment.InitVars();
		}
		tableEmployee_Summary = (Employee_SummaryDataTable)base.Tables["Employee_Summary"];
		if (initTable && tableEmployee_Summary != null)
		{
			tableEmployee_Summary.InitVars();
		}
		tableEmployee_Salary_Rate = (Employee_Salary_RateDataTable)base.Tables["Employee_Salary_Rate"];
		if (initTable && tableEmployee_Salary_Rate != null)
		{
			tableEmployee_Salary_Rate.InitVars();
		}
		tableEmployee_Employment = (Employee_EmploymentDataTable)base.Tables["Employee_Employment"];
		if (initTable && tableEmployee_Employment != null)
		{
			tableEmployee_Employment.InitVars();
		}
		tableEmployee_DeMinimis_Benefit = (Employee_DeMinimis_BenefitDataTable)base.Tables["Employee_DeMinimis_Benefit"];
		if (initTable && tableEmployee_DeMinimis_Benefit != null)
		{
			tableEmployee_DeMinimis_Benefit.InitVars();
		}
		tableUtility = (UtilityDataTable)base.Tables["Utility"];
		if (initTable && tableUtility != null)
		{
			tableUtility.InitVars();
		}
		tableItem = (ItemDataTable)base.Tables["Item"];
		if (initTable && tableItem != null)
		{
			tableItem.InitVars();
		}
		tableEmployee_Name = (Employee_NameDataTable)base.Tables["Employee_Name"];
		if (initTable && tableEmployee_Name != null)
		{
			tableEmployee_Name.InitVars();
		}
		tableEmployee_DeMinimis_Per_Day = (Employee_DeMinimis_Per_DayDataTable)base.Tables["Employee_DeMinimis_Per_Day"];
		if (initTable && tableEmployee_DeMinimis_Per_Day != null)
		{
			tableEmployee_DeMinimis_Per_Day.InitVars();
		}
		tableEmployee_DeMinimis_Per_Semi = (Employee_DeMinimis_Per_SemiDataTable)base.Tables["Employee_DeMinimis_Per_Semi"];
		if (initTable && tableEmployee_DeMinimis_Per_Semi != null)
		{
			tableEmployee_DeMinimis_Per_Semi.InitVars();
		}
		tableEmployee_DeMinimis_Per_Month = (Employee_DeMinimis_Per_MonthDataTable)base.Tables["Employee_DeMinimis_Per_Month"];
		if (initTable && tableEmployee_DeMinimis_Per_Month != null)
		{
			tableEmployee_DeMinimis_Per_Month.InitVars();
		}
		tableEmployee_Reference = (Employee_ReferenceDataTable)base.Tables["Employee_Reference"];
		if (initTable && tableEmployee_Reference != null)
		{
			tableEmployee_Reference.InitVars();
		}
		tableEmployee_DeMinimis_Per_Day_Ratio = (Employee_DeMinimis_Per_Day_RatioDataTable)base.Tables["Employee_DeMinimis_Per_Day_Ratio"];
		if (initTable && tableEmployee_DeMinimis_Per_Day_Ratio != null)
		{
			tableEmployee_DeMinimis_Per_Day_Ratio.InitVars();
		}
		tableEmployee_DeMinimis_Per_Holiday_Ratio = (Employee_DeMinimis_Per_Holiday_RatioDataTable)base.Tables["Employee_DeMinimis_Per_Holiday_Ratio"];
		if (initTable && tableEmployee_DeMinimis_Per_Holiday_Ratio != null)
		{
			tableEmployee_DeMinimis_Per_Holiday_Ratio.InitVars();
		}
		tableEmployee_Benefit_Per_Day = (Employee_Benefit_Per_DayDataTable)base.Tables["Employee_Benefit_Per_Day"];
		if (initTable && tableEmployee_Benefit_Per_Day != null)
		{
			tableEmployee_Benefit_Per_Day.InitVars();
		}
		tableEmployee_Benefit_Per_Day_Ratio = (Employee_Benefit_Per_Day_RatioDataTable)base.Tables["Employee_Benefit_Per_Day_Ratio"];
		if (initTable && tableEmployee_Benefit_Per_Day_Ratio != null)
		{
			tableEmployee_Benefit_Per_Day_Ratio.InitVars();
		}
		tableEmployee_Benefit_Per_Semi = (Employee_Benefit_Per_SemiDataTable)base.Tables["Employee_Benefit_Per_Semi"];
		if (initTable && tableEmployee_Benefit_Per_Semi != null)
		{
			tableEmployee_Benefit_Per_Semi.InitVars();
		}
		tableEmployee_Benefit_Per_Month = (Employee_Benefit_Per_MonthDataTable)base.Tables["Employee_Benefit_Per_Month"];
		if (initTable && tableEmployee_Benefit_Per_Month != null)
		{
			tableEmployee_Benefit_Per_Month.InitVars();
		}
		tableEmployee_Benefit_Per_Holiday_Ratio = (Employee_Benefit_Per_Holiday_RatioDataTable)base.Tables["Employee_Benefit_Per_Holiday_Ratio"];
		if (initTable && tableEmployee_Benefit_Per_Holiday_Ratio != null)
		{
			tableEmployee_Benefit_Per_Holiday_Ratio.InitVars();
		}
		tableEmployee_Benefit_UO_Per_Day = (Employee_Benefit_UO_Per_DayDataTable)base.Tables["Employee_Benefit_UO_Per_Day"];
		if (initTable && tableEmployee_Benefit_UO_Per_Day != null)
		{
			tableEmployee_Benefit_UO_Per_Day.InitVars();
		}
		tableEmployee_Benefit_UO_Per_Day_Ratio = (Employee_Benefit_UO_Per_Day_RatioDataTable)base.Tables["Employee_Benefit_UO_Per_Day_Ratio"];
		if (initTable && tableEmployee_Benefit_UO_Per_Day_Ratio != null)
		{
			tableEmployee_Benefit_UO_Per_Day_Ratio.InitVars();
		}
		tableEmployee_Benefit_UO_Per_Month = (Employee_Benefit_UO_Per_MonthDataTable)base.Tables["Employee_Benefit_UO_Per_Month"];
		if (initTable && tableEmployee_Benefit_UO_Per_Month != null)
		{
			tableEmployee_Benefit_UO_Per_Month.InitVars();
		}
		tableEmployee_Benefit_UO_Per_Semi = (Employee_Benefit_UO_Per_SemiDataTable)base.Tables["Employee_Benefit_UO_Per_Semi"];
		if (initTable && tableEmployee_Benefit_UO_Per_Semi != null)
		{
			tableEmployee_Benefit_UO_Per_Semi.InitVars();
		}
		tableEmployee_Benefit_UO_Per_Holiday_Ratio = (Employee_Benefit_UO_Per_Holiday_RatioDataTable)base.Tables["Employee_Benefit_UO_Per_Holiday_Ratio"];
		if (initTable && tableEmployee_Benefit_UO_Per_Holiday_Ratio != null)
		{
			tableEmployee_Benefit_UO_Per_Holiday_Ratio.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private void InitClass()
	{
		DataSetName = "DSReportListing";
		Prefix = "";
		Namespace = "http://tempuri.org/DSReportListing.xsd";
		EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableBenefit = new BenefitDataTable();
		base.Tables.Add(tableBenefit);
		tableAdjustment = new AdjustmentDataTable();
		base.Tables.Add(tableAdjustment);
		tableEmployee_Summary = new Employee_SummaryDataTable();
		base.Tables.Add(tableEmployee_Summary);
		tableEmployee_Salary_Rate = new Employee_Salary_RateDataTable();
		base.Tables.Add(tableEmployee_Salary_Rate);
		tableEmployee_Employment = new Employee_EmploymentDataTable();
		base.Tables.Add(tableEmployee_Employment);
		tableEmployee_DeMinimis_Benefit = new Employee_DeMinimis_BenefitDataTable();
		base.Tables.Add(tableEmployee_DeMinimis_Benefit);
		tableUtility = new UtilityDataTable();
		base.Tables.Add(tableUtility);
		tableItem = new ItemDataTable();
		base.Tables.Add(tableItem);
		tableEmployee_Name = new Employee_NameDataTable();
		base.Tables.Add(tableEmployee_Name);
		tableEmployee_DeMinimis_Per_Day = new Employee_DeMinimis_Per_DayDataTable();
		base.Tables.Add(tableEmployee_DeMinimis_Per_Day);
		tableEmployee_DeMinimis_Per_Semi = new Employee_DeMinimis_Per_SemiDataTable();
		base.Tables.Add(tableEmployee_DeMinimis_Per_Semi);
		tableEmployee_DeMinimis_Per_Month = new Employee_DeMinimis_Per_MonthDataTable();
		base.Tables.Add(tableEmployee_DeMinimis_Per_Month);
		tableEmployee_Reference = new Employee_ReferenceDataTable();
		base.Tables.Add(tableEmployee_Reference);
		tableEmployee_DeMinimis_Per_Day_Ratio = new Employee_DeMinimis_Per_Day_RatioDataTable();
		base.Tables.Add(tableEmployee_DeMinimis_Per_Day_Ratio);
		tableEmployee_DeMinimis_Per_Holiday_Ratio = new Employee_DeMinimis_Per_Holiday_RatioDataTable();
		base.Tables.Add(tableEmployee_DeMinimis_Per_Holiday_Ratio);
		tableEmployee_Benefit_Per_Day = new Employee_Benefit_Per_DayDataTable();
		base.Tables.Add(tableEmployee_Benefit_Per_Day);
		tableEmployee_Benefit_Per_Day_Ratio = new Employee_Benefit_Per_Day_RatioDataTable();
		base.Tables.Add(tableEmployee_Benefit_Per_Day_Ratio);
		tableEmployee_Benefit_Per_Semi = new Employee_Benefit_Per_SemiDataTable();
		base.Tables.Add(tableEmployee_Benefit_Per_Semi);
		tableEmployee_Benefit_Per_Month = new Employee_Benefit_Per_MonthDataTable();
		base.Tables.Add(tableEmployee_Benefit_Per_Month);
		tableEmployee_Benefit_Per_Holiday_Ratio = new Employee_Benefit_Per_Holiday_RatioDataTable();
		base.Tables.Add(tableEmployee_Benefit_Per_Holiday_Ratio);
		tableEmployee_Benefit_UO_Per_Day = new Employee_Benefit_UO_Per_DayDataTable();
		base.Tables.Add(tableEmployee_Benefit_UO_Per_Day);
		tableEmployee_Benefit_UO_Per_Day_Ratio = new Employee_Benefit_UO_Per_Day_RatioDataTable();
		base.Tables.Add(tableEmployee_Benefit_UO_Per_Day_Ratio);
		tableEmployee_Benefit_UO_Per_Month = new Employee_Benefit_UO_Per_MonthDataTable();
		base.Tables.Add(tableEmployee_Benefit_UO_Per_Month);
		tableEmployee_Benefit_UO_Per_Semi = new Employee_Benefit_UO_Per_SemiDataTable();
		base.Tables.Add(tableEmployee_Benefit_UO_Per_Semi);
		tableEmployee_Benefit_UO_Per_Holiday_Ratio = new Employee_Benefit_UO_Per_Holiday_RatioDataTable();
		base.Tables.Add(tableEmployee_Benefit_UO_Per_Holiday_Ratio);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeBenefit()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeAdjustment()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeEmployee_Summary()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeEmployee_Salary_Rate()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeEmployee_Employment()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeEmployee_DeMinimis_Benefit()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeUtility()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeItem()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeEmployee_Name()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeEmployee_DeMinimis_Per_Day()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeEmployee_DeMinimis_Per_Semi()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeEmployee_DeMinimis_Per_Month()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeEmployee_Reference()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeEmployee_DeMinimis_Per_Day_Ratio()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeEmployee_DeMinimis_Per_Holiday_Ratio()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeEmployee_Benefit_Per_Day()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeEmployee_Benefit_Per_Day_Ratio()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeEmployee_Benefit_Per_Semi()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeEmployee_Benefit_Per_Month()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeEmployee_Benefit_Per_Holiday_Ratio()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeEmployee_Benefit_UO_Per_Day()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeEmployee_Benefit_UO_Per_Day_Ratio()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeEmployee_Benefit_UO_Per_Month()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeEmployee_Benefit_UO_Per_Semi()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeEmployee_Benefit_UO_Per_Holiday_Ratio()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private void SchemaChanged(object sender, CollectionChangeEventArgs e)
	{
		if (e.Action == CollectionChangeAction.Remove)
		{
			InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public static XmlSchemaComplexType GetTypedDataSetSchema(XmlSchemaSet xs)
	{
		DSReportListing dSReportListing = new DSReportListing();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = dSReportListing.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = dSReportListing.GetSchemaSerializable();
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
