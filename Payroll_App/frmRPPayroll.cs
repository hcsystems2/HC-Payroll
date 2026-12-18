using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Payroll_App.My.Resources;

namespace Payroll_App;

[DesignerGenerated]
public class frmRPPayroll : frmOK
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
	[AccessedThroughProperty("optIncludeAdjustment")]
	private RadioButton _optIncludeAdjustment;

	[CompilerGenerated]
	[AccessedThroughProperty("optExcludeAdjustment")]
	private RadioButton _optExcludeAdjustment;

	[CompilerGenerated]
	[AccessedThroughProperty("grdAnnual")]
	private DataGridView _grdAnnual;

	[CompilerGenerated]
	[AccessedThroughProperty("nudOtherYear")]
	private ccNumericUpDown _nudOtherYear;

	[CompilerGenerated]
	[AccessedThroughProperty("nudOtherMonth")]
	private ccNumericUpDown _nudOtherMonth;

	[CompilerGenerated]
	[AccessedThroughProperty("grpStyle")]
	private GroupBox _grpStyle;

	[CompilerGenerated]
	[AccessedThroughProperty("optHorizontalBasic")]
	private RadioButton _optHorizontalBasic;

	[CompilerGenerated]
	[AccessedThroughProperty("optVertical")]
	private RadioButton _optVertical;

	[CompilerGenerated]
	[AccessedThroughProperty("optHorizontal13thMonthPay")]
	private RadioButton _optHorizontal13thMonthPay;

	[CompilerGenerated]
	[AccessedThroughProperty("optHorizontalOtherBenefit")]
	private RadioButton _optHorizontalOtherBenefit;

	[CompilerGenerated]
	[AccessedThroughProperty("optHorizontalSIL")]
	private RadioButton _optHorizontalSIL;

	[CompilerGenerated]
	[AccessedThroughProperty("optHorizontalSeparation")]
	private RadioButton _optHorizontalSeparation;

	[CompilerGenerated]
	[AccessedThroughProperty("grpGroup")]
	private GroupBox _grpGroup;

	[CompilerGenerated]
	[AccessedThroughProperty("optGroup")]
	private RadioButton _optGroup;

	[CompilerGenerated]
	[AccessedThroughProperty("optAllGroup")]
	private RadioButton _optAllGroup;

	[CompilerGenerated]
	[AccessedThroughProperty("lblGroup")]
	private Label _lblGroup;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbGroup")]
	private ComboBox _cmbGroup;

	[CompilerGenerated]
	[AccessedThroughProperty("grpPayslip")]
	private GroupBox _grpPayslip;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPayrollEnteredData")]
	private Label _lblPayrollEnteredData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNoofPayroll")]
	private Label _lblNoofPayroll;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNoofEmployeeData")]
	private Label _lblNoofEmployeeData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNoofEmployee")]
	private Label _lblNoofEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAccessDepartment")]
	private Label _lblAccessDepartment;

	[CompilerGenerated]
	[AccessedThroughProperty("grpDepartment")]
	private GroupBox _grpDepartment;

	[CompilerGenerated]
	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbDepartment")]
	private ComboBox _cmbDepartment;

	[CompilerGenerated]
	[AccessedThroughProperty("optDepartment")]
	private RadioButton _optDepartment;

	[CompilerGenerated]
	[AccessedThroughProperty("optAllDepartment")]
	private RadioButton _optAllDepartment;

	[CompilerGenerated]
	[AccessedThroughProperty("optExcelFormat")]
	private RadioButton _optExcelFormat;

	[CompilerGenerated]
	[AccessedThroughProperty("sdlgFile")]
	private SaveFileDialog _sdlgFile;

	[CompilerGenerated]
	[AccessedThroughProperty("txtFilePath")]
	private ccTextBox _txtFilePath;

	[CompilerGenerated]
	[AccessedThroughProperty("btnSVPath")]
	private Button _btnSVPath;

	[CompilerGenerated]
	[AccessedThroughProperty("grpFile")]
	private GroupBox _grpFile;

	[CompilerGenerated]
	[AccessedThroughProperty("picStatus")]
	private PictureBox _picStatus;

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
	[AccessedThroughProperty("colMWE")]
	private DataGridViewTextBoxColumn _colMWE;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlProgressBar")]
	private Panel _pnlProgressBar;

	[CompilerGenerated]
	[AccessedThroughProperty("prbProgress")]
	private ProgressBar _prbProgress;

	[CompilerGenerated]
	[AccessedThroughProperty("optATMFormat")]
	private RadioButton _optATMFormat;

	private bool blnPass;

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

	private string strTripFeatureON;

	private string strGlobeEmployeeSQL;

	private SqlDataAdapter myMonthDAGrid;

	private DataSet myMonthDSGrid;

	private SqlDataAdapter myExcelDAGrid;

	private DataSet myExcelDSGrid;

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

	internal virtual RadioButton optHorizontalBasic
	{
		[CompilerGenerated]
		get
		{
			return _optHorizontalBasic;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optHorizontalBasic_CheckedChanged;
			RadioButton radioButton = _optHorizontalBasic;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optHorizontalBasic = value;
			radioButton = _optHorizontalBasic;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optVertical
	{
		[CompilerGenerated]
		get
		{
			return _optVertical;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optVertical_CheckedChanged;
			RadioButton radioButton = _optVertical;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optVertical = value;
			radioButton = _optVertical;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optHorizontal13thMonthPay
	{
		[CompilerGenerated]
		get
		{
			return _optHorizontal13thMonthPay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optHorizontal13thMonthPay_CheckedChanged;
			RadioButton radioButton = _optHorizontal13thMonthPay;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optHorizontal13thMonthPay = value;
			radioButton = _optHorizontal13thMonthPay;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optHorizontalOtherBenefit
	{
		[CompilerGenerated]
		get
		{
			return _optHorizontalOtherBenefit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optHorizontalOtherBenefit_CheckedChanged;
			RadioButton radioButton = _optHorizontalOtherBenefit;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optHorizontalOtherBenefit = value;
			radioButton = _optHorizontalOtherBenefit;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optHorizontalSIL
	{
		[CompilerGenerated]
		get
		{
			return _optHorizontalSIL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optHorizontalSIL_CheckedChanged;
			RadioButton radioButton = _optHorizontalSIL;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optHorizontalSIL = value;
			radioButton = _optHorizontalSIL;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optHorizontalSeparation
	{
		[CompilerGenerated]
		get
		{
			return _optHorizontalSeparation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optHorizontalSeparation_CheckedChanged;
			RadioButton radioButton = _optHorizontalSeparation;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optHorizontalSeparation = value;
			radioButton = _optHorizontalSeparation;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpGroup
	{
		[CompilerGenerated]
		get
		{
			return _grpGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpGroup = value;
		}
	}

	internal virtual RadioButton optGroup
	{
		[CompilerGenerated]
		get
		{
			return _optGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optGroup_CheckedChanged;
			RadioButton radioButton = _optGroup;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optGroup = value;
			radioButton = _optGroup;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optAllGroup
	{
		[CompilerGenerated]
		get
		{
			return _optAllGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optAllGroup_CheckedChanged;
			RadioButton radioButton = _optAllGroup;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optAllGroup = value;
			radioButton = _optAllGroup;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label lblGroup
	{
		[CompilerGenerated]
		get
		{
			return _lblGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblGroup = value;
		}
	}

	internal virtual ComboBox cmbGroup
	{
		[CompilerGenerated]
		get
		{
			return _cmbGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbGroup = value;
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

	internal virtual Label lblPayrollEnteredData
	{
		[CompilerGenerated]
		get
		{
			return _lblPayrollEnteredData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = lblPayrollEnteredData_Click;
			Label label = _lblPayrollEnteredData;
			if (label != null)
			{
				label.Click -= value2;
			}
			_lblPayrollEnteredData = value;
			label = _lblPayrollEnteredData;
			if (label != null)
			{
				label.Click += value2;
			}
		}
	}

	internal virtual Label lblNoofPayroll
	{
		[CompilerGenerated]
		get
		{
			return _lblNoofPayroll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNoofPayroll = value;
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

	internal virtual Label lblAccessDepartment
	{
		[CompilerGenerated]
		get
		{
			return _lblAccessDepartment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAccessDepartment = value;
		}
	}

	internal virtual GroupBox grpDepartment
	{
		[CompilerGenerated]
		get
		{
			return _grpDepartment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpDepartment = value;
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

	internal virtual RadioButton optDepartment
	{
		[CompilerGenerated]
		get
		{
			return _optDepartment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optDepartment_CheckedChanged;
			RadioButton radioButton = _optDepartment;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optDepartment = value;
			radioButton = _optDepartment;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optAllDepartment
	{
		[CompilerGenerated]
		get
		{
			return _optAllDepartment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optAllDepartment_CheckedChanged;
			RadioButton radioButton = _optAllDepartment;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optAllDepartment = value;
			radioButton = _optAllDepartment;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optExcelFormat
	{
		[CompilerGenerated]
		get
		{
			return _optExcelFormat;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optExcelFormat_CheckedChanged;
			RadioButton radioButton = _optExcelFormat;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optExcelFormat = value;
			radioButton = _optExcelFormat;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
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

	internal virtual DataGridViewTextBoxColumn colMWE
	{
		[CompilerGenerated]
		get
		{
			return _colMWE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colMWE = value;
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

	internal virtual RadioButton optATMFormat
	{
		[CompilerGenerated]
		get
		{
			return _optATMFormat;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optATMFormat_CheckedChanged;
			RadioButton radioButton = _optATMFormat;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optATMFormat = value;
			radioButton = _optATMFormat;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	public frmRPPayroll()
	{
		Load += frmRPPayroll_Load;
		decGlobeEmploymentAmount = 0m;
		decGlobePrintedFor13thMonth = 0m;
		intGlobeAnnualEmployeeEmploymentCalendarYearDays = 0;
		decGlobePrintedForSIL = 0m;
		intGlobeAnnualEmployeeEmploymentEndCalendarYearDays = 0;
		decGlobeClaimTaxWithheld = 0m;
		strGlobeEmployeeSQL = "";
		myMonthDAGrid = new SqlDataAdapter();
		myMonthDSGrid = new DataSet();
		myExcelDAGrid = new SqlDataAdapter();
		myExcelDSGrid = new DataSet();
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
		this._pnlData = new System.Windows.Forms.Panel();
		this._grpFile = new System.Windows.Forms.GroupBox();
		this._txtFilePath = new Payroll_App.ccTextBox();
		this._btnSVPath = new System.Windows.Forms.Button();
		this._nudOtherYear = new Payroll_App.ccNumericUpDown();
		this._nudOtherMonth = new Payroll_App.ccNumericUpDown();
		this._grpType = new System.Windows.Forms.GroupBox();
		this._optIncludeAdjustment = new System.Windows.Forms.RadioButton();
		this._optExcludeAdjustment = new System.Windows.Forms.RadioButton();
		this._lblDeMinimisBenefit = new System.Windows.Forms.Label();
		this._lblDateRangeData = new System.Windows.Forms.Label();
		this._lblPeriod = new System.Windows.Forms.Label();
		this._lblYear = new System.Windows.Forms.Label();
		this._grpStyle = new System.Windows.Forms.GroupBox();
		this._optATMFormat = new System.Windows.Forms.RadioButton();
		this._picStatus = new System.Windows.Forms.PictureBox();
		this._optHorizontalSeparation = new System.Windows.Forms.RadioButton();
		this._optHorizontalSIL = new System.Windows.Forms.RadioButton();
		this._optHorizontal13thMonthPay = new System.Windows.Forms.RadioButton();
		this._optHorizontalOtherBenefit = new System.Windows.Forms.RadioButton();
		this._optHorizontalBasic = new System.Windows.Forms.RadioButton();
		this._optVertical = new System.Windows.Forms.RadioButton();
		this._optExcelFormat = new System.Windows.Forms.RadioButton();
		this._grpPayslip = new System.Windows.Forms.GroupBox();
		this._lblPayrollEnteredData = new System.Windows.Forms.Label();
		this._lblNoofPayroll = new System.Windows.Forms.Label();
		this._lblNoofEmployeeData = new System.Windows.Forms.Label();
		this._lblNoofEmployee = new System.Windows.Forms.Label();
		this._grpGroup = new System.Windows.Forms.GroupBox();
		this._lblGroup = new System.Windows.Forms.Label();
		this._cmbGroup = new System.Windows.Forms.ComboBox();
		this._optGroup = new System.Windows.Forms.RadioButton();
		this._optAllGroup = new System.Windows.Forms.RadioButton();
		this._grpDepartment = new System.Windows.Forms.GroupBox();
		this._Label1 = new System.Windows.Forms.Label();
		this._cmbDepartment = new System.Windows.Forms.ComboBox();
		this._optDepartment = new System.Windows.Forms.RadioButton();
		this._optAllDepartment = new System.Windows.Forms.RadioButton();
		this._grdAnnual = new System.Windows.Forms.DataGridView();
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
		this._colMWE = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._lblAccessDepartment = new System.Windows.Forms.Label();
		this._sdlgFile = new System.Windows.Forms.SaveFileDialog();
		this._pnlProgressBar = new System.Windows.Forms.Panel();
		this._prbProgress = new System.Windows.Forms.ProgressBar();
		this._pnlData.SuspendLayout();
		this._grpFile.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._nudOtherYear).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._nudOtherMonth).BeginInit();
		this._grpType.SuspendLayout();
		this._grpStyle.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._picStatus).BeginInit();
		this._grpPayslip.SuspendLayout();
		this._grpGroup.SuspendLayout();
		this._grpDepartment.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._grdAnnual).BeginInit();
		this._pnlProgressBar.SuspendLayout();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(560, 500);
		this.btnOK.Margin = new System.Windows.Forms.Padding(4);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(613, 12);
		this.btnClose.Margin = new System.Windows.Forms.Padding(4);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(581, 12);
		this.btnMinimize.Margin = new System.Windows.Forms.Padding(4);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Location = new System.Drawing.Point(10, 12);
		this.btnTitle.Margin = new System.Windows.Forms.Padding(4);
		this.btnTitle.Size = new System.Drawing.Size(563, 25);
		this.btnTitle.Text = "REPORT - PAYROLL";
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._grpFile);
		this._pnlData.Controls.Add(this._nudOtherYear);
		this._pnlData.Controls.Add(this._nudOtherMonth);
		this._pnlData.Controls.Add(this._grpType);
		this._pnlData.Controls.Add(this._lblDeMinimisBenefit);
		this._pnlData.Controls.Add(this._lblDateRangeData);
		this._pnlData.Controls.Add(this._lblPeriod);
		this._pnlData.Controls.Add(this._lblYear);
		this._pnlData.Controls.Add(this._grpStyle);
		this._pnlData.Controls.Add(this._grpPayslip);
		this._pnlData.Controls.Add(this._grpGroup);
		this._pnlData.Controls.Add(this._grpDepartment);
		this._pnlData.Location = new System.Drawing.Point(10, 82);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(630, 411);
		this._pnlData.TabIndex = 0;
		this._grpFile.Controls.Add(this._txtFilePath);
		this._grpFile.Controls.Add(this._btnSVPath);
		this._grpFile.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpFile.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpFile.Location = new System.Drawing.Point(298, 311);
		this._grpFile.Name = "grpFile";
		this._grpFile.Size = new System.Drawing.Size(310, 68);
		this._grpFile.TabIndex = 6;
		this._grpFile.TabStop = false;
		this._grpFile.Text = "File Path";
		this._txtFilePath.BackColor = System.Drawing.Color.White;
		this._txtFilePath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtFilePath.ForeColor = System.Drawing.Color.Black;
		this._txtFilePath.Location = new System.Drawing.Point(15, 25);
		this._txtFilePath.MaxLength = 500;
		this._txtFilePath.Name = "txtFilePath";
		this._txtFilePath.ReadOnly = true;
		this._txtFilePath.Size = new System.Drawing.Size(245, 23);
		this._txtFilePath.TabIndex = 1;
		this._btnSVPath.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnSVPath.FlatAppearance.BorderSize = 0;
		this._btnSVPath.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnSVPath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnSVPath.ForeColor = System.Drawing.Color.Black;
		this._btnSVPath.Location = new System.Drawing.Point(266, 25);
		this._btnSVPath.Name = "btnSVPath";
		this._btnSVPath.Size = new System.Drawing.Size(30, 23);
		this._btnSVPath.TabIndex = 2;
		this._btnSVPath.Text = "...";
		this._btnSVPath.UseVisualStyleBackColor = false;
		this._nudOtherYear.ForeColor = System.Drawing.Color.Black;
		this._nudOtherYear.Location = new System.Drawing.Point(100, 14);
		this._nudOtherYear.Maximum = new decimal(new int[4] { 2050, 0, 0, 0 });
		this._nudOtherYear.Minimum = new decimal(new int[4] { 2016, 0, 0, 0 });
		this._nudOtherYear.Name = "nudOtherYear";
		this._nudOtherYear.Size = new System.Drawing.Size(61, 20);
		this._nudOtherYear.TabIndex = 0;
		this._nudOtherYear.Value = new decimal(new int[4] { 2050, 0, 0, 0 });
		this._nudOtherMonth.ForeColor = System.Drawing.Color.Black;
		this._nudOtherMonth.Location = new System.Drawing.Point(256, 14);
		this._nudOtherMonth.Maximum = new decimal(new int[4] { 12, 0, 0, 0 });
		this._nudOtherMonth.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this._nudOtherMonth.Name = "nudOtherMonth";
		this._nudOtherMonth.Size = new System.Drawing.Size(36, 20);
		this._nudOtherMonth.TabIndex = 1;
		this._nudOtherMonth.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		this._grpType.Controls.Add(this._optIncludeAdjustment);
		this._grpType.Controls.Add(this._optExcludeAdjustment);
		this._grpType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpType.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpType.Location = new System.Drawing.Point(298, 85);
		this._grpType.Name = "grpType";
		this._grpType.Size = new System.Drawing.Size(310, 50);
		this._grpType.TabIndex = 3;
		this._grpType.TabStop = false;
		this._grpType.Text = "Type";
		this._optIncludeAdjustment.AutoSize = true;
		this._optIncludeAdjustment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optIncludeAdjustment.ForeColor = System.Drawing.Color.Black;
		this._optIncludeAdjustment.Location = new System.Drawing.Point(155, 22);
		this._optIncludeAdjustment.Name = "optIncludeAdjustment";
		this._optIncludeAdjustment.Size = new System.Drawing.Size(132, 19);
		this._optIncludeAdjustment.TabIndex = 1;
		this._optIncludeAdjustment.Text = "Include Adjustment";
		this._optIncludeAdjustment.UseVisualStyleBackColor = true;
		this._optExcludeAdjustment.AutoSize = true;
		this._optExcludeAdjustment.Checked = true;
		this._optExcludeAdjustment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optExcludeAdjustment.ForeColor = System.Drawing.Color.Black;
		this._optExcludeAdjustment.Location = new System.Drawing.Point(15, 22);
		this._optExcludeAdjustment.Name = "optExcludeAdjustment";
		this._optExcludeAdjustment.Size = new System.Drawing.Size(134, 19);
		this._optExcludeAdjustment.TabIndex = 0;
		this._optExcludeAdjustment.TabStop = true;
		this._optExcludeAdjustment.Text = "Exclude Adjustment";
		this._optExcludeAdjustment.UseVisualStyleBackColor = true;
		this._lblDeMinimisBenefit.BackColor = System.Drawing.Color.Transparent;
		this._lblDeMinimisBenefit.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDeMinimisBenefit.Location = new System.Drawing.Point(27, 39);
		this._lblDeMinimisBenefit.Name = "lblDeMinimisBenefit";
		this._lblDeMinimisBenefit.Size = new System.Drawing.Size(265, 16);
		this._lblDeMinimisBenefit.TabIndex = 102;
		this._lblDeMinimisBenefit.Text = "Date Range";
		this._lblDeMinimisBenefit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblDateRangeData.BackColor = System.Drawing.Color.White;
		this._lblDateRangeData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblDateRangeData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDateRangeData.Location = new System.Drawing.Point(27, 59);
		this._lblDateRangeData.Name = "lblDateRangeData";
		this._lblDateRangeData.Size = new System.Drawing.Size(265, 23);
		this._lblDateRangeData.TabIndex = 91;
		this._lblDateRangeData.Text = "NEW";
		this._lblDateRangeData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblPeriod.AutoSize = true;
		this._lblPeriod.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPeriod.ForeColor = System.Drawing.Color.Black;
		this._lblPeriod.Location = new System.Drawing.Point(166, 15);
		this._lblPeriod.Name = "lblPeriod";
		this._lblPeriod.Size = new System.Drawing.Size(83, 15);
		this._lblPeriod.TabIndex = 88;
		this._lblPeriod.Text = "Period Month";
		this._lblYear.AutoSize = true;
		this._lblYear.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblYear.Location = new System.Drawing.Point(24, 14);
		this._lblYear.Name = "lblYear";
		this._lblYear.Size = new System.Drawing.Size(70, 15);
		this._lblYear.TabIndex = 0;
		this._lblYear.Text = "Period Year";
		this._grpStyle.Controls.Add(this._optATMFormat);
		this._grpStyle.Controls.Add(this._picStatus);
		this._grpStyle.Controls.Add(this._optHorizontalSeparation);
		this._grpStyle.Controls.Add(this._optHorizontalSIL);
		this._grpStyle.Controls.Add(this._optHorizontal13thMonthPay);
		this._grpStyle.Controls.Add(this._optHorizontalOtherBenefit);
		this._grpStyle.Controls.Add(this._optHorizontalBasic);
		this._grpStyle.Controls.Add(this._optVertical);
		this._grpStyle.Controls.Add(this._optExcelFormat);
		this._grpStyle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpStyle.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpStyle.Location = new System.Drawing.Point(27, 85);
		this._grpStyle.Name = "grpStyle";
		this._grpStyle.Size = new System.Drawing.Size(265, 222);
		this._grpStyle.TabIndex = 2;
		this._grpStyle.TabStop = false;
		this._grpStyle.Text = "Style";
		this._optATMFormat.AutoSize = true;
		this._optATMFormat.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optATMFormat.ForeColor = System.Drawing.Color.Black;
		this._optATMFormat.Location = new System.Drawing.Point(11, 47);
		this._optATMFormat.Name = "optATMFormat";
		this._optATMFormat.Size = new System.Drawing.Size(164, 19);
		this._optATMFormat.TabIndex = 1;
		this._optATMFormat.Text = "ATM (MTBC) Excel Format";
		this._optATMFormat.UseVisualStyleBackColor = true;
		this._picStatus.BackColor = System.Drawing.Color.White;
		this._picStatus.BackgroundImage = Payroll_App.My.Resources.Resources.Official_Worker;
		this._picStatus.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._picStatus.Cursor = System.Windows.Forms.Cursors.Hand;
		this._picStatus.Location = new System.Drawing.Point(223, 178);
		this._picStatus.Name = "picStatus";
		this._picStatus.Size = new System.Drawing.Size(36, 36);
		this._picStatus.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this._picStatus.TabIndex = 397;
		this._picStatus.TabStop = false;
		this._optHorizontalSeparation.AutoSize = true;
		this._optHorizontalSeparation.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optHorizontalSeparation.ForeColor = System.Drawing.Color.Black;
		this._optHorizontalSeparation.Location = new System.Drawing.Point(11, 147);
		this._optHorizontalSeparation.Name = "optHorizontalSeparation";
		this._optHorizontalSeparation.Size = new System.Drawing.Size(249, 19);
		this._optHorizontalSeparation.TabIndex = 4;
		this._optHorizontalSeparation.Text = "Horizontal (Retirement / Separation Pay)";
		this._optHorizontalSeparation.UseVisualStyleBackColor = true;
		this._optHorizontalSIL.AutoSize = true;
		this._optHorizontalSIL.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optHorizontalSIL.ForeColor = System.Drawing.Color.Black;
		this._optHorizontalSIL.Location = new System.Drawing.Point(11, 172);
		this._optHorizontalSIL.Name = "optHorizontalSIL";
		this._optHorizontalSIL.Size = new System.Drawing.Size(184, 19);
		this._optHorizontalSIL.TabIndex = 5;
		this._optHorizontalSIL.Text = "Horizontal (Service Incentive)";
		this._optHorizontalSIL.UseVisualStyleBackColor = true;
		this._optHorizontal13thMonthPay.AutoSize = true;
		this._optHorizontal13thMonthPay.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optHorizontal13thMonthPay.ForeColor = System.Drawing.Color.Black;
		this._optHorizontal13thMonthPay.Location = new System.Drawing.Point(11, 122);
		this._optHorizontal13thMonthPay.Name = "optHorizontal13thMonthPay";
		this._optHorizontal13thMonthPay.Size = new System.Drawing.Size(158, 19);
		this._optHorizontal13thMonthPay.TabIndex = 3;
		this._optHorizontal13thMonthPay.Text = "Horizontal (13th Month)";
		this._optHorizontal13thMonthPay.UseVisualStyleBackColor = true;
		this._optHorizontalOtherBenefit.AutoSize = true;
		this._optHorizontalOtherBenefit.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optHorizontalOtherBenefit.ForeColor = System.Drawing.Color.Black;
		this._optHorizontalOtherBenefit.Location = new System.Drawing.Point(11, 97);
		this._optHorizontalOtherBenefit.Name = "optHorizontalOtherBenefit";
		this._optHorizontalOtherBenefit.Size = new System.Drawing.Size(168, 19);
		this._optHorizontalOtherBenefit.TabIndex = 2;
		this._optHorizontalOtherBenefit.Text = "Horizontal (Other Benefit)";
		this._optHorizontalOtherBenefit.UseVisualStyleBackColor = true;
		this._optHorizontalBasic.AutoSize = true;
		this._optHorizontalBasic.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optHorizontalBasic.ForeColor = System.Drawing.Color.Black;
		this._optHorizontalBasic.Location = new System.Drawing.Point(11, 71);
		this._optHorizontalBasic.Name = "optHorizontalBasic";
		this._optHorizontalBasic.Size = new System.Drawing.Size(210, 19);
		this._optHorizontalBasic.TabIndex = 2;
		this._optHorizontalBasic.Text = "Horizontal (Basic, OT && Deduction)";
		this._optHorizontalBasic.UseVisualStyleBackColor = true;
		this._optVertical.AutoSize = true;
		this._optVertical.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optVertical.ForeColor = System.Drawing.Color.Black;
		this._optVertical.Location = new System.Drawing.Point(11, 197);
		this._optVertical.Name = "optVertical";
		this._optVertical.Size = new System.Drawing.Size(66, 19);
		this._optVertical.TabIndex = 6;
		this._optVertical.Text = "Vertical";
		this._optVertical.UseVisualStyleBackColor = true;
		this._optExcelFormat.AutoSize = true;
		this._optExcelFormat.Checked = true;
		this._optExcelFormat.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optExcelFormat.ForeColor = System.Drawing.Color.Black;
		this._optExcelFormat.Location = new System.Drawing.Point(11, 22);
		this._optExcelFormat.Name = "optExcelFormat";
		this._optExcelFormat.Size = new System.Drawing.Size(95, 19);
		this._optExcelFormat.TabIndex = 0;
		this._optExcelFormat.TabStop = true;
		this._optExcelFormat.Text = "Excel Format";
		this._optExcelFormat.UseVisualStyleBackColor = true;
		this._grpPayslip.Controls.Add(this._lblPayrollEnteredData);
		this._grpPayslip.Controls.Add(this._lblNoofPayroll);
		this._grpPayslip.Controls.Add(this._lblNoofEmployeeData);
		this._grpPayslip.Controls.Add(this._lblNoofEmployee);
		this._grpPayslip.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpPayslip.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpPayslip.Location = new System.Drawing.Point(27, 313);
		this._grpPayslip.Name = "grpPayslip";
		this._grpPayslip.Size = new System.Drawing.Size(265, 86);
		this._grpPayslip.TabIndex = 6;
		this._grpPayslip.TabStop = false;
		this._grpPayslip.Text = "Payroll Detail";
		this._lblPayrollEnteredData.BackColor = System.Drawing.Color.White;
		this._lblPayrollEnteredData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblPayrollEnteredData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPayrollEnteredData.ForeColor = System.Drawing.Color.Black;
		this._lblPayrollEnteredData.Location = new System.Drawing.Point(140, 54);
		this._lblPayrollEnteredData.Name = "lblPayrollEnteredData";
		this._lblPayrollEnteredData.Size = new System.Drawing.Size(105, 23);
		this._lblPayrollEnteredData.TabIndex = 109;
		this._lblPayrollEnteredData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblNoofPayroll.BackColor = System.Drawing.Color.White;
		this._lblNoofPayroll.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNoofPayroll.ForeColor = System.Drawing.Color.Black;
		this._lblNoofPayroll.Location = new System.Drawing.Point(8, 54);
		this._lblNoofPayroll.Name = "lblNoofPayroll";
		this._lblNoofPayroll.Size = new System.Drawing.Size(129, 23);
		this._lblNoofPayroll.TabIndex = 108;
		this._lblNoofPayroll.Text = "No. of Payroll Entered";
		this._lblNoofPayroll.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblNoofEmployeeData.BackColor = System.Drawing.Color.White;
		this._lblNoofEmployeeData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblNoofEmployeeData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNoofEmployeeData.ForeColor = System.Drawing.Color.Black;
		this._lblNoofEmployeeData.Location = new System.Drawing.Point(140, 22);
		this._lblNoofEmployeeData.Name = "lblNoofEmployeeData";
		this._lblNoofEmployeeData.Size = new System.Drawing.Size(105, 23);
		this._lblNoofEmployeeData.TabIndex = 107;
		this._lblNoofEmployeeData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblNoofEmployee.BackColor = System.Drawing.Color.White;
		this._lblNoofEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNoofEmployee.ForeColor = System.Drawing.Color.Black;
		this._lblNoofEmployee.Location = new System.Drawing.Point(9, 21);
		this._lblNoofEmployee.Name = "lblNoofEmployee";
		this._lblNoofEmployee.Size = new System.Drawing.Size(104, 24);
		this._lblNoofEmployee.TabIndex = 106;
		this._lblNoofEmployee.Text = "No. of Employee";
		this._lblNoofEmployee.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._grpGroup.Controls.Add(this._lblGroup);
		this._grpGroup.Controls.Add(this._cmbGroup);
		this._grpGroup.Controls.Add(this._optGroup);
		this._grpGroup.Controls.Add(this._optAllGroup);
		this._grpGroup.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpGroup.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpGroup.Location = new System.Drawing.Point(298, 227);
		this._grpGroup.Name = "grpGroup";
		this._grpGroup.Size = new System.Drawing.Size(310, 80);
		this._grpGroup.TabIndex = 5;
		this._grpGroup.TabStop = false;
		this._grpGroup.Text = "Group";
		this._lblGroup.BackColor = System.Drawing.Color.Transparent;
		this._lblGroup.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblGroup.ForeColor = System.Drawing.Color.Black;
		this._lblGroup.Location = new System.Drawing.Point(12, 44);
		this._lblGroup.Name = "lblGroup";
		this._lblGroup.Size = new System.Drawing.Size(48, 22);
		this._lblGroup.TabIndex = 406;
		this._lblGroup.Text = "Group";
		this._lblGroup.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._cmbGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbGroup.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbGroup.DisplayMember = "name";
		this._cmbGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbGroup.Enabled = false;
		this._cmbGroup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbGroup.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbGroup.ForeColor = System.Drawing.Color.Black;
		this._cmbGroup.Location = new System.Drawing.Point(97, 43);
		this._cmbGroup.Name = "cmbGroup";
		this._cmbGroup.Size = new System.Drawing.Size(197, 23);
		this._cmbGroup.TabIndex = 2;
		this._cmbGroup.ValueMember = "code";
		this._optGroup.AutoSize = true;
		this._optGroup.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optGroup.ForeColor = System.Drawing.Color.Black;
		this._optGroup.Location = new System.Drawing.Point(155, 22);
		this._optGroup.Name = "optGroup";
		this._optGroup.Size = new System.Drawing.Size(75, 19);
		this._optGroup.TabIndex = 1;
		this._optGroup.Text = "By Group";
		this._optGroup.UseVisualStyleBackColor = true;
		this._optAllGroup.AutoSize = true;
		this._optAllGroup.Checked = true;
		this._optAllGroup.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optAllGroup.ForeColor = System.Drawing.Color.Black;
		this._optAllGroup.Location = new System.Drawing.Point(15, 22);
		this._optAllGroup.Name = "optAllGroup";
		this._optAllGroup.Size = new System.Drawing.Size(76, 19);
		this._optAllGroup.TabIndex = 0;
		this._optAllGroup.TabStop = true;
		this._optAllGroup.Text = "All Group";
		this._optAllGroup.UseVisualStyleBackColor = true;
		this._grpDepartment.Controls.Add(this._Label1);
		this._grpDepartment.Controls.Add(this._cmbDepartment);
		this._grpDepartment.Controls.Add(this._optDepartment);
		this._grpDepartment.Controls.Add(this._optAllDepartment);
		this._grpDepartment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpDepartment.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpDepartment.Location = new System.Drawing.Point(298, 141);
		this._grpDepartment.Name = "grpDepartment";
		this._grpDepartment.Size = new System.Drawing.Size(310, 80);
		this._grpDepartment.TabIndex = 4;
		this._grpDepartment.TabStop = false;
		this._grpDepartment.Text = "Department";
		this._Label1.BackColor = System.Drawing.Color.Transparent;
		this._Label1.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._Label1.ForeColor = System.Drawing.Color.Black;
		this._Label1.Location = new System.Drawing.Point(12, 48);
		this._Label1.Name = "Label1";
		this._Label1.Size = new System.Drawing.Size(79, 23);
		this._Label1.TabIndex = 406;
		this._Label1.Text = "Department";
		this._Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._cmbDepartment.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbDepartment.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbDepartment.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbDepartment.DisplayMember = "name";
		this._cmbDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbDepartment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbDepartment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbDepartment.ForeColor = System.Drawing.Color.Black;
		this._cmbDepartment.Location = new System.Drawing.Point(97, 48);
		this._cmbDepartment.Name = "cmbDepartment";
		this._cmbDepartment.Size = new System.Drawing.Size(197, 23);
		this._cmbDepartment.TabIndex = 2;
		this._cmbDepartment.ValueMember = "code";
		this._optDepartment.AutoSize = true;
		this._optDepartment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optDepartment.ForeColor = System.Drawing.Color.Black;
		this._optDepartment.Location = new System.Drawing.Point(155, 22);
		this._optDepartment.Name = "optDepartment";
		this._optDepartment.Size = new System.Drawing.Size(109, 19);
		this._optDepartment.TabIndex = 1;
		this._optDepartment.Text = "By Department";
		this._optDepartment.UseVisualStyleBackColor = true;
		this._optAllDepartment.AutoSize = true;
		this._optAllDepartment.Checked = true;
		this._optAllDepartment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optAllDepartment.ForeColor = System.Drawing.Color.Black;
		this._optAllDepartment.Location = new System.Drawing.Point(15, 22);
		this._optAllDepartment.Name = "optAllDepartment";
		this._optAllDepartment.Size = new System.Drawing.Size(110, 19);
		this._optAllDepartment.TabIndex = 0;
		this._optAllDepartment.TabStop = true;
		this._optAllDepartment.Text = "All Department";
		this._optAllDepartment.UseVisualStyleBackColor = true;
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
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdAnnual.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this._grdAnnual.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdAnnual.Columns.AddRange(this._colEmployeeCode, this._colBenefitRefCode, this._colPayrollType, this._colSalaryRate, this._colPeriodMonth, this._colSalaryRateType, this._colDayCode, this._colDate, this._colCounter, this._colAbsent, this._colPresent, this._colTardiness, this._colUndertime, this._colDetailCode, this._colDetailName, this._colRemark, this._colAmount, this._colMWEAmount, this._colCola, this._colMWECola, this._colMWE);
		this._grdAnnual.DataMember = "RPPayroll";
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdAnnual.DefaultCellStyle = dataGridViewCellStyle3;
		this._grdAnnual.EnableHeadersVisualStyles = false;
		this._grdAnnual.GridColor = System.Drawing.Color.White;
		this._grdAnnual.Location = new System.Drawing.Point(10, 469);
		this._grdAnnual.Name = "grdAnnual";
		this._grdAnnual.ReadOnly = true;
		this._grdAnnual.RowHeadersVisible = false;
		dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
		this._grdAnnual.RowsDefaultCellStyle = dataGridViewCellStyle4;
		this._grdAnnual.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdAnnual.Size = new System.Drawing.Size(51, 41);
		this._grdAnnual.TabIndex = 76;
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
		this._colCounter.DataPropertyName = "counter";
		this._colCounter.HeaderText = "COUNTER";
		this._colCounter.Name = "colCounter";
		this._colCounter.ReadOnly = true;
		this._colAbsent.DataPropertyName = "hour_absent";
		dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle5.Format = "N2";
		dataGridViewCellStyle5.NullValue = null;
		this._colAbsent.DefaultCellStyle = dataGridViewCellStyle5;
		this._colAbsent.HeaderText = "ABSENT";
		this._colAbsent.Name = "colAbsent";
		this._colAbsent.ReadOnly = true;
		this._colAbsent.Width = 80;
		this._colPresent.DataPropertyName = "hour_attendance";
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle6.Format = "N2";
		this._colPresent.DefaultCellStyle = dataGridViewCellStyle6;
		this._colPresent.HeaderText = "PRESENT";
		this._colPresent.Name = "colPresent";
		this._colPresent.ReadOnly = true;
		this._colPresent.Width = 80;
		this._colTardiness.DataPropertyName = "hour_tardiness";
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle7.Format = "N2";
		this._colTardiness.DefaultCellStyle = dataGridViewCellStyle7;
		this._colTardiness.HeaderText = "TARDINESS";
		this._colTardiness.Name = "colTardiness";
		this._colTardiness.ReadOnly = true;
		this._colTardiness.Width = 80;
		this._colUndertime.DataPropertyName = "hour_undertime";
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle8.Format = "N2";
		this._colUndertime.DefaultCellStyle = dataGridViewCellStyle8;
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
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle9.Format = "N2";
		dataGridViewCellStyle9.NullValue = null;
		this._colAmount.DefaultCellStyle = dataGridViewCellStyle9;
		this._colAmount.HeaderText = "AMT";
		this._colAmount.Name = "colAmount";
		this._colAmount.ReadOnly = true;
		this._colAmount.Width = 80;
		this._colMWEAmount.DataPropertyName = "mwe_amount";
		dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle10.Format = "N2";
		this._colMWEAmount.DefaultCellStyle = dataGridViewCellStyle10;
		this._colMWEAmount.HeaderText = "MWE AMOUNT";
		this._colMWEAmount.Name = "colMWEAmount";
		this._colMWEAmount.ReadOnly = true;
		this._colMWEAmount.Width = 80;
		this._colCola.DataPropertyName = "cola";
		dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle11.Format = "N2";
		this._colCola.DefaultCellStyle = dataGridViewCellStyle11;
		this._colCola.HeaderText = "COLA";
		this._colCola.Name = "colCola";
		this._colCola.ReadOnly = true;
		this._colCola.Width = 80;
		this._colMWECola.DataPropertyName = "mwe_cola";
		dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle12.Format = "N2";
		this._colMWECola.DefaultCellStyle = dataGridViewCellStyle12;
		this._colMWECola.HeaderText = "MWE COLA";
		this._colMWECola.Name = "colMWECola";
		this._colMWECola.ReadOnly = true;
		this._colMWECola.Width = 80;
		this._colMWE.DataPropertyName = "mwe";
		this._colMWE.HeaderText = "MWE";
		this._colMWE.Name = "colMWE";
		this._colMWE.ReadOnly = true;
		this._lblAccessDepartment.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._lblAccessDepartment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAccessDepartment.ForeColor = System.Drawing.Color.White;
		this._lblAccessDepartment.Location = new System.Drawing.Point(10, 53);
		this._lblAccessDepartment.Name = "lblAccessDepartment";
		this._lblAccessDepartment.Size = new System.Drawing.Size(630, 26);
		this._lblAccessDepartment.TabIndex = 103;
		this._lblAccessDepartment.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._sdlgFile.Filter = "All Files (*.*)|*.*";
		this._pnlProgressBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlProgressBar.Controls.Add(this._prbProgress);
		this._pnlProgressBar.Location = new System.Drawing.Point(168, 235);
		this._pnlProgressBar.Name = "pnlProgressBar";
		this._pnlProgressBar.Size = new System.Drawing.Size(317, 50);
		this._pnlProgressBar.TabIndex = 112;
		this._pnlProgressBar.Visible = false;
		this._prbProgress.Location = new System.Drawing.Point(13, 13);
		this._prbProgress.Name = "prbProgress";
		this._prbProgress.Size = new System.Drawing.Size(289, 23);
		this._prbProgress.TabIndex = 79;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(653, 540);
		base.Controls.Add(this._pnlProgressBar);
		base.Controls.Add(this._lblAccessDepartment);
		base.Controls.Add(this._pnlData);
		base.Controls.Add(this._grdAnnual);
		base.Margin = new System.Windows.Forms.Padding(4);
		base.Name = "frmRPPayroll";
		base.Controls.SetChildIndex(this._grdAnnual, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this._lblAccessDepartment, 0);
		base.Controls.SetChildIndex(this._pnlProgressBar, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		this._grpFile.ResumeLayout(false);
		this._grpFile.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._nudOtherYear).EndInit();
		((System.ComponentModel.ISupportInitialize)this._nudOtherMonth).EndInit();
		this._grpType.ResumeLayout(false);
		this._grpType.PerformLayout();
		this._grpStyle.ResumeLayout(false);
		this._grpStyle.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._picStatus).EndInit();
		this._grpPayslip.ResumeLayout(false);
		this._grpGroup.ResumeLayout(false);
		this._grpGroup.PerformLayout();
		this._grpDepartment.ResumeLayout(false);
		this._grpDepartment.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._grdAnnual).EndInit();
		this._pnlProgressBar.ResumeLayout(false);
		base.ResumeLayout(false);
	}

	private void MonthFill(double dblCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[11];
		myMonthDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS ref_code, 0 AS period_month, '' AS payroll_type, 0.0 AS salary_rate, '' AS salary_rate_type, 0 AS day_type_code, 0.0 AS hour_absent, 0.0 AS hour_attendance, 0.0 AS hour_tardiness, 0.0 AS hour_undertime, 0 AS detail_code, CONVERT(date, '01/01/0001') AS [date], '' AS detail_name, '' AS remark, 0.0 AS amount, 0.0 AS mwe_amount, 0.0 AS cola, 0.0 AS mwe_cola, '' AS MWE, 0 AS trip_code, '' AS trip_name, 0 AS trip_type_code, '' AS trip_type_name FROM Payroll WHERE ref_code = 0", selectConnection);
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
		DataColumn[] array2 = new DataColumn[11];
		myMonthDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS ref_code, 0 AS period_month, '' AS payroll_type, 0.0 AS salary_rate, '' AS salary_rate_type, 0 AS day_type_code, 0.0 AS hour_absent, 0.0 AS hour_attendance, 0.0 AS hour_tardiness, 0.0 AS hour_undertime, 0 AS detail_code, CONVERT(date, '01/01/0001') AS [date], '' AS detail_name, '' AS remark, 0.0 AS amount, 0.0 AS mwe_amount, 0.0 AS cola, 0.0 AS mwe_cola, '' AS MWE, 0 AS trip_code, '' AS trip_name, 0 AS trip_type_code, '' AS trip_type_name FROM Payroll WHERE ref_code = 0", selectConnection);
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
		myMonthDAGrid = new SqlDataAdapter("SELECT code, last_name, first_name, middle_name, suffix, pagibig, philhealth, sss, tin, (SELECT TOP 1 Tax_Status.name FROM Employee_Tax_Status INNER JOIN Tax_Status ON Employee_Tax_Status.tax_status_code = Tax_Status.code WHERE employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeEndSelection) + "' ORDER BY [date] DESC) AS status, alias, CASE Employee_Status.status WHEN 1 THEN 'Y' ELSE '' END AS employee_freeze FROM Employee LEFT JOIN Employee_Status ON Employee.code = Employee_Status.employee_code", selectConnection);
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
		DataColumn[] array6 = new DataColumn[11];
		myMonthDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS ref_code, 0 AS period_month, '' AS payroll_type, 0.0 AS salary_rate, '' AS salary_rate_type, 0 AS day_type_code, 0.0 AS hour_absent, 0.0 AS hour_attendance, 0.0 AS hour_tardiness, 0.0 AS hour_undertime, 0 AS detail_code, CONVERT(date, '01/01/0001') AS [date], '' AS detail_name, '' AS remark, 0.0 AS amount, 0.0 AS mwe_amount, 0.0 AS cola, 0.0 AS mwe_cola, '' AS MWE, 0 AS trip_code, '' AS trip_name, 0 AS trip_type_code, '' AS trip_type_name FROM Payroll WHERE ref_code = 0", selectConnection);
		myMonthDAGrid.Fill(myMonthDSGrid, "RPHiddenBenefit");
		array6[0] = myMonthDSGrid.Tables[5].Columns["employee_code"];
		array6[1] = myMonthDSGrid.Tables[5].Columns["ref_code"];
		array6[2] = myMonthDSGrid.Tables[5].Columns["period_month"];
		array6[3] = myMonthDSGrid.Tables[5].Columns["payroll_type"];
		array6[4] = myMonthDSGrid.Tables[5].Columns["salary_rate"];
		array6[5] = myMonthDSGrid.Tables[5].Columns["salary_rate_type"];
		array6[6] = myMonthDSGrid.Tables[5].Columns["day_type_code"];
		array6[7] = myMonthDSGrid.Tables[5].Columns["date"];
		array6[8] = myMonthDSGrid.Tables[5].Columns["detail_code"];
		array6[9] = myMonthDSGrid.Tables[5].Columns["trip_code"];
		array6[10] = myMonthDSGrid.Tables[5].Columns["trip_type_code"];
		myMonthDSGrid.Tables[5].PrimaryKey = array6;
		DataColumn[] array7 = new DataColumn[8];
		myMonthDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS ref_code, 0 AS period_month, CONVERT(date, '01/01/0001') AS date_day, 0 AS trip_code, '' AS trip_name, 0 AS destination_code, 0 AS trip_type_code, '' AS trip_type_name, '' AS basic_mode, 0.0 AS salary, 0.0 AS eemr, 0.0 AS cola, '' AS mwe, 0.0 AS no_work, 0.0 AS present FROM Payroll WHERE ref_code = 0", selectConnection);
		myMonthDAGrid.Fill(myMonthDSGrid, "RPPayrollTrip");
		array7[0] = myMonthDSGrid.Tables[6].Columns["employee_code"];
		array7[1] = myMonthDSGrid.Tables[6].Columns["ref_code"];
		array7[2] = myMonthDSGrid.Tables[6].Columns["period_month"];
		array7[3] = myMonthDSGrid.Tables[6].Columns["date_day"];
		array7[4] = myMonthDSGrid.Tables[6].Columns["trip_code"];
		array7[5] = myMonthDSGrid.Tables[6].Columns["destination_code"];
		array7[6] = myMonthDSGrid.Tables[6].Columns["trip_type_code"];
		array7[7] = myMonthDSGrid.Tables[6].Columns["basic_mode"];
		myMonthDSGrid.Tables[6].PrimaryKey = array7;
	}

	private void MonthGridDelete()
	{
		myMonthDSGrid.Clear();
	}

	private void ExcelFill()
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[1];
		myExcelDAGrid = new SqlDataAdapter(strGlobeEmployeeSQL, selectConnection);
		myExcelDAGrid.Fill(myExcelDSGrid, "Employee");
		array[0] = myExcelDSGrid.Tables[0].Columns["code"];
		myExcelDSGrid.Tables[0].PrimaryKey = array;
	}

	private void ExcelGridDelete()
	{
		myExcelDSGrid.Clear();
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

	private void CheckEnteredPayroll()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		int num = 0;
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = "SELECT COUNT(*) FROM Employee WHERE code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE status = 'O' AND '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' <= end_date  AND '" + Strings.Format(datGlobeEndSelection, "MM/dd/yyyy") + "' >= [start_date])";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			lblNoofEmployeeData.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)), "0");
			Conversions.ToInteger(sqlDataReader.GetValue(0));
		}
		else
		{
			lblNoofEmployeeData.Text = "0";
		}
		sqlDataReader.Close();
		num = 0;
		sqlCommand.CommandText = "SELECT COUNT(*) FROM Payroll WHERE period_year = " + Conversions.ToString(nudOtherYear.Value) + " AND period_month = " + Conversions.ToString(nudOtherMonth.Value);
		sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0))))
			{
				num = Conversions.ToInteger(sqlDataReader.GetValue(0));
			}
		}
		else
		{
			num = 0;
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		if (num == 0)
		{
			lblPayrollEnteredData.Text = "0";
		}
		else
		{
			lblPayrollEnteredData.Text = Conversions.ToString(num);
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
		bool flag6 = false;
		bool flag7 = false;
		bool flag8 = false;
		bool flag9 = false;
		bool flag10 = false;
		decimal num55 = 0m;
		int num56 = 0;
		decimal num57 = 0m;
		decimal num58 = 0m;
		decimal num59 = 0m;
		int num60 = 0;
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
					num59 = Conversions.ToDecimal(Operators.AddObject(num59, dataRow["amount"]));
				}
			}
		}
		dataTable = ((Operators.CompareString(strTableMode, "MONTH", TextCompare: false) != 0) ? myMonthDSGrid.Tables["RPPayrollAnnual"] : myMonthDSGrid.Tables["RPPayroll"]);
		DataRow[] array4 = dataTable.Select("ref_code = " + Conversions.ToString(dblRefCode) + " AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND payroll_type <> 'D'");
		foreach (DataRow dataRow in array4)
		{
			num60 = Conversions.ToInteger(dataRow["period_month"]);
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
		SqlDataReader sqlDataReader;
		if (num60 == 0)
		{
			sqlCommand.Connection = sqlConnection;
			sqlConnection.Open();
			sqlCommand.CommandText = "SELECT period_month FROM Payroll WHERE ref_code = " + Conversions.ToString(dblRefCode);
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				num60 = Conversions.ToInteger(sqlDataReader.GetValue(0));
			}
			sqlDataReader.Close();
			sqlConnection.Close();
		}
		decimal num61 = 0m;
		if (Operators.CompareString(strComputeMode, "ANNUAL", TextCompare: false) == 0)
		{
			dataTable = myMonthDSGrid.Tables["RPPayrollDeMinimis"];
			sqlCommand.Connection = sqlConnection;
			sqlConnection.Open();
			sqlCommand.CommandText = "SELECT Benefit.code FROM Benefit WHERE [type] = 'D'";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				decimal num62 = default;
				decimal num63 = default;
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
						num62 = Conversions.ToDecimal(dataRow["max_amount"]);
						object left3 = dataRow["pay_period"];
						if (Operators.ConditionalCompareObjectEqual(left3, "D", TextCompare: false))
						{
							if (Operators.ConditionalCompareObjectGreater(dataRow["amount"], num62, TextCompare: false))
							{
								num61 = Conversions.ToDecimal(Operators.AddObject(num61, Operators.SubtractObject(dataRow["amount"], num62)));
								num9 = decimal.Add(num9, num62);
								num7 = Conversions.ToDecimal(Operators.AddObject(num7, Operators.SubtractObject(dataRow["amount"], num62)));
							}
							else
							{
								num9 = Conversions.ToDecimal(Operators.AddObject(num9, dataRow["amount"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left3, "M", TextCompare: false))
						{
							num63 = Conversions.ToDecimal(Operators.AddObject(num63, dataRow["amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left3, "Y", TextCompare: false))
						{
							if (Operators.CompareString(strComputeMode, "ANNUAL", TextCompare: false) == 0)
							{
								num63 = Conversions.ToDecimal(Operators.AddObject(num63, dataRow["amount"]));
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
						if (decimal.Compare(num63, decimal.Multiply(num62, 12m)) > 0)
						{
							num61 = decimal.Subtract(decimal.Add(num61, num63), decimal.Multiply(num62, 12m));
							num9 = decimal.Add(num9, decimal.Multiply(num62, 12m));
							num7 = decimal.Add(num7, decimal.Subtract(num63, decimal.Multiply(num62, 12m)));
						}
						else
						{
							num9 = decimal.Add(num9, num63);
						}
						break;
					case "Y":
						if (Operators.CompareString(strComputeMode, "ANNUAL", TextCompare: false) == 0)
						{
							if (decimal.Compare(num63, num62) > 0)
							{
								num61 = decimal.Subtract(decimal.Add(num61, num63), num62);
								num9 = decimal.Add(num9, num62);
								num7 = decimal.Add(num7, decimal.Subtract(num63, num62));
							}
							else
							{
								num9 = decimal.Add(num9, num63);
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
							num52 = ((!flag2) ? Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num49) * (sqlDataReader.GetSqlMoney(5).ToDouble() / 100.0), "#.00")) : Conversions.ToDecimal(Strings.Format(Convert.ToDouble(decimal.Add(num, num2)) * (sqlDataReader.GetSqlMoney(5).ToDouble() / 100.0), "#.00")));
							if (decimal.Compare(num52, Conversion.Int(num52)) == 0)
							{
								num51 = Conversions.ToDecimal(Strings.Format(decimal.Divide(num52, 2m), "#.00"));
								Conversions.ToDecimal(Strings.Format(decimal.Divide(num52, 2m), "#.00"));
							}
							else
							{
								num53 = 0m;
								num53 = Conversions.ToDecimal(Strings.Format(decimal.Divide(num52, 2m), "#.00"));
								if (decimal.Compare(decimal.Add(num53, num53), num52) > 0)
								{
									num51 = decimal.Subtract(num52, num53);
								}
								else
								{
									num51 = Conversions.ToDecimal(Strings.Format(decimal.Divide(num52, 2m), "#.00"));
									Conversions.ToDecimal(Strings.Format(decimal.Divide(num52, 2m), "#.00"));
								}
							}
						}
						else if (Operators.CompareString(sqlDataReader.GetString(6).Trim(), "I", TextCompare: false) == 0)
						{
							if (flag2)
							{
								num51 = Conversions.ToDecimal(Strings.Format(Convert.ToDouble(decimal.Add(num, num2)) * (sqlDataReader.GetSqlMoney(5).ToDouble() / 100.0), "#.00"));
								Conversions.ToDecimal(Strings.Format(Convert.ToDouble(decimal.Add(num, num2)) * (sqlDataReader.GetSqlMoney(4).ToDouble() / 100.0), "#.00"));
							}
							else
							{
								num51 = Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num49) * (sqlDataReader.GetSqlMoney(5).ToDouble() / 100.0), "#.00"));
								Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num49) * (sqlDataReader.GetSqlMoney(4).ToDouble() / 100.0), "#.00"));
							}
						}
						else
						{
							num51 = Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(5).ToDouble(), "#.00"));
							Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(4).ToDouble(), "#.00"));
						}
					}
					else
					{
						num51 = 0m;
					}
				}
				else
				{
					num51 = 0m;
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
							num52 = ((!flag2) ? Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num49) * (sqlDataReader.GetSqlMoney(5).ToDouble() / 100.0), "#.00")) : Conversions.ToDecimal(Strings.Format(Convert.ToDouble(decManualBaseAmount) * (sqlDataReader.GetSqlMoney(5).ToDouble() / 100.0), "#.00")));
							if (decimal.Compare(num52, Conversion.Int(num52)) == 0)
							{
								num51 = Conversions.ToDecimal(Strings.Format(decimal.Divide(num52, 2m), "#.00"));
								Conversions.ToDecimal(Strings.Format(decimal.Divide(num52, 2m), "#.00"));
							}
							else
							{
								num53 = 0m;
								num53 = Conversions.ToDecimal(Strings.Format(decimal.Divide(num52, 2m), "#.00"));
								if (decimal.Compare(decimal.Add(num53, num53), num52) > 0)
								{
									num51 = decimal.Subtract(num52, num53);
								}
								else
								{
									num51 = Conversions.ToDecimal(Strings.Format(decimal.Divide(num52, 2m), "#.00"));
									Conversions.ToDecimal(Strings.Format(decimal.Divide(num52, 2m), "#.00"));
								}
							}
						}
						else if (Operators.CompareString(sqlDataReader.GetString(6).Trim(), "I", TextCompare: false) == 0)
						{
							if (flag2)
							{
								num51 = Conversions.ToDecimal(Strings.Format(Convert.ToDouble(decManualBaseAmount) * (sqlDataReader.GetSqlMoney(5).ToDouble() / 100.0), "#.00"));
								Conversions.ToDecimal(Strings.Format(Convert.ToDouble(decManualBaseAmount) * (sqlDataReader.GetSqlMoney(4).ToDouble() / 100.0), "#.00"));
							}
							else
							{
								num51 = Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num49) * (sqlDataReader.GetSqlMoney(5).ToDouble() / 100.0), "#.00"));
								Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num49) * (sqlDataReader.GetSqlMoney(4).ToDouble() / 100.0), "#.00"));
							}
						}
						else
						{
							num51 = Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(5).ToDouble(), "#.00"));
							Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(4).ToDouble(), "#.00"));
						}
					}
					else
					{
						num51 = 0m;
					}
				}
				else
				{
					num51 = 0m;
				}
				sqlDataReader.Close();
			}
		}
		if (flag | flag5)
		{
			decimal num64 = 0m;
			sqlCommand.CommandText = "SELECT TOP 1 max_share_ee FROM Table_Pagibig WHERE [date] <='" + Conversions.ToString(datEndCoverage) + "' ORDER BY [date] DESC";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				num64 = Conversions.ToDecimal(sqlDataReader.GetValue(0));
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
					if (decimal.Compare(num50, num64) > 0)
					{
						num50 = num64;
					}
				}
				else
				{
					num50 = 0m;
				}
			}
			else
			{
				num50 = 0m;
			}
			sqlDataReader.Close();
			num50 = Conversions.ToDecimal(Strings.Format(num50, "#,###.00"));
		}
		if (flag3 | flag5)
		{
			if (Operators.CompareString(strManualBase, "N", TextCompare: false) == 0)
			{
				sqlCommand.CommandText = "SELECT code, [date], basic_salary, overtime_salary, cola, deminimis_benefit, other_compensation FROM Table_SSS WHERE [date] <='" + Conversions.ToString(datEndCoverage) + "' ORDER BY [date] DESC";
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					num56 = Conversions.ToInteger(sqlDataReader.GetValue(0));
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
				num55 = 0m;
				if (flag6)
				{
					num55 = decimal.Add(decimal.Add(num55, num), num2);
				}
				if (flag7)
				{
					num55 = decimal.Add(decimal.Add(num55, num15), num16);
				}
				if (flag8)
				{
					num55 = decimal.Add(decimal.Add(num55, num17), num18);
				}
				if (flag9)
				{
					num55 = decimal.Add(decimal.Add(num55, num9), num10);
				}
				if (flag10)
				{
					num55 = decimal.Add(decimal.Add(decimal.Add(decimal.Add(num55, num13), num14), num3), num4);
				}
				num55 = Conversions.ToDecimal(Strings.Format(num55, "#,###.00"));
				if (flag3)
				{
					sqlCommand.CommandText = "SELECT bracket, from_range, to_range, employer, employee, ec, mf_employer, mf_employee FROM Table_SSS_Detail WHERE (from_range <= " + Conversions.ToString(num55) + " AND to_range >= " + Conversions.ToString(num55) + ") AND ref_code = " + Conversions.ToString(num56);
				}
				else
				{
					sqlCommand.CommandText = "SELECT bracket, from_range, to_range, employer, employee, ec, mf_employer, mf_employee FROM Table_SSS_Detail WHERE (from_range <= " + Conversions.ToString(num49) + " AND to_range >= " + Conversions.ToString(num49) + ") AND ref_code = " + Conversions.ToString(num56);
				}
				sqlDataReader = sqlCommand.ExecuteReader();
				num54 = ((!sqlDataReader.Read()) ? 0m : Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(4).ToDouble() + sqlDataReader.GetSqlMoney(7).ToDouble(), "#.00")));
				sqlDataReader.Close();
			}
			else
			{
				sqlCommand.CommandText = "SELECT code, [date], basic_salary, overtime_salary, cola, deminimis_benefit, other_compensation FROM Table_SSS WHERE [date] <='" + Conversions.ToString(datEndCoverage) + "' ORDER BY [date] DESC";
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					num56 = Conversions.ToInteger(sqlDataReader.GetValue(0));
				}
				sqlDataReader.Close();
				num55 = decimal.Add(0m, decManualBaseAmount);
				num55 = Conversions.ToDecimal(Strings.Format(num55, "#,###.00"));
				if (flag3)
				{
					sqlCommand.CommandText = "SELECT bracket, from_range, to_range, employer, employee, ec, mf_employer, mf_employee FROM Table_SSS_Detail WHERE (from_range <= " + Conversions.ToString(num55) + " AND to_range >= " + Conversions.ToString(num55) + ") AND ref_code = " + Conversions.ToString(num56);
				}
				else
				{
					sqlCommand.CommandText = "SELECT bracket, from_range, to_range, employer, employee, ec, mf_employer, mf_employee FROM Table_SSS_Detail WHERE (from_range <= " + Conversions.ToString(num49) + " AND to_range >= " + Conversions.ToString(num49) + ") AND ref_code = " + Conversions.ToString(num56);
				}
				sqlDataReader = sqlCommand.ExecuteReader();
				num54 = ((!sqlDataReader.Read()) ? 0m : Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(4).ToDouble() + sqlDataReader.GetSqlMoney(7).ToDouble(), "#.00")));
				sqlDataReader.Close();
			}
		}
		if (optIncludeAdjustment.Checked)
		{
			dataTable = ((Operators.CompareString(strTableMode, "MONTH", TextCompare: false) != 0) ? myMonthDSGrid.Tables["RPPayrollAnnual"] : myMonthDSGrid.Tables["RPPayroll"]);
			decimal num65 = 0m;
			sqlCommand.CommandText = "SELECT -SUM(amount) FROM Payroll_Adjustment INNER JOIN Adjustment ON Payroll_Adjustment.adjustment_code = Adjustment.code WHERE ref_code = " + Conversions.ToString(dblRefCode) + " AND Adjustment.type = 'C' AND date_day BETWEEN '" + Strings.Format(datBeginCoverage, "MM/dd/yyyy") + "' AND '" + Strings.Format(datEndCoverage, "MM/dd/yyyy") + "'";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				num65 = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)))) ? Conversions.ToDecimal(Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)), "#,##0.00")) : 0m);
			}
			else
			{
				num65 = 0m;
			}
			sqlDataReader.Close();
			if (decimal.Compare(num65, 0m) != 0)
			{
				array[0] = intEmployeeCode;
				array[1] = dblRefCode;
				array[2] = num60;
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
				dataRow["period_month"] = num60;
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
				dataRow["amount"] = num65;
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
			num42 = decimal.Add(num42, num51);
			num43 = decimal.Add(num43, num54);
			decimal d = 0m;
			decimal d2 = 0m;
			decimal d3 = 0m;
			decimal d4 = 0m;
			decimal num66 = 0m;
			sqlCommand.CommandText = "SELECT SUM(nt_basic_salary) AS nt_basic_salary, SUM(nt_holiday) AS nt_holiday, SUM(nt_ot) AS nt_ot, SUM(nt_nd) AS nt_nd, SUM(nt_hazard) AS nt_hazard, SUM(nt_13th_month) AS nt_13th_month, SUM(nt_de_minimis) AS nt_de_minimis, SUM(nt_contribution) AS nt_contribution, SUM(nt_other_compensation) AS nt_other_compensation, SUM(t_13th_month) AS t_13th_month, SUM(t_basic_salary) AS t_basic_salary, SUM(t_other_compensation) AS t_other_compensation, SUM(tax_withheld) AS tax_withheld FROM Previous_Employment WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + " AND period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear) + " AND period_month <= " + Conversions.ToString(intGlobeWithinCurrentEndPeriodMonth) + " GROUP BY employee_code";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				Conversions.ToDecimal(sqlDataReader.GetValue(0));
				Conversions.ToDecimal(sqlDataReader.GetValue(1));
				Conversions.ToDecimal(sqlDataReader.GetValue(2));
				Conversions.ToDecimal(sqlDataReader.GetValue(3));
				Conversions.ToDecimal(sqlDataReader.GetValue(4));
				d = Conversions.ToDecimal(sqlDataReader.GetValue(5));
				Conversions.ToDecimal(sqlDataReader.GetValue(6));
				Conversions.ToDecimal(sqlDataReader.GetValue(7));
				Conversions.ToDecimal(sqlDataReader.GetValue(8));
				d2 = Conversions.ToDecimal(sqlDataReader.GetValue(9));
				d3 = Conversions.ToDecimal(sqlDataReader.GetValue(10));
				d4 = Conversions.ToDecimal(sqlDataReader.GetValue(11));
				num66 = Conversions.ToDecimal(sqlDataReader.GetValue(12));
			}
			sqlDataReader.Close();
			decimal d5 = 0m;
			decimal d6 = 0m;
			decimal d7 = 0m;
			decimal d8 = 0m;
			decimal d9 = 0m;
			decimal d10 = 0m;
			decimal d11 = 0m;
			sqlCommand.CommandText = "SELECT SUM(nt_basic_salary) AS nt_basic_salary, SUM(nt_holiday) AS nt_holiday, SUM(nt_ot) AS nt_ot, SUM(nt_nd) AS nt_nd, SUM(nt_hazard) AS nt_hazard, SUM(nt_other_benefit) AS nt_other_benefit, SUM(nt_de_minimis) AS nt_de_minimis, SUM(nt_contribution) AS nt_contribution, SUM(nt_other_compensation) AS nt_other_compensation, SUM(t_other_benefit) AS t_other_benefit, SUM(t_basic_salary) AS t_basic_salary, SUM(t_other_compensation) AS t_other_compensation, SUM(tax_withheld) AS tax_withheld FROM Current_Employment WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + " AND period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear) + " AND period_month <= " + Conversions.ToString(intGlobeWithinCurrentEndPeriodMonth) + " GROUP BY employee_code";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				d5 = Conversions.ToDecimal(sqlDataReader.GetValue(0));
				Conversions.ToDecimal(sqlDataReader.GetValue(1));
				Conversions.ToDecimal(sqlDataReader.GetValue(2));
				Conversions.ToDecimal(sqlDataReader.GetValue(3));
				Conversions.ToDecimal(sqlDataReader.GetValue(4));
				d6 = Conversions.ToDecimal(sqlDataReader.GetValue(5));
				Conversions.ToDecimal(sqlDataReader.GetValue(6));
				d7 = Conversions.ToDecimal(sqlDataReader.GetValue(7));
				Conversions.ToDecimal(sqlDataReader.GetValue(8));
				d8 = Conversions.ToDecimal(sqlDataReader.GetValue(9));
				d9 = Conversions.ToDecimal(sqlDataReader.GetValue(10));
				d10 = Conversions.ToDecimal(sqlDataReader.GetValue(11));
				d11 = Conversions.ToDecimal(sqlDataReader.GetValue(12));
			}
			sqlDataReader.Close();
			bool flag11 = false;
			decimal num67 = CheckEmploymentDayCalendarYear(intEmployeeCode, datBeginCoverage, datEndCoverage);
			if (decimal.Compare(num67, 365m) > 0)
			{
				num67 = 365m;
			}
			intGlobeAnnualEmployeeEmploymentCalendarYearDays = Convert.ToInt32(decimal.Add(new decimal(intGlobeAnnualEmployeeEmploymentCalendarYearDays), num67));
			if (intGlobeAnnualEmployeeEmploymentCalendarYearDays >= 30)
			{
				flag11 = true;
			}
			if (flag11)
			{
				num45 = Conversions.ToDecimal(Strings.Format(decimal.Divide(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num, num2), num39), num40), d5), d9), ComputeLeaveWithPayBasic(intEmployeeCode, datBeginCoverage, datEndCoverage)), 12m), "#,##0.00"));
				if (decimal.Compare(num45, decGlobePrintedFor13thMonth) > 0)
				{
					num46 = decimal.Subtract(num45, decGlobePrintedFor13thMonth);
					decGlobePrintedFor13thMonth = decimal.Add(decGlobePrintedFor13thMonth, decimal.Subtract(num45, decGlobePrintedFor13thMonth));
				}
				else
				{
					num46 = 0m;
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
			bool flag12 = false;
			decimal num68 = 0m;
			decimal num69 = 0m;
			decimal num70 = 0m;
			decimal num71 = 0m;
			num67 = CheckEmploymentDayEndCalendarYear(intEmployeeCode, datBeginCoverage, datEndCoverage);
			intGlobeAnnualEmployeeEmploymentEndCalendarYearDays = Convert.ToInt32(decimal.Add(new decimal(intGlobeAnnualEmployeeEmploymentEndCalendarYearDays), num67));
			if (intGlobeAnnualEmployeeEmploymentEndCalendarYearDays >= 365)
			{
				flag12 = true;
			}
			if (flag12)
			{
				num68 = GetLeaveWithPay(intEmployeeCode, datBeginCoverage, datEndCoverage);
				num69 = modFunctions.GetCurrentSIL(datEndCoverage, ref strProRata, intEmployeeCode);
				num71 = modFunctions.GetCurrentSalaryRate(intEmployeeCode, datEndCoverage);
				if (decimal.Compare(num68, 0m) == 0)
				{
					num47 = ((Operators.CompareString(strProRata, "Y", TextCompare: false) != 0) ? Conversions.ToDecimal(Strings.Format(decimal.Multiply(num71, num69), "#,##0.00")) : Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num71) * ((double)intGlobeAnnualEmployeeEmploymentCalendarYearDays / 365.0 * Convert.ToDouble(num69)), "#,##0.00")));
				}
				else
				{
					num68 = decimal.Divide(num68, 8m);
					if (decimal.Compare(num68, num69) < 0)
					{
						num70 = decimal.Subtract(num69, num68);
						num47 = ((Operators.CompareString(strProRata, "Y", TextCompare: false) != 0) ? Conversions.ToDecimal(Strings.Format(decimal.Multiply(num71, num70), "#,##0.00")) : Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num71) * ((double)intGlobeAnnualEmployeeEmploymentCalendarYearDays / 365.0 * Convert.ToDouble(num70)), "#,##0.00")));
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
			num23 = decimal.Add(num23, num61);
			decimal num72 = 0m;
			sqlCommand.CommandText = "SELECT max_other_benefit, max_health_insurance FROM Table_Annual_Tax WHERE Table_Annual_Tax.[date] <='" + Conversions.ToString(datEndCoverage) + "' ORDER BY Table_Annual_Tax.[date] DESC";
			sqlDataReader = sqlCommand.ExecuteReader();
			num72 = ((!sqlDataReader.Read()) ? 0m : Conversions.ToDecimal(sqlDataReader.GetValue(0)));
			sqlDataReader.Close();
			num23 = decimal.Add(num23, d);
			num23 = decimal.Add(num23, d6);
			num23 = decimal.Add(num23, num59);
			if (decimal.Compare(num23, num72) > 0)
			{
				num31 = decimal.Add(num31, decimal.Subtract(num23, num72));
				num23 = num72;
			}
			num57 = decimal.Subtract(decimal.Subtract(decimal.Subtract(decimal.Add(decimal.Add(decimal.Add(num21, num33), num31), num35), num41), num42), num43);
			num57 = decimal.Add(decimal.Add(decimal.Add(num57, d2), d3), d4);
			num57 = decimal.Add(decimal.Add(decimal.Add(num57, d8), d9), d10);
			num57 = decimal.Subtract(decimal.Subtract(num57, num29), num30);
			num57 = decimal.Subtract(num57, d7);
			string text2 = "";
			int num73 = 0;
			decimal num74 = 0m;
			sqlCommand.CommandText = "SELECT TOP 1 Tax_Status.personal_exemption, no_children FROM Tax_Status INNER JOIN Employee_Tax_Status ON Tax_Status.code = Employee_Tax_Status.tax_status_code AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [date] <= '" + Conversions.ToString(datEndCoverage) + "' ORDER BY Employee_Tax_Status.[date] DESC";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				text2 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0)));
				num73 = Conversions.ToInteger(sqlDataReader.GetValue(1));
			}
			else
			{
				text2 = "";
				num73 = 0;
			}
			sqlDataReader.Close();
			sqlCommand.CommandText = "SELECT TOP 1 * FROM Table_Annual_Tax WHERE [date] <= '" + Conversions.ToString(datEndCoverage) + "' ORDER BY [date] DESC";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				switch (text2)
				{
				case "Single":
					num74 = Conversions.ToDecimal(sqlDataReader.GetValue(2));
					break;
				case "Married":
					num74 = Conversions.ToDecimal(sqlDataReader.GetValue(3));
					break;
				case "None":
					num74 = 0m;
					break;
				}
				num74 = Conversions.ToDecimal(Operators.AddObject(num74, Operators.MultiplyObject(num73, sqlDataReader.GetValue(4))));
			}
			else
			{
				num74 = 0m;
			}
			sqlDataReader.Close();
			num57 = decimal.Subtract(num57, num74);
			if (Operators.CompareString(modVariable.strShareCompanyConnectionName, "OceanCoast", TextCompare: false) == 0 && !flag4)
			{
				num58 = 0m;
			}
			else
			{
				sqlCommand.CommandText = "SELECT from_range, tax_due, percent_over FROM Table_Annual_Tax INNER JOIN Table_Annual_Tax_Detail ON Table_Annual_Tax.code = Table_Annual_Tax_Detail.ref_code WHERE (from_range <= " + Conversions.ToString(num57) + " AND to_range >= " + Conversions.ToString(num57) + ") AND Table_Annual_Tax.[date] <='" + Conversions.ToString(datEndCoverage) + "' ORDER BY Table_Annual_Tax.[date] DESC";
				sqlDataReader = sqlCommand.ExecuteReader();
				num58 = ((!sqlDataReader.Read()) ? 0m : Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(1).ToDouble() + (Convert.ToDouble(num57) - (sqlDataReader.GetSqlMoney(0).ToDouble() - 0.01)) * (sqlDataReader.GetSqlMoney(2).ToDouble() / 100.0), "#.00")));
				sqlDataReader.Close();
			}
			string text3 = "";
			text3 = Strings.Format(num58, "0.00");
			if (Conversions.ToDouble(Strings.Right(text3, 2)) >= 50.0)
			{
				num58 = decimal.Add(decimal.Truncate(num58), 1m);
			}
			else
			{
				num58 = ((decimal.Compare(decimal.Truncate(new decimal(Conversions.ToDouble(text3))), decimal.Truncate(num58)) <= 0) ? decimal.Truncate(num58) : decimal.Add(decimal.Truncate(num58), 1m));
			}
			num58 = decimal.Subtract(num58, num44);
			num58 = decimal.Subtract(num58, decimal.Subtract(decimal.Add(num66, d11), decGlobeClaimTaxWithheld));
			decGlobeClaimTaxWithheld = decimal.Add(decimal.Add(decGlobeClaimTaxWithheld, num66), d11);
		}
		else if (flag4)
		{
			num57 = decimal.Subtract(decimal.Subtract(decimal.Subtract(decimal.Add(decimal.Add(decimal.Add(num, num15), num13), num17), num50), num51), num54);
			num57 = decimal.Subtract(decimal.Subtract(num57, num11), num12);
			sqlCommand.CommandText = "SELECT from_range, tax_due, percent_over FROM Table_Withholding_Tax INNER JOIN Table_Withholding_Tax_Detail ON Table_Withholding_Tax.code = Table_Withholding_Tax_Detail.ref_code WHERE (from_range <= " + Conversions.ToString(num57) + " AND to_range >= " + Conversions.ToString(num57) + ") AND Table_Withholding_Tax.[date] <='" + Conversions.ToString(datEndCoverage) + "' ORDER BY Table_Withholding_Tax.[date] DESC";
			sqlDataReader = sqlCommand.ExecuteReader();
			num58 = ((!sqlDataReader.Read()) ? 0m : Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(1).ToDouble() + (Convert.ToDouble(num57) - (sqlDataReader.GetSqlMoney(0).ToDouble() - 0.01)) * (sqlDataReader.GetSqlMoney(2).ToDouble() / 100.0), "#.00")));
			sqlDataReader.Close();
		}
		else
		{
			num58 = 0m;
		}
		sqlConnection.Close();
		dataTable = ((Operators.CompareString(strTableMode, "MONTH", TextCompare: false) != 0) ? myMonthDSGrid.Tables["RPPayrollAnnual"] : myMonthDSGrid.Tables["RPPayroll"]);
		if (decimal.Compare(num46, 0m) > 0 && Operators.CompareString(strComputeMode, "ANNUAL", TextCompare: false) == 0)
		{
			array[0] = intEmployeeCode;
			array[1] = dblRefCode;
			array[2] = num60;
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
			dataRow["period_month"] = num60;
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
			dataRow["mwe"] = "";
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
			array[2] = num60;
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
			dataRow["period_month"] = num60;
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
			dataRow["mwe"] = "";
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
		decimal[] array10 = new decimal[4] { num50, num51, num54, num58 };
		int num75 = 0;
		do
		{
			array[0] = intEmployeeCode;
			array[1] = dblRefCode;
			array[2] = num60;
			array[3] = array7[num75];
			array[4] = 0;
			array[5] = "";
			array[6] = 0;
			array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
			array[8] = array8[num75];
			array[9] = 0;
			array[10] = 0;
			DataRow dataRow = dataTable.Rows.Find(array);
			if (dataRow == null)
			{
				dataRow = dataTable.NewRow();
				dataRow["employee_code"] = intEmployeeCode;
				dataRow["ref_code"] = dblRefCode;
				dataRow["period_month"] = num60;
				dataRow["payroll_type"] = array7[num75];
				dataRow["salary_rate"] = 0;
				dataRow["salary_rate_type"] = "";
				dataRow["day_type_code"] = 0;
				dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
				dataRow["detail_code"] = array8[num75];
				dataRow["detail_name"] = array9[num75];
				dataRow["hour_absent"] = 0;
				dataRow["hour_attendance"] = 0;
				dataRow["remark"] = "";
				dataRow["amount"] = array10[num75];
				dataRow["mwe_amount"] = 0;
				dataRow["cola"] = 0;
				dataRow["mwe_cola"] = 0;
				dataRow["mwe"] = "";
				dataRow["trip_code"] = 0;
				dataRow["trip_name"] = "";
				dataRow["trip_type_code"] = 0;
				dataRow["trip_type_name"] = "";
				dataTable.Rows.Add(dataRow);
				num75 = checked(num75 + 1);
				continue;
			}
			modMessages.ItemInError();
			return;
		}
		while (num75 <= 3);
		if (flag5)
		{
			array[0] = intEmployeeCode;
			array[1] = dblRefCode;
			array[2] = num60;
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
				dataRow["period_month"] = num60;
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
				dataRow["amount"] = decimal.Add(decimal.Add(num50, num51), num54);
				dataRow["mwe_amount"] = 0;
				dataRow["cola"] = 0;
				dataRow["mwe_cola"] = 0;
				dataRow["mwe"] = "";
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
		int num2 = (Versioned.IsNumeric(nudOtherYear.Value) ? Convert.ToInt32(nudOtherYear.Value) : 0);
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
								dataRow["mwe"] = text2;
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
							dataRow["mwe"] = text2;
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
								dataRow["mwe"] = text2;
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
									dataRow["mwe"] = text2;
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
								dataRow["mwe"] = text2;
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
									dataRow["hour_tardiness"] = num6;
									dataRow["hour_undertime"] = num7;
									dataRow["remark"] = "";
									dataRow["amount"] = num2;
									dataRow["mwe_amount"] = num3;
									dataRow["cola"] = 0;
									dataRow["mwe_cola"] = 0;
									dataRow["mwe"] = text2;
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
							dataRow["mwe"] = text2;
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
				sqlCommand.CommandText = "SELECT ref_code, salary, salary_type, eemr, cola, mwe, benefit_code, Benefit.name, SUM(leave_hour) AS leave_hour FROM Payroll_Leave INNER JOIN Benefit ON Payroll_Leave.benefit_code = Benefit.code WHERE ref_code = " + Conversions.ToString(dblRefCode) + " AND leave_with_pay = 'Y' AND de_minimis = 'Y' AND benefit_code = " + Conversions.ToString(1) + " AND date_day BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "' GROUP BY ref_code, salary, salary_type, eemr, cola, mwe, benefit_code, Benefit.name";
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
						object value2 = sqlDataReader.GetValue(2);
						if (Operators.ConditionalCompareObjectEqual(value2, "M", TextCompare: false))
						{
							d2 = Conversions.ToDecimal(Strings.Format(decimal.Divide(decimal.Multiply(num8, 12m), num15), "#,###.##"));
						}
						else if (Operators.ConditionalCompareObjectEqual(value2, "D", TextCompare: false))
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
						array[3] = "PLD";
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
							dataRow["payroll_type"] = "PLD";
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
							dataRow["mwe"] = text2;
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
					dataRow["mwe"] = "";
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
						dataRow["mwe"] = "";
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
									dataRow["mwe"] = text;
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
							dataRow["mwe"] = "";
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
					array[5] = "TP";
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
						dataRow2["mwe"] = "";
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

	private void ExcelConvertPayroll()
	{
		int num = 0;
		decimal d = new decimal(modFunctions.GetCompanyHour());
		string[] array = new string[42]
		{
			"", "A", "B", "C", "D", "E", "F", "G", "H", "I",
			"J", "K", "L", "M", "N", "O", "P", "Q", "R", "S",
			"T", "U", "V", "W", "X", "Y", "Z", "AA", "AB", "AC",
			"AD", "AE", "AF", "AG", "AH", "AI", "AJ", "AK", "AL", "AM",
			"AN", "AO"
		};
		string[] array2 = new string[42]
		{
			"", "NO.", "NAME OF EMPLOYEE", "DEPARTMENT", "ALIAS", "HR OF WORK", "DAYS OF WORK", "RATE", "", "MWE",
			"TOTAL REGULAR WAGE", "ADJ. BASIC", "OVERTIME", "", "", "", "", "ADJ. OT", "TOTAL BASIC & OT AMOUNT", "COLA",
			"DAY OF LEAVE", "LEAVE", "DE MINIMIS BENEFIT", "OTHER BENEFIT", "OTHER FORM OF COMPENSATION", "SIL", "13TH MONTH PAY", "SEPARATION PAY", "RETIREMENT PAY", "TOTAL BENEFIT AMOUNT",
			"DEDUCTION", "", "", "", "", "", "", "TOTAL AMOUNT", "COMPANY LOAN", "BENEFIT UO",
			"ADJUSTMENT", "NET AMOUNT"
		};
		string[] array3 = new string[42]
		{
			"", "", "", "", "", "", "", "", "", "",
			"", "", "OT", "RD", "SPH", "LH", "ND", "", "", "",
			"", "", "", "", "", "", "", "", "", "",
			"INSURANCE", "PAGIBIG", "PHILHEALTH", "SSS", "TAX WITHHELD", "PAG-IBIG LOAN", "SSS LOAN", "", "", "",
			"", ""
		};
		double[] array4 = new double[42]
		{
			0.0, 4.0, 35.0, 21.0, 10.0, 8.0, 10.0, 10.0, 2.5, 5.0,
			10.0, 9.0, 9.0, 9.0, 9.0, 9.0, 9.0, 10.0, 10.0, 7.0,
			8.0, 10.0, 10.0, 10.0, 15.0, 10.0, 12.0, 12.0, 12.0, 12.0,
			9.0, 10.0, 9.0, 9.0, 9.0, 9.0, 9.0, 15.0, 15.0, 8.0,
			15.0, 15.0
		};
		_ = new string[40]
		{
			"", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT", "RIGHT", "RIGHT", "MIDDLE", "MIDDLE",
			"LEFT", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT",
			"LEFT", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "LEFT", "LEFT", "LEFT",
			"LEFT", "LEFT", "MIDDLE", "MIDDLE", "RIGHT", "RIGHT", "RIGHT", "RIGHT", "MIDDLE", "MIDDLE"
		};
		string[] array5 = new string[4] { "", "NO.", "NAME OF EMPLOYEE", "DEPARTMENT" };
		double[] array6 = new double[4] { 0.0, 4.0, 35.0, 25.0 };
		_ = new string[4] { "", "LEFT", "LEFT", "LEFT" };
		_ = new string[5] { "", "NO.", "DAILY RATE", "NO. WORK", "RATE" };
		int num2 = 0;
		string text = "";
		decimal num3 = 0m;
		string text2 = "";
		bool flag = false;
		string text3 = "";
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
		string text4 = "";
		object objectValue = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Excel.Application"));
		object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Workbooks", new object[0], null, null, null), null, "Add", new object[0], null, null, null));
		object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "Worksheets", new object[1] { 1 }, null, null, null));
		NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A1:B1" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A1" }, null, null, null), null, "Value", new object[1] { modFunctions.GetCompanyName() }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C1:AM1" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C1" }, null, null, null), null, "Value", new object[1] { "DATE : " + lblDateRangeData.Text.Trim() }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A3" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A2:AO2" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A3:AO3" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A4:AO4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A3:AO3" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A3:AO3" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A3:AO3" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A4:AO4" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A4:AO4" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A4:AO4" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
		num = 1;
		checked
		{
			object[] array8;
			bool[] array10;
			do
			{
				object instance = objectValue3;
				object[] array7 = new object[1] { num };
				array8 = array7;
				bool[] array9 = new bool[1] { true };
				array10 = array9;
				object instance2 = NewLateBinding.LateGet(instance, null, "Columns", array7, null, null, array9);
				if (array10[0])
				{
					num = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array8[0]), typeof(int));
				}
				NewLateBinding.LateSetComplex(instance2, null, "ColumnWidth", new object[1] { array4[num] }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "3" }, null, null, null), null, "Value", new object[1] { array2[num] }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "3" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "3" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "3" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "3" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
				num++;
			}
			while (num <= 41);
			num = 1;
			do
			{
				object instance3 = objectValue3;
				object[] array11 = new object[1] { num };
				array8 = array11;
				bool[] array12 = new bool[1] { true };
				array10 = array12;
				object instance4 = NewLateBinding.LateGet(instance3, null, "Columns", array11, null, null, array12);
				if (array10[0])
				{
					num = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array8[0]), typeof(int));
				}
				NewLateBinding.LateSetComplex(instance4, null, "ColumnWidth", new object[1] { array4[num] }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4" }, null, null, null), null, "Value", new object[1] { array3[num] }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
				num++;
			}
			while (num <= 41);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "G3:H3" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "L3:P3" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "AD3:AJ3" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			num = 1;
			do
			{
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "3:" + array[num] + "4" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				num++;
			}
			while (num <= 11);
			num = 17;
			do
			{
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "3:" + array[num] + "4" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				num++;
			}
			while (num <= 29);
			num = 37;
			do
			{
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "3:" + array[num] + "4" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				num++;
			}
			while (num <= 41);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Rows", new object[1] { 3 }, null, null, null), null, "RowHeight", new object[1] { 15 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "E:G" }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "J:AO" }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
			num = 5;
			ExcelGridDelete();
			ExcelFill();
			DataTable dataTable = myExcelDSGrid.Tables["Employee"];
			DataTable dataTable2 = myMonthDSGrid.Tables["RPPayroll"];
			DataRow[] array13 = dataTable.Select("", "department ASC, last_name ASC, first_name ASC, middle_name ASC, suffix ASC");
			foreach (DataRow dataRow in array13)
			{
				text = "";
				text4 = "N";
				num4 = 0m;
				num5 = 0m;
				num6 = 0m;
				num7 = 0m;
				num8 = 0m;
				num9 = 0m;
				num10 = 0m;
				num11 = 0m;
				num12 = 0m;
				num13 = 0m;
				num14 = 0m;
				num15 = 0m;
				num16 = 0m;
				num17 = 0m;
				num18 = 0m;
				num19 = 0m;
				num20 = 0m;
				num21 = 0m;
				num22 = 0m;
				num23 = 0m;
				num24 = 0m;
				num25 = 0m;
				num26 = 0m;
				num27 = 0m;
				num28 = 0m;
				num29 = 0m;
				num30 = 0m;
				num31 = 0m;
				num32 = 0m;
				num3 = 0m;
				text2 = "";
				text3 = "";
				flag = false;
				num2++;
				DataRow[] array14 = dataTable2.Select(Conversions.ToString(Operators.ConcatenateObject("employee_code = ", dataRow["code"])), "salary_rate ASC, salary_rate_type ASC");
				text4 = modFunctions.GetEmployeeStatusFreeze(Conversions.ToInteger(dataRow["code"]));
				DataRow[] array15 = array14;
				foreach (DataRow dataRow2 in array15)
				{
					if (!flag)
					{
						flag = true;
						num3 = Conversions.ToDecimal(dataRow2["salary_rate"]);
						text2 = Conversions.ToString(dataRow2["salary_rate_type"]);
						text3 = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow2["mwe"]))) ? Conversions.ToString(dataRow2["mwe"]) : "");
					}
					if (Conversions.ToBoolean(Operators.NotObject(Operators.AndObject(Operators.CompareObjectEqual(num3, dataRow2["salary_rate"], TextCompare: false), Operators.CompareObjectEqual(text2, dataRow2["salary_rate_type"], TextCompare: false)))))
					{
						if (!((decimal.Compare(num3, 0m) == 0) & (Operators.CompareString(text2, "", TextCompare: false) == 0)))
						{
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num2 }, null, null, OptimisticSet: false, RValueBase: true);
							text = Strings.Trim(Strings.Trim(Conversions.ToString(dataRow["last_name"])) + ", " + Strings.Trim(Conversions.ToString(dataRow["first_name"])) + " " + Strings.Trim(Conversions.ToString(dataRow["middle_name"])) + " " + Strings.Trim(Conversions.ToString(dataRow["suffix"])));
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { dataRow["department"] }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[4] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { dataRow["alias"] }, null, null, OptimisticSet: false, RValueBase: true);
							decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num5, num6), num8), num9), num10), num11), num12);
							decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num13, num15), num16), num17), num18), num19), num21), num22);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[5] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num4 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[6] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { decimal.Divide(num4, d) }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[7] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num3 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text2 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[9] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text3 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num5, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[11] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num6, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[12] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num8, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[13] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num9, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[14] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num10, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[15] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num11, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[16] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num12, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[17] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num7, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[18] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(J" + Conversions.ToString(num) + ":Q" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[19] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num13 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[20] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { decimal.Divide(num14, 8m) }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[21] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num15 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[22] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num16 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[23] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num17 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[24] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num18 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[25] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num19 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[26] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num20 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[27] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num21 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[28] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num22 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[29] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(U" + Conversions.ToString(num) + ":AB" + Conversions.ToString(num) + ",S" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[30] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num23 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[31] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num24 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[32] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num25 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[33] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num26 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[34] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num27 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[35] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num28 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[36] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num29 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[37] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(J" + Conversions.ToString(num) + ":Q" + Conversions.ToString(num) + ",S" + Conversions.ToString(num) + ",U" + Conversions.ToString(num) + ":AB" + Conversions.ToString(num) + ")-SUM(AD" + Conversions.ToString(num) + ":AJ" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[38] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num30 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[39] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num32 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[40] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num31 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[41] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(J" + Conversions.ToString(num) + ":Q" + Conversions.ToString(num) + ",S" + Conversions.ToString(num) + ",U" + Conversions.ToString(num) + ":AB" + Conversions.ToString(num) + ")-SUM(AD" + Conversions.ToString(num) + ":AJ" + Conversions.ToString(num) + ") -AL" + Conversions.ToString(num) + "+AM" + Conversions.ToString(num) + "+AN" + Conversions.ToString(num) }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
							int num33 = 1;
							do
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num33] + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
								num33++;
							}
							while (num33 <= 41);
							num++;
							text = "";
							num4 = 0m;
							num5 = 0m;
							num6 = 0m;
							num7 = 0m;
							num8 = 0m;
							num9 = 0m;
							num10 = 0m;
							num11 = 0m;
							num12 = 0m;
							num13 = 0m;
							num14 = 0m;
							num15 = 0m;
							num16 = 0m;
							num17 = 0m;
							num18 = 0m;
							num19 = 0m;
							num20 = 0m;
							num21 = 0m;
							num22 = 0m;
							num23 = 0m;
							num24 = 0m;
							num25 = 0m;
							num26 = 0m;
							num27 = 0m;
							num28 = 0m;
							num29 = 0m;
							num30 = 0m;
							num31 = 0m;
							num32 = 0m;
						}
						num3 = Conversions.ToDecimal(dataRow2["salary_rate"]);
						text2 = Conversions.ToString(dataRow2["salary_rate_type"]);
						text3 = Conversions.ToString(dataRow2["mwe"]);
					}
					object left = dataRow2["payroll_type"];
					if (Operators.ConditionalCompareObjectEqual(left, "PA", TextCompare: false))
					{
						object left2 = dataRow2["day_type_code"];
						if (Operators.ConditionalCompareObjectEqual(left2, 1, TextCompare: false))
						{
							num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow2["hour_attendance"]));
							num5 = new decimal(Convert.ToDouble(num5) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
						else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 2, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 34, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 41, TextCompare: false))))
						{
							num9 = new decimal(Convert.ToDouble(num9) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
						else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 3, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 5, TextCompare: false))))
						{
							num10 = new decimal(Convert.ToDouble(num10) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
						else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 4, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 6, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 7, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 8, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 33, TextCompare: false))))
						{
							num11 = new decimal(Convert.ToDouble(num11) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
						else if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 9, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 16, TextCompare: false))) || (Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 35, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 36, TextCompare: false))) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 42, TextCompare: false))))
						{
							num8 = new decimal(Convert.ToDouble(num8) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
						else if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 17, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 32, TextCompare: false))) || (Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 37, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 40, TextCompare: false))) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 43, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 44, TextCompare: false))))
						{
							num12 = new decimal(Convert.ToDouble(num12) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "PAE", TextCompare: false))
					{
						num13 = new decimal(Convert.ToDouble(num13) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["cola"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_cola"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "PAI", TextCompare: false))
					{
						num6 = new decimal(Convert.ToDouble(num6) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "PAO", TextCompare: false))
					{
						num7 = new decimal(Convert.ToDouble(num7) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "PL", TextCompare: false))
					{
						num14 = Conversions.ToDecimal(Operators.AddObject(num14, dataRow2["hour_attendance"]));
						num15 = new decimal(Convert.ToDouble(num15) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "D", TextCompare: false))
					{
						num16 = new decimal(Convert.ToDouble(num16) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "B", TextCompare: false))
					{
						num17 = new decimal(Convert.ToDouble(num17) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "F", TextCompare: false))
					{
						num18 = new decimal(Convert.ToDouble(num18) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "SEP", TextCompare: false))
					{
						if (Operators.ConditionalCompareObjectEqual(dataRow2["detail_code"], 3, TextCompare: false))
						{
							num22 = new decimal(Convert.ToDouble(num22) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
						else
						{
							num21 = new decimal(Convert.ToDouble(num21) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "I", TextCompare: false))
					{
						num23 = new decimal(Convert.ToDouble(num23) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "DEC", TextCompare: false))
					{
						if (Operators.ConditionalCompareObjectEqual(dataRow2["detail_code"], 1, TextCompare: false))
						{
							num24 = Conversions.ToDecimal(Operators.AddObject(num24, dataRow2["amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(dataRow2["detail_code"], 2, TextCompare: false))
						{
							num25 = Conversions.ToDecimal(Operators.AddObject(num25, dataRow2["amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(dataRow2["detail_code"], 3, TextCompare: false))
						{
							num26 = Conversions.ToDecimal(Operators.AddObject(num26, dataRow2["amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(dataRow2["detail_code"], 4, TextCompare: false))
						{
							num27 = Conversions.ToDecimal(Operators.AddObject(num27, dataRow2["amount"]));
						}
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "SIL", TextCompare: false))
					{
						num19 = new decimal(Convert.ToDouble(num19) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "13", TextCompare: false))
					{
						num20 = new decimal(Convert.ToDouble(num20) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "LP", TextCompare: false))
					{
						num28 = new decimal(Convert.ToDouble(num28) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "LS", TextCompare: false))
					{
						num29 = new decimal(Convert.ToDouble(num29) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "LC", TextCompare: false))
					{
						num30 = new decimal(Convert.ToDouble(num30) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "A", TextCompare: false))
					{
						num31 = new decimal(Convert.ToDouble(num31) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "BUO", TextCompare: false))
					{
						num32 = new decimal(Convert.ToDouble(num32) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "MLE", TextCompare: false))
					{
						num31 = new decimal(Convert.ToDouble(num31) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
				}
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num2 }, null, null, OptimisticSet: false, RValueBase: true);
				text = Strings.Trim(Strings.Trim(Conversions.ToString(dataRow["last_name"])) + ", " + Strings.Trim(Conversions.ToString(dataRow["first_name"])) + " " + Strings.Trim(Conversions.ToString(dataRow["middle_name"])) + " " + Strings.Trim(Conversions.ToString(dataRow["suffix"])));
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text }, null, null, OptimisticSet: false, RValueBase: true);
				if (Operators.CompareString(text4, "Y", TextCompare: false) == 0)
				{
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 3 }, null, null, OptimisticSet: false, RValueBase: true);
				}
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { dataRow["department"] }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[4] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { dataRow["alias"] }, null, null, OptimisticSet: false, RValueBase: true);
				decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num5, num6), num8), num9), num10), num11), num12);
				decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num13, num15), num16), num17), num18), num19), num21), num22);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[5] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num4 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[6] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { decimal.Divide(num4, d) }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[7] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num3 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text2 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[9] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text3 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num5, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[11] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num6, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[12] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num8, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[13] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num9, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[14] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num10, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[15] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num11, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[16] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num12, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[17] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num7, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[18] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(J" + Conversions.ToString(num) + ":Q" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[19] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num13 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[20] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num14 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[21] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num15 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[22] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num16 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[23] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num17 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[24] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num18 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[25] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num19 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[26] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num20 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[27] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num21 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[28] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num22 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[29] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(U" + Conversions.ToString(num) + ":AB" + Conversions.ToString(num) + ",S" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[30] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num23 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[31] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num24 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[32] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num25 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[33] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num26 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[34] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num27 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[35] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num28 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[36] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num29 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[37] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(J" + Conversions.ToString(num) + ":Q" + Conversions.ToString(num) + ",S" + Conversions.ToString(num) + ",U" + Conversions.ToString(num) + ":AB" + Conversions.ToString(num) + ")-SUM(AD" + Conversions.ToString(num) + ":AJ" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[38] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num30 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[39] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num32 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[40] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num31 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[41] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(J" + Conversions.ToString(num) + ":Q" + Conversions.ToString(num) + ",S" + Conversions.ToString(num) + ",U" + Conversions.ToString(num) + ":AB" + Conversions.ToString(num) + ")-SUM(AD" + Conversions.ToString(num) + ":AJ" + Conversions.ToString(num) + ") -AL" + Conversions.ToString(num) + "+AM" + Conversions.ToString(num) + "+AN" + Conversions.ToString(num) }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				int num34 = 1;
				do
				{
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num34] + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					num34++;
				}
				while (num34 <= 41);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":AO" + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				num++;
			}
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "J" + Conversions.ToString(num) + ":AO" + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlDouble }, null, null, OptimisticSet: false, RValueBase: true);
			num++;
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { "TOTAL" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":H" + Conversions.ToString(num) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":AO" + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 11 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":AO" + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			int num35 = 10;
			do
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num35] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(" + array[num35] + "5:" + array[num35] + Conversions.ToString(num - 1) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
				num35++;
			}
			while (num35 <= 41);
			ccTextBox ccTextBox2;
			if (optExcludeAdjustment.Checked)
			{
				object instance5 = objectValue2;
				object[] array16 = new object[1] { (ccTextBox2 = txtFilePath).Text };
				array8 = array16;
				bool[] array17 = new bool[1] { true };
				array10 = array17;
				NewLateBinding.LateCall(instance5, null, "SaveAs", array16, null, null, array17, IgnoreReturn: true);
				if (array10[0])
				{
					ccTextBox2.Text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array8[0]), typeof(string));
				}
				objectValue3 = null;
				objectValue2 = null;
				NewLateBinding.LateCall(objectValue, null, "Quit", new object[0], null, null, null, IgnoreReturn: true);
				objectValue = null;
				GC.Collect();
				return;
			}
			int num36 = 0;
			int num37 = 0;
			object objectValue4;
			if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "Worksheets", new object[0], null, null, null), null, "Count", new object[0], null, null, null), 1, TextCompare: false))
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "Worksheets", new object[0], null, null, null), null, "Add", new object[0], null, null, null), null, "Name", new object[1] { "Sheet2" }, null, null, OptimisticSet: false, RValueBase: true);
				objectValue4 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "Worksheets", new object[1] { 1 }, null, null, null));
			}
			else
			{
				objectValue4 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "Worksheets", new object[1] { 2 }, null, null, null));
			}
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A1:B1" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A1" }, null, null, null), null, "Value", new object[1] { "DATE : " + lblDateRangeData.Text.Trim() }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 10 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A2:B2" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A2" }, null, null, null), null, "Value", new object[1] { modFunctions.GetCompanyName() }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A2" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A2" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A2" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
			SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.Connection = sqlConnection;
			sqlConnection.Open();
			num = 1;
			do
			{
				object instance6 = objectValue4;
				object[] array18 = new object[1] { num };
				array8 = array18;
				bool[] array19 = new bool[1] { true };
				array10 = array19;
				object instance7 = NewLateBinding.LateGet(instance6, null, "Columns", array18, null, null, array19);
				if (array10[0])
				{
					num = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array8[0]), typeof(int));
				}
				NewLateBinding.LateSetComplex(instance7, null, "ColumnWidth", new object[1] { array6[num] }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num] + "5" }, null, null, null), null, "Value", new object[1] { array5[num] }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num] + "5" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num] + "5" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num] + "5" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num] + "5" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
				num++;
			}
			while (num <= 3);
			sqlCommand.CommandText = "SELECT code, RTRIM(name) AS name FROM Adjustment WHERE type = 'O' OR type = 'C'";
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				do
				{
					num36++;
					num37 = num36 + 3;
					object instance8 = objectValue4;
					object[] array20 = new object[1] { num37 };
					array8 = array20;
					bool[] array21 = new bool[1] { true };
					array10 = array21;
					object instance9 = NewLateBinding.LateGet(instance8, null, "Columns", array20, null, null, array21);
					if (array10[0])
					{
						num37 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array8[0]), typeof(int));
					}
					NewLateBinding.LateSetComplex(instance9, null, "ColumnWidth", new object[1] { 14 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num37] + "4" }, null, null, null), null, "Value", new object[1] { NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(0) }, null, null, null) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num37] + "4" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num37] + "4" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num37] + "4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num37] + "4" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num37] + "5" }, null, null, null), null, "Value", new object[1] { NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(1) }, null, null, null) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num37] + "5" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num37] + "5" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num37] + "5" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num37] + "5" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
					if (Operators.ConditionalCompareObjectEqual(sqlDataReader.GetValue(0), 8, TextCompare: false))
					{
						num36++;
						num37 = num36 + 3;
						object instance10 = objectValue4;
						object[] array22 = new object[1] { num37 };
						array8 = array22;
						bool[] array23 = new bool[1] { true };
						array10 = array23;
						object instance11 = NewLateBinding.LateGet(instance10, null, "Columns", array22, null, null, array23);
						if (array10[0])
						{
							num37 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array8[0]), typeof(int));
						}
						NewLateBinding.LateSetComplex(instance11, null, "ColumnWidth", new object[1] { 14 }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num37] + "4" }, null, null, null), null, "Value", new object[1] { 9 }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num37] + "4" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num37] + "4" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num37] + "4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num37] + "4" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num37] + "5" }, null, null, null), null, "Value", new object[1] { "RETURN CONTRIBUTION" }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num37] + "5" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num37] + "5" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num37] + "5" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num37] + "5" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
					}
				}
				while (sqlDataReader.Read());
			}
			else
			{
				num36 = 0;
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A5" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A3:" + array[num37] + "3" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A4:" + array[num37] + "4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A5:" + array[num37] + "5" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A4:" + array[num37] + "4" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A4:" + array[num37] + "4" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A4:" + array[num37] + "4" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A5:" + array[num37] + "5" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A5:" + array[num37] + "5" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A5:" + array[num37] + "5" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			SqlConnection sqlConnection2 = new SqlConnection(modVariable.strConnection);
			SqlCommand sqlCommand2 = new SqlCommand();
			int num38 = 0;
			bool flag2 = false;
			DataTable dataTable3 = myExcelDSGrid.Tables["Employee"];
			sqlCommand2.Connection = sqlConnection2;
			sqlConnection2.Open();
			num = 6;
			num2 = 1;
			DataRow[] array24 = dataTable3.Select("", "department ASC, last_name ASC, first_name ASC, middle_name ASC, suffix ASC");
			foreach (DataRow dataRow in array24)
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[1] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num2 }, null, null, OptimisticSet: false, RValueBase: true);
				text = Strings.Trim(Strings.Trim(Conversions.ToString(dataRow["last_name"])) + ", " + Strings.Trim(Conversions.ToString(dataRow["first_name"])) + " " + Strings.Trim(Conversions.ToString(dataRow["middle_name"])) + " " + Strings.Trim(Conversions.ToString(dataRow["suffix"])));
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[3] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { dataRow["department"] }, null, null, OptimisticSet: false, RValueBase: true);
				sqlCommand2.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT Payroll_Adjustment.adjustment_code, SUM(AMOUNT) AS amount FROM Payroll INNER JOIN Payroll_Adjustment INNER JOIN Adjustment ON Payroll_Adjustment.adjustment_code = Adjustment.code ON Payroll.ref_code = Payroll_Adjustment.ref_code WHERE employee_code = ", dataRow["code"]), " AND (Adjustment.type = 'O' OR Adjustment.type = 'C') AND Payroll_Adjustment.date_day BETWEEN '"), Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy")), "' AND '"), Strings.Format(datGlobeEndSelection, "MM/dd/yyyy")), "' GROUP BY Payroll_Adjustment.adjustment_code "));
				SqlDataReader sqlDataReader2 = sqlCommand2.ExecuteReader();
				if (sqlDataReader2.Read())
				{
					do
					{
						num38 = 4;
						flag2 = false;
						do
						{
							if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num38] + Conversions.ToString(4) }, null, null, null), null, "Value", new object[0], null, null, null), sqlDataReader2.GetValue(0), TextCompare: false))
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num38] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader2.GetValue(1) }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num38] + Conversions.ToString(num) }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
								flag2 = true;
							}
							num38++;
						}
						while (!flag2);
						if (Operators.ConditionalCompareObjectEqual(sqlDataReader2.GetValue(0), 8, TextCompare: false))
						{
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num38] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Operators.NegateObject(sqlDataReader2.GetValue(1)) }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num38] + Conversions.ToString(num) }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
							num38++;
						}
					}
					while (sqlDataReader2.Read());
				}
				sqlDataReader2.Close();
				num2++;
				num++;
			}
			sqlConnection2.Close();
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "D" + Conversions.ToString(num) + ":" + array[num37] + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlDouble }, null, null, OptimisticSet: false, RValueBase: true);
			num++;
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A" + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { "TOTAL" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":" + array[num37] + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 11 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":" + array[num37] + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			int num39 = num37;
			for (int l = 4; l <= num39; l++)
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[l] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(" + array[l] + "6:" + array[l] + Conversions.ToString(num - 2) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
			}
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue4, null, "Rows", new object[1] { 4 }, null, null, null), null, "Delete", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateCall(objectValue2, null, "SaveAs", array8 = new object[1] { (ccTextBox2 = txtFilePath).Text }, null, null, array10 = new bool[1] { true }, IgnoreReturn: true);
			if (array10[0])
			{
				ccTextBox2.Text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array8[0]), typeof(string));
			}
			objectValue3 = null;
			if (optIncludeAdjustment.Checked)
			{
				objectValue4 = null;
			}
			objectValue2 = null;
			NewLateBinding.LateCall(objectValue, null, "Quit", new object[0], null, null, null, IgnoreReturn: true);
			objectValue = null;
			GC.Collect();
		}
	}

	private void ExcelConvertPayrollTrip()
	{
		int num = 0;
		new decimal(modFunctions.GetCompanyHour());
		string[] array = new string[48]
		{
			"", "A", "B", "C", "D", "E", "F", "G", "H", "I",
			"J", "K", "L", "M", "N", "O", "P", "Q", "R", "S",
			"T", "U", "V", "W", "X", "Y", "Z", "AA", "AB", "AC",
			"AD", "AE", "AF", "AG", "AH", "AI", "AJ", "AK", "AL", "AM",
			"AN", "AO", "AP", "AQ", "AR", "AS", "AT", "AU"
		};
		string[] array2 = new string[48]
		{
			"", "NO.", "NAME OF EMPLOYEE", "DEPARTMENT", "ALIAS", "DAY OF WORK", "DAYS OF WORK", "RATE", "", "MWE",
			"TOTAL REGULAR WAGE", "ADJ. BASIC", "BASIC", "", "", "OTHER", "", "", "OVERTIME", "",
			"", "", "", "ADJ. OT", "TOTAL BASIC & OT AMOUNT", "COLA", "DAY OF LEAVE", "LEAVE", "DE MINIMIS BENEFIT", "OTHER BENEFIT",
			"OTHER FORM OF COMPENSATION", "SIL", "13TH MONTH PAY", "SEPARATION PAY", "RETIREMENT PAY", "TOTAL BENEFIT AMOUNT", "DEDUCTION", "", "", "",
			"", "", "", "TOTAL AMOUNT", "COMPANY LOAN", "BENEFIT UO", "ADJUSTMENT", "NET AMOUNT"
		};
		string[] array3 = new string[48]
		{
			"", "", "", "", "", "", "", "", "", "",
			"", "", "DRIVER", "HELPER", "DAILY", "DRIVER", "HELPER", "DAILY", "OT", "RD",
			"SPH", "LH", "ND", "", "", "", "", "", "", "",
			"", "", "", "", "", "", "INSURANCE", "PAGIBIG", "PHILHEALTH", "SSS",
			"TAX WITHHELD", "PAG-IBIG LOAN", "SSS LOAN", "", "", "", "", ""
		};
		double[] array4 = new double[48]
		{
			0.0, 4.0, 35.0, 21.0, 10.0, 8.0, 10.0, 10.0, 2.5, 5.0,
			10.0, 11.0, 11.0, 11.0, 11.0, 11.0, 11.0, 9.0, 9.0, 9.0,
			9.0, 9.0, 9.0, 10.0, 10.0, 7.0, 8.0, 10.0, 10.0, 10.0,
			15.0, 10.0, 12.0, 12.0, 12.0, 12.0, 9.0, 10.0, 9.0, 9.0,
			9.0, 9.0, 9.0, 15.0, 15.0, 8.0, 15.0, 15.0
		};
		_ = new string[46]
		{
			"", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT", "RIGHT", "RIGHT", "MIDDLE", "MIDDLE",
			"LEFT", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE",
			"MIDDLE", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT", "MIDDLE", "MIDDLE", "MIDDLE",
			"MIDDLE", "MIDDLE", "MIDDLE", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT", "MIDDLE", "MIDDLE",
			"RIGHT", "RIGHT", "RIGHT", "RIGHT", "MIDDLE", "MIDDLE"
		};
		string[] array5 = new string[4] { "", "NO.", "NAME OF EMPLOYEE", "DEPARTMENT" };
		double[] array6 = new double[4] { 0.0, 4.0, 35.0, 25.0 };
		_ = new string[4] { "", "LEFT", "LEFT", "LEFT" };
		_ = new string[5] { "", "NO.", "DAILY RATE", "NO. WORK", "RATE" };
		int num2 = 0;
		string text = "";
		decimal num3 = 0m;
		string text2 = "";
		bool flag = false;
		string text3 = "";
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
		string text4 = "";
		object objectValue = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Excel.Application"));
		object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Workbooks", new object[0], null, null, null), null, "Add", new object[0], null, null, null));
		object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "Worksheets", new object[1] { 1 }, null, null, null));
		NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A1:B1" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A1" }, null, null, null), null, "Value", new object[1] { modFunctions.GetCompanyName() }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C1:AM1" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C1" }, null, null, null), null, "Value", new object[1] { "DATE : " + lblDateRangeData.Text.Trim() }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A3" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A2:AU2" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A3:AU3" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A4:AU4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A3:AU3" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A3:AU3" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A3:AU3" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A4:AU4" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A4:AU4" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A4:AU4" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
		num = 1;
		checked
		{
			object[] array8;
			bool[] array10;
			do
			{
				object instance = objectValue3;
				object[] array7 = new object[1] { num };
				array8 = array7;
				bool[] array9 = new bool[1] { true };
				array10 = array9;
				object instance2 = NewLateBinding.LateGet(instance, null, "Columns", array7, null, null, array9);
				if (array10[0])
				{
					num = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array8[0]), typeof(int));
				}
				NewLateBinding.LateSetComplex(instance2, null, "ColumnWidth", new object[1] { array4[num] }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "3" }, null, null, null), null, "Value", new object[1] { array2[num] }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "3" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "3" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "3" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "3" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
				num++;
			}
			while (num <= 47);
			num = 1;
			do
			{
				object instance3 = objectValue3;
				object[] array11 = new object[1] { num };
				array8 = array11;
				bool[] array12 = new bool[1] { true };
				array10 = array12;
				object instance4 = NewLateBinding.LateGet(instance3, null, "Columns", array11, null, null, array12);
				if (array10[0])
				{
					num = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array8[0]), typeof(int));
				}
				NewLateBinding.LateSetComplex(instance4, null, "ColumnWidth", new object[1] { array4[num] }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4" }, null, null, null), null, "Value", new object[1] { array3[num] }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
				num++;
			}
			while (num <= 47);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "G3:H3" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "L3:N3" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "O3:Q3" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "R3:V3" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "AJ3:AP3" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			num = 1;
			do
			{
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "3:" + array[num] + "4" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				num++;
			}
			while (num <= 11);
			num = 23;
			do
			{
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "3:" + array[num] + "4" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				num++;
			}
			while (num <= 35);
			num = 43;
			do
			{
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "3:" + array[num] + "4" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				num++;
			}
			while (num <= 47);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Rows", new object[1] { 3 }, null, null, null), null, "RowHeight", new object[1] { 15 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "E:G" }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "J:AU" }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
			num = 5;
			ExcelGridDelete();
			ExcelFill();
			DataTable dataTable = myExcelDSGrid.Tables["Employee"];
			DataTable dataTable2 = myMonthDSGrid.Tables["RPPayroll"];
			DataRow[] array13 = dataTable.Select("", "department ASC, last_name ASC, first_name ASC, middle_name ASC, suffix ASC");
			foreach (DataRow dataRow in array13)
			{
				text = "";
				text4 = "N";
				num4 = 0m;
				num5 = 0m;
				num6 = 0m;
				num7 = 0m;
				num10 = 0m;
				num8 = 0m;
				num9 = 0m;
				num13 = 0m;
				num11 = 0m;
				num12 = 0m;
				num14 = 0m;
				num15 = 0m;
				num16 = 0m;
				num17 = 0m;
				num18 = 0m;
				num19 = 0m;
				num20 = 0m;
				num21 = 0m;
				num22 = 0m;
				num23 = 0m;
				num24 = 0m;
				num25 = 0m;
				num26 = 0m;
				num27 = 0m;
				num28 = 0m;
				num29 = 0m;
				num30 = 0m;
				num31 = 0m;
				num32 = 0m;
				num33 = 0m;
				num34 = 0m;
				num35 = 0m;
				num36 = 0m;
				num37 = 0m;
				num38 = 0m;
				num3 = 0m;
				text2 = "";
				text3 = "";
				flag = false;
				num2++;
				DataRow[] array14 = dataTable2.Select(Conversions.ToString(Operators.ConcatenateObject("employee_code = ", dataRow["code"])), "salary_rate ASC, salary_rate_type ASC");
				text4 = modFunctions.GetEmployeeStatusFreeze(Conversions.ToInteger(dataRow["code"]));
				DataRow[] array15 = array14;
				foreach (DataRow dataRow2 in array15)
				{
					if (!flag)
					{
						flag = true;
						num3 = Conversions.ToDecimal(dataRow2["salary_rate"]);
						text2 = Conversions.ToString(dataRow2["salary_rate_type"]);
						text3 = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow2["mwe"]))) ? Conversions.ToString(dataRow2["mwe"]) : "");
					}
					if (Conversions.ToBoolean(Operators.NotObject(Operators.AndObject(Operators.CompareObjectEqual(num3, dataRow2["salary_rate"], TextCompare: false), Operators.CompareObjectEqual(text2, dataRow2["salary_rate_type"], TextCompare: false)))))
					{
						if (!((decimal.Compare(num3, 0m) == 0) & (Operators.CompareString(text2, "", TextCompare: false) == 0)))
						{
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num2 }, null, null, OptimisticSet: false, RValueBase: true);
							text = Strings.Trim(Strings.Trim(Conversions.ToString(dataRow["last_name"])) + ", " + Strings.Trim(Conversions.ToString(dataRow["first_name"])) + " " + Strings.Trim(Conversions.ToString(dataRow["middle_name"])) + " " + Strings.Trim(Conversions.ToString(dataRow["suffix"])));
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { dataRow["department"] }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[4] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { dataRow["alias"] }, null, null, OptimisticSet: false, RValueBase: true);
							decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num5, num6), num14), num15), num16), num17), num18);
							decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num19, num21), num22), num23), num24), num25), num27), num28);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[5] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num4 }, null, null, OptimisticSet: false, RValueBase: true);
							if (Operators.CompareString(text2, "TP", TextCompare: false) != 0)
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[6] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(decimal.Divide(num4, 8m), "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
							}
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[7] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num3 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text2 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[9] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text3 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num5, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[11] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num6, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[12] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num8, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[13] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num9, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[14] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num10, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[15] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num11, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[16] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num12, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[17] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num13, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[18] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num14, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[19] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num15, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[20] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num16, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[21] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num17, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[22] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num18, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[23] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num7, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[24] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(J" + Conversions.ToString(num) + ":W" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[25] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num19 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[26] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(decimal.Divide(num20, 8m), "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[27] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num21 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[28] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num22 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[29] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num23 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[30] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num24 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[31] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num25 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[32] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num26 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[33] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num27 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[34] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num28 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[35] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(AA" + Conversions.ToString(num) + ":AH" + Conversions.ToString(num) + ",Y" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[36] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num29 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[37] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num30 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[38] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num31 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[39] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num32 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[40] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num33 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[41] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num34 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[42] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num35 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[43] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(J" + Conversions.ToString(num) + ":W" + Conversions.ToString(num) + ",Y" + Conversions.ToString(num) + ",AA" + Conversions.ToString(num) + ":AH" + Conversions.ToString(num) + ")-SUM(AJ" + Conversions.ToString(num) + ":AP" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[44] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num36 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[45] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num38 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[46] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num37 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[47] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(J" + Conversions.ToString(num) + ":W" + Conversions.ToString(num) + ",Y" + Conversions.ToString(num) + ",AA" + Conversions.ToString(num) + ":AH" + Conversions.ToString(num) + ")-SUM(AJ" + Conversions.ToString(num) + ":AP" + Conversions.ToString(num) + ") -AR" + Conversions.ToString(num) + "+AS" + Conversions.ToString(num) + "+AT" + Conversions.ToString(num) }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
							int num39 = 1;
							do
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num39] + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
								num39++;
							}
							while (num39 <= 47);
							num++;
							text = "";
							num4 = 0m;
							num5 = 0m;
							num6 = 0m;
							num7 = 0m;
							num10 = 0m;
							num8 = 0m;
							num9 = 0m;
							num13 = 0m;
							num11 = 0m;
							num12 = 0m;
							num14 = 0m;
							num15 = 0m;
							num16 = 0m;
							num17 = 0m;
							num18 = 0m;
							num19 = 0m;
							num20 = 0m;
							num21 = 0m;
							num22 = 0m;
							num23 = 0m;
							num24 = 0m;
							num25 = 0m;
							num26 = 0m;
							num27 = 0m;
							num28 = 0m;
							num29 = 0m;
							num30 = 0m;
							num31 = 0m;
							num32 = 0m;
							num33 = 0m;
							num34 = 0m;
							num35 = 0m;
							num36 = 0m;
							num37 = 0m;
							num38 = 0m;
						}
						num3 = Conversions.ToDecimal(dataRow2["salary_rate"]);
						text2 = Conversions.ToString(dataRow2["salary_rate_type"]);
						text3 = Conversions.ToString(dataRow2["mwe"]);
					}
					object left = dataRow2["payroll_type"];
					if (Operators.ConditionalCompareObjectEqual(left, "PA", TextCompare: false))
					{
						object left2 = dataRow2["day_type_code"];
						if (Operators.ConditionalCompareObjectEqual(left2, 1, TextCompare: false))
						{
							num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow2["hour_attendance"]));
							num5 = new decimal(Convert.ToDouble(num5) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
						else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 2, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 34, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 41, TextCompare: false))))
						{
							num15 = new decimal(Convert.ToDouble(num15) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
						else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 3, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 5, TextCompare: false))))
						{
							num16 = new decimal(Convert.ToDouble(num16) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
						else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 4, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 6, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 7, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 8, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 33, TextCompare: false))))
						{
							num17 = new decimal(Convert.ToDouble(num17) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
						else if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 9, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 16, TextCompare: false))) || (Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 35, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 36, TextCompare: false))) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 42, TextCompare: false))))
						{
							num14 = new decimal(Convert.ToDouble(num14) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
						else if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 17, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 32, TextCompare: false))) || (Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 37, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 40, TextCompare: false))) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 43, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 44, TextCompare: false))))
						{
							num18 = new decimal(Convert.ToDouble(num18) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "PAE", TextCompare: false))
					{
						num19 = new decimal(Convert.ToDouble(num19) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["cola"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_cola"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "PAI", TextCompare: false))
					{
						num6 = new decimal(Convert.ToDouble(num6) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "PAO", TextCompare: false))
					{
						num7 = new decimal(Convert.ToDouble(num7) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "PL", TextCompare: false))
					{
						num20 = Conversions.ToDecimal(Operators.AddObject(num20, dataRow2["hour_attendance"]));
						num21 = new decimal(Convert.ToDouble(num21) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "D", TextCompare: false))
					{
						num22 = new decimal(Convert.ToDouble(num22) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "TP", TextCompare: false))
					{
						object left3 = dataRow2["trip_type_code"];
						if (Operators.ConditionalCompareObjectEqual(left3, 1, TextCompare: false))
						{
							num10 = new decimal(Convert.ToDouble(num10) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
						else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 2, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 4, TextCompare: false))))
						{
							num8 = new decimal(Convert.ToDouble(num8) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
						else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 3, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 5, TextCompare: false))))
						{
							num9 = new decimal(Convert.ToDouble(num9) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "TPN", TextCompare: false))
					{
						object left4 = dataRow2["trip_type_code"];
						if (Operators.ConditionalCompareObjectEqual(left4, 1, TextCompare: false))
						{
							num13 = new decimal(Convert.ToDouble(num13) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
						else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left4, 2, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left4, 4, TextCompare: false))))
						{
							num11 = new decimal(Convert.ToDouble(num11) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
						else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left4, 3, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left4, 5, TextCompare: false))))
						{
							num12 = new decimal(Convert.ToDouble(num12) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "B", TextCompare: false))
					{
						num23 = new decimal(Convert.ToDouble(num23) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "F", TextCompare: false))
					{
						num24 = new decimal(Convert.ToDouble(num24) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "SEP", TextCompare: false))
					{
						if (Operators.ConditionalCompareObjectEqual(dataRow2["detail_code"], 3, TextCompare: false))
						{
							num28 = new decimal(Convert.ToDouble(num28) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
						else
						{
							num27 = new decimal(Convert.ToDouble(num27) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "I", TextCompare: false))
					{
						num29 = new decimal(Convert.ToDouble(num29) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "DEC", TextCompare: false))
					{
						if (Operators.ConditionalCompareObjectEqual(dataRow2["detail_code"], 1, TextCompare: false))
						{
							num30 = Conversions.ToDecimal(Operators.AddObject(num30, dataRow2["amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(dataRow2["detail_code"], 2, TextCompare: false))
						{
							num31 = Conversions.ToDecimal(Operators.AddObject(num31, dataRow2["amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(dataRow2["detail_code"], 3, TextCompare: false))
						{
							num32 = Conversions.ToDecimal(Operators.AddObject(num32, dataRow2["amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(dataRow2["detail_code"], 4, TextCompare: false))
						{
							num33 = Conversions.ToDecimal(Operators.AddObject(num33, dataRow2["amount"]));
						}
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "SIL", TextCompare: false))
					{
						num25 = new decimal(Convert.ToDouble(num25) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "13", TextCompare: false))
					{
						num26 = new decimal(Convert.ToDouble(num26) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "LP", TextCompare: false))
					{
						num34 = new decimal(Convert.ToDouble(num34) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "LS", TextCompare: false))
					{
						num35 = new decimal(Convert.ToDouble(num35) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "LC", TextCompare: false))
					{
						num36 = new decimal(Convert.ToDouble(num36) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "A", TextCompare: false))
					{
						num37 = new decimal(Convert.ToDouble(num37) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "BUO", TextCompare: false))
					{
						num38 = new decimal(Convert.ToDouble(num38) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "MLE", TextCompare: false))
					{
						num37 = new decimal(Convert.ToDouble(num37) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
				}
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num2 }, null, null, OptimisticSet: false, RValueBase: true);
				text = Strings.Trim(Strings.Trim(Conversions.ToString(dataRow["last_name"])) + ", " + Strings.Trim(Conversions.ToString(dataRow["first_name"])) + " " + Strings.Trim(Conversions.ToString(dataRow["middle_name"])) + " " + Strings.Trim(Conversions.ToString(dataRow["suffix"])));
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text }, null, null, OptimisticSet: false, RValueBase: true);
				if (Operators.CompareString(text4, "Y", TextCompare: false) == 0)
				{
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 3 }, null, null, OptimisticSet: false, RValueBase: true);
				}
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { dataRow["department"] }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[4] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { dataRow["alias"] }, null, null, OptimisticSet: false, RValueBase: true);
				decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num5, num6), num14), num15), num16), num17), num18);
				decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num19, num21), num22), num23), num24), num25), num27), num28);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[5] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num4 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[6] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(decimal.Divide(num4, 8m), "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[7] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num3 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text2 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[9] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text3 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num5, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[11] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num6, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[12] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num8, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[13] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num9, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[14] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num10, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[15] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num11, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[16] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num12, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[17] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num13, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[18] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num14, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[19] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num15, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[20] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num16, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[21] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num17, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[22] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num18, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[23] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num7, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[24] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(J" + Conversions.ToString(num) + ":W" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[25] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num19 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[26] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(decimal.Divide(num20, 8m), "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[27] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num21 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[28] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num22 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[29] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num23 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[30] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num24 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[31] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num25 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[32] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num26 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[33] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num27 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[34] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num28 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[35] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(AA" + Conversions.ToString(num) + ":AH" + Conversions.ToString(num) + ",Y" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[36] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num29 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[37] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num30 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[38] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num31 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[39] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num32 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[40] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num33 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[41] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num34 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[42] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num35 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[43] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(J" + Conversions.ToString(num) + ":W" + Conversions.ToString(num) + ",Y" + Conversions.ToString(num) + ",AA" + Conversions.ToString(num) + ":AH" + Conversions.ToString(num) + ")-SUM(AJ" + Conversions.ToString(num) + ":AP" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[44] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num36 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[45] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num38 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[46] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num37 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[47] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(J" + Conversions.ToString(num) + ":W" + Conversions.ToString(num) + ",Y" + Conversions.ToString(num) + ",AA" + Conversions.ToString(num) + ":AH" + Conversions.ToString(num) + ")-SUM(AJ" + Conversions.ToString(num) + ":AP" + Conversions.ToString(num) + ") -AR" + Conversions.ToString(num) + "+AS" + Conversions.ToString(num) + "+AT" + Conversions.ToString(num) }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				int num40 = 1;
				do
				{
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num40] + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					num40++;
				}
				while (num40 <= 47);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":AU" + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				num++;
			}
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "J" + Conversions.ToString(num) + ":AU" + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlDouble }, null, null, OptimisticSet: false, RValueBase: true);
			num++;
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { "TOTAL" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":H" + Conversions.ToString(num) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":AU" + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 11 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":AU" + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			int num41 = 10;
			do
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num41] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(" + array[num41] + "5:" + array[num41] + Conversions.ToString(num - 1) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
				num41++;
			}
			while (num41 <= 47);
			if (Operators.CompareString(strTripFeatureON, "N", TextCompare: false) == 0)
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Columns", new object[1] { "L:Q" }, null, null, null), null, "EntireColumn", new object[0], null, null, null), null, "Hidden", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			}
			ccTextBox ccTextBox2;
			if (optExcludeAdjustment.Checked)
			{
				object instance5 = objectValue2;
				object[] array16 = new object[1] { (ccTextBox2 = txtFilePath).Text };
				array8 = array16;
				bool[] array17 = new bool[1] { true };
				array10 = array17;
				NewLateBinding.LateCall(instance5, null, "SaveAs", array16, null, null, array17, IgnoreReturn: true);
				if (array10[0])
				{
					ccTextBox2.Text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array8[0]), typeof(string));
				}
				objectValue3 = null;
				objectValue2 = null;
				NewLateBinding.LateCall(objectValue, null, "Quit", new object[0], null, null, null, IgnoreReturn: true);
				objectValue = null;
				GC.Collect();
				return;
			}
			int num42 = 0;
			int num43 = 0;
			object objectValue4;
			if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "Worksheets", new object[0], null, null, null), null, "Count", new object[0], null, null, null), 1, TextCompare: false))
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "Worksheets", new object[0], null, null, null), null, "Add", new object[0], null, null, null), null, "Name", new object[1] { "Sheet2" }, null, null, OptimisticSet: false, RValueBase: true);
				objectValue4 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "Worksheets", new object[1] { 1 }, null, null, null));
			}
			else
			{
				objectValue4 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "Worksheets", new object[1] { 2 }, null, null, null));
			}
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A1:B1" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A1" }, null, null, null), null, "Value", new object[1] { "DATE : " + lblDateRangeData.Text.Trim() }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 10 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A2:B2" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A2" }, null, null, null), null, "Value", new object[1] { modFunctions.GetCompanyName() }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A2" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A2" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A2" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
			SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.Connection = sqlConnection;
			sqlConnection.Open();
			num = 1;
			do
			{
				object instance6 = objectValue4;
				object[] array18 = new object[1] { num };
				array8 = array18;
				bool[] array19 = new bool[1] { true };
				array10 = array19;
				object instance7 = NewLateBinding.LateGet(instance6, null, "Columns", array18, null, null, array19);
				if (array10[0])
				{
					num = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array8[0]), typeof(int));
				}
				NewLateBinding.LateSetComplex(instance7, null, "ColumnWidth", new object[1] { array6[num] }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num] + "5" }, null, null, null), null, "Value", new object[1] { array5[num] }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num] + "5" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num] + "5" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num] + "5" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num] + "5" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
				num++;
			}
			while (num <= 3);
			sqlCommand.CommandText = "SELECT code, RTRIM(name) AS name FROM Adjustment WHERE type = 'O' OR type = 'C'";
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				do
				{
					num42++;
					num43 = num42 + 3;
					object instance8 = objectValue4;
					object[] array20 = new object[1] { num43 };
					array8 = array20;
					bool[] array21 = new bool[1] { true };
					array10 = array21;
					object instance9 = NewLateBinding.LateGet(instance8, null, "Columns", array20, null, null, array21);
					if (array10[0])
					{
						num43 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array8[0]), typeof(int));
					}
					NewLateBinding.LateSetComplex(instance9, null, "ColumnWidth", new object[1] { 14 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num43] + "4" }, null, null, null), null, "Value", new object[1] { NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(0) }, null, null, null) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num43] + "4" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num43] + "4" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num43] + "4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num43] + "4" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num43] + "5" }, null, null, null), null, "Value", new object[1] { NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(1) }, null, null, null) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num43] + "5" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num43] + "5" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num43] + "5" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num43] + "5" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
					if (Operators.ConditionalCompareObjectEqual(sqlDataReader.GetValue(0), 8, TextCompare: false))
					{
						num42++;
						num43 = num42 + 3;
						object instance10 = objectValue4;
						object[] array22 = new object[1] { num43 };
						array8 = array22;
						bool[] array23 = new bool[1] { true };
						array10 = array23;
						object instance11 = NewLateBinding.LateGet(instance10, null, "Columns", array22, null, null, array23);
						if (array10[0])
						{
							num43 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array8[0]), typeof(int));
						}
						NewLateBinding.LateSetComplex(instance11, null, "ColumnWidth", new object[1] { 14 }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num43] + "4" }, null, null, null), null, "Value", new object[1] { 9 }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num43] + "4" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num43] + "4" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num43] + "4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num43] + "4" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num43] + "5" }, null, null, null), null, "Value", new object[1] { "RETURN CONTRIBUTION" }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num43] + "5" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num43] + "5" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num43] + "5" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num43] + "5" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
					}
				}
				while (sqlDataReader.Read());
			}
			else
			{
				num42 = 0;
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A5" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A3:" + array[num43] + "3" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A4:" + array[num43] + "4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A5:" + array[num43] + "5" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A4:" + array[num43] + "4" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A4:" + array[num43] + "4" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A4:" + array[num43] + "4" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A5:" + array[num43] + "5" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A5:" + array[num43] + "5" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A5:" + array[num43] + "5" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			SqlConnection sqlConnection2 = new SqlConnection(modVariable.strConnection);
			SqlCommand sqlCommand2 = new SqlCommand();
			int num44 = 0;
			bool flag2 = false;
			DataTable dataTable3 = myExcelDSGrid.Tables["Employee"];
			sqlCommand2.Connection = sqlConnection2;
			sqlConnection2.Open();
			num = 6;
			num2 = 1;
			DataRow[] array24 = dataTable3.Select("", "department ASC, last_name ASC, first_name ASC, middle_name ASC, suffix ASC");
			foreach (DataRow dataRow in array24)
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[1] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num2 }, null, null, OptimisticSet: false, RValueBase: true);
				text = Strings.Trim(Strings.Trim(Conversions.ToString(dataRow["last_name"])) + ", " + Strings.Trim(Conversions.ToString(dataRow["first_name"])) + " " + Strings.Trim(Conversions.ToString(dataRow["middle_name"])) + " " + Strings.Trim(Conversions.ToString(dataRow["suffix"])));
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[3] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { dataRow["department"] }, null, null, OptimisticSet: false, RValueBase: true);
				sqlCommand2.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT Payroll_Adjustment.adjustment_code, SUM(AMOUNT) AS amount FROM Payroll INNER JOIN Payroll_Adjustment INNER JOIN Adjustment ON Payroll_Adjustment.adjustment_code = Adjustment.code ON Payroll.ref_code = Payroll_Adjustment.ref_code WHERE employee_code = ", dataRow["code"]), " AND (Adjustment.type = 'O' OR Adjustment.type = 'C') AND Payroll_Adjustment.date_day BETWEEN '"), Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy")), "' AND '"), Strings.Format(datGlobeEndSelection, "MM/dd/yyyy")), "' GROUP BY Payroll_Adjustment.adjustment_code "));
				SqlDataReader sqlDataReader2 = sqlCommand2.ExecuteReader();
				if (sqlDataReader2.Read())
				{
					do
					{
						num44 = 4;
						flag2 = false;
						do
						{
							if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num44] + Conversions.ToString(4) }, null, null, null), null, "Value", new object[0], null, null, null), sqlDataReader2.GetValue(0), TextCompare: false))
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num44] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader2.GetValue(1) }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num44] + Conversions.ToString(num) }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
								flag2 = true;
							}
							num44++;
						}
						while (!flag2);
						if (Operators.ConditionalCompareObjectEqual(sqlDataReader2.GetValue(0), 8, TextCompare: false))
						{
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num44] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Operators.NegateObject(sqlDataReader2.GetValue(1)) }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num44] + Conversions.ToString(num) }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
							num44++;
						}
					}
					while (sqlDataReader2.Read());
				}
				sqlDataReader2.Close();
				num2++;
				num++;
			}
			sqlConnection2.Close();
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "D" + Conversions.ToString(num) + ":" + array[num43] + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlDouble }, null, null, OptimisticSet: false, RValueBase: true);
			num++;
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A" + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { "TOTAL" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":" + array[num43] + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 11 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":" + array[num43] + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			int num45 = num43;
			for (int l = 4; l <= num45; l++)
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[l] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(" + array[l] + "6:" + array[l] + Conversions.ToString(num - 2) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
			}
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue4, null, "Rows", new object[1] { 4 }, null, null, null), null, "Delete", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateCall(objectValue2, null, "SaveAs", array8 = new object[1] { (ccTextBox2 = txtFilePath).Text }, null, null, array10 = new bool[1] { true }, IgnoreReturn: true);
			if (array10[0])
			{
				ccTextBox2.Text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array8[0]), typeof(string));
			}
			objectValue3 = null;
			if (optIncludeAdjustment.Checked)
			{
				objectValue4 = null;
			}
			objectValue2 = null;
			NewLateBinding.LateCall(objectValue, null, "Quit", new object[0], null, null, null, IgnoreReturn: true);
			objectValue = null;
			GC.Collect();
		}
	}

	private void ExcelConvertPayrollATMMetro()
	{
		int num = 0;
		decimal d = new decimal(modFunctions.GetCompanyHour());
		string[] array = new string[40]
		{
			"", "A", "B", "C", "D", "E", "F", "G", "H", "I",
			"J", "K", "L", "M", "N", "O", "P", "Q", "R", "S",
			"T", "U", "V", "W", "X", "Y", "Z", "AA", "AB", "AC",
			"AD", "AE", "AF", "AG", "AH", "AI", "AJ", "AK", "AL", "AM"
		};
		_ = new string[40]
		{
			"", "NO.", "NAME OF EMPLOYEE", "DEPARTMENT", "ALIAS", "HR. OF WORK", "DAYS OF WORK", "RATE", "", "MWE",
			"TOTAL REGULAR WAGE", "ADJ. BASIC", "OVERTIME", "", "", "", "", "ADJ. OT", "TOTAL BASIC & OT AMOUNT", "COLA",
			"HR. OF LEAVE", "LEAVE", "DE MINIMIS BENEFIT", "OTHER BENEFIT", "OTHER FORM OF COMPENSATION", "SIL", "13TH MONTH PAY", "SEPARATION PAY", "RETIREMENT PAY", "TOTAL BENEFIT AMOUNT",
			"DEDUCTION", "", "", "", "", "", "TOTAL AMOUNT", "COMPANY LOAN", "ADJUSTMENT", "NET AMOUNT"
		};
		_ = new string[40]
		{
			"", "", "", "", "", "", "", "", "", "",
			"", "", "OT", "RD", "SPH", "LH", "ND", "", "", "",
			"", "", "", "", "", "", "", "", "", "",
			"PAGIBIG", "PHILHEALTH", "SSS", "TAX WITHHELD", "PAG-IBIG LOAN", "SSS LOAN", "", "", "", ""
		};
		_ = new double[40]
		{
			0.0, 4.0, 35.0, 21.0, 10.0, 8.0, 10.0, 10.0, 2.5, 5.0,
			10.0, 9.0, 9.0, 9.0, 9.0, 9.0, 9.0, 10.0, 10.0, 7.0,
			8.0, 10.0, 10.0, 10.0, 15.0, 10.0, 12.0, 12.0, 12.0, 12.0,
			9.0, 10.0, 9.0, 9.0, 9.0, 9.0, 12.0, 8.0, 12.0, 15.0
		};
		_ = new string[38]
		{
			"", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT", "RIGHT", "RIGHT", "MIDDLE", "MIDDLE",
			"LEFT", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT",
			"LEFT", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "LEFT", "LEFT", "LEFT",
			"LEFT", "MIDDLE", "MIDDLE", "RIGHT", "RIGHT", "RIGHT", "MIDDLE", "MIDDLE"
		};
		_ = new string[4] { "", "NO.", "NAME OF EMPLOYEE", "DEPARTMENT" };
		_ = new double[4] { 0.0, 4.0, 35.0, 25.0 };
		_ = new string[4] { "", "LEFT", "LEFT", "LEFT" };
		int num2 = 0;
		string text = "";
		decimal num3 = 0m;
		string text2 = "";
		bool flag = false;
		string text3 = "";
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
		string text4 = "";
		object objectValue = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Excel.Application"));
		object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Workbooks", new object[0], null, null, null), null, "Add", new object[0], null, null, null));
		object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "Worksheets", new object[1] { 1 }, null, null, null));
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Columns", new object[1] { "D" }, null, null, null), null, "NumberFormat", new object[1] { "@" }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "E:G" }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "J:AM" }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
		num = 5;
		ExcelGridDelete();
		ExcelFill();
		DataTable dataTable = myExcelDSGrid.Tables["Employee"];
		DataTable dataTable2 = myMonthDSGrid.Tables["RPPayroll"];
		DataRow[] array2 = dataTable.Select("", "department ASC, last_name ASC, first_name ASC, middle_name ASC, suffix ASC");
		checked
		{
			foreach (DataRow dataRow in array2)
			{
				text = "";
				text4 = "N";
				num4 = 0m;
				num5 = 0m;
				num6 = 0m;
				num7 = 0m;
				num10 = 0m;
				num8 = 0m;
				num9 = 0m;
				num13 = 0m;
				num11 = 0m;
				num12 = 0m;
				num14 = 0m;
				num15 = 0m;
				num16 = 0m;
				num17 = 0m;
				num18 = 0m;
				num19 = 0m;
				num20 = 0m;
				num21 = 0m;
				num22 = 0m;
				num23 = 0m;
				num24 = 0m;
				num25 = 0m;
				num26 = 0m;
				num27 = 0m;
				num29 = 0m;
				num28 = 0m;
				num30 = 0m;
				num31 = 0m;
				num32 = 0m;
				num33 = 0m;
				num34 = 0m;
				num35 = 0m;
				num36 = 0m;
				num37 = 0m;
				num3 = 0m;
				text2 = "";
				text3 = "";
				flag = false;
				num2++;
				DataRow[] array3 = dataTable2.Select(Conversions.ToString(Operators.ConcatenateObject("employee_code = ", dataRow["code"])), "salary_rate ASC, salary_rate_type ASC");
				text4 = modFunctions.GetEmployeeStatusFreeze(Conversions.ToInteger(dataRow["code"]));
				DataRow[] array4 = array3;
				foreach (DataRow dataRow2 in array4)
				{
					if (!flag)
					{
						flag = true;
						num3 = Conversions.ToDecimal(dataRow2["salary_rate"]);
						text2 = Conversions.ToString(dataRow2["salary_rate_type"]);
						text3 = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow2["mwe"]))) ? Conversions.ToString(dataRow2["mwe"]) : "");
					}
					if (Conversions.ToBoolean(Operators.NotObject(Operators.AndObject(Operators.CompareObjectEqual(num3, dataRow2["salary_rate"], TextCompare: false), Operators.CompareObjectEqual(text2, dataRow2["salary_rate_type"], TextCompare: false)))))
					{
						if (!((decimal.Compare(num3, 0m) == 0) & (Operators.CompareString(text2, "", TextCompare: false) == 0)))
						{
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num2 }, null, null, OptimisticSet: false, RValueBase: true);
							text = Strings.Trim(Strings.Trim(Conversions.ToString(dataRow["last_name"])) + ", " + Strings.Trim(Conversions.ToString(dataRow["first_name"])) + " " + Strings.Trim(Conversions.ToString(dataRow["middle_name"])) + " " + Strings.Trim(Conversions.ToString(dataRow["suffix"])));
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { dataRow["department"] }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[4] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Operators.ConcatenateObject("'", dataRow["atm_no"]) }, null, null, OptimisticSet: false, RValueBase: true);
							if (Operators.CompareString(strTripFeatureON, "Y", TextCompare: false) == 0)
							{
								num5 = decimal.Add(decimal.Add(decimal.Add(num5, num10), num8), num9);
								num14 = decimal.Add(decimal.Add(decimal.Add(num14, num13), num11), num12);
							}
							decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num5, num6), num14), num15), num16), num17), num18);
							decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num19, num21), num22), num23), num24), num25), num27), num29);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[5] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num4 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[6] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { decimal.Divide(num4, d) }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[7] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num3 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text2 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[9] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text3 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num5, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[11] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num6, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[12] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num14, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[13] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num15, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[14] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num16, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[15] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num17, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[16] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num18, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[17] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num7, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[18] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(J" + Conversions.ToString(num) + ":Q" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[19] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num19 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[20] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num20 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[21] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num21 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[22] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num22 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[23] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num23 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[24] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num24 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[25] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num25 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[26] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num26 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[27] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num27 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[28] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num29 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[29] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(U" + Conversions.ToString(num) + ":AB" + Conversions.ToString(num) + ",S" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[30] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { decimal.Add(num30, num28) }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[31] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num31 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[32] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num32 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[33] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num33 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[34] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num34 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[35] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num35 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[36] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(J" + Conversions.ToString(num) + ":Q" + Conversions.ToString(num) + ",S" + Conversions.ToString(num) + ",U" + Conversions.ToString(num) + ":AB" + Conversions.ToString(num) + ")-SUM(AD" + Conversions.ToString(num) + ":AI" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[37] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num36 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[38] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num37 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[39] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(J" + Conversions.ToString(num) + ":Q" + Conversions.ToString(num) + ",S" + Conversions.ToString(num) + ",U" + Conversions.ToString(num) + ":AB" + Conversions.ToString(num) + ")-SUM(AD" + Conversions.ToString(num) + ":AI" + Conversions.ToString(num) + ") -AK" + Conversions.ToString(num) + "+AL" + Conversions.ToString(num) }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
							int num38 = 1;
							do
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num38] + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
								num38++;
							}
							while (num38 <= 39);
							num++;
							text = "";
							num4 = 0m;
							num5 = 0m;
							num6 = 0m;
							num7 = 0m;
							num10 = 0m;
							num8 = 0m;
							num9 = 0m;
							num13 = 0m;
							num11 = 0m;
							num12 = 0m;
							num14 = 0m;
							num15 = 0m;
							num16 = 0m;
							num17 = 0m;
							num18 = 0m;
							num19 = 0m;
							num20 = 0m;
							num21 = 0m;
							num22 = 0m;
							num23 = 0m;
							num24 = 0m;
							num25 = 0m;
							num26 = 0m;
							num27 = 0m;
							num29 = 0m;
							num28 = 0m;
							num30 = 0m;
							num31 = 0m;
							num32 = 0m;
							num33 = 0m;
							num34 = 0m;
							num35 = 0m;
							num36 = 0m;
							num37 = 0m;
						}
						num3 = Conversions.ToDecimal(dataRow2["salary_rate"]);
						text2 = Conversions.ToString(dataRow2["salary_rate_type"]);
						text3 = Conversions.ToString(dataRow2["mwe"]);
					}
					object left = dataRow2["payroll_type"];
					if (Operators.ConditionalCompareObjectEqual(left, "PA", TextCompare: false))
					{
						object left2 = dataRow2["day_type_code"];
						if (Operators.ConditionalCompareObjectEqual(left2, 1, TextCompare: false))
						{
							num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow2["hour_attendance"]));
							num5 = new decimal(Convert.ToDouble(num5) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
						else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 2, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 34, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 41, TextCompare: false))))
						{
							num15 = new decimal(Convert.ToDouble(num15) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
						else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 3, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 5, TextCompare: false))))
						{
							num16 = new decimal(Convert.ToDouble(num16) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
						else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 4, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 6, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 7, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 8, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 33, TextCompare: false))))
						{
							num17 = new decimal(Convert.ToDouble(num17) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
						else if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 9, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 16, TextCompare: false))) || (Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 35, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 36, TextCompare: false))) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 42, TextCompare: false))))
						{
							num14 = new decimal(Convert.ToDouble(num14) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
						else if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 17, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 32, TextCompare: false))) || (Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 37, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 40, TextCompare: false))) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 43, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 44, TextCompare: false))))
						{
							num18 = new decimal(Convert.ToDouble(num18) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "PAE", TextCompare: false))
					{
						num19 = new decimal(Convert.ToDouble(num19) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["cola"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_cola"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "PAI", TextCompare: false))
					{
						num6 = new decimal(Convert.ToDouble(num6) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "PAO", TextCompare: false))
					{
						num7 = new decimal(Convert.ToDouble(num7) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "PL", TextCompare: false))
					{
						num20 = Conversions.ToDecimal(Operators.AddObject(num20, dataRow2["hour_attendance"]));
						num21 = new decimal(Convert.ToDouble(num21) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "D", TextCompare: false))
					{
						num22 = new decimal(Convert.ToDouble(num22) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "TP", TextCompare: false))
					{
						num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow2["hour_attendance"]));
						object left3 = dataRow2["trip_type_code"];
						if (Operators.ConditionalCompareObjectEqual(left3, 1, TextCompare: false))
						{
							num10 = new decimal(Convert.ToDouble(num10) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
						else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 2, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 4, TextCompare: false))))
						{
							num8 = new decimal(Convert.ToDouble(num8) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
						else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 3, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 5, TextCompare: false))))
						{
							num9 = new decimal(Convert.ToDouble(num9) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "TPN", TextCompare: false))
					{
						num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow2["hour_attendance"]));
						object left4 = dataRow2["trip_type_code"];
						if (Operators.ConditionalCompareObjectEqual(left4, 1, TextCompare: false))
						{
							num13 = new decimal(Convert.ToDouble(num13) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
						else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left4, 2, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left4, 4, TextCompare: false))))
						{
							num11 = new decimal(Convert.ToDouble(num11) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
						else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left4, 3, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left4, 5, TextCompare: false))))
						{
							num12 = new decimal(Convert.ToDouble(num12) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "B", TextCompare: false))
					{
						num23 = new decimal(Convert.ToDouble(num23) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "F", TextCompare: false))
					{
						num24 = new decimal(Convert.ToDouble(num24) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "SEP", TextCompare: false))
					{
						if (Operators.ConditionalCompareObjectEqual(dataRow2["detail_code"], 3, TextCompare: false))
						{
							num29 = new decimal(Convert.ToDouble(num29) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
						else
						{
							num27 = new decimal(Convert.ToDouble(num27) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
						}
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "I", TextCompare: false))
					{
						num28 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num28, dataRow2["amount"]), dataRow2["mwe_amount"]));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "DEC", TextCompare: false))
					{
						if (Operators.ConditionalCompareObjectEqual(dataRow2["detail_code"], 1, TextCompare: false))
						{
							num30 = Conversions.ToDecimal(Operators.AddObject(num30, dataRow2["amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(dataRow2["detail_code"], 2, TextCompare: false))
						{
							num31 = Conversions.ToDecimal(Operators.AddObject(num31, dataRow2["amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(dataRow2["detail_code"], 3, TextCompare: false))
						{
							num32 = Conversions.ToDecimal(Operators.AddObject(num32, dataRow2["amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(dataRow2["detail_code"], 4, TextCompare: false))
						{
							num33 = Conversions.ToDecimal(Operators.AddObject(num33, dataRow2["amount"]));
						}
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "SIL", TextCompare: false))
					{
						num25 = new decimal(Convert.ToDouble(num25) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "13", TextCompare: false))
					{
						num26 = new decimal(Convert.ToDouble(num26) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "LP", TextCompare: false))
					{
						num34 = new decimal(Convert.ToDouble(num34) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "LS", TextCompare: false))
					{
						num35 = new decimal(Convert.ToDouble(num35) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "LC", TextCompare: false))
					{
						num36 = new decimal(Convert.ToDouble(num36) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "A", TextCompare: false))
					{
						num37 = new decimal(Convert.ToDouble(num37) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "BUO", TextCompare: false))
					{
						num37 = new decimal(Convert.ToDouble(num37) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, "MLE", TextCompare: false))
					{
						num37 = new decimal(Convert.ToDouble(num37) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2["mwe_amount"]), "####.00")));
					}
				}
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num2 }, null, null, OptimisticSet: false, RValueBase: true);
				text = Strings.Trim(Strings.Trim(Conversions.ToString(dataRow["last_name"])) + ", " + Strings.Trim(Conversions.ToString(dataRow["first_name"])) + " " + Strings.Trim(Conversions.ToString(dataRow["middle_name"])) + " " + Strings.Trim(Conversions.ToString(dataRow["suffix"])));
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text }, null, null, OptimisticSet: false, RValueBase: true);
				if (Operators.CompareString(text4, "Y", TextCompare: false) == 0)
				{
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 3 }, null, null, OptimisticSet: false, RValueBase: true);
				}
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { dataRow["department"] }, null, null, OptimisticSet: false, RValueBase: true);
				if (Operators.CompareString(Strings.Trim(Conversions.ToString(dataRow["atm_no"])), "0999", TextCompare: false) == 0)
				{
					dataRow["atm_no"] = "0999";
				}
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[4] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Operators.ConcatenateObject("'", dataRow["atm_no"]) }, null, null, OptimisticSet: false, RValueBase: true);
				if (Operators.CompareString(strTripFeatureON, "Y", TextCompare: false) == 0)
				{
					num5 = decimal.Add(decimal.Add(decimal.Add(num5, num10), num8), num9);
					num14 = decimal.Add(decimal.Add(decimal.Add(num14, num13), num11), num12);
				}
				decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num5, num6), num14), num15), num16), num17), num18);
				decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num19, num21), num22), num23), num24), num25), num27), num29);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[5] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num4 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[6] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { decimal.Divide(num4, d) }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[7] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num3 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text2 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[9] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text3 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num5, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[11] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num6, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[12] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num14, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[13] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num15, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[14] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num16, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[15] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num17, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[16] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num18, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[17] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num7, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[18] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(J" + Conversions.ToString(num) + ":Q" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[19] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num19 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[20] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num20 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[21] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num21 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[22] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num22 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[23] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num23 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[24] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num24 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[25] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num25 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[26] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num26 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[27] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num27 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[28] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num29 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[29] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(U" + Conversions.ToString(num) + ":AB" + Conversions.ToString(num) + ",S" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[30] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num30 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[31] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num31 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[32] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num32 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[33] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num33 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[34] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num34 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[35] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num35 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[36] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(J" + Conversions.ToString(num) + ":Q" + Conversions.ToString(num) + ",S" + Conversions.ToString(num) + ",U" + Conversions.ToString(num) + ":AB" + Conversions.ToString(num) + ")-SUM(AD" + Conversions.ToString(num) + ":AI" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[37] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num36 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[38] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num37 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[39] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(J" + Conversions.ToString(num) + ":Q" + Conversions.ToString(num) + ",S" + Conversions.ToString(num) + ",U" + Conversions.ToString(num) + ":AB" + Conversions.ToString(num) + ")-SUM(AD" + Conversions.ToString(num) + ":AI" + Conversions.ToString(num) + ") -AK" + Conversions.ToString(num) + "+AL" + Conversions.ToString(num) }, null, null, OptimisticSet: false, RValueBase: true);
				num++;
			}
			num++;
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { "TOTAL" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":H" + Conversions.ToString(num) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":AM" + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 11 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":AM" + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			int num39 = 10;
			do
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num39] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(" + array[num39] + "5:" + array[num39] + Conversions.ToString(num - 1) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
				num39++;
			}
			while (num39 <= 39);
			object objectValue4;
			if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "Worksheets", new object[0], null, null, null), null, "Count", new object[0], null, null, null), 1, TextCompare: false))
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "Worksheets", new object[0], null, null, null), null, "Add", new object[0], null, null, null), null, "Name", new object[1] { "Sheet2" }, null, null, OptimisticSet: false, RValueBase: true);
				objectValue4 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "Worksheets", new object[1] { 1 }, null, null, null));
			}
			else
			{
				objectValue4 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "Worksheets", new object[1] { 2 }, null, null, null));
			}
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A1" }, null, null, null), null, "Value", new object[1] { "Last Name" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "B1" }, null, null, null), null, "Value", new object[1] { "First Name" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "C1" }, null, null, null), null, "Value", new object[1] { "Middle Name" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "D1" }, null, null, null), null, "Value", new object[1] { "Employee Account Number" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "E1" }, null, null, null), null, "Value", new object[1] { "Amount" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Columns", new object[1] { "D" }, null, null, null), null, "NumberFormat", new object[1] { "@" }, null, null, OptimisticSet: false, RValueBase: true);
			DataTable dataTable3 = myExcelDSGrid.Tables["Employee"];
			decimal num40 = 0m;
			string text5 = "";
			string text6 = "";
			num = 2;
			num2 = 5;
			DataRow[] array5 = dataTable3.Select("", "department ASC, last_name ASC, first_name ASC, middle_name ASC, suffix ASC");
			object[] array7;
			bool[] array9;
			foreach (DataRow dataRow in array5)
			{
				num40 = 0m;
				text5 = "";
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[1] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Trim(Conversions.ToString(dataRow["last_name"])) }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Trim(Conversions.ToString(dataRow["first_name"])) }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[3] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Left(Strings.Trim(Conversions.ToString(dataRow["middle_name"])), 1) }, null, null, OptimisticSet: false, RValueBase: true);
				text6 = Strings.Trim(Conversions.ToString(dataRow["last_name"])) + ", " + Strings.Trim(Conversions.ToString(dataRow["first_name"])) + " " + Strings.Trim(Conversions.ToString(dataRow["middle_name"])) + " " + Strings.Trim(Conversions.ToString(dataRow["suffix"]));
				text6 = Strings.Trim(text6);
				num40 = Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[39] + Conversions.ToString(num2) }, null, null, null), null, "Value", new object[0], null, null, null));
				text5 = Conversions.ToString(Operators.ConcatenateObject("'", NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[4] + Conversions.ToString(num2) }, null, null, null), null, "Value", new object[0], null, null, null)));
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[4] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { "'" + text5 }, null, null, OptimisticSet: false, RValueBase: true);
				object left5;
				do
				{
					Type typeFromHandle = typeof(Strings);
					object instance;
					object[] array6 = new object[1] { NewLateBinding.LateGet(instance = NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num2 + 1) }, null, null, null), null, "Value", new object[0], null, null, null) };
					array7 = array6;
					bool[] array8 = new bool[1] { true };
					array9 = array8;
					left5 = NewLateBinding.LateGet(null, typeFromHandle, "UCase", array6, null, null, array8);
					if (array9[0])
					{
						NewLateBinding.LateSetComplex(instance, null, "Value", new object[1] { array7[0] }, null, null, OptimisticSet: true, RValueBase: true);
					}
					if (Operators.ConditionalCompareObjectEqual(left5, Strings.UCase(text6), TextCompare: false))
					{
						num40 = Conversions.ToDecimal(Operators.AddObject(num40, NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[39] + Conversions.ToString(num2 + 1) }, null, null, null), null, "Value", new object[0], null, null, null)));
						num2++;
					}
					left5 = NewLateBinding.LateGet(null, typeof(Strings), "UCase", array7 = new object[1] { NewLateBinding.LateGet(instance = NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num2 + 1) }, null, null, null), null, "Value", new object[0], null, null, null) }, null, null, array9 = new bool[1] { true });
					if (array9[0])
					{
						NewLateBinding.LateSetComplex(instance, null, "Value", new object[1] { array7[0] }, null, null, OptimisticSet: true, RValueBase: true);
					}
				}
				while (!Conversions.ToBoolean(Operators.NotObject(Operators.CompareObjectEqual(left5, Strings.UCase(text6), TextCompare: false))));
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[5] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num40 }, null, null, OptimisticSet: false, RValueBase: true);
				num2++;
				num++;
			}
			NewLateBinding.LateSet(objectValue4, null, "Name", new object[1] { "Sheet 1" }, null, null);
			NewLateBinding.LateSet(objectValue, null, "DisplayAlerts", new object[1] { false }, null, null);
			NewLateBinding.LateCall(objectValue3, null, "Delete", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateSet(objectValue, null, "DisplayAlerts", new object[1] { true }, null, null);
			ccTextBox ccTextBox2;
			NewLateBinding.LateCall(objectValue2, null, "SaveAs", array7 = new object[1] { (ccTextBox2 = txtFilePath).Text }, null, null, array9 = new bool[1] { true }, IgnoreReturn: true);
			if (array9[0])
			{
				ccTextBox2.Text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array7[0]), typeof(string));
			}
			objectValue3 = null;
			if (optIncludeAdjustment.Checked)
			{
				objectValue4 = null;
			}
			objectValue2 = null;
			NewLateBinding.LateCall(objectValue, null, "Quit", new object[0], null, null, null, IgnoreReturn: true);
			objectValue = null;
			GC.Collect();
		}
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
		bool flag3 = true;
		txtFilePath.Text = Strings.Replace(txtFilePath.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		if (optExcelFormat.Checked | optATMFormat.Checked)
		{
			TextBox o = txtFilePath;
			modValidation.NotBlank("FILE PATH", ref flag3, ref o);
			txtFilePath = (ccTextBox)o;
			if (!flag3)
			{
				return;
			}
		}
		Enabled = false;
		MonthGridDelete();
		MonthFill(0.0);
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand2.Connection = sqlConnection2;
		if (intGlobeSelectedPeriodMonth == 12)
		{
			flag2 = true;
		}
		if (optGroup.Checked)
		{
			if (Operators.CompareString(modVariable.strShareUserAccessAllDepartment, "Y", TextCompare: false) == 0)
			{
				if (optAllDepartment.Checked)
				{
					sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject("SELECT * FROM ( SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, Payroll.ref_code, from_date, compute_pagibig, compute_philhealth, compute_SSS, compute_tax , (SELECT TOP 1 grouping_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeEndSelection) + "' ORDER BY [date] DESC) AS grouping_code  FROM Payroll INNER JOIN Employee ON Payroll.employee_code = Employee.code WHERE period_month = " + Conversions.ToString(intGlobeSelectedPeriodMonth) + " AND period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear) + ") AS Employee WHERE grouping_code = ", cmbGroup.SelectedValue));
					strGlobeEmployeeSQL = Conversions.ToString(Operators.ConcatenateObject("SELECT Employee.code, last_name, first_name, middle_name, suffix, sss, philhealth, pagibig, tin, (SELECT TOP 1 Tax_Status.name FROM Employee_Tax_Status INNER JOIN Tax_Status ON Employee_Tax_Status.tax_status_code = Tax_Status.code WHERE employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeEndSelection) + "' ORDER BY [date] DESC) AS status, alias, (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE employee_code = Employee.code AND [date]  <='" + Conversions.ToString(datGlobeEndSelection) + "' ORDER BY [date] DESC) AS department, atm_no FROM ( SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, alias, atm_no, Payroll.ref_code, from_date, compute_pagibig, compute_philhealth, compute_SSS, compute_tax , (SELECT TOP 1 grouping_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeEndSelection) + "' ORDER BY [date] DESC) AS grouping_code  FROM Payroll INNER JOIN Employee ON Payroll.employee_code = Employee.code WHERE period_month = " + Conversions.ToString(intGlobeSelectedPeriodMonth) + " AND period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear) + ") AS Employee WHERE grouping_code = ", cmbGroup.SelectedValue));
				}
				else
				{
					sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT * FROM ( SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, Payroll.ref_code, from_date, compute_pagibig, compute_philhealth, compute_SSS, compute_tax , (SELECT TOP 1 grouping_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeEndSelection) + "' ORDER BY [date] DESC) AS grouping_code , (SELECT TOP 1 department_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeEndSelection) + "' ORDER BY [date] DESC) AS department_code  FROM Payroll INNER JOIN Employee ON Payroll.employee_code = Employee.code WHERE period_month = " + Conversions.ToString(intGlobeSelectedPeriodMonth) + " AND period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear) + ") AS Employee WHERE grouping_code = ", cmbGroup.SelectedValue), " AND department_code = "), cmbDepartment.SelectedValue));
					strGlobeEmployeeSQL = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT Employee.code, last_name, first_name, middle_name, suffix, sss, philhealth, pagibig, tin, (SELECT TOP 1 Tax_Status.name FROM Employee_Tax_Status INNER JOIN Tax_Status ON Employee_Tax_Status.tax_status_code = Tax_Status.code WHERE employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeEndSelection) + "' ORDER BY [date] DESC) AS status, alias, (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE employee_code = Employee.code AND [date]  <='" + Conversions.ToString(datGlobeEndSelection) + "' ORDER BY [date] DESC) AS department, atm_no FROM ( SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, alias, atm_no, Payroll.ref_code, from_date, compute_pagibig, compute_philhealth, compute_SSS, compute_tax , (SELECT TOP 1 grouping_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeEndSelection) + "' ORDER BY [date] DESC) AS grouping_code , (SELECT TOP 1 department_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeEndSelection) + "' ORDER BY [date] DESC) AS department_code  FROM Payroll INNER JOIN Employee ON Payroll.employee_code = Employee.code WHERE period_month = " + Conversions.ToString(intGlobeSelectedPeriodMonth) + " AND period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear) + ") AS Employee WHERE grouping_code = ", cmbGroup.SelectedValue), " AND department_code = "), cmbDepartment.SelectedValue));
				}
			}
			else
			{
				sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT * FROM ( SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, Payroll.ref_code, from_date, compute_pagibig, compute_philhealth, compute_SSS, compute_tax , (SELECT TOP 1 grouping_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeEndSelection) + "' ORDER BY [date] DESC) AS grouping_code , (SELECT TOP 1 department_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeEndSelection) + "' ORDER BY [date] DESC) AS department_code  FROM Payroll INNER JOIN Employee ON Payroll.employee_code = Employee.code WHERE period_month = " + Conversions.ToString(intGlobeSelectedPeriodMonth) + " AND period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear) + ") AS Employee WHERE grouping_code = ", cmbGroup.SelectedValue), " AND department_code IN "), modVariable.strShareUserAccessDepartmentCode));
				strGlobeEmployeeSQL = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT Employee.code, last_name, first_name, middle_name, suffix, sss, philhealth, pagibig, tin, (SELECT TOP 1 Tax_Status.name FROM Employee_Tax_Status INNER JOIN Tax_Status ON Employee_Tax_Status.tax_status_code = Tax_Status.code WHERE employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeEndSelection) + "' ORDER BY [date] DESC) AS status, alias, atm_no FROM ( SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, alias, atm_no, Payroll.ref_code, from_date, compute_pagibig, compute_philhealth, compute_SSS, compute_tax , (SELECT TOP 1 grouping_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeEndSelection) + "' ORDER BY [date] DESC) AS grouping_code , (SELECT TOP 1 department_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeEndSelection) + "' ORDER BY [date] DESC) AS department_code  FROM Payroll INNER JOIN Employee ON Payroll.employee_code = Employee.code WHERE period_month = " + Conversions.ToString(intGlobeSelectedPeriodMonth) + " AND period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear) + ") AS Employee WHERE grouping_code = ", cmbGroup.SelectedValue), " AND department_code IN "), modVariable.strShareUserAccessDepartmentCode));
			}
		}
		else if (Operators.CompareString(modVariable.strShareUserAccessAllDepartment, "Y", TextCompare: false) == 0)
		{
			if (optAllDepartment.Checked)
			{
				sqlCommand.CommandText = "SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, Payroll.ref_code, from_date, compute_pagibig, compute_philhealth, compute_SSS, compute_tax FROM Payroll INNER JOIN Employee ON Payroll.employee_code = Employee.code WHERE period_month = " + Conversions.ToString(intGlobeSelectedPeriodMonth) + " AND period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear);
				strGlobeEmployeeSQL = "SELECT Employee.code, last_name, first_name, middle_name, suffix, sss, philhealth, pagibig, tin, (SELECT TOP 1 Tax_Status.name FROM Employee_Tax_Status INNER JOIN Tax_Status ON Employee_Tax_Status.tax_status_code = Tax_Status.code WHERE employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeEndSelection) + "' ORDER BY [date] DESC) AS status, alias, (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE employee_code = Employee.code AND [date]  <='" + Conversions.ToString(datGlobeEndSelection) + "' ORDER BY [date] DESC) AS department, atm_no FROM Payroll INNER JOIN Employee ON Payroll.employee_code = Employee.code WHERE period_month = " + Conversions.ToString(intGlobeSelectedPeriodMonth) + " AND period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear);
			}
			else
			{
				sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject("SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, ref_code, from_date, compute_pagibig, compute_philhealth, compute_SSS, compute_tax FROM ( SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, Payroll.ref_code, from_date, compute_pagibig, compute_philhealth, compute_SSS, compute_tax, (SELECT TOP 1 department_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND Employee_Salary_Rate.[date] <= Payroll.end_date ORDER BY [date] DESC) AS department_code  FROM Payroll INNER JOIN Employee ON Payroll.employee_code = Employee.code WHERE period_month = " + Conversions.ToString(intGlobeSelectedPeriodMonth) + " AND period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear) + " ) AS Employee WHERE department_code = ", cmbDepartment.SelectedValue));
				strGlobeEmployeeSQL = Conversions.ToString(Operators.ConcatenateObject("SELECT Employee.code, last_name, first_name, middle_name, suffix, sss, philhealth, pagibig, tin, (SELECT TOP 1 Tax_Status.name FROM Employee_Tax_Status INNER JOIN Tax_Status ON Employee_Tax_Status.tax_status_code = Tax_Status.code WHERE employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeEndSelection) + "' ORDER BY [date] DESC) AS status, alias, (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE employee_code = Employee.code AND [date]  <='" + Conversions.ToString(datGlobeEndSelection) + "' ORDER BY [date] DESC) AS department, atm_no FROM ( SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, alias, atm_no, Payroll.ref_code, from_date, compute_pagibig, compute_philhealth, compute_SSS, compute_tax, (SELECT TOP 1 department_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND Employee_Salary_Rate.[date] <= Payroll.end_date ORDER BY [date] DESC) AS department_code  FROM Payroll INNER JOIN Employee ON Payroll.employee_code = Employee.code WHERE period_month = " + Conversions.ToString(intGlobeSelectedPeriodMonth) + " AND period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear) + " ) AS Employee WHERE department_code = ", cmbDepartment.SelectedValue));
			}
		}
		else
		{
			sqlCommand.CommandText = "SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, ref_code, from_date, compute_pagibig, compute_philhealth, compute_SSS, compute_tax FROM ( SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, Payroll.ref_code, from_date, compute_pagibig, compute_philhealth, compute_SSS, compute_tax, (SELECT TOP 1 department_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND Employee_Salary_Rate.[date] <= Payroll.end_date ORDER BY [date] DESC) AS department_code  FROM Payroll INNER JOIN Employee ON Payroll.employee_code = Employee.code WHERE period_month = " + Conversions.ToString(intGlobeSelectedPeriodMonth) + " AND period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear) + " ) AS Employee WHERE department_code IN " + modVariable.strShareUserAccessDepartmentCode;
			strGlobeEmployeeSQL = "SELECT Employee.code, last_name, first_name, middle_name, suffix, sss, philhealth, pagibig, tin, (SELECT TOP 1 Tax_Status.name FROM Employee_Tax_Status INNER JOIN Tax_Status ON Employee_Tax_Status.tax_status_code = Tax_Status.code WHERE employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeEndSelection) + "' ORDER BY [date] DESC) AS status, alias, (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE employee_code = Employee.code AND [date]  <='" + Conversions.ToString(datGlobeEndSelection) + "' ORDER BY [date] DESC) AS department, atm_no FROM ( SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, alias, atm_no, Payroll.ref_code, from_date, compute_pagibig, compute_philhealth, compute_SSS, compute_tax, (SELECT TOP 1 department_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND Employee_Salary_Rate.[date] <= Payroll.end_date ORDER BY [date] DESC) AS department_code  FROM Payroll INNER JOIN Employee ON Payroll.employee_code = Employee.code WHERE period_month = " + Conversions.ToString(intGlobeSelectedPeriodMonth) + " AND period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear) + " ) AS Employee WHERE department_code IN " + modVariable.strShareUserAccessDepartmentCode;
		}
		pnlProgressBar.Visible = true;
		prbProgress.Value = 0;
		prbProgress.Maximum = Conversions.ToInteger(lblPayrollEnteredData.Text.Trim());
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		checked
		{
			if (sqlDataReader.Read())
			{
				do
				{
					string strName = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5))));
					flag = false;
					decGlobePrintedFor13thMonth = 0m;
					intGlobeAnnualEmployeeEmploymentCalendarYearDays = 0;
					decGlobeClaimTaxWithheld = 0m;
					decGlobePrintedForSIL = 0m;
					intGlobeAnnualEmployeeEmploymentEndCalendarYearDays = 0;
					CheckEmploymentStatus(Conversions.ToInteger(sqlDataReader.GetValue(0)), datGlobeBeginSelection, datGlobeEndSelection, ref flag, ref datGlobeEmploymentStart, ref datGlobeEmploymentEnd, ref strGlobeEmploymentBenefit, ref decGlobeEmploymentAmount);
					intGlobeAnnualCurrentEndPeriodMonth = intGlobeWithinCurrentEndPeriodMonth;
					ComputePayrollOther(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datGlobeBeginSelection, datGlobeEndSelection, "MONTH", "YES");
					if (flag && !((Operators.CompareString(strGlobeEmploymentBenefit, "", TextCompare: false) == 0) | (Operators.CompareString(strGlobeEmploymentBenefit, "N", TextCompare: false) == 0)))
					{
						ComputeEmploymentSeparationBenefit(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datGlobeBeginSelection, datGlobeEndSelection, "MONTH");
					}
					ComputePayroll(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datGlobeBeginSelection, datGlobeEndSelection, "MONTH");
					ComputeIncludeBasicSalary(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datGlobeBeginSelection, datGlobeEndSelection, "MONTH");
					ComputeHiddenBenefit(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datGlobeBeginSelection, datGlobeEndSelection);
					if (Operators.CompareString(strTripFeatureON, "Y", TextCompare: false) == 0)
					{
						ComputeTrip(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datGlobeBeginSelection, datGlobeEndSelection, "MONTH");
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
						if ((intGlobeAnnualCurrentEndPeriodMonth < 12) & (intGlobeSelectedPeriodMonth == 12))
						{
							intGlobeWithinCurrentEndPeriodMonth = 12;
						}
						else
						{
							intGlobeWithinCurrentEndPeriodMonth = intGlobeAnnualCurrentEndPeriodMonth;
						}
						ComputeDeduction(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datGlobeBeginSelection, datGlobeEndSelection, "MONTH", "ANNUAL");
					}
					else
					{
						ComputeDeduction(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datGlobeBeginSelection, datGlobeEndSelection, "MONTH", "MONTH");
					}
					prbProgress.Value += 1;
				}
				while (sqlDataReader.Read());
				pnlProgressBar.Visible = false;
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			grdAnnual.DataSource = myMonthDSGrid;
			if (grdAnnual.RowCount == 0)
			{
				flag3 = false;
			}
			if (flag3)
			{
				frmRPViewerReport2.strReportForm = "frmRPPayroll";
				frmRPViewerReport2.strReportTable = "RPPayroll";
				frmRPViewerReport2.strReportSubTitle = lblDateRangeData.Text;
				frmRPViewerReport2.datClaimDate = datGlobeEndSelection;
				frmRPViewerReport2.myPublicDS = myMonthDSGrid;
				frmRPViewerReport2.strFormType = "REPORT";
				if (optVertical.Checked)
				{
					frmRPViewerReport2.strReportType = "Style Vertical";
				}
				else if (optHorizontalBasic.Checked)
				{
					if ((Operators.CompareString(modVariable.strShareCompanyConnectionName, "OceanCoast", TextCompare: false) == 0) | (Operators.CompareString(modVariable.strShareCompanyConnectionName, "HighTension", TextCompare: false) == 0))
					{
						frmRPViewerReport2.strReportType = "Style Horizontal Basic No Signature";
					}
					else
					{
						frmRPViewerReport2.strReportType = "Style Horizontal Basic";
					}
				}
				else if (optHorizontalOtherBenefit.Checked)
				{
					frmRPViewerReport2.strReportType = "Style Horizontal Other Benefit";
				}
				else if (optHorizontal13thMonthPay.Checked)
				{
					frmRPViewerReport2.strReportType = "Style Horizontal 13th Month Pay";
				}
				else if (optHorizontalSeparation.Checked)
				{
					frmRPViewerReport2.strReportType = "Style Horizontal Separation";
				}
				else
				{
					if (!optHorizontalSIL.Checked)
					{
						if (optExcelFormat.Checked)
						{
							ExcelConvertPayrollTrip();
							Enabled = true;
							modMessages.DoneFileInfo();
						}
						else
						{
							ExcelConvertPayrollATMMetro();
							Enabled = true;
							modMessages.DoneFileInfo();
						}
						return;
					}
					frmRPViewerReport2.strReportType = "Style Horizontal SIL";
				}
				frmRPViewerReport2.Show();
				frmRPViewerReport2.ProcessReport();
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
		if (optExcelFormat.Checked)
		{
			sdlgFile.FileName = "PAYROLLEXCEL_" + Conversions.ToString(nudOtherYear.Value) + Conversions.ToString(nudOtherMonth.Value) + ".xls";
			if (sdlgFile.ShowDialog() == DialogResult.OK)
			{
				new FileInfo(sdlgFile.FileName);
				txtFilePath.Text = sdlgFile.FileName;
			}
		}
		else
		{
			sdlgFile.FileName = "ATM_" + Conversions.ToString(nudOtherYear.Value) + Conversions.ToString(nudOtherMonth.Value) + ".xls";
			if (sdlgFile.ShowDialog() == DialogResult.OK)
			{
				new FileInfo(sdlgFile.FileName);
				txtFilePath.Text = sdlgFile.FileName;
			}
		}
	}

	private void frmRPPayroll_Load(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string text = "";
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
		if (Operators.CompareString(modVariable.strShareUserAccessAllDepartment, "Y", TextCompare: false) == 0)
		{
			lblAccessDepartment.Text = "ALL DEPARTMENT";
		}
		else
		{
			lblAccessDepartment.Text = Strings.UCase(Strings.Trim(modVariable.strShareUserAccessDepartmentName));
		}
		sqlConnection.Close();
		CheckPeriod();
		CheckEnteredPayroll();
		MonthFill(0.0);
		ComboBox o;
		if (Operators.CompareString(modVariable.strShareUserAccessAllDepartment, "Y", TextCompare: false) == 0)
		{
			o = cmbDepartment;
			modFunctions.FillGlobalCombo("Department", ref o, "", "", "");
			cmbDepartment = o;
		}
		else
		{
			o = cmbDepartment;
			modFunctions.FillGlobalCombo("Department", ref o, " WHERE code IN " + modVariable.strShareUserAccessDepartmentCode, "", "");
			cmbDepartment = o;
		}
		o = cmbGroup;
		modFunctions.FillGlobalCombo("Grouping", ref o, "", "", "");
		cmbGroup = o;
		switch (modFunctions.GetCompanyStylePayroll())
		{
		case "H":
		case null:
		case "":
			optHorizontalBasic.Checked = true;
			break;
		case "E":
			optExcelFormat.Checked = true;
			break;
		case "V":
			optVertical.Checked = true;
			break;
		}
		strTripFeatureON = modFunctions.GetCompanyFeatureTrip();
	}

	private void lblPayrollEnteredData_Click(object sender, EventArgs e)
	{
		frmRPEmployeeMissing frmRPEmployeeMissing2 = new frmRPEmployeeMissing();
		AddOwnedForm(frmRPEmployeeMissing2);
		frmRPEmployeeMissing2.intGlobeMonth = Convert.ToInt32(nudOtherMonth.Value);
		frmRPEmployeeMissing2.intGlobeYear = Convert.ToInt32(nudOtherYear.Value);
		frmRPEmployeeMissing2.datGlobeBeginSelection = datGlobeBeginSelection;
		frmRPEmployeeMissing2.datGlobeEndSelection = datGlobeEndSelection;
		frmRPEmployeeMissing2.strType = "Official Payroll";
		frmRPEmployeeMissing2.strFormType = "Dialog";
		frmRPEmployeeMissing2.ShowDialog();
	}

	private void nudOtherMonth_ValueChanged(object sender, EventArgs e)
	{
		CheckPeriod();
		CheckEnteredPayroll();
	}

	private void nudOtherYear_ValueChanged(object sender, EventArgs e)
	{
		CheckPeriod();
		CheckEnteredPayroll();
	}

	private void optExcelFormat_CheckedChanged(object sender, EventArgs e)
	{
		if (optExcelFormat.Checked)
		{
			grpFile.Enabled = true;
			grpType.Enabled = false;
			optIncludeAdjustment.Checked = true;
		}
	}

	private void optATMFormat_CheckedChanged(object sender, EventArgs e)
	{
		if (optATMFormat.Checked)
		{
			grpFile.Enabled = true;
			grpType.Enabled = false;
			optIncludeAdjustment.Checked = true;
		}
	}

	private void optVertical_CheckedChanged(object sender, EventArgs e)
	{
		if (optVertical.Checked)
		{
			grpType.Enabled = true;
			grpFile.Enabled = false;
		}
	}

	private void optHorizontalBasic_CheckedChanged(object sender, EventArgs e)
	{
		if (optHorizontalBasic.Checked)
		{
			grpType.Enabled = false;
			optExcludeAdjustment.Checked = true;
			grpFile.Enabled = false;
		}
	}

	private void optHorizontalOtherBenefit_CheckedChanged(object sender, EventArgs e)
	{
		if (optHorizontalOtherBenefit.Checked)
		{
			grpType.Enabled = false;
			optExcludeAdjustment.Checked = true;
			grpFile.Enabled = false;
		}
	}

	private void optHorizontal13thMonthPay_CheckedChanged(object sender, EventArgs e)
	{
		if (optHorizontal13thMonthPay.Checked)
		{
			grpType.Enabled = false;
			optExcludeAdjustment.Checked = true;
			grpFile.Enabled = false;
		}
	}

	private void optHorizontalSeparation_CheckedChanged(object sender, EventArgs e)
	{
		if (optHorizontalSeparation.Checked)
		{
			grpType.Enabled = false;
			optExcludeAdjustment.Checked = true;
			grpFile.Enabled = false;
		}
	}

	private void optHorizontalSIL_CheckedChanged(object sender, EventArgs e)
	{
		if (optHorizontalSIL.Checked)
		{
			grpType.Enabled = false;
			optExcludeAdjustment.Checked = true;
			grpFile.Enabled = false;
		}
	}

	private void optAllDepartment_CheckedChanged(object sender, EventArgs e)
	{
		if (optAllDepartment.Checked)
		{
			cmbDepartment.Enabled = false;
		}
	}

	private void optAllGroup_CheckedChanged(object sender, EventArgs e)
	{
		if (optAllGroup.Checked)
		{
			cmbGroup.Enabled = false;
		}
	}

	private void optDepartment_CheckedChanged(object sender, EventArgs e)
	{
		if (optDepartment.Checked)
		{
			cmbDepartment.Enabled = true;
		}
	}

	private void optGroup_CheckedChanged(object sender, EventArgs e)
	{
		if (optGroup.Checked)
		{
			cmbGroup.Enabled = true;
		}
	}
}
