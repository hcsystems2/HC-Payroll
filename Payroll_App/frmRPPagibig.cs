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
using Excel = Microsoft.Office.Interop.Excel;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Payroll_App;

[DesignerGenerated]
public class frmRPPagibig : frmOK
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
	[AccessedThroughProperty("optFileeGov")]
	private RadioButton _optFileeGov;

	[CompilerGenerated]
	[AccessedThroughProperty("optFilePagibig")]
	private RadioButton _optFilePagibig;

	[CompilerGenerated]
	[AccessedThroughProperty("optPaper")]
	private RadioButton _optPaper;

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
	[AccessedThroughProperty("optFileSecurity")]
	private RadioButton _optFileSecurity;

	[CompilerGenerated]
	[AccessedThroughProperty("optFileMetrobank")]
	private RadioButton _optFileMetrobank;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlProgressBar")]
	private Panel _pnlProgressBar;

	[CompilerGenerated]
	[AccessedThroughProperty("prbProgress")]
	private ProgressBar _prbProgress;

	[CompilerGenerated]
	[AccessedThroughProperty("optFileRobinsons")]
	private RadioButton _optFileRobinsons;

	private bool blnPass;

	private int intRPEmployeeCode;

	private string strRPLastName;

	private string strRPFirtName;

	private string strRPMiddleName;

	private string strRPSuffix;

	private DateTime datRPBirthdate;

	private string strRPTIN;

	private string strRPPagibigIDNo;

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

	private SqlDataAdapter myPagibigDAGrid;

	private DataSet myPagibigDSGrid;

	private string strTripFeatureON;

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

	internal virtual RadioButton optFileeGov
	{
		[CompilerGenerated]
		get
		{
			return _optFileeGov;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optSoftCopyeGov_CheckedChanged;
			RadioButton radioButton = _optFileeGov;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optFileeGov = value;
			radioButton = _optFileeGov;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optFilePagibig
	{
		[CompilerGenerated]
		get
		{
			return _optFilePagibig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optSoftCopyPagibig_CheckedChanged;
			RadioButton radioButton = _optFilePagibig;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optFilePagibig = value;
			radioButton = _optFilePagibig;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optPaper
	{
		[CompilerGenerated]
		get
		{
			return _optPaper;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optHardCopy_CheckedChanged;
			RadioButton radioButton = _optPaper;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optPaper = value;
			radioButton = _optPaper;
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

	internal virtual RadioButton optFileSecurity
	{
		[CompilerGenerated]
		get
		{
			return _optFileSecurity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optFileSecurity_CheckedChanged;
			RadioButton radioButton = _optFileSecurity;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optFileSecurity = value;
			radioButton = _optFileSecurity;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optFileMetrobank
	{
		[CompilerGenerated]
		get
		{
			return _optFileMetrobank;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optFileMetrobank_CheckedChanged;
			RadioButton radioButton = _optFileMetrobank;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optFileMetrobank = value;
			radioButton = _optFileMetrobank;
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

	internal virtual RadioButton optFileRobinsons
	{
		[CompilerGenerated]
		get
		{
			return _optFileRobinsons;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optFileRobinsons_CheckedChanged;
			RadioButton radioButton = _optFileRobinsons;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optFileRobinsons = value;
			radioButton = _optFileRobinsons;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	public frmRPPagibig()
	{
		Load += frmRPPagibig_Load;
		intRPEmployeeCode = 0;
		strRPLastName = "";
		strRPFirtName = "";
		strRPMiddleName = "";
		strRPSuffix = "";
		strRPTIN = "";
		strRPPagibigIDNo = "";
		myPagibigDAGrid = new SqlDataAdapter();
		myPagibigDSGrid = new DataSet();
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
		this._lblDateRangeData = new System.Windows.Forms.Label();
		this._lblPeriod = new System.Windows.Forms.Label();
		this._lblYear = new System.Windows.Forms.Label();
		this._grpType = new System.Windows.Forms.GroupBox();
		this._optFileMetrobank = new System.Windows.Forms.RadioButton();
		this._optFileSecurity = new System.Windows.Forms.RadioButton();
		this._optFileeGov = new System.Windows.Forms.RadioButton();
		this._optPaper = new System.Windows.Forms.RadioButton();
		this._optFilePagibig = new System.Windows.Forms.RadioButton();
		this._btnSVPath = new System.Windows.Forms.Button();
		this._lblFilePath = new System.Windows.Forms.Label();
		this._txtFilePath = new Payroll_App.ccTextBox();
		this._Panel1 = new System.Windows.Forms.Panel();
		this._sdlgFile = new System.Windows.Forms.SaveFileDialog();
		this._pnlProgressBar = new System.Windows.Forms.Panel();
		this._prbProgress = new System.Windows.Forms.ProgressBar();
		this._optFileRobinsons = new System.Windows.Forms.RadioButton();
		this._pnlData.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._nudOtherYear).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._nudOtherMonth).BeginInit();
		this._grpType.SuspendLayout();
		this._Panel1.SuspendLayout();
		this._pnlProgressBar.SuspendLayout();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(390, 313);
		this.btnOK.TabIndex = 2;
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(449, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(419, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(401, 25);
		this.btnTitle.Text = "REPORT - PAGIBIG";
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._nudOtherYear);
		this._pnlData.Controls.Add(this._nudOtherMonth);
		this._pnlData.Controls.Add(this._lblDeMinimisBenefit);
		this._pnlData.Controls.Add(this._lblDateRangeData);
		this._pnlData.Controls.Add(this._lblPeriod);
		this._pnlData.Controls.Add(this._lblYear);
		this._pnlData.Location = new System.Drawing.Point(92, 62);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(300, 100);
		this._pnlData.TabIndex = 0;
		this._nudOtherYear.ForeColor = System.Drawing.Color.Black;
		this._nudOtherYear.Location = new System.Drawing.Point(92, 13);
		this._nudOtherYear.Maximum = new decimal(new int[4] { 2050, 0, 0, 0 });
		this._nudOtherYear.Minimum = new decimal(new int[4] { 2016, 0, 0, 0 });
		this._nudOtherYear.Name = "nudOtherYear";
		this._nudOtherYear.Size = new System.Drawing.Size(61, 20);
		this._nudOtherYear.TabIndex = 0;
		this._nudOtherYear.Value = new decimal(new int[4] { 2050, 0, 0, 0 });
		this._nudOtherMonth.ForeColor = System.Drawing.Color.Black;
		this._nudOtherMonth.Location = new System.Drawing.Point(248, 13);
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
		this._grpType.Controls.Add(this._optFileRobinsons);
		this._grpType.Controls.Add(this._optFileMetrobank);
		this._grpType.Controls.Add(this._optFileSecurity);
		this._grpType.Controls.Add(this._optFileeGov);
		this._grpType.Controls.Add(this._optPaper);
		this._grpType.Controls.Add(this._optFilePagibig);
		this._grpType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpType.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpType.Location = new System.Drawing.Point(14, 8);
		this._grpType.Name = "grpType";
		this._grpType.Size = new System.Drawing.Size(430, 84);
		this._grpType.TabIndex = 0;
		this._grpType.TabStop = false;
		this._grpType.Text = "Type";
		this._optFileMetrobank.AutoSize = true;
		this._optFileMetrobank.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optFileMetrobank.ForeColor = System.Drawing.Color.Black;
		this._optFileMetrobank.Location = new System.Drawing.Point(135, 47);
		this._optFileMetrobank.Name = "optFileMetrobank";
		this._optFileMetrobank.Size = new System.Drawing.Size(143, 19);
		this._optFileMetrobank.TabIndex = 3;
		this._optFileMetrobank.Text = "File (&Metrobank MCL)";
		this._optFileMetrobank.UseVisualStyleBackColor = true;
		this._optFileSecurity.AutoSize = true;
		this._optFileSecurity.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optFileSecurity.ForeColor = System.Drawing.Color.Black;
		this._optFileSecurity.Location = new System.Drawing.Point(289, 22);
		this._optFileSecurity.Name = "optFileSecurity";
		this._optFileSecurity.Size = new System.Drawing.Size(126, 19);
		this._optFileSecurity.TabIndex = 4;
		this._optFileSecurity.Text = "File (&Security MCL)";
		this._optFileSecurity.UseVisualStyleBackColor = true;
		this._optFileeGov.AutoSize = true;
		this._optFileeGov.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optFileeGov.ForeColor = System.Drawing.Color.Black;
		this._optFileeGov.Location = new System.Drawing.Point(135, 22);
		this._optFileeGov.Name = "optFileeGov";
		this._optFileeGov.Size = new System.Drawing.Size(83, 19);
		this._optFileeGov.TabIndex = 2;
		this._optFileeGov.Text = "File (e&Gov)";
		this._optFileeGov.UseVisualStyleBackColor = true;
		this._optPaper.AutoSize = true;
		this._optPaper.Checked = true;
		this._optPaper.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optPaper.ForeColor = System.Drawing.Color.Black;
		this._optPaper.Location = new System.Drawing.Point(27, 22);
		this._optPaper.Name = "optPaper";
		this._optPaper.Size = new System.Drawing.Size(57, 19);
		this._optPaper.TabIndex = 0;
		this._optPaper.TabStop = true;
		this._optPaper.Text = "&Paper";
		this._optPaper.UseVisualStyleBackColor = true;
		this._optFilePagibig.AutoSize = true;
		this._optFilePagibig.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optFilePagibig.ForeColor = System.Drawing.Color.Black;
		this._optFilePagibig.Location = new System.Drawing.Point(27, 47);
		this._optFilePagibig.Name = "optFilePagibig";
		this._optFilePagibig.Size = new System.Drawing.Size(93, 19);
		this._optFilePagibig.TabIndex = 1;
		this._optFilePagibig.Text = "File (Pagi&big)";
		this._optFilePagibig.UseVisualStyleBackColor = true;
		this._btnSVPath.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnSVPath.FlatAppearance.BorderSize = 0;
		this._btnSVPath.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnSVPath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnSVPath.ForeColor = System.Drawing.Color.Black;
		this._btnSVPath.Location = new System.Drawing.Point(416, 98);
		this._btnSVPath.Name = "btnSVPath";
		this._btnSVPath.Size = new System.Drawing.Size(30, 23);
		this._btnSVPath.TabIndex = 2;
		this._btnSVPath.Text = "...";
		this._btnSVPath.UseVisualStyleBackColor = false;
		this._lblFilePath.AutoSize = true;
		this._lblFilePath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFilePath.ForeColor = System.Drawing.Color.Gray;
		this._lblFilePath.Location = new System.Drawing.Point(13, 102);
		this._lblFilePath.Name = "lblFilePath";
		this._lblFilePath.Size = new System.Drawing.Size(54, 15);
		this._lblFilePath.TabIndex = 105;
		this._lblFilePath.Text = "File Path";
		this._txtFilePath.BackColor = System.Drawing.Color.White;
		this._txtFilePath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtFilePath.ForeColor = System.Drawing.Color.Black;
		this._txtFilePath.Location = new System.Drawing.Point(71, 98);
		this._txtFilePath.MaxLength = 500;
		this._txtFilePath.Name = "txtFilePath";
		this._txtFilePath.ReadOnly = true;
		this._txtFilePath.Size = new System.Drawing.Size(339, 23);
		this._txtFilePath.TabIndex = 1;
		this._Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._Panel1.Controls.Add(this._lblFilePath);
		this._Panel1.Controls.Add(this._grpType);
		this._Panel1.Controls.Add(this._txtFilePath);
		this._Panel1.Controls.Add(this._btnSVPath);
		this._Panel1.Location = new System.Drawing.Point(11, 168);
		this._Panel1.Name = "Panel1";
		this._Panel1.Size = new System.Drawing.Size(460, 139);
		this._Panel1.TabIndex = 1;
		this._sdlgFile.Filter = "All Files (*.*)|*.*";
		this._pnlProgressBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlProgressBar.Controls.Add(this._prbProgress);
		this._pnlProgressBar.Location = new System.Drawing.Point(92, 150);
		this._pnlProgressBar.Name = "pnlProgressBar";
		this._pnlProgressBar.Size = new System.Drawing.Size(301, 50);
		this._pnlProgressBar.TabIndex = 114;
		this._pnlProgressBar.Visible = false;
		this._prbProgress.Location = new System.Drawing.Point(14, 13);
		this._prbProgress.Name = "prbProgress";
		this._prbProgress.Size = new System.Drawing.Size(271, 23);
		this._prbProgress.TabIndex = 79;
		this._optFileRobinsons.AutoSize = true;
		this._optFileRobinsons.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optFileRobinsons.ForeColor = System.Drawing.Color.Black;
		this._optFileRobinsons.Location = new System.Drawing.Point(289, 47);
		this._optFileRobinsons.Name = "optFileRobinsons";
		this._optFileRobinsons.Size = new System.Drawing.Size(137, 19);
		this._optFileRobinsons.TabIndex = 5;
		this._optFileRobinsons.Text = "File (&Robinsons MCL)";
		this._optFileRobinsons.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(485, 350);
		base.Controls.Add(this._pnlProgressBar);
		base.Controls.Add(this._Panel1);
		base.Controls.Add(this._pnlData);
		base.Name = "frmRPPagibig";
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this._Panel1, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this._pnlProgressBar, 0);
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

	private void PagibigFill(double dblCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[2];
		myPagibigDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS ref_code, '' AS tin, '' AS pagibig_no, '' AS eGov_no, '' AS last_name, '' AS first_name, '' AS middle_name, '' AS suffix, '01/01/0001' AS birthdate, '' AS period, 0.0 AS ee, 0.0 AS er, '' AS remark, '' AS employee_freeze FROM Payroll WHERE ref_code = 0", selectConnection);
		myPagibigDAGrid.Fill(myPagibigDSGrid, "RPPagibig");
		array[0] = myPagibigDSGrid.Tables[0].Columns["employee_code"];
		array[1] = myPagibigDSGrid.Tables[0].Columns["ref_code"];
		myPagibigDSGrid.Tables[0].PrimaryKey = array;
	}

	private void PagibigGridDelete()
	{
		myPagibigDSGrid.Clear();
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

	private void ComputePagibig(double dblRefCode, int intEmployeeCode, string strName, DateTime datBeginCoverage, DateTime datEndCoverage, string strTableMode, string strComputeMode)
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
		bool flag = false;
		bool flag2 = false;
		decimal num17 = 0m;
		decimal num18 = 0m;
		decimal num19 = 0m;
		DataTable dataTable = ((Operators.CompareString(strTableMode, "MONTH", TextCompare: false) != 0) ? myMonthDSGrid.Tables["RPPayrollAnnual"] : myMonthDSGrid.Tables["RPPayroll"]);
		DataRow[] array2 = dataTable.Select("ref_code = " + Conversions.ToString(dblRefCode) + " AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND payroll_type <> 'D'");
		foreach (DataRow dataRow in array2)
		{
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
					num13 = Conversions.ToDecimal(Operators.AddObject(num13, dataRow["amount"]));
					num14 = Conversions.ToDecimal(Operators.AddObject(num14, dataRow["mwe_amount"]));
				}
			}
			else if (Operators.ConditionalCompareObjectEqual(left, "PAE", TextCompare: false))
			{
				num15 = Conversions.ToDecimal(Operators.AddObject(num15, dataRow["cola"]));
				num16 = Conversions.ToDecimal(Operators.AddObject(num16, dataRow["mwe_cola"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left, "PAI", TextCompare: false))
			{
				num = Conversions.ToDecimal(Operators.AddObject(num, dataRow["amount"]));
				num2 = Conversions.ToDecimal(Operators.AddObject(num2, dataRow["mwe_amount"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left, "PAO", TextCompare: false))
			{
				num13 = Conversions.ToDecimal(Operators.AddObject(num13, dataRow["amount"]));
				num14 = Conversions.ToDecimal(Operators.AddObject(num14, dataRow["mwe_amount"]));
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
				num13 = Conversions.ToDecimal(Operators.AddObject(num13, dataRow["amount"]));
				num14 = Conversions.ToDecimal(Operators.AddObject(num14, dataRow["mwe_amount"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left, "B", TextCompare: false))
			{
				num7 = Conversions.ToDecimal(Operators.AddObject(num7, dataRow["amount"]));
				num8 = Conversions.ToDecimal(Operators.AddObject(num8, dataRow["mwe_amount"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left, "I", TextCompare: false))
			{
				num9 = Conversions.ToDecimal(Operators.AddObject(num9, dataRow["amount"]));
				num10 = Conversions.ToDecimal(Operators.AddObject(num10, dataRow["mwe_amount"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left, "F", TextCompare: false))
			{
				num11 = Conversions.ToDecimal(Operators.AddObject(num11, dataRow["amount"]));
				num12 = Conversions.ToDecimal(Operators.AddObject(num12, dataRow["mwe_amount"]));
			}
		}
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT compute_pagibig, employer_pay FROM Payroll WHERE ref_code = " + Conversions.ToString(dblRefCode) + " AND employee_code = " + Conversions.ToString(intEmployeeCode);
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
					num17 = Conversions.ToDecimal(sqlDataReader.GetValue(2));
				}
				else if (Operators.ConditionalCompareObjectEqual(value3, "D", TextCompare: false))
				{
					num17 = Conversions.ToDecimal(Operators.DivideObject(Operators.MultiplyObject(sqlDataReader.GetValue(2), sqlDataReader.GetValue(1)), 12));
				}
			}
			sqlDataReader.Close();
		}
		if (flag | flag2)
		{
			sqlCommand.CommandText = "SELECT TOP 1 percent_er, percent_ee, max_share, first_max, first_percent_er, first_percent_ee, second_max, max_share_ee FROM Table_Pagibig WHERE [date] <='" + Conversions.ToString(datEndCoverage) + "' ORDER BY [date] DESC";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				if (flag)
				{
					num18 = ((!Operators.ConditionalCompareObjectLess(decimal.Add(decimal.Add(decimal.Add(num, num2), num15), num16), sqlDataReader.GetValue(3), TextCompare: false)) ? Conversions.ToDecimal(Operators.MultiplyObject(decimal.Add(decimal.Add(decimal.Add(num, num2), num15), num16), Operators.DivideObject(sqlDataReader.GetValue(1), 100))) : Conversions.ToDecimal(Operators.MultiplyObject(decimal.Add(decimal.Add(decimal.Add(num, num2), num15), num16), Operators.DivideObject(sqlDataReader.GetValue(5), 100))));
				}
				else
				{
					num18 = ((!Operators.ConditionalCompareObjectLess(num17, sqlDataReader.GetValue(3), TextCompare: false)) ? Conversions.ToDecimal(Operators.MultiplyObject(num17, Operators.DivideObject(sqlDataReader.GetValue(1), 100))) : Conversions.ToDecimal(Operators.MultiplyObject(num17, Operators.DivideObject(sqlDataReader.GetValue(5), 100))));
				}
				if (Operators.ConditionalCompareObjectGreater(num18, sqlDataReader.GetValue(7), TextCompare: false))
				{
					num18 = Conversions.ToDecimal(sqlDataReader.GetValue(7));
				}
				if (flag)
				{
					num19 = ((!Operators.ConditionalCompareObjectLess(decimal.Add(decimal.Add(decimal.Add(num, num2), num15), num16), sqlDataReader.GetValue(3), TextCompare: false)) ? Conversions.ToDecimal(Operators.MultiplyObject(decimal.Add(decimal.Add(decimal.Add(num, num2), num15), num16), Operators.DivideObject(sqlDataReader.GetValue(0), 100))) : Conversions.ToDecimal(Operators.MultiplyObject(decimal.Add(decimal.Add(decimal.Add(num, num2), num15), num16), Operators.DivideObject(sqlDataReader.GetValue(4), 100))));
				}
				else
				{
					num19 = ((!Operators.ConditionalCompareObjectLess(num17, sqlDataReader.GetValue(3), TextCompare: false)) ? Conversions.ToDecimal(Operators.MultiplyObject(num17, Operators.DivideObject(sqlDataReader.GetValue(0), 100))) : Conversions.ToDecimal(Operators.MultiplyObject(num17, Operators.DivideObject(sqlDataReader.GetValue(4), 100))));
				}
				if (Operators.ConditionalCompareObjectGreater(num19, sqlDataReader.GetValue(2), TextCompare: false))
				{
					num19 = Conversions.ToDecimal(sqlDataReader.GetValue(2));
				}
			}
			sqlDataReader.Close();
			num18 = Conversions.ToDecimal(Strings.Format(num18, "#,###.00"));
			num19 = Conversions.ToDecimal(Strings.Format(num19, "#,###.00"));
			decimal num20 = 0m;
			decimal num21 = 0m;
			sqlCommand.CommandText = "SELECT TOP 1 max_share_ee, max_share FROM Table_Pagibig WHERE [date] <='" + Conversions.ToString(datEndCoverage) + "' ORDER BY [date] DESC";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				num20 = Conversions.ToDecimal(sqlDataReader.GetValue(0));
				num21 = Conversions.ToDecimal(sqlDataReader.GetValue(1));
			}
			sqlDataReader.Close();
			sqlCommand.CommandText = "SELECT Table_Pagibig.[date], bracket, from_range, to_range, employer, employee FROM Table_Pagibig INNER JOIN Table_Pagibig_Detail ON Table_Pagibig.code = Table_Pagibig_Detail.ref_code WHERE (from_range <= " + Conversions.ToString(decimal.Add(num, num2)) + " AND to_range >= " + Conversions.ToString(decimal.Add(num, num2)) + ") AND Table_Pagibig.[date] <='" + Conversions.ToString(datEndCoverage) + "' ORDER BY Table_Pagibig.[date] DESC";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				if (!sqlDataReader.IsDBNull(0))
				{
					Conversions.ToInteger(sqlDataReader.GetValue(1));
					num18 = ((!flag) ? Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num17) * (sqlDataReader.GetSqlMoney(5).ToDouble() / 100.0), "#.00")) : Conversions.ToDecimal(Strings.Format(Convert.ToDouble(decimal.Add(num, num2)) * (sqlDataReader.GetSqlMoney(5).ToDouble() / 100.0), "#.00")));
					if (decimal.Compare(num18, num20) > 0)
					{
						num18 = num20;
					}
					num19 = ((!flag) ? Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num17) * (sqlDataReader.GetSqlMoney(4).ToDouble() / 100.0), "#.00")) : Conversions.ToDecimal(Strings.Format(Convert.ToDouble(decimal.Add(num, num2)) * (sqlDataReader.GetSqlMoney(4).ToDouble() / 100.0), "#.00")));
					if (decimal.Compare(num19, num21) > 0)
					{
						num19 = num21;
					}
				}
				else
				{
					num18 = 0m;
					num19 = 0m;
				}
			}
			else
			{
				num18 = 0m;
				num19 = 0m;
			}
			sqlDataReader.Close();
			num18 = Conversions.ToDecimal(Strings.Format(num18, "#,###.00"));
			num19 = Conversions.ToDecimal(Strings.Format(num19, "#,###.00"));
		}
		sqlConnection.Close();
		if (Operators.CompareString(modFunctions.GetEmployeeTaxStatus(intEmployeeCode, datEndCoverage), "Zero Exemption", TextCompare: false) != 0)
		{
			dataTable = myPagibigDSGrid.Tables["RPPagibig"];
			array[0] = intEmployeeCode;
			array[1] = dblRefCode;
			DataRow dataRow = dataTable.Rows.Find(array);
			if (dataRow == null)
			{
				dataRow = dataTable.NewRow();
				dataRow["employee_code"] = intEmployeeCode;
				dataRow["ref_code"] = dblRefCode;
				dataRow["tin"] = strRPTIN;
				dataRow["pagibig_no"] = strRPPagibigIDNo;
				dataRow["eGov_no"] = "";
				dataRow["last_name"] = strRPLastName;
				dataRow["first_name"] = strRPFirtName;
				dataRow["middle_name"] = strRPMiddleName;
				dataRow["suffix"] = strRPSuffix;
				dataRow["birthdate"] = Strings.Format(datRPBirthdate, "MM/dd/yyyy");
				dataRow["period"] = Strings.Format(nudOtherYear.Value, "0000") + Strings.Format(nudOtherMonth.Value, "00");
				dataRow["ee"] = num18;
				dataRow["er"] = num19;
				dataRow["remark"] = "";
				dataRow["employee_freeze"] = modFunctions.GetEmployeeStatusFreeze(intEmployeeCode);
				dataTable.Rows.Add(dataRow);
			}
			else
			{
				modMessages.ItemInError();
			}
		}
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
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		decimal num = 0m;
		decimal num2 = 0m;
		string text8 = "";
		string text9 = "";
		string text10 = "";
		string text11 = "";
		string text12 = "";
		string text13 = "";
		string text14 = "";
		string text15 = "";
		int num3 = 0;
		int num4 = 0;
		bool flag = true;
		txtFilePath.Text = Strings.Replace(txtFilePath.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		if (optFilePagibig.Checked | optFileeGov.Checked | optFileMetrobank.Checked | optFileSecurity.Checked)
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
		PagibigGridDelete();
		PagibigFill(0.0);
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
					strRPLastName = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2)));
					strRPFirtName = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3)));
					strRPMiddleName = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4)));
					strRPSuffix = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5)));
					datRPBirthdate = Conversions.ToDate(sqlDataReader.GetValue(16));
					strRPTIN = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(6)));
					strRPPagibigIDNo = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(9)));
					ComputePayroll(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datBeginSelection, datEndSelection, "MONTH");
					ComputeIncludeBasicSalary(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datBeginSelection, datEndSelection, "MONTH");
					if (Operators.CompareString(strTripFeatureON, "Y", TextCompare: false) == 0)
					{
						ComputeTrip(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datBeginSelection, datEndSelection, "MONTH");
					}
					ComputePagibig(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datBeginSelection, datEndSelection, "MONTH", "MONTH");
					prbProgress.Value += 1;
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			pnlProgressBar.Visible = false;
			if (optFilePagibig.Checked | optFileeGov.Checked | optFileMetrobank.Checked | optFileSecurity.Checked | optFileRobinsons.Checked)
			{
				sqlConnection.Open();
				sqlCommand.CommandText = "SELECT business_name, Province.name, City.name, street, pagibig FROM Company_Profile INNER JOIN Province ON Company_Profile.province = Province.code INNER JOIN City ON Company_Profile.city = City.code";
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					text2 = Conversions.ToString(sqlDataReader.GetValue(0));
					text = Conversions.ToString(sqlDataReader.GetValue(4));
					text3 = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1))));
				}
				sqlDataReader.Close();
				sqlConnection.Close();
			}
			if (optFileMetrobank.Checked | optFileSecurity.Checked | optFileRobinsons.Checked)
			{
				sqlConnection.Open();
				sqlCommand.CommandText = "SELECT sb_employer_id, sb_branch_code, sb_header_code, sb_detail_code FROM Company_Pagibig";
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					text12 = Conversions.ToString(sqlDataReader.GetValue(0));
					text13 = Conversions.ToString(sqlDataReader.GetValue(1));
					text14 = Conversions.ToString(sqlDataReader.GetValue(2));
					text15 = Conversions.ToString(sqlDataReader.GetValue(3));
				}
				sqlDataReader.Close();
				sqlConnection.Close();
			}
			if (optFilePagibig.Checked)
			{
				string[] array = new string[12]
				{
					"", "A", "B", "C", "D", "E", "F", "G", "H", "I",
					"J", "K"
				};
				string[] array2 = new string[12]
				{
					"", "Pag-IBIG ID/RTN", "ACCOUNT NO", "MEMBERSHIP PROGRAM", "LAST NAME", "FIRST NAME", "NAME EXTENSION", "MIDDLE NAME", "PERCOV", "EE SHARE",
					"ER SHARE", "REMARKS"
				};
				object objectValue = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Excel.Application"));
				object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Workbooks", new object[0], null, null, null), null, "Add", new object[0], null, null, null));
				object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "Worksheets", new object[1] { 1 }, null, null, null));
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Columns", new object[1] { "A" }, null, null, null), null, "ColumnWidth", new object[1] { 14 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Columns", new object[1] { "B" }, null, null, null), null, "ColumnWidth", new object[1] { 12.6 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Columns", new object[1] { "C" }, null, null, null), null, "ColumnWidth", new object[1] { 13 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Columns", new object[1] { "D" }, null, null, null), null, "ColumnWidth", new object[1] { 16 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Columns", new object[1] { "E" }, null, null, null), null, "ColumnWidth", new object[1] { 16 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Columns", new object[1] { "F" }, null, null, null), null, "ColumnWidth", new object[1] { 10 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Columns", new object[1] { "G" }, null, null, null), null, "ColumnWidth", new object[1] { 16 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Columns", new object[1] { "H" }, null, null, null), null, "ColumnWidth", new object[1] { 7.3 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A:K" }, null, null, null), null, "Style", new object[0], null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 9 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A3:K3" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A4:K4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Rows", new object[1] { "4" }, null, null, null), null, "RowHeight", new object[1] { 24.75 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				int num5 = 1;
				do
				{
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num5] + "4" }, null, null, null), null, "Value", new object[1] { array2[num5] }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num5] + "4" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num5] + "4" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num5] + "4" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num5] + "4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num5] + "4" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 15 }, null, null, OptimisticSet: false, RValueBase: true);
					num5++;
				}
				while (num5 <= 11);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A1" }, null, null, null), null, "Value", new object[1] { "Employer ID" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A2" }, null, null, null), null, "Value", new object[1] { "Employer Name" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A3" }, null, null, null), null, "Value", new object[1] { "Address" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "B1" }, null, null, null), null, "Value", new object[1] { "'" + text }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "B2" }, null, null, null), null, "Value", new object[1] { text2 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "B3" }, null, null, null), null, "Value", new object[1] { text3 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "K1" }, null, null, null), null, "Value", new object[1] { "HQP-PFF-053" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "K1" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlRight }, null, null, OptimisticSet: false, RValueBase: true);
				num5 = 5;
				DataRow[] array3 = myPagibigDSGrid.Tables["RPPagibig"].Select("");
				DataRow[] array4 = array3;
				foreach (DataRow dataRow in array4)
				{
					text4 = Strings.Replace(Conversions.ToString(dataRow["pagibig_no"]), "-", "");
					text4 = text4.Replace(" ", "");
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { "'" + text4 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { "F1-Pag-IBIG 1" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[4] + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { dataRow["last_name"] }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[5] + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { dataRow["first_name"] }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[6] + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { dataRow["suffix"] }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[7] + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { dataRow["middle_name"] }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { dataRow["period"] }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(num5) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[9] + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { dataRow["ee"] }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[9] + Conversions.ToString(num5) }, null, null, null), null, "NumberFormat", new object[1] { "#,##0.00" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { dataRow["er"] }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(num5) }, null, null, null), null, "NumberFormat", new object[1] { "#,##0.00" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[11] + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { dataRow["remark"] }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num5) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					int num6 = 1;
					do
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num6] + Conversions.ToString(num5) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
						num6++;
					}
					while (num6 <= 11);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num5) + ":K" + Conversions.ToString(num5) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					num = decimal.Add(num, Conversions.ToDecimal(dataRow["ee"]));
					num2 = decimal.Add(num2, Conversions.ToDecimal(dataRow["er"]));
					num5++;
				}
				int num7 = 1;
				do
				{
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num7] + Conversions.ToString(num5) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeTop }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					num7++;
				}
				while (num7 <= 11);
				num5++;
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { "TOTAL REMITTANCE:" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "I" + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { num }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "J" + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { num2 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "I" + Conversions.ToString(num5) }, null, null, null), null, "NumberFormat", new object[1] { "#,##0.00" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "J" + Conversions.ToString(num5) }, null, null, null), null, "NumberFormat", new object[1] { "#,##0.00" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num5) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "I" + Conversions.ToString(num5) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "J" + Conversions.ToString(num5) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				object instance = objectValue2;
				ccTextBox ccTextBox2;
				object[] array5 = new object[1] { (ccTextBox2 = txtFilePath).Text };
				object[] array6 = array5;
				bool[] array7 = new bool[1] { true };
				bool[] array8 = array7;
				NewLateBinding.LateCall(instance, null, "SaveAs", array5, null, null, array7, IgnoreReturn: true);
				if (array8[0])
				{
					ccTextBox2.Text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array6[0]), typeof(string));
				}
				objectValue3 = null;
				objectValue2 = null;
				NewLateBinding.LateCall(objectValue, null, "Quit", new object[0], null, null, null, IgnoreReturn: true);
				objectValue = null;
				GC.Collect();
			}
			else if (optFileeGov.Checked)
			{
				string[] array9 = new string[10] { "", "A", "B", "C", "D", "E", "F", "G", "H", "I" };
				object objectValue4 = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Excel.Application"));
				object objectValue5 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Workbooks", new object[0], null, null, null), null, "Add", new object[0], null, null, null));
				object objectValue6 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue5, null, "Worksheets", new object[1] { 1 }, null, null, null));
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue6, null, "Range", new object[1] { "A1" }, null, null, null), null, "Value", new object[1] { "PAGIBIG_NO (Mandatory/consist of 12 digits)" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue6, null, "Range", new object[1] { "B1" }, null, null, null), null, "Value", new object[1] { "EMP ID @ CMPY (Mandatory/consist of 6 digits)" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue6, null, "Range", new object[1] { "C1" }, null, null, null), null, "Value", new object[1] { "LASTNAME" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue6, null, "Range", new object[1] { "D1" }, null, null, null), null, "Value", new object[1] { "FIRST_NAME" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue6, null, "Range", new object[1] { "E1" }, null, null, null), null, "Value", new object[1] { "MIDDLE_NAME" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue6, null, "Range", new object[1] { "F1" }, null, null, null), null, "Value", new object[1] { "EE_AMT" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue6, null, "Range", new object[1] { "G1" }, null, null, null), null, "Value", new object[1] { "ER_AMT" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue6, null, "Range", new object[1] { "H1" }, null, null, null), null, "Value", new object[1] { "TIN (Optional)" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue6, null, "Range", new object[1] { "I1" }, null, null, null), null, "Value", new object[1] { "BIRTHDATE (MM/DD/YYYY)" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue6, null, "Columns", new object[1] { "A" }, null, null, null), null, "ColumnWidth", new object[1] { 20 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue6, null, "Columns", new object[1] { "B" }, null, null, null), null, "ColumnWidth", new object[1] { 20 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue6, null, "Columns", new object[1] { "C" }, null, null, null), null, "ColumnWidth", new object[1] { 13 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue6, null, "Columns", new object[1] { "D" }, null, null, null), null, "ColumnWidth", new object[1] { 16 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue6, null, "Columns", new object[1] { "E" }, null, null, null), null, "ColumnWidth", new object[1] { 16 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue6, null, "Columns", new object[1] { "F" }, null, null, null), null, "ColumnWidth", new object[1] { 10 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue6, null, "Columns", new object[1] { "G" }, null, null, null), null, "ColumnWidth", new object[1] { 10 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue6, null, "Columns", new object[1] { "H" }, null, null, null), null, "ColumnWidth", new object[1] { 16 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue6, null, "Columns", new object[1] { "I" }, null, null, null), null, "ColumnWidth", new object[1] { 24 }, null, null, OptimisticSet: false, RValueBase: true);
				int num5 = 2;
				DataRow[] array3 = myPagibigDSGrid.Tables["RPPagibig"].Select("");
				DataRow[] array10 = array3;
				foreach (DataRow dataRow in array10)
				{
					text4 = Strings.Replace(Conversions.ToString(dataRow["pagibig_no"]), "-", "");
					text4 = text4.Replace(" ", "");
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue6, null, "Range", new object[1] { array9[1] + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { "'" + text4 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue6, null, "Range", new object[1] { array9[2] + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { dataRow["employee_code"] }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue6, null, "Range", new object[1] { array9[3] + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { dataRow["last_name"] }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue6, null, "Range", new object[1] { array9[4] + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { dataRow["first_name"] }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue6, null, "Range", new object[1] { array9[5] + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { dataRow["middle_name"] }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue6, null, "Range", new object[1] { array9[6] + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { dataRow["ee"] }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue6, null, "Range", new object[1] { array9[7] + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { dataRow["er"] }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue6, null, "Range", new object[1] { array9[8] + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { Strings.Replace(Conversions.ToString(dataRow["tin"]), "-", "") }, null, null, OptimisticSet: false, RValueBase: true);
					num5++;
				}
				num5++;
				object instance2 = objectValue5;
				ccTextBox ccTextBox2;
				object[] array11 = new object[1] { (ccTextBox2 = txtFilePath).Text };
				object[] array6 = array11;
				bool[] array12 = new bool[1] { true };
				bool[] array8 = array12;
				NewLateBinding.LateCall(instance2, null, "SaveAs", array11, null, null, array12, IgnoreReturn: true);
				if (array8[0])
				{
					ccTextBox2.Text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array6[0]), typeof(string));
				}
				objectValue6 = null;
				objectValue5 = null;
				NewLateBinding.LateCall(objectValue4, null, "Quit", new object[0], null, null, null, IgnoreReturn: true);
				objectValue4 = null;
				GC.Collect();
			}
			else if (optFileMetrobank.Checked)
			{
				FileStream stream = new FileStream(txtFilePath.Text, FileMode.Create);
				StreamWriter streamWriter = new StreamWriter(stream, Encoding.ASCII);
				DataRow[] array3 = myPagibigDSGrid.Tables["RPPagibig"].Select("", "last_name, first_name, middle_name ASC");
				num4 = array3.Length;
				for (int num5 = text2.Length; num5 <= 99; num5++)
				{
					text2 += " ";
				}
				for (int num5 = text3.Length; num5 <= 121; num5++)
				{
					text3 += " ";
				}
				text2 = text2.Substring(0, 100);
				text3 = text3.Substring(0, 122);
				streamWriter.WriteLine(text14 + text13 + Strings.Format(nudOtherYear.Value, "0000") + Strings.Format(nudOtherMonth.Value, "00") + text12 + "PMC" + Strings.UCase(text2) + Strings.UCase(text3));
				DataRow[] array13 = array3;
				foreach (DataRow dataRow in array13)
				{
					num3++;
					text4 = Strings.Replace(Conversions.ToString(dataRow["pagibig_no"]), "-", "");
					text4 = text4.Replace(" ", "");
					for (int num5 = text4.Length; num5 <= 26; num5++)
					{
						text4 += " ";
					}
					text6 = Conversions.ToString(dataRow["first_name"]);
					text6 = Strings.Replace(text6, "-", "");
					text6 = Strings.Replace(text6, ".", "");
					text6 = Strings.Replace(text6, "Ñ", "N");
					text6 = Strings.Replace(text6, "ñ", "n");
					for (int num5 = text6.Length; num5 <= 29; num5++)
					{
						text6 = Strings.UCase(text6) + " ";
					}
					text7 = Conversions.ToString(dataRow["middle_name"]);
					text7 = Strings.Replace(text7, "-", "");
					text7 = Strings.Replace(text7, ".", "");
					text7 = Strings.Replace(text7, "Ñ", "N");
					text7 = Strings.Replace(text7, "ñ", "n");
					if (text7 != null)
					{
						for (int num5 = text7.Length; num5 <= 29; num5++)
						{
							text7 = Strings.UCase(text7) + " ";
						}
					}
					else
					{
						text7 = "                              ";
					}
					text5 = Conversions.ToString(dataRow["last_name"]);
					text5 = Strings.Replace(text5, "-", "");
					text5 = Strings.Replace(text5, ".", "");
					text5 = Strings.Replace(text5, "Ñ", "N");
					text5 = Strings.Replace(text5, "ñ", "n");
					for (int num5 = text5.Length; num5 <= 29; num5++)
					{
						text5 = Strings.UCase(text5) + " ";
					}
					num = Conversions.ToDecimal(dataRow["ee"]);
					num2 = Conversions.ToDecimal(dataRow["er"]);
					if (decimal.Compare(num, 0m) != 0)
					{
						text8 = Strings.Format(num, "#########0.00");
						for (int num5 = text8.Length; num5 <= 12; num5++)
						{
							text8 = "0" + text8;
						}
						text9 = Strings.Format(num2, "#########0.00");
						for (int num5 = text9.Length; num5 <= 12; num5++)
						{
							text9 = "0" + text9;
						}
						text10 = "000000000000000";
						text11 = Strings.Format(Conversions.ToDate(dataRow["birthdate"]), "yyyyMMdd");
						if (num3 != num4)
						{
							streamWriter.WriteLine(text15 + text4 + text5 + text6 + text7 + text8 + text9 + text10 + text11);
						}
						else
						{
							streamWriter.Write(text15 + text4 + text5 + text6 + text7 + text8 + text9 + text10 + text11);
						}
					}
				}
				streamWriter.Close();
			}
			else if (optFileSecurity.Checked)
			{
				FileStream stream = new FileStream(txtFilePath.Text, FileMode.Create);
				StreamWriter streamWriter = new StreamWriter(stream, Encoding.ASCII);
				DataRow[] array3 = myPagibigDSGrid.Tables["RPPagibig"].Select("");
				num4 = array3.Length;
				for (int num5 = text2.Length; num5 <= 99; num5++)
				{
					text2 += " ";
				}
				for (int num5 = text3.Length; num5 <= 121; num5++)
				{
					text3 += " ";
				}
				text2 = text2.Substring(0, 100);
				text3 = text3.Substring(0, 122);
				streamWriter.WriteLine(text14 + text13 + Strings.Format(nudOtherYear.Value, "0000") + Strings.Format(nudOtherMonth.Value, "00") + text12 + "PMC" + text2 + text3);
				DataRow[] array14 = array3;
				foreach (DataRow dataRow in array14)
				{
					num3++;
					text4 = Strings.Replace(Conversions.ToString(dataRow["pagibig_no"]), "-", "");
					text4 = text4.Replace(" ", "");
					for (int num5 = text4.Length; num5 <= 26; num5++)
					{
						text4 += " ";
					}
					text6 = Conversions.ToString(dataRow["first_name"]);
					text6 = Strings.Replace(text6, "-", "");
					text6 = Strings.Replace(text6, ".", "");
					text6 = Strings.Replace(text6, "Ñ", "N");
					text6 = Strings.Replace(text6, "ñ", "n");
					for (int num5 = text6.Length; num5 <= 29; num5++)
					{
						text6 += " ";
					}
					text7 = Conversions.ToString(dataRow["middle_name"]);
					text7 = Strings.Replace(text7, "-", "");
					text7 = Strings.Replace(text7, ".", "");
					text7 = Strings.Replace(text7, "Ñ", "N");
					text7 = Strings.Replace(text7, "ñ", "n");
					if (text7 != null)
					{
						for (int num5 = text7.Length; num5 <= 29; num5++)
						{
							text7 = Strings.UCase(text7) + " ";
						}
					}
					else
					{
						text7 = "                              ";
					}
					text5 = Conversions.ToString(dataRow["last_name"]);
					text5 = Strings.Replace(text5, "-", "");
					text5 = Strings.Replace(text5, ".", "");
					text5 = Strings.Replace(text5, "Ñ", "N");
					text5 = Strings.Replace(text5, "ñ", "n");
					for (int num5 = text5.Length; num5 <= 29; num5++)
					{
						text5 += " ";
					}
					num = Conversions.ToDecimal(dataRow["ee"]);
					num2 = Conversions.ToDecimal(dataRow["er"]);
					if (decimal.Compare(num, 0m) != 0)
					{
						text8 = Strings.Format(num, "#########0.00");
						for (int num5 = text8.Length; num5 <= 12; num5++)
						{
							text8 = " " + text8;
						}
						text9 = Strings.Format(num2, "#########0.00");
						for (int num5 = text9.Length; num5 <= 12; num5++)
						{
							text9 = " " + text9;
						}
						text10 = Strings.Replace(Conversions.ToString(dataRow["tin"]), "-", "");
						text10 = text10.Replace(" ", "");
						if (text10.Length == 9)
						{
							text10 += "000";
						}
						for (int num5 = text10.Length; num5 <= 14; num5++)
						{
							text10 += " ";
						}
						text11 = Strings.Format(Conversions.ToDate(dataRow["birthdate"]), "yyyyMMdd");
						if (num3 != num4)
						{
							streamWriter.WriteLine(text15 + text4 + text5 + text6 + text7 + text8 + text9 + text10 + text11);
						}
						else
						{
							streamWriter.Write(text15 + text4 + text5 + text6 + text7 + text8 + text9 + text10 + text11);
						}
					}
				}
				streamWriter.Close();
			}
			else if (optFileRobinsons.Checked)
			{
				FileStream stream = new FileStream(txtFilePath.Text, FileMode.Create);
				StreamWriter streamWriter = new StreamWriter(stream, Encoding.ASCII);
				DataRow[] array3 = myPagibigDSGrid.Tables["RPPagibig"].Select("", "last_name, first_name, middle_name ASC");
				num4 = array3.Length;
				for (int num5 = text2.Length; num5 <= 99; num5++)
				{
					text2 += " ";
				}
				for (int num5 = text3.Length; num5 <= 121; num5++)
				{
					text3 += " ";
				}
				text2 = text2.Substring(0, 100);
				text3 = text3.Substring(0, 122);
				streamWriter.WriteLine(text14 + text13 + Strings.Format(nudOtherYear.Value, "0000") + Strings.Format(nudOtherMonth.Value, "00") + text12 + "PMC" + text2 + text3);
				DataRow[] array15 = array3;
				foreach (DataRow dataRow in array15)
				{
					num3++;
					text4 = Strings.Replace(Conversions.ToString(dataRow["pagibig_no"]), "-", "");
					text4 = text4.Replace(" ", "");
					for (int num5 = text4.Length; num5 <= 26; num5++)
					{
						text4 += " ";
					}
					text6 = Conversions.ToString(dataRow["first_name"]);
					text6 = Strings.Replace(text6, "-", "");
					text6 = Strings.Replace(text6, ".", "");
					text6 = Strings.Replace(text6, "Ñ", "N");
					text6 = Strings.Replace(text6, "ñ", "n");
					for (int num5 = text6.Length; num5 <= 29; num5++)
					{
						text6 += " ";
					}
					text7 = Conversions.ToString(dataRow["middle_name"]);
					text7 = Strings.Replace(text7, "-", "");
					text7 = Strings.Replace(text7, ".", "");
					text7 = Strings.Replace(text7, "Ñ", "N");
					text7 = Strings.Replace(text7, "ñ", "n");
					if (text7 != null)
					{
						for (int num5 = text7.Length; num5 <= 29; num5++)
						{
							text7 = Strings.UCase(text7) + " ";
						}
					}
					else
					{
						text7 = "                              ";
					}
					text5 = Conversions.ToString(dataRow["last_name"]);
					text5 = Strings.Replace(text5, "-", "");
					text5 = Strings.Replace(text5, ".", "");
					text5 = Strings.Replace(text5, "Ñ", "N");
					text5 = Strings.Replace(text5, "ñ", "n");
					for (int num5 = text5.Length; num5 <= 29; num5++)
					{
						text5 += " ";
					}
					num = Conversions.ToDecimal(dataRow["ee"]);
					num2 = Conversions.ToDecimal(dataRow["er"]);
					if (decimal.Compare(num, 0m) != 0)
					{
						text8 = Strings.Format(num, "#########0.00");
						for (int num5 = text8.Length; num5 <= 12; num5++)
						{
							text8 = " " + text8;
						}
						text9 = Strings.Format(num2, "#########0.00");
						for (int num5 = text9.Length; num5 <= 12; num5++)
						{
							text9 = " " + text9;
						}
						text10 = Strings.Replace(Conversions.ToString(dataRow["tin"]), "-", "");
						text10 = text10.Replace(" ", "");
						text11 = Strings.Format(Conversions.ToDate(dataRow["birthdate"]), "yyyyMMdd");
						if (num3 != num4)
						{
							streamWriter.WriteLine(text15 + text4 + text5 + text6 + text7 + text8 + text9 + text10);
						}
						else
						{
							streamWriter.Write(text15 + text4 + text5 + text6 + text7 + text8 + text9 + text10);
						}
					}
				}
				streamWriter.Close();
			}
			if (flag)
			{
				if (optFilePagibig.Checked | optFileeGov.Checked | optFileMetrobank.Checked | optFileSecurity.Checked | optFileRobinsons.Checked)
				{
					modMessages.DoneFileInfo();
					nudOtherYear.Focus();
				}
				else
				{
					frmRPViewerReport2.strReportForm = "frmRPPagibig";
					frmRPViewerReport2.strReportTable = "RPPagibig";
					frmRPViewerReport2.myPublicDS = myPagibigDSGrid;
					frmRPViewerReport2.strFormType = "REPORT";
					frmRPViewerReport2.Show();
					frmRPViewerReport2.ProcessReport();
				}
				Enabled = true;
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
		if (optFileMetrobank.Checked)
		{
			sdlgFile.FileName = "PAGIBIG_MC001.MCL";
		}
		else if (optFileSecurity.Checked)
		{
			sdlgFile.FileName = "PAGIBIG_" + Strings.Format(DateAndTime.Now, "MMddyy") + "MC.txt";
		}
		else if (optFileRobinsons.Checked)
		{
			sdlgFile.FileName = Conversions.ToString(nudOtherYear.Value) + Strings.Format(nudOtherMonth.Value, "00") + "-PAGIBIG_MC.txt";
		}
		else
		{
			sdlgFile.FileName = "PAGIBIG" + Conversions.ToString(nudOtherYear.Value) + Conversions.ToString(nudOtherMonth.Value) + ".xls";
		}
		if (sdlgFile.ShowDialog() == DialogResult.OK)
		{
			new FileInfo(sdlgFile.FileName);
			txtFilePath.Text = sdlgFile.FileName;
		}
	}

	private void frmRPPagibig_Load(object sender, EventArgs e)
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
		PagibigFill(0.0);
		strTripFeatureON = modFunctions.GetCompanyFeatureTrip();
	}

	private void optHardCopy_CheckedChanged(object sender, EventArgs e)
	{
		if (optPaper.Checked)
		{
			btnSVPath.Enabled = false;
		}
	}

	private void optSoftCopyPagibig_CheckedChanged(object sender, EventArgs e)
	{
		if (optFilePagibig.Checked)
		{
			btnSVPath.Enabled = true;
		}
	}

	private void optSoftCopyeGov_CheckedChanged(object sender, EventArgs e)
	{
		if (optFileeGov.Checked)
		{
			btnSVPath.Enabled = true;
		}
	}

	private void optFileMetrobank_CheckedChanged(object sender, EventArgs e)
	{
		if (optFileMetrobank.Checked)
		{
			btnSVPath.Enabled = true;
		}
	}

	private void optFileSecurity_CheckedChanged(object sender, EventArgs e)
	{
		if (optFileSecurity.Checked)
		{
			btnSVPath.Enabled = true;
		}
	}

	private void optFileRobinsons_CheckedChanged(object sender, EventArgs e)
	{
		if (optFileRobinsons.Checked)
		{
			btnSVPath.Enabled = true;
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
