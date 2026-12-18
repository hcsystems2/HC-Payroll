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
[XmlRoot("DSReportPayslip")]
[HelpKeyword("vs.data.DataSet")]
public class DSReportPayslip : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void RPPayslipRowChangeEventHandler(object sender, RPPayslipRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void RPPayslipDeductionRowChangeEventHandler(object sender, RPPayslipDeductionRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void EmployeeRowChangeEventHandler(object sender, EmployeeRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void Day_TypeRowChangeEventHandler(object sender, Day_TypeRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void Company_PolicyRowChangeEventHandler(object sender, Company_PolicyRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class RPPayslipDataTable : TypedTableBase<RPPayslipRow>
	{
		private DataColumn columnemployee_code;

		private DataColumn columnref_code;

		private DataColumn columnperiod_month;

		private DataColumn columnpayroll_type;

		private DataColumn columnsalary_rate;

		private DataColumn columnsalary_rate_type;

		private DataColumn columnday_type_code;

		private DataColumn columndate;

		private DataColumn columndetail_code;

		private DataColumn columndetail_name;

		private DataColumn columnhour_absent;

		private DataColumn columnhour_attendance;

		private DataColumn columnhour_tardiness;

		private DataColumn columnhour_undertime;

		private DataColumn columnremark;

		private DataColumn columnamount;

		private DataColumn columnmwe_amount;

		private DataColumn columncola;

		private DataColumn columnmwe_cola;

		private DataColumn columntrip_code;

		private DataColumn columntrip_name;

		private DataColumn columntrip_type_code;

		private DataColumn columntrip_type_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn ref_codeColumn => columnref_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn period_monthColumn => columnperiod_month;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn payroll_typeColumn => columnpayroll_type;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn salary_rateColumn => columnsalary_rate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn salary_rate_typeColumn => columnsalary_rate_type;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn day_type_codeColumn => columnday_type_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn dateColumn => columndate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn detail_codeColumn => columndetail_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn detail_nameColumn => columndetail_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn hour_absentColumn => columnhour_absent;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn hour_attendanceColumn => columnhour_attendance;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn hour_tardinessColumn => columnhour_tardiness;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn hour_undertimeColumn => columnhour_undertime;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn remarkColumn => columnremark;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn amountColumn => columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn mwe_amountColumn => columnmwe_amount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn colaColumn => columncola;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn mwe_colaColumn => columnmwe_cola;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn trip_codeColumn => columntrip_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn trip_nameColumn => columntrip_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn trip_type_codeColumn => columntrip_type_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn trip_type_nameColumn => columntrip_type_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPPayslipRow this[int index] => (RPPayslipRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event RPPayslipRowChangeEventHandler RPPayslipRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event RPPayslipRowChangeEventHandler RPPayslipRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event RPPayslipRowChangeEventHandler RPPayslipRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event RPPayslipRowChangeEventHandler RPPayslipRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPPayslipDataTable()
		{
			TableName = "RPPayslip";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal RPPayslipDataTable(DataTable table)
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
		protected RPPayslipDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddRPPayslipRow(RPPayslipRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPPayslipRow AddRPPayslipRow(double employee_code, double ref_code, long period_month, string payroll_type, double salary_rate, string salary_rate_type, long day_type_code, string _date, double detail_code, string detail_name, decimal hour_absent, decimal hour_attendance, decimal hour_tardiness, decimal hour_undertime, string remark, decimal amount, decimal mwe_amount, decimal cola, decimal mwe_cola, long trip_code, string trip_name, long trip_type_code, string trip_type_name)
		{
			RPPayslipRow rPPayslipRow = (RPPayslipRow)NewRow();
			object[] itemArray = new object[23]
			{
				employee_code, ref_code, period_month, payroll_type, salary_rate, salary_rate_type, day_type_code, _date, detail_code, detail_name,
				hour_absent, hour_attendance, hour_tardiness, hour_undertime, remark, amount, mwe_amount, cola, mwe_cola, trip_code,
				trip_name, trip_type_code, trip_type_name
			};
			rPPayslipRow.ItemArray = itemArray;
			Rows.Add(rPPayslipRow);
			return rPPayslipRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPPayslipRow FindBytrip_type_codetrip_coderemarkdetail_code_dateday_type_codesalary_rate_typesalary_ratepayroll_typeref_codeemployee_code(long trip_type_code, long trip_code, string remark, double detail_code, string _date, long day_type_code, string salary_rate_type, double salary_rate, string payroll_type, double ref_code, double employee_code)
		{
			return (RPPayslipRow)Rows.Find(new object[11]
			{
				trip_type_code, trip_code, remark, detail_code, _date, day_type_code, salary_rate_type, salary_rate, payroll_type, ref_code,
				employee_code
			});
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			RPPayslipDataTable rPPayslipDataTable = (RPPayslipDataTable)base.Clone();
			rPPayslipDataTable.InitVars();
			return rPPayslipDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new RPPayslipDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columnemployee_code = Columns["employee_code"];
			columnref_code = Columns["ref_code"];
			columnperiod_month = Columns["period_month"];
			columnpayroll_type = Columns["payroll_type"];
			columnsalary_rate = Columns["salary_rate"];
			columnsalary_rate_type = Columns["salary_rate_type"];
			columnday_type_code = Columns["day_type_code"];
			columndate = Columns["date"];
			columndetail_code = Columns["detail_code"];
			columndetail_name = Columns["detail_name"];
			columnhour_absent = Columns["hour_absent"];
			columnhour_attendance = Columns["hour_attendance"];
			columnhour_tardiness = Columns["hour_tardiness"];
			columnhour_undertime = Columns["hour_undertime"];
			columnremark = Columns["remark"];
			columnamount = Columns["amount"];
			columnmwe_amount = Columns["mwe_amount"];
			columncola = Columns["cola"];
			columnmwe_cola = Columns["mwe_cola"];
			columntrip_code = Columns["trip_code"];
			columntrip_name = Columns["trip_name"];
			columntrip_type_code = Columns["trip_type_code"];
			columntrip_type_name = Columns["trip_type_name"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columnemployee_code = new DataColumn("employee_code", typeof(double), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columnref_code = new DataColumn("ref_code", typeof(double), null, MappingType.Element);
			Columns.Add(columnref_code);
			columnperiod_month = new DataColumn("period_month", typeof(long), null, MappingType.Element);
			Columns.Add(columnperiod_month);
			columnpayroll_type = new DataColumn("payroll_type", typeof(string), null, MappingType.Element);
			Columns.Add(columnpayroll_type);
			columnsalary_rate = new DataColumn("salary_rate", typeof(double), null, MappingType.Element);
			Columns.Add(columnsalary_rate);
			columnsalary_rate_type = new DataColumn("salary_rate_type", typeof(string), null, MappingType.Element);
			Columns.Add(columnsalary_rate_type);
			columnday_type_code = new DataColumn("day_type_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnday_type_code);
			columndate = new DataColumn("date", typeof(string), null, MappingType.Element);
			columndate.ExtendedProperties.Add("Generator_ColumnPropNameInTable", "dateColumn");
			columndate.ExtendedProperties.Add("Generator_ColumnVarNameInTable", "columndate");
			columndate.ExtendedProperties.Add("Generator_UserColumnName", "date");
			Columns.Add(columndate);
			columndetail_code = new DataColumn("detail_code", typeof(double), null, MappingType.Element);
			Columns.Add(columndetail_code);
			columndetail_name = new DataColumn("detail_name", typeof(string), null, MappingType.Element);
			Columns.Add(columndetail_name);
			columnhour_absent = new DataColumn("hour_absent", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnhour_absent);
			columnhour_attendance = new DataColumn("hour_attendance", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnhour_attendance);
			columnhour_tardiness = new DataColumn("hour_tardiness", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnhour_tardiness);
			columnhour_undertime = new DataColumn("hour_undertime", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnhour_undertime);
			columnremark = new DataColumn("remark", typeof(string), null, MappingType.Element);
			Columns.Add(columnremark);
			columnamount = new DataColumn("amount", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnamount);
			columnmwe_amount = new DataColumn("mwe_amount", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnmwe_amount);
			columncola = new DataColumn("cola", typeof(decimal), null, MappingType.Element);
			Columns.Add(columncola);
			columnmwe_cola = new DataColumn("mwe_cola", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnmwe_cola);
			columntrip_code = new DataColumn("trip_code", typeof(long), null, MappingType.Element);
			Columns.Add(columntrip_code);
			columntrip_name = new DataColumn("trip_name", typeof(string), null, MappingType.Element);
			Columns.Add(columntrip_name);
			columntrip_type_code = new DataColumn("trip_type_code", typeof(long), null, MappingType.Element);
			Columns.Add(columntrip_type_code);
			columntrip_type_name = new DataColumn("trip_type_name", typeof(string), null, MappingType.Element);
			Columns.Add(columntrip_type_name);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[11]
			{
				columntrip_type_code, columntrip_code, columnremark, columndetail_code, columndate, columnday_type_code, columnsalary_rate_type, columnsalary_rate, columnpayroll_type, columnref_code,
				columnemployee_code
			}, isPrimaryKey: true));
			columnemployee_code.AllowDBNull = false;
			columnref_code.AllowDBNull = false;
			columnpayroll_type.AllowDBNull = false;
			columnsalary_rate.AllowDBNull = false;
			columnsalary_rate_type.AllowDBNull = false;
			columnday_type_code.AllowDBNull = false;
			columndate.AllowDBNull = false;
			columndetail_code.AllowDBNull = false;
			columnremark.AllowDBNull = false;
			columntrip_code.AllowDBNull = false;
			columntrip_type_code.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPPayslipRow NewRPPayslipRow()
		{
			return (RPPayslipRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new RPPayslipRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(RPPayslipRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (RPPayslipRowChanged != null)
			{
				RPPayslipRowChanged?.Invoke(this, new RPPayslipRowChangeEvent((RPPayslipRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (RPPayslipRowChanging != null)
			{
				RPPayslipRowChanging?.Invoke(this, new RPPayslipRowChangeEvent((RPPayslipRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (RPPayslipRowDeleted != null)
			{
				RPPayslipRowDeleted?.Invoke(this, new RPPayslipRowChangeEvent((RPPayslipRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (RPPayslipRowDeleting != null)
			{
				RPPayslipRowDeleting?.Invoke(this, new RPPayslipRowChangeEvent((RPPayslipRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveRPPayslipRow(RPPayslipRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportPayslip dSReportPayslip = new DSReportPayslip();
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
			xmlSchemaAttribute.FixedValue = dSReportPayslip.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "RPPayslipDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportPayslip.GetSchemaSerializable();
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
	public class RPPayslipDeductionDataTable : TypedTableBase<RPPayslipDeductionRow>
	{
		private DataColumn columnemployee_code;

		private DataColumn columnref_code;

		private DataColumn columnperiod_month;

		private DataColumn columnpayroll_type;

		private DataColumn columnsalary_rate;

		private DataColumn columnsalary_rate_type;

		private DataColumn columnday_type_code;

		private DataColumn columndate;

		private DataColumn columndetail_code;

		private DataColumn columndetail_name;

		private DataColumn columnhour_absent;

		private DataColumn columnhour_attendance;

		private DataColumn columnhour_tardiness;

		private DataColumn columnhour_undertime;

		private DataColumn columnremark;

		private DataColumn columnamount;

		private DataColumn columnmwe_amount;

		private DataColumn columncola;

		private DataColumn columnmwe_cola;

		private DataColumn columntrip_code;

		private DataColumn columntrip_name;

		private DataColumn columntrip_type_code;

		private DataColumn columntrip_type_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn ref_codeColumn => columnref_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn period_monthColumn => columnperiod_month;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn payroll_typeColumn => columnpayroll_type;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn salary_rateColumn => columnsalary_rate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn salary_rate_typeColumn => columnsalary_rate_type;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn day_type_codeColumn => columnday_type_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn dateColumn => columndate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn detail_codeColumn => columndetail_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn detail_nameColumn => columndetail_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn hour_absentColumn => columnhour_absent;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn hour_attendanceColumn => columnhour_attendance;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn hour_tardinessColumn => columnhour_tardiness;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn hour_undertimeColumn => columnhour_undertime;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn remarkColumn => columnremark;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn amountColumn => columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn mwe_amountColumn => columnmwe_amount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn colaColumn => columncola;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn mwe_colaColumn => columnmwe_cola;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn trip_codeColumn => columntrip_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn trip_nameColumn => columntrip_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn trip_type_codeColumn => columntrip_type_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn trip_type_nameColumn => columntrip_type_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPPayslipDeductionRow this[int index] => (RPPayslipDeductionRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event RPPayslipDeductionRowChangeEventHandler RPPayslipDeductionRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event RPPayslipDeductionRowChangeEventHandler RPPayslipDeductionRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event RPPayslipDeductionRowChangeEventHandler RPPayslipDeductionRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event RPPayslipDeductionRowChangeEventHandler RPPayslipDeductionRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPPayslipDeductionDataTable()
		{
			TableName = "RPPayslipDeduction";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal RPPayslipDeductionDataTable(DataTable table)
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
		protected RPPayslipDeductionDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddRPPayslipDeductionRow(RPPayslipDeductionRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPPayslipDeductionRow AddRPPayslipDeductionRow(double employee_code, double ref_code, long period_month, string payroll_type, double salary_rate, string salary_rate_type, long day_type_code, string _date, double detail_code, string detail_name, decimal hour_absent, decimal hour_attendance, decimal hour_tardiness, decimal hour_undertime, string remark, decimal amount, decimal mwe_amount, decimal cola, decimal mwe_cola, long trip_code, string trip_name, long trip_type_code, string trip_type_name)
		{
			RPPayslipDeductionRow rPPayslipDeductionRow = (RPPayslipDeductionRow)NewRow();
			object[] itemArray = new object[23]
			{
				employee_code, ref_code, period_month, payroll_type, salary_rate, salary_rate_type, day_type_code, _date, detail_code, detail_name,
				hour_absent, hour_attendance, hour_tardiness, hour_undertime, remark, amount, mwe_amount, cola, mwe_cola, trip_code,
				trip_name, trip_type_code, trip_type_name
			};
			rPPayslipDeductionRow.ItemArray = itemArray;
			Rows.Add(rPPayslipDeductionRow);
			return rPPayslipDeductionRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPPayslipDeductionRow FindBytrip_type_codetrip_coderemarkdetail_code_dateday_type_codesalary_rate_typesalary_ratepayroll_typeref_codeemployee_code(long trip_type_code, long trip_code, string remark, double detail_code, string _date, long day_type_code, string salary_rate_type, double salary_rate, string payroll_type, double ref_code, double employee_code)
		{
			return (RPPayslipDeductionRow)Rows.Find(new object[11]
			{
				trip_type_code, trip_code, remark, detail_code, _date, day_type_code, salary_rate_type, salary_rate, payroll_type, ref_code,
				employee_code
			});
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			RPPayslipDeductionDataTable rPPayslipDeductionDataTable = (RPPayslipDeductionDataTable)base.Clone();
			rPPayslipDeductionDataTable.InitVars();
			return rPPayslipDeductionDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new RPPayslipDeductionDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columnemployee_code = Columns["employee_code"];
			columnref_code = Columns["ref_code"];
			columnperiod_month = Columns["period_month"];
			columnpayroll_type = Columns["payroll_type"];
			columnsalary_rate = Columns["salary_rate"];
			columnsalary_rate_type = Columns["salary_rate_type"];
			columnday_type_code = Columns["day_type_code"];
			columndate = Columns["date"];
			columndetail_code = Columns["detail_code"];
			columndetail_name = Columns["detail_name"];
			columnhour_absent = Columns["hour_absent"];
			columnhour_attendance = Columns["hour_attendance"];
			columnhour_tardiness = Columns["hour_tardiness"];
			columnhour_undertime = Columns["hour_undertime"];
			columnremark = Columns["remark"];
			columnamount = Columns["amount"];
			columnmwe_amount = Columns["mwe_amount"];
			columncola = Columns["cola"];
			columnmwe_cola = Columns["mwe_cola"];
			columntrip_code = Columns["trip_code"];
			columntrip_name = Columns["trip_name"];
			columntrip_type_code = Columns["trip_type_code"];
			columntrip_type_name = Columns["trip_type_name"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columnemployee_code = new DataColumn("employee_code", typeof(double), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columnref_code = new DataColumn("ref_code", typeof(double), null, MappingType.Element);
			Columns.Add(columnref_code);
			columnperiod_month = new DataColumn("period_month", typeof(long), null, MappingType.Element);
			Columns.Add(columnperiod_month);
			columnpayroll_type = new DataColumn("payroll_type", typeof(string), null, MappingType.Element);
			Columns.Add(columnpayroll_type);
			columnsalary_rate = new DataColumn("salary_rate", typeof(double), null, MappingType.Element);
			Columns.Add(columnsalary_rate);
			columnsalary_rate_type = new DataColumn("salary_rate_type", typeof(string), null, MappingType.Element);
			Columns.Add(columnsalary_rate_type);
			columnday_type_code = new DataColumn("day_type_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnday_type_code);
			columndate = new DataColumn("date", typeof(string), null, MappingType.Element);
			columndate.ExtendedProperties.Add("Generator_ColumnPropNameInTable", "dateColumn");
			columndate.ExtendedProperties.Add("Generator_ColumnVarNameInTable", "columndate");
			columndate.ExtendedProperties.Add("Generator_UserColumnName", "date");
			Columns.Add(columndate);
			columndetail_code = new DataColumn("detail_code", typeof(double), null, MappingType.Element);
			Columns.Add(columndetail_code);
			columndetail_name = new DataColumn("detail_name", typeof(string), null, MappingType.Element);
			Columns.Add(columndetail_name);
			columnhour_absent = new DataColumn("hour_absent", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnhour_absent);
			columnhour_attendance = new DataColumn("hour_attendance", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnhour_attendance);
			columnhour_tardiness = new DataColumn("hour_tardiness", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnhour_tardiness);
			columnhour_undertime = new DataColumn("hour_undertime", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnhour_undertime);
			columnremark = new DataColumn("remark", typeof(string), null, MappingType.Element);
			Columns.Add(columnremark);
			columnamount = new DataColumn("amount", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnamount);
			columnmwe_amount = new DataColumn("mwe_amount", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnmwe_amount);
			columncola = new DataColumn("cola", typeof(decimal), null, MappingType.Element);
			Columns.Add(columncola);
			columnmwe_cola = new DataColumn("mwe_cola", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnmwe_cola);
			columntrip_code = new DataColumn("trip_code", typeof(long), null, MappingType.Element);
			Columns.Add(columntrip_code);
			columntrip_name = new DataColumn("trip_name", typeof(string), null, MappingType.Element);
			Columns.Add(columntrip_name);
			columntrip_type_code = new DataColumn("trip_type_code", typeof(long), null, MappingType.Element);
			Columns.Add(columntrip_type_code);
			columntrip_type_name = new DataColumn("trip_type_name", typeof(string), null, MappingType.Element);
			Columns.Add(columntrip_type_name);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[11]
			{
				columntrip_type_code, columntrip_code, columnremark, columndetail_code, columndate, columnday_type_code, columnsalary_rate_type, columnsalary_rate, columnpayroll_type, columnref_code,
				columnemployee_code
			}, isPrimaryKey: true));
			columnemployee_code.AllowDBNull = false;
			columnref_code.AllowDBNull = false;
			columnpayroll_type.AllowDBNull = false;
			columnsalary_rate.AllowDBNull = false;
			columnsalary_rate_type.AllowDBNull = false;
			columnday_type_code.AllowDBNull = false;
			columndate.AllowDBNull = false;
			columndetail_code.AllowDBNull = false;
			columnremark.AllowDBNull = false;
			columntrip_code.AllowDBNull = false;
			columntrip_type_code.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPPayslipDeductionRow NewRPPayslipDeductionRow()
		{
			return (RPPayslipDeductionRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new RPPayslipDeductionRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(RPPayslipDeductionRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (RPPayslipDeductionRowChanged != null)
			{
				RPPayslipDeductionRowChanged?.Invoke(this, new RPPayslipDeductionRowChangeEvent((RPPayslipDeductionRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (RPPayslipDeductionRowChanging != null)
			{
				RPPayslipDeductionRowChanging?.Invoke(this, new RPPayslipDeductionRowChangeEvent((RPPayslipDeductionRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (RPPayslipDeductionRowDeleted != null)
			{
				RPPayslipDeductionRowDeleted?.Invoke(this, new RPPayslipDeductionRowChangeEvent((RPPayslipDeductionRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (RPPayslipDeductionRowDeleting != null)
			{
				RPPayslipDeductionRowDeleting?.Invoke(this, new RPPayslipDeductionRowChangeEvent((RPPayslipDeductionRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveRPPayslipDeductionRow(RPPayslipDeductionRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportPayslip dSReportPayslip = new DSReportPayslip();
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
			xmlSchemaAttribute.FixedValue = dSReportPayslip.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "RPPayslipDeductionDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportPayslip.GetSchemaSerializable();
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

		private DataColumn columnatm_no;

		private DataColumn columnstatus;

		private DataColumn columnalias;

		private DataColumn columnposition;

		private DataColumn columndepartment;

		private DataColumn columnremark;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn codeColumn => columncode;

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
		public DataColumn pagibigColumn => columnpagibig;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn philhealthColumn => columnphilhealth;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn sssColumn => columnsss;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn tinColumn => columntin;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn atm_noColumn => columnatm_no;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn statusColumn => columnstatus;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn aliasColumn => columnalias;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn positionColumn => columnposition;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn departmentColumn => columndepartment;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn remarkColumn => columnremark;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public EmployeeRow this[int index] => (EmployeeRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event EmployeeRowChangeEventHandler EmployeeRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event EmployeeRowChangeEventHandler EmployeeRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event EmployeeRowChangeEventHandler EmployeeRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event EmployeeRowChangeEventHandler EmployeeRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public EmployeeDataTable()
		{
			TableName = "Employee";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected EmployeeDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddEmployeeRow(EmployeeRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public EmployeeRow AddEmployeeRow(double code, string last_name, string first_name, string middle_name, string suffix, string pagibig, string philhealth, string sss, string tin, string atm_no, string status, string _alias, string position, string department, string remark)
		{
			EmployeeRow employeeRow = (EmployeeRow)NewRow();
			object[] itemArray = new object[15]
			{
				code, last_name, first_name, middle_name, suffix, pagibig, philhealth, sss, tin, atm_no,
				status, _alias, position, department, remark
			};
			employeeRow.ItemArray = itemArray;
			Rows.Add(employeeRow);
			return employeeRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public EmployeeRow FindBycode(double code)
		{
			return (EmployeeRow)Rows.Find(new object[1] { code });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			EmployeeDataTable employeeDataTable = (EmployeeDataTable)base.Clone();
			employeeDataTable.InitVars();
			return employeeDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new EmployeeDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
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
			columnatm_no = Columns["atm_no"];
			columnstatus = Columns["status"];
			columnalias = Columns["alias"];
			columnposition = Columns["position"];
			columndepartment = Columns["department"];
			columnremark = Columns["remark"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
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
			columnatm_no = new DataColumn("atm_no", typeof(string), null, MappingType.Element);
			Columns.Add(columnatm_no);
			columnstatus = new DataColumn("status", typeof(string), null, MappingType.Element);
			Columns.Add(columnstatus);
			columnalias = new DataColumn("alias", typeof(string), null, MappingType.Element);
			columnalias.ExtendedProperties.Add("Generator_ColumnPropNameInTable", "aliasColumn");
			columnalias.ExtendedProperties.Add("Generator_ColumnVarNameInTable", "columnalias");
			columnalias.ExtendedProperties.Add("Generator_UserColumnName", "alias");
			Columns.Add(columnalias);
			columnposition = new DataColumn("position", typeof(string), null, MappingType.Element);
			Columns.Add(columnposition);
			columndepartment = new DataColumn("department", typeof(string), null, MappingType.Element);
			Columns.Add(columndepartment);
			columnremark = new DataColumn("remark", typeof(string), null, MappingType.Element);
			Columns.Add(columnremark);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columncode }, isPrimaryKey: true));
			columncode.AllowDBNull = false;
			columncode.Unique = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public EmployeeRow NewEmployeeRow()
		{
			return (EmployeeRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new EmployeeRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(EmployeeRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (EmployeeRowChanged != null)
			{
				EmployeeRowChanged?.Invoke(this, new EmployeeRowChangeEvent((EmployeeRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (EmployeeRowChanging != null)
			{
				EmployeeRowChanging?.Invoke(this, new EmployeeRowChangeEvent((EmployeeRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (EmployeeRowDeleted != null)
			{
				EmployeeRowDeleted?.Invoke(this, new EmployeeRowChangeEvent((EmployeeRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (EmployeeRowDeleting != null)
			{
				EmployeeRowDeleting?.Invoke(this, new EmployeeRowChangeEvent((EmployeeRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveEmployeeRow(EmployeeRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportPayslip dSReportPayslip = new DSReportPayslip();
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
			xmlSchemaAttribute.FixedValue = dSReportPayslip.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "EmployeeDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportPayslip.GetSchemaSerializable();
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
	public class Day_TypeDataTable : TypedTableBase<Day_TypeRow>
	{
		private DataColumn columncode;

		private DataColumn columnname;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn codeColumn => columncode;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn nameColumn => columnname;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Day_TypeRow this[int index] => (Day_TypeRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Day_TypeRowChangeEventHandler Day_TypeRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Day_TypeRowChangeEventHandler Day_TypeRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Day_TypeRowChangeEventHandler Day_TypeRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Day_TypeRowChangeEventHandler Day_TypeRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Day_TypeDataTable()
		{
			TableName = "Day_Type";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Day_TypeDataTable(DataTable table)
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
		protected Day_TypeDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddDay_TypeRow(Day_TypeRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Day_TypeRow AddDay_TypeRow(long code, string name)
		{
			Day_TypeRow day_TypeRow = (Day_TypeRow)NewRow();
			object[] itemArray = new object[2] { code, name };
			day_TypeRow.ItemArray = itemArray;
			Rows.Add(day_TypeRow);
			return day_TypeRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Day_TypeRow FindBycode(long code)
		{
			return (Day_TypeRow)Rows.Find(new object[1] { code });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			Day_TypeDataTable day_TypeDataTable = (Day_TypeDataTable)base.Clone();
			day_TypeDataTable.InitVars();
			return day_TypeDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new Day_TypeDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columncode = Columns["code"];
			columnname = Columns["name"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columncode = new DataColumn("code", typeof(long), null, MappingType.Element);
			Columns.Add(columncode);
			columnname = new DataColumn("name", typeof(string), null, MappingType.Element);
			Columns.Add(columnname);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columncode }, isPrimaryKey: true));
			columncode.AllowDBNull = false;
			columncode.Unique = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Day_TypeRow NewDay_TypeRow()
		{
			return (Day_TypeRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new Day_TypeRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(Day_TypeRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (Day_TypeRowChanged != null)
			{
				Day_TypeRowChanged?.Invoke(this, new Day_TypeRowChangeEvent((Day_TypeRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (Day_TypeRowChanging != null)
			{
				Day_TypeRowChanging?.Invoke(this, new Day_TypeRowChangeEvent((Day_TypeRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (Day_TypeRowDeleted != null)
			{
				Day_TypeRowDeleted?.Invoke(this, new Day_TypeRowChangeEvent((Day_TypeRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (Day_TypeRowDeleting != null)
			{
				Day_TypeRowDeleting?.Invoke(this, new Day_TypeRowChangeEvent((Day_TypeRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveDay_TypeRow(Day_TypeRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportPayslip dSReportPayslip = new DSReportPayslip();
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
			xmlSchemaAttribute.FixedValue = dSReportPayslip.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "Day_TypeDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportPayslip.GetSchemaSerializable();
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
	public class Company_PolicyDataTable : TypedTableBase<Company_PolicyRow>
	{
		private DataColumn columncode;

		private DataColumn columnshow_er_contribution;

		private DataColumn columnshow_monthly_salary;

		private DataColumn columnmonthly_salary_include_adjustment;

		private DataColumn columnpicture_path;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn codeColumn => columncode;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn show_er_contributionColumn => columnshow_er_contribution;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn show_monthly_salaryColumn => columnshow_monthly_salary;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn monthly_salary_include_adjustmentColumn => columnmonthly_salary_include_adjustment;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn picture_pathColumn => columnpicture_path;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Company_PolicyRow this[int index] => (Company_PolicyRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Company_PolicyRowChangeEventHandler Company_PolicyRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Company_PolicyRowChangeEventHandler Company_PolicyRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Company_PolicyRowChangeEventHandler Company_PolicyRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Company_PolicyRowChangeEventHandler Company_PolicyRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Company_PolicyDataTable()
		{
			TableName = "Company_Policy";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Company_PolicyDataTable(DataTable table)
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
		protected Company_PolicyDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddCompany_PolicyRow(Company_PolicyRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Company_PolicyRow AddCompany_PolicyRow(long code, string show_er_contribution, string show_monthly_salary, long monthly_salary_include_adjustment, string picture_path)
		{
			Company_PolicyRow company_PolicyRow = (Company_PolicyRow)NewRow();
			object[] itemArray = new object[5] { code, show_er_contribution, show_monthly_salary, monthly_salary_include_adjustment, picture_path };
			company_PolicyRow.ItemArray = itemArray;
			Rows.Add(company_PolicyRow);
			return company_PolicyRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Company_PolicyRow FindBycode(long code)
		{
			return (Company_PolicyRow)Rows.Find(new object[1] { code });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			Company_PolicyDataTable company_PolicyDataTable = (Company_PolicyDataTable)base.Clone();
			company_PolicyDataTable.InitVars();
			return company_PolicyDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new Company_PolicyDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columncode = Columns["code"];
			columnshow_er_contribution = Columns["show_er_contribution"];
			columnshow_monthly_salary = Columns["show_monthly_salary"];
			columnmonthly_salary_include_adjustment = Columns["monthly_salary_include_adjustment"];
			columnpicture_path = Columns["picture_path"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columncode = new DataColumn("code", typeof(long), null, MappingType.Element);
			Columns.Add(columncode);
			columnshow_er_contribution = new DataColumn("show_er_contribution", typeof(string), null, MappingType.Element);
			Columns.Add(columnshow_er_contribution);
			columnshow_monthly_salary = new DataColumn("show_monthly_salary", typeof(string), null, MappingType.Element);
			Columns.Add(columnshow_monthly_salary);
			columnmonthly_salary_include_adjustment = new DataColumn("monthly_salary_include_adjustment", typeof(long), null, MappingType.Element);
			Columns.Add(columnmonthly_salary_include_adjustment);
			columnpicture_path = new DataColumn("picture_path", typeof(string), null, MappingType.Element);
			Columns.Add(columnpicture_path);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columncode }, isPrimaryKey: true));
			columncode.AllowDBNull = false;
			columncode.Unique = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Company_PolicyRow NewCompany_PolicyRow()
		{
			return (Company_PolicyRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new Company_PolicyRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(Company_PolicyRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (Company_PolicyRowChanged != null)
			{
				Company_PolicyRowChanged?.Invoke(this, new Company_PolicyRowChangeEvent((Company_PolicyRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (Company_PolicyRowChanging != null)
			{
				Company_PolicyRowChanging?.Invoke(this, new Company_PolicyRowChangeEvent((Company_PolicyRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (Company_PolicyRowDeleted != null)
			{
				Company_PolicyRowDeleted?.Invoke(this, new Company_PolicyRowChangeEvent((Company_PolicyRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (Company_PolicyRowDeleting != null)
			{
				Company_PolicyRowDeleting?.Invoke(this, new Company_PolicyRowChangeEvent((Company_PolicyRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveCompany_PolicyRow(Company_PolicyRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportPayslip dSReportPayslip = new DSReportPayslip();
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
			xmlSchemaAttribute.FixedValue = dSReportPayslip.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "Company_PolicyDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportPayslip.GetSchemaSerializable();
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

	public class RPPayslipRow : DataRow
	{
		private RPPayslipDataTable tableRPPayslip;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public double employee_code
		{
			get
			{
				return Conversions.ToDouble(base[tableRPPayslip.employee_codeColumn]);
			}
			set
			{
				base[tableRPPayslip.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public double ref_code
		{
			get
			{
				return Conversions.ToDouble(base[tableRPPayslip.ref_codeColumn]);
			}
			set
			{
				base[tableRPPayslip.ref_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long period_month
		{
			get
			{
				try
				{
					return Conversions.ToLong(base[tableRPPayslip.period_monthColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'period_month' in table 'RPPayslip' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayslip.period_monthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string payroll_type
		{
			get
			{
				return Conversions.ToString(base[tableRPPayslip.payroll_typeColumn]);
			}
			set
			{
				base[tableRPPayslip.payroll_typeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public double salary_rate
		{
			get
			{
				return Conversions.ToDouble(base[tableRPPayslip.salary_rateColumn]);
			}
			set
			{
				base[tableRPPayslip.salary_rateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string salary_rate_type
		{
			get
			{
				return Conversions.ToString(base[tableRPPayslip.salary_rate_typeColumn]);
			}
			set
			{
				base[tableRPPayslip.salary_rate_typeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long day_type_code
		{
			get
			{
				return Conversions.ToLong(base[tableRPPayslip.day_type_codeColumn]);
			}
			set
			{
				base[tableRPPayslip.day_type_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string _date
		{
			get
			{
				return Conversions.ToString(base[tableRPPayslip.dateColumn]);
			}
			set
			{
				base[tableRPPayslip.dateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public double detail_code
		{
			get
			{
				return Conversions.ToDouble(base[tableRPPayslip.detail_codeColumn]);
			}
			set
			{
				base[tableRPPayslip.detail_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string detail_name
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableRPPayslip.detail_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'detail_name' in table 'RPPayslip' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayslip.detail_nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal hour_absent
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPayslip.hour_absentColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'hour_absent' in table 'RPPayslip' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayslip.hour_absentColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal hour_attendance
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPayslip.hour_attendanceColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'hour_attendance' in table 'RPPayslip' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayslip.hour_attendanceColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal hour_tardiness
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPayslip.hour_tardinessColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'hour_tardiness' in table 'RPPayslip' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayslip.hour_tardinessColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal hour_undertime
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPayslip.hour_undertimeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'hour_undertime' in table 'RPPayslip' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayslip.hour_undertimeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string remark
		{
			get
			{
				return Conversions.ToString(base[tableRPPayslip.remarkColumn]);
			}
			set
			{
				base[tableRPPayslip.remarkColumn] = value;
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
					return Conversions.ToDecimal(base[tableRPPayslip.amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'amount' in table 'RPPayslip' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayslip.amountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal mwe_amount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPayslip.mwe_amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'mwe_amount' in table 'RPPayslip' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayslip.mwe_amountColumn] = value;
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
					return Conversions.ToDecimal(base[tableRPPayslip.colaColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'cola' in table 'RPPayslip' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayslip.colaColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal mwe_cola
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPayslip.mwe_colaColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'mwe_cola' in table 'RPPayslip' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayslip.mwe_colaColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long trip_code
		{
			get
			{
				return Conversions.ToLong(base[tableRPPayslip.trip_codeColumn]);
			}
			set
			{
				base[tableRPPayslip.trip_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string trip_name
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableRPPayslip.trip_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'trip_name' in table 'RPPayslip' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayslip.trip_nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long trip_type_code
		{
			get
			{
				return Conversions.ToLong(base[tableRPPayslip.trip_type_codeColumn]);
			}
			set
			{
				base[tableRPPayslip.trip_type_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string trip_type_name
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableRPPayslip.trip_type_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'trip_type_name' in table 'RPPayslip' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayslip.trip_type_nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal RPPayslipRow(DataRowBuilder rb)
			: base(rb)
		{
			tableRPPayslip = (RPPayslipDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isperiod_monthNull()
		{
			return IsNull(tableRPPayslip.period_monthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setperiod_monthNull()
		{
			base[tableRPPayslip.period_monthColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isdetail_nameNull()
		{
			return IsNull(tableRPPayslip.detail_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setdetail_nameNull()
		{
			base[tableRPPayslip.detail_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Ishour_absentNull()
		{
			return IsNull(tableRPPayslip.hour_absentColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Sethour_absentNull()
		{
			base[tableRPPayslip.hour_absentColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Ishour_attendanceNull()
		{
			return IsNull(tableRPPayslip.hour_attendanceColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Sethour_attendanceNull()
		{
			base[tableRPPayslip.hour_attendanceColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Ishour_tardinessNull()
		{
			return IsNull(tableRPPayslip.hour_tardinessColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Sethour_tardinessNull()
		{
			base[tableRPPayslip.hour_tardinessColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Ishour_undertimeNull()
		{
			return IsNull(tableRPPayslip.hour_undertimeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Sethour_undertimeNull()
		{
			base[tableRPPayslip.hour_undertimeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsamountNull()
		{
			return IsNull(tableRPPayslip.amountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetamountNull()
		{
			base[tableRPPayslip.amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Ismwe_amountNull()
		{
			return IsNull(tableRPPayslip.mwe_amountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setmwe_amountNull()
		{
			base[tableRPPayslip.mwe_amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IscolaNull()
		{
			return IsNull(tableRPPayslip.colaColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetcolaNull()
		{
			base[tableRPPayslip.colaColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Ismwe_colaNull()
		{
			return IsNull(tableRPPayslip.mwe_colaColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setmwe_colaNull()
		{
			base[tableRPPayslip.mwe_colaColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Istrip_nameNull()
		{
			return IsNull(tableRPPayslip.trip_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Settrip_nameNull()
		{
			base[tableRPPayslip.trip_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Istrip_type_nameNull()
		{
			return IsNull(tableRPPayslip.trip_type_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Settrip_type_nameNull()
		{
			base[tableRPPayslip.trip_type_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class RPPayslipDeductionRow : DataRow
	{
		private RPPayslipDeductionDataTable tableRPPayslipDeduction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public double employee_code
		{
			get
			{
				return Conversions.ToDouble(base[tableRPPayslipDeduction.employee_codeColumn]);
			}
			set
			{
				base[tableRPPayslipDeduction.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public double ref_code
		{
			get
			{
				return Conversions.ToDouble(base[tableRPPayslipDeduction.ref_codeColumn]);
			}
			set
			{
				base[tableRPPayslipDeduction.ref_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long period_month
		{
			get
			{
				try
				{
					return Conversions.ToLong(base[tableRPPayslipDeduction.period_monthColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'period_month' in table 'RPPayslipDeduction' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayslipDeduction.period_monthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string payroll_type
		{
			get
			{
				return Conversions.ToString(base[tableRPPayslipDeduction.payroll_typeColumn]);
			}
			set
			{
				base[tableRPPayslipDeduction.payroll_typeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public double salary_rate
		{
			get
			{
				return Conversions.ToDouble(base[tableRPPayslipDeduction.salary_rateColumn]);
			}
			set
			{
				base[tableRPPayslipDeduction.salary_rateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string salary_rate_type
		{
			get
			{
				return Conversions.ToString(base[tableRPPayslipDeduction.salary_rate_typeColumn]);
			}
			set
			{
				base[tableRPPayslipDeduction.salary_rate_typeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long day_type_code
		{
			get
			{
				return Conversions.ToLong(base[tableRPPayslipDeduction.day_type_codeColumn]);
			}
			set
			{
				base[tableRPPayslipDeduction.day_type_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string _date
		{
			get
			{
				return Conversions.ToString(base[tableRPPayslipDeduction.dateColumn]);
			}
			set
			{
				base[tableRPPayslipDeduction.dateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public double detail_code
		{
			get
			{
				return Conversions.ToDouble(base[tableRPPayslipDeduction.detail_codeColumn]);
			}
			set
			{
				base[tableRPPayslipDeduction.detail_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string detail_name
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableRPPayslipDeduction.detail_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'detail_name' in table 'RPPayslipDeduction' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayslipDeduction.detail_nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal hour_absent
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPayslipDeduction.hour_absentColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'hour_absent' in table 'RPPayslipDeduction' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayslipDeduction.hour_absentColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal hour_attendance
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPayslipDeduction.hour_attendanceColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'hour_attendance' in table 'RPPayslipDeduction' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayslipDeduction.hour_attendanceColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal hour_tardiness
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPayslipDeduction.hour_tardinessColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'hour_tardiness' in table 'RPPayslipDeduction' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayslipDeduction.hour_tardinessColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal hour_undertime
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPayslipDeduction.hour_undertimeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'hour_undertime' in table 'RPPayslipDeduction' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayslipDeduction.hour_undertimeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string remark
		{
			get
			{
				return Conversions.ToString(base[tableRPPayslipDeduction.remarkColumn]);
			}
			set
			{
				base[tableRPPayslipDeduction.remarkColumn] = value;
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
					return Conversions.ToDecimal(base[tableRPPayslipDeduction.amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'amount' in table 'RPPayslipDeduction' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayslipDeduction.amountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal mwe_amount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPayslipDeduction.mwe_amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'mwe_amount' in table 'RPPayslipDeduction' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayslipDeduction.mwe_amountColumn] = value;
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
					return Conversions.ToDecimal(base[tableRPPayslipDeduction.colaColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'cola' in table 'RPPayslipDeduction' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayslipDeduction.colaColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal mwe_cola
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPayslipDeduction.mwe_colaColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'mwe_cola' in table 'RPPayslipDeduction' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayslipDeduction.mwe_colaColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long trip_code
		{
			get
			{
				return Conversions.ToLong(base[tableRPPayslipDeduction.trip_codeColumn]);
			}
			set
			{
				base[tableRPPayslipDeduction.trip_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string trip_name
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableRPPayslipDeduction.trip_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'trip_name' in table 'RPPayslipDeduction' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayslipDeduction.trip_nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long trip_type_code
		{
			get
			{
				return Conversions.ToLong(base[tableRPPayslipDeduction.trip_type_codeColumn]);
			}
			set
			{
				base[tableRPPayslipDeduction.trip_type_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string trip_type_name
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableRPPayslipDeduction.trip_type_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'trip_type_name' in table 'RPPayslipDeduction' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayslipDeduction.trip_type_nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal RPPayslipDeductionRow(DataRowBuilder rb)
			: base(rb)
		{
			tableRPPayslipDeduction = (RPPayslipDeductionDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isperiod_monthNull()
		{
			return IsNull(tableRPPayslipDeduction.period_monthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setperiod_monthNull()
		{
			base[tableRPPayslipDeduction.period_monthColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isdetail_nameNull()
		{
			return IsNull(tableRPPayslipDeduction.detail_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setdetail_nameNull()
		{
			base[tableRPPayslipDeduction.detail_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Ishour_absentNull()
		{
			return IsNull(tableRPPayslipDeduction.hour_absentColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Sethour_absentNull()
		{
			base[tableRPPayslipDeduction.hour_absentColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Ishour_attendanceNull()
		{
			return IsNull(tableRPPayslipDeduction.hour_attendanceColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Sethour_attendanceNull()
		{
			base[tableRPPayslipDeduction.hour_attendanceColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Ishour_tardinessNull()
		{
			return IsNull(tableRPPayslipDeduction.hour_tardinessColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Sethour_tardinessNull()
		{
			base[tableRPPayslipDeduction.hour_tardinessColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Ishour_undertimeNull()
		{
			return IsNull(tableRPPayslipDeduction.hour_undertimeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Sethour_undertimeNull()
		{
			base[tableRPPayslipDeduction.hour_undertimeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsamountNull()
		{
			return IsNull(tableRPPayslipDeduction.amountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetamountNull()
		{
			base[tableRPPayslipDeduction.amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Ismwe_amountNull()
		{
			return IsNull(tableRPPayslipDeduction.mwe_amountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setmwe_amountNull()
		{
			base[tableRPPayslipDeduction.mwe_amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IscolaNull()
		{
			return IsNull(tableRPPayslipDeduction.colaColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetcolaNull()
		{
			base[tableRPPayslipDeduction.colaColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Ismwe_colaNull()
		{
			return IsNull(tableRPPayslipDeduction.mwe_colaColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setmwe_colaNull()
		{
			base[tableRPPayslipDeduction.mwe_colaColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Istrip_nameNull()
		{
			return IsNull(tableRPPayslipDeduction.trip_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Settrip_nameNull()
		{
			base[tableRPPayslipDeduction.trip_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Istrip_type_nameNull()
		{
			return IsNull(tableRPPayslipDeduction.trip_type_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Settrip_type_nameNull()
		{
			base[tableRPPayslipDeduction.trip_type_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class EmployeeRow : DataRow
	{
		private EmployeeDataTable tableEmployee;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string atm_no
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee.atm_noColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'atm_no' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.atm_noColumn] = value;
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string position
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee.positionColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'position' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.positionColumn] = value;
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
					return Conversions.ToString(base[tableEmployee.departmentColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'department' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.departmentColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string remark
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee.remarkColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'remark' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.remarkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal EmployeeRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEmployee = (EmployeeDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Islast_nameNull()
		{
			return IsNull(tableEmployee.last_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setlast_nameNull()
		{
			base[tableEmployee.last_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isfirst_nameNull()
		{
			return IsNull(tableEmployee.first_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setfirst_nameNull()
		{
			base[tableEmployee.first_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Ismiddle_nameNull()
		{
			return IsNull(tableEmployee.middle_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setmiddle_nameNull()
		{
			base[tableEmployee.middle_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IssuffixNull()
		{
			return IsNull(tableEmployee.suffixColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetsuffixNull()
		{
			base[tableEmployee.suffixColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IspagibigNull()
		{
			return IsNull(tableEmployee.pagibigColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetpagibigNull()
		{
			base[tableEmployee.pagibigColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsphilhealthNull()
		{
			return IsNull(tableEmployee.philhealthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetphilhealthNull()
		{
			base[tableEmployee.philhealthColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IssssNull()
		{
			return IsNull(tableEmployee.sssColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetsssNull()
		{
			base[tableEmployee.sssColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IstinNull()
		{
			return IsNull(tableEmployee.tinColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SettinNull()
		{
			base[tableEmployee.tinColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isatm_noNull()
		{
			return IsNull(tableEmployee.atm_noColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setatm_noNull()
		{
			base[tableEmployee.atm_noColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsstatusNull()
		{
			return IsNull(tableEmployee.statusColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetstatusNull()
		{
			base[tableEmployee.statusColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Is_aliasNull()
		{
			return IsNull(tableEmployee.aliasColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Set_aliasNull()
		{
			base[tableEmployee.aliasColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IspositionNull()
		{
			return IsNull(tableEmployee.positionColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetpositionNull()
		{
			base[tableEmployee.positionColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsdepartmentNull()
		{
			return IsNull(tableEmployee.departmentColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetdepartmentNull()
		{
			base[tableEmployee.departmentColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsremarkNull()
		{
			return IsNull(tableEmployee.remarkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetremarkNull()
		{
			base[tableEmployee.remarkColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class Day_TypeRow : DataRow
	{
		private Day_TypeDataTable tableDay_Type;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long code
		{
			get
			{
				return Conversions.ToLong(base[tableDay_Type.codeColumn]);
			}
			set
			{
				base[tableDay_Type.codeColumn] = value;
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
					return Conversions.ToString(base[tableDay_Type.nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'name' in table 'Day_Type' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableDay_Type.nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Day_TypeRow(DataRowBuilder rb)
			: base(rb)
		{
			tableDay_Type = (Day_TypeDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsnameNull()
		{
			return IsNull(tableDay_Type.nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetnameNull()
		{
			base[tableDay_Type.nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class Company_PolicyRow : DataRow
	{
		private Company_PolicyDataTable tableCompany_Policy;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long code
		{
			get
			{
				return Conversions.ToLong(base[tableCompany_Policy.codeColumn]);
			}
			set
			{
				base[tableCompany_Policy.codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string show_er_contribution
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableCompany_Policy.show_er_contributionColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'show_er_contribution' in table 'Company_Policy' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCompany_Policy.show_er_contributionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string show_monthly_salary
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableCompany_Policy.show_monthly_salaryColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'show_monthly_salary' in table 'Company_Policy' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCompany_Policy.show_monthly_salaryColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long monthly_salary_include_adjustment
		{
			get
			{
				try
				{
					return Conversions.ToLong(base[tableCompany_Policy.monthly_salary_include_adjustmentColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'monthly_salary_include_adjustment' in table 'Company_Policy' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCompany_Policy.monthly_salary_include_adjustmentColumn] = value;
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
					return Conversions.ToString(base[tableCompany_Policy.picture_pathColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'picture_path' in table 'Company_Policy' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCompany_Policy.picture_pathColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Company_PolicyRow(DataRowBuilder rb)
			: base(rb)
		{
			tableCompany_Policy = (Company_PolicyDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isshow_er_contributionNull()
		{
			return IsNull(tableCompany_Policy.show_er_contributionColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setshow_er_contributionNull()
		{
			base[tableCompany_Policy.show_er_contributionColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isshow_monthly_salaryNull()
		{
			return IsNull(tableCompany_Policy.show_monthly_salaryColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setshow_monthly_salaryNull()
		{
			base[tableCompany_Policy.show_monthly_salaryColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Ismonthly_salary_include_adjustmentNull()
		{
			return IsNull(tableCompany_Policy.monthly_salary_include_adjustmentColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setmonthly_salary_include_adjustmentNull()
		{
			base[tableCompany_Policy.monthly_salary_include_adjustmentColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Ispicture_pathNull()
		{
			return IsNull(tableCompany_Policy.picture_pathColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setpicture_pathNull()
		{
			base[tableCompany_Policy.picture_pathColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class RPPayslipRowChangeEvent : EventArgs
	{
		private RPPayslipRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPPayslipRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPPayslipRowChangeEvent(RPPayslipRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class RPPayslipDeductionRowChangeEvent : EventArgs
	{
		private RPPayslipDeductionRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPPayslipDeductionRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPPayslipDeductionRowChangeEvent(RPPayslipDeductionRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class EmployeeRowChangeEvent : EventArgs
	{
		private EmployeeRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public EmployeeRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public EmployeeRowChangeEvent(EmployeeRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class Day_TypeRowChangeEvent : EventArgs
	{
		private Day_TypeRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Day_TypeRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Day_TypeRowChangeEvent(Day_TypeRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class Company_PolicyRowChangeEvent : EventArgs
	{
		private Company_PolicyRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Company_PolicyRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Company_PolicyRowChangeEvent(Company_PolicyRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private RPPayslipDataTable tableRPPayslip;

	private RPPayslipDeductionDataTable tableRPPayslipDeduction;

	private EmployeeDataTable tableEmployee;

	private Day_TypeDataTable tableDay_Type;

	private Company_PolicyDataTable tableCompany_Policy;

	private SchemaSerializationMode _schemaSerializationMode;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public RPPayslipDataTable RPPayslip => tableRPPayslip;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public RPPayslipDeductionDataTable RPPayslipDeduction => tableRPPayslipDeduction;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public EmployeeDataTable Employee => tableEmployee;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public Day_TypeDataTable Day_Type => tableDay_Type;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public Company_PolicyDataTable Company_Policy => tableCompany_Policy;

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
	public DSReportPayslip()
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
	protected DSReportPayslip(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["RPPayslip"] != null)
			{
				base.Tables.Add(new RPPayslipDataTable(dataSet.Tables["RPPayslip"]));
			}
			if (dataSet.Tables["RPPayslipDeduction"] != null)
			{
				base.Tables.Add(new RPPayslipDeductionDataTable(dataSet.Tables["RPPayslipDeduction"]));
			}
			if (dataSet.Tables["Employee"] != null)
			{
				base.Tables.Add(new EmployeeDataTable(dataSet.Tables["Employee"]));
			}
			if (dataSet.Tables["Day_Type"] != null)
			{
				base.Tables.Add(new Day_TypeDataTable(dataSet.Tables["Day_Type"]));
			}
			if (dataSet.Tables["Company_Policy"] != null)
			{
				base.Tables.Add(new Company_PolicyDataTable(dataSet.Tables["Company_Policy"]));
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
		DSReportPayslip dSReportPayslip = (DSReportPayslip)base.Clone();
		dSReportPayslip.InitVars();
		dSReportPayslip.SchemaSerializationMode = SchemaSerializationMode;
		return dSReportPayslip;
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
			if (dataSet.Tables["RPPayslip"] != null)
			{
				base.Tables.Add(new RPPayslipDataTable(dataSet.Tables["RPPayslip"]));
			}
			if (dataSet.Tables["RPPayslipDeduction"] != null)
			{
				base.Tables.Add(new RPPayslipDeductionDataTable(dataSet.Tables["RPPayslipDeduction"]));
			}
			if (dataSet.Tables["Employee"] != null)
			{
				base.Tables.Add(new EmployeeDataTable(dataSet.Tables["Employee"]));
			}
			if (dataSet.Tables["Day_Type"] != null)
			{
				base.Tables.Add(new Day_TypeDataTable(dataSet.Tables["Day_Type"]));
			}
			if (dataSet.Tables["Company_Policy"] != null)
			{
				base.Tables.Add(new Company_PolicyDataTable(dataSet.Tables["Company_Policy"]));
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
		tableRPPayslip = (RPPayslipDataTable)base.Tables["RPPayslip"];
		if (initTable && tableRPPayslip != null)
		{
			tableRPPayslip.InitVars();
		}
		tableRPPayslipDeduction = (RPPayslipDeductionDataTable)base.Tables["RPPayslipDeduction"];
		if (initTable && tableRPPayslipDeduction != null)
		{
			tableRPPayslipDeduction.InitVars();
		}
		tableEmployee = (EmployeeDataTable)base.Tables["Employee"];
		if (initTable && tableEmployee != null)
		{
			tableEmployee.InitVars();
		}
		tableDay_Type = (Day_TypeDataTable)base.Tables["Day_Type"];
		if (initTable && tableDay_Type != null)
		{
			tableDay_Type.InitVars();
		}
		tableCompany_Policy = (Company_PolicyDataTable)base.Tables["Company_Policy"];
		if (initTable && tableCompany_Policy != null)
		{
			tableCompany_Policy.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private void InitClass()
	{
		DataSetName = "DSReportPayslip";
		Prefix = "";
		Namespace = "http://tempuri.org/DSReportPayslip.xsd";
		EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableRPPayslip = new RPPayslipDataTable();
		base.Tables.Add(tableRPPayslip);
		tableRPPayslipDeduction = new RPPayslipDeductionDataTable();
		base.Tables.Add(tableRPPayslipDeduction);
		tableEmployee = new EmployeeDataTable();
		base.Tables.Add(tableEmployee);
		tableDay_Type = new Day_TypeDataTable();
		base.Tables.Add(tableDay_Type);
		tableCompany_Policy = new Company_PolicyDataTable();
		base.Tables.Add(tableCompany_Policy);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeRPPayslip()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeRPPayslipDeduction()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeEmployee()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeDay_Type()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeCompany_Policy()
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
		DSReportPayslip dSReportPayslip = new DSReportPayslip();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = dSReportPayslip.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = dSReportPayslip.GetSchemaSerializable();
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
