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
[XmlRoot("DSReportPayment")]
[HelpKeyword("vs.data.DataSet")]
public class DSReportPayment : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void RPPaymentRowChangeEventHandler(object sender, RPPaymentRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void RPPaymentContributionListRowChangeEventHandler(object sender, RPPaymentContributionListRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void RPIndividualPaymentRowChangeEventHandler(object sender, RPIndividualPaymentRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void EmployeeRowChangeEventHandler(object sender, EmployeeRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public delegate void RPIndividualPaymentDetailRowChangeEventHandler(object sender, RPIndividualPaymentDetailRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class RPPaymentDataTable : TypedTableBase<RPPaymentRow>
	{
		private DataColumn columndate;

		private DataColumn columnpagibig;

		private DataColumn columnphilhealth;

		private DataColumn columnsss;

		private DataColumn columnwithheld_tax;

		private DataColumn columnpagibig_loan;

		private DataColumn columnsss_loan;

		private DataColumn columnpagibig_payment;

		private DataColumn columnphilhealth_payment;

		private DataColumn columnsss_payment;

		private DataColumn columnwithheld_tax_payment;

		private DataColumn columnpagibig_loan_payment;

		private DataColumn columnsss_loan_payment;

		private DataColumn columndate_paid;

		private DataColumn columnreference_no;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn dateColumn => columndate;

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
		public DataColumn withheld_taxColumn => columnwithheld_tax;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn pagibig_loanColumn => columnpagibig_loan;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn sss_loanColumn => columnsss_loan;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn pagibig_paymentColumn => columnpagibig_payment;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn philhealth_paymentColumn => columnphilhealth_payment;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn sss_paymentColumn => columnsss_payment;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn withheld_tax_paymentColumn => columnwithheld_tax_payment;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn pagibig_loan_paymentColumn => columnpagibig_loan_payment;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn sss_loan_paymentColumn => columnsss_loan_payment;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn date_paidColumn => columndate_paid;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn reference_noColumn => columnreference_no;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPPaymentRow this[int index] => (RPPaymentRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event RPPaymentRowChangeEventHandler RPPaymentRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event RPPaymentRowChangeEventHandler RPPaymentRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event RPPaymentRowChangeEventHandler RPPaymentRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event RPPaymentRowChangeEventHandler RPPaymentRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPPaymentDataTable()
		{
			TableName = "RPPayment";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal RPPaymentDataTable(DataTable table)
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
		protected RPPaymentDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddRPPaymentRow(RPPaymentRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPPaymentRow AddRPPaymentRow(DateTime _date, decimal pagibig, decimal philhealth, decimal sss, decimal withheld_tax, decimal pagibig_loan, decimal sss_loan, decimal pagibig_payment, decimal philhealth_payment, decimal sss_payment, decimal withheld_tax_payment, decimal pagibig_loan_payment, decimal sss_loan_payment, DateTime date_paid, string reference_no)
		{
			RPPaymentRow rPPaymentRow = (RPPaymentRow)NewRow();
			object[] itemArray = new object[15]
			{
				_date, pagibig, philhealth, sss, withheld_tax, pagibig_loan, sss_loan, pagibig_payment, philhealth_payment, sss_payment,
				withheld_tax_payment, pagibig_loan_payment, sss_loan_payment, date_paid, reference_no
			};
			rPPaymentRow.ItemArray = itemArray;
			Rows.Add(rPPaymentRow);
			return rPPaymentRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPPaymentRow FindBy_date(DateTime _date)
		{
			return (RPPaymentRow)Rows.Find(new object[1] { _date });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			RPPaymentDataTable rPPaymentDataTable = (RPPaymentDataTable)base.Clone();
			rPPaymentDataTable.InitVars();
			return rPPaymentDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new RPPaymentDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columndate = Columns["date"];
			columnpagibig = Columns["pagibig"];
			columnphilhealth = Columns["philhealth"];
			columnsss = Columns["sss"];
			columnwithheld_tax = Columns["withheld_tax"];
			columnpagibig_loan = Columns["pagibig_loan"];
			columnsss_loan = Columns["sss_loan"];
			columnpagibig_payment = Columns["pagibig_payment"];
			columnphilhealth_payment = Columns["philhealth_payment"];
			columnsss_payment = Columns["sss_payment"];
			columnwithheld_tax_payment = Columns["withheld_tax_payment"];
			columnpagibig_loan_payment = Columns["pagibig_loan_payment"];
			columnsss_loan_payment = Columns["sss_loan_payment"];
			columndate_paid = Columns["date_paid"];
			columnreference_no = Columns["reference_no"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columndate = new DataColumn("date", typeof(DateTime), null, MappingType.Element);
			columndate.ExtendedProperties.Add("Generator_ColumnPropNameInTable", "dateColumn");
			columndate.ExtendedProperties.Add("Generator_ColumnVarNameInTable", "columndate");
			columndate.ExtendedProperties.Add("Generator_UserColumnName", "date");
			Columns.Add(columndate);
			columnpagibig = new DataColumn("pagibig", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnpagibig);
			columnphilhealth = new DataColumn("philhealth", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnphilhealth);
			columnsss = new DataColumn("sss", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnsss);
			columnwithheld_tax = new DataColumn("withheld_tax", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnwithheld_tax);
			columnpagibig_loan = new DataColumn("pagibig_loan", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnpagibig_loan);
			columnsss_loan = new DataColumn("sss_loan", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnsss_loan);
			columnpagibig_payment = new DataColumn("pagibig_payment", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnpagibig_payment);
			columnphilhealth_payment = new DataColumn("philhealth_payment", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnphilhealth_payment);
			columnsss_payment = new DataColumn("sss_payment", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnsss_payment);
			columnwithheld_tax_payment = new DataColumn("withheld_tax_payment", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnwithheld_tax_payment);
			columnpagibig_loan_payment = new DataColumn("pagibig_loan_payment", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnpagibig_loan_payment);
			columnsss_loan_payment = new DataColumn("sss_loan_payment", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnsss_loan_payment);
			columndate_paid = new DataColumn("date_paid", typeof(DateTime), null, MappingType.Element);
			Columns.Add(columndate_paid);
			columnreference_no = new DataColumn("reference_no", typeof(string), null, MappingType.Element);
			Columns.Add(columnreference_no);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columndate }, isPrimaryKey: true));
			columndate.AllowDBNull = false;
			columndate.Unique = true;
			columnpagibig_payment.Caption = "pagibig";
			columnphilhealth_payment.Caption = "philhealth";
			columnsss_payment.Caption = "sss";
			columnwithheld_tax_payment.Caption = "withheld_tax";
			columnpagibig_loan_payment.Caption = "pagibig_loan";
			columnsss_loan_payment.Caption = "sss_loan";
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPPaymentRow NewRPPaymentRow()
		{
			return (RPPaymentRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new RPPaymentRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(RPPaymentRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (RPPaymentRowChanged != null)
			{
				RPPaymentRowChanged?.Invoke(this, new RPPaymentRowChangeEvent((RPPaymentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (RPPaymentRowChanging != null)
			{
				RPPaymentRowChanging?.Invoke(this, new RPPaymentRowChangeEvent((RPPaymentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (RPPaymentRowDeleted != null)
			{
				RPPaymentRowDeleted?.Invoke(this, new RPPaymentRowChangeEvent((RPPaymentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (RPPaymentRowDeleting != null)
			{
				RPPaymentRowDeleting?.Invoke(this, new RPPaymentRowChangeEvent((RPPaymentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveRPPaymentRow(RPPaymentRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportPayment dSReportPayment = new DSReportPayment();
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
			xmlSchemaAttribute.FixedValue = dSReportPayment.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "RPPaymentDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportPayment.GetSchemaSerializable();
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
	public class RPPaymentContributionListDataTable : TypedTableBase<RPPaymentContributionListRow>
	{
		private DataColumn columntype;

		private DataColumn columndate_paid;

		private DataColumn columncover_period;

		private DataColumn columnsbr_no;

		private DataColumn columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn typeColumn => columntype;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn date_paidColumn => columndate_paid;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn cover_periodColumn => columncover_period;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn sbr_noColumn => columnsbr_no;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn amountColumn => columnamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPPaymentContributionListRow this[int index] => (RPPaymentContributionListRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event RPPaymentContributionListRowChangeEventHandler RPPaymentContributionListRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event RPPaymentContributionListRowChangeEventHandler RPPaymentContributionListRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event RPPaymentContributionListRowChangeEventHandler RPPaymentContributionListRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event RPPaymentContributionListRowChangeEventHandler RPPaymentContributionListRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPPaymentContributionListDataTable()
		{
			TableName = "RPPaymentContributionList";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal RPPaymentContributionListDataTable(DataTable table)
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
		protected RPPaymentContributionListDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddRPPaymentContributionListRow(RPPaymentContributionListRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPPaymentContributionListRow AddRPPaymentContributionListRow(string type, DateTime date_paid, DateTime cover_period, string sbr_no, decimal amount)
		{
			RPPaymentContributionListRow rPPaymentContributionListRow = (RPPaymentContributionListRow)NewRow();
			object[] itemArray = new object[5] { type, date_paid, cover_period, sbr_no, amount };
			rPPaymentContributionListRow.ItemArray = itemArray;
			Rows.Add(rPPaymentContributionListRow);
			return rPPaymentContributionListRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPPaymentContributionListRow FindBytypedate_paidsbr_no(string type, DateTime date_paid, string sbr_no)
		{
			return (RPPaymentContributionListRow)Rows.Find(new object[3] { type, date_paid, sbr_no });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			RPPaymentContributionListDataTable rPPaymentContributionListDataTable = (RPPaymentContributionListDataTable)base.Clone();
			rPPaymentContributionListDataTable.InitVars();
			return rPPaymentContributionListDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new RPPaymentContributionListDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columntype = Columns["type"];
			columndate_paid = Columns["date_paid"];
			columncover_period = Columns["cover_period"];
			columnsbr_no = Columns["sbr_no"];
			columnamount = Columns["amount"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columntype = new DataColumn("type", typeof(string), null, MappingType.Element);
			Columns.Add(columntype);
			columndate_paid = new DataColumn("date_paid", typeof(DateTime), null, MappingType.Element);
			Columns.Add(columndate_paid);
			columncover_period = new DataColumn("cover_period", typeof(DateTime), null, MappingType.Element);
			Columns.Add(columncover_period);
			columnsbr_no = new DataColumn("sbr_no", typeof(string), null, MappingType.Element);
			Columns.Add(columnsbr_no);
			columnamount = new DataColumn("amount", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnamount);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[3] { columntype, columndate_paid, columnsbr_no }, isPrimaryKey: true));
			columntype.AllowDBNull = false;
			columndate_paid.AllowDBNull = false;
			columnsbr_no.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPPaymentContributionListRow NewRPPaymentContributionListRow()
		{
			return (RPPaymentContributionListRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new RPPaymentContributionListRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(RPPaymentContributionListRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (RPPaymentContributionListRowChanged != null)
			{
				RPPaymentContributionListRowChanged?.Invoke(this, new RPPaymentContributionListRowChangeEvent((RPPaymentContributionListRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (RPPaymentContributionListRowChanging != null)
			{
				RPPaymentContributionListRowChanging?.Invoke(this, new RPPaymentContributionListRowChangeEvent((RPPaymentContributionListRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (RPPaymentContributionListRowDeleted != null)
			{
				RPPaymentContributionListRowDeleted?.Invoke(this, new RPPaymentContributionListRowChangeEvent((RPPaymentContributionListRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (RPPaymentContributionListRowDeleting != null)
			{
				RPPaymentContributionListRowDeleting?.Invoke(this, new RPPaymentContributionListRowChangeEvent((RPPaymentContributionListRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveRPPaymentContributionListRow(RPPaymentContributionListRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportPayment dSReportPayment = new DSReportPayment();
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
			xmlSchemaAttribute.FixedValue = dSReportPayment.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "RPPaymentContributionListDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportPayment.GetSchemaSerializable();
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
	public class RPIndividualPaymentDataTable : TypedTableBase<RPIndividualPaymentRow>
	{
		private DataColumn columndate;

		private DataColumn columnemployee_code;

		private DataColumn columnpagibig;

		private DataColumn columnphilhealth;

		private DataColumn columnsss;

		private DataColumn columnpagibig_loan;

		private DataColumn columnsss_loan;

		private DataColumn columnwithheld_tax;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn dateColumn => columndate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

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
		public DataColumn pagibig_loanColumn => columnpagibig_loan;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn sss_loanColumn => columnsss_loan;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn withheld_taxColumn => columnwithheld_tax;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPIndividualPaymentRow this[int index] => (RPIndividualPaymentRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event RPIndividualPaymentRowChangeEventHandler RPIndividualPaymentRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event RPIndividualPaymentRowChangeEventHandler RPIndividualPaymentRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event RPIndividualPaymentRowChangeEventHandler RPIndividualPaymentRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event RPIndividualPaymentRowChangeEventHandler RPIndividualPaymentRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPIndividualPaymentDataTable()
		{
			TableName = "RPIndividualPayment";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal RPIndividualPaymentDataTable(DataTable table)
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
		protected RPIndividualPaymentDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddRPIndividualPaymentRow(RPIndividualPaymentRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPIndividualPaymentRow AddRPIndividualPaymentRow(DateTime _date, double employee_code, decimal pagibig, decimal philhealth, decimal sss, decimal pagibig_loan, decimal sss_loan, decimal withheld_tax)
		{
			RPIndividualPaymentRow rPIndividualPaymentRow = (RPIndividualPaymentRow)NewRow();
			object[] itemArray = new object[8] { _date, employee_code, pagibig, philhealth, sss, pagibig_loan, sss_loan, withheld_tax };
			rPIndividualPaymentRow.ItemArray = itemArray;
			Rows.Add(rPIndividualPaymentRow);
			return rPIndividualPaymentRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPIndividualPaymentRow FindByemployee_code_date(double employee_code, DateTime _date)
		{
			return (RPIndividualPaymentRow)Rows.Find(new object[2] { employee_code, _date });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			RPIndividualPaymentDataTable rPIndividualPaymentDataTable = (RPIndividualPaymentDataTable)base.Clone();
			rPIndividualPaymentDataTable.InitVars();
			return rPIndividualPaymentDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new RPIndividualPaymentDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columndate = Columns["date"];
			columnemployee_code = Columns["employee_code"];
			columnpagibig = Columns["pagibig"];
			columnphilhealth = Columns["philhealth"];
			columnsss = Columns["sss"];
			columnpagibig_loan = Columns["pagibig_loan"];
			columnsss_loan = Columns["sss_loan"];
			columnwithheld_tax = Columns["withheld_tax"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columndate = new DataColumn("date", typeof(DateTime), null, MappingType.Element);
			columndate.ExtendedProperties.Add("Generator_ColumnPropNameInTable", "dateColumn");
			columndate.ExtendedProperties.Add("Generator_ColumnVarNameInTable", "columndate");
			columndate.ExtendedProperties.Add("Generator_UserColumnName", "date");
			Columns.Add(columndate);
			columnemployee_code = new DataColumn("employee_code", typeof(double), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columnpagibig = new DataColumn("pagibig", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnpagibig);
			columnphilhealth = new DataColumn("philhealth", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnphilhealth);
			columnsss = new DataColumn("sss", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnsss);
			columnpagibig_loan = new DataColumn("pagibig_loan", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnpagibig_loan);
			columnsss_loan = new DataColumn("sss_loan", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnsss_loan);
			columnwithheld_tax = new DataColumn("withheld_tax", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnwithheld_tax);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[2] { columnemployee_code, columndate }, isPrimaryKey: true));
			columndate.AllowDBNull = false;
			columnemployee_code.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPIndividualPaymentRow NewRPIndividualPaymentRow()
		{
			return (RPIndividualPaymentRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new RPIndividualPaymentRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(RPIndividualPaymentRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (RPIndividualPaymentRowChanged != null)
			{
				RPIndividualPaymentRowChanged?.Invoke(this, new RPIndividualPaymentRowChangeEvent((RPIndividualPaymentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (RPIndividualPaymentRowChanging != null)
			{
				RPIndividualPaymentRowChanging?.Invoke(this, new RPIndividualPaymentRowChangeEvent((RPIndividualPaymentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (RPIndividualPaymentRowDeleted != null)
			{
				RPIndividualPaymentRowDeleted?.Invoke(this, new RPIndividualPaymentRowChangeEvent((RPIndividualPaymentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (RPIndividualPaymentRowDeleting != null)
			{
				RPIndividualPaymentRowDeleting?.Invoke(this, new RPIndividualPaymentRowChangeEvent((RPIndividualPaymentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveRPIndividualPaymentRow(RPIndividualPaymentRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportPayment dSReportPayment = new DSReportPayment();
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
			xmlSchemaAttribute.FixedValue = dSReportPayment.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "RPIndividualPaymentDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportPayment.GetSchemaSerializable();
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

		private DataColumn columnemployee_freeze;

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
		public DataColumn statusColumn => columnstatus;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn aliasColumn => columnalias;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn employee_freezeColumn => columnemployee_freeze;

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
		public EmployeeRow AddEmployeeRow(double code, string last_name, string first_name, string middle_name, string suffix, string pagibig, string philhealth, string sss, string tin, string status, string _alias, string employee_freeze)
		{
			EmployeeRow employeeRow = (EmployeeRow)NewRow();
			object[] itemArray = new object[12]
			{
				code, last_name, first_name, middle_name, suffix, pagibig, philhealth, sss, tin, status,
				_alias, employee_freeze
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
			columnstatus = Columns["status"];
			columnalias = Columns["alias"];
			columnemployee_freeze = Columns["employee_freeze"];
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
			columnstatus = new DataColumn("status", typeof(string), null, MappingType.Element);
			Columns.Add(columnstatus);
			columnalias = new DataColumn("alias", typeof(string), null, MappingType.Element);
			columnalias.ExtendedProperties.Add("Generator_ColumnPropNameInTable", "aliasColumn");
			columnalias.ExtendedProperties.Add("Generator_ColumnVarNameInTable", "columnalias");
			columnalias.ExtendedProperties.Add("Generator_UserColumnName", "alias");
			Columns.Add(columnalias);
			columnemployee_freeze = new DataColumn("employee_freeze", typeof(string), null, MappingType.Element);
			Columns.Add(columnemployee_freeze);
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
			DSReportPayment dSReportPayment = new DSReportPayment();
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
			xmlSchemaAttribute.FixedValue = dSReportPayment.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "EmployeeDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportPayment.GetSchemaSerializable();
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
	public class RPIndividualPaymentDetailDataTable : TypedTableBase<RPIndividualPaymentDetailRow>
	{
		private DataColumn columndate;

		private DataColumn columnemployee_code;

		private DataColumn columnpagibig;

		private DataColumn columnpagibig_er;

		private DataColumn columnphilhealth;

		private DataColumn columnphilhealth_er;

		private DataColumn columnsss;

		private DataColumn columnsss_er;

		private DataColumn columnpagibig_loan;

		private DataColumn columnsss_loan;

		private DataColumn columnwithheld_tax;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn dateColumn => columndate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn employee_codeColumn => columnemployee_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn pagibigColumn => columnpagibig;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn pagibig_erColumn => columnpagibig_er;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn philhealthColumn => columnphilhealth;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn philhealth_erColumn => columnphilhealth_er;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn sssColumn => columnsss;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn sss_erColumn => columnsss_er;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn pagibig_loanColumn => columnpagibig_loan;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn sss_loanColumn => columnsss_loan;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataColumn withheld_taxColumn => columnwithheld_tax;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPIndividualPaymentDetailRow this[int index] => (RPIndividualPaymentDetailRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event RPIndividualPaymentDetailRowChangeEventHandler RPIndividualPaymentDetailRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event RPIndividualPaymentDetailRowChangeEventHandler RPIndividualPaymentDetailRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event RPIndividualPaymentDetailRowChangeEventHandler RPIndividualPaymentDetailRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public event RPIndividualPaymentDetailRowChangeEventHandler RPIndividualPaymentDetailRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPIndividualPaymentDetailDataTable()
		{
			TableName = "RPIndividualPaymentDetail";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal RPIndividualPaymentDetailDataTable(DataTable table)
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
		protected RPIndividualPaymentDetailDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void AddRPIndividualPaymentDetailRow(RPIndividualPaymentDetailRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPIndividualPaymentDetailRow AddRPIndividualPaymentDetailRow(DateTime _date, double employee_code, decimal pagibig, decimal pagibig_er, decimal philhealth, decimal philhealth_er, decimal sss, decimal sss_er, decimal pagibig_loan, decimal sss_loan, decimal withheld_tax)
		{
			RPIndividualPaymentDetailRow rPIndividualPaymentDetailRow = (RPIndividualPaymentDetailRow)NewRow();
			object[] itemArray = new object[11]
			{
				_date, employee_code, pagibig, pagibig_er, philhealth, philhealth_er, sss, sss_er, pagibig_loan, sss_loan,
				withheld_tax
			};
			rPIndividualPaymentDetailRow.ItemArray = itemArray;
			Rows.Add(rPIndividualPaymentDetailRow);
			return rPIndividualPaymentDetailRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPIndividualPaymentDetailRow FindByemployee_code_date(double employee_code, DateTime _date)
		{
			return (RPIndividualPaymentDetailRow)Rows.Find(new object[2] { employee_code, _date });
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public override DataTable Clone()
		{
			RPIndividualPaymentDetailDataTable rPIndividualPaymentDetailDataTable = (RPIndividualPaymentDetailDataTable)base.Clone();
			rPIndividualPaymentDetailDataTable.InitVars();
			return rPIndividualPaymentDetailDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new RPIndividualPaymentDetailDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal void InitVars()
		{
			columndate = Columns["date"];
			columnemployee_code = Columns["employee_code"];
			columnpagibig = Columns["pagibig"];
			columnpagibig_er = Columns["pagibig_er"];
			columnphilhealth = Columns["philhealth"];
			columnphilhealth_er = Columns["philhealth_er"];
			columnsss = Columns["sss"];
			columnsss_er = Columns["sss_er"];
			columnpagibig_loan = Columns["pagibig_loan"];
			columnsss_loan = Columns["sss_loan"];
			columnwithheld_tax = Columns["withheld_tax"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		private void InitClass()
		{
			columndate = new DataColumn("date", typeof(DateTime), null, MappingType.Element);
			columndate.ExtendedProperties.Add("Generator_ColumnPropNameInTable", "dateColumn");
			columndate.ExtendedProperties.Add("Generator_ColumnVarNameInTable", "columndate");
			columndate.ExtendedProperties.Add("Generator_UserColumnName", "date");
			Columns.Add(columndate);
			columnemployee_code = new DataColumn("employee_code", typeof(double), null, MappingType.Element);
			Columns.Add(columnemployee_code);
			columnpagibig = new DataColumn("pagibig", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnpagibig);
			columnpagibig_er = new DataColumn("pagibig_er", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnpagibig_er);
			columnphilhealth = new DataColumn("philhealth", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnphilhealth);
			columnphilhealth_er = new DataColumn("philhealth_er", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnphilhealth_er);
			columnsss = new DataColumn("sss", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnsss);
			columnsss_er = new DataColumn("sss_er", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnsss_er);
			columnpagibig_loan = new DataColumn("pagibig_loan", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnpagibig_loan);
			columnsss_loan = new DataColumn("sss_loan", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnsss_loan);
			columnwithheld_tax = new DataColumn("withheld_tax", typeof(decimal), null, MappingType.Element);
			Columns.Add(columnwithheld_tax);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[2] { columnemployee_code, columndate }, isPrimaryKey: true));
			columndate.AllowDBNull = false;
			columnemployee_code.AllowDBNull = false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPIndividualPaymentDetailRow NewRPIndividualPaymentDetailRow()
		{
			return (RPIndividualPaymentDetailRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new RPIndividualPaymentDetailRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(RPIndividualPaymentDetailRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (RPIndividualPaymentDetailRowChanged != null)
			{
				RPIndividualPaymentDetailRowChanged?.Invoke(this, new RPIndividualPaymentDetailRowChangeEvent((RPIndividualPaymentDetailRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (RPIndividualPaymentDetailRowChanging != null)
			{
				RPIndividualPaymentDetailRowChanging?.Invoke(this, new RPIndividualPaymentDetailRowChangeEvent((RPIndividualPaymentDetailRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (RPIndividualPaymentDetailRowDeleted != null)
			{
				RPIndividualPaymentDetailRowDeleted?.Invoke(this, new RPIndividualPaymentDetailRowChangeEvent((RPIndividualPaymentDetailRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (RPIndividualPaymentDetailRowDeleting != null)
			{
				RPIndividualPaymentDetailRowDeleting?.Invoke(this, new RPIndividualPaymentDetailRowChangeEvent((RPIndividualPaymentDetailRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void RemoveRPIndividualPaymentDetailRow(RPIndividualPaymentDetailRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DSReportPayment dSReportPayment = new DSReportPayment();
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
			xmlSchemaAttribute.FixedValue = dSReportPayment.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "RPIndividualPaymentDetailDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dSReportPayment.GetSchemaSerializable();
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

	public class RPPaymentRow : DataRow
	{
		private RPPaymentDataTable tableRPPayment;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DateTime _date
		{
			get
			{
				return Conversions.ToDate(base[tableRPPayment.dateColumn]);
			}
			set
			{
				base[tableRPPayment.dateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal pagibig
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPayment.pagibigColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'pagibig' in table 'RPPayment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayment.pagibigColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal philhealth
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPayment.philhealthColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'philhealth' in table 'RPPayment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayment.philhealthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal sss
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPayment.sssColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'sss' in table 'RPPayment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayment.sssColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal withheld_tax
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPayment.withheld_taxColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'withheld_tax' in table 'RPPayment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayment.withheld_taxColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal pagibig_loan
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPayment.pagibig_loanColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'pagibig_loan' in table 'RPPayment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayment.pagibig_loanColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal sss_loan
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPayment.sss_loanColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'sss_loan' in table 'RPPayment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayment.sss_loanColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal pagibig_payment
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPayment.pagibig_paymentColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'pagibig_payment' in table 'RPPayment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayment.pagibig_paymentColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal philhealth_payment
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPayment.philhealth_paymentColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'philhealth_payment' in table 'RPPayment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayment.philhealth_paymentColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal sss_payment
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPayment.sss_paymentColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'sss_payment' in table 'RPPayment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayment.sss_paymentColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal withheld_tax_payment
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPayment.withheld_tax_paymentColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'withheld_tax_payment' in table 'RPPayment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayment.withheld_tax_paymentColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal pagibig_loan_payment
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPayment.pagibig_loan_paymentColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'pagibig_loan_payment' in table 'RPPayment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayment.pagibig_loan_paymentColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal sss_loan_payment
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPPayment.sss_loan_paymentColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'sss_loan_payment' in table 'RPPayment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayment.sss_loan_paymentColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DateTime date_paid
		{
			get
			{
				try
				{
					return Conversions.ToDate(base[tableRPPayment.date_paidColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'date_paid' in table 'RPPayment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayment.date_paidColumn] = value;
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
					return Conversions.ToString(base[tableRPPayment.reference_noColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'reference_no' in table 'RPPayment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPayment.reference_noColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal RPPaymentRow(DataRowBuilder rb)
			: base(rb)
		{
			tableRPPayment = (RPPaymentDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IspagibigNull()
		{
			return IsNull(tableRPPayment.pagibigColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetpagibigNull()
		{
			base[tableRPPayment.pagibigColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsphilhealthNull()
		{
			return IsNull(tableRPPayment.philhealthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetphilhealthNull()
		{
			base[tableRPPayment.philhealthColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IssssNull()
		{
			return IsNull(tableRPPayment.sssColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetsssNull()
		{
			base[tableRPPayment.sssColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Iswithheld_taxNull()
		{
			return IsNull(tableRPPayment.withheld_taxColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setwithheld_taxNull()
		{
			base[tableRPPayment.withheld_taxColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Ispagibig_loanNull()
		{
			return IsNull(tableRPPayment.pagibig_loanColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setpagibig_loanNull()
		{
			base[tableRPPayment.pagibig_loanColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Issss_loanNull()
		{
			return IsNull(tableRPPayment.sss_loanColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setsss_loanNull()
		{
			base[tableRPPayment.sss_loanColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Ispagibig_paymentNull()
		{
			return IsNull(tableRPPayment.pagibig_paymentColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setpagibig_paymentNull()
		{
			base[tableRPPayment.pagibig_paymentColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isphilhealth_paymentNull()
		{
			return IsNull(tableRPPayment.philhealth_paymentColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setphilhealth_paymentNull()
		{
			base[tableRPPayment.philhealth_paymentColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Issss_paymentNull()
		{
			return IsNull(tableRPPayment.sss_paymentColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setsss_paymentNull()
		{
			base[tableRPPayment.sss_paymentColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Iswithheld_tax_paymentNull()
		{
			return IsNull(tableRPPayment.withheld_tax_paymentColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setwithheld_tax_paymentNull()
		{
			base[tableRPPayment.withheld_tax_paymentColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Ispagibig_loan_paymentNull()
		{
			return IsNull(tableRPPayment.pagibig_loan_paymentColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setpagibig_loan_paymentNull()
		{
			base[tableRPPayment.pagibig_loan_paymentColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Issss_loan_paymentNull()
		{
			return IsNull(tableRPPayment.sss_loan_paymentColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setsss_loan_paymentNull()
		{
			base[tableRPPayment.sss_loan_paymentColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isdate_paidNull()
		{
			return IsNull(tableRPPayment.date_paidColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setdate_paidNull()
		{
			base[tableRPPayment.date_paidColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isreference_noNull()
		{
			return IsNull(tableRPPayment.reference_noColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setreference_noNull()
		{
			base[tableRPPayment.reference_noColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class RPPaymentContributionListRow : DataRow
	{
		private RPPaymentContributionListDataTable tableRPPaymentContributionList;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string type
		{
			get
			{
				return Conversions.ToString(base[tableRPPaymentContributionList.typeColumn]);
			}
			set
			{
				base[tableRPPaymentContributionList.typeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DateTime date_paid
		{
			get
			{
				return Conversions.ToDate(base[tableRPPaymentContributionList.date_paidColumn]);
			}
			set
			{
				base[tableRPPaymentContributionList.date_paidColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DateTime cover_period
		{
			get
			{
				try
				{
					return Conversions.ToDate(base[tableRPPaymentContributionList.cover_periodColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'cover_period' in table 'RPPaymentContributionList' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPaymentContributionList.cover_periodColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public string sbr_no
		{
			get
			{
				return Conversions.ToString(base[tableRPPaymentContributionList.sbr_noColumn]);
			}
			set
			{
				base[tableRPPaymentContributionList.sbr_noColumn] = value;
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
					return Conversions.ToDecimal(base[tableRPPaymentContributionList.amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'amount' in table 'RPPaymentContributionList' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPPaymentContributionList.amountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal RPPaymentContributionListRow(DataRowBuilder rb)
			: base(rb)
		{
			tableRPPaymentContributionList = (RPPaymentContributionListDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Iscover_periodNull()
		{
			return IsNull(tableRPPaymentContributionList.cover_periodColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setcover_periodNull()
		{
			base[tableRPPaymentContributionList.cover_periodColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsamountNull()
		{
			return IsNull(tableRPPaymentContributionList.amountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetamountNull()
		{
			base[tableRPPaymentContributionList.amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class RPIndividualPaymentRow : DataRow
	{
		private RPIndividualPaymentDataTable tableRPIndividualPayment;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DateTime _date
		{
			get
			{
				return Conversions.ToDate(base[tableRPIndividualPayment.dateColumn]);
			}
			set
			{
				base[tableRPIndividualPayment.dateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public double employee_code
		{
			get
			{
				return Conversions.ToDouble(base[tableRPIndividualPayment.employee_codeColumn]);
			}
			set
			{
				base[tableRPIndividualPayment.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal pagibig
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPIndividualPayment.pagibigColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'pagibig' in table 'RPIndividualPayment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPIndividualPayment.pagibigColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal philhealth
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPIndividualPayment.philhealthColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'philhealth' in table 'RPIndividualPayment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPIndividualPayment.philhealthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal sss
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPIndividualPayment.sssColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'sss' in table 'RPIndividualPayment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPIndividualPayment.sssColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal pagibig_loan
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPIndividualPayment.pagibig_loanColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'pagibig_loan' in table 'RPIndividualPayment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPIndividualPayment.pagibig_loanColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal sss_loan
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPIndividualPayment.sss_loanColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'sss_loan' in table 'RPIndividualPayment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPIndividualPayment.sss_loanColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal withheld_tax
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPIndividualPayment.withheld_taxColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'withheld_tax' in table 'RPIndividualPayment' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPIndividualPayment.withheld_taxColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal RPIndividualPaymentRow(DataRowBuilder rb)
			: base(rb)
		{
			tableRPIndividualPayment = (RPIndividualPaymentDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IspagibigNull()
		{
			return IsNull(tableRPIndividualPayment.pagibigColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetpagibigNull()
		{
			base[tableRPIndividualPayment.pagibigColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsphilhealthNull()
		{
			return IsNull(tableRPIndividualPayment.philhealthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetphilhealthNull()
		{
			base[tableRPIndividualPayment.philhealthColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IssssNull()
		{
			return IsNull(tableRPIndividualPayment.sssColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetsssNull()
		{
			base[tableRPIndividualPayment.sssColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Ispagibig_loanNull()
		{
			return IsNull(tableRPIndividualPayment.pagibig_loanColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setpagibig_loanNull()
		{
			base[tableRPIndividualPayment.pagibig_loanColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Issss_loanNull()
		{
			return IsNull(tableRPIndividualPayment.sss_loanColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setsss_loanNull()
		{
			base[tableRPIndividualPayment.sss_loanColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Iswithheld_taxNull()
		{
			return IsNull(tableRPIndividualPayment.withheld_taxColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setwithheld_taxNull()
		{
			base[tableRPIndividualPayment.withheld_taxColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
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
		public string employee_freeze
		{
			get
			{
				try
				{
					return Conversions.ToString(base[tableEmployee.employee_freezeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'employee_freeze' in table 'Employee' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableEmployee.employee_freezeColumn] = value;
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
		public bool Isemployee_freezeNull()
		{
			return IsNull(tableEmployee.employee_freezeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setemployee_freezeNull()
		{
			base[tableEmployee.employee_freezeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class RPIndividualPaymentDetailRow : DataRow
	{
		private RPIndividualPaymentDetailDataTable tableRPIndividualPaymentDetail;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DateTime _date
		{
			get
			{
				return Conversions.ToDate(base[tableRPIndividualPaymentDetail.dateColumn]);
			}
			set
			{
				base[tableRPIndividualPaymentDetail.dateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public double employee_code
		{
			get
			{
				return Conversions.ToDouble(base[tableRPIndividualPaymentDetail.employee_codeColumn]);
			}
			set
			{
				base[tableRPIndividualPaymentDetail.employee_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal pagibig
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPIndividualPaymentDetail.pagibigColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'pagibig' in table 'RPIndividualPaymentDetail' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPIndividualPaymentDetail.pagibigColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal pagibig_er
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPIndividualPaymentDetail.pagibig_erColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'pagibig_er' in table 'RPIndividualPaymentDetail' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPIndividualPaymentDetail.pagibig_erColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal philhealth
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPIndividualPaymentDetail.philhealthColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'philhealth' in table 'RPIndividualPaymentDetail' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPIndividualPaymentDetail.philhealthColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal philhealth_er
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPIndividualPaymentDetail.philhealth_erColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'philhealth_er' in table 'RPIndividualPaymentDetail' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPIndividualPaymentDetail.philhealth_erColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal sss
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPIndividualPaymentDetail.sssColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'sss' in table 'RPIndividualPaymentDetail' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPIndividualPaymentDetail.sssColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal sss_er
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPIndividualPaymentDetail.sss_erColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'sss_er' in table 'RPIndividualPaymentDetail' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPIndividualPaymentDetail.sss_erColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal pagibig_loan
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPIndividualPaymentDetail.pagibig_loanColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'pagibig_loan' in table 'RPIndividualPaymentDetail' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPIndividualPaymentDetail.pagibig_loanColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal sss_loan
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPIndividualPaymentDetail.sss_loanColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'sss_loan' in table 'RPIndividualPaymentDetail' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPIndividualPaymentDetail.sss_loanColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public decimal withheld_tax
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(base[tableRPIndividualPaymentDetail.withheld_taxColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'withheld_tax' in table 'RPIndividualPaymentDetail' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableRPIndividualPaymentDetail.withheld_taxColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		internal RPIndividualPaymentDetailRow(DataRowBuilder rb)
			: base(rb)
		{
			tableRPIndividualPaymentDetail = (RPIndividualPaymentDetailDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IspagibigNull()
		{
			return IsNull(tableRPIndividualPaymentDetail.pagibigColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetpagibigNull()
		{
			base[tableRPIndividualPaymentDetail.pagibigColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Ispagibig_erNull()
		{
			return IsNull(tableRPIndividualPaymentDetail.pagibig_erColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setpagibig_erNull()
		{
			base[tableRPIndividualPaymentDetail.pagibig_erColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IsphilhealthNull()
		{
			return IsNull(tableRPIndividualPaymentDetail.philhealthColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetphilhealthNull()
		{
			base[tableRPIndividualPaymentDetail.philhealthColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Isphilhealth_erNull()
		{
			return IsNull(tableRPIndividualPaymentDetail.philhealth_erColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setphilhealth_erNull()
		{
			base[tableRPIndividualPaymentDetail.philhealth_erColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool IssssNull()
		{
			return IsNull(tableRPIndividualPaymentDetail.sssColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void SetsssNull()
		{
			base[tableRPIndividualPaymentDetail.sssColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Issss_erNull()
		{
			return IsNull(tableRPIndividualPaymentDetail.sss_erColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setsss_erNull()
		{
			base[tableRPIndividualPaymentDetail.sss_erColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Ispagibig_loanNull()
		{
			return IsNull(tableRPIndividualPaymentDetail.pagibig_loanColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setpagibig_loanNull()
		{
			base[tableRPIndividualPaymentDetail.pagibig_loanColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Issss_loanNull()
		{
			return IsNull(tableRPIndividualPaymentDetail.sss_loanColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setsss_loanNull()
		{
			base[tableRPIndividualPaymentDetail.sss_loanColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public bool Iswithheld_taxNull()
		{
			return IsNull(tableRPIndividualPaymentDetail.withheld_taxColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public void Setwithheld_taxNull()
		{
			base[tableRPIndividualPaymentDetail.withheld_taxColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class RPPaymentRowChangeEvent : EventArgs
	{
		private RPPaymentRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPPaymentRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPPaymentRowChangeEvent(RPPaymentRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class RPPaymentContributionListRowChangeEvent : EventArgs
	{
		private RPPaymentContributionListRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPPaymentContributionListRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPPaymentContributionListRowChangeEvent(RPPaymentContributionListRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	public class RPIndividualPaymentRowChangeEvent : EventArgs
	{
		private RPIndividualPaymentRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPIndividualPaymentRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPIndividualPaymentRowChangeEvent(RPIndividualPaymentRow row, DataRowAction action)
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
	public class RPIndividualPaymentDetailRowChangeEvent : EventArgs
	{
		private RPIndividualPaymentDetailRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPIndividualPaymentDetailRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
		public RPIndividualPaymentDetailRowChangeEvent(RPIndividualPaymentDetailRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private RPPaymentDataTable tableRPPayment;

	private RPPaymentContributionListDataTable tableRPPaymentContributionList;

	private RPIndividualPaymentDataTable tableRPIndividualPayment;

	private EmployeeDataTable tableEmployee;

	private RPIndividualPaymentDetailDataTable tableRPIndividualPaymentDetail;

	private SchemaSerializationMode _schemaSerializationMode;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public RPPaymentDataTable RPPayment => tableRPPayment;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public RPPaymentContributionListDataTable RPPaymentContributionList => tableRPPaymentContributionList;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public RPIndividualPaymentDataTable RPIndividualPayment => tableRPIndividualPayment;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public EmployeeDataTable Employee => tableEmployee;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public RPIndividualPaymentDetailDataTable RPIndividualPaymentDetail => tableRPIndividualPaymentDetail;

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
	public DSReportPayment()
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
	protected DSReportPayment(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["RPPayment"] != null)
			{
				base.Tables.Add(new RPPaymentDataTable(dataSet.Tables["RPPayment"]));
			}
			if (dataSet.Tables["RPPaymentContributionList"] != null)
			{
				base.Tables.Add(new RPPaymentContributionListDataTable(dataSet.Tables["RPPaymentContributionList"]));
			}
			if (dataSet.Tables["RPIndividualPayment"] != null)
			{
				base.Tables.Add(new RPIndividualPaymentDataTable(dataSet.Tables["RPIndividualPayment"]));
			}
			if (dataSet.Tables["Employee"] != null)
			{
				base.Tables.Add(new EmployeeDataTable(dataSet.Tables["Employee"]));
			}
			if (dataSet.Tables["RPIndividualPaymentDetail"] != null)
			{
				base.Tables.Add(new RPIndividualPaymentDetailDataTable(dataSet.Tables["RPIndividualPaymentDetail"]));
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
		DSReportPayment dSReportPayment = (DSReportPayment)base.Clone();
		dSReportPayment.InitVars();
		dSReportPayment.SchemaSerializationMode = SchemaSerializationMode;
		return dSReportPayment;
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
			if (dataSet.Tables["RPPayment"] != null)
			{
				base.Tables.Add(new RPPaymentDataTable(dataSet.Tables["RPPayment"]));
			}
			if (dataSet.Tables["RPPaymentContributionList"] != null)
			{
				base.Tables.Add(new RPPaymentContributionListDataTable(dataSet.Tables["RPPaymentContributionList"]));
			}
			if (dataSet.Tables["RPIndividualPayment"] != null)
			{
				base.Tables.Add(new RPIndividualPaymentDataTable(dataSet.Tables["RPIndividualPayment"]));
			}
			if (dataSet.Tables["Employee"] != null)
			{
				base.Tables.Add(new EmployeeDataTable(dataSet.Tables["Employee"]));
			}
			if (dataSet.Tables["RPIndividualPaymentDetail"] != null)
			{
				base.Tables.Add(new RPIndividualPaymentDetailDataTable(dataSet.Tables["RPIndividualPaymentDetail"]));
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
		tableRPPayment = (RPPaymentDataTable)base.Tables["RPPayment"];
		if (initTable && tableRPPayment != null)
		{
			tableRPPayment.InitVars();
		}
		tableRPPaymentContributionList = (RPPaymentContributionListDataTable)base.Tables["RPPaymentContributionList"];
		if (initTable && tableRPPaymentContributionList != null)
		{
			tableRPPaymentContributionList.InitVars();
		}
		tableRPIndividualPayment = (RPIndividualPaymentDataTable)base.Tables["RPIndividualPayment"];
		if (initTable && tableRPIndividualPayment != null)
		{
			tableRPIndividualPayment.InitVars();
		}
		tableEmployee = (EmployeeDataTable)base.Tables["Employee"];
		if (initTable && tableEmployee != null)
		{
			tableEmployee.InitVars();
		}
		tableRPIndividualPaymentDetail = (RPIndividualPaymentDetailDataTable)base.Tables["RPIndividualPaymentDetail"];
		if (initTable && tableRPIndividualPaymentDetail != null)
		{
			tableRPIndividualPaymentDetail.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private void InitClass()
	{
		DataSetName = "DSReportPayment";
		Prefix = "";
		Namespace = "http://tempuri.org/DSReportPayment.xsd";
		EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableRPPayment = new RPPaymentDataTable();
		base.Tables.Add(tableRPPayment);
		tableRPPaymentContributionList = new RPPaymentContributionListDataTable();
		base.Tables.Add(tableRPPaymentContributionList);
		tableRPIndividualPayment = new RPIndividualPaymentDataTable();
		base.Tables.Add(tableRPIndividualPayment);
		tableEmployee = new EmployeeDataTable();
		base.Tables.Add(tableEmployee);
		tableRPIndividualPaymentDetail = new RPIndividualPaymentDetailDataTable();
		base.Tables.Add(tableRPIndividualPaymentDetail);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeRPPayment()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeRPPaymentContributionList()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "15.0.0.0")]
	private bool ShouldSerializeRPIndividualPayment()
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
	private bool ShouldSerializeRPIndividualPaymentDetail()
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
		DSReportPayment dSReportPayment = new DSReportPayment();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = dSReportPayment.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = dSReportPayment.GetSchemaSerializable();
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
