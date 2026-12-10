using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Payroll_App;

[DesignerGenerated]
public class frmTSOffPayslipDate : frmOK
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFrom")]
	private Label _lblFrom;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpFrom")]
	private DateTimePicker _dtpFrom;

	[CompilerGenerated]
	[AccessedThroughProperty("lblTo")]
	private Label _lblTo;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpTo")]
	private DateTimePicker _dtpTo;

	[CompilerGenerated]
	[AccessedThroughProperty("grpAccount")]
	private GroupBox _grpAccount;

	[CompilerGenerated]
	[AccessedThroughProperty("optPerDay")]
	private RadioButton _optPerDay;

	[CompilerGenerated]
	[AccessedThroughProperty("optMonthly")]
	private RadioButton _optMonthly;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlMonthly")]
	private Panel _pnlMonthly;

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
	[AccessedThroughProperty("pnlPerDay")]
	private Panel _pnlPerDay;

	[CompilerGenerated]
	[AccessedThroughProperty("grpType")]
	private GroupBox _grpType;

	[CompilerGenerated]
	[AccessedThroughProperty("optWhole")]
	private RadioButton _optWhole;

	[CompilerGenerated]
	[AccessedThroughProperty("opt2nd")]
	private RadioButton _opt2nd;

	[CompilerGenerated]
	[AccessedThroughProperty("opt1st")]
	private RadioButton _opt1st;

	[CompilerGenerated]
	[AccessedThroughProperty("optBoth")]
	private RadioButton _optBoth;

	[CompilerGenerated]
	[AccessedThroughProperty("nudOtherYear")]
	private ccNumericUpDown _nudOtherYear;

	[CompilerGenerated]
	[AccessedThroughProperty("nudOtherMonth")]
	private ccNumericUpDown _nudOtherMonth;

	private bool blnPass;

	private DateTime datBegin;

	private DateTime datEnd;

	private int intTaxPeriodYear;

	private int intTaxPeriodMonth;

	private DateTime datTaxStartPeriod;

	private DateTime datTaxEndPeriod;

	private int intShareYear;

	private int intShareMonth;

	private DateTime datShareBeginCalendarYear;

	private string strPeriodSchedule;

	private int intPeriodMonth;

	private int intPeriodDay;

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
			_dtpFrom = value;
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

	internal virtual RadioButton optPerDay
	{
		[CompilerGenerated]
		get
		{
			return _optPerDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optPerDay_CheckedChanged;
			RadioButton radioButton = _optPerDay;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optPerDay = value;
			radioButton = _optPerDay;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optMonthly
	{
		[CompilerGenerated]
		get
		{
			return _optMonthly;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optMonthly_CheckedChanged;
			RadioButton radioButton = _optMonthly;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optMonthly = value;
			radioButton = _optMonthly;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual Panel pnlMonthly
	{
		[CompilerGenerated]
		get
		{
			return _pnlMonthly;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlMonthly = value;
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

	internal virtual Panel pnlPerDay
	{
		[CompilerGenerated]
		get
		{
			return _pnlPerDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlPerDay = value;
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

	internal virtual RadioButton optWhole
	{
		[CompilerGenerated]
		get
		{
			return _optWhole;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optWhole_CheckedChanged;
			RadioButton radioButton = _optWhole;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optWhole = value;
			radioButton = _optWhole;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton opt2nd
	{
		[CompilerGenerated]
		get
		{
			return _opt2nd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = opt2nd_CheckedChanged;
			RadioButton radioButton = _opt2nd;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_opt2nd = value;
			radioButton = _opt2nd;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton opt1st
	{
		[CompilerGenerated]
		get
		{
			return _opt1st;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = opt1st_CheckedChanged;
			RadioButton radioButton = _opt1st;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_opt1st = value;
			radioButton = _opt1st;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optBoth
	{
		[CompilerGenerated]
		get
		{
			return _optBoth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optBoth_CheckedChanged;
			RadioButton radioButton = _optBoth;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optBoth = value;
			radioButton = _optBoth;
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

	public frmTSOffPayslipDate()
	{
		Load += frmTSPayslipDate_Load;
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
		this._grpType = new System.Windows.Forms.GroupBox();
		this._optWhole = new System.Windows.Forms.RadioButton();
		this._opt2nd = new System.Windows.Forms.RadioButton();
		this._opt1st = new System.Windows.Forms.RadioButton();
		this._pnlMonthly = new System.Windows.Forms.Panel();
		this._nudOtherYear = new Payroll_App.ccNumericUpDown();
		this._nudOtherMonth = new Payroll_App.ccNumericUpDown();
		this._lblDeMinimisBenefit = new System.Windows.Forms.Label();
		this._lblDateRangeData = new System.Windows.Forms.Label();
		this._lblPeriod = new System.Windows.Forms.Label();
		this._lblYear = new System.Windows.Forms.Label();
		this._grpAccount = new System.Windows.Forms.GroupBox();
		this._optBoth = new System.Windows.Forms.RadioButton();
		this._optPerDay = new System.Windows.Forms.RadioButton();
		this._optMonthly = new System.Windows.Forms.RadioButton();
		this._pnlPerDay = new System.Windows.Forms.Panel();
		this._dtpFrom = new System.Windows.Forms.DateTimePicker();
		this._lblFrom = new System.Windows.Forms.Label();
		this._dtpTo = new System.Windows.Forms.DateTimePicker();
		this._lblTo = new System.Windows.Forms.Label();
		this._pnlData.SuspendLayout();
		this._grpType.SuspendLayout();
		this._pnlMonthly.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._nudOtherYear).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._nudOtherMonth).BeginInit();
		this._grpAccount.SuspendLayout();
		this._pnlPerDay.SuspendLayout();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(508, 248);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(564, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(535, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(517, 25);
		this.btnTitle.Text = "UNOFFICIAL PAYSLIP";
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._grpType);
		this._pnlData.Controls.Add(this._pnlMonthly);
		this._pnlData.Controls.Add(this._grpAccount);
		this._pnlData.Controls.Add(this._pnlPerDay);
		this._pnlData.Location = new System.Drawing.Point(12, 62);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(575, 180);
		this._pnlData.TabIndex = 0;
		this._grpType.Controls.Add(this._optWhole);
		this._grpType.Controls.Add(this._opt2nd);
		this._grpType.Controls.Add(this._opt1st);
		this._grpType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpType.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpType.Location = new System.Drawing.Point(18, 64);
		this._grpType.Name = "grpType";
		this._grpType.Size = new System.Drawing.Size(227, 95);
		this._grpType.TabIndex = 2;
		this._grpType.TabStop = false;
		this._grpType.Text = "Range Type";
		this._optWhole.AutoSize = true;
		this._optWhole.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optWhole.ForeColor = System.Drawing.Color.Black;
		this._optWhole.Location = new System.Drawing.Point(40, 64);
		this._optWhole.Name = "optWhole";
		this._optWhole.Size = new System.Drawing.Size(101, 19);
		this._optWhole.TabIndex = 2;
		this._optWhole.Text = "Whole Month";
		this._optWhole.UseVisualStyleBackColor = true;
		this._opt2nd.AutoSize = true;
		this._opt2nd.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._opt2nd.ForeColor = System.Drawing.Color.Black;
		this._opt2nd.Location = new System.Drawing.Point(40, 44);
		this._opt2nd.Name = "opt2nd";
		this._opt2nd.Size = new System.Drawing.Size(146, 19);
		this._opt2nd.TabIndex = 1;
		this._opt2nd.Text = "2nd Half of the Month";
		this._opt2nd.UseVisualStyleBackColor = true;
		this._opt1st.AutoSize = true;
		this._opt1st.Checked = true;
		this._opt1st.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._opt1st.ForeColor = System.Drawing.Color.Black;
		this._opt1st.Location = new System.Drawing.Point(40, 24);
		this._opt1st.Name = "opt1st";
		this._opt1st.Size = new System.Drawing.Size(142, 19);
		this._opt1st.TabIndex = 0;
		this._opt1st.TabStop = true;
		this._opt1st.Text = "1st Half of the Month";
		this._opt1st.UseVisualStyleBackColor = true;
		this._pnlMonthly.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlMonthly.Controls.Add(this._nudOtherYear);
		this._pnlMonthly.Controls.Add(this._nudOtherMonth);
		this._pnlMonthly.Controls.Add(this._lblDeMinimisBenefit);
		this._pnlMonthly.Controls.Add(this._lblDateRangeData);
		this._pnlMonthly.Controls.Add(this._lblPeriod);
		this._pnlMonthly.Controls.Add(this._lblYear);
		this._pnlMonthly.Location = new System.Drawing.Point(260, 64);
		this._pnlMonthly.Name = "pnlMonthly";
		this._pnlMonthly.Size = new System.Drawing.Size(295, 95);
		this._pnlMonthly.TabIndex = 3;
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
		this._lblDeMinimisBenefit.Location = new System.Drawing.Point(19, 39);
		this._lblDeMinimisBenefit.Name = "lblDeMinimisBenefit";
		this._lblDeMinimisBenefit.Size = new System.Drawing.Size(265, 16);
		this._lblDeMinimisBenefit.TabIndex = 102;
		this._lblDeMinimisBenefit.Text = "Date Range";
		this._lblDeMinimisBenefit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblDateRangeData.BackColor = System.Drawing.Color.White;
		this._lblDateRangeData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblDateRangeData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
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
		this._lblYear.Location = new System.Drawing.Point(16, 14);
		this._lblYear.Name = "lblYear";
		this._lblYear.Size = new System.Drawing.Size(70, 15);
		this._lblYear.TabIndex = 90;
		this._lblYear.Text = "Period Year";
		this._grpAccount.Controls.Add(this._optBoth);
		this._grpAccount.Controls.Add(this._optPerDay);
		this._grpAccount.Controls.Add(this._optMonthly);
		this._grpAccount.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpAccount.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpAccount.Location = new System.Drawing.Point(18, 8);
		this._grpAccount.Name = "grpAccount";
		this._grpAccount.Size = new System.Drawing.Size(227, 50);
		this._grpAccount.TabIndex = 0;
		this._grpAccount.TabStop = false;
		this._grpAccount.Text = "Salary Type";
		this._optBoth.AutoSize = true;
		this._optBoth.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optBoth.ForeColor = System.Drawing.Color.Black;
		this._optBoth.Location = new System.Drawing.Point(163, 22);
		this._optBoth.Name = "optBoth";
		this._optBoth.Size = new System.Drawing.Size(51, 19);
		this._optBoth.TabIndex = 2;
		this._optBoth.Text = "Both";
		this._optBoth.UseVisualStyleBackColor = true;
		this._optPerDay.AutoSize = true;
		this._optPerDay.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optPerDay.ForeColor = System.Drawing.Color.Black;
		this._optPerDay.Location = new System.Drawing.Point(90, 22);
		this._optPerDay.Name = "optPerDay";
		this._optPerDay.Size = new System.Drawing.Size(67, 19);
		this._optPerDay.TabIndex = 1;
		this._optPerDay.Text = "Per Day";
		this._optPerDay.UseVisualStyleBackColor = true;
		this._optMonthly.AutoSize = true;
		this._optMonthly.Checked = true;
		this._optMonthly.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optMonthly.ForeColor = System.Drawing.Color.Black;
		this._optMonthly.Location = new System.Drawing.Point(13, 22);
		this._optMonthly.Name = "optMonthly";
		this._optMonthly.Size = new System.Drawing.Size(71, 19);
		this._optMonthly.TabIndex = 0;
		this._optMonthly.TabStop = true;
		this._optMonthly.Text = "Monthly";
		this._optMonthly.UseVisualStyleBackColor = true;
		this._pnlPerDay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlPerDay.Controls.Add(this._dtpFrom);
		this._pnlPerDay.Controls.Add(this._lblFrom);
		this._pnlPerDay.Controls.Add(this._dtpTo);
		this._pnlPerDay.Controls.Add(this._lblTo);
		this._pnlPerDay.Location = new System.Drawing.Point(260, 16);
		this._pnlPerDay.Name = "pnlPerDay";
		this._pnlPerDay.Size = new System.Drawing.Size(296, 42);
		this._pnlPerDay.TabIndex = 1;
		this._dtpFrom.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpFrom.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpFrom.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpFrom.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpFrom.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpFrom.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpFrom.CustomFormat = "MM/dd/yyyy";
		this._dtpFrom.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpFrom.Location = new System.Drawing.Point(54, 8);
		this._dtpFrom.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
		this._dtpFrom.Name = "dtpFrom";
		this._dtpFrom.Size = new System.Drawing.Size(100, 23);
		this._dtpFrom.TabIndex = 0;
		this._lblFrom.AutoSize = true;
		this._lblFrom.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFrom.Location = new System.Drawing.Point(10, 12);
		this._lblFrom.Name = "lblFrom";
		this._lblFrom.Size = new System.Drawing.Size(36, 15);
		this._lblFrom.TabIndex = 83;
		this._lblFrom.Text = "From";
		this._dtpTo.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpTo.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpTo.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpTo.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpTo.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpTo.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpTo.CustomFormat = "MM/dd/yyyy";
		this._dtpTo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpTo.Location = new System.Drawing.Point(185, 8);
		this._dtpTo.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
		this._dtpTo.Name = "dtpTo";
		this._dtpTo.Size = new System.Drawing.Size(100, 23);
		this._dtpTo.TabIndex = 1;
		this._lblTo.AutoSize = true;
		this._lblTo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblTo.Location = new System.Drawing.Point(160, 12);
		this._lblTo.Name = "lblTo";
		this._lblTo.Size = new System.Drawing.Size(19, 15);
		this._lblTo.TabIndex = 85;
		this._lblTo.Text = "To";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(600, 287);
		base.Controls.Add(this._pnlData);
		base.Name = "frmTSOffPayslipDate";
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		this._pnlData.ResumeLayout(false);
		this._grpType.ResumeLayout(false);
		this._grpType.PerformLayout();
		this._pnlMonthly.ResumeLayout(false);
		this._pnlMonthly.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._nudOtherYear).EndInit();
		((System.ComponentModel.ISupportInitialize)this._nudOtherMonth).EndInit();
		this._grpAccount.ResumeLayout(false);
		this._grpAccount.PerformLayout();
		this._pnlPerDay.ResumeLayout(false);
		this._pnlPerDay.PerformLayout();
		base.ResumeLayout(false);
	}

	private void CheckPayslipPeriod()
	{
		int num = (Versioned.IsNumeric(nudOtherMonth.Value) ? Convert.ToInt32(nudOtherMonth.Value) : 0);
		int num2 = (Versioned.IsNumeric(nudOtherYear.Value) ? Convert.ToInt32(nudOtherYear.Value) : 0);
		string left = strPeriodSchedule;
		checked
		{
			if (Operators.CompareString(left, "R", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left, "I", TextCompare: false) == 0)
				{
					if (intPeriodMonth == 12)
					{
						num2--;
					}
					DateTime dateTime = (datBegin = new DateTime(num2, intPeriodMonth, intPeriodDay).AddMonths(num - 1));
					datEnd = dateTime.AddMonths(1);
					datEnd = datEnd.AddDays(-1.0);
					if (opt1st.Checked)
					{
						datEnd = datEnd.AddDays(-15.0);
					}
					else if (opt2nd.Checked)
					{
						datBegin = datEnd.AddDays(-14.0);
					}
				}
			}
			else
			{
				DateTime dateTime = (datBegin = new DateTime(num2, num, 1));
				datEnd = Conversions.ToDate(Strings.Format(Conversions.ToDate(Conversions.ToString(dateTime.Month) + "/" + Conversions.ToString(DateTime.DaysInMonth(dateTime.Year, dateTime.Month)) + "/" + Conversions.ToString(dateTime.Year)), "MM/dd/yyyy"));
				if (opt1st.Checked)
				{
					datEnd = datBegin.AddDays(14.0);
				}
				else if (opt2nd.Checked)
				{
					datBegin = datBegin.AddDays(15.0);
				}
			}
			lblDateRangeData.Text = Strings.Format(datBegin, "MMMM dd, yyyy") + " - " + Strings.Format(datEnd, "MMMM dd, yyyy");
		}
	}

	private void CheckTaxPeriod(DateTime datFrom, DateTime datEnd)
	{
		bool flag = false;
		string left = strPeriodSchedule;
		checked
		{
			DateTime t;
			DateTime t2;
			if (Operators.CompareString(left, "R", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left, "I", TextCompare: false) != 0)
				{
					return;
				}
				t = new DateTime(datFrom.AddYears(-1).Year, intPeriodMonth, intPeriodDay);
				t2 = t.AddMonths(1).AddDays(-1.0);
				int num = 1;
				int num2 = t.Year;
				if (intPeriodMonth == 12)
				{
					num2++;
				}
				do
				{
					if (num == 13)
					{
						num2++;
						num = 1;
					}
					if ((DateTime.Compare(t, datEnd) <= 0) & (DateTime.Compare(t2, datFrom) >= 0))
					{
						intTaxPeriodYear = num2;
						intTaxPeriodMonth = num;
						datTaxStartPeriod = t;
						datTaxEndPeriod = t2;
						flag = true;
					}
					num++;
					t = t.AddMonths(1);
					t2 = t.AddMonths(1).AddDays(-1.0);
				}
				while (!flag);
				return;
			}
			t = datFrom;
			t = new DateTime(t.Year, 1, 1);
			t2 = t.AddMonths(1).AddDays(-1.0);
			do
			{
				if ((DateTime.Compare(t, datEnd) <= 0) & (DateTime.Compare(t2, datFrom) >= 0))
				{
					intTaxPeriodYear = t.Year;
					intTaxPeriodMonth = t.Month;
					datTaxStartPeriod = t;
					datTaxEndPeriod = t2;
					flag = true;
				}
				t = t.AddMonths(1);
				t2 = t.AddMonths(1).AddDays(-1.0);
			}
			while (!flag);
		}
	}

	private void CheckYearPeriod(DateTime datFrom, DateTime datEnd)
	{
		bool flag = false;
		string left = strPeriodSchedule;
		checked
		{
			DateTime t;
			DateTime t2;
			if (Operators.CompareString(left, "R", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left, "I", TextCompare: false) != 0)
				{
					return;
				}
				t = new DateTime(datFrom.AddYears(-1).Year, intPeriodMonth, intPeriodDay);
				t2 = t.AddMonths(1).AddDays(-1.0);
				int num = 1;
				int num2 = t.Year;
				if (intPeriodMonth == 12)
				{
					num2--;
				}
				do
				{
					if (num == 13)
					{
						num2++;
						num = 1;
					}
					if ((DateTime.Compare(t, datEnd) <= 0) & (DateTime.Compare(t2, datFrom) >= 0))
					{
						intShareYear = num2;
						intShareMonth = num;
						flag = true;
					}
					num++;
					t = t.AddMonths(1);
					t2 = t.AddMonths(1).AddDays(-1.0);
				}
				while (!flag);
				if (num == 13)
				{
					num2++;
					num = 1;
				}
				if ((DateTime.Compare(t, datEnd) <= 0) & (DateTime.Compare(t2, datFrom) >= 0))
				{
					intShareYear = num2;
					intShareMonth = num;
				}
				t = new DateTime(t.Year, intPeriodMonth, intPeriodDay).AddYears(-1);
				t2 = t.AddMonths(12).AddDays(-1.0);
				flag = false;
				do
				{
					if ((DateTime.Compare(t, datEnd) <= 0) & (DateTime.Compare(t2, datFrom) >= 0))
					{
						datShareBeginCalendarYear = t;
						flag = true;
					}
				}
				while (!flag);
				return;
			}
			t = datFrom;
			t = new DateTime(t.Year, 1, 1);
			t2 = t.AddMonths(1).AddDays(-1.0);
			do
			{
				if ((DateTime.Compare(t, datEnd) <= 0) & (DateTime.Compare(t2, datFrom) >= 0))
				{
					intShareYear = t.Year;
					intShareMonth = t.Month;
					flag = true;
				}
				t = t.AddMonths(1);
				t2 = t.AddMonths(1).AddDays(-1.0);
			}
			while (!flag);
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
		bool flag = true;
		if (optPerDay.Checked)
		{
			datBegin = Conversions.ToDate(Strings.Format(dtpFrom.Value, "MM/dd/yyy"));
			datEnd = Conversions.ToDate(Strings.Format(dtpTo.Value, "MM/dd/yyyy"));
			DateTimePicker o = dtpFrom;
			DateTimePicker j = dtpTo;
			modValidation.NotDateLater2("FROM", "TO", ref flag, ref o, ref j);
			dtpTo = j;
			dtpFrom = o;
		}
		if (flag && DateAndTime.DateDiff(DateInterval.Day, datBegin, datEnd.AddDays(1.0)) > 31)
		{
			modMessages.PayslipRangeError();
			flag = false;
			dtpFrom.Focus();
		}
		if (flag && modFunctions.GetNumberTaxPeriod(datBegin, datEnd) > 1)
		{
			modMessages.TaxPeriodNumberError();
			flag = false;
			dtpFrom.Focus();
		}
		if (!flag)
		{
			return;
		}
		CheckTaxPeriod(datBegin, datEnd);
		frmTSOffPayslip frmTSOffPayslip2 = new frmTSOffPayslip();
		frmTSOffPayslip2.strCurrentForm = "OFF PAYSLIP";
		frmTSOffPayslip2.strAccessForm = "Transaction - Unofficial Payslip";
		if (Operators.CompareString(strPeriodSchedule, "R", TextCompare: false) == 0)
		{
			if (optMonthly.Checked | optBoth.Checked)
			{
				if (opt1st.Checked)
				{
					DateTime dateTime = datBegin;
					DateTime dateTime2 = datBegin.AddMonths(1).AddDays(-1.0);
				}
				else if (opt2nd.Checked)
				{
					DateTime dateTime2 = datBegin.AddDays(-15.0).AddMonths(1).AddDays(-1.0);
				}
				else
				{
					DateTime dateTime = datBegin;
					DateTime dateTime2 = datEnd;
				}
			}
			else
			{
				DateTime dateTime = datBegin;
				DateTime dateTime2 = datEnd;
			}
		}
		else if (optMonthly.Checked | optBoth.Checked)
		{
			if (opt1st.Checked)
			{
				DateTime dateTime = datBegin;
				DateTime dateTime2 = datBegin.AddMonths(1).AddDays(-1.0);
			}
			else if (opt2nd.Checked)
			{
				DateTime dateTime2 = datBegin.AddDays(-15.0).AddMonths(1).AddDays(-1.0);
			}
			else
			{
				DateTime dateTime = datBegin;
				DateTime dateTime2 = datEnd;
			}
		}
		else
		{
			DateTime dateTime = datBegin;
			DateTime dateTime2 = datEnd;
		}
		frmTSOffPayslip2.intGlobeTaxPeriodYear = intTaxPeriodYear;
		frmTSOffPayslip2.intGlobeTaxPeriodMonth = intTaxPeriodMonth;
		frmTSOffPayslip2.datGlobeTaxStartPeriod = datTaxStartPeriod;
		frmTSOffPayslip2.datGlobeTaxEndPeriod = datTaxEndPeriod;
		frmTSOffPayslip2.datSetBegin = datBegin;
		frmTSOffPayslip2.datSetEnd = datEnd;
		if (optPerDay.Checked)
		{
			frmTSOffPayslip2.strSalaryType = "D";
			frmTSOffPayslip2.strRangeType = "N";
		}
		else if (optMonthly.Checked)
		{
			frmTSOffPayslip2.strSalaryType = "M";
			if (opt1st.Checked)
			{
				frmTSOffPayslip2.strRangeType = "1";
			}
			else if (opt2nd.Checked)
			{
				frmTSOffPayslip2.strRangeType = "2";
			}
			else
			{
				frmTSOffPayslip2.strRangeType = "W";
			}
		}
		else
		{
			frmTSOffPayslip2.strSalaryType = "B";
			if (opt1st.Checked)
			{
				frmTSOffPayslip2.strRangeType = "1";
			}
			else if (opt2nd.Checked)
			{
				frmTSOffPayslip2.strRangeType = "2";
			}
			else
			{
				frmTSOffPayslip2.strRangeType = "W";
			}
		}
		Form Forms = frmTSOffPayslip2;
		ProcessForm(ref Forms, frmTSOffPayslip2.strAccessForm);
		frmTSOffPayslip2 = (frmTSOffPayslip)Forms;
	}

	private void frmTSPayslipDate_Load(object sender, EventArgs e)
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
			strPeriodSchedule = Conversions.ToString(sqlDataReader.GetValue(0));
			intPeriodMonth = Conversions.ToInteger(sqlDataReader.GetValue(1));
			intPeriodDay = Conversions.ToInteger(sqlDataReader.GetValue(2));
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		CheckPayslipPeriod();
	}

	private void nudOtherMonth_ValueChanged(object sender, EventArgs e)
	{
		CheckPayslipPeriod();
	}

	private void nudOtherYear_ValueChanged(object sender, EventArgs e)
	{
		CheckPayslipPeriod();
	}

	private void optBoth_CheckedChanged(object sender, EventArgs e)
	{
		if (optBoth.Checked)
		{
			pnlPerDay.Enabled = false;
			pnlMonthly.Enabled = true;
			grpType.Enabled = true;
			CheckPayslipPeriod();
		}
	}

	private void optMonthly_CheckedChanged(object sender, EventArgs e)
	{
		if (optMonthly.Checked)
		{
			pnlPerDay.Enabled = false;
			pnlMonthly.Enabled = true;
			grpType.Enabled = true;
			CheckPayslipPeriod();
		}
	}

	private void optPerDay_CheckedChanged(object sender, EventArgs e)
	{
		if (optPerDay.Checked)
		{
			pnlPerDay.Enabled = true;
			pnlMonthly.Enabled = false;
			grpType.Enabled = false;
			CheckPayslipPeriod();
		}
	}

	private void opt1st_CheckedChanged(object sender, EventArgs e)
	{
		CheckPayslipPeriod();
	}

	private void opt2nd_CheckedChanged(object sender, EventArgs e)
	{
		CheckPayslipPeriod();
	}

	private void optWhole_CheckedChanged(object sender, EventArgs e)
	{
		CheckPayslipPeriod();
	}
}
