using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Payroll_App.My;

namespace Payroll_App;

[DesignerGenerated]
public class frmRPSSSLoan : frmOK
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFilePath")]
	private Label _lblFilePath;

	[CompilerGenerated]
	[AccessedThroughProperty("grpType")]
	private GroupBox _grpType;

	[CompilerGenerated]
	[AccessedThroughProperty("optSummaryPaper")]
	private RadioButton _optSummaryPaper;

	[CompilerGenerated]
	[AccessedThroughProperty("txtFilePath")]
	private ccTextBox _txtFilePath;

	[CompilerGenerated]
	[AccessedThroughProperty("btnSVPath")]
	private Button _btnSVPath;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDeMinimisBenefit")]
	private Label _lblDeMinimisBenefit;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDateRangeData")]
	private Label _lblDateRangeData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPeriod")]
	private Label _lblPeriod;

	[CompilerGenerated]
	[AccessedThroughProperty("lblYear")]
	private Label _lblYear;

	[CompilerGenerated]
	[AccessedThroughProperty("sdlgFile")]
	private SaveFileDialog _sdlgFile;

	[CompilerGenerated]
	[AccessedThroughProperty("optSummaryFile")]
	private RadioButton _optSummaryFile;

	[CompilerGenerated]
	[AccessedThroughProperty("nudOtherYear")]
	private ccNumericUpDown _nudOtherYear;

	[CompilerGenerated]
	[AccessedThroughProperty("nudOtherMonth")]
	private ccNumericUpDown _nudOtherMonth;

	[CompilerGenerated]
	[AccessedThroughProperty("optML1Individual")]
	private RadioButton _optML1Individual;

	[CompilerGenerated]
	[AccessedThroughProperty("optML1All")]
	private RadioButton _optML1All;

	[CompilerGenerated]
	[AccessedThroughProperty("optLMS")]
	private RadioButton _optLMS;

	[CompilerGenerated]
	[AccessedThroughProperty("optMetrov2019")]
	private RadioButton _optMetrov2019;

	[CompilerGenerated]
	[AccessedThroughProperty("grpEgov")]
	private GroupBox _grpEgov;

	[CompilerGenerated]
	[AccessedThroughProperty("txtRepaymentNumber")]
	private ccTextBox _txtRepaymentNumber;

	[CompilerGenerated]
	[AccessedThroughProperty("lblRepaymentNumber")]
	private Label _lblRepaymentNumber;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpPaymentDate")]
	private DateTimePicker _dtpPaymentDate;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPaymentDate")]
	private Label _lblPaymentDate;

	[CompilerGenerated]
	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNote")]
	private Label _lblNote;

	private bool blnPass;

	private int intRPEmployeeCode;

	private string strRPLastName;

	private string strRPFirtName;

	private string strRPMiddleName;

	private string strRPSuffix;

	private DateTime datRPBirthdate;

	private string strRPTIN;

	private string strRPSSSIDNo;

	private DateTime datBeginSelection;

	private DateTime datEndSelection;

	private string strPeriodSchedule;

	private int intPeriodMonth;

	private int intPeriodDay;

	private int intPeriodWhatMonth;

	private DateTime datEmploymentStart;

	private DateTime datEmploymentEnd;

	private string strEmploymentBenefit;

	private int intSharePeriodMonth;

	private int intSharePeriodYear;

	private SqlDataAdapter mySSSLoanDAGrid;

	private DataSet mySSSLoanDSGrid;

	private SqlDataAdapter myMonthDAGrid;

	private DataSet myMonthDSGrid;

	private decimal decTotalAmountDue;

	private decimal decTotalAmountPaid;

	private int intTotalCount;

	private bool blnSeparated;

	private bool blnNewlyHired;

	internal virtual Panel Panel1
	{
		[CompilerGenerated]
		get
		{
			return _Panel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Panel1 = value;
		}
	}

	internal virtual Label lblFilePath
	{
		[CompilerGenerated]
		get
		{
			return _lblFilePath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblFilePath = value;
		}
	}

	internal virtual GroupBox grpType
	{
		[CompilerGenerated]
		get
		{
			return _grpType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpType = value;
		}
	}

	internal virtual RadioButton optSummaryPaper
	{
		[CompilerGenerated]
		get
		{
			return _optSummaryPaper;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optSummaryPaper_CheckedChanged;
			RadioButton radioButton = _optSummaryPaper;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optSummaryPaper = value;
			radioButton = _optSummaryPaper;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual ccTextBox txtFilePath
	{
		[CompilerGenerated]
		get
		{
			return _txtFilePath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtFilePath = value;
		}
	}

	internal virtual Button btnSVPath
	{
		[CompilerGenerated]
		get
		{
			return _btnSVPath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnSVPath_Click;
			EventHandler value3 = btnSVPath_EnabledChanged;
			Button button = _btnSVPath;
			if (button != null)
			{
				button.Click -= value2;
				button.EnabledChanged -= value3;
			}
			_btnSVPath = value;
			button = _btnSVPath;
			if (button != null)
			{
				button.Click += value2;
				button.EnabledChanged += value3;
			}
		}
	}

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

	internal virtual Label lblDeMinimisBenefit
	{
		[CompilerGenerated]
		get
		{
			return _lblDeMinimisBenefit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDeMinimisBenefit = value;
		}
	}

	internal virtual Label lblDateRangeData
	{
		[CompilerGenerated]
		get
		{
			return _lblDateRangeData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDateRangeData = value;
		}
	}

	internal virtual Label lblPeriod
	{
		[CompilerGenerated]
		get
		{
			return _lblPeriod;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblPeriod = value;
		}
	}

	internal virtual Label lblYear
	{
		[CompilerGenerated]
		get
		{
			return _lblYear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblYear = value;
		}
	}

	internal virtual SaveFileDialog sdlgFile
	{
		[CompilerGenerated]
		get
		{
			return _sdlgFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_sdlgFile = value;
		}
	}

	internal virtual RadioButton optSummaryFile
	{
		[CompilerGenerated]
		get
		{
			return _optSummaryFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optSummaryFile_CheckedChanged;
			RadioButton radioButton = _optSummaryFile;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optSummaryFile = value;
			radioButton = _optSummaryFile;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual ccNumericUpDown nudOtherYear
	{
		[CompilerGenerated]
		get
		{
			return _nudOtherYear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = nudOtherYear_ValueChanged;
			ccNumericUpDown ccNumericUpDown2 = _nudOtherYear;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged -= value2;
			}
			_nudOtherYear = value;
			ccNumericUpDown2 = _nudOtherYear;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged += value2;
			}
		}
	}

	internal virtual ccNumericUpDown nudOtherMonth
	{
		[CompilerGenerated]
		get
		{
			return _nudOtherMonth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = nudOtherMonth_ValueChanged;
			ccNumericUpDown ccNumericUpDown2 = _nudOtherMonth;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged -= value2;
			}
			_nudOtherMonth = value;
			ccNumericUpDown2 = _nudOtherMonth;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged += value2;
			}
		}
	}

	internal virtual RadioButton optML1Individual
	{
		[CompilerGenerated]
		get
		{
			return _optML1Individual;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optML1Individual_CheckedChanged;
			RadioButton radioButton = _optML1Individual;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optML1Individual = value;
			radioButton = _optML1Individual;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optML1All
	{
		[CompilerGenerated]
		get
		{
			return _optML1All;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optML1All_CheckedChanged;
			RadioButton radioButton = _optML1All;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optML1All = value;
			radioButton = _optML1All;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optLMS
	{
		[CompilerGenerated]
		get
		{
			return _optLMS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optLMS_CheckedChanged;
			RadioButton radioButton = _optLMS;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optLMS = value;
			radioButton = _optLMS;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optMetrov2019
	{
		[CompilerGenerated]
		get
		{
			return _optMetrov2019;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optMetrov2019_CheckedChanged;
			RadioButton radioButton = _optMetrov2019;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optMetrov2019 = value;
			radioButton = _optMetrov2019;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpEgov
	{
		[CompilerGenerated]
		get
		{
			return _grpEgov;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpEgov = value;
		}
	}

	internal virtual ccTextBox txtRepaymentNumber
	{
		[CompilerGenerated]
		get
		{
			return _txtRepaymentNumber;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtRepaymentNumber = value;
		}
	}

	internal virtual Label lblRepaymentNumber
	{
		[CompilerGenerated]
		get
		{
			return _lblRepaymentNumber;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblRepaymentNumber = value;
		}
	}

	internal virtual DateTimePicker dtpPaymentDate
	{
		[CompilerGenerated]
		get
		{
			return _dtpPaymentDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_dtpPaymentDate = value;
		}
	}

	internal virtual Label lblPaymentDate
	{
		[CompilerGenerated]
		get
		{
			return _lblPaymentDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblPaymentDate = value;
		}
	}

	internal virtual Label Label1
	{
		[CompilerGenerated]
		get
		{
			return _Label1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label1 = value;
		}
	}

	internal virtual Label lblNote
	{
		[CompilerGenerated]
		get
		{
			return _lblNote;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNote = value;
		}
	}

	public frmRPSSSLoan()
	{
		Load += frmRPSSSLoan_Load;
		intRPEmployeeCode = 0;
		strRPLastName = "";
		strRPFirtName = "";
		strRPMiddleName = "";
		strRPSuffix = "";
		strRPTIN = "";
		strRPSSSIDNo = "";
		mySSSLoanDAGrid = new SqlDataAdapter();
		mySSSLoanDSGrid = new DataSet();
		myMonthDAGrid = new SqlDataAdapter();
		myMonthDSGrid = new DataSet();
		decTotalAmountDue = 0m;
		decTotalAmountPaid = 0m;
		intTotalCount = 0;
		blnSeparated = false;
		blnNewlyHired = false;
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
		this._Panel1 = new System.Windows.Forms.Panel();
		this._grpEgov = new System.Windows.Forms.GroupBox();
		this._Label1 = new System.Windows.Forms.Label();
		this._txtRepaymentNumber = new Payroll_App.ccTextBox();
		this._lblRepaymentNumber = new System.Windows.Forms.Label();
		this._dtpPaymentDate = new System.Windows.Forms.DateTimePicker();
		this._lblPaymentDate = new System.Windows.Forms.Label();
		this._lblFilePath = new System.Windows.Forms.Label();
		this._grpType = new System.Windows.Forms.GroupBox();
		this._optMetrov2019 = new System.Windows.Forms.RadioButton();
		this._optLMS = new System.Windows.Forms.RadioButton();
		this._optML1All = new System.Windows.Forms.RadioButton();
		this._optSummaryPaper = new System.Windows.Forms.RadioButton();
		this._optSummaryFile = new System.Windows.Forms.RadioButton();
		this._optML1Individual = new System.Windows.Forms.RadioButton();
		this._txtFilePath = new Payroll_App.ccTextBox();
		this._btnSVPath = new System.Windows.Forms.Button();
		this._pnlData = new System.Windows.Forms.Panel();
		this._nudOtherYear = new Payroll_App.ccNumericUpDown();
		this._nudOtherMonth = new Payroll_App.ccNumericUpDown();
		this._lblDeMinimisBenefit = new System.Windows.Forms.Label();
		this._lblDateRangeData = new System.Windows.Forms.Label();
		this._lblPeriod = new System.Windows.Forms.Label();
		this._lblYear = new System.Windows.Forms.Label();
		this._sdlgFile = new System.Windows.Forms.SaveFileDialog();
		this._lblNote = new System.Windows.Forms.Label();
		this._Panel1.SuspendLayout();
		this._grpEgov.SuspendLayout();
		this._grpType.SuspendLayout();
		this._pnlData.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._nudOtherYear).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._nudOtherMonth).BeginInit();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(576, 364);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(632, 13);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(602, 13);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(584, 25);
		this.btnTitle.Text = " REPORT - SSS LOAN";
		this._Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._Panel1.Controls.Add(this._grpEgov);
		this._Panel1.Controls.Add(this._lblFilePath);
		this._Panel1.Controls.Add(this._grpType);
		this._Panel1.Controls.Add(this._txtFilePath);
		this._Panel1.Controls.Add(this._btnSVPath);
		this._Panel1.Location = new System.Drawing.Point(11, 170);
		this._Panel1.Name = "Panel1";
		this._Panel1.Size = new System.Drawing.Size(645, 188);
		this._Panel1.TabIndex = 1;
		this._grpEgov.Controls.Add(this._Label1);
		this._grpEgov.Controls.Add(this._txtRepaymentNumber);
		this._grpEgov.Controls.Add(this._lblRepaymentNumber);
		this._grpEgov.Controls.Add(this._dtpPaymentDate);
		this._grpEgov.Controls.Add(this._lblPaymentDate);
		this._grpEgov.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpEgov.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpEgov.Location = new System.Drawing.Point(340, 8);
		this._grpEgov.Name = "grpEgov";
		this._grpEgov.Size = new System.Drawing.Size(287, 130);
		this._grpEgov.TabIndex = 1;
		this._grpEgov.TabStop = false;
		this._grpEgov.Text = "eGov Detail";
		this._Label1.BackColor = System.Drawing.Color.White;
		this._Label1.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._Label1.ForeColor = System.Drawing.Color.Firebrick;
		this._Label1.Location = new System.Drawing.Point(9, 86);
		this._Label1.Name = "Label1";
		this._Label1.Size = new System.Drawing.Size(265, 30);
		this._Label1.TabIndex = 116;
		this._Label1.Text = "Note: Repayment Number is the autoincrement from MetroBank Converter";
		this._Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._txtRepaymentNumber.BackColor = System.Drawing.Color.White;
		this._txtRepaymentNumber.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtRepaymentNumber.ForeColor = System.Drawing.Color.Black;
		this._txtRepaymentNumber.Location = new System.Drawing.Point(132, 56);
		this._txtRepaymentNumber.MaxLength = 20;
		this._txtRepaymentNumber.Name = "txtRepaymentNumber";
		this._txtRepaymentNumber.Size = new System.Drawing.Size(142, 23);
		this._txtRepaymentNumber.TabIndex = 1;
		this._lblRepaymentNumber.AutoSize = true;
		this._lblRepaymentNumber.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblRepaymentNumber.ForeColor = System.Drawing.Color.Black;
		this._lblRepaymentNumber.Location = new System.Drawing.Point(8, 59);
		this._lblRepaymentNumber.Name = "lblRepaymentNumber";
		this._lblRepaymentNumber.Size = new System.Drawing.Size(119, 15);
		this._lblRepaymentNumber.TabIndex = 94;
		this._lblRepaymentNumber.Text = "Repayment Number";
		this._dtpPaymentDate.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpPaymentDate.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpPaymentDate.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpPaymentDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpPaymentDate.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpPaymentDate.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpPaymentDate.CustomFormat = "MM/dd/yyyy";
		this._dtpPaymentDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpPaymentDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpPaymentDate.Location = new System.Drawing.Point(132, 24);
		this._dtpPaymentDate.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
		this._dtpPaymentDate.Name = "dtpPaymentDate";
		this._dtpPaymentDate.Size = new System.Drawing.Size(95, 23);
		this._dtpPaymentDate.TabIndex = 0;
		this._lblPaymentDate.AutoSize = true;
		this._lblPaymentDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPaymentDate.ForeColor = System.Drawing.Color.Black;
		this._lblPaymentDate.Location = new System.Drawing.Point(8, 29);
		this._lblPaymentDate.Name = "lblPaymentDate";
		this._lblPaymentDate.Size = new System.Drawing.Size(85, 15);
		this._lblPaymentDate.TabIndex = 87;
		this._lblPaymentDate.Text = "Payment Date";
		this._lblFilePath.AutoSize = true;
		this._lblFilePath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFilePath.ForeColor = System.Drawing.Color.Gray;
		this._lblFilePath.Location = new System.Drawing.Point(22, 152);
		this._lblFilePath.Name = "lblFilePath";
		this._lblFilePath.Size = new System.Drawing.Size(54, 15);
		this._lblFilePath.TabIndex = 105;
		this._lblFilePath.Text = "File Path";
		this._grpType.Controls.Add(this._optMetrov2019);
		this._grpType.Controls.Add(this._optLMS);
		this._grpType.Controls.Add(this._optML1All);
		this._grpType.Controls.Add(this._optSummaryPaper);
		this._grpType.Controls.Add(this._optSummaryFile);
		this._grpType.Controls.Add(this._optML1Individual);
		this._grpType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpType.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpType.Location = new System.Drawing.Point(16, 8);
		this._grpType.Name = "grpType";
		this._grpType.Size = new System.Drawing.Size(318, 130);
		this._grpType.TabIndex = 0;
		this._grpType.TabStop = false;
		this._grpType.Text = "Type";
		this._optMetrov2019.AutoSize = true;
		this._optMetrov2019.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optMetrov2019.ForeColor = System.Drawing.Color.Black;
		this._optMetrov2019.Location = new System.Drawing.Point(16, 97);
		this._optMetrov2019.Name = "optMetrov2019";
		this._optMetrov2019.Size = new System.Drawing.Size(188, 19);
		this._optMetrov2019.TabIndex = 3;
		this._optMetrov2019.Text = "Metrobank eGov v2019.07.17";
		this._optMetrov2019.UseVisualStyleBackColor = true;
		this._optLMS.AutoSize = true;
		this._optLMS.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optLMS.ForeColor = System.Drawing.Color.Black;
		this._optLMS.Location = new System.Drawing.Point(16, 72);
		this._optLMS.Name = "optLMS";
		this._optLMS.Size = new System.Drawing.Size(162, 19);
		this._optLMS.TabIndex = 2;
		this._optLMS.Text = "&LMS Diskette File Ver. 2.0";
		this._optLMS.UseVisualStyleBackColor = true;
		this._optML1All.AutoSize = true;
		this._optML1All.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optML1All.ForeColor = System.Drawing.Color.Black;
		this._optML1All.Location = new System.Drawing.Point(15, 47);
		this._optML1All.Name = "optML1All";
		this._optML1All.Size = new System.Drawing.Size(110, 19);
		this._optML1All.TabIndex = 1;
		this._optML1All.Text = "&ML-1 Form (All)";
		this._optML1All.UseVisualStyleBackColor = true;
		this._optSummaryPaper.AutoSize = true;
		this._optSummaryPaper.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optSummaryPaper.ForeColor = System.Drawing.Color.Black;
		this._optSummaryPaper.Location = new System.Drawing.Point(169, 47);
		this._optSummaryPaper.Name = "optSummaryPaper";
		this._optSummaryPaper.Size = new System.Drawing.Size(120, 19);
		this._optSummaryPaper.TabIndex = 5;
		this._optSummaryPaper.Text = "Summary (&Paper)";
		this._optSummaryPaper.UseVisualStyleBackColor = true;
		this._optSummaryFile.AutoSize = true;
		this._optSummaryFile.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optSummaryFile.ForeColor = System.Drawing.Color.Black;
		this._optSummaryFile.Location = new System.Drawing.Point(169, 22);
		this._optSummaryFile.Name = "optSummaryFile";
		this._optSummaryFile.Size = new System.Drawing.Size(137, 19);
		this._optSummaryFile.TabIndex = 4;
		this._optSummaryFile.Text = "Summary (E&xcel File)";
		this._optSummaryFile.UseVisualStyleBackColor = true;
		this._optML1Individual.AutoSize = true;
		this._optML1Individual.Checked = true;
		this._optML1Individual.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optML1Individual.ForeColor = System.Drawing.Color.Black;
		this._optML1Individual.Location = new System.Drawing.Point(15, 22);
		this._optML1Individual.Name = "optML1Individual";
		this._optML1Individual.Size = new System.Drawing.Size(148, 19);
		this._optML1Individual.TabIndex = 0;
		this._optML1Individual.TabStop = true;
		this._optML1Individual.Text = "&ML-1 Form (Individual)";
		this._optML1Individual.UseVisualStyleBackColor = true;
		this._txtFilePath.BackColor = System.Drawing.Color.White;
		this._txtFilePath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtFilePath.ForeColor = System.Drawing.Color.Black;
		this._txtFilePath.Location = new System.Drawing.Point(80, 148);
		this._txtFilePath.MaxLength = 500;
		this._txtFilePath.Name = "txtFilePath";
		this._txtFilePath.ReadOnly = true;
		this._txtFilePath.Size = new System.Drawing.Size(388, 23);
		this._txtFilePath.TabIndex = 2;
		this._btnSVPath.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnSVPath.FlatAppearance.BorderSize = 0;
		this._btnSVPath.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnSVPath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnSVPath.ForeColor = System.Drawing.Color.Black;
		this._btnSVPath.Location = new System.Drawing.Point(475, 147);
		this._btnSVPath.Name = "btnSVPath";
		this._btnSVPath.Size = new System.Drawing.Size(30, 23);
		this._btnSVPath.TabIndex = 3;
		this._btnSVPath.Text = "...";
		this._btnSVPath.UseVisualStyleBackColor = false;
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._nudOtherYear);
		this._pnlData.Controls.Add(this._nudOtherMonth);
		this._pnlData.Controls.Add(this._lblDeMinimisBenefit);
		this._pnlData.Controls.Add(this._lblDateRangeData);
		this._pnlData.Controls.Add(this._lblPeriod);
		this._pnlData.Controls.Add(this._lblYear);
		this._pnlData.Location = new System.Drawing.Point(190, 62);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(298, 100);
		this._pnlData.TabIndex = 0;
		this._nudOtherYear.ForeColor = System.Drawing.Color.Black;
		this._nudOtherYear.Location = new System.Drawing.Point(92, 14);
		this._nudOtherYear.Maximum = new decimal(new int[4] { 2050, 0, 0, 0 });
		this._nudOtherYear.Minimum = new decimal(new int[4] { 2016, 0, 0, 0 });
		this._nudOtherYear.Name = "nudOtherYear";
		this._nudOtherYear.Size = new System.Drawing.Size(61, 20);
		this._nudOtherYear.TabIndex = 0;
		this._nudOtherYear.Value = new decimal(new int[4] { 2050, 0, 0, 0 });
		this._nudOtherMonth.ForeColor = System.Drawing.Color.Black;
		this._nudOtherMonth.Location = new System.Drawing.Point(248, 14);
		this._nudOtherMonth.Maximum = new decimal(new int[4] { 12, 0, 0, 0 });
		this._nudOtherMonth.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this._nudOtherMonth.Name = "nudOtherMonth";
		this._nudOtherMonth.Size = new System.Drawing.Size(36, 20);
		this._nudOtherMonth.TabIndex = 1;
		this._nudOtherMonth.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		this._lblDeMinimisBenefit.BackColor = System.Drawing.Color.Transparent;
		this._lblDeMinimisBenefit.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDeMinimisBenefit.ForeColor = System.Drawing.Color.Black;
		this._lblDeMinimisBenefit.Location = new System.Drawing.Point(19, 39);
		this._lblDeMinimisBenefit.Name = "lblDeMinimisBenefit";
		this._lblDeMinimisBenefit.Size = new System.Drawing.Size(265, 16);
		this._lblDeMinimisBenefit.TabIndex = 102;
		this._lblDeMinimisBenefit.Text = "Date Range";
		this._lblDeMinimisBenefit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblDateRangeData.BackColor = System.Drawing.Color.White;
		this._lblDateRangeData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblDateRangeData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDateRangeData.ForeColor = System.Drawing.Color.Black;
		this._lblDateRangeData.Location = new System.Drawing.Point(19, 59);
		this._lblDateRangeData.Name = "lblDateRangeData";
		this._lblDateRangeData.Size = new System.Drawing.Size(265, 23);
		this._lblDateRangeData.TabIndex = 91;
		this._lblDateRangeData.Text = "NEW";
		this._lblDateRangeData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblPeriod.AutoSize = true;
		this._lblPeriod.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPeriod.ForeColor = System.Drawing.Color.Black;
		this._lblPeriod.Location = new System.Drawing.Point(159, 15);
		this._lblPeriod.Name = "lblPeriod";
		this._lblPeriod.Size = new System.Drawing.Size(83, 15);
		this._lblPeriod.TabIndex = 88;
		this._lblPeriod.Text = "Period Month";
		this._lblYear.AutoSize = true;
		this._lblYear.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblYear.ForeColor = System.Drawing.Color.Black;
		this._lblYear.Location = new System.Drawing.Point(16, 14);
		this._lblYear.Name = "lblYear";
		this._lblYear.Size = new System.Drawing.Size(70, 15);
		this._lblYear.TabIndex = 90;
		this._lblYear.Text = "Period Year";
		this._sdlgFile.Filter = "All Files (*.*)|*.*";
		this._lblNote.AutoSize = true;
		this._lblNote.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNote.ForeColor = System.Drawing.Color.Firebrick;
		this._lblNote.Location = new System.Drawing.Point(12, 364);
		this._lblNote.Name = "lblNote";
		this._lblNote.Size = new System.Drawing.Size(454, 13);
		this._lblNote.TabIndex = 116;
		this._lblNote.Text = "Note: For Metrobank File, the file produce here should be load in the eConverter of Metrobank first.";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(678, 403);
		base.Controls.Add(this._lblNote);
		base.Controls.Add(this._Panel1);
		base.Controls.Add(this._pnlData);
		base.Name = "frmRPSSSLoan";
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this._Panel1, 0);
		base.Controls.SetChildIndex(this._lblNote, 0);
		this._Panel1.ResumeLayout(false);
		this._Panel1.PerformLayout();
		this._grpEgov.ResumeLayout(false);
		this._grpEgov.PerformLayout();
		this._grpType.ResumeLayout(false);
		this._grpType.PerformLayout();
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._nudOtherYear).EndInit();
		((System.ComponentModel.ISupportInitialize)this._nudOtherMonth).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void CheckTable(string strTableName, string strTable, string strCondition)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT * FROM " + strTable + strCondition;
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (!sqlDataReader.Read())
		{
			blnPass = false;
			modMessages.SetTableInfo(strTableName);
		}
		sqlDataReader.Close();
		sqlConnection.Close();
	}

	private void MonthFill(double dblCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[1];
		myMonthDAGrid = new SqlDataAdapter("SELECT code, last_name, first_name, middle_name, suffix, pagibig, philhealth, sss, tin, (SELECT TOP 1 Tax_Status.name FROM Employee_Tax_Status INNER JOIN Tax_Status ON Employee_Tax_Status.tax_status_code = Tax_Status.code WHERE employee_code = Employee.code ORDER BY [date] DESC) AS status, alias FROM Employee", selectConnection);
		myMonthDAGrid.Fill(myMonthDSGrid, "Employee");
		array[0] = myMonthDSGrid.Tables[0].Columns["code"];
		myMonthDSGrid.Tables[0].PrimaryKey = array;
	}

	private void MonthGridDelete()
	{
		myMonthDSGrid.Clear();
	}

	private void SSSLoanFIll(double dblCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[3];
		mySSSLoanDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS ref_code, '' AS reference_no, '' AS sss_no, '' AS last_name, '' AS first_name, '' AS middle_name, '' AS suffix, '' AS loan_type, CONVERT(date, '01/01/0001') AS loan_date, 0.0 AS loan_amount, 0.0 AS penalty, 0.0 AS amount_due, 0.0 AS amount_paid FROM Payroll WHERE ref_code = 0", selectConnection);
		mySSSLoanDAGrid.Fill(mySSSLoanDSGrid, "RPSSSLoan");
		array[0] = mySSSLoanDSGrid.Tables[0].Columns["employee_code"];
		array[1] = mySSSLoanDSGrid.Tables[0].Columns["ref_code"];
		array[2] = mySSSLoanDSGrid.Tables[0].Columns["reference_no"];
		mySSSLoanDSGrid.Tables[0].PrimaryKey = array;
	}

	private void SSSLoanGridDelete()
	{
		mySSSLoanDSGrid.Clear();
	}

	private void CheckPeriod()
	{
		int[] array = new int[12]
		{
			1, 2, 3, 4, 5, 6, 7, 8, 9, 10,
			11, 12
		};
		int[] array2 = new int[12]
		{
			1, 2, 3, 4, 5, 6, 7, 8, 9, 10,
			11, 12
		};
		int[] array3 = new int[12]
		{
			1, 2, 3, 4, 5, 6, 7, 8, 9, 10,
			11, 12
		};
		int num = (Versioned.IsNumeric(nudOtherMonth.Value) ? Convert.ToInt32(nudOtherMonth.Value) : 0);
		int num2 = (Versioned.IsNumeric(nudOtherYear.Value) ? Convert.ToInt32(nudOtherYear.Value) : 0);
		intSharePeriodMonth = num;
		intSharePeriodYear = num2;
		string left = strPeriodSchedule;
		checked
		{
			if (Operators.CompareString(left, "R", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left, "I", TextCompare: false) == 0)
				{
					int num3 = intPeriodMonth;
					int num4 = 0;
					int num5 = 0;
					int month = 0;
					int num6 = 0;
					do
					{
						array2[num6] = num3;
						num3 = ((num3 == 12) ? 1 : (num3 + 1));
						num6++;
					}
					while (num6 <= 11);
					num3 = intPeriodMonth;
					int num7 = 0;
					do
					{
						if ((num7 == 0) & (num3 == 12))
						{
							array3[num7] = -1;
							num3 = 1;
							num4 = 2;
						}
						else if ((num7 > 0) & (num3 == 12))
						{
							array3[num7] = 0;
							if (num4 != 2)
							{
								num4 = 1;
							}
							num3 = 1;
						}
						else
						{
							if ((num4 == 0) | (num4 == 2))
							{
								array3[num7] = 0;
							}
							else
							{
								array3[num7] = 1;
							}
							num3++;
						}
						num7++;
					}
					while (num7 <= 11);
					int num8 = 0;
					do
					{
						if (array[num8] == num)
						{
							month = array2[num8];
							num5 = array3[num8];
							intPeriodWhatMonth = num8 + 1;
						}
						num8++;
					}
					while (num8 <= 11);
					DateTime dateTime = (datBeginSelection = new DateTime(num2 + num5, month, intPeriodDay));
					datEndSelection = dateTime.AddMonths(1);
					datEndSelection = datEndSelection.AddDays(-1.0);
				}
			}
			else
			{
				DateTime dateTime = (datBeginSelection = new DateTime(num2, num, 1));
				datEndSelection = dateTime.AddMonths(1);
				datEndSelection = datEndSelection.AddDays(-1.0);
			}
			lblDateRangeData.Text = Strings.Format(datBeginSelection, "MMMM dd, yyyy") + " - " + Strings.Format(datEndSelection, "MMMM dd, yyyy");
		}
	}

	public void CheckComputeType(int intEmployeeCode, DateTime datRangeFrom, DateTime datRangeTo, ref int intDayRateCounter, ref int intMonthRateCounter)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		intDayRateCounter = 0;
		intMonthRateCounter = 0;
		sqlCommand.CommandText = "SELECT * FROM (SELECT employee_code, [date] AS from_date, CASE WHEN LEAD ([date]) OVER (PARTITION BY employee_code ORDER BY [date]) IS NULL THEN '12/31/9999' ELSE DATEADD(DAY, -1, LEAD ([date]) OVER (PARTITION BY employee_code ORDER BY [date])) END  AS to_date, [type] FROM Employee_Salary_Rate) AS Employee_Salary_Rate WHERE '" + Conversions.ToString(datRangeFrom) + "' <= to_date AND '" + Conversions.ToString(datRangeTo) + "' >= from_date AND employee_code = " + Conversions.ToString(intEmployeeCode);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		checked
		{
			if (sqlDataReader.Read())
			{
				do
				{
					if (Operators.ConditionalCompareObjectEqual(sqlDataReader.GetValue(3), "D", TextCompare: false))
					{
						intDayRateCounter++;
					}
					else if (Operators.ConditionalCompareObjectEqual(sqlDataReader.GetValue(3), "M", TextCompare: false))
					{
						intMonthRateCounter++;
					}
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			sqlConnection.Close();
		}
	}

	private void CheckRemark(int intEmployeeCode)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		bool flag = false;
		blnSeparated = false;
		blnNewlyHired = false;
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT start_date, end_date, type FROM Employee_Employment WHERE status = 'O' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND (([start_date] >= '" + Conversions.ToString(datBeginSelection) + "' AND [start_date] <= '" + Conversions.ToString(datEndSelection) + "') OR ( end_date >= '" + Conversions.ToString(datBeginSelection) + "' AND end_date <= '" + Conversions.ToString(datEndSelection) + "'))";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			do
			{
				if ((datEndSelection.Year == Conversions.ToDate(sqlDataReader.GetValue(1)).Year) & (datEndSelection.Month == Conversions.ToDate(sqlDataReader.GetValue(1)).Month))
				{
					blnSeparated = true;
					Conversions.ToDate(sqlDataReader.GetValue(0));
					Conversions.ToDate(sqlDataReader.GetValue(1));
					strEmploymentBenefit = Conversions.ToString(sqlDataReader.GetValue(2));
					break;
				}
				if ((datBeginSelection.Year == Conversions.ToDate(sqlDataReader.GetValue(0)).Year) & (datBeginSelection.Month == Conversions.ToDate(sqlDataReader.GetValue(0)).Month))
				{
					blnNewlyHired = true;
					Conversions.ToDate(sqlDataReader.GetValue(0));
					Conversions.ToDate(sqlDataReader.GetValue(1));
					strEmploymentBenefit = Conversions.ToString(sqlDataReader.GetValue(2));
				}
			}
			while (sqlDataReader.Read());
		}
		else
		{
			strEmploymentBenefit = "";
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT sss_manual, sss_startdate FROM Employee WHERE code = " + Conversions.ToString(intEmployeeCode) + " AND sss_manual = 'Y'";
		sqlDataReader = sqlCommand.ExecuteReader();
		DateTime t;
		if (sqlDataReader.Read())
		{
			flag = true;
			t = Conversions.ToDate(sqlDataReader.GetValue(1));
		}
		else
		{
			flag = false;
			t = new DateTime(1900, 1, 1);
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		if (flag)
		{
			if ((DateTime.Compare(t, datBeginSelection) >= 0) & (DateTime.Compare(t, datEndSelection) <= 0))
			{
				blnNewlyHired = true;
				return;
			}
			DateTime.Compare(t, datEndSelection);
			_ = 0;
		}
	}

	private void ComputeSSSLoan(double dblRefCode, int intEmployeeCode, string strName, DateTime datBeginCoverage, DateTime datEndCoverage, string strTableMode, string strComputeMode)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[3];
		blnPass = true;
		DataTable dataTable = mySSSLoanDSGrid.Tables["RPSSSLoan"];
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = " SELECT reference_no, SSS_Loan.[type], date_granted, amount_loan, amortization, SUM(amount) AS amount FROM Payroll_Loan INNER JOIN SSS_Loan ON Payroll_Loan.form_no = SSS_Loan.form_no WHERE Payroll_Loan.loan_type = 'S' AND Payroll_Loan.ref_code = " + Conversions.ToString(dblRefCode) + " GROUP BY reference_no, SSS_Loan.[type], date_granted, amount_loan, amortization";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		checked
		{
			if (sqlDataReader.Read())
			{
				do
				{
					array[0] = intEmployeeCode;
					array[1] = dblRefCode;
					array[2] = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0));
					DataRow dataRow = dataTable.Rows.Find(array);
					if (dataRow == null)
					{
						dataRow = dataTable.NewRow();
						dataRow["employee_code"] = intEmployeeCode;
						dataRow["ref_code"] = dblRefCode;
						dataRow["reference_no"] = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0)));
						dataRow["sss_no"] = strRPSSSIDNo.Replace("-", "");
						dataRow["last_name"] = strRPLastName;
						dataRow["first_name"] = strRPFirtName;
						dataRow["middle_name"] = strRPMiddleName;
						dataRow["suffix"] = strRPSuffix;
						dataRow["loan_type"] = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(1));
						dataRow["loan_date"] = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(2)), "MM/dd/yyyy");
						dataRow["loan_amount"] = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(3));
						dataRow["penalty"] = 0;
						if (Operators.ConditionalCompareObjectEqual(sqlDataReader.GetValue(4), sqlDataReader.GetValue(5), TextCompare: false))
						{
							dataRow["amount_due"] = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(4));
							decTotalAmountDue = Conversions.ToDecimal(Operators.AddObject(decTotalAmountDue, sqlDataReader.GetValue(4)));
						}
						else
						{
							dataRow["amount_due"] = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(5));
							decTotalAmountDue = Conversions.ToDecimal(Operators.AddObject(decTotalAmountDue, sqlDataReader.GetValue(5)));
						}
						dataRow["amount_paid"] = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(5));
						decTotalAmountPaid = Conversions.ToDecimal(Operators.AddObject(decTotalAmountPaid, sqlDataReader.GetValue(5)));
						intTotalCount++;
						dataTable.Rows.Add(dataRow);
						continue;
					}
					modMessages.ItemInError();
					return;
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			sqlConnection.Close();
		}
	}

	private void ProcessForm(ref Form Forms, string strAccessForm)
	{
		if ((Operators.CompareString(modCipher.FindAccess(modVariable.strShareCurrentPosition, strAccessForm, "ADD"), "Y", TextCompare: false) == 0) | (Operators.CompareString(modCipher.FindAccess(modVariable.strShareCurrentPosition, strAccessForm, "UPDATE"), "Y", TextCompare: false) == 0) | (Operators.CompareString(modCipher.FindAccess(modVariable.strShareCurrentPosition, strAccessForm, "DELETE"), "Y", TextCompare: false) == 0))
		{
			AddOwnedForm(Forms);
			Forms.Show();
			Hide();
			return;
		}
		frmPasswordAccess frmPasswordAccess2 = new frmPasswordAccess();
		modVariable.strShareOverwriteAccess = "";
		AddOwnedForm(Forms);
		Forms.AddOwnedForm(frmPasswordAccess2);
		frmPasswordAccess2.strForm = strAccessForm;
		frmPasswordAccess2.strAccess = "ADD";
		frmPasswordAccess2.Show();
		Hide();
	}

	public override void ProcessOK()
	{
		frmRPViewerReport frmRPViewerReport2 = new frmRPViewerReport();
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string value = "";
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		string text9 = "";
		string text10 = "";
		string text11 = "";
		int num = 0;
		int num2 = 0;
		string text12 = "";
		decimal num3 = 0m;
		decimal num4 = 0m;
		int num5 = 0;
		string text13 = Conversions.ToString(0);
		decimal num6 = 0m;
		bool flag = true;
		txtFilePath.Text = Strings.Replace(txtFilePath.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		if (optSummaryFile.Checked)
		{
			string strFieldName = lblFilePath.Text;
			TextBox o = txtFilePath;
			modValidation.NotBlank(strFieldName, ref flag, ref o);
			txtFilePath = (ccTextBox)o;
		}
		else if (optMetrov2019.Checked)
		{
			modValidation.Not1230(lblRepaymentNumber.Text, ref flag, txtRepaymentNumber);
		}
		if (!flag)
		{
			return;
		}
		MonthGridDelete();
		MonthFill(0.0);
		SSSLoanGridDelete();
		SSSLoanFIll(0.0);
		Enabled = false;
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = "SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, Payroll.ref_code, from_date, compute_pagibig, compute_philhealth, compute_SSS, compute_tax, birthdate FROM Payroll INNER JOIN Employee ON Payroll.employee_code = Employee.code WHERE period_month = " + Conversions.ToString(intSharePeriodMonth) + " AND period_year = " + Conversions.ToString(intSharePeriodYear);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			decTotalAmountDue = 0m;
			decTotalAmountPaid = 0m;
			intTotalCount = 0;
			do
			{
				string strName = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5))));
				intRPEmployeeCode = Conversions.ToInteger(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))));
				strRPLastName = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2)));
				strRPFirtName = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3)));
				strRPMiddleName = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4)));
				strRPSuffix = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5)));
				datRPBirthdate = Conversions.ToDate(sqlDataReader.GetValue(16));
				strRPTIN = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(6)));
				strRPSSSIDNo = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(7)));
				ComputeSSSLoan(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datBeginSelection, datEndSelection, "MONTH", "MONTH");
			}
			while (sqlDataReader.Read());
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT business_name, last_name, first_name, middle_name, sss FROM Company_Profile INNER JOIN Province ON Company_Profile.province = Province.code INNER JOIN City ON Company_Profile.city = City.code";
		sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			value = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0)));
			text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0)));
			text2 = Conversions.ToString(sqlDataReader.GetValue(4));
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		checked
		{
			if (optSummaryFile.Checked)
			{
				sqlConnection.Open();
				sqlCommand.CommandText = "SELECT SUM(amount) FROM SSS_Payment WHERE sss_period = '" + Strings.Format(Conversions.ToDate(Conversions.ToString(nudOtherMonth.Value) + "/01/" + Conversions.ToString(nudOtherYear.Value)), "MM/dd/yyyy") + "' AND [type] = 'L'";
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					num6 = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)))) ? Conversions.ToDecimal(sqlDataReader.GetValue(0)) : 0m);
				}
				else
				{
					num6 = 0m;
				}
				sqlDataReader.Close();
				sqlCommand.CommandText = "SELECT date_paid, sbr_no FROM SSS_Payment WHERE sss_period = '" + Strings.Format(Conversions.ToDate(Conversions.ToString(nudOtherMonth.Value) + "/01/" + Conversions.ToString(nudOtherYear.Value)), "MM/dd/yyyy") + "' AND [type] = 'L'";
				sqlDataReader = sqlCommand.ExecuteReader();
				DateTime dateTime = default;
				if (sqlDataReader.Read())
				{
					dateTime = Conversions.ToDate(sqlDataReader.GetValue(0));
					text13 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1)));
				}
				else
				{
					text13 = "";
				}
				sqlDataReader.Close();
				sqlConnection.Close();
				Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Activator.CreateInstance(Marshal.GetTypeFromCLSID(new Guid("00024500-0000-0000-C000-000000000046")));
				string[] array = new string[14]
				{
					"A", "B", "C", "D", "E", "F", "G", "H", "I", "J",
					"K", "L", "M", "N"
				};
				if (modFileProperty.IsExistFilename(txtFilePath.Text.Trim()))
				{
					MyProject.Computer.FileSystem.DeleteFile(txtFilePath.Text.Trim());
				}
				MyProject.Computer.FileSystem.CopyFile(modVariable.strExcelFolderPath + "SSSLOAN.xls", txtFilePath.Text.Trim());
				Excel.Workbook workbook = application.Workbooks.Open(txtFilePath.Text.Trim(), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value));
				Excel.Worksheet worksheet = (Excel.Worksheet)workbook.Worksheets["Sheet1"];
				NewLateBinding.LateSetComplex(worksheet.Cells[4, 2], null, "Value", new object[1] { text2 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(worksheet.Cells[4, 4], null, "Value", new object[1] { text }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(worksheet.Cells[6, 2], null, "Value", new object[1] { Strings.Format(nudOtherMonth.Value, "00") + "-" + Conversions.ToString(nudOtherYear.Value) }, null, null, OptimisticSet: false, RValueBase: true);
				DataRow[] array2 = mySSSLoanDSGrid.Tables["RPSSSLoan"].Select("", "last_name ASC, first_name ASC, middle_name ASC");
				int num7 = 12;
				num3 = 0m;
				num4 = 0m;
				num5 = 0;
				DataRow[] array3 = array2;
				foreach (DataRow dataRow in array3)
				{
					NewLateBinding.LateSetComplex(worksheet.Cells[num7, 1], null, "Value", new object[1] { dataRow["sss_no"] }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(worksheet.Cells[num7, 2], null, "Value", new object[1] { dataRow["last_name"] }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(worksheet.Cells[num7, 3], null, "Value", new object[1] { dataRow["first_name"] }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(worksheet.Cells[num7, 4], null, "Value", new object[1] { Strings.Mid(Conversions.ToString(dataRow["middle_name"]), 1, 1) + "." }, null, null, OptimisticSet: false, RValueBase: true);
					object left = dataRow["loan_type"];
					if (Operators.ConditionalCompareObjectEqual(left, "S", TextCompare: false))
					{
						NewLateBinding.LateSetComplex(worksheet.Cells[num7, 5], null, "Value", new object[1] { "S" }, null, null, OptimisticSet: false, RValueBase: true);
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "C", TextCompare: false))
					{
						NewLateBinding.LateSetComplex(worksheet.Cells[num7, 5], null, "Value", new object[1] { "C" }, null, null, OptimisticSet: false, RValueBase: true);
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "E", TextCompare: false))
					{
						NewLateBinding.LateSetComplex(worksheet.Cells[num7, 5], null, "Value", new object[1] { "E" }, null, null, OptimisticSet: false, RValueBase: true);
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "M", TextCompare: false))
					{
						NewLateBinding.LateSetComplex(worksheet.Cells[num7, 5], null, "Value", new object[1] { "M" }, null, null, OptimisticSet: false, RValueBase: true);
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "I", TextCompare: false))
					{
						NewLateBinding.LateSetComplex(worksheet.Cells[num7, 5], null, "Value", new object[1] { "I" }, null, null, OptimisticSet: false, RValueBase: true);
					}
					NewLateBinding.LateSetComplex(worksheet.Cells[num7, 6], null, "Value", new object[1] { Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["loan_date"]), "MM/dd/yyyy") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(worksheet.Cells[num7, 7], null, "Value", new object[1] { Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["loan_amount"]), "0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(worksheet.Cells[num7, 8], null, "Value", new object[1] { Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["penalty"]), "0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(worksheet.Cells[num7, 9], null, "Value", new object[1] { Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount_due"]), "0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(worksheet.Cells[num7, 10], null, "Value", new object[1] { Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount_paid"]), "0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(worksheet.Cells[num7, 14], null, "Value", new object[1] { "True" }, null, null, OptimisticSet: false, RValueBase: true);
					num3 = Conversions.ToDecimal(Operators.AddObject(num3, dataRow["amount_due"]));
					num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["amount_paid"]));
					((Excel._Worksheet)worksheet).get_Range((object)("A" + Conversions.ToString(num7) + ":I" + Conversions.ToString(num7)), RuntimeHelpers.GetObjectValue(Missing.Value)).Interior.Color = Information.RGB(255, 255, 153);
					((Excel._Worksheet)worksheet).get_Range((object)("A" + Conversions.ToString(num7) + ":I" + Conversions.ToString(num7)), RuntimeHelpers.GetObjectValue(Missing.Value)).Font.Color = Information.RGB(153, 51, 0);
					((Excel._Worksheet)worksheet).get_Range((object)("J" + Conversions.ToString(num7) + ":M" + Conversions.ToString(num7)), RuntimeHelpers.GetObjectValue(Missing.Value)).Interior.Color = Information.RGB(204, 255, 204);
					((Excel._Worksheet)worksheet).get_Range((object)("J" + Conversions.ToString(num7) + ":M" + Conversions.ToString(num7)), RuntimeHelpers.GetObjectValue(Missing.Value)).Font.Color = Information.RGB(0, 128, 0);
					((Excel._Worksheet)worksheet).get_Range((object)("A" + Conversions.ToString(num7) + ":M" + Conversions.ToString(num7)), RuntimeHelpers.GetObjectValue(Missing.Value)).Borders[Excel.XlBordersIndex.xlEdgeBottom].LineStyle = Excel.XlLineStyle.xlContinuous;
					((Excel._Worksheet)worksheet).get_Range((object)("A" + Conversions.ToString(num7) + ":M" + Conversions.ToString(num7)), RuntimeHelpers.GetObjectValue(Missing.Value)).Borders.Color = Information.RGB(128, 128, 128);
					int num8 = 0;
					do
					{
						((Excel._Worksheet)worksheet).get_Range((object)(array[num8] + Conversions.ToString(num7)), RuntimeHelpers.GetObjectValue(Missing.Value)).Borders[Excel.XlBordersIndex.xlEdgeLeft].LineStyle = Excel.XlLineStyle.xlContinuous;
						num8++;
					}
					while (num8 <= 13);
					num7++;
					num5++;
				}
				NewLateBinding.LateSetComplex(worksheet.Cells[6, 4], null, "Value", new object[1] { num5 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(worksheet.Cells[6, 9], null, "Value", new object[1] { Strings.Format(num4, "0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(worksheet.Cells[8, 9], null, "Value", new object[1] { Strings.Format(num3, "0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				worksheet = (Excel.Worksheet)workbook.Worksheets["Sheet2"];
				NewLateBinding.LateSetComplex(worksheet.Cells[5, 5], null, "Value", new object[1] { "SSSLOAN" + Conversions.ToString(nudOtherYear.Value) + Conversions.ToString(nudOtherMonth.Value) }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(worksheet.Cells[6, 5], null, "Value", new object[1] { text }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(worksheet.Cells[7, 5], null, "Value", new object[1] { text2 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(worksheet.Cells[8, 5], null, "Value", new object[1] { Strings.Format(Conversions.ToDate(Conversions.ToString(nudOtherMonth.Value) + "/01/" + Conversions.ToString(nudOtherYear.Value))) }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(worksheet.Cells[9, 5], null, "Value", new object[1] { num5 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(worksheet.Cells[10, 5], null, "Value", new object[1] { Strings.Format(num4, "0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(worksheet.Cells[12, 5], null, "Value", new object[1] { Strings.Format(num6, "0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(worksheet.Cells[13, 5], null, "Value", new object[1] { Strings.Trim(text13) }, null, null, OptimisticSet: false, RValueBase: true);
				if (Operators.CompareString(text13, "", TextCompare: false) != 0)
				{
					NewLateBinding.LateSetComplex(worksheet.Cells[14, 5], null, "Value", new object[1] { Strings.Format(dateTime, "MM/dd/yyyy") }, null, null, OptimisticSet: false, RValueBase: true);
				}
				workbook.Save();
				workbook.Close(RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value));
			}
			else if (optLMS.Checked | optMetrov2019.Checked)
			{
				FileStream stream = new FileStream(txtFilePath.Text, FileMode.Create);
				StreamWriter streamWriter = new StreamWriter(stream, Encoding.UTF8);
				DataRow[] array2 = mySSSLoanDSGrid.Tables["RPSSSLoan"].Select("", "last_name ASC, first_name ASC, middle_name ASC");
				value = Strings.UCase(value);
				if (Strings.Len(value) >= 30)
				{
					value = Strings.Mid(value, 1, 30);
				}
				else
				{
					num = Strings.Len(value);
					int num9 = 30 - num;
					for (int num7 = 1; num7 <= num9; num7++)
					{
						value += " ";
					}
				}
				text12 = ((!optMetrov2019.Checked) ? "" : ("C2" + txtRepaymentNumber.Text.Trim() + Strings.Format(dtpPaymentDate.Value, "yyyyMMdd")));
				if (decimal.Compare(nudOtherMonth.Value, 10m) >= 0)
				{
					streamWriter.WriteLine("00" + Strings.RTrim(text2) + value + Strings.Mid(Conversions.ToString(nudOtherYear.Value), 3, 2) + Conversions.ToString(nudOtherMonth.Value) + text12);
				}
				else
				{
					streamWriter.WriteLine("00" + Strings.RTrim(text2) + value + Strings.Mid(Conversions.ToString(nudOtherYear.Value), 3, 2) + "0" + Conversions.ToString(nudOtherMonth.Value) + text12);
				}
				DataRow[] array4 = array2;
				foreach (DataRow dataRow in array4)
				{
					text3 = Conversions.ToString(dataRow["sss_no"]);
					object[] array5;
					DataRow dataRow2;
					bool[] array6;
					object obj = NewLateBinding.LateGet(null, typeof(Strings), "UCase", array5 = new object[1] { (dataRow2 = dataRow)["last_name"] }, null, null, array6 = new bool[1] { true });
					if (array6[0])
					{
						dataRow2["last_name"] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array5[0]));
					}
					text6 = Conversions.ToString(obj);
					if (num > 15)
					{
						text6 = Strings.Mid(text6, 1, 15);
					}
					else
					{
						num = Strings.Len(text6);
						int num10 = 15 - num;
						for (int num7 = 1; num7 <= num10; num7++)
						{
							text6 += " ";
						}
					}
					object obj2 = NewLateBinding.LateGet(null, typeof(Strings), "UCase", array5 = new object[1] { (dataRow2 = dataRow)["first_name"] }, null, null, array6 = new bool[1] { true });
					if (array6[0])
					{
						dataRow2["first_name"] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array5[0]));
					}
					text4 = Conversions.ToString(obj2);
					if (num > 15)
					{
						text4 = Strings.Mid(text4, 1, 15);
					}
					else
					{
						num = Strings.Len(text4);
						int num11 = 15 - num;
						for (int num7 = 1; num7 <= num11; num7++)
						{
							text4 += " ";
						}
					}
					text5 = Strings.UCase(Strings.Mid(Conversions.ToString(dataRow["middle_name"]), 1, 1));
					if (Operators.CompareString(text5, "", TextCompare: false) == 0)
					{
						text5 = " ";
					}
					object left2 = dataRow["loan_type"];
					if (Operators.ConditionalCompareObjectEqual(left2, "S", TextCompare: false))
					{
						text8 = "S";
					}
					else if (Operators.ConditionalCompareObjectEqual(left2, "C", TextCompare: false))
					{
						text8 = "C";
					}
					else if (Operators.ConditionalCompareObjectEqual(left2, "E", TextCompare: false))
					{
						text8 = "E";
					}
					else if (Operators.ConditionalCompareObjectEqual(left2, "M", TextCompare: false))
					{
						text8 = "M";
					}
					else if (Operators.ConditionalCompareObjectEqual(left2, "I", TextCompare: false))
					{
						text8 = "I";
					}
					text7 = Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["loan_date"]), "yyMMdd");
					text9 = Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["loan_amount"]), "000000");
					text11 = "0000000";
					text10 = Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount_paid"]), "00000.00");
					text10 = Strings.Replace(text10, ".", "");
					num3 = Conversions.ToDecimal(Operators.AddObject(num3, dataRow["amount_due"]));
					num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["amount_paid"]));
					CheckRemark(Conversions.ToInteger(dataRow["employee_code"]));
					if (blnSeparated)
					{
						streamWriter.WriteLine("10" + text3 + text6 + text4 + text5 + " " + text8 + text7 + text9 + text11 + text10 + " T");
					}
					else if (blnNewlyHired)
					{
						streamWriter.WriteLine("10" + text3 + text6 + text4 + text5 + " " + text8 + text7 + text9 + text11 + text10 + " H");
					}
					else if (optLMS.Checked)
					{
						streamWriter.WriteLine("10" + text3 + text6 + text4 + text5 + " " + text8 + text7 + text9 + text11 + text10);
					}
					else
					{
						streamWriter.WriteLine("10" + text3 + text6 + text4 + text5 + " " + text8 + text7 + text9 + text11 + text10 + "  ");
					}
					num2++;
				}
				text10 = Strings.Format(num4, "000000.00");
				text10 = Strings.Replace(text10, ".", "");
				if (optLMS.Checked)
				{
					streamWriter.WriteLine("99" + Strings.Format(num2, "0000") + "000000000" + text10);
				}
				else if (optMetrov2019.Checked)
				{
					streamWriter.WriteLine("99" + Strings.Format(num2, "000000") + "000000000000" + text10);
				}
				streamWriter.Close();
			}
			if (flag)
			{
				if (optML1Individual.Checked)
				{
					frmRPViewerReport2.strReportForm = "frmRPSSSLoan";
					frmRPViewerReport2.strReportTable = "RPSSSLoan";
					frmRPViewerReport2.strReportType = "ML1 Individual";
					frmRPViewerReport2.strApplicablePeriod = Strings.Format(nudOtherMonth.Value, "00") + "-" + Conversions.ToString(nudOtherYear.Value);
					frmRPViewerReport2.myPublicDS = mySSSLoanDSGrid;
					frmRPViewerReport2.strFormType = "REPORT";
					frmRPViewerReport2.Show();
					frmRPViewerReport2.ProcessReport();
					UseWaitCursor = false;
					Enabled = true;
				}
				else if (optML1All.Checked)
				{
					frmRPViewerReport2.strReportForm = "frmRPSSSLoan";
					frmRPViewerReport2.strReportTable = "RPSSSLoan";
					frmRPViewerReport2.strReportType = "ML1 All";
					frmRPViewerReport2.strApplicablePeriod = Strings.Format(nudOtherMonth.Value, "00") + "-" + Conversions.ToString(nudOtherYear.Value);
					frmRPViewerReport2.myPublicDS = mySSSLoanDSGrid;
					frmRPViewerReport2.strFormType = "REPORT";
					frmRPViewerReport2.Show();
					frmRPViewerReport2.ProcessReport();
					UseWaitCursor = false;
					Enabled = true;
				}
				else if (optSummaryFile.Checked)
				{
					modMessages.DoneFileInfo();
					nudOtherYear.Focus();
					UseWaitCursor = false;
					Enabled = true;
				}
				else if (optLMS.Checked | optMetrov2019.Checked)
				{
					modMessages.DoneFileInfo();
					nudOtherYear.Focus();
					UseWaitCursor = false;
					Enabled = true;
				}
				else if (optSummaryPaper.Checked)
				{
					frmRPViewerReport2.strReportForm = "frmRPSSSLoan";
					frmRPViewerReport2.strReportTable = "RPSSSLoan";
					frmRPViewerReport2.decSSSLoanAmountDue = decTotalAmountDue;
					frmRPViewerReport2.decSSSLoanAmountPaid = decTotalAmountPaid;
					frmRPViewerReport2.strApplicablePeriod = Strings.Format(nudOtherMonth.Value, "00") + "-" + Conversions.ToString(nudOtherYear.Value);
					frmRPViewerReport2.intSSSLoanTotalCount = intTotalCount;
					frmRPViewerReport2.myPublicDS = mySSSLoanDSGrid;
					frmRPViewerReport2.strFormType = "REPORT";
					frmRPViewerReport2.Show();
					frmRPViewerReport2.ProcessReport();
					UseWaitCursor = false;
					Enabled = true;
				}
			}
			else
			{
				Enabled = true;
				modMessages.NoRecordInfo();
			}
		}
	}

	private void btnSVPath_Click(object sender, EventArgs e)
	{
		if (optSummaryFile.Checked)
		{
			sdlgFile.FileName = "SSSLOAN_" + Conversions.ToString(nudOtherYear.Value) + Conversions.ToString(nudOtherMonth.Value) + ".xls";
		}
		else
		{
			sdlgFile.FileName = "SSSLOAN_" + Conversions.ToString(nudOtherYear.Value) + Conversions.ToString(nudOtherMonth.Value) + ".txt";
		}
		if (sdlgFile.ShowDialog() == DialogResult.OK)
		{
			new FileInfo(sdlgFile.FileName);
			txtFilePath.Text = sdlgFile.FileName;
		}
	}

	private void frmRPSSSLoan_Load(object sender, EventArgs e)
	{
		txtFilePath.lblAssign = lblFilePath;
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		nudOtherMonth.Value = new decimal(DateAndTime.Now.Month);
		if (DateAndTime.Now.Year > 2050)
		{
			nudOtherYear.Value = 2050m;
		}
		else
		{
			nudOtherYear.Value = new decimal(DateAndTime.Now.Year);
		}
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = "SELECT period_schedule, period_other_month, period_other_day FROM Company_Policy WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			strPeriodSchedule = Conversions.ToString(sqlDataReader.GetValue(0));
			intPeriodMonth = Conversions.ToInteger(sqlDataReader.GetValue(1));
			intPeriodDay = Conversions.ToInteger(sqlDataReader.GetValue(2));
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		CheckPeriod();
		MonthFill(0.0);
		SSSLoanFIll(0.0);
	}

	private void optLMS_CheckedChanged(object sender, EventArgs e)
	{
		if (optLMS.Checked)
		{
			btnSVPath.Enabled = true;
			grpEgov.Enabled = false;
		}
	}

	private void optMetrov2019_CheckedChanged(object sender, EventArgs e)
	{
		if (optMetrov2019.Checked)
		{
			btnSVPath.Enabled = true;
			grpEgov.Enabled = true;
		}
	}

	private void optML1Individual_CheckedChanged(object sender, EventArgs e)
	{
		if (optML1Individual.Checked)
		{
			btnSVPath.Enabled = false;
			grpEgov.Enabled = false;
		}
	}

	private void optML1All_CheckedChanged(object sender, EventArgs e)
	{
		if (optML1All.Checked)
		{
			btnSVPath.Enabled = false;
			grpEgov.Enabled = false;
		}
	}

	private void optSummaryPaper_CheckedChanged(object sender, EventArgs e)
	{
		if (optSummaryPaper.Checked)
		{
			btnSVPath.Enabled = false;
			grpEgov.Enabled = false;
		}
	}

	private void optSummaryFile_CheckedChanged(object sender, EventArgs e)
	{
		if (optSummaryFile.Checked)
		{
			btnSVPath.Enabled = true;
			grpEgov.Enabled = false;
		}
	}

	private void nudOtherMonth_ValueChanged(object sender, EventArgs e)
	{
		CheckPeriod();
	}

	private void nudOtherYear_ValueChanged(object sender, EventArgs e)
	{
		CheckPeriod();
	}

	private void btnSVPath_EnabledChanged(object sender, EventArgs e)
	{
		if (btnSVPath.Enabled)
		{
			txtFilePath.Enabled = true;
		}
		else
		{
			txtFilePath.Enabled = false;
		}
	}
}
