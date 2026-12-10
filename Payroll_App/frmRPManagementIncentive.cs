using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Payroll_App;

[DesignerGenerated]
public class frmRPManagementIncentive : frmOK
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("grpDateRange")]
	private GroupBox _grpDateRange;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFrom")]
	private Label _lblFrom;

	[CompilerGenerated]
	[AccessedThroughProperty("lblTo")]
	private Label _lblTo;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpTo")]
	private DateTimePicker _dtpTo;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpFrom")]
	private DateTimePicker _dtpFrom;

	[CompilerGenerated]
	[AccessedThroughProperty("grpStyle")]
	private GroupBox _grpStyle;

	[CompilerGenerated]
	[AccessedThroughProperty("optListing")]
	private RadioButton _optListing;

	[CompilerGenerated]
	[AccessedThroughProperty("optPayslip")]
	private RadioButton _optPayslip;

	[CompilerGenerated]
	[AccessedThroughProperty("grpEmploymentStatus")]
	private GroupBox _grpEmploymentStatus;

	[CompilerGenerated]
	[AccessedThroughProperty("optUnofficial")]
	private RadioButton _optUnofficial;

	[CompilerGenerated]
	[AccessedThroughProperty("optOfficial")]
	private RadioButton _optOfficial;

	[CompilerGenerated]
	[AccessedThroughProperty("optPayslipHorizontal")]
	private RadioButton _optPayslipHorizontal;

	[CompilerGenerated]
	[AccessedThroughProperty("optListingNotIncluded")]
	private RadioButton _optListingNotIncluded;

	[CompilerGenerated]
	[AccessedThroughProperty("optListingIncluded")]
	private RadioButton _optListingIncluded;

	[CompilerGenerated]
	[AccessedThroughProperty("optListingExcel")]
	private RadioButton _optListingExcel;

	[CompilerGenerated]
	[AccessedThroughProperty("grpFile")]
	private GroupBox _grpFile;

	[CompilerGenerated]
	[AccessedThroughProperty("txtFilePath")]
	private ccTextBox _txtFilePath;

	[CompilerGenerated]
	[AccessedThroughProperty("btnSVPath")]
	private Button _btnSVPath;

	[CompilerGenerated]
	[AccessedThroughProperty("sdlgFile")]
	private SaveFileDialog _sdlgFile;

	[CompilerGenerated]
	[AccessedThroughProperty("grpEmployee")]
	private GroupBox _grpEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("optDay")]
	private RadioButton _optDay;

	[CompilerGenerated]
	[AccessedThroughProperty("optYear")]
	private RadioButton _optYear;

	[CompilerGenerated]
	[AccessedThroughProperty("optListingNotIncludedYear")]
	private RadioButton _optListingNotIncludedYear;

	[CompilerGenerated]
	[AccessedThroughProperty("optListingIncludedYear")]
	private RadioButton _optListingIncludedYear;

	[CompilerGenerated]
	[AccessedThroughProperty("optListingYear")]
	private RadioButton _optListingYear;

	private bool blnPass;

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

	internal virtual GroupBox grpDateRange
	{
		[CompilerGenerated]
		get
		{
			return _grpDateRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpDateRange = value;
		}
	}

	internal virtual Label lblFrom
	{
		[CompilerGenerated]
		get
		{
			return _lblFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblFrom = value;
		}
	}

	internal virtual Label lblTo
	{
		[CompilerGenerated]
		get
		{
			return _lblTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblTo = value;
		}
	}

	internal virtual DateTimePicker dtpTo
	{
		[CompilerGenerated]
		get
		{
			return _dtpTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_dtpTo = value;
		}
	}

	internal virtual DateTimePicker dtpFrom
	{
		[CompilerGenerated]
		get
		{
			return _dtpFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = dtpFrom_ValueChanged;
			DateTimePicker dateTimePicker = _dtpFrom;
			if (dateTimePicker != null)
			{
				dateTimePicker.ValueChanged -= value2;
			}
			_dtpFrom = value;
			dateTimePicker = _dtpFrom;
			if (dateTimePicker != null)
			{
				dateTimePicker.ValueChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpStyle
	{
		[CompilerGenerated]
		get
		{
			return _grpStyle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpStyle = value;
		}
	}

	internal virtual RadioButton optListing
	{
		[CompilerGenerated]
		get
		{
			return _optListing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optListing_CheckedChanged;
			RadioButton radioButton = _optListing;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optListing = value;
			radioButton = _optListing;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optPayslip
	{
		[CompilerGenerated]
		get
		{
			return _optPayslip;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optListing_CheckedChanged;
			RadioButton radioButton = _optPayslip;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optPayslip = value;
			radioButton = _optPayslip;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpEmploymentStatus
	{
		[CompilerGenerated]
		get
		{
			return _grpEmploymentStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpEmploymentStatus = value;
		}
	}

	internal virtual RadioButton optUnofficial
	{
		[CompilerGenerated]
		get
		{
			return _optUnofficial;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optUnofficial = value;
		}
	}

	internal virtual RadioButton optOfficial
	{
		[CompilerGenerated]
		get
		{
			return _optOfficial;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optOfficial = value;
		}
	}

	internal virtual RadioButton optPayslipHorizontal
	{
		[CompilerGenerated]
		get
		{
			return _optPayslipHorizontal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optListing_CheckedChanged;
			RadioButton radioButton = _optPayslipHorizontal;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optPayslipHorizontal = value;
			radioButton = _optPayslipHorizontal;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optListingNotIncluded
	{
		[CompilerGenerated]
		get
		{
			return _optListingNotIncluded;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optListing_CheckedChanged;
			RadioButton radioButton = _optListingNotIncluded;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optListingNotIncluded = value;
			radioButton = _optListingNotIncluded;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optListingIncluded
	{
		[CompilerGenerated]
		get
		{
			return _optListingIncluded;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optListing_CheckedChanged;
			RadioButton radioButton = _optListingIncluded;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optListingIncluded = value;
			radioButton = _optListingIncluded;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optListingExcel
	{
		[CompilerGenerated]
		get
		{
			return _optListingExcel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optListing_CheckedChanged;
			RadioButton radioButton = _optListingExcel;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optListingExcel = value;
			radioButton = _optListingExcel;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpFile
	{
		[CompilerGenerated]
		get
		{
			return _grpFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpFile = value;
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
			Button button = _btnSVPath;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnSVPath = value;
			button = _btnSVPath;
			if (button != null)
			{
				button.Click += value2;
			}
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

	internal virtual GroupBox grpEmployee
	{
		[CompilerGenerated]
		get
		{
			return _grpEmployee;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpEmployee = value;
		}
	}

	internal virtual RadioButton optDay
	{
		[CompilerGenerated]
		get
		{
			return _optDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optDay_CheckedChanged;
			RadioButton radioButton = _optDay;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optDay = value;
			radioButton = _optDay;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optYear
	{
		[CompilerGenerated]
		get
		{
			return _optYear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optDay_CheckedChanged;
			RadioButton radioButton = _optYear;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optYear = value;
			radioButton = _optYear;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optListingNotIncludedYear
	{
		[CompilerGenerated]
		get
		{
			return _optListingNotIncludedYear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optListingNotIncludedYear = value;
		}
	}

	internal virtual RadioButton optListingIncludedYear
	{
		[CompilerGenerated]
		get
		{
			return _optListingIncludedYear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optListingIncludedYear = value;
		}
	}

	internal virtual RadioButton optListingYear
	{
		[CompilerGenerated]
		get
		{
			return _optListingYear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optListingYear = value;
		}
	}

	public frmRPManagementIncentive()
	{
		Load += frmRPManagementIncentive_Load;
		blnPass = true;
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
		this._grpEmploymentStatus = new System.Windows.Forms.GroupBox();
		this._optUnofficial = new System.Windows.Forms.RadioButton();
		this._optOfficial = new System.Windows.Forms.RadioButton();
		this._grpDateRange = new System.Windows.Forms.GroupBox();
		this._dtpTo = new System.Windows.Forms.DateTimePicker();
		this._dtpFrom = new System.Windows.Forms.DateTimePicker();
		this._lblFrom = new System.Windows.Forms.Label();
		this._lblTo = new System.Windows.Forms.Label();
		this._grpEmployee = new System.Windows.Forms.GroupBox();
		this._optDay = new System.Windows.Forms.RadioButton();
		this._optYear = new System.Windows.Forms.RadioButton();
		this._grpStyle = new System.Windows.Forms.GroupBox();
		this._optListingYear = new System.Windows.Forms.RadioButton();
		this._optListingNotIncludedYear = new System.Windows.Forms.RadioButton();
		this._optListingIncludedYear = new System.Windows.Forms.RadioButton();
		this._optListingNotIncluded = new System.Windows.Forms.RadioButton();
		this._optListingIncluded = new System.Windows.Forms.RadioButton();
		this._optPayslipHorizontal = new System.Windows.Forms.RadioButton();
		this._optListing = new System.Windows.Forms.RadioButton();
		this._optPayslip = new System.Windows.Forms.RadioButton();
		this._optListingExcel = new System.Windows.Forms.RadioButton();
		this._grpFile = new System.Windows.Forms.GroupBox();
		this._txtFilePath = new Payroll_App.ccTextBox();
		this._btnSVPath = new System.Windows.Forms.Button();
		this._sdlgFile = new System.Windows.Forms.SaveFileDialog();
		this._pnlData.SuspendLayout();
		this._grpEmploymentStatus.SuspendLayout();
		this._grpDateRange.SuspendLayout();
		this._grpEmployee.SuspendLayout();
		this._grpStyle.SuspendLayout();
		this._grpFile.SuspendLayout();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(428, 428);
		this.btnOK.Margin = new System.Windows.Forms.Padding(4);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(484, 13);
		this.btnClose.Margin = new System.Windows.Forms.Padding(4);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(455, 13);
		this.btnMinimize.Margin = new System.Windows.Forms.Padding(4);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Margin = new System.Windows.Forms.Padding(4);
		this.btnTitle.Size = new System.Drawing.Size(435, 25);
		this.btnTitle.Text = " REPORT - MANAGEMENT INCENTIVE";
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._grpEmploymentStatus);
		this._pnlData.Controls.Add(this._grpDateRange);
		this._pnlData.Controls.Add(this._grpStyle);
		this._pnlData.Controls.Add(this._grpFile);
		this._pnlData.Location = new System.Drawing.Point(12, 61);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(496, 360);
		this._pnlData.TabIndex = 0;
		this._grpEmploymentStatus.Controls.Add(this._optUnofficial);
		this._grpEmploymentStatus.Controls.Add(this._optOfficial);
		this._grpEmploymentStatus.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpEmploymentStatus.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpEmploymentStatus.Location = new System.Drawing.Point(15, 43);
		this._grpEmploymentStatus.Name = "grpEmploymentStatus";
		this._grpEmploymentStatus.Size = new System.Drawing.Size(127, 89);
		this._grpEmploymentStatus.TabIndex = 0;
		this._grpEmploymentStatus.TabStop = false;
		this._grpEmploymentStatus.Text = "Employment Status";
		this._optUnofficial.AutoSize = true;
		this._optUnofficial.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optUnofficial.ForeColor = System.Drawing.Color.Black;
		this._optUnofficial.Location = new System.Drawing.Point(32, 47);
		this._optUnofficial.Name = "optUnofficial";
		this._optUnofficial.Size = new System.Drawing.Size(75, 19);
		this._optUnofficial.TabIndex = 1;
		this._optUnofficial.Text = "Unofficial";
		this._optUnofficial.UseVisualStyleBackColor = true;
		this._optOfficial.AutoSize = true;
		this._optOfficial.Checked = true;
		this._optOfficial.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optOfficial.ForeColor = System.Drawing.Color.Black;
		this._optOfficial.Location = new System.Drawing.Point(32, 22);
		this._optOfficial.Name = "optOfficial";
		this._optOfficial.Size = new System.Drawing.Size(62, 19);
		this._optOfficial.TabIndex = 0;
		this._optOfficial.TabStop = true;
		this._optOfficial.Text = "Official";
		this._optOfficial.UseVisualStyleBackColor = true;
		this._grpDateRange.Controls.Add(this._dtpTo);
		this._grpDateRange.Controls.Add(this._dtpFrom);
		this._grpDateRange.Controls.Add(this._lblFrom);
		this._grpDateRange.Controls.Add(this._lblTo);
		this._grpDateRange.Controls.Add(this._grpEmployee);
		this._grpDateRange.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpDateRange.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpDateRange.Location = new System.Drawing.Point(15, 174);
		this._grpDateRange.Name = "grpDateRange";
		this._grpDateRange.Size = new System.Drawing.Size(463, 85);
		this._grpDateRange.TabIndex = 2;
		this._grpDateRange.TabStop = false;
		this._grpDateRange.Text = "Date Range";
		this._dtpTo.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpTo.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpTo.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpTo.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpTo.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpTo.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpTo.CustomFormat = "MM/dd/yyyy";
		this._dtpTo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpTo.Location = new System.Drawing.Point(290, 51);
		this._dtpTo.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
		this._dtpTo.Name = "dtpTo";
		this._dtpTo.Size = new System.Drawing.Size(90, 23);
		this._dtpTo.TabIndex = 2;
		this._dtpTo.Value = new System.DateTime(2017, 10, 19, 0, 0, 0, 0);
		this._dtpFrom.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpFrom.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpFrom.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpFrom.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpFrom.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpFrom.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpFrom.CustomFormat = "MM/dd/yyyy";
		this._dtpFrom.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpFrom.Location = new System.Drawing.Point(290, 22);
		this._dtpFrom.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
		this._dtpFrom.Name = "dtpFrom";
		this._dtpFrom.Size = new System.Drawing.Size(90, 23);
		this._dtpFrom.TabIndex = 1;
		this._dtpFrom.Value = new System.DateTime(2017, 10, 19, 0, 0, 0, 0);
		this._lblFrom.AutoSize = true;
		this._lblFrom.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFrom.ForeColor = System.Drawing.Color.Black;
		this._lblFrom.Location = new System.Drawing.Point(246, 26);
		this._lblFrom.Name = "lblFrom";
		this._lblFrom.Size = new System.Drawing.Size(36, 15);
		this._lblFrom.TabIndex = 90;
		this._lblFrom.Text = "From";
		this._lblTo.AutoSize = true;
		this._lblTo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblTo.ForeColor = System.Drawing.Color.Black;
		this._lblTo.Location = new System.Drawing.Point(246, 57);
		this._lblTo.Name = "lblTo";
		this._lblTo.Size = new System.Drawing.Size(19, 15);
		this._lblTo.TabIndex = 88;
		this._lblTo.Text = "To";
		this._grpEmployee.Controls.Add(this._optDay);
		this._grpEmployee.Controls.Add(this._optYear);
		this._grpEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpEmployee.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpEmployee.Location = new System.Drawing.Point(76, 20);
		this._grpEmployee.Name = "grpEmployee";
		this._grpEmployee.Size = new System.Drawing.Size(158, 54);
		this._grpEmployee.TabIndex = 0;
		this._grpEmployee.TabStop = false;
		this._grpEmployee.Text = "Type";
		this._optDay.AutoSize = true;
		this._optDay.Checked = true;
		this._optDay.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optDay.ForeColor = System.Drawing.Color.Black;
		this._optDay.Location = new System.Drawing.Point(10, 22);
		this._optDay.Name = "optDay";
		this._optDay.Size = new System.Drawing.Size(61, 19);
		this._optDay.TabIndex = 0;
		this._optDay.TabStop = true;
		this._optDay.Text = "By &Day";
		this._optDay.UseVisualStyleBackColor = true;
		this._optYear.AutoSize = true;
		this._optYear.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optYear.ForeColor = System.Drawing.Color.Black;
		this._optYear.Location = new System.Drawing.Point(82, 22);
		this._optYear.Name = "optYear";
		this._optYear.Size = new System.Drawing.Size(65, 19);
		this._optYear.TabIndex = 1;
		this._optYear.Text = "By &Year";
		this._optYear.UseVisualStyleBackColor = true;
		this._grpStyle.Controls.Add(this._optListingYear);
		this._grpStyle.Controls.Add(this._optListingNotIncludedYear);
		this._grpStyle.Controls.Add(this._optListingIncludedYear);
		this._grpStyle.Controls.Add(this._optListingNotIncluded);
		this._grpStyle.Controls.Add(this._optListingIncluded);
		this._grpStyle.Controls.Add(this._optPayslipHorizontal);
		this._grpStyle.Controls.Add(this._optListing);
		this._grpStyle.Controls.Add(this._optPayslip);
		this._grpStyle.Controls.Add(this._optListingExcel);
		this._grpStyle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpStyle.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpStyle.Location = new System.Drawing.Point(148, 17);
		this._grpStyle.Name = "grpStyle";
		this._grpStyle.Size = new System.Drawing.Size(330, 151);
		this._grpStyle.TabIndex = 1;
		this._grpStyle.TabStop = false;
		this._grpStyle.Text = "Style";
		this._optListingYear.AutoSize = true;
		this._optListingYear.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optListingYear.ForeColor = System.Drawing.Color.Black;
		this._optListingYear.Location = new System.Drawing.Point(16, 82);
		this._optListingYear.Name = "optListingYear";
		this._optListingYear.Size = new System.Drawing.Size(87, 19);
		this._optListingYear.TabIndex = 3;
		this._optListingYear.Text = "Listing Year";
		this._optListingYear.UseVisualStyleBackColor = true;
		this._optListingNotIncludedYear.AutoSize = true;
		this._optListingNotIncludedYear.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optListingNotIncludedYear.ForeColor = System.Drawing.Color.Black;
		this._optListingNotIncludedYear.Location = new System.Drawing.Point(16, 122);
		this._optListingNotIncludedYear.Name = "optListingNotIncludedYear";
		this._optListingNotIncludedYear.Size = new System.Drawing.Size(206, 19);
		this._optListingNotIncludedYear.TabIndex = 5;
		this._optListingNotIncludedYear.Text = "Listing Year (Not Included 1601C)";
		this._optListingNotIncludedYear.UseVisualStyleBackColor = true;
		this._optListingIncludedYear.AutoSize = true;
		this._optListingIncludedYear.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optListingIncludedYear.ForeColor = System.Drawing.Color.Black;
		this._optListingIncludedYear.Location = new System.Drawing.Point(16, 102);
		this._optListingIncludedYear.Name = "optListingIncludedYear";
		this._optListingIncludedYear.Size = new System.Drawing.Size(182, 19);
		this._optListingIncludedYear.TabIndex = 4;
		this._optListingIncludedYear.Text = "Listing Year (Included 1601C)";
		this._optListingIncludedYear.UseVisualStyleBackColor = true;
		this._optListingNotIncluded.AutoSize = true;
		this._optListingNotIncluded.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optListingNotIncluded.ForeColor = System.Drawing.Color.Black;
		this._optListingNotIncluded.Location = new System.Drawing.Point(16, 62);
		this._optListingNotIncluded.Name = "optListingNotIncluded";
		this._optListingNotIncluded.Size = new System.Drawing.Size(179, 19);
		this._optListingNotIncluded.TabIndex = 2;
		this._optListingNotIncluded.Text = "Listing (Not Included 1601C)";
		this._optListingNotIncluded.UseVisualStyleBackColor = true;
		this._optListingIncluded.AutoSize = true;
		this._optListingIncluded.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optListingIncluded.ForeColor = System.Drawing.Color.Black;
		this._optListingIncluded.Location = new System.Drawing.Point(16, 42);
		this._optListingIncluded.Name = "optListingIncluded";
		this._optListingIncluded.Size = new System.Drawing.Size(155, 19);
		this._optListingIncluded.TabIndex = 1;
		this._optListingIncluded.Text = "Listing (Included 1601C)";
		this._optListingIncluded.UseVisualStyleBackColor = true;
		this._optPayslipHorizontal.AutoSize = true;
		this._optPayslipHorizontal.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optPayslipHorizontal.ForeColor = System.Drawing.Color.Black;
		this._optPayslipHorizontal.Location = new System.Drawing.Point(197, 62);
		this._optPayslipHorizontal.Name = "optPayslipHorizontal";
		this._optPayslipHorizontal.Size = new System.Drawing.Size(121, 19);
		this._optPayslipHorizontal.TabIndex = 8;
		this._optPayslipHorizontal.Text = "Payslip Horizontal";
		this._optPayslipHorizontal.UseVisualStyleBackColor = true;
		this._optListing.AutoSize = true;
		this._optListing.Checked = true;
		this._optListing.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optListing.ForeColor = System.Drawing.Color.Black;
		this._optListing.Location = new System.Drawing.Point(16, 22);
		this._optListing.Name = "optListing";
		this._optListing.Size = new System.Drawing.Size(60, 19);
		this._optListing.TabIndex = 0;
		this._optListing.TabStop = true;
		this._optListing.Text = "Listing";
		this._optListing.UseVisualStyleBackColor = true;
		this._optPayslip.AutoSize = true;
		this._optPayslip.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optPayslip.ForeColor = System.Drawing.Color.Black;
		this._optPayslip.Location = new System.Drawing.Point(197, 42);
		this._optPayslip.Name = "optPayslip";
		this._optPayslip.Size = new System.Drawing.Size(106, 19);
		this._optPayslip.TabIndex = 7;
		this._optPayslip.Text = "Payslip Vertical";
		this._optPayslip.UseVisualStyleBackColor = true;
		this._optListingExcel.AutoSize = true;
		this._optListingExcel.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optListingExcel.ForeColor = System.Drawing.Color.Black;
		this._optListingExcel.Location = new System.Drawing.Point(197, 22);
		this._optListingExcel.Name = "optListingExcel";
		this._optListingExcel.Size = new System.Drawing.Size(90, 19);
		this._optListingExcel.TabIndex = 6;
		this._optListingExcel.Text = "Listing Excel";
		this._optListingExcel.UseVisualStyleBackColor = true;
		this._grpFile.Controls.Add(this._txtFilePath);
		this._grpFile.Controls.Add(this._btnSVPath);
		this._grpFile.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpFile.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpFile.Location = new System.Drawing.Point(15, 265);
		this._grpFile.Name = "grpFile";
		this._grpFile.Size = new System.Drawing.Size(463, 79);
		this._grpFile.TabIndex = 3;
		this._grpFile.TabStop = false;
		this._grpFile.Text = "File Path";
		this._txtFilePath.BackColor = System.Drawing.Color.White;
		this._txtFilePath.Enabled = false;
		this._txtFilePath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtFilePath.ForeColor = System.Drawing.Color.Black;
		this._txtFilePath.Location = new System.Drawing.Point(15, 28);
		this._txtFilePath.MaxLength = 500;
		this._txtFilePath.Name = "txtFilePath";
		this._txtFilePath.ReadOnly = true;
		this._txtFilePath.Size = new System.Drawing.Size(400, 23);
		this._txtFilePath.TabIndex = 1;
		this._btnSVPath.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnSVPath.Enabled = false;
		this._btnSVPath.FlatAppearance.BorderSize = 0;
		this._btnSVPath.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnSVPath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnSVPath.ForeColor = System.Drawing.Color.Black;
		this._btnSVPath.Location = new System.Drawing.Point(421, 28);
		this._btnSVPath.Name = "btnSVPath";
		this._btnSVPath.Size = new System.Drawing.Size(30, 23);
		this._btnSVPath.TabIndex = 2;
		this._btnSVPath.Text = "...";
		this._btnSVPath.UseVisualStyleBackColor = false;
		this._sdlgFile.Filter = "All Files (*.*)|*.*";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(526, 469);
		base.Controls.Add(this._pnlData);
		base.Margin = new System.Windows.Forms.Padding(4);
		base.Name = "frmRPManagementIncentive";
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		this._pnlData.ResumeLayout(false);
		this._grpEmploymentStatus.ResumeLayout(false);
		this._grpEmploymentStatus.PerformLayout();
		this._grpDateRange.ResumeLayout(false);
		this._grpDateRange.PerformLayout();
		this._grpEmployee.ResumeLayout(false);
		this._grpEmployee.PerformLayout();
		this._grpStyle.ResumeLayout(false);
		this._grpStyle.PerformLayout();
		this._grpFile.ResumeLayout(false);
		this._grpFile.PerformLayout();
		base.ResumeLayout(false);
	}

	public void ExcelReport(string strThisSQL)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string[] array = new string[7] { "", "A", "B", "C", "D", "E", "F" };
		string[] array2 = new string[7] { "", "DEPARTMENT", "ATM", "FIRST NAME", "MIDDLE INITIAL", "LAST NAME", "AMOUNT" };
		double[] array3 = new double[7] { 0.0, 35.0, 20.0, 35.0, 35.0, 35.0, 20.0 };
		_ = new string[7] { "", "LEFT", "RIGHT", "LEFT", "LEFT", "LEFT", "MIDDLE" };
		string text = "";
		decimal num = 0m;
		int num2 = 0;
		object objectValue = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Excel.Application"));
		object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Workbooks", new object[0], null, null, null), null, "Add", new object[0], null, null, null));
		object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "Worksheets", new object[1] { 1 }, null, null, null));
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A2" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A3" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A2:F2" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A3:F3" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A3:F3" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A3:F3" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A3:F3" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
		num2 = 1;
		checked
		{
			object[] array5;
			bool[] array7;
			do
			{
				object instance = objectValue3;
				object[] array4 = new object[1] { num2 };
				array5 = array4;
				bool[] array6 = new bool[1] { true };
				array7 = array6;
				object instance2 = NewLateBinding.LateGet(instance, null, "Columns", array4, null, null, array6);
				if (array7[0])
				{
					num2 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array5[0]), typeof(int));
				}
				NewLateBinding.LateSetComplex(instance2, null, "ColumnWidth", new object[1] { array3[num2] }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num2] + "3" }, null, null, null), null, "Value", new object[1] { array2[num2] }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num2] + "3" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num2] + "3" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num2] + "3" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num2] + "3" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
				num2++;
			}
			while (num2 <= 6);
			sqlCommand.Connection = sqlConnection;
			sqlConnection.Open();
			sqlCommand.CommandText = strThisSQL;
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				num2 = 4;
				do
				{
					text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5)));
					text = Strings.Replace(text, "-", "");
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) }, null, null, null), null, "Value", new object[1] { Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(0) }, null, null, null))) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num2) }, null, null, null), null, "Value", new object[1] { text }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(num2) }, null, null, null), null, "Value", new object[1] { Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(2) }, null, null, null))) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[4] + Conversions.ToString(num2) }, null, null, null), null, "Value", new object[1] { Strings.Left(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(4) }, null, null, null)), 1) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[5] + Conversions.ToString(num2) }, null, null, null), null, "Value", new object[1] { Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(1) }, null, null, null))) }, null, null, OptimisticSet: false, RValueBase: true);
					num = Conversions.ToDecimal(sqlDataReader.GetValue(6));
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[6] + Conversions.ToString(num2) }, null, null, null), null, "Value", new object[1] { num }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num2) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					int num3 = 1;
					do
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num3] + Conversions.ToString(num2) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
						num3++;
					}
					while (num3 <= 6);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num2) + ":F" + Conversions.ToString(num2) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					num2++;
				}
				while (sqlDataReader.Read());
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[6] + Conversions.ToString(num2) }, null, null, null), null, "Formula", new object[1] { "=Sum(" + array[4] + "4:" + array[6] + Conversions.ToString(num2 - 1) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			ccTextBox ccTextBox2;
			NewLateBinding.LateCall(objectValue2, null, "SaveAs", array5 = new object[1] { (ccTextBox2 = txtFilePath).Text }, null, null, array7 = new bool[1] { true }, IgnoreReturn: true);
			if (array7[0])
			{
				ccTextBox2.Text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array5[0]), typeof(string));
			}
			objectValue3 = null;
			objectValue2 = null;
			NewLateBinding.LateCall(objectValue, null, "Quit", new object[0], null, null, null, IgnoreReturn: true);
			objectValue = null;
			GC.Collect();
		}
	}

	public override void ProcessOK()
	{
		frmRPViewerReport frmRPViewerReport2 = new frmRPViewerReport();
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string text = "";
		string text2 = "";
		string text3 = "";
		blnPass = true;
		DateTime dateTime = Conversions.ToDate(Strings.Format(dtpFrom.Value, "MM/dd/yyyy"));
		DateTime dateTime2 = Conversions.ToDate(Strings.Format(dtpTo.Value, "MM/dd/yyyy"));
		if (DateTime.Compare(dateTime, dateTime2) > 0)
		{
			blnPass = false;
			modMessages.DateEarlyError("FROM", "TO");
			dtpFrom.Focus();
		}
		if (optListingExcel.Checked)
		{
			ref bool reference = ref blnPass;
			TextBox o = txtFilePath;
			modValidation.NotBlank("FILE PATH", ref reference, ref o);
			txtFilePath = (ccTextBox)o;
		}
		if (!blnPass)
		{
			return;
		}
		if (optYear.Checked)
		{
			dateTime = new DateTime(dtpFrom.Value.Year, 1, 1);
			dateTime2 = new DateTime(dtpTo.Value.Year, 12, 31);
		}
		text3 = "CONVERT(date, date_day)  BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "'";
		if (optOfficial.Checked)
		{
			if (optDay.Checked)
			{
				if (optListingIncluded.Checked)
				{
					text = "SELECT Payroll.employee_code, benefit_code, Benefit.name AS benefit_name, SUM(amount) AS amount FROM Payroll INNER JOIN Payroll_Hidden_Benefit ON Payroll.ref_code = Payroll_Hidden_Benefit.ref_code INNER JOIN Benefit ON Payroll_Hidden_Benefit.benefit_code = Benefit.code WHERE included = 'Y' AND " + text3 + " GROUP BY Payroll.employee_code, benefit_code, Benefit.name";
				}
				else
				{
					text = ((!optListingNotIncluded.Checked) ? ("SELECT Payroll.employee_code, benefit_code, Benefit.name AS benefit_name, SUM(amount) AS amount FROM Payroll INNER JOIN Payroll_Hidden_Benefit ON Payroll.ref_code = Payroll_Hidden_Benefit.ref_code INNER JOIN Benefit ON Payroll_Hidden_Benefit.benefit_code = Benefit.code WHERE " + text3 + " GROUP BY Payroll.employee_code, benefit_code, Benefit.name") : ("SELECT Payroll.employee_code, benefit_code, Benefit.name AS benefit_name, SUM(amount) AS amount FROM Payroll INNER JOIN Payroll_Hidden_Benefit ON Payroll.ref_code = Payroll_Hidden_Benefit.ref_code INNER JOIN Benefit ON Payroll_Hidden_Benefit.benefit_code = Benefit.code WHERE included = 'N' AND " + text3 + " GROUP BY Payroll.employee_code, benefit_code, Benefit.name"));
				}
			}
			else if (optListingIncluded.Checked | optListingIncludedYear.Checked)
			{
				text = "SELECT date_day AS [date], Payroll.employee_code, benefit_code, Benefit.name AS benefit_name, SUM(amount) AS amount FROM Payroll INNER JOIN Payroll_Hidden_Benefit ON Payroll.ref_code = Payroll_Hidden_Benefit.ref_code INNER JOIN Benefit ON Payroll_Hidden_Benefit.benefit_code = Benefit.code WHERE included = 'Y' AND " + text3 + " GROUP BY date_day, Payroll.employee_code, benefit_code, Benefit.name";
			}
			else
			{
				text = ((!(optListingNotIncluded.Checked | optListingNotIncludedYear.Checked)) ? ("SELECT date_day AS [date], Payroll.employee_code, benefit_code, Benefit.name AS benefit_name, SUM(amount) AS amount FROM Payroll INNER JOIN Payroll_Hidden_Benefit ON Payroll.ref_code = Payroll_Hidden_Benefit.ref_code INNER JOIN Benefit ON Payroll_Hidden_Benefit.benefit_code = Benefit.code WHERE " + text3 + " GROUP BY date_day, Payroll.employee_code, benefit_code, Benefit.name") : ("SELECT date_day AS [date], Payroll.employee_code, benefit_code, Benefit.name AS benefit_name, SUM(amount) AS amount FROM Payroll INNER JOIN Payroll_Hidden_Benefit ON Payroll.ref_code = Payroll_Hidden_Benefit.ref_code INNER JOIN Benefit ON Payroll_Hidden_Benefit.benefit_code = Benefit.code WHERE included = 'N' AND " + text3 + " GROUP BY date_day, Payroll.employee_code, benefit_code, Benefit.name"));
			}
		}
		else
		{
			text = ((!optDay.Checked) ? ("SELECT date_day AS [date], Off_Payroll.employee_code, benefit_code, Benefit.name AS benefit_name, SUM(amount) AS amount FROM Off_Payroll INNER JOIN Off_Payroll_Hidden_Benefit ON Off_Payroll.ref_code = Off_Payroll_Hidden_Benefit.ref_code INNER JOIN Benefit ON Off_Payroll_Hidden_Benefit.benefit_code = Benefit.code WHERE " + text3 + " GROUP BY date_day, Off_Payroll.employee_code, benefit_code, Benefit.name") : ("SELECT Off_Payroll.employee_code, benefit_code, Benefit.name AS benefit_name, SUM(amount) AS amount FROM Off_Payroll INNER JOIN Off_Payroll_Hidden_Benefit ON Off_Payroll.ref_code = Off_Payroll_Hidden_Benefit.ref_code INNER JOIN Benefit ON Off_Payroll_Hidden_Benefit.benefit_code = Benefit.code WHERE " + text3 + " GROUP BY Off_Payroll.employee_code, benefit_code, Benefit.name"));
		}
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = text;
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (!sqlDataReader.Read())
		{
			blnPass = false;
		}
		else
		{
			blnPass = true;
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		if (blnPass && optListingExcel.Checked)
		{
			text2 = ((!optOfficial.Checked) ? ("SELECT (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE employee_code = Employee.code AND [date]  <='" + Conversions.ToString(dateTime2) + "' ORDER BY [date] DESC) AS department, Employee.last_name, Employee.first_name, Employee.middle_name, Employee.suffix, Employee.atm_no, SUM(amount) AS amount FROM Off_Payroll INNER JOIN Off_Payroll_Hidden_Benefit ON Off_Payroll.ref_code = Off_Payroll_Hidden_Benefit.ref_code INNER JOIN Benefit ON Off_Payroll_Hidden_Benefit.benefit_code = Benefit.code INNER JOIN Employee ON Off_Payroll.employee_code = Employee.code WHERE " + text3 + " GROUP BY Employee.code, Employee.last_name, Employee.first_name, Employee.middle_name, Employee.suffix, Employee.atm_no") : ("SELECT (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE employee_code = Employee.code AND [date]  <='" + Conversions.ToString(dateTime2) + "' ORDER BY [date] DESC) AS department, Employee.last_name, Employee.first_name, Employee.middle_name, Employee.suffix, Employee.atm_no, SUM(amount) AS amount FROM Payroll INNER JOIN Payroll_Hidden_Benefit ON Payroll.ref_code = Payroll_Hidden_Benefit.ref_code INNER JOIN Benefit ON Payroll_Hidden_Benefit.benefit_code = Benefit.code INNER JOIN Employee ON Payroll.employee_code = Employee.code WHERE " + text3 + " GROUP BY Employee.code, Employee.last_name, Employee.first_name, Employee.middle_name, Employee.suffix, Employee.atm_no"));
			ExcelReport(text2);
			modMessages.DoneFileInfo();
		}
		Enabled = false;
		if (blnPass)
		{
			frmRPViewerReport2.strReportForm = "frmRPManagementIncentive";
			if (optOfficial.Checked)
			{
				if (optListing.Checked)
				{
					frmRPViewerReport2.strReportSubTitle = "[Official] All (" + Strings.Format(dtpFrom.Value, "MM/dd/yyyy") + "-" + Strings.Format(dtpTo.Value, "MM/dd/yyyy") + ")";
				}
				else if (optListingIncluded.Checked)
				{
					frmRPViewerReport2.strReportSubTitle = "[Official] Included in 1601C (" + Strings.Format(dtpFrom.Value, "MM/dd/yyyy") + "-" + Strings.Format(dtpTo.Value, "MM/dd/yyyy") + ")";
				}
				else if (optListingNotIncluded.Checked)
				{
					frmRPViewerReport2.strReportSubTitle = "[Official] Not-Included in 1601C (" + Strings.Format(dtpFrom.Value, "MM/dd/yyyy") + "-" + Strings.Format(dtpTo.Value, "MM/dd/yyyy") + ")";
				}
				else if (optListingYear.Checked)
				{
					frmRPViewerReport2.strReportSubTitle = "[Official] All (" + Strings.Format(dtpFrom.Value, "yyyy") + ")";
				}
				else if (optListingIncludedYear.Checked)
				{
					frmRPViewerReport2.strReportSubTitle = "[Official] Included in 1601C (" + Strings.Format(dtpFrom.Value, "yyyy") + ")";
				}
				else if (optListingNotIncludedYear.Checked)
				{
					frmRPViewerReport2.strReportSubTitle = "[Official] Not-Included in 1601C (" + Strings.Format(dtpFrom.Value, "yyyy") + ")";
				}
				else
				{
					frmRPViewerReport2.strReportSubTitle = "[Official] (" + Strings.Format(dtpFrom.Value, "MM/dd/yyyy") + "-" + Strings.Format(dtpTo.Value, "MM/dd/yyyy") + ")";
				}
			}
			else if (optListingYear.Checked | optListingIncludedYear.Checked | optListingNotIncludedYear.Checked)
			{
				frmRPViewerReport2.strReportSubTitle = "[Unofficial] (" + Strings.Format(dtpFrom.Value, "yyyy") + ")";
			}
			else
			{
				frmRPViewerReport2.strReportSubTitle = "[Unofficial] (" + Strings.Format(dtpFrom.Value, "MM/dd/yyyy") + "-" + Strings.Format(dtpTo.Value, "MM/dd/yyyy") + ")";
			}
			if (optListing.Checked | optListingIncluded.Checked | optListingNotIncluded.Checked)
			{
				frmRPViewerReport2.strReportArraySql[0] = "SELECT employee_code, company_id, last_name, first_name, middle_name, suffix, atm_no, [date], [type], eemr, salary, cola, mwe, region, department, company_position, grouping_name, department_code FROM (SELECT ROW_NUMBER() OVER (PARTITION BY employee_code ORDER BY [date] DESC ) AS ranking, employee_code, [date], CASE [type] WHEN 'M' THEN 'Monthly' WHEN 'D' THEN 'Daily' END AS type, eemr, salary, cola, CASE mwe WHEN 'Y' THEN 'Yes' WHEN 'N' THEN 'No' END AS mwe, region, Department.name AS department, company_position, Grouping.name AS grouping_name, Department.code AS department_code FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code INNER JOIN Grouping ON Employee_Salary_Rate.grouping_code = Grouping.code WHERE Employee_Salary_Rate.[date] <= '" + Strings.Format(dtpTo.Value, "MM/dd/yyyy") + "') AS Employee_Salary_Rate INNER JOIN Employee ON Employee_Salary_Rate.employee_code = Employee.code WHERE ranking = 1 ";
				frmRPViewerReport2.strReportArrayTable[0] = "Employee_Salary_Rate";
				frmRPViewerReport2.strReportArraySql[1] = text;
				if (optDay.Checked)
				{
					frmRPViewerReport2.strReportType = "LISTING";
					frmRPViewerReport2.strReportArrayTable[1] = "RPManagementIncentive";
				}
				else
				{
					frmRPViewerReport2.strReportType = "LISTING YEAR";
					frmRPViewerReport2.strReportArrayTable[1] = "RPManagementIncentiveYear";
				}
				frmRPViewerReport2.dblReportArrayNumber = 1m;
			}
			else if (optListingYear.Checked | optListingIncludedYear.Checked | optListingNotIncludedYear.Checked)
			{
				frmRPViewerReport2.strReportArraySql[0] = "SELECT employee_code, company_id, last_name, first_name, middle_name, suffix, atm_no, [date], [type], eemr, salary, cola, mwe, region, department, company_position, grouping_name, department_code FROM (SELECT ROW_NUMBER() OVER (PARTITION BY employee_code ORDER BY [date] DESC ) AS ranking, employee_code, [date], CASE [type] WHEN 'M' THEN 'Monthly' WHEN 'D' THEN 'Daily' END AS type, eemr, salary, cola, CASE mwe WHEN 'Y' THEN 'Yes' WHEN 'N' THEN 'No' END AS mwe, region, Department.name AS department, company_position, Grouping.name AS grouping_name, Department.code AS department_code FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code INNER JOIN Grouping ON Employee_Salary_Rate.grouping_code = Grouping.code WHERE Employee_Salary_Rate.[date] <= '" + Strings.Format(dtpTo.Value, "MM/dd/yyyy") + "') AS Employee_Salary_Rate INNER JOIN Employee ON Employee_Salary_Rate.employee_code = Employee.code WHERE ranking = 1 ";
				frmRPViewerReport2.strReportArrayTable[0] = "Employee_Salary_Rate";
				frmRPViewerReport2.strReportArraySql[1] = text;
				frmRPViewerReport2.strReportType = "LISTING WHOLE YEAR";
				frmRPViewerReport2.strReportArrayTable[1] = "RPManagementIncentiveYear";
				frmRPViewerReport2.dblReportArrayNumber = 1m;
			}
			else if (optPayslip.Checked)
			{
				frmRPViewerReport2.strReportType = "PAYSLIP";
				frmRPViewerReport2.strReportArraySql[0] = "SELECT employee_code, company_id, last_name, first_name, middle_name, suffix, atm_no, [date], [type], eemr, salary, cola, mwe, region, department, company_position, grouping_name, department_code FROM (SELECT ROW_NUMBER() OVER (PARTITION BY employee_code ORDER BY [date] DESC ) AS ranking, employee_code, [date], CASE [type] WHEN 'M' THEN 'Monthly' WHEN 'D' THEN 'Daily' END AS type, eemr, salary, cola, CASE mwe WHEN 'Y' THEN 'Yes' WHEN 'N' THEN 'No' END AS mwe, region, Department.name AS department, company_position, Grouping.name AS grouping_name, Department.code AS department_code FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code INNER JOIN Grouping ON Employee_Salary_Rate.grouping_code = Grouping.code WHERE Employee_Salary_Rate.[date] <= '" + Strings.Format(dtpTo.Value, "MM/dd/yyyy") + "') AS Employee_Salary_Rate INNER JOIN Employee ON Employee_Salary_Rate.employee_code = Employee.code WHERE ranking = 1 ";
				frmRPViewerReport2.strReportArrayTable[0] = "Employee_Salary_Rate";
				frmRPViewerReport2.strReportArraySql[1] = text;
				frmRPViewerReport2.strReportArrayTable[1] = "RPManagementIncentive";
				frmRPViewerReport2.strReportArraySql[2] = "SELECT Company_Policy.code, Company_Policy.show_er_contribution, Company_Policy.show_monthly_salary, Company_Policy.monthly_salary_include_adjustment, Company_Profile.picture_path FROM Company_Policy INNER JOIN Company_Profile On Company_Policy.code = Company_Profile.code";
				frmRPViewerReport2.strReportArrayTable[2] = "Company_Policy";
				frmRPViewerReport2.dblReportArrayNumber = 2m;
			}
			else
			{
				frmRPViewerReport2.strReportType = "PAYSLIP HORIZONTAL";
				frmRPViewerReport2.strReportArraySql[0] = "SELECT employee_code, company_id, last_name, first_name, middle_name, suffix, atm_no, [date], [type], eemr, salary, cola, mwe, region, department, company_position, grouping_name, department_code FROM (SELECT ROW_NUMBER() OVER (PARTITION BY employee_code ORDER BY [date] DESC ) AS ranking, employee_code, [date], CASE [type] WHEN 'M' THEN 'Monthly' WHEN 'D' THEN 'Daily' END AS type, eemr, salary, cola, CASE mwe WHEN 'Y' THEN 'Yes' WHEN 'N' THEN 'No' END AS mwe, region, Department.name AS department, company_position, Grouping.name AS grouping_name, Department.code AS department_code FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code INNER JOIN Grouping ON Employee_Salary_Rate.grouping_code = Grouping.code WHERE Employee_Salary_Rate.[date] <= '" + Strings.Format(dtpTo.Value, "MM/dd/yyyy") + "') AS Employee_Salary_Rate INNER JOIN Employee ON Employee_Salary_Rate.employee_code = Employee.code WHERE ranking = 1 ";
				frmRPViewerReport2.strReportArrayTable[0] = "Employee_Salary_Rate";
				frmRPViewerReport2.strReportArraySql[1] = text;
				frmRPViewerReport2.strReportArrayTable[1] = "RPManagementIncentive";
				frmRPViewerReport2.strReportArraySql[2] = "SELECT Company_Policy.code, Company_Policy.show_er_contribution, Company_Policy.show_monthly_salary, Company_Policy.monthly_salary_include_adjustment, Company_Profile.picture_path FROM Company_Policy INNER JOIN Company_Profile On Company_Policy.code = Company_Profile.code";
				frmRPViewerReport2.strReportArrayTable[2] = "Company_Policy";
				frmRPViewerReport2.dblReportArrayNumber = 2m;
			}
			if (!optListingExcel.Checked)
			{
				frmRPViewerReport2.strFormType = "REPORT";
				frmRPViewerReport2.blnNeedRunSQL = true;
				frmRPViewerReport2.Show();
				frmRPViewerReport2.ProcessReport();
			}
		}
		else
		{
			Enabled = true;
			modMessages.NoRecordInfo();
		}
		Enabled = true;
	}

	private void btnSVPath_Click(object sender, EventArgs e)
	{
		sdlgFile.FileName = "MI_" + Strings.Format(dtpTo.Value, "yyyyMMdd") + ".xls";
		if (sdlgFile.ShowDialog() == DialogResult.OK)
		{
			new FileInfo(sdlgFile.FileName);
			txtFilePath.Text = sdlgFile.FileName;
		}
	}

	private void dtpFrom_ValueChanged(object sender, EventArgs e)
	{
		if (!dtpTo.Enabled)
		{
			dtpTo.Value = dtpFrom.Value;
		}
	}

	private void frmRPManagementIncentive_Load(object sender, EventArgs e)
	{
		dtpFrom.Value = DateAndTime.Now;
		dtpTo.Value = DateAndTime.Now;
	}

	private void optListing_CheckedChanged(object sender, EventArgs e)
	{
		if (optListingExcel.Checked)
		{
			txtFilePath.Enabled = true;
			btnSVPath.Enabled = true;
		}
		else
		{
			txtFilePath.Enabled = false;
			txtFilePath.Clear();
			btnSVPath.Enabled = false;
		}
		if (optListing.Checked | optListingIncluded.Checked | optListingNotIncluded.Checked)
		{
			optYear.Enabled = true;
			optDay.Enabled = true;
			dtpTo.Enabled = true;
		}
		else if (optListingYear.Checked | optListingIncludedYear.Checked | optListingNotIncludedYear.Checked)
		{
			optYear.Enabled = true;
			optDay.Enabled = false;
			optYear.Checked = true;
			dtpTo.Value = dtpFrom.Value;
			dtpTo.Enabled = false;
		}
		else
		{
			optYear.Enabled = false;
			optDay.Enabled = true;
			optDay.Checked = true;
			dtpTo.Enabled = true;
		}
	}

	private void optDay_CheckedChanged(object sender, EventArgs e)
	{
		if (optDay.Checked)
		{
			dtpFrom.CustomFormat = "MM/dd/yyyy";
			dtpTo.CustomFormat = "MM/dd/yyyy";
		}
		else
		{
			dtpFrom.CustomFormat = "yyyy";
			dtpTo.CustomFormat = "yyyy";
		}
	}
}
