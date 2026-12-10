using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Payroll_App;

[DesignerGenerated]
public class frmRPSSS : frmOK
{
	private IContainer components;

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
	[AccessedThroughProperty("grpType")]
	private GroupBox _grpType;

	[CompilerGenerated]
	[AccessedThroughProperty("optSSSCertificate")]
	private RadioButton _optSSSCertificate;

	[CompilerGenerated]
	[AccessedThroughProperty("optSSSDetail")]
	private RadioButton _optSSSDetail;

	[CompilerGenerated]
	[AccessedThroughProperty("btnSVPath")]
	private Button _btnSVPath;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFilePath")]
	private Label _lblFilePath;

	[CompilerGenerated]
	[AccessedThroughProperty("txtFilePath")]
	private ccTextBox _txtFilePath;

	[CompilerGenerated]
	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[CompilerGenerated]
	[AccessedThroughProperty("sdlgFile")]
	private SaveFileDialog _sdlgFile;

	[CompilerGenerated]
	[AccessedThroughProperty("nudOtherYear")]
	private ccNumericUpDown _nudOtherYear;

	[CompilerGenerated]
	[AccessedThroughProperty("nudOtherMonth")]
	private ccNumericUpDown _nudOtherMonth;

	[CompilerGenerated]
	[AccessedThroughProperty("optContributionSalary")]
	private RadioButton _optContributionSalary;

	[CompilerGenerated]
	[AccessedThroughProperty("optAMSCCLFile")]
	private RadioButton _optAMSCCLFile;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlProgressBar")]
	private Panel _pnlProgressBar;

	[CompilerGenerated]
	[AccessedThroughProperty("prbProgress")]
	private ProgressBar _prbProgress;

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

	private string strRPSSSNo;

	private string strSSSFileCode;

	private string strSSSEmployer;

	private string strSSSBranchCode;

	private string strPaymentSBR;

	private string strPaymentDate;

	private double dblPaymentAmount;

	private string strSSSHour;

	private DateTime datBeginSelection;

	private DateTime datEndSelection;

	private string strPeriodSchedule;

	private int intPeriodMonth;

	private int intPeriodDay;

	private DateTime datEmploymentStart;

	private DateTime datEmploymentEnd;

	private string strEmploymentBenefit;

	private int intSharePeriodMonth;

	private int intSharePeriodYear;

	private string strTripFeatureON;

	private SqlDataAdapter mySSSDAGrid;

	private DataSet mySSSDSGrid;

	private SqlDataAdapter myMonthDAGrid;

	private DataSet myMonthDSGrid;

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

	internal virtual RadioButton optSSSCertificate
	{
		[CompilerGenerated]
		get
		{
			return _optSSSCertificate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optSSSSummary_CheckedChanged;
			RadioButton radioButton = _optSSSCertificate;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optSSSCertificate = value;
			radioButton = _optSSSCertificate;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optSSSDetail
	{
		[CompilerGenerated]
		get
		{
			return _optSSSDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optSSSDetail_CheckedChanged;
			RadioButton radioButton = _optSSSDetail;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optSSSDetail = value;
			radioButton = _optSSSDetail;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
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

	internal virtual RadioButton optContributionSalary
	{
		[CompilerGenerated]
		get
		{
			return _optContributionSalary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optContributionSalary_CheckedChanged;
			RadioButton radioButton = _optContributionSalary;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optContributionSalary = value;
			radioButton = _optContributionSalary;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optAMSCCLFile
	{
		[CompilerGenerated]
		get
		{
			return _optAMSCCLFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optAMSCCLFile_CheckedChanged;
			RadioButton radioButton = _optAMSCCLFile;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optAMSCCLFile = value;
			radioButton = _optAMSCCLFile;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual Panel pnlProgressBar
	{
		[CompilerGenerated]
		get
		{
			return _pnlProgressBar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlProgressBar = value;
		}
	}

	internal virtual ProgressBar prbProgress
	{
		[CompilerGenerated]
		get
		{
			return _prbProgress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_prbProgress = value;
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

	public frmRPSSS()
	{
		Load += frmRPSSS_Load;
		intRPEmployeeCode = 0;
		strRPLastName = "";
		strRPFirtName = "";
		strRPMiddleName = "";
		strRPSuffix = "";
		strRPTIN = "";
		strRPSSSNo = "";
		strSSSFileCode = "";
		strSSSEmployer = "";
		strSSSBranchCode = "";
		strPaymentSBR = "";
		strPaymentDate = "";
		strSSSHour = "";
		mySSSDAGrid = new SqlDataAdapter();
		mySSSDSGrid = new DataSet();
		myMonthDAGrid = new SqlDataAdapter();
		myMonthDSGrid = new DataSet();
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
		this._nudOtherYear = new Payroll_App.ccNumericUpDown();
		this._nudOtherMonth = new Payroll_App.ccNumericUpDown();
		this._lblDeMinimisBenefit = new System.Windows.Forms.Label();
		this._grpType = new System.Windows.Forms.GroupBox();
		this._optSSSDetail = new System.Windows.Forms.RadioButton();
		this._optSSSCertificate = new System.Windows.Forms.RadioButton();
		this._optContributionSalary = new System.Windows.Forms.RadioButton();
		this._optAMSCCLFile = new System.Windows.Forms.RadioButton();
		this._lblDateRangeData = new System.Windows.Forms.Label();
		this._lblPeriod = new System.Windows.Forms.Label();
		this._lblYear = new System.Windows.Forms.Label();
		this._btnSVPath = new System.Windows.Forms.Button();
		this._lblFilePath = new System.Windows.Forms.Label();
		this._txtFilePath = new Payroll_App.ccTextBox();
		this._Panel1 = new System.Windows.Forms.Panel();
		this._sdlgFile = new System.Windows.Forms.SaveFileDialog();
		this._pnlProgressBar = new System.Windows.Forms.Panel();
		this._prbProgress = new System.Windows.Forms.ProgressBar();
		this._lblNote = new System.Windows.Forms.Label();
		this._pnlData.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._nudOtherYear).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._nudOtherMonth).BeginInit();
		this._grpType.SuspendLayout();
		this._Panel1.SuspendLayout();
		this._pnlProgressBar.SuspendLayout();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(598, 240);
		this.btnOK.TabIndex = 2;
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(654, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(624, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(606, 25);
		this.btnTitle.Text = "REPORT - SSS";
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._nudOtherYear);
		this._pnlData.Controls.Add(this._nudOtherMonth);
		this._pnlData.Controls.Add(this._lblDeMinimisBenefit);
		this._pnlData.Controls.Add(this._grpType);
		this._pnlData.Controls.Add(this._lblDateRangeData);
		this._pnlData.Controls.Add(this._lblPeriod);
		this._pnlData.Controls.Add(this._lblYear);
		this._pnlData.Location = new System.Drawing.Point(11, 62);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(667, 117);
		this._pnlData.TabIndex = 0;
		this._nudOtherYear.ForeColor = System.Drawing.Color.Black;
		this._nudOtherYear.Location = new System.Drawing.Point(92, 23);
		this._nudOtherYear.Maximum = new decimal(new int[4] { 2050, 0, 0, 0 });
		this._nudOtherYear.Minimum = new decimal(new int[4] { 2016, 0, 0, 0 });
		this._nudOtherYear.Name = "nudOtherYear";
		this._nudOtherYear.Size = new System.Drawing.Size(61, 20);
		this._nudOtherYear.TabIndex = 0;
		this._nudOtherYear.Value = new decimal(new int[4] { 2050, 0, 0, 0 });
		this._nudOtherMonth.ForeColor = System.Drawing.Color.Black;
		this._nudOtherMonth.Location = new System.Drawing.Point(248, 23);
		this._nudOtherMonth.Maximum = new decimal(new int[4] { 12, 0, 0, 0 });
		this._nudOtherMonth.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this._nudOtherMonth.Name = "nudOtherMonth";
		this._nudOtherMonth.Size = new System.Drawing.Size(36, 20);
		this._nudOtherMonth.TabIndex = 1;
		this._nudOtherMonth.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		this._lblDeMinimisBenefit.BackColor = System.Drawing.Color.Transparent;
		this._lblDeMinimisBenefit.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDeMinimisBenefit.ForeColor = System.Drawing.Color.Black;
		this._lblDeMinimisBenefit.Location = new System.Drawing.Point(19, 48);
		this._lblDeMinimisBenefit.Name = "lblDeMinimisBenefit";
		this._lblDeMinimisBenefit.Size = new System.Drawing.Size(265, 16);
		this._lblDeMinimisBenefit.TabIndex = 102;
		this._lblDeMinimisBenefit.Text = "Date Range";
		this._lblDeMinimisBenefit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._grpType.Controls.Add(this._optSSSDetail);
		this._grpType.Controls.Add(this._optSSSCertificate);
		this._grpType.Controls.Add(this._optContributionSalary);
		this._grpType.Controls.Add(this._optAMSCCLFile);
		this._grpType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpType.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpType.Location = new System.Drawing.Point(290, 11);
		this._grpType.Name = "grpType";
		this._grpType.Size = new System.Drawing.Size(359, 80);
		this._grpType.TabIndex = 2;
		this._grpType.TabStop = false;
		this._grpType.Text = "Type";
		this._optSSSDetail.AutoSize = true;
		this._optSSSDetail.Enabled = false;
		this._optSSSDetail.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optSSSDetail.ForeColor = System.Drawing.Color.Black;
		this._optSSSDetail.Location = new System.Drawing.Point(212, 26);
		this._optSSSDetail.Name = "optSSSDetail";
		this._optSSSDetail.Size = new System.Drawing.Size(134, 19);
		this._optSSSDetail.TabIndex = 2;
		this._optSSSDetail.Text = "R3 Contribution List";
		this._optSSSDetail.UseVisualStyleBackColor = true;
		this._optSSSCertificate.AutoSize = true;
		this._optSSSCertificate.Enabled = false;
		this._optSSSCertificate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optSSSCertificate.ForeColor = System.Drawing.Color.Black;
		this._optSSSCertificate.Location = new System.Drawing.Point(212, 47);
		this._optSSSCertificate.Name = "optSSSCertificate";
		this._optSSSCertificate.Size = new System.Drawing.Size(133, 19);
		this._optSSSCertificate.TabIndex = 3;
		this._optSSSCertificate.Text = "R3 Certificate && File";
		this._optSSSCertificate.UseVisualStyleBackColor = true;
		this._optContributionSalary.AutoSize = true;
		this._optContributionSalary.Checked = true;
		this._optContributionSalary.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optContributionSalary.ForeColor = System.Drawing.Color.Black;
		this._optContributionSalary.Location = new System.Drawing.Point(12, 26);
		this._optContributionSalary.Name = "optContributionSalary";
		this._optContributionSalary.Size = new System.Drawing.Size(142, 19);
		this._optContributionSalary.TabIndex = 0;
		this._optContributionSalary.TabStop = true;
		this._optContributionSalary.Text = "Contribution && Salary";
		this._optContributionSalary.UseVisualStyleBackColor = true;
		this._optAMSCCLFile.AutoSize = true;
		this._optAMSCCLFile.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optAMSCCLFile.ForeColor = System.Drawing.Color.Black;
		this._optAMSCCLFile.Location = new System.Drawing.Point(12, 47);
		this._optAMSCCLFile.Name = "optAMSCCLFile";
		this._optAMSCCLFile.Size = new System.Drawing.Size(198, 19);
		this._optAMSCCLFile.TabIndex = 1;
		this._optAMSCCLFile.Text = "AMS CCL (Contribution List) File";
		this._optAMSCCLFile.UseVisualStyleBackColor = true;
		this._lblDateRangeData.BackColor = System.Drawing.Color.White;
		this._lblDateRangeData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblDateRangeData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDateRangeData.ForeColor = System.Drawing.Color.Black;
		this._lblDateRangeData.Location = new System.Drawing.Point(19, 68);
		this._lblDateRangeData.Name = "lblDateRangeData";
		this._lblDateRangeData.Size = new System.Drawing.Size(265, 23);
		this._lblDateRangeData.TabIndex = 91;
		this._lblDateRangeData.Text = "NEW";
		this._lblDateRangeData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblPeriod.AutoSize = true;
		this._lblPeriod.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPeriod.ForeColor = System.Drawing.Color.Black;
		this._lblPeriod.Location = new System.Drawing.Point(159, 24);
		this._lblPeriod.Name = "lblPeriod";
		this._lblPeriod.Size = new System.Drawing.Size(83, 15);
		this._lblPeriod.TabIndex = 88;
		this._lblPeriod.Text = "Period Month";
		this._lblYear.AutoSize = true;
		this._lblYear.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblYear.ForeColor = System.Drawing.Color.Black;
		this._lblYear.Location = new System.Drawing.Point(16, 23);
		this._lblYear.Name = "lblYear";
		this._lblYear.Size = new System.Drawing.Size(70, 15);
		this._lblYear.TabIndex = 90;
		this._lblYear.Text = "Period Year";
		this._btnSVPath.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnSVPath.FlatAppearance.BorderSize = 0;
		this._btnSVPath.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnSVPath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnSVPath.ForeColor = System.Drawing.Color.Black;
		this._btnSVPath.Location = new System.Drawing.Point(619, 11);
		this._btnSVPath.Name = "btnSVPath";
		this._btnSVPath.Size = new System.Drawing.Size(30, 23);
		this._btnSVPath.TabIndex = 2;
		this._btnSVPath.Text = "...";
		this._btnSVPath.UseVisualStyleBackColor = false;
		this._lblFilePath.AutoSize = true;
		this._lblFilePath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFilePath.ForeColor = System.Drawing.Color.Gray;
		this._lblFilePath.Location = new System.Drawing.Point(11, 16);
		this._lblFilePath.Name = "lblFilePath";
		this._lblFilePath.Size = new System.Drawing.Size(54, 15);
		this._lblFilePath.TabIndex = 105;
		this._lblFilePath.Text = "File Path";
		this._txtFilePath.BackColor = System.Drawing.Color.White;
		this._txtFilePath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtFilePath.ForeColor = System.Drawing.Color.Black;
		this._txtFilePath.Location = new System.Drawing.Point(71, 12);
		this._txtFilePath.MaxLength = 500;
		this._txtFilePath.Name = "txtFilePath";
		this._txtFilePath.ReadOnly = true;
		this._txtFilePath.Size = new System.Drawing.Size(542, 23);
		this._txtFilePath.TabIndex = 1;
		this._Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._Panel1.Controls.Add(this._lblFilePath);
		this._Panel1.Controls.Add(this._txtFilePath);
		this._Panel1.Controls.Add(this._btnSVPath);
		this._Panel1.Location = new System.Drawing.Point(11, 185);
		this._Panel1.Name = "Panel1";
		this._Panel1.Size = new System.Drawing.Size(667, 49);
		this._Panel1.TabIndex = 1;
		this._sdlgFile.Filter = "All Files (*.*)|*.*";
		this._pnlProgressBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlProgressBar.Controls.Add(this._prbProgress);
		this._pnlProgressBar.Location = new System.Drawing.Point(195, 113);
		this._pnlProgressBar.Name = "pnlProgressBar";
		this._pnlProgressBar.Size = new System.Drawing.Size(301, 50);
		this._pnlProgressBar.TabIndex = 113;
		this._pnlProgressBar.Visible = false;
		this._prbProgress.Location = new System.Drawing.Point(14, 13);
		this._prbProgress.Name = "prbProgress";
		this._prbProgress.Size = new System.Drawing.Size(271, 23);
		this._prbProgress.TabIndex = 79;
		this._lblNote.AutoSize = true;
		this._lblNote.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNote.ForeColor = System.Drawing.Color.Firebrick;
		this._lblNote.Location = new System.Drawing.Point(12, 245);
		this._lblNote.Name = "lblNote";
		this._lblNote.Size = new System.Drawing.Size(310, 13);
		this._lblNote.TabIndex = 114;
		this._lblNote.Text = "Note: For AMS CCL File, Open the text file and save it again as ASCII.";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(690, 277);
		base.Controls.Add(this._lblNote);
		base.Controls.Add(this._pnlProgressBar);
		base.Controls.Add(this._Panel1);
		base.Controls.Add(this._pnlData);
		base.Name = "frmRPSSS";
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this._Panel1, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this._pnlProgressBar, 0);
		base.Controls.SetChildIndex(this._lblNote, 0);
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._nudOtherYear).EndInit();
		((System.ComponentModel.ISupportInitialize)this._nudOtherMonth).EndInit();
		this._grpType.ResumeLayout(false);
		this._grpType.PerformLayout();
		this._Panel1.ResumeLayout(false);
		this._Panel1.PerformLayout();
		this._pnlProgressBar.ResumeLayout(false);
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void MonthFill(double dblCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[11];
		myMonthDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS ref_code, 0 AS period_month, '' AS payroll_type, 0.0 AS salary_rate, '' AS salary_rate_type, 0 AS day_type_code, 0.0 AS hour_absent, 0.0 AS hour_attendance, 0.0 AS hour_tardiness, 0.0 AS hour_undertime, 0 AS detail_code, CONVERT(date, '01/01/0001') AS [date], '' AS detail_name, '' AS remark, 0.0 AS amount, 0.0 AS mwe_amount, 0.0 AS cola, 0.0 AS mwe_cola, 0 AS trip_code, '' AS trip_name, 0 AS trip_type_code, '' AS trip_type_name FROM Payroll WHERE ref_code = 0", selectConnection);
		myMonthDAGrid.Fill(myMonthDSGrid, "RPPayroll");
		array[0] = myMonthDSGrid.Tables[0].Columns["employee_code"];
		array[1] = myMonthDSGrid.Tables[0].Columns["ref_code"];
		array[2] = myMonthDSGrid.Tables[0].Columns["period_month"];
		array[3] = myMonthDSGrid.Tables[0].Columns["payroll_type"];
		array[4] = myMonthDSGrid.Tables[0].Columns["salary_rate"];
		array[5] = myMonthDSGrid.Tables[0].Columns["salary_rate_type"];
		array[6] = myMonthDSGrid.Tables[0].Columns["day_type_code"];
		array[7] = myMonthDSGrid.Tables[0].Columns["date"];
		array[8] = myMonthDSGrid.Tables[0].Columns["detail_code"];
		array[9] = myMonthDSGrid.Tables[0].Columns["trip_code"];
		array[10] = myMonthDSGrid.Tables[0].Columns["trip_type_code"];
		myMonthDSGrid.Tables[0].PrimaryKey = array;
		DataColumn[] array2 = new DataColumn[1];
		myMonthDAGrid = new SqlDataAdapter("SELECT code, name FROM Day_Type", selectConnection);
		myMonthDAGrid.Fill(myMonthDSGrid, "Day_Type");
		array2[0] = myMonthDSGrid.Tables[1].Columns["code"];
		myMonthDSGrid.Tables[1].PrimaryKey = array2;
		DataColumn[] array3 = new DataColumn[1];
		myMonthDAGrid = new SqlDataAdapter("SELECT code, last_name, first_name, middle_name, suffix, pagibig, philhealth, sss, tin, (SELECT TOP 1 Tax_Status.name FROM Employee_Tax_Status INNER JOIN Tax_Status ON Employee_Tax_Status.tax_status_code = Tax_Status.code WHERE employee_code = Employee.code ORDER BY [date] DESC) AS status, alias FROM Employee", selectConnection);
		myMonthDAGrid.Fill(myMonthDSGrid, "Employee");
		array3[0] = myMonthDSGrid.Tables[2].Columns["code"];
		myMonthDSGrid.Tables[2].PrimaryKey = array3;
		DataColumn[] array4 = new DataColumn[8];
		myMonthDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS ref_code, 0 AS period_month, CONVERT(date, '01/01/0001') AS date_day, 0 AS trip_code, '' AS trip_name, 0 AS destination_code, 0 AS trip_type_code, '' AS trip_type_name, '' AS basic_mode, 0.0 AS salary, 0.0 AS eemr, 0.0 AS cola, '' AS mwe, 0.0 AS no_work, 0.0 AS present FROM Payroll WHERE ref_code = 0", selectConnection);
		myMonthDAGrid.Fill(myMonthDSGrid, "RPPayrollTrip");
		array4[0] = myMonthDSGrid.Tables[3].Columns["employee_code"];
		array4[1] = myMonthDSGrid.Tables[3].Columns["ref_code"];
		array4[2] = myMonthDSGrid.Tables[3].Columns["period_month"];
		array4[3] = myMonthDSGrid.Tables[3].Columns["date_day"];
		array4[4] = myMonthDSGrid.Tables[3].Columns["trip_code"];
		array4[5] = myMonthDSGrid.Tables[3].Columns["destination_code"];
		array4[6] = myMonthDSGrid.Tables[3].Columns["trip_type_code"];
		array4[7] = myMonthDSGrid.Tables[3].Columns["basic_mode"];
		myMonthDSGrid.Tables[3].PrimaryKey = array4;
	}

	private void MonthGridDelete()
	{
		myMonthDSGrid.Clear();
	}

	private void SSSFill(double dblCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[8];
		mySSSDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS ref_code, '' AS tin, '' AS sss_no, '' AS eGov_no, '' AS last_name, '' AS first_name, '' AS middle_name, '' AS suffix, 0.0 AS sss_amount, 0.0 AS ec, '' AS remark, '' AS hire_sep_date FROM Payroll WHERE ref_code = 0", selectConnection);
		mySSSDAGrid.Fill(mySSSDSGrid, "RPSSS");
		array[0] = mySSSDSGrid.Tables[0].Columns["employee_code"];
		array[1] = mySSSDSGrid.Tables[0].Columns["ref_code"];
		mySSSDSGrid.Tables[0].PrimaryKey = array;
		mySSSDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS ref_code, '' AS tin, '' AS sss_no, '' AS eGov_no, '' AS last_name, '' AS first_name, '' AS middle_name, '' AS suffix, 0.0 AS er, 0.0 AS ee, 0.0 AS ec, 0.0 AS mf_er, 0.0 AS mf_ee, 0.0 AS monthly_salary, '' AS remark, '' AS hire_sep_date, '' AS position, '' AS employee_freeze FROM Payroll WHERE ref_code = 0", selectConnection);
		mySSSDAGrid.Fill(mySSSDSGrid, "RPSSSSalary");
		array[0] = mySSSDSGrid.Tables[1].Columns["employee_code"];
		array[1] = mySSSDSGrid.Tables[1].Columns["ref_code"];
		mySSSDSGrid.Tables[1].PrimaryKey = array;
	}

	private void SSSGridDelete()
	{
		mySSSDSGrid.Clear();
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

	private void ComputeIncludeBasicSalary(double dblRefCode, int intEmployeeCode, string strName, DateTime datBeginCoverage, DateTime datEndCoverage, string strTableMode)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[11];
		int num = 0;
		string value = "";
		decimal num2 = 0m;
		decimal num3 = 0m;
		int num4 = 0;
		DataTable dataTable = ((Operators.CompareString(strTableMode, "MONTH", TextCompare: false) != 0) ? myMonthDSGrid.Tables["RPPayrollAnnual"] : myMonthDSGrid.Tables["RPPayroll"]);
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT period_month FROM Payroll INNER JOIN Payroll_Adjustment ON Payroll.ref_code = Payroll_Adjustment.ref_code WHERE Payroll_Adjustment.ref_code = " + Conversions.ToString(dblRefCode) + " AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND (Payroll_Adjustment.adjustment_code = 3 OR Payroll_Adjustment.adjustment_code = 4)";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			num4 = Conversions.ToInteger(sqlDataReader.GetValue(0));
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT adjustment_code, SUM(amount) AS amount FROM Payroll_Adjustment INNER JOIN Payroll ON Payroll_Adjustment.ref_code = Payroll.ref_code WHERE Payroll_Adjustment.ref_code = " + Conversions.ToString(dblRefCode) + " AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND (Payroll_Adjustment.adjustment_code = 3 OR Payroll_Adjustment.adjustment_code = 4)  GROUP BY Payroll_Adjustment.ref_code, adjustment_code";
		sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			do
			{
				num = Conversions.ToInteger(sqlDataReader.GetValue(0));
				if (num == 3)
				{
					value = "Include in Basic Salary";
					num2 = Conversions.ToDecimal(sqlDataReader.GetValue(1));
					num3 = 0m;
				}
				else
				{
					value = "Include in Basic Salary MWE";
					num2 = 0m;
					num3 = Conversions.ToDecimal(sqlDataReader.GetValue(1));
				}
				array[0] = intEmployeeCode;
				array[1] = dblRefCode;
				array[2] = num4;
				array[3] = "PAI";
				array[4] = 0;
				array[5] = "";
				array[6] = 0;
				array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
				array[8] = num;
				array[9] = 0;
				array[10] = 0;
				DataRow dataRow = dataTable.Rows.Find(array);
				if (dataRow == null)
				{
					dataRow = dataTable.NewRow();
					dataRow["employee_code"] = intEmployeeCode;
					dataRow["ref_code"] = dblRefCode;
					dataRow["period_month"] = num4;
					dataRow["payroll_type"] = "PAI";
					dataRow["salary_rate"] = 0;
					dataRow["salary_rate_type"] = "";
					dataRow["day_type_code"] = 0;
					dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
					dataRow["detail_code"] = num;
					dataRow["detail_name"] = value;
					dataRow["amount"] = num2;
					dataRow["mwe_amount"] = num3;
					dataRow["hour_absent"] = 0;
					dataRow["hour_attendance"] = 0;
					dataRow["remark"] = "";
					dataRow["cola"] = 0;
					dataRow["mwe_cola"] = 0;
					dataRow["trip_code"] = 0;
					dataRow["trip_name"] = 0;
					dataRow["trip_type_code"] = 0;
					dataRow["trip_type_name"] = 0;
					dataTable.Rows.Add(dataRow);
				}
				else
				{
					dataRow["amount"] = Operators.AddObject(dataRow["amount"], num2);
					dataRow["mwe_amount"] = Operators.AddObject(dataRow["mwe_amount"], num3);
				}
			}
			while (sqlDataReader.Read());
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT adjustment_code, SUM(amount) AS amount FROM Payroll_Adjustment INNER JOIN Payroll ON Payroll_Adjustment.ref_code = Payroll.ref_code WHERE Payroll_Adjustment.ref_code = " + Conversions.ToString(dblRefCode) + " AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND (Payroll_Adjustment.adjustment_code = " + Conversions.ToString(6) + " OR Payroll_Adjustment.adjustment_code = " + Conversions.ToString(7) + ")  GROUP BY Payroll_Adjustment.ref_code, adjustment_code";
		sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			do
			{
				num = Conversions.ToInteger(sqlDataReader.GetValue(0));
				switch (num)
				{
				case 6:
					value = "Include in OT";
					num2 = Conversions.ToDecimal(sqlDataReader.GetValue(1));
					num3 = 0m;
					break;
				case 7:
					value = "Include in OT MWE";
					num2 = 0m;
					num3 = Conversions.ToDecimal(sqlDataReader.GetValue(1));
					break;
				}
				array[0] = intEmployeeCode;
				array[1] = dblRefCode;
				array[2] = num4;
				array[3] = "PAO";
				array[4] = 0;
				array[5] = "";
				array[6] = 0;
				array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
				array[8] = num;
				array[9] = 0;
				array[10] = 0;
				DataRow dataRow = dataTable.Rows.Find(array);
				if (dataRow == null)
				{
					dataRow = dataTable.NewRow();
					dataRow["employee_code"] = intEmployeeCode;
					dataRow["ref_code"] = dblRefCode;
					dataRow["period_month"] = num4;
					dataRow["payroll_type"] = "PAO";
					dataRow["salary_rate"] = 0;
					dataRow["salary_rate_type"] = "";
					dataRow["day_type_code"] = 0;
					dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
					dataRow["detail_code"] = num;
					dataRow["detail_name"] = value;
					dataRow["hour_absent"] = 0;
					dataRow["hour_attendance"] = 0;
					dataRow["amount"] = num2;
					dataRow["mwe_amount"] = num3;
					dataRow["remark"] = "";
					dataRow["cola"] = 0;
					dataRow["mwe_cola"] = 0;
					dataRow["trip_code"] = 0;
					dataRow["trip_name"] = 0;
					dataRow["trip_type_code"] = 0;
					dataRow["trip_type_name"] = 0;
					dataTable.Rows.Add(dataRow);
				}
				else
				{
					dataRow["amount"] = Operators.AddObject(dataRow["amount"], num2);
					dataRow["mwe_amount"] = Operators.AddObject(dataRow["mwe_amount"], num3);
				}
			}
			while (sqlDataReader.Read());
		}
		sqlDataReader.Close();
		sqlConnection.Close();
	}

	private void ComputePayroll(double dblRefCode, int intEmployeeCode, string strName, DateTime datBeginCoverage, DateTime datEndCoverage, string strTableMode)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		SqlConnection sqlConnection2 = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand2 = new SqlCommand();
		SqlConnection sqlConnection3 = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand3 = new SqlCommand();
		object[] array = new object[11];
		decimal num = 0m;
		decimal num2 = 0m;
		decimal num3 = 0m;
		decimal num4 = 0m;
		decimal num5 = 0m;
		decimal num6 = 0m;
		decimal num7 = 0m;
		decimal num8 = 0m;
		string text = "";
		string text2 = "";
		int num9 = 0;
		int num10 = 0;
		string text3 = "";
		decimal num11 = 0m;
		decimal num12 = 0m;
		decimal num13 = 0m;
		int num14 = 0;
		decimal d = 0m;
		decimal d2 = 0m;
		decimal num15 = 0m;
		decimal num16 = 0m;
		decimal d3 = 0m;
		string companyPeriodSchedule = modFunctions.GetCompanyPeriodSchedule();
		int num17 = modFunctions.GetCompanyMonthlyRateMinimumDay();
		blnPass = true;
		DataTable dataTable = ((Operators.CompareString(strTableMode, "MONTH", TextCompare: false) != 0) ? myMonthDSGrid.Tables["RPPayrollAnnual"] : myMonthDSGrid.Tables["RPPayroll"]);
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		int num18 = 0;
		checked
		{
			int intDayRateCounter = default;
			int intMonthRateCounter = default;
			SqlDataReader sqlDataReader;
			do
			{
				DateTime dateTime;
				DateTime dateTime2;
				if (num18 == 0)
				{
					if (Operators.CompareString(companyPeriodSchedule, "R", TextCompare: false) == 0)
					{
						dateTime = datBeginCoverage;
						dateTime2 = datBeginCoverage.AddDays(14.0);
					}
					else
					{
						dateTime = datBeginCoverage;
						dateTime2 = datEndCoverage.AddDays(-15.0);
					}
					CheckComputeType(intEmployeeCode, dateTime, dateTime2, ref intDayRateCounter, ref intMonthRateCounter);
				}
				else
				{
					if (Operators.CompareString(companyPeriodSchedule, "R", TextCompare: false) == 0)
					{
						dateTime = datBeginCoverage.AddDays(15.0);
						dateTime2 = datEndCoverage;
					}
					else
					{
						dateTime = datEndCoverage.AddDays(-14.0);
						dateTime2 = datEndCoverage;
					}
					CheckComputeType(intEmployeeCode, dateTime, dateTime2, ref intDayRateCounter, ref intMonthRateCounter);
				}
				sqlCommand3.Connection = sqlConnection3;
				sqlConnection3.Open();
				if ((intDayRateCounter > 0) & (intMonthRateCounter == 0))
				{
					sqlCommand.CommandText = "SELECT Payroll_Attendance.ref_code, salary, salary_type, eemr, cola, mwe, day_type_code, day_type_rate_value, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM (SELECT ref_code, date_day, salary, salary_type, eemr, cola, mwe, day_type_code,  (SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= Payroll_Attendance.date_day AND Day_Type_Rate_Detail.day_type_code = Payroll_Attendance.day_type_code  ORDER BY [date] DESC) AS day_type_rate_value, [absent], present, tardiness, undertime FROM Payroll_Attendance WHERE Payroll_Attendance.ref_code = " + Conversions.ToString(dblRefCode) + " AND date_day BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "') AS Payroll_Attendance INNER JOIN Payroll ON Payroll_Attendance.ref_code = Payroll.ref_code GROUP BY Payroll_Attendance.ref_code, salary, salary_type, eemr, cola, mwe, day_type_code, day_type_rate_value, period_month";
					sqlDataReader = sqlCommand.ExecuteReader();
					if (sqlDataReader.Read())
					{
						do
						{
							num8 = Conversions.ToDecimal(sqlDataReader.GetValue(1));
							text = Conversions.ToString(sqlDataReader.GetValue(2));
							Conversions.ToDecimal(sqlDataReader.GetValue(4));
							text2 = Conversions.ToString(sqlDataReader.GetValue(5));
							num14 = Conversions.ToInteger(sqlDataReader.GetValue(6));
							d = Conversions.ToDecimal(sqlDataReader.GetValue(7));
							num4 = Conversions.ToDecimal(sqlDataReader.GetValue(10));
							num6 = Conversions.ToDecimal(sqlDataReader.GetValue(11));
							num7 = Conversions.ToDecimal(sqlDataReader.GetValue(12));
							num9 = Conversions.ToInteger(sqlDataReader.GetValue(8));
							if (Operators.CompareString(text2, "Y", TextCompare: false) != 0)
							{
								if (Operators.CompareString(text2, "N", TextCompare: false) == 0)
								{
									num2 = decimal.Multiply(decimal.Multiply(num8, decimal.Divide(num4, 8m)), d);
									num3 = 0m;
								}
							}
							else
							{
								num2 = 0m;
								num3 = decimal.Multiply(decimal.Multiply(num8, decimal.Divide(num4, 8m)), d);
							}
							array[0] = intEmployeeCode;
							array[1] = dblRefCode;
							array[2] = num9;
							array[3] = "PA";
							array[4] = num8;
							array[5] = text;
							array[6] = num14;
							array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
							array[8] = 0;
							array[9] = 0;
							array[10] = 0;
							DataRow dataRow = dataTable.Rows.Find(array);
							if (dataRow == null)
							{
								dataRow = dataTable.NewRow();
								dataRow["employee_code"] = intEmployeeCode;
								dataRow["ref_code"] = dblRefCode;
								dataRow["period_month"] = num9;
								dataRow["payroll_type"] = "PA";
								dataRow["salary_rate"] = num8;
								dataRow["salary_rate_type"] = text;
								dataRow["day_type_code"] = num14;
								dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
								dataRow["detail_code"] = 0;
								dataRow["detail_name"] = "";
								dataRow["hour_absent"] = 0;
								dataRow["hour_attendance"] = num4;
								dataRow["hour_tardiness"] = num6;
								dataRow["hour_undertime"] = num7;
								dataRow["remark"] = "";
								dataRow["amount"] = num2;
								dataRow["mwe_amount"] = num3;
								dataRow["cola"] = 0;
								dataRow["mwe_cola"] = 0;
								dataRow["trip_code"] = 0;
								dataRow["trip_name"] = 0;
								dataRow["trip_type_code"] = 0;
								dataRow["trip_type_name"] = 0;
								dataTable.Rows.Add(dataRow);
							}
							else
							{
								dataRow["hour_attendance"] = Operators.AddObject(dataRow["hour_attendance"], num4);
								dataRow["hour_tardiness"] = Operators.AddObject(dataRow["hour_tardiness"], num6);
								dataRow["hour_undertime"] = Operators.AddObject(dataRow["hour_undertime"], num7);
								dataRow["amount"] = Operators.AddObject(dataRow["amount"], num2);
								dataRow["mwe_amount"] = Operators.AddObject(dataRow["mwe_amount"], num3);
							}
						}
						while (sqlDataReader.Read());
					}
					sqlDataReader.Close();
				}
				else if ((intDayRateCounter == 0) & (intMonthRateCounter == 1))
				{
					int num19 = 0;
					sqlCommand.CommandText = "SELECT [start_date], end_date FROM Employee_Employment WHERE '" + Conversions.ToString(dateTime) + "' <= end_date AND '" + Conversions.ToString(dateTime2) + "' >= [start_date] AND employee_code = " + Conversions.ToString(intEmployeeCode);
					sqlDataReader = sqlCommand.ExecuteReader();
					if (sqlDataReader.Read())
					{
						num19 = ((!Operators.ConditionalCompareObjectLess(sqlDataReader.GetValue(0), dateTime, TextCompare: false)) ? ((int)(DateAndTime.DateDiff(DateInterval.Day, Conversions.ToDate(sqlDataReader.GetValue(0)), Conversions.ToDate(sqlDataReader.GetValue(1))) + 1)) : ((int)(DateAndTime.DateDiff(DateInterval.Day, dateTime, Conversions.ToDate(sqlDataReader.GetValue(1))) + 1)));
					}
					sqlDataReader.Close();
					sqlCommand.CommandText = "SELECT COUNT(*) FROM (SELECT employee_code, [date] AS from_date, CASE WHEN LEAD ([date]) OVER (PARTITION BY employee_code ORDER BY [date]) IS NULL THEN '12/31/9999' ELSE DATEADD(DAY, -1, LEAD ([date]) OVER (PARTITION BY employee_code ORDER BY [date])) END  AS to_date, [type] FROM Employee_Salary_Rate) AS Employee_Salary_Rate WHERE '" + Conversions.ToString(dateTime) + "' <= to_date AND '" + Conversions.ToString(dateTime2) + "' >= from_date AND employee_code = " + Conversions.ToString(intEmployeeCode);
					sqlDataReader = sqlCommand.ExecuteReader();
					if (sqlDataReader.Read())
					{
						Conversions.ToInteger(sqlDataReader.GetValue(0));
					}
					sqlDataReader.Close();
					sqlCommand2.Connection = sqlConnection2;
					sqlConnection2.Open();
					sqlCommand2.CommandText = "SELECT first_half, second_half FROM Payroll WHERE ref_code = " + Conversions.ToString(dblRefCode);
					SqlDataReader sqlDataReader2 = sqlCommand2.ExecuteReader();
					if (sqlDataReader2.Read())
					{
						d3 = Conversions.ToDecimal(sqlDataReader2.GetValue(0));
						Conversions.ToDecimal(sqlDataReader2.GetValue(1));
					}
					sqlDataReader2.Close();
					sqlCommand2.CommandText = "SELECT Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM Payroll_Attendance INNER JOIN Payroll ON Payroll_Attendance.ref_code = Payroll.ref_code WHERE day_type_code = " + Conversions.ToString(1) + " AND Payroll_Attendance.ref_code = " + Conversions.ToString(dblRefCode) + " AND date_day BETWEEN '" + Strings.Format(dateTime, "MM/dd/yyyy") + "' AND '" + Strings.Format(dateTime2, "MM/dd/yyyy") + "' GROUP BY  Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, period_month";
					sqlDataReader2 = sqlCommand2.ExecuteReader();
					if (sqlDataReader2.Read())
					{
						num8 = Conversions.ToDecimal(sqlDataReader2.GetValue(1));
						text = Conversions.ToString(sqlDataReader2.GetValue(2));
						num15 = Conversions.ToDecimal(sqlDataReader2.GetValue(3));
						text2 = Conversions.ToString(sqlDataReader2.GetValue(4));
						num5 = Conversions.ToDecimal(sqlDataReader2.GetValue(7));
						num4 = Conversions.ToDecimal(sqlDataReader2.GetValue(8));
						num6 = Conversions.ToDecimal(sqlDataReader2.GetValue(9));
						num7 = Conversions.ToDecimal(sqlDataReader2.GetValue(10));
						num9 = Conversions.ToInteger(sqlDataReader2.GetValue(6));
						num14 = 1;
						sqlCommand3.CommandText = "SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= '" + Strings.Format(dateTime2, "MM/dd/yyyy") + "' AND Day_Type_Rate_Detail.day_type_code = " + Conversions.ToString(1) + " ORDER BY [date] DESC";
						SqlDataReader sqlDataReader3 = sqlCommand3.ExecuteReader();
						if (sqlDataReader3.Read())
						{
							d = Conversions.ToDecimal(sqlDataReader3.GetValue(0));
						}
						sqlDataReader3.Close();
						d2 = Conversions.ToDecimal(Strings.Format(decimal.Divide(decimal.Multiply(num8, 12m), num15), "#,###.##"));
						if (!((Operators.CompareString(modVariable.strShareCompanyConnectionName, "Kainitz", TextCompare: false) == 0) | (Operators.CompareString(modVariable.strShareCompanyConnectionName, "Signal", TextCompare: false) == 0)))
						{
							if (DateTime.Compare(dateTime, Conversions.ToDate("02/25/2025")) > 0)
							{
								num16 = ((decimal.Compare(decimal.Divide(num4, 8m), new decimal(num17)) < 0) ? decimal.Multiply(decimal.Multiply(d2, decimal.Divide(num4, 8m)), d) : decimal.Subtract(d2: (decimal.Compare(decimal.Divide(num5, 8m), d3) < 0) ? decimal.Multiply(decimal.Multiply(d2, decimal.Divide(num5, 8m)), d) : decimal.Divide(num8, 2m), d1: decimal.Divide(num8, 2m)));
							}
							else
							{
								num16 = ((num19 < num17) ? decimal.Multiply(decimal.Multiply(d2, decimal.Divide(num4, 8m)), d) : decimal.Subtract(d2: (decimal.Compare(decimal.Divide(num5, 8m), d3) < 0) ? decimal.Multiply(decimal.Multiply(d2, decimal.Divide(num5, 8m)), d) : decimal.Divide(num8, 2m), d1: decimal.Divide(num8, 2m)));
							}
						}
						else if (DateTime.Compare(dateTime, Conversions.ToDate("05/25/2025")) > 0)
						{
							num16 = ((decimal.Compare(decimal.Divide(num4, 8m), new decimal(num17)) < 0) ? decimal.Multiply(decimal.Multiply(d2, decimal.Divide(num4, 8m)), d) : decimal.Subtract(d2: (decimal.Compare(decimal.Divide(num5, 8m), d3) < 0) ? decimal.Multiply(decimal.Multiply(d2, decimal.Divide(num5, 8m)), d) : decimal.Divide(num8, 2m), d1: decimal.Divide(num8, 2m)));
						}
						else
						{
							num17 = 11;
							num16 = ((num19 < num17) ? decimal.Multiply(decimal.Multiply(d2, decimal.Divide(num4, 8m)), d) : decimal.Subtract(d2: (decimal.Compare(decimal.Divide(num5, 8m), d3) < 0) ? decimal.Multiply(decimal.Multiply(d2, decimal.Divide(num5, 8m)), d) : decimal.Divide(num8, 2m), d1: decimal.Divide(num8, 2m)));
						}
						if (Operators.CompareString(text2, "Y", TextCompare: false) != 0)
						{
							if (Operators.CompareString(text2, "N", TextCompare: false) == 0)
							{
								num2 = num16;
								num3 = 0m;
							}
						}
						else
						{
							num2 = 0m;
							num3 = num16;
						}
						array[0] = intEmployeeCode;
						array[1] = dblRefCode;
						array[2] = num9;
						array[3] = "PA";
						array[4] = num8;
						array[5] = text;
						array[6] = num14;
						array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
						array[8] = 0;
						array[9] = 0;
						array[10] = 0;
						DataRow dataRow = dataTable.Rows.Find(array);
						if (dataRow == null)
						{
							dataRow = dataTable.NewRow();
							dataRow["employee_code"] = intEmployeeCode;
							dataRow["ref_code"] = dblRefCode;
							dataRow["period_month"] = num9;
							dataRow["payroll_type"] = "PA";
							dataRow["salary_rate"] = num8;
							dataRow["salary_rate_type"] = text;
							dataRow["day_type_code"] = num14;
							dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
							dataRow["detail_code"] = 0;
							dataRow["detail_name"] = "";
							dataRow["hour_absent"] = num5;
							dataRow["hour_attendance"] = num4;
							dataRow["hour_tardiness"] = num6;
							dataRow["hour_undertime"] = num7;
							dataRow["remark"] = "";
							dataRow["amount"] = num2;
							dataRow["mwe_amount"] = num3;
							dataRow["cola"] = 0;
							dataRow["mwe_cola"] = 0;
							dataRow["trip_code"] = 0;
							dataRow["trip_name"] = 0;
							dataRow["trip_type_code"] = 0;
							dataRow["trip_type_name"] = 0;
							dataTable.Rows.Add(dataRow);
						}
						else
						{
							dataRow["hour_absent"] = Operators.AddObject(dataRow["hour_absent"], num5);
							dataRow["hour_attendance"] = Operators.AddObject(dataRow["hour_attendance"], num4);
							dataRow["hour_tardiness"] = Operators.AddObject(dataRow["hour_tardiness"], num6);
							dataRow["hour_undertime"] = Operators.AddObject(dataRow["hour_undertime"], num7);
							dataRow["amount"] = Operators.AddObject(dataRow["amount"], num2);
							dataRow["mwe_amount"] = Operators.AddObject(dataRow["mwe_amount"], num3);
						}
					}
					sqlDataReader2.Close();
					sqlCommand.CommandText = "SELECT Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM (SELECT ref_code, date_day, salary, salary_type, eemr, mwe, day_type_code,  (SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= Payroll_Attendance.date_day AND Day_Type_Rate_Detail.day_type_code = Payroll_Attendance.day_type_code  ORDER BY [date] DESC) AS day_type_rate_value, [absent], present, tardiness, undertime FROM Payroll_Attendance WHERE Payroll_Attendance.ref_code = " + Conversions.ToString(dblRefCode) + " AND day_type_code <> " + Conversions.ToString(1) + " AND date_day BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "') AS Payroll_Attendance INNER JOIN Payroll ON Payroll_Attendance.ref_code = Payroll.ref_code GROUP BY Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month";
					sqlDataReader = sqlCommand.ExecuteReader();
					if (sqlDataReader.Read())
					{
						do
						{
							num8 = Conversions.ToDecimal(sqlDataReader.GetValue(1));
							text = Conversions.ToString(sqlDataReader.GetValue(2));
							num15 = Conversions.ToDecimal(sqlDataReader.GetValue(3));
							text2 = Conversions.ToString(sqlDataReader.GetValue(4));
							num14 = Conversions.ToInteger(sqlDataReader.GetValue(5));
							d = Conversions.ToDecimal(sqlDataReader.GetValue(6));
							num4 = Conversions.ToDecimal(sqlDataReader.GetValue(9));
							num6 = Conversions.ToDecimal(sqlDataReader.GetValue(10));
							num7 = Conversions.ToDecimal(sqlDataReader.GetValue(11));
							num9 = Conversions.ToInteger(sqlDataReader.GetValue(7));
							d2 = Conversions.ToDecimal(Strings.Format(decimal.Divide(decimal.Multiply(num8, 12m), num15), "#,###.##"));
							num16 = decimal.Multiply(decimal.Multiply(d2, decimal.Divide(num4, 8m)), d);
							if (Operators.CompareString(text2, "Y", TextCompare: false) != 0)
							{
								if (Operators.CompareString(text2, "N", TextCompare: false) == 0)
								{
									num2 = num16;
									num3 = 0m;
								}
							}
							else
							{
								num2 = 0m;
								num3 = num16;
							}
							array[0] = intEmployeeCode;
							array[1] = dblRefCode;
							array[2] = num9;
							array[3] = "PA";
							array[4] = num8;
							array[5] = text;
							array[6] = num14;
							array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
							array[8] = 0;
							array[9] = 0;
							array[10] = 0;
							DataRow dataRow = dataTable.Rows.Find(array);
							if (dataRow == null)
							{
								dataRow = dataTable.NewRow();
								dataRow["employee_code"] = intEmployeeCode;
								dataRow["ref_code"] = dblRefCode;
								dataRow["period_month"] = num9;
								dataRow["payroll_type"] = "PA";
								dataRow["salary_rate"] = num8;
								dataRow["salary_rate_type"] = text;
								dataRow["day_type_code"] = num14;
								dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
								dataRow["detail_code"] = 0;
								dataRow["detail_name"] = "";
								dataRow["hour_absent"] = 0;
								dataRow["hour_attendance"] = num4;
								dataRow["hour_tardiness"] = num6;
								dataRow["hour_undertime"] = num7;
								dataRow["remark"] = "";
								dataRow["amount"] = num2;
								dataRow["mwe_amount"] = num3;
								dataRow["cola"] = 0;
								dataRow["mwe_cola"] = 0;
								dataRow["trip_code"] = 0;
								dataRow["trip_name"] = 0;
								dataRow["trip_type_code"] = 0;
								dataRow["trip_type_name"] = 0;
								dataTable.Rows.Add(dataRow);
							}
							else
							{
								dataRow["hour_attendance"] = Operators.AddObject(dataRow["hour_attendance"], num4);
								dataRow["hour_tardiness"] = Operators.AddObject(dataRow["hour_tardiness"], num6);
								dataRow["hour_undertime"] = Operators.AddObject(dataRow["hour_undertime"], num7);
								dataRow["amount"] = Operators.AddObject(dataRow["amount"], num2);
								dataRow["mwe_amount"] = Operators.AddObject(dataRow["mwe_amount"], num3);
							}
						}
						while (sqlDataReader.Read());
					}
					sqlDataReader.Close();
					sqlConnection2.Close();
				}
				else
				{
					sqlCommand2.Connection = sqlConnection2;
					sqlConnection2.Open();
					sqlCommand.CommandText = "SELECT * FROM (SELECT employee_code, [date] AS from_date, CASE WHEN LEAD ([date]) OVER (PARTITION BY employee_code ORDER BY [date]) IS NULL THEN '12/31/9999' ELSE DATEADD(DAY, -1, LEAD ([date]) OVER (PARTITION BY employee_code ORDER BY [date])) END  AS to_date, [type] FROM Employee_Salary_Rate) AS Employee_Salary_Rate WHERE '" + Conversions.ToString(dateTime) + "' <= to_date AND '" + Conversions.ToString(dateTime2) + "' >= from_date AND employee_code = " + Conversions.ToString(intEmployeeCode);
					sqlDataReader = sqlCommand.ExecuteReader();
					if (sqlDataReader.Read())
					{
						do
						{
							DateTime dateTime3;
							DateTime dateTime4;
							if (Operators.ConditionalCompareObjectLess(sqlDataReader.GetValue(1), dateTime, TextCompare: false))
							{
								dateTime3 = dateTime;
								dateTime4 = Conversions.ToDate(sqlDataReader.GetValue(2));
							}
							else if (Operators.ConditionalCompareObjectGreater(sqlDataReader.GetValue(2), dateTime2, TextCompare: false))
							{
								dateTime3 = Conversions.ToDate(sqlDataReader.GetValue(1));
								dateTime4 = dateTime2;
							}
							else
							{
								dateTime3 = Conversions.ToDate(sqlDataReader.GetValue(1));
								dateTime4 = Conversions.ToDate(sqlDataReader.GetValue(2));
							}
							sqlCommand2.CommandText = "SELECT Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM Payroll_Attendance INNER JOIN Payroll ON Payroll_Attendance.ref_code = Payroll.ref_code WHERE date_day BETWEEN '" + Strings.Format(dateTime3, "MM/dd/yyyy") + "' AND '" + Strings.Format(dateTime4, "MM/dd/yyyy") + "' AND day_type_code = " + Conversions.ToString(1) + " AND Payroll.ref_code = " + Conversions.ToString(dblRefCode) + " AND salary_type = 'M' GROUP BY Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, period_month";
							SqlDataReader sqlDataReader2 = sqlCommand2.ExecuteReader();
							if (sqlDataReader2.Read())
							{
								num8 = Conversions.ToDecimal(sqlDataReader2.GetValue(1));
								text = Conversions.ToString(sqlDataReader2.GetValue(2));
								num15 = Conversions.ToDecimal(sqlDataReader2.GetValue(3));
								text2 = Conversions.ToString(sqlDataReader2.GetValue(4));
								num5 = Conversions.ToDecimal(sqlDataReader2.GetValue(7));
								num4 = Conversions.ToDecimal(sqlDataReader2.GetValue(8));
								num6 = Conversions.ToDecimal(sqlDataReader2.GetValue(9));
								num7 = Conversions.ToDecimal(sqlDataReader2.GetValue(10));
								num9 = Conversions.ToInteger(sqlDataReader2.GetValue(6));
								num14 = 1;
								sqlCommand3.CommandText = "SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= '" + Strings.Format(dateTime4, "MM/dd/yyyy") + "' AND Day_Type_Rate_Detail.day_type_code = " + Conversions.ToString(1) + " ORDER BY [date] DESC";
								SqlDataReader sqlDataReader3 = sqlCommand3.ExecuteReader();
								if (sqlDataReader3.Read())
								{
									d = Conversions.ToDecimal(sqlDataReader3.GetValue(0));
								}
								sqlDataReader3.Close();
								d2 = Conversions.ToDecimal(Strings.Format(decimal.Divide(decimal.Multiply(num8, 12m), num15), "#,###.##"));
								num16 = decimal.Multiply(decimal.Multiply(d2, decimal.Divide(num4, 8m)), d);
								if (Operators.CompareString(text2, "Y", TextCompare: false) != 0)
								{
									if (Operators.CompareString(text2, "N", TextCompare: false) == 0)
									{
										num2 = num16;
										num3 = 0m;
									}
								}
								else
								{
									num2 = 0m;
									num3 = num16;
								}
								array[0] = intEmployeeCode;
								array[1] = dblRefCode;
								array[2] = num9;
								array[3] = "PA";
								array[4] = num8;
								array[5] = text;
								array[6] = num14;
								array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
								array[8] = 0;
								array[9] = 0;
								array[10] = 0;
								DataRow dataRow = dataTable.Rows.Find(array);
								if (dataRow == null)
								{
									dataRow = dataTable.NewRow();
									dataRow["employee_code"] = intEmployeeCode;
									dataRow["ref_code"] = dblRefCode;
									dataRow["period_month"] = num9;
									dataRow["payroll_type"] = "PA";
									dataRow["salary_rate"] = num8;
									dataRow["salary_rate_type"] = text;
									dataRow["day_type_code"] = num14;
									dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
									dataRow["detail_code"] = 0;
									dataRow["detail_name"] = "";
									dataRow["hour_absent"] = num5;
									dataRow["hour_attendance"] = num4;
									dataRow["hour_tardiness"] = num6;
									dataRow["hour_undertime"] = num7;
									dataRow["remark"] = "";
									dataRow["amount"] = num2;
									dataRow["mwe_amount"] = num3;
									dataRow["cola"] = 0;
									dataRow["mwe_cola"] = 0;
									dataRow["trip_code"] = 0;
									dataRow["trip_name"] = 0;
									dataRow["trip_type_code"] = 0;
									dataRow["trip_type_name"] = 0;
									dataTable.Rows.Add(dataRow);
								}
								else
								{
									dataRow["hour_absent"] = Operators.AddObject(dataRow["hour_absent"], num5);
									dataRow["hour_attendance"] = Operators.AddObject(dataRow["hour_attendance"], num4);
									dataRow["hour_tardiness"] = Operators.AddObject(dataRow["hour_tardiness"], num6);
									dataRow["hour_undertime"] = Operators.AddObject(dataRow["hour_undertime"], num7);
									dataRow["amount"] = Operators.AddObject(dataRow["amount"], num2);
									dataRow["mwe_amount"] = Operators.AddObject(dataRow["mwe_amount"], num3);
								}
							}
							sqlDataReader2.Close();
						}
						while (sqlDataReader.Read());
					}
					sqlDataReader.Close();
					sqlCommand.CommandText = "SELECT Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM (SELECT ref_code, date_day, salary, salary_type, eemr, mwe, day_type_code,  (SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= Payroll_Attendance.date_day AND Day_Type_Rate_Detail.day_type_code = Payroll_Attendance.day_type_code  ORDER BY [date] DESC) AS day_type_rate_value, [absent], present, tardiness, undertime FROM Payroll_Attendance WHERE ref_code = " + Conversions.ToString(dblRefCode) + " AND salary_type = 'M' AND day_type_code <> " + Conversions.ToString(1) + " AND date_day BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "') AS Payroll_Attendance INNER JOIN Payroll ON Payroll_Attendance.ref_code = Payroll.ref_code GROUP BY Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month";
					sqlDataReader = sqlCommand.ExecuteReader();
					if (sqlDataReader.Read())
					{
						do
						{
							num8 = Conversions.ToDecimal(sqlDataReader.GetValue(1));
							text = Conversions.ToString(sqlDataReader.GetValue(2));
							num15 = Conversions.ToDecimal(sqlDataReader.GetValue(3));
							text2 = Conversions.ToString(sqlDataReader.GetValue(4));
							num14 = Conversions.ToInteger(sqlDataReader.GetValue(5));
							d = Conversions.ToDecimal(sqlDataReader.GetValue(6));
							num4 = Conversions.ToDecimal(sqlDataReader.GetValue(9));
							num6 = Conversions.ToDecimal(sqlDataReader.GetValue(10));
							num7 = Conversions.ToDecimal(sqlDataReader.GetValue(11));
							num9 = Conversions.ToInteger(sqlDataReader.GetValue(7));
							d2 = Conversions.ToDecimal(Strings.Format(decimal.Divide(decimal.Multiply(num8, 12m), num15), "#,###.##"));
							num16 = decimal.Multiply(decimal.Multiply(d2, decimal.Divide(num4, 8m)), d);
							if (Operators.CompareString(text2, "Y", TextCompare: false) != 0)
							{
								if (Operators.CompareString(text2, "N", TextCompare: false) == 0)
								{
									num2 = num16;
									num3 = 0m;
								}
							}
							else
							{
								num2 = 0m;
								num3 = num16;
							}
							array[0] = intEmployeeCode;
							array[1] = dblRefCode;
							array[2] = num9;
							array[3] = "PA";
							array[4] = num8;
							array[5] = text;
							array[6] = num14;
							array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
							array[8] = 0;
							array[9] = 0;
							array[10] = 0;
							DataRow dataRow = dataTable.Rows.Find(array);
							if (dataRow == null)
							{
								dataRow = dataTable.NewRow();
								dataRow["employee_code"] = intEmployeeCode;
								dataRow["ref_code"] = dblRefCode;
								dataRow["period_month"] = num9;
								dataRow["payroll_type"] = "PA";
								dataRow["salary_rate"] = num8;
								dataRow["salary_rate_type"] = text;
								dataRow["day_type_code"] = num14;
								dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
								dataRow["detail_code"] = 0;
								dataRow["detail_name"] = "";
								dataRow["hour_absent"] = 0;
								dataRow["hour_attendance"] = num4;
								dataRow["hour_tardiness"] = num6;
								dataRow["hour_undertime"] = num7;
								dataRow["remark"] = "";
								dataRow["amount"] = num2;
								dataRow["mwe_amount"] = num3;
								dataRow["cola"] = 0;
								dataRow["mwe_cola"] = 0;
								dataRow["trip_code"] = 0;
								dataRow["trip_name"] = 0;
								dataRow["trip_type_code"] = 0;
								dataRow["trip_type_name"] = 0;
								dataTable.Rows.Add(dataRow);
							}
							else
							{
								dataRow["hour_attendance"] = Operators.AddObject(dataRow["hour_attendance"], num4);
								dataRow["amount"] = Operators.AddObject(dataRow["amount"], num2);
								dataRow["mwe_amount"] = Operators.AddObject(dataRow["mwe_amount"], num3);
							}
						}
						while (sqlDataReader.Read());
					}
					sqlDataReader.Close();
					if (intDayRateCounter > 0)
					{
						sqlCommand.CommandText = "SELECT Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM (SELECT ref_code, date_day, salary, salary_type, eemr, mwe, day_type_code,  (SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= Payroll_Attendance.date_day AND Day_Type_Rate_Detail.day_type_code = Payroll_Attendance.day_type_code  ORDER BY [date] DESC) AS day_type_rate_value, [absent], present, tardiness, undertime FROM Payroll_Attendance WHERE ref_code = " + Conversions.ToString(dblRefCode) + " AND salary_type = 'D' AND date_day BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "') AS Payroll_Attendance INNER JOIN Payroll ON Payroll_Attendance.ref_code = Payroll.ref_code GROUP BY Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month";
						sqlDataReader = sqlCommand.ExecuteReader();
						if (sqlDataReader.Read())
						{
							do
							{
								num8 = Conversions.ToDecimal(sqlDataReader.GetValue(1));
								text = Conversions.ToString(sqlDataReader.GetValue(2));
								text2 = Conversions.ToString(sqlDataReader.GetValue(4));
								num14 = Conversions.ToInteger(sqlDataReader.GetValue(5));
								d = Conversions.ToDecimal(sqlDataReader.GetValue(6));
								num4 = Conversions.ToDecimal(sqlDataReader.GetValue(9));
								num6 = Conversions.ToDecimal(sqlDataReader.GetValue(10));
								num7 = Conversions.ToDecimal(sqlDataReader.GetValue(11));
								num9 = Conversions.ToInteger(sqlDataReader.GetValue(7));
								num16 = decimal.Multiply(decimal.Multiply(num8, decimal.Divide(num4, 8m)), d);
								if (Operators.CompareString(text2, "Y", TextCompare: false) != 0)
								{
									if (Operators.CompareString(text2, "N", TextCompare: false) == 0)
									{
										num2 = num16;
										num3 = 0m;
									}
								}
								else
								{
									num2 = 0m;
									num3 = num16;
								}
								array[0] = intEmployeeCode;
								array[1] = dblRefCode;
								array[2] = num9;
								array[3] = "PA";
								array[4] = num8;
								array[5] = text;
								array[6] = num14;
								array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
								array[8] = 0;
								array[9] = 0;
								array[10] = 0;
								DataRow dataRow = dataTable.Rows.Find(array);
								if (dataRow == null)
								{
									dataRow = dataTable.NewRow();
									dataRow["employee_code"] = intEmployeeCode;
									dataRow["ref_code"] = dblRefCode;
									dataRow["period_month"] = num9;
									dataRow["payroll_type"] = "PA";
									dataRow["salary_rate"] = num8;
									dataRow["salary_rate_type"] = text;
									dataRow["day_type_code"] = num14;
									dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
									dataRow["detail_code"] = 0;
									dataRow["detail_name"] = "";
									dataRow["hour_absent"] = 0;
									dataRow["hour_attendance"] = num4;
									dataRow["hour_tardiness"] = num6;
									dataRow["hour_undertime"] = num7;
									dataRow["remark"] = "";
									dataRow["amount"] = num2;
									dataRow["mwe_amount"] = num3;
									dataRow["cola"] = 0;
									dataRow["mwe_cola"] = 0;
									dataRow["trip_code"] = 0;
									dataRow["trip_name"] = 0;
									dataRow["trip_type_code"] = 0;
									dataRow["trip_type_name"] = 0;
									dataTable.Rows.Add(dataRow);
								}
								else
								{
									dataRow["hour_attendance"] = Operators.AddObject(dataRow["hour_attendance"], num4);
									dataRow["hour_tardiness"] = Operators.AddObject(dataRow["hour_tardiness"], num6);
									dataRow["hour_undertime"] = Operators.AddObject(dataRow["hour_undertime"], num7);
									dataRow["amount"] = Operators.AddObject(dataRow["amount"], num2);
									dataRow["mwe_amount"] = Operators.AddObject(dataRow["mwe_amount"], num3);
								}
							}
							while (sqlDataReader.Read());
						}
						sqlDataReader.Close();
					}
					sqlConnection2.Close();
				}
				sqlCommand.CommandText = "SELECT ref_code, salary, salary_type, eemr, cola, mwe, benefit_code, Benefit.name, SUM(leave_hour) AS leave_hour FROM Payroll_Leave INNER JOIN Benefit ON Payroll_Leave.benefit_code = Benefit.code WHERE ref_code = " + Conversions.ToString(dblRefCode) + " AND leave_with_pay = 'Y' AND date_day BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "' GROUP BY ref_code, salary, salary_type, eemr, cola, mwe, benefit_code, Benefit.name";
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					do
					{
						num8 = Conversions.ToDecimal(sqlDataReader.GetValue(1));
						text = Conversions.ToString(sqlDataReader.GetValue(2));
						num15 = Conversions.ToDecimal(sqlDataReader.GetValue(3));
						Conversions.ToDecimal(sqlDataReader.GetValue(4));
						text2 = Conversions.ToString(sqlDataReader.GetValue(5));
						num10 = Conversions.ToInteger(sqlDataReader.GetValue(6));
						text3 = Conversions.ToString(sqlDataReader.GetValue(7));
						num11 = Conversions.ToDecimal(sqlDataReader.GetValue(8));
						object value = sqlDataReader.GetValue(2);
						if (Operators.ConditionalCompareObjectEqual(value, "M", TextCompare: false))
						{
							d2 = Conversions.ToDecimal(Strings.Format(decimal.Divide(decimal.Multiply(num8, 12m), num15), "#,###.##"));
						}
						else if (Operators.ConditionalCompareObjectEqual(value, "D", TextCompare: false))
						{
							d2 = num8;
						}
						if (Operators.CompareString(text2, "Y", TextCompare: false) != 0)
						{
							if (Operators.CompareString(text2, "N", TextCompare: false) == 0)
							{
								num2 = decimal.Multiply(d2, decimal.Divide(num11, 8m));
								num3 = 0m;
							}
						}
						else
						{
							num2 = 0m;
							num3 = decimal.Multiply(d2, decimal.Divide(num11, 8m));
						}
						array[0] = intEmployeeCode;
						array[1] = dblRefCode;
						array[2] = num9;
						array[3] = "PL";
						array[4] = num8;
						array[5] = text;
						array[6] = 0;
						array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
						array[8] = num10;
						array[9] = 0;
						array[10] = 0;
						DataRow dataRow = dataTable.Rows.Find(array);
						if (dataRow == null)
						{
							dataRow = dataTable.NewRow();
							dataRow["employee_code"] = intEmployeeCode;
							dataRow["ref_code"] = dblRefCode;
							dataRow["period_month"] = num9;
							dataRow["payroll_type"] = "PL";
							dataRow["salary_rate"] = num8;
							dataRow["salary_rate_type"] = text;
							dataRow["day_type_code"] = 0;
							dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
							dataRow["detail_code"] = num10;
							dataRow["detail_name"] = text3;
							dataRow["hour_absent"] = 0;
							dataRow["hour_attendance"] = num11;
							dataRow["hour_tardiness"] = 0;
							dataRow["hour_undertime"] = 0;
							dataRow["remark"] = "";
							dataRow["amount"] = num2;
							dataRow["mwe_amount"] = num3;
							dataRow["cola"] = 0;
							dataRow["mwe_cola"] = 0;
							dataRow["trip_code"] = 0;
							dataRow["trip_name"] = 0;
							dataRow["trip_type_code"] = 0;
							dataRow["trip_type_name"] = 0;
							dataTable.Rows.Add(dataRow);
						}
						else
						{
							dataRow["hour_attendance"] = Operators.AddObject(dataRow["hour_attendance"], num11);
							dataRow["amount"] = Operators.AddObject(dataRow["amount"], num2);
							dataRow["mwe_amount"] = Operators.AddObject(dataRow["mwe_amount"], num3);
						}
					}
					while (sqlDataReader.Read());
				}
				sqlDataReader.Close();
				sqlConnection3.Close();
				num18++;
			}
			while (num18 <= 1);
			sqlCommand.CommandText = "SELECT ref_code, SUM(cola_amount) AS cola_amount, SUM(mwecola_amount) AS  mwecola_amount FROM ( SELECT ref_code, cola, mwe, CASE mwe WHEN 'N' THEN CASE WHEN present > 0 THEN cola ELSE 0 END ELSE 0 END AS cola_amount, CASE mwe WHEN 'Y' THEN CASE WHEN present > 0 THEN cola ELSE 0 END ELSE 0 END AS mwecola_amount FROM ( SELECT ref_code, date_day, cola, mwe, SUM([absent]) AS [absent], SUM(present) AS present FROM Payroll_Attendance WHERE day_type_code NOT IN (3, 4, 7, 17, 19, 20, 23, 33, 37, 6, 8, 22, 24, 34, 38) AND ref_code = " + Conversions.ToString(dblRefCode) + " GROUP BY ref_code, date_day, cola, mwe  ) AS Payroll_ECOLA) AS Payroll_ECOLA GROUP BY ref_code";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				array[0] = intEmployeeCode;
				array[1] = dblRefCode;
				array[2] = num9;
				array[3] = "PAE";
				array[4] = 0;
				array[5] = "";
				array[6] = 0;
				array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
				array[8] = 0;
				array[9] = 0;
				array[10] = 0;
				num12 = Conversions.ToDecimal(sqlDataReader.GetValue(1));
				num13 = Conversions.ToDecimal(sqlDataReader.GetValue(2));
				DataRow dataRow = dataTable.Rows.Find(array);
				if (dataRow == null)
				{
					dataRow = dataTable.NewRow();
					dataRow["employee_code"] = intEmployeeCode;
					dataRow["ref_code"] = dblRefCode;
					dataRow["period_month"] = num9;
					dataRow["payroll_type"] = "PAE";
					dataRow["salary_rate"] = 0;
					dataRow["salary_rate_type"] = "";
					dataRow["day_type_code"] = 0;
					dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
					dataRow["detail_code"] = 0;
					dataRow["detail_name"] = "Ecola";
					dataRow["hour_absent"] = 0;
					dataRow["hour_attendance"] = 0;
					dataRow["hour_tardiness"] = 0;
					dataRow["hour_undertime"] = 0;
					dataRow["remark"] = "";
					dataRow["amount"] = 0;
					dataRow["mwe_amount"] = 0;
					dataRow["cola"] = num12;
					dataRow["mwe_cola"] = num13;
					dataRow["trip_code"] = 0;
					dataRow["trip_name"] = 0;
					dataRow["trip_type_code"] = 0;
					dataRow["trip_type_name"] = 0;
					dataTable.Rows.Add(dataRow);
				}
				else
				{
					dataRow["cola"] = Operators.AddObject(dataRow["cola"], num12);
					dataRow["mwe_cola"] = Operators.AddObject(dataRow["mwe_cola"], num13);
				}
			}
			sqlDataReader.Close();
			string[] array2 = new string[3] { "4, 20, 33, 37", "7, 23, 6, 22, 34, 38", "8, 24" };
			string[] array3 = new string[3] { "", "* 2", "* 3" };
			int num20 = 0;
			do
			{
				sqlCommand.CommandText = "SELECT ref_code, SUM(cola_amount) AS cola_amount, SUM(mwecola_amount) AS  mwecola_amount FROM ( SELECT ref_code, day_type_code, cola, mwe, CASE mwe WHEN 'N' THEN CASE WHEN present > 0 THEN cola " + array3[num20] + " ELSE 0 END ELSE 0 END AS cola_amount, CASE mwe WHEN 'Y' THEN CASE WHEN present > 0 THEN cola " + array3[num20] + " ELSE 0 END ELSE 0 END AS mwecola_amount FROM ( SELECT ref_code, date_day, day_type_code, cola, mwe, SUM([absent]) AS [absent], SUM(present) AS present FROM Payroll_Attendance WHERE day_type_code IN (" + array2[num20] + ") AND ref_code = " + Conversions.ToString(dblRefCode) + " GROUP BY ref_code, date_day, day_type_code, cola, mwe  ) AS Payroll_ECOLA) AS Payroll_ECOLA GROUP BY ref_code";
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					array[0] = intEmployeeCode;
					array[1] = dblRefCode;
					array[2] = num9;
					array[3] = "PAE";
					array[4] = 0;
					array[5] = "";
					array[6] = 0;
					array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
					array[8] = 0;
					array[9] = 0;
					array[10] = 0;
					num12 = Conversions.ToDecimal(sqlDataReader.GetValue(1));
					num13 = Conversions.ToDecimal(sqlDataReader.GetValue(2));
					DataRow dataRow = dataTable.Rows.Find(array);
					if (dataRow == null)
					{
						dataRow = dataTable.NewRow();
						dataRow["employee_code"] = intEmployeeCode;
						dataRow["ref_code"] = dblRefCode;
						dataRow["period_month"] = num9;
						dataRow["payroll_type"] = "PAE";
						dataRow["salary_rate"] = 0;
						dataRow["salary_rate_type"] = "";
						dataRow["day_type_code"] = 0;
						dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
						dataRow["detail_code"] = 0;
						dataRow["detail_name"] = "Cola";
						dataRow["hour_absent"] = 0;
						dataRow["hour_attendance"] = 0;
						dataRow["hour_tardiness"] = 0;
						dataRow["hour_undertime"] = 0;
						dataRow["remark"] = "";
						dataRow["amount"] = 0;
						dataRow["mwe_amount"] = 0;
						dataRow["cola"] = num12;
						dataRow["mwe_cola"] = num13;
						dataRow["trip_code"] = 0;
						dataRow["trip_name"] = 0;
						dataRow["trip_type_code"] = 0;
						dataRow["trip_type_name"] = 0;
						dataTable.Rows.Add(dataRow);
					}
					else
					{
						dataRow["cola"] = Operators.AddObject(dataRow["cola"], num12);
						dataRow["mwe_cola"] = Operators.AddObject(dataRow["mwe_cola"], num13);
					}
				}
				sqlDataReader.Close();
				num20++;
			}
			while (num20 <= 2);
			sqlConnection.Close();
		}
	}

	private void ComputePayrollOther(double dblRefCode, int intEmployeeCode, string strName, DateTime datBeginCoverage, DateTime datEndCoverage, string strTableMode, string strDeMinimisMode)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		SqlConnection sqlConnection2 = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand2 = new SqlCommand();
		object[] array = new object[11];
		object[] array2 = new object[4];
		string text = "";
		int num = 0;
		int num2 = 0;
		blnPass = true;
		DataTable dataTable = ((Operators.CompareString(strTableMode, "MONTH", TextCompare: false) != 0) ? myMonthDSGrid.Tables["RPPayrollAnnual"] : myMonthDSGrid.Tables["RPPayroll"]);
		string[] array3 = new string[8] { "Payroll_Adjustment", "Payroll_DeMinimis_Benefit", "Payroll_Insurance", "Payroll_Other_Benefit", "Payroll_Other_Form_Compensation", "Payroll_Loan", "Payroll_Loan", "Payroll_Loan" };
		string[] array4 = new string[8] { "Adjustment", "Benefit", "Benefit", "Benefit", "Other_Form_Compensation", "Company_Loan", "Pagibig_Loan", "SSS_Loan" };
		string[] array5 = new string[8] { "adjustment_code", "benefit_code", "benefit_code", "benefit_code", "other_form_compensation_code", "C", "P", "S" };
		string[] array6 = new string[8] { "Payroll_Adjustment.remark", "'' AS remark", "'' AS remark", "'' AS remark", "'' AS remark", "Company Loan", "Pagibig Loan", "SSS Loan" };
		string[] array7 = new string[8] { "A", "D", "I", "B", "F", "LC", "LP", "LS" };
		string[] array8 = new string[8]
		{
			Conversions.ToString(0),
			Conversions.ToString(0),
			Conversions.ToString(0),
			Conversions.ToString(0),
			Conversions.ToString(0),
			Conversions.ToString(1),
			Conversions.ToString(2),
			Conversions.ToString(3)
		};
		string[] array9 = new string[7]
		{
			" AND NOT (adjustment_code = " + Conversions.ToString(3) + " OR adjustment_code = " + Conversions.ToString(4) + " OR adjustment_code = " + Conversions.ToString(6) + " OR adjustment_code = " + Conversions.ToString(7) + ") ",
			"",
			"",
			"",
			"",
			"",
			""
		};
		num = 1;
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT * FROM (SELECT employee_code, [date] AS from_date, CASE WHEN LEAD ([date]) OVER (PARTITION BY employee_code ORDER BY [date]) IS NULL THEN '12/31/9999' ELSE DATEADD(DAY, -1, LEAD ([date]) OVER (PARTITION BY employee_code ORDER BY [date])) END  AS to_date, mwe, [type] FROM Employee_Salary_Rate) AS Employee_Salary_Rate WHERE '" + Conversions.ToString(datBeginCoverage) + "' <= to_date AND '" + Conversions.ToString(datEndCoverage) + "' >= from_date AND employee_code = " + Conversions.ToString(intEmployeeCode);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		checked
		{
			if (sqlDataReader.Read())
			{
				do
				{
					DateTime dateTime;
					DateTime dateTime2;
					if (Operators.ConditionalCompareObjectLess(sqlDataReader.GetValue(1), datBeginCoverage, TextCompare: false))
					{
						dateTime = datBeginCoverage;
						dateTime2 = Conversions.ToDate(sqlDataReader.GetValue(2));
					}
					else if (Operators.ConditionalCompareObjectGreater(sqlDataReader.GetValue(2), datEndCoverage, TextCompare: false))
					{
						dateTime = Conversions.ToDate(sqlDataReader.GetValue(1));
						dateTime2 = datEndCoverage;
					}
					else
					{
						dateTime = Conversions.ToDate(sqlDataReader.GetValue(1));
						dateTime2 = Conversions.ToDate(sqlDataReader.GetValue(2));
					}
					text = Conversions.ToString(sqlDataReader.GetValue(3));
					sqlConnection2.Open();
					sqlCommand2.Connection = sqlConnection2;
					for (int i = num; i <= 4; i++)
					{
						sqlCommand2.CommandText = "SELECT " + array3[i] + ".ref_code, " + array5[i] + ", " + array4[i] + ".name AS name, period_month, SUM(amount) AS amount FROM " + array3[i] + " INNER JOIN " + array4[i] + " ON " + array3[i] + "." + array5[i] + " = " + array4[i] + ".code INNER JOIN Payroll ON " + array3[i] + ".ref_code = Payroll.ref_code WHERE date_day BETWEEN '" + Strings.Format(dateTime, "MM/dd/yyyy") + "' AND '" + Strings.Format(dateTime2, "MM/dd/yyyy") + "' AND " + array3[i] + ".ref_code = " + Conversions.ToString(dblRefCode) + array9[i] + " GROUP BY " + array3[i] + ".ref_code, " + array3[i] + "." + array5[i] + ", " + array4[i] + ".name, period_month";
						SqlDataReader sqlDataReader2 = sqlCommand2.ExecuteReader();
						if (sqlDataReader2.Read())
						{
							do
							{
								num2 = Conversions.ToInteger(sqlDataReader2.GetValue(3));
								array[0] = intEmployeeCode;
								array[1] = dblRefCode;
								array[2] = num2;
								array[3] = array7[i];
								array[4] = 0;
								array[5] = "";
								array[6] = 0;
								array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
								array[8] = RuntimeHelpers.GetObjectValue(sqlDataReader2.GetValue(1));
								array[9] = 0;
								array[10] = 0;
								DataRow dataRow = dataTable.Rows.Find(array);
								if (dataRow == null)
								{
									dataRow = dataTable.NewRow();
									dataRow["employee_code"] = intEmployeeCode;
									dataRow["ref_code"] = dblRefCode;
									dataRow["period_month"] = num2;
									dataRow["payroll_type"] = array7[i];
									dataRow["salary_rate"] = 0;
									dataRow["salary_rate_type"] = "";
									dataRow["day_type_code"] = 0;
									dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
									dataRow["detail_code"] = RuntimeHelpers.GetObjectValue(sqlDataReader2.GetValue(1));
									dataRow["detail_name"] = RuntimeHelpers.GetObjectValue(sqlDataReader2.GetValue(2));
									dataRow["hour_absent"] = 0;
									dataRow["hour_attendance"] = 0;
									dataRow["remark"] = "";
									if (Operators.CompareString(text, "Y", TextCompare: false) != 0)
									{
										if (Operators.CompareString(text, "N", TextCompare: false) == 0)
										{
											dataRow["amount"] = RuntimeHelpers.GetObjectValue(sqlDataReader2.GetValue(4));
											dataRow["mwe_amount"] = 0;
										}
									}
									else
									{
										dataRow["amount"] = 0;
										dataRow["mwe_amount"] = RuntimeHelpers.GetObjectValue(sqlDataReader2.GetValue(4));
									}
									dataRow["cola"] = 0;
									dataRow["mwe_cola"] = 0;
									dataRow["trip_code"] = 0;
									dataRow["trip_name"] = 0;
									dataRow["trip_type_code"] = 0;
									dataRow["trip_type_name"] = 0;
									dataTable.Rows.Add(dataRow);
								}
								else if (Operators.CompareString(text, "Y", TextCompare: false) != 0)
								{
									if (Operators.CompareString(text, "N", TextCompare: false) == 0)
									{
										dataRow["amount"] = Operators.AddObject(dataRow["amount"], sqlDataReader2.GetValue(4));
									}
								}
								else
								{
									dataRow["mwe_amount"] = Operators.AddObject(dataRow["mwe_amount"], sqlDataReader2.GetValue(4));
								}
							}
							while (sqlDataReader2.Read());
						}
						sqlDataReader2.Close();
					}
					sqlConnection2.Close();
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			num = 5;
			for (int j = num; j <= 7; j++)
			{
				sqlCommand.CommandText = "SELECT " + array3[j] + ".ref_code, period_month, SUM(amount) AS amount FROM " + array3[j] + " INNER JOIN " + array4[j] + " ON " + array3[j] + ".form_no = " + array4[j] + ".form_no INNER JOIN Payroll ON " + array3[j] + ".ref_code = Payroll.ref_code WHERE " + array3[j] + ".loan_type = '" + array5[j] + "' AND " + array3[j] + ".ref_code = " + Conversions.ToString(dblRefCode) + " GROUP BY " + array3[j] + ".ref_code, period_month";
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					do
					{
						num2 = Conversions.ToInteger(sqlDataReader.GetValue(1));
						array[0] = intEmployeeCode;
						array[1] = dblRefCode;
						array[2] = num2;
						array[3] = array7[j];
						array[4] = 0;
						array[5] = "";
						array[6] = 0;
						array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
						array[8] = array8[j];
						array[9] = 0;
						array[10] = 0;
						DataRow dataRow = dataTable.Rows.Find(array);
						if (dataRow == null)
						{
							dataRow = dataTable.NewRow();
							dataRow["employee_code"] = intEmployeeCode;
							dataRow["ref_code"] = dblRefCode;
							dataRow["period_month"] = num2;
							dataRow["payroll_type"] = array7[j];
							dataRow["salary_rate"] = 0;
							dataRow["salary_rate_type"] = "";
							dataRow["day_type_code"] = 0;
							dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
							dataRow["detail_code"] = array8[j];
							dataRow["detail_name"] = array6[j];
							dataRow["hour_absent"] = 0;
							dataRow["hour_attendance"] = 0;
							dataRow["remark"] = "";
							dataRow["amount"] = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(2));
							dataRow["mwe_amount"] = 0;
							dataRow["cola"] = 0;
							dataRow["mwe_cola"] = 0;
							dataRow["trip_code"] = 0;
							dataRow["trip_name"] = 0;
							dataRow["trip_type_code"] = 0;
							dataRow["trip_type_name"] = 0;
							dataTable.Rows.Add(dataRow);
							continue;
						}
						modMessages.ItemInError();
						return;
					}
					while (sqlDataReader.Read());
				}
				sqlDataReader.Close();
			}
			if (Operators.CompareString(strDeMinimisMode, "YES", TextCompare: false) == 0)
			{
				dataTable = myMonthDSGrid.Tables["RPPayrollDeMinimis"];
				sqlCommand.CommandText = "SELECT * FROM (SELECT employee_code, [date] AS from_date, CASE WHEN LEAD ([date]) OVER (PARTITION BY employee_code ORDER BY [date]) IS NULL THEN '12/31/9999' ELSE DATEADD(DAY, -1, LEAD ([date]) OVER (PARTITION BY employee_code ORDER BY [date])) END  AS to_date, mwe, [type] FROM Employee_Salary_Rate) AS Employee_Salary_Rate WHERE '" + Conversions.ToString(datBeginCoverage) + "' <= to_date AND '" + Conversions.ToString(datEndCoverage) + "' >= from_date AND employee_code = " + Conversions.ToString(intEmployeeCode);
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					do
					{
						DateTime dateTime;
						DateTime dateTime2;
						if (Operators.ConditionalCompareObjectLess(sqlDataReader.GetValue(1), datBeginCoverage, TextCompare: false))
						{
							dateTime = datBeginCoverage;
							dateTime2 = Conversions.ToDate(sqlDataReader.GetValue(2));
						}
						else if (Operators.ConditionalCompareObjectGreater(sqlDataReader.GetValue(2), datEndCoverage, TextCompare: false))
						{
							dateTime = Conversions.ToDate(sqlDataReader.GetValue(1));
							dateTime2 = datEndCoverage;
						}
						else
						{
							dateTime = Conversions.ToDate(sqlDataReader.GetValue(1));
							dateTime2 = Conversions.ToDate(sqlDataReader.GetValue(2));
						}
						text = Conversions.ToString(sqlDataReader.GetValue(3));
						sqlConnection2.Open();
						sqlCommand2.Connection = sqlConnection2;
						sqlCommand2.CommandText = "SELECT ref_code, benefit_code, Payroll_DeMinimis_Benefit.date_day, Benefit.name AS name, (SELECT TOP 1 Table_Benefit_Detail.period FROM Table_Benefit INNER JOIN Table_Benefit_Detail ON Table_Benefit.code = Table_Benefit_Detail.ref_code WHERE Table_Benefit_Detail.benefit_code = Benefit.code ORDER BY [date] DESC) AS pay_period,  (SELECT TOP 1 Table_Benefit_Detail.amount FROM Table_Benefit INNER JOIN Table_Benefit_Detail ON Table_Benefit.code = Table_Benefit_Detail.ref_code WHERE Table_Benefit_Detail.benefit_code = Benefit.code ORDER BY [date] DESC) AS max_amount,  amount FROM Benefit INNER JOIN Payroll_DeMinimis_Benefit ON Payroll_DeMinimis_Benefit.benefit_code = Benefit.code  WHERE date_day BETWEEN '" + Strings.Format(dateTime, "MM/dd/yyyy") + "' AND '" + Strings.Format(dateTime2, "MM/dd/yyyy") + "' AND Payroll_DeMinimis_Benefit.ref_code = " + Conversions.ToString(dblRefCode);
						SqlDataReader sqlDataReader2 = sqlCommand2.ExecuteReader();
						if (sqlDataReader2.Read())
						{
							do
							{
								array2[0] = intEmployeeCode;
								array2[1] = dblRefCode;
								array2[2] = RuntimeHelpers.GetObjectValue(sqlDataReader2.GetValue(1));
								array2[3] = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader2.GetValue(2)), "MM/dd/yyyy");
								DataRow dataRow = dataTable.Rows.Find(array2);
								if (dataRow == null)
								{
									dataRow = dataTable.NewRow();
									dataRow["employee_code"] = intEmployeeCode;
									dataRow["ref_code"] = dblRefCode;
									dataRow["benefit_code"] = RuntimeHelpers.GetObjectValue(sqlDataReader2.GetValue(1));
									dataRow["date"] = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader2.GetValue(2)), "MM/dd/yyyy");
									dataRow["benefit_name"] = RuntimeHelpers.GetObjectValue(sqlDataReader2.GetValue(3));
									if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader2.GetValue(4))))
									{
										dataRow["pay_period"] = "";
										dataRow["max_amount"] = 0;
									}
									else
									{
										dataRow["pay_period"] = Strings.Trim(Conversions.ToString(sqlDataReader2.GetValue(4)));
										dataRow["max_amount"] = RuntimeHelpers.GetObjectValue(sqlDataReader2.GetValue(5));
									}
									if (Operators.CompareString(text, "Y", TextCompare: false) != 0)
									{
										if (Operators.CompareString(text, "N", TextCompare: false) == 0)
										{
											dataRow["amount"] = RuntimeHelpers.GetObjectValue(sqlDataReader2.GetValue(6));
											dataRow["mwe_amount"] = 0;
										}
									}
									else
									{
										dataRow["amount"] = 0;
										dataRow["mwe_amount"] = RuntimeHelpers.GetObjectValue(sqlDataReader2.GetValue(6));
									}
									dataTable.Rows.Add(dataRow);
								}
								else if (Operators.CompareString(text, "Y", TextCompare: false) != 0)
								{
									if (Operators.CompareString(text, "N", TextCompare: false) == 0)
									{
										dataRow["amount"] = Operators.AddObject(dataRow["amount"], sqlDataReader2.GetValue(6));
									}
								}
								else
								{
									dataRow["mwe_amount"] = Operators.AddObject(dataRow["mwe_amount"], sqlDataReader2.GetValue(6));
								}
							}
							while (sqlDataReader2.Read());
						}
						sqlDataReader2.Close();
						sqlConnection2.Close();
					}
					while (sqlDataReader.Read());
				}
				sqlDataReader.Close();
			}
			sqlConnection.Close();
		}
	}

	private void ComputeTrip(double dblRefCode, int intEmployeeCode, string strName, DateTime datBeginCoverage, DateTime datEndCoverage, string strTableMode)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[11];
		object[] array2 = new object[8];
		int num = 0;
		string text = "";
		int num2 = 0;
		int num3 = 0;
		string text2 = "";
		decimal num4 = 0m;
		decimal num5 = 0m;
		decimal num6 = 0m;
		decimal num7 = 0m;
		string text3 = "";
		decimal num8 = 0m;
		decimal num9 = 0m;
		decimal num10 = 0m;
		decimal num11 = 0m;
		decimal num12 = 0m;
		int num13 = 0;
		int num14 = 0;
		bool flag = false;
		string text4 = "";
		string text5 = "";
		int num15 = 0;
		int num16 = 0;
		string companyPeriodSchedule = modFunctions.GetCompanyPeriodSchedule();
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		blnPass = true;
		DataTable dataTable = myMonthDSGrid.Tables["RPPayrollTrip"];
		int num17 = 0;
		checked
		{
			int intDayRateCounter = default;
			int intMonthRateCounter = default;
			do
			{
				DateTime dateTime;
				DateTime dateTime2;
				if (num17 == 0)
				{
					if (Operators.CompareString(companyPeriodSchedule, "R", TextCompare: false) == 0)
					{
						dateTime = datBeginCoverage;
						dateTime2 = datBeginCoverage.AddDays(14.0);
					}
					else
					{
						dateTime = datBeginCoverage;
						dateTime2 = datEndCoverage.AddDays(-15.0);
					}
					CheckComputeType(intEmployeeCode, dateTime, dateTime2, ref intDayRateCounter, ref intMonthRateCounter);
				}
				else
				{
					if (Operators.CompareString(companyPeriodSchedule, "R", TextCompare: false) == 0)
					{
						dateTime = datBeginCoverage.AddDays(15.0);
						dateTime2 = datEndCoverage;
					}
					else
					{
						dateTime = datEndCoverage.AddDays(-14.0);
						dateTime2 = datEndCoverage;
					}
					CheckComputeType(intEmployeeCode, dateTime, dateTime2, ref intDayRateCounter, ref intMonthRateCounter);
				}
				sqlCommand.CommandText = "SELECT Payroll_Trip.ref_code, period_month, date_day, ROW_NUMBER() OVER (PARTITION BY Payroll_Trip.ref_code,  period_month, date_day ORDER BY salary DESC) AS ranking_code, trip_code, Trip_Type_Rate.alias AS trip_name, destination_code, trip_type_code, Trip_Type.name AS trip_type_name, salary, eemr, cola, mwe, no_work FROM Payroll_Trip INNER JOIN Payroll ON Payroll_Trip.ref_code = Payroll.ref_code INNER JOIN Trip_Type_Rate ON Payroll_Trip.trip_code = Trip_Type_Rate.code INNER JOIN Trip_Type ON Payroll_Trip.trip_type_code = Trip_Type.code WHERE Payroll_Trip.trip_type_code <> 1 AND Payroll_Trip.ref_code = " + Conversions.ToString(dblRefCode) + " AND date_day BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "'";
				SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					do
					{
						num15 = Conversions.ToInteger(sqlDataReader.GetValue(1));
						DateTime dateTime3 = Conversions.ToDate(sqlDataReader.GetValue(2));
						int num18 = Conversions.ToInteger(sqlDataReader.GetValue(3));
						num = Conversions.ToInteger(sqlDataReader.GetValue(4));
						text = Conversions.ToString(sqlDataReader.GetValue(5));
						num2 = Conversions.ToInteger(sqlDataReader.GetValue(6));
						num3 = Conversions.ToInteger(sqlDataReader.GetValue(7));
						text2 = Conversions.ToString(sqlDataReader.GetValue(8));
						num10 = Conversions.ToDecimal(sqlDataReader.GetValue(9));
						num6 = Conversions.ToDecimal(sqlDataReader.GetValue(10));
						num7 = Conversions.ToDecimal(sqlDataReader.GetValue(11));
						text3 = Conversions.ToString(sqlDataReader.GetValue(12));
						num8 = Conversions.ToDecimal(sqlDataReader.GetValue(13));
						if (num18 == 1)
						{
							num11 = decimal.Subtract(num8, 1m);
							if (decimal.Compare(num11, 0m) > 0)
							{
								num8 = decimal.Subtract(num8, num11);
							}
							num13 = 1;
							num14 = 2;
						}
						else
						{
							num13 = 3;
							num14 = 3;
						}
						int num19 = num13;
						int num20 = num14;
						for (int i = num19; i <= num20; i++)
						{
							switch (i)
							{
							case 1:
								num12 = num8;
								text4 = "Y";
								break;
							case 2:
								num12 = num11;
								text4 = "N";
								break;
							case 3:
								num12 = num8;
								text4 = "N";
								break;
							}
							if (decimal.Compare(num12, 0m) > 0)
							{
								array2[0] = intEmployeeCode;
								array2[1] = dblRefCode;
								array2[2] = num15;
								array2[3] = Strings.Format(dateTime3, "MM/dd/yyyy");
								array2[4] = num;
								array2[5] = num2;
								array2[6] = num3;
								array2[7] = text4;
								DataRow dataRow = dataTable.Rows.Find(array2);
								if (dataRow == null)
								{
									dataRow = dataTable.NewRow();
									dataRow["employee_code"] = intEmployeeCode;
									dataRow["ref_code"] = dblRefCode;
									dataRow["period_month"] = num15;
									dataRow["date_day"] = Strings.Format(dateTime3, "MM/dd/yyyy");
									dataRow["trip_code"] = num;
									dataRow["trip_name"] = text;
									dataRow["destination_code"] = num2;
									dataRow["trip_type_code"] = num3;
									dataRow["trip_type_name"] = text2;
									dataRow["basic_mode"] = text4;
									dataRow["salary"] = num10;
									dataRow["eemr"] = num6;
									dataRow["cola"] = num7;
									dataRow["mwe"] = text3;
									dataRow["no_work"] = num12;
									dataRow["present"] = 0;
									dataTable.Rows.Add(dataRow);
								}
								else
								{
									dataRow["no_work"] = Operators.AddObject(dataRow["no_work"], num12);
								}
							}
						}
					}
					while (sqlDataReader.Read());
				}
				sqlDataReader.Close();
				sqlCommand.CommandText = "SELECT Payroll_Trip.ref_code, period_month, date_day, ROW_NUMBER() OVER (PARTITION BY Payroll_Trip.ref_code,  period_month, date_day ORDER BY salary DESC) AS ranking_code, trip_code, Trip_Type_Rate.alias AS trip_name, destination_code, trip_type_code, Trip_Type.name AS trip_type_name, salary, eemr, cola, mwe, present FROM Payroll_Trip INNER JOIN Payroll ON Payroll_Trip.ref_code = Payroll.ref_code INNER JOIN Trip_Type_Rate ON Payroll_Trip.trip_code = Trip_Type_Rate.code INNER JOIN Trip_Type ON Payroll_Trip.trip_type_code = Trip_Type.code WHERE Payroll_Trip.trip_type_code = 1 AND Payroll_Trip.ref_code = " + Conversions.ToString(dblRefCode) + " AND date_day BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "'";
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					do
					{
						num15 = Conversions.ToInteger(sqlDataReader.GetValue(1));
						DateTime dateTime3 = Conversions.ToDate(sqlDataReader.GetValue(2));
						Conversions.ToInteger(sqlDataReader.GetValue(3));
						num = Conversions.ToInteger(sqlDataReader.GetValue(4));
						text = Conversions.ToString(sqlDataReader.GetValue(5));
						num2 = Conversions.ToInteger(sqlDataReader.GetValue(6));
						num3 = Conversions.ToInteger(sqlDataReader.GetValue(7));
						text2 = Conversions.ToString(sqlDataReader.GetValue(8));
						num10 = Conversions.ToDecimal(sqlDataReader.GetValue(9));
						num6 = Conversions.ToDecimal(sqlDataReader.GetValue(10));
						num7 = Conversions.ToDecimal(sqlDataReader.GetValue(11));
						text3 = Conversions.ToString(sqlDataReader.GetValue(12));
						num9 = Conversions.ToDecimal(sqlDataReader.GetValue(13));
						flag = false;
						dataTable = myMonthDSGrid.Tables["RPPayrollTrip"];
						DataRow[] array3 = dataTable.Select("employee_code = " + Conversions.ToString(intEmployeeCode) + " AND ref_code = " + Conversions.ToString(dblRefCode) + " AND period_month = " + Conversions.ToString(num15) + " AND date_day = '" + Strings.Format(dateTime3, "MM/dd/yyyy") + "' AND basic_mode = 'Y'");
						int num21 = 0;
						DataRow dataRow;
						if (num21 < array3.Length)
						{
							dataRow = array3[num21];
							dataRow["date_day"] = RuntimeHelpers.GetObjectValue(dataRow["date_day"]);
							flag = true;
						}
						text4 = ((!flag) ? "Y" : "N");
						array2[0] = intEmployeeCode;
						array2[1] = dblRefCode;
						array2[2] = num15;
						array2[3] = Strings.Format(dateTime3, "MM/dd/yyyy");
						array2[4] = num;
						array2[5] = num2;
						array2[6] = num3;
						array2[7] = text4;
						dataRow = dataTable.Rows.Find(array2);
						if (dataRow == null)
						{
							dataRow = dataTable.NewRow();
							dataRow["employee_code"] = intEmployeeCode;
							dataRow["ref_code"] = dblRefCode;
							dataRow["period_month"] = num15;
							dataRow["date_day"] = Strings.Format(dateTime3, "MM/dd/yyyy");
							dataRow["trip_code"] = num;
							dataRow["trip_name"] = text;
							dataRow["destination_code"] = num2;
							dataRow["trip_type_code"] = num3;
							dataRow["trip_type_name"] = text2;
							dataRow["basic_mode"] = text4;
							dataRow["salary"] = num10;
							dataRow["eemr"] = num6;
							dataRow["cola"] = num7;
							dataRow["mwe"] = text3;
							dataRow["no_work"] = 0;
							dataRow["present"] = num9;
							dataTable.Rows.Add(dataRow);
						}
						else
						{
							dataRow["present"] = Operators.AddObject(dataRow["present"], num9);
						}
					}
					while (sqlDataReader.Read());
				}
				sqlDataReader.Close();
				num17++;
			}
			while (num17 <= 1);
			DataTable dataTable2 = ((Operators.CompareString(strTableMode, "MONTH", TextCompare: false) != 0) ? myMonthDSGrid.Tables["RPPayrollAnnual"] : myMonthDSGrid.Tables["RPPayroll"]);
			int num22 = 0;
			do
			{
				DateTime dateTime;
				DateTime dateTime2;
				if (num22 == 0)
				{
					if (Operators.CompareString(companyPeriodSchedule, "R", TextCompare: false) == 0)
					{
						dateTime = datBeginCoverage;
						dateTime2 = datBeginCoverage.AddDays(14.0);
					}
					else
					{
						dateTime = datBeginCoverage;
						dateTime2 = datEndCoverage.AddDays(-15.0);
					}
					CheckComputeType(intEmployeeCode, dateTime, dateTime2, ref intDayRateCounter, ref intMonthRateCounter);
				}
				else
				{
					if (Operators.CompareString(companyPeriodSchedule, "R", TextCompare: false) == 0)
					{
						dateTime = datBeginCoverage.AddDays(15.0);
						dateTime2 = datEndCoverage;
					}
					else
					{
						dateTime = datEndCoverage.AddDays(-14.0);
						dateTime2 = datEndCoverage;
					}
					CheckComputeType(intEmployeeCode, dateTime, dateTime2, ref intDayRateCounter, ref intMonthRateCounter);
				}
				dataTable = myMonthDSGrid.Tables["RPPayrollTrip"];
				DataRow[] array4 = dataTable.Select("ref_code = " + Conversions.ToString(dblRefCode) + " AND date_day >= '" + Conversions.ToString(dateTime) + "' AND  date_day <='" + Conversions.ToString(dateTime2) + "'");
				foreach (DataRow dataRow in array4)
				{
					num15 = Conversions.ToInteger(dataRow["period_month"]);
					num = Conversions.ToInteger(dataRow["trip_code"]);
					text = Conversions.ToString(dataRow["trip_name"]);
					num16 = Conversions.ToInteger(dataRow["trip_type_code"]);
					text2 = Conversions.ToString(dataRow["trip_type_name"]);
					num10 = Conversions.ToDecimal(dataRow["salary"]);
					num6 = Conversions.ToDecimal(dataRow["eemr"]);
					num7 = Conversions.ToDecimal(dataRow["cola"]);
					text3 = Conversions.ToString(dataRow["mwe"]);
					num8 = Conversions.ToDecimal(dataRow["no_work"]);
					num9 = Conversions.ToDecimal(dataRow["present"]);
					if (num16 == 1)
					{
						if (Operators.CompareString(text3, "Y", TextCompare: false) == 0)
						{
							num4 = 0m;
							num5 = decimal.Multiply(num10, decimal.Divide(num9, 8m));
						}
						else
						{
							num4 = decimal.Multiply(num10, decimal.Divide(num9, 8m));
							num5 = 0m;
						}
					}
					else if (Operators.CompareString(text3, "Y", TextCompare: false) == 0)
					{
						num4 = 0m;
						num5 = decimal.Multiply(num10, num8);
					}
					else
					{
						num4 = decimal.Multiply(num10, num8);
						num5 = 0m;
					}
					object left = dataRow["basic_mode"];
					if (Operators.ConditionalCompareObjectEqual(left, "Y", TextCompare: false))
					{
						text5 = "TP";
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "N", TextCompare: false))
					{
						text5 = "TPN";
					}
					array[0] = intEmployeeCode;
					array[1] = dblRefCode;
					array[2] = num15;
					array[3] = text5;
					array[4] = num10;
					array[5] = "";
					array[6] = 0;
					array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
					array[8] = 0;
					array[9] = num;
					array[10] = num16;
					DataRow dataRow2 = dataTable2.Rows.Find(array);
					if (dataRow2 == null)
					{
						dataRow2 = dataTable2.NewRow();
						dataRow2["employee_code"] = intEmployeeCode;
						dataRow2["ref_code"] = dblRefCode;
						dataRow2["period_month"] = num15;
						dataRow2["payroll_type"] = text5;
						dataRow2["salary_rate"] = num10;
						dataRow2["salary_rate_type"] = "";
						dataRow2["day_type_code"] = 0;
						dataRow2["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
						dataRow2["detail_code"] = 0;
						dataRow2["detail_name"] = "";
						dataRow2["hour_absent"] = 0;
						if (num16 == 1)
						{
							dataRow2["hour_attendance"] = num9;
						}
						else
						{
							dataRow2["hour_attendance"] = num8;
						}
						dataRow2["hour_tardiness"] = 0;
						dataRow2["hour_undertime"] = 0;
						dataRow2["remark"] = "";
						dataRow2["amount"] = num4;
						dataRow2["mwe_amount"] = num5;
						dataRow2["cola"] = 0;
						dataRow2["mwe_cola"] = 0;
						dataRow2["trip_code"] = num;
						dataRow2["trip_name"] = text;
						dataRow2["trip_type_code"] = num16;
						dataRow2["trip_type_name"] = text2;
						dataTable2.Rows.Add(dataRow2);
					}
					else
					{
						if (num16 == 1)
						{
							dataRow2["hour_attendance"] = Operators.AddObject(dataRow2["hour_attendance"], num9);
						}
						else
						{
							dataRow2["hour_attendance"] = Operators.AddObject(dataRow2["hour_attendance"], num8);
						}
						dataRow2["amount"] = Operators.AddObject(dataRow2["amount"], num4);
						dataRow2["mwe_amount"] = Operators.AddObject(dataRow2["mwe_amount"], num5);
					}
				}
				num22++;
			}
			while (num22 <= 1);
			sqlConnection.Close();
		}
	}

	private void ComputeSSS(double dblRefCode, int intEmployeeCode, string strName, DateTime datBeginCoverage, DateTime datEndCoverage, string strTableMode, string strComputeMode)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[2];
		decimal num = 0m;
		decimal num2 = 0m;
		decimal num3 = 0m;
		decimal num4 = 0m;
		decimal num5 = 0m;
		decimal num6 = 0m;
		decimal num7 = 0m;
		decimal num8 = 0m;
		decimal num9 = 0m;
		decimal num10 = 0m;
		decimal num11 = 0m;
		decimal num12 = 0m;
		decimal num13 = 0m;
		decimal num14 = 0m;
		decimal num15 = 0m;
		decimal num16 = 0m;
		decimal num17 = 0m;
		decimal num18 = 0m;
		bool flag = false;
		bool flag2 = false;
		decimal num19 = 0m;
		decimal num20 = 0m;
		decimal num21 = 0m;
		decimal num22 = 0m;
		decimal num23 = 0m;
		decimal num24 = 0m;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		bool flag6 = false;
		bool flag7 = false;
		decimal num25 = 0m;
		int num26 = 0;
		string strManualBase = "";
		decimal decManualBaseAmount = 0m;
		DataTable dataTable = ((Operators.CompareString(strTableMode, "MONTH", TextCompare: false) != 0) ? myMonthDSGrid.Tables["RPPayrollAnnual"] : myMonthDSGrid.Tables["RPPayroll"]);
		DataRow[] array2 = dataTable.Select("ref_code = " + Conversions.ToString(dblRefCode) + " AND employee_code = " + Conversions.ToString(intEmployeeCode));
		DataRow dataRow;
		for (int i = 0; i < array2.Length; i = checked(i + 1))
		{
			dataRow = array2[i];
			object left = dataRow["payroll_type"];
			if (Operators.ConditionalCompareObjectEqual(left, "PA", TextCompare: false))
			{
				if (Operators.ConditionalCompareObjectEqual(dataRow["day_type_code"], 1, TextCompare: false))
				{
					num = Conversions.ToDecimal(Operators.AddObject(num, dataRow["amount"]));
					num2 = Conversions.ToDecimal(Operators.AddObject(num2, dataRow["mwe_amount"]));
				}
				else
				{
					num15 = Conversions.ToDecimal(Operators.AddObject(num15, dataRow["amount"]));
					num16 = Conversions.ToDecimal(Operators.AddObject(num16, dataRow["mwe_amount"]));
				}
			}
			else if (Operators.ConditionalCompareObjectEqual(left, "PAE", TextCompare: false))
			{
				num17 = Conversions.ToDecimal(Operators.AddObject(num17, dataRow["cola"]));
				num18 = Conversions.ToDecimal(Operators.AddObject(num18, dataRow["mwe_cola"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left, "PAI", TextCompare: false))
			{
				num = Conversions.ToDecimal(Operators.AddObject(num, dataRow["amount"]));
				num2 = Conversions.ToDecimal(Operators.AddObject(num2, dataRow["mwe_amount"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left, "PAO", TextCompare: false))
			{
				num15 = Conversions.ToDecimal(Operators.AddObject(num15, dataRow["amount"]));
				num16 = Conversions.ToDecimal(Operators.AddObject(num16, dataRow["mwe_amount"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left, "PL", TextCompare: false))
			{
				num3 = Conversions.ToDecimal(Operators.AddObject(num3, dataRow["amount"]));
				num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["mwe_amount"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left, "PLD", TextCompare: false))
			{
				num5 = Conversions.ToDecimal(Operators.AddObject(num5, dataRow["amount"]));
				num6 = Conversions.ToDecimal(Operators.AddObject(num6, dataRow["mwe_amount"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left, "TP", TextCompare: false))
			{
				num = Conversions.ToDecimal(Operators.AddObject(num, dataRow["amount"]));
				num2 = Conversions.ToDecimal(Operators.AddObject(num2, dataRow["mwe_amount"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left, "TPN", TextCompare: false))
			{
				num15 = Conversions.ToDecimal(Operators.AddObject(num15, dataRow["amount"]));
				num16 = Conversions.ToDecimal(Operators.AddObject(num16, dataRow["mwe_amount"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left, "B", TextCompare: false))
			{
				num7 = Conversions.ToDecimal(Operators.AddObject(num7, dataRow["amount"]));
				num8 = Conversions.ToDecimal(Operators.AddObject(num8, dataRow["mwe_amount"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left, "D", TextCompare: false))
			{
				num9 = Conversions.ToDecimal(Operators.AddObject(num9, dataRow["amount"]));
				num10 = Conversions.ToDecimal(Operators.AddObject(num10, dataRow["mwe_amount"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left, "I", TextCompare: false))
			{
				num11 = Conversions.ToDecimal(Operators.AddObject(num11, dataRow["amount"]));
				num12 = Conversions.ToDecimal(Operators.AddObject(num12, dataRow["mwe_amount"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left, "F", TextCompare: false))
			{
				num13 = Conversions.ToDecimal(Operators.AddObject(num13, dataRow["amount"]));
				num14 = Conversions.ToDecimal(Operators.AddObject(num14, dataRow["mwe_amount"]));
			}
		}
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT compute_sss, employer_pay FROM Payroll WHERE ref_code = " + Conversions.ToString(dblRefCode) + " AND employee_code = " + Conversions.ToString(intEmployeeCode);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			object value = sqlDataReader.GetValue(0);
			if (Operators.ConditionalCompareObjectEqual(value, "Y", TextCompare: false))
			{
				flag = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(value, "N", TextCompare: false))
			{
				flag = false;
			}
			object value2 = sqlDataReader.GetValue(1);
			if (Operators.ConditionalCompareObjectEqual(value2, "Y", TextCompare: false))
			{
				flag2 = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(value2, "N", TextCompare: false))
			{
				flag2 = false;
			}
		}
		sqlDataReader.Close();
		if (flag2)
		{
			sqlCommand.CommandText = "SELECT TOP 1 type, eemr, salary FROM Employee_Salary_Rate WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [date] <= '" + Conversions.ToString(datEndCoverage) + "' ORDER BY [date] DESC";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				object value3 = sqlDataReader.GetValue(0);
				if (Operators.ConditionalCompareObjectEqual(value3, "M", TextCompare: false))
				{
					num19 = Conversions.ToDecimal(sqlDataReader.GetValue(2));
				}
				else if (Operators.ConditionalCompareObjectEqual(value3, "D", TextCompare: false))
				{
					num19 = Conversions.ToDecimal(Operators.DivideObject(Operators.MultiplyObject(sqlDataReader.GetValue(2), sqlDataReader.GetValue(1)), 12));
				}
			}
			sqlDataReader.Close();
		}
		if (flag | flag2)
		{
			modFunctions.GetEmployeeManualBase(intEmployeeCode, datEndCoverage, ref strManualBase, ref decManualBaseAmount);
			if (Operators.CompareString(strManualBase, "N", TextCompare: false) == 0)
			{
				sqlCommand.CommandText = "SELECT code, [date], basic_salary, overtime_salary, cola, deminimis_benefit, other_compensation FROM Table_SSS WHERE [date] <='" + Conversions.ToString(datEndCoverage) + "' ORDER BY [date] DESC";
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					num26 = Conversions.ToInteger(sqlDataReader.GetValue(0));
					object value4 = sqlDataReader.GetValue(2);
					if (Operators.ConditionalCompareObjectEqual(value4, "Y", TextCompare: false))
					{
						flag3 = true;
					}
					else if (Operators.ConditionalCompareObjectEqual(value4, "N", TextCompare: false))
					{
						flag3 = false;
					}
					object value5 = sqlDataReader.GetValue(3);
					if (Operators.ConditionalCompareObjectEqual(value5, "Y", TextCompare: false))
					{
						flag4 = true;
					}
					else if (Operators.ConditionalCompareObjectEqual(value5, "N", TextCompare: false))
					{
						flag4 = false;
					}
					object value6 = sqlDataReader.GetValue(4);
					if (Operators.ConditionalCompareObjectEqual(value6, "Y", TextCompare: false))
					{
						flag5 = true;
					}
					else if (Operators.ConditionalCompareObjectEqual(value6, "N", TextCompare: false))
					{
						flag5 = false;
					}
					object value7 = sqlDataReader.GetValue(5);
					if (Operators.ConditionalCompareObjectEqual(value7, "Y", TextCompare: false))
					{
						flag6 = true;
					}
					else if (Operators.ConditionalCompareObjectEqual(value7, "N", TextCompare: false))
					{
						flag6 = false;
					}
					object value8 = sqlDataReader.GetValue(6);
					if (Operators.ConditionalCompareObjectEqual(value8, "Y", TextCompare: false))
					{
						flag7 = true;
					}
					else if (Operators.ConditionalCompareObjectEqual(value8, "N", TextCompare: false))
					{
						flag7 = false;
					}
				}
				sqlDataReader.Close();
				num25 = 0m;
				if (flag3)
				{
					num25 = decimal.Add(decimal.Add(num25, num), num2);
				}
				if (flag4)
				{
					num25 = decimal.Add(decimal.Add(num25, num15), num16);
				}
				if (flag5)
				{
					num25 = decimal.Add(decimal.Add(num25, num17), num18);
				}
				if (flag6)
				{
					num25 = decimal.Add(decimal.Add(num25, num9), num10);
				}
				if (flag7)
				{
					num25 = decimal.Add(decimal.Add(decimal.Add(decimal.Add(num25, num13), num14), num3), num4);
				}
				num25 = Conversions.ToDecimal(Strings.Format(num25, "#,###.00"));
				if (flag)
				{
					sqlCommand.CommandText = "SELECT bracket, from_range, to_range, employer, employee, ec, mf_employer, mf_employee FROM Table_SSS_Detail WHERE (from_range <= " + Conversions.ToString(num25) + " AND to_range >= " + Conversions.ToString(num25) + ") AND ref_code = " + Conversions.ToString(num26);
				}
				else
				{
					sqlCommand.CommandText = "SELECT bracket, from_range, to_range, employer, employee, ec, mf_employer, mf_employee FROM Table_SSS_Detail WHERE (from_range <= " + Conversions.ToString(num19) + " AND to_range >= " + Conversions.ToString(num19) + ") AND ref_code = " + Conversions.ToString(num26);
				}
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					num20 = Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(4).ToDouble(), "#.00"));
					num21 = Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(3).ToDouble(), "#.00"));
					num22 = Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(5).ToDouble(), "#.00"));
					num23 = Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(6).ToDouble(), "#.00"));
					num24 = Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(7).ToDouble(), "#.00"));
				}
				else
				{
					num20 = 0m;
					num21 = 0m;
					num22 = 0m;
					num23 = 0m;
					num24 = 0m;
				}
				sqlDataReader.Close();
			}
			else
			{
				sqlCommand.CommandText = "SELECT code, [date], basic_salary, overtime_salary, cola, deminimis_benefit, other_compensation FROM Table_SSS WHERE [date] <='" + Conversions.ToString(datEndCoverage) + "' ORDER BY [date] DESC";
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					num26 = Conversions.ToInteger(sqlDataReader.GetValue(0));
				}
				sqlDataReader.Close();
				num25 = decimal.Add(0m, decManualBaseAmount);
				num25 = Conversions.ToDecimal(Strings.Format(num25, "#,###.00"));
				if (flag)
				{
					sqlCommand.CommandText = "SELECT bracket, from_range, to_range, employer, employee, ec, mf_employer, mf_employee FROM Table_SSS_Detail WHERE (from_range <= " + Conversions.ToString(num25) + " AND to_range >= " + Conversions.ToString(num25) + ") AND ref_code = " + Conversions.ToString(num26);
				}
				else
				{
					sqlCommand.CommandText = "SELECT bracket, from_range, to_range, employer, employee, ec, mf_employer, mf_employee FROM Table_SSS_Detail WHERE (from_range <= " + Conversions.ToString(num19) + " AND to_range >= " + Conversions.ToString(num19) + ") AND ref_code = " + Conversions.ToString(num26);
				}
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					num20 = Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(4).ToDouble(), "#.00"));
					num21 = Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(3).ToDouble(), "#.00"));
					num22 = Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(5).ToDouble(), "#.00"));
					num23 = Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(6).ToDouble(), "#.00"));
					num24 = Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(7).ToDouble(), "#.00"));
				}
				else
				{
					num20 = 0m;
					num21 = 0m;
					num22 = 0m;
					num23 = 0m;
					num24 = 0m;
				}
				sqlDataReader.Close();
			}
		}
		sqlConnection.Close();
		bool flag8 = false;
		bool flag9 = false;
		bool flag10 = false;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT start_date, end_date, type FROM Employee_Employment WHERE status = 'O' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND (([start_date] >= '" + Conversions.ToString(datBeginSelection) + "' AND [start_date] <= '" + Conversions.ToString(datEndSelection) + "') OR ( end_date >= '" + Conversions.ToString(datBeginSelection) + "' AND end_date <= '" + Conversions.ToString(datEndSelection) + "'))";
		sqlDataReader = sqlCommand.ExecuteReader();
		DateTime dateTime = default;
		DateTime dateTime2 = default;
		if (sqlDataReader.Read())
		{
			do
			{
				if ((datEndSelection.Year == Conversions.ToDate(sqlDataReader.GetValue(1)).Year) & (datEndSelection.Month == Conversions.ToDate(sqlDataReader.GetValue(1)).Month))
				{
					flag8 = true;
					dateTime = Conversions.ToDate(sqlDataReader.GetValue(0));
					dateTime2 = Conversions.ToDate(sqlDataReader.GetValue(1));
					strEmploymentBenefit = Conversions.ToString(sqlDataReader.GetValue(2));
					break;
				}
				if ((datBeginSelection.Year == Conversions.ToDate(sqlDataReader.GetValue(0)).Year) & (datBeginSelection.Month == Conversions.ToDate(sqlDataReader.GetValue(0)).Month))
				{
					flag9 = true;
					dateTime = Conversions.ToDate(sqlDataReader.GetValue(0));
					dateTime2 = Conversions.ToDate(sqlDataReader.GetValue(1));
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
		DateTime dateTime3;
		if (sqlDataReader.Read())
		{
			flag10 = true;
			dateTime3 = Conversions.ToDate(sqlDataReader.GetValue(1));
		}
		else
		{
			flag10 = false;
			dateTime3 = new DateTime(1900, 1, 1);
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		if (Operators.CompareString(modFunctions.GetEmployeeTaxStatus(intEmployeeCode, datEndCoverage), "Zero Exemption", TextCompare: false) == 0)
		{
			return;
		}
		if (flag10)
		{
			if ((DateTime.Compare(dateTime3, datBeginSelection) >= 0) & (DateTime.Compare(dateTime3, datEndSelection) <= 0))
			{
				flag9 = true;
				dateTime = dateTime3;
			}
			else if (DateTime.Compare(dateTime3, datEndSelection) > 0)
			{
				return;
			}
		}
		dataTable = ((!(optContributionSalary.Checked | optAMSCCLFile.Checked)) ? mySSSDSGrid.Tables["RPSSS"] : mySSSDSGrid.Tables["RPSSSSalary"]);
		array[0] = intEmployeeCode;
		array[1] = dblRefCode;
		dataRow = dataTable.Rows.Find(array);
		if (dataRow == null)
		{
			dataRow = dataTable.NewRow();
			dataRow["employee_code"] = intEmployeeCode;
			dataRow["ref_code"] = dblRefCode;
			dataRow["tin"] = strRPTIN;
			dataRow["sss_no"] = strRPSSSNo;
			dataRow["last_name"] = strRPLastName;
			dataRow["first_name"] = strRPFirtName;
			dataRow["middle_name"] = strRPMiddleName;
			dataRow["suffix"] = strRPSuffix;
			if (optContributionSalary.Checked | optAMSCCLFile.Checked)
			{
				dataRow["er"] = num21;
				dataRow["ee"] = num20;
				dataRow["mf_er"] = num23;
				dataRow["mf_ee"] = num24;
			}
			else
			{
				dataRow["sss_amount"] = decimal.Add(decimal.Add(decimal.Add(num21, num20), num23), num24);
			}
			dataRow["ec"] = num22;
			if (optContributionSalary.Checked | optAMSCCLFile.Checked)
			{
				if (flag)
				{
					dataRow["monthly_salary"] = num25;
				}
				else
				{
					dataRow["monthly_salary"] = num19;
				}
			}
			if (flag9)
			{
				dataRow["remark"] = "1";
				dataRow["hire_sep_date"] = Strings.Format(dateTime, "MM/dd/yyyy");
			}
			else if (flag8)
			{
				dataRow["remark"] = "2";
				dataRow["hire_sep_date"] = Strings.Format(dateTime2, "MM/dd/yyyy");
			}
			else if (decimal.Compare(num25, 0m) == 0)
			{
				dataRow["remark"] = "3";
				dataRow["hire_sep_date"] = "0";
			}
			else
			{
				dataRow["remark"] = "N";
				dataRow["hire_sep_date"] = "0";
			}
			if (optContributionSalary.Checked | optAMSCCLFile.Checked)
			{
				if (flag9)
				{
					dataRow["position"] = modFunctions.GetEmployeeCurrentPosition(intEmployeeCode, datEndSelection);
				}
				else
				{
					dataRow["position"] = "";
				}
			}
			if (optContributionSalary.Checked)
			{
				dataRow["employee_freeze"] = modFunctions.GetEmployeeStatusFreeze(intEmployeeCode);
			}
			else if (optAMSCCLFile.Checked)
			{
				dataRow["employee_freeze"] = "";
			}
			dataTable.Rows.Add(dataRow);
		}
		else
		{
			modMessages.ItemInError();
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
		string str = "";
		string text = "";
		string text2 = "";
		string text3 = "";
		decimal num = 0m;
		decimal num2 = 0m;
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		string text9 = "";
		bool flag = true;
		txtFilePath.Text = Strings.Replace(txtFilePath.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		if (optSSSCertificate.Checked)
		{
			string strFieldName = lblFilePath.Text;
			TextBox o = txtFilePath;
			modValidation.NotBlank(strFieldName, ref flag, ref o);
			txtFilePath = (ccTextBox)o;
		}
		if (!flag)
		{
			return;
		}
		Enabled = false;
		MonthGridDelete();
		MonthFill(0.0);
		SSSGridDelete();
		SSSFill(0.0);
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = "SELECT COUNT(*) FROM Payroll INNER JOIN Employee ON Payroll.employee_code = Employee.code WHERE period_month = " + Conversions.ToString(intSharePeriodMonth) + " AND period_year = " + Conversions.ToString(intSharePeriodYear);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			prbProgress.Maximum = Conversions.ToInteger(sqlDataReader.GetValue(0));
		}
		else
		{
			prbProgress.Maximum = 0;
		}
		sqlDataReader.Close();
		pnlProgressBar.Visible = true;
		prbProgress.Value = 0;
		sqlCommand.CommandText = "SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, Payroll.ref_code, from_date, compute_pagibig, compute_philhealth, compute_SSS, compute_tax, birthdate FROM Payroll INNER JOIN Employee ON Payroll.employee_code = Employee.code WHERE period_month = " + Conversions.ToString(intSharePeriodMonth) + " AND period_year = " + Conversions.ToString(intSharePeriodYear);
		sqlDataReader = sqlCommand.ExecuteReader();
		checked
		{
			if (sqlDataReader.Read())
			{
				do
				{
					string strName = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5))));
					intRPEmployeeCode = Conversions.ToInteger(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))));
					strRPLastName = Conversions.ToString(sqlDataReader.GetValue(2));
					strRPFirtName = Conversions.ToString(sqlDataReader.GetValue(3));
					strRPMiddleName = Conversions.ToString(sqlDataReader.GetValue(4));
					strRPSuffix = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5)));
					datRPBirthdate = Conversions.ToDate(sqlDataReader.GetValue(16));
					strRPTIN = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(6)));
					strRPSSSNo = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(7)));
					ComputePayrollOther(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datBeginSelection, datEndSelection, "MONTH", "MONTH");
					ComputePayroll(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datBeginSelection, datEndSelection, "MONTH");
					ComputeIncludeBasicSalary(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datBeginSelection, datEndSelection, "MONTH");
					if (Operators.CompareString(strTripFeatureON, "Y", TextCompare: false) == 0)
					{
						ComputeTrip(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datBeginSelection, datEndSelection, "MONTH");
					}
					ComputeSSS(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datBeginSelection, datEndSelection, "MONTH", "MONTH");
					prbProgress.Value += 1;
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			pnlProgressBar.Visible = false;
			sqlCommand.CommandText = "SELECT business_name, sss FROM Company_Profile";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				str = sqlDataReader.GetString(0).ToUpper();
				str = Strings.Replace(str, "Ñ", "N");
				text = sqlDataReader.GetString(1).Trim();
				text = (frmRPViewerReport2.strSSSNo = Strings.Replace(text, "-", ""));
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			strSSSHour = Strings.Format(DateAndTime.Now, "MMddhhmm");
			frmRPViewerReport2.strReportMonth = Strings.Format(nudOtherMonth.Value, "00") + "/01/" + Strings.Format(nudOtherYear.Value, "0000");
			frmRPViewerReport2.strSSSFileName = "R3" + text + Strings.Format(nudOtherMonth.Value, "00") + Strings.Format(nudOtherYear.Value, "0000") + "." + strSSSHour;
			frmRPViewerReport2.strApplicablePeriod = Strings.Format(nudOtherMonth.Value, "00") + Conversions.ToString(nudOtherYear.Value);
			DateTime dateTime = Conversions.ToDate(Conversions.ToString(nudOtherMonth.Value) + "/01/" + Conversions.ToString(nudOtherYear.Value)).AddMonths(1).AddDays(-1.0);
			if (optSSSCertificate.Checked)
			{
				sqlCommand.Connection = sqlConnection;
				sqlCommand.CommandText = "SELECT sbr_no, agency, date_paid, amount FROM SSS_Payment WHERE [type] = 'R' AND sss_period BETWEEN '" + Conversions.ToString(nudOtherMonth.Value) + "/01/" + Conversions.ToString(nudOtherYear.Value) + "' AND '" + Conversions.ToString(dateTime) + "'";
				sqlConnection.Open();
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					frmRPViewerReport2.strSSSSBRNo = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0)));
					strPaymentSBR = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0)));
					frmRPViewerReport2.strSSSAgency = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1)));
					frmRPViewerReport2.datSSSDatePaid = Conversions.ToDate(Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(2)), "MM/dd/yyyy"));
					strPaymentDate = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(2)), "MMddyyyy");
					frmRPViewerReport2.decSSSAmount = Conversions.ToDecimal(sqlDataReader.GetValue(3));
					dblPaymentAmount = Conversions.ToDouble(sqlDataReader.GetValue(3));
				}
				sqlDataReader.Close();
				if (Operators.CompareString(strPaymentSBR, "", TextCompare: false) == 0)
				{
					modMessages.BlankError("PAYMENT INFORMATION");
					return;
				}
				FileStream stream = new FileStream(txtFilePath.Text, FileMode.Create);
				StreamWriter streamWriter = new StreamWriter(stream, Encoding.ASCII);
				int num3 = 10 - strPaymentSBR.Length;
				for (int i = 1; i <= num3; i++)
				{
					strPaymentSBR += " ";
				}
				streamWriter.WriteLine("00" + Strings.Mid(str, 1, 30) + Strings.Format(nudOtherMonth.Value, "00") + Strings.Format(nudOtherYear.Value, "0000") + text + strPaymentSBR + strPaymentDate + Strings.Format(dblPaymentAmount, "000000000.00"));
				DataRow[] array = mySSSDSGrid.Tables["RPSSS"].Select("");
				foreach (DataRow dataRow in array)
				{
					num = 0m;
					num2 = 0m;
					text = Conversions.ToString(dataRow["sss_no"]);
					text = Strings.Replace(text, "-", "");
					text = Strings.Left(text, 10);
					num = new decimal(Convert.ToDouble(num) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["sss_amount"]), "######0.00")));
					num2 = new decimal(Convert.ToDouble(num2) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["ec"]), "######0.00")));
					text2 = Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["sss_amount"]), "#####0.00");
					text4 = Conversions.ToString(dataRow["remark"]);
					text5 = Conversions.ToString(dataRow["hire_sep_date"]);
					if (text2.Length != 8)
					{
						switch (text2.Length)
						{
						case 7:
							text2 = " " + text2;
							break;
						case 6:
							text2 = "  " + text2;
							break;
						case 5:
							text2 = "   " + text2;
							break;
						case 4:
							text2 = "    " + text2;
							break;
						}
					}
					text3 = Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["ec"]), "####0.00");
					if (text3.Length == 5)
					{
						text3 = " " + text3;
					}
					else if (text3.Length == 4)
					{
						text3 = "  " + text3;
					}
					string expression = Strings.Mid(Conversions.ToString(dataRow["last_name"]), 1, 15).ToUpper();
					expression = Strings.Replace(expression, "Ñ", "N");
					string expression2 = Strings.Mid(Conversions.ToString(dataRow["first_name"]), 1, 15).ToUpper();
					expression2 = Strings.Replace(expression2, "Ñ", "N");
					string expression3 = Strings.Mid(Conversions.ToString(dataRow["middle_name"]), 1, 1).ToUpper();
					expression3 = Strings.Replace(expression3, "Ñ", "N");
					decimal value = nudOtherMonth.Value;
					if (decimal.Compare(value, 1m) == 0 || decimal.Compare(value, 4m) == 0 || decimal.Compare(value, 7m) == 0 || decimal.Compare(value, 10m) == 0)
					{
						streamWriter.WriteLine("20" + expression + expression2 + expression3 + Strings.Mid(text, 1, 10) + text2 + "    0.00    0.00  0.00  0.00  0.00" + text3 + "  0.00  0.00      " + text4 + text5);
					}
					else if (decimal.Compare(value, 2m) == 0 || decimal.Compare(value, 5m) == 0 || decimal.Compare(value, 8m) == 0 || decimal.Compare(value, 11m) == 0)
					{
						streamWriter.WriteLine("20" + expression + expression2 + expression3 + Strings.Mid(text, 1, 10) + "    0.00" + text2 + "    0.00  0.00  0.00  0.00  0.00" + text3 + "  0.00      " + text4 + text5);
					}
					else if (decimal.Compare(value, 3m) == 0 || decimal.Compare(value, 6m) == 0 || decimal.Compare(value, 9m) == 0 || decimal.Compare(value, 12m) == 0)
					{
						streamWriter.WriteLine("20" + expression + expression2 + expression3 + Strings.Mid(text, 1, 10) + "    0.00    0.00" + text2 + "  0.00  0.00  0.00  0.00  0.00" + text3 + "      " + text4 + text5);
					}
				}
				text2 = Strings.Format(num, "########0.00");
				if (text2.Length != 12)
				{
					switch (text2.Length)
					{
					case 11:
						text2 = " " + text2;
						break;
					case 10:
						text2 = "  " + text2;
						break;
					case 9:
						text2 = "   " + text2;
						break;
					case 8:
						text2 = "    " + text2;
						break;
					case 7:
						text2 = "     " + text2;
						break;
					case 6:
						text2 = "      " + text2;
						break;
					case 5:
						text2 = "       " + text2;
						break;
					case 4:
						text2 = "        " + text2;
						break;
					}
				}
				text3 = Strings.Format(num2, "######0.00");
				if (text3.Length != 10)
				{
					switch (text3.Length)
					{
					case 9:
						text3 = " " + text3;
						break;
					case 8:
						text3 = "  " + text3;
						break;
					case 7:
						text3 = "   " + text3;
						break;
					case 6:
						text3 = "    " + text3;
						break;
					case 5:
						text3 = "     " + text3;
						break;
					case 4:
						text3 = "      " + text3;
						break;
					}
				}
				decimal value2 = nudOtherMonth.Value;
				if (decimal.Compare(value2, 1m) == 0 || decimal.Compare(value2, 4m) == 0 || decimal.Compare(value2, 7m) == 0 || decimal.Compare(value2, 10m) == 0)
				{
					streamWriter.WriteLine("99" + text2 + "        0.00        0.00      0.00      0.00      0.00" + text3 + "      0.00      0.00");
				}
				else if (decimal.Compare(value2, 2m) == 0 || decimal.Compare(value2, 5m) == 0 || decimal.Compare(value2, 8m) == 0 || decimal.Compare(value2, 11m) == 0)
				{
					streamWriter.WriteLine("99        0.00" + text2 + "        0.00      0.00      0.00      0.00      0.00" + text3 + "      0.00");
				}
				else if (decimal.Compare(value2, 3m) == 0 || decimal.Compare(value2, 6m) == 0 || decimal.Compare(value2, 9m) == 0 || decimal.Compare(value2, 12m) == 0)
				{
					streamWriter.WriteLine("99        0.00        0.00" + text2 + "      0.00      0.00      0.00      0.00      0.00" + text3);
				}
				streamWriter.Close();
			}
			else if (optAMSCCLFile.Checked)
			{
				FileStream stream = new FileStream(txtFilePath.Text, FileMode.Create);
				StreamWriter streamWriter = new StreamWriter(stream, Encoding.UTF8);
				_ = new string[14]
				{
					"Off_Payroll", "Off_Payroll_Posting", "Off_PaySlip", "Off_Payroll_Adjustment", "Off_Payroll_Attendance", "Off_Payroll_DeMinimis_Benefit", "Off_Payroll_Other_Benefit", "Off_Payroll_Hidden_Benefit", "Off_Payroll_Insurance", "Off_Payroll_Leave",
					"Off_Payroll_Loan", "Off_Payroll_Other_Form_Compensation", "Off_Payslip_Advance", "Off_Payslip_Detail"
				};
				string[] array2 = new string[20]
				{
					"/",
					"\\",
					"*",
					"-",
					"‘",
					Conversions.ToString(Strings.Chr(147)),
					"%",
					"$",
					"&",
					"(",
					")",
					"@",
					"#",
					"!",
					"{",
					"}",
					"~",
					"`",
					"^",
					";"
				};
				DataRow[] array3 = mySSSDSGrid.Tables["RPSSSSalary"].Select("");
				foreach (DataRow dataRow in array3)
				{
					text6 = Conversions.ToString(dataRow["sss_no"]);
					text6 = Strings.Replace(text6, "-", "");
					text6 = Strings.Left(text6, 10);
					text8 = Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["monthly_salary"]), "#####0.0");
					text4 = Conversions.ToString(dataRow["remark"]);
					object left = dataRow["remark"];
					if (Operators.ConditionalCompareObjectEqual(left, "N", TextCompare: false))
					{
						text5 = "NULL";
						text7 = "NULL";
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "1", TextCompare: false))
					{
						text5 = Strings.Replace(Conversions.ToString(dataRow["hire_sep_date"]), "/", "");
						text7 = Conversions.ToString(dataRow["position"]);
						int num4 = 0;
						do
						{
							text7 = Strings.Replace(text7, array2[num4], "");
							num4++;
						}
						while (num4 <= 19);
						text7 = Strings.UCase(text7);
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "2", TextCompare: false))
					{
						text5 = Strings.Replace(Conversions.ToString(dataRow["hire_sep_date"]), "/", "");
						text7 = "NULL";
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "3", TextCompare: false))
					{
						text5 = "NULL";
						text7 = "NULL";
					}
					string expression = Strings.Mid(Conversions.ToString(dataRow["last_name"]), 1, 40).ToUpper();
					expression = Strings.Replace(expression, "Ñ", Conversions.ToString(Strings.Chr(209)));
					expression = Strings.RTrim(expression);
					string expression2 = Strings.Mid(Conversions.ToString(dataRow["first_name"]), 1, 40).ToUpper();
					expression2 = Strings.RTrim(expression2);
					string expression3 = Strings.Mid(Conversions.ToString(dataRow["middle_name"]), 1, 1).ToUpper();
					expression3 = Strings.RTrim(expression3);
					text9 = Strings.Mid(Conversions.ToString(dataRow["suffix"]), 1, 10).ToUpper();
					text9 = Strings.RTrim(text9);
					if (Operators.CompareString(expression3, "", TextCompare: false) == 0)
					{
						expression3 = "NULL";
					}
					if (Operators.CompareString(text9, "", TextCompare: false) == 0)
					{
						text9 = "NULL";
					}
					streamWriter.WriteLine(text + ";" + strSSSBranchCode + ";" + text6 + ";" + expression + ";" + expression2 + ";" + text9 + ";" + expression3 + ";" + text8 + ";" + text4 + ";" + text5 + ";" + text7);
				}
				streamWriter.Close();
			}
			if (flag)
			{
				if (optSSSCertificate.Checked)
				{
					frmRPViewerReport2.strReportType = "CERTIFICATE";
					modMessages.DoneFileInfo();
					nudOtherYear.Focus();
				}
				else if (optAMSCCLFile.Checked)
				{
					Enabled = true;
					modMessages.DoneFileInfo();
					nudOtherYear.Focus();
				}
				else
				{
					frmRPViewerReport2.strReportType = "DETAIL";
				}
				if (!optAMSCCLFile.Checked)
				{
					frmRPViewerReport2.strReportForm = "frmRPSSS";
					if (optContributionSalary.Checked)
					{
						frmRPViewerReport2.strReportTable = "RPSSSSalary";
						frmRPViewerReport2.strReportType = "CONTRIBUTION & SALARY";
					}
					else if (optSSSCertificate.Checked)
					{
						frmRPViewerReport2.strReportTable = "RPSSS";
						frmRPViewerReport2.strReportType = "CERTIFICATE";
					}
					else
					{
						frmRPViewerReport2.strReportTable = "RPSSS";
						frmRPViewerReport2.strReportType = "DETAIL";
					}
					frmRPViewerReport2.myPublicDS = mySSSDSGrid;
					frmRPViewerReport2.strFormType = "REPORT";
					frmRPViewerReport2.Show();
					frmRPViewerReport2.ProcessReport();
					Enabled = true;
				}
			}
			else
			{
				pnlProgressBar.Visible = false;
				Enabled = true;
				modMessages.NoRecordInfo();
			}
		}
	}

	private void btnSVPath_Click(object sender, EventArgs e)
	{
		if (optAMSCCLFile.Checked)
		{
			strSSSHour = Conversions.ToString(nudOtherYear.Value) + Strings.Format(nudOtherMonth.Value, "00");
			sdlgFile.Filter = "Text Files (*.txt)|*.txt";
			sdlgFile.FileName = Strings.RTrim(Strings.Replace(strSSSEmployer, "-", "")) + strSSSBranchCode + "ContributionList" + strSSSHour;
			if (sdlgFile.ShowDialog() == DialogResult.OK)
			{
				new FileInfo(sdlgFile.FileName);
				txtFilePath.Text = sdlgFile.FileName;
			}
		}
		else
		{
			strSSSHour = Strings.Format(DateAndTime.Now, "MMddhhmm");
			sdlgFile.Filter = "All Files (*.*)|*.*";
			sdlgFile.FileName = "R3" + Strings.Replace(strSSSEmployer, "-", "") + Strings.Format(nudOtherMonth.Value, "00") + Strings.Format(nudOtherYear.Value, "0000");
			if (sdlgFile.ShowDialog() == DialogResult.OK)
			{
				new FileInfo(sdlgFile.FileName);
				txtFilePath.Text = sdlgFile.FileName + "." + strSSSHour;
			}
		}
	}

	private void frmRPSSS_Load(object sender, EventArgs e)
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
		strSSSEmployer = modFunctions.GetCompanySSSID();
		strSSSBranchCode = modFunctions.GetCompanySSSBranchCode();
		CheckPeriod();
		MonthFill(0.0);
		SSSFill(0.0);
		strTripFeatureON = modFunctions.GetCompanyFeatureTrip();
	}

	private void optAMSCCLFile_CheckedChanged(object sender, EventArgs e)
	{
		if (optAMSCCLFile.Checked)
		{
			btnSVPath.Enabled = true;
			lblNote.Visible = true;
		}
	}

	private void optContributionSalary_CheckedChanged(object sender, EventArgs e)
	{
		if (optContributionSalary.Checked)
		{
			btnSVPath.Enabled = false;
			lblNote.Visible = false;
		}
	}

	private void optSSSDetail_CheckedChanged(object sender, EventArgs e)
	{
		if (optSSSDetail.Checked)
		{
			btnSVPath.Enabled = false;
			lblNote.Visible = false;
		}
	}

	private void optSSSSummary_CheckedChanged(object sender, EventArgs e)
	{
		if (optSSSCertificate.Checked)
		{
			btnSVPath.Enabled = true;
			lblNote.Visible = false;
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
