using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Payroll_App;

[DesignerGenerated]
public class frmRPViewerForm : frmOK
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("crpViewer")]
	private CrystalReportViewer _crpViewer;

	public string strReportForm;

	public string strReportSql;

	public string strReportTable;

	public string strReportType;

	public string strReportTitle;

	public string strReportSubTitle;

	public string strReportOther;

	public string strReportVoid;

	public bool blnNeedRunSQL;

	public string[] strReportArrayTable;

	public string[] strReportArraySql;

	public decimal dblReportArrayNumber;

	public string strReportMonth;

	private string strBusinessName;

	private string strBusinessAddress;

	private string strOwnerName;

	private string strOwnerLastName;

	private string strOwnerFirstName;

	private string strOwnerMiddleName;

	private string strOwnerSuffix;

	private string strOwnerTIN;

	private string strOwnerPagibigNo;

	private string strOwnerPhilhealthNo;

	private string strOwnerSSSNo;

	private string strAdminSignatory;

	private string strAdminTitle;

	private string strPaymasterSignatory;

	private string strPaymasterTitle;

	public string strPaymentApplicablePeriod;

	public string strAcknowledgementReceiptNo;

	public decimal decRemittedAmount;

	public DateTime datTransactionDate;

	public string strSSSNo;

	public string strSSSFileName;

	public string strApplicablePeriod;

	public string strSSSSBRNo;

	public string strSSSAgency;

	public DateTime datSSSDatePaid;

	public decimal decSSSAmount;

	public decimal decSSSLoanAmountDue;

	public decimal decSSSLoanAmountPaid;

	public int intSSSLoanTotalCount;

	public int intPaySlipNo;

	public DateTime datStartDate;

	public DateTime datEndDate;

	public DateTime datClaimDate;

	public string strFooterRemark;

	internal virtual CrystalReportViewer crpViewer
	{
		[CompilerGenerated]
		get
		{
			return _crpViewer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_crpViewer = value;
		}
	}

	public frmRPViewerForm()
	{
		KeyDown += frmRPReportViewer_KeyDown;
		Load += frmRPReportViewer_Load;
		Resize += frmRPReportViewer_Resize;
		strReportArrayTable = new string[11];
		strReportArraySql = new string[11];
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		this._crpViewer = new CrystalReportViewer();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(651, 350);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(707, 12);
		this.btnClose.Visible = false;
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(677, 12);
		this.btnMinimize.Visible = false;
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(659, 25);
		this.btnTitle.Visible = false;
		this._crpViewer.ActiveViewIndex = -1;
		((System.Windows.Forms.UserControl)(object)this._crpViewer).BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		((System.Windows.Forms.Control)(object)this._crpViewer).Cursor = System.Windows.Forms.Cursors.Default;
		((System.Windows.Forms.Control)(object)this._crpViewer).Location = new System.Drawing.Point(12, 12);
		((System.Windows.Forms.Control)(object)this._crpViewer).Name = "crpViewer";
		this._crpViewer.ShowParameterPanelButton = false;
		((System.Windows.Forms.Control)(object)this._crpViewer).Size = new System.Drawing.Size(719, 363);
		((System.Windows.Forms.Control)(object)this._crpViewer).TabIndex = 76;
		this._crpViewer.ToolPanelView = ToolPanelViewType.None;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(743, 387);
		base.Controls.Add((System.Windows.Forms.Control)(object)this._crpViewer);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
		base.Name = "frmRPViewerForm";
		base.Controls.SetChildIndex((System.Windows.Forms.Control)(object)this._crpViewer, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.ResumeLayout(false);
	}

	private void ProcessCRP(ref Section section, ref object CRPReport, ref DataSet myDS)
	{
		object instance = CRPReport;
		object[] array = new object[1] { myDS };
		object[] array2 = array;
		bool[] array3 = new bool[1] { true };
		bool[] array4 = array3;
		NewLateBinding.LateCall(instance, null, "SetDataSource", array, null, null, array3, IgnoreReturn: true);
		if (array4[0])
		{
			myDS = (DataSet)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(DataSet));
		}
		crpViewer.ReportSource = RuntimeHelpers.GetObjectValue(CRPReport);
	}

	private void ProcessCRPTitleOnly(ref Section section, ref object CRPReport, ref DataSet myDS)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		((TextObject)section.ReportObjects["txtReportTitle"]).Text = strReportTitle;
		object instance = CRPReport;
		object[] array = new object[1] { myDS };
		object[] array2 = array;
		bool[] array3 = new bool[1] { true };
		bool[] array4 = array3;
		NewLateBinding.LateCall(instance, null, "SetDataSource", array, null, null, array3, IgnoreReturn: true);
		if (array4[0])
		{
			myDS = (DataSet)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(DataSet));
		}
		crpViewer.ReportSource = RuntimeHelpers.GetObjectValue(CRPReport);
	}

	private void ProcessCRPTitleSubtitleOnly(ref Section section, ref object CRPReport, ref DataSet myDS)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		((TextObject)section.ReportObjects["txtReportTitle"]).Text = strReportTitle;
		((TextObject)section.ReportObjects["txtReportSubTitle"]).Text = strReportSubTitle;
		object instance = CRPReport;
		object[] array = new object[1] { myDS };
		object[] array2 = array;
		bool[] array3 = new bool[1] { true };
		bool[] array4 = array3;
		NewLateBinding.LateCall(instance, null, "SetDataSource", array, null, null, array3, IgnoreReturn: true);
		if (array4[0])
		{
			myDS = (DataSet)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(DataSet));
		}
		crpViewer.ReportSource = RuntimeHelpers.GetObjectValue(CRPReport);
	}

	public void ProcessReport()
	{
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
		DataSet dataSet = new DataSet();
		sqlDataAdapter.SelectCommand = new SqlCommand();
		sqlDataAdapter.SelectCommand.CommandText = strReportSql;
		sqlCommand.CommandText = "SELECT Company_Profile.code, business_name, nature_business, rod_code, phone, email, Province.name, City.name, street, zip_code, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, admin_signatory, admin_title, paymaster_signatory, paymaster_title FROM Company_Profile INNER JOIN Province ON Company_Profile.province = Province.code INNER JOIN City ON Company_Profile.city = City.code";
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			strBusinessName = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1)));
			strBusinessAddress = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(8))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(7))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(6))));
			strOwnerLastName = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(10)));
			strOwnerFirstName = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(11)));
			strOwnerMiddleName = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(12)));
			strOwnerSuffix = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(13)));
			strOwnerTIN = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(14)));
			strOwnerSSSNo = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(15)));
			strOwnerPhilhealthNo = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(16)));
			strOwnerPagibigNo = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(17)));
			strAdminSignatory = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(18)));
			strAdminTitle = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(19)));
			strPaymasterSignatory = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(20)));
			strPaymasterTitle = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(21)));
		}
		else
		{
			strBusinessName = "";
			strBusinessAddress = "";
			strOwnerLastName = "";
			strOwnerFirstName = "";
			strOwnerMiddleName = "";
			strOwnerSuffix = "";
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		if (blnNeedRunSQL)
		{
			sqlDataAdapter.SelectCommand.Connection = sqlConnection;
			sqlConnection.Open();
			if (decimal.Compare(dblReportArrayNumber, 0m) > 0)
			{
				int num = Convert.ToInt32(dblReportArrayNumber);
				for (int i = 0; i <= num; i = checked(i + 1))
				{
					sqlDataAdapter.SelectCommand.CommandText = strReportArraySql[i];
					sqlDataAdapter.SelectCommand.ExecuteNonQuery();
					sqlDataAdapter.Fill(dataSet, strReportArrayTable[i]);
				}
			}
			else
			{
				sqlDataAdapter.SelectCommand.ExecuteNonQuery();
				sqlDataAdapter.Fill(dataSet, strReportTable);
			}
			sqlConnection.Close();
		}
		string left = strReportForm;
		if (Operators.CompareString(left, "FormIssueItem", TextCompare: false) == 0)
		{
			crpFormIssueItem crpFormIssueItem2 = new crpFormIssueItem();
			Section val = ((ReportDocument)crpFormIssueItem2).ReportDefinition.Sections["Section1"];
			((TextObject)val.ReportObjects["txtBusinessName"]).Text = strBusinessName;
			((TextObject)val.ReportObjects["txtState"]).Text = strReportVoid;
			((ReportDocument)crpFormIssueItem2).SetDataSource(dataSet);
			crpViewer.ReportSource = crpFormIssueItem2;
		}
		else
		{
			modMessages.ReportError();
			Close();
		}
	}

	private void frmRPReportViewer_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmRPReportViewer_Load(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = "SELECT * FROM Company_Profile";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		sqlDataReader.Read();
		sqlDataReader.Close();
		sqlConnection.Close();
		WindowState = FormWindowState.Maximized;
	}

	private void frmRPReportViewer_Resize(object sender, EventArgs e)
	{
		checked
		{
			((Control)(object)crpViewer).Height = Height - 60;
			((Control)(object)crpViewer).Width = Width - 25;
			btnMinimize.Left = btnClose.Left - 30;
			btnTitle.Width = btnMinimize.Left - 18;
		}
	}
}
