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
public class frmRPPagibigLoan : frmOK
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
	[AccessedThroughProperty("optFileeGov")]
	private RadioButton _optFileeGov;

	[CompilerGenerated]
	[AccessedThroughProperty("optPaper")]
	private RadioButton _optPaper;

	[CompilerGenerated]
	[AccessedThroughProperty("optFilePagibig")]
	private RadioButton _optFilePagibig;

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
	[AccessedThroughProperty("nudOtherYear")]
	private ccNumericUpDown _nudOtherYear;

	[CompilerGenerated]
	[AccessedThroughProperty("nudOtherMonth")]
	private ccNumericUpDown _nudOtherMonth;

	[CompilerGenerated]
	[AccessedThroughProperty("optFileMetrobank")]
	private RadioButton _optFileMetrobank;

	[CompilerGenerated]
	[AccessedThroughProperty("optFileSecurity")]
	private RadioButton _optFileSecurity;

	[CompilerGenerated]
	[AccessedThroughProperty("grpAccount")]
	private GroupBox _grpAccount;

	[CompilerGenerated]
	[AccessedThroughProperty("optRegularLoan")]
	private RadioButton _optRegularLoan;

	[CompilerGenerated]
	[AccessedThroughProperty("optCalamityLoan")]
	private RadioButton _optCalamityLoan;

	[CompilerGenerated]
	[AccessedThroughProperty("optSpecialLoan")]
	private RadioButton _optSpecialLoan;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNote")]
	private Label _lblNote;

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

	private int intPeriodWhatMonth;

	private string strLoanType;

	private string strLoanTypeFile;

	private DateTime datEmploymentStart;

	private DateTime datEmploymentEnd;

	private string strEmploymentBenefit;

	private int intSharePeriodMonth;

	private int intSharePeriodYear;

	private SqlDataAdapter myPagibigDAGrid;

	private DataSet myPagibigDSGrid;

	private SqlDataAdapter myMonthDAGrid;

	private DataSet myMonthDSGrid;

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
			EventHandler value2 = optFileeGov_CheckedChanged;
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
			EventHandler value2 = optPaper_CheckedChanged;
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
			EventHandler value2 = optFilePagibig_CheckedChanged;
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

	internal virtual GroupBox grpAccount
	{
		[CompilerGenerated]
		get
		{
			return _grpAccount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpAccount = value;
		}
	}

	internal virtual RadioButton optRegularLoan
	{
		[CompilerGenerated]
		get
		{
			return _optRegularLoan;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optRegularLoan = value;
		}
	}

	internal virtual RadioButton optCalamityLoan
	{
		[CompilerGenerated]
		get
		{
			return _optCalamityLoan;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optCalamityLoan = value;
		}
	}

	internal virtual RadioButton optSpecialLoan
	{
		[CompilerGenerated]
		get
		{
			return _optSpecialLoan;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optSpecialLoan = value;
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

	public frmRPPagibigLoan()
	{
		Load += frmRPPagibig_Load;
		intRPEmployeeCode = 0;
		strRPLastName = "";
		strRPFirtName = "";
		strRPMiddleName = "";
		strRPSuffix = "";
		strRPTIN = "";
		strRPPagibigIDNo = "";
		strLoanType = "";
		strLoanTypeFile = "";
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
		this._Panel1 = new System.Windows.Forms.Panel();
		this._lblFilePath = new System.Windows.Forms.Label();
		this._txtFilePath = new Payroll_App.ccTextBox();
		this._btnSVPath = new System.Windows.Forms.Button();
		this._grpType = new System.Windows.Forms.GroupBox();
		this._optFileMetrobank = new System.Windows.Forms.RadioButton();
		this._optFileSecurity = new System.Windows.Forms.RadioButton();
		this._optFileeGov = new System.Windows.Forms.RadioButton();
		this._optPaper = new System.Windows.Forms.RadioButton();
		this._optFilePagibig = new System.Windows.Forms.RadioButton();
		this._pnlData = new System.Windows.Forms.Panel();
		this._grpAccount = new System.Windows.Forms.GroupBox();
		this._optSpecialLoan = new System.Windows.Forms.RadioButton();
		this._optRegularLoan = new System.Windows.Forms.RadioButton();
		this._optCalamityLoan = new System.Windows.Forms.RadioButton();
		this._nudOtherYear = new Payroll_App.ccNumericUpDown();
		this._nudOtherMonth = new Payroll_App.ccNumericUpDown();
		this._lblDeMinimisBenefit = new System.Windows.Forms.Label();
		this._lblDateRangeData = new System.Windows.Forms.Label();
		this._lblPeriod = new System.Windows.Forms.Label();
		this._lblYear = new System.Windows.Forms.Label();
		this._sdlgFile = new System.Windows.Forms.SaveFileDialog();
		this._lblNote = new System.Windows.Forms.Label();
		this._optFileRobinsons = new System.Windows.Forms.RadioButton();
		this._Panel1.SuspendLayout();
		this._grpType.SuspendLayout();
		this._pnlData.SuspendLayout();
		this._grpAccount.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._nudOtherYear).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._nudOtherMonth).BeginInit();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(391, 313);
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
		this.btnTitle.Text = " REPORT - PAGIBIG LOAN";
		this._Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._Panel1.Controls.Add(this._lblFilePath);
		this._Panel1.Controls.Add(this._txtFilePath);
		this._Panel1.Controls.Add(this._btnSVPath);
		this._Panel1.Controls.Add(this._grpType);
		this._Panel1.Location = new System.Drawing.Point(11, 168);
		this._Panel1.Name = "Panel1";
		this._Panel1.Size = new System.Drawing.Size(460, 139);
		this._Panel1.TabIndex = 1;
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
		this._txtFilePath.MaxLength = 50;
		this._txtFilePath.Name = "txtFilePath";
		this._txtFilePath.ReadOnly = true;
		this._txtFilePath.Size = new System.Drawing.Size(339, 23);
		this._txtFilePath.TabIndex = 1;
		this._btnSVPath.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnSVPath.FlatAppearance.BorderSize = 0;
		this._btnSVPath.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnSVPath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnSVPath.ForeColor = System.Drawing.Color.Black;
		this._btnSVPath.Location = new System.Drawing.Point(416, 97);
		this._btnSVPath.Name = "btnSVPath";
		this._btnSVPath.Size = new System.Drawing.Size(30, 23);
		this._btnSVPath.TabIndex = 2;
		this._btnSVPath.Text = "...";
		this._btnSVPath.UseVisualStyleBackColor = false;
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
		this._optFileeGov.Enabled = false;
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
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._grpAccount);
		this._pnlData.Controls.Add(this._nudOtherYear);
		this._pnlData.Controls.Add(this._nudOtherMonth);
		this._pnlData.Controls.Add(this._lblDeMinimisBenefit);
		this._pnlData.Controls.Add(this._lblDateRangeData);
		this._pnlData.Controls.Add(this._lblPeriod);
		this._pnlData.Controls.Add(this._lblYear);
		this._pnlData.Location = new System.Drawing.Point(19, 62);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(446, 100);
		this._pnlData.TabIndex = 0;
		this._grpAccount.Controls.Add(this._optSpecialLoan);
		this._grpAccount.Controls.Add(this._optRegularLoan);
		this._grpAccount.Controls.Add(this._optCalamityLoan);
		this._grpAccount.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpAccount.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpAccount.Location = new System.Drawing.Point(290, 3);
		this._grpAccount.Name = "grpAccount";
		this._grpAccount.Size = new System.Drawing.Size(138, 85);
		this._grpAccount.TabIndex = 2;
		this._grpAccount.TabStop = false;
		this._grpAccount.Text = "Loan Type";
		this._optSpecialLoan.AutoSize = true;
		this._optSpecialLoan.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optSpecialLoan.ForeColor = System.Drawing.Color.Black;
		this._optSpecialLoan.Location = new System.Drawing.Point(19, 58);
		this._optSpecialLoan.Name = "optSpecialLoan";
		this._optSpecialLoan.Size = new System.Drawing.Size(91, 19);
		this._optSpecialLoan.TabIndex = 2;
		this._optSpecialLoan.Text = "Special Loan";
		this._optSpecialLoan.UseVisualStyleBackColor = true;
		this._optRegularLoan.AutoSize = true;
		this._optRegularLoan.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optRegularLoan.ForeColor = System.Drawing.Color.Black;
		this._optRegularLoan.Location = new System.Drawing.Point(19, 40);
		this._optRegularLoan.Name = "optRegularLoan";
		this._optRegularLoan.Size = new System.Drawing.Size(95, 19);
		this._optRegularLoan.TabIndex = 1;
		this._optRegularLoan.Text = "Regular Loan";
		this._optRegularLoan.UseVisualStyleBackColor = true;
		this._optCalamityLoan.AutoSize = true;
		this._optCalamityLoan.Checked = true;
		this._optCalamityLoan.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optCalamityLoan.ForeColor = System.Drawing.Color.Black;
		this._optCalamityLoan.Location = new System.Drawing.Point(19, 22);
		this._optCalamityLoan.Name = "optCalamityLoan";
		this._optCalamityLoan.Size = new System.Drawing.Size(101, 19);
		this._optCalamityLoan.TabIndex = 0;
		this._optCalamityLoan.TabStop = true;
		this._optCalamityLoan.Text = "Calamity Loan";
		this._optCalamityLoan.UseVisualStyleBackColor = true;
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
		this._sdlgFile.Filter = "All Files (*.*)|*.*";
		this._lblNote.AutoSize = true;
		this._lblNote.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNote.ForeColor = System.Drawing.Color.Firebrick;
		this._lblNote.Location = new System.Drawing.Point(12, 313);
		this._lblNote.Name = "lblNote";
		this._lblNote.Size = new System.Drawing.Size(253, 13);
		this._lblNote.TabIndex = 115;
		this._lblNote.Text = "Note: For MCL File, it can be uploaded directly to eGov";
		this._optFileRobinsons.AutoSize = true;
		this._optFileRobinsons.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optFileRobinsons.ForeColor = System.Drawing.Color.Black;
		this._optFileRobinsons.Location = new System.Drawing.Point(289, 47);
		this._optFileRobinsons.Name = "optFileRobinsons";
		this._optFileRobinsons.Size = new System.Drawing.Size(137, 19);
		this._optFileRobinsons.TabIndex = 6;
		this._optFileRobinsons.Text = "File (&Robinsons MCL)";
		this._optFileRobinsons.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(485, 350);
		base.Controls.Add(this._lblNote);
		base.Controls.Add(this._pnlData);
		base.Controls.Add(this._Panel1);
		base.Name = "frmRPPagibigLoan";
		base.Controls.SetChildIndex(this._Panel1, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this._lblNote, 0);
		this._Panel1.ResumeLayout(false);
		this._Panel1.PerformLayout();
		this._grpType.ResumeLayout(false);
		this._grpType.PerformLayout();
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		this._grpAccount.ResumeLayout(false);
		this._grpAccount.PerformLayout();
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

	private void PagibigFill(double dblCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[3];
		myPagibigDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS ref_code, '' AS tin, '' AS pagibig_no, '' AS reference_no, '' AS eGov_no, '' AS last_name, '' AS first_name, '' AS middle_name, '' AS suffix, '01/01/0001' AS birthdate, '' AS loan_type, 0.0 AS amount FROM Payroll WHERE ref_code = 0", selectConnection);
		myPagibigDAGrid.Fill(myPagibigDSGrid, "RPPagibigLoan");
		array[0] = myPagibigDSGrid.Tables[0].Columns["employee_code"];
		array[1] = myPagibigDSGrid.Tables[0].Columns["ref_code"];
		array[2] = myPagibigDSGrid.Tables[0].Columns["reference_no"];
		myPagibigDSGrid.Tables[0].PrimaryKey = array;
	}

	private void PagibigGridDelete()
	{
		myPagibigDSGrid.Clear();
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

	private void ComputePagibigLoan(double dblRefCode, int intEmployeeCode, string strName, DateTime datBeginCoverage, DateTime datEndCoverage, string strTableMode, string strComputeMode)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[3];
		blnPass = true;
		DataTable dataTable = myPagibigDSGrid.Tables["RPPagibigLoan"];
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = " SELECT reference_no, Pagibig_Loan.type AS loan_type, SUM(amount) AS amount FROM Payroll_Loan INNER JOIN Pagibig_Loan ON Payroll_Loan.form_no = Pagibig_Loan.form_no WHERE Pagibig_Loan.type = '" + strLoanType + "' AND Payroll_Loan.loan_type = 'P' AND Payroll_Loan.ref_code = " + Conversions.ToString(dblRefCode) + " GROUP BY reference_no, Pagibig_Loan.type";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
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
					dataRow["tin"] = strRPTIN;
					dataRow["pagibig_no"] = Strings.Replace(strRPPagibigIDNo, "-", "");
					dataRow["reference_no"] = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0));
					dataRow["last_name"] = strRPLastName;
					dataRow["first_name"] = strRPFirtName;
					dataRow["middle_name"] = strRPMiddleName;
					dataRow["suffix"] = strRPSuffix;
					dataRow["birthdate"] = datRPBirthdate;
					dataRow["loan_type"] = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(1));
					dataRow["amount"] = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(2));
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
		if (optCalamityLoan.Checked)
		{
			strLoanType = "C";
			strLoanTypeFile = "CL";
		}
		else if (optRegularLoan.Checked)
		{
			strLoanType = "R";
			strLoanTypeFile = "ST";
		}
		else
		{
			strLoanType = "P";
			strLoanTypeFile = "ST";
		}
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
		MonthGridDelete();
		MonthFill(0.0);
		PagibigGridDelete();
		PagibigFill(0.0);
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = "SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, Payroll.ref_code, from_date, compute_pagibig, compute_philhealth, compute_SSS, compute_tax, birthdate FROM Payroll INNER JOIN Employee ON Payroll.employee_code = Employee.code WHERE period_month = " + Conversions.ToString(intSharePeriodMonth) + " AND period_year = " + Conversions.ToString(intSharePeriodYear);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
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
				ComputePagibigLoan(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datBeginSelection, datEndSelection, "MONTH", "MONTH");
			}
			while (sqlDataReader.Read());
		}
		sqlDataReader.Close();
		sqlConnection.Close();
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
		checked
		{
			if (optFilePagibig.Checked)
			{
				string[] array = new string[10] { "", "A", "B", "C", "D", "E", "F", "G", "H", "I" };
				string[] array2 = new string[10] { "", "Pag-IBIG ID/RTN", "ACCOUNT NO/ AGREEMENT NO", "LAST NAME", "FIRST NAME", "NAME EXTENSION", "MIDDLE NAME", "LOAN", "AMOUNT", "REMARKS" };
				object objectValue = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Excel.Application"));
				object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Workbooks", new object[0], null, null, null), null, "Add", new object[0], null, null, null));
				object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "Worksheets", new object[1] { 1 }, null, null, null));
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Columns", new object[1] { "A" }, null, null, null), null, "ColumnWidth", new object[1] { 14 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Columns", new object[1] { "B" }, null, null, null), null, "ColumnWidth", new object[1] { 12.6 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Columns", new object[1] { "C" }, null, null, null), null, "ColumnWidth", new object[1] { 16 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Columns", new object[1] { "D" }, null, null, null), null, "ColumnWidth", new object[1] { 16 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Columns", new object[1] { "E" }, null, null, null), null, "ColumnWidth", new object[1] { 10 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Columns", new object[1] { "F" }, null, null, null), null, "ColumnWidth", new object[1] { 16 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Columns", new object[1] { "G" }, null, null, null), null, "ColumnWidth", new object[1] { 7.3 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A:I" }, null, null, null), null, "Style", new object[0], null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 9 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A3:I3" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A4:I4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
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
				while (num5 <= 9);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A1" }, null, null, null), null, "Value", new object[1] { "Employer ID" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A2" }, null, null, null), null, "Value", new object[1] { "Employer Name" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A3" }, null, null, null), null, "Value", new object[1] { "Address" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "B1" }, null, null, null), null, "Value", new object[1] { "'" + text }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "B2" }, null, null, null), null, "Value", new object[1] { text2 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "B3" }, null, null, null), null, "Value", new object[1] { text3 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "I1" }, null, null, null), null, "Value", new object[1] { "HQP-SLF-017" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "I1" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlRight }, null, null, OptimisticSet: false, RValueBase: true);
				num5 = 5;
				DataRow[] array3 = myPagibigDSGrid.Tables["RPPagibigLoan"].Select("");
				DataRow[] array4 = array3;
				decimal num7 = default;
				foreach (DataRow dataRow in array4)
				{
					text4 = Strings.Replace(Conversions.ToString(dataRow["pagibig_no"]), "-", "");
					text4 = text4.Replace(" ", "");
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { "'" + text4 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { dataRow["reference_no"] }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num5) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { dataRow["last_name"] }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[4] + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { dataRow["first_name"] }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[5] + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { dataRow["suffix"] }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[6] + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { dataRow["middle_name"] }, null, null, OptimisticSet: false, RValueBase: true);
					object left = dataRow["loan_type"];
					if (Operators.ConditionalCompareObjectEqual(left, "C", TextCompare: false))
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[7] + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { "CAL2" }, null, null, OptimisticSet: false, RValueBase: true);
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "R", TextCompare: false))
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[7] + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { "MP3" }, null, null, OptimisticSet: false, RValueBase: true);
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "P", TextCompare: false))
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[7] + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { "SPL" }, null, null, OptimisticSet: false, RValueBase: true);
					}
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[7] + Conversions.ToString(num5) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { dataRow["amount"] }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(num5) }, null, null, null), null, "NumberFormat", new object[1] { "#,##0.00" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num5) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					int num6 = 1;
					do
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num6] + Conversions.ToString(num5) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
						num6++;
					}
					while (num6 <= 9);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num5) + ":I" + Conversions.ToString(num5) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					num7 = decimal.Add(num7, Conversions.ToDecimal(dataRow["amount"]));
					num5++;
				}
				int num8 = 1;
				do
				{
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num8] + Conversions.ToString(num5) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeTop }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					num8++;
				}
				while (num8 <= 9);
				num5++;
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { "TOTAL REMITTANCE:" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "H" + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { num7 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "H" + Conversions.ToString(num5) }, null, null, null), null, "NumberFormat", new object[1] { "#,##0.00" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num5) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "H" + Conversions.ToString(num5) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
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
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue6, null, "Range", new object[1] { array9[8] + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { Conversion.Str(RuntimeHelpers.GetObjectValue(dataRow["tin"])).Replace("-", "") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue6, null, "Range", new object[1] { array9[9] + Conversions.ToString(num5) }, null, null, null), null, "Value", new object[1] { Strings.Format(Conversions.ToDate(dataRow["birthdate"]), "MM/dd/yyyy") }, null, null, OptimisticSet: false, RValueBase: true);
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
				DataRow[] array3 = myPagibigDSGrid.Tables["RPPagibigLoan"].Select("");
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
				streamWriter.WriteLine(text14 + text13 + Strings.Format(nudOtherYear.Value, "0000") + Strings.Format(nudOtherMonth.Value, "00") + text12 + "P" + strLoanTypeFile + text2 + text3);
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
					num = Conversions.ToDecimal(dataRow["amount"]);
					num2 = 0m;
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
				DataRow[] array3 = myPagibigDSGrid.Tables["RPPagibigLoan"].Select("");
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
				streamWriter.WriteLine(text14 + text13 + Strings.Format(nudOtherYear.Value, "0000") + Strings.Format(nudOtherMonth.Value, "00") + text12 + "P" + strLoanTypeFile + text2 + text3);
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
					num = Conversions.ToDecimal(dataRow["amount"]);
					num2 = 0m;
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
				DataRow[] array3 = myPagibigDSGrid.Tables["RPPagibigLoan"].Select("", "last_name, first_name, middle_name ASC");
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
				streamWriter.WriteLine(text14 + text13 + Strings.Format(nudOtherYear.Value, "0000") + Strings.Format(nudOtherMonth.Value, "00") + text12 + "P" + strLoanTypeFile + text2 + text3);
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
					num = Conversions.ToDecimal(dataRow["amount"]);
					num2 = 0m;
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
					return;
				}
				frmRPViewerReport2.strReportForm = "frmRPPagibigLoan";
				frmRPViewerReport2.strReportTable = "RPPagibigLoan";
				frmRPViewerReport2.myPublicDS = myPagibigDSGrid;
				frmRPViewerReport2.strFormType = "REPORT";
				frmRPViewerReport2.Show();
				frmRPViewerReport2.ProcessReport();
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
		string text = "";
		if (optCalamityLoan.Checked)
		{
			text = "CL";
		}
		else
		{
			text = ((!optRegularLoan.Checked) ? "ST" : "ST");
		}
		if (optFileMetrobank.Checked)
		{
			sdlgFile.FileName = "PAGIBIG_" + text + "001.MCL";
		}
		else if (optFileSecurity.Checked)
		{
			sdlgFile.FileName = "PAGIBIG_" + text + Strings.Format(DateAndTime.Now, "MMddyy") + ".txt";
		}
		else if (optFileRobinsons.Checked)
		{
			sdlgFile.FileName = Conversions.ToString(nudOtherYear.Value) + Strings.Format(nudOtherMonth.Value, "00") + "-PAGIBIG_" + text + ".txt";
		}
		else
		{
			sdlgFile.FileName = "PAGIBIGLOAN" + Conversions.ToString(nudOtherYear.Value) + Conversions.ToString(nudOtherMonth.Value) + ".xls";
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
	}

	private void optPaper_CheckedChanged(object sender, EventArgs e)
	{
		if (optPaper.Checked)
		{
			btnSVPath.Enabled = false;
		}
	}

	private void optFilePagibig_CheckedChanged(object sender, EventArgs e)
	{
		if (optFilePagibig.Checked)
		{
			btnSVPath.Enabled = true;
		}
	}

	private void optFileeGov_CheckedChanged(object sender, EventArgs e)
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
