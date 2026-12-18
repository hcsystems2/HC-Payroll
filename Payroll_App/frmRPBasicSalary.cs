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
public class frmRPBasicSalary : frmOK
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
	[AccessedThroughProperty("grpType")]
	private GroupBox _grpType;

	[CompilerGenerated]
	[AccessedThroughProperty("optPerDepartment")]
	private RadioButton _optPerDepartment;

	[CompilerGenerated]
	[AccessedThroughProperty("optAll")]
	private RadioButton _optAll;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDepartment")]
	private Label _lblDepartment;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbDepartment")]
	private ComboBox _cmbDepartment;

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
	[AccessedThroughProperty("nudToMonth")]
	private ccNumericUpDown _nudToMonth;

	[CompilerGenerated]
	[AccessedThroughProperty("lblToPeriod")]
	private Label _lblToPeriod;

	[CompilerGenerated]
	[AccessedThroughProperty("grpDate")]
	private GroupBox _grpDate;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlProgressBar")]
	private Panel _pnlProgressBar;

	[CompilerGenerated]
	[AccessedThroughProperty("prbProgress")]
	private ProgressBar _prbProgress;

	[CompilerGenerated]
	[AccessedThroughProperty("optAllSort")]
	private RadioButton _optAllSort;

	[CompilerGenerated]
	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNote2")]
	private Label _lblNote2;

	private bool blnPass;

	private decimal[] arrPagibig;

	private decimal[] arrPhilhealth;

	private decimal[] arrSSS;

	private decimal[] arrWithheld;

	private DateTime datGlobeBeginSelection;

	private DateTime datGlobeEndSelection;

	private DateTime datToBeginSelection;

	private DateTime datToEndSelection;

	private int intSelectedFromMonth;

	private int intSelectedToMonth;

	private string strCompanyPeriodSchedule;

	private int intCompanyPeriodMonth;

	private int intCompanyPeriodDay;

	private DateTime datGlobeEmploymentStart;

	private DateTime datGlobeEmploymentEnd;

	private string strGlobeEmploymentBenefit;

	private decimal decGlobePrintedFor13thMonth;

	private int intGlobeAnnualEmployeeEmploymentCalendarYearDays;

	private int intGlobeAnnualCurrentEndPeriodMonth;

	private int intGlobeWithinCurrentEndPeriodMonth;

	private int intGlobeAnnualEmployeeEmploymentDays;

	private decimal decGlobeClaimTaxWithheld;

	private bool blnGlobeTaxDue;

	private decimal decGlobeOtherBenefitMax;

	private decimal decGlobeAlphaAddTOtherBenefit;

	private decimal decGlobeAlphaAddTDeMinimis;

	private int intGlobeAlphaSelectedYear;

	private string strGlobeEmployerTIN;

	private string strGlobeEmployerTINExtra;

	private int intGlobeMonthCounter;

	private DateTime datGlobeBeginCalendarYear;

	private DateTime datGlobeEndCalendarYear;

	private int intGlobeSelectedPeriodMonth;

	private int intGlobeSelectedPeriodYear;

	private DateTime datGlobeGetStartingYearFromCheckPeriod;

	private DateTime datCalendarBeginning;

	private DateTime datCalendarEnding;

	private string strTripFeatureON;

	private SqlDataAdapter myMonthDAGrid;

	private DataSet myMonthDSGrid;

	private SqlDataAdapter myPaymentDAGrid;

	private DataSet myPaymentDSGrid;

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

	internal virtual RadioButton optPerDepartment
	{
		[CompilerGenerated]
		get
		{
			return _optPerDepartment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optPerDepartment_CheckedChanged;
			RadioButton radioButton = _optPerDepartment;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optPerDepartment = value;
			radioButton = _optPerDepartment;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optAll
	{
		[CompilerGenerated]
		get
		{
			return _optAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optAll_CheckedChanged;
			RadioButton radioButton = _optAll;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optAll = value;
			radioButton = _optAll;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label lblDepartment
	{
		[CompilerGenerated]
		get
		{
			return _lblDepartment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDepartment = value;
		}
	}

	internal virtual ComboBox cmbDepartment
	{
		[CompilerGenerated]
		get
		{
			return _cmbDepartment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbDepartment = value;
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

	internal virtual RadioButton optAllSort
	{
		[CompilerGenerated]
		get
		{
			return _optAllSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optAllSort = value;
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

	internal virtual Label lblNote2
	{
		[CompilerGenerated]
		get
		{
			return _lblNote2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNote2 = value;
		}
	}

	public frmRPBasicSalary()
	{
		Load += frmRPBasicSalary_Load;
		arrPagibig = new decimal[13];
		arrPhilhealth = new decimal[13];
		arrSSS = new decimal[13];
		arrWithheld = new decimal[13];
		intSelectedFromMonth = 0;
		intSelectedToMonth = 0;
		decGlobePrintedFor13thMonth = 0m;
		intGlobeAnnualEmployeeEmploymentCalendarYearDays = 0;
		decGlobeClaimTaxWithheld = 0m;
		blnGlobeTaxDue = false;
		decGlobeOtherBenefitMax = 0m;
		decGlobeAlphaAddTOtherBenefit = 0m;
		decGlobeAlphaAddTDeMinimis = 0m;
		intGlobeAlphaSelectedYear = 0;
		strGlobeEmployerTIN = "";
		strGlobeEmployerTINExtra = "";
		intGlobeMonthCounter = 0;
		myMonthDAGrid = new SqlDataAdapter();
		myMonthDSGrid = new DataSet();
		myPaymentDAGrid = new SqlDataAdapter();
		myPaymentDSGrid = new DataSet();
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
		this._optUnofficial = new System.Windows.Forms.RadioButton();
		this._optOfficial = new System.Windows.Forms.RadioButton();
		this._lblDateRange = new System.Windows.Forms.Label();
		this._lblDepartment = new System.Windows.Forms.Label();
		this._lblDateRangeData = new System.Windows.Forms.Label();
		this._cmbDepartment = new System.Windows.Forms.ComboBox();
		this._grpType = new System.Windows.Forms.GroupBox();
		this._optAllSort = new System.Windows.Forms.RadioButton();
		this._optPerDepartment = new System.Windows.Forms.RadioButton();
		this._optAll = new System.Windows.Forms.RadioButton();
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
		this._pnlProgressBar = new System.Windows.Forms.Panel();
		this._prbProgress = new System.Windows.Forms.ProgressBar();
		this._Label1 = new System.Windows.Forms.Label();
		this._lblNote2 = new System.Windows.Forms.Label();
		this._pnlType.SuspendLayout();
		this._grpEmploymentStatus.SuspendLayout();
		this._grpType.SuspendLayout();
		this._grpDate.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._nudToMonth).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._nudFromYear).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._nudFromMonth).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._grdAnnual).BeginInit();
		this._pnlProgressBar.SuspendLayout();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(331, 315);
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
		this.btnTitle.Text = " REPORT - BASIC SALARY";
		this._pnlType.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlType.Controls.Add(this._grpEmploymentStatus);
		this._pnlType.Controls.Add(this._lblDateRange);
		this._pnlType.Controls.Add(this._lblDepartment);
		this._pnlType.Controls.Add(this._lblDateRangeData);
		this._pnlType.Controls.Add(this._cmbDepartment);
		this._pnlType.Controls.Add(this._grpType);
		this._pnlType.Controls.Add(this._grpDate);
		this._pnlType.Location = new System.Drawing.Point(12, 51);
		this._pnlType.Name = "pnlType";
		this._pnlType.Size = new System.Drawing.Size(399, 259);
		this._pnlType.TabIndex = 0;
		this._grpEmploymentStatus.Controls.Add(this._optUnofficial);
		this._grpEmploymentStatus.Controls.Add(this._optOfficial);
		this._grpEmploymentStatus.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpEmploymentStatus.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpEmploymentStatus.Location = new System.Drawing.Point(17, 14);
		this._grpEmploymentStatus.Name = "grpEmploymentStatus";
		this._grpEmploymentStatus.Size = new System.Drawing.Size(95, 78);
		this._grpEmploymentStatus.TabIndex = 0;
		this._grpEmploymentStatus.TabStop = false;
		this._grpEmploymentStatus.Text = "Employment Status";
		this._optUnofficial.AutoSize = true;
		this._optUnofficial.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optUnofficial.ForeColor = System.Drawing.Color.Black;
		this._optUnofficial.Location = new System.Drawing.Point(13, 47);
		this._optUnofficial.Name = "optUnofficial";
		this._optUnofficial.Size = new System.Drawing.Size(69, 17);
		this._optUnofficial.TabIndex = 1;
		this._optUnofficial.Text = "Unofficial";
		this._optUnofficial.UseVisualStyleBackColor = true;
		this._optOfficial.AutoSize = true;
		this._optOfficial.Checked = true;
		this._optOfficial.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optOfficial.ForeColor = System.Drawing.Color.Black;
		this._optOfficial.Location = new System.Drawing.Point(13, 24);
		this._optOfficial.Name = "optOfficial";
		this._optOfficial.Size = new System.Drawing.Size(57, 17);
		this._optOfficial.TabIndex = 0;
		this._optOfficial.TabStop = true;
		this._optOfficial.Text = "Official";
		this._optOfficial.UseVisualStyleBackColor = true;
		this._lblDateRange.BackColor = System.Drawing.Color.Transparent;
		this._lblDateRange.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDateRange.ForeColor = System.Drawing.Color.Black;
		this._lblDateRange.Location = new System.Drawing.Point(14, 162);
		this._lblDateRange.Name = "lblDateRange";
		this._lblDateRange.Size = new System.Drawing.Size(372, 16);
		this._lblDateRange.TabIndex = 107;
		this._lblDateRange.Text = "Date Range";
		this._lblDateRange.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblDepartment.BackColor = System.Drawing.Color.Transparent;
		this._lblDepartment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDepartment.ForeColor = System.Drawing.Color.Gray;
		this._lblDepartment.Location = new System.Drawing.Point(11, 221);
		this._lblDepartment.Name = "lblDepartment";
		this._lblDepartment.Size = new System.Drawing.Size(83, 22);
		this._lblDepartment.TabIndex = 168;
		this._lblDepartment.Text = "Department";
		this._lblDepartment.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblDateRangeData.BackColor = System.Drawing.Color.White;
		this._lblDateRangeData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblDateRangeData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDateRangeData.ForeColor = System.Drawing.Color.Black;
		this._lblDateRangeData.Location = new System.Drawing.Point(14, 182);
		this._lblDateRangeData.Name = "lblDateRangeData";
		this._lblDateRangeData.Size = new System.Drawing.Size(372, 23);
		this._lblDateRangeData.TabIndex = 106;
		this._lblDateRangeData.Text = "NEW";
		this._lblDateRangeData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._cmbDepartment.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbDepartment.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbDepartment.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbDepartment.DisplayMember = "name";
		this._cmbDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbDepartment.Enabled = false;
		this._cmbDepartment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbDepartment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbDepartment.ForeColor = System.Drawing.Color.Black;
		this._cmbDepartment.Location = new System.Drawing.Point(100, 221);
		this._cmbDepartment.Name = "cmbDepartment";
		this._cmbDepartment.Size = new System.Drawing.Size(286, 23);
		this._cmbDepartment.TabIndex = 3;
		this._cmbDepartment.ValueMember = "code";
		this._grpType.Controls.Add(this._optAllSort);
		this._grpType.Controls.Add(this._optPerDepartment);
		this._grpType.Controls.Add(this._optAll);
		this._grpType.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpType.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpType.Location = new System.Drawing.Point(118, 14);
		this._grpType.Name = "grpType";
		this._grpType.Size = new System.Drawing.Size(268, 78);
		this._grpType.TabIndex = 1;
		this._grpType.TabStop = false;
		this._grpType.Text = "Department";
		this._optAllSort.AutoSize = true;
		this._optAllSort.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optAllSort.ForeColor = System.Drawing.Color.Black;
		this._optAllSort.Location = new System.Drawing.Point(18, 47);
		this._optAllSort.Name = "optAllSort";
		this._optAllSort.Size = new System.Drawing.Size(112, 17);
		this._optAllSort.TabIndex = 2;
		this._optAllSort.Text = "All Department (D)";
		this._optAllSort.UseVisualStyleBackColor = true;
		this._optPerDepartment.AutoSize = true;
		this._optPerDepartment.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optPerDepartment.ForeColor = System.Drawing.Color.Black;
		this._optPerDepartment.Location = new System.Drawing.Point(152, 22);
		this._optPerDepartment.Name = "optPerDepartment";
		this._optPerDepartment.Size = new System.Drawing.Size(100, 17);
		this._optPerDepartment.TabIndex = 1;
		this._optPerDepartment.Text = "Per Department";
		this._optPerDepartment.UseVisualStyleBackColor = true;
		this._optAll.AutoSize = true;
		this._optAll.Checked = true;
		this._optAll.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optAll.ForeColor = System.Drawing.Color.Black;
		this._optAll.Location = new System.Drawing.Point(18, 22);
		this._optAll.Name = "optAll";
		this._optAll.Size = new System.Drawing.Size(110, 17);
		this._optAll.TabIndex = 0;
		this._optAll.TabStop = true;
		this._optAll.Text = "All Department (E)";
		this._optAll.UseVisualStyleBackColor = true;
		this._grpDate.Controls.Add(this._lblToPeriod);
		this._grpDate.Controls.Add(this._nudToMonth);
		this._grpDate.Controls.Add(this._lblYear);
		this._grpDate.Controls.Add(this._nudFromYear);
		this._grpDate.Controls.Add(this._nudFromMonth);
		this._grpDate.Controls.Add(this._lblPeriod);
		this._grpDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpDate.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpDate.Location = new System.Drawing.Point(14, 98);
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
		this._grdAnnual.Location = new System.Drawing.Point(12, 214);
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
		this._pnlProgressBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlProgressBar.Controls.Add(this._prbProgress);
		this._pnlProgressBar.Location = new System.Drawing.Point(54, 150);
		this._pnlProgressBar.Name = "pnlProgressBar";
		this._pnlProgressBar.Size = new System.Drawing.Size(317, 50);
		this._pnlProgressBar.TabIndex = 112;
		this._pnlProgressBar.Visible = false;
		this._prbProgress.Location = new System.Drawing.Point(13, 13);
		this._prbProgress.Name = "prbProgress";
		this._prbProgress.Size = new System.Drawing.Size(289, 23);
		this._prbProgress.TabIndex = 79;
		this._Label1.BackColor = System.Drawing.Color.Transparent;
		this._Label1.Font = new System.Drawing.Font("Tahoma", 6.75f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._Label1.ForeColor = System.Drawing.Color.Black;
		this._Label1.Location = new System.Drawing.Point(12, 315);
		this._Label1.Name = "Label1";
		this._Label1.Size = new System.Drawing.Size(274, 16);
		this._Label1.TabIndex = 113;
		this._Label1.Text = "Note: Current Employment Module will only appear in Official";
		this._Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblNote2.BackColor = System.Drawing.Color.Transparent;
		this._lblNote2.Font = new System.Drawing.Font("Tahoma", 6.75f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNote2.ForeColor = System.Drawing.Color.Black;
		this._lblNote2.Location = new System.Drawing.Point(12, 331);
		this._lblNote2.Name = "lblNote2";
		this._lblNote2.Size = new System.Drawing.Size(274, 16);
		this._lblNote2.TabIndex = 114;
		this._lblNote2.Text = "Note: LWP if include BASIC is included per month";
		this._lblNote2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(424, 355);
		base.Controls.Add(this._lblNote2);
		base.Controls.Add(this._Label1);
		base.Controls.Add(this._pnlType);
		base.Controls.Add(this._grdAnnual);
		base.Controls.Add(this._pnlProgressBar);
		base.Margin = new System.Windows.Forms.Padding(2);
		base.Name = "frmRPBasicSalary";
		base.Controls.SetChildIndex(this._pnlProgressBar, 0);
		base.Controls.SetChildIndex(this._grdAnnual, 0);
		base.Controls.SetChildIndex(this._pnlType, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this._Label1, 0);
		base.Controls.SetChildIndex(this._lblNote2, 0);
		this._pnlType.ResumeLayout(false);
		this._grpEmploymentStatus.ResumeLayout(false);
		this._grpEmploymentStatus.PerformLayout();
		this._grpType.ResumeLayout(false);
		this._grpType.PerformLayout();
		this._grpDate.ResumeLayout(false);
		this._grpDate.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._nudToMonth).EndInit();
		((System.ComponentModel.ISupportInitialize)this._nudFromYear).EndInit();
		((System.ComponentModel.ISupportInitialize)this._nudFromMonth).EndInit();
		((System.ComponentModel.ISupportInitialize)this._grdAnnual).EndInit();
		this._pnlProgressBar.ResumeLayout(false);
		base.ResumeLayout(false);
	}

	private void MonthFill(double dblCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[12];
		myMonthDAGrid = new SqlDataAdapter("SELECT 0 AS current_month, 0 AS employee_code, 0 AS ref_code, 0 AS period_month, '' AS payroll_type, 0.0 AS salary_rate, '' AS salary_rate_type, 0 AS day_type_code, 0.0 AS hour_absent, 0.0 AS hour_attendance, 0.0 AS hour_tardiness, 0.0 AS hour_undertime, 0 AS detail_code, CONVERT(date, '01/01/0001') AS [date], '' AS detail_name, '' AS remark, 0.0 AS amount, 0.0 AS mwe_amount, 0.0 AS cola, 0.0 AS mwe_cola, 0 AS trip_code, '' AS trip_name, 0 AS trip_type_code, '' AS trip_type_name FROM Payroll WHERE ref_code = 0", selectConnection);
		myMonthDAGrid.Fill(myMonthDSGrid, "RPPayroll");
		array[0] = myMonthDSGrid.Tables[0].Columns["current_month"];
		array[1] = myMonthDSGrid.Tables[0].Columns["employee_code"];
		array[2] = myMonthDSGrid.Tables[0].Columns["ref_code"];
		array[3] = myMonthDSGrid.Tables[0].Columns["period_month"];
		array[4] = myMonthDSGrid.Tables[0].Columns["payroll_type"];
		array[5] = myMonthDSGrid.Tables[0].Columns["salary_rate"];
		array[6] = myMonthDSGrid.Tables[0].Columns["salary_rate_type"];
		array[7] = myMonthDSGrid.Tables[0].Columns["day_type_code"];
		array[8] = myMonthDSGrid.Tables[0].Columns["date"];
		array[9] = myMonthDSGrid.Tables[0].Columns["detail_code"];
		array[10] = myMonthDSGrid.Tables[0].Columns["trip_code"];
		array[11] = myMonthDSGrid.Tables[0].Columns["trip_type_code"];
		myMonthDSGrid.Tables[0].PrimaryKey = array;
		DataColumn[] array2 = new DataColumn[12];
		myMonthDAGrid = new SqlDataAdapter("SELECT  0 AS current_month, 0 AS employee_code, 0 AS ref_code, 0 AS period_month, '' AS payroll_type, 0.0 AS salary_rate, '' AS salary_rate_type, 0 AS day_type_code, 0.0 AS hour_absent, 0.0 AS hour_attendance, 0.0 AS hour_tardiness, 0.0 AS hour_undertime, 0 AS detail_code, CONVERT(date, '01/01/0001') AS [date], '' AS detail_name, '' AS remark, 0.0 AS amount, 0.0 AS mwe_amount, 0.0 AS cola, 0.0 AS mwe_cola, 0 AS trip_code, '' AS trip_name, 0 AS trip_type_code, '' AS trip_type_name FROM Payroll WHERE ref_code = 0", selectConnection);
		myMonthDAGrid.Fill(myMonthDSGrid, "RPPayrollAnnual");
		array2[0] = myMonthDSGrid.Tables[1].Columns["current_month"];
		array2[1] = myMonthDSGrid.Tables[1].Columns["employee_code"];
		array2[2] = myMonthDSGrid.Tables[1].Columns["ref_code"];
		array2[3] = myMonthDSGrid.Tables[1].Columns["period_month"];
		array2[4] = myMonthDSGrid.Tables[1].Columns["payroll_type"];
		array2[5] = myMonthDSGrid.Tables[1].Columns["salary_rate"];
		array2[6] = myMonthDSGrid.Tables[1].Columns["salary_rate_type"];
		array2[7] = myMonthDSGrid.Tables[1].Columns["day_type_code"];
		array2[8] = myMonthDSGrid.Tables[1].Columns["date"];
		array2[9] = myMonthDSGrid.Tables[1].Columns["detail_code"];
		array2[10] = myMonthDSGrid.Tables[1].Columns["trip_code"];
		array2[11] = myMonthDSGrid.Tables[1].Columns["trip_type_code"];
		myMonthDSGrid.Tables[1].PrimaryKey = array2;
		DataColumn[] array3 = new DataColumn[1];
		myMonthDAGrid = new SqlDataAdapter("SELECT code, name FROM Day_Type", selectConnection);
		myMonthDAGrid.Fill(myMonthDSGrid, "Day_Type");
		array3[0] = myMonthDSGrid.Tables[2].Columns["code"];
		myMonthDSGrid.Tables[2].PrimaryKey = array3;
		DataColumn[] array4 = new DataColumn[1];
		myMonthDAGrid = new SqlDataAdapter("SELECT code, last_name, first_name, middle_name, suffix, pagibig, philhealth, sss, tin, (SELECT TOP 1 Tax_Status.name FROM Employee_Tax_Status INNER JOIN Tax_Status ON Employee_Tax_Status.tax_status_code = Tax_Status.code WHERE employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeEndSelection) + "' ORDER BY [date] DESC) AS status, alias FROM Employee", selectConnection);
		myMonthDAGrid.Fill(myMonthDSGrid, "Employee");
		array4[0] = myMonthDSGrid.Tables[3].Columns["code"];
		myMonthDSGrid.Tables[3].PrimaryKey = array4;
		DataColumn[] array5 = new DataColumn[5];
		myMonthDAGrid = new SqlDataAdapter("SELECT 0 AS current_month, 0 AS employee_code, 0 AS ref_code, 0 AS benefit_code, CONVERT(date, '01/01/0001') AS [date], '' AS benefit_name, '' AS pay_period, 0.0 AS max_amount, 0.0 AS amount, 0.0 AS mwe_amount FROM Payroll WHERE ref_code = 0", selectConnection);
		myMonthDAGrid.Fill(myMonthDSGrid, "RPPayrollDeMinimis");
		array5[0] = myMonthDSGrid.Tables[4].Columns["current_month"];
		array5[1] = myMonthDSGrid.Tables[4].Columns["employee_code"];
		array5[2] = myMonthDSGrid.Tables[4].Columns["ref_code"];
		array5[3] = myMonthDSGrid.Tables[4].Columns["benefit_code"];
		array5[4] = myMonthDSGrid.Tables[4].Columns["date"];
		myMonthDSGrid.Tables[4].PrimaryKey = array5;
		myMonthDAGrid = new SqlDataAdapter("SELECT 0 AS current_month, 0 AS employee_code, 0 AS ref_code, 0 AS period_month, '' AS payroll_type, 0.0 AS salary_rate, '' AS salary_rate_type, 0 AS day_type_code, 0.0 AS hour_absent, 0.0 AS hour_attendance, 0.0 AS hour_tardiness, 0.0 AS hour_undertime, 0 AS detail_code, CONVERT(date, '01/01/0001') AS [date], '' AS detail_name, '' AS remark, 0.0 AS amount, 0.0 AS mwe_amount, 0.0 AS cola, 0.0 AS mwe_cola, 0 AS trip_code, '' AS trip_name, 0 AS trip_type_code, '' AS trip_type_name FROM Payroll WHERE ref_code = 0", selectConnection);
		myMonthDAGrid.Fill(myMonthDSGrid, "RPPayrollContribution");
		array[0] = myMonthDSGrid.Tables[5].Columns["current_month"];
		array[1] = myMonthDSGrid.Tables[5].Columns["employee_code"];
		array[2] = myMonthDSGrid.Tables[5].Columns["ref_code"];
		array[3] = myMonthDSGrid.Tables[5].Columns["period_month"];
		array[4] = myMonthDSGrid.Tables[5].Columns["payroll_type"];
		array[5] = myMonthDSGrid.Tables[5].Columns["salary_rate"];
		array[6] = myMonthDSGrid.Tables[5].Columns["salary_rate_type"];
		array[7] = myMonthDSGrid.Tables[5].Columns["day_type_code"];
		array[8] = myMonthDSGrid.Tables[5].Columns["date"];
		array[9] = myMonthDSGrid.Tables[5].Columns["detail_code"];
		array[10] = myMonthDSGrid.Tables[5].Columns["trip_code"];
		array[11] = myMonthDSGrid.Tables[5].Columns["trip_type_code"];
		myMonthDSGrid.Tables[5].PrimaryKey = array;
		DataColumn[] array6 = new DataColumn[9];
		myMonthDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS ref_code, 0 AS period_month, '' AS payroll_type, 0.0 AS salary_rate, '' AS salary_rate_type, 0 AS day_type_code, 0.0 AS hour_absent, 0.0 AS hour_attendance, 0.0 AS hour_tardiness, 0.0 AS hour_undertime, 0 AS detail_code, CONVERT(date, '01/01/0001') AS [date], '' AS detail_name, '' AS remark, 0.0 AS amount, 0.0 AS mwe_amount, 0.0 AS cola, 0.0 AS mwe_cola, '' AS MWE FROM Payroll WHERE ref_code = 0", selectConnection);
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

	private void PaymentFill(double dblCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[2];
		myPaymentDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS month, 0.0 AS amount FROM Payroll WHERE ref_code = 0", selectConnection);
		myPaymentDAGrid.Fill(myPaymentDSGrid, "RPBasicSalary");
		array[0] = myPaymentDSGrid.Tables[0].Columns["employee_code"];
		array[1] = myPaymentDSGrid.Tables[0].Columns["month"];
		myPaymentDSGrid.Tables[0].PrimaryKey = array;
		DataColumn[] array2 = new DataColumn[1];
		myPaymentDAGrid = new SqlDataAdapter("SELECT code, last_name, first_name, middle_name, suffix, pagibig, philhealth, sss, tin, (SELECT TOP 1 Tax_Status.name FROM Employee_Tax_Status INNER JOIN Tax_Status ON Employee_Tax_Status.tax_status_code = Tax_Status.code WHERE employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeEndSelection) + "' ORDER BY [date] DESC) AS status, alias, 0 AS no_of_day, '' department FROM Employee", selectConnection);
		myPaymentDAGrid.Fill(myPaymentDSGrid, "Employee");
		array2[0] = myPaymentDSGrid.Tables[1].Columns["code"];
		myPaymentDSGrid.Tables[1].PrimaryKey = array2;
	}

	private void PaymentGridDelete()
	{
		myPaymentDSGrid.Clear();
	}

	private void ComputeEmployeeDepartment()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		_ = new object[2];
		int num = 0;
		string text = "";
		DataTable dataTable = myPaymentDSGrid.Tables["Employee"];
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		DataRow[] array = dataTable.Select();
		foreach (DataRow dataRow in array)
		{
			num = Conversions.ToInteger(dataRow["code"]);
			sqlCommand.CommandText = "SELECT employee_code, department_name FROM (SELECT employee_code, ROW_NUMBER() OVER (PARTITION BY employee_code ORDER BY [date] DESC ) AS ranking, department_code, Department.name AS department_name, [date] FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE employee_code = " + Conversions.ToString(num) + " AND [date] <= '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "') AS Employee_Department WHERE ranking = 1";
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1)));
				dataRow["department"] = text;
			}
			else
			{
				text = "";
			}
			sqlDataReader.Close();
		}
		sqlConnection.Close();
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
		if (optOfficial.Checked)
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
		if (optOfficial.Checked)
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

	public void CheckEmploymentStatus(int intEmployeeCode, DateTime datCurrentMonthStart, DateTime datCurrentMonthEnd, ref bool blnGettingAnnual, ref DateTime datStart, ref DateTime datEnd, ref string strBenefit)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string text = "";
		bool flag = false;
		blnGettingAnnual = false;
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		if (optOfficial.Checked)
		{
			sqlCommand.CommandText = "SELECT start_date, end_date, type FROM Employee_Employment WHERE status = 'O' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [start_date] <= '" + Conversions.ToString(datCurrentMonthEnd) + "' AND end_date >= '" + Conversions.ToString(datCurrentMonthStart) + "'";
		}
		else
		{
			sqlCommand.CommandText = "SELECT start_date, end_date, type FROM Employee_Employment WHERE status = 'U' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [start_date] <= '" + Conversions.ToString(datCurrentMonthEnd) + "' AND end_date >= '" + Conversions.ToString(datCurrentMonthStart) + "'";
		}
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

	private void ComputeBasicSalary13thMonth(int intMonthCounter)
	{
		new SqlConnection(modVariable.strConnection);
		new SqlCommand();
		object[] array = new object[2];
		decimal num = 0m;
		DataTable dataTable = myMonthDSGrid.Tables["RPPayroll"];
		DataRow[] array2 = myMonthDSGrid.Tables["RPPayroll"].DefaultView.ToTable(true, "employee_code").Select();
		foreach (DataRow dataRow in array2)
		{
			num = 0m;
			DataRow[] array3 = dataTable.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("employee_code = ", dataRow["employee_code"]), " AND current_month = "), intMonthCounter), " AND (payroll_type = 'PA' OR payroll_type = 'PAI' OR payroll_type = 'TP')")));
			foreach (DataRow dataRow2 in array3)
			{
				object left = dataRow2["payroll_type"];
				if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left, "PA", TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, "PAI", TextCompare: false))))
				{
					num = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num, dataRow2["amount"]), dataRow2["mwe_amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "TP", TextCompare: false))
				{
					num = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num, dataRow2["amount"]), dataRow2["mwe_amount"]));
				}
			}
			DataTable dataTable2 = myPaymentDSGrid.Tables["RPBasicSalary"];
			array[0] = RuntimeHelpers.GetObjectValue(dataRow["employee_code"]);
			array[1] = intMonthCounter;
			DataRow dataRow3 = dataTable2.Rows.Find(array);
			if (dataRow3 == null)
			{
				dataRow3 = dataTable2.NewRow();
				dataRow3["employee_code"] = RuntimeHelpers.GetObjectValue(dataRow["employee_code"]);
				dataRow3["month"] = intMonthCounter;
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow3["amount"])))
				{
					dataRow3["amount"] = num;
				}
				else
				{
					dataRow3["amount"] = Operators.AddObject(dataRow3["amount"], num);
				}
				dataTable2.Rows.Add(dataRow3);
			}
			else
			{
				Interaction.MsgBox("Call your programmer");
			}
		}
		GetNoofDay();
	}

	private void ComputeCurrentBasic(int intMonthCounter)
	{
		new SqlConnection(modVariable.strConnection);
		new SqlCommand();
		object[] array = new object[2];
		DataRow[] array2 = myPaymentDSGrid.Tables["RPBasicSalary"].DefaultView.ToTable(true, "employee_code").Select();
		foreach (DataRow dataRow in array2)
		{
			DataTable dataTable = myPaymentDSGrid.Tables["RPBasicSalary"];
			array[0] = RuntimeHelpers.GetObjectValue(dataRow["employee_code"]);
			array[1] = intMonthCounter;
			DataRow dataRow2 = dataTable.Rows.Find(array);
			if (dataRow2 == null)
			{
				dataRow2 = dataTable.NewRow();
				dataRow2["employee_code"] = RuntimeHelpers.GetObjectValue(dataRow["employee_code"]);
				dataRow2["month"] = intMonthCounter;
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow2["amount"])))
				{
					dataRow2["amount"] = RuntimeHelpers.GetObjectValue(GetCurrentEmploymentSalary(Conversions.ToInteger(dataRow["employee_code"])));
				}
				else
				{
					dataRow2["amount"] = Operators.AddObject(dataRow2["amount"], GetCurrentEmploymentSalary(Conversions.ToInteger(dataRow["employee_code"])));
				}
				dataTable.Rows.Add(dataRow2);
			}
			else
			{
				Interaction.MsgBox("Call your programmer");
			}
		}
	}

	private object GetCurrentEmploymentSalary(int intEmployeeCode)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT SUM(nt_basic_salary + t_basic_salary) FROM Current_Employment WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + " AND period_year = " + Conversions.ToString(nudFromYear.Value) + " AND period_month BETWEEN " + Conversions.ToString(intSelectedFromMonth) + " AND " + Conversions.ToString(intSelectedToMonth);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		object result;
		if (sqlDataReader.Read())
		{
			result = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)))) ? Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)), "#,##0.00") : ((object)0));
		}
		else
		{
			result = 0;
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	private void ComputeIncludeBasicSalaryLWPBasic(double dblRefCode, int intEmployeeCode, string strName, DateTime datBeginCoverage, DateTime datEndCoverage, string strTableMode)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[12];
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
				array[0] = intGlobeMonthCounter;
				array[1] = intEmployeeCode;
				array[2] = dblRefCode;
				array[3] = num4;
				array[4] = "PAI";
				array[5] = 0;
				array[6] = "";
				array[7] = 0;
				array[8] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
				array[9] = num;
				array[10] = 0;
				array[11] = 0;
				DataRow dataRow = dataTable.Rows.Find(array);
				if (dataRow == null)
				{
					dataRow = dataTable.NewRow();
					dataRow["current_month"] = intGlobeMonthCounter;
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
				array[0] = intGlobeMonthCounter;
				array[1] = intEmployeeCode;
				array[2] = dblRefCode;
				array[3] = num4;
				array[4] = "PAO";
				array[5] = 0;
				array[6] = "";
				array[7] = 0;
				array[8] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
				array[9] = num;
				array[10] = 0;
				array[11] = 0;
				DataRow dataRow = dataTable.Rows.Find(array);
				if (dataRow == null)
				{
					dataRow = dataTable.NewRow();
					dataRow["current_month"] = intGlobeMonthCounter;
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
		string text = "";
		sqlCommand.CommandText = "SELECT leave_include_basic FROM Table_Benefit WHERE [date] <= '" + Conversions.ToString(datEndCoverage) + "' ORDER BY [date] DESC";
		sqlDataReader = sqlCommand.ExecuteReader();
		text = ((!sqlDataReader.Read()) ? "N" : Conversions.ToString(sqlDataReader.GetValue(0)));
		sqlDataReader.Close();
		if (Operators.CompareString(text, "Y", TextCompare: false) == 0)
		{
			decimal num5 = 0m;
			decimal num6 = 0m;
			decimal d = decimal.Divide(GetLeaveWithPayPerMonth(intEmployeeCode, datBeginCoverage, datEndCoverage), 8m);
			num5 = modFunctions.GetCurrentSalaryRate(intEmployeeCode, datEndCoverage);
			num6 = decimal.Multiply(d, num5);
			num = 3;
			value = "Include in Basic Salary";
			array[0] = intGlobeMonthCounter;
			array[1] = intEmployeeCode;
			array[2] = dblRefCode;
			array[3] = num4;
			array[4] = "PAI";
			array[5] = 0;
			array[6] = "";
			array[7] = 0;
			array[8] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
			array[9] = num;
			array[10] = 0;
			array[11] = 0;
			DataRow dataRow = dataTable.Rows.Find(array);
			if (dataRow == null)
			{
				dataRow = dataTable.NewRow();
				dataRow["current_month"] = intGlobeMonthCounter;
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
				dataRow["hour_absent"] = 0;
				dataRow["hour_attendance"] = 0;
				dataRow["amount"] = num6;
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
				dataRow["amount"] = Operators.AddObject(dataRow["amount"], num6);
			}
		}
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
		decimal d = 0m;
		decimal num11 = 0m;
		decimal num12 = 0m;
		decimal num13 = 0m;
		decimal d2 = 0m;
		string companyPeriodSchedule = modFunctions.GetCompanyPeriodSchedule();
		int num14 = modFunctions.GetCompanyMonthlyRateMinimumDay();
		blnPass = true;
		DataTable dataTable = ((Operators.CompareString(strTableMode, "MONTH", TextCompare: false) != 0) ? myMonthDSGrid.Tables["RPPayrollAnnual"] : myMonthDSGrid.Tables["RPPayroll"]);
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		int num15 = 0;
		checked
		{
			int intDayRateCounter = default;
			int intMonthRateCounter = default;
			do
			{
				DateTime dateTime;
				DateTime dateTime2;
				if (num15 == 0)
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
					sqlCommand.CommandText = "SELECT Payroll_Attendance.ref_code, salary, salary_type, eemr, cola, mwe, day_type_code, day_type_rate_value, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM (SELECT ref_code, date_day, salary, salary_type, eemr, cola, mwe, day_type_code,  (SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= Payroll_Attendance.date_day AND Day_Type_Rate_Detail.day_type_code = Payroll_Attendance.day_type_code  ORDER BY [date] DESC) AS day_type_rate_value, [absent], present, tardiness, undertime FROM Payroll_Attendance WHERE Payroll_Attendance.ref_code = " + Conversions.ToString(dblRefCode) + " AND day_type_code = " + Conversions.ToString(1) + " AND date_day BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "') AS Payroll_Attendance INNER JOIN Payroll ON Payroll_Attendance.ref_code = Payroll.ref_code GROUP BY Payroll_Attendance.ref_code, salary, salary_type, eemr, cola, mwe, day_type_code, day_type_rate_value, period_month";
					SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
					if (sqlDataReader.Read())
					{
						do
						{
							num8 = Conversions.ToDecimal(sqlDataReader.GetValue(1));
							text = Conversions.ToString(sqlDataReader.GetValue(2));
							Conversions.ToDecimal(sqlDataReader.GetValue(4));
							text2 = Conversions.ToString(sqlDataReader.GetValue(5));
							num10 = Conversions.ToInteger(sqlDataReader.GetValue(6));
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
							array[0] = intGlobeMonthCounter;
							array[1] = intEmployeeCode;
							array[2] = dblRefCode;
							array[3] = num9;
							array[4] = "PA";
							array[5] = num8;
							array[6] = text;
							array[7] = num10;
							array[8] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
							array[9] = 0;
							array[10] = 0;
							array[11] = 0;
							DataRow dataRow = dataTable.Rows.Find(array);
							if (dataRow == null)
							{
								dataRow = dataTable.NewRow();
								dataRow["current_month"] = intGlobeMonthCounter;
								dataRow["employee_code"] = intEmployeeCode;
								dataRow["ref_code"] = dblRefCode;
								dataRow["period_month"] = num9;
								dataRow["payroll_type"] = "PA";
								dataRow["salary_rate"] = num8;
								dataRow["salary_rate_type"] = text;
								dataRow["day_type_code"] = num10;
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
					int num16 = 0;
					sqlCommand.CommandText = "SELECT [start_date], end_date FROM Employee_Employment WHERE '" + Conversions.ToString(dateTime) + "' <= end_date AND '" + Conversions.ToString(dateTime2) + "' >= [start_date] AND employee_code = " + Conversions.ToString(intEmployeeCode);
					SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
					if (sqlDataReader.Read())
					{
						num16 = ((!Operators.ConditionalCompareObjectLess(sqlDataReader.GetValue(0), dateTime, TextCompare: false)) ? ((int)(DateAndTime.DateDiff(DateInterval.Day, Conversions.ToDate(sqlDataReader.GetValue(0)), Conversions.ToDate(sqlDataReader.GetValue(1))) + 1)) : ((int)(DateAndTime.DateDiff(DateInterval.Day, dateTime, Conversions.ToDate(sqlDataReader.GetValue(1))) + 1)));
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
						d2 = Conversions.ToDecimal(sqlDataReader2.GetValue(0));
						Conversions.ToDecimal(sqlDataReader2.GetValue(1));
					}
					sqlDataReader2.Close();
					sqlCommand2.CommandText = "SELECT Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM Payroll_Attendance INNER JOIN Payroll ON Payroll_Attendance.ref_code = Payroll.ref_code WHERE day_type_code = " + Conversions.ToString(1) + " AND Payroll_Attendance.ref_code = " + Conversions.ToString(dblRefCode) + " AND date_day BETWEEN '" + Strings.Format(dateTime, "MM/dd/yyyy") + "' AND '" + Strings.Format(dateTime2, "MM/dd/yyyy") + "' GROUP BY  Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, period_month";
					sqlDataReader2 = sqlCommand2.ExecuteReader();
					if (sqlDataReader2.Read())
					{
						num8 = Conversions.ToDecimal(sqlDataReader2.GetValue(1));
						text = Conversions.ToString(sqlDataReader2.GetValue(2));
						num12 = Conversions.ToDecimal(sqlDataReader2.GetValue(3));
						text2 = Conversions.ToString(sqlDataReader2.GetValue(4));
						num5 = Conversions.ToDecimal(sqlDataReader2.GetValue(7));
						num4 = Conversions.ToDecimal(sqlDataReader2.GetValue(8));
						num6 = Conversions.ToDecimal(sqlDataReader2.GetValue(9));
						num7 = Conversions.ToDecimal(sqlDataReader2.GetValue(10));
						num9 = Conversions.ToInteger(sqlDataReader2.GetValue(6));
						num10 = 1;
						sqlCommand3.CommandText = "SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= '" + Strings.Format(dateTime2, "MM/dd/yyyy") + "' AND Day_Type_Rate_Detail.day_type_code = " + Conversions.ToString(1) + " ORDER BY [date] DESC";
						SqlDataReader sqlDataReader3 = sqlCommand3.ExecuteReader();
						if (sqlDataReader3.Read())
						{
							d = Conversions.ToDecimal(sqlDataReader3.GetValue(0));
						}
						sqlDataReader3.Close();
						num11 = Conversions.ToDecimal(Strings.Format(decimal.Divide(decimal.Multiply(num8, 12m), num12), "#,###.##"));
						if (!((Operators.CompareString(modVariable.strShareCompanyConnectionName, "Kainitz", TextCompare: false) == 0) | (Operators.CompareString(modVariable.strShareCompanyConnectionName, "Signal", TextCompare: false) == 0)))
						{
							if (DateTime.Compare(dateTime, Conversions.ToDate("02/25/2025")) > 0)
							{
								num13 = ((decimal.Compare(decimal.Divide(num4, 8m), new decimal(num14)) < 0) ? decimal.Multiply(decimal.Multiply(num11, decimal.Divide(num4, 8m)), d) : decimal.Subtract(d2: (decimal.Compare(decimal.Divide(num5, 8m), d2) < 0) ? decimal.Multiply(decimal.Multiply(num11, decimal.Divide(num5, 8m)), d) : decimal.Divide(num8, 2m), d1: decimal.Divide(num8, 2m)));
							}
							else
							{
								num13 = ((num16 < num14) ? decimal.Multiply(decimal.Multiply(num11, decimal.Divide(num4, 8m)), d) : decimal.Subtract(d2: (decimal.Compare(decimal.Divide(num5, 8m), d2) < 0) ? decimal.Multiply(decimal.Multiply(num11, decimal.Divide(num5, 8m)), d) : decimal.Divide(num8, 2m), d1: decimal.Divide(num8, 2m)));
							}
						}
						else if (DateTime.Compare(dateTime, Conversions.ToDate("05/25/2025")) > 0)
						{
							num13 = ((decimal.Compare(decimal.Divide(num4, 8m), new decimal(num14)) < 0) ? decimal.Multiply(decimal.Multiply(num11, decimal.Divide(num4, 8m)), d) : decimal.Subtract(d2: (decimal.Compare(decimal.Divide(num5, 8m), d2) < 0) ? decimal.Multiply(decimal.Multiply(num11, decimal.Divide(num5, 8m)), d) : decimal.Divide(num8, 2m), d1: decimal.Divide(num8, 2m)));
						}
						else
						{
							num14 = 11;
							num13 = ((num16 < num14) ? decimal.Multiply(decimal.Multiply(num11, decimal.Divide(num4, 8m)), d) : decimal.Subtract(d2: (decimal.Compare(decimal.Divide(num5, 8m), d2) < 0) ? decimal.Multiply(decimal.Multiply(num11, decimal.Divide(num5, 8m)), d) : decimal.Divide(num8, 2m), d1: decimal.Divide(num8, 2m)));
						}
						if (Operators.CompareString(text2, "Y", TextCompare: false) != 0)
						{
							if (Operators.CompareString(text2, "N", TextCompare: false) == 0)
							{
								num2 = num13;
								num3 = 0m;
							}
						}
						else
						{
							num2 = 0m;
							num3 = num13;
						}
						array[0] = intGlobeMonthCounter;
						array[1] = intEmployeeCode;
						array[2] = dblRefCode;
						array[3] = num9;
						array[4] = "PA";
						array[5] = num8;
						array[6] = text;
						array[7] = num10;
						array[8] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
						array[9] = 0;
						array[10] = 0;
						array[11] = 0;
						DataRow dataRow = dataTable.Rows.Find(array);
						if (dataRow == null)
						{
							dataRow = dataTable.NewRow();
							dataRow["current_month"] = intGlobeMonthCounter;
							dataRow["employee_code"] = intEmployeeCode;
							dataRow["ref_code"] = dblRefCode;
							dataRow["period_month"] = num9;
							dataRow["payroll_type"] = "PA";
							dataRow["salary_rate"] = num8;
							dataRow["salary_rate_type"] = text;
							dataRow["day_type_code"] = num10;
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
					sqlConnection2.Close();
				}
				else
				{
					sqlCommand2.Connection = sqlConnection2;
					sqlConnection2.Open();
					sqlCommand.CommandText = "SELECT * FROM (SELECT employee_code, [date] AS from_date, CASE WHEN LEAD ([date]) OVER (PARTITION BY employee_code ORDER BY [date]) IS NULL THEN '12/31/9999' ELSE DATEADD(DAY, -1, LEAD ([date]) OVER (PARTITION BY employee_code ORDER BY [date])) END  AS to_date, [type] FROM Employee_Salary_Rate) AS Employee_Salary_Rate WHERE '" + Conversions.ToString(dateTime) + "' <= to_date AND '" + Conversions.ToString(dateTime2) + "' >= from_date AND employee_code = " + Conversions.ToString(intEmployeeCode);
					SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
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
								num12 = Conversions.ToDecimal(sqlDataReader2.GetValue(3));
								text2 = Conversions.ToString(sqlDataReader2.GetValue(4));
								num5 = Conversions.ToDecimal(sqlDataReader2.GetValue(7));
								num4 = Conversions.ToDecimal(sqlDataReader2.GetValue(8));
								num6 = Conversions.ToDecimal(sqlDataReader2.GetValue(9));
								num7 = Conversions.ToDecimal(sqlDataReader2.GetValue(10));
								num9 = Conversions.ToInteger(sqlDataReader2.GetValue(6));
								num10 = 1;
								sqlCommand3.CommandText = "SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= '" + Strings.Format(dateTime4, "MM/dd/yyyy") + "' AND Day_Type_Rate_Detail.day_type_code = " + Conversions.ToString(1) + " ORDER BY [date] DESC";
								SqlDataReader sqlDataReader3 = sqlCommand3.ExecuteReader();
								if (sqlDataReader3.Read())
								{
									d = Conversions.ToDecimal(sqlDataReader3.GetValue(0));
								}
								sqlDataReader3.Close();
								num11 = Conversions.ToDecimal(Strings.Format(decimal.Divide(decimal.Multiply(num8, 12m), num12), "#,###.##"));
								num13 = decimal.Multiply(decimal.Multiply(num11, decimal.Divide(num4, 8m)), d);
								if (Operators.CompareString(text2, "Y", TextCompare: false) != 0)
								{
									if (Operators.CompareString(text2, "N", TextCompare: false) == 0)
									{
										num2 = num13;
										num3 = 0m;
									}
								}
								else
								{
									num2 = 0m;
									num3 = num13;
								}
								array[0] = intGlobeMonthCounter;
								array[1] = intEmployeeCode;
								array[2] = dblRefCode;
								array[3] = num9;
								array[4] = "PA";
								array[5] = num8;
								array[6] = text;
								array[7] = num10;
								array[8] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
								array[9] = 0;
								array[10] = 0;
								array[11] = 0;
								DataRow dataRow = dataTable.Rows.Find(array);
								if (dataRow == null)
								{
									dataRow = dataTable.NewRow();
									dataRow["current_month"] = intGlobeMonthCounter;
									dataRow["employee_code"] = intEmployeeCode;
									dataRow["ref_code"] = dblRefCode;
									dataRow["period_month"] = num9;
									dataRow["payroll_type"] = "PA";
									dataRow["salary_rate"] = num8;
									dataRow["salary_rate_type"] = text;
									dataRow["day_type_code"] = num10;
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
					if (intDayRateCounter > 0)
					{
						sqlCommand.CommandText = "SELECT Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM (SELECT ref_code, date_day, salary, salary_type, eemr, mwe, day_type_code,  (SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= Payroll_Attendance.date_day AND Day_Type_Rate_Detail.day_type_code = Payroll_Attendance.day_type_code  ORDER BY [date] DESC) AS day_type_rate_value, [absent], present, tardiness, undertime FROM Payroll_Attendance WHERE ref_code = " + Conversions.ToString(dblRefCode) + " AND salary_type = 'D' AND day_type_code = " + Conversions.ToString(1) + " AND date_day BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "') AS Payroll_Attendance INNER JOIN Payroll ON Payroll_Attendance.ref_code = Payroll.ref_code GROUP BY Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month";
						sqlDataReader = sqlCommand.ExecuteReader();
						if (sqlDataReader.Read())
						{
							do
							{
								num8 = Conversions.ToDecimal(sqlDataReader.GetValue(1));
								text = Conversions.ToString(sqlDataReader.GetValue(2));
								text2 = Conversions.ToString(sqlDataReader.GetValue(4));
								num10 = Conversions.ToInteger(sqlDataReader.GetValue(5));
								d = Conversions.ToDecimal(sqlDataReader.GetValue(6));
								num4 = Conversions.ToDecimal(sqlDataReader.GetValue(9));
								num6 = Conversions.ToDecimal(sqlDataReader.GetValue(10));
								num7 = Conversions.ToDecimal(sqlDataReader.GetValue(11));
								num9 = Conversions.ToInteger(sqlDataReader.GetValue(7));
								num13 = decimal.Multiply(decimal.Multiply(num8, decimal.Divide(num4, 8m)), d);
								if (Operators.CompareString(text2, "Y", TextCompare: false) != 0)
								{
									if (Operators.CompareString(text2, "N", TextCompare: false) == 0)
									{
										num2 = num13;
										num3 = 0m;
									}
								}
								else
								{
									num2 = 0m;
									num3 = num13;
								}
								array[0] = intGlobeMonthCounter;
								array[1] = intEmployeeCode;
								array[2] = dblRefCode;
								array[3] = num9;
								array[4] = "PA";
								array[5] = num8;
								array[6] = text;
								array[7] = num10;
								array[8] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
								array[9] = 0;
								array[10] = 0;
								array[11] = 0;
								DataRow dataRow = dataTable.Rows.Find(array);
								if (dataRow == null)
								{
									dataRow = dataTable.NewRow();
									dataRow["current_month"] = intGlobeMonthCounter;
									dataRow["employee_code"] = intEmployeeCode;
									dataRow["ref_code"] = dblRefCode;
									dataRow["period_month"] = num9;
									dataRow["payroll_type"] = "PA";
									dataRow["salary_rate"] = num8;
									dataRow["salary_rate_type"] = text;
									dataRow["day_type_code"] = num10;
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
					sqlConnection2.Close();
				}
				sqlConnection3.Close();
				num15++;
			}
			while (num15 <= 1);
			sqlConnection.Close();
		}
	}

	private void ComputeTrip(double dblRefCode, int intEmployeeCode, string strName, DateTime datBeginCoverage, DateTime datEndCoverage, string strTableMode)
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
					array[0] = intGlobeMonthCounter;
					array[1] = intEmployeeCode;
					array[2] = dblRefCode;
					array[3] = num15;
					array[4] = text5;
					array[5] = num10;
					array[6] = "TP";
					array[7] = 0;
					array[8] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
					array[9] = 0;
					array[10] = num;
					array[11] = num16;
					DataRow dataRow2 = dataTable2.Rows.Find(array);
					if (dataRow2 == null)
					{
						dataRow2 = dataTable2.NewRow();
						dataRow2["current_month"] = intGlobeMonthCounter;
						dataRow2["employee_code"] = intEmployeeCode;
						dataRow2["ref_code"] = dblRefCode;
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

	private decimal GetLeaveWithPay(int intEmployeeCode, DateTime datCurrentMonthStart, DateTime datCurrentMonthEnd)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT start_date, end_date, type FROM Employee_Employment WHERE status = 'O' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [start_date] <= '" + Conversions.ToString(datCurrentMonthEnd) + "' AND end_date >= '" + Conversions.ToString(datCurrentMonthStart) + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		DateTime dateTime;
		DateTime dateTime2;
		if (sqlDataReader.Read())
		{
			dateTime = Conversions.ToDate(sqlDataReader.GetValue(0));
			dateTime2 = Conversions.ToDate(sqlDataReader.GetValue(1));
		}
		else
		{
			dateTime = new DateTime(1, 1, 1);
			dateTime2 = new DateTime(1, 1, 1);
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
		if (DateTime.Compare(dateTime, dateTime3) < 0)
		{
			dateTime = dateTime3;
		}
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

	private decimal GetLeaveWithPayPerMonth(int intEmployeeCode, DateTime datCurrentMonthStart, DateTime datCurrentMonthEnd)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT start_date, end_date, type FROM Employee_Employment WHERE status = 'O' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [start_date] <= '" + Conversions.ToString(datCurrentMonthEnd) + "' AND end_date >= '" + Conversions.ToString(datCurrentMonthStart) + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		DateTime t;
		DateTime t2;
		if (sqlDataReader.Read())
		{
			t = Conversions.ToDate(sqlDataReader.GetValue(0));
			t2 = Conversions.ToDate(sqlDataReader.GetValue(1));
		}
		else
		{
			t = new DateTime(1, 1, 1);
			t2 = new DateTime(1, 1, 1);
		}
		sqlDataReader.Close();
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
		if (DateTime.Compare(t, dateTime) < 0)
		{
			t = dateTime;
		}
		if (DateTime.Compare(t2, dateTime2) > 0)
		{
			t2 = dateTime2;
		}
		sqlCommand.CommandText = "SELECT SUM(leave_hour) AS leave_hour FROM Payroll_Leave WHERE benefit_code = " + Conversions.ToString(1) + " AND leave_with_pay = 'Y' AND date_day BETWEEN  '" + Strings.Format(datCurrentMonthStart, "MM/dd/yyyy") + "' AND '" + Strings.Format(datCurrentMonthEnd, "MM/dd/yyyy") + "' AND ref_code in (SELECT ref_code FROM Payroll WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + ") GROUP BY benefit_code";
		sqlDataReader = sqlCommand.ExecuteReader();
		decimal result = ((!sqlDataReader.Read()) ? 0m : Conversions.ToDecimal(sqlDataReader.GetValue(0)));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	private void GetNoofDay()
	{
		DataRow[] array = myPaymentDSGrid.Tables["Employee"].Select("");
		foreach (DataRow dataRow in array)
		{
			dataRow["no_of_day"] = CheckEmploymentDayCalendarYear(Conversions.ToInteger(dataRow["code"]), datCalendarBeginning, datCalendarEnding);
		}
	}

	private void OffComputeDeduction(double dblRefCode, int intEmployeeCode, string strName, DateTime datBeginCoverage, DateTime datEndCoverage, string strTableMode, string strComputeMode)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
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
		decimal num49 = 0m;
		int num50 = 0;
		DataTable dataTable;
		if (Operators.CompareString(strComputeMode, "ANNUAL", TextCompare: false) == 0)
		{
			dataTable = myMonthDSGrid.Tables["RPPayrollAnnual"];
			DataRow[] array2 = dataTable.Select("current_month = " + Conversions.ToString(intGlobeMonthCounter) + " AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND payroll_type <> 'D'");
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
		}
		dataTable = ((Operators.CompareString(strTableMode, "MONTH", TextCompare: false) != 0) ? myMonthDSGrid.Tables["RPPayrollAnnual"] : myMonthDSGrid.Tables["RPPayroll"]);
		DataRow[] array3 = dataTable.Select("current_month = " + Conversions.ToString(intGlobeMonthCounter) + " AND ref_code = " + Conversions.ToString(dblRefCode) + " AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND payroll_type <> 'D'");
		foreach (DataRow dataRow in array3)
		{
			num50 = Conversions.ToInteger(dataRow["period_month"]);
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
		if (Operators.CompareString(strComputeMode, "ANNUAL", TextCompare: false) == 0)
		{
			dataTable = myMonthDSGrid.Tables["RPPayrollDeMinimis"];
			sqlCommand.Connection = sqlConnection;
			sqlConnection.Open();
			sqlCommand.CommandText = "SELECT Benefit.code FROM Benefit WHERE [type] = 'D'";
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				decimal num51 = default;
				decimal num52 = default;
				do
				{
					DataRow[] array4 = dataTable.Select(Conversions.ToString(Operators.ConcatenateObject("current_month = " + Conversions.ToString(intGlobeMonthCounter) + " AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND benefit_code = ", sqlDataReader.GetValue(0))));
					string text = "";
					DataRow[] array5 = array4;
					foreach (DataRow dataRow in array5)
					{
						if (Operators.CompareString(text, "", TextCompare: false) == 0)
						{
							text = Conversions.ToString(dataRow["pay_period"]);
						}
						num51 = Conversions.ToDecimal(dataRow["max_amount"]);
						object left3 = dataRow["pay_period"];
						if (Operators.ConditionalCompareObjectEqual(left3, "D", TextCompare: false))
						{
							if (Operators.ConditionalCompareObjectGreater(dataRow["amount"], num51, TextCompare: false))
							{
								num9 = decimal.Add(num9, num51);
								num7 = Conversions.ToDecimal(Operators.AddObject(num7, Operators.SubtractObject(dataRow["amount"], num51)));
							}
							else
							{
								num9 = Conversions.ToDecimal(Operators.AddObject(num9, dataRow["amount"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left3, "M", TextCompare: false))
						{
							num52 = Conversions.ToDecimal(Operators.AddObject(num52, dataRow["amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left3, "Y", TextCompare: false))
						{
							if (Operators.CompareString(strComputeMode, "ANNUAL", TextCompare: false) == 0)
							{
								num52 = Conversions.ToDecimal(Operators.AddObject(num52, dataRow["amount"]));
							}
							else
							{
								num9 = Conversions.ToDecimal(Operators.AddObject(num9, dataRow["amount"]));
							}
						}
						else
						{
							num9 = Conversions.ToDecimal(Operators.AddObject(num9, dataRow["amount"]));
						}
						num10 = Conversions.ToDecimal(Operators.AddObject(num10, dataRow["mwe_amount"]));
					}
					switch (text)
					{
					case "M":
						if (decimal.Compare(num52, num51) > 0)
						{
							num9 = decimal.Add(num9, num51);
							num7 = decimal.Add(num7, decimal.Subtract(num52, num51));
						}
						else
						{
							num9 = decimal.Add(num9, num52);
						}
						break;
					case "Y":
						if (Operators.CompareString(strComputeMode, "ANNUAL", TextCompare: false) == 0)
						{
							if (decimal.Compare(num52, num51) > 0)
							{
								num9 = decimal.Add(num9, num51);
								num7 = decimal.Add(num7, decimal.Subtract(num52, num51));
							}
							else
							{
								num9 = decimal.Add(num9, num52);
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
		num48 = 0m;
		num47 = 0m;
		num49 = 0m;
		if (Operators.CompareString(strComputeMode, "ANNUAL", TextCompare: false) == 0)
		{
			num21 = decimal.Add(num21, num);
			num33 = decimal.Add(num33, num15);
			num31 = decimal.Add(num31, num13);
			num41 = decimal.Add(num41, num47);
			num42 = decimal.Add(num42, num48);
			num43 = decimal.Add(num43, num49);
			if (blnGlobeTaxDue)
			{
				blnGlobeTaxDue = true;
			}
			bool flag = false;
			decimal num53 = CheckEmploymentDayCalendarYear(intEmployeeCode, datBeginCoverage, datEndCoverage);
			if (decimal.Compare(num53, 365m) > 0)
			{
				num53 = 365m;
			}
			intGlobeAnnualEmployeeEmploymentCalendarYearDays = Convert.ToInt32(decimal.Add(new decimal(intGlobeAnnualEmployeeEmploymentCalendarYearDays), num53));
			if (intGlobeAnnualEmployeeEmploymentCalendarYearDays >= 30)
			{
				flag = true;
			}
			if (flag)
			{
				num45 = Conversions.ToDecimal(Strings.Format(decimal.Divide(decimal.Add(decimal.Add(decimal.Add(num, num2), num39), num40), 12m), "#,##0.00"));
				if (decimal.Compare(num45, decGlobePrintedFor13thMonth) > 0)
				{
					num46 = decimal.Subtract(num45, decGlobePrintedFor13thMonth);
					decGlobePrintedFor13thMonth = decimal.Add(decGlobePrintedFor13thMonth, decimal.Subtract(num45, decGlobePrintedFor13thMonth));
				}
				if (Operators.CompareString(modVariable.strShareCompanyConnectionName, "Kainitz", TextCompare: false) == 0 && datEndCoverage.Year == 2023)
				{
					if ((uint)(intEmployeeCode - 8) <= 1u || (uint)(intEmployeeCode - 17) <= 2u || intEmployeeCode == 46)
					{
						num46 = 0m;
						decGlobePrintedFor13thMonth = 0m;
					}
				}
			}
		}
		sqlConnection.Close();
		dataTable = ((Operators.CompareString(strTableMode, "MONTH", TextCompare: false) != 0) ? myMonthDSGrid.Tables["RPPayrollAnnual"] : myMonthDSGrid.Tables["RPPayroll"]);
		if (decimal.Compare(num46, 0m) > 0 && Operators.CompareString(strComputeMode, "ANNUAL", TextCompare: false) == 0)
		{
			array[0] = intGlobeMonthCounter;
			array[1] = intEmployeeCode;
			array[2] = dblRefCode;
			array[3] = num50;
			array[4] = "13";
			array[5] = 0;
			array[6] = "";
			array[7] = 0;
			array[8] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
			array[9] = 1;
			array[10] = 0;
			array[11] = 0;
			DataRow dataRow = dataTable.Rows.Find(array);
			if (dataRow == null)
			{
				dataRow = dataTable.NewRow();
				dataRow["current_month"] = intGlobeMonthCounter;
				dataRow["employee_code"] = intEmployeeCode;
				dataRow["ref_code"] = dblRefCode;
				dataRow["period_month"] = num50;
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
			else
			{
				modMessages.ItemInError();
			}
		}
	}

	private void OffComputeIncludeBasicSalary(double dblRefCode, int intEmployeeCode, string strName, DateTime datBeginCoverage, DateTime datEndCoverage, string strTableMode)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[12];
		int num = 0;
		string text = "";
		decimal num2 = 0m;
		decimal num3 = 0m;
		int num4 = 0;
		DataTable dataTable = ((Operators.CompareString(strTableMode, "MONTH", TextCompare: false) != 0) ? myMonthDSGrid.Tables["RPPayrollAnnual"] : myMonthDSGrid.Tables["RPPayroll"]);
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT period_month FROM Off_Payroll INNER JOIN Off_Payroll_Adjustment ON Off_Payroll.ref_code = Off_Payroll_Adjustment.ref_code WHERE Off_Payroll_Adjustment.ref_code = " + Conversions.ToString(dblRefCode) + " AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND (Off_Payroll_Adjustment.adjustment_code = 3 OR Off_Payroll_Adjustment.adjustment_code = 4)";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			num4 = Conversions.ToInteger(sqlDataReader.GetValue(0));
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT adjustment_code, SUM(amount) AS amount FROM Off_Payroll_Adjustment INNER JOIN Off_Payroll ON Off_Payroll_Adjustment.ref_code = Off_Payroll.ref_code WHERE Off_Payroll_Adjustment.ref_code = " + Conversions.ToString(dblRefCode) + " AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND (Off_Payroll_Adjustment.adjustment_code = 3 OR Off_Payroll_Adjustment.adjustment_code = 4)  GROUP BY Off_Payroll_Adjustment.ref_code, adjustment_code";
		sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			do
			{
				num = Conversions.ToInteger(sqlDataReader.GetValue(0));
				if (num == 3)
				{
					text = "Include in Basic Salary";
					num2 = Conversions.ToDecimal(sqlDataReader.GetValue(1));
					num3 = 0m;
				}
				else
				{
					text = "Include in Basic Salary MWE";
					num2 = 0m;
					num3 = Conversions.ToDecimal(sqlDataReader.GetValue(1));
				}
				array[0] = intGlobeMonthCounter;
				array[1] = intEmployeeCode;
				array[2] = dblRefCode;
				array[3] = num4;
				array[4] = "PAI";
				array[5] = 0;
				array[6] = "";
				array[7] = 0;
				array[8] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
				array[9] = num;
				array[10] = 0;
				array[11] = 0;
				DataRow dataRow = dataTable.Rows.Find(array);
				if (dataRow == null)
				{
					dataRow = dataTable.NewRow();
					dataRow["current_month"] = intGlobeMonthCounter;
					dataRow["employee_code"] = intEmployeeCode;
					dataRow["ref_code"] = dblRefCode;
					dataRow["period_month"] = num4;
					dataRow["payroll_type"] = "PAI";
					dataRow["salary_rate"] = 0;
					dataRow["salary_rate_type"] = "";
					dataRow["day_type_code"] = 0;
					dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
					dataRow["detail_code"] = num;
					dataRow["detail_name"] = text;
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
					dataRow["cola"] = Operators.AddObject(dataRow["cola"], num2);
					dataRow["mwe_cola"] = Operators.AddObject(dataRow["mwe_cola"], num3);
				}
			}
			while (sqlDataReader.Read());
		}
		sqlDataReader.Close();
		sqlConnection.Close();
	}

	private void OffComputePayroll(double dblRefCode, int intEmployeeCode, string strName, DateTime datBeginCoverage, DateTime datEndCoverage, string strTableMode)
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
		decimal d = 0m;
		decimal num11 = 0m;
		decimal num12 = 0m;
		decimal num13 = 0m;
		decimal d2 = 0m;
		string companyPeriodSchedule = modFunctions.GetCompanyPeriodSchedule();
		blnPass = true;
		DataTable dataTable = ((Operators.CompareString(strTableMode, "MONTH", TextCompare: false) != 0) ? myMonthDSGrid.Tables["RPPayrollAnnual"] : myMonthDSGrid.Tables["RPPayroll"]);
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		int num14 = 0;
		int intDayRateCounter = default;
		int intMonthRateCounter = default;
		do
		{
			DateTime dateTime;
			DateTime dateTime2;
			if (num14 == 0)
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
				sqlCommand.CommandText = "SELECT Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, cola, mwe, day_type_code, day_type_rate_value, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM (SELECT ref_code, date_day, salary, salary_type, eemr, cola, mwe, day_type_code,  (SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= Off_Payroll_Attendance.date_day AND Day_Type_Rate_Detail.day_type_code = Off_Payroll_Attendance.day_type_code  ORDER BY [date] DESC) AS day_type_rate_value, [absent], present, tardiness, undertime FROM Off_Payroll_Attendance WHERE Off_Payroll_Attendance.ref_code = " + Conversions.ToString(dblRefCode) + " AND day_type_code = " + Conversions.ToString(1) + " AND date_day BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "') AS Off_Payroll_Attendance INNER JOIN Off_Payroll ON Off_Payroll_Attendance.ref_code = Off_Payroll.ref_code GROUP BY Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, cola, mwe, day_type_code, day_type_rate_value, period_month";
				SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					do
					{
						num8 = Conversions.ToDecimal(sqlDataReader.GetValue(1));
						text = Conversions.ToString(sqlDataReader.GetValue(2));
						Conversions.ToDecimal(sqlDataReader.GetValue(4));
						text2 = Conversions.ToString(sqlDataReader.GetValue(5));
						num10 = Conversions.ToInteger(sqlDataReader.GetValue(6));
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
						array[0] = intGlobeMonthCounter;
						array[1] = intEmployeeCode;
						array[2] = dblRefCode;
						array[3] = num9;
						array[4] = "PA";
						array[5] = num8;
						array[6] = text;
						array[7] = num10;
						array[8] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
						array[9] = 0;
						array[10] = 0;
						array[11] = 0;
						DataRow dataRow = dataTable.Rows.Find(array);
						if (dataRow == null)
						{
							dataRow = dataTable.NewRow();
							dataRow["current_month"] = intGlobeMonthCounter;
							dataRow["employee_code"] = intEmployeeCode;
							dataRow["ref_code"] = dblRefCode;
							dataRow["period_month"] = num9;
							dataRow["payroll_type"] = "PA";
							dataRow["salary_rate"] = num8;
							dataRow["salary_rate_type"] = text;
							dataRow["day_type_code"] = num10;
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
				sqlCommand.CommandText = "SELECT COUNT(*) FROM (SELECT employee_code, [date] AS from_date, CASE WHEN LEAD ([date]) OVER (PARTITION BY employee_code ORDER BY [date]) IS NULL THEN '12/31/9999' ELSE DATEADD(DAY, -1, LEAD ([date]) OVER (PARTITION BY employee_code ORDER BY [date])) END  AS to_date, [type] FROM Employee_Salary_Rate) AS Employee_Salary_Rate WHERE '" + Conversions.ToString(dateTime) + "' <= to_date AND '" + Conversions.ToString(dateTime2) + "' >= from_date AND employee_code = " + Conversions.ToString(intEmployeeCode);
				SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					Conversions.ToInteger(sqlDataReader.GetValue(0));
				}
				sqlDataReader.Close();
				sqlCommand2.Connection = sqlConnection2;
				sqlConnection2.Open();
				sqlCommand2.CommandText = "SELECT first_half, second_half FROM Off_Payroll WHERE ref_code = " + Conversions.ToString(dblRefCode);
				SqlDataReader sqlDataReader2 = sqlCommand2.ExecuteReader();
				if (sqlDataReader2.Read())
				{
					d2 = Conversions.ToDecimal(sqlDataReader2.GetValue(0));
					Conversions.ToDecimal(sqlDataReader2.GetValue(1));
				}
				sqlDataReader2.Close();
				sqlCommand2.CommandText = "SELECT Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM Off_Payroll_Attendance INNER JOIN Off_Payroll ON Off_Payroll_Attendance.ref_code = Off_Payroll.ref_code WHERE day_type_code = " + Conversions.ToString(1) + " AND Off_Payroll_Attendance.ref_code = " + Conversions.ToString(dblRefCode) + " AND date_day BETWEEN '" + Strings.Format(dateTime, "MM/dd/yyyy") + "' AND '" + Strings.Format(dateTime2, "MM/dd/yyyy") + "' GROUP BY  Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, period_month";
				sqlDataReader2 = sqlCommand2.ExecuteReader();
				if (sqlDataReader2.Read())
				{
					num8 = Conversions.ToDecimal(sqlDataReader2.GetValue(1));
					text = Conversions.ToString(sqlDataReader2.GetValue(2));
					num12 = Conversions.ToDecimal(sqlDataReader2.GetValue(3));
					text2 = Conversions.ToString(sqlDataReader2.GetValue(4));
					num5 = Conversions.ToDecimal(sqlDataReader2.GetValue(7));
					num4 = Conversions.ToDecimal(sqlDataReader2.GetValue(8));
					num6 = Conversions.ToDecimal(sqlDataReader2.GetValue(9));
					num7 = Conversions.ToDecimal(sqlDataReader2.GetValue(10));
					num9 = Conversions.ToInteger(sqlDataReader2.GetValue(6));
					num10 = 1;
					sqlCommand3.CommandText = "SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= '" + Strings.Format(dateTime2, "MM/dd/yyyy") + "' AND Day_Type_Rate_Detail.day_type_code = " + Conversions.ToString(1) + " ORDER BY [date] DESC";
					SqlDataReader sqlDataReader3 = sqlCommand3.ExecuteReader();
					if (sqlDataReader3.Read())
					{
						d = Conversions.ToDecimal(sqlDataReader3.GetValue(0));
					}
					sqlDataReader3.Close();
					num11 = Conversions.ToDecimal(Strings.Format(decimal.Divide(decimal.Multiply(num8, 12m), num12), "#,###.##"));
					num13 = decimal.Subtract(d2: (decimal.Compare(decimal.Divide(num5, 8m), d2) < 0) ? decimal.Multiply(decimal.Multiply(num11, decimal.Divide(num5, 8m)), d) : decimal.Divide(num8, 2m), d1: decimal.Divide(num8, 2m));
					if (Operators.CompareString(text2, "Y", TextCompare: false) != 0)
					{
						if (Operators.CompareString(text2, "N", TextCompare: false) == 0)
						{
							num2 = num13;
							num3 = 0m;
						}
					}
					else
					{
						num2 = 0m;
						num3 = num13;
					}
					array[0] = intGlobeMonthCounter;
					array[1] = intEmployeeCode;
					array[2] = dblRefCode;
					array[3] = num9;
					array[4] = "PA";
					array[5] = num8;
					array[6] = text;
					array[7] = num10;
					array[8] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
					array[9] = 0;
					array[10] = 0;
					array[11] = 0;
					DataRow dataRow = dataTable.Rows.Find(array);
					if (dataRow == null)
					{
						dataRow = dataTable.NewRow();
						dataRow["current_month"] = intGlobeMonthCounter;
						dataRow["employee_code"] = intEmployeeCode;
						dataRow["ref_code"] = dblRefCode;
						dataRow["period_month"] = num9;
						dataRow["payroll_type"] = "PA";
						dataRow["salary_rate"] = num8;
						dataRow["salary_rate_type"] = text;
						dataRow["day_type_code"] = num10;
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
				sqlConnection2.Close();
			}
			else
			{
				sqlCommand2.Connection = sqlConnection2;
				sqlConnection2.Open();
				sqlCommand.CommandText = "SELECT * FROM (SELECT employee_code, [date] AS from_date, CASE WHEN LEAD ([date]) OVER (PARTITION BY employee_code ORDER BY [date]) IS NULL THEN '12/31/9999' ELSE DATEADD(DAY, -1, LEAD ([date]) OVER (PARTITION BY employee_code ORDER BY [date])) END  AS to_date, [type] FROM Employee_Salary_Rate) AS Employee_Salary_Rate WHERE '" + Conversions.ToString(dateTime) + "' <= to_date AND '" + Conversions.ToString(dateTime2) + "' >= from_date AND employee_code = " + Conversions.ToString(intEmployeeCode);
				SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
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
						sqlCommand2.CommandText = "SELECT Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM Off_Payroll_Attendance INNER JOIN Off_Payroll ON Off_Payroll_Attendance.ref_code = Off_Payroll.ref_code WHERE date_day BETWEEN '" + Strings.Format(dateTime3, "MM/dd/yyyy") + "' AND '" + Strings.Format(dateTime4, "MM/dd/yyyy") + "' AND day_type_code = " + Conversions.ToString(1) + " AND Off_Payroll.ref_code = " + Conversions.ToString(dblRefCode) + " AND salary_type = 'M' GROUP BY Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, period_month";
						SqlDataReader sqlDataReader2 = sqlCommand2.ExecuteReader();
						if (sqlDataReader2.Read())
						{
							num8 = Conversions.ToDecimal(sqlDataReader2.GetValue(1));
							text = Conversions.ToString(sqlDataReader2.GetValue(2));
							num12 = Conversions.ToDecimal(sqlDataReader2.GetValue(3));
							text2 = Conversions.ToString(sqlDataReader2.GetValue(4));
							num5 = Conversions.ToDecimal(sqlDataReader2.GetValue(7));
							num4 = Conversions.ToDecimal(sqlDataReader2.GetValue(8));
							num6 = Conversions.ToDecimal(sqlDataReader2.GetValue(9));
							num7 = Conversions.ToDecimal(sqlDataReader2.GetValue(10));
							num9 = Conversions.ToInteger(sqlDataReader2.GetValue(6));
							num10 = 1;
							sqlCommand3.CommandText = "SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= '" + Strings.Format(dateTime4, "MM/dd/yyyy") + "' AND Day_Type_Rate_Detail.day_type_code = " + Conversions.ToString(1) + " ORDER BY [date] DESC";
							SqlDataReader sqlDataReader3 = sqlCommand3.ExecuteReader();
							if (sqlDataReader3.Read())
							{
								d = Conversions.ToDecimal(sqlDataReader3.GetValue(0));
							}
							sqlDataReader3.Close();
							num11 = Conversions.ToDecimal(Strings.Format(decimal.Divide(decimal.Multiply(num8, 12m), num12), "#,###.##"));
							num13 = decimal.Multiply(decimal.Multiply(num11, decimal.Divide(num4, 8m)), d);
							if (Operators.CompareString(text2, "Y", TextCompare: false) != 0)
							{
								if (Operators.CompareString(text2, "N", TextCompare: false) == 0)
								{
									num2 = num13;
									num3 = 0m;
								}
							}
							else
							{
								num2 = 0m;
								num3 = num13;
							}
							array[0] = intGlobeMonthCounter;
							array[1] = intEmployeeCode;
							array[2] = dblRefCode;
							array[3] = num9;
							array[4] = "PA";
							array[5] = num8;
							array[6] = text;
							array[7] = num10;
							array[8] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
							array[9] = 0;
							array[10] = 0;
							array[11] = 0;
							DataRow dataRow = dataTable.Rows.Find(array);
							if (dataRow == null)
							{
								dataRow = dataTable.NewRow();
								dataRow["current_month"] = intGlobeMonthCounter;
								dataRow["employee_code"] = intEmployeeCode;
								dataRow["ref_code"] = dblRefCode;
								dataRow["period_month"] = num9;
								dataRow["payroll_type"] = "PA";
								dataRow["salary_rate"] = num8;
								dataRow["salary_rate_type"] = text;
								dataRow["day_type_code"] = num10;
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
				if (intDayRateCounter > 0)
				{
					sqlCommand.CommandText = "SELECT Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM (SELECT ref_code, date_day, salary, salary_type, eemr, mwe, day_type_code,  (SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= Off_Payroll_Attendance.date_day AND Day_Type_Rate_Detail.day_type_code = Off_Payroll_Attendance.day_type_code  ORDER BY [date] DESC) AS day_type_rate_value, [absent], present, tardiness, undertime FROM Off_Payroll_Attendance WHERE ref_code = " + Conversions.ToString(dblRefCode) + " AND salary_type = 'D' AND day_type_code = " + Conversions.ToString(1) + " AND date_day BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "') AS Off_Payroll_Attendance INNER JOIN Off_Payroll ON Off_Payroll_Attendance.ref_code = Off_Payroll.ref_code GROUP BY Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month";
					sqlDataReader = sqlCommand.ExecuteReader();
					if (sqlDataReader.Read())
					{
						do
						{
							num8 = Conversions.ToDecimal(sqlDataReader.GetValue(1));
							text = Conversions.ToString(sqlDataReader.GetValue(2));
							text2 = Conversions.ToString(sqlDataReader.GetValue(4));
							num10 = Conversions.ToInteger(sqlDataReader.GetValue(5));
							d = Conversions.ToDecimal(sqlDataReader.GetValue(6));
							num4 = Conversions.ToDecimal(sqlDataReader.GetValue(9));
							num6 = Conversions.ToDecimal(sqlDataReader.GetValue(10));
							num7 = Conversions.ToDecimal(sqlDataReader.GetValue(11));
							num9 = Conversions.ToInteger(sqlDataReader.GetValue(7));
							num13 = decimal.Multiply(decimal.Multiply(num8, decimal.Divide(num4, 8m)), d);
							if (Operators.CompareString(text2, "Y", TextCompare: false) != 0)
							{
								if (Operators.CompareString(text2, "N", TextCompare: false) == 0)
								{
									num2 = num13;
									num3 = 0m;
								}
							}
							else
							{
								num2 = 0m;
								num3 = num13;
							}
							array[0] = intGlobeMonthCounter;
							array[1] = intEmployeeCode;
							array[2] = dblRefCode;
							array[3] = num9;
							array[4] = "PA";
							array[5] = num8;
							array[6] = text;
							array[7] = num10;
							array[8] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
							array[9] = 0;
							array[10] = 0;
							array[11] = 0;
							DataRow dataRow = dataTable.Rows.Find(array);
							if (dataRow == null)
							{
								dataRow = dataTable.NewRow();
								dataRow["current_month"] = intGlobeMonthCounter;
								dataRow["employee_code"] = intEmployeeCode;
								dataRow["ref_code"] = dblRefCode;
								dataRow["period_month"] = num9;
								dataRow["payroll_type"] = "PA";
								dataRow["salary_rate"] = num8;
								dataRow["salary_rate_type"] = text;
								dataRow["day_type_code"] = num10;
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
			sqlConnection3.Close();
			num14 = checked(num14 + 1);
		}
		while (num14 <= 1);
		sqlConnection.Close();
	}

	private void OffComputeTrip(double dblRefCode, int intEmployeeCode, string strName, DateTime datBeginCoverage, DateTime datEndCoverage, string strTableMode)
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
				sqlCommand.CommandText = "SELECT Off_Payroll_Trip.ref_code, period_month, date_day, ROW_NUMBER() OVER (PARTITION BY Off_Payroll_Trip.ref_code,  period_month, date_day ORDER BY salary DESC) AS ranking_code, trip_code, Trip_Type_Rate.alias AS trip_name, destination_code, trip_type_code, Trip_Type.name AS trip_type_name, salary, eemr, cola, mwe, no_work FROM Off_Payroll_Trip INNER JOIN Payroll ON Off_Payroll_Trip.ref_code = Payroll.ref_code INNER JOIN Trip_Type_Rate ON Off_Payroll_Trip.trip_code = Trip_Type_Rate.code INNER JOIN Trip_Type ON Off_Payroll_Trip.trip_type_code = Trip_Type.code WHERE Off_Payroll_Trip.trip_type_code <> 1 AND Off_Payroll_Trip.ref_code = " + Conversions.ToString(dblRefCode) + " AND date_day BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "'";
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
								if (decimal.Compare(num11, 0m) > 0)
								{
									num12 = num11;
								}
								else
								{
									num11 = 0m;
								}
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
				sqlCommand.CommandText = "SELECT Off_Payroll_Trip.ref_code, period_month, date_day, ROW_NUMBER() OVER (PARTITION BY Off_Payroll_Trip.ref_code,  period_month, date_day ORDER BY salary DESC) AS ranking_code, trip_code, Trip_Type_Rate.alias AS trip_name, destination_code, trip_type_code, Trip_Type.name AS trip_type_name, salary, eemr, cola, mwe, present FROM Off_Payroll_Trip INNER JOIN Payroll ON Off_Payroll_Trip.ref_code = Payroll.ref_code INNER JOIN Trip_Type_Rate ON Off_Payroll_Trip.trip_code = Trip_Type_Rate.code INNER JOIN Trip_Type ON Off_Payroll_Trip.trip_type_code = Trip_Type.code WHERE Off_Payroll_Trip.trip_type_code = 1 AND Off_Payroll_Trip.ref_code = " + Conversions.ToString(dblRefCode) + " AND date_day BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "'";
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
					array[0] = intGlobeMonthCounter;
					array[1] = intEmployeeCode;
					array[2] = dblRefCode;
					array[3] = num15;
					array[4] = text5;
					array[5] = num10;
					array[6] = "TP";
					array[7] = 0;
					array[8] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
					array[9] = 0;
					array[10] = num;
					array[11] = num16;
					DataRow dataRow2 = dataTable2.Rows.Find(array);
					if (dataRow2 == null)
					{
						dataRow2 = dataTable2.NewRow();
						dataRow2["current_month"] = intGlobeMonthCounter;
						dataRow2["employee_code"] = intEmployeeCode;
						dataRow2["ref_code"] = dblRefCode;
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
		SqlConnection sqlConnection2 = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand2 = new SqlCommand();
		bool flag = false;
		bool blnGettingAnnual = false;
		bool flag2 = false;
		string text = "";
		int num = 0;
		int num2 = 0;
		blnPass = true;
		intSelectedFromMonth = Convert.ToInt32(nudFromMonth.Value);
		intSelectedToMonth = Convert.ToInt32(nudToMonth.Value);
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
		num = Convert.ToInt32(nudFromMonth.Value);
		num2 = Convert.ToInt32(nudToMonth.Value);
		Enabled = false;
		datCalendarBeginning = datGlobeBeginSelection;
		datCalendarEnding = datToEndSelection;
		MonthGridDelete();
		MonthFill(0.0);
		PaymentGridDelete();
		PaymentFill(0.0);
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand2.Connection = sqlConnection2;
		pnlProgressBar.Visible = true;
		prbProgress.Value = 0;
		checked
		{
			prbProgress.Maximum = num2 - num + 1;
			if (optOfficial.Checked)
			{
				int num3 = num;
				int num4 = num2;
				for (int i = num3; i <= num4; i++)
				{
					nudFromMonth.Value = new decimal(i);
					intGlobeMonthCounter = i;
					myMonthDSGrid.Tables[6].Clear();
					if (intGlobeSelectedPeriodMonth == 12)
					{
						flag2 = true;
					}
					if (optAll.Checked | optAllSort.Checked)
					{
						sqlCommand.CommandText = "SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, Payroll.ref_code, from_date, compute_pagibig, compute_philhealth, compute_SSS, compute_tax FROM Payroll INNER JOIN Employee ON Payroll.employee_code = Employee.code WHERE period_month = " + Conversions.ToString(intGlobeSelectedPeriodMonth) + " AND period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear);
					}
					else
					{
						text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT code FROM (SELECT code, RTRIM(RTRIM(last_name) + ', ' + RTRIM(first_name) + ' ' + RTRIM(middle_name) + ' ' + RTRIM(suffix)) AS name FROM Employee WHERE code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE status = 'O' AND '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' <= end_date  AND '" + Strings.Format(datGlobeEndSelection, "MM/dd/yyyy") + "' >= [start_date]) AND code IN (SELECT employee_code FROM (SELECT employee_code, ROW_NUMBER() OVER (PARTITION BY employee_code ORDER BY [date] DESC ) AS ranking, department_code FROM Employee_Salary_Rate WHERE [date] <= '" + Strings.Format(datGlobeEndSelection, "MM/dd/yyyy") + "') AS Employee_Department WHERE ranking = 1 AND department_code = ", cmbDepartment.SelectedValue), ") "), ") AS Employee"));
						sqlCommand.CommandText = "SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, Payroll.ref_code, from_date, compute_pagibig, compute_philhealth, compute_SSS, compute_tax FROM Payroll INNER JOIN Employee ON Payroll.employee_code = Employee.code WHERE Employee.code IN (" + text + ") AND period_month = " + Conversions.ToString(intGlobeSelectedPeriodMonth) + " AND period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear);
					}
					SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
					if (sqlDataReader.Read())
					{
						do
						{
							string strName = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5))));
							flag = false;
							decGlobePrintedFor13thMonth = 0m;
							intGlobeAnnualEmployeeEmploymentCalendarYearDays = 0;
							decGlobeClaimTaxWithheld = 0m;
							CheckEmploymentStatus(Conversions.ToInteger(sqlDataReader.GetValue(0)), datGlobeBeginSelection, datGlobeEndSelection, ref flag, ref datGlobeEmploymentStart, ref datGlobeEmploymentEnd, ref strGlobeEmploymentBenefit);
							intGlobeAnnualCurrentEndPeriodMonth = intGlobeWithinCurrentEndPeriodMonth;
							ComputePayroll(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datGlobeBeginSelection, datGlobeEndSelection, "MONTH");
							ComputeIncludeBasicSalaryLWPBasic(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datGlobeBeginSelection, datGlobeEndSelection, "MONTH");
							if (Operators.CompareString(strTripFeatureON, "Y", TextCompare: false) == 0)
							{
								ComputeTrip(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datGlobeBeginSelection, datGlobeEndSelection, "MONTH");
							}
							if (!(flag | flag2))
							{
								continue;
							}
							sqlConnection2.Open();
							sqlCommand2.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, Payroll.ref_code, from_date, compute_pagibig, compute_philhealth, compute_SSS, compute_tax FROM Payroll INNER JOIN Employee ON Payroll.employee_code = Employee.code WHERE employee_code = ", sqlDataReader.GetValue(0)), " AND period_month >= 1 AND period_month <= "), intGlobeSelectedPeriodMonth - 1), " AND period_year = "), intGlobeSelectedPeriodYear), " ORDER BY period_month"));
							SqlDataReader sqlDataReader2 = sqlCommand2.ExecuteReader();
							if (sqlDataReader2.Read())
							{
								do
								{
									strName = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader2.GetValue(2))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader2.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader2.GetValue(4))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader2.GetValue(5))));
									DateTime dateTime = Conversions.ToDate(sqlDataReader2.GetValue(11));
									DateTime dateTime2 = dateTime.AddMonths(1).AddDays(-1.0);
									CheckEmploymentStatus(Conversions.ToInteger(sqlDataReader2.GetValue(0)), dateTime, dateTime2, ref blnGettingAnnual, ref datGlobeEmploymentStart, ref datGlobeEmploymentEnd, ref strGlobeEmploymentBenefit);
									ComputePayroll(Conversions.ToDouble(sqlDataReader2.GetValue(10)), Conversions.ToInteger(sqlDataReader2.GetValue(0)), strName, dateTime, dateTime2, "ANNUAL");
									ComputeIncludeBasicSalaryLWPBasic(Conversions.ToDouble(sqlDataReader2.GetValue(10)), Conversions.ToInteger(sqlDataReader2.GetValue(0)), strName, dateTime, dateTime2, "ANNUAL");
									if (Operators.CompareString(strTripFeatureON, "Y", TextCompare: false) == 0)
									{
										ComputeTrip(Conversions.ToDouble(sqlDataReader2.GetValue(10)), Conversions.ToInteger(sqlDataReader2.GetValue(0)), strName, dateTime, dateTime2, "ANNUAL");
									}
								}
								while (sqlDataReader2.Read());
							}
							sqlDataReader2.Close();
							sqlConnection2.Close();
							if ((intGlobeAnnualCurrentEndPeriodMonth < 12) & (intGlobeSelectedPeriodMonth == 12))
							{
								intGlobeWithinCurrentEndPeriodMonth = 12;
							}
							else
							{
								intGlobeWithinCurrentEndPeriodMonth = intGlobeAnnualCurrentEndPeriodMonth;
							}
						}
						while (sqlDataReader.Read());
					}
					sqlDataReader.Close();
					prbProgress.Value += 1;
				}
			}
			else
			{
				int num5 = num;
				int num6 = num2;
				for (int j = num5; j <= num6; j++)
				{
					nudFromMonth.Value = new decimal(j);
					intGlobeMonthCounter = j;
					if (intGlobeSelectedPeriodMonth == 12)
					{
						flag2 = true;
					}
					if (optAll.Checked | optAllSort.Checked)
					{
						sqlCommand.CommandText = "SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, Off_Payroll.ref_code, from_date, compute_pagibig, compute_philhealth, compute_SSS, compute_tax FROM Off_Payroll INNER JOIN Employee ON Off_Payroll.employee_code = Employee.code WHERE period_month = " + Conversions.ToString(intGlobeSelectedPeriodMonth) + " AND period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear);
					}
					else
					{
						text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT code FROM (SELECT code, RTRIM(RTRIM(last_name) + ', ' + RTRIM(first_name) + ' ' + RTRIM(middle_name) + ' ' + RTRIM(suffix)) AS name FROM Employee WHERE code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE status = 'U' AND '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' <= end_date  AND '" + Strings.Format(datGlobeEndSelection, "MM/dd/yyyy") + "' >= [start_date]) AND code IN (SELECT employee_code FROM (SELECT employee_code, ROW_NUMBER() OVER (PARTITION BY employee_code ORDER BY [date] DESC ) AS ranking, department_code FROM Employee_Salary_Rate WHERE [date] <= '" + Strings.Format(datGlobeEndSelection, "MM/dd/yyyy") + "') AS Employee_Department WHERE ranking = 1 AND department_code = ", cmbDepartment.SelectedValue), ") "), ") AS Employee"));
						sqlCommand.CommandText = "SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, Off_Payroll.ref_code, from_date, compute_pagibig, compute_philhealth, compute_SSS, compute_tax FROM Off_Payroll INNER JOIN Employee ON Off_Payroll.employee_code = Employee.code WHERE Employee.code IN (" + text + ") AND period_month = " + Conversions.ToString(intGlobeSelectedPeriodMonth) + " AND period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear);
					}
					SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
					if (sqlDataReader.Read())
					{
						do
						{
							string strName = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5))));
							flag = false;
							decGlobePrintedFor13thMonth = 0m;
							intGlobeAnnualEmployeeEmploymentCalendarYearDays = 0;
							decGlobeClaimTaxWithheld = 0m;
							CheckEmploymentStatus(Conversions.ToInteger(sqlDataReader.GetValue(0)), datGlobeBeginSelection, datGlobeEndSelection, ref flag, ref datGlobeEmploymentStart, ref datGlobeEmploymentEnd, ref strGlobeEmploymentBenefit);
							intGlobeAnnualCurrentEndPeriodMonth = intGlobeWithinCurrentEndPeriodMonth;
							OffComputePayroll(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datGlobeBeginSelection, datGlobeEndSelection, "MONTH");
							OffComputeIncludeBasicSalary(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datGlobeBeginSelection, datGlobeEndSelection, "MONTH");
							if (Operators.CompareString(strTripFeatureON, "Y", TextCompare: false) == 0)
							{
								OffComputeTrip(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datGlobeBeginSelection, datGlobeEndSelection, "MONTH");
							}
							if (flag | flag2)
							{
								sqlConnection2.Open();
								sqlCommand2.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, Payroll.ref_code, from_date, compute_pagibig, compute_philhealth, compute_SSS, compute_tax FROM Payroll INNER JOIN Employee ON Payroll.employee_code = Employee.code WHERE employee_code = ", sqlDataReader.GetValue(0)), " AND period_month >= 1 AND period_month <= "), intGlobeSelectedPeriodMonth - 1), " AND period_year = "), intGlobeSelectedPeriodYear), " ORDER BY period_month"));
								SqlDataReader sqlDataReader2 = sqlCommand2.ExecuteReader();
								if (sqlDataReader2.Read())
								{
									do
									{
										strName = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader2.GetValue(2))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader2.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader2.GetValue(4))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader2.GetValue(5))));
										DateTime dateTime = Conversions.ToDate(sqlDataReader2.GetValue(11));
										DateTime dateTime2 = dateTime.AddMonths(1).AddDays(-1.0);
										CheckEmploymentStatus(Conversions.ToInteger(sqlDataReader2.GetValue(0)), dateTime, dateTime2, ref blnGettingAnnual, ref datGlobeEmploymentStart, ref datGlobeEmploymentEnd, ref strGlobeEmploymentBenefit);
										OffComputePayroll(Conversions.ToDouble(sqlDataReader2.GetValue(10)), Conversions.ToInteger(sqlDataReader2.GetValue(0)), strName, dateTime, dateTime2, "ANNUAL");
										OffComputeIncludeBasicSalary(Conversions.ToDouble(sqlDataReader2.GetValue(10)), Conversions.ToInteger(sqlDataReader2.GetValue(0)), strName, dateTime, dateTime2, "ANNUAL");
										if (Operators.CompareString(strTripFeatureON, "Y", TextCompare: false) == 0)
										{
											OffComputeTrip(Conversions.ToDouble(sqlDataReader2.GetValue(10)), Conversions.ToInteger(sqlDataReader2.GetValue(0)), strName, dateTime, dateTime2, "ANNUAL");
										}
										if (blnGettingAnnual)
										{
											OffComputeDeduction(Conversions.ToDouble(sqlDataReader2.GetValue(10)), Conversions.ToInteger(sqlDataReader2.GetValue(0)), strName, dateTime, dateTime2, "ANNUAL", "ANNUAL");
										}
										else
										{
											OffComputeDeduction(Conversions.ToDouble(sqlDataReader2.GetValue(10)), Conversions.ToInteger(sqlDataReader2.GetValue(0)), strName, dateTime, dateTime2, "ANNUAL", "MONTH");
										}
									}
									while (sqlDataReader2.Read());
								}
								sqlDataReader2.Close();
								sqlConnection2.Close();
								if ((intGlobeAnnualCurrentEndPeriodMonth < 12) & (intGlobeSelectedPeriodMonth == 12))
								{
									intGlobeWithinCurrentEndPeriodMonth = 12;
								}
								else
								{
									intGlobeWithinCurrentEndPeriodMonth = intGlobeAnnualCurrentEndPeriodMonth;
								}
								OffComputeDeduction(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datGlobeBeginSelection, datGlobeEndSelection, "MONTH", "ANNUAL");
							}
							else
							{
								OffComputeDeduction(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datGlobeBeginSelection, datGlobeEndSelection, "MONTH", "MONTH");
							}
						}
						while (sqlDataReader.Read());
					}
					sqlDataReader.Close();
					prbProgress.Value += 1;
				}
			}
			sqlConnection.Close();
			pnlProgressBar.Visible = false;
			grdAnnual.DataSource = myMonthDSGrid;
			int num7 = num;
			int num8 = num2;
			for (int k = num7; k <= num8; k++)
			{
				ComputeBasicSalary13thMonth(k);
			}
			if (optOfficial.Checked)
			{
				ComputeCurrentBasic(13);
			}
			else if (optUnofficial.Checked)
			{
				string strShareCompanyConnectionName = modVariable.strShareCompanyConnectionName;
				if (Operators.CompareString(strShareCompanyConnectionName, "HomeCartel", TextCompare: false) == 0 || Operators.CompareString(strShareCompanyConnectionName, "Potato", TextCompare: false) == 0)
				{
					ComputeCurrentBasic(13);
				}
			}
			nudFromMonth.Value = new decimal(num);
			if (optAllSort.Checked)
			{
				ComputeEmployeeDepartment();
			}
			if (blnPass)
			{
				frmRPViewerReport2.strReportForm = "frmRPBasicSalary";
				if (optAll.Checked | optAllSort.Checked)
				{
					if (optOfficial.Checked)
					{
						frmRPViewerReport2.strReportSubTitle = "(O) [ALL DEPARTMENT] " + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + " - " + Strings.Format(datToEndSelection, "MM/dd/yyyy");
					}
					else
					{
						frmRPViewerReport2.strReportSubTitle = "(U) [ALL DEPARTMENT] " + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + " - " + Strings.Format(datToEndSelection, "MM/dd/yyyy");
					}
				}
				else
				{
					frmRPViewerReport2.strReportSubTitle = "[" + Strings.UCase(cmbDepartment.Text.Trim()) + "] " + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + " - " + Strings.Format(datToEndSelection, "MM/dd/yyyy");
				}
				frmRPViewerReport2.myPublicDS = myPaymentDSGrid;
				frmRPViewerReport2.strFormType = "REPORT";
				if (optAllSort.Checked)
				{
					frmRPViewerReport2.strReportType = "DEPARTMENT";
				}
				else
				{
					frmRPViewerReport2.strReportType = "EMPLOYEE";
				}
				frmRPViewerReport2.strReportTable = "RPBasicSalary";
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
	}

	private void frmRPBasicSalary_Load(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		if (Operators.CompareString(modVariable.strShareUserAccessAllDepartment, "Y", TextCompare: false) == 0)
		{
			ComboBox o = cmbDepartment;
			modFunctions.FillGlobalCombo("Department", ref o, "", "", "");
			cmbDepartment = o;
		}
		else
		{
			ComboBox o = cmbDepartment;
			modFunctions.FillGlobalCombo("Department", ref o, " WHERE code IN " + modVariable.strShareUserAccessDepartmentCode, "", "");
			cmbDepartment = o;
		}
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
		sqlCommand.CommandText = "SELECT tin FROM Company_Profile";
		sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			strGlobeEmployerTIN = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0)));
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		strGlobeEmployerTINExtra = Strings.Replace(strGlobeEmployerTIN, "-", "");
		if (strGlobeEmployerTINExtra.Length == 9)
		{
			strGlobeEmployerTINExtra = "0000";
		}
		else if (strGlobeEmployerTINExtra.Length == 12)
		{
			strGlobeEmployerTINExtra = "0" + Strings.Mid(strGlobeEmployerTINExtra, 10, 3);
		}
		else if (strGlobeEmployerTINExtra.Length == 13)
		{
			strGlobeEmployerTINExtra = Strings.Mid(strGlobeEmployerTINExtra, 10, 4);
		}
		else
		{
			strGlobeEmployerTINExtra = "";
		}
		strGlobeEmployerTIN = Strings.Mid(Strings.Replace(strGlobeEmployerTIN, "-", ""), 1, 9);
		CheckPeriod();
		CheckEndPeriod();
		datCalendarBeginning = datGlobeBeginSelection;
		datCalendarEnding = datToEndSelection;
		MonthFill(0.0);
		PaymentFill(0.0);
		strTripFeatureON = modFunctions.GetCompanyFeatureTrip();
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

	private void optAll_CheckedChanged(object sender, EventArgs e)
	{
		if (optAll.Checked)
		{
			cmbDepartment.Enabled = false;
			lblDepartment.ForeColor = Color.Gray;
		}
	}

	private void optPerDepartment_CheckedChanged(object sender, EventArgs e)
	{
		if (optPerDepartment.Checked)
		{
			cmbDepartment.Enabled = true;
			lblDepartment.ForeColor = Color.Black;
		}
	}
}
