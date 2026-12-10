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
public class frmTSPayrollPayslip : frmDialogOK
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("grpStyle")]
	private GroupBox _grpStyle;

	[CompilerGenerated]
	[AccessedThroughProperty("optHalf")]
	private RadioButton _optHalf;

	[CompilerGenerated]
	[AccessedThroughProperty("optVertical2C")]
	private RadioButton _optVertical2C;

	[CompilerGenerated]
	[AccessedThroughProperty("lblEmployeeName")]
	private Label _lblEmployeeName;

	[CompilerGenerated]
	[AccessedThroughProperty("lblMiddleName")]
	private Label _lblMiddleName;

	[CompilerGenerated]
	[AccessedThroughProperty("lblEmployeeCode")]
	private Label _lblEmployeeCode;

	[CompilerGenerated]
	[AccessedThroughProperty("grdAnnual")]
	private DataGridView _grdAnnual;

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
	[AccessedThroughProperty("DataGridViewTextBoxColumn3")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn3;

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
	[AccessedThroughProperty("grpType")]
	private GroupBox _grpType;

	[CompilerGenerated]
	[AccessedThroughProperty("optIncludeAdjustment")]
	private RadioButton _optIncludeAdjustment;

	[CompilerGenerated]
	[AccessedThroughProperty("optExcludeAdjustment")]
	private RadioButton _optExcludeAdjustment;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDateSet")]
	private Label _lblDateSet;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSalaryType")]
	private Label _lblSalaryType;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSalaryTypeData")]
	private Label _lblSalaryTypeData;

	[CompilerGenerated]
	[AccessedThroughProperty("grpRangeMonth")]
	private GroupBox _grpRangeMonth;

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
	[AccessedThroughProperty("dtpFrom")]
	private DateTimePicker _dtpFrom;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFrom")]
	private Label _lblFrom;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpTo")]
	private DateTimePicker _dtpTo;

	[CompilerGenerated]
	[AccessedThroughProperty("lblTo")]
	private Label _lblTo;

	[CompilerGenerated]
	[AccessedThroughProperty("grpRangeDay")]
	private GroupBox _grpRangeDay;

	public string strPayrollEmployeeName;

	public int intPayrollEmployeeCode;

	public DateTime datSetBegin;

	public DateTime datSetEnd;

	public string strSalaryType;

	public string strRangeType;

	public int intGlobeTaxPeriodYear;

	public int intGlobeTaxPeriodMonth;

	public DateTime datGlobeTaxStartPeriod;

	public DateTime datGlobeTaxEndPeriod;

	public int intLWPMonth;

	public int intLWPYear;

	public int intGlobeTaxPreviousPeriodYear;

	public int intGlobeTaxPreviousPeriodMonth;

	public DateTime datGlobeTaxPreviousStartPeriod;

	public DateTime datGlobeTaxPreviousEndPeriod;

	public bool blnPeriodEqualYearPeriod;

	private bool blnPass;

	private SqlDataAdapter myDAGrid;

	private DataSet myDSGrid;

	private DateTime datCurrentBegin;

	private DateTime datCurrentEnd;

	private bool blnComputeAdvance;

	private bool blnPayslipShow;

	private DateTime datGlobeBeginSelection;

	private DateTime datGlobeEndSelection;

	private string strCompanyPeriodSchedule;

	private int intCompanyPeriodMonth;

	private int intCompanyPeriodDay;

	private DateTime datGlobeEmploymentStart;

	private DateTime datGlobeEmploymentEnd;

	private string strGlobeEmploymentBenefit;

	private decimal decGlobeEmploymentAmount;

	private decimal decGlobePrintedFor13thMonth;

	private int intGlobeAnnualEmployeeEmploymentCalendarYearDays;

	private decimal decGlobePrintedForSIL;

	private int intGlobeAnnualEmployeeEmploymentEndCalendarYearDays;

	private int intGlobeAnnualCurrentEndPeriodMonth;

	private int intGlobeWithinCurrentEndPeriodMonth;

	private int intGlobeAnnualEmployeeEmploymentDays;

	private decimal decGlobeClaimTaxWithheld;

	private DateTime datGlobeBeginCalendarYear;

	private DateTime datGlobeEndCalendarYear;

	private int intGlobeSelectedPeriodMonth;

	private int intGlobeSelectedPeriodYear;

	private DateTime datGlobeGetStartingYearFromCheckPeriod;

	private bool blnGlobeCheck13thMonth;

	private bool blnGlobeCheckWeekTax;

	private bool blnGlobeCheckSemiTax;

	private SqlDataAdapter myMonthDAGrid;

	private DataSet myMonthDSGrid;

	private SqlDataAdapter myPayslipDAGrid;

	private DataSet myPayslipDSGrid;

	private SqlDataAdapter myPayslipAdvanceDAGrid;

	private DataSet myPayslipAdvanceDSGrid;

	private bool blnShowErContribution;

	private bool blnInsideGet13thMonth;

	private bool blnInsideGetAnnual;

	private string strInsideName;

	private string strTripFeatureON;

	private string strShowLoanBalance;

	public DateTime datSetUpBegin;

	public DateTime datSetUpEnd;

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

	internal virtual RadioButton optHalf
	{
		[CompilerGenerated]
		get
		{
			return _optHalf;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optHalf = value;
		}
	}

	internal virtual RadioButton optVertical2C
	{
		[CompilerGenerated]
		get
		{
			return _optVertical2C;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optVertical2C = value;
		}
	}

	internal virtual Label lblEmployeeName
	{
		[CompilerGenerated]
		get
		{
			return _lblEmployeeName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblEmployeeName = value;
		}
	}

	internal virtual Label lblMiddleName
	{
		[CompilerGenerated]
		get
		{
			return _lblMiddleName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblMiddleName = value;
		}
	}

	internal virtual Label lblEmployeeCode
	{
		[CompilerGenerated]
		get
		{
			return _lblEmployeeCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblEmployeeCode = value;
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

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn3
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn3 = value;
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

	internal virtual RadioButton optIncludeAdjustment
	{
		[CompilerGenerated]
		get
		{
			return _optIncludeAdjustment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optIncludeAdjustment = value;
		}
	}

	internal virtual RadioButton optExcludeAdjustment
	{
		[CompilerGenerated]
		get
		{
			return _optExcludeAdjustment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optExcludeAdjustment = value;
		}
	}

	internal virtual Label lblDateSet
	{
		[CompilerGenerated]
		get
		{
			return _lblDateSet;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDateSet = value;
		}
	}

	internal virtual Label lblSalaryType
	{
		[CompilerGenerated]
		get
		{
			return _lblSalaryType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblSalaryType = value;
		}
	}

	internal virtual Label lblSalaryTypeData
	{
		[CompilerGenerated]
		get
		{
			return _lblSalaryTypeData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblSalaryTypeData = value;
		}
	}

	internal virtual GroupBox grpRangeMonth
	{
		[CompilerGenerated]
		get
		{
			return _grpRangeMonth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpRangeMonth = value;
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
			_optWhole = value;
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
			_opt2nd = value;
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
			_opt1st = value;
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

	internal virtual GroupBox grpRangeDay
	{
		[CompilerGenerated]
		get
		{
			return _grpRangeDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpRangeDay = value;
		}
	}

	public frmTSPayrollPayslip()
	{
		Load += frmTSPayrollPayslip_Load;
		myDAGrid = new SqlDataAdapter();
		myDSGrid = new DataSet();
		blnComputeAdvance = true;
		blnPayslipShow = false;
		decGlobeEmploymentAmount = 0m;
		decGlobePrintedFor13thMonth = 0m;
		intGlobeAnnualEmployeeEmploymentCalendarYearDays = 0;
		decGlobePrintedForSIL = 0m;
		intGlobeAnnualEmployeeEmploymentEndCalendarYearDays = 0;
		decGlobeClaimTaxWithheld = 0m;
		blnGlobeCheck13thMonth = false;
		blnGlobeCheckWeekTax = false;
		blnGlobeCheckSemiTax = false;
		myMonthDAGrid = new SqlDataAdapter();
		myMonthDSGrid = new DataSet();
		myPayslipDAGrid = new SqlDataAdapter();
		myPayslipDSGrid = new DataSet();
		myPayslipAdvanceDAGrid = new SqlDataAdapter();
		myPayslipAdvanceDSGrid = new DataSet();
		blnInsideGet13thMonth = false;
		blnInsideGetAnnual = false;
		strInsideName = "";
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
		this._grpStyle = new System.Windows.Forms.GroupBox();
		this._optHalf = new System.Windows.Forms.RadioButton();
		this._optVertical2C = new System.Windows.Forms.RadioButton();
		this._lblEmployeeName = new System.Windows.Forms.Label();
		this._lblMiddleName = new System.Windows.Forms.Label();
		this._lblEmployeeCode = new System.Windows.Forms.Label();
		this._grdAnnual = new System.Windows.Forms.DataGridView();
		this._colEmployeeCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colBenefitRefCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colPayrollType = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colSalaryRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colPeriodMonth = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colSalaryRateType = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colDayCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colAbsent = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colPresent = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colTardiness = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colUndertime = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colDetailCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colDetailName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colRemark = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colMWEAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colCola = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colMWECola = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._grpType = new System.Windows.Forms.GroupBox();
		this._optIncludeAdjustment = new System.Windows.Forms.RadioButton();
		this._optExcludeAdjustment = new System.Windows.Forms.RadioButton();
		this._lblDateSet = new System.Windows.Forms.Label();
		this._lblSalaryType = new System.Windows.Forms.Label();
		this._lblSalaryTypeData = new System.Windows.Forms.Label();
		this._grpRangeMonth = new System.Windows.Forms.GroupBox();
		this._optWhole = new System.Windows.Forms.RadioButton();
		this._opt2nd = new System.Windows.Forms.RadioButton();
		this._opt1st = new System.Windows.Forms.RadioButton();
		this._dtpFrom = new System.Windows.Forms.DateTimePicker();
		this._lblFrom = new System.Windows.Forms.Label();
		this._dtpTo = new System.Windows.Forms.DateTimePicker();
		this._lblTo = new System.Windows.Forms.Label();
		this._grpRangeDay = new System.Windows.Forms.GroupBox();
		this._grpStyle.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._grdAnnual).BeginInit();
		this._grpType.SuspendLayout();
		this._grpRangeMonth.SuspendLayout();
		this._grpRangeDay.SuspendLayout();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(346, 284);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(402, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(372, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(354, 25);
		this.btnTitle.Text = " PAYROLL - PREVIEW PAYSLIP";
		this._grpStyle.Controls.Add(this._optHalf);
		this._grpStyle.Controls.Add(this._optVertical2C);
		this._grpStyle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpStyle.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpStyle.Location = new System.Drawing.Point(47, 135);
		this._grpStyle.Name = "grpStyle";
		this._grpStyle.Size = new System.Drawing.Size(150, 64);
		this._grpStyle.TabIndex = 0;
		this._grpStyle.TabStop = false;
		this._grpStyle.Text = "Style";
		this._optHalf.AutoSize = true;
		this._optHalf.Checked = true;
		this._optHalf.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optHalf.ForeColor = System.Drawing.Color.Black;
		this._optHalf.Location = new System.Drawing.Point(12, 16);
		this._optHalf.Name = "optHalf";
		this._optHalf.Size = new System.Drawing.Size(122, 19);
		this._optHalf.TabIndex = 0;
		this._optHalf.TabStop = true;
		this._optHalf.Text = "Horizontal Display";
		this._optHalf.UseVisualStyleBackColor = true;
		this._optVertical2C.AutoSize = true;
		this._optVertical2C.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optVertical2C.ForeColor = System.Drawing.Color.Black;
		this._optVertical2C.Location = new System.Drawing.Point(12, 38);
		this._optVertical2C.Name = "optVertical2C";
		this._optVertical2C.Size = new System.Drawing.Size(107, 19);
		this._optVertical2C.TabIndex = 1;
		this._optVertical2C.Text = "Vertical Display";
		this._optVertical2C.UseVisualStyleBackColor = true;
		this._lblEmployeeName.BackColor = System.Drawing.Color.White;
		this._lblEmployeeName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblEmployeeName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEmployeeName.ForeColor = System.Drawing.Color.Black;
		this._lblEmployeeName.Location = new System.Drawing.Point(163, 100);
		this._lblEmployeeName.Name = "lblEmployeeName";
		this._lblEmployeeName.Size = new System.Drawing.Size(263, 23);
		this._lblEmployeeName.TabIndex = 133;
		this._lblEmployeeName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblMiddleName.AutoSize = true;
		this._lblMiddleName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblMiddleName.ForeColor = System.Drawing.Color.Black;
		this._lblMiddleName.Location = new System.Drawing.Point(14, 104);
		this._lblMiddleName.Name = "lblMiddleName";
		this._lblMiddleName.Size = new System.Drawing.Size(61, 15);
		this._lblMiddleName.TabIndex = 131;
		this._lblMiddleName.Text = "Employee";
		this._lblEmployeeCode.BackColor = System.Drawing.Color.White;
		this._lblEmployeeCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblEmployeeCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEmployeeCode.ForeColor = System.Drawing.Color.Black;
		this._lblEmployeeCode.Location = new System.Drawing.Point(92, 100);
		this._lblEmployeeCode.Name = "lblEmployeeCode";
		this._lblEmployeeCode.Size = new System.Drawing.Size(65, 23);
		this._lblEmployeeCode.TabIndex = 132;
		this._lblEmployeeCode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
		this._grdAnnual.Columns.AddRange(this._colEmployeeCode, this._colBenefitRefCode, this._colPayrollType, this._colSalaryRate, this._colPeriodMonth, this._colSalaryRateType, this._colDayCode, this._colDate, this._colAbsent, this._colPresent, this._colTardiness, this._colUndertime, this._colDetailCode, this._colDetailName, this._colRemark, this._DataGridViewTextBoxColumn3, this._colMWEAmount, this._colCola, this._colMWECola);
		this._grdAnnual.DataMember = "RPPayslip";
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
		this._grdAnnual.Location = new System.Drawing.Point(12, 284);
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
		this._grdAnnual.Size = new System.Drawing.Size(260, 30);
		this._grdAnnual.TabIndex = 395;
		this._grdAnnual.TabStop = false;
		this._grdAnnual.Visible = false;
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
		this._colDetailName.DataPropertyName = "detail_name";
		this._colDetailName.HeaderText = "DETAIL";
		this._colDetailName.Name = "colDetailName";
		this._colDetailName.ReadOnly = true;
		this._colDetailName.Width = 120;
		this._colRemark.DataPropertyName = "remark";
		this._colRemark.HeaderText = "REMARK";
		this._colRemark.Name = "colRemark";
		this._colRemark.ReadOnly = true;
		this._DataGridViewTextBoxColumn3.DataPropertyName = "amount";
		dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle10.Format = "N2";
		dataGridViewCellStyle10.NullValue = null;
		this._DataGridViewTextBoxColumn3.DefaultCellStyle = dataGridViewCellStyle10;
		this._DataGridViewTextBoxColumn3.HeaderText = "AMT";
		this._DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3";
		this._DataGridViewTextBoxColumn3.ReadOnly = true;
		this._DataGridViewTextBoxColumn3.Width = 80;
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
		this._grpType.Controls.Add(this._optIncludeAdjustment);
		this._grpType.Controls.Add(this._optExcludeAdjustment);
		this._grpType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpType.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpType.Location = new System.Drawing.Point(47, 205);
		this._grpType.Name = "grpType";
		this._grpType.Size = new System.Drawing.Size(150, 73);
		this._grpType.TabIndex = 1;
		this._grpType.TabStop = false;
		this._grpType.Text = "Type";
		this._optIncludeAdjustment.AutoSize = true;
		this._optIncludeAdjustment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optIncludeAdjustment.ForeColor = System.Drawing.Color.Black;
		this._optIncludeAdjustment.Location = new System.Drawing.Point(12, 40);
		this._optIncludeAdjustment.Name = "optIncludeAdjustment";
		this._optIncludeAdjustment.Size = new System.Drawing.Size(132, 19);
		this._optIncludeAdjustment.TabIndex = 1;
		this._optIncludeAdjustment.Text = "Include Adjustment";
		this._optIncludeAdjustment.UseVisualStyleBackColor = true;
		this._optExcludeAdjustment.AutoSize = true;
		this._optExcludeAdjustment.Checked = true;
		this._optExcludeAdjustment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optExcludeAdjustment.ForeColor = System.Drawing.Color.Black;
		this._optExcludeAdjustment.Location = new System.Drawing.Point(12, 16);
		this._optExcludeAdjustment.Name = "optExcludeAdjustment";
		this._optExcludeAdjustment.Size = new System.Drawing.Size(134, 19);
		this._optExcludeAdjustment.TabIndex = 0;
		this._optExcludeAdjustment.TabStop = true;
		this._optExcludeAdjustment.Text = "Exclude Adjustment";
		this._optExcludeAdjustment.UseVisualStyleBackColor = true;
		this._lblDateSet.BackColor = System.Drawing.Color.Black;
		this._lblDateSet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblDateSet.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDateSet.ForeColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._lblDateSet.Location = new System.Drawing.Point(12, 65);
		this._lblDateSet.Name = "lblDateSet";
		this._lblDateSet.Size = new System.Drawing.Size(250, 23);
		this._lblDateSet.TabIndex = 397;
		this._lblDateSet.Text = "September 20, 2017";
		this._lblDateSet.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblSalaryType.AutoSize = true;
		this._lblSalaryType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSalaryType.ForeColor = System.Drawing.Color.Black;
		this._lblSalaryType.Location = new System.Drawing.Point(277, 131);
		this._lblSalaryType.Name = "lblSalaryType";
		this._lblSalaryType.Size = new System.Drawing.Size(68, 15);
		this._lblSalaryType.TabIndex = 399;
		this._lblSalaryType.Text = "Salary Type";
		this._lblSalaryTypeData.BackColor = System.Drawing.Color.White;
		this._lblSalaryTypeData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblSalaryTypeData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSalaryTypeData.Location = new System.Drawing.Point(223, 151);
		this._lblSalaryTypeData.Name = "lblSalaryTypeData";
		this._lblSalaryTypeData.Size = new System.Drawing.Size(171, 23);
		this._lblSalaryTypeData.TabIndex = 398;
		this._lblSalaryTypeData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._grpRangeMonth.Controls.Add(this._optWhole);
		this._grpRangeMonth.Controls.Add(this._opt2nd);
		this._grpRangeMonth.Controls.Add(this._opt1st);
		this._grpRangeMonth.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpRangeMonth.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpRangeMonth.Location = new System.Drawing.Point(223, 183);
		this._grpRangeMonth.Name = "grpRangeMonth";
		this._grpRangeMonth.Size = new System.Drawing.Size(171, 95);
		this._grpRangeMonth.TabIndex = 2;
		this._grpRangeMonth.TabStop = false;
		this._grpRangeMonth.Text = "Range Type";
		this._optWhole.AutoSize = true;
		this._optWhole.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optWhole.ForeColor = System.Drawing.Color.Black;
		this._optWhole.Location = new System.Drawing.Point(11, 64);
		this._optWhole.Name = "optWhole";
		this._optWhole.Size = new System.Drawing.Size(101, 19);
		this._optWhole.TabIndex = 2;
		this._optWhole.Text = "Whole Month";
		this._optWhole.UseVisualStyleBackColor = true;
		this._opt2nd.AutoSize = true;
		this._opt2nd.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._opt2nd.ForeColor = System.Drawing.Color.Black;
		this._opt2nd.Location = new System.Drawing.Point(11, 44);
		this._opt2nd.Name = "opt2nd";
		this._opt2nd.Size = new System.Drawing.Size(146, 19);
		this._opt2nd.TabIndex = 1;
		this._opt2nd.Text = "2nd Half of the Month";
		this._opt2nd.UseVisualStyleBackColor = true;
		this._opt1st.AutoSize = true;
		this._opt1st.Checked = true;
		this._opt1st.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._opt1st.ForeColor = System.Drawing.Color.Black;
		this._opt1st.Location = new System.Drawing.Point(11, 24);
		this._opt1st.Name = "opt1st";
		this._opt1st.Size = new System.Drawing.Size(142, 19);
		this._opt1st.TabIndex = 0;
		this._opt1st.TabStop = true;
		this._opt1st.Text = "1st Half of the Month";
		this._opt1st.UseVisualStyleBackColor = true;
		this._dtpFrom.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpFrom.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpFrom.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpFrom.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpFrom.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpFrom.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpFrom.CustomFormat = "MM/dd/yyyy";
		this._dtpFrom.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpFrom.Location = new System.Drawing.Point(57, 25);
		this._dtpFrom.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
		this._dtpFrom.Name = "dtpFrom";
		this._dtpFrom.Size = new System.Drawing.Size(100, 23);
		this._dtpFrom.TabIndex = 0;
		this._lblFrom.AutoSize = true;
		this._lblFrom.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFrom.ForeColor = System.Drawing.Color.Black;
		this._lblFrom.Location = new System.Drawing.Point(13, 29);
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
		this._dtpTo.Location = new System.Drawing.Point(57, 54);
		this._dtpTo.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
		this._dtpTo.Name = "dtpTo";
		this._dtpTo.Size = new System.Drawing.Size(100, 23);
		this._dtpTo.TabIndex = 1;
		this._lblTo.AutoSize = true;
		this._lblTo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblTo.ForeColor = System.Drawing.Color.Black;
		this._lblTo.Location = new System.Drawing.Point(13, 60);
		this._lblTo.Name = "lblTo";
		this._lblTo.Size = new System.Drawing.Size(19, 15);
		this._lblTo.TabIndex = 85;
		this._lblTo.Text = "To";
		this._grpRangeDay.Controls.Add(this._dtpFrom);
		this._grpRangeDay.Controls.Add(this._lblFrom);
		this._grpRangeDay.Controls.Add(this._lblTo);
		this._grpRangeDay.Controls.Add(this._dtpTo);
		this._grpRangeDay.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpRangeDay.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpRangeDay.Location = new System.Drawing.Point(223, 183);
		this._grpRangeDay.Name = "grpRangeDay";
		this._grpRangeDay.Size = new System.Drawing.Size(171, 95);
		this._grpRangeDay.TabIndex = 3;
		this._grpRangeDay.TabStop = false;
		this._grpRangeDay.Text = "Range Type";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(440, 325);
		base.Controls.Add(this._grpRangeDay);
		base.Controls.Add(this._grpRangeMonth);
		base.Controls.Add(this._lblSalaryType);
		base.Controls.Add(this._lblSalaryTypeData);
		base.Controls.Add(this._lblDateSet);
		base.Controls.Add(this._grpType);
		base.Controls.Add(this._lblEmployeeName);
		base.Controls.Add(this._lblMiddleName);
		base.Controls.Add(this._lblEmployeeCode);
		base.Controls.Add(this._grpStyle);
		base.Controls.Add(this._grdAnnual);
		base.Name = "frmTSPayrollPayslip";
		base.Controls.SetChildIndex(this._grdAnnual, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this._grpStyle, 0);
		base.Controls.SetChildIndex(this._lblEmployeeCode, 0);
		base.Controls.SetChildIndex(this._lblMiddleName, 0);
		base.Controls.SetChildIndex(this._lblEmployeeName, 0);
		base.Controls.SetChildIndex(this._grpType, 0);
		base.Controls.SetChildIndex(this._lblDateSet, 0);
		base.Controls.SetChildIndex(this._lblSalaryTypeData, 0);
		base.Controls.SetChildIndex(this._lblSalaryType, 0);
		base.Controls.SetChildIndex(this._grpRangeMonth, 0);
		base.Controls.SetChildIndex(this._grpRangeDay, 0);
		this._grpStyle.ResumeLayout(false);
		this._grpStyle.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._grdAnnual).EndInit();
		this._grpType.ResumeLayout(false);
		this._grpType.PerformLayout();
		this._grpRangeMonth.ResumeLayout(false);
		this._grpRangeMonth.PerformLayout();
		this._grpRangeDay.ResumeLayout(false);
		this._grpRangeDay.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void CheckStartPeriodYear()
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
		int num = intGlobeTaxPeriodMonth;
		int num2 = intGlobeTaxPeriodYear;
		string left = strCompanyPeriodSchedule;
		checked
		{
			if (Operators.CompareString(left, "R", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left, "I", TextCompare: false) != 0)
				{
					return;
				}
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
				DateTime dateTime = new DateTime(num2 + num5, month, intCompanyPeriodDay);
				int num9 = num;
				datGlobeGetStartingYearFromCheckPeriod = dateTime;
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
			else
			{
				DateTime dateTime = new DateTime(num2, num, 1);
				intGlobeSelectedPeriodYear = num2;
			}
		}
	}

	public void CheckPreviousPeriod(int intPreviousMonth, int intPreviousYear)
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
		int num = (Versioned.IsNumeric(intPreviousMonth) ? intPreviousMonth : 0);
		int num2 = (Versioned.IsNumeric(intPreviousYear) ? intPreviousYear : 0);
		string left = strCompanyPeriodSchedule;
		checked
		{
			if (Operators.CompareString(left, "R", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left, "I", TextCompare: false) != 0)
				{
					return;
				}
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
				DateTime dateTime = new DateTime(num2 + num5, month, intCompanyPeriodDay);
				datGlobeTaxPreviousStartPeriod = dateTime;
				datGlobeTaxPreviousEndPeriod = datGlobeTaxPreviousStartPeriod.AddMonths(1);
				datGlobeTaxPreviousEndPeriod = datGlobeTaxPreviousEndPeriod.AddDays(-1.0);
			}
			else
			{
				DateTime dateTime = new DateTime(num2, num, 1);
				datGlobeTaxPreviousStartPeriod = dateTime;
				datGlobeTaxPreviousEndPeriod = datGlobeTaxPreviousStartPeriod.AddMonths(1);
				datGlobeTaxPreviousEndPeriod = datGlobeTaxPreviousEndPeriod.AddDays(-1.0);
			}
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

	public decimal CheckEmploymentDay(int intEmployeeCode, DateTime datCurrentMonthStart, DateTime datCurrentMonthEnd)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT start_date, end_date, type FROM Employee_Employment WHERE status = 'O' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [start_date] <= '" + Conversions.ToString(datCurrentMonthEnd) + "' AND end_date >= '" + Conversions.ToString(datCurrentMonthStart) + "'";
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
		sqlCommand.CommandText = "SELECT start_date, end_date, type FROM Employee_Employment WHERE status = 'O' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [start_date] <= '" + Conversions.ToString(datCurrentMonthEnd) + "' AND end_date >= '" + Conversions.ToString(datCurrentMonthStart) + "'";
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

	public decimal CheckEmploymentDayEndCalendarYear(int intEmployeeCode, DateTime datCurrentMonthStart, DateTime datCurrentMonthEnd)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		bool flag = false;
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT start_date, end_date, type FROM Employee_Employment WHERE status = 'O' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [start_date] <= '" + Conversions.ToString(datCurrentMonthEnd) + "' AND end_date >= '" + Conversions.ToString(datCurrentMonthStart) + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		DateTime date;
		DateTime t;
		if (sqlDataReader.Read())
		{
			date = Conversions.ToDate(sqlDataReader.GetValue(0));
			t = Conversions.ToDate(sqlDataReader.GetValue(1));
			flag = false;
		}
		else
		{
			date = new DateTime(1, 1, 1);
			t = new DateTime(1, 1, 1);
			flag = true;
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		decimal result;
		if (!flag)
		{
			string left = strCompanyPeriodSchedule;
			DateTime dateTime = default;
			if (Operators.CompareString(left, "R", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left, "I", TextCompare: false) == 0)
				{
					dateTime = datGlobeGetStartingYearFromCheckPeriod;
				}
			}
			else
			{
				dateTime = new DateTime(intGlobeSelectedPeriodYear, 1, 1);
			}
			DateTime dateTime2 = dateTime.AddMonths(12).AddDays(-1.0);
			if (DateTime.Compare(t, dateTime2) > 0)
			{
				t = dateTime2;
			}
			result = new decimal(DateAndTime.DateDiff(DateInterval.Day, date, t.AddDays(1.0)));
		}
		else
		{
			result = 0m;
		}
		return result;
	}

	public decimal CheckEmploymentDaySummaryCalendarYear(int intEmployeeCode, DateTime datCurrentMonthStart, DateTime datCurrentMonthEnd)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string left = strCompanyPeriodSchedule;
		DateTime dateTime = default;
		if (Operators.CompareString(left, "R", TextCompare: false) != 0)
		{
			if (Operators.CompareString(left, "I", TextCompare: false) == 0)
			{
				dateTime = datGlobeGetStartingYearFromCheckPeriod;
			}
		}
		else
		{
			dateTime = new DateTime(intGlobeSelectedPeriodYear, 1, 1);
		}
		DateTime dateTime2 = dateTime.AddMonths(12).AddDays(-1.0);
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT start_date, end_date, type FROM Employee_Employment WHERE status = 'O' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [start_date] <= '" + Conversions.ToString(datCurrentMonthEnd) + "' AND end_date >= '" + Conversions.ToString(datCurrentMonthStart) + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		int num = default;
		if (sqlDataReader.Read())
		{
			do
			{
				DateTime dateTime3 = Conversions.ToDate(sqlDataReader.GetValue(0));
				DateTime t = Conversions.ToDate(sqlDataReader.GetValue(1));
				if (DateTime.Compare(dateTime3, dateTime) < 0)
				{
					dateTime3 = dateTime;
				}
				if (DateTime.Compare(t, dateTime2) > 0)
				{
					t = dateTime2;
				}
				else if (DateTime.Compare(t, datSetEnd) > 0)
				{
					t = datSetEnd;
				}
				num = checked((int)(num + DateAndTime.DateDiff(DateInterval.Day, dateTime3, t.AddDays(1.0))));
			}
			while (sqlDataReader.Read());
		}
		else
		{
			DateTime dateTime3 = new DateTime(1, 1, 1);
			DateTime t = new DateTime(1, 1, 1);
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		return new decimal(num);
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
		DataColumn[] array2 = new DataColumn[12];
		myMonthDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS ref_code, 0 AS period_month, '' AS payroll_type, 0.0 AS salary_rate, '' AS salary_rate_type, 0 AS day_type_code, 0.0 AS hour_absent, 0.0 AS hour_attendance, 0.0 AS hour_tardiness, 0.0 AS hour_undertime, 0 AS detail_code, CONVERT(date, '01/01/0001') AS [date], '' AS detail_name, '' AS remark, 0.0 AS amount, 0.0 AS mwe_amount, 0.0 AS cola, 0.0 AS mwe_cola, 0 AS trip_code, '' AS trip_name, 0 AS trip_type_code, '' AS trip_type_name FROM Payroll WHERE ref_code = 0", selectConnection);
		myMonthDAGrid.Fill(myMonthDSGrid, "RPPayrollAnnual");
		array2[0] = myMonthDSGrid.Tables[1].Columns["employee_code"];
		array2[1] = myMonthDSGrid.Tables[1].Columns["ref_code"];
		array2[2] = myMonthDSGrid.Tables[1].Columns["period_month"];
		array2[3] = myMonthDSGrid.Tables[1].Columns["payroll_type"];
		array2[4] = myMonthDSGrid.Tables[1].Columns["salary_rate"];
		array2[5] = myMonthDSGrid.Tables[1].Columns["salary_rate_type"];
		array2[6] = myMonthDSGrid.Tables[1].Columns["day_type_code"];
		array2[7] = myMonthDSGrid.Tables[1].Columns["date"];
		array2[8] = myMonthDSGrid.Tables[1].Columns["detail_code"];
		array2[9] = myMonthDSGrid.Tables[1].Columns["trip_code"];
		array2[10] = myMonthDSGrid.Tables[1].Columns["trip_type_code"];
		myMonthDSGrid.Tables[1].PrimaryKey = array2;
		DataColumn[] array3 = new DataColumn[1];
		myMonthDAGrid = new SqlDataAdapter("SELECT code, name FROM Day_Type", selectConnection);
		myMonthDAGrid.Fill(myMonthDSGrid, "Day_Type");
		array3[0] = myMonthDSGrid.Tables[2].Columns["code"];
		myMonthDSGrid.Tables[2].PrimaryKey = array3;
		DataColumn[] array4 = new DataColumn[1];
		myMonthDAGrid = new SqlDataAdapter("SELECT code, last_name, first_name, middle_name, suffix, pagibig, philhealth, sss, tin, atm_no, (SELECT TOP 1 Tax_Status.name FROM Employee_Tax_Status INNER JOIN Tax_Status ON Employee_Tax_Status.tax_status_code = Tax_Status.code WHERE employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datSetEnd) + "' ORDER BY [date] DESC) AS status, alias, (SELECT TOP 1 company_position FROM Employee_Salary_Rate WHERE employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datSetEnd) + "' ORDER BY [date] DESC) AS position FROM Employee", selectConnection);
		myMonthDAGrid.Fill(myMonthDSGrid, "Employee");
		array4[0] = myMonthDSGrid.Tables[3].Columns["code"];
		myMonthDSGrid.Tables[3].PrimaryKey = array4;
		DataColumn[] array5 = new DataColumn[4];
		myMonthDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS ref_code, 0 AS benefit_code, CONVERT(date, '01/01/0001') AS [date], '' AS benefit_name, '' AS pay_period, 0.0 AS max_amount, 0.0 AS amount, 0.0 AS mwe_amount FROM Payroll WHERE ref_code = 0", selectConnection);
		myMonthDAGrid.Fill(myMonthDSGrid, "RPPayrollDeMinimis");
		array5[0] = myMonthDSGrid.Tables[4].Columns["employee_code"];
		array5[1] = myMonthDSGrid.Tables[4].Columns["ref_code"];
		array5[2] = myMonthDSGrid.Tables[4].Columns["benefit_code"];
		array5[3] = myMonthDSGrid.Tables[4].Columns["date"];
		myMonthDSGrid.Tables[4].PrimaryKey = array5;
		myMonthDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS ref_code, 0 AS period_month, '' AS payroll_type, 0.0 AS salary_rate, '' AS salary_rate_type, 0 AS day_type_code, 0.0 AS hour_absent, 0.0 AS hour_attendance, 0.0 AS hour_tardiness, 0.0 AS hour_undertime, 0 AS detail_code, CONVERT(date, '01/01/0001') AS [date], '' AS detail_name, '' AS remark, 0.0 AS amount, 0.0 AS mwe_amount, 0.0 AS cola, 0.0 AS mwe_cola, 0 AS trip_code, '' AS trip_name, 0 AS trip_type_code, '' AS trip_type_name FROM Payroll WHERE ref_code = 0", selectConnection);
		myMonthDAGrid.Fill(myMonthDSGrid, "RPPayrollContribution");
		array[0] = myMonthDSGrid.Tables[5].Columns["employee_code"];
		array[1] = myMonthDSGrid.Tables[5].Columns["ref_code"];
		array[2] = myMonthDSGrid.Tables[5].Columns["period_month"];
		array[3] = myMonthDSGrid.Tables[5].Columns["payroll_type"];
		array[4] = myMonthDSGrid.Tables[5].Columns["salary_rate"];
		array[5] = myMonthDSGrid.Tables[5].Columns["salary_rate_type"];
		array[6] = myMonthDSGrid.Tables[5].Columns["day_type_code"];
		array[7] = myMonthDSGrid.Tables[5].Columns["date"];
		array[8] = myMonthDSGrid.Tables[5].Columns["detail_code"];
		array[9] = myMonthDSGrid.Tables[5].Columns["trip_code"];
		array[10] = myMonthDSGrid.Tables[5].Columns["trip_type_code"];
		myMonthDSGrid.Tables[5].PrimaryKey = array;
		DataColumn[] array6 = new DataColumn[11];
		myMonthDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS ref_code, 0 AS period_month, '' AS payroll_type, 0.0 AS salary_rate, '' AS salary_rate_type, 0 AS day_type_code, 0.0 AS hour_absent, 0.0 AS hour_attendance, 0.0 AS hour_tardiness, 0.0 AS hour_undertime, 0 AS detail_code, CONVERT(date, '01/01/0001') AS [date], '' AS detail_name, '' AS remark, 0.0 AS amount, 0.0 AS mwe_amount, 0.0 AS cola, 0.0 AS mwe_cola, '' AS MWE, 0 AS trip_code, '' AS trip_name, 0 AS trip_type_code, '' AS trip_type_name FROM Payroll WHERE ref_code = 0", selectConnection);
		myMonthDAGrid.Fill(myMonthDSGrid, "RPHiddenBenefit");
		array6[0] = myMonthDSGrid.Tables[6].Columns["employee_code"];
		array6[1] = myMonthDSGrid.Tables[6].Columns["ref_code"];
		array6[2] = myMonthDSGrid.Tables[6].Columns["period_month"];
		array6[3] = myMonthDSGrid.Tables[6].Columns["payroll_type"];
		array6[4] = myMonthDSGrid.Tables[6].Columns["salary_rate"];
		array6[5] = myMonthDSGrid.Tables[6].Columns["salary_rate_type"];
		array6[6] = myMonthDSGrid.Tables[6].Columns["day_type_code"];
		array6[7] = myMonthDSGrid.Tables[6].Columns["date"];
		array6[8] = myMonthDSGrid.Tables[6].Columns["detail_code"];
		array6[9] = myMonthDSGrid.Tables[6].Columns["trip_code"];
		array6[10] = myMonthDSGrid.Tables[6].Columns["trip_type_code"];
		myMonthDSGrid.Tables[6].PrimaryKey = array6;
		DataColumn[] array7 = new DataColumn[8];
		myMonthDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS ref_code, 0 AS period_month, CONVERT(date, '01/01/0001') AS date_day, 0 AS trip_code, '' AS trip_name, 0 AS destination_code, 0 AS trip_type_code, '' AS trip_type_name, '' AS basic_mode, 0.0 AS salary, 0.0 AS eemr, 0.0 AS cola, '' AS mwe, 0.0 AS no_work, 0.0 AS present FROM Payroll WHERE ref_code = 0", selectConnection);
		myMonthDAGrid.Fill(myMonthDSGrid, "RPPayrollTrip");
		array7[0] = myMonthDSGrid.Tables[7].Columns["employee_code"];
		array7[1] = myMonthDSGrid.Tables[7].Columns["ref_code"];
		array7[2] = myMonthDSGrid.Tables[7].Columns["period_month"];
		array7[3] = myMonthDSGrid.Tables[7].Columns["date_day"];
		array7[4] = myMonthDSGrid.Tables[7].Columns["trip_code"];
		array7[5] = myMonthDSGrid.Tables[7].Columns["destination_code"];
		array7[6] = myMonthDSGrid.Tables[7].Columns["trip_type_code"];
		array7[7] = myMonthDSGrid.Tables[7].Columns["basic_mode"];
		myMonthDSGrid.Tables[7].PrimaryKey = array7;
	}

	private void MonthGridDelete()
	{
		myMonthDSGrid.Clear();
	}

	private void PayslipFill(double dblCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[12];
		myPayslipDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS ref_code, 0 AS period_month, '' AS payroll_type, 0.0 AS salary_rate, '' AS salary_rate_type, 0 AS day_type_code, 0.0 AS hour_absent, 0.0 AS hour_attendance, 0.0 AS hour_tardiness, 0.0 AS hour_undertime, 0 AS detail_code, CONVERT(date, '01/01/0001') AS [date], '' AS detail_name, '' AS remark, 0.0 AS amount, 0.0 AS mwe_amount, 0.0 AS cola, 0.0 AS mwe_cola, 0 AS trip_code, '' AS trip_name, 0 AS trip_type_code, '' AS trip_type_name FROM Payroll WHERE ref_code = 0", selectConnection);
		myPayslipDAGrid.Fill(myPayslipDSGrid, "RPPayslip");
		array[0] = myPayslipDSGrid.Tables[0].Columns["employee_code"];
		array[1] = myPayslipDSGrid.Tables[0].Columns["ref_code"];
		array[2] = myPayslipDSGrid.Tables[0].Columns["period_month"];
		array[3] = myPayslipDSGrid.Tables[0].Columns["payroll_type"];
		array[4] = myPayslipDSGrid.Tables[0].Columns["salary_rate"];
		array[5] = myPayslipDSGrid.Tables[0].Columns["salary_rate_type"];
		array[6] = myPayslipDSGrid.Tables[0].Columns["day_type_code"];
		array[7] = myPayslipDSGrid.Tables[0].Columns["date"];
		array[8] = myPayslipDSGrid.Tables[0].Columns["detail_code"];
		array[9] = myPayslipDSGrid.Tables[0].Columns["remark"];
		array[10] = myPayslipDSGrid.Tables[0].Columns["trip_code"];
		array[11] = myPayslipDSGrid.Tables[0].Columns["trip_type_code"];
		myPayslipDSGrid.Tables[0].PrimaryKey = array;
		DataColumn[] array2 = new DataColumn[12];
		myPayslipDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS ref_code, 0 AS period_month, '' AS payroll_type, 0.0 AS salary_rate, '' AS salary_rate_type, 0 AS day_type_code, 0.0 AS hour_absent, 0.0 AS hour_attendance, 0.0 AS hour_tardiness, 0.0 AS hour_undertime, 0 AS detail_code, CONVERT(date, '01/01/0001') AS [date], '' AS detail_name, '' AS remark, 0.0 AS amount, 0.0 AS mwe_amount, 0.0 AS cola, 0.0 AS mwe_cola, 0 AS trip_code, '' AS trip_name, 0 AS trip_type_code, '' AS trip_type_name FROM Payroll WHERE ref_code = 0", selectConnection);
		myPayslipDAGrid.Fill(myPayslipDSGrid, "RPPayslipDeduction");
		array2[0] = myPayslipDSGrid.Tables[1].Columns["employee_code"];
		array2[1] = myPayslipDSGrid.Tables[1].Columns["ref_code"];
		array2[2] = myPayslipDSGrid.Tables[1].Columns["period_month"];
		array2[3] = myPayslipDSGrid.Tables[1].Columns["payroll_type"];
		array2[4] = myPayslipDSGrid.Tables[1].Columns["salary_rate"];
		array2[5] = myPayslipDSGrid.Tables[1].Columns["salary_rate_type"];
		array2[6] = myPayslipDSGrid.Tables[1].Columns["day_type_code"];
		array2[7] = myPayslipDSGrid.Tables[1].Columns["date"];
		array2[8] = myPayslipDSGrid.Tables[1].Columns["detail_code"];
		array2[9] = myPayslipDSGrid.Tables[1].Columns["remark"];
		array2[10] = myPayslipDSGrid.Tables[1].Columns["trip_code"];
		array2[11] = myPayslipDSGrid.Tables[1].Columns["trip_type_code"];
		myPayslipDSGrid.Tables[1].PrimaryKey = array2;
		DataColumn[] array3 = new DataColumn[1];
		myPayslipDAGrid = new SqlDataAdapter("SELECT code, last_name, first_name, middle_name, suffix, pagibig, philhealth, sss, tin, atm_no, (SELECT TOP 1 Tax_Status.name FROM Employee_Tax_Status INNER JOIN Tax_Status ON Employee_Tax_Status.tax_status_code = Tax_Status.code WHERE employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datSetEnd) + "' ORDER BY [date] DESC) AS status, alias, (SELECT TOP 1 Employee_Salary_Rate.company_position FROM Employee_Salary_Rate WHERE employee_code = Employee.code AND [date]  <='" + Conversions.ToString(datSetEnd) + "' ORDER BY [date] DESC) AS position, (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE employee_code = Employee.code AND [date]  <='" + Conversions.ToString(datSetEnd) + "' ORDER BY [date] DESC) AS department, '' AS remark FROM Employee", selectConnection);
		myPayslipDAGrid.Fill(myPayslipDSGrid, "Employee");
		array3[0] = myPayslipDSGrid.Tables[2].Columns["code"];
		myPayslipDSGrid.Tables[2].PrimaryKey = array3;
		DataColumn[] array4 = new DataColumn[1];
		myPayslipDAGrid = new SqlDataAdapter("SELECT * FROM Day_Type", selectConnection);
		myPayslipDAGrid.Fill(myPayslipDSGrid, "Day_Type");
		array4[0] = myPayslipDSGrid.Tables[3].Columns["code"];
		myPayslipDSGrid.Tables[3].PrimaryKey = array4;
		DataColumn[] array5 = new DataColumn[1];
		myPayslipDAGrid = new SqlDataAdapter("SELECT Company_Policy.code, Company_Policy.show_er_contribution, Company_Policy.show_monthly_salary, Company_Policy.monthly_salary_include_adjustment, Company_Profile.picture_path FROM Company_Policy INNER JOIN Company_Profile ON Company_Policy.code = Company_Profile.code", selectConnection);
		myPayslipDAGrid.Fill(myPayslipDSGrid, "Company_Policy");
		array5[0] = myPayslipDSGrid.Tables[4].Columns["code"];
		myPayslipDSGrid.Tables[4].PrimaryKey = array5;
		DataColumn[] array6 = new DataColumn[8];
		myPayslipDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS ref_code, 0 AS period_month, CONVERT(date, '01/01/0001') AS date_day, 0 AS trip_code, '' AS trip_name, 0 AS destination_code, 0 AS trip_type_code, '' AS trip_type_name, '' AS basic_mode, 0.0 AS salary, 0.0 AS eemr, 0.0 AS cola, '' AS mwe, 0.0 AS no_work, 0.0 AS present FROM Payroll WHERE ref_code = 0", selectConnection);
		myPayslipDAGrid.Fill(myPayslipDSGrid, "RPPayslipTrip");
		array6[0] = myPayslipDSGrid.Tables[5].Columns["employee_code"];
		array6[1] = myPayslipDSGrid.Tables[5].Columns["ref_code"];
		array6[2] = myPayslipDSGrid.Tables[5].Columns["period_month"];
		array6[3] = myPayslipDSGrid.Tables[5].Columns["date_day"];
		array6[4] = myPayslipDSGrid.Tables[5].Columns["trip_code"];
		array6[5] = myPayslipDSGrid.Tables[5].Columns["destination_code"];
		array6[6] = myPayslipDSGrid.Tables[5].Columns["trip_type_code"];
		array6[7] = myPayslipDSGrid.Tables[5].Columns["basic_mode"];
		myPayslipDSGrid.Tables[5].PrimaryKey = array6;
	}

	private void PayslipGridDelete()
	{
		myPayslipDSGrid.Clear();
	}

	public void PSCheckEmploymentStatus(int intEmployeeCode, DateTime datCurrentMonthStart, DateTime datCurrentMonthEnd, ref bool blnGettingAnnual, ref DateTime datStart, ref DateTime datEnd, ref string strBenefit)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		blnGettingAnnual = false;
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT start_date, end_date, type FROM Employee_Employment WHERE status = 'O' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [start_date] <= '" + Conversions.ToString(datCurrentMonthEnd) + "' AND end_date >= '" + Conversions.ToString(datCurrentMonthStart) + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			if ((Operators.CompareString(strSalaryType, "M", TextCompare: false) == 0) | (Operators.CompareString(strSalaryType, "B", TextCompare: false) == 0))
			{
				if ((datCurrentMonthEnd.Year == Conversions.ToDate(sqlDataReader.GetValue(1)).Year) & (datCurrentMonthEnd.Month == Conversions.ToDate(sqlDataReader.GetValue(1)).Month))
				{
					if (DateTime.Compare(datGlobeTaxEndPeriod, datSetEnd) == 0)
					{
						blnGettingAnnual = true;
						strBenefit = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2)));
					}
				}
				else
				{
					blnGettingAnnual = false;
					strBenefit = "";
				}
			}
			else if ((datCurrentMonthEnd.Year == Conversions.ToDate(sqlDataReader.GetValue(1)).Year) & (datCurrentMonthEnd.Month == Conversions.ToDate(sqlDataReader.GetValue(1)).Month) & (datCurrentMonthEnd.Day >= Conversions.ToDate(sqlDataReader.GetValue(1)).Day))
			{
				blnGettingAnnual = true;
				strBenefit = Conversions.ToString(sqlDataReader.GetValue(2));
			}
			else
			{
				blnGettingAnnual = false;
				strBenefit = "";
			}
			datStart = Conversions.ToDate(sqlDataReader.GetValue(0));
			datEnd = Conversions.ToDate(sqlDataReader.GetValue(1));
		}
		else
		{
			datStart = new DateTime(1, 1, 1);
			datEnd = new DateTime(1, 1, 1);
			strBenefit = "";
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		string left = strCompanyPeriodSchedule;
		if (Operators.CompareString(left, "R", TextCompare: false) != 0)
		{
			if (Operators.CompareString(left, "I", TextCompare: false) == 0)
			{
				datGlobeBeginCalendarYear = datGlobeGetStartingYearFromCheckPeriod;
			}
		}
		else
		{
			datGlobeBeginCalendarYear = new DateTime(intGlobeSelectedPeriodYear, 1, 1);
		}
		datGlobeEndCalendarYear = datGlobeBeginCalendarYear.AddMonths(12);
		datGlobeEndCalendarYear = datGlobeEndCalendarYear.AddDays(-1.0);
		checked
		{
			if (DateTime.Compare(datEnd, datGlobeEndCalendarYear) < 0)
			{
				DateTime dateTime = datGlobeEndCalendarYear;
				int num = 12;
				int num2 = -1;
				do
				{
					dateTime = datGlobeEndCalendarYear.AddMonths(num2);
					if (DateTime.Compare(datEnd, dateTime) > 0)
					{
						intGlobeWithinCurrentEndPeriodMonth = num;
						break;
					}
					num--;
					num2--;
				}
				while (num != 0);
			}
			else
			{
				intGlobeWithinCurrentEndPeriodMonth = 12;
			}
		}
	}

	private void PSComputeAdvance13thMonth(int intEmployeeCode, DateTime datBeginCoverage, DateTime datEndCoverage)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[12];
		object[] array2 = new object[4];
		decimal num = 0m;
		decimal num2 = 0m;
		DataTable dataTable = myMonthDSGrid.Tables["RPPayrollAnnual"];
		DataRow[] array3 = dataTable.Select("employee_code = " + Conversions.ToString(intEmployeeCode));
		DataRow dataRow;
		for (int i = 0; i < array3.Length; i = checked(i + 1))
		{
			dataRow = array3[i];
			object left = dataRow["payroll_type"];
			if (Operators.ConditionalCompareObjectEqual(left, "PA", TextCompare: false))
			{
				if (Operators.ConditionalCompareObjectEqual(dataRow["day_type_code"], 1, TextCompare: false))
				{
					num = Conversions.ToDecimal(Operators.AddObject(num, dataRow["amount"]));
					num = Conversions.ToDecimal(Operators.AddObject(num, dataRow["mwe_amount"]));
				}
			}
			else if (Operators.ConditionalCompareObjectEqual(left, "PAI", TextCompare: false))
			{
				num = Conversions.ToDecimal(Operators.AddObject(num, dataRow["amount"]));
				num = Conversions.ToDecimal(Operators.AddObject(num, dataRow["mwe_amount"]));
			}
		}
		bool flag = false;
		decimal num3 = 0m;
		string left2 = strCompanyPeriodSchedule;
		DateTime dateTime = default;
		if (Operators.CompareString(left2, "R", TextCompare: false) != 0)
		{
			if (Operators.CompareString(left2, "I", TextCompare: false) == 0)
			{
				dateTime = datGlobeGetStartingYearFromCheckPeriod;
			}
		}
		else
		{
			dateTime = new DateTime(intGlobeSelectedPeriodYear, 1, 1);
		}
		DateTime dateTime2 = ((DateTime.Compare(datSetEnd, datEndCoverage) >= 0) ? datEndCoverage : datSetEnd);
		if (decimal.Compare(CheckEmploymentDaySummaryCalendarYear(intEmployeeCode, dateTime, dateTime2), 30m) >= 0)
		{
			flag = true;
		}
		if (flag)
		{
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandText = "SELECT SUM(amount) FROM PaySlip_Advance WHERE adjustment_code = " + Conversions.ToString(5) + " AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND advance_date BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "'";
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				num3 = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)))) ? Conversions.ToDecimal(sqlDataReader.GetValue(0)) : 0m);
			}
			else
			{
				num3 = 0m;
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			num2 = decimal.Subtract(Conversions.ToDecimal(Strings.Format(decimal.Divide(num, 12m), "#,##0.00")), num3);
		}
		if (decimal.Compare(num2, 0m) <= 0)
		{
			return;
		}
		dataTable = myPayslipAdvanceDSGrid.Tables["PaySlip_Advance"];
		array2[0] = 0;
		array2[1] = Strings.Format(datSetEnd, "MM/dd/yyyy");
		array2[2] = intEmployeeCode;
		array2[3] = 5;
		dataRow = dataTable.Rows.Find(array2);
		if (dataRow == null)
		{
			dataRow = dataTable.NewRow();
			dataRow["payslip_no"] = 0;
			dataRow["period_year"] = intGlobeTaxPeriodYear;
			dataRow["period_month"] = intGlobeTaxPeriodMonth;
			dataRow["advance_date"] = Strings.Format(datSetEnd, "MM/dd/yyyy");
			dataRow["employee_code"] = intEmployeeCode;
			dataRow["adjustment_code"] = 5;
			dataRow["amount"] = num2;
			dataTable.Rows.Add(dataRow);
			dataTable = myPayslipDSGrid.Tables["RPPayslip"];
			array[0] = intEmployeeCode;
			array[1] = 0;
			array[2] = 0;
			array[3] = "A13";
			array[4] = 0;
			array[5] = "";
			array[6] = 0;
			array[7] = Strings.Format(datSetEnd, "MM/dd/yyyy");
			array[8] = 5;
			array[9] = "";
			array[10] = 0;
			array[11] = 0;
			dataRow = dataTable.Rows.Find(array);
			if (dataRow == null)
			{
				dataRow = dataTable.NewRow();
				dataRow["employee_code"] = intEmployeeCode;
				dataRow["ref_code"] = 0;
				dataRow["period_month"] = 0;
				dataRow["payroll_type"] = "A13";
				dataRow["salary_rate"] = 0;
				dataRow["salary_rate_type"] = "";
				dataRow["day_type_code"] = 0;
				dataRow["date"] = Strings.Format(datSetEnd, "MM/dd/yyyy");
				dataRow["detail_code"] = 5;
				dataRow["detail_name"] = "Advance 13th Month";
				dataRow["hour_absent"] = 0;
				dataRow["hour_attendance"] = 0;
				dataRow["remark"] = "";
				dataRow["amount"] = num2;
				dataRow["mwe_amount"] = 0;
				dataRow["cola"] = 0;
				dataRow["mwe_cola"] = 0;
				dataRow["trip_code"] = 0;
				dataRow["trip_name"] = "";
				dataRow["trip_type_code"] = 0;
				dataRow["trip_type_name"] = "";
				dataTable.Rows.Add(dataRow);
			}
		}
		else
		{
			modMessages.ItemInError();
		}
	}

	private void PSComputeAdvanceDeduction(int intEmployeeCode, string strTypeTax, DateTime datEndCoverage)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[12];
		object[] array2 = new object[4];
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
		DataTable dataTable = myPayslipDSGrid.Tables["RPPayslip"];
		DataRow[] array3 = dataTable.Select("employee_code = " + Conversions.ToString(intEmployeeCode) + " AND payroll_type <> 'D'");
		DataRow dataRow;
		for (int i = 0; i < array3.Length; i = checked(i + 1))
		{
			dataRow = array3[i];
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
					num9 = Conversions.ToDecimal(Operators.AddObject(num9, dataRow["amount"]));
					num10 = Conversions.ToDecimal(Operators.AddObject(num10, dataRow["mwe_amount"]));
				}
			}
			else if (Operators.ConditionalCompareObjectEqual(left, "PAE", TextCompare: false))
			{
				num11 = Conversions.ToDecimal(Operators.AddObject(num11, dataRow["cola"]));
				num12 = Conversions.ToDecimal(Operators.AddObject(num12, dataRow["mwe_cola"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left, "PAI", TextCompare: false))
			{
				num = Conversions.ToDecimal(Operators.AddObject(num, dataRow["amount"]));
				num2 = Conversions.ToDecimal(Operators.AddObject(num2, dataRow["mwe_amount"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left, "PAO", TextCompare: false))
			{
				num9 = Conversions.ToDecimal(Operators.AddObject(num9, dataRow["amount"]));
				num10 = Conversions.ToDecimal(Operators.AddObject(num10, dataRow["mwe_amount"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left, "TP", TextCompare: false))
			{
				num = Conversions.ToDecimal(Operators.AddObject(num, dataRow["amount"]));
				num2 = Conversions.ToDecimal(Operators.AddObject(num2, dataRow["mwe_amount"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left, "TPN", TextCompare: false))
			{
				num9 = Conversions.ToDecimal(Operators.AddObject(num9, dataRow["amount"]));
				num10 = Conversions.ToDecimal(Operators.AddObject(num10, dataRow["mwe_amount"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left, "B", TextCompare: false))
			{
				num3 = Conversions.ToDecimal(Operators.AddObject(num3, dataRow["amount"]));
				num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["mwe_amount"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left, "I", TextCompare: false))
			{
				num5 = Conversions.ToDecimal(Operators.AddObject(num5, dataRow["amount"]));
				num6 = Conversions.ToDecimal(Operators.AddObject(num6, dataRow["mwe_amount"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left, "F", TextCompare: false))
			{
				num7 = Conversions.ToDecimal(Operators.AddObject(num7, dataRow["amount"]));
				num8 = Conversions.ToDecimal(Operators.AddObject(num8, dataRow["mwe_amount"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left, "SEP", TextCompare: false))
			{
				num13 = Conversions.ToDecimal(Operators.AddObject(num13, dataRow["amount"]));
				num14 = Conversions.ToDecimal(Operators.AddObject(num14, dataRow["mwe_amount"]));
			}
		}
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		num15 = decimal.Add(decimal.Add(decimal.Add(num, num9), num7), num11);
		num15 = decimal.Subtract(decimal.Subtract(num15, num5), num6);
		if (Operators.CompareString(strTypeTax, "W", TextCompare: false) == 0)
		{
			sqlCommand.CommandText = "SELECT from_range, tax_due, percent_over FROM Table_Withholding_Tax_Weekly INNER JOIN Table_Withholding_Tax_Weekly_Detail ON Table_Withholding_Tax_Weekly.code = Table_Withholding_Tax_Weekly_Detail.ref_code WHERE (from_range <= " + Conversions.ToString(num15) + " AND to_range >= " + Conversions.ToString(num15) + ") AND Table_Withholding_Tax_Weekly.[date] <='" + Conversions.ToString(datEndCoverage) + "' ORDER BY Table_Withholding_Tax_Weekly.[date] DESC";
		}
		else
		{
			sqlCommand.CommandText = "SELECT from_range, tax_due, percent_over FROM Table_Withholding_Tax_Semi INNER JOIN Table_Withholding_Tax_Semi_Detail ON Table_Withholding_Tax_Semi.code = Table_Withholding_Tax_Semi_Detail.ref_code WHERE (from_range <= " + Conversions.ToString(num15) + " AND to_range >= " + Conversions.ToString(num15) + ") AND Table_Withholding_Tax_Semi.[date] <='" + Conversions.ToString(datEndCoverage) + "' ORDER BY Table_Withholding_Tax_Semi.[date] DESC";
		}
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		num16 = ((!sqlDataReader.Read()) ? 0m : Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(1).ToDouble() + (Convert.ToDouble(num15) - (sqlDataReader.GetSqlMoney(0).ToDouble() - 0.01)) * (sqlDataReader.GetSqlMoney(2).ToDouble() / 100.0), "#.00")));
		sqlDataReader.Close();
		sqlConnection.Close();
		if (decimal.Compare(num16, 0m) <= 0)
		{
			return;
		}
		dataTable = myPayslipDSGrid.Tables["RPPayslip"];
		array[0] = intEmployeeCode;
		array[1] = 0;
		array[2] = 0;
		array[3] = "DWT";
		array[4] = 0;
		array[5] = "";
		array[6] = 0;
		array[7] = Strings.Format(datSetEnd, "MM/dd/yyyy");
		if (Operators.CompareString(strTypeTax, "W", TextCompare: false) == 0)
		{
			array[8] = 1;
		}
		else
		{
			array[8] = 2;
		}
		array[9] = "";
		array[10] = 0;
		array[11] = 0;
		dataRow = dataTable.Rows.Find(array);
		if (dataRow == null)
		{
			dataRow = dataTable.NewRow();
			dataRow["employee_code"] = intEmployeeCode;
			dataRow["ref_code"] = 0;
			dataRow["period_month"] = 0;
			dataRow["payroll_type"] = "DWT";
			dataRow["salary_rate"] = 0;
			dataRow["salary_rate_type"] = "";
			dataRow["day_type_code"] = 0;
			dataRow["date"] = Strings.Format(datSetEnd, "MM/dd/yyyy");
			if (Operators.CompareString(strTypeTax, "W", TextCompare: false) == 0)
			{
				dataRow["detail_code"] = 1;
				dataRow["detail_name"] = "Advance Weekly Tax";
			}
			else
			{
				dataRow["detail_code"] = 2;
				dataRow["detail_name"] = "Advance Semi-Monthly Tax";
			}
			dataRow["hour_absent"] = 0;
			dataRow["hour_attendance"] = 0;
			dataRow["remark"] = "";
			dataRow["amount"] = num16;
			dataRow["mwe_amount"] = 0;
			dataRow["cola"] = 0;
			dataRow["mwe_cola"] = 0;
			dataRow["trip_code"] = 0;
			dataRow["trip_name"] = "";
			dataRow["trip_type_code"] = 0;
			dataRow["trip_type_name"] = "";
			dataTable.Rows.Add(dataRow);
			dataTable = myPayslipAdvanceDSGrid.Tables["PaySlip_Advance"];
			array2[0] = 0;
			array2[1] = Strings.Format(datSetEnd, "MM/dd/yyyy");
			array2[2] = intEmployeeCode;
			if (Operators.CompareString(strTypeTax, "W", TextCompare: false) == 0)
			{
				array2[3] = 1;
			}
			else
			{
				array2[3] = 2;
			}
			dataRow = dataTable.Rows.Find(array2);
			if (dataRow == null)
			{
				dataRow = dataTable.NewRow();
				dataRow["payslip_no"] = 0;
				dataRow["period_year"] = intGlobeTaxPeriodYear;
				dataRow["period_month"] = intGlobeTaxPeriodMonth;
				dataRow["advance_date"] = Strings.Format(datSetEnd, "MM/dd/yyyy");
				dataRow["employee_code"] = intEmployeeCode;
				if (Operators.CompareString(strTypeTax, "W", TextCompare: false) == 0)
				{
					dataRow["adjustment_code"] = 1;
				}
				else
				{
					dataRow["adjustment_code"] = 2;
				}
				dataRow["amount"] = num16;
				dataTable.Rows.Add(dataRow);
			}
			else
			{
				modMessages.ItemInError();
			}
		}
		else
		{
			modMessages.ItemInError();
		}
	}

	private void PSComputeDebtSummary(int intEmployeeCode, string strName, DateTime datBeginCoverage, DateTime datEndCoverage, string strTableMode)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[12];
		decimal num = 0m;
		decimal num2 = 0m;
		decimal num3 = 0m;
		decimal num4 = 0m;
		int num5 = 0;
		string[] array2 = new string[3] { "DEBT C", "DEBT P", "DEBT S" };
		string[] array3 = new string[3] { "C", "P", "S" };
		string[] array4 = new string[3] { "Company Loan", "Pagibig Loan", "SSS Loan" };
		string[] array5 = new string[3] { "Company_Loan", "Pagibig_Loan", "SSS_Loan" };
		string[] array6 = new string[3] { "remark", "reference_no", "reference_no" };
		string[] array7 = new string[3] { "0 AS interest", "interest", "interest" };
		_ = new string[9]
		{
			Conversions.ToString(0),
			Conversions.ToString(0),
			Conversions.ToString(0),
			Conversions.ToString(0),
			Conversions.ToString(0),
			Conversions.ToString(0),
			Conversions.ToString(1),
			Conversions.ToString(2),
			Conversions.ToString(3)
		};
		DataTable dataTable = myPayslipDSGrid.Tables["RPPayslip"];
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT period_month FROM Payroll WHERE '" + Conversions.ToString(datEndCoverage) + "' BETWEEN from_date AND end_date AND employee_code = " + Conversions.ToString(intEmployeeCode);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			num5 = Conversions.ToInteger(sqlDataReader.GetValue(0));
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT employee_code, form_no, remark,  amount_loan, amount_paid, (SELECT SUM(Payroll_Loan.amount) FROM Payroll INNER JOIN Payroll_Loan ON Payroll.ref_code = Payroll_Loan.ref_code AND Payroll_Loan.date_day > '" + Strings.Format(datEndCoverage, "MM/dd/yyyy") + "' AND Payroll.employee_code = Company_Loan.employee_code AND Company_Loan.form_no = Payroll_Loan.form_no AND loan_type = 'C') AS future_payment, (SELECT SUM(Off_Payroll_Loan.amount) FROM Off_Payroll INNER JOIN Off_Payroll_Loan ON Off_Payroll.ref_code = Off_Payroll_Loan.ref_code AND Off_Payroll_Loan.date_day > '" + Strings.Format(datEndCoverage, "MM/dd/yyyy") + "' AND Off_Payroll.employee_code = Company_Loan.employee_code AND Company_Loan.form_no = Off_Payroll_Loan.form_no AND loan_type = 'C') AS off_future_payment FROM Company_Loan WHERE status = 1 AND '" + Strings.Format(datEndCoverage, "MM/dd/yyyy") + "' >= start_deduction AND employee_code = " + Conversions.ToString(intEmployeeCode);
		int num6 = 0;
		do
		{
			sqlCommand.CommandText = "SELECT employee_code, form_no, " + array6[num6] + ",  amount_loan, " + array7[num6] + ", amount_paid, (SELECT SUM(Payroll_Loan.amount) FROM Payroll INNER JOIN Payroll_Loan ON Payroll.ref_code = Payroll_Loan.ref_code AND Payroll_Loan.date_day > '" + Strings.Format(datEndCoverage, "MM/dd/yyyy") + "' AND Payroll.employee_code = " + array5[num6] + ".employee_code AND " + array5[num6] + ".form_no = Payroll_Loan.form_no AND loan_type = '" + array3[num6] + "') AS future_payment, (SELECT SUM(Off_Payroll_Loan.amount) FROM Off_Payroll INNER JOIN Off_Payroll_Loan ON Off_Payroll.ref_code = Off_Payroll_Loan.ref_code AND Off_Payroll_Loan.date_day > '" + Strings.Format(datEndCoverage, "MM/dd/yyyy") + "' AND Off_Payroll.employee_code = " + array5[num6] + ".employee_code AND " + array5[num6] + ".form_no = Off_Payroll_Loan.form_no AND loan_type = '" + array3[num6] + "') AS off_future_payment FROM " + array5[num6] + " WHERE status = 1 AND '" + Strings.Format(datEndCoverage, "MM/dd/yyyy") + "' >= start_deduction AND employee_code = " + Conversions.ToString(intEmployeeCode);
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				do
				{
					num = Conversions.ToDecimal(sqlDataReader.GetValue(5));
					num2 = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(6)))) ? Conversions.ToDecimal(sqlDataReader.GetValue(6)) : 0m);
					num4 = Conversions.ToDecimal(Operators.AddObject(Right: (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(7)))) ? Conversions.ToDecimal(sqlDataReader.GetValue(7)) : 0m, Left: Operators.AddObject(Operators.SubtractObject(Operators.AddObject(sqlDataReader.GetValue(3), sqlDataReader.GetValue(4)), num), num2)));
					if (decimal.Compare(num4, 0m) <= 0)
					{
						continue;
					}
					array[0] = intEmployeeCode;
					array[1] = 0;
					array[2] = num5;
					array[3] = array2[num6];
					array[4] = 0;
					array[5] = "";
					array[6] = 0;
					array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
					array[8] = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(1));
					array[9] = "";
					array[10] = 0;
					array[11] = 0;
					DataRow dataRow = dataTable.Rows.Find(array);
					if (dataRow == null)
					{
						dataRow = dataTable.NewRow();
						dataRow["employee_code"] = intEmployeeCode;
						dataRow["ref_code"] = 0;
						dataRow["period_month"] = num5;
						dataRow["payroll_type"] = array2[num6];
						dataRow["salary_rate"] = 0;
						dataRow["salary_rate_type"] = "";
						dataRow["day_type_code"] = 0;
						dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
						dataRow["detail_code"] = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(1));
						if (Operators.CompareString(array3[num6], "C", TextCompare: false) == 0)
						{
							dataRow["detail_name"] = Operators.ConcatenateObject(Operators.ConcatenateObject(array4[num6] + " ", sqlDataReader.GetValue(1)), ": ");
						}
						else
						{
							dataRow["detail_name"] = array4[num6];
						}
						dataRow["amount"] = num4;
						dataRow["mwe_amount"] = 0;
						dataRow["hour_absent"] = 0;
						dataRow["hour_attendance"] = 0;
						dataRow["remark"] = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(2));
						dataRow["cola"] = 0;
						dataRow["mwe_cola"] = 0;
						dataRow["trip_code"] = 0;
						dataRow["trip_name"] = "";
						dataRow["trip_type_code"] = 0;
						dataRow["trip_type_name"] = "";
						dataTable.Rows.Add(dataRow);
					}
					else
					{
						modMessages.ReportError();
					}
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			num6 = checked(num6 + 1);
		}
		while (num6 <= 2);
		sqlConnection.Close();
	}

	private void PSComputeEmploymentSeparationBenefit(int intEmployeeCode, string strName, DateTime datBeginCoverage, DateTime datEndCoverage, string strTableMode)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[12];
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		decimal num4 = 0m;
		decimal d = 0m;
		decimal value = 0m;
		decimal d2 = 0m;
		decimal num5 = 0m;
		decimal num6 = 0m;
		decimal num7 = 0m;
		decimal num8 = 0m;
		bool flag = false;
		decimal num9 = 0m;
		decimal num10 = 0m;
		DataTable dataTable = myPayslipDSGrid.Tables["RPPayslip"];
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT TOP 1 [type], eemr, salary, cola, mwe FROM Employee_Salary_Rate WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [date] <= '" + Conversions.ToString(datGlobeEmploymentEnd) + "' ORDER BY [date] DESC";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			string left = Conversions.ToString(sqlDataReader.GetValue(0));
			num4 = Conversions.ToDecimal(sqlDataReader.GetValue(1));
			if (Operators.CompareString(left, "M", TextCompare: false) == 0)
			{
				d = Conversions.ToDecimal(sqlDataReader.GetValue(2));
				value = Conversions.ToDecimal(Operators.DivideObject(Operators.MultiplyObject(sqlDataReader.GetValue(2), 12), num4));
			}
			else
			{
				d = Conversions.ToDecimal(Operators.DivideObject(Operators.MultiplyObject(sqlDataReader.GetValue(2), num4), 12));
				value = Conversions.ToDecimal(sqlDataReader.GetValue(2));
			}
			d2 = Conversions.ToDecimal(Operators.DivideObject(Operators.MultiplyObject(sqlDataReader.GetValue(3), num4), 12));
			flag = !Operators.ConditionalCompareObjectEqual(sqlDataReader.GetValue(4), "N", TextCompare: false);
		}
		else
		{
			flag = false;
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT amount, pay_period FROM Employee_DeMinimis_Benefit WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + " AND from_date <= '" + Strings.Format(datGlobeEmploymentEnd, "MM/dd/yyyy") + "' AND '" + Strings.Format(datGlobeEmploymentEnd, "MM/dd/yyyy") + "' <= to_date";
		sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			do
			{
				object value2 = sqlDataReader.GetValue(1);
				if (Operators.ConditionalCompareObjectEqual(value2, "A", TextCompare: false))
				{
					num5 = Conversions.ToDecimal(Operators.AddObject(num5, sqlDataReader.GetValue(0)));
				}
				else if (Operators.ConditionalCompareObjectEqual(value2, "M", TextCompare: false))
				{
					num6 = Conversions.ToDecimal(Operators.AddObject(num6, sqlDataReader.GetValue(0)));
				}
				else if (Operators.ConditionalCompareObjectEqual(value2, "Y", TextCompare: false))
				{
					num7 = Conversions.ToDecimal(Operators.AddObject(num7, sqlDataReader.GetValue(0)));
				}
			}
			while (sqlDataReader.Read());
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT period_month FROM Payroll WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + " AND from_date = '" + Strings.Format(datBeginCoverage, "MM/dd/yyyy") + "'";
		sqlDataReader = sqlCommand.ExecuteReader();
		num3 = (sqlDataReader.Read() ? Conversions.ToInteger(sqlDataReader.GetValue(0)) : 0);
		sqlDataReader.Close();
		sqlConnection.Close();
		num8 = decimal.Divide(decimal.Multiply(num5, num4), 12m);
		num8 = decimal.Add(num8, decimal.Divide(decimal.Multiply(num6, 12m), num4));
		num8 = decimal.Add(num8, decimal.Divide(num7, num4));
		num = Convert.ToInt32(CheckEmploymentDay(intEmployeeCode, datBeginCoverage, datEndCoverage));
		num2 = num / 365;
		if (num % 365 >= 120)
		{
			num2 = checked(num2 + 1);
		}
		switch (Strings.Trim(strGlobeEmploymentBenefit))
		{
		case "SC":
			d = Conversions.ToDecimal(Strings.Format(decimal.Add(decimal.Add(d, d2), num8), "#,###.00"));
			if (num >= 120)
			{
				if (flag)
				{
					num9 = 0m;
					num10 = Conversions.ToDecimal(Strings.Format(decimal.Multiply(decimal.Divide(d, 2m), new decimal(num2)), "#,###.00"));
					if (decimal.Compare(d, num10) > 0)
					{
						num10 = d;
					}
				}
				else
				{
					num9 = Conversions.ToDecimal(Strings.Format(decimal.Multiply(decimal.Divide(d, 2m), new decimal(num2)), "#,###.00"));
					if (decimal.Compare(d, num9) > 0)
					{
						num9 = d;
					}
					num10 = 0m;
				}
			}
			else
			{
				num9 = 0m;
				num10 = 0m;
			}
			break;
		case "SR":
			d = Conversions.ToDecimal(Strings.Format(decimal.Add(decimal.Add(d, d2), num8), " #,###.00"));
			if (num >= 120)
			{
				if (flag)
				{
					num9 = 0m;
					num10 = Conversions.ToDecimal(Strings.Format(decimal.Multiply(d, new decimal(num2)), "#,###.00"));
					if (decimal.Compare(d, num10) > 0)
					{
						num10 = d;
					}
				}
				else
				{
					num9 = Conversions.ToDecimal(Strings.Format(decimal.Multiply(d, new decimal(num2)), "#,###.00"));
					if (decimal.Compare(d, num9) > 0)
					{
						num9 = d;
					}
					num10 = 0m;
				}
			}
			else
			{
				num9 = 0m;
				num10 = 0m;
			}
			break;
		case "R":
			if (num > 1825)
			{
				if (flag)
				{
					num9 = 0m;
					num10 = Conversions.ToDecimal(Strings.Format(Convert.ToDouble(value) * 22.5 * (double)num2, "#,###.00"));
				}
				else
				{
					num9 = Conversions.ToDecimal(Strings.Format(Convert.ToDouble(value) * 22.5 * (double)num2, "#,###.00"));
					num10 = 0m;
				}
			}
			break;
		}
		if (((0 - ((decimal.Compare(num9, 0m) > 0) ? 1 : 0)) | Convert.ToInt64(num10)) == 0)
		{
			return;
		}
		array[0] = intEmployeeCode;
		array[1] = 0;
		array[2] = num3;
		array[3] = "SEP";
		array[4] = 0;
		array[5] = "";
		array[6] = 0;
		array[7] = datGlobeEmploymentEnd;
		switch (Strings.Trim(strGlobeEmploymentBenefit))
		{
		case "SC":
			array[8] = 1;
			break;
		case "SR":
			array[8] = 2;
			break;
		case "R":
			array[8] = 3;
			break;
		default:
			array[8] = 0;
			break;
		}
		array[9] = "";
		array[10] = 0;
		array[11] = 0;
		DataRow dataRow = dataTable.Rows.Find(array);
		if (dataRow == null)
		{
			dataRow = dataTable.NewRow();
			dataRow["employee_code"] = intEmployeeCode;
			dataRow["ref_code"] = 0;
			dataRow["period_month"] = num3;
			dataRow["payroll_type"] = "SEP";
			dataRow["salary_rate"] = 0;
			dataRow["salary_rate_type"] = "";
			dataRow["day_type_code"] = 0;
			dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
			switch (Strings.Trim(strGlobeEmploymentBenefit))
			{
			case "SC":
				dataRow["detail_code"] = 1;
				dataRow["detail_name"] = "Separation Pay Closure/Retrenchment";
				break;
			case "SR":
				dataRow["detail_code"] = 2;
				dataRow["detail_name"] = "Separation Pay Redundancy";
				break;
			case "R":
				dataRow["detail_code"] = 3;
				dataRow["detail_name"] = "Retirement Pay";
				break;
			default:
				dataRow["detail_code"] = 0;
				dataRow["detail_name"] = "";
				break;
			}
			dataRow["hour_absent"] = 0;
			dataRow["hour_attendance"] = 0;
			dataRow["remark"] = "";
			dataRow["amount"] = num9;
			dataRow["mwe_amount"] = num10;
			dataRow["cola"] = 0;
			dataRow["mwe_cola"] = 0;
			dataRow["trip_code"] = 0;
			dataRow["trip_name"] = "";
			dataRow["trip_type_code"] = 0;
			dataRow["trip_type_name"] = "";
			dataTable.Rows.Add(dataRow);
		}
		else
		{
			modMessages.ItemInError();
		}
	}

	private void PSComputeIncludeBasicSalary(int intEmployeeCode, string strName, DateTime datBeginCoverage, DateTime datEndCoverage, string strTableMode)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[12];
		int num = 0;
		string value = "";
		decimal num2 = 0m;
		decimal num3 = 0m;
		int num4 = 0;
		DataTable dataTable = myPayslipDSGrid.Tables["RPPayslip"];
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT period_month FROM Payroll INNER JOIN Payroll_Adjustment ON Payroll.ref_code = Payroll_Adjustment.ref_code WHERE date_day BETWEEN '" + Conversions.ToString(datBeginCoverage) + "' AND '" + Conversions.ToString(datEndCoverage) + "' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND (Payroll_Adjustment.adjustment_code = 3 OR Payroll_Adjustment.adjustment_code = 4 OR Payroll_Adjustment.adjustment_code = " + Conversions.ToString(6) + " OR Payroll_Adjustment.adjustment_code = " + Conversions.ToString(7) + ")";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			num4 = Conversions.ToInteger(sqlDataReader.GetValue(0));
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT adjustment_code, SUM(amount) AS amount FROM Payroll_Adjustment INNER JOIN Payroll ON Payroll_Adjustment.ref_code = Payroll.ref_code WHERE date_day BETWEEN '" + Conversions.ToString(datBeginCoverage) + "' AND '" + Conversions.ToString(datEndCoverage) + "' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND (Payroll_Adjustment.adjustment_code = 3 OR Payroll_Adjustment.adjustment_code = 4)  GROUP BY Payroll_Adjustment.ref_code, adjustment_code";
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
				array[1] = 0;
				array[2] = num4;
				array[3] = "PAI";
				array[4] = 0;
				array[5] = "";
				array[6] = 0;
				array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
				array[8] = num;
				array[9] = "";
				array[10] = 0;
				array[11] = 0;
				DataRow dataRow = dataTable.Rows.Find(array);
				if (dataRow == null)
				{
					dataRow = dataTable.NewRow();
					dataRow["employee_code"] = intEmployeeCode;
					dataRow["ref_code"] = 0;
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
					dataRow["trip_name"] = "";
					dataRow["trip_type_code"] = 0;
					dataRow["trip_type_name"] = "";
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
		sqlCommand.CommandText = "SELECT adjustment_code, SUM(amount) AS amount FROM Payroll_Adjustment INNER JOIN Payroll ON Payroll_Adjustment.ref_code = Payroll.ref_code WHERE date_day BETWEEN '" + Conversions.ToString(datBeginCoverage) + "' AND '" + Conversions.ToString(datEndCoverage) + "' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND (Payroll_Adjustment.adjustment_code = " + Conversions.ToString(6) + " OR Payroll_Adjustment.adjustment_code = " + Conversions.ToString(7) + ")  GROUP BY Payroll_Adjustment.ref_code, adjustment_code";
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
				array[1] = 0;
				array[2] = num4;
				array[3] = "PAO";
				array[4] = 0;
				array[5] = "";
				array[6] = 0;
				array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
				array[8] = num;
				array[9] = "";
				array[10] = 0;
				array[11] = 0;
				DataRow dataRow = dataTable.Rows.Find(array);
				if (dataRow == null)
				{
					dataRow = dataTable.NewRow();
					dataRow["employee_code"] = intEmployeeCode;
					dataRow["ref_code"] = 0;
					dataRow["period_month"] = num4;
					dataRow["payroll_type"] = "PAO";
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
					dataRow["trip_name"] = "";
					dataRow["trip_type_code"] = 0;
					dataRow["trip_type_name"] = "";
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

	private void PSComputePayroll(int intEmployeeCode, string strName, DateTime datBeginCoverage, DateTime datEndCoverage, string strTableMode)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		SqlConnection sqlConnection2 = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand2 = new SqlCommand();
		SqlConnection sqlConnection3 = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand3 = new SqlCommand();
		object[] array = new object[12];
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
		DataTable dataTable = myPayslipDSGrid.Tables["RPPayslip"];
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		int intMonthRateCounter = default;
		int intDayRateCounter = default;
		if (Operators.CompareString(strSalaryType, "M", TextCompare: false) != 0)
		{
			if (Operators.CompareString(strSalaryType, "B", TextCompare: false) == 0)
			{
				intMonthRateCounter = 1;
				intDayRateCounter = 1;
			}
			else
			{
				intMonthRateCounter = 0;
				intDayRateCounter = 1;
			}
		}
		double num18 = default;
		if ((Operators.CompareString(strSalaryType, "M", TextCompare: false) == 0) | (Operators.CompareString(strSalaryType, "B", TextCompare: false) == 0))
		{
			if (Operators.CompareString(strRangeType, "2", TextCompare: false) == 0)
			{
				DateTime dateTime = ((Operators.CompareString(modFunctions.GetCompanyPeriodSchedule(), "R", TextCompare: false) != 0) ? datEndCoverage.AddMonths(-1).AddDays(1.0) : datBeginCoverage.AddDays(-15.0));
				sqlCommand.CommandText = "SELECT ref_code FROM Payroll WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + " AND from_date = '" + Conversions.ToString(dateTime) + "'";
			}
			else
			{
				sqlCommand.CommandText = "SELECT ref_code FROM Payroll WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + " AND from_date = '" + Conversions.ToString(datBeginCoverage) + "'";
			}
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				num18 = Conversions.ToDouble(sqlDataReader.GetValue(0));
			}
			sqlDataReader.Close();
		}
		else
		{
			num18 = 0.0;
		}
		int num19 = 0;
		int num20 = 0;
		if (Operators.CompareString(strSalaryType, "D", TextCompare: false) == 0)
		{
			num20 = 0;
			num19 = 0;
		}
		else if (Operators.CompareString(strRangeType, "1", TextCompare: false) == 0)
		{
			num20 = 0;
			num19 = 0;
		}
		else if (Operators.CompareString(strRangeType, "2", TextCompare: false) == 0)
		{
			num20 = 1;
			num19 = 1;
		}
		else if (Operators.CompareString(strRangeType, "W", TextCompare: false) == 0)
		{
			num20 = 0;
			num19 = 1;
		}
		int num21 = num20;
		int num22 = num19;
		checked
		{
			DateTime dateTime2 = default;
			DateTime dateTime3 = default;
			SqlDataReader sqlDataReader;
			for (int i = num21; i <= num22; i++)
			{
				if (Operators.CompareString(strSalaryType, "D", TextCompare: false) == 0)
				{
					dateTime2 = datBeginCoverage;
					dateTime3 = datEndCoverage;
				}
				else
				{
					if (i == 0)
					{
						if (Operators.CompareString(companyPeriodSchedule, "R", TextCompare: false) == 0)
						{
							dateTime2 = datBeginCoverage;
							dateTime3 = datBeginCoverage.AddDays(14.0);
						}
						else if (Operators.CompareString(strRangeType, "1", TextCompare: false) == 0)
						{
							dateTime2 = datBeginCoverage;
							dateTime3 = datEndCoverage;
						}
						else if (Operators.CompareString(strRangeType, "2", TextCompare: false) == 0)
						{
							dateTime2 = datBeginCoverage;
							dateTime3 = datEndCoverage;
						}
						else
						{
							dateTime2 = datBeginCoverage;
							dateTime3 = datEndCoverage.AddDays(-15.0);
						}
					}
					else if (Operators.CompareString(companyPeriodSchedule, "R", TextCompare: false) == 0)
					{
						if (Operators.CompareString(strRangeType, "2", TextCompare: false) == 0)
						{
							dateTime2 = datBeginCoverage;
							dateTime3 = datEndCoverage;
						}
						else
						{
							dateTime2 = datBeginCoverage.AddDays(15.0);
							dateTime3 = datEndCoverage;
						}
					}
					else if (Operators.CompareString(strRangeType, "2", TextCompare: false) == 0)
					{
						dateTime2 = datBeginCoverage;
						dateTime3 = datEndCoverage;
					}
					else
					{
						dateTime2 = datEndCoverage.AddDays(-14.0);
						dateTime3 = datEndCoverage;
					}
					CheckComputeType(intEmployeeCode, dateTime2, dateTime3, ref intDayRateCounter, ref intMonthRateCounter);
				}
				sqlCommand3.Connection = sqlConnection3;
				sqlConnection3.Open();
				if ((intDayRateCounter > 0) & (intMonthRateCounter == 0))
				{
					sqlCommand.CommandText = "SELECT Payroll_Attendance.ref_code, salary, salary_type, eemr, cola, mwe, day_type_code, day_type_rate_value, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM (SELECT Payroll_Attendance.ref_code, date_day, salary, salary_type, eemr, cola, mwe, day_type_code,  (SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= Payroll_Attendance.date_day AND Day_Type_Rate_Detail.day_type_code = Payroll_Attendance.day_type_code  ORDER BY [date] DESC) AS day_type_rate_value, [absent], present, tardiness, undertime FROM Payroll_Attendance INNER JOIN Payroll ON Payroll_Attendance.ref_code = Payroll.ref_code WHERE Payroll.employee_code = " + Conversions.ToString(intEmployeeCode) + " AND date_day BETWEEN '" + Conversions.ToString(dateTime2) + "' AND '" + Conversions.ToString(dateTime3) + "') AS Payroll_Attendance INNER JOIN Payroll ON Payroll_Attendance.ref_code = Payroll.ref_code GROUP BY Payroll_Attendance.ref_code, salary, salary_type, eemr, cola, mwe, day_type_code, day_type_rate_value, period_month";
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
							array[1] = 0;
							array[2] = num9;
							array[3] = "PA";
							array[4] = num8;
							array[5] = text;
							array[6] = num14;
							array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
							array[8] = 0;
							array[9] = "";
							array[10] = 0;
							array[11] = 0;
							DataRow dataRow = dataTable.Rows.Find(array);
							if (dataRow == null)
							{
								dataRow = dataTable.NewRow();
								dataRow["employee_code"] = intEmployeeCode;
								dataRow["ref_code"] = 0;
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
								dataRow["trip_name"] = "";
								dataRow["trip_type_code"] = 0;
								dataRow["trip_type_name"] = "";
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
					int num23 = 0;
					sqlCommand.CommandText = "SELECT [start_date], end_date FROM Employee_Employment WHERE '" + Conversions.ToString(dateTime2) + "' <= end_date AND '" + Conversions.ToString(dateTime3) + "' >= [start_date] AND employee_code = " + Conversions.ToString(intEmployeeCode);
					sqlDataReader = sqlCommand.ExecuteReader();
					if (sqlDataReader.Read())
					{
						num23 = ((!Operators.ConditionalCompareObjectLess(sqlDataReader.GetValue(0), dateTime2, TextCompare: false)) ? ((int)(DateAndTime.DateDiff(DateInterval.Day, Conversions.ToDate(sqlDataReader.GetValue(0)), Conversions.ToDate(sqlDataReader.GetValue(1))) + 1)) : ((int)(DateAndTime.DateDiff(DateInterval.Day, dateTime2, Conversions.ToDate(sqlDataReader.GetValue(1))) + 1)));
					}
					sqlDataReader.Close();
					sqlCommand.CommandText = "SELECT COUNT(*) FROM (SELECT employee_code, [date] AS from_date, CASE WHEN LEAD ([date]) OVER (PARTITION BY employee_code ORDER BY [date]) IS NULL THEN '12/31/9999' ELSE DATEADD(DAY, -1, LEAD ([date]) OVER (PARTITION BY employee_code ORDER BY [date])) END  AS to_date, [type] FROM Employee_Salary_Rate) AS Employee_Salary_Rate WHERE '" + Conversions.ToString(dateTime2) + "' <= to_date AND '" + Conversions.ToString(dateTime3) + "' >= from_date AND employee_code = " + Conversions.ToString(intEmployeeCode);
					sqlDataReader = sqlCommand.ExecuteReader();
					if (sqlDataReader.Read())
					{
						Conversions.ToInteger(sqlDataReader.GetValue(0));
					}
					sqlDataReader.Close();
					sqlCommand2.Connection = sqlConnection2;
					sqlConnection2.Open();
					sqlCommand2.CommandText = "SELECT first_half, second_half FROM Payroll WHERE ref_code = " + Conversions.ToString(num18);
					SqlDataReader sqlDataReader2 = sqlCommand2.ExecuteReader();
					if (sqlDataReader2.Read())
					{
						d3 = Conversions.ToDecimal(sqlDataReader2.GetValue(0));
						Conversions.ToDecimal(sqlDataReader2.GetValue(1));
					}
					sqlDataReader2.Close();
					sqlCommand2.CommandText = "SELECT Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM Payroll_Attendance INNER JOIN Payroll ON Payroll_Attendance.ref_code = Payroll.ref_code WHERE day_type_code = " + Conversions.ToString(1) + " AND Payroll_Attendance.ref_code = " + Conversions.ToString(num18) + " AND date_day BETWEEN '" + Strings.Format(dateTime2, "MM/dd/yyyy") + "' AND '" + Strings.Format(dateTime3, "MM/dd/yyyy") + "' GROUP BY  Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, period_month";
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
						sqlCommand3.CommandText = "SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= '" + Strings.Format(dateTime3, "MM/dd/yyyy") + "' AND Day_Type_Rate_Detail.day_type_code = " + Conversions.ToString(1) + " ORDER BY [date] DESC";
						SqlDataReader sqlDataReader3 = sqlCommand3.ExecuteReader();
						if (sqlDataReader3.Read())
						{
							d = Conversions.ToDecimal(sqlDataReader3.GetValue(0));
						}
						sqlDataReader3.Close();
						d2 = Conversions.ToDecimal(Strings.Format(decimal.Divide(decimal.Multiply(num8, 12m), num15), "#,###.##"));
						if (!((Operators.CompareString(modVariable.strShareCompanyConnectionName, "Kainitz", TextCompare: false) == 0) | (Operators.CompareString(modVariable.strShareCompanyConnectionName, "Signal", TextCompare: false) == 0)))
						{
							if (DateTime.Compare(dateTime2, Conversions.ToDate("02/25/2025")) > 0)
							{
								num16 = ((decimal.Compare(decimal.Divide(num4, 8m), new decimal(num17)) < 0) ? decimal.Multiply(decimal.Multiply(d2, decimal.Divide(num4, 8m)), d) : decimal.Subtract(d2: (decimal.Compare(decimal.Divide(num5, 8m), d3) < 0) ? decimal.Multiply(decimal.Multiply(d2, decimal.Divide(num5, 8m)), d) : decimal.Divide(num8, 2m), d1: decimal.Divide(num8, 2m)));
							}
							else
							{
								num16 = ((num23 < num17) ? decimal.Multiply(decimal.Multiply(d2, decimal.Divide(num4, 8m)), d) : decimal.Subtract(d2: (decimal.Compare(decimal.Divide(num5, 8m), d3) < 0) ? decimal.Multiply(decimal.Multiply(d2, decimal.Divide(num5, 8m)), d) : decimal.Divide(num8, 2m), d1: decimal.Divide(num8, 2m)));
							}
						}
						else if (DateTime.Compare(dateTime2, Conversions.ToDate("05/25/2025")) > 0)
						{
							num16 = ((decimal.Compare(decimal.Divide(num4, 8m), new decimal(num17)) < 0) ? decimal.Multiply(decimal.Multiply(d2, decimal.Divide(num4, 8m)), d) : decimal.Subtract(d2: (decimal.Compare(decimal.Divide(num5, 8m), d3) < 0) ? decimal.Multiply(decimal.Multiply(d2, decimal.Divide(num5, 8m)), d) : decimal.Divide(num8, 2m), d1: decimal.Divide(num8, 2m)));
						}
						else
						{
							num17 = 11;
							num16 = ((num23 < num17) ? decimal.Multiply(decimal.Multiply(d2, decimal.Divide(num4, 8m)), d) : decimal.Subtract(d2: (decimal.Compare(decimal.Divide(num5, 8m), d3) < 0) ? decimal.Multiply(decimal.Multiply(d2, decimal.Divide(num5, 8m)), d) : decimal.Divide(num8, 2m), d1: decimal.Divide(num8, 2m)));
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
						array[1] = num18;
						array[2] = num9;
						array[3] = "PA";
						array[4] = num8;
						array[5] = text;
						array[6] = num14;
						array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
						array[8] = 0;
						array[9] = "";
						array[10] = 0;
						array[11] = 0;
						DataRow dataRow = dataTable.Rows.Find(array);
						if (dataRow == null)
						{
							dataRow = dataTable.NewRow();
							dataRow["employee_code"] = intEmployeeCode;
							dataRow["ref_code"] = num18;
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
							dataRow["trip_name"] = "";
							dataRow["trip_type_code"] = 0;
							dataRow["trip_type_name"] = "";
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
					sqlCommand.CommandText = "SELECT Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM (SELECT Payroll_Attendance.ref_code, date_day, salary, salary_type, eemr, mwe, day_type_code,  (SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= Payroll_Attendance.date_day AND Day_Type_Rate_Detail.day_type_code = Payroll_Attendance.day_type_code  ORDER BY [date] DESC) AS day_type_rate_value, [absent], present, tardiness, undertime FROM Payroll_Attendance WHERE Payroll_Attendance.ref_code = " + Conversions.ToString(num18) + " AND day_type_code <> " + Conversions.ToString(1) + " AND date_day BETWEEN '" + Conversions.ToString(dateTime2) + "' AND '" + Conversions.ToString(dateTime3) + "') AS Payroll_Attendance INNER JOIN Payroll ON Payroll_Attendance.ref_code = Payroll.ref_code GROUP BY Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month";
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
							array[1] = num18;
							array[2] = num9;
							array[3] = "PA";
							array[4] = num8;
							array[5] = text;
							array[6] = num14;
							array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
							array[8] = 0;
							array[9] = "";
							array[10] = 0;
							array[11] = 0;
							DataRow dataRow = dataTable.Rows.Find(array);
							if (dataRow == null)
							{
								dataRow = dataTable.NewRow();
								dataRow["employee_code"] = intEmployeeCode;
								dataRow["ref_code"] = num18;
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
								dataRow["trip_name"] = "";
								dataRow["trip_type_code"] = 0;
								dataRow["trip_type_name"] = "";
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
					sqlCommand.CommandText = "SELECT * FROM (SELECT employee_code, [date] AS from_date, CASE WHEN LEAD ([date]) OVER (PARTITION BY employee_code ORDER BY [date]) IS NULL THEN '12/31/9999' ELSE DATEADD(DAY, -1, LEAD ([date]) OVER (PARTITION BY employee_code ORDER BY [date])) END  AS to_date, [type] FROM Employee_Salary_Rate) AS Employee_Salary_Rate WHERE '" + Conversions.ToString(dateTime2) + "' <= to_date AND '" + Conversions.ToString(dateTime3) + "' >= from_date AND employee_code = " + Conversions.ToString(intEmployeeCode);
					sqlDataReader = sqlCommand.ExecuteReader();
					if (sqlDataReader.Read())
					{
						do
						{
							DateTime dateTime4;
							DateTime dateTime5;
							if (Operators.ConditionalCompareObjectLess(sqlDataReader.GetValue(1), dateTime2, TextCompare: false))
							{
								dateTime4 = dateTime2;
								dateTime5 = Conversions.ToDate(sqlDataReader.GetValue(2));
							}
							else if (Operators.ConditionalCompareObjectGreater(sqlDataReader.GetValue(2), dateTime3, TextCompare: false))
							{
								dateTime4 = Conversions.ToDate(sqlDataReader.GetValue(1));
								dateTime5 = dateTime3;
							}
							else
							{
								dateTime4 = Conversions.ToDate(sqlDataReader.GetValue(1));
								dateTime5 = Conversions.ToDate(sqlDataReader.GetValue(2));
							}
							sqlCommand2.CommandText = "SELECT Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM Payroll_Attendance INNER JOIN Payroll ON Payroll_Attendance.ref_code = Payroll.ref_code WHERE date_day BETWEEN '" + Strings.Format(dateTime4, "MM/dd/yyyy") + "' AND '" + Strings.Format(dateTime5, "MM/dd/yyyy") + "' AND day_type_code = " + Conversions.ToString(1) + " AND Payroll_Attendance.ref_code = " + Conversions.ToString(num18) + " AND salary_type = 'M' GROUP BY Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, period_month";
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
								sqlCommand3.CommandText = "SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= '" + Strings.Format(dateTime5, "MM/dd/yyyy") + "' AND Day_Type_Rate_Detail.day_type_code = " + Conversions.ToString(1) + " ORDER BY [date] DESC";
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
								array[1] = num18;
								array[2] = num9;
								array[3] = "PA";
								array[4] = num8;
								array[5] = text;
								array[6] = num14;
								array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
								array[8] = 0;
								array[9] = "";
								array[10] = 0;
								array[11] = 0;
								DataRow dataRow = dataTable.Rows.Find(array);
								if (dataRow == null)
								{
									dataRow = dataTable.NewRow();
									dataRow["employee_code"] = intEmployeeCode;
									dataRow["ref_code"] = num18;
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
									dataRow["trip_name"] = "";
									dataRow["trip_type_code"] = 0;
									dataRow["trip_type_name"] = "";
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
					sqlCommand.CommandText = "SELECT Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM (SELECT Payroll_Attendance.ref_code, date_day, salary, salary_type, eemr, mwe, day_type_code,  (SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= Payroll_Attendance.date_day AND Day_Type_Rate_Detail.day_type_code = Payroll_Attendance.day_type_code  ORDER BY [date] DESC) AS day_type_rate_value, [absent], present, tardiness, undertime FROM Payroll_Attendance WHERE ref_code = " + Conversions.ToString(num18) + " AND salary_type = 'M' AND day_type_code <> " + Conversions.ToString(1) + " AND date_day BETWEEN '" + Conversions.ToString(dateTime2) + "' AND '" + Conversions.ToString(dateTime3) + "') AS Payroll_Attendance INNER JOIN Payroll ON Payroll_Attendance.ref_code = Payroll.ref_code GROUP BY Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month";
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
							array[1] = num18;
							array[2] = num9;
							array[3] = "PA";
							array[4] = num8;
							array[5] = text;
							array[6] = num14;
							array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
							array[8] = 0;
							array[9] = "";
							array[10] = 0;
							array[11] = 0;
							DataRow dataRow = dataTable.Rows.Find(array);
							if (dataRow == null)
							{
								dataRow = dataTable.NewRow();
								dataRow["employee_code"] = intEmployeeCode;
								dataRow["ref_code"] = num18;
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
								dataRow["trip_name"] = "";
								dataRow["trip_type_code"] = 0;
								dataRow["trip_type_name"] = "";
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
						sqlCommand.CommandText = "SELECT Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM (SELECT Payroll_Attendance.ref_code, date_day, salary, salary_type, eemr, mwe, day_type_code,  (SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= Payroll_Attendance.date_day AND Day_Type_Rate_Detail.day_type_code = Payroll_Attendance.day_type_code  ORDER BY [date] DESC) AS day_type_rate_value, [absent], present, tardiness, undertime FROM Payroll_Attendance WHERE ref_code = " + Conversions.ToString(num18) + " AND salary_type = 'D' AND date_day BETWEEN '" + Conversions.ToString(dateTime2) + "' AND '" + Conversions.ToString(dateTime3) + "') AS Payroll_Attendance INNER JOIN Payroll ON Payroll_Attendance.ref_code = Payroll.ref_code GROUP BY Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month";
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
								array[1] = num18;
								array[2] = num9;
								array[3] = "PA";
								array[4] = num8;
								array[5] = text;
								array[6] = num14;
								array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
								array[8] = 0;
								array[9] = "";
								array[10] = 0;
								array[11] = 0;
								DataRow dataRow = dataTable.Rows.Find(array);
								if (dataRow == null)
								{
									dataRow = dataTable.NewRow();
									dataRow["employee_code"] = intEmployeeCode;
									dataRow["ref_code"] = num18;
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
									dataRow["remark"] = "";
									dataRow["amount"] = num2;
									dataRow["mwe_amount"] = num3;
									dataRow["cola"] = 0;
									dataRow["mwe_cola"] = 0;
									dataRow["trip_code"] = 0;
									dataRow["trip_name"] = "";
									dataRow["trip_type_code"] = 0;
									dataRow["trip_type_name"] = "";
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
				sqlCommand.CommandText = "SELECT Payroll_Leave.ref_code, salary, salary_type, eemr, cola, mwe, benefit_code, Benefit.name, SUM(leave_hour) AS leave_hour FROM Payroll_Leave INNER JOIN Benefit ON Payroll_Leave.benefit_code = Benefit.code INNER JOIN Payroll ON Payroll_Leave.ref_code = Payroll.ref_code WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + " AND leave_with_pay = 'Y' AND Payroll_Leave.date_day BETWEEN '" + Conversions.ToString(dateTime2) + "' AND '" + Conversions.ToString(dateTime3) + "' GROUP BY Payroll_Leave.ref_code, salary, salary_type, eemr, cola, mwe, benefit_code, Benefit.name";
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
						array[1] = num18;
						array[2] = num9;
						array[3] = "PL";
						array[4] = num8;
						array[5] = text;
						array[6] = 0;
						array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
						array[8] = num10;
						array[9] = "";
						array[10] = 0;
						array[11] = 0;
						DataRow dataRow = dataTable.Rows.Find(array);
						if (dataRow == null)
						{
							dataRow = dataTable.NewRow();
							dataRow["employee_code"] = intEmployeeCode;
							dataRow["ref_code"] = num18;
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
							dataRow["trip_name"] = "";
							dataRow["trip_type_code"] = 0;
							dataRow["trip_type_name"] = "";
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
			}
			sqlCommand.CommandText = "SELECT ref_code, SUM(cola_amount) AS cola_amount, SUM(mwecola_amount) AS  mwecola_amount FROM ( SELECT ref_code, cola, mwe, CASE mwe WHEN 'N' THEN CASE WHEN present > 0 THEN cola ELSE 0 END ELSE 0 END AS cola_amount, CASE mwe WHEN 'Y' THEN CASE WHEN present > 0 THEN cola ELSE 0 END ELSE 0 END AS mwecola_amount FROM ( SELECT Payroll_Attendance.ref_code, date_day, cola, mwe, SUM([absent]) AS [absent], SUM(present) AS present FROM Payroll_Attendance INNER JOIN Payroll ON Payroll_Attendance.ref_code = Payroll.ref_code WHERE day_type_code NOT IN (3, 4, 7, 17, 19, 20, 23, 33, 37, 6, 8, 22, 24, 34, 38) AND Payroll.employee_code = " + Conversions.ToString(intEmployeeCode) + " AND Payroll_Attendance.date_day BETWEEN '" + Conversions.ToString(dateTime2) + "' AND '" + Conversions.ToString(dateTime3) + "' GROUP BY Payroll_Attendance.ref_code, date_day, cola, mwe  ) AS Payroll_ECOLA) AS Payroll_ECOLA GROUP BY ref_code";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				array[0] = intEmployeeCode;
				array[1] = num18;
				array[2] = num9;
				array[3] = "PAE";
				array[4] = 0;
				array[5] = "";
				array[6] = 0;
				array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
				array[8] = 0;
				array[9] = "";
				array[10] = 0;
				array[11] = 0;
				num12 = Conversions.ToDecimal(sqlDataReader.GetValue(1));
				num13 = Conversions.ToDecimal(sqlDataReader.GetValue(2));
				if ((decimal.Compare(num12, 0m) > 0) | (decimal.Compare(num13, 0m) > 0))
				{
					DataRow dataRow = dataTable.Rows.Find(array);
					if (dataRow == null)
					{
						dataRow = dataTable.NewRow();
						dataRow["employee_code"] = intEmployeeCode;
						dataRow["ref_code"] = num18;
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
						dataRow["trip_name"] = "";
						dataRow["trip_type_code"] = 0;
						dataRow["trip_type_name"] = "";
						dataTable.Rows.Add(dataRow);
					}
					else
					{
						dataRow["cola"] = Operators.AddObject(dataRow["cola"], num12);
						dataRow["mwe_cola"] = Operators.AddObject(dataRow["mwe_cola"], num13);
					}
				}
			}
			sqlDataReader.Close();
			string[] array2 = new string[3] { "4, 20, 33, 37", "7, 23, 6, 22, 34, 38", "8, 24" };
			string[] array3 = new string[3] { "", "* 2", "* 3" };
			int num24 = 0;
			do
			{
				sqlCommand.CommandText = "SELECT ref_code, SUM(cola_amount) AS cola_amount, SUM(mwecola_amount) AS  mwecola_amount FROM ( SELECT ref_code, day_type_code, cola, mwe, CASE mwe WHEN 'N' THEN CASE WHEN present > 0 THEN cola " + array3[num24] + " ELSE 0 END ELSE 0 END AS cola_amount, CASE mwe WHEN 'Y' THEN CASE WHEN present > 0 THEN cola " + array3[num24] + " ELSE 0 END ELSE 0 END AS mwecola_amount FROM ( SELECT Payroll_Attendance.ref_code, date_day, day_type_code, cola, mwe, SUM([absent]) AS [absent], SUM(present) AS present FROM Payroll_Attendance INNER JOIN Payroll ON Payroll_Attendance.ref_code = Payroll.ref_code WHERE day_type_code IN (" + array2[num24] + ") AND Payroll.employee_code = " + Conversions.ToString(intEmployeeCode) + " AND Payroll_Attendance.date_day BETWEEN '" + Conversions.ToString(dateTime2) + "' AND '" + Conversions.ToString(dateTime3) + "' GROUP BY Payroll_Attendance.ref_code, date_day, day_type_code, cola, mwe  ) AS Payroll_ECOLA) AS Payroll_ECOLA GROUP BY ref_code";
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					array[0] = intEmployeeCode;
					array[1] = num18;
					array[2] = num9;
					array[3] = "PAE";
					array[4] = 0;
					array[5] = "";
					array[6] = 0;
					array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
					array[8] = 0;
					array[9] = "";
					array[10] = 0;
					array[11] = 0;
					num12 = Conversions.ToDecimal(sqlDataReader.GetValue(1));
					num13 = Conversions.ToDecimal(sqlDataReader.GetValue(2));
					if ((decimal.Compare(num12, 0m) > 0) | (decimal.Compare(num13, 0m) > 0))
					{
						DataRow dataRow = dataTable.Rows.Find(array);
						if (dataRow == null)
						{
							dataRow = dataTable.NewRow();
							dataRow["employee_code"] = intEmployeeCode;
							dataRow["ref_code"] = num18;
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
							dataRow["trip_name"] = "";
							dataRow["trip_type_code"] = 0;
							dataRow["trip_type_name"] = "";
							dataTable.Rows.Add(dataRow);
						}
						else
						{
							dataRow["cola"] = Operators.AddObject(dataRow["cola"], num12);
							dataRow["mwe_cola"] = Operators.AddObject(dataRow["mwe_cola"], num13);
						}
					}
				}
				sqlDataReader.Close();
				num24++;
			}
			while (num24 <= 2);
			sqlConnection.Close();
		}
	}

	private void PSComputePayrollOther(int intEmployeeCode, string strName, DateTime datBeginCoverage, DateTime datEndCoverage, string strTableMode, string strDeMinimisMode)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		SqlConnection sqlConnection2 = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand2 = new SqlCommand();
		object[] array = new object[12];
		_ = new object[4];
		string text = "";
		int num = 0;
		int num2 = 0;
		blnPass = true;
		DataTable dataTable = myPayslipDSGrid.Tables["RPPayslip"];
		string[] array2 = new string[9] { "Payroll_Adjustment", "Payroll_Benefit_UO", "Payroll_DeMinimis_Benefit", "Payroll_Insurance", "Payroll_Other_Benefit", "Payroll_Other_Form_Compensation", "Payroll_Loan", "Payroll_Loan", "Payroll_Loan" };
		string[] array3 = new string[9] { "Adjustment", "Benefit_UO", "Benefit", "Benefit", "Benefit", "Other_Form_Compensation", "Company_Loan", "Pagibig_Loan", "SSS_Loan" };
		string[] array4 = new string[9] { "adjustment_code", "benefit_uo_code", "benefit_code", "benefit_code", "benefit_code", "other_form_compensation_code", "C", "P", "S" };
		string[] array5 = new string[9] { "Payroll_Adjustment.remark", "'' AS remark", "'' AS remark", "'' AS remark", "'' AS remark", "'' AS remark", "Company Loan", "Pagibig Loan", "SSS Loan" };
		string[] array6 = new string[9] { "A", "BUO", "D", "I", "B", "F", "LC", "LP", "LS" };
		string[] array7 = new string[9]
		{
			Conversions.ToString(0),
			Conversions.ToString(0),
			Conversions.ToString(0),
			Conversions.ToString(0),
			Conversions.ToString(0),
			Conversions.ToString(0),
			Conversions.ToString(1),
			Conversions.ToString(2),
			Conversions.ToString(3)
		};
		string[] array8 = new string[9] { "", "", "", "", "", "", "RTRIM(Company_Loan.remark)", "RTRIM(Pagibig_Loan.[type]) + ' - ' + RTRIM(Pagibig_Loan.reference_no)", "RTRIM(SSS_Loan.[type]) + ' - ' + RTRIM(SSS_Loan.reference_no)" };
		string[] array9 = new string[9] { "", "", "", "", "", "", "Company_Loan.remark", "Pagibig_Loan.[type], Pagibig_Loan.reference_no", "SSS_Loan.[type], SSS_Loan.reference_no" };
		string[] array10 = new string[8]
		{
			" AND NOT (adjustment_code = " + Conversions.ToString(3) + " OR adjustment_code = " + Conversions.ToString(4) + " OR adjustment_code = " + Conversions.ToString(6) + " OR adjustment_code = " + Conversions.ToString(7) + ") ",
			"",
			"",
			"",
			"",
			"",
			"",
			""
		};
		num = ((!optIncludeAdjustment.Checked) ? 2 : 0);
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
						dateTime2 = ((!Operators.ConditionalCompareObjectGreater(sqlDataReader.GetValue(2), datEndCoverage, TextCompare: false)) ? Conversions.ToDate(sqlDataReader.GetValue(2)) : datEndCoverage);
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
					for (int i = num; i <= 5; i++)
					{
						if (i == 0)
						{
							sqlCommand2.CommandText = "SELECT " + array2[i] + ".ref_code, " + array4[i] + ", " + array3[i] + ".name AS name, period_month, SUM(amount) AS amount, remark FROM " + array2[i] + " INNER JOIN " + array3[i] + " ON " + array2[i] + "." + array4[i] + " = " + array3[i] + ".code INNER JOIN Payroll ON " + array2[i] + ".ref_code = Payroll.ref_code WHERE date_day BETWEEN '" + Strings.Format(dateTime, "MM/dd/yyyy") + "' AND '" + Strings.Format(dateTime2, "MM/dd/yyyy") + "' AND Payroll.employee_code = " + Conversions.ToString(intEmployeeCode) + array10[i] + " GROUP BY " + array2[i] + ".ref_code, " + array2[i] + "." + array4[i] + ", " + array3[i] + ".name, period_month, remark";
						}
						else
						{
							sqlCommand2.CommandText = "SELECT " + array2[i] + ".ref_code, " + array4[i] + ", " + array3[i] + ".name AS name, period_month, SUM(amount) AS amount FROM " + array2[i] + " INNER JOIN " + array3[i] + " ON " + array2[i] + "." + array4[i] + " = " + array3[i] + ".code INNER JOIN Payroll ON " + array2[i] + ".ref_code = Payroll.ref_code WHERE date_day BETWEEN '" + Strings.Format(dateTime, "MM/dd/yyyy") + "' AND '" + Strings.Format(dateTime2, "MM/dd/yyyy") + "' AND Payroll.employee_code = " + Conversions.ToString(intEmployeeCode) + array10[i] + " GROUP BY " + array2[i] + ".ref_code, " + array2[i] + "." + array4[i] + ", " + array3[i] + ".name, period_month";
						}
						SqlDataReader sqlDataReader2 = sqlCommand2.ExecuteReader();
						if (sqlDataReader2.Read())
						{
							do
							{
								num2 = Conversions.ToInteger(sqlDataReader2.GetValue(3));
								array[0] = intEmployeeCode;
								array[1] = 0;
								array[2] = num2;
								array[3] = array6[i];
								array[4] = 0;
								array[5] = "";
								array[6] = 0;
								array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
								array[8] = RuntimeHelpers.GetObjectValue(sqlDataReader2.GetValue(1));
								if (i == 0)
								{
									array[9] = RuntimeHelpers.GetObjectValue(sqlDataReader2.GetValue(5));
								}
								else
								{
									array[9] = "";
								}
								array[10] = 0;
								array[11] = 0;
								DataRow dataRow = dataTable.Rows.Find(array);
								if (dataRow == null)
								{
									dataRow = dataTable.NewRow();
									dataRow["employee_code"] = intEmployeeCode;
									dataRow["ref_code"] = 0;
									dataRow["period_month"] = num2;
									dataRow["payroll_type"] = array6[i];
									dataRow["salary_rate"] = 0;
									dataRow["salary_rate_type"] = "";
									dataRow["day_type_code"] = 0;
									dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
									dataRow["detail_code"] = RuntimeHelpers.GetObjectValue(sqlDataReader2.GetValue(1));
									dataRow["detail_name"] = RuntimeHelpers.GetObjectValue(sqlDataReader2.GetValue(2));
									dataRow["hour_absent"] = 0;
									dataRow["hour_attendance"] = 0;
									if (i == 0)
									{
										dataRow["remark"] = Strings.Trim(Conversions.ToString(sqlDataReader2.GetValue(5)));
									}
									else
									{
										dataRow["remark"] = "";
									}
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
									dataRow["trip_name"] = "";
									dataRow["trip_type_code"] = 0;
									dataRow["trip_type_name"] = "";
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
			num = ((!optIncludeAdjustment.Checked) ? 7 : 6);
			for (int j = num; j <= 8; j++)
			{
				sqlCommand.CommandText = "SELECT " + array2[j] + ".ref_code, period_month, Payroll_Loan.form_no, " + array8[j] + " AS remark, SUM(amount) AS amount FROM " + array2[j] + " INNER JOIN " + array3[j] + " ON " + array2[j] + ".form_no = " + array3[j] + ".form_no INNER JOIN Payroll ON " + array2[j] + ".ref_code = Payroll.ref_code WHERE " + array2[j] + ".loan_type = '" + array4[j] + "' AND date_day BETWEEN '" + Strings.Format(datBeginCoverage, "MM/dd/yyyy") + "' AND '" + Strings.Format(datEndCoverage, "MM/dd/yyyy") + "' AND Payroll.employee_code = " + Conversions.ToString(intEmployeeCode) + " GROUP BY " + array2[j] + ".ref_code, period_month, Payroll_Loan.form_no, " + array9[j];
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					do
					{
						num2 = Conversions.ToInteger(sqlDataReader.GetValue(1));
						array[0] = intEmployeeCode;
						array[1] = 0;
						array[2] = num2;
						array[3] = array6[j];
						array[4] = 0;
						array[5] = "";
						array[6] = 0;
						array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
						array[8] = array7[j];
						array[9] = Strings.RTrim(Conversions.ToString(sqlDataReader.GetValue(2))) + " : " + Strings.RTrim(Conversions.ToString(sqlDataReader.GetValue(3)));
						array[10] = 0;
						array[11] = 0;
						DataRow dataRow = dataTable.Rows.Find(array);
						if (dataRow == null)
						{
							dataRow = dataTable.NewRow();
							dataRow["employee_code"] = intEmployeeCode;
							dataRow["ref_code"] = 0;
							dataRow["period_month"] = num2;
							dataRow["payroll_type"] = array6[j];
							dataRow["salary_rate"] = 0;
							dataRow["salary_rate_type"] = "";
							dataRow["day_type_code"] = 0;
							dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
							dataRow["detail_code"] = array7[j];
							dataRow["detail_name"] = array5[j];
							dataRow["hour_absent"] = 0;
							dataRow["hour_attendance"] = 0;
							dataRow["remark"] = Strings.RTrim(Conversions.ToString(sqlDataReader.GetValue(2))) + " : " + Strings.RTrim(Conversions.ToString(sqlDataReader.GetValue(3)));
							dataRow["amount"] = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(4));
							dataRow["mwe_amount"] = 0;
							dataRow["cola"] = 0;
							dataRow["mwe_cola"] = 0;
							dataRow["trip_code"] = 0;
							dataRow["trip_name"] = "";
							dataRow["trip_type_code"] = 0;
							dataRow["trip_type_name"] = "";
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
			sqlConnection.Close();
		}
	}

	private void PSComputeTrip(int intEmployeeCode, string strName, DateTime datBeginCoverage, DateTime datEndCoverage, string strTableMode)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[12];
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
		modFunctions.GetCompanyPeriodSchedule();
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		blnPass = true;
		DataTable dataTable = myPayslipDSGrid.Tables["RPPayslipTrip"];
		sqlCommand.CommandText = "SELECT Payroll_Trip.ref_code, period_month, date_day, ROW_NUMBER() OVER (PARTITION BY Payroll_Trip.ref_code,  period_month, date_day ORDER BY salary DESC) AS ranking_code, trip_code, Trip_Type_Rate.alias AS trip_name, destination_code, trip_type_code, Trip_Type.name AS trip_type_name, salary, eemr, cola, mwe, no_work FROM Payroll_Trip INNER JOIN Payroll ON Payroll_Trip.ref_code = Payroll.ref_code INNER JOIN Trip_Type_Rate ON Payroll_Trip.trip_code = Trip_Type_Rate.code INNER JOIN Trip_Type ON Payroll_Trip.trip_type_code = Trip_Type.code WHERE Payroll_Trip.trip_type_code <> 1 AND Payroll.employee_code = " + Conversions.ToString(intEmployeeCode) + " AND date_day BETWEEN '" + Conversions.ToString(datBeginCoverage) + "' AND '" + Conversions.ToString(datEndCoverage) + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			do
			{
				num15 = Conversions.ToInteger(sqlDataReader.GetValue(1));
				DateTime dateTime = Conversions.ToDate(sqlDataReader.GetValue(2));
				int num17 = Conversions.ToInteger(sqlDataReader.GetValue(3));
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
				if (num17 == 1)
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
				int num18 = num13;
				int num19 = num14;
				for (int i = num18; i <= num19; i = checked(i + 1))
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
						array2[1] = 0;
						array2[2] = num15;
						array2[3] = Strings.Format(dateTime, "MM/dd/yyyy");
						array2[4] = num;
						array2[5] = num2;
						array2[6] = num3;
						array2[7] = text4;
						DataRow dataRow = dataTable.Rows.Find(array2);
						if (dataRow == null)
						{
							dataRow = dataTable.NewRow();
							dataRow["employee_code"] = intEmployeeCode;
							dataRow["ref_code"] = 0;
							dataRow["period_month"] = num15;
							dataRow["date_day"] = Strings.Format(dateTime, "MM/dd/yyyy");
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
		sqlCommand.CommandText = "SELECT Payroll_Trip.ref_code, period_month, date_day, ROW_NUMBER() OVER (PARTITION BY Payroll_Trip.ref_code,  period_month, date_day ORDER BY salary DESC) AS ranking_code, trip_code, Trip_Type_Rate.alias AS trip_name, destination_code, trip_type_code, Trip_Type.name AS trip_type_name, salary, eemr, cola, mwe, present FROM Payroll_Trip INNER JOIN Payroll ON Payroll_Trip.ref_code = Payroll.ref_code INNER JOIN Trip_Type_Rate ON Payroll_Trip.trip_code = Trip_Type_Rate.code INNER JOIN Trip_Type ON Payroll_Trip.trip_type_code = Trip_Type.code WHERE Payroll_Trip.trip_type_code = 1 AND Payroll.employee_code = " + Conversions.ToString(intEmployeeCode) + " AND date_day BETWEEN '" + Conversions.ToString(datBeginCoverage) + "' AND '" + Conversions.ToString(datEndCoverage) + "'";
		sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			do
			{
				num15 = Conversions.ToInteger(sqlDataReader.GetValue(1));
				DateTime dateTime = Conversions.ToDate(sqlDataReader.GetValue(2));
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
				dataTable = myPayslipDSGrid.Tables["RPPayslipTrip"];
				DataRow[] array3 = dataTable.Select("employee_code = " + Conversions.ToString(intEmployeeCode) + " AND period_month = " + Conversions.ToString(num15) + " AND date_day = '" + Strings.Format(dateTime, "MM/dd/yyyy") + "' AND basic_mode = 'Y'");
				int num20 = 0;
				DataRow dataRow;
				if (num20 < array3.Length)
				{
					dataRow = array3[num20];
					dataRow["date_day"] = RuntimeHelpers.GetObjectValue(dataRow["date_day"]);
					flag = true;
				}
				text4 = ((!flag) ? "Y" : "N");
				array2[0] = intEmployeeCode;
				array2[1] = 0;
				array2[2] = num15;
				array2[3] = Strings.Format(dateTime, "MM/dd/yyyy");
				array2[4] = num;
				array2[5] = num2;
				array2[6] = num3;
				array2[7] = text4;
				dataRow = dataTable.Rows.Find(array2);
				if (dataRow == null)
				{
					dataRow = dataTable.NewRow();
					dataRow["employee_code"] = intEmployeeCode;
					dataRow["ref_code"] = 0;
					dataRow["period_month"] = num15;
					dataRow["date_day"] = Strings.Format(dateTime, "MM/dd/yyyy");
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
		DataTable dataTable2 = myPayslipDSGrid.Tables["RPPayslip"];
		dataTable = myPayslipDSGrid.Tables["RPPayslipTrip"];
		DataRow[] array4 = dataTable.Select("employee_code = " + Conversions.ToString(intEmployeeCode) + " AND date_day >= '" + Conversions.ToString(datBeginCoverage) + "' AND  date_day <='" + Conversions.ToString(datEndCoverage) + "'");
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
			array[1] = 0;
			array[2] = num15;
			array[3] = text5;
			array[4] = num10;
			array[5] = "TP";
			array[6] = 0;
			array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
			array[8] = 0;
			array[9] = "";
			array[10] = num;
			array[11] = num16;
			DataRow dataRow2 = dataTable2.Rows.Find(array);
			if (dataRow2 == null)
			{
				dataRow2 = dataTable2.NewRow();
				dataRow2["employee_code"] = intEmployeeCode;
				dataRow2["ref_code"] = 0;
				dataRow2["period_month"] = num15;
				dataRow2["payroll_type"] = text5;
				dataRow2["salary_rate"] = num10;
				dataRow2["salary_rate_type"] = "TP";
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
				dataRow2["remark"] = "";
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
		sqlConnection.Close();
	}

	private void PSComputeSubtractAdvance13thMonth(int intEmployeeCode, DateTime datHereEmploymentStart, DateTime datHereEmploymentEnd)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[12];
		decimal num = 0m;
		string left = strCompanyPeriodSchedule;
		DateTime dateTime = default;
		if (Operators.CompareString(left, "R", TextCompare: false) != 0)
		{
			if (Operators.CompareString(left, "I", TextCompare: false) == 0)
			{
				dateTime = datGlobeGetStartingYearFromCheckPeriod;
			}
		}
		else
		{
			dateTime = new DateTime(intGlobeSelectedPeriodYear, 1, 1);
		}
		DateTime dateTime2 = dateTime.AddMonths(12).AddDays(-1.0);
		if (DateTime.Compare(dateTime, datHereEmploymentStart) < 0)
		{
			dateTime = datHereEmploymentStart;
		}
		if (DateTime.Compare(dateTime2, datHereEmploymentEnd) > 0)
		{
			dateTime2 = datHereEmploymentEnd;
		}
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = "SELECT SUM(amount) FROM PaySlip_Advance WHERE adjustment_code = " + Conversions.ToString(5) + " AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND advance_date BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			num = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)))) ? Conversions.ToDecimal(sqlDataReader.GetValue(0)) : 0m);
		}
		else
		{
			num = 0m;
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		if (decimal.Compare(num, 0m) > 0)
		{
			DataTable dataTable = myPayslipDSGrid.Tables["RPPayslip"];
			array[0] = intEmployeeCode;
			array[1] = 0;
			array[2] = 0;
			array[3] = "D13";
			array[4] = 0;
			array[5] = "";
			array[6] = 0;
			array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
			array[8] = 1;
			array[9] = "";
			array[10] = 0;
			array[11] = 0;
			DataRow dataRow = dataTable.Rows.Find(array);
			if (dataRow == null)
			{
				dataRow = dataTable.NewRow();
				dataRow["employee_code"] = intEmployeeCode;
				dataRow["ref_code"] = 0;
				dataRow["period_month"] = 0;
				dataRow["payroll_type"] = "D13";
				dataRow["salary_rate"] = 0;
				dataRow["salary_rate_type"] = "";
				dataRow["day_type_code"] = 0;
				dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
				dataRow["detail_code"] = 1;
				dataRow["detail_name"] = "Subtract Advance 13th Month Pay ";
				dataRow["hour_absent"] = 0;
				dataRow["hour_attendance"] = 0;
				dataRow["remark"] = "";
				dataRow["amount"] = num;
				dataRow["mwe_amount"] = 0;
				dataRow["cola"] = 0;
				dataRow["mwe_cola"] = 0;
				dataRow["trip_code"] = 0;
				dataRow["trip_name"] = "";
				dataRow["trip_type_code"] = 0;
				dataRow["trip_type_name"] = "";
				dataTable.Rows.Add(dataRow);
			}
			else
			{
				modMessages.ItemInError();
			}
		}
	}

	private void PSGetAddAdvanceTax(int intEmployeeCode, int intHerePeriodMonth, DateTime datHereStart, DateTime datHereEnd)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[12];
		decimal num = 0m;
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = "SELECT SUM(amount) FROM PaySlip_Advance WHERE (adjustment_code = " + Conversions.ToString(1) + " OR adjustment_code = " + Conversions.ToString(2) + " ) AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND advance_date BETWEEN '" + Conversions.ToString(datHereStart) + "' AND '" + Conversions.ToString(datHereEnd) + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			num = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)))) ? Conversions.ToDecimal(sqlDataReader.GetValue(0)) : 0m);
		}
		else
		{
			num = 0m;
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		if (decimal.Compare(num, 0m) > 0)
		{
			DataTable dataTable = myPayslipDSGrid.Tables["RPPayslip"];
			array[0] = intEmployeeCode;
			array[1] = 0;
			array[2] = intHerePeriodMonth;
			array[3] = "AWT";
			array[4] = 0;
			array[5] = "";
			array[6] = 0;
			array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
			array[8] = 2;
			array[9] = "";
			array[10] = 0;
			array[11] = 0;
			DataRow dataRow = dataTable.Rows.Find(array);
			if (dataRow == null)
			{
				dataRow = dataTable.NewRow();
				dataRow["employee_code"] = intEmployeeCode;
				dataRow["ref_code"] = 0;
				dataRow["period_month"] = intHerePeriodMonth;
				dataRow["payroll_type"] = "AWT";
				dataRow["salary_rate"] = 0;
				dataRow["salary_rate_type"] = "";
				dataRow["day_type_code"] = 0;
				dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
				dataRow["detail_code"] = 2;
				dataRow["detail_name"] = "Add Advance W/T (" + Strings.Format(datHereStart, "MM/dd/yyyy") + " - " + Strings.Format(datHereEnd, "MM/dd/yyyy") + ")";
				dataRow["hour_absent"] = 0;
				dataRow["hour_attendance"] = 0;
				dataRow["remark"] = "";
				dataRow["amount"] = num;
				dataRow["mwe_amount"] = 0;
				dataRow["cola"] = 0;
				dataRow["mwe_cola"] = 0;
				dataRow["trip_code"] = 0;
				dataRow["trip_name"] = "";
				dataRow["trip_type_code"] = 0;
				dataRow["trip_type_name"] = "";
				dataTable.Rows.Add(dataRow);
			}
			else
			{
				modMessages.ItemInError();
			}
		}
	}

	private void PSGetAddAdvance13thMonth(int intEmployeeCode, int intHerePeriodMonth, DateTime datHereStart, DateTime datHereEnd)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[12];
		decimal num = 0m;
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = "SELECT SUM(amount) FROM PaySlip_Advance WHERE (adjustment_code = " + Conversions.ToString(5) + ") And employee_code = " + Conversions.ToString(intEmployeeCode) + " And advance_date BETWEEN '" + Conversions.ToString(datHereStart) + "' AND '" + Conversions.ToString(datHereEnd) + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			num = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)))) ? Conversions.ToDecimal(sqlDataReader.GetValue(0)) : 0m);
		}
		else
		{
			num = 0m;
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		if (decimal.Compare(num, 0m) > 0)
		{
			DataTable dataTable = myPayslipDSGrid.Tables["RPPayslip"];
			array[0] = intEmployeeCode;
			array[1] = 0;
			array[2] = 0;
			array[3] = "A13";
			array[4] = 0;
			array[5] = "";
			array[6] = 0;
			array[7] = Strings.Format(datSetEnd, "MM/dd/yyyy");
			array[8] = 5;
			array[9] = "";
			array[10] = 0;
			array[11] = 0;
			DataRow dataRow = dataTable.Rows.Find(array);
			if (dataRow == null)
			{
				dataRow = dataTable.NewRow();
				dataRow["employee_code"] = intEmployeeCode;
				dataRow["ref_code"] = 0;
				dataRow["period_month"] = 0;
				dataRow["payroll_type"] = "A13";
				dataRow["salary_rate"] = 0;
				dataRow["salary_rate_type"] = "";
				dataRow["day_type_code"] = 0;
				dataRow["date"] = Strings.Format(datSetEnd, "MM/dd/yyyy");
				dataRow["detail_code"] = 5;
				dataRow["detail_name"] = "Advance 13th Month";
				dataRow["hour_absent"] = 0;
				dataRow["hour_attendance"] = 0;
				dataRow["remark"] = "";
				dataRow["amount"] = num;
				dataRow["mwe_amount"] = 0;
				dataRow["cola"] = 0;
				dataRow["mwe_cola"] = 0;
				dataRow["trip_code"] = 0;
				dataRow["trip_name"] = "";
				dataRow["trip_type_code"] = 0;
				dataRow["trip_type_name"] = "";
				dataTable.Rows.Add(dataRow);
			}
		}
	}

	private void PSGetDeduction(int intEmployeeCode, int intPeriodMonth, int intPeriodYear)
	{
		object[] array = new object[12];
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
		if (intPeriodMonth == 13)
		{
			intPeriodMonth = 13;
		}
		DataTable dataTable = myMonthDSGrid.Tables["RPPayroll"];
		DataRow[] array2 = dataTable.Select("employee_code = " + Conversions.ToString(intEmployeeCode) + " AND (payroll_type = 'ER' OR payroll_type = 'DEC' OR payroll_type = '13' OR payroll_type = 'SIL' OR payroll_type = 'A' OR payroll_type = 'MLE')");
		foreach (DataRow dataRow in array2)
		{
			object left = dataRow["payroll_type"];
			if (Operators.ConditionalCompareObjectEqual(left, "DEC", TextCompare: false))
			{
				if (Operators.ConditionalCompareObjectEqual(dataRow["detail_name"], "Pagibig", TextCompare: false))
				{
					num = Conversions.ToDecimal(Operators.AddObject(num, dataRow["amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_name"], "Philhealth", TextCompare: false))
				{
					num3 = Conversions.ToDecimal(Operators.AddObject(num3, dataRow["amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_name"], "SSS", TextCompare: false))
				{
					num5 = Conversions.ToDecimal(Operators.AddObject(num5, dataRow["amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_name"], "Withholding Tax", TextCompare: false))
				{
					num7 = Conversions.ToDecimal(Operators.AddObject(num7, dataRow["amount"]));
				}
			}
			else if (Operators.ConditionalCompareObjectEqual(left, "13", TextCompare: false))
			{
				num8 = Conversions.ToDecimal(Operators.AddObject(num8, dataRow["amount"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left, "SIL", TextCompare: false))
			{
				num9 = Conversions.ToDecimal(Operators.AddObject(num9, dataRow["amount"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left, "ER", TextCompare: false))
			{
				if (Operators.ConditionalCompareObjectEqual(dataRow["detail_name"], "Pagibig", TextCompare: false))
				{
					num2 = Conversions.ToDecimal(Operators.AddObject(num2, dataRow["amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_name"], "Philhealth", TextCompare: false))
				{
					num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_name"], "SSS", TextCompare: false))
				{
					num6 = Conversions.ToDecimal(Operators.AddObject(num6, dataRow["amount"]));
				}
			}
			else if (Operators.ConditionalCompareObjectEqual(left, "A", TextCompare: false))
			{
				if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 9, TextCompare: false))
				{
					num10 = Conversions.ToDecimal(Operators.AddObject(num10, dataRow["amount"]));
				}
			}
			else if (Operators.ConditionalCompareObjectEqual(left, "MLE", TextCompare: false))
			{
				num11 = Conversions.ToDecimal(Operators.AddObject(num11, dataRow["amount"]));
			}
		}
		dataTable = myPayslipDSGrid.Tables["RPPayslip"];
		string[] array3 = new string[4] { "DEC", "DEC", "DEC", "DEC" };
		string[] array4 = new string[4]
		{
			Conversions.ToString(1),
			Conversions.ToString(2),
			Conversions.ToString(3),
			Conversions.ToString(4)
		};
		string[] array5 = new string[4] { "Pagibig", "Philhealth", "SSS", "Withholding Tax" };
		decimal[] array6 = new decimal[4] { num, num3, num5, num7 };
		decimal[] array7 = new decimal[3] { num2, num4, num6 };
		int num12 = 0;
		checked
		{
			do
			{
				array[0] = intEmployeeCode;
				array[1] = 0;
				array[2] = intPeriodMonth;
				array[3] = array3[num12];
				array[4] = 0;
				array[5] = "";
				array[6] = 0;
				array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
				array[8] = array4[num12];
				array[9] = "";
				array[10] = 0;
				array[11] = 0;
				DataRow dataRow = dataTable.Rows.Find(array);
				if (dataRow == null)
				{
					dataRow = dataTable.NewRow();
					dataRow["employee_code"] = intEmployeeCode;
					dataRow["ref_code"] = 0;
					dataRow["period_month"] = intPeriodMonth;
					dataRow["payroll_type"] = array3[num12];
					dataRow["salary_rate"] = 0;
					dataRow["salary_rate_type"] = "";
					dataRow["day_type_code"] = 0;
					dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
					dataRow["detail_code"] = array4[num12];
					dataRow["detail_name"] = array5[num12] + " - " + Strings.Format(new DateTime(intPeriodYear, intPeriodMonth, 1), "MMM, yyyy");
					dataRow["hour_absent"] = 0;
					dataRow["hour_attendance"] = 0;
					dataRow["remark"] = "";
					dataRow["amount"] = array6[num12];
					dataRow["mwe_amount"] = 0;
					dataRow["cola"] = 0;
					dataRow["mwe_cola"] = 0;
					dataRow["trip_code"] = 0;
					dataRow["trip_name"] = "";
					dataRow["trip_type_code"] = 0;
					dataRow["trip_type_name"] = "";
					dataTable.Rows.Add(dataRow);
					num12++;
					continue;
				}
				modMessages.ItemInError();
				return;
			}
			while (num12 <= 3);
			if (blnShowErContribution)
			{
				int num13 = 0;
				do
				{
					array[0] = intEmployeeCode;
					array[1] = 0;
					array[2] = intPeriodMonth;
					array[3] = "ER";
					array[4] = 0;
					array[5] = "";
					array[6] = 0;
					array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
					array[8] = array4[num13];
					array[9] = "";
					array[10] = 0;
					array[11] = 0;
					DataRow dataRow = dataTable.Rows.Find(array);
					if (dataRow == null)
					{
						dataRow = dataTable.NewRow();
						dataRow["employee_code"] = intEmployeeCode;
						dataRow["ref_code"] = 0;
						dataRow["period_month"] = intPeriodMonth;
						dataRow["payroll_type"] = "ER";
						dataRow["salary_rate"] = 0;
						dataRow["salary_rate_type"] = "";
						dataRow["day_type_code"] = 0;
						dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
						dataRow["detail_code"] = array4[num13];
						dataRow["detail_name"] = array5[num13] + " - " + Strings.Format(new DateTime(intPeriodYear, intPeriodMonth, 1), "MMM, yyyy");
						dataRow["hour_absent"] = 0;
						dataRow["hour_attendance"] = 0;
						dataRow["remark"] = "";
						dataRow["amount"] = decimal.Add(array7[num13], array6[num13]);
						dataRow["mwe_amount"] = 0;
						dataRow["cola"] = 0;
						dataRow["mwe_cola"] = 0;
						dataRow["trip_code"] = 0;
						dataRow["trip_name"] = "";
						dataRow["trip_type_code"] = 0;
						dataRow["trip_type_name"] = "";
						dataTable.Rows.Add(dataRow);
						num13++;
						continue;
					}
					modMessages.ItemInError();
					return;
				}
				while (num13 <= 2);
			}
			if (decimal.Compare(num8, 0m) > 0)
			{
				array[0] = intEmployeeCode;
				array[1] = 0;
				array[2] = intPeriodMonth;
				array[3] = "13";
				array[4] = 0;
				array[5] = "";
				array[6] = 0;
				array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
				array[8] = 1;
				array[9] = "";
				array[10] = 0;
				array[11] = 0;
				DataRow dataRow = dataTable.Rows.Find(array);
				if (dataRow != null)
				{
					modMessages.ItemInError();
					return;
				}
				dataRow = dataTable.NewRow();
				dataRow["employee_code"] = intEmployeeCode;
				dataRow["ref_code"] = 0;
				dataRow["period_month"] = intPeriodMonth;
				dataRow["payroll_type"] = "13";
				dataRow["salary_rate"] = 0;
				dataRow["salary_rate_type"] = "";
				dataRow["day_type_code"] = 0;
				dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
				dataRow["detail_code"] = 1;
				dataRow["detail_name"] = "13th Month Pay";
				dataRow["hour_absent"] = 0;
				dataRow["hour_attendance"] = 0;
				dataRow["remark"] = "";
				dataRow["amount"] = num8;
				dataRow["mwe_amount"] = 0;
				dataRow["cola"] = 0;
				dataRow["mwe_cola"] = 0;
				dataRow["trip_code"] = 0;
				dataRow["trip_name"] = "";
				dataRow["trip_type_code"] = 0;
				dataRow["trip_type_name"] = "";
				dataTable.Rows.Add(dataRow);
			}
			if (decimal.Compare(num9, 0m) > 0)
			{
				array[0] = intEmployeeCode;
				array[1] = 0;
				array[2] = intPeriodMonth;
				array[3] = "SIL";
				array[4] = 0;
				array[5] = "";
				array[6] = 0;
				array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
				array[8] = 1;
				array[9] = "";
				array[10] = 0;
				array[11] = 0;
				DataRow dataRow = dataTable.Rows.Find(array);
				if (dataRow != null)
				{
					modMessages.ItemInError();
					return;
				}
				dataRow = dataTable.NewRow();
				dataRow["employee_code"] = intEmployeeCode;
				dataRow["ref_code"] = 0;
				dataRow["period_month"] = intPeriodMonth;
				dataRow["payroll_type"] = "SIL";
				dataRow["salary_rate"] = 0;
				dataRow["salary_rate_type"] = "";
				dataRow["day_type_code"] = 0;
				dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
				dataRow["detail_code"] = 1;
				dataRow["detail_name"] = "Service Incentive Leave";
				dataRow["hour_absent"] = 0;
				dataRow["hour_attendance"] = 0;
				dataRow["remark"] = "";
				dataRow["amount"] = num9;
				dataRow["mwe_amount"] = 0;
				dataRow["cola"] = 0;
				dataRow["mwe_cola"] = 0;
				dataRow["trip_code"] = 0;
				dataRow["trip_name"] = "";
				dataRow["trip_type_code"] = 0;
				dataRow["trip_type_name"] = "";
				dataTable.Rows.Add(dataRow);
			}
			if (!optIncludeAdjustment.Checked)
			{
				return;
			}
			if (decimal.Compare(num10, 0m) != 0)
			{
				array[0] = intEmployeeCode;
				array[1] = 0;
				array[2] = intPeriodMonth;
				array[3] = "A";
				array[4] = 0;
				array[5] = "";
				array[6] = 0;
				array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
				array[8] = 9;
				array[9] = "";
				array[10] = 0;
				array[11] = 0;
				DataRow dataRow = dataTable.Rows.Find(array);
				if (dataRow != null)
				{
					modMessages.ItemInError();
					return;
				}
				dataRow = dataTable.NewRow();
				dataRow["employee_code"] = intEmployeeCode;
				dataRow["ref_code"] = 0;
				dataRow["period_month"] = intPeriodMonth;
				dataRow["payroll_type"] = "A";
				dataRow["salary_rate"] = 0;
				dataRow["salary_rate_type"] = "";
				dataRow["day_type_code"] = 0;
				dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
				dataRow["detail_code"] = 9;
				dataRow["detail_name"] = "Return Advance Contribution";
				dataRow["hour_absent"] = 0;
				dataRow["hour_attendance"] = 0;
				dataRow["remark"] = "";
				dataRow["amount"] = num10;
				dataRow["mwe_amount"] = 0;
				dataRow["cola"] = 0;
				dataRow["mwe_cola"] = 0;
				dataRow["trip_code"] = 0;
				dataRow["trip_name"] = "";
				dataRow["trip_type_code"] = 0;
				dataRow["trip_type_name"] = "";
				dataTable.Rows.Add(dataRow);
			}
			if (decimal.Compare(num11, 0m) > 0)
			{
				array[0] = intEmployeeCode;
				array[1] = 0;
				array[2] = intPeriodMonth;
				array[3] = "MLE";
				array[4] = 0;
				array[5] = "";
				array[6] = 0;
				array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
				array[8] = 0;
				array[9] = "";
				array[10] = 0;
				array[11] = 0;
				DataRow dataRow = dataTable.Rows.Find(array);
				if (dataRow == null)
				{
					dataRow = dataTable.NewRow();
					dataRow["employee_code"] = intEmployeeCode;
					dataRow["ref_code"] = 0;
					dataRow["period_month"] = intPeriodMonth;
					dataRow["payroll_type"] = "MLE";
					dataRow["salary_rate"] = 0;
					dataRow["salary_rate_type"] = "";
					dataRow["day_type_code"] = 0;
					dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
					dataRow["detail_code"] = 0;
					dataRow["detail_name"] = "CO. Adj.";
					dataRow["hour_absent"] = 0;
					dataRow["hour_attendance"] = 0;
					dataRow["remark"] = "";
					dataRow["amount"] = num11;
					dataRow["mwe_amount"] = 0;
					dataRow["cola"] = 0;
					dataRow["mwe_cola"] = 0;
					dataRow["trip_code"] = 0;
					dataRow["trip_name"] = "";
					dataRow["trip_type_code"] = 0;
					dataRow["trip_type_name"] = "";
					dataTable.Rows.Add(dataRow);
				}
				else
				{
					modMessages.ItemInError();
				}
			}
		}
	}

	private void PSGetSubtractAdvanceTax(int intEmployeeCode, DateTime datHereStart, DateTime datHereEnd)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[12];
		decimal num = 0m;
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = "SELECT SUM(amount) FROM PaySlip_Advance WHERE adjustment_code = " + Conversions.ToString(1) + " AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND advance_date BETWEEN '" + Conversions.ToString(datHereStart) + "' AND '" + Conversions.ToString(datHereEnd) + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			num = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)))) ? Conversions.ToDecimal(sqlDataReader.GetValue(0)) : 0m);
		}
		else
		{
			num = 0m;
		}
		sqlDataReader.Close();
		if (decimal.Compare(num, 0m) > 0)
		{
			DataTable dataTable = myPayslipDSGrid.Tables["RPPayslip"];
			array[0] = intEmployeeCode;
			array[1] = 0;
			array[2] = 0;
			array[3] = "DWT";
			array[4] = 0;
			array[5] = "";
			array[6] = 0;
			array[7] = Strings.Format(datSetEnd, "MM/dd/yyyy");
			array[8] = 1;
			array[9] = "";
			array[10] = 0;
			array[11] = 0;
			DataRow dataRow = dataTable.Rows.Find(array);
			if (dataRow != null)
			{
				modMessages.ItemInError();
				return;
			}
			dataRow = dataTable.NewRow();
			dataRow["employee_code"] = intEmployeeCode;
			dataRow["ref_code"] = 0;
			dataRow["period_month"] = 0;
			dataRow["payroll_type"] = "DWT";
			dataRow["salary_rate"] = 0;
			dataRow["salary_rate_type"] = "";
			dataRow["day_type_code"] = 0;
			dataRow["date"] = Strings.Format(datSetEnd, "MM/dd/yyyy");
			dataRow["detail_code"] = 1;
			dataRow["detail_name"] = "Advance Weekly Tax";
			dataRow["hour_absent"] = 0;
			dataRow["hour_attendance"] = 0;
			dataRow["remark"] = "";
			dataRow["amount"] = num;
			dataRow["mwe_amount"] = 0;
			dataRow["cola"] = 0;
			dataRow["mwe_cola"] = 0;
			dataRow["trip_code"] = 0;
			dataRow["trip_name"] = "";
			dataRow["trip_type_code"] = 0;
			dataRow["trip_type_name"] = "";
			dataTable.Rows.Add(dataRow);
		}
		sqlCommand.CommandText = "SELECT SUM(amount) FROM PaySlip_Advance WHERE adjustment_code = " + Conversions.ToString(2) + " AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND advance_date BETWEEN '" + Conversions.ToString(datHereStart) + "' AND '" + Conversions.ToString(datHereEnd) + "'";
		sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			num = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)))) ? Conversions.ToDecimal(sqlDataReader.GetValue(0)) : 0m);
		}
		else
		{
			num = 0m;
		}
		sqlDataReader.Close();
		if (decimal.Compare(num, 0m) > 0)
		{
			DataTable dataTable = myPayslipDSGrid.Tables["RPPayslip"];
			array[0] = intEmployeeCode;
			array[1] = 0;
			array[2] = 0;
			array[3] = "DWT";
			array[4] = 0;
			array[5] = "";
			array[6] = 0;
			array[7] = Strings.Format(datSetEnd, "MM/dd/yyyy");
			array[8] = 2;
			array[9] = "";
			array[10] = 0;
			array[11] = 0;
			DataRow dataRow = dataTable.Rows.Find(array);
			if (dataRow != null)
			{
				modMessages.ItemInError();
				return;
			}
			dataRow = dataTable.NewRow();
			dataRow["employee_code"] = intEmployeeCode;
			dataRow["ref_code"] = 0;
			dataRow["period_month"] = 0;
			dataRow["payroll_type"] = "DWT";
			dataRow["salary_rate"] = 0;
			dataRow["salary_rate_type"] = "";
			dataRow["day_type_code"] = 0;
			dataRow["date"] = Strings.Format(datSetEnd, "MM/dd/yyyy");
			dataRow["detail_code"] = 2;
			dataRow["detail_name"] = "Advance Semi-Monthly Tax";
			dataRow["hour_absent"] = 0;
			dataRow["hour_attendance"] = 0;
			dataRow["remark"] = "";
			dataRow["amount"] = num;
			dataRow["mwe_amount"] = 0;
			dataRow["cola"] = 0;
			dataRow["mwe_cola"] = 0;
			dataRow["trip_code"] = 0;
			dataRow["trip_name"] = "";
			dataRow["trip_type_code"] = 0;
			dataRow["trip_type_name"] = "";
			dataTable.Rows.Add(dataRow);
		}
		sqlConnection.Close();
	}

	public void ProcessPayslip()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		SqlConnection sqlConnection2 = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand2 = new SqlCommand();
		bool flag = false;
		bool blnGettingAnnual = false;
		string strName = "";
		bool flag2 = false;
		bool flag3 = false;
		MonthGridDelete();
		MonthFill(0.0);
		PayslipGridDelete();
		PayslipFill(0.0);
		CheckStartPeriodYear();
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand2.Connection = sqlConnection2;
		sqlCommand.CommandText = "SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig FROM Employee WHERE code = " + Conversions.ToString(intPayrollEmployeeCode);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		int num = default;
		if (sqlDataReader.Read())
		{
			num = Conversions.ToInteger(sqlDataReader.GetValue(0));
			strName = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5))));
		}
		sqlDataReader.Close();
		flag2 = false;
		flag = false;
		flag3 = false;
		decGlobePrintedFor13thMonth = 0m;
		intGlobeAnnualEmployeeEmploymentCalendarYearDays = 0;
		decGlobeClaimTaxWithheld = 0m;
		decGlobePrintedForSIL = 0m;
		intGlobeAnnualEmployeeEmploymentEndCalendarYearDays = 0;
		if (DateTime.Compare(datGlobeTaxEndPeriod, datSetEnd) < 0)
		{
			PSCheckEmploymentStatus(num, datGlobeTaxStartPeriod, datGlobeTaxEndPeriod, ref flag, ref datGlobeEmploymentStart, ref datGlobeEmploymentEnd, ref strGlobeEmploymentBenefit);
			if (flag && !((Operators.CompareString(strGlobeEmploymentBenefit, "", TextCompare: false) == 0) | (Operators.CompareString(strGlobeEmploymentBenefit, "N", TextCompare: false) == 0)))
			{
				PSComputeEmploymentSeparationBenefit(num, strName, datSetBegin, datGlobeTaxEndPeriod, "MONTH");
			}
			if (Operators.CompareString(strTripFeatureON, "Y", TextCompare: false) == 0)
			{
				PSComputeTrip(num, strName, datSetBegin, datGlobeTaxEndPeriod, "MONTH");
			}
			PSCheckEmploymentStatus(num, datGlobeTaxEndPeriod.AddDays(1.0), datSetEnd, ref flag, ref datGlobeEmploymentStart, ref datGlobeEmploymentEnd, ref strGlobeEmploymentBenefit);
			if (flag)
			{
				if (!((Operators.CompareString(strGlobeEmploymentBenefit, "", TextCompare: false) == 0) | (Operators.CompareString(strGlobeEmploymentBenefit, "N", TextCompare: false) == 0)))
				{
					PSComputeEmploymentSeparationBenefit(num, strName, datGlobeTaxEndPeriod.AddDays(1.0), datSetEnd, "MONTH");
				}
				flag3 = true;
			}
			if (Operators.CompareString(strTripFeatureON, "Y", TextCompare: false) == 0)
			{
				PSComputeTrip(num, strName, datGlobeTaxEndPeriod.AddDays(1.0), datSetEnd, "MONTH");
			}
		}
		else
		{
			PSCheckEmploymentStatus(num, datSetBegin, datSetEnd, ref flag, ref datGlobeEmploymentStart, ref datGlobeEmploymentEnd, ref strGlobeEmploymentBenefit);
			if (flag && !((Operators.CompareString(strGlobeEmploymentBenefit, "", TextCompare: false) == 0) | (Operators.CompareString(strGlobeEmploymentBenefit, "N", TextCompare: false) == 0)))
			{
				PSComputeEmploymentSeparationBenefit(num, strName, datSetBegin, datSetEnd, "MONTH");
			}
			if (Operators.CompareString(strTripFeatureON, "Y", TextCompare: false) == 0)
			{
				PSComputeTrip(num, strName, datSetBegin, datSetEnd, "MONTH");
			}
		}
		PSComputePayrollOther(num, strName, datSetBegin, datSetEnd, "MONTH", "YES");
		PSComputePayroll(num, strName, datSetBegin, datSetEnd, "MONTH");
		PSComputeIncludeBasicSalary(num, strName, datSetBegin, datSetEnd, "MONTH");
		if (Operators.CompareString(strShowLoanBalance, "Y", TextCompare: false) == 0)
		{
			PSComputeDebtSummary(num, strName, datSetBegin, datSetEnd, "MONTH");
		}
		if ((DateTime.Compare(datSetBegin, datGlobeTaxEndPeriod) <= 0) & (DateTime.Compare(datGlobeTaxEndPeriod, datSetEnd) <= 0))
		{
			flag2 = true;
		}
		if (flag)
		{
			flag2 = true;
		}
		checked
		{
			if (flag2)
			{
				if (intGlobeTaxPeriodMonth == 12)
				{
					blnInsideGet13thMonth = true;
				}
				else
				{
					blnInsideGet13thMonth = false;
				}
				sqlCommand.CommandText = "SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, Payroll.ref_code, from_date, compute_pagibig, compute_philhealth, compute_SSS, compute_tax FROM Payroll INNER JOIN Employee ON Payroll.employee_code = Employee.code WHERE Payroll.employee_code = " + Conversions.ToString(num) + " AND period_month = " + Conversions.ToString(intGlobeTaxPeriodMonth) + " AND period_year = " + Conversions.ToString(intGlobeTaxPeriodYear);
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					do
					{
						strInsideName = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5))));
						blnInsideGetAnnual = false;
						decGlobePrintedFor13thMonth = 0m;
						intGlobeAnnualEmployeeEmploymentCalendarYearDays = 0;
						decGlobeClaimTaxWithheld = 0m;
						CheckEmploymentStatus(Conversions.ToInteger(sqlDataReader.GetValue(0)), datGlobeTaxStartPeriod, datGlobeTaxEndPeriod, ref blnInsideGetAnnual, ref datGlobeEmploymentStart, ref datGlobeEmploymentEnd, ref strGlobeEmploymentBenefit, ref decGlobeEmploymentAmount);
						intGlobeAnnualCurrentEndPeriodMonth = intGlobeWithinCurrentEndPeriodMonth;
						ComputePayrollOther(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datGlobeTaxStartPeriod, datGlobeTaxEndPeriod, "MONTH", "YES");
						if (flag && !((Operators.CompareString(strGlobeEmploymentBenefit, "", TextCompare: false) == 0) | (Operators.CompareString(strGlobeEmploymentBenefit, "N", TextCompare: false) == 0)))
						{
							ComputeEmploymentSeparationBenefit(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datGlobeTaxStartPeriod, datGlobeTaxEndPeriod, "MONTH");
						}
						ComputePayroll(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datGlobeTaxStartPeriod, datGlobeTaxEndPeriod, "MONTH");
						ComputeIncludeBasicSalary(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datGlobeTaxStartPeriod, datGlobeTaxEndPeriod, "MONTH");
						ComputeHiddenBenefit(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datGlobeTaxStartPeriod, datGlobeTaxEndPeriod);
						if (Operators.CompareString(strTripFeatureON, "Y", TextCompare: false) == 0)
						{
							ComputeTrip(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datGlobeTaxStartPeriod, datGlobeTaxEndPeriod, "MONTH");
						}
						if (blnInsideGetAnnual | blnInsideGet13thMonth)
						{
							sqlConnection2.Open();
							sqlCommand2.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, Payroll.ref_code, from_date, compute_pagibig, compute_philhealth, compute_SSS, compute_tax FROM Payroll INNER JOIN Employee ON Payroll.employee_code = Employee.code WHERE employee_code = ", sqlDataReader.GetValue(0)), " AND period_month >= 1 AND period_month <= "), intGlobeTaxPeriodMonth - 1), " AND period_year = "), intGlobeTaxPeriodYear), " ORDER BY period_month"));
							SqlDataReader sqlDataReader2 = sqlCommand2.ExecuteReader();
							if (sqlDataReader2.Read())
							{
								do
								{
									strName = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader2.GetValue(2))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader2.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader2.GetValue(4))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader2.GetValue(5))));
									DateTime dateTime = Conversions.ToDate(sqlDataReader2.GetValue(11));
									DateTime dateTime2 = dateTime.AddMonths(1).AddDays(-1.0);
									ComputePayrollOther(Conversions.ToDouble(sqlDataReader2.GetValue(10)), Conversions.ToInteger(sqlDataReader2.GetValue(0)), strName, dateTime, dateTime2, "ANNUAL", "YES");
									CheckEmploymentStatus(Conversions.ToInteger(sqlDataReader2.GetValue(0)), dateTime, dateTime2, ref blnGettingAnnual, ref datGlobeEmploymentStart, ref datGlobeEmploymentEnd, ref strGlobeEmploymentBenefit, ref decGlobeEmploymentAmount);
									if (blnGettingAnnual && !((Operators.CompareString(strGlobeEmploymentBenefit, "", TextCompare: false) == 0) | (Operators.CompareString(strGlobeEmploymentBenefit, "N", TextCompare: false) == 0)))
									{
										ComputeEmploymentSeparationBenefit(Conversions.ToDouble(sqlDataReader2.GetValue(10)), Conversions.ToInteger(sqlDataReader2.GetValue(0)), strName, dateTime, dateTime2, "ANNUAL");
									}
									ComputePayroll(Conversions.ToDouble(sqlDataReader2.GetValue(10)), Conversions.ToInteger(sqlDataReader2.GetValue(0)), strName, dateTime, dateTime2, "ANNUAL");
									ComputeIncludeBasicSalary(Conversions.ToDouble(sqlDataReader2.GetValue(10)), Conversions.ToInteger(sqlDataReader2.GetValue(0)), strName, dateTime, dateTime2, "ANNUAL");
									ComputeHiddenBenefit(Conversions.ToDouble(sqlDataReader2.GetValue(10)), Conversions.ToInteger(sqlDataReader2.GetValue(0)), strName, dateTime, dateTime2);
									if (Operators.CompareString(strTripFeatureON, "Y", TextCompare: false) == 0)
									{
										ComputeTrip(Conversions.ToDouble(sqlDataReader2.GetValue(10)), Conversions.ToInteger(sqlDataReader2.GetValue(0)), strName, dateTime, dateTime2, "ANNUAL");
									}
									if (blnGettingAnnual)
									{
										ComputeDeduction(Conversions.ToDouble(sqlDataReader2.GetValue(10)), Conversions.ToInteger(sqlDataReader2.GetValue(0)), strName, dateTime, dateTime2, "ANNUAL", "ANNUAL");
									}
									else
									{
										ComputeDeduction(Conversions.ToDouble(sqlDataReader2.GetValue(10)), Conversions.ToInteger(sqlDataReader2.GetValue(0)), strName, dateTime, dateTime2, "ANNUAL", "MONTH");
									}
								}
								while (sqlDataReader2.Read());
							}
							sqlDataReader2.Close();
							sqlConnection2.Close();
							if ((intGlobeAnnualCurrentEndPeriodMonth < 12) & (intGlobeTaxPeriodMonth == 12))
							{
								intGlobeWithinCurrentEndPeriodMonth = 12;
							}
							else
							{
								intGlobeWithinCurrentEndPeriodMonth = intGlobeAnnualCurrentEndPeriodMonth;
							}
							ComputeDeduction(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datGlobeTaxStartPeriod, datGlobeTaxEndPeriod, "MONTH", "ANNUAL");
						}
						else
						{
							ComputeDeduction(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datGlobeTaxStartPeriod, datGlobeTaxEndPeriod, "MONTH", "MONTH");
						}
					}
					while (sqlDataReader.Read());
				}
				sqlDataReader.Close();
				PSGetDeduction(num, intGlobeTaxPeriodMonth, intGlobeTaxPeriodYear);
			}
			DateTime dateTime3 = default;
			DateTime dateTime4 = default;
			if (flag3)
			{
				MonthGridDelete();
				int num2 = intGlobeTaxPeriodMonth;
				int num3 = intGlobeTaxPeriodYear;
				dateTime3 = datGlobeTaxStartPeriod;
				dateTime4 = datGlobeTaxEndPeriod;
				if (num2 == 12)
				{
					num2 = 1;
					num3++;
				}
				else
				{
					num2++;
				}
				dateTime3 = datGlobeTaxStartPeriod.AddMonths(1);
				dateTime4 = dateTime3.AddMonths(1).AddDays(-1.0);
				if (num2 == 12)
				{
					blnInsideGet13thMonth = true;
				}
				else
				{
					blnInsideGet13thMonth = false;
				}
				sqlCommand.CommandText = "SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, Payroll.ref_code, from_date, compute_pagibig, compute_philhealth, compute_SSS, compute_tax FROM Payroll INNER JOIN Employee ON Payroll.employee_code = Employee.code WHERE Payroll.employee_code = " + Conversions.ToString(num) + " AND period_month = " + Conversions.ToString(num2) + " AND period_year = " + Conversions.ToString(num3);
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					do
					{
						strInsideName = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5))));
						blnInsideGetAnnual = false;
						decGlobePrintedFor13thMonth = 0m;
						CheckEmploymentStatus(Conversions.ToInteger(sqlDataReader.GetValue(0)), dateTime3, dateTime4, ref blnInsideGetAnnual, ref datGlobeEmploymentStart, ref datGlobeEmploymentEnd, ref strGlobeEmploymentBenefit, ref decGlobeEmploymentAmount);
						intGlobeAnnualCurrentEndPeriodMonth = intGlobeWithinCurrentEndPeriodMonth;
						ComputePayrollOther(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, dateTime3, dateTime4, "MONTH", "YES");
						if (flag && !((Operators.CompareString(strGlobeEmploymentBenefit, "", TextCompare: false) == 0) | (Operators.CompareString(strGlobeEmploymentBenefit, "N", TextCompare: false) == 0)))
						{
							ComputeEmploymentSeparationBenefit(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, dateTime3, dateTime4, "MONTH");
						}
						ComputePayroll(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, dateTime3, dateTime4, "MONTH");
						ComputeIncludeBasicSalary(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, dateTime3, dateTime4, "MONTH");
						if (blnInsideGetAnnual | blnInsideGet13thMonth)
						{
							sqlConnection2.Open();
							sqlCommand2.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, Payroll.ref_code, from_date, compute_pagibig, compute_philhealth, compute_SSS, compute_tax FROM Payroll INNER JOIN Employee ON Payroll.employee_code = Employee.code WHERE employee_code = ", sqlDataReader.GetValue(0)), " AND period_month >= 1 AND period_month <= "), num2 - 1), " AND period_year = "), num3), " ORDER BY period_month"));
							SqlDataReader sqlDataReader2 = sqlCommand2.ExecuteReader();
							if (sqlDataReader2.Read())
							{
								do
								{
									strName = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader2.GetValue(2))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader2.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader2.GetValue(4))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader2.GetValue(5))));
									DateTime dateTime = Conversions.ToDate(sqlDataReader2.GetValue(11));
									DateTime dateTime2 = dateTime.AddMonths(1).AddDays(-1.0);
									ComputePayrollOther(Conversions.ToDouble(sqlDataReader2.GetValue(10)), Conversions.ToInteger(sqlDataReader2.GetValue(0)), strName, dateTime, dateTime2, "ANNUAL", "YES");
									CheckEmploymentStatus(Conversions.ToInteger(sqlDataReader2.GetValue(0)), dateTime, dateTime2, ref blnGettingAnnual, ref datGlobeEmploymentStart, ref datGlobeEmploymentEnd, ref strGlobeEmploymentBenefit, ref decGlobeEmploymentAmount);
									if (blnGettingAnnual && !((Operators.CompareString(strGlobeEmploymentBenefit, "", TextCompare: false) == 0) | (Operators.CompareString(strGlobeEmploymentBenefit, "N", TextCompare: false) == 0)))
									{
										ComputeEmploymentSeparationBenefit(Conversions.ToDouble(sqlDataReader2.GetValue(10)), Conversions.ToInteger(sqlDataReader2.GetValue(0)), strName, dateTime, dateTime2, "ANNUAL");
									}
									ComputePayroll(Conversions.ToDouble(sqlDataReader2.GetValue(10)), Conversions.ToInteger(sqlDataReader2.GetValue(0)), strName, dateTime, dateTime2, "ANNUAL");
									ComputeIncludeBasicSalary(Conversions.ToDouble(sqlDataReader2.GetValue(10)), Conversions.ToInteger(sqlDataReader2.GetValue(0)), strName, dateTime, dateTime2, "ANNUAL");
									if (blnGettingAnnual)
									{
										ComputeDeduction(Conversions.ToDouble(sqlDataReader2.GetValue(10)), Conversions.ToInteger(sqlDataReader2.GetValue(0)), strName, dateTime, dateTime2, "ANNUAL", "ANNUAL");
									}
									else
									{
										ComputeDeduction(Conversions.ToDouble(sqlDataReader2.GetValue(10)), Conversions.ToInteger(sqlDataReader2.GetValue(0)), strName, dateTime, dateTime2, "ANNUAL", "MONTH");
									}
								}
								while (sqlDataReader2.Read());
							}
							sqlDataReader2.Close();
							sqlConnection2.Close();
							if ((intGlobeAnnualCurrentEndPeriodMonth < 12) & (num2 == 12))
							{
								intGlobeWithinCurrentEndPeriodMonth = 12;
							}
							else
							{
								intGlobeWithinCurrentEndPeriodMonth = intGlobeAnnualCurrentEndPeriodMonth;
							}
							ComputeDeduction(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, dateTime3, dateTime4, "MONTH", "ANNUAL");
						}
						else
						{
							ComputeDeduction(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, dateTime3, dateTime4, "MONTH", "MONTH");
						}
					}
					while (sqlDataReader.Read());
				}
				sqlDataReader.Close();
				PSGetDeduction(num, num2, num3);
			}
			bool flag4 = false;
			bool flag5 = false;
			flag4 = false;
			flag5 = false;
			_ = optIncludeAdjustment.Checked;
			if (!flag2 & !flag3)
			{
				if (blnComputeAdvance)
				{
					if (flag4)
					{
						PSComputeAdvanceDeduction(num, "W", datSetEnd);
					}
					else if (flag5)
					{
						PSComputeAdvanceDeduction(num, "S", datSetEnd);
					}
				}
				else
				{
					PSGetSubtractAdvanceTax(num, datSetBegin, datSetEnd);
				}
			}
			else
			{
				if (flag2)
				{
					PSGetAddAdvanceTax(num, intGlobeTaxPeriodMonth, datGlobeTaxStartPeriod, datGlobeTaxEndPeriod);
				}
				if (flag3)
				{
					PSGetAddAdvanceTax(num, intGlobeTaxPeriodMonth + 1, dateTime3, dateTime4);
				}
			}
			int intAdvanceMonthStart = 0;
			int intAdvanceMonthEnd = 0;
			bool flag6 = false;
			flag6 = false;
			if (blnComputeAdvance)
			{
				if (flag6)
				{
					MonthGridDelete();
					MonthFill(0.0);
					CheckEmploymentStatusAdvance13thMonth(num, datGlobeTaxStartPeriod, datGlobeTaxEndPeriod, ref flag, ref datGlobeEmploymentStart, ref datGlobeEmploymentEnd, ref intAdvanceMonthStart, ref intAdvanceMonthEnd);
					if (!flag)
					{
						intAdvanceMonthEnd = ((DateTime.Compare(datGlobeTaxEndPeriod, datSetEnd) <= 0) ? intGlobeTaxPeriodMonth : (intGlobeTaxPeriodMonth - 1));
					}
					else
					{
						intAdvanceMonthStart = 0;
						intAdvanceMonthEnd = 0;
					}
					if (!flag)
					{
						sqlCommand.CommandText = "SELECT ref_code, employee_code, from_date FROM Payroll WHERE Payroll.employee_code = " + Conversions.ToString(num) + " AND period_month >= " + Conversions.ToString(intAdvanceMonthStart) + " AND period_month <= " + Conversions.ToString(intAdvanceMonthEnd) + " AND period_year = " + Conversions.ToString(intGlobeTaxPeriodYear);
						sqlDataReader = sqlCommand.ExecuteReader();
						if (sqlDataReader.Read())
						{
							do
							{
								DateTime datBeginCoverage = Conversions.ToDate(sqlDataReader.GetValue(2));
								DateTime datEndCoverage = datBeginCoverage.AddMonths(1).AddDays(-1.0);
								ComputePayroll(Conversions.ToDouble(sqlDataReader.GetValue(0)), Conversions.ToInteger(sqlDataReader.GetValue(1)), strName, datBeginCoverage, datEndCoverage, "ANNUAL");
								ComputeIncludeBasicSalary(Conversions.ToDouble(sqlDataReader.GetValue(0)), Conversions.ToInteger(sqlDataReader.GetValue(1)), strName, datBeginCoverage, datEndCoverage, "ANNUAL");
							}
							while (sqlDataReader.Read());
						}
						sqlDataReader.Close();
						_ = optIncludeAdjustment.Checked;
						PSComputeAdvance13thMonth(num, datGlobeEmploymentStart, datGlobeEmploymentEnd);
					}
					else
					{
						_ = optIncludeAdjustment.Checked;
						PSComputeSubtractAdvance13thMonth(num, datGlobeEmploymentStart, datGlobeEmploymentEnd);
					}
				}
				else
				{
					CheckEmploymentStatusAdvance13thMonth(num, datGlobeTaxStartPeriod, datGlobeTaxEndPeriod, ref flag, ref datGlobeEmploymentStart, ref datGlobeEmploymentEnd, ref intAdvanceMonthStart, ref intAdvanceMonthEnd);
					if (DateTime.Compare(datSetEnd, datGlobeEmploymentEnd) == 0)
					{
						blnPeriodEqualYearPeriod = true;
					}
					if ((flag | (intGlobeTaxPeriodMonth == 12)) && blnPeriodEqualYearPeriod)
					{
						PSComputeSubtractAdvance13thMonth(num, datGlobeEmploymentStart, datGlobeEmploymentEnd);
					}
				}
			}
			else
			{
				CheckEmploymentStatusAdvance13thMonth(num, datGlobeTaxStartPeriod, datGlobeTaxEndPeriod, ref flag, ref datGlobeEmploymentStart, ref datGlobeEmploymentEnd, ref intAdvanceMonthStart, ref intAdvanceMonthEnd);
				if (DateTime.Compare(datSetEnd, datGlobeEmploymentEnd) == 0)
				{
					blnPeriodEqualYearPeriod = true;
				}
				if ((flag | (intGlobeTaxPeriodMonth == 12)) && blnPeriodEqualYearPeriod)
				{
					PSComputeSubtractAdvance13thMonth(num, datGlobeEmploymentStart, datGlobeEmploymentEnd);
				}
			}
			grdAnnual.DataSource = myPayslipDSGrid;
			if (blnPass)
			{
				blnPayslipShow = true;
				return;
			}
			Enabled = true;
			modMessages.NoRecordInfo();
		}
	}

	private void ProcessPayslipShow()
	{
		frmRPViewerReport frmRPViewerReport2 = new frmRPViewerReport();
		object[] array = new object[1];
		DataTable dataTable = myPayslipDSGrid.Tables["Employee"];
		array[0] = intPayrollEmployeeCode;
		DataRow dataRow = dataTable.Rows.Find(array);
		if (dataRow != null)
		{
			dataRow["remark"] = "";
		}
		frmRPViewerReport2.strReportForm = "frmRPPayrollPayslip";
		frmRPViewerReport2.strReportTable = "RPPayslip";
		if (optHalf.Checked)
		{
			frmRPViewerReport2.strReportType = "Half";
		}
		else
		{
			frmRPViewerReport2.strReportType = "Vertical 2C";
		}
		frmRPViewerReport2.myPublicDS = myPayslipDSGrid;
		frmRPViewerReport2.strFormType = "REPORT";
		frmRPViewerReport2.datStartDate = Conversions.ToDate(Strings.Format(datSetBegin, "MM/dd/yyyy"));
		frmRPViewerReport2.datEndDate = Conversions.ToDate(Strings.Format(datSetEnd, "MM/dd/yyyy"));
		frmRPViewerReport2.strFooterRemark = "";
		frmRPViewerReport2.Show();
		frmRPViewerReport2.ProcessReport();
	}

	public void CheckEmploymentStatus(int intEmployeeCode, DateTime datCurrentMonthStart, DateTime datCurrentMonthEnd, ref bool blnGettingAnnual, ref DateTime datStart, ref DateTime datEnd, ref string strBenefit, ref decimal decAmount)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string text = "";
		bool flag = false;
		blnGettingAnnual = false;
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT start_date, end_date, type, amount FROM Employee_Employment WHERE status = 'O' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [start_date] <= '" + Conversions.ToString(datCurrentMonthEnd) + "' AND end_date >= '" + Conversions.ToString(datCurrentMonthStart) + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		checked
		{
			if (sqlDataReader.Read())
			{
				text = modFunctions.GetCompanyPeriodSchedule();
				if (Operators.CompareString(text, "R", TextCompare: false) != 0)
				{
					if (Operators.CompareString(text, "I", TextCompare: false) == 0)
					{
						DateTime t = new DateTime(Conversions.ToDate(sqlDataReader.GetValue(1)).Year - 1, datCurrentMonthStart.Month, datCurrentMonthStart.Day);
						DateTime t2 = t.AddMonths(1).AddDays(-1.0);
						DateTime t3 = Conversions.ToDate(sqlDataReader.GetValue(1));
						do
						{
							if ((DateTime.Compare(t3, t) >= 0) & (DateTime.Compare(t3, t2) <= 0))
							{
								flag = true;
								blnGettingAnnual = true;
								strBenefit = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2)));
							}
							else if (DateTime.Compare(t3, datCurrentMonthEnd) > 0)
							{
								flag = true;
								blnGettingAnnual = false;
								strBenefit = "";
							}
							t = t.AddMonths(1);
							t2 = t.AddMonths(1).AddDays(-1.0);
						}
						while (!flag);
					}
				}
				else if ((datCurrentMonthEnd.Year == Conversions.ToDate(sqlDataReader.GetValue(1)).Year) & (datCurrentMonthEnd.Month == Conversions.ToDate(sqlDataReader.GetValue(1)).Month))
				{
					blnGettingAnnual = true;
					strBenefit = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2)));
				}
				else
				{
					blnGettingAnnual = false;
					strBenefit = "";
				}
				datStart = Conversions.ToDate(sqlDataReader.GetValue(0));
				datEnd = Conversions.ToDate(sqlDataReader.GetValue(1));
				decAmount = Conversions.ToDecimal(Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(3)), "###.00"));
			}
			else
			{
				datStart = new DateTime(1, 1, 1);
				datEnd = new DateTime(1, 1, 1);
				strBenefit = "";
				decAmount = 0m;
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			string left = strCompanyPeriodSchedule;
			if (Operators.CompareString(left, "R", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left, "I", TextCompare: false) == 0)
				{
					datGlobeBeginCalendarYear = datGlobeGetStartingYearFromCheckPeriod;
				}
			}
			else
			{
				datGlobeBeginCalendarYear = new DateTime(intGlobeSelectedPeriodYear, 1, 1);
			}
			datGlobeEndCalendarYear = datGlobeBeginCalendarYear.AddMonths(12);
			datGlobeEndCalendarYear = datGlobeEndCalendarYear.AddDays(-1.0);
			if (DateTime.Compare(datEnd, datGlobeEndCalendarYear) < 0)
			{
				DateTime dateTime = datGlobeEndCalendarYear;
				int num = 12;
				int num2 = -1;
				do
				{
					dateTime = datGlobeEndCalendarYear.AddMonths(num2);
					if (DateTime.Compare(datEnd, dateTime) > 0)
					{
						intGlobeWithinCurrentEndPeriodMonth = num;
						break;
					}
					num--;
					num2--;
				}
				while (num != 0);
			}
			else
			{
				intGlobeWithinCurrentEndPeriodMonth = 12;
			}
		}
	}

	public void CheckEmploymentStatusAdvance13thMonth(int intEmployeeCode, DateTime datCurrentMonthStart, DateTime datCurrentMonthEnd, ref bool blnGettingAnnual, ref DateTime datStart, ref DateTime datEnd, ref int intAdvanceMonthStart, ref int intAdvanceMonthEnd)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string text = "";
		bool flag = false;
		blnGettingAnnual = false;
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT start_date, end_date, type FROM Employee_Employment WHERE status = 'O' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [start_date] <= '" + Conversions.ToString(datCurrentMonthEnd) + "' AND end_date >= '" + Conversions.ToString(datCurrentMonthStart) + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		checked
		{
			if (sqlDataReader.Read())
			{
				text = modFunctions.GetCompanyPeriodSchedule();
				if (Operators.CompareString(text, "R", TextCompare: false) != 0)
				{
					if (Operators.CompareString(text, "I", TextCompare: false) == 0)
					{
						DateTime t = new DateTime(Conversions.ToDate(sqlDataReader.GetValue(1)).Year - 1, datCurrentMonthStart.Month, datCurrentMonthStart.Day);
						DateTime t2 = t.AddMonths(1).AddDays(-1.0);
						DateTime t3 = Conversions.ToDate(sqlDataReader.GetValue(1));
						do
						{
							if ((DateTime.Compare(t3, t) >= 0) & (DateTime.Compare(t3, t2) <= 0))
							{
								flag = true;
								blnGettingAnnual = true;
							}
							else if (DateTime.Compare(t3, datCurrentMonthEnd) > 0)
							{
								flag = true;
								blnGettingAnnual = false;
							}
							t = t.AddMonths(1);
							t2 = t.AddMonths(1).AddDays(-1.0);
						}
						while (!flag);
					}
				}
				else if ((datCurrentMonthEnd.Year == Conversions.ToDate(sqlDataReader.GetValue(1)).Year) & (datCurrentMonthEnd.Month == Conversions.ToDate(sqlDataReader.GetValue(1)).Month))
				{
					blnGettingAnnual = true;
				}
				else
				{
					blnGettingAnnual = false;
				}
				datStart = Conversions.ToDate(sqlDataReader.GetValue(0));
				datEnd = Conversions.ToDate(sqlDataReader.GetValue(1));
			}
			else
			{
				datStart = new DateTime(1, 1, 1);
				datEnd = new DateTime(1, 1, 1);
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			string left = strCompanyPeriodSchedule;
			if (Operators.CompareString(left, "R", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left, "I", TextCompare: false) == 0)
				{
					datGlobeBeginCalendarYear = datGlobeGetStartingYearFromCheckPeriod;
				}
			}
			else
			{
				datGlobeBeginCalendarYear = new DateTime(intGlobeSelectedPeriodYear, 1, 1);
			}
			datGlobeEndCalendarYear = datGlobeBeginCalendarYear.AddMonths(12);
			datGlobeEndCalendarYear = datGlobeEndCalendarYear.AddDays(-1.0);
			if (DateTime.Compare(datEnd, datGlobeEndCalendarYear) < 0)
			{
				DateTime dateTime = datGlobeEndCalendarYear;
				int num = 12;
				int num2 = -1;
				do
				{
					dateTime = datGlobeEndCalendarYear.AddMonths(num2);
					if (DateTime.Compare(datEnd, dateTime) > 0)
					{
						intAdvanceMonthEnd = num;
						break;
					}
					num--;
					num2--;
				}
				while (num != 0);
			}
			else
			{
				intAdvanceMonthEnd = 12;
			}
			if (DateTime.Compare(datStart, datGlobeBeginCalendarYear) > 0)
			{
				DateTime dateTime = datGlobeBeginCalendarYear;
				int num = 1;
				int num2 = 1;
				do
				{
					dateTime = datGlobeEndCalendarYear.AddMonths(num2);
					if (DateTime.Compare(datEnd, dateTime) > 0)
					{
						intAdvanceMonthEnd = num;
						break;
					}
					num++;
					num2++;
				}
				while (num != 13);
			}
			else
			{
				intAdvanceMonthStart = 1;
			}
		}
	}

	private void ComputeDeduction(double dblRefCode, int intEmployeeCode, string strName, DateTime datBeginCoverage, DateTime datEndCoverage, string strTableMode, string strComputeMode)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[11];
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
		decimal num19 = 0m;
		decimal num20 = 0m;
		decimal num21 = 0m;
		decimal num22 = 0m;
		decimal num23 = 0m;
		decimal num24 = 0m;
		decimal num25 = 0m;
		decimal num26 = 0m;
		decimal num27 = 0m;
		decimal num28 = 0m;
		decimal num29 = 0m;
		decimal num30 = 0m;
		decimal num31 = 0m;
		decimal num32 = 0m;
		decimal num33 = 0m;
		decimal num34 = 0m;
		decimal num35 = 0m;
		decimal num36 = 0m;
		decimal num37 = 0m;
		decimal num38 = 0m;
		decimal num39 = 0m;
		decimal num40 = 0m;
		decimal num41 = 0m;
		decimal num42 = 0m;
		decimal num43 = 0m;
		decimal num44 = 0m;
		decimal num45 = 0m;
		decimal num46 = 0m;
		decimal num47 = 0m;
		decimal num48 = 0m;
		string strProRata = "";
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		decimal num49 = 0m;
		decimal num50 = 0m;
		decimal num51 = 0m;
		decimal num52 = 0m;
		decimal num53 = 0m;
		decimal num54 = 0m;
		decimal num55 = 0m;
		decimal d = 0m;
		decimal num56 = 0m;
		decimal d2 = 0m;
		bool flag6 = false;
		bool flag7 = false;
		bool flag8 = false;
		bool flag9 = false;
		bool flag10 = false;
		decimal num57 = 0m;
		int num58 = 0;
		decimal num59 = 0m;
		decimal num60 = 0m;
		decimal num61 = 0m;
		int num62 = 0;
		string strManualBase = "";
		decimal decManualBaseAmount = 0m;
		DataTable dataTable;
		if (Operators.CompareString(strComputeMode, "ANNUAL", TextCompare: false) == 0)
		{
			dataTable = myMonthDSGrid.Tables["RPPayrollAnnual"];
			DataRow[] array2 = dataTable.Select("employee_code = " + Conversions.ToString(intEmployeeCode) + " AND payroll_type <> 'D'");
			foreach (DataRow dataRow in array2)
			{
				if (!Operators.ConditionalCompareObjectLess(dataRow["period_month"], intGlobeWithinCurrentEndPeriodMonth, TextCompare: false))
				{
					continue;
				}
				object left = dataRow["payroll_type"];
				if (Operators.ConditionalCompareObjectEqual(left, "PA", TextCompare: false))
				{
					if (Operators.ConditionalCompareObjectEqual(dataRow["day_type_code"], 1, TextCompare: false))
					{
						if (Operators.ConditionalCompareObjectLess(dataRow["period_month"], intGlobeWithinCurrentEndPeriodMonth, TextCompare: false))
						{
							num39 = Conversions.ToDecimal(Operators.AddObject(num39, dataRow["amount"]));
							num40 = Conversions.ToDecimal(Operators.AddObject(num40, dataRow["mwe_amount"]));
						}
						num21 = Conversions.ToDecimal(Operators.AddObject(num21, dataRow["amount"]));
						num22 = Conversions.ToDecimal(Operators.AddObject(num22, dataRow["mwe_amount"]));
					}
					else
					{
						num33 = Conversions.ToDecimal(Operators.AddObject(num33, dataRow["amount"]));
						num34 = Conversions.ToDecimal(Operators.AddObject(num34, dataRow["mwe_amount"]));
					}
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "PAE", TextCompare: false))
				{
					num35 = Conversions.ToDecimal(Operators.AddObject(num35, dataRow["cola"]));
					num36 = Conversions.ToDecimal(Operators.AddObject(num36, dataRow["mwe_cola"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "PAI", TextCompare: false))
				{
					num21 = Conversions.ToDecimal(Operators.AddObject(num21, dataRow["amount"]));
					num22 = Conversions.ToDecimal(Operators.AddObject(num22, dataRow["mwe_amount"]));
					num39 = Conversions.ToDecimal(Operators.AddObject(num39, dataRow["amount"]));
					num40 = Conversions.ToDecimal(Operators.AddObject(num40, dataRow["mwe_amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "PAO", TextCompare: false))
				{
					num33 = Conversions.ToDecimal(Operators.AddObject(num33, dataRow["amount"]));
					num34 = Conversions.ToDecimal(Operators.AddObject(num34, dataRow["mwe_amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "PL", TextCompare: false))
				{
					num25 = Conversions.ToDecimal(Operators.AddObject(num25, dataRow["amount"]));
					num26 = Conversions.ToDecimal(Operators.AddObject(num26, dataRow["mwe_amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "PLD", TextCompare: false))
				{
					num27 = Conversions.ToDecimal(Operators.AddObject(num27, dataRow["amount"]));
					num28 = Conversions.ToDecimal(Operators.AddObject(num28, dataRow["mwe_amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "TP", TextCompare: false))
				{
					if (Operators.ConditionalCompareObjectLess(dataRow["period_month"], intGlobeWithinCurrentEndPeriodMonth, TextCompare: false))
					{
						num39 = Conversions.ToDecimal(Operators.AddObject(num39, dataRow["amount"]));
						num40 = Conversions.ToDecimal(Operators.AddObject(num40, dataRow["mwe_amount"]));
					}
					num21 = Conversions.ToDecimal(Operators.AddObject(num21, dataRow["amount"]));
					num22 = Conversions.ToDecimal(Operators.AddObject(num22, dataRow["mwe_amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "TPN", TextCompare: false))
				{
					num33 = Conversions.ToDecimal(Operators.AddObject(num33, dataRow["amount"]));
					num34 = Conversions.ToDecimal(Operators.AddObject(num34, dataRow["mwe_amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "B", TextCompare: false))
				{
					num23 = Conversions.ToDecimal(Operators.AddObject(num23, dataRow["amount"]));
					num24 = Conversions.ToDecimal(Operators.AddObject(num24, dataRow["mwe_amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "I", TextCompare: false))
				{
					num29 = Conversions.ToDecimal(Operators.AddObject(num29, dataRow["amount"]));
					num30 = Conversions.ToDecimal(Operators.AddObject(num30, dataRow["mwe_amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "F", TextCompare: false))
				{
					num31 = Conversions.ToDecimal(Operators.AddObject(num31, dataRow["amount"]));
					num32 = Conversions.ToDecimal(Operators.AddObject(num32, dataRow["mwe_amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "SEP", TextCompare: false))
				{
					num37 = Conversions.ToDecimal(Operators.AddObject(num37, dataRow["amount"]));
					num38 = Conversions.ToDecimal(Operators.AddObject(num38, dataRow["mwe_amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "DEC", TextCompare: false))
				{
					if (Operators.ConditionalCompareObjectEqual(dataRow["detail_name"], "Pagibig", TextCompare: false))
					{
						num41 = Conversions.ToDecimal(Operators.AddObject(num41, dataRow["amount"]));
					}
					else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_name"], "Philhealth", TextCompare: false))
					{
						num42 = Conversions.ToDecimal(Operators.AddObject(num42, dataRow["amount"]));
					}
					else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_name"], "SSS", TextCompare: false))
					{
						num43 = Conversions.ToDecimal(Operators.AddObject(num43, dataRow["amount"]));
					}
					else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_name"], "Withholding Tax", TextCompare: false))
					{
						num44 = Conversions.ToDecimal(Operators.AddObject(num44, dataRow["amount"]));
					}
				}
			}
			dataTable = myMonthDSGrid.Tables["RPHiddenBenefit"];
			DataRow[] array3 = dataTable.Select("employee_code = " + Conversions.ToString(intEmployeeCode) + " AND payroll_type = 'HB'");
			foreach (DataRow dataRow in array3)
			{
				if (Operators.ConditionalCompareObjectLessEqual(dataRow["period_month"], intGlobeWithinCurrentEndPeriodMonth, TextCompare: false))
				{
					num61 = Conversions.ToDecimal(Operators.AddObject(num61, dataRow["amount"]));
				}
			}
		}
		dataTable = ((Operators.CompareString(strTableMode, "MONTH", TextCompare: false) != 0) ? myMonthDSGrid.Tables["RPPayrollAnnual"] : myMonthDSGrid.Tables["RPPayroll"]);
		DataRow[] array4 = dataTable.Select("ref_code = " + Conversions.ToString(dblRefCode) + " AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND payroll_type <> 'D'");
		foreach (DataRow dataRow in array4)
		{
			num62 = Conversions.ToInteger(dataRow["period_month"]);
			object left2 = dataRow["payroll_type"];
			if (Operators.ConditionalCompareObjectEqual(left2, "PA", TextCompare: false))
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
			else if (Operators.ConditionalCompareObjectEqual(left2, "PAE", TextCompare: false))
			{
				num17 = Conversions.ToDecimal(Operators.AddObject(num17, dataRow["cola"]));
				num18 = Conversions.ToDecimal(Operators.AddObject(num18, dataRow["mwe_cola"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left2, "PAI", TextCompare: false))
			{
				num = Conversions.ToDecimal(Operators.AddObject(num, dataRow["amount"]));
				num2 = Conversions.ToDecimal(Operators.AddObject(num2, dataRow["mwe_amount"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left2, "PAO", TextCompare: false))
			{
				num15 = Conversions.ToDecimal(Operators.AddObject(num15, dataRow["amount"]));
				num16 = Conversions.ToDecimal(Operators.AddObject(num16, dataRow["mwe_amount"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left2, "PL", TextCompare: false))
			{
				num3 = Conversions.ToDecimal(Operators.AddObject(num3, dataRow["amount"]));
				num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["mwe_amount"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left2, "PLD", TextCompare: false))
			{
				num5 = Conversions.ToDecimal(Operators.AddObject(num5, dataRow["amount"]));
				num6 = Conversions.ToDecimal(Operators.AddObject(num6, dataRow["mwe_amount"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left2, "TP", TextCompare: false))
			{
				num = Conversions.ToDecimal(Operators.AddObject(num, dataRow["amount"]));
				num2 = Conversions.ToDecimal(Operators.AddObject(num2, dataRow["mwe_amount"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left2, "TPN", TextCompare: false))
			{
				num15 = Conversions.ToDecimal(Operators.AddObject(num15, dataRow["amount"]));
				num16 = Conversions.ToDecimal(Operators.AddObject(num16, dataRow["mwe_amount"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left2, "B", TextCompare: false))
			{
				num7 = Conversions.ToDecimal(Operators.AddObject(num7, dataRow["amount"]));
				num8 = Conversions.ToDecimal(Operators.AddObject(num8, dataRow["mwe_amount"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left2, "I", TextCompare: false))
			{
				num11 = Conversions.ToDecimal(Operators.AddObject(num11, dataRow["amount"]));
				num12 = Conversions.ToDecimal(Operators.AddObject(num12, dataRow["mwe_amount"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left2, "F", TextCompare: false))
			{
				num13 = Conversions.ToDecimal(Operators.AddObject(num13, dataRow["amount"]));
				num14 = Conversions.ToDecimal(Operators.AddObject(num14, dataRow["mwe_amount"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left2, "SEP", TextCompare: false))
			{
				num19 = Conversions.ToDecimal(Operators.AddObject(num19, dataRow["amount"]));
				num20 = Conversions.ToDecimal(Operators.AddObject(num20, dataRow["mwe_amount"]));
			}
		}
		decimal num63 = 0m;
		SqlDataReader sqlDataReader;
		if (Operators.CompareString(strComputeMode, "ANNUAL", TextCompare: false) == 0)
		{
			dataTable = myMonthDSGrid.Tables["RPPayrollDeMinimis"];
			sqlCommand.Connection = sqlConnection;
			sqlConnection.Open();
			sqlCommand.CommandText = "SELECT Benefit.code FROM Benefit WHERE [type] = 'D'";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				decimal num64 = default;
				decimal num65 = default;
				do
				{
					DataRow[] array5 = dataTable.Select(Conversions.ToString(Operators.ConcatenateObject("employee_code = " + Conversions.ToString(intEmployeeCode) + " AND benefit_code = ", sqlDataReader.GetValue(0))));
					string text = "";
					DataRow[] array6 = array5;
					foreach (DataRow dataRow in array6)
					{
						if (Operators.CompareString(text, "", TextCompare: false) == 0)
						{
							text = Conversions.ToString(dataRow["pay_period"]);
						}
						num64 = Conversions.ToDecimal(dataRow["max_amount"]);
						object left3 = dataRow["pay_period"];
						if (Operators.ConditionalCompareObjectEqual(left3, "D", TextCompare: false))
						{
							if (Operators.ConditionalCompareObjectGreater(dataRow["amount"], num64, TextCompare: false))
							{
								num63 = Conversions.ToDecimal(Operators.AddObject(num63, Operators.SubtractObject(dataRow["amount"], num64)));
								num9 = decimal.Add(num9, num64);
								num7 = Conversions.ToDecimal(Operators.AddObject(num7, Operators.SubtractObject(dataRow["amount"], num64)));
							}
							else
							{
								num9 = Conversions.ToDecimal(Operators.AddObject(num9, dataRow["amount"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left3, "M", TextCompare: false))
						{
							num65 = Conversions.ToDecimal(Operators.AddObject(num65, dataRow["amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left3, "Y", TextCompare: false))
						{
							if (Operators.CompareString(strComputeMode, "ANNUAL", TextCompare: false) == 0)
							{
								num65 = Conversions.ToDecimal(Operators.AddObject(num65, dataRow["amount"]));
							}
							else
							{
								num9 = Conversions.ToDecimal(Operators.AddObject(num9, dataRow["amount"]));
							}
						}
						num10 = Conversions.ToDecimal(Operators.AddObject(num10, dataRow["mwe_amount"]));
					}
					switch (text)
					{
					case "M":
						if (decimal.Compare(num65, decimal.Multiply(num64, 12m)) > 0)
						{
							num63 = decimal.Subtract(decimal.Add(num63, num65), decimal.Multiply(num64, 12m));
							num9 = decimal.Add(num9, decimal.Multiply(num64, 12m));
							num7 = decimal.Add(num7, decimal.Subtract(num65, decimal.Multiply(num64, 12m)));
						}
						else
						{
							num9 = decimal.Add(num9, num65);
						}
						break;
					case "Y":
						if (Operators.CompareString(strComputeMode, "ANNUAL", TextCompare: false) == 0)
						{
							if (decimal.Compare(num65, num64) > 0)
							{
								num63 = decimal.Subtract(decimal.Add(num63, num65), num64);
								num9 = decimal.Add(num9, num64);
								num7 = decimal.Add(num7, decimal.Subtract(num65, num64));
							}
							else
							{
								num9 = decimal.Add(num9, num65);
							}
						}
						break;
					}
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			num9 = decimal.Add(decimal.Add(num9, num27), num28);
		}
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT compute_pagibig, compute_philhealth, compute_SSS, compute_tax, employer_pay FROM Payroll WHERE ref_code = " + Conversions.ToString(dblRefCode) + " AND employee_code = " + Conversions.ToString(intEmployeeCode);
		sqlDataReader = sqlCommand.ExecuteReader();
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
			object value3 = sqlDataReader.GetValue(2);
			if (Operators.ConditionalCompareObjectEqual(value3, "Y", TextCompare: false))
			{
				flag3 = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(value3, "N", TextCompare: false))
			{
				flag3 = false;
			}
			object value4 = sqlDataReader.GetValue(3);
			if (Operators.ConditionalCompareObjectEqual(value4, "Y", TextCompare: false))
			{
				flag4 = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(value4, "N", TextCompare: false))
			{
				flag4 = false;
			}
			object value5 = sqlDataReader.GetValue(4);
			if (Operators.ConditionalCompareObjectEqual(value5, "Y", TextCompare: false))
			{
				flag5 = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(value5, "N", TextCompare: false))
			{
				flag5 = false;
			}
		}
		sqlDataReader.Close();
		if (flag5)
		{
			sqlCommand.CommandText = "SELECT TOP 1 type, eemr, salary FROM Employee_Salary_Rate WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [date] <= '" + Conversions.ToString(datEndCoverage) + "' ORDER BY [date] DESC";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				object value6 = sqlDataReader.GetValue(0);
				if (Operators.ConditionalCompareObjectEqual(value6, "M", TextCompare: false))
				{
					num49 = Conversions.ToDecimal(sqlDataReader.GetValue(2));
				}
				else if (Operators.ConditionalCompareObjectEqual(value6, "D", TextCompare: false))
				{
					num49 = Conversions.ToDecimal(Operators.DivideObject(Operators.MultiplyObject(sqlDataReader.GetValue(2), sqlDataReader.GetValue(1)), 12));
				}
			}
			sqlDataReader.Close();
		}
		modFunctions.GetEmployeeManualBase(intEmployeeCode, datEndCoverage, ref strManualBase, ref decManualBaseAmount);
		if (flag2 | flag5)
		{
			if (Operators.CompareString(strManualBase, "N", TextCompare: false) == 0)
			{
				if (flag2)
				{
					sqlCommand.CommandText = "SELECT Table_Philhealth.[date], bracket, from_range, to_range, employer, employee, type FROM Table_Philhealth INNER JOIN Table_Philhealth_Detail ON Table_Philhealth.code = Table_Philhealth_Detail.ref_code WHERE (from_range <= " + Conversions.ToString(decimal.Add(num, num2)) + " AND to_range >= " + Conversions.ToString(decimal.Add(num, num2)) + ") AND Table_Philhealth.[date] <='" + Conversions.ToString(datEndCoverage) + "' ORDER BY Table_Philhealth.[date] DESC";
				}
				else
				{
					sqlCommand.CommandText = "SELECT Table_Philhealth.[date], bracket, from_range, to_range, employer, employee, type FROM Table_Philhealth INNER JOIN Table_Philhealth_Detail ON Table_Philhealth.code = Table_Philhealth_Detail.ref_code WHERE (from_range <= " + Conversions.ToString(num49) + " AND to_range >= " + Conversions.ToString(num49) + ") AND Table_Philhealth.[date] <='" + Conversions.ToString(datEndCoverage) + "' ORDER BY Table_Philhealth.[date] DESC";
				}
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					if (!sqlDataReader.IsDBNull(0))
					{
						Conversions.ToInteger(sqlDataReader.GetValue(1));
						if (Operators.CompareString(sqlDataReader.GetString(6).Trim(), "C", TextCompare: false) == 0)
						{
							num54 = ((!flag2) ? Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num49) * (sqlDataReader.GetSqlMoney(5).ToDouble() / 100.0), "#.00")) : Conversions.ToDecimal(Strings.Format(Convert.ToDouble(decimal.Add(num, num2)) * (sqlDataReader.GetSqlMoney(5).ToDouble() / 100.0), "#.00")));
							if (decimal.Compare(num54, Conversion.Int(num54)) == 0)
							{
								num53 = Conversions.ToDecimal(Strings.Format(decimal.Divide(num54, 2m), "#.00"));
								num52 = Conversions.ToDecimal(Strings.Format(decimal.Divide(num54, 2m), "#.00"));
							}
							else
							{
								num55 = 0m;
								num55 = Conversions.ToDecimal(Strings.Format(decimal.Divide(num54, 2m), "#.00"));
								if (decimal.Compare(decimal.Add(num55, num55), num54) > 0)
								{
									num53 = decimal.Subtract(num54, num55);
									num52 = num55;
								}
								else
								{
									num53 = Conversions.ToDecimal(Strings.Format(decimal.Divide(num54, 2m), "#.00"));
									num52 = Conversions.ToDecimal(Strings.Format(decimal.Divide(num54, 2m), "#.00"));
								}
							}
						}
						else if (Operators.CompareString(sqlDataReader.GetString(6).Trim(), "I", TextCompare: false) == 0)
						{
							if (flag2)
							{
								num53 = Conversions.ToDecimal(Strings.Format(Convert.ToDouble(decimal.Add(num, num2)) * (sqlDataReader.GetSqlMoney(5).ToDouble() / 100.0), "#.00"));
								num52 = Conversions.ToDecimal(Strings.Format(Convert.ToDouble(decimal.Add(num, num2)) * (sqlDataReader.GetSqlMoney(4).ToDouble() / 100.0), "#.00"));
							}
							else
							{
								num53 = Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num49) * (sqlDataReader.GetSqlMoney(5).ToDouble() / 100.0), "#.00"));
								num52 = Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num49) * (sqlDataReader.GetSqlMoney(4).ToDouble() / 100.0), "#.00"));
							}
						}
						else
						{
							num53 = Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(5).ToDouble(), "#.00"));
							num52 = Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(4).ToDouble(), "#.00"));
						}
					}
					else
					{
						num53 = 0m;
						num52 = 0m;
					}
				}
				else
				{
					num53 = 0m;
					num52 = 0m;
				}
				sqlDataReader.Close();
			}
			else
			{
				if (flag2)
				{
					sqlCommand.CommandText = "SELECT Table_Philhealth.[date], bracket, from_range, to_range, employer, employee, type FROM Table_Philhealth INNER JOIN Table_Philhealth_Detail ON Table_Philhealth.code = Table_Philhealth_Detail.ref_code WHERE (from_range <= " + Conversions.ToString(decManualBaseAmount) + " AND to_range >= " + Conversions.ToString(decManualBaseAmount) + ") AND Table_Philhealth.[date] <='" + Conversions.ToString(datEndCoverage) + "' ORDER BY Table_Philhealth.[date] DESC";
				}
				else
				{
					sqlCommand.CommandText = "SELECT Table_Philhealth.[date], bracket, from_range, to_range, employer, employee, type FROM Table_Philhealth INNER JOIN Table_Philhealth_Detail ON Table_Philhealth.code = Table_Philhealth_Detail.ref_code WHERE (from_range <= " + Conversions.ToString(num49) + " AND to_range >= " + Conversions.ToString(num49) + ") AND Table_Philhealth.[date] <='" + Conversions.ToString(datEndCoverage) + "' ORDER BY Table_Philhealth.[date] DESC";
				}
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					if (!sqlDataReader.IsDBNull(0))
					{
						Conversions.ToInteger(sqlDataReader.GetValue(1));
						if (Operators.CompareString(sqlDataReader.GetString(6).Trim(), "C", TextCompare: false) == 0)
						{
							num54 = ((!flag2) ? Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num49) * (sqlDataReader.GetSqlMoney(5).ToDouble() / 100.0), "#.00")) : Conversions.ToDecimal(Strings.Format(Convert.ToDouble(decManualBaseAmount) * (sqlDataReader.GetSqlMoney(5).ToDouble() / 100.0), "#.00")));
							if (decimal.Compare(num54, Conversion.Int(num54)) == 0)
							{
								num53 = Conversions.ToDecimal(Strings.Format(decimal.Divide(num54, 2m), "#.00"));
								num52 = Conversions.ToDecimal(Strings.Format(decimal.Divide(num54, 2m), "#.00"));
							}
							else
							{
								num55 = 0m;
								num55 = Conversions.ToDecimal(Strings.Format(decimal.Divide(num54, 2m), "#.00"));
								if (decimal.Compare(decimal.Add(num55, num55), num54) > 0)
								{
									num53 = decimal.Subtract(num54, num55);
									num52 = num55;
								}
								else
								{
									num53 = Conversions.ToDecimal(Strings.Format(decimal.Divide(num54, 2m), "#.00"));
									num52 = Conversions.ToDecimal(Strings.Format(decimal.Divide(num54, 2m), "#.00"));
								}
							}
						}
						else if (Operators.CompareString(sqlDataReader.GetString(6).Trim(), "I", TextCompare: false) == 0)
						{
							if (flag2)
							{
								num53 = Conversions.ToDecimal(Strings.Format(Convert.ToDouble(decManualBaseAmount) * (sqlDataReader.GetSqlMoney(5).ToDouble() / 100.0), "#.00"));
								num52 = Conversions.ToDecimal(Strings.Format(Convert.ToDouble(decManualBaseAmount) * (sqlDataReader.GetSqlMoney(4).ToDouble() / 100.0), "#.00"));
							}
							else
							{
								num53 = Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num49) * (sqlDataReader.GetSqlMoney(5).ToDouble() / 100.0), "#.00"));
								num52 = Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num49) * (sqlDataReader.GetSqlMoney(4).ToDouble() / 100.0), "#.00"));
							}
						}
						else
						{
							num53 = Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(5).ToDouble(), "#.00"));
							num52 = Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(4).ToDouble(), "#.00"));
						}
					}
					else
					{
						num53 = 0m;
						num52 = 0m;
					}
				}
				else
				{
					num53 = 0m;
					num52 = 0m;
				}
				sqlDataReader.Close();
			}
		}
		if (flag | flag5)
		{
			decimal num66 = 0m;
			decimal num67 = 0m;
			sqlCommand.CommandText = "SELECT TOP 1 max_share_ee, max_share FROM Table_Pagibig WHERE [date] <='" + Conversions.ToString(datEndCoverage) + "' ORDER BY [date] DESC";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				num66 = Conversions.ToDecimal(sqlDataReader.GetValue(0));
				num67 = Conversions.ToDecimal(sqlDataReader.GetValue(1));
			}
			sqlDataReader.Close();
			sqlCommand.CommandText = "SELECT Table_Pagibig.[date], bracket, from_range, to_range, employer, employee FROM Table_Pagibig INNER JOIN Table_Pagibig_Detail ON Table_Pagibig.code = Table_Pagibig_Detail.ref_code WHERE (from_range <= " + Conversions.ToString(decimal.Add(num, num2)) + " AND to_range >= " + Conversions.ToString(decimal.Add(num, num2)) + ") AND Table_Pagibig.[date] <='" + Conversions.ToString(datEndCoverage) + "' ORDER BY Table_Pagibig.[date] DESC";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				if (!sqlDataReader.IsDBNull(0))
				{
					Conversions.ToInteger(sqlDataReader.GetValue(1));
					num50 = ((!flag) ? Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num49) * (sqlDataReader.GetSqlMoney(5).ToDouble() / 100.0), "#.00")) : Conversions.ToDecimal(Strings.Format(Convert.ToDouble(decimal.Add(num, num2)) * (sqlDataReader.GetSqlMoney(5).ToDouble() / 100.0), "#.00")));
					if (decimal.Compare(num50, num66) > 0)
					{
						num50 = num66;
					}
					num51 = ((!flag) ? Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num49) * (sqlDataReader.GetSqlMoney(4).ToDouble() / 100.0), "#.00")) : Conversions.ToDecimal(Strings.Format(Convert.ToDouble(decimal.Add(num, num2)) * (sqlDataReader.GetSqlMoney(4).ToDouble() / 100.0), "#.00")));
					if (decimal.Compare(num51, num67) > 0)
					{
						num51 = num67;
					}
				}
				else
				{
					num50 = 0m;
					num51 = 0m;
				}
			}
			else
			{
				num50 = 0m;
				num51 = 0m;
			}
			sqlDataReader.Close();
			num50 = Conversions.ToDecimal(Strings.Format(num50, "#,###.00"));
			num51 = Conversions.ToDecimal(Strings.Format(num51, "#,###.00"));
		}
		if (flag3 | flag5)
		{
			if (Operators.CompareString(strManualBase, "N", TextCompare: false) == 0)
			{
				sqlCommand.CommandText = "SELECT code, [date], basic_salary, overtime_salary, cola, deminimis_benefit, other_compensation FROM Table_SSS WHERE [date] <='" + Conversions.ToString(datEndCoverage) + "' ORDER BY [date] DESC";
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					num58 = Conversions.ToInteger(sqlDataReader.GetValue(0));
					object value7 = sqlDataReader.GetValue(2);
					if (Operators.ConditionalCompareObjectEqual(value7, "Y", TextCompare: false))
					{
						flag6 = true;
					}
					else if (Operators.ConditionalCompareObjectEqual(value7, "N", TextCompare: false))
					{
						flag6 = false;
					}
					object value8 = sqlDataReader.GetValue(3);
					if (Operators.ConditionalCompareObjectEqual(value8, "Y", TextCompare: false))
					{
						flag7 = true;
					}
					else if (Operators.ConditionalCompareObjectEqual(value8, "N", TextCompare: false))
					{
						flag7 = false;
					}
					object value9 = sqlDataReader.GetValue(4);
					if (Operators.ConditionalCompareObjectEqual(value9, "Y", TextCompare: false))
					{
						flag8 = true;
					}
					else if (Operators.ConditionalCompareObjectEqual(value9, "N", TextCompare: false))
					{
						flag8 = false;
					}
					object value10 = sqlDataReader.GetValue(5);
					if (Operators.ConditionalCompareObjectEqual(value10, "Y", TextCompare: false))
					{
						flag9 = true;
					}
					else if (Operators.ConditionalCompareObjectEqual(value10, "N", TextCompare: false))
					{
						flag9 = false;
					}
					object value11 = sqlDataReader.GetValue(6);
					if (Operators.ConditionalCompareObjectEqual(value11, "Y", TextCompare: false))
					{
						flag10 = true;
					}
					else if (Operators.ConditionalCompareObjectEqual(value11, "N", TextCompare: false))
					{
						flag10 = false;
					}
				}
				sqlDataReader.Close();
				num57 = 0m;
				if (flag6)
				{
					num57 = decimal.Add(decimal.Add(num57, num), num2);
				}
				if (flag7)
				{
					num57 = decimal.Add(decimal.Add(num57, num15), num16);
				}
				if (flag8)
				{
					num57 = decimal.Add(decimal.Add(num57, num17), num18);
				}
				if (flag9)
				{
					num57 = decimal.Add(decimal.Add(num57, num9), num10);
				}
				if (flag10)
				{
					num57 = decimal.Add(decimal.Add(decimal.Add(decimal.Add(num57, num13), num14), num3), num4);
				}
				num57 = Conversions.ToDecimal(Strings.Format(num57, "#,###.00"));
				if (flag3)
				{
					sqlCommand.CommandText = "SELECT bracket, from_range, to_range, employer, employee, ec, mf_employer, mf_employee FROM Table_SSS_Detail WHERE (from_range <= " + Conversions.ToString(num57) + " AND to_range >= " + Conversions.ToString(num57) + ") AND ref_code = " + Conversions.ToString(num58);
				}
				else
				{
					sqlCommand.CommandText = "SELECT bracket, from_range, to_range, employer, employee, ec, mf_employer, mf_employee FROM Table_SSS_Detail WHERE (from_range <= " + Conversions.ToString(num49) + " AND to_range >= " + Conversions.ToString(num49) + ") AND ref_code = " + Conversions.ToString(num58);
				}
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					num56 = Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(4).ToDouble() + sqlDataReader.GetSqlMoney(7).ToDouble(), "#.00"));
					d = Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(3).ToDouble() + sqlDataReader.GetSqlMoney(6).ToDouble(), "#.00"));
					d2 = Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(5).ToDouble(), "#.00"));
				}
				else
				{
					num56 = 0m;
					d = 0m;
					d2 = 0m;
				}
				sqlDataReader.Close();
			}
			else
			{
				sqlCommand.CommandText = "SELECT code, [date], basic_salary, overtime_salary, cola, deminimis_benefit, other_compensation FROM Table_SSS WHERE [date] <='" + Conversions.ToString(datEndCoverage) + "' ORDER BY [date] DESC";
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					num58 = Conversions.ToInteger(sqlDataReader.GetValue(0));
				}
				sqlDataReader.Close();
				num57 = decimal.Add(0m, decManualBaseAmount);
				num57 = Conversions.ToDecimal(Strings.Format(num57, "#,###.00"));
				if (flag3)
				{
					sqlCommand.CommandText = "SELECT bracket, from_range, to_range, employer, employee, ec, mf_employer, mf_employee FROM Table_SSS_Detail WHERE (from_range <= " + Conversions.ToString(num57) + " AND to_range >= " + Conversions.ToString(num57) + ") AND ref_code = " + Conversions.ToString(num58);
				}
				else
				{
					sqlCommand.CommandText = "SELECT bracket, from_range, to_range, employer, employee, ec, mf_employer, mf_employee FROM Table_SSS_Detail WHERE (from_range <= " + Conversions.ToString(num49) + " AND to_range >= " + Conversions.ToString(num49) + ") AND ref_code = " + Conversions.ToString(num58);
				}
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					num56 = Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(4).ToDouble() + sqlDataReader.GetSqlMoney(7).ToDouble(), "#.00"));
					d = Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(3).ToDouble() + sqlDataReader.GetSqlMoney(6).ToDouble(), "#.00"));
					d2 = Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(5).ToDouble(), "#.00"));
				}
				else
				{
					num56 = 0m;
					d = 0m;
					d2 = 0m;
				}
				sqlDataReader.Close();
			}
		}
		if (optIncludeAdjustment.Checked)
		{
			dataTable = ((Operators.CompareString(strTableMode, "MONTH", TextCompare: false) != 0) ? myMonthDSGrid.Tables["RPPayrollAnnual"] : myMonthDSGrid.Tables["RPPayroll"]);
			decimal num68 = 0m;
			sqlCommand.CommandText = "SELECT -SUM(amount) FROM Payroll_Adjustment INNER JOIN Adjustment ON Payroll_Adjustment.adjustment_code = Adjustment.code WHERE ref_code = " + Conversions.ToString(dblRefCode) + " AND Adjustment.type = 'C' AND date_day BETWEEN '" + Strings.Format(datBeginCoverage, "MM/dd/yyyy") + "' AND '" + Strings.Format(datEndCoverage, "MM/dd/yyyy") + "'";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				num68 = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)))) ? Conversions.ToDecimal(Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)), "#,##0.00")) : 0m);
			}
			else
			{
				num68 = 0m;
			}
			sqlDataReader.Close();
			if (decimal.Compare(num68, 0m) != 0)
			{
				array[0] = intEmployeeCode;
				array[1] = dblRefCode;
				array[2] = num62;
				array[3] = "A";
				array[4] = 0;
				array[5] = "";
				array[6] = 0;
				array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
				array[8] = 9;
				array[9] = 0;
				array[10] = 0;
				DataRow dataRow = dataTable.Rows.Find(array);
				if (dataRow != null)
				{
					modMessages.ItemInError();
					return;
				}
				dataRow = dataTable.NewRow();
				dataRow["employee_code"] = intEmployeeCode;
				dataRow["ref_code"] = dblRefCode;
				dataRow["period_month"] = num62;
				dataRow["payroll_type"] = "A";
				dataRow["salary_rate"] = 0;
				dataRow["salary_rate_type"] = "";
				dataRow["day_type_code"] = 0;
				dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
				dataRow["detail_code"] = 9;
				dataRow["detail_name"] = "Return Advance Contribution";
				dataRow["hour_absent"] = 0;
				dataRow["hour_attendance"] = 0;
				dataRow["remark"] = "";
				dataRow["amount"] = num68;
				dataRow["mwe_amount"] = 0;
				dataRow["cola"] = 0;
				dataRow["mwe_cola"] = 0;
				dataRow["trip_code"] = 0;
				dataRow["trip_name"] = "";
				dataRow["trip_type_code"] = 0;
				dataRow["trip_type_name"] = "";
				dataTable.Rows.Add(dataRow);
			}
		}
		if (Operators.CompareString(strComputeMode, "ANNUAL", TextCompare: false) == 0)
		{
			num21 = decimal.Add(num21, num);
			num33 = decimal.Add(num33, num15);
			num31 = decimal.Add(num31, num13);
			num41 = decimal.Add(num41, num50);
			num42 = decimal.Add(num42, num53);
			num43 = decimal.Add(num43, num56);
			decimal d3 = 0m;
			decimal d4 = 0m;
			decimal d5 = 0m;
			decimal d6 = 0m;
			decimal num69 = 0m;
			sqlCommand.CommandText = "SELECT SUM(nt_basic_salary) AS nt_basic_salary, SUM(nt_holiday) AS nt_holiday, SUM(nt_ot) AS nt_ot, SUM(nt_nd) AS nt_nd, SUM(nt_hazard) AS nt_hazard, SUM(nt_13th_month) AS nt_13th_month, SUM(nt_de_minimis) AS nt_de_minimis, SUM(nt_contribution) AS nt_contribution, SUM(nt_other_compensation) AS nt_other_compensation, SUM(t_13th_month) AS t_13th_month, SUM(t_basic_salary) AS t_basic_salary, SUM(t_other_compensation) AS t_other_compensation, SUM(tax_withheld) AS tax_withheld FROM Previous_Employment WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + " AND period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear) + " AND period_month <= " + Conversions.ToString(intGlobeWithinCurrentEndPeriodMonth) + " GROUP BY employee_code";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				Conversions.ToDecimal(sqlDataReader.GetValue(0));
				Conversions.ToDecimal(sqlDataReader.GetValue(1));
				Conversions.ToDecimal(sqlDataReader.GetValue(2));
				Conversions.ToDecimal(sqlDataReader.GetValue(3));
				Conversions.ToDecimal(sqlDataReader.GetValue(4));
				d3 = Conversions.ToDecimal(sqlDataReader.GetValue(5));
				Conversions.ToDecimal(sqlDataReader.GetValue(6));
				Conversions.ToDecimal(sqlDataReader.GetValue(7));
				Conversions.ToDecimal(sqlDataReader.GetValue(8));
				d4 = Conversions.ToDecimal(sqlDataReader.GetValue(9));
				d5 = Conversions.ToDecimal(sqlDataReader.GetValue(10));
				d6 = Conversions.ToDecimal(sqlDataReader.GetValue(11));
				num69 = Conversions.ToDecimal(sqlDataReader.GetValue(12));
			}
			sqlDataReader.Close();
			decimal d7 = 0m;
			decimal d8 = 0m;
			decimal d9 = 0m;
			decimal d10 = 0m;
			decimal d11 = 0m;
			decimal d12 = 0m;
			decimal d13 = 0m;
			sqlCommand.CommandText = "SELECT SUM(nt_basic_salary) AS nt_basic_salary, SUM(nt_holiday) AS nt_holiday, SUM(nt_ot) AS nt_ot, SUM(nt_nd) AS nt_nd, SUM(nt_hazard) AS nt_hazard, SUM(nt_other_benefit) AS nt_other_benefit, SUM(nt_de_minimis) AS nt_de_minimis, SUM(nt_contribution) AS nt_contribution, SUM(nt_other_compensation) AS nt_other_compensation, SUM(t_other_benefit) AS t_other_benefit, SUM(t_basic_salary) AS t_basic_salary, SUM(t_other_compensation) AS t_other_compensation, SUM(tax_withheld) AS tax_withheld FROM Current_Employment WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + " AND period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear) + " AND period_month <= " + Conversions.ToString(intGlobeWithinCurrentEndPeriodMonth) + " GROUP BY employee_code";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				d7 = Conversions.ToDecimal(sqlDataReader.GetValue(0));
				Conversions.ToDecimal(sqlDataReader.GetValue(1));
				Conversions.ToDecimal(sqlDataReader.GetValue(2));
				Conversions.ToDecimal(sqlDataReader.GetValue(3));
				Conversions.ToDecimal(sqlDataReader.GetValue(4));
				d8 = Conversions.ToDecimal(sqlDataReader.GetValue(5));
				Conversions.ToDecimal(sqlDataReader.GetValue(6));
				d9 = Conversions.ToDecimal(sqlDataReader.GetValue(7));
				Conversions.ToDecimal(sqlDataReader.GetValue(8));
				d10 = Conversions.ToDecimal(sqlDataReader.GetValue(9));
				d11 = Conversions.ToDecimal(sqlDataReader.GetValue(10));
				d12 = Conversions.ToDecimal(sqlDataReader.GetValue(11));
				d13 = Conversions.ToDecimal(sqlDataReader.GetValue(12));
			}
			sqlDataReader.Close();
			bool flag11 = false;
			decimal num70 = CheckEmploymentDayCalendarYear(intEmployeeCode, datBeginCoverage, datEndCoverage);
			if (decimal.Compare(num70, 365m) > 0)
			{
				num70 = 365m;
			}
			intGlobeAnnualEmployeeEmploymentCalendarYearDays = Convert.ToInt32(decimal.Add(new decimal(intGlobeAnnualEmployeeEmploymentCalendarYearDays), num70));
			if (intGlobeAnnualEmployeeEmploymentCalendarYearDays >= 30)
			{
				flag11 = true;
			}
			if (flag11)
			{
				num45 = Conversions.ToDecimal(Strings.Format(decimal.Divide(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num, num2), num39), num40), d7), d11), ComputeLeaveWithPayBasic(intEmployeeCode, datBeginCoverage, datEndCoverage)), 12m), "#,##0.00"));
				if (decimal.Compare(num45, decGlobePrintedFor13thMonth) > 0)
				{
					num46 = decimal.Subtract(num45, decGlobePrintedFor13thMonth);
					decGlobePrintedFor13thMonth = decimal.Add(decGlobePrintedFor13thMonth, decimal.Subtract(num45, decGlobePrintedFor13thMonth));
				}
			}
			bool flag12 = false;
			decimal num71 = 0m;
			decimal num72 = 0m;
			decimal num73 = 0m;
			decimal num74 = 0m;
			num70 = CheckEmploymentDayEndCalendarYear(intEmployeeCode, datBeginCoverage, datEndCoverage);
			intGlobeAnnualEmployeeEmploymentEndCalendarYearDays = Convert.ToInt32(decimal.Add(new decimal(intGlobeAnnualEmployeeEmploymentEndCalendarYearDays), num70));
			if (intGlobeAnnualEmployeeEmploymentEndCalendarYearDays >= 365)
			{
				flag12 = true;
			}
			if (flag12)
			{
				num71 = GetLeaveWithPay(intEmployeeCode, datBeginCoverage, datEndCoverage);
				num72 = modFunctions.GetCurrentSIL(datEndCoverage, ref strProRata, intEmployeeCode);
				num74 = modFunctions.GetCurrentSalaryRate(intEmployeeCode, datEndCoverage);
				if (decimal.Compare(num71, 0m) == 0)
				{
					num47 = ((Operators.CompareString(strProRata, "Y", TextCompare: false) != 0) ? Conversions.ToDecimal(Strings.Format(decimal.Multiply(num74, num72), "#,##0.00")) : Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num74) * ((double)intGlobeAnnualEmployeeEmploymentCalendarYearDays / 365.0 * Convert.ToDouble(num72)), "#,##0.00")));
				}
				else
				{
					num71 = decimal.Divide(num71, 8m);
					if (decimal.Compare(num71, num72) < 0)
					{
						num73 = decimal.Subtract(num72, num71);
						num47 = ((Operators.CompareString(strProRata, "Y", TextCompare: false) != 0) ? Conversions.ToDecimal(Strings.Format(decimal.Multiply(num74, num73), "#,##0.00")) : Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num74) * ((double)intGlobeAnnualEmployeeEmploymentCalendarYearDays / 365.0 * Convert.ToDouble(num73)), "#,##0.00")));
					}
					else
					{
						num47 = 0m;
					}
				}
				if (decimal.Compare(num47, decGlobePrintedForSIL) > 0)
				{
					num48 = decimal.Subtract(num47, decGlobePrintedForSIL);
					decGlobePrintedForSIL = decimal.Add(decGlobePrintedForSIL, decimal.Subtract(num47, decGlobePrintedForSIL));
				}
				else
				{
					num48 = 0m;
				}
			}
			else
			{
				num48 = 0m;
			}
			num23 = decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num23, num7), num17), num18), num35), num36), num45), num48), decimal.Subtract(decimal.Subtract(decimal.Add(num25, num26), num27), num28)), decimal.Subtract(decimal.Subtract(decimal.Add(num3, num4), num5), num6));
			num23 = decimal.Add(num23, num63);
			decimal num75 = 0m;
			sqlCommand.CommandText = "SELECT max_other_benefit, max_health_insurance FROM Table_Annual_Tax WHERE Table_Annual_Tax.[date] <='" + Conversions.ToString(datEndCoverage) + "' ORDER BY Table_Annual_Tax.[date] DESC";
			sqlDataReader = sqlCommand.ExecuteReader();
			num75 = ((!sqlDataReader.Read()) ? 0m : Conversions.ToDecimal(sqlDataReader.GetValue(0)));
			sqlDataReader.Close();
			num23 = decimal.Add(num23, d3);
			num23 = decimal.Add(num23, d8);
			num23 = decimal.Add(num23, num61);
			if (decimal.Compare(num23, num75) > 0)
			{
				num31 = decimal.Add(num31, decimal.Subtract(num23, num75));
				num23 = num75;
			}
			num59 = decimal.Subtract(decimal.Subtract(decimal.Subtract(decimal.Add(decimal.Add(decimal.Add(num21, num33), num31), num35), num41), num42), num43);
			num59 = decimal.Add(decimal.Add(decimal.Add(num59, d4), d5), d6);
			num59 = decimal.Add(decimal.Add(decimal.Add(num59, d10), d11), d12);
			num59 = decimal.Subtract(decimal.Subtract(num59, num29), num30);
			num59 = decimal.Subtract(num59, d9);
			string text2 = "";
			int num76 = 0;
			decimal num77 = 0m;
			sqlCommand.CommandText = "SELECT TOP 1 Tax_Status.personal_exemption, no_children FROM Tax_Status INNER JOIN Employee_Tax_Status ON Tax_Status.code = Employee_Tax_Status.tax_status_code AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [date] <= '" + Conversions.ToString(datEndCoverage) + "' ORDER BY Employee_Tax_Status.[date] DESC";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				text2 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0)));
				num76 = Conversions.ToInteger(sqlDataReader.GetValue(1));
			}
			else
			{
				text2 = "";
				num76 = 0;
			}
			sqlDataReader.Close();
			sqlCommand.CommandText = "SELECT TOP 1 * FROM Table_Annual_Tax WHERE [date] <= '" + Conversions.ToString(datEndCoverage) + "' ORDER BY [date] DESC";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				switch (text2)
				{
				case "Single":
					num77 = Conversions.ToDecimal(sqlDataReader.GetValue(2));
					break;
				case "Married":
					num77 = Conversions.ToDecimal(sqlDataReader.GetValue(3));
					break;
				case "None":
					num77 = 0m;
					break;
				}
				num77 = Conversions.ToDecimal(Operators.AddObject(num77, Operators.MultiplyObject(num76, sqlDataReader.GetValue(4))));
			}
			else
			{
				num77 = 0m;
			}
			sqlDataReader.Close();
			num59 = decimal.Subtract(num59, num77);
			if (Operators.CompareString(modVariable.strShareCompanyConnectionName, "OceanCoast", TextCompare: false) == 0 && !flag4)
			{
				num60 = 0m;
			}
			else
			{
				sqlCommand.CommandText = "SELECT from_range, tax_due, percent_over FROM Table_Annual_Tax INNER JOIN Table_Annual_Tax_Detail ON Table_Annual_Tax.code = Table_Annual_Tax_Detail.ref_code WHERE (from_range <= " + Conversions.ToString(num59) + " AND to_range >= " + Conversions.ToString(num59) + ") AND Table_Annual_Tax.[date] <='" + Conversions.ToString(datEndCoverage) + "' ORDER BY Table_Annual_Tax.[date] DESC";
				sqlDataReader = sqlCommand.ExecuteReader();
				num60 = ((!sqlDataReader.Read()) ? 0m : Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(1).ToDouble() + (Convert.ToDouble(num59) - (sqlDataReader.GetSqlMoney(0).ToDouble() - 0.01)) * (sqlDataReader.GetSqlMoney(2).ToDouble() / 100.0), "#.00")));
				sqlDataReader.Close();
			}
			string text3 = "";
			text3 = Strings.Format(num60, "0.00");
			if (Conversions.ToDouble(Strings.Right(text3, 2)) >= 50.0)
			{
				num60 = decimal.Add(decimal.Truncate(num60), 1m);
			}
			else
			{
				num60 = ((decimal.Compare(decimal.Truncate(new decimal(Conversions.ToDouble(text3))), decimal.Truncate(num60)) <= 0) ? decimal.Truncate(num60) : decimal.Add(decimal.Truncate(num60), 1m));
			}
			num60 = decimal.Subtract(num60, num44);
			num60 = decimal.Subtract(num60, decimal.Subtract(decimal.Add(num69, d13), decGlobeClaimTaxWithheld));
			decGlobeClaimTaxWithheld = decimal.Add(decimal.Add(decGlobeClaimTaxWithheld, num69), d13);
		}
		else if (flag4)
		{
			num59 = decimal.Subtract(decimal.Subtract(decimal.Subtract(decimal.Add(decimal.Add(decimal.Add(num, num15), num13), num17), num50), num53), num56);
			num59 = decimal.Subtract(decimal.Subtract(num59, num11), num12);
			sqlCommand.CommandText = "SELECT from_range, tax_due, percent_over FROM Table_Withholding_Tax INNER JOIN Table_Withholding_Tax_Detail ON Table_Withholding_Tax.code = Table_Withholding_Tax_Detail.ref_code WHERE (from_range <= " + Conversions.ToString(num59) + " AND to_range >= " + Conversions.ToString(num59) + ") AND Table_Withholding_Tax.[date] <='" + Conversions.ToString(datEndCoverage) + "' ORDER BY Table_Withholding_Tax.[date] DESC";
			sqlDataReader = sqlCommand.ExecuteReader();
			num60 = ((!sqlDataReader.Read()) ? 0m : Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(1).ToDouble() + (Convert.ToDouble(num59) - (sqlDataReader.GetSqlMoney(0).ToDouble() - 0.01)) * (sqlDataReader.GetSqlMoney(2).ToDouble() / 100.0), "#.00")));
			sqlDataReader.Close();
		}
		else
		{
			num60 = 0m;
		}
		sqlConnection.Close();
		dataTable = ((Operators.CompareString(strTableMode, "MONTH", TextCompare: false) != 0) ? myMonthDSGrid.Tables["RPPayrollAnnual"] : myMonthDSGrid.Tables["RPPayroll"]);
		if (decimal.Compare(num46, 0m) > 0 && Operators.CompareString(strComputeMode, "ANNUAL", TextCompare: false) == 0)
		{
			array[0] = intEmployeeCode;
			array[1] = dblRefCode;
			array[2] = num62;
			array[3] = "13";
			array[4] = 0;
			array[5] = "";
			array[6] = 0;
			array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
			array[8] = 1;
			array[9] = 0;
			array[10] = 0;
			DataRow dataRow = dataTable.Rows.Find(array);
			if (dataRow != null)
			{
				modMessages.ItemInError();
				return;
			}
			dataRow = dataTable.NewRow();
			dataRow["employee_code"] = intEmployeeCode;
			dataRow["ref_code"] = dblRefCode;
			dataRow["period_month"] = num62;
			dataRow["payroll_type"] = "13";
			dataRow["salary_rate"] = 0;
			dataRow["salary_rate_type"] = "";
			dataRow["day_type_code"] = 0;
			dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
			dataRow["detail_code"] = 1;
			dataRow["detail_name"] = "13th Month Pay";
			dataRow["hour_absent"] = 0;
			dataRow["hour_attendance"] = 0;
			dataRow["remark"] = "";
			dataRow["amount"] = num46;
			dataRow["mwe_amount"] = 0;
			dataRow["cola"] = 0;
			dataRow["mwe_cola"] = 0;
			dataRow["trip_code"] = 0;
			dataRow["trip_name"] = "";
			dataRow["trip_type_code"] = 0;
			dataRow["trip_type_name"] = "";
			dataTable.Rows.Add(dataRow);
		}
		if (decimal.Compare(num48, 0m) > 0 && Operators.CompareString(strComputeMode, "ANNUAL", TextCompare: false) == 0)
		{
			array[0] = intEmployeeCode;
			array[1] = dblRefCode;
			array[2] = num62;
			array[3] = "SIL";
			array[4] = 0;
			array[5] = "";
			array[6] = 0;
			array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
			array[8] = 1;
			array[9] = 0;
			array[10] = 0;
			DataRow dataRow = dataTable.Rows.Find(array);
			if (dataRow != null)
			{
				modMessages.ItemInError();
				return;
			}
			dataRow = dataTable.NewRow();
			dataRow["employee_code"] = intEmployeeCode;
			dataRow["ref_code"] = dblRefCode;
			dataRow["period_month"] = num62;
			dataRow["payroll_type"] = "SIL";
			dataRow["salary_rate"] = 0;
			dataRow["salary_rate_type"] = "";
			dataRow["day_type_code"] = 0;
			dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
			dataRow["detail_code"] = 1;
			dataRow["detail_name"] = "Service Incentive Leave";
			dataRow["hour_absent"] = 0;
			dataRow["hour_attendance"] = 0;
			dataRow["remark"] = "";
			dataRow["amount"] = num48;
			dataRow["mwe_amount"] = 0;
			dataRow["cola"] = 0;
			dataRow["mwe_cola"] = 0;
			dataRow["trip_code"] = 0;
			dataRow["trip_name"] = "";
			dataRow["trip_type_code"] = 0;
			dataRow["trip_type_name"] = "";
			dataTable.Rows.Add(dataRow);
		}
		string[] array7 = new string[4] { "DEC", "DEC", "DEC", "DEC" };
		string[] array8 = new string[4]
		{
			Conversions.ToString(1),
			Conversions.ToString(2),
			Conversions.ToString(3),
			Conversions.ToString(4)
		};
		string[] array9 = new string[4] { "Pagibig", "Philhealth", "SSS", "Withholding Tax" };
		decimal[] array10 = new decimal[4] { num50, num53, num56, num60 };
		decimal[] array11 = new decimal[3]
		{
			num51,
			num52,
			decimal.Add(d, d2)
		};
		int num78 = 0;
		checked
		{
			do
			{
				array[0] = intEmployeeCode;
				array[1] = dblRefCode;
				array[2] = num62;
				array[3] = array7[num78];
				array[4] = 0;
				array[5] = "";
				array[6] = 0;
				array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
				array[8] = array8[num78];
				array[9] = 0;
				array[10] = 0;
				DataRow dataRow = dataTable.Rows.Find(array);
				if (dataRow == null)
				{
					dataRow = dataTable.NewRow();
					dataRow["employee_code"] = intEmployeeCode;
					dataRow["ref_code"] = dblRefCode;
					dataRow["period_month"] = num62;
					dataRow["payroll_type"] = array7[num78];
					dataRow["salary_rate"] = 0;
					dataRow["salary_rate_type"] = "";
					dataRow["day_type_code"] = 0;
					dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
					dataRow["detail_code"] = array8[num78];
					dataRow["detail_name"] = array9[num78];
					dataRow["hour_absent"] = 0;
					dataRow["hour_attendance"] = 0;
					dataRow["remark"] = "";
					dataRow["amount"] = array10[num78];
					dataRow["mwe_amount"] = 0;
					dataRow["cola"] = 0;
					dataRow["mwe_cola"] = 0;
					dataRow["trip_code"] = 0;
					dataRow["trip_name"] = "";
					dataRow["trip_type_code"] = 0;
					dataRow["trip_type_name"] = "";
					dataTable.Rows.Add(dataRow);
					num78++;
					continue;
				}
				modMessages.ItemInError();
				return;
			}
			while (num78 <= 3);
			if (blnShowErContribution)
			{
				int num79 = 0;
				do
				{
					array[0] = intEmployeeCode;
					array[1] = dblRefCode;
					array[2] = num62;
					array[3] = "ER";
					array[4] = 0;
					array[5] = "";
					array[6] = 0;
					array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
					array[8] = array8[num79];
					array[9] = 0;
					array[10] = 0;
					DataRow dataRow = dataTable.Rows.Find(array);
					if (dataRow == null)
					{
						dataRow = dataTable.NewRow();
						dataRow["employee_code"] = intEmployeeCode;
						dataRow["ref_code"] = dblRefCode;
						dataRow["period_month"] = num62;
						dataRow["payroll_type"] = "ER";
						dataRow["salary_rate"] = 0;
						dataRow["salary_rate_type"] = "";
						dataRow["day_type_code"] = 0;
						dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
						dataRow["detail_code"] = array8[num79];
						dataRow["detail_name"] = array9[num79];
						dataRow["hour_absent"] = 0;
						dataRow["hour_attendance"] = 0;
						dataRow["remark"] = "";
						dataRow["amount"] = array11[num79];
						dataRow["mwe_amount"] = 0;
						dataRow["cola"] = 0;
						dataRow["mwe_cola"] = 0;
						dataRow["trip_code"] = 0;
						dataRow["trip_name"] = "";
						dataRow["trip_type_code"] = 0;
						dataRow["trip_type_name"] = "";
						dataTable.Rows.Add(dataRow);
						num79++;
						continue;
					}
					modMessages.ItemInError();
					return;
				}
				while (num79 <= 2);
			}
			if (flag5)
			{
				array[0] = intEmployeeCode;
				array[1] = dblRefCode;
				array[2] = num62;
				array[3] = "MLE";
				array[4] = 0;
				array[5] = "";
				array[6] = 0;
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
					dataRow["period_month"] = num62;
					dataRow["payroll_type"] = "MLE";
					dataRow["salary_rate"] = 0;
					dataRow["salary_rate_type"] = "";
					dataRow["day_type_code"] = 0;
					dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
					dataRow["detail_code"] = 0;
					dataRow["detail_name"] = "CO. Adj.";
					dataRow["hour_absent"] = 0;
					dataRow["hour_attendance"] = 0;
					dataRow["remark"] = "";
					dataRow["amount"] = decimal.Add(decimal.Add(num50, num53), num56);
					dataRow["mwe_amount"] = 0;
					dataRow["cola"] = 0;
					dataRow["mwe_cola"] = 0;
					dataRow["trip_code"] = 0;
					dataRow["trip_name"] = "";
					dataRow["trip_type_code"] = 0;
					dataRow["trip_type_name"] = "";
					dataTable.Rows.Add(dataRow);
				}
				else
				{
					modMessages.ItemInError();
				}
			}
		}
	}

	private decimal ComputeLeaveWithPayBasic(int intEmployeeCode, DateTime datCurrentMonthStart, DateTime datCurrentMonthEnd)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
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
		int num = 1;
		int num2 = (Versioned.IsNumeric(intLWPYear) ? intLWPYear : 0);
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT start_date, end_date, type FROM Employee_Employment WHERE status = 'O' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [start_date] <= '" + Conversions.ToString(datCurrentMonthEnd) + "' AND end_date >= '" + Conversions.ToString(datCurrentMonthStart) + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		DateTime t;
		if (sqlDataReader.Read())
		{
			Conversions.ToDate(sqlDataReader.GetValue(0));
			t = Conversions.ToDate(sqlDataReader.GetValue(1));
		}
		else
		{
			new DateTime(1, 1, 1);
			t = new DateTime(1, 1, 1);
		}
		sqlDataReader.Close();
		string left = strCompanyPeriodSchedule;
		checked
		{
			DateTime dateTime2 = default;
			DateTime dateTime3 = default;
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
					DateTime dateTime = new DateTime(num2 + num5, month, intCompanyPeriodDay);
					dateTime2 = dateTime;
					dateTime3 = dateTime.AddMonths(1).AddDays(-1.0);
					int num9 = 1;
					DateTime dateTime4 = dateTime2;
					if (num9 != 1)
					{
						do
						{
							dateTime4 = dateTime4.AddMonths(-1);
							num9--;
						}
						while (num9 != 1);
					}
				}
			}
			else
			{
				DateTime dateTime = new DateTime(num2, 1, 1);
				dateTime2 = dateTime;
				dateTime3 = dateTime2.AddMonths(1).AddDays(-1.0);
			}
			dateTime2 = dateTime2;
			dateTime3 = dateTime3;
			string text = "";
			decimal num10 = 0m;
			decimal num11 = 0m;
			decimal num12 = 0m;
			decimal num13 = 0m;
			int num14 = 0;
			do
			{
				sqlCommand.CommandText = "SELECT leave_include_basic FROM Table_Benefit WHERE [date] <= '" + Conversions.ToString(dateTime3) + "' ORDER BY [date] DESC";
				sqlDataReader = sqlCommand.ExecuteReader();
				text = ((!sqlDataReader.Read()) ? "N" : Conversions.ToString(sqlDataReader.GetValue(0)));
				sqlDataReader.Close();
				if (Operators.CompareString(text, "Y", TextCompare: false) == 0)
				{
					sqlCommand.CommandText = "SELECT SUM(leave_hour) AS leave_hour FROM Payroll_Leave WHERE benefit_code = " + Conversions.ToString(1) + " AND leave_with_pay = 'Y' AND date_day BETWEEN  '" + Strings.Format(dateTime2, "MM/dd/yyyy") + "' AND '" + Strings.Format(dateTime3, "MM/dd/yyyy") + "' AND ref_code in (SELECT ref_code FROM Payroll WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + ") GROUP BY benefit_code";
					sqlDataReader = sqlCommand.ExecuteReader();
					num10 = ((!sqlDataReader.Read()) ? 0m : Conversions.ToDecimal(sqlDataReader.GetValue(0)));
					sqlDataReader.Close();
				}
				else
				{
					num10 = 0m;
				}
				num10 = decimal.Divide(num10, 8m);
				num11 = modFunctions.GetCurrentSalaryRate(intEmployeeCode, dateTime3);
				num12 = decimal.Multiply(num10, num11);
				num13 = decimal.Add(num13, num12);
				dateTime2 = dateTime2.AddMonths(1);
				dateTime3 = dateTime2.AddMonths(1).AddDays(-1.0);
				num14++;
				if (DateTime.Compare(dateTime2, t) > 0)
				{
					num14 = 13;
				}
			}
			while (num14 <= 12);
			sqlConnection.Close();
			return num13;
		}
	}

	private void ComputeEmploymentSeparationBenefit(double dblRefCode, int intEmployeeCode, string strName, DateTime datBeginCoverage, DateTime datEndCoverage, string strTableMode)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[11];
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		decimal num4 = 0m;
		decimal d = 0m;
		decimal value = 0m;
		decimal d2 = 0m;
		decimal num5 = 0m;
		decimal num6 = 0m;
		decimal num7 = 0m;
		decimal num8 = 0m;
		bool flag = false;
		decimal num9 = 0m;
		decimal num10 = 0m;
		DataTable dataTable = ((Operators.CompareString(strTableMode, "MONTH", TextCompare: false) != 0) ? myMonthDSGrid.Tables["RPPayrollAnnual"] : myMonthDSGrid.Tables["RPPayroll"]);
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT TOP 1 [type], eemr, salary, cola, mwe FROM Employee_Salary_Rate WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [date] <= '" + Conversions.ToString(datGlobeEmploymentEnd) + "' ORDER BY [date] DESC";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			string left = Conversions.ToString(sqlDataReader.GetValue(0));
			num4 = Conversions.ToDecimal(sqlDataReader.GetValue(1));
			if (Operators.CompareString(left, "M", TextCompare: false) == 0)
			{
				d = Conversions.ToDecimal(sqlDataReader.GetValue(2));
				value = Conversions.ToDecimal(Operators.DivideObject(Operators.MultiplyObject(sqlDataReader.GetValue(2), 12), num4));
			}
			else
			{
				d = Conversions.ToDecimal(Operators.DivideObject(Operators.MultiplyObject(sqlDataReader.GetValue(2), num4), 12));
				value = Conversions.ToDecimal(sqlDataReader.GetValue(2));
			}
			d2 = Conversions.ToDecimal(Operators.DivideObject(Operators.MultiplyObject(sqlDataReader.GetValue(3), num4), 12));
			flag = !Operators.ConditionalCompareObjectEqual(sqlDataReader.GetValue(4), "N", TextCompare: false);
		}
		else
		{
			flag = false;
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT amount, pay_period FROM Employee_DeMinimis_Benefit WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + " AND from_date <= '" + Strings.Format(datGlobeEmploymentEnd, "MM/dd/yyyy") + "' AND '" + Strings.Format(datGlobeEmploymentEnd, "MM/dd/yyyy") + "' <= to_date";
		sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			do
			{
				object value2 = sqlDataReader.GetValue(1);
				if (Operators.ConditionalCompareObjectEqual(value2, "A", TextCompare: false))
				{
					num5 = Conversions.ToDecimal(Operators.AddObject(num5, sqlDataReader.GetValue(0)));
				}
				else if (Operators.ConditionalCompareObjectEqual(value2, "M", TextCompare: false))
				{
					num6 = Conversions.ToDecimal(Operators.AddObject(num6, sqlDataReader.GetValue(0)));
				}
				else if (Operators.ConditionalCompareObjectEqual(value2, "Y", TextCompare: false))
				{
					num7 = Conversions.ToDecimal(Operators.AddObject(num7, sqlDataReader.GetValue(0)));
				}
			}
			while (sqlDataReader.Read());
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT period_month FROM Payroll WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + " AND from_date = '" + Strings.Format(datBeginCoverage, "MM/dd/yyyy") + "'";
		sqlDataReader = sqlCommand.ExecuteReader();
		num3 = (sqlDataReader.Read() ? Conversions.ToInteger(sqlDataReader.GetValue(0)) : 0);
		sqlDataReader.Close();
		sqlConnection.Close();
		num8 = decimal.Divide(decimal.Multiply(num5, num4), 12m);
		num8 = decimal.Add(num8, decimal.Divide(decimal.Multiply(num6, 12m), num4));
		num8 = decimal.Add(num8, decimal.Divide(num7, num4));
		num = Convert.ToInt32(CheckEmploymentDay(intEmployeeCode, datBeginCoverage, datEndCoverage));
		num2 = num / 365;
		if ((double)(num % 365) >= 182.5)
		{
			num2 = checked(num2 + 1);
		}
		switch (Strings.Trim(strGlobeEmploymentBenefit))
		{
		case "SC":
			d = Conversions.ToDecimal(Strings.Format(decimal.Add(decimal.Add(d, d2), num8), "#,###.00"));
			if ((double)num >= 182.5)
			{
				if (flag)
				{
					num9 = 0m;
					num10 = Conversions.ToDecimal(Strings.Format(decimal.Multiply(decimal.Divide(d, 2m), new decimal(num2)), "#,###.00"));
				}
				else
				{
					num9 = Conversions.ToDecimal(Strings.Format(decimal.Multiply(decimal.Divide(d, 2m), new decimal(num2)), "#,###.00"));
					num10 = 0m;
				}
			}
			else
			{
				num9 = 0m;
				num10 = 0m;
			}
			break;
		case "SR":
			d = Conversions.ToDecimal(Strings.Format(decimal.Add(decimal.Add(d, d2), num8), " #,###.00"));
			if ((double)num >= 182.5)
			{
				if (flag)
				{
					num9 = 0m;
					num10 = Conversions.ToDecimal(Strings.Format(decimal.Multiply(d, new decimal(num2)), "#,###.00"));
					if (decimal.Compare(d, num10) > 0)
					{
						num10 = d;
					}
				}
				else
				{
					num9 = Conversions.ToDecimal(Strings.Format(decimal.Multiply(d, new decimal(num2)), "#,###.00"));
					if (decimal.Compare(d, num9) > 0)
					{
						num9 = d;
					}
					num10 = 0m;
				}
			}
			else
			{
				num9 = 0m;
				num10 = 0m;
			}
			break;
		case "R":
			if (decimal.Compare(decGlobeEmploymentAmount, 0m) > 0)
			{
				if (flag)
				{
					num9 = 0m;
					num10 = Conversions.ToDecimal(Strings.Format(decGlobeEmploymentAmount, "#,###.00"));
				}
				else
				{
					num9 = Conversions.ToDecimal(Strings.Format(decGlobeEmploymentAmount, "#,###.00"));
					num10 = 0m;
				}
			}
			else if (num > 1825)
			{
				if (flag)
				{
					num9 = 0m;
					num10 = Conversions.ToDecimal(Strings.Format(Convert.ToDouble(value) * 22.5 * (double)num2, "#,###.00"));
				}
				else
				{
					num9 = Conversions.ToDecimal(Strings.Format(Convert.ToDouble(value) * 22.5 * (double)num2, "#,###.00"));
					num10 = 0m;
				}
			}
			break;
		}
		if (!((decimal.Compare(num9, 0m) > 0) | (decimal.Compare(num10, 0m) > 0)))
		{
			return;
		}
		array[0] = intEmployeeCode;
		array[1] = dblRefCode;
		array[2] = num3;
		array[3] = "SEP";
		array[4] = 0;
		array[5] = "";
		array[6] = 0;
		array[7] = datGlobeEmploymentEnd;
		switch (Strings.Trim(strGlobeEmploymentBenefit))
		{
		case "SC":
			array[8] = 1;
			break;
		case "SR":
			array[8] = 2;
			break;
		case "R":
			array[8] = 3;
			break;
		default:
			array[8] = 0;
			break;
		}
		array[9] = 0;
		array[10] = 0;
		DataRow dataRow = dataTable.Rows.Find(array);
		if (dataRow == null)
		{
			dataRow = dataTable.NewRow();
			dataRow["employee_code"] = intEmployeeCode;
			dataRow["ref_code"] = dblRefCode;
			dataRow["period_month"] = num3;
			dataRow["payroll_type"] = "SEP";
			dataRow["salary_rate"] = 0;
			dataRow["salary_rate_type"] = "";
			dataRow["day_type_code"] = 0;
			dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
			switch (Strings.Trim(strGlobeEmploymentBenefit))
			{
			case "SC":
				dataRow["detail_code"] = 1;
				dataRow["detail_name"] = "Separation Pay Closure/Retrenchment";
				break;
			case "SR":
				dataRow["detail_code"] = 2;
				dataRow["detail_name"] = "Separation Pay Redundancy";
				break;
			case "R":
				dataRow["detail_code"] = 3;
				dataRow["detail_name"] = "Retirement Pay";
				break;
			default:
				dataRow["detail_code"] = 0;
				dataRow["detail_name"] = "";
				break;
			}
			dataRow["hour_absent"] = 0;
			dataRow["hour_attendance"] = 0;
			dataRow["remark"] = "";
			dataRow["amount"] = num9;
			dataRow["mwe_amount"] = num10;
			dataRow["cola"] = 0;
			dataRow["mwe_cola"] = 0;
			dataRow["trip_code"] = 0;
			dataRow["trip_name"] = "";
			dataRow["trip_type_code"] = 0;
			dataRow["trip_type_name"] = "";
			dataTable.Rows.Add(dataRow);
		}
		else
		{
			modMessages.ItemInError();
		}
	}

	private void ComputeHiddenBenefit(double dblRefCode, int intEmployeeCode, string strName, DateTime datBeginCoverage, DateTime datEndCoverage)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[11];
		int num = 0;
		decimal num2 = 0m;
		DataTable dataTable = myMonthDSGrid.Tables["RPHiddenBenefit"];
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT period_month FROM Payroll INNER JOIN Payroll_Hidden_Benefit ON Payroll.ref_code = Payroll_Hidden_Benefit.ref_code WHERE Payroll_Hidden_Benefit.ref_code = " + Conversions.ToString(dblRefCode) + " AND employee_code = " + Conversions.ToString(intEmployeeCode);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			num = Conversions.ToInteger(sqlDataReader.GetValue(0));
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT Payroll_Hidden_Benefit.ref_code, SUM(amount) AS amount FROM Payroll_Hidden_Benefit INNER JOIN Payroll ON Payroll_Hidden_Benefit.ref_code = Payroll.ref_code WHERE included = 'Y' AND Payroll_Hidden_Benefit.ref_code = " + Conversions.ToString(dblRefCode) + " AND employee_code = " + Conversions.ToString(intEmployeeCode) + " GROUP BY Payroll_Hidden_Benefit.ref_code";
		sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			num2 = Conversions.ToDecimal(sqlDataReader.GetValue(1));
			array[0] = intEmployeeCode;
			array[1] = dblRefCode;
			array[2] = num;
			array[3] = "HB";
			array[4] = 0;
			array[5] = "";
			array[6] = 0;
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
				dataRow["period_month"] = num;
				dataRow["payroll_type"] = "HB";
				dataRow["salary_rate"] = 0;
				dataRow["salary_rate_type"] = "";
				dataRow["day_type_code"] = 0;
				dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
				dataRow["detail_code"] = 0;
				dataRow["detail_name"] = "";
				dataRow["hour_absent"] = 0;
				dataRow["hour_attendance"] = 0;
				dataRow["amount"] = num2;
				dataRow["mwe_amount"] = 0;
				dataRow["remark"] = "";
				dataRow["cola"] = 0;
				dataRow["mwe_cola"] = 0;
				dataRow["trip_code"] = 0;
				dataRow["trip_name"] = "";
				dataRow["trip_type_code"] = 0;
				dataRow["trip_type_name"] = "";
				dataTable.Rows.Add(dataRow);
			}
			else
			{
				dataRow["amount"] = Operators.AddObject(dataRow["amount"], num2);
			}
		}
		sqlDataReader.Close();
		sqlConnection.Close();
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
		sqlCommand.CommandText = "SELECT period_month FROM Payroll INNER JOIN Payroll_Adjustment ON Payroll.ref_code = Payroll_Adjustment.ref_code WHERE Payroll_Adjustment.ref_code = " + Conversions.ToString(dblRefCode) + " AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND (Payroll_Adjustment.adjustment_code = " + Conversions.ToString(3) + " OR Payroll_Adjustment.adjustment_code = " + Conversions.ToString(4) + " OR Payroll_Adjustment.adjustment_code = " + Conversions.ToString(6) + " OR Payroll_Adjustment.adjustment_code = " + Conversions.ToString(7) + ")";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			num4 = Conversions.ToInteger(sqlDataReader.GetValue(0));
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT adjustment_code, SUM(amount) AS amount FROM Payroll_Adjustment INNER JOIN Payroll ON Payroll_Adjustment.ref_code = Payroll.ref_code WHERE Payroll_Adjustment.ref_code = " + Conversions.ToString(dblRefCode) + " AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND (Payroll_Adjustment.adjustment_code = " + Conversions.ToString(3) + " OR Payroll_Adjustment.adjustment_code = " + Conversions.ToString(4) + ")  GROUP BY Payroll_Adjustment.ref_code, adjustment_code";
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
					dataRow["trip_name"] = "";
					dataRow["trip_type_code"] = 0;
					dataRow["trip_type_name"] = "";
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
					dataRow["trip_name"] = "";
					dataRow["trip_type_code"] = 0;
					dataRow["trip_type_name"] = "";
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
								dataRow["trip_name"] = "";
								dataRow["trip_type_code"] = 0;
								dataRow["trip_type_name"] = "";
								dataTable.Rows.Add(dataRow);
							}
							else
							{
								if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["hour_attendance"])))
								{
									dataRow["hour_attendance"] = 0;
								}
								if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["hour_tardiness"])))
								{
									dataRow["hour_tardiness"] = 0;
								}
								if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["hour_attendance"])))
								{
									dataRow["hour_attendance"] = 0;
								}
								if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["hour_undertime"])))
								{
									dataRow["hour_undertime"] = 0;
								}
								if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["amount"])))
								{
									dataRow["amount"] = 0;
								}
								if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"])))
								{
									dataRow["mwe_amount"] = 0;
								}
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
							dataRow["trip_name"] = "";
							dataRow["trip_type_code"] = 0;
							dataRow["trip_type_name"] = "";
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
								dataRow["trip_name"] = "";
								dataRow["trip_type_code"] = 0;
								dataRow["trip_type_name"] = "";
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
									dataRow["trip_name"] = "";
									dataRow["trip_type_code"] = 0;
									dataRow["trip_type_name"] = "";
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
								dataRow["trip_name"] = "";
								dataRow["trip_type_code"] = 0;
								dataRow["trip_type_name"] = "";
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
									dataRow["remark"] = "";
									dataRow["amount"] = num2;
									dataRow["mwe_amount"] = num3;
									dataRow["cola"] = 0;
									dataRow["mwe_cola"] = 0;
									dataRow["trip_code"] = 0;
									dataRow["trip_name"] = "";
									dataRow["trip_type_code"] = 0;
									dataRow["trip_type_name"] = "";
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
							dataRow["trip_name"] = "";
							dataRow["trip_type_code"] = 0;
							dataRow["trip_type_name"] = "";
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
					dataRow["trip_name"] = "";
					dataRow["trip_type_code"] = 0;
					dataRow["trip_type_name"] = "";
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
						dataRow["trip_name"] = "";
						dataRow["trip_type_code"] = 0;
						dataRow["trip_type_name"] = "";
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
		string[] array3 = new string[9] { "Payroll_Adjustment", "Payroll_Benefit_UO", "Payroll_DeMinimis_Benefit", "Payroll_Insurance", "Payroll_Other_Benefit", "Payroll_Other_Form_Compensation", "Payroll_Loan", "Payroll_Loan", "Payroll_Loan" };
		string[] array4 = new string[9] { "Adjustment", "Benefit_UO", "Benefit", "Benefit", "Benefit", "Other_Form_Compensation", "Company_Loan", "Pagibig_Loan", "SSS_Loan" };
		string[] array5 = new string[9] { "adjustment_code", "benefit_uo_code", "benefit_code", "benefit_code", "benefit_code", "other_form_compensation_code", "C", "P", "S" };
		string[] array6 = new string[9] { "Payroll_Adjustment.remark", "'' AS remark", "'' AS remark", "'' AS remark", "'' AS remark", "'' AS remark", "Company Loan", "Pagibig Loan", "SSS Loan" };
		string[] array7 = new string[9] { "A", "BUO", "D", "I", "B", "F", "LC", "LP", "LS" };
		string[] array8 = new string[9]
		{
			Conversions.ToString(0),
			Conversions.ToString(0),
			Conversions.ToString(0),
			Conversions.ToString(0),
			Conversions.ToString(0),
			Conversions.ToString(0),
			Conversions.ToString(1),
			Conversions.ToString(2),
			Conversions.ToString(3)
		};
		string[] array9 = new string[8]
		{
			" AND NOT (adjustment_code = " + Conversions.ToString(3) + " OR adjustment_code = " + Conversions.ToString(4) + " OR adjustment_code = " + Conversions.ToString(6) + " OR adjustment_code = " + Conversions.ToString(7) + ") ",
			"",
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
						dateTime2 = ((!Operators.ConditionalCompareObjectGreater(sqlDataReader.GetValue(2), datEndCoverage, TextCompare: false)) ? Conversions.ToDate(sqlDataReader.GetValue(2)) : datEndCoverage);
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
					for (int i = num; i <= 5; i++)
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
									dataRow["trip_name"] = "";
									dataRow["trip_type_code"] = 0;
									dataRow["trip_type_name"] = "";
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
			num = 6;
			for (int j = num; j <= 8; j++)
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
							dataRow["trip_name"] = "";
							dataRow["trip_type_code"] = 0;
							dataRow["trip_type_name"] = "";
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
							dateTime2 = ((!Operators.ConditionalCompareObjectGreater(sqlDataReader.GetValue(2), datEndCoverage, TextCompare: false)) ? Conversions.ToDate(sqlDataReader.GetValue(2)) : datEndCoverage);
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

	private void GetERContribution(ref decimal decERPagibig, ref decimal decERPhilhealth, ref decimal decERSSS)
	{
		_ = new object[1];
		decimal num = 0m;
		decimal num2 = 0m;
		decimal num3 = 0m;
		DataRow[] array = myMonthDSGrid.Tables["RPPayrollContribution"].Select();
		foreach (DataRow dataRow in array)
		{
			if (Operators.ConditionalCompareObjectEqual(dataRow["payroll_type"], "DEC", TextCompare: false))
			{
				object left = dataRow["detail_code"];
				if (Operators.ConditionalCompareObjectEqual(left, 1, TextCompare: false))
				{
					num = Conversions.ToDecimal(Operators.AddObject(num, dataRow["amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, 2, TextCompare: false))
				{
					num2 = Conversions.ToDecimal(Operators.AddObject(num2, dataRow["amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, 3, TextCompare: false))
				{
					num3 = Conversions.ToDecimal(Operators.AddObject(num3, dataRow["amount"]));
				}
			}
		}
		decERPagibig = num;
		decERPhilhealth = num2;
		decERSSS = num3;
	}

	private decimal GetLeaveWithPay(int intEmployeeCode, DateTime datCurrentMonthStart, DateTime datCurrentMonthEnd)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		bool flag = false;
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT start_date, end_date, type FROM Employee_Employment WHERE status = 'O' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [start_date] <= '" + Conversions.ToString(datCurrentMonthEnd) + "' AND end_date >= '" + Conversions.ToString(datCurrentMonthStart) + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		DateTime dateTime2;
		DateTime dateTime;
		if (sqlDataReader.Read())
		{
			dateTime = Conversions.ToDate(sqlDataReader.GetValue(0));
			dateTime2 = Conversions.ToDate(sqlDataReader.GetValue(1));
		}
		else
		{
			dateTime = new DateTime(1, 1, 1);
			dateTime2 = new DateTime(1, 1, 1);
			flag = true;
		}
		sqlDataReader.Close();
		string left = strCompanyPeriodSchedule;
		DateTime dateTime3 = default;
		if (Operators.CompareString(left, "R", TextCompare: false) != 0)
		{
			if (Operators.CompareString(left, "I", TextCompare: false) == 0)
			{
				dateTime3 = datGlobeGetStartingYearFromCheckPeriod;
			}
		}
		else
		{
			dateTime3 = new DateTime(intGlobeSelectedPeriodYear, 1, 1);
		}
		DateTime dateTime4 = dateTime3.AddMonths(12).AddDays(-1.0);
		if (flag)
		{
			dateTime = dateTime3;
			dateTime2 = dateTime4;
		}
		dateTime = dateTime3;
		if (DateTime.Compare(dateTime2, dateTime4) > 0)
		{
			dateTime2 = dateTime4;
		}
		sqlCommand.CommandText = "SELECT SUM(leave_hour) AS leave_hour FROM Payroll_Leave WHERE benefit_code = " + Conversions.ToString(1) + " AND leave_with_pay = 'Y' AND date_day BETWEEN  '" + Strings.Format(dateTime, "MM/dd/yyyy") + "' AND '" + Strings.Format(dateTime2, "MM/dd/yyyy") + "' AND ref_code in (SELECT ref_code FROM Payroll WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + ") GROUP BY benefit_code";
		sqlDataReader = sqlCommand.ExecuteReader();
		decimal result = ((!sqlDataReader.Read()) ? 0m : Conversions.ToDecimal(sqlDataReader.GetValue(0)));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	private void frmTSPayrollPayslip_Load(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string text = "";
		string text2 = "";
		ToolTip toolTip = new ToolTip();
		lblDateSet.Text = Strings.Format(datSetUpBegin, "MMMM dd, yyyy") + " - " + Strings.Format(datSetUpEnd, "MMMM dd, yyyy");
		lblEmployeeCode.Text = Conversions.ToString(intPayrollEmployeeCode);
		lblEmployeeName.Text = strPayrollEmployeeName;
		toolTip.AutoPopDelay = 5000;
		toolTip.InitialDelay = 1000;
		toolTip.ReshowDelay = 500;
		toolTip.ShowAlways = true;
		dtpFrom.Value = datSetUpBegin;
		dtpTo.Value = datSetUpEnd;
		if (Operators.CompareString(strSalaryType, "D", TextCompare: false) == 0)
		{
			dtpFrom.MinDate = datSetUpBegin.AddDays(-15.0);
			dtpFrom.MaxDate = datSetUpEnd.AddDays(15.0);
			dtpTo.MinDate = datSetUpBegin.AddDays(-15.0);
			dtpTo.MaxDate = datSetUpEnd.AddDays(15.0);
		}
		else
		{
			dtpFrom.MinDate = datSetUpBegin;
			dtpFrom.MaxDate = datSetUpEnd;
			dtpTo.MinDate = datSetUpBegin;
			dtpTo.MaxDate = datSetUpEnd;
		}
		intGlobeSelectedPeriodMonth = intGlobeTaxPeriodMonth;
		intGlobeSelectedPeriodYear = intGlobeTaxPeriodYear;
		if (modFunctions.GetCompanyShowERContribution() == 1)
		{
			blnShowErContribution = true;
		}
		else
		{
			blnShowErContribution = false;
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
		if (Operators.CompareString(strSalaryType, "D", TextCompare: false) == 0)
		{
			grpRangeDay.Visible = true;
			grpRangeMonth.Visible = false;
		}
		else if ((Operators.CompareString(strSalaryType, "M", TextCompare: false) == 0) | (Operators.CompareString(strSalaryType, "B", TextCompare: false) == 0))
		{
			grpRangeDay.Visible = false;
			grpRangeMonth.Visible = true;
		}
		if (Operators.CompareString(strSalaryType, "M", TextCompare: false) == 0)
		{
			lblSalaryTypeData.Text = "Monthly";
		}
		else if (Operators.CompareString(strSalaryType, "B", TextCompare: false) == 0)
		{
			lblSalaryTypeData.Text = "Both";
		}
		else
		{
			lblSalaryTypeData.Text = "Per Day";
			strRangeType = "N";
		}
		switch (modFunctions.GetCompanyStylePayslip())
		{
		case "H":
		case null:
		case "":
			optHalf.Checked = true;
			break;
		case "E":
		case "2":
		case "3":
			optVertical2C.Checked = true;
			break;
		}
		text2 = modFunctions.GetCompanyName();
		if (Operators.CompareString(text2, "NCF", TextCompare: false) == 0 || Operators.CompareString(text2, "Potato", TextCompare: false) == 0)
		{
			optIncludeAdjustment.Checked = true;
		}
		else
		{
			optIncludeAdjustment.Checked = false;
		}
		strTripFeatureON = modFunctions.GetCompanyFeatureTrip();
		strShowLoanBalance = modFunctions.GetCompanyShowLoanBalance();
		CheckPreviousPeriod(intGlobeTaxPreviousPeriodMonth, intGlobeTaxPreviousPeriodYear);
	}

	public void ValidateAndSetUpData()
	{
		blnPass = true;
		_ = intGlobeSelectedPeriodYear;
		DateTime date;
		DateTime dateTime;
		if (Operators.CompareString(strSalaryType, "D", TextCompare: false) == 0)
		{
			date = Conversions.ToDate(Strings.Format(dtpFrom.Value, "MM/dd/yyyy"));
			dateTime = Conversions.ToDate(Strings.Format(dtpTo.Value, "MM/dd/yyyy"));
			ref bool reference = ref blnPass;
			DateTimePicker o = dtpFrom;
			DateTimePicker j = dtpTo;
			modValidation.NotDateLater2("FROM", "TO", ref reference, ref o, ref j);
			dtpTo = j;
			dtpFrom = o;
		}
		else
		{
			date = datSetUpBegin;
			dateTime = datSetUpEnd;
		}
		if (blnPass && DateAndTime.DateDiff(DateInterval.Day, date, dateTime.AddDays(1.0)) > 31)
		{
			modMessages.PayslipRangeError();
			blnPass = false;
			dtpFrom.Focus();
		}
		if (!blnPass)
		{
			return;
		}
		if ((Operators.CompareString(strSalaryType, "M", TextCompare: false) == 0) | (Operators.CompareString(strSalaryType, "B", TextCompare: false) == 0))
		{
			date = datSetUpBegin;
			dateTime = datSetUpEnd;
		}
		if (Operators.CompareString(strCompanyPeriodSchedule, "R", TextCompare: false) == 0)
		{
			if ((Operators.CompareString(strSalaryType, "M", TextCompare: false) == 0) | (Operators.CompareString(strSalaryType, "B", TextCompare: false) == 0))
			{
				if (opt1st.Checked)
				{
					dateTime = date.AddDays(14.0);
				}
				else if (opt2nd.Checked)
				{
					date = date.AddDays(15.0);
				}
			}
		}
		else if ((Operators.CompareString(strSalaryType, "M", TextCompare: false) == 0) | (Operators.CompareString(strSalaryType, "B", TextCompare: false) == 0))
		{
			if (opt1st.Checked)
			{
				dateTime = dateTime.AddDays(-15.0);
			}
			else if (opt2nd.Checked)
			{
				date = dateTime.AddDays(-14.0);
			}
		}
		datGlobeTaxStartPeriod = datSetUpBegin;
		datGlobeTaxEndPeriod = datSetUpEnd;
		datSetBegin = date;
		datSetEnd = dateTime;
		if (intGlobeTaxPeriodMonth == 12)
		{
			if (DateTime.Compare(datSetEnd, datGlobeTaxEndPeriod) < 0)
			{
				blnPeriodEqualYearPeriod = false;
			}
			else
			{
				blnPeriodEqualYearPeriod = true;
			}
		}
	}

	public override void ProcessOK()
	{
		new SqlConnection(modVariable.strConnection);
		new SqlCommand();
		blnPass = true;
		ValidateAndSetUpData();
		if (Operators.CompareString(strSalaryType, "D", TextCompare: false) == 0)
		{
			strRangeType = "N";
		}
		else if (Operators.CompareString(strSalaryType, "M", TextCompare: false) == 0)
		{
			if (opt1st.Checked)
			{
				strRangeType = "1";
			}
			else if (opt2nd.Checked)
			{
				strRangeType = "2";
			}
			else
			{
				strRangeType = "W";
			}
		}
		else if (opt1st.Checked)
		{
			strRangeType = "1";
		}
		else if (opt2nd.Checked)
		{
			strRangeType = "2";
		}
		else
		{
			strRangeType = "W";
		}
		if (blnPass)
		{
			if (Operators.CompareString(strSalaryType, "D", TextCompare: false) == 0 && blnPass && DateAndTime.DateDiff(DateInterval.Day, dtpFrom.Value, dtpTo.Value.AddDays(1.0)) > 31)
			{
				modMessages.PayslipRangeError();
				blnPass = false;
				dtpFrom.Focus();
			}
			Enabled = false;
			if ((DateTime.Compare(dtpFrom.Value, datGlobeTaxPreviousEndPeriod) <= 0) | (DateTime.Compare(dtpTo.Value, datGlobeTaxPreviousEndPeriod) <= 0))
			{
				datGlobeTaxEndPeriod = datGlobeTaxPreviousEndPeriod;
				datGlobeTaxStartPeriod = datGlobeTaxPreviousStartPeriod;
				intGlobeTaxPeriodYear = intGlobeTaxPreviousPeriodYear;
				intGlobeTaxPeriodMonth = intGlobeTaxPreviousPeriodMonth;
			}
			blnComputeAdvance = true;
			blnPayslipShow = false;
			ProcessPayslip();
			grdAnnual.DataSource = myPayslipDSGrid;
			if (blnPayslipShow)
			{
				ProcessPayslipShow();
			}
			Enabled = true;
		}
	}
}
