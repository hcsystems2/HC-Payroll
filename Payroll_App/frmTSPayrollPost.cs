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
using Payroll_App.My.Resources;

namespace Payroll_App;

[DesignerGenerated]
public class frmTSPayrollPost : frmAUD
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("nudOtherYear")]
	private ccNumericUpDown _nudOtherYear;

	[CompilerGenerated]
	[AccessedThroughProperty("nudOtherMonth")]
	private ccNumericUpDown _nudOtherMonth;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDateRange")]
	private Label _lblDateRange;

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
	[AccessedThroughProperty("grpPayslip")]
	private GroupBox _grpPayslip;

	[CompilerGenerated]
	[AccessedThroughProperty("lblIssuedPayslipData")]
	private Label _lblIssuedPayslipData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblIssuedPayslip")]
	private Label _lblIssuedPayslip;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNoofEmployeeData")]
	private Label _lblNoofEmployeeData;

	[CompilerGenerated]
	[AccessedThroughProperty("btnReview")]
	private Button _btnReview;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFormNumber")]
	private Label _lblFormNumber;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNoofEmployee")]
	private Label _lblNoofEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("btnNoPayslipIssued")]
	private Button _btnNoPayslipIssued;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRPCalendarYearPostedPeriod")]
	private Button _btnRPCalendarYearPostedPeriod;

	[CompilerGenerated]
	[AccessedThroughProperty("picStatus")]
	private PictureBox _picStatus;

	private bool blnPass;

	private DateTime datGlobeBeginSelection;

	private DateTime datGlobeEndSelection;

	private DateTime datGlobeGetStartingYearFromCheckPeriod;

	private string strCompanyPeriodSchedule;

	private int intCompanyPeriodMonth;

	private int intCompanyPeriodDay;

	private int intGlobeSelectedPeriodMonth;

	private int intGlobeSelectedPeriodYear;

	private SqlDataAdapter myDAGrid;

	private DataSet myDSGrid;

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

	internal virtual Label lblDateRange
	{
		[CompilerGenerated]
		get
		{
			return _lblDateRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDateRange = value;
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

	internal virtual GroupBox grpPayslip
	{
		[CompilerGenerated]
		get
		{
			return _grpPayslip;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpPayslip = value;
		}
	}

	internal virtual Label lblIssuedPayslipData
	{
		[CompilerGenerated]
		get
		{
			return _lblIssuedPayslipData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = lblIssuedPayslipData_Click;
			Label label = _lblIssuedPayslipData;
			if (label != null)
			{
				label.Click -= value2;
			}
			_lblIssuedPayslipData = value;
			label = _lblIssuedPayslipData;
			if (label != null)
			{
				label.Click += value2;
			}
		}
	}

	internal virtual Label lblIssuedPayslip
	{
		[CompilerGenerated]
		get
		{
			return _lblIssuedPayslip;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblIssuedPayslip = value;
		}
	}

	internal virtual Label lblNoofEmployeeData
	{
		[CompilerGenerated]
		get
		{
			return _lblNoofEmployeeData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNoofEmployeeData = value;
		}
	}

	protected virtual Button btnReview
	{
		[CompilerGenerated]
		get
		{
			return _btnReview;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnInquire_Click;
			Button button = _btnReview;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnReview = value;
			button = _btnReview;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Label lblFormNumber
	{
		[CompilerGenerated]
		get
		{
			return _lblFormNumber;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblFormNumber = value;
		}
	}

	internal virtual Label lblNoofEmployee
	{
		[CompilerGenerated]
		get
		{
			return _lblNoofEmployee;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNoofEmployee = value;
		}
	}

	protected virtual Button btnNoPayslipIssued
	{
		[CompilerGenerated]
		get
		{
			return _btnNoPayslipIssued;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnNoPayslipIssued_Click;
			Button button = _btnNoPayslipIssued;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnNoPayslipIssued = value;
			button = _btnNoPayslipIssued;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	protected virtual Button btnRPCalendarYearPostedPeriod
	{
		[CompilerGenerated]
		get
		{
			return _btnRPCalendarYearPostedPeriod;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRPCalendarYearPostedPeriod_Click;
			Button button = _btnRPCalendarYearPostedPeriod;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRPCalendarYearPostedPeriod = value;
			button = _btnRPCalendarYearPostedPeriod;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual PictureBox picStatus
	{
		[CompilerGenerated]
		get
		{
			return _picStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_picStatus = value;
		}
	}

	public frmTSPayrollPost()
	{
		Load += frmTSPayrollPost_Load;
		myDAGrid = new SqlDataAdapter();
		myDSGrid = new DataSet();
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
		this._picStatus = new System.Windows.Forms.PictureBox();
		this._nudOtherYear = new Payroll_App.ccNumericUpDown();
		this._nudOtherMonth = new Payroll_App.ccNumericUpDown();
		this._lblDateRangeData = new System.Windows.Forms.Label();
		this._btnReview = new System.Windows.Forms.Button();
		this._lblDateRange = new System.Windows.Forms.Label();
		this._lblPeriod = new System.Windows.Forms.Label();
		this._lblYear = new System.Windows.Forms.Label();
		this._grpPayslip = new System.Windows.Forms.GroupBox();
		this._lblIssuedPayslipData = new System.Windows.Forms.Label();
		this._lblIssuedPayslip = new System.Windows.Forms.Label();
		this._lblNoofEmployeeData = new System.Windows.Forms.Label();
		this._lblNoofEmployee = new System.Windows.Forms.Label();
		this._lblFormNumber = new System.Windows.Forms.Label();
		this._btnNoPayslipIssued = new System.Windows.Forms.Button();
		this._btnRPCalendarYearPostedPeriod = new System.Windows.Forms.Button();
		this._pnlData.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._picStatus).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._nudOtherYear).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._nudOtherMonth).BeginInit();
		this._grpPayslip.SuspendLayout();
		base.SuspendLayout();
		this.btnAdd.Enabled = false;
		this.btnAdd.FlatAppearance.BorderSize = 0;
		this.btnAdd.Location = new System.Drawing.Point(175, 261);
		this.btnAdd.TabIndex = 4;
		this.btnAdd.Text = "&POST";
		this.btnUpdate.FlatAppearance.BorderSize = 0;
		this.btnUpdate.Location = new System.Drawing.Point(278, 221);
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.TabStop = false;
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(363, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(334, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(316, 25);
		this.btnTitle.Text = " PAYROLL POSTING";
		this.btnDelete.Enabled = false;
		this.btnDelete.FlatAppearance.BorderSize = 0;
		this.btnDelete.Location = new System.Drawing.Point(12, 260);
		this.btnDelete.TabIndex = 5;
		this.btnDelete.Text = "&UNPOST";
		this.btnDelete.Visible = true;
		this.btnF2.FlatAppearance.BorderSize = 0;
		this.btnF2.Location = new System.Drawing.Point(254, 13);
		this.btnF2.Visible = false;
		this.btnF5.FlatAppearance.BorderSize = 0;
		this.btnF5.Location = new System.Drawing.Point(161, 13);
		this.btnF5.Visible = false;
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._picStatus);
		this._pnlData.Controls.Add(this._nudOtherYear);
		this._pnlData.Controls.Add(this._nudOtherMonth);
		this._pnlData.Controls.Add(this._lblDateRangeData);
		this._pnlData.Controls.Add(this._btnReview);
		this._pnlData.Controls.Add(this._lblDateRange);
		this._pnlData.Controls.Add(this._lblPeriod);
		this._pnlData.Controls.Add(this._lblYear);
		this._pnlData.Location = new System.Drawing.Point(12, 60);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(374, 99);
		this._pnlData.TabIndex = 0;
		this._picStatus.BackColor = System.Drawing.Color.White;
		this._picStatus.BackgroundImage = Payroll_App.My.Resources.Resources.Official_Worker;
		this._picStatus.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._picStatus.Cursor = System.Windows.Forms.Cursors.Hand;
		this._picStatus.Location = new System.Drawing.Point(299, 42);
		this._picStatus.Name = "picStatus";
		this._picStatus.Size = new System.Drawing.Size(48, 48);
		this._picStatus.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this._picStatus.TabIndex = 394;
		this._picStatus.TabStop = false;
		this._nudOtherYear.ForeColor = System.Drawing.Color.Black;
		this._nudOtherYear.Location = new System.Drawing.Point(92, 12);
		this._nudOtherYear.Maximum = new decimal(new int[4] { 2050, 0, 0, 0 });
		this._nudOtherYear.Minimum = new decimal(new int[4] { 2016, 0, 0, 0 });
		this._nudOtherYear.Name = "nudOtherYear";
		this._nudOtherYear.Size = new System.Drawing.Size(61, 20);
		this._nudOtherYear.TabIndex = 0;
		this._nudOtherYear.Value = new decimal(new int[4] { 2050, 0, 0, 0 });
		this._nudOtherMonth.ForeColor = System.Drawing.Color.Black;
		this._nudOtherMonth.Location = new System.Drawing.Point(248, 12);
		this._nudOtherMonth.Maximum = new decimal(new int[4] { 12, 0, 0, 0 });
		this._nudOtherMonth.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this._nudOtherMonth.Name = "nudOtherMonth";
		this._nudOtherMonth.Size = new System.Drawing.Size(36, 20);
		this._nudOtherMonth.TabIndex = 1;
		this._nudOtherMonth.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		this._lblDateRangeData.BackColor = System.Drawing.Color.White;
		this._lblDateRangeData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblDateRangeData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDateRangeData.ForeColor = System.Drawing.Color.Black;
		this._lblDateRangeData.Location = new System.Drawing.Point(19, 57);
		this._lblDateRangeData.Name = "lblDateRangeData";
		this._lblDateRangeData.Size = new System.Drawing.Size(265, 23);
		this._lblDateRangeData.TabIndex = 91;
		this._lblDateRangeData.Text = "NEW";
		this._lblDateRangeData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._btnReview.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnReview.FlatAppearance.BorderSize = 0;
		this._btnReview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnReview.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnReview.ForeColor = System.Drawing.Color.Black;
		this._btnReview.Location = new System.Drawing.Point(290, 12);
		this._btnReview.Name = "btnReview";
		this._btnReview.Size = new System.Drawing.Size(66, 25);
		this._btnReview.TabIndex = 2;
		this._btnReview.Text = "RE&VIEW";
		this._btnReview.UseVisualStyleBackColor = false;
		this._lblDateRange.BackColor = System.Drawing.Color.Transparent;
		this._lblDateRange.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDateRange.ForeColor = System.Drawing.Color.Black;
		this._lblDateRange.Location = new System.Drawing.Point(19, 39);
		this._lblDateRange.Name = "lblDateRange";
		this._lblDateRange.Size = new System.Drawing.Size(265, 16);
		this._lblDateRange.TabIndex = 102;
		this._lblDateRange.Text = "Date Range";
		this._lblDateRange.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
		this._grpPayslip.Controls.Add(this._lblIssuedPayslipData);
		this._grpPayslip.Controls.Add(this._lblIssuedPayslip);
		this._grpPayslip.Controls.Add(this._lblNoofEmployeeData);
		this._grpPayslip.Controls.Add(this._lblNoofEmployee);
		this._grpPayslip.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpPayslip.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpPayslip.Location = new System.Drawing.Point(12, 165);
		this._grpPayslip.Name = "grpPayslip";
		this._grpPayslip.Size = new System.Drawing.Size(243, 90);
		this._grpPayslip.TabIndex = 1;
		this._grpPayslip.TabStop = false;
		this._grpPayslip.Text = "Month Detail";
		this._lblIssuedPayslipData.BackColor = System.Drawing.Color.White;
		this._lblIssuedPayslipData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblIssuedPayslipData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblIssuedPayslipData.ForeColor = System.Drawing.Color.Black;
		this._lblIssuedPayslipData.Location = new System.Drawing.Point(140, 56);
		this._lblIssuedPayslipData.Name = "lblIssuedPayslipData";
		this._lblIssuedPayslipData.Size = new System.Drawing.Size(86, 23);
		this._lblIssuedPayslipData.TabIndex = 109;
		this._lblIssuedPayslipData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblIssuedPayslip.BackColor = System.Drawing.Color.White;
		this._lblIssuedPayslip.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblIssuedPayslip.ForeColor = System.Drawing.Color.Black;
		this._lblIssuedPayslip.Location = new System.Drawing.Point(16, 52);
		this._lblIssuedPayslip.Name = "lblIssuedPayslip";
		this._lblIssuedPayslip.Size = new System.Drawing.Size(118, 31);
		this._lblIssuedPayslip.TabIndex = 108;
		this._lblIssuedPayslip.Text = "No. of Employee With Complete Payslip";
		this._lblIssuedPayslip.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblNoofEmployeeData.BackColor = System.Drawing.Color.White;
		this._lblNoofEmployeeData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblNoofEmployeeData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNoofEmployeeData.ForeColor = System.Drawing.Color.Black;
		this._lblNoofEmployeeData.Location = new System.Drawing.Point(140, 24);
		this._lblNoofEmployeeData.Name = "lblNoofEmployeeData";
		this._lblNoofEmployeeData.Size = new System.Drawing.Size(86, 23);
		this._lblNoofEmployeeData.TabIndex = 107;
		this._lblNoofEmployeeData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblNoofEmployee.BackColor = System.Drawing.Color.White;
		this._lblNoofEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNoofEmployee.ForeColor = System.Drawing.Color.Black;
		this._lblNoofEmployee.Location = new System.Drawing.Point(17, 23);
		this._lblNoofEmployee.Name = "lblNoofEmployee";
		this._lblNoofEmployee.Size = new System.Drawing.Size(104, 24);
		this._lblNoofEmployee.TabIndex = 106;
		this._lblNoofEmployee.Text = "No. of Employee";
		this._lblNoofEmployee.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblFormNumber.BackColor = System.Drawing.Color.White;
		this._lblFormNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblFormNumber.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFormNumber.ForeColor = System.Drawing.Color.Black;
		this._lblFormNumber.Location = new System.Drawing.Point(264, 260);
		this._lblFormNumber.Name = "lblFormNumber";
		this._lblFormNumber.Size = new System.Drawing.Size(86, 23);
		this._lblFormNumber.TabIndex = 111;
		this._lblFormNumber.Text = "NEW";
		this._lblFormNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblFormNumber.Visible = false;
		this._btnNoPayslipIssued.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnNoPayslipIssued.Enabled = false;
		this._btnNoPayslipIssued.FlatAppearance.BorderSize = 0;
		this._btnNoPayslipIssued.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnNoPayslipIssued.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnNoPayslipIssued.ForeColor = System.Drawing.Color.Black;
		this._btnNoPayslipIssued.Location = new System.Drawing.Point(264, 179);
		this._btnNoPayslipIssued.Name = "btnNoPayslipIssued";
		this._btnNoPayslipIssued.Size = new System.Drawing.Size(120, 25);
		this._btnNoPayslipIssued.TabIndex = 2;
		this._btnNoPayslipIssued.Text = "&NO PAYSLIP ISSUED";
		this._btnNoPayslipIssued.UseVisualStyleBackColor = false;
		this._btnRPCalendarYearPostedPeriod.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRPCalendarYearPostedPeriod.FlatAppearance.BorderSize = 0;
		this._btnRPCalendarYearPostedPeriod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRPCalendarYearPostedPeriod.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRPCalendarYearPostedPeriod.ForeColor = System.Drawing.Color.Black;
		this._btnRPCalendarYearPostedPeriod.Location = new System.Drawing.Point(264, 212);
		this._btnRPCalendarYearPostedPeriod.Name = "btnRPCalendarYearPostedPeriod";
		this._btnRPCalendarYearPostedPeriod.Size = new System.Drawing.Size(120, 41);
		this._btnRPCalendarYearPostedPeriod.TabIndex = 3;
		this._btnRPCalendarYearPostedPeriod.Text = "&CALENDAR YEAR POSTED PERIOD";
		this._btnRPCalendarYearPostedPeriod.UseVisualStyleBackColor = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(400, 300);
		base.Controls.Add(this._btnNoPayslipIssued);
		base.Controls.Add(this._grpPayslip);
		base.Controls.Add(this._pnlData);
		base.Controls.Add(this._lblFormNumber);
		base.Controls.Add(this._btnRPCalendarYearPostedPeriod);
		base.Name = "frmTSPayrollPost";
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnF5, 0);
		base.Controls.SetChildIndex(this.btnF2, 0);
		base.Controls.SetChildIndex(this.btnUpdate, 0);
		base.Controls.SetChildIndex(this._btnRPCalendarYearPostedPeriod, 0);
		base.Controls.SetChildIndex(this._lblFormNumber, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this._grpPayslip, 0);
		base.Controls.SetChildIndex(this._btnNoPayslipIssued, 0);
		base.Controls.SetChildIndex(this.btnAdd, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this.btnDelete, 0);
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._picStatus).EndInit();
		((System.ComponentModel.ISupportInitialize)this._nudOtherYear).EndInit();
		((System.ComponentModel.ISupportInitialize)this._nudOtherMonth).EndInit();
		this._grpPayslip.ResumeLayout(false);
		base.ResumeLayout(false);
	}

	private void GridFill()
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[3];
		myDAGrid = new SqlDataAdapter("SELECT code FROM Employee WHERE code = 0", selectConnection);
		myDAGrid.Fill(myDSGrid, "Employee");
		array[0] = myDSGrid.Tables[0].Columns["code"];
		myDSGrid.Tables[0].PrimaryKey = array;
	}

	private void ClearPayslipInfo()
	{
		lblNoofEmployeeData.Text = "";
		lblIssuedPayslipData.Text = "";
		btnAdd.Enabled = false;
		btnDelete.Enabled = false;
		btnNoPayslipIssued.Enabled = false;
		btnRPCalendarYearPostedPeriod.Enabled = false;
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
		intGlobeSelectedPeriodMonth = num;
		intGlobeSelectedPeriodYear = num2;
		string left = strCompanyPeriodSchedule;
		checked
		{
			if (Operators.CompareString(left, "R", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left, "I", TextCompare: false) == 0)
				{
					int num3 = intCompanyPeriodMonth;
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
					num3 = intCompanyPeriodMonth;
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
					DateTime dateTime = (datGlobeBeginSelection = new DateTime(num2 + num5, month, intCompanyPeriodDay));
					datGlobeEndSelection = dateTime.AddMonths(1);
					datGlobeEndSelection = datGlobeEndSelection.AddDays(-1.0);
					int num9 = Convert.ToInt32(nudOtherMonth.Value);
					datGlobeGetStartingYearFromCheckPeriod = datGlobeBeginSelection;
					if (num9 != 1)
					{
						do
						{
							datGlobeGetStartingYearFromCheckPeriod = datGlobeGetStartingYearFromCheckPeriod.AddMonths(-1);
							num9--;
						}
						while (num9 != 1);
					}
				}
			}
			else
			{
				DateTime dateTime = (datGlobeBeginSelection = new DateTime(num2, num, 1));
				datGlobeEndSelection = dateTime.AddMonths(1);
				datGlobeEndSelection = datGlobeEndSelection.AddDays(-1.0);
			}
			lblDateRangeData.Text = Strings.Format(datGlobeBeginSelection, "MMMM dd, yyyy") + " - " + Strings.Format(datGlobeEndSelection, "MMMM dd, yyyy");
		}
	}

	private void CheckIssuedPayslip()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		SqlConnection sqlConnection2 = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand2 = new SqlCommand();
		SqlConnection sqlConnection3 = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand3 = new SqlCommand();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		_ = new object[1];
		myDSGrid.Clear();
		GridFill();
		DataTable dataTable = myDSGrid.Tables["Employee"];
		_ = "SELECT code, RTRIM(RTRIM(last_name) + ', ' + RTRIM(first_name) + ' ' + RTRIM(middle_name) + ' ' + RTRIM(suffix)) AS name FROM Employee WHERE code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE status = 'O' AND '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' <= end_date  AND '" + Strings.Format(datGlobeEndSelection, "MM/dd/yyyy") + "' >= [start_date]) ORDER BY name";
		_ = "SELECT COUNT(*) FROM Employee WHERE code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE status = 'O' AND '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' <= end_date  AND '" + Strings.Format(datGlobeEndSelection, "MM/dd/yyyy") + "' >= [start_date])";
		checked
		{
			num2 = (int)DateAndTime.DateDiff(DateInterval.Day, datGlobeBeginSelection, datGlobeEndSelection.AddDays(1.0));
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlConnection2.Open();
			sqlCommand2.Connection = sqlConnection2;
			sqlConnection3.Open();
			sqlCommand3.Connection = sqlConnection3;
			sqlCommand.CommandText = "SELECT COUNT(*) FROM Employee WHERE code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE status = 'O' AND '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' <= end_date  AND '" + Strings.Format(datGlobeEndSelection, "MM/dd/yyyy") + "' >= [start_date])";
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				lblNoofEmployeeData.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)), "0");
				num5 = Conversions.ToInteger(sqlDataReader.GetValue(0));
			}
			else
			{
				lblNoofEmployeeData.Text = "0";
				num5 = 0;
			}
			sqlDataReader.Close();
			num6 = 0;
			sqlCommand.CommandText = "SELECT code FROM Employee WHERE code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE status = 'O' AND '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' <= end_date  AND '" + Strings.Format(datGlobeEndSelection, "MM/dd/yyyy") + "' >= [start_date])";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				DateTime dateTime = default;
				DateTime t = default;
				do
				{
					sqlCommand3.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT start_date, end_date FROM Employee_Employment WHERE status = 'O' AND employee_code = ", sqlDataReader.GetValue(0)), " AND '"), Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy")), "' <= end_date  AND '"), Strings.Format(datGlobeEndSelection, "MM/dd/yyyy")), "' >= [start_date]"));
					SqlDataReader sqlDataReader2 = sqlCommand3.ExecuteReader();
					if (sqlDataReader2.Read())
					{
						dateTime = Conversions.ToDate(sqlDataReader2.GetValue(0));
						do
						{
							t = Conversions.ToDate(sqlDataReader2.GetValue(1));
						}
						while (sqlDataReader2.Read());
					}
					sqlDataReader2.Close();
					if (DateTime.Compare(dateTime, datGlobeBeginSelection) < 0)
					{
						dateTime = datGlobeBeginSelection;
					}
					if (DateTime.Compare(t, datGlobeEndSelection) > 0)
					{
						t = datGlobeEndSelection;
					}
					num = (int)DateAndTime.DateDiff(DateInterval.Day, dateTime, t.AddDays(1.0));
					num3 = 0;
					sqlCommand2.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT from_date, to_date FROM Payslip WHERE '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' <= to_date  AND '" + Strings.Format(datGlobeEndSelection, "MM/dd/yyyy") + "' >= from_date AND payslip_no IN (SELECT payslip_no FROM PaySlip_Detail WHERE employee_code = ", sqlDataReader.GetValue(0)), ")"));
					SqlDataReader sqlDataReader3 = sqlCommand2.ExecuteReader();
					if (sqlDataReader3.Read())
					{
						do
						{
							DateTime date = ((!Operators.ConditionalCompareObjectLess(sqlDataReader3.GetValue(0), datGlobeBeginSelection, TextCompare: false)) ? Conversions.ToDate(sqlDataReader3.GetValue(0)) : datGlobeBeginSelection);
							num4 = (int)DateAndTime.DateDiff(DateInterval.Day, date, ((!Operators.ConditionalCompareObjectGreater(sqlDataReader3.GetValue(1), datGlobeEndSelection, TextCompare: false)) ? Conversions.ToDate(sqlDataReader3.GetValue(1)) : datGlobeEndSelection).AddDays(1.0));
							num3 += num4;
						}
						while (sqlDataReader3.Read());
						if (num2 != num)
						{
							if (num <= num3)
							{
								num6++;
								DataRow dataRow = dataTable.NewRow();
								dataRow["code"] = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0));
								dataTable.Rows.Add(dataRow);
							}
						}
						else if (num2 == num3)
						{
							num6++;
							DataRow dataRow = dataTable.NewRow();
							dataRow["code"] = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0));
							dataTable.Rows.Add(dataRow);
						}
					}
					sqlDataReader3.Close();
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			sqlConnection3.Close();
			sqlConnection2.Close();
			sqlConnection.Close();
			if (num6 == 0)
			{
				lblIssuedPayslipData.Text = "0";
			}
			else
			{
				lblIssuedPayslipData.Text = Conversions.ToString(num6);
			}
			if (num5 == num6)
			{
				btnAdd.Enabled = true;
				btnAdd.Visible = true;
			}
			else
			{
				btnAdd.Enabled = false;
				btnAdd.Visible = true;
			}
		}
	}

	public override void ProcessAdd()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string text = "";
		string text2 = "";
		blnPass = true;
		Enabled = false;
		ValidateData();
		myConnection.Open();
		sqlCommand.Connection = myConnection;
		if (intGlobeSelectedPeriodYear == 12)
		{
			sqlCommand.CommandText = "SELECT COUNT(*) FROM Payroll_Posting WHERE period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear) + " AND period_month >= 1 AND period_month <= 11";
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read() && Operators.ConditionalCompareObjectNotEqual(sqlDataReader.GetValue(0), 11, TextCompare: false))
			{
				nudOtherMonth.Focus();
				modMessages.PayrollPostingDecemberError();
				blnPass = false;
			}
			sqlDataReader.Close();
		}
		if (blnPass)
		{
			sqlCommand.CommandText = "SELECT * FROM Payroll_Posting WHERE period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear) + " AND period_month = " + Conversions.ToString(intGlobeSelectedPeriodMonth);
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				nudOtherMonth.Focus();
				modMessages.ExistError("Posting Period");
				blnPass = false;
			}
			sqlDataReader.Close();
		}
		myConnection.Close();
		if (!blnPass)
		{
			Enabled = true;
		}
		else if (modMessages.PostMessage() == 1)
		{
			myConnection.Open();
			sqlCommand.Connection = myConnection;
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.CommandText = "INSERT INTO Payroll_Posting (period_year, period_month, from_date, to_date) VALUES (@period_year, @period_month, @from_date, @to_date); SELECT SCOPE_IDENTITY()";
			sqlCommand.Parameters.AddWithValue("@period_year", intGlobeSelectedPeriodYear);
			sqlCommand.Parameters.AddWithValue("@period_month", intGlobeSelectedPeriodMonth);
			sqlCommand.Parameters.AddWithValue("@from_date", datGlobeBeginSelection);
			sqlCommand.Parameters.AddWithValue("@to_date", datGlobeEndSelection);
			lblFormNumber.Text = Conversions.ToString(sqlCommand.ExecuteScalar());
			text = Strings.Format(intGlobeSelectedPeriodYear, "0000");
			text2 = Strings.Format(intGlobeSelectedPeriodMonth, "00");
			text += text2;
			modFunctions.AddProcess(strAccessForm, 1, new decimal(Conversions.ToInteger(text)), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneAddInfo();
			nudOtherYear.Focus();
		}
		else
		{
			Enabled = true;
		}
	}

	public override void ProcessDelete()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string text = "";
		string text2 = "";
		blnPass = true;
		Enabled = false;
		ValidateData();
		myConnection.Open();
		sqlCommand.Connection = myConnection;
		sqlCommand.CommandText = "SELECT * FROM Payroll_Posting WHERE period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear) + " AND period_month = " + Conversions.ToString(intGlobeSelectedPeriodMonth);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (!sqlDataReader.Read())
		{
			blnPass = false;
			modMessages.NotExistError("Posting Period ");
			nudOtherYear.Focus();
		}
		sqlDataReader.Close();
		if (blnPass & (intGlobeSelectedPeriodMonth != 12))
		{
			sqlCommand.CommandText = "SELECT * FROM Payroll_Posting WHERE period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear) + " AND period_month = 12";
			SqlDataReader sqlDataReader2 = sqlCommand.ExecuteReader();
			if (sqlDataReader2.Read())
			{
				blnPass = false;
				modMessages.PayrollPostingDecemberExistError();
				nudOtherYear.Focus();
			}
			sqlDataReader2.Close();
		}
		myConnection.Close();
		if (!blnPass)
		{
			Enabled = true;
		}
		else if (modMessages.UnpostMessage() == 1)
		{
			myConnection.Open();
			sqlCommand.Connection = myConnection;
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.CommandText = "DELETE Payroll_Posting WHERE period_year = @period_year AND period_month = @period_month";
			sqlCommand.Parameters.AddWithValue("@period_year", intGlobeSelectedPeriodYear);
			sqlCommand.Parameters.AddWithValue("@period_month", intGlobeSelectedPeriodMonth);
			sqlCommand.ExecuteNonQuery();
			text = Strings.Format(intGlobeSelectedPeriodYear, "0000");
			text2 = Strings.Format(intGlobeSelectedPeriodMonth, "00");
			text += text2;
			modFunctions.AddProcess(strAccessForm, 2, new decimal(Conversions.ToInteger(text)), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneDeleteInfo();
			ClearPayslipInfo();
			nudOtherYear.Focus();
		}
		else
		{
			Enabled = true;
		}
	}

	private void ValidateData()
	{
		DateTime dateTime = datGlobeBeginSelection;
		while (DateTime.Compare(dateTime, datGlobeEndSelection) <= 0)
		{
			if (modFunctions.DeterminePost(dateTime))
			{
				modMessages.PostStyle2Error(dateTime);
				blnPass = false;
				break;
			}
			dateTime = dateTime.AddDays(1.0);
		}
	}

	public override void FormKeyDown(KeyEventArgs e)
	{
		if (e.KeyCode == Keys.F5)
		{
			PressF5();
		}
		else if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmTSPayrollPost_Load(object sender, EventArgs e)
	{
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
			strCompanyPeriodSchedule = Conversions.ToString(sqlDataReader.GetValue(0));
			intCompanyPeriodMonth = Conversions.ToInteger(sqlDataReader.GetValue(1));
			intCompanyPeriodDay = Conversions.ToInteger(sqlDataReader.GetValue(2));
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		CheckPeriod();
	}

	private void nudOtherMonth_ValueChanged(object sender, EventArgs e)
	{
		CheckPeriod();
		ClearPayslipInfo();
	}

	private void nudOtherYear_ValueChanged(object sender, EventArgs e)
	{
		CheckPeriod();
		ClearPayslipInfo();
	}

	private void btnInquire_Click(object sender, EventArgs e)
	{
		CheckIssuedPayslip();
		btnNoPayslipIssued.Enabled = true;
		btnRPCalendarYearPostedPeriod.Enabled = true;
		btnDelete.Enabled = true;
	}

	private void btnNoPayslipIssued_Click(object sender, EventArgs e)
	{
		frmTSPayrollPostEmployee frmTSPayrollPostEmployee2 = new frmTSPayrollPostEmployee();
		AddOwnedForm(frmTSPayrollPostEmployee2);
		frmTSPayrollPostEmployee2.strEmploymentStatus = "O";
		frmTSPayrollPostEmployee2.datGlobeBeginSelection = datGlobeBeginSelection;
		frmTSPayrollPostEmployee2.datGlobeEndSelection = datGlobeEndSelection;
		frmTSPayrollPostEmployee2.intGlobeSelectedPeriodMonth = intGlobeSelectedPeriodMonth;
		frmTSPayrollPostEmployee2.intGlobeSelectedPeriodYear = intGlobeSelectedPeriodYear;
		frmTSPayrollPostEmployee2.Show();
		Hide();
	}

	private void btnRPCalendarYearPostedPeriod_Click(object sender, EventArgs e)
	{
		frmTSPayrollPostCalendarPeriod frmTSPayrollPostCalendarPeriod2 = new frmTSPayrollPostCalendarPeriod();
		AddOwnedForm(frmTSPayrollPostCalendarPeriod2);
		frmTSPayrollPostCalendarPeriod2.strEmploymentStatus = "O";
		frmTSPayrollPostCalendarPeriod2.intGlobeSelectedPeriodMonth = intGlobeSelectedPeriodMonth;
		frmTSPayrollPostCalendarPeriod2.intGlobeSelectedPeriodYear = intGlobeSelectedPeriodYear;
		frmTSPayrollPostCalendarPeriod2.Show();
		Hide();
	}

	private void lblIssuedPayslipData_Click(object sender, EventArgs e)
	{
		frmRPEmployeeMissing frmRPEmployeeMissing2 = new frmRPEmployeeMissing();
		AddOwnedForm(frmRPEmployeeMissing2);
		frmRPEmployeeMissing2.intGlobeMonth = Convert.ToInt32(nudOtherMonth.Value);
		frmRPEmployeeMissing2.intGlobeYear = Convert.ToInt32(nudOtherYear.Value);
		frmRPEmployeeMissing2.datGlobeBeginSelection = datGlobeBeginSelection;
		frmRPEmployeeMissing2.datGlobeEndSelection = datGlobeEndSelection;
		frmRPEmployeeMissing2.strType = "Official Payslip";
		frmRPEmployeeMissing2.myPayslipDSGrid = myDSGrid;
		frmRPEmployeeMissing2.strFormType = "Dialog";
		frmRPEmployeeMissing2.ShowDialog();
	}
}
