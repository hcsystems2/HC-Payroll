using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Payroll_App;

[DesignerGenerated]
public class frmTSDTRDownload : frmDialogOK
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDTRTo")]
	private Label _lblDTRTo;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpDTRTo")]
	private DateTimePicker _dtpDTRTo;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpDTRFrom")]
	private DateTimePicker _dtpDTRFrom;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDTRFrom")]
	private Label _lblDTRFrom;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbEEMR")]
	private ComboBox _cmbEEMR;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbSalaryType")]
	private ComboBox _cmbSalaryType;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbSalary")]
	private ComboBox _cmbSalary;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbMWE")]
	private ComboBox _cmbMWE;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbSalaryDetail")]
	private ComboBox _cmbSalaryDetail;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbCOLA")]
	private ComboBox _cmbCOLA;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbDayType")]
	private ComboBox _cmbDayType;

	public int intFormNo;

	public int intEmployeeCode;

	public string strEmployeeName;

	public int intCurrentMonth;

	public int intCurrentYear;

	public DateTime datSetBegin;

	public DateTime datSetEnd;

	public DataSet myDSGrid;

	public DataSet myLeaveDSGrid;

	private bool blnPass;

	private string strCompanySpecialHoliday;

	private string strCompanyRegularHolidayDayOff;

	private string strCompanyDoubleHolidayDayOff;

	private string strMonthOT;

	private string strMonthND;

	private string strMonthNDOT;

	private string strDailyOT;

	private string strDailyND;

	private string strDailyNDOT;

	private int intAllowedLeaveWithPay;

	private int intClaimedLeaveWithPay;

	private bool blnNoDeclarationLeaveWithPay;

	internal virtual Panel pnlData
	{
		[CompilerGenerated]
		get
		{
			return _pnlData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlData = value;
		}
	}

	internal virtual Label lblDTRTo
	{
		[CompilerGenerated]
		get
		{
			return _lblDTRTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDTRTo = value;
		}
	}

	internal virtual DateTimePicker dtpDTRTo
	{
		[CompilerGenerated]
		get
		{
			return _dtpDTRTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_dtpDTRTo = value;
		}
	}

	internal virtual DateTimePicker dtpDTRFrom
	{
		[CompilerGenerated]
		get
		{
			return _dtpDTRFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_dtpDTRFrom = value;
		}
	}

	internal virtual Label lblDTRFrom
	{
		[CompilerGenerated]
		get
		{
			return _lblDTRFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDTRFrom = value;
		}
	}

	internal virtual ComboBox cmbEEMR
	{
		[CompilerGenerated]
		get
		{
			return _cmbEEMR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbEEMR = value;
		}
	}

	internal virtual ComboBox cmbSalaryType
	{
		[CompilerGenerated]
		get
		{
			return _cmbSalaryType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbSalaryType = value;
		}
	}

	internal virtual ComboBox cmbSalary
	{
		[CompilerGenerated]
		get
		{
			return _cmbSalary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbSalary = value;
		}
	}

	internal virtual ComboBox cmbMWE
	{
		[CompilerGenerated]
		get
		{
			return _cmbMWE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbMWE = value;
		}
	}

	internal virtual ComboBox cmbSalaryDetail
	{
		[CompilerGenerated]
		get
		{
			return _cmbSalaryDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = cmbSalaryDetail_SelectedIndexChanged;
			ComboBox comboBox = _cmbSalaryDetail;
			if (comboBox != null)
			{
				comboBox.SelectedIndexChanged -= value2;
			}
			_cmbSalaryDetail = value;
			comboBox = _cmbSalaryDetail;
			if (comboBox != null)
			{
				comboBox.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual ComboBox cmbCOLA
	{
		[CompilerGenerated]
		get
		{
			return _cmbCOLA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbCOLA = value;
		}
	}

	internal virtual ComboBox cmbDayType
	{
		[CompilerGenerated]
		get
		{
			return _cmbDayType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbDayType = value;
		}
	}

	public frmTSDTRDownload()
	{
		Load += frmTSDTRDownload_Load;
		myDSGrid = new DataSet();
		myLeaveDSGrid = new DataSet();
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
		this._pnlData = new System.Windows.Forms.Panel();
		this._lblDTRFrom = new System.Windows.Forms.Label();
		this._lblDTRTo = new System.Windows.Forms.Label();
		this._dtpDTRTo = new System.Windows.Forms.DateTimePicker();
		this._dtpDTRFrom = new System.Windows.Forms.DateTimePicker();
		this._cmbEEMR = new System.Windows.Forms.ComboBox();
		this._cmbSalaryType = new System.Windows.Forms.ComboBox();
		this._cmbSalary = new System.Windows.Forms.ComboBox();
		this._cmbMWE = new System.Windows.Forms.ComboBox();
		this._cmbSalaryDetail = new System.Windows.Forms.ComboBox();
		this._cmbCOLA = new System.Windows.Forms.ComboBox();
		this._cmbDayType = new System.Windows.Forms.ComboBox();
		this._pnlData.SuspendLayout();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(238, 147);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(294, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(264, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(246, 25);
		this.btnTitle.Text = " PAYROLL - DTR DOWNLOAD";
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._lblDTRFrom);
		this._pnlData.Controls.Add(this._lblDTRTo);
		this._pnlData.Controls.Add(this._dtpDTRTo);
		this._pnlData.Controls.Add(this._dtpDTRFrom);
		this._pnlData.Location = new System.Drawing.Point(12, 74);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(306, 67);
		this._pnlData.TabIndex = 76;
		this._lblDTRFrom.BackColor = System.Drawing.Color.Transparent;
		this._lblDTRFrom.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold);
		this._lblDTRFrom.ForeColor = System.Drawing.Color.Black;
		this._lblDTRFrom.Location = new System.Drawing.Point(18, 22);
		this._lblDTRFrom.Name = "lblDTRFrom";
		this._lblDTRFrom.Size = new System.Drawing.Size(41, 17);
		this._lblDTRFrom.TabIndex = 151;
		this._lblDTRFrom.Text = "From";
		this._lblDTRFrom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblDTRTo.BackColor = System.Drawing.Color.Transparent;
		this._lblDTRTo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold);
		this._lblDTRTo.ForeColor = System.Drawing.Color.Black;
		this._lblDTRTo.Location = new System.Drawing.Point(160, 22);
		this._lblDTRTo.Name = "lblDTRTo";
		this._lblDTRTo.Size = new System.Drawing.Size(30, 17);
		this._lblDTRTo.TabIndex = 150;
		this._lblDTRTo.Text = "To";
		this._lblDTRTo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._dtpDTRTo.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDTRTo.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpDTRTo.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpDTRTo.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpDTRTo.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpDTRTo.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpDTRTo.CustomFormat = "MM/dd/yyyy";
		this._dtpDTRTo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDTRTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpDTRTo.Location = new System.Drawing.Point(196, 21);
		this._dtpDTRTo.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
		this._dtpDTRTo.Name = "dtpDTRTo";
		this._dtpDTRTo.Size = new System.Drawing.Size(90, 23);
		this._dtpDTRTo.TabIndex = 148;
		this._dtpDTRTo.Value = new System.DateTime(2017, 10, 19, 0, 0, 0, 0);
		this._dtpDTRFrom.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDTRFrom.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpDTRFrom.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpDTRFrom.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpDTRFrom.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpDTRFrom.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpDTRFrom.CustomFormat = "MM/dd/yyyy";
		this._dtpDTRFrom.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDTRFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpDTRFrom.Location = new System.Drawing.Point(64, 21);
		this._dtpDTRFrom.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
		this._dtpDTRFrom.Name = "dtpDTRFrom";
		this._dtpDTRFrom.Size = new System.Drawing.Size(90, 23);
		this._dtpDTRFrom.TabIndex = 147;
		this._dtpDTRFrom.Value = new System.DateTime(2017, 10, 19, 0, 0, 0, 0);
		this._cmbEEMR.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbEEMR.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbEEMR.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbEEMR.DisplayMember = "eemr";
		this._cmbEEMR.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbEEMR.Enabled = false;
		this._cmbEEMR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbEEMR.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbEEMR.ForeColor = System.Drawing.Color.Black;
		this._cmbEEMR.Location = new System.Drawing.Point(169, 176);
		this._cmbEEMR.Name = "cmbEEMR";
		this._cmbEEMR.Size = new System.Drawing.Size(90, 23);
		this._cmbEEMR.TabIndex = 139;
		this._cmbEEMR.ValueMember = "salary_name";
		this._cmbEEMR.Visible = false;
		this._cmbSalaryType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbSalaryType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbSalaryType.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbSalaryType.DisplayMember = "type";
		this._cmbSalaryType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbSalaryType.Enabled = false;
		this._cmbSalaryType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbSalaryType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbSalaryType.ForeColor = System.Drawing.Color.Black;
		this._cmbSalaryType.Location = new System.Drawing.Point(108, 176);
		this._cmbSalaryType.Name = "cmbSalaryType";
		this._cmbSalaryType.Size = new System.Drawing.Size(55, 23);
		this._cmbSalaryType.TabIndex = 138;
		this._cmbSalaryType.ValueMember = "salary_name";
		this._cmbSalaryType.Visible = false;
		this._cmbSalary.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbSalary.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbSalary.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbSalary.DisplayMember = "salary";
		this._cmbSalary.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbSalary.Enabled = false;
		this._cmbSalary.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbSalary.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbSalary.ForeColor = System.Drawing.Color.Black;
		this._cmbSalary.Location = new System.Drawing.Point(12, 176);
		this._cmbSalary.Name = "cmbSalary";
		this._cmbSalary.Size = new System.Drawing.Size(90, 23);
		this._cmbSalary.TabIndex = 137;
		this._cmbSalary.ValueMember = "salary_name";
		this._cmbSalary.Visible = false;
		this._cmbMWE.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbMWE.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbMWE.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbMWE.DisplayMember = "mwe";
		this._cmbMWE.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbMWE.Enabled = false;
		this._cmbMWE.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbMWE.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbMWE.ForeColor = System.Drawing.Color.Black;
		this._cmbMWE.Location = new System.Drawing.Point(233, 147);
		this._cmbMWE.Name = "cmbMWE";
		this._cmbMWE.Size = new System.Drawing.Size(55, 23);
		this._cmbMWE.TabIndex = 135;
		this._cmbMWE.ValueMember = "salary_name";
		this._cmbMWE.Visible = false;
		this._cmbSalaryDetail.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbSalaryDetail.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbSalaryDetail.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbSalaryDetail.DisplayMember = "salary_name";
		this._cmbSalaryDetail.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbSalaryDetail.Enabled = false;
		this._cmbSalaryDetail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbSalaryDetail.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbSalaryDetail.ForeColor = System.Drawing.Color.Black;
		this._cmbSalaryDetail.Location = new System.Drawing.Point(12, 147);
		this._cmbSalaryDetail.Name = "cmbSalaryDetail";
		this._cmbSalaryDetail.Size = new System.Drawing.Size(120, 23);
		this._cmbSalaryDetail.TabIndex = 133;
		this._cmbSalaryDetail.ValueMember = "salary_name";
		this._cmbSalaryDetail.Visible = false;
		this._cmbCOLA.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbCOLA.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbCOLA.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbCOLA.DisplayMember = "cola";
		this._cmbCOLA.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbCOLA.Enabled = false;
		this._cmbCOLA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbCOLA.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbCOLA.ForeColor = System.Drawing.Color.Black;
		this._cmbCOLA.Location = new System.Drawing.Point(137, 147);
		this._cmbCOLA.Name = "cmbCOLA";
		this._cmbCOLA.Size = new System.Drawing.Size(90, 23);
		this._cmbCOLA.TabIndex = 134;
		this._cmbCOLA.ValueMember = "salary_name";
		this._cmbCOLA.Visible = false;
		this._cmbDayType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbDayType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbDayType.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbDayType.DisplayMember = "name";
		this._cmbDayType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbDayType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbDayType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbDayType.ForeColor = System.Drawing.Color.Black;
		this._cmbDayType.Location = new System.Drawing.Point(294, 147);
		this._cmbDayType.Name = "cmbDayType";
		this._cmbDayType.Size = new System.Drawing.Size(52, 23);
		this._cmbDayType.TabIndex = 140;
		this._cmbDayType.ValueMember = "code";
		this._cmbDayType.Visible = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(332, 193);
		base.Controls.Add(this._pnlData);
		base.Controls.Add(this._cmbDayType);
		base.Controls.Add(this._cmbEEMR);
		base.Controls.Add(this._cmbSalaryType);
		base.Controls.Add(this._cmbSalary);
		base.Controls.Add(this._cmbMWE);
		base.Controls.Add(this._cmbSalaryDetail);
		base.Controls.Add(this._cmbCOLA);
		base.Name = "frmTSDTRDownload";
		base.Controls.SetChildIndex(this._cmbCOLA, 0);
		base.Controls.SetChildIndex(this._cmbSalaryDetail, 0);
		base.Controls.SetChildIndex(this._cmbMWE, 0);
		base.Controls.SetChildIndex(this._cmbSalary, 0);
		base.Controls.SetChildIndex(this._cmbSalaryType, 0);
		base.Controls.SetChildIndex(this._cmbEEMR, 0);
		base.Controls.SetChildIndex(this._cmbDayType, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		this._pnlData.ResumeLayout(false);
		base.ResumeLayout(false);
	}

	public void PassDS(ref DataSet myGrid)
	{
		myDSGrid = myGrid;
	}

	public void PassLeaveDS(ref DataSet myGrid)
	{
		myLeaveDSGrid = myGrid;
	}

	private int CheckEmployed(DateTime datDateDay)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = " Select [start_date] FROM Employee_Employment WHERE status = 'O' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND '" + Strings.Format(datDateDay, "MM/dd/yyyy") + "' BETWEEN [start_date] AND end_date";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		int result = (sqlDataReader.Read() ? 1 : 0);
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	private int CheckFailPayslip(DateTime datFrom, DateTime datTo, double dblEmployeeCode)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT PaySlip.payslip_no FROM PaySlip INNER JOIN PaySlip_Detail ON PaySlip.payslip_no = PaySlip_Detail.payslip_no WHERE '" + Strings.Format(datFrom, "MM/dd/yyyy") + "' <= to_date And '" + Strings.Format(datTo, "MM/dd/yyyy") + "' >= from_date AND employee_code = " + Conversions.ToString(dblEmployeeCode);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		int result = ((!sqlDataReader.Read()) ? 1 : 0);
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	private void ChangeSalaryCombo(DateTime datHereDate)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = " SELECT TOP 1 RTRIM(CONVERT(varchar(30), salary, 1)) + ' ' + RTRIM(type) AS salary_name FROM Employee_Salary_Rate WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [date] <= '" + Strings.Format(datHereDate, "MM/dd/yyyy") + "' ORDER BY [date] DESC";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			cmbSalaryDetail.SelectedValue = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0));
		}
		sqlDataReader.Close();
		sqlConnection.Close();
	}

	private void CheckPassHoliday(DateTime datHereDate, ref bool blnPreviousHoliday, ref bool blnNextHoliday)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = "SELECT [date], basic_min, ot_min, nd_min, ndot_min, absent_min, tag FROM ZZ_DTR WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [date] = '" + Strings.Format(datHereDate.AddDays(-1.0), "MM/dd/yyyy") + "' ORDER BY [date]";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			if (Operators.ConditionalCompareObjectEqual(sqlDataReader.GetValue(6), "D", TextCompare: false))
			{
				blnPreviousHoliday = true;
			}
			else if (Conversions.ToBoolean(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.CompareObjectGreater(sqlDataReader.GetValue(1), 0, TextCompare: false), Operators.CompareObjectGreater(sqlDataReader.GetValue(2), 0, TextCompare: false)), Operators.CompareObjectGreater(sqlDataReader.GetValue(3), 0, TextCompare: false)), Operators.CompareObjectGreater(sqlDataReader.GetValue(4), 0, TextCompare: false))))
			{
				blnPreviousHoliday = true;
			}
			else
			{
				blnPreviousHoliday = false;
			}
		}
		else
		{
			blnPreviousHoliday = true;
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT [date], basic_min, ot_min, nd_min, ndot_min, absent_min, tag FROM ZZ_DTR WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [date] = '" + Strings.Format(datHereDate.AddDays(1.0), "MM/dd/yyyy") + "' ORDER BY [date]";
		sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			if (Operators.ConditionalCompareObjectEqual(sqlDataReader.GetValue(6), "D", TextCompare: false))
			{
				blnNextHoliday = true;
			}
			else if (Conversions.ToBoolean(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.CompareObjectGreater(sqlDataReader.GetValue(1), 0, TextCompare: false), Operators.CompareObjectGreater(sqlDataReader.GetValue(2), 0, TextCompare: false)), Operators.CompareObjectGreater(sqlDataReader.GetValue(3), 0, TextCompare: false)), Operators.CompareObjectGreater(sqlDataReader.GetValue(4), 0, TextCompare: false))))
			{
				blnNextHoliday = true;
			}
			else
			{
				blnNextHoliday = false;
			}
		}
		else
		{
			blnNextHoliday = true;
		}
		sqlDataReader.Close();
		sqlConnection.Close();
	}

	private void FillSalaryRateCombo()
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		new SqlDataAdapter();
		DataSet dataSet = new DataSet();
		new SqlDataAdapter("DECLARE @salary_date DATE SET @salary_date = CONVERT(date, '12/31/9999')  DECLARE @compare_date DATE SET @compare_date = CONVERT(date, '" + Strings.Format(datSetEnd.AddDays(1.0), "MM/dd/yyyy") + "')  DECLARE @intRow INTEGER SET @intRow = 0  WHILE @salary_date > '" + Strings.Format(datSetBegin, "MM/dd/yyyy") + "'  BEGIN      SELECT TOP 1 @salary_date = [date] FROM Employee_Salary_Rate WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + " And [date] < @compare_date ORDER BY [date] DESC      IF @@ROWCOUNT = 0          SET @salary_date = '01/01/0001'      ELSE          BEGIN              SET @compare_date = @salary_date             SET @intRow = @intRow + 1         END END SELECT TOP (@intRow) salary, type, eemr, cola, mwe, RTRIM(CONVERT(varchar(30), salary, 1)) + ' ' + RTRIM(type) AS salary_name FROM Employee_Salary_Rate WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [date] <= '" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' ORDER BY [date] DESC ", selectConnection).Fill(dataSet, "Salary_Rate");
		cmbSalaryDetail.DataSource = dataSet.Tables["Salary_Rate"];
		cmbSalary.DataSource = dataSet.Tables["Salary_Rate"];
		cmbSalaryType.DataSource = dataSet.Tables["Salary_Rate"];
		cmbEEMR.DataSource = dataSet.Tables["Salary_Rate"];
		cmbCOLA.DataSource = dataSet.Tables["Salary_Rate"];
		cmbMWE.DataSource = dataSet.Tables["Salary_Rate"];
	}

	private void GetAnnualLeaveEntitlementDTR()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		int num = 0;
		double num2 = 0.0;
		double num3 = 0.0;
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = "SELECT TOP 1 leave_day FROM Employee_Leave WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + " AND Year([date]) <= " + Conversions.ToString(intCurrentYear) + " ORDER BY [date] DESC";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			intAllowedLeaveWithPay = Conversions.ToInteger(sqlDataReader.GetValue(0));
			blnNoDeclarationLeaveWithPay = true;
		}
		else
		{
			intAllowedLeaveWithPay = 0;
			blnNoDeclarationLeaveWithPay = false;
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT SUM(leave_hour) FROM Payroll_Leave INNER JOIN Payroll ON Payroll_Leave.ref_code = Payroll.ref_code WHERE Payroll.employee_code = " + Conversions.ToString(intEmployeeCode) + " AND period_year = " + Conversions.ToString(intCurrentYear) + " AND period_month <> " + Conversions.ToString(intCurrentMonth) + " AND benefit_code = " + Conversions.ToString(1) + " AND leave_with_pay = 'Y'";
		sqlDataReader = sqlCommand.ExecuteReader();
		checked
		{
			if (sqlDataReader.Read())
			{
				num = (int)Math.Round(modFunctions.GetCompanyHour());
				num2 = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)))) ? Conversions.ToDouble(Strings.Format(Operators.DivideObject(sqlDataReader.GetValue(0), num), "###.##")) : 0.0);
			}
			else
			{
				num2 = 0.0;
			}
			sqlDataReader.Close();
			sqlCommand.CommandText = "SELECT SUM(leave_hour) FROM Off_Payroll_Leave INNER JOIN Off_Payroll ON Off_Payroll_Leave.ref_code = Off_Payroll.ref_code WHERE Off_Payroll.employee_code = " + Conversions.ToString(intEmployeeCode) + " AND period_year = " + Conversions.ToString(intCurrentYear) + " AND benefit_code = " + Conversions.ToString(1) + " AND leave_with_pay = 'Y'";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				num = (int)Math.Round(modFunctions.GetCompanyHour());
				num3 = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)))) ? Conversions.ToDouble(Strings.Format(Operators.DivideObject(sqlDataReader.GetValue(0), num), "###.##")) : 0.0);
			}
			else
			{
				num3 = 0.0;
			}
			sqlDataReader.Close();
			intClaimedLeaveWithPay = Conversions.ToInteger(Strings.Format(num2 + num3, "###.##"));
			sqlConnection.Close();
		}
	}

	private void InsertAttendance(DateTime datCurrentLoadDate, int intDayType, double dblBasic, double dblAbsent)
	{
		object[] array = new object[5];
		DataTable dataTable = myDSGrid.Tables["Payroll_Attendance"];
		cmbDayType.SelectedValue = intDayType;
		array[0] = intFormNo;
		array[1] = Strings.Format(datCurrentLoadDate, "MM/dd/yyyy");
		array[2] = cmbSalary.Text;
		array[3] = cmbSalaryType.Text;
		array[4] = RuntimeHelpers.GetObjectValue(cmbDayType.SelectedValue);
		DataRow dataRow = dataTable.Rows.Find(array);
		if (dataRow == null)
		{
			dataRow = dataTable.NewRow();
			dataRow["ref_code"] = intFormNo;
			dataRow["date_day"] = Strings.Format(datCurrentLoadDate, "MM/dd/yyyy");
			dataRow["salary"] = cmbSalary.Text;
			dataRow["salary_type"] = cmbSalaryType.Text;
			dataRow["salary_name"] = RuntimeHelpers.GetObjectValue(cmbSalaryDetail.SelectedValue);
			dataRow["eemr"] = cmbEEMR.Text;
			dataRow["cola"] = cmbCOLA.Text;
			dataRow["MWE"] = cmbMWE.Text;
			dataRow["day_type_code"] = RuntimeHelpers.GetObjectValue(cmbDayType.SelectedValue);
			dataRow["day_type_name"] = cmbDayType.Text;
			dataRow["absent"] = Strings.Format(dblAbsent / 60.0, "#,##0.0000");
			dataRow["present"] = Strings.Format(dblBasic / 60.0, "#,##0.0000");
			dataRow["tardiness_minute"] = 0;
			dataRow["tardiness"] = 0;
			dataRow["undertime"] = 0;
			dataTable.Rows.Add(dataRow);
		}
	}

	public override void ProcessOK()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		SqlConnection sqlConnection2 = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand2 = new SqlCommand();
		_ = new object[5];
		string text = "";
		string[] array = new string[5]
		{
			Conversions.ToString(0),
			Conversions.ToString(0),
			Conversions.ToString(0),
			Conversions.ToString(0),
			Conversions.ToString(0)
		};
		string[] array2 = new string[4]
		{
			Conversions.ToString(1),
			Conversions.ToString(9),
			Conversions.ToString(17),
			Conversions.ToString(25)
		};
		string[] array3 = new string[4]
		{
			Conversions.ToString(2),
			Conversions.ToString(10),
			Conversions.ToString(18),
			Conversions.ToString(26)
		};
		string[] array4 = new string[4]
		{
			Conversions.ToString(3),
			Conversions.ToString(11),
			Conversions.ToString(19),
			Conversions.ToString(27)
		};
		string[] array5 = new string[4]
		{
			Conversions.ToString(5),
			Conversions.ToString(13),
			Conversions.ToString(21),
			Conversions.ToString(29)
		};
		string[] array6 = new string[4]
		{
			Conversions.ToString(4),
			Conversions.ToString(12),
			Conversions.ToString(20),
			Conversions.ToString(28)
		};
		string[] array7 = new string[4]
		{
			Conversions.ToString(6),
			Conversions.ToString(14),
			Conversions.ToString(22),
			Conversions.ToString(30)
		};
		string[] array8 = new string[4]
		{
			Conversions.ToString(7),
			Conversions.ToString(15),
			Conversions.ToString(23),
			Conversions.ToString(31)
		};
		string[] array9 = new string[4]
		{
			Conversions.ToString(8),
			Conversions.ToString(16),
			Conversions.ToString(24),
			Conversions.ToString(32)
		};
		string[] array10 = new string[4]
		{
			Conversions.ToString(33),
			Conversions.ToString(35),
			Conversions.ToString(37),
			Conversions.ToString(39)
		};
		string[] array11 = new string[4]
		{
			Conversions.ToString(34),
			Conversions.ToString(36),
			Conversions.ToString(38),
			Conversions.ToString(40)
		};
		string[] array12 = new string[4] { "Y", strDailyOT, strDailyND, strDailyNDOT };
		string[] array13 = new string[4] { "Y", strMonthOT, strMonthND, strMonthNDOT };
		string text2 = "";
		blnPass = true;
		ValidateDTRData();
		DataTable dataTable = myDSGrid.Tables["Payroll_Attendance"];
		if (blnPass && dataTable.Select("date_day >= '" + Strings.Format(dtpDTRFrom.Value, "MM/dd/yyyy") + "' AND date_day <= '" + Strings.Format(dtpDTRTo.Value, "MM/dd/yyyy") + "'", "").Length > 0)
		{
			blnPass = false;
			Interaction.MsgBox("DATE HAS DATA. MAKE SURE THERE IS NO DATA");
		}
		if (!blnPass)
		{
			return;
		}
		checked
		{
			int num = intAllowedLeaveWithPay - intClaimedLeaveWithPay;
			sqlCommand.Connection = sqlConnection;
			sqlCommand2.Connection = sqlConnection2;
			sqlConnection.Open();
			sqlConnection2.Open();
			sqlCommand.CommandText = "SELECT [date], basic_min, ot_min, nd_min, ndot_min, absent_min, tag FROM ZZ_DTR WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [date] BETWEEN '" + Strings.Format(dtpDTRFrom.Value, "MM/dd/yyyy") + "' AND '" + Strings.Format(dtpDTRTo.Value, "MM/dd/yyyy") + "' ORDER BY [date]";
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				bool blnPreviousHoliday = default;
				bool blnNextHoliday = default;
				do
				{
					bool flag = true;
					sqlCommand2.CommandText = "SELECT ZZ_Holiday.day_type_code FROM ZZ_Calendar INNER JOIN ZZ_Holiday ON ZZ_Calendar.holiday_code = ZZ_Holiday.code WHERE date_day = '" + Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)), "MM/dd/yyyy") + "'";
					SqlDataReader sqlDataReader2 = sqlCommand2.ExecuteReader();
					int num2 = (sqlDataReader2.Read() ? Conversions.ToInteger(sqlDataReader2.GetValue(0)) : 0);
					sqlDataReader2.Close();
					DateTime dateTime = Conversions.ToDate(sqlDataReader.GetValue(0));
					int num3 = 0;
					do
					{
						array[num3] = Conversions.ToString(sqlDataReader.GetValue(num3 + 1));
						num3++;
					}
					while (num3 <= 4);
					text = Conversions.ToString(sqlDataReader.GetValue(6));
					if (CheckEmployed(dateTime) == 0)
					{
						flag = false;
						text2 += modMessagesReturn.EmployedNotError(strEmployeeName, Strings.Format(dateTime, "MM/dd/yyyy"));
					}
					if (CheckFailPayslip(dateTime, dateTime, intEmployeeCode) == 0)
					{
						flag = false;
						text2 += modMessagesReturn.PayslipExistError(Strings.Format(dateTime, "MM/dd/yyyy"));
					}
					if (!flag)
					{
						continue;
					}
					ChangeSalaryCombo(dateTime);
					CheckPassHoliday(dateTime, ref blnPreviousHoliday, ref blnNextHoliday);
					if ((Operators.CompareString(text, "R", TextCompare: false) == 0) | (Operators.CompareString(text, "N", TextCompare: false) == 0))
					{
						switch (num2)
						{
						case 0:
						{
							if (Operators.CompareString(text, "N", TextCompare: false) == 0)
							{
								int num8 = 0;
								do
								{
									if (Conversions.ToDouble(array[num8]) > 0.0)
									{
										if (num8 == 0)
										{
											InsertAttendance(dateTime, Conversions.ToInteger(array2[num8]), Conversions.ToDouble(array[num8]), Conversions.ToDouble(array[4]));
										}
										else
										{
											string left5 = cmbSalaryType.Text;
											if (Operators.CompareString(left5, "D", TextCompare: false) != 0)
											{
												if (Operators.CompareString(left5, "M", TextCompare: false) == 0 && Operators.CompareString(array13[num8], "Y", TextCompare: false) == 0)
												{
													InsertAttendance(dateTime, Conversions.ToInteger(array2[num8]), Conversions.ToDouble(array[num8]), 0.0);
												}
											}
											else if (Operators.CompareString(array12[num8], "Y", TextCompare: false) == 0)
											{
												InsertAttendance(dateTime, Conversions.ToInteger(array2[num8]), Conversions.ToDouble(array[num8]), 0.0);
											}
										}
									}
									num8++;
								}
								while (num8 <= 3);
								break;
							}
							int num9 = 0;
							do
							{
								if (Conversions.ToDouble(array[num9]) > 0.0)
								{
									if (num9 == 0)
									{
										InsertAttendance(dateTime, Conversions.ToInteger(array3[num9]), Conversions.ToDouble(array[num9]), Conversions.ToDouble(array[4]));
									}
									else
									{
										string left6 = cmbSalaryType.Text;
										if (Operators.CompareString(left6, "D", TextCompare: false) != 0)
										{
											if (Operators.CompareString(left6, "M", TextCompare: false) == 0 && Operators.CompareString(array13[num9], "Y", TextCompare: false) == 0)
											{
												InsertAttendance(dateTime, Conversions.ToInteger(array3[num9]), Conversions.ToDouble(array[num9]), 0.0);
											}
										}
										else if (Operators.CompareString(array12[num9], "Y", TextCompare: false) == 0)
										{
											InsertAttendance(dateTime, Conversions.ToInteger(array3[num9]), Conversions.ToDouble(array[num9]), 0.0);
										}
									}
								}
								num9++;
							}
							while (num9 <= 3);
							break;
						}
						case 3:
						{
							if (Operators.CompareString(text, "N", TextCompare: false) == 0)
							{
								int num10 = 0;
								do
								{
									if (Conversions.ToDouble(array[num10]) > 0.0)
									{
										switch (num10)
										{
										case 0:
											InsertAttendance(dateTime, Conversions.ToInteger(array4[num10]), Conversions.ToDouble(array[num10]), 0.0);
											if (Operators.CompareString(strCompanySpecialHoliday, "O", TextCompare: false) == 0)
											{
												InsertAttendance(dateTime, Conversions.ToInteger(array2[num10]), Conversions.ToDouble(array[num10]), Conversions.ToDouble(array[4]));
											}
											break;
										case 2:
										{
											if (Operators.CompareString(strCompanySpecialHoliday, "O", TextCompare: false) != 0)
											{
												break;
											}
											string left8 = cmbSalaryType.Text;
											if (Operators.CompareString(left8, "D", TextCompare: false) != 0)
											{
												if (Operators.CompareString(left8, "M", TextCompare: false) == 0 && Operators.CompareString(array13[num10], "Y", TextCompare: false) == 0)
												{
													InsertAttendance(dateTime, Conversions.ToInteger(array4[num10]), Conversions.ToDouble(array[num10]), 0.0);
												}
											}
											else if (Operators.CompareString(array12[num10], "Y", TextCompare: false) == 0)
											{
												InsertAttendance(dateTime, Conversions.ToInteger(array4[num10]), Conversions.ToDouble(array[num10]), 0.0);
											}
											break;
										}
										default:
										{
											string left7 = cmbSalaryType.Text;
											if (Operators.CompareString(left7, "D", TextCompare: false) != 0)
											{
												if (Operators.CompareString(left7, "M", TextCompare: false) == 0 && Operators.CompareString(array13[num10], "Y", TextCompare: false) == 0)
												{
													InsertAttendance(dateTime, Conversions.ToInteger(array4[num10]), Conversions.ToDouble(array[num10]), 0.0);
												}
											}
											else if (Operators.CompareString(array12[num10], "Y", TextCompare: false) == 0)
											{
												InsertAttendance(dateTime, Conversions.ToInteger(array4[num10]), Conversions.ToDouble(array[num10]), 0.0);
											}
											break;
										}
										}
									}
									num10++;
								}
								while (num10 <= 3);
								break;
							}
							int num11 = 0;
							do
							{
								if (Conversions.ToDouble(array[num11]) > 0.0)
								{
									if (num11 == 0)
									{
										InsertAttendance(dateTime, Conversions.ToInteger(array5[num11]), Conversions.ToDouble(array[num11]), 0.0);
									}
									else
									{
										string left9 = cmbSalaryType.Text;
										if (Operators.CompareString(left9, "D", TextCompare: false) != 0)
										{
											if (Operators.CompareString(left9, "M", TextCompare: false) == 0 && Operators.CompareString(array13[num11], "Y", TextCompare: false) == 0)
											{
												InsertAttendance(dateTime, Conversions.ToInteger(array5[num11]), Conversions.ToDouble(array[num11]), 0.0);
											}
										}
										else if (Operators.CompareString(array12[num11], "Y", TextCompare: false) == 0)
										{
											InsertAttendance(dateTime, Conversions.ToInteger(array5[num11]), Conversions.ToDouble(array[num11]), 0.0);
										}
									}
								}
								num11++;
							}
							while (num11 <= 3);
							break;
						}
						case 4:
						{
							if (Operators.CompareString(text, "N", TextCompare: false) == 0)
							{
								int num12 = 0;
								do
								{
									if (Conversions.ToDouble(array[num12]) > 0.0)
									{
										if (num12 == 0)
										{
											if (blnPreviousHoliday & blnNextHoliday)
											{
												InsertAttendance(dateTime, Conversions.ToInteger(array6[num12]), Conversions.ToDouble(array[num12]), 0.0);
											}
											InsertAttendance(dateTime, Conversions.ToInteger(array2[num12]), Conversions.ToDouble(array[num12]), Conversions.ToDouble(array[4]));
										}
										else
										{
											string left10 = cmbSalaryType.Text;
											if (Operators.CompareString(left10, "D", TextCompare: false) != 0)
											{
												if (Operators.CompareString(left10, "M", TextCompare: false) == 0 && Operators.CompareString(array13[num12], "Y", TextCompare: false) == 0 && (blnPreviousHoliday & blnNextHoliday))
												{
													InsertAttendance(dateTime, Conversions.ToInteger(array6[num12]), Conversions.ToDouble(array[num12]), 0.0);
												}
											}
											else if (Operators.CompareString(array12[num12], "Y", TextCompare: false) == 0 && (blnPreviousHoliday & blnNextHoliday))
											{
												InsertAttendance(dateTime, Conversions.ToInteger(array6[num12]), Conversions.ToDouble(array[num12]), 0.0);
											}
										}
									}
									num12++;
								}
								while (num12 <= 3);
								break;
							}
							int num13 = 0;
							do
							{
								if (Conversions.ToDouble(array[num13]) > 0.0)
								{
									if (num13 == 0)
									{
										if (blnPreviousHoliday & blnNextHoliday)
										{
											InsertAttendance(dateTime, Conversions.ToInteger(array7[num13]), Conversions.ToDouble(array[num13]), 0.0);
										}
										else
										{
											InsertAttendance(dateTime, Conversions.ToInteger(array3[num13]), Conversions.ToDouble(array[num13]), 0.0);
										}
									}
									else
									{
										string left11 = cmbSalaryType.Text;
										if (Operators.CompareString(left11, "D", TextCompare: false) != 0)
										{
											if (Operators.CompareString(left11, "M", TextCompare: false) == 0 && Operators.CompareString(array13[num13], "Y", TextCompare: false) == 0)
											{
												if (blnPreviousHoliday & blnNextHoliday)
												{
													InsertAttendance(dateTime, Conversions.ToInteger(array7[num13]), Conversions.ToDouble(array[num13]), 0.0);
												}
												else
												{
													InsertAttendance(dateTime, Conversions.ToInteger(array3[num13]), Conversions.ToDouble(array[num13]), 0.0);
												}
											}
										}
										else if (Operators.CompareString(array12[num13], "Y", TextCompare: false) == 0)
										{
											if (blnPreviousHoliday & blnNextHoliday)
											{
												InsertAttendance(dateTime, Conversions.ToInteger(array7[num13]), Conversions.ToDouble(array[num13]), 0.0);
											}
											else
											{
												InsertAttendance(dateTime, Conversions.ToInteger(array3[num13]), Conversions.ToDouble(array[num13]), 0.0);
											}
										}
									}
								}
								num13++;
							}
							while (num13 <= 3);
							break;
						}
						case 7:
						{
							if (Operators.CompareString(text, "N", TextCompare: false) == 0)
							{
								int num6 = 0;
								do
								{
									if (Conversions.ToDouble(array[num6]) > 0.0)
									{
										if (num6 == 0)
										{
											if (blnPreviousHoliday & blnNextHoliday)
											{
												InsertAttendance(dateTime, Conversions.ToInteger(array8[num6]), Conversions.ToDouble(array[num6]), 0.0);
											}
											InsertAttendance(dateTime, Conversions.ToInteger(array2[num6]), Conversions.ToDouble(array[num6]), Conversions.ToDouble(array[4]));
										}
										else
										{
											string left3 = cmbSalaryType.Text;
											if (Operators.CompareString(left3, "D", TextCompare: false) != 0)
											{
												if (Operators.CompareString(left3, "M", TextCompare: false) == 0 && Operators.CompareString(array13[num6], "Y", TextCompare: false) == 0 && (blnPreviousHoliday & blnNextHoliday))
												{
													InsertAttendance(dateTime, Conversions.ToInteger(array8[num6]), Conversions.ToDouble(array[num6]), 0.0);
												}
											}
											else if (Operators.CompareString(array12[num6], "Y", TextCompare: false) == 0 && (blnPreviousHoliday & blnNextHoliday))
											{
												InsertAttendance(dateTime, Conversions.ToInteger(array8[num6]), Conversions.ToDouble(array[num6]), 0.0);
											}
										}
									}
									num6++;
								}
								while (num6 <= 3);
								break;
							}
							int num7 = 0;
							do
							{
								if (Conversions.ToDouble(array[num7]) > 0.0)
								{
									if (num7 == 0)
									{
										if (blnPreviousHoliday & blnNextHoliday)
										{
											InsertAttendance(dateTime, Conversions.ToInteger(array9[num7]), Conversions.ToDouble(array[num7]), 0.0);
										}
										else
										{
											InsertAttendance(dateTime, Conversions.ToInteger(array3[num7]), Conversions.ToDouble(array[num7]), 0.0);
										}
									}
									else
									{
										string left4 = cmbSalaryType.Text;
										if (Operators.CompareString(left4, "D", TextCompare: false) != 0)
										{
											if (Operators.CompareString(left4, "M", TextCompare: false) == 0 && Operators.CompareString(array13[num7], "Y", TextCompare: false) == 0)
											{
												if (blnPreviousHoliday & blnNextHoliday)
												{
													InsertAttendance(dateTime, Conversions.ToInteger(array9[num7]), Conversions.ToDouble(array[num7]), 0.0);
												}
												else
												{
													InsertAttendance(dateTime, Conversions.ToInteger(array3[num7]), Conversions.ToDouble(array[num7]), 0.0);
												}
											}
										}
										else if (Operators.CompareString(array12[num7], "Y", TextCompare: false) == 0)
										{
											if (blnPreviousHoliday & blnNextHoliday)
											{
												InsertAttendance(dateTime, Conversions.ToInteger(array9[num7]), Conversions.ToDouble(array[num7]), 0.0);
											}
											else
											{
												InsertAttendance(dateTime, Conversions.ToInteger(array3[num7]), Conversions.ToDouble(array[num7]), 0.0);
											}
										}
									}
								}
								num7++;
							}
							while (num7 <= 3);
							break;
						}
						case 33:
						{
							if (Operators.CompareString(text, "N", TextCompare: false) == 0)
							{
								int num4 = 0;
								do
								{
									if (Conversions.ToDouble(array[num4]) > 0.0)
									{
										if (num4 == 0)
										{
											if (blnPreviousHoliday & blnNextHoliday)
											{
												InsertAttendance(dateTime, Conversions.ToInteger(array10[num4]), Conversions.ToDouble(array[num4]), 0.0);
											}
											else
											{
												InsertAttendance(dateTime, Conversions.ToInteger(array4[num4]), Conversions.ToDouble(array[num4]), 0.0);
											}
											InsertAttendance(dateTime, Conversions.ToInteger(array2[num4]), Conversions.ToDouble(array[num4]), Conversions.ToDouble(array[4]));
										}
										else
										{
											string left = cmbSalaryType.Text;
											if (Operators.CompareString(left, "D", TextCompare: false) != 0)
											{
												if (Operators.CompareString(left, "M", TextCompare: false) == 0 && Operators.CompareString(array13[num4], "Y", TextCompare: false) == 0)
												{
													if (blnPreviousHoliday & blnNextHoliday)
													{
														InsertAttendance(dateTime, Conversions.ToInteger(array10[num4]), Conversions.ToDouble(array[num4]), 0.0);
													}
													else
													{
														InsertAttendance(dateTime, Conversions.ToInteger(array4[num4]), Conversions.ToDouble(array[num4]), 0.0);
													}
												}
											}
											else if (Operators.CompareString(array12[num4], "Y", TextCompare: false) == 0)
											{
												if (blnPreviousHoliday & blnNextHoliday)
												{
													InsertAttendance(dateTime, Conversions.ToInteger(array10[num4]), Conversions.ToDouble(array[num4]), 0.0);
												}
												else
												{
													InsertAttendance(dateTime, Conversions.ToInteger(array4[num4]), Conversions.ToDouble(array[num4]), 0.0);
												}
											}
										}
									}
									num4++;
								}
								while (num4 <= 3);
								break;
							}
							int num5 = 0;
							do
							{
								if (Conversions.ToDouble(array[num5]) > 0.0)
								{
									if (num5 == 0)
									{
										if (blnPreviousHoliday & blnNextHoliday)
										{
											InsertAttendance(dateTime, Conversions.ToInteger(array11[num5]), Conversions.ToDouble(array[num5]), 0.0);
										}
										else
										{
											InsertAttendance(dateTime, Conversions.ToInteger(array5[num5]), Conversions.ToDouble(array[num5]), 0.0);
										}
									}
									else
									{
										string left2 = cmbSalaryType.Text;
										if (Operators.CompareString(left2, "D", TextCompare: false) != 0)
										{
											if (Operators.CompareString(left2, "M", TextCompare: false) == 0 && Operators.CompareString(array13[num5], "Y", TextCompare: false) == 0)
											{
												if (blnPreviousHoliday & blnNextHoliday)
												{
													InsertAttendance(dateTime, Conversions.ToInteger(array11[num5]), Conversions.ToDouble(array[num5]), 0.0);
												}
												else
												{
													InsertAttendance(dateTime, Conversions.ToInteger(array5[num5]), Conversions.ToDouble(array[num5]), 0.0);
												}
											}
										}
										else if (Operators.CompareString(array12[num5], "Y", TextCompare: false) == 0)
										{
											if (blnPreviousHoliday & blnNextHoliday)
											{
												InsertAttendance(dateTime, Conversions.ToInteger(array11[num5]), Conversions.ToDouble(array[num5]), 0.0);
											}
											else
											{
												InsertAttendance(dateTime, Conversions.ToInteger(array5[num5]), Conversions.ToDouble(array[num5]), 0.0);
											}
										}
									}
								}
								num5++;
							}
							while (num5 <= 3);
							break;
						}
						}
						continue;
					}
					switch (text)
					{
					case "L":
						InsertAttendance(dateTime, 1, 0.0, 480.0);
						if (num <= 0)
						{
							break;
						}
						switch (num2)
						{
						case 4:
							if (Operators.CompareString(strCompanyRegularHolidayDayOff, "Y", TextCompare: false) == 0 && (blnPreviousHoliday & blnNextHoliday))
							{
								InsertAttendance(dateTime, 4, 480.0, 0.0);
							}
							break;
						case 7:
							if (Operators.CompareString(strCompanyDoubleHolidayDayOff, "Y", TextCompare: false) == 0 && (blnPreviousHoliday & blnNextHoliday))
							{
								InsertAttendance(dateTime, 7, 480.0, 0.0);
							}
							break;
						}
						break;
					case "W":
						InsertAttendance(dateTime, 1, 0.0, 480.0);
						break;
					case "D":
						switch (num2)
						{
						case 4:
							if (Operators.CompareString(strCompanyRegularHolidayDayOff, "Y", TextCompare: false) == 0 && (blnPreviousHoliday & blnNextHoliday))
							{
								InsertAttendance(dateTime, 4, 480.0, 0.0);
							}
							break;
						case 7:
							if (Operators.CompareString(strCompanyDoubleHolidayDayOff, "Y", TextCompare: false) == 0 && (blnPreviousHoliday & blnNextHoliday))
							{
								InsertAttendance(dateTime, 7, 480.0, 0.0);
							}
							break;
						}
						break;
					}
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			sqlConnection2.Close();
		}
	}

	private void ValidateDTRData()
	{
		ref bool reference = ref blnPass;
		DateTimePicker o = dtpDTRFrom;
		DateTimePicker j = dtpDTRTo;
		modValidation.NotDateLater2("FROM", "To", ref reference, ref o, ref j);
		dtpDTRTo = j;
		dtpDTRFrom = o;
	}

	private void cmbSalaryDetail_SelectedIndexChanged(object sender, EventArgs e)
	{
		cmbSalary.SelectedValue = RuntimeHelpers.GetObjectValue(cmbSalaryDetail.SelectedValue);
		cmbSalaryType.SelectedValue = RuntimeHelpers.GetObjectValue(cmbSalaryDetail.SelectedValue);
		cmbEEMR.SelectedValue = RuntimeHelpers.GetObjectValue(cmbSalaryDetail.SelectedValue);
		cmbCOLA.SelectedValue = RuntimeHelpers.GetObjectValue(cmbSalaryDetail.SelectedValue);
		cmbMWE.SelectedValue = RuntimeHelpers.GetObjectValue(cmbSalaryDetail.SelectedValue);
	}

	private void frmTSDTRDownload_Load(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		dtpDTRFrom.MinDate = datSetBegin;
		dtpDTRFrom.MaxDate = datSetEnd;
		dtpDTRTo.MinDate = datSetBegin;
		dtpDTRTo.MaxDate = datSetEnd;
		dtpDTRFrom.Value = datSetBegin;
		dtpDTRTo.Value = datSetEnd;
		ComboBox o = cmbDayType;
		modFunctions.FillGlobalCombo("Day Type True", ref o, "", "", "");
		cmbDayType = o;
		FillSalaryRateCombo();
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = "SELECT special_holiday_rate, regular_holiday_day_off, double_holiday_day_off, month_ot, month_nd, month_ndot, daily_ot, daily_nd, daily_ndot FROM ZZ_Company_Profile WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			strCompanySpecialHoliday = Conversions.ToString(sqlDataReader.GetValue(0));
			strCompanyRegularHolidayDayOff = Conversions.ToString(sqlDataReader.GetValue(1));
			strCompanyDoubleHolidayDayOff = Conversions.ToString(sqlDataReader.GetValue(2));
			strMonthOT = Conversions.ToString(sqlDataReader.GetValue(3));
			strMonthND = Conversions.ToString(sqlDataReader.GetValue(4));
			strMonthNDOT = Conversions.ToString(sqlDataReader.GetValue(5));
			strDailyOT = Conversions.ToString(sqlDataReader.GetValue(6));
			strDailyND = Conversions.ToString(sqlDataReader.GetValue(7));
			strDailyNDOT = Conversions.ToString(sqlDataReader.GetValue(8));
		}
		sqlDataReader.Close();
		sqlConnection.Close();
	}
}
