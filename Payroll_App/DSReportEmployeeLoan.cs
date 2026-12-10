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
[XmlRoot("DSReportEmployeeLoan")]
[HelpKeyword("vs.data.DataSet")]
public class DSReportEmployeeLoan : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void EmployeeRowChangeEventHandler(object sender, EmployeeRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void LoanRowChangeEventHandler(object sender, LoanRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void Employee_OutstandingRowChangeEventHandler(object sender, Employee_OutstandingRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void Payroll_LoanRowChangeEventHandler(object sender, Payroll_LoanRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class EmployeeDataTable : TypedTableBase<EmployeeRow>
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
		public EmployeeRow AddEmployeeRow(long code, string company_id, string last_name, string first_name, string middle_name, string suffix, string gender, DateTime birthdate, string civil_status, string _alias, string phone, string email, string province, string city, string street, string emergency_name, string emergency_relation, string emergency_phone, string emergency_address, string tin, string sss, string philhealth, string pagibig, string unifed, string driver, string picture_path)
		{
			EmployeeRow employeeRow = (EmployeeRow)NewRow();
			object[] itemArray = new object[26]
			{
				code, company_id, last_name, first_name, middle_name, suffix, gender, birthdate, civil_status, _alias,
				phone, email, province, city, street, emergency_name, emergency_relation, emergency_phone, emergency_address, tin,
				sss, philhealth, pagibig, unifed, driver, picture_path
			};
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
			DSReportEmployeeLoan dSReportEmployeeLoan = new DSReportEmployeeLoan();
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
			xmlSchemaAttribute.FixedValue = dSReportEmployeeLoan.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "EmployeeDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportEmployeeLoan.GetSchemaSerializable();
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
	public class LoanDataTable : TypedTableBase<LoanRow>
	{
		private DataColumn columnloan_type;

		private DataColumn columnform_no;

		private DataColumn columnentry_date;

		private DataColumn columnemployee_code;

		private DataColumn columndate_granted;

		private DataColumn columnremark;

		private DataColumn columntype;

		private DataColumn columnreference_no;

		private DataColumn columnstart_deduction;

		private DataColumn columnamount_loan;

		private DataColumn columnprior_deduction;

		private DataColumn columninterest;

		private DataColumn columnamortization;

		private DataColumn columnamount_paid;

		private DataColumn columnstatus;

		private DataColumn columnamount_no_payslip;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn loan_typeColumn => columnloan_type;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn form_noColumn => columnform_no;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn entry_dateColumn => columnentry_date;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn date_grantedColumn => columndate_granted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn remarkColumn => columnremark;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn typeColumn => columntype;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn reference_noColumn => columnreference_no;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn start_deductionColumn => columnstart_deduction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn amount_loanColumn => columnamount_loan;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn prior_deductionColumn => columnprior_deduction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn interestColumn => columninterest;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn amortizationColumn => columnamortization;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn amount_paidColumn => columnamount_paid;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn statusColumn => columnstatus;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn amount_no_payslipColumn => columnamount_no_payslip;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public LoanRow this[int index] => (LoanRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event LoanRowChangeEventHandler LoanRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event LoanRowChangeEventHandler LoanRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event LoanRowChangeEventHandler LoanRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event LoanRowChangeEventHandler LoanRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public LoanDataTable()
		{
			TableName = "Loan";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal LoanDataTable(DataTable table)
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
		protected LoanDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddLoanRow(LoanRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public LoanRow AddLoanRow(string loan_type, long form_no, DateTime entry_date, long employee_code, DateTime date_granted, string remark, string type, string reference_no, DateTime start_deduction, decimal amount_loan, decimal prior_deduction, decimal interest, decimal amortization, decimal amount_paid, short status, decimal amount_no_payslip)
		{
			LoanRow loanRow = (LoanRow)NewRow();
			object[] itemArray = new object[16]
			{
				loan_type, form_no, entry_date, employee_code, date_granted, remark, type, reference_no, start_deduction, amount_loan,
				prior_deduction, interest, amortization, amount_paid, status, amount_no_payslip
			};
			loanRow.ItemArray = itemArray;
			Rows.Add(loanRow);
			return loanRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public LoanRow FindByloan_typeform_no(string loan_type, long form_no)
		{
			return (LoanRow)Rows.Find(new object[2] { loan_type, form_no });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			LoanDataTable loanDataTable = (LoanDataTable)base.Clone();
			loanDataTable.InitVars();
			return loanDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new LoanDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columnloan_type = Columns["loan_type"];
			columnform_no = Columns["form_no"];
			columnentry_date = Columns["entry_date"];
			columnemployee_code = Columns["employee_code"];
			columndate_granted = Columns["date_granted"];
			columnremark = Columns["remark"];
			columntype = Columns["type"];
			columnreference_no = Columns["reference_no"];
			columnstart_deduction = Columns["start_deduction"];
			columnamount_loan = Columns["amount_loan"];
			columnprior_deduction = Columns["prior_deduction"];
			columninterest = Columns["interest"];
			columnamortization = Columns["amortization"];
			columnamount_paid = Columns["amount_paid"];
			columnstatus = Columns["status"];
			columnamount_no_payslip = Columns["amount_no_payslip"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columnloan_type = new DataColumn("loan_type", typeof(string), null, MappingType.Element);
			Columns.Add(columnloan_type);
			columnform_no = new DataColumn("form_no", typeof(long), null, MappingType.Element);
			Columns.Add(columnform_no);
			columnentry_date = new DataColumn("entry_date", typeof(DateTime), null, MappingType.Element);
			Columns.Add(columnentry_date);
			columnemployee_code = new DataColumn("employee_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columndate_granted = new DataColumn("date_granted", typeof(DateTime), null, MappingType.Element);
			Columns.Add(columndate_granted);
			columnremark = new DataColumn("remark", typeof(string), null, MappingType.Element);
			Columns.Add(columnremark);
			columntype = new DataColumn("type", typeof(string), null, MappingType.Element);
			Columns.Add(columntype);
			columnreference_no = new DataColumn("reference_no", typeof(string), null, MappingType.Element);
			Columns.Add(columnreference_no);
			columnstart_deduction = new DataColumn("start_deduction", typeof(DateTime), null, MappingType.Element);
			Columns.Add(columnstart_deduction);
			columnamount_loan = new DataColumn("amount_loan", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnamount_loan);
			columnprior_deduction = new DataColumn("prior_deduction", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnprior_deduction);
			columninterest = new DataColumn("interest", typeof(decimal), null, MappingType.Element);
			Columns.Add(columninterest);
			columnamortization = new DataColumn("amortization", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnamortization);
			columnamount_paid = new DataColumn("amount_paid", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnamount_paid);
			columnstatus = new DataColumn("status", typeof(short), null, MappingType.Element);
			Columns.Add(columnstatus);
			columnamount_no_payslip = new DataColumn("amount_no_payslip", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnamount_no_payslip);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[2] { columnloan_type, columnform_no }, isPrimaryKey: true));
			columnloan_type.AllowDBNull = false;
			columnform_no.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public LoanRow NewLoanRow()
		{
			return (LoanRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new LoanRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(LoanRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (LoanRowChanged != null)
			{
				LoanRowChanged?.Invoke(this, new LoanRowChangeEvent((LoanRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (LoanRowChanging != null)
			{
				LoanRowChanging?.Invoke(this, new LoanRowChangeEvent((LoanRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (LoanRowDeleted != null)
			{
				LoanRowDeleted?.Invoke(this, new LoanRowChangeEvent((LoanRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (LoanRowDeleting != null)
			{
				LoanRowDeleting?.Invoke(this, new LoanRowChangeEvent((LoanRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveLoanRow(LoanRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportEmployeeLoan dSReportEmployeeLoan = new DSReportEmployeeLoan();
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
			xmlSchemaAttribute.FixedValue = dSReportEmployeeLoan.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "LoanDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportEmployeeLoan.GetSchemaSerializable();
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
	public class Employee_OutstandingDataTable : TypedTableBase<Employee_OutstandingRow>
	{
		private DataColumn columnemployee_code;

		private DataColumn columnbalance;

		private DataColumn columnamount_no_payslip;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn balanceColumn => columnbalance;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn amount_no_payslipColumn => columnamount_no_payslip;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_OutstandingRow this[int index] => (Employee_OutstandingRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_OutstandingRowChangeEventHandler Employee_OutstandingRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_OutstandingRowChangeEventHandler Employee_OutstandingRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_OutstandingRowChangeEventHandler Employee_OutstandingRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Employee_OutstandingRowChangeEventHandler Employee_OutstandingRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_OutstandingDataTable()
		{
			TableName = "Employee_Outstanding";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_OutstandingDataTable(DataTable table)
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
		protected Employee_OutstandingDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddEmployee_OutstandingRow(Employee_OutstandingRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_OutstandingRow AddEmployee_OutstandingRow(long employee_code, decimal balance, decimal amount_no_payslip)
		{
			Employee_OutstandingRow employee_OutstandingRow = (Employee_OutstandingRow)NewRow();
			object[] itemArray = new object[3] { employee_code, balance, amount_no_payslip };
			employee_OutstandingRow.ItemArray = itemArray;
			Rows.Add(employee_OutstandingRow);
			return employee_OutstandingRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_OutstandingRow FindByemployee_code(long employee_code)
		{
			return (Employee_OutstandingRow)Rows.Find(new object[1] { employee_code });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			Employee_OutstandingDataTable employee_OutstandingDataTable = (Employee_OutstandingDataTable)base.Clone();
			employee_OutstandingDataTable.InitVars();
			return employee_OutstandingDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new Employee_OutstandingDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columnemployee_code = Columns["employee_code"];
			columnbalance = Columns["balance"];
			columnamount_no_payslip = Columns["amount_no_payslip"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columnemployee_code = new DataColumn("employee_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columnbalance = new DataColumn("balance", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnbalance);
			columnamount_no_payslip = new DataColumn("amount_no_payslip", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnamount_no_payslip);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnemployee_code }, isPrimaryKey: true));
			columnemployee_code.AllowDBNull = false;
			columnemployee_code.Unique = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_OutstandingRow NewEmployee_OutstandingRow()
		{
			return (Employee_OutstandingRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new Employee_OutstandingRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(Employee_OutstandingRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (Employee_OutstandingRowChanged != null)
			{
				Employee_OutstandingRowChanged?.Invoke(this, new Employee_OutstandingRowChangeEvent((Employee_OutstandingRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (Employee_OutstandingRowChanging != null)
			{
				Employee_OutstandingRowChanging?.Invoke(this, new Employee_OutstandingRowChangeEvent((Employee_OutstandingRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (Employee_OutstandingRowDeleted != null)
			{
				Employee_OutstandingRowDeleted?.Invoke(this, new Employee_OutstandingRowChangeEvent((Employee_OutstandingRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (Employee_OutstandingRowDeleting != null)
			{
				Employee_OutstandingRowDeleting?.Invoke(this, new Employee_OutstandingRowChangeEvent((Employee_OutstandingRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveEmployee_OutstandingRow(Employee_OutstandingRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportEmployeeLoan dSReportEmployeeLoan = new DSReportEmployeeLoan();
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
			xmlSchemaAttribute.FixedValue = dSReportEmployeeLoan.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "Employee_OutstandingDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportEmployeeLoan.GetSchemaSerializable();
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
	public class Payroll_LoanDataTable : TypedTableBase<Payroll_LoanRow>
	{
		private DataColumn columnref_code;

		private DataColumn columnperiod_month;

		private DataColumn columnperiod_year;

		private DataColumn columnemployee_code;

		private DataColumn columndate_day;

		private DataColumn columnloan_type;

		private DataColumn columnform_no;

		private DataColumn columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn ref_codeColumn => columnref_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn period_monthColumn => columnperiod_month;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn period_yearColumn => columnperiod_year;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn date_dayColumn => columndate_day;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn loan_typeColumn => columnloan_type;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn form_noColumn => columnform_no;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn amountColumn => columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Payroll_LoanRow this[int index] => (Payroll_LoanRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Payroll_LoanRowChangeEventHandler Payroll_LoanRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Payroll_LoanRowChangeEventHandler Payroll_LoanRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Payroll_LoanRowChangeEventHandler Payroll_LoanRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event Payroll_LoanRowChangeEventHandler Payroll_LoanRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Payroll_LoanDataTable()
		{
			TableName = "Payroll_Loan";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Payroll_LoanDataTable(DataTable table)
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
		protected Payroll_LoanDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddPayroll_LoanRow(Payroll_LoanRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Payroll_LoanRow AddPayroll_LoanRow(long ref_code, short period_month, short period_year, long employee_code, DateTime date_day, string loan_type, long form_no, decimal amount)
		{
			Payroll_LoanRow payroll_LoanRow = (Payroll_LoanRow)NewRow();
			object[] itemArray = new object[8] { ref_code, period_month, period_year, employee_code, date_day, loan_type, form_no, amount };
			payroll_LoanRow.ItemArray = itemArray;
			Rows.Add(payroll_LoanRow);
			return payroll_LoanRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Payroll_LoanRow FindByform_noloan_typedate_dayref_code(long form_no, string loan_type, DateTime date_day, long ref_code)
		{
			return (Payroll_LoanRow)Rows.Find(new object[4] { form_no, loan_type, date_day, ref_code });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			Payroll_LoanDataTable payroll_LoanDataTable = (Payroll_LoanDataTable)base.Clone();
			payroll_LoanDataTable.InitVars();
			return payroll_LoanDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new Payroll_LoanDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columnref_code = Columns["ref_code"];
			columnperiod_month = Columns["period_month"];
			columnperiod_year = Columns["period_year"];
			columnemployee_code = Columns["employee_code"];
			columndate_day = Columns["date_day"];
			columnloan_type = Columns["loan_type"];
			columnform_no = Columns["form_no"];
			columnamount = Columns["amount"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columnref_code = new DataColumn("ref_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnref_code);
			columnperiod_month = new DataColumn("period_month", typeof(short), null, MappingType.Element);
			Columns.Add(columnperiod_month);
			columnperiod_year = new DataColumn("period_year", typeof(short), null, MappingType.Element);
			Columns.Add(columnperiod_year);
			columnemployee_code = new DataColumn("employee_code", typeof(long), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columndate_day = new DataColumn("date_day", typeof(DateTime), null, MappingType.Element);
			Columns.Add(columndate_day);
			columnloan_type = new DataColumn("loan_type", typeof(string), null, MappingType.Element);
			Columns.Add(columnloan_type);
			columnform_no = new DataColumn("form_no", typeof(long), null, MappingType.Element);
			Columns.Add(columnform_no);
			columnamount = new DataColumn("amount", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnamount);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[4] { columnform_no, columnloan_type, columndate_day, columnref_code }, isPrimaryKey: true));
			columnref_code.AllowDBNull = false;
			columndate_day.AllowDBNull = false;
			columnloan_type.AllowDBNull = false;
			columnform_no.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Payroll_LoanRow NewPayroll_LoanRow()
		{
			return (Payroll_LoanRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new Payroll_LoanRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(Payroll_LoanRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (Payroll_LoanRowChanged != null)
			{
				Payroll_LoanRowChanged?.Invoke(this, new Payroll_LoanRowChangeEvent((Payroll_LoanRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (Payroll_LoanRowChanging != null)
			{
				Payroll_LoanRowChanging?.Invoke(this, new Payroll_LoanRowChangeEvent((Payroll_LoanRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (Payroll_LoanRowDeleted != null)
			{
				Payroll_LoanRowDeleted?.Invoke(this, new Payroll_LoanRowChangeEvent((Payroll_LoanRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (Payroll_LoanRowDeleting != null)
			{
				Payroll_LoanRowDeleting?.Invoke(this, new Payroll_LoanRowChangeEvent((Payroll_LoanRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemovePayroll_LoanRow(Payroll_LoanRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportEmployeeLoan dSReportEmployeeLoan = new DSReportEmployeeLoan();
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
			xmlSchemaAttribute.FixedValue = dSReportEmployeeLoan.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "Payroll_LoanDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportEmployeeLoan.GetSchemaSerializable();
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
		public string company_id
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee.company_idColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'company_id' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.company_idColumn] = value;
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
		public string gender
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee.genderColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'gender' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.genderColumn] = value;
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
					return Conversions.ToDate(base[tableEmployee.birthdateColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'birthdate' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.birthdateColumn] = value;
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
					return Conversions.ToString(base[tableEmployee.civil_statusColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'civil_status' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.civil_statusColumn] = value;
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
		public string phone
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee.phoneColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'phone' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.phoneColumn] = value;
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
					return Conversions.ToString(base[tableEmployee.emailColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'email' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.emailColumn] = value;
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
					return Conversions.ToString(base[tableEmployee.provinceColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'province' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.provinceColumn] = value;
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
					return Conversions.ToString(base[tableEmployee.cityColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'city' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.cityColumn] = value;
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
					return Conversions.ToString(base[tableEmployee.streetColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'street' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.streetColumn] = value;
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
					return Conversions.ToString(base[tableEmployee.emergency_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'emergency_name' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.emergency_nameColumn] = value;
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
					return Conversions.ToString(base[tableEmployee.emergency_relationColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'emergency_relation' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.emergency_relationColumn] = value;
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
					return Conversions.ToString(base[tableEmployee.emergency_phoneColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'emergency_phone' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.emergency_phoneColumn] = value;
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
					return Conversions.ToString(base[tableEmployee.emergency_addressColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'emergency_address' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.emergency_addressColumn] = value;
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
		public string unifed
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee.unifedColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'unifed' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.unifedColumn] = value;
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
					return Conversions.ToString(base[tableEmployee.driverColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'driver' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.driverColumn] = value;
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
					return Conversions.ToString(base[tableEmployee.picture_pathColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'picture_path' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.picture_pathColumn] = value;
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
		public bool Iscompany_idNull()
		{
			return IsNull(tableEmployee.company_idColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setcompany_idNull()
		{
			base[tableEmployee.company_idColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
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
		public bool IsgenderNull()
		{
			return IsNull(tableEmployee.genderColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetgenderNull()
		{
			base[tableEmployee.genderColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsbirthdateNull()
		{
			return IsNull(tableEmployee.birthdateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetbirthdateNull()
		{
			base[tableEmployee.birthdateColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Iscivil_statusNull()
		{
			return IsNull(tableEmployee.civil_statusColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setcivil_statusNull()
		{
			base[tableEmployee.civil_statusColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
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
		public bool IsphoneNull()
		{
			return IsNull(tableEmployee.phoneColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetphoneNull()
		{
			base[tableEmployee.phoneColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsemailNull()
		{
			return IsNull(tableEmployee.emailColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetemailNull()
		{
			base[tableEmployee.emailColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsprovinceNull()
		{
			return IsNull(tableEmployee.provinceColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetprovinceNull()
		{
			base[tableEmployee.provinceColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IscityNull()
		{
			return IsNull(tableEmployee.cityColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetcityNull()
		{
			base[tableEmployee.cityColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsstreetNull()
		{
			return IsNull(tableEmployee.streetColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetstreetNull()
		{
			base[tableEmployee.streetColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isemergency_nameNull()
		{
			return IsNull(tableEmployee.emergency_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setemergency_nameNull()
		{
			base[tableEmployee.emergency_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isemergency_relationNull()
		{
			return IsNull(tableEmployee.emergency_relationColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setemergency_relationNull()
		{
			base[tableEmployee.emergency_relationColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isemergency_phoneNull()
		{
			return IsNull(tableEmployee.emergency_phoneColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setemergency_phoneNull()
		{
			base[tableEmployee.emergency_phoneColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isemergency_addressNull()
		{
			return IsNull(tableEmployee.emergency_addressColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setemergency_addressNull()
		{
			base[tableEmployee.emergency_addressColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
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
		public bool IsunifedNull()
		{
			return IsNull(tableEmployee.unifedColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetunifedNull()
		{
			base[tableEmployee.unifedColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsdriverNull()
		{
			return IsNull(tableEmployee.driverColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetdriverNull()
		{
			base[tableEmployee.driverColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Ispicture_pathNull()
		{
			return IsNull(tableEmployee.picture_pathColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setpicture_pathNull()
		{
			base[tableEmployee.picture_pathColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class LoanRow : DataRow
	{
		private LoanDataTable tableLoan;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string loan_type
		{
			get
			{
				return Conversions.ToString(base[tableLoan.loan_typeColumn]);
			}
			set
			{
				base[tableLoan.loan_typeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long form_no
		{
			get
			{
				return Conversions.ToLong(base[tableLoan.form_noColumn]);
			}
			set
			{
				base[tableLoan.form_noColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DateTime entry_date
		{
			get
			{
				try
				{
					return Conversions.ToDate(base[tableLoan.entry_dateColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'entry_date' in table 'Loan' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLoan.entry_dateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long employee_code
		{
			get
			{
				try
				{
					return Conversions.ToLong(base[tableLoan.employee_codeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'employee_code' in table 'Loan' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLoan.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DateTime date_granted
		{
			get
			{
				try
				{
					return Conversions.ToDate(base[tableLoan.date_grantedColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'date_granted' in table 'Loan' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLoan.date_grantedColumn] = value;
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
					return Conversions.ToString(base[tableLoan.remarkColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'remark' in table 'Loan' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLoan.remarkColumn] = value;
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
					return Conversions.ToString(base[tableLoan.typeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'type' in table 'Loan' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLoan.typeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string reference_no
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableLoan.reference_noColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'reference_no' in table 'Loan' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLoan.reference_noColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DateTime start_deduction
		{
			get
			{
				try
				{
					return Conversions.ToDate(base[tableLoan.start_deductionColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'start_deduction' in table 'Loan' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLoan.start_deductionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal amount_loan
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableLoan.amount_loanColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'amount_loan' in table 'Loan' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLoan.amount_loanColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal prior_deduction
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableLoan.prior_deductionColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'prior_deduction' in table 'Loan' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLoan.prior_deductionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal interest
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableLoan.interestColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'interest' in table 'Loan' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLoan.interestColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal amortization
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableLoan.amortizationColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'amortization' in table 'Loan' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLoan.amortizationColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal amount_paid
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableLoan.amount_paidColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'amount_paid' in table 'Loan' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLoan.amount_paidColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public short status
		{
			get
			{
				try
				{
					return Conversions.ToShort(base[tableLoan.statusColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'status' in table 'Loan' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLoan.statusColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal amount_no_payslip
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableLoan.amount_no_payslipColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'amount_no_payslip' in table 'Loan' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableLoan.amount_no_payslipColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal LoanRow(DataRowBuilder rb)
			: base(rb)
		{
			tableLoan = (LoanDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isentry_dateNull()
		{
			return IsNull(tableLoan.entry_dateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setentry_dateNull()
		{
			base[tableLoan.entry_dateColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isemployee_codeNull()
		{
			return IsNull(tableLoan.employee_codeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setemployee_codeNull()
		{
			base[tableLoan.employee_codeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isdate_grantedNull()
		{
			return IsNull(tableLoan.date_grantedColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setdate_grantedNull()
		{
			base[tableLoan.date_grantedColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsremarkNull()
		{
			return IsNull(tableLoan.remarkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetremarkNull()
		{
			base[tableLoan.remarkColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IstypeNull()
		{
			return IsNull(tableLoan.typeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SettypeNull()
		{
			base[tableLoan.typeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isreference_noNull()
		{
			return IsNull(tableLoan.reference_noColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setreference_noNull()
		{
			base[tableLoan.reference_noColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isstart_deductionNull()
		{
			return IsNull(tableLoan.start_deductionColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setstart_deductionNull()
		{
			base[tableLoan.start_deductionColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isamount_loanNull()
		{
			return IsNull(tableLoan.amount_loanColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setamount_loanNull()
		{
			base[tableLoan.amount_loanColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isprior_deductionNull()
		{
			return IsNull(tableLoan.prior_deductionColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setprior_deductionNull()
		{
			base[tableLoan.prior_deductionColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsinterestNull()
		{
			return IsNull(tableLoan.interestColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetinterestNull()
		{
			base[tableLoan.interestColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsamortizationNull()
		{
			return IsNull(tableLoan.amortizationColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetamortizationNull()
		{
			base[tableLoan.amortizationColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isamount_paidNull()
		{
			return IsNull(tableLoan.amount_paidColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setamount_paidNull()
		{
			base[tableLoan.amount_paidColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsstatusNull()
		{
			return IsNull(tableLoan.statusColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetstatusNull()
		{
			base[tableLoan.statusColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isamount_no_payslipNull()
		{
			return IsNull(tableLoan.amount_no_payslipColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setamount_no_payslipNull()
		{
			base[tableLoan.amount_no_payslipColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class Employee_OutstandingRow : DataRow
	{
		private Employee_OutstandingDataTable tableEmployee_Outstanding;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long employee_code
		{
			get
			{
				return Conversions.ToLong(base[tableEmployee_Outstanding.employee_codeColumn]);
			}
			set
			{
				base[tableEmployee_Outstanding.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal balance
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableEmployee_Outstanding.balanceColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'balance' in table 'Employee_Outstanding' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Outstanding.balanceColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal amount_no_payslip
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableEmployee_Outstanding.amount_no_payslipColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'amount_no_payslip' in table 'Employee_Outstanding' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee_Outstanding.amount_no_payslipColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Employee_OutstandingRow(DataRowBuilder rb)
			: base(rb)
		{
			tableEmployee_Outstanding = (Employee_OutstandingDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsbalanceNull()
		{
			return IsNull(tableEmployee_Outstanding.balanceColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetbalanceNull()
		{
			base[tableEmployee_Outstanding.balanceColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isamount_no_payslipNull()
		{
			return IsNull(tableEmployee_Outstanding.amount_no_payslipColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setamount_no_payslipNull()
		{
			base[tableEmployee_Outstanding.amount_no_payslipColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class Payroll_LoanRow : DataRow
	{
		private Payroll_LoanDataTable tablePayroll_Loan;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long ref_code
		{
			get
			{
				return Conversions.ToLong(base[tablePayroll_Loan.ref_codeColumn]);
			}
			set
			{
				base[tablePayroll_Loan.ref_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public short period_month
		{
			get
			{
				try
				{
					return Conversions.ToShort(base[tablePayroll_Loan.period_monthColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'period_month' in table 'Payroll_Loan' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePayroll_Loan.period_monthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public short period_year
		{
			get
			{
				try
				{
					return Conversions.ToShort(base[tablePayroll_Loan.period_yearColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'period_year' in table 'Payroll_Loan' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePayroll_Loan.period_yearColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long employee_code
		{
			get
			{
				try
				{
					return Conversions.ToLong(base[tablePayroll_Loan.employee_codeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'employee_code' in table 'Payroll_Loan' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePayroll_Loan.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DateTime date_day
		{
			get
			{
				return Conversions.ToDate(base[tablePayroll_Loan.date_dayColumn]);
			}
			set
			{
				base[tablePayroll_Loan.date_dayColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string loan_type
		{
			get
			{
				return Conversions.ToString(base[tablePayroll_Loan.loan_typeColumn]);
			}
			set
			{
				base[tablePayroll_Loan.loan_typeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public long form_no
		{
			get
			{
				return Conversions.ToLong(base[tablePayroll_Loan.form_noColumn]);
			}
			set
			{
				base[tablePayroll_Loan.form_noColumn] = value;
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
					return Conversions.ToDecimal(base[tablePayroll_Loan.amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'amount' in table 'Payroll_Loan' is DBNull.", innerException);
				}
			}
			set
			{
				base[tablePayroll_Loan.amountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal Payroll_LoanRow(DataRowBuilder rb)
			: base(rb)
		{
			tablePayroll_Loan = (Payroll_LoanDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isperiod_monthNull()
		{
			return IsNull(tablePayroll_Loan.period_monthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setperiod_monthNull()
		{
			base[tablePayroll_Loan.period_monthColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isperiod_yearNull()
		{
			return IsNull(tablePayroll_Loan.period_yearColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setperiod_yearNull()
		{
			base[tablePayroll_Loan.period_yearColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isemployee_codeNull()
		{
			return IsNull(tablePayroll_Loan.employee_codeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setemployee_codeNull()
		{
			base[tablePayroll_Loan.employee_codeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsamountNull()
		{
			return IsNull(tablePayroll_Loan.amountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetamountNull()
		{
			base[tablePayroll_Loan.amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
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
	public class LoanRowChangeEvent : EventArgs
	{
		private LoanRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public LoanRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public LoanRowChangeEvent(LoanRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class Employee_OutstandingRowChangeEvent : EventArgs
	{
		private Employee_OutstandingRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_OutstandingRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Employee_OutstandingRowChangeEvent(Employee_OutstandingRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class Payroll_LoanRowChangeEvent : EventArgs
	{
		private Payroll_LoanRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Payroll_LoanRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public Payroll_LoanRowChangeEvent(Payroll_LoanRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private EmployeeDataTable tableEmployee;

	private LoanDataTable tableLoan;

	private Employee_OutstandingDataTable tableEmployee_Outstanding;

	private Payroll_LoanDataTable tablePayroll_Loan;

	private SchemaSerializationMode _schemaSerializationMode;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public EmployeeDataTable Employee => tableEmployee;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public LoanDataTable Loan => tableLoan;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public Employee_OutstandingDataTable Employee_Outstanding => tableEmployee_Outstanding;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public Payroll_LoanDataTable Payroll_Loan => tablePayroll_Loan;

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
	public DSReportEmployeeLoan()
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
	protected DSReportEmployeeLoan(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["Loan"] != null)
			{
				base.Tables.Add(new LoanDataTable(dataSet.Tables["Loan"]));
			}
			if (dataSet.Tables["Employee_Outstanding"] != null)
			{
				base.Tables.Add(new Employee_OutstandingDataTable(dataSet.Tables["Employee_Outstanding"]));
			}
			if (dataSet.Tables["Payroll_Loan"] != null)
			{
				base.Tables.Add(new Payroll_LoanDataTable(dataSet.Tables["Payroll_Loan"]));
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
		DSReportEmployeeLoan dSReportEmployeeLoan = (DSReportEmployeeLoan)base.Clone();
		dSReportEmployeeLoan.InitVars();
		dSReportEmployeeLoan.SchemaSerializationMode = SchemaSerializationMode;
		return dSReportEmployeeLoan;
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
			if (dataSet.Tables["Employee"] != null)
			{
				base.Tables.Add(new EmployeeDataTable(dataSet.Tables["Employee"]));
			}
			if (dataSet.Tables["Loan"] != null)
			{
				base.Tables.Add(new LoanDataTable(dataSet.Tables["Loan"]));
			}
			if (dataSet.Tables["Employee_Outstanding"] != null)
			{
				base.Tables.Add(new Employee_OutstandingDataTable(dataSet.Tables["Employee_Outstanding"]));
			}
			if (dataSet.Tables["Payroll_Loan"] != null)
			{
				base.Tables.Add(new Payroll_LoanDataTable(dataSet.Tables["Payroll_Loan"]));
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
		tableEmployee = (EmployeeDataTable)base.Tables["Employee"];
		if (initTable && tableEmployee != null)
		{
			tableEmployee.InitVars();
		}
		tableLoan = (LoanDataTable)base.Tables["Loan"];
		if (initTable && tableLoan != null)
		{
			tableLoan.InitVars();
		}
		tableEmployee_Outstanding = (Employee_OutstandingDataTable)base.Tables["Employee_Outstanding"];
		if (initTable && tableEmployee_Outstanding != null)
		{
			tableEmployee_Outstanding.InitVars();
		}
		tablePayroll_Loan = (Payroll_LoanDataTable)base.Tables["Payroll_Loan"];
		if (initTable && tablePayroll_Loan != null)
		{
			tablePayroll_Loan.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private void InitClass()
	{
		DataSetName = "DSReportEmployeeLoan";
		Prefix = "";
		Namespace = "http://tempuri.org/DSReportEmployeeLoan.xsd";
		EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableEmployee = new EmployeeDataTable();
		base.Tables.Add(tableEmployee);
		tableLoan = new LoanDataTable();
		base.Tables.Add(tableLoan);
		tableEmployee_Outstanding = new Employee_OutstandingDataTable();
		base.Tables.Add(tableEmployee_Outstanding);
		tablePayroll_Loan = new Payroll_LoanDataTable();
		base.Tables.Add(tablePayroll_Loan);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeEmployee()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeLoan()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeEmployee_Outstanding()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializePayroll_Loan()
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
		DSReportEmployeeLoan dSReportEmployeeLoan = new DSReportEmployeeLoan();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = dSReportEmployeeLoan.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = dSReportEmployeeLoan.GetSchemaSerializable();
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
