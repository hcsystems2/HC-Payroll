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
[XmlRoot("DSReportLeave")]
[HelpKeyword("vs.data.DataSet")]
public class DSReportLeave : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void RPLeaveRowChangeEventHandler(object sender, RPLeaveRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void EmployeeRowChangeEventHandler(object sender, EmployeeRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void BenefitRowChangeEventHandler(object sender, BenefitRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void RPLeaveVSRowChangeEventHandler(object sender, RPLeaveVSRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void Employee_LeaveRowChangeEventHandler(object sender, Employee_LeaveRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void Employee_Leave_DetailRowChangeEventHandler(object sender, Employee_Leave_DetailRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class RPLeaveDataTable : TypedTableBase<RPLeaveRow>
	{
		private DataColumn columnperiod_year;

		private DataColumn columnperiod_month;

		private DataColumn columnemployee_code;

		private DataColumn columndate;

		private DataColumn columndetail_code;

		private DataColumn columnleave_with_pay;

		private DataColumn columnleave_without_pay;

		private DataColumn columnleave_amount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn period_yearColumn => columnperiod_year;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn period_monthColumn => columnperiod_month;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn dateColumn => columndate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn detail_codeColumn => columndetail_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn leave_with_payColumn => columnleave_with_pay;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn leave_without_payColumn => columnleave_without_pay;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn leave_amountColumn => columnleave_amount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPLeaveRow this[int index] => (RPLeaveRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event RPLeaveRowChangeEventHandler RPLeaveRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event RPLeaveRowChangeEventHandler RPLeaveRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event RPLeaveRowChangeEventHandler RPLeaveRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event RPLeaveRowChangeEventHandler RPLeaveRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPLeaveDataTable()
		{
			TableName = "RPLeave";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal RPLeaveDataTable(DataTable table)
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
		protected RPLeaveDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddRPLeaveRow(RPLeaveRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPLeaveRow AddRPLeaveRow(long period_year, long period_month, long employee_code, DateTime _date, long detail_code, decimal leave_with_pay, decimal leave_without_pay, decimal leave_amount)
		{
			RPLeaveRow rPLeaveRow = (RPLeaveRow)NewRow();
			object[] itemArray = new object[8] { period_year, period_month, employee_code, _date, detail_code, leave_with_pay, leave_without_pay, leave_amount };
			rPLeaveRow.ItemArray = itemArray;
			Rows.Add(rPLeaveRow);
			return rPLeaveRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPLeaveRow FindBydetail_code_dateemployee_codeperiod_monthperiod_year(long detail_code, DateTime _date, long employee_code, long period_month, long period_year)
		{
			return (RPLeaveRow)Rows.Find(new object[5] { detail_code, _date, employee_code, period_month, period_year });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			RPLeaveDataTable rPLeaveDataTable = (RPLeaveDataTable)base.Clone();
			rPLeaveDataTable.InitVars();
			return rPLeaveDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new RPLeaveDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columnperiod_year = Columns["period_year"];
			columnperiod_month = Columns["period_month"];
			columnemployee_code = Columns["employee_code"];
			columndate = Columns["date"];
			columndetail_code = Columns["detail_code"];
			columnleave_with_pay = Columns["leave_with_pay"];
			columnleave_without_pay = Columns["leave_without_pay"];
			columnleave_amount = Columns["leave_amount"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columnperiod_year = new DataColumn("period_year", typeof(long), null, MappingType.Element);
			Columns.Add(columnperiod_year);
			columnperiod_month = new DataColumn("period_month", typeof(long), null, MappingType.Element);
			Columns.Add(columnperiod_month);
			columnemployee_code = new DataColumn("employee_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columndate = new DataColumn("date", typeof(DateTime), null, MappingType.Element);
			columndate.ExtendedProperties.Add("Generator_ColumnPropNameInTable", "dateColumn");
			columndate.ExtendedProperties.Add("Generator_ColumnVarNameInTable", "columndate");
			columndate.ExtendedProperties.Add("Generator_UserColumnName", "date");
			Columns.Add(columndate);
			columndetail_code = new DataColumn("detail_code", typeof(long), null, MappingType.Element);
			Columns.Add(columndetail_code);
			columnleave_with_pay = new DataColumn("leave_with_pay", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnleave_with_pay);
			columnleave_without_pay = new DataColumn("leave_without_pay", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnleave_without_pay);
			columnleave_amount = new DataColumn("leave_amount", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnleave_amount);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[5] { columndetail_code, columndate, columnemployee_code, columnperiod_month, columnperiod_year }, isPrimaryKey: true));
			columnperiod_year.AllowDBNull = false;
			columnperiod_month.AllowDBNull = false;
			columnemployee_code.AllowDBNull = false;
			columndate.AllowDBNull = false;
			columndetail_code.AllowDBNull = false;
			columnleave_with_pay.Caption = "attendance";
			columnleave_amount.Caption = "absence";
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPLeaveRow NewRPLeaveRow()
		{
			return (RPLeaveRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new RPLeaveRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(RPLeaveRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (RPLeaveRowChanged != null)
			{
				RPLeaveRowChanged?.Invoke(this, new RPLeaveRowChangeEvent((RPLeaveRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (RPLeaveRowChanging != null)
			{
				RPLeaveRowChanging?.Invoke(this, new RPLeaveRowChangeEvent((RPLeaveRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (RPLeaveRowDeleted != null)
			{
				RPLeaveRowDeleted?.Invoke(this, new RPLeaveRowChangeEvent((RPLeaveRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (RPLeaveRowDeleting != null)
			{
				RPLeaveRowDeleting?.Invoke(this, new RPLeaveRowChangeEvent((RPLeaveRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveRPLeaveRow(RPLeaveRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportLeave dSReportLeave = new DSReportLeave();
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
			xmlSchemaAttribute.FixedValue = dSReportLeave.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "RPLeaveDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportLeave.GetSchemaSerializable();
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

		private DataColumn columndepartment_name;

		private DataColumn columncompany_position;

		private DataColumn columnsalary_rate;

		private DataColumn columnannual_leave;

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
		public DataColumn department_nameColumn => columndepartment_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn company_positionColumn => columncompany_position;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn salary_rateColumn => columnsalary_rate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn annual_leaveColumn => columnannual_leave;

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
		public EmployeeRow AddEmployeeRow(long code, string last_name, string first_name, string middle_name, string suffix, string department_name, string company_position, decimal salary_rate, double annual_leave)
		{
			EmployeeRow employeeRow = (EmployeeRow)NewRow();
			object[] itemArray = new object[9] { code, last_name, first_name, middle_name, suffix, department_name, company_position, salary_rate, annual_leave };
			employeeRow.ItemArray = itemArray;
			Rows.Add(employeeRow);
			return employeeRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public EmployeeRow FindBycode(long code)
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
			columndepartment_name = Columns["department_name"];
			columncompany_position = Columns["company_position"];
			columnsalary_rate = Columns["salary_rate"];
			columnannual_leave = Columns["annual_leave"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columncode = new DataColumn("code", typeof(long), null, MappingType.Element);
			Columns.Add(columncode);
			columnlast_name = new DataColumn("last_name", typeof(string), null, MappingType.Element);
			Columns.Add(columnlast_name);
			columnfirst_name = new DataColumn("first_name", typeof(string), null, MappingType.Element);
			Columns.Add(columnfirst_name);
			columnmiddle_name = new DataColumn("middle_name", typeof(string), null, MappingType.Element);
			Columns.Add(columnmiddle_name);
			columnsuffix = new DataColumn("suffix", typeof(string), null, MappingType.Element);
			Columns.Add(columnsuffix);
			columndepartment_name = new DataColumn("department_name", typeof(string), null, MappingType.Element);
			Columns.Add(columndepartment_name);
			columncompany_position = new DataColumn("company_position", typeof(string), null, MappingType.Element);
			Columns.Add(columncompany_position);
			columnsalary_rate = new DataColumn("salary_rate", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnsalary_rate);
			columnannual_leave = new DataColumn("annual_leave", typeof(double), null, MappingType.Element);
			Columns.Add(columnannual_leave);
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
			DSReportLeave dSReportLeave = new DSReportLeave();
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
			xmlSchemaAttribute.FixedValue = dSReportLeave.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "EmployeeDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportLeave.GetSchemaSerializable();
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
	public class BenefitDataTable : TypedTableBase<BenefitRow>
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
		public BenefitRow AddBenefitRow(long code, string name)
		{
			BenefitRow benefitRow = (BenefitRow)NewRow();
			object[] itemArray = new object[2] { code, name };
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
			DSReportLeave dSReportLeave = new DSReportLeave();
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
			xmlSchemaAttribute.FixedValue = dSReportLeave.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "BenefitDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportLeave.GetSchemaSerializable();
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
	public class RPLeaveVSDataTable : TypedTableBase<RPLeaveVSRow>
	{
		private DataColumn columnperiod_year;

		private DataColumn columnemployee_code;

		private DataColumn columnleave_day;

		private DataColumn columndetail_code;

		private DataColumn columnbenefit_name;

		private DataColumn columnleave_with_pay;

		private DataColumn columnleave_without_pay;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn period_yearColumn => columnperiod_year;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn leave_dayColumn => columnleave_day;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn detail_codeColumn => columndetail_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn benefit_nameColumn => columnbenefit_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn leave_with_payColumn => columnleave_with_pay;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn leave_without_payColumn => columnleave_without_pay;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPLeaveVSRow this[int index] => (RPLeaveVSRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event RPLeaveVSRowChangeEventHandler RPLeaveVSRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event RPLeaveVSRowChangeEventHandler RPLeaveVSRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event RPLeaveVSRowChangeEventHandler RPLeaveVSRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event RPLeaveVSRowChangeEventHandler RPLeaveVSRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPLeaveVSDataTable()
		{
			TableName = "RPLeaveVS";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal RPLeaveVSDataTable(DataTable table)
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
		protected RPLeaveVSDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddRPLeaveVSRow(RPLeaveVSRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPLeaveVSRow AddRPLeaveVSRow(long period_year, long employee_code, short leave_day, long detail_code, string benefit_name, decimal leave_with_pay, decimal leave_without_pay)
		{
			RPLeaveVSRow rPLeaveVSRow = (RPLeaveVSRow)NewRow();
			object[] itemArray = new object[7] { period_year, employee_code, leave_day, detail_code, benefit_name, leave_with_pay, leave_without_pay };
			rPLeaveVSRow.ItemArray = itemArray;
			Rows.Add(rPLeaveVSRow);
			return rPLeaveVSRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPLeaveVSRow FindBydetail_codeemployee_codeperiod_year(long detail_code, long employee_code, long period_year)
		{
			return (RPLeaveVSRow)Rows.Find(new object[3] { detail_code, employee_code, period_year });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			RPLeaveVSDataTable rPLeaveVSDataTable = (RPLeaveVSDataTable)base.Clone();
			rPLeaveVSDataTable.InitVars();
			return rPLeaveVSDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new RPLeaveVSDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columnperiod_year = Columns["period_year"];
			columnemployee_code = Columns["employee_code"];
			columnleave_day = Columns["leave_day"];
			columndetail_code = Columns["detail_code"];
			columnbenefit_name = Columns["benefit_name"];
			columnleave_with_pay = Columns["leave_with_pay"];
			columnleave_without_pay = Columns["leave_without_pay"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columnperiod_year = new DataColumn("period_year", typeof(long), null, MappingType.Element);
			Columns.Add(columnperiod_year);
			columnemployee_code = new DataColumn("employee_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columnleave_day = new DataColumn("leave_day", typeof(short), null, MappingType.Element);
			Columns.Add(columnleave_day);
			columndetail_code = new DataColumn("detail_code", typeof(long), null, MappingType.Element);
			Columns.Add(columndetail_code);
			columnbenefit_name = new DataColumn("benefit_name", typeof(string), null, MappingType.Element);
			Columns.Add(columnbenefit_name);
			columnleave_with_pay = new DataColumn("leave_with_pay", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnleave_with_pay);
			columnleave_without_pay = new DataColumn("leave_without_pay", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnleave_without_pay);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[3] { columndetail_code, columnemployee_code, columnperiod_year }, isPrimaryKey: true));
			columnperiod_year.AllowDBNull = false;
			columnemployee_code.AllowDBNull = false;
			columndetail_code.AllowDBNull = false;
			columnleave_with_pay.Caption = "attendance";
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPLeaveVSRow NewRPLeaveVSRow()
		{
			return (RPLeaveVSRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new RPLeaveVSRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(RPLeaveVSRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (RPLeaveVSRowChanged != null)
			{
				RPLeaveVSRowChanged?.Invoke(this, new RPLeaveVSRowChangeEvent((RPLeaveVSRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (RPLeaveVSRowChanging != null)
			{
				RPLeaveVSRowChanging?.Invoke(this, new RPLeaveVSRowChangeEvent((RPLeaveVSRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (RPLeaveVSRowDeleted != null)
			{
				RPLeaveVSRowDeleted?.Invoke(this, new RPLeaveVSRowChangeEvent((RPLeaveVSRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (RPLeaveVSRowDeleting != null)
			{
				RPLeaveVSRowDeleting?.Invoke(this, new RPLeaveVSRowChangeEvent((RPLeaveVSRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveRPLeaveVSRow(RPLeaveVSRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportLeave dSReportLeave = new DSReportLeave();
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
			xmlSchemaAttribute.FixedValue = dSReportLeave.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "RPLeaveVSDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportLeave.GetSchemaSerializable();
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
	public class Employee_LeaveDataTable : TypedTableBase<Employee_LeaveRow>
	{
		private DataColumn columncode;

		private DataColumn columnlast_name;

		private DataColumn columnfirst_name;

		private DataColumn columnmiddle_name;

		private DataColumn columnsuffix;

		private DataColumn columndepartment_name;

		private DataColumn columncompany_position;

		private DataColumn columnsalary_rate;

		private DataColumn columndate;

		private DataColumn columnleave_day;

		private DataColumn columnsalary_type;

		private DataColumn columneemr;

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
		public DataColumn department_nameColumn => columndepartment_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn company_positionColumn => columncompany_position;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn salary_rateColumn => columnsalary_rate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn dateColumn => columndate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn leave_dayColumn => columnleave_day;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn salary_typeColumn => columnsalary_type;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn eemrColumn => columneemr;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_LeaveRow this[int index] => (Employee_LeaveRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_LeaveRowChangeEventHandler Employee_LeaveRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_LeaveRowChangeEventHandler Employee_LeaveRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_LeaveRowChangeEventHandler Employee_LeaveRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_LeaveRowChangeEventHandler Employee_LeaveRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_LeaveDataTable()
		{
			TableName = "Employee_Leave";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_LeaveDataTable(DataTable table)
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
		protected Employee_LeaveDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddEmployee_LeaveRow(Employee_LeaveRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_LeaveRow AddEmployee_LeaveRow(long code, string last_name, string first_name, string middle_name, string suffix, string department_name, string company_position, decimal salary_rate, DateTime _date, short leave_day, string salary_type, decimal eemr)
		{
			Employee_LeaveRow employee_LeaveRow = (Employee_LeaveRow)NewRow();
			object[] itemArray = new object[12]
			{
				code, last_name, first_name, middle_name, suffix, department_name, company_position, salary_rate, _date, leave_day,
				salary_type, eemr
			};
			employee_LeaveRow.ItemArray = itemArray;
			Rows.Add(employee_LeaveRow);
			return employee_LeaveRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_LeaveRow FindBycode(long code)
		{
			return (Employee_LeaveRow)Rows.Find(new object[1] { code });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			Employee_LeaveDataTable employee_LeaveDataTable = (Employee_LeaveDataTable)base.Clone();
			employee_LeaveDataTable.InitVars();
			return employee_LeaveDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new Employee_LeaveDataTable();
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
			columndepartment_name = Columns["department_name"];
			columncompany_position = Columns["company_position"];
			columnsalary_rate = Columns["salary_rate"];
			columndate = Columns["date"];
			columnleave_day = Columns["leave_day"];
			columnsalary_type = Columns["salary_type"];
			columneemr = Columns["eemr"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columncode = new DataColumn("code", typeof(long), null, MappingType.Element);
			Columns.Add(columncode);
			columnlast_name = new DataColumn("last_name", typeof(string), null, MappingType.Element);
			Columns.Add(columnlast_name);
			columnfirst_name = new DataColumn("first_name", typeof(string), null, MappingType.Element);
			Columns.Add(columnfirst_name);
			columnmiddle_name = new DataColumn("middle_name", typeof(string), null, MappingType.Element);
			Columns.Add(columnmiddle_name);
			columnsuffix = new DataColumn("suffix", typeof(string), null, MappingType.Element);
			Columns.Add(columnsuffix);
			columndepartment_name = new DataColumn("department_name", typeof(string), null, MappingType.Element);
			Columns.Add(columndepartment_name);
			columncompany_position = new DataColumn("company_position", typeof(string), null, MappingType.Element);
			Columns.Add(columncompany_position);
			columnsalary_rate = new DataColumn("salary_rate", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnsalary_rate);
			columndate = new DataColumn("date", typeof(DateTime), null, MappingType.Element);
			columndate.ExtendedProperties.Add("Generator_ColumnPropNameInTable", "dateColumn");
			columndate.ExtendedProperties.Add("Generator_ColumnVarNameInTable", "columndate");
			columndate.ExtendedProperties.Add("Generator_UserColumnName", "date");
			Columns.Add(columndate);
			columnleave_day = new DataColumn("leave_day", typeof(short), null, MappingType.Element);
			Columns.Add(columnleave_day);
			columnsalary_type = new DataColumn("salary_type", typeof(string), null, MappingType.Element);
			Columns.Add(columnsalary_type);
			columneemr = new DataColumn("eemr", typeof(decimal), null, MappingType.Element);
			Columns.Add(columneemr);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columncode }, isPrimaryKey: true));
			columncode.AllowDBNull = false;
			columncode.Unique = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_LeaveRow NewEmployee_LeaveRow()
		{
			return (Employee_LeaveRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new Employee_LeaveRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(Employee_LeaveRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (Employee_LeaveRowChanged != null)
			{
				Employee_LeaveRowChanged?.Invoke(this, new Employee_LeaveRowChangeEvent((Employee_LeaveRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (Employee_LeaveRowChanging != null)
			{
				Employee_LeaveRowChanging?.Invoke(this, new Employee_LeaveRowChangeEvent((Employee_LeaveRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (Employee_LeaveRowDeleted != null)
			{
				Employee_LeaveRowDeleted?.Invoke(this, new Employee_LeaveRowChangeEvent((Employee_LeaveRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (Employee_LeaveRowDeleting != null)
			{
				Employee_LeaveRowDeleting?.Invoke(this, new Employee_LeaveRowChangeEvent((Employee_LeaveRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveEmployee_LeaveRow(Employee_LeaveRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportLeave dSReportLeave = new DSReportLeave();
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
			xmlSchemaAttribute.FixedValue = dSReportLeave.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "Employee_LeaveDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportLeave.GetSchemaSerializable();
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
	public class Employee_Leave_DetailDataTable : TypedTableBase<Employee_Leave_DetailRow>
	{
		private DataColumn columnperiod_year;

		private DataColumn columnemployee_code;

		private DataColumn columnbenefit_code;

		private DataColumn columnbenefit_name;

		private DataColumn columnleave_with_pay;

		private DataColumn columnleave_without_pay;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn period_yearColumn => columnperiod_year;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn benefit_codeColumn => columnbenefit_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn benefit_nameColumn => columnbenefit_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn leave_with_payColumn => columnleave_with_pay;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn leave_without_payColumn => columnleave_without_pay;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Leave_DetailRow this[int index] => (Employee_Leave_DetailRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Leave_DetailRowChangeEventHandler Employee_Leave_DetailRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Leave_DetailRowChangeEventHandler Employee_Leave_DetailRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Leave_DetailRowChangeEventHandler Employee_Leave_DetailRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_Leave_DetailRowChangeEventHandler Employee_Leave_DetailRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Leave_DetailDataTable()
		{
			TableName = "Employee_Leave_Detail";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_Leave_DetailDataTable(DataTable table)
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
		protected Employee_Leave_DetailDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddEmployee_Leave_DetailRow(Employee_Leave_DetailRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Leave_DetailRow AddEmployee_Leave_DetailRow(long period_year, long employee_code, short benefit_code, string benefit_name, decimal leave_with_pay, decimal leave_without_pay)
		{
			Employee_Leave_DetailRow employee_Leave_DetailRow = (Employee_Leave_DetailRow)NewRow();
			object[] itemArray = new object[6] { period_year, employee_code, benefit_code, benefit_name, leave_with_pay, leave_without_pay };
			employee_Leave_DetailRow.ItemArray = itemArray;
			Rows.Add(employee_Leave_DetailRow);
			return employee_Leave_DetailRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Leave_DetailRow FindByemployee_codeperiod_year(long employee_code, long period_year)
		{
			return (Employee_Leave_DetailRow)Rows.Find(new object[2] { employee_code, period_year });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			Employee_Leave_DetailDataTable employee_Leave_DetailDataTable = (Employee_Leave_DetailDataTable)base.Clone();
			employee_Leave_DetailDataTable.InitVars();
			return employee_Leave_DetailDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new Employee_Leave_DetailDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columnperiod_year = Columns["period_year"];
			columnemployee_code = Columns["employee_code"];
			columnbenefit_code = Columns["benefit_code"];
			columnbenefit_name = Columns["benefit_name"];
			columnleave_with_pay = Columns["leave_with_pay"];
			columnleave_without_pay = Columns["leave_without_pay"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columnperiod_year = new DataColumn("period_year", typeof(long), null, MappingType.Element);
			Columns.Add(columnperiod_year);
			columnemployee_code = new DataColumn("employee_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columnbenefit_code = new DataColumn("benefit_code", typeof(short), null, MappingType.Element);
			Columns.Add(columnbenefit_code);
			columnbenefit_name = new DataColumn("benefit_name", typeof(string), null, MappingType.Element);
			Columns.Add(columnbenefit_name);
			columnleave_with_pay = new DataColumn("leave_with_pay", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnleave_with_pay);
			columnleave_without_pay = new DataColumn("leave_without_pay", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnleave_without_pay);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[2] { columnemployee_code, columnperiod_year }, isPrimaryKey: true));
			columnperiod_year.AllowDBNull = false;
			columnemployee_code.AllowDBNull = false;
			columnleave_with_pay.Caption = "attendance";
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Leave_DetailRow NewEmployee_Leave_DetailRow()
		{
			return (Employee_Leave_DetailRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new Employee_Leave_DetailRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(Employee_Leave_DetailRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (Employee_Leave_DetailRowChanged != null)
			{
				Employee_Leave_DetailRowChanged?.Invoke(this, new Employee_Leave_DetailRowChangeEvent((Employee_Leave_DetailRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (Employee_Leave_DetailRowChanging != null)
			{
				Employee_Leave_DetailRowChanging?.Invoke(this, new Employee_Leave_DetailRowChangeEvent((Employee_Leave_DetailRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (Employee_Leave_DetailRowDeleted != null)
			{
				Employee_Leave_DetailRowDeleted?.Invoke(this, new Employee_Leave_DetailRowChangeEvent((Employee_Leave_DetailRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (Employee_Leave_DetailRowDeleting != null)
			{
				Employee_Leave_DetailRowDeleting?.Invoke(this, new Employee_Leave_DetailRowChangeEvent((Employee_Leave_DetailRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveEmployee_Leave_DetailRow(Employee_Leave_DetailRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportLeave dSReportLeave = new DSReportLeave();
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
			xmlSchemaAttribute.FixedValue = dSReportLeave.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "Employee_Leave_DetailDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportLeave.GetSchemaSerializable();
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

	public class RPLeaveRow : DataRow
	{
		private RPLeaveDataTable tableRPLeave;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long period_year
		{
			get
			{
				return Conversions.ToLong(base[tableRPLeave.period_yearColumn]);
			}
			set
			{
				base[tableRPLeave.period_yearColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long period_month
		{
			get
			{
				return Conversions.ToLong(base[tableRPLeave.period_monthColumn]);
			}
			set
			{
				base[tableRPLeave.period_monthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long employee_code
		{
			get
			{
				return Conversions.ToLong(base[tableRPLeave.employee_codeColumn]);
			}
			set
			{
				base[tableRPLeave.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DateTime _date
		{
			get
			{
				return Conversions.ToDate(base[tableRPLeave.dateColumn]);
			}
			set
			{
				base[tableRPLeave.dateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long detail_code
		{
			get
			{
				return Conversions.ToLong(base[tableRPLeave.detail_codeColumn]);
			}
			set
			{
				base[tableRPLeave.detail_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal leave_with_pay
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPLeave.leave_with_payColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'leave_with_pay' in table 'RPLeave' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPLeave.leave_with_payColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal leave_without_pay
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPLeave.leave_without_payColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'leave_without_pay' in table 'RPLeave' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPLeave.leave_without_payColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal leave_amount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPLeave.leave_amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'leave_amount' in table 'RPLeave' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPLeave.leave_amountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal RPLeaveRow(DataRowBuilder rb)
			: base(rb)
		{
			tableRPLeave = (RPLeaveDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isleave_with_payNull()
		{
			return IsNull(tableRPLeave.leave_with_payColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setleave_with_payNull()
		{
			base[tableRPLeave.leave_with_payColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isleave_without_payNull()
		{
			return IsNull(tableRPLeave.leave_without_payColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setleave_without_payNull()
		{
			base[tableRPLeave.leave_without_payColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isleave_amountNull()
		{
			return IsNull(tableRPLeave.leave_amountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setleave_amountNull()
		{
			base[tableRPLeave.leave_amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class EmployeeRow : DataRow
	{
		private EmployeeDataTable tableEmployee;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long code
		{
			get
			{
				return Conversions.ToLong(base[tableEmployee.codeColumn]);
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
		public string department_name
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee.department_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'department_name' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.department_nameColumn] = value;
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
					return Conversions.ToString(base[tableEmployee.company_positionColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'company_position' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.company_positionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal salary_rate
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableEmployee.salary_rateColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'salary_rate' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.salary_rateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public double annual_leave
		{
			get
			{
				try
				{
					return Conversions.ToDouble(base[tableEmployee.annual_leaveColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'annual_leave' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.annual_leaveColumn] = value;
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
		public bool Isdepartment_nameNull()
		{
			return IsNull(tableEmployee.department_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setdepartment_nameNull()
		{
			base[tableEmployee.department_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Iscompany_positionNull()
		{
			return IsNull(tableEmployee.company_positionColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setcompany_positionNull()
		{
			base[tableEmployee.company_positionColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Issalary_rateNull()
		{
			return IsNull(tableEmployee.salary_rateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setsalary_rateNull()
		{
			base[tableEmployee.salary_rateColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isannual_leaveNull()
		{
			return IsNull(tableEmployee.annual_leaveColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setannual_leaveNull()
		{
			base[tableEmployee.annual_leaveColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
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
	}

	public class RPLeaveVSRow : DataRow
	{
		private RPLeaveVSDataTable tableRPLeaveVS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long period_year
		{
			get
			{
				return Conversions.ToLong(base[tableRPLeaveVS.period_yearColumn]);
			}
			set
			{
				base[tableRPLeaveVS.period_yearColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long employee_code
		{
			get
			{
				return Conversions.ToLong(base[tableRPLeaveVS.employee_codeColumn]);
			}
			set
			{
				base[tableRPLeaveVS.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public short leave_day
		{
			get
			{
				try
				{
					return Conversions.ToShort(base[tableRPLeaveVS.leave_dayColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'leave_day' in table 'RPLeaveVS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPLeaveVS.leave_dayColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long detail_code
		{
			get
			{
				return Conversions.ToLong(base[tableRPLeaveVS.detail_codeColumn]);
			}
			set
			{
				base[tableRPLeaveVS.detail_codeColumn] = value;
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
					return Conversions.ToString(base[tableRPLeaveVS.benefit_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'benefit_name' in table 'RPLeaveVS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPLeaveVS.benefit_nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal leave_with_pay
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPLeaveVS.leave_with_payColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'leave_with_pay' in table 'RPLeaveVS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPLeaveVS.leave_with_payColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal leave_without_pay
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPLeaveVS.leave_without_payColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'leave_without_pay' in table 'RPLeaveVS' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPLeaveVS.leave_without_payColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal RPLeaveVSRow(DataRowBuilder rb)
			: base(rb)
		{
			tableRPLeaveVS = (RPLeaveVSDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isleave_dayNull()
		{
			return IsNull(tableRPLeaveVS.leave_dayColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setleave_dayNull()
		{
			base[tableRPLeaveVS.leave_dayColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isbenefit_nameNull()
		{
			return IsNull(tableRPLeaveVS.benefit_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setbenefit_nameNull()
		{
			base[tableRPLeaveVS.benefit_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isleave_with_payNull()
		{
			return IsNull(tableRPLeaveVS.leave_with_payColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setleave_with_payNull()
		{
			base[tableRPLeaveVS.leave_with_payColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isleave_without_payNull()
		{
			return IsNull(tableRPLeaveVS.leave_without_payColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setleave_without_payNull()
		{
			base[tableRPLeaveVS.leave_without_payColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class Employee_LeaveRow : DataRow
	{
		private Employee_LeaveDataTable tableEmployee_Leave;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long code
		{
			get
			{
				return Conversions.ToLong(base[tableEmployee_Leave.codeColumn]);
			}
			set
			{
				base[tableEmployee_Leave.codeColumn] = value;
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
					return Conversions.ToString(base[tableEmployee_Leave.last_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'last_name' in table 'Employee_Leave' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Leave.last_nameColumn] = value;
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
					return Conversions.ToString(base[tableEmployee_Leave.first_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'first_name' in table 'Employee_Leave' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Leave.first_nameColumn] = value;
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
					return Conversions.ToString(base[tableEmployee_Leave.middle_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'middle_name' in table 'Employee_Leave' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Leave.middle_nameColumn] = value;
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
					return Conversions.ToString(base[tableEmployee_Leave.suffixColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'suffix' in table 'Employee_Leave' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Leave.suffixColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string department_name
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Leave.department_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'department_name' in table 'Employee_Leave' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Leave.department_nameColumn] = value;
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
					return Conversions.ToString(base[tableEmployee_Leave.company_positionColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'company_position' in table 'Employee_Leave' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Leave.company_positionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal salary_rate
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableEmployee_Leave.salary_rateColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'salary_rate' in table 'Employee_Leave' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Leave.salary_rateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DateTime _date
		{
			get
			{
				try
				{
					return Conversions.ToDate(base[tableEmployee_Leave.dateColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'date' in table 'Employee_Leave' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Leave.dateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public short leave_day
		{
			get
			{
				try
				{
					return Conversions.ToShort(base[tableEmployee_Leave.leave_dayColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'leave_day' in table 'Employee_Leave' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Leave.leave_dayColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string salary_type
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee_Leave.salary_typeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'salary_type' in table 'Employee_Leave' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Leave.salary_typeColumn] = value;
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
					return Conversions.ToDecimal(base[tableEmployee_Leave.eemrColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'eemr' in table 'Employee_Leave' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Leave.eemrColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_LeaveRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEmployee_Leave = (Employee_LeaveDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Islast_nameNull()
		{
			return IsNull(tableEmployee_Leave.last_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setlast_nameNull()
		{
			base[tableEmployee_Leave.last_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isfirst_nameNull()
		{
			return IsNull(tableEmployee_Leave.first_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setfirst_nameNull()
		{
			base[tableEmployee_Leave.first_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Ismiddle_nameNull()
		{
			return IsNull(tableEmployee_Leave.middle_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setmiddle_nameNull()
		{
			base[tableEmployee_Leave.middle_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IssuffixNull()
		{
			return IsNull(tableEmployee_Leave.suffixColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetsuffixNull()
		{
			base[tableEmployee_Leave.suffixColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isdepartment_nameNull()
		{
			return IsNull(tableEmployee_Leave.department_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setdepartment_nameNull()
		{
			base[tableEmployee_Leave.department_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Iscompany_positionNull()
		{
			return IsNull(tableEmployee_Leave.company_positionColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setcompany_positionNull()
		{
			base[tableEmployee_Leave.company_positionColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Issalary_rateNull()
		{
			return IsNull(tableEmployee_Leave.salary_rateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setsalary_rateNull()
		{
			base[tableEmployee_Leave.salary_rateColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Is_dateNull()
		{
			return IsNull(tableEmployee_Leave.dateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Set_dateNull()
		{
			base[tableEmployee_Leave.dateColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isleave_dayNull()
		{
			return IsNull(tableEmployee_Leave.leave_dayColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setleave_dayNull()
		{
			base[tableEmployee_Leave.leave_dayColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Issalary_typeNull()
		{
			return IsNull(tableEmployee_Leave.salary_typeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setsalary_typeNull()
		{
			base[tableEmployee_Leave.salary_typeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IseemrNull()
		{
			return IsNull(tableEmployee_Leave.eemrColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SeteemrNull()
		{
			base[tableEmployee_Leave.eemrColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class Employee_Leave_DetailRow : DataRow
	{
		private Employee_Leave_DetailDataTable tableEmployee_Leave_Detail;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long period_year
		{
			get
			{
				return Conversions.ToLong(base[tableEmployee_Leave_Detail.period_yearColumn]);
			}
			set
			{
				base[tableEmployee_Leave_Detail.period_yearColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long employee_code
		{
			get
			{
				return Conversions.ToLong(base[tableEmployee_Leave_Detail.employee_codeColumn]);
			}
			set
			{
				base[tableEmployee_Leave_Detail.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public short benefit_code
		{
			get
			{
				try
				{
					return Conversions.ToShort(base[tableEmployee_Leave_Detail.benefit_codeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'benefit_code' in table 'Employee_Leave_Detail' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Leave_Detail.benefit_codeColumn] = value;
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
					return Conversions.ToString(base[tableEmployee_Leave_Detail.benefit_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'benefit_name' in table 'Employee_Leave_Detail' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Leave_Detail.benefit_nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal leave_with_pay
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableEmployee_Leave_Detail.leave_with_payColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'leave_with_pay' in table 'Employee_Leave_Detail' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Leave_Detail.leave_with_payColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal leave_without_pay
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableEmployee_Leave_Detail.leave_without_payColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'leave_without_pay' in table 'Employee_Leave_Detail' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Leave_Detail.leave_without_payColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_Leave_DetailRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEmployee_Leave_Detail = (Employee_Leave_DetailDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isbenefit_codeNull()
		{
			return IsNull(tableEmployee_Leave_Detail.benefit_codeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setbenefit_codeNull()
		{
			base[tableEmployee_Leave_Detail.benefit_codeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isbenefit_nameNull()
		{
			return IsNull(tableEmployee_Leave_Detail.benefit_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setbenefit_nameNull()
		{
			base[tableEmployee_Leave_Detail.benefit_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isleave_with_payNull()
		{
			return IsNull(tableEmployee_Leave_Detail.leave_with_payColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setleave_with_payNull()
		{
			base[tableEmployee_Leave_Detail.leave_with_payColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isleave_without_payNull()
		{
			return IsNull(tableEmployee_Leave_Detail.leave_without_payColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setleave_without_payNull()
		{
			base[tableEmployee_Leave_Detail.leave_without_payColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class RPLeaveRowChangeEvent : EventArgs
	{
		private RPLeaveRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPLeaveRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPLeaveRowChangeEvent(RPLeaveRow row, DataRowAction action)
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
	public class RPLeaveVSRowChangeEvent : EventArgs
	{
		private RPLeaveVSRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPLeaveVSRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPLeaveVSRowChangeEvent(RPLeaveVSRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class Employee_LeaveRowChangeEvent : EventArgs
	{
		private Employee_LeaveRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_LeaveRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_LeaveRowChangeEvent(Employee_LeaveRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class Employee_Leave_DetailRowChangeEvent : EventArgs
	{
		private Employee_Leave_DetailRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Leave_DetailRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_Leave_DetailRowChangeEvent(Employee_Leave_DetailRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private RPLeaveDataTable tableRPLeave;

	private EmployeeDataTable tableEmployee;

	private BenefitDataTable tableBenefit;

	private RPLeaveVSDataTable tableRPLeaveVS;

	private Employee_LeaveDataTable tableEmployee_Leave;

	private Employee_Leave_DetailDataTable tableEmployee_Leave_Detail;

	private SchemaSerializationMode _schemaSerializationMode;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public RPLeaveDataTable RPLeave => tableRPLeave;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public EmployeeDataTable Employee => tableEmployee;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public BenefitDataTable Benefit => tableBenefit;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public RPLeaveVSDataTable RPLeaveVS => tableRPLeaveVS;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public Employee_LeaveDataTable Employee_Leave => tableEmployee_Leave;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public Employee_Leave_DetailDataTable Employee_Leave_Detail => tableEmployee_Leave_Detail;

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
	public DSReportLeave()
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
	protected DSReportLeave(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["RPLeave"] != null)
			{
				base.Tables.Add(new RPLeaveDataTable(dataSet.Tables["RPLeave"]));
			}
			if (dataSet.Tables["Employee"] != null)
			{
				base.Tables.Add(new EmployeeDataTable(dataSet.Tables["Employee"]));
			}
			if (dataSet.Tables["Benefit"] != null)
			{
				base.Tables.Add(new BenefitDataTable(dataSet.Tables["Benefit"]));
			}
			if (dataSet.Tables["RPLeaveVS"] != null)
			{
				base.Tables.Add(new RPLeaveVSDataTable(dataSet.Tables["RPLeaveVS"]));
			}
			if (dataSet.Tables["Employee_Leave"] != null)
			{
				base.Tables.Add(new Employee_LeaveDataTable(dataSet.Tables["Employee_Leave"]));
			}
			if (dataSet.Tables["Employee_Leave_Detail"] != null)
			{
				base.Tables.Add(new Employee_Leave_DetailDataTable(dataSet.Tables["Employee_Leave_Detail"]));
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
		DSReportLeave dSReportLeave = (DSReportLeave)base.Clone();
		dSReportLeave.InitVars();
		dSReportLeave.SchemaSerializationMode = SchemaSerializationMode;
		return dSReportLeave;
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
			if (dataSet.Tables["RPLeave"] != null)
			{
				base.Tables.Add(new RPLeaveDataTable(dataSet.Tables["RPLeave"]));
			}
			if (dataSet.Tables["Employee"] != null)
			{
				base.Tables.Add(new EmployeeDataTable(dataSet.Tables["Employee"]));
			}
			if (dataSet.Tables["Benefit"] != null)
			{
				base.Tables.Add(new BenefitDataTable(dataSet.Tables["Benefit"]));
			}
			if (dataSet.Tables["RPLeaveVS"] != null)
			{
				base.Tables.Add(new RPLeaveVSDataTable(dataSet.Tables["RPLeaveVS"]));
			}
			if (dataSet.Tables["Employee_Leave"] != null)
			{
				base.Tables.Add(new Employee_LeaveDataTable(dataSet.Tables["Employee_Leave"]));
			}
			if (dataSet.Tables["Employee_Leave_Detail"] != null)
			{
				base.Tables.Add(new Employee_Leave_DetailDataTable(dataSet.Tables["Employee_Leave_Detail"]));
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
		tableRPLeave = (RPLeaveDataTable)base.Tables["RPLeave"];
		if (initTable && tableRPLeave != null)
		{
			tableRPLeave.InitVars();
		}
		tableEmployee = (EmployeeDataTable)base.Tables["Employee"];
		if (initTable && tableEmployee != null)
		{
			tableEmployee.InitVars();
		}
		tableBenefit = (BenefitDataTable)base.Tables["Benefit"];
		if (initTable && tableBenefit != null)
		{
			tableBenefit.InitVars();
		}
		tableRPLeaveVS = (RPLeaveVSDataTable)base.Tables["RPLeaveVS"];
		if (initTable && tableRPLeaveVS != null)
		{
			tableRPLeaveVS.InitVars();
		}
		tableEmployee_Leave = (Employee_LeaveDataTable)base.Tables["Employee_Leave"];
		if (initTable && tableEmployee_Leave != null)
		{
			tableEmployee_Leave.InitVars();
		}
		tableEmployee_Leave_Detail = (Employee_Leave_DetailDataTable)base.Tables["Employee_Leave_Detail"];
		if (initTable && tableEmployee_Leave_Detail != null)
		{
			tableEmployee_Leave_Detail.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private void InitClass()
	{
		DataSetName = "DSReportLeave";
		Prefix = "";
		Namespace = "http://tempuri.org/DSReportLeave.xsd";
		EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableRPLeave = new RPLeaveDataTable();
		base.Tables.Add(tableRPLeave);
		tableEmployee = new EmployeeDataTable();
		base.Tables.Add(tableEmployee);
		tableBenefit = new BenefitDataTable();
		base.Tables.Add(tableBenefit);
		tableRPLeaveVS = new RPLeaveVSDataTable();
		base.Tables.Add(tableRPLeaveVS);
		tableEmployee_Leave = new Employee_LeaveDataTable();
		base.Tables.Add(tableEmployee_Leave);
		tableEmployee_Leave_Detail = new Employee_Leave_DetailDataTable();
		base.Tables.Add(tableEmployee_Leave_Detail);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeRPLeave()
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
	private bool ShouldSerializeBenefit()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeRPLeaveVS()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeEmployee_Leave()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeEmployee_Leave_Detail()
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
		DSReportLeave dSReportLeave = new DSReportLeave();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = dSReportLeave.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = dSReportLeave.GetSchemaSerializable();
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
