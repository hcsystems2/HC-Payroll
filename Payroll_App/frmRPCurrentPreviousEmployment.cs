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
public class frmRPCurrentPreviousEmployment : frmOK
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlType")]
	private Panel _pnlType;

	[CompilerGenerated]
	[AccessedThroughProperty("nudFromYear")]
	private ccNumericUpDown _nudFromYear;

	[CompilerGenerated]
	[AccessedThroughProperty("lblYear")]
	private Label _lblYear;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDateRange")]
	private Label _lblDateRange;

	[CompilerGenerated]
	[AccessedThroughProperty("nudFromMonth")]
	private ccNumericUpDown _nudFromMonth;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPeriod")]
	private Label _lblPeriod;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDateRangeData")]
	private Label _lblDateRangeData;

	[CompilerGenerated]
	[AccessedThroughProperty("grdAnnual")]
	private DataGridView _grdAnnual;

	[CompilerGenerated]
	[AccessedThroughProperty("colCurrentMonth")]
	private DataGridViewTextBoxColumn _colCurrentMonth;

	[CompilerGenerated]
	[AccessedThroughProperty("colEmployeeCode")]
	private DataGridViewTextBoxColumn _colEmployeeCode;

	[CompilerGenerated]
	[AccessedThroughProperty("colBenefitRefCode")]
	private DataGridViewTextBoxColumn _colBenefitRefCode;

	[CompilerGenerated]
	[AccessedThroughProperty("colPayrollType")]
	private DataGridViewTextBoxColumn _colPayrollType;

	[CompilerGenerated]
	[AccessedThroughProperty("colSalaryRate")]
	private DataGridViewTextBoxColumn _colSalaryRate;

	[CompilerGenerated]
	[AccessedThroughProperty("colPeriodMonth")]
	private DataGridViewTextBoxColumn _colPeriodMonth;

	[CompilerGenerated]
	[AccessedThroughProperty("colSalaryRateType")]
	private DataGridViewTextBoxColumn _colSalaryRateType;

	[CompilerGenerated]
	[AccessedThroughProperty("colDayCode")]
	private DataGridViewTextBoxColumn _colDayCode;

	[CompilerGenerated]
	[AccessedThroughProperty("colDate")]
	private DataGridViewTextBoxColumn _colDate;

	[CompilerGenerated]
	[AccessedThroughProperty("colCounter")]
	private DataGridViewTextBoxColumn _colCounter;

	[CompilerGenerated]
	[AccessedThroughProperty("colAbsent")]
	private DataGridViewTextBoxColumn _colAbsent;

	[CompilerGenerated]
	[AccessedThroughProperty("colPresent")]
	private DataGridViewTextBoxColumn _colPresent;

	[CompilerGenerated]
	[AccessedThroughProperty("colTardiness")]
	private DataGridViewTextBoxColumn _colTardiness;

	[CompilerGenerated]
	[AccessedThroughProperty("colUndertime")]
	private DataGridViewTextBoxColumn _colUndertime;

	[CompilerGenerated]
	[AccessedThroughProperty("colDetailCode")]
	private DataGridViewTextBoxColumn _colDetailCode;

	[CompilerGenerated]
	[AccessedThroughProperty("colDetailName")]
	private DataGridViewTextBoxColumn _colDetailName;

	[CompilerGenerated]
	[AccessedThroughProperty("colRemark")]
	private DataGridViewTextBoxColumn _colRemark;

	[CompilerGenerated]
	[AccessedThroughProperty("colAmount")]
	private DataGridViewTextBoxColumn _colAmount;

	[CompilerGenerated]
	[AccessedThroughProperty("colMWEAmount")]
	private DataGridViewTextBoxColumn _colMWEAmount;

	[CompilerGenerated]
	[AccessedThroughProperty("colCola")]
	private DataGridViewTextBoxColumn _colCola;

	[CompilerGenerated]
	[AccessedThroughProperty("colMWECola")]
	private DataGridViewTextBoxColumn _colMWECola;

	[CompilerGenerated]
	[AccessedThroughProperty("grpEmploymentStatus")]
	private GroupBox _grpEmploymentStatus;

	[CompilerGenerated]
	[AccessedThroughProperty("optPrevious")]
	private RadioButton _optPrevious;

	[CompilerGenerated]
	[AccessedThroughProperty("optCurrent")]
	private RadioButton _optCurrent;

	[CompilerGenerated]
	[AccessedThroughProperty("nudToMonth")]
	private ccNumericUpDown _nudToMonth;

	[CompilerGenerated]
	[AccessedThroughProperty("lblToPeriod")]
	private Label _lblToPeriod;

	[CompilerGenerated]
	[AccessedThroughProperty("grpDate")]
	private GroupBox _grpDate;

	[CompilerGenerated]
	[AccessedThroughProperty("grpSort")]
	private GroupBox _grpSort;

	[CompilerGenerated]
	[AccessedThroughProperty("optDetail")]
	private RadioButton _optDetail;

	[CompilerGenerated]
	[AccessedThroughProperty("optSummary")]
	private RadioButton _optSummary;

	private bool blnPass;

	private DateTime datGlobeBeginSelection;

	private DateTime datGlobeEndSelection;

	private DateTime datToBeginSelection;

	private DateTime datToEndSelection;

	private string strCompanyPeriodSchedule;

	private int intCompanyPeriodMonth;

	private int intCompanyPeriodDay;

	private DateTime datGlobeBeginCalendarYear;

	private DateTime datGlobeEndCalendarYear;

	private int intGlobeSelectedPeriodMonth;

	private int intGlobeSelectedPeriodYear;

	private DateTime datGlobeGetStartingYearFromCheckPeriod;

	private DateTime datCalendarBeginning;

	private DateTime datCalendarEnding;

	internal virtual Panel pnlType
	{
		[CompilerGenerated]
		get
		{
			return _pnlType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlType = value;
		}
	}

	internal virtual ccNumericUpDown nudFromYear
	{
		[CompilerGenerated]
		get
		{
			return _nudFromYear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = nudOtherYear_ValueChanged;
			ccNumericUpDown ccNumericUpDown2 = _nudFromYear;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged -= value2;
			}
			_nudFromYear = value;
			ccNumericUpDown2 = _nudFromYear;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged += value2;
			}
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

	internal virtual ccNumericUpDown nudFromMonth
	{
		[CompilerGenerated]
		get
		{
			return _nudFromMonth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = nudOtherMonth_ValueChanged;
			ccNumericUpDown ccNumericUpDown2 = _nudFromMonth;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged -= value2;
			}
			_nudFromMonth = value;
			ccNumericUpDown2 = _nudFromMonth;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged += value2;
			}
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

	protected virtual DataGridView grdAnnual
	{
		[CompilerGenerated]
		get
		{
			return _grdAnnual;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grdAnnual = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colCurrentMonth
	{
		[CompilerGenerated]
		get
		{
			return _colCurrentMonth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colCurrentMonth = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colEmployeeCode
	{
		[CompilerGenerated]
		get
		{
			return _colEmployeeCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colEmployeeCode = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colBenefitRefCode
	{
		[CompilerGenerated]
		get
		{
			return _colBenefitRefCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colBenefitRefCode = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colPayrollType
	{
		[CompilerGenerated]
		get
		{
			return _colPayrollType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colPayrollType = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colSalaryRate
	{
		[CompilerGenerated]
		get
		{
			return _colSalaryRate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colSalaryRate = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colPeriodMonth
	{
		[CompilerGenerated]
		get
		{
			return _colPeriodMonth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colPeriodMonth = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colSalaryRateType
	{
		[CompilerGenerated]
		get
		{
			return _colSalaryRateType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colSalaryRateType = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colDayCode
	{
		[CompilerGenerated]
		get
		{
			return _colDayCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colDayCode = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colDate
	{
		[CompilerGenerated]
		get
		{
			return _colDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colDate = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colCounter
	{
		[CompilerGenerated]
		get
		{
			return _colCounter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colCounter = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colAbsent
	{
		[CompilerGenerated]
		get
		{
			return _colAbsent;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colAbsent = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colPresent
	{
		[CompilerGenerated]
		get
		{
			return _colPresent;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colPresent = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colTardiness
	{
		[CompilerGenerated]
		get
		{
			return _colTardiness;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colTardiness = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colUndertime
	{
		[CompilerGenerated]
		get
		{
			return _colUndertime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colUndertime = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colDetailCode
	{
		[CompilerGenerated]
		get
		{
			return _colDetailCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colDetailCode = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colDetailName
	{
		[CompilerGenerated]
		get
		{
			return _colDetailName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colDetailName = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colRemark
	{
		[CompilerGenerated]
		get
		{
			return _colRemark;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colRemark = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colAmount
	{
		[CompilerGenerated]
		get
		{
			return _colAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colAmount = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colMWEAmount
	{
		[CompilerGenerated]
		get
		{
			return _colMWEAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colMWEAmount = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colCola
	{
		[CompilerGenerated]
		get
		{
			return _colCola;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colCola = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colMWECola
	{
		[CompilerGenerated]
		get
		{
			return _colMWECola;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colMWECola = value;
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

	internal virtual RadioButton optPrevious
	{
		[CompilerGenerated]
		get
		{
			return _optPrevious;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optPrevious = value;
		}
	}

	internal virtual RadioButton optCurrent
	{
		[CompilerGenerated]
		get
		{
			return _optCurrent;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optCurrent = value;
		}
	}

	internal virtual ccNumericUpDown nudToMonth
	{
		[CompilerGenerated]
		get
		{
			return _nudToMonth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = nudToMonth_ValueChanged;
			ccNumericUpDown ccNumericUpDown2 = _nudToMonth;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged -= value2;
			}
			_nudToMonth = value;
			ccNumericUpDown2 = _nudToMonth;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged += value2;
			}
		}
	}

	internal virtual Label lblToPeriod
	{
		[CompilerGenerated]
		get
		{
			return _lblToPeriod;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblToPeriod = value;
		}
	}

	internal virtual GroupBox grpDate
	{
		[CompilerGenerated]
		get
		{
			return _grpDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpDate = value;
		}
	}

	internal virtual GroupBox grpSort
	{
		[CompilerGenerated]
		get
		{
			return _grpSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpSort = value;
		}
	}

	internal virtual RadioButton optDetail
	{
		[CompilerGenerated]
		get
		{
			return _optDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optDetail = value;
		}
	}

	internal virtual RadioButton optSummary
	{
		[CompilerGenerated]
		get
		{
			return _optSummary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optSummary = value;
		}
	}

	public frmRPCurrentPreviousEmployment()
	{
		Load += frmRPCurrentPreviousEmployment_Load;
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
		this._pnlType = new System.Windows.Forms.Panel();
		this._grpEmploymentStatus = new System.Windows.Forms.GroupBox();
		this._optPrevious = new System.Windows.Forms.RadioButton();
		this._optCurrent = new System.Windows.Forms.RadioButton();
		this._lblDateRange = new System.Windows.Forms.Label();
		this._lblDateRangeData = new System.Windows.Forms.Label();
		this._grpDate = new System.Windows.Forms.GroupBox();
		this._lblToPeriod = new System.Windows.Forms.Label();
		this._nudToMonth = new Payroll_App.ccNumericUpDown();
		this._lblYear = new System.Windows.Forms.Label();
		this._nudFromYear = new Payroll_App.ccNumericUpDown();
		this._nudFromMonth = new Payroll_App.ccNumericUpDown();
		this._lblPeriod = new System.Windows.Forms.Label();
		this._grdAnnual = new System.Windows.Forms.DataGridView();
		this._colCurrentMonth = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEmployeeCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colBenefitRefCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colPayrollType = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colSalaryRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colPeriodMonth = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colSalaryRateType = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colDayCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colCounter = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colAbsent = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colPresent = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colTardiness = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colUndertime = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colDetailCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colDetailName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colRemark = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colMWEAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colCola = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colMWECola = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._grpSort = new System.Windows.Forms.GroupBox();
		this._optDetail = new System.Windows.Forms.RadioButton();
		this._optSummary = new System.Windows.Forms.RadioButton();
		this._pnlType.SuspendLayout();
		this._grpEmploymentStatus.SuspendLayout();
		this._grpDate.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._nudToMonth).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._nudFromYear).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._nudFromMonth).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._grdAnnual).BeginInit();
		this._grpSort.SuspendLayout();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(331, 282);
		this.btnOK.Margin = new System.Windows.Forms.Padding(2);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(387, 12);
		this.btnClose.Margin = new System.Windows.Forms.Padding(2);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(359, 12);
		this.btnMinimize.Margin = new System.Windows.Forms.Padding(2);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Margin = new System.Windows.Forms.Padding(2);
		this.btnTitle.Size = new System.Drawing.Size(343, 25);
		this.btnTitle.Text = " REPORT - CURRENT && PREVIOUS EMPLOYMENT";
		this._pnlType.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlType.Controls.Add(this._grpSort);
		this._pnlType.Controls.Add(this._grpEmploymentStatus);
		this._pnlType.Controls.Add(this._lblDateRange);
		this._pnlType.Controls.Add(this._lblDateRangeData);
		this._pnlType.Controls.Add(this._grpDate);
		this._pnlType.Location = new System.Drawing.Point(12, 51);
		this._pnlType.Name = "pnlType";
		this._pnlType.Size = new System.Drawing.Size(399, 226);
		this._pnlType.TabIndex = 0;
		this._grpEmploymentStatus.Controls.Add(this._optPrevious);
		this._grpEmploymentStatus.Controls.Add(this._optCurrent);
		this._grpEmploymentStatus.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpEmploymentStatus.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpEmploymentStatus.Location = new System.Drawing.Point(43, 14);
		this._grpEmploymentStatus.Name = "grpEmploymentStatus";
		this._grpEmploymentStatus.Size = new System.Drawing.Size(196, 82);
		this._grpEmploymentStatus.TabIndex = 0;
		this._grpEmploymentStatus.TabStop = false;
		this._grpEmploymentStatus.Text = "Type";
		this._optPrevious.AutoSize = true;
		this._optPrevious.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optPrevious.ForeColor = System.Drawing.Color.Black;
		this._optPrevious.Location = new System.Drawing.Point(32, 47);
		this._optPrevious.Name = "optPrevious";
		this._optPrevious.Size = new System.Drawing.Size(145, 19);
		this._optPrevious.TabIndex = 1;
		this._optPrevious.Text = "Previous Employment";
		this._optPrevious.UseVisualStyleBackColor = true;
		this._optCurrent.AutoSize = true;
		this._optCurrent.Checked = true;
		this._optCurrent.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optCurrent.ForeColor = System.Drawing.Color.Black;
		this._optCurrent.Location = new System.Drawing.Point(32, 22);
		this._optCurrent.Name = "optCurrent";
		this._optCurrent.Size = new System.Drawing.Size(141, 19);
		this._optCurrent.TabIndex = 0;
		this._optCurrent.TabStop = true;
		this._optCurrent.Text = "Current Employment";
		this._optCurrent.UseVisualStyleBackColor = true;
		this._lblDateRange.BackColor = System.Drawing.Color.Transparent;
		this._lblDateRange.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDateRange.ForeColor = System.Drawing.Color.Black;
		this._lblDateRange.Location = new System.Drawing.Point(14, 168);
		this._lblDateRange.Name = "lblDateRange";
		this._lblDateRange.Size = new System.Drawing.Size(372, 16);
		this._lblDateRange.TabIndex = 107;
		this._lblDateRange.Text = "Date Range";
		this._lblDateRange.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblDateRangeData.BackColor = System.Drawing.Color.White;
		this._lblDateRangeData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblDateRangeData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDateRangeData.ForeColor = System.Drawing.Color.Black;
		this._lblDateRangeData.Location = new System.Drawing.Point(14, 188);
		this._lblDateRangeData.Name = "lblDateRangeData";
		this._lblDateRangeData.Size = new System.Drawing.Size(372, 23);
		this._lblDateRangeData.TabIndex = 106;
		this._lblDateRangeData.Text = "NEW";
		this._lblDateRangeData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._grpDate.Controls.Add(this._lblToPeriod);
		this._grpDate.Controls.Add(this._nudToMonth);
		this._grpDate.Controls.Add(this._lblYear);
		this._grpDate.Controls.Add(this._nudFromYear);
		this._grpDate.Controls.Add(this._nudFromMonth);
		this._grpDate.Controls.Add(this._lblPeriod);
		this._grpDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpDate.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpDate.Location = new System.Drawing.Point(14, 102);
		this._grpDate.Name = "grpDate";
		this._grpDate.Size = new System.Drawing.Size(372, 58);
		this._grpDate.TabIndex = 2;
		this._grpDate.TabStop = false;
		this._grpDate.Text = "Date";
		this._lblToPeriod.AutoSize = true;
		this._lblToPeriod.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblToPeriod.ForeColor = System.Drawing.Color.Black;
		this._lblToPeriod.Location = new System.Drawing.Point(252, 25);
		this._lblToPeriod.Name = "lblToPeriod";
		this._lblToPeriod.Size = new System.Drawing.Size(59, 15);
		this._lblToPeriod.TabIndex = 172;
		this._lblToPeriod.Text = "To Month";
		this._nudToMonth.ForeColor = System.Drawing.Color.Black;
		this._nudToMonth.Location = new System.Drawing.Point(317, 20);
		this._nudToMonth.Maximum = new decimal(new int[4] { 12, 0, 0, 0 });
		this._nudToMonth.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this._nudToMonth.Name = "nudToMonth";
		this._nudToMonth.Size = new System.Drawing.Size(42, 23);
		this._nudToMonth.TabIndex = 2;
		this._nudToMonth.Value = new decimal(new int[4] { 12, 0, 0, 0 });
		this._lblYear.AutoSize = true;
		this._lblYear.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblYear.ForeColor = System.Drawing.Color.Black;
		this._lblYear.Location = new System.Drawing.Point(6, 25);
		this._lblYear.Name = "lblYear";
		this._lblYear.Size = new System.Drawing.Size(31, 15);
		this._lblYear.TabIndex = 92;
		this._lblYear.Text = "Year";
		this._nudFromYear.ForeColor = System.Drawing.Color.Black;
		this._nudFromYear.Location = new System.Drawing.Point(43, 20);
		this._nudFromYear.Maximum = new decimal(new int[4] { 2050, 0, 0, 0 });
		this._nudFromYear.Minimum = new decimal(new int[4] { 2016, 0, 0, 0 });
		this._nudFromYear.Name = "nudFromYear";
		this._nudFromYear.Size = new System.Drawing.Size(71, 23);
		this._nudFromYear.TabIndex = 0;
		this._nudFromYear.Value = new decimal(new int[4] { 2050, 0, 0, 0 });
		this._nudFromMonth.ForeColor = System.Drawing.Color.Black;
		this._nudFromMonth.Location = new System.Drawing.Point(204, 20);
		this._nudFromMonth.Maximum = new decimal(new int[4] { 12, 0, 0, 0 });
		this._nudFromMonth.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this._nudFromMonth.Name = "nudFromMonth";
		this._nudFromMonth.Size = new System.Drawing.Size(42, 23);
		this._nudFromMonth.TabIndex = 1;
		this._nudFromMonth.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		this._lblPeriod.AutoSize = true;
		this._lblPeriod.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPeriod.ForeColor = System.Drawing.Color.Black;
		this._lblPeriod.Location = new System.Drawing.Point(120, 25);
		this._lblPeriod.Name = "lblPeriod";
		this._lblPeriod.Size = new System.Drawing.Size(76, 15);
		this._lblPeriod.TabIndex = 105;
		this._lblPeriod.Text = "From Month";
		this._grdAnnual.AllowUserToAddRows = false;
		this._grdAnnual.AllowUserToDeleteRows = false;
		dataGridViewCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.Color.White;
		this._grdAnnual.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
		this._grdAnnual.BackgroundColor = System.Drawing.Color.White;
		this._grdAnnual.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdAnnual.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this._grdAnnual.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdAnnual.Columns.AddRange(this._colCurrentMonth, this._colEmployeeCode, this._colBenefitRefCode, this._colPayrollType, this._colSalaryRate, this._colPeriodMonth, this._colSalaryRateType, this._colDayCode, this._colDate, this._colCounter, this._colAbsent, this._colPresent, this._colTardiness, this._colUndertime, this._colDetailCode, this._colDetailName, this._colRemark, this._colAmount, this._colMWEAmount, this._colCola, this._colMWECola);
		this._grdAnnual.DataMember = "RPPayroll";
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdAnnual.DefaultCellStyle = dataGridViewCellStyle3;
		this._grdAnnual.EnableHeadersVisualStyles = false;
		this._grdAnnual.GridColor = System.Drawing.Color.White;
		this._grdAnnual.Location = new System.Drawing.Point(12, 197);
		this._grdAnnual.Name = "grdAnnual";
		this._grdAnnual.ReadOnly = true;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdAnnual.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
		this._grdAnnual.RowHeadersVisible = false;
		dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
		this._grdAnnual.RowsDefaultCellStyle = dataGridViewCellStyle5;
		this._grdAnnual.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdAnnual.Size = new System.Drawing.Size(274, 53);
		this._grdAnnual.TabIndex = 108;
		this._grdAnnual.TabStop = false;
		this._grdAnnual.Visible = false;
		this._colCurrentMonth.DataPropertyName = "current_month";
		this._colCurrentMonth.HeaderText = "MONTH";
		this._colCurrentMonth.Name = "colCurrentMonth";
		this._colCurrentMonth.ReadOnly = true;
		this._colEmployeeCode.DataPropertyName = "employee_code";
		this._colEmployeeCode.HeaderText = "EMP CODE";
		this._colEmployeeCode.Name = "colEmployeeCode";
		this._colEmployeeCode.ReadOnly = true;
		this._colBenefitRefCode.DataPropertyName = "ref_code";
		this._colBenefitRefCode.HeaderText = "REF CODE";
		this._colBenefitRefCode.Name = "colBenefitRefCode";
		this._colBenefitRefCode.ReadOnly = true;
		this._colBenefitRefCode.Width = 50;
		this._colPayrollType.DataPropertyName = "payroll_type";
		this._colPayrollType.HeaderText = "P TYPE";
		this._colPayrollType.Name = "colPayrollType";
		this._colPayrollType.ReadOnly = true;
		this._colPayrollType.Width = 60;
		this._colSalaryRate.DataPropertyName = "salary_rate";
		this._colSalaryRate.HeaderText = "SALARY RATE";
		this._colSalaryRate.Name = "colSalaryRate";
		this._colSalaryRate.ReadOnly = true;
		this._colSalaryRate.Width = 60;
		this._colPeriodMonth.DataPropertyName = "period_month";
		this._colPeriodMonth.HeaderText = "PERIOD";
		this._colPeriodMonth.Name = "colPeriodMonth";
		this._colPeriodMonth.ReadOnly = true;
		this._colPeriodMonth.Width = 50;
		this._colSalaryRateType.DataPropertyName = "salary_rate_type";
		this._colSalaryRateType.HeaderText = "RATE TYPE";
		this._colSalaryRateType.Name = "colSalaryRateType";
		this._colSalaryRateType.ReadOnly = true;
		this._colSalaryRateType.Width = 60;
		this._colDayCode.DataPropertyName = "day_type_code";
		this._colDayCode.HeaderText = "DAY CODE";
		this._colDayCode.Name = "colDayCode";
		this._colDayCode.ReadOnly = true;
		this._colDate.DataPropertyName = "date";
		this._colDate.HeaderText = "DATE";
		this._colDate.Name = "colDate";
		this._colDate.ReadOnly = true;
		this._colCounter.DataPropertyName = "counter";
		this._colCounter.HeaderText = "COUNTER";
		this._colCounter.Name = "colCounter";
		this._colCounter.ReadOnly = true;
		this._colAbsent.DataPropertyName = "hour_absent";
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle6.Format = "N2";
		dataGridViewCellStyle6.NullValue = null;
		this._colAbsent.DefaultCellStyle = dataGridViewCellStyle6;
		this._colAbsent.HeaderText = "ABSENT";
		this._colAbsent.Name = "colAbsent";
		this._colAbsent.ReadOnly = true;
		this._colAbsent.Width = 80;
		this._colPresent.DataPropertyName = "hour_attendance";
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle7.Format = "N2";
		this._colPresent.DefaultCellStyle = dataGridViewCellStyle7;
		this._colPresent.HeaderText = "PRESENT";
		this._colPresent.Name = "colPresent";
		this._colPresent.ReadOnly = true;
		this._colPresent.Width = 80;
		this._colTardiness.DataPropertyName = "hour_tardiness";
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle8.Format = "N2";
		this._colTardiness.DefaultCellStyle = dataGridViewCellStyle8;
		this._colTardiness.HeaderText = "TARDINESS";
		this._colTardiness.Name = "colTardiness";
		this._colTardiness.ReadOnly = true;
		this._colTardiness.Width = 80;
		this._colUndertime.DataPropertyName = "hour_undertime";
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle9.Format = "N2";
		this._colUndertime.DefaultCellStyle = dataGridViewCellStyle9;
		this._colUndertime.HeaderText = "UNDERTIME";
		this._colUndertime.Name = "colUndertime";
		this._colUndertime.ReadOnly = true;
		this._colUndertime.Width = 80;
		this._colDetailCode.DataPropertyName = "detail_code";
		this._colDetailCode.HeaderText = "DETAIL CODE";
		this._colDetailCode.Name = "colDetailCode";
		this._colDetailCode.ReadOnly = true;
		this._colDetailCode.Visible = false;
		this._colDetailName.DataPropertyName = "detail_name";
		this._colDetailName.HeaderText = "DETAIL";
		this._colDetailName.Name = "colDetailName";
		this._colDetailName.ReadOnly = true;
		this._colDetailName.Width = 120;
		this._colRemark.DataPropertyName = "remark";
		this._colRemark.HeaderText = "REMARK";
		this._colRemark.Name = "colRemark";
		this._colRemark.ReadOnly = true;
		this._colAmount.DataPropertyName = "amount";
		dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle10.Format = "N2";
		dataGridViewCellStyle10.NullValue = null;
		this._colAmount.DefaultCellStyle = dataGridViewCellStyle10;
		this._colAmount.HeaderText = "AMT";
		this._colAmount.Name = "colAmount";
		this._colAmount.ReadOnly = true;
		this._colAmount.Width = 80;
		this._colMWEAmount.DataPropertyName = "mwe_amount";
		dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle11.Format = "N2";
		this._colMWEAmount.DefaultCellStyle = dataGridViewCellStyle11;
		this._colMWEAmount.HeaderText = "MWE AMOUNT";
		this._colMWEAmount.Name = "colMWEAmount";
		this._colMWEAmount.ReadOnly = true;
		this._colMWEAmount.Width = 80;
		this._colCola.DataPropertyName = "cola";
		dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle12.Format = "N2";
		this._colCola.DefaultCellStyle = dataGridViewCellStyle12;
		this._colCola.HeaderText = "COLA";
		this._colCola.Name = "colCola";
		this._colCola.ReadOnly = true;
		this._colCola.Width = 80;
		this._colMWECola.DataPropertyName = "mwe_cola";
		dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle13.Format = "N2";
		this._colMWECola.DefaultCellStyle = dataGridViewCellStyle13;
		this._colMWECola.HeaderText = "MWE COLA";
		this._colMWECola.Name = "colMWECola";
		this._colMWECola.ReadOnly = true;
		this._colMWECola.Width = 80;
		this._grpSort.Controls.Add(this._optDetail);
		this._grpSort.Controls.Add(this._optSummary);
		this._grpSort.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpSort.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpSort.Location = new System.Drawing.Point(245, 14);
		this._grpSort.Name = "grpSort";
		this._grpSort.Size = new System.Drawing.Size(109, 82);
		this._grpSort.TabIndex = 1;
		this._grpSort.TabStop = false;
		this._grpSort.Text = "Sort";
		this._optDetail.AutoSize = true;
		this._optDetail.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optDetail.ForeColor = System.Drawing.Color.Black;
		this._optDetail.Location = new System.Drawing.Point(16, 47);
		this._optDetail.Name = "optDetail";
		this._optDetail.Size = new System.Drawing.Size(57, 19);
		this._optDetail.TabIndex = 1;
		this._optDetail.Text = "Detail";
		this._optDetail.UseVisualStyleBackColor = true;
		this._optSummary.AutoSize = true;
		this._optSummary.Checked = true;
		this._optSummary.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optSummary.ForeColor = System.Drawing.Color.Black;
		this._optSummary.Location = new System.Drawing.Point(16, 22);
		this._optSummary.Name = "optSummary";
		this._optSummary.Size = new System.Drawing.Size(77, 19);
		this._optSummary.TabIndex = 0;
		this._optSummary.TabStop = true;
		this._optSummary.Text = "Summary";
		this._optSummary.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(424, 321);
		base.Controls.Add(this._pnlType);
		base.Controls.Add(this._grdAnnual);
		base.Margin = new System.Windows.Forms.Padding(2);
		base.Name = "frmRPCurrentPreviousEmployment";
		base.Controls.SetChildIndex(this._grdAnnual, 0);
		base.Controls.SetChildIndex(this._pnlType, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		this._pnlType.ResumeLayout(false);
		this._grpEmploymentStatus.ResumeLayout(false);
		this._grpEmploymentStatus.PerformLayout();
		this._grpDate.ResumeLayout(false);
		this._grpDate.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._nudToMonth).EndInit();
		((System.ComponentModel.ISupportInitialize)this._nudFromYear).EndInit();
		((System.ComponentModel.ISupportInitialize)this._nudFromMonth).EndInit();
		((System.ComponentModel.ISupportInitialize)this._grdAnnual).EndInit();
		this._grpSort.ResumeLayout(false);
		this._grpSort.PerformLayout();
		base.ResumeLayout(false);
	}

	public decimal CheckEmploymentDay(int intEmployeeCode, DateTime datCurrentMonthStart, DateTime datCurrentMonthEnd)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		if (optCurrent.Checked)
		{
			sqlCommand.CommandText = "SELECT start_date, end_date, type FROM Employee_Employment WHERE status = 'O' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [start_date] <= '" + Conversions.ToString(datCurrentMonthEnd) + "' AND end_date >= '" + Conversions.ToString(datCurrentMonthStart) + "'";
		}
		else
		{
			sqlCommand.CommandText = "SELECT start_date, end_date, type FROM Employee_Employment WHERE status = 'U' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [start_date] <= '" + Conversions.ToString(datCurrentMonthEnd) + "' AND end_date >= '" + Conversions.ToString(datCurrentMonthStart) + "'";
		}
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		DateTime date;
		DateTime dateTime;
		if (sqlDataReader.Read())
		{
			date = Conversions.ToDate(sqlDataReader.GetValue(0));
			dateTime = Conversions.ToDate(sqlDataReader.GetValue(1));
		}
		else
		{
			date = new DateTime(1, 1, 1);
			dateTime = new DateTime(1, 1, 1);
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		return new decimal(DateAndTime.DateDiff(DateInterval.Day, date, dateTime.AddDays(1.0)));
	}

	public decimal CheckEmploymentDayCalendarYear(int intEmployeeCode, DateTime datCurrentMonthStart, DateTime datCurrentMonthEnd)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		bool flag = false;
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		if (optCurrent.Checked)
		{
			sqlCommand.CommandText = "SELECT start_date, end_date, type FROM Employee_Employment WHERE status = 'O' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [start_date] <= '" + Conversions.ToString(datCurrentMonthEnd) + "' AND end_date >= '" + Conversions.ToString(datCurrentMonthStart) + "'";
		}
		else
		{
			sqlCommand.CommandText = "SELECT start_date, end_date, type FROM Employee_Employment WHERE status = 'U' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [start_date] <= '" + Conversions.ToString(datCurrentMonthEnd) + "' AND end_date >= '" + Conversions.ToString(datCurrentMonthStart) + "'";
		}
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		DateTime dateTime;
		DateTime t;
		if (sqlDataReader.Read())
		{
			dateTime = Conversions.ToDate(sqlDataReader.GetValue(0));
			t = Conversions.ToDate(sqlDataReader.GetValue(1));
			flag = false;
		}
		else
		{
			dateTime = new DateTime(1, 1, 1);
			t = new DateTime(1, 1, 1);
			flag = true;
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		decimal result;
		if (!flag)
		{
			string left = strCompanyPeriodSchedule;
			DateTime dateTime2 = default;
			if (Operators.CompareString(left, "R", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left, "I", TextCompare: false) == 0)
				{
					dateTime2 = datGlobeGetStartingYearFromCheckPeriod;
				}
			}
			else
			{
				dateTime2 = new DateTime(intGlobeSelectedPeriodYear, 1, 1);
			}
			DateTime dateTime3 = dateTime2.AddMonths(12).AddDays(-1.0);
			if (DateTime.Compare(dateTime, dateTime2) < 0)
			{
				dateTime = dateTime2;
			}
			if (DateTime.Compare(t, dateTime3) > 0)
			{
				t = dateTime3;
			}
			result = new decimal(DateAndTime.DateDiff(DateInterval.Day, dateTime, t.AddDays(1.0)));
		}
		else
		{
			result = 0m;
		}
		return result;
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
		int num = (Versioned.IsNumeric(nudFromMonth.Value) ? Convert.ToInt32(nudFromMonth.Value) : 0);
		int num2 = (Versioned.IsNumeric(nudFromYear.Value) ? Convert.ToInt32(nudFromYear.Value) : 0);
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
					int num9 = Convert.ToInt32(nudFromMonth.Value);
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
			lblDateRangeData.Text = Strings.Format(datGlobeBeginSelection, "MMMM dd, yyyy") + " - " + Strings.Format(datToEndSelection, "MMMM dd, yyyy");
		}
	}

	private void CheckEndPeriod()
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
		int num = (Versioned.IsNumeric(nudToMonth.Value) ? Convert.ToInt32(nudToMonth.Value) : 0);
		int num2 = (Versioned.IsNumeric(nudFromYear.Value) ? Convert.ToInt32(nudFromYear.Value) : 0);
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
					DateTime dateTime = (datToBeginSelection = new DateTime(num2 + num5, month, intCompanyPeriodDay));
					datToEndSelection = dateTime.AddMonths(1);
					datToEndSelection = datToEndSelection.AddDays(-1.0);
					int num9 = Convert.ToInt32(nudFromMonth.Value);
					DateTime dateTime2 = datToBeginSelection;
					if (num9 != 1)
					{
						do
						{
							dateTime2 = dateTime2.AddMonths(-1);
							num9--;
						}
						while (num9 != 1);
					}
				}
			}
			else
			{
				DateTime dateTime = (datToBeginSelection = new DateTime(num2, num, 1));
				datToEndSelection = dateTime.AddMonths(1);
				datToEndSelection = datToEndSelection.AddDays(-1.0);
			}
			lblDateRangeData.Text = Strings.Format(datGlobeBeginSelection, "MMMM dd, yyyy") + " - " + Strings.Format(datToEndSelection, "MMMM dd, yyyy");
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
		blnPass = true;
		if (decimal.Compare(nudToMonth.Value, nudFromMonth.Value) < 0)
		{
			blnPass = false;
			modMessages.DateLaterError("TO MONTH", "FROM MONTH");
			nudFromMonth.Focus();
		}
		if (!blnPass)
		{
			return;
		}
		Enabled = false;
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		text = (sqlCommand.CommandText = (optCurrent.Checked ? ((!optSummary.Checked) ? ("SELECT period_month AS month, employee_code, nt_basic_salary, nt_holiday, nt_ot, nt_nd, nt_hazard, nt_other_benefit, nt_de_minimis, nt_other_compensation, nt_contribution, t_other_benefit, t_basic_salary, t_other_compensation FROM Current_Employment WHERE period_year = " + Conversions.ToString(nudFromYear.Value) + " AND period_month >= " + Conversions.ToString(nudFromMonth.Value) + " AND period_month <= " + Conversions.ToString(nudToMonth.Value)) : ("SELECT period_month AS month, SUM(nt_basic_salary) AS nt_basic_salary, SUM(nt_holiday) AS nt_holiday, SUM(nt_ot) AS nt_ot, SUM(nt_nd) AS nt_nd, SUM(nt_hazard) AS nt_hazard, SUM(nt_other_benefit) AS nt_other_benefit, SUM(nt_de_minimis) AS nt_de_minimis, SUM(nt_other_compensation) AS nt_other_compensation, SUM(nt_contribution) AS nt_contribution, SUM(t_other_benefit) AS t_other_benefit, SUM(t_basic_salary) AS t_basic_salary, SUM(t_other_compensation) AS t_other_compensation FROM Current_Employment WHERE period_year = " + Conversions.ToString(nudFromYear.Value) + " AND period_month >= " + Conversions.ToString(nudFromMonth.Value) + " AND period_month <= " + Conversions.ToString(nudToMonth.Value) + " GROUP BY period_month")) : ((!optSummary.Checked) ? ("SELECT period_year AS year, employee_code, nt_basic_salary, nt_holiday, nt_ot, nt_nd, nt_hazard, nt_13th_month, nt_de_minimis, nt_other_compensation, nt_contribution, t_13th_month, t_basic_salary, t_other_compensation, tax_withheld FROM Previous_Employment WHERE period_year = " + Conversions.ToString(nudFromYear.Value) + " AND period_month >= " + Conversions.ToString(nudFromMonth.Value) + " AND period_month <= " + Conversions.ToString(nudToMonth.Value)) : ("SELECT period_year AS year, SUM(nt_basic_salary) AS nt_basic_salary, SUM(nt_holiday) AS nt_holiday, SUM(nt_ot) AS nt_ot, SUM(nt_nd) AS nt_nd, SUM(nt_hazard) AS nt_hazard, SUM(nt_13th_month) AS nt_13th_month, SUM(nt_de_minimis) AS nt_de_minimis, SUM(nt_other_compensation) AS nt_other_compensation, SUM(nt_contribution) AS nt_contribution, SUM(t_13th_month) AS t_13th_month, SUM(t_basic_salary) AS t_basic_salary, SUM(t_other_compensation) AS t_other_compensation, SUM(tax_withheld) AS tax_withheld FROM Previous_Employment WHERE period_year = " + Conversions.ToString(nudFromYear.Value) + " AND period_month >= " + Conversions.ToString(nudFromMonth.Value) + " AND period_month <= " + Conversions.ToString(nudFromMonth.Value) + " GROUP BY period_year"))));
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
		if (blnPass)
		{
			frmRPViewerReport2.strReportForm = "frmRPCurrentPreviousEmployment";
			frmRPViewerReport2.strFormType = "REPORT";
			frmRPViewerReport2.blnNeedRunSQL = true;
			frmRPViewerReport2.strReportSubTitle = Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + " - " + Strings.Format(datToEndSelection, "MM/dd/yyyy");
			if (optCurrent.Checked)
			{
				if (optSummary.Checked)
				{
					frmRPViewerReport2.strReportType = "CURRENT";
					frmRPViewerReport2.strReportTable = "RPCurrentEmployment";
					frmRPViewerReport2.dblReportArrayNumber = 0m;
					frmRPViewerReport2.strReportSql = text;
				}
				else
				{
					frmRPViewerReport2.strReportType = "CURRENT DETAIL";
					frmRPViewerReport2.strReportArraySql[0] = text;
					frmRPViewerReport2.strReportArrayTable[0] = "RPCurrentEmployment";
					frmRPViewerReport2.strReportArraySql[1] = "SELECT code, last_name, first_name, middle_name, suffix, pagibig, philhealth, sss, tin, (SELECT TOP 1 Tax_Status.name FROM Employee_Tax_Status INNER JOIN Tax_Status ON Employee_Tax_Status.tax_status_code = Tax_Status.code WHERE employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeEndSelection) + "' ORDER BY [date] DESC) AS status, alias FROM Employee";
					frmRPViewerReport2.strReportArrayTable[1] = "Employee";
					frmRPViewerReport2.dblReportArrayNumber = 1m;
					frmRPViewerReport2.strReportSql = text;
				}
			}
			else if (optSummary.Checked)
			{
				frmRPViewerReport2.strReportType = "PREVIOUS";
				frmRPViewerReport2.strReportTable = "RPPreviousEmployment";
				frmRPViewerReport2.dblReportArrayNumber = 0m;
				frmRPViewerReport2.strReportSql = text;
			}
			else
			{
				frmRPViewerReport2.strReportType = "PREVIOUS DETAIL";
				frmRPViewerReport2.strReportArraySql[0] = text;
				frmRPViewerReport2.strReportArrayTable[0] = "RPPreviousEmployment";
				frmRPViewerReport2.strReportArraySql[1] = "SELECT code, last_name, first_name, middle_name, suffix, pagibig, philhealth, sss, tin, (SELECT TOP 1 Tax_Status.name FROM Employee_Tax_Status INNER JOIN Tax_Status ON Employee_Tax_Status.tax_status_code = Tax_Status.code WHERE employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeEndSelection) + "' ORDER BY [date] DESC) AS status, alias FROM Employee";
				frmRPViewerReport2.strReportArrayTable[1] = "Employee";
				frmRPViewerReport2.dblReportArrayNumber = 1m;
				frmRPViewerReport2.strReportSql = text;
			}
			frmRPViewerReport2.Show();
			frmRPViewerReport2.ProcessReport();
			Enabled = true;
		}
		else
		{
			Enabled = true;
			modMessages.NoRecordInfo();
		}
	}

	private void frmRPCurrentPreviousEmployment_Load(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		nudFromMonth.Value = 1m;
		if (DateAndTime.Now.Year > 2050)
		{
			nudFromYear.Value = 2050m;
		}
		else
		{
			nudFromYear.Value = new decimal(DateAndTime.Now.Year);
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
		CheckEndPeriod();
		datCalendarBeginning = datGlobeBeginSelection;
		datCalendarEnding = datToEndSelection;
	}

	private void nudOtherMonth_ValueChanged(object sender, EventArgs e)
	{
		CheckPeriod();
	}

	private void nudToMonth_ValueChanged(object sender, EventArgs e)
	{
		CheckEndPeriod();
	}

	private void nudOtherYear_ValueChanged(object sender, EventArgs e)
	{
		CheckPeriod();
		CheckEndPeriod();
	}
}
