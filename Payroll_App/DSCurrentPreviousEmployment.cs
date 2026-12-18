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
[XmlRoot("DSCurrentPreviousEmployment")]
[HelpKeyword("vs.data.DataSet")]
public class DSCurrentPreviousEmployment : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void RPCurrentEmploymentRowChangeEventHandler(object sender, RPCurrentEmploymentRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void RPPreviousEmploymentRowChangeEventHandler(object sender, RPPreviousEmploymentRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void EmployeeRowChangeEventHandler(object sender, EmployeeRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class RPCurrentEmploymentDataTable : TypedTableBase<RPCurrentEmploymentRow>
	{
		private DataColumn columnmonth;

		private DataColumn columnemployee_code;

		private DataColumn columnnt_basic_salary;

		private DataColumn columnnt_holiday;

		private DataColumn columnnt_ot;

		private DataColumn columnnt_nd;

		private DataColumn columnnt_hazard;

		private DataColumn columnnt_other_benefit;

		private DataColumn columnnt_de_minimis;

		private DataColumn columnnt_contribution;

		private DataColumn columnnt_other_compensation;

		private DataColumn columnt_other_benefit;

		private DataColumn columnt_basic_salary;

		private DataColumn columnt_other_compensation;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn monthColumn => columnmonth;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn nt_basic_salaryColumn => columnnt_basic_salary;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn nt_holidayColumn => columnnt_holiday;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn nt_otColumn => columnnt_ot;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn nt_ndColumn => columnnt_nd;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn nt_hazardColumn => columnnt_hazard;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn nt_other_benefitColumn => columnnt_other_benefit;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn nt_de_minimisColumn => columnnt_de_minimis;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn nt_contributionColumn => columnnt_contribution;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn nt_other_compensationColumn => columnnt_other_compensation;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn t_other_benefitColumn => columnt_other_benefit;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn t_basic_salaryColumn => columnt_basic_salary;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn t_other_compensationColumn => columnt_other_compensation;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPCurrentEmploymentRow this[int index] => (RPCurrentEmploymentRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RPCurrentEmploymentRowChangeEventHandler RPCurrentEmploymentRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RPCurrentEmploymentRowChangeEventHandler RPCurrentEmploymentRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RPCurrentEmploymentRowChangeEventHandler RPCurrentEmploymentRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RPCurrentEmploymentRowChangeEventHandler RPCurrentEmploymentRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPCurrentEmploymentDataTable()
		{
			TableName = "RPCurrentEmployment";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal RPCurrentEmploymentDataTable(DataTable table)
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
		protected RPCurrentEmploymentDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddRPCurrentEmploymentRow(RPCurrentEmploymentRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPCurrentEmploymentRow AddRPCurrentEmploymentRow(long month, long employee_code, decimal nt_basic_salary, decimal nt_holiday, decimal nt_ot, decimal nt_nd, decimal nt_hazard, decimal nt_other_benefit, decimal nt_de_minimis, decimal nt_contribution, decimal nt_other_compensation, decimal t_other_benefit, decimal t_basic_salary, decimal t_other_compensation)
		{
			RPCurrentEmploymentRow rPCurrentEmploymentRow = (RPCurrentEmploymentRow)NewRow();
			object[] itemArray = new object[14]
			{
				month, employee_code, nt_basic_salary, nt_holiday, nt_ot, nt_nd, nt_hazard, nt_other_benefit, nt_de_minimis, nt_contribution,
				nt_other_compensation, t_other_benefit, t_basic_salary, t_other_compensation
			};
			rPCurrentEmploymentRow.ItemArray = itemArray;
			Rows.Add(rPCurrentEmploymentRow);
			return rPCurrentEmploymentRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPCurrentEmploymentRow FindBymonth(long month)
		{
			return (RPCurrentEmploymentRow)Rows.Find(new object[1] { month });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataTable Clone()
		{
			RPCurrentEmploymentDataTable rPCurrentEmploymentDataTable = (RPCurrentEmploymentDataTable)base.Clone();
			rPCurrentEmploymentDataTable.InitVars();
			return rPCurrentEmploymentDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new RPCurrentEmploymentDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnmonth = Columns["month"];
			columnemployee_code = Columns["employee_code"];
			columnnt_basic_salary = Columns["nt_basic_salary"];
			columnnt_holiday = Columns["nt_holiday"];
			columnnt_ot = Columns["nt_ot"];
			columnnt_nd = Columns["nt_nd"];
			columnnt_hazard = Columns["nt_hazard"];
			columnnt_other_benefit = Columns["nt_other_benefit"];
			columnnt_de_minimis = Columns["nt_de_minimis"];
			columnnt_contribution = Columns["nt_contribution"];
			columnnt_other_compensation = Columns["nt_other_compensation"];
			columnt_other_benefit = Columns["t_other_benefit"];
			columnt_basic_salary = Columns["t_basic_salary"];
			columnt_other_compensation = Columns["t_other_compensation"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnmonth = new DataColumn("month", typeof(long), null, MappingType.Element);
			Columns.Add(columnmonth);
			columnemployee_code = new DataColumn("employee_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columnnt_basic_salary = new DataColumn("nt_basic_salary", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnnt_basic_salary);
			columnnt_holiday = new DataColumn("nt_holiday", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnnt_holiday);
			columnnt_ot = new DataColumn("nt_ot", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnnt_ot);
			columnnt_nd = new DataColumn("nt_nd", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnnt_nd);
			columnnt_hazard = new DataColumn("nt_hazard", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnnt_hazard);
			columnnt_other_benefit = new DataColumn("nt_other_benefit", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnnt_other_benefit);
			columnnt_de_minimis = new DataColumn("nt_de_minimis", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnnt_de_minimis);
			columnnt_contribution = new DataColumn("nt_contribution", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnnt_contribution);
			columnnt_other_compensation = new DataColumn("nt_other_compensation", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnnt_other_compensation);
			columnt_other_benefit = new DataColumn("t_other_benefit", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnt_other_benefit);
			columnt_basic_salary = new DataColumn("t_basic_salary", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnt_basic_salary);
			columnt_other_compensation = new DataColumn("t_other_compensation", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnt_other_compensation);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnmonth }, isPrimaryKey: true));
			columnmonth.AllowDBNull = false;
			columnmonth.Unique = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPCurrentEmploymentRow NewRPCurrentEmploymentRow()
		{
			return (RPCurrentEmploymentRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new RPCurrentEmploymentRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(RPCurrentEmploymentRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (RPCurrentEmploymentRowChanged != null)
			{
				RPCurrentEmploymentRowChanged?.Invoke(this, new RPCurrentEmploymentRowChangeEvent((RPCurrentEmploymentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (RPCurrentEmploymentRowChanging != null)
			{
				RPCurrentEmploymentRowChanging?.Invoke(this, new RPCurrentEmploymentRowChangeEvent((RPCurrentEmploymentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (RPCurrentEmploymentRowDeleted != null)
			{
				RPCurrentEmploymentRowDeleted?.Invoke(this, new RPCurrentEmploymentRowChangeEvent((RPCurrentEmploymentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (RPCurrentEmploymentRowDeleting != null)
			{
				RPCurrentEmploymentRowDeleting?.Invoke(this, new RPCurrentEmploymentRowChangeEvent((RPCurrentEmploymentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveRPCurrentEmploymentRow(RPCurrentEmploymentRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSCurrentPreviousEmployment dSCurrentPreviousEmployment = new DSCurrentPreviousEmployment();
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
			xmlSchemaAttribute.FixedValue = dSCurrentPreviousEmployment.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "RPCurrentEmploymentDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSCurrentPreviousEmployment.GetSchemaSerializable();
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
	public class RPPreviousEmploymentDataTable : TypedTableBase<RPPreviousEmploymentRow>
	{
		private DataColumn columnyear;

		private DataColumn columnemployee_code;

		private DataColumn columnnt_basic_salary;

		private DataColumn columnnt_holiday;

		private DataColumn columnnt_ot;

		private DataColumn columnnt_nd;

		private DataColumn columnnt_hazard;

		private DataColumn columnnt_13th_month;

		private DataColumn columnnt_de_minimis;

		private DataColumn columnnt_contribution;

		private DataColumn columnnt_other_compensation;

		private DataColumn columnt_13th_month;

		private DataColumn columnt_basic_salary;

		private DataColumn columnt_other_compensation;

		private DataColumn columntax_withheld;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn yearColumn => columnyear;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn nt_basic_salaryColumn => columnnt_basic_salary;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn nt_holidayColumn => columnnt_holiday;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn nt_otColumn => columnnt_ot;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn nt_ndColumn => columnnt_nd;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn nt_hazardColumn => columnnt_hazard;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn nt_13th_monthColumn => columnnt_13th_month;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn nt_de_minimisColumn => columnnt_de_minimis;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn nt_contributionColumn => columnnt_contribution;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn nt_other_compensationColumn => columnnt_other_compensation;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn t_13th_monthColumn => columnt_13th_month;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn t_basic_salaryColumn => columnt_basic_salary;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn t_other_compensationColumn => columnt_other_compensation;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn tax_withheldColumn => columntax_withheld;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPPreviousEmploymentRow this[int index] => (RPPreviousEmploymentRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RPPreviousEmploymentRowChangeEventHandler RPPreviousEmploymentRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RPPreviousEmploymentRowChangeEventHandler RPPreviousEmploymentRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RPPreviousEmploymentRowChangeEventHandler RPPreviousEmploymentRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event RPPreviousEmploymentRowChangeEventHandler RPPreviousEmploymentRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPPreviousEmploymentDataTable()
		{
			TableName = "RPPreviousEmployment";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal RPPreviousEmploymentDataTable(DataTable table)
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
		protected RPPreviousEmploymentDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddRPPreviousEmploymentRow(RPPreviousEmploymentRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPPreviousEmploymentRow AddRPPreviousEmploymentRow(long year, long employee_code, decimal nt_basic_salary, decimal nt_holiday, decimal nt_ot, decimal nt_nd, decimal nt_hazard, decimal nt_13th_month, decimal nt_de_minimis, decimal nt_contribution, decimal nt_other_compensation, decimal t_13th_month, decimal t_basic_salary, decimal t_other_compensation, decimal tax_withheld)
		{
			RPPreviousEmploymentRow rPPreviousEmploymentRow = (RPPreviousEmploymentRow)NewRow();
			object[] itemArray = new object[15]
			{
				year, employee_code, nt_basic_salary, nt_holiday, nt_ot, nt_nd, nt_hazard, nt_13th_month, nt_de_minimis, nt_contribution,
				nt_other_compensation, t_13th_month, t_basic_salary, t_other_compensation, tax_withheld
			};
			rPPreviousEmploymentRow.ItemArray = itemArray;
			Rows.Add(rPPreviousEmploymentRow);
			return rPPreviousEmploymentRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPPreviousEmploymentRow FindByyear(long year)
		{
			return (RPPreviousEmploymentRow)Rows.Find(new object[1] { year });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataTable Clone()
		{
			RPPreviousEmploymentDataTable rPPreviousEmploymentDataTable = (RPPreviousEmploymentDataTable)base.Clone();
			rPPreviousEmploymentDataTable.InitVars();
			return rPPreviousEmploymentDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new RPPreviousEmploymentDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnyear = Columns["year"];
			columnemployee_code = Columns["employee_code"];
			columnnt_basic_salary = Columns["nt_basic_salary"];
			columnnt_holiday = Columns["nt_holiday"];
			columnnt_ot = Columns["nt_ot"];
			columnnt_nd = Columns["nt_nd"];
			columnnt_hazard = Columns["nt_hazard"];
			columnnt_13th_month = Columns["nt_13th_month"];
			columnnt_de_minimis = Columns["nt_de_minimis"];
			columnnt_contribution = Columns["nt_contribution"];
			columnnt_other_compensation = Columns["nt_other_compensation"];
			columnt_13th_month = Columns["t_13th_month"];
			columnt_basic_salary = Columns["t_basic_salary"];
			columnt_other_compensation = Columns["t_other_compensation"];
			columntax_withheld = Columns["tax_withheld"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnyear = new DataColumn("year", typeof(long), null, MappingType.Element);
			Columns.Add(columnyear);
			columnemployee_code = new DataColumn("employee_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columnnt_basic_salary = new DataColumn("nt_basic_salary", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnnt_basic_salary);
			columnnt_holiday = new DataColumn("nt_holiday", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnnt_holiday);
			columnnt_ot = new DataColumn("nt_ot", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnnt_ot);
			columnnt_nd = new DataColumn("nt_nd", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnnt_nd);
			columnnt_hazard = new DataColumn("nt_hazard", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnnt_hazard);
			columnnt_13th_month = new DataColumn("nt_13th_month", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnnt_13th_month);
			columnnt_de_minimis = new DataColumn("nt_de_minimis", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnnt_de_minimis);
			columnnt_contribution = new DataColumn("nt_contribution", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnnt_contribution);
			columnnt_other_compensation = new DataColumn("nt_other_compensation", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnnt_other_compensation);
			columnt_13th_month = new DataColumn("t_13th_month", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnt_13th_month);
			columnt_basic_salary = new DataColumn("t_basic_salary", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnt_basic_salary);
			columnt_other_compensation = new DataColumn("t_other_compensation", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnt_other_compensation);
			columntax_withheld = new DataColumn("tax_withheld", typeof(decimal), null, MappingType.Element);
			Columns.Add(columntax_withheld);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnyear }, isPrimaryKey: true));
			columnyear.AllowDBNull = false;
			columnyear.Unique = true;
			columnnt_13th_month.Caption = "nt_other_benefit";
			columnt_13th_month.Caption = "t_other_benefit";
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPPreviousEmploymentRow NewRPPreviousEmploymentRow()
		{
			return (RPPreviousEmploymentRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new RPPreviousEmploymentRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(RPPreviousEmploymentRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (RPPreviousEmploymentRowChanged != null)
			{
				RPPreviousEmploymentRowChanged?.Invoke(this, new RPPreviousEmploymentRowChangeEvent((RPPreviousEmploymentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (RPPreviousEmploymentRowChanging != null)
			{
				RPPreviousEmploymentRowChanging?.Invoke(this, new RPPreviousEmploymentRowChangeEvent((RPPreviousEmploymentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (RPPreviousEmploymentRowDeleted != null)
			{
				RPPreviousEmploymentRowDeleted?.Invoke(this, new RPPreviousEmploymentRowChangeEvent((RPPreviousEmploymentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (RPPreviousEmploymentRowDeleting != null)
			{
				RPPreviousEmploymentRowDeleting?.Invoke(this, new RPPreviousEmploymentRowChangeEvent((RPPreviousEmploymentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveRPPreviousEmploymentRow(RPPreviousEmploymentRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSCurrentPreviousEmployment dSCurrentPreviousEmployment = new DSCurrentPreviousEmployment();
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
			xmlSchemaAttribute.FixedValue = dSCurrentPreviousEmployment.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "RPPreviousEmploymentDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSCurrentPreviousEmployment.GetSchemaSerializable();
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

		private DataColumn columnstatus;

		private DataColumn columnalias;

		private DataColumn columnno_of_day;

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
		public DataColumn statusColumn => columnstatus;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn aliasColumn => columnalias;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn no_of_dayColumn => columnno_of_day;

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
		public EmployeeRow AddEmployeeRow(double code, string last_name, string first_name, string middle_name, string suffix, string pagibig, string philhealth, string sss, string tin, string status, string _alias, short no_of_day)
		{
			EmployeeRow employeeRow = (EmployeeRow)NewRow();
			object[] itemArray = new object[12]
			{
				code, last_name, first_name, middle_name, suffix, pagibig, philhealth, sss, tin, status,
				_alias, no_of_day
			};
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
			columnstatus = Columns["status"];
			columnalias = Columns["alias"];
			columnno_of_day = Columns["no_of_day"];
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
			columnstatus = new DataColumn("status", typeof(string), null, MappingType.Element);
			Columns.Add(columnstatus);
			columnalias = new DataColumn("alias", typeof(string), null, MappingType.Element);
			columnalias.ExtendedProperties.Add("Generator_ColumnPropNameInTable", "aliasColumn");
			columnalias.ExtendedProperties.Add("Generator_ColumnVarNameInTable", "columnalias");
			columnalias.ExtendedProperties.Add("Generator_UserColumnName", "alias");
			Columns.Add(columnalias);
			columnno_of_day = new DataColumn("no_of_day", typeof(short), null, MappingType.Element);
			Columns.Add(columnno_of_day);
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
			DSCurrentPreviousEmployment dSCurrentPreviousEmployment = new DSCurrentPreviousEmployment();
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
			xmlSchemaAttribute.FixedValue = dSCurrentPreviousEmployment.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "EmployeeDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSCurrentPreviousEmployment.GetSchemaSerializable();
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

	public class RPCurrentEmploymentRow : DataRow
	{
		private RPCurrentEmploymentDataTable tableRPCurrentEmployment;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public long month
		{
			get
			{
				return Conversions.ToLong(base[tableRPCurrentEmployment.monthColumn]);
			}
			set
			{
				base[tableRPCurrentEmployment.monthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public long employee_code
		{
			get
			{
				try
				{
					return Conversions.ToLong(base[tableRPCurrentEmployment.employee_codeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'employee_code' in table 'RPCurrentEmployment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPCurrentEmployment.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal nt_basic_salary
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPCurrentEmployment.nt_basic_salaryColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'nt_basic_salary' in table 'RPCurrentEmployment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPCurrentEmployment.nt_basic_salaryColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal nt_holiday
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPCurrentEmployment.nt_holidayColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'nt_holiday' in table 'RPCurrentEmployment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPCurrentEmployment.nt_holidayColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal nt_ot
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPCurrentEmployment.nt_otColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'nt_ot' in table 'RPCurrentEmployment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPCurrentEmployment.nt_otColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal nt_nd
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPCurrentEmployment.nt_ndColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'nt_nd' in table 'RPCurrentEmployment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPCurrentEmployment.nt_ndColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal nt_hazard
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPCurrentEmployment.nt_hazardColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'nt_hazard' in table 'RPCurrentEmployment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPCurrentEmployment.nt_hazardColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal nt_other_benefit
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPCurrentEmployment.nt_other_benefitColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'nt_other_benefit' in table 'RPCurrentEmployment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPCurrentEmployment.nt_other_benefitColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal nt_de_minimis
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPCurrentEmployment.nt_de_minimisColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'nt_de_minimis' in table 'RPCurrentEmployment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPCurrentEmployment.nt_de_minimisColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal nt_contribution
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPCurrentEmployment.nt_contributionColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'nt_contribution' in table 'RPCurrentEmployment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPCurrentEmployment.nt_contributionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal nt_other_compensation
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPCurrentEmployment.nt_other_compensationColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'nt_other_compensation' in table 'RPCurrentEmployment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPCurrentEmployment.nt_other_compensationColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal t_other_benefit
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPCurrentEmployment.t_other_benefitColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 't_other_benefit' in table 'RPCurrentEmployment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPCurrentEmployment.t_other_benefitColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal t_basic_salary
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPCurrentEmployment.t_basic_salaryColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 't_basic_salary' in table 'RPCurrentEmployment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPCurrentEmployment.t_basic_salaryColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal t_other_compensation
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPCurrentEmployment.t_other_compensationColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 't_other_compensation' in table 'RPCurrentEmployment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPCurrentEmployment.t_other_compensationColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal RPCurrentEmploymentRow(DataRowBuilder rb)
			: base(rb)
		{
			tableRPCurrentEmployment = (RPCurrentEmploymentDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isemployee_codeNull()
		{
			return IsNull(tableRPCurrentEmployment.employee_codeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setemployee_codeNull()
		{
			base[tableRPCurrentEmployment.employee_codeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isnt_basic_salaryNull()
		{
			return IsNull(tableRPCurrentEmployment.nt_basic_salaryColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setnt_basic_salaryNull()
		{
			base[tableRPCurrentEmployment.nt_basic_salaryColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isnt_holidayNull()
		{
			return IsNull(tableRPCurrentEmployment.nt_holidayColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setnt_holidayNull()
		{
			base[tableRPCurrentEmployment.nt_holidayColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isnt_otNull()
		{
			return IsNull(tableRPCurrentEmployment.nt_otColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setnt_otNull()
		{
			base[tableRPCurrentEmployment.nt_otColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isnt_ndNull()
		{
			return IsNull(tableRPCurrentEmployment.nt_ndColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setnt_ndNull()
		{
			base[tableRPCurrentEmployment.nt_ndColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isnt_hazardNull()
		{
			return IsNull(tableRPCurrentEmployment.nt_hazardColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setnt_hazardNull()
		{
			base[tableRPCurrentEmployment.nt_hazardColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isnt_other_benefitNull()
		{
			return IsNull(tableRPCurrentEmployment.nt_other_benefitColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setnt_other_benefitNull()
		{
			base[tableRPCurrentEmployment.nt_other_benefitColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isnt_de_minimisNull()
		{
			return IsNull(tableRPCurrentEmployment.nt_de_minimisColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setnt_de_minimisNull()
		{
			base[tableRPCurrentEmployment.nt_de_minimisColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isnt_contributionNull()
		{
			return IsNull(tableRPCurrentEmployment.nt_contributionColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setnt_contributionNull()
		{
			base[tableRPCurrentEmployment.nt_contributionColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isnt_other_compensationNull()
		{
			return IsNull(tableRPCurrentEmployment.nt_other_compensationColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setnt_other_compensationNull()
		{
			base[tableRPCurrentEmployment.nt_other_compensationColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Ist_other_benefitNull()
		{
			return IsNull(tableRPCurrentEmployment.t_other_benefitColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Sett_other_benefitNull()
		{
			base[tableRPCurrentEmployment.t_other_benefitColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Ist_basic_salaryNull()
		{
			return IsNull(tableRPCurrentEmployment.t_basic_salaryColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Sett_basic_salaryNull()
		{
			base[tableRPCurrentEmployment.t_basic_salaryColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Ist_other_compensationNull()
		{
			return IsNull(tableRPCurrentEmployment.t_other_compensationColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Sett_other_compensationNull()
		{
			base[tableRPCurrentEmployment.t_other_compensationColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class RPPreviousEmploymentRow : DataRow
	{
		private RPPreviousEmploymentDataTable tableRPPreviousEmployment;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public long year
		{
			get
			{
				return Conversions.ToLong(base[tableRPPreviousEmployment.yearColumn]);
			}
			set
			{
				base[tableRPPreviousEmployment.yearColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public long employee_code
		{
			get
			{
				try
				{
					return Conversions.ToLong(base[tableRPPreviousEmployment.employee_codeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'employee_code' in table 'RPPreviousEmployment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPreviousEmployment.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal nt_basic_salary
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPreviousEmployment.nt_basic_salaryColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'nt_basic_salary' in table 'RPPreviousEmployment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPreviousEmployment.nt_basic_salaryColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal nt_holiday
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPreviousEmployment.nt_holidayColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'nt_holiday' in table 'RPPreviousEmployment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPreviousEmployment.nt_holidayColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal nt_ot
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPreviousEmployment.nt_otColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'nt_ot' in table 'RPPreviousEmployment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPreviousEmployment.nt_otColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal nt_nd
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPreviousEmployment.nt_ndColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'nt_nd' in table 'RPPreviousEmployment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPreviousEmployment.nt_ndColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal nt_hazard
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPreviousEmployment.nt_hazardColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'nt_hazard' in table 'RPPreviousEmployment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPreviousEmployment.nt_hazardColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal nt_13th_month
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPreviousEmployment.nt_13th_monthColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'nt_13th_month' in table 'RPPreviousEmployment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPreviousEmployment.nt_13th_monthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal nt_de_minimis
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPreviousEmployment.nt_de_minimisColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'nt_de_minimis' in table 'RPPreviousEmployment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPreviousEmployment.nt_de_minimisColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal nt_contribution
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPreviousEmployment.nt_contributionColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'nt_contribution' in table 'RPPreviousEmployment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPreviousEmployment.nt_contributionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal nt_other_compensation
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPreviousEmployment.nt_other_compensationColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'nt_other_compensation' in table 'RPPreviousEmployment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPreviousEmployment.nt_other_compensationColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal t_13th_month
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPreviousEmployment.t_13th_monthColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 't_13th_month' in table 'RPPreviousEmployment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPreviousEmployment.t_13th_monthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal t_basic_salary
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPreviousEmployment.t_basic_salaryColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 't_basic_salary' in table 'RPPreviousEmployment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPreviousEmployment.t_basic_salaryColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal t_other_compensation
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPreviousEmployment.t_other_compensationColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 't_other_compensation' in table 'RPPreviousEmployment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPreviousEmployment.t_other_compensationColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal tax_withheld
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPreviousEmployment.tax_withheldColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'tax_withheld' in table 'RPPreviousEmployment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPreviousEmployment.tax_withheldColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal RPPreviousEmploymentRow(DataRowBuilder rb)
			: base(rb)
		{
			tableRPPreviousEmployment = (RPPreviousEmploymentDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isemployee_codeNull()
		{
			return IsNull(tableRPPreviousEmployment.employee_codeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setemployee_codeNull()
		{
			base[tableRPPreviousEmployment.employee_codeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isnt_basic_salaryNull()
		{
			return IsNull(tableRPPreviousEmployment.nt_basic_salaryColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setnt_basic_salaryNull()
		{
			base[tableRPPreviousEmployment.nt_basic_salaryColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isnt_holidayNull()
		{
			return IsNull(tableRPPreviousEmployment.nt_holidayColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setnt_holidayNull()
		{
			base[tableRPPreviousEmployment.nt_holidayColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isnt_otNull()
		{
			return IsNull(tableRPPreviousEmployment.nt_otColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setnt_otNull()
		{
			base[tableRPPreviousEmployment.nt_otColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isnt_ndNull()
		{
			return IsNull(tableRPPreviousEmployment.nt_ndColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setnt_ndNull()
		{
			base[tableRPPreviousEmployment.nt_ndColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isnt_hazardNull()
		{
			return IsNull(tableRPPreviousEmployment.nt_hazardColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setnt_hazardNull()
		{
			base[tableRPPreviousEmployment.nt_hazardColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isnt_13th_monthNull()
		{
			return IsNull(tableRPPreviousEmployment.nt_13th_monthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setnt_13th_monthNull()
		{
			base[tableRPPreviousEmployment.nt_13th_monthColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isnt_de_minimisNull()
		{
			return IsNull(tableRPPreviousEmployment.nt_de_minimisColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setnt_de_minimisNull()
		{
			base[tableRPPreviousEmployment.nt_de_minimisColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isnt_contributionNull()
		{
			return IsNull(tableRPPreviousEmployment.nt_contributionColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setnt_contributionNull()
		{
			base[tableRPPreviousEmployment.nt_contributionColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isnt_other_compensationNull()
		{
			return IsNull(tableRPPreviousEmployment.nt_other_compensationColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setnt_other_compensationNull()
		{
			base[tableRPPreviousEmployment.nt_other_compensationColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Ist_13th_monthNull()
		{
			return IsNull(tableRPPreviousEmployment.t_13th_monthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Sett_13th_monthNull()
		{
			base[tableRPPreviousEmployment.t_13th_monthColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Ist_basic_salaryNull()
		{
			return IsNull(tableRPPreviousEmployment.t_basic_salaryColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Sett_basic_salaryNull()
		{
			base[tableRPPreviousEmployment.t_basic_salaryColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Ist_other_compensationNull()
		{
			return IsNull(tableRPPreviousEmployment.t_other_compensationColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Sett_other_compensationNull()
		{
			base[tableRPPreviousEmployment.t_other_compensationColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Istax_withheldNull()
		{
			return IsNull(tableRPPreviousEmployment.tax_withheldColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Settax_withheldNull()
		{
			base[tableRPPreviousEmployment.tax_withheldColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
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
		public string status
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee.statusColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'status' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.statusColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string _alias
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee.aliasColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'alias' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.aliasColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short no_of_day
		{
			get
			{
				try
				{
					return Conversions.ToShort(base[tableEmployee.no_of_dayColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'no_of_day' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.no_of_dayColumn] = value;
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsstatusNull()
		{
			return IsNull(tableEmployee.statusColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetstatusNull()
		{
			base[tableEmployee.statusColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Is_aliasNull()
		{
			return IsNull(tableEmployee.aliasColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Set_aliasNull()
		{
			base[tableEmployee.aliasColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isno_of_dayNull()
		{
			return IsNull(tableEmployee.no_of_dayColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setno_of_dayNull()
		{
			base[tableEmployee.no_of_dayColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class RPCurrentEmploymentRowChangeEvent : EventArgs
	{
		private RPCurrentEmploymentRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPCurrentEmploymentRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPCurrentEmploymentRowChangeEvent(RPCurrentEmploymentRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class RPPreviousEmploymentRowChangeEvent : EventArgs
	{
		private RPPreviousEmploymentRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPPreviousEmploymentRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public RPPreviousEmploymentRowChangeEvent(RPPreviousEmploymentRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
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

	private RPCurrentEmploymentDataTable tableRPCurrentEmployment;

	private RPPreviousEmploymentDataTable tableRPPreviousEmployment;

	private EmployeeDataTable tableEmployee;

	private SchemaSerializationMode _schemaSerializationMode;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public RPCurrentEmploymentDataTable RPCurrentEmployment => tableRPCurrentEmployment;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public RPPreviousEmploymentDataTable RPPreviousEmployment => tableRPPreviousEmployment;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public EmployeeDataTable Employee => tableEmployee;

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
	public DSCurrentPreviousEmployment()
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
	protected DSCurrentPreviousEmployment(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["RPCurrentEmployment"] != null)
			{
				base.Tables.Add(new RPCurrentEmploymentDataTable(dataSet.Tables["RPCurrentEmployment"]));
			}
			if (dataSet.Tables["RPPreviousEmployment"] != null)
			{
				base.Tables.Add(new RPPreviousEmploymentDataTable(dataSet.Tables["RPPreviousEmployment"]));
			}
			if (dataSet.Tables["Employee"] != null)
			{
				base.Tables.Add(new EmployeeDataTable(dataSet.Tables["Employee"]));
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
		DSCurrentPreviousEmployment dSCurrentPreviousEmployment = (DSCurrentPreviousEmployment)base.Clone();
		dSCurrentPreviousEmployment.InitVars();
		dSCurrentPreviousEmployment.SchemaSerializationMode = SchemaSerializationMode;
		return dSCurrentPreviousEmployment;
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
			if (dataSet.Tables["RPCurrentEmployment"] != null)
			{
				base.Tables.Add(new RPCurrentEmploymentDataTable(dataSet.Tables["RPCurrentEmployment"]));
			}
			if (dataSet.Tables["RPPreviousEmployment"] != null)
			{
				base.Tables.Add(new RPPreviousEmploymentDataTable(dataSet.Tables["RPPreviousEmployment"]));
			}
			if (dataSet.Tables["Employee"] != null)
			{
				base.Tables.Add(new EmployeeDataTable(dataSet.Tables["Employee"]));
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
		tableRPCurrentEmployment = (RPCurrentEmploymentDataTable)base.Tables["RPCurrentEmployment"];
		if (initTable && tableRPCurrentEmployment != null)
		{
			tableRPCurrentEmployment.InitVars();
		}
		tableRPPreviousEmployment = (RPPreviousEmploymentDataTable)base.Tables["RPPreviousEmployment"];
		if (initTable && tableRPPreviousEmployment != null)
		{
			tableRPPreviousEmployment.InitVars();
		}
		tableEmployee = (EmployeeDataTable)base.Tables["Employee"];
		if (initTable && tableEmployee != null)
		{
			tableEmployee.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		DataSetName = "DSCurrentPreviousEmployment";
		Prefix = "";
		Namespace = "http://tempuri.org/DSCurrentPreviousEmployment.xsd";
		EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableRPCurrentEmployment = new RPCurrentEmploymentDataTable();
		base.Tables.Add(tableRPCurrentEmployment);
		tableRPPreviousEmployment = new RPPreviousEmploymentDataTable();
		base.Tables.Add(tableRPPreviousEmployment);
		tableEmployee = new EmployeeDataTable();
		base.Tables.Add(tableEmployee);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeRPCurrentEmployment()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeRPPreviousEmployment()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeEmployee()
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
		DSCurrentPreviousEmployment dSCurrentPreviousEmployment = new DSCurrentPreviousEmployment();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = dSCurrentPreviousEmployment.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = dSCurrentPreviousEmployment.GetSchemaSerializable();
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
