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
public class frmTSPayslip13thMonth : frmAUV
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFormNo")]
	private Label _lblFormNo;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFormNumber")]
	private Label _lblFormNumber;

	[CompilerGenerated]
	[AccessedThroughProperty("lblGrouping")]
	private Label _lblGrouping;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbGrouping")]
	private ComboBox _cmbGrouping;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbDepartment")]
	private ComboBox _cmbDepartment;

	[CompilerGenerated]
	[AccessedThroughProperty("grdDetail")]
	private DataGridView _grdDetail;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbEmployee")]
	private ComboBox _cmbEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("lblEmployee")]
	private Label _lblEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDepartment")]
	private Label _lblDepartment;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpClaimDate")]
	private DateTimePicker _dtpClaimDate;

	[CompilerGenerated]
	[AccessedThroughProperty("lblClaimDate")]
	private Label _lblClaimDate;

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
	[AccessedThroughProperty("lblRangeTypeData")]
	private Label _lblRangeTypeData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblRangeType")]
	private Label _lblRangeType;

	[CompilerGenerated]
	[AccessedThroughProperty("btnArrowDownDouble")]
	private ccArrowDoubleDownButton _btnArrowDownDouble;

	[CompilerGenerated]
	[AccessedThroughProperty("grpLine")]
	private GroupBox _grpLine;

	[CompilerGenerated]
	[AccessedThroughProperty("picProfile")]
	private PictureBox _picProfile;

	[CompilerGenerated]
	[AccessedThroughProperty("picDefault")]
	private PictureBox _picDefault;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCodeData")]
	private Label _lblCodeData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblUpdateDate")]
	private Label _lblUpdateDate;

	[CompilerGenerated]
	[AccessedThroughProperty("grdAdvance")]
	private DataGridView _grdAdvance;

	[CompilerGenerated]
	[AccessedThroughProperty("grdAnnual")]
	private DataGridView _grdAnnual;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn1")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn1;

	[CompilerGenerated]
	[AccessedThroughProperty("colPeriodYear")]
	private DataGridViewTextBoxColumn _colPeriodYear;

	[CompilerGenerated]
	[AccessedThroughProperty("colAdvancePeriodMonth")]
	private DataGridViewTextBoxColumn _colAdvancePeriodMonth;

	[CompilerGenerated]
	[AccessedThroughProperty("colAdvanceDate")]
	private DataGridViewTextBoxColumn _colAdvanceDate;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn2")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn2;

	[CompilerGenerated]
	[AccessedThroughProperty("colAdjustmentCode")]
	private DataGridViewTextBoxColumn _colAdjustmentCode;

	[CompilerGenerated]
	[AccessedThroughProperty("colAmount")]
	private DataGridViewTextBoxColumn _colAmount;

	[CompilerGenerated]
	[AccessedThroughProperty("grpStyle")]
	private GroupBox _grpStyle;

	[CompilerGenerated]
	[AccessedThroughProperty("optVertical")]
	private RadioButton _optVertical;

	[CompilerGenerated]
	[AccessedThroughProperty("optHalf")]
	private RadioButton _optHalf;

	[CompilerGenerated]
	[AccessedThroughProperty("btnReport")]
	private ccDocumentButton _btnReport;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlGroup")]
	private Panel _pnlGroup;

	[CompilerGenerated]
	[AccessedThroughProperty("picLock")]
	private PictureBox _picLock;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[CompilerGenerated]
	[AccessedThroughProperty("grpRemark")]
	private GroupBox _grpRemark;

	[CompilerGenerated]
	[AccessedThroughProperty("txtRemark")]
	private TextBox _txtRemark;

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
	[AccessedThroughProperty("optVertical2C")]
	private RadioButton _optVertical2C;

	[CompilerGenerated]
	[AccessedThroughProperty("optExcelFormat")]
	private RadioButton _optExcelFormat;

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
	[AccessedThroughProperty("btnInsert")]
	private ccArrowInsertButton _btnInsert;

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
	[AccessedThroughProperty("txtUpperRemark")]
	private TextBox _txtUpperRemark;

	[CompilerGenerated]
	[AccessedThroughProperty("lblEmployeeRemark")]
	private Label _lblEmployeeRemark;

	[CompilerGenerated]
	[AccessedThroughProperty("txtEmployeeRemark")]
	private TextBox _txtEmployeeRemark;

	[CompilerGenerated]
	[AccessedThroughProperty("lblUpperRemark")]
	private Label _lblUpperRemark;

	[CompilerGenerated]
	[AccessedThroughProperty("lblUpperRemarkRemark")]
	private Label _lblUpperRemarkRemark;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlProgressBar")]
	private Panel _pnlProgressBar;

	[CompilerGenerated]
	[AccessedThroughProperty("prbProgress")]
	private ProgressBar _prbProgress;

	[CompilerGenerated]
	[AccessedThroughProperty("optATMExcelFormat")]
	private RadioButton _optATMExcelFormat;

	[CompilerGenerated]
	[AccessedThroughProperty("optATMBPIExcelFormat")]
	private RadioButton _optATMBPIExcelFormat;

	[CompilerGenerated]
	[AccessedThroughProperty("colPaySlipNo")]
	private DataGridViewTextBoxColumn _colPaySlipNo;

	[CompilerGenerated]
	[AccessedThroughProperty("colBenefitCode")]
	private DataGridViewTextBoxColumn _colBenefitCode;

	[CompilerGenerated]
	[AccessedThroughProperty("colEmployee")]
	private DataGridViewTextBoxColumn _colEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("colEmployeeRemark")]
	private DataGridViewTextBoxColumn _colEmployeeRemark;

	[CompilerGenerated]
	[AccessedThroughProperty("colReferenceDate")]
	private DataGridViewTextBoxColumn _colReferenceDate;

	[CompilerGenerated]
	[AccessedThroughProperty("colReferenceNo")]
	private DataGridViewTextBoxColumn _colReferenceNo;

	[CompilerGenerated]
	[AccessedThroughProperty("colBank")]
	private DataGridViewTextBoxColumn _colBank;

	[CompilerGenerated]
	[AccessedThroughProperty("optATMAUBExcelFormat")]
	private RadioButton _optATMAUBExcelFormat;

	[CompilerGenerated]
	[AccessedThroughProperty("optATMCHINAExcelFormat")]
	private RadioButton _optATMCHINAExcelFormat;

	[CompilerGenerated]
	[AccessedThroughProperty("optSummaryExcelFormat2")]
	private RadioButton _optSummaryExcelFormat2;

	[CompilerGenerated]
	[AccessedThroughProperty("optATMBDOExcelFormat")]
	private RadioButton _optATMBDOExcelFormat;

	private int intGlobeFromSelectedPeriodMonth;

	private int intGlobeFromSelectedPeriodYear;

	private DateTime datGlobeFromBeginSelection;

	private DateTime datGlobeFromEndSelection;

	public DateTime datSetBegin;

	public DateTime datSetEnd;

	public string strSalaryType;

	public string strRangeType;

	public int intGlobeTaxPeriodYear;

	public int intGlobeTaxPeriodMonth;

	public int intGlobeTaxPeriodStartMonth;

	public int intGlobeTaxPeriodEndMonth;

	public int intGlobeTaxPeriodStartYear;

	public int intGlobeTaxPeriodEndYear;

	public DateTime datGlobeTaxStartPeriod;

	public DateTime datGlobeTaxEndPeriod;

	public int intGlobeRangeYear;

	public int intGlobeRangeStartMonth;

	public int intGlobeRangeEndMonth;

	public bool blnPeriodEqualYearPeriod;

	public bool blnOLDOLDPeriodEqualYearPeriodValue;

	private string strPayslipType;

	private int intNumberTaxPeriod;

	private bool blnPass;

	private SqlDataAdapter myDAGrid;

	private DataSet myDSGrid;

	private SqlDataAdapter myDATripGrid;

	private DataSet myDSTripGrid;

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

	private string strTripFeatureON;

	private string strBenefitUOON;

	private string strHMOON;

	private string strShowLoanBalance;

	private bool blnShowErContribution;

	private bool blnInsideGet13thMonth;

	private bool blnInsideGetAnnual;

	private string strInsideName;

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

	internal virtual Label lblFormNo
	{
		[CompilerGenerated]
		get
		{
			return _lblFormNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblFormNo = value;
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

	internal virtual Label lblGrouping
	{
		[CompilerGenerated]
		get
		{
			return _lblGrouping;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblGrouping = value;
		}
	}

	internal virtual ComboBox cmbGrouping
	{
		[CompilerGenerated]
		get
		{
			return _cmbGrouping;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = cmbGrouping_SelectedValueChanged;
			ComboBox comboBox = _cmbGrouping;
			if (comboBox != null)
			{
				comboBox.SelectedValueChanged -= value2;
			}
			_cmbGrouping = value;
			comboBox = _cmbGrouping;
			if (comboBox != null)
			{
				comboBox.SelectedValueChanged += value2;
			}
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
			EventHandler value2 = cmbDepartment_SelectedValueChanged;
			ComboBox comboBox = _cmbDepartment;
			if (comboBox != null)
			{
				comboBox.SelectedValueChanged -= value2;
			}
			_cmbDepartment = value;
			comboBox = _cmbDepartment;
			if (comboBox != null)
			{
				comboBox.SelectedValueChanged += value2;
			}
		}
	}

	protected virtual DataGridView grdDetail
	{
		[CompilerGenerated]
		get
		{
			return _grdDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			DataGridViewCellEventHandler value2 = grdDetail_CellDoubleClick;
			DataGridView dataGridView = _grdDetail;
			if (dataGridView != null)
			{
				dataGridView.CellDoubleClick -= value2;
			}
			_grdDetail = value;
			dataGridView = _grdDetail;
			if (dataGridView != null)
			{
				dataGridView.CellDoubleClick += value2;
			}
		}
	}

	internal virtual ComboBox cmbEmployee
	{
		[CompilerGenerated]
		get
		{
			return _cmbEmployee;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = cmbEmployee_SelectedValueChanged;
			ComboBox comboBox = _cmbEmployee;
			if (comboBox != null)
			{
				comboBox.SelectedValueChanged -= value2;
			}
			_cmbEmployee = value;
			comboBox = _cmbEmployee;
			if (comboBox != null)
			{
				comboBox.SelectedValueChanged += value2;
			}
		}
	}

	internal virtual Label lblEmployee
	{
		[CompilerGenerated]
		get
		{
			return _lblEmployee;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblEmployee = value;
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

	internal virtual DateTimePicker dtpClaimDate
	{
		[CompilerGenerated]
		get
		{
			return _dtpClaimDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_dtpClaimDate = value;
		}
	}

	internal virtual Label lblClaimDate
	{
		[CompilerGenerated]
		get
		{
			return _lblClaimDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblClaimDate = value;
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

	internal virtual Label lblRangeTypeData
	{
		[CompilerGenerated]
		get
		{
			return _lblRangeTypeData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblRangeTypeData = value;
		}
	}

	internal virtual Label lblRangeType
	{
		[CompilerGenerated]
		get
		{
			return _lblRangeType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblRangeType = value;
		}
	}

	internal virtual ccArrowDoubleDownButton btnArrowDownDouble
	{
		[CompilerGenerated]
		get
		{
			return _btnArrowDownDouble;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnArrowDownDouble_Click;
			ccArrowDoubleDownButton ccArrowDoubleDownButton2 = _btnArrowDownDouble;
			if (ccArrowDoubleDownButton2 != null)
			{
				ccArrowDoubleDownButton2.Click -= value2;
			}
			_btnArrowDownDouble = value;
			ccArrowDoubleDownButton2 = _btnArrowDownDouble;
			if (ccArrowDoubleDownButton2 != null)
			{
				ccArrowDoubleDownButton2.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpLine
	{
		[CompilerGenerated]
		get
		{
			return _grpLine;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpLine = value;
		}
	}

	internal virtual PictureBox picProfile
	{
		[CompilerGenerated]
		get
		{
			return _picProfile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_picProfile = value;
		}
	}

	internal virtual PictureBox picDefault
	{
		[CompilerGenerated]
		get
		{
			return _picDefault;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_picDefault = value;
		}
	}

	internal virtual Label lblCode
	{
		[CompilerGenerated]
		get
		{
			return _lblCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCode = value;
		}
	}

	internal virtual Label lblCodeData
	{
		[CompilerGenerated]
		get
		{
			return _lblCodeData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCodeData = value;
		}
	}

	internal virtual Label lblUpdateDate
	{
		[CompilerGenerated]
		get
		{
			return _lblUpdateDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblUpdateDate = value;
		}
	}

	protected virtual DataGridView grdAdvance
	{
		[CompilerGenerated]
		get
		{
			return _grdAdvance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grdAdvance = value;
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

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn1
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn1 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colPeriodYear
	{
		[CompilerGenerated]
		get
		{
			return _colPeriodYear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colPeriodYear = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colAdvancePeriodMonth
	{
		[CompilerGenerated]
		get
		{
			return _colAdvancePeriodMonth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colAdvancePeriodMonth = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colAdvanceDate
	{
		[CompilerGenerated]
		get
		{
			return _colAdvanceDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colAdvanceDate = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn2
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn2 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colAdjustmentCode
	{
		[CompilerGenerated]
		get
		{
			return _colAdjustmentCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colAdjustmentCode = value;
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
			EventHandler value2 = optHalf_CheckedChanged;
			RadioButton radioButton = _optHalf;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optHalf = value;
			radioButton = _optHalf;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual ccDocumentButton btnReport
	{
		[CompilerGenerated]
		get
		{
			return _btnReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnReport_Click;
			ccDocumentButton ccDocumentButton2 = _btnReport;
			if (ccDocumentButton2 != null)
			{
				ccDocumentButton2.Click -= value2;
			}
			_btnReport = value;
			ccDocumentButton2 = _btnReport;
			if (ccDocumentButton2 != null)
			{
				ccDocumentButton2.Click += value2;
			}
		}
	}

	internal virtual Panel pnlGroup
	{
		[CompilerGenerated]
		get
		{
			return _pnlGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlGroup = value;
		}
	}

	internal virtual PictureBox picLock
	{
		[CompilerGenerated]
		get
		{
			return _picLock;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_picLock = value;
		}
	}

	protected virtual DataGridView DataGridView1
	{
		[CompilerGenerated]
		get
		{
			return _DataGridView1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridView1 = value;
		}
	}

	internal virtual GroupBox grpRemark
	{
		[CompilerGenerated]
		get
		{
			return _grpRemark;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpRemark = value;
		}
	}

	internal virtual TextBox txtRemark
	{
		[CompilerGenerated]
		get
		{
			return _txtRemark;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtRemark = value;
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
			EventHandler value2 = optVertical2C_CheckedChanged;
			RadioButton radioButton = _optVertical2C;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optVertical2C = value;
			radioButton = _optVertical2C;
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

	internal virtual ccArrowInsertButton btnInsert
	{
		[CompilerGenerated]
		get
		{
			return _btnInsert;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnInsert_Click;
			ccArrowInsertButton ccArrowInsertButton2 = _btnInsert;
			if (ccArrowInsertButton2 != null)
			{
				ccArrowInsertButton2.Click -= value2;
			}
			_btnInsert = value;
			ccArrowInsertButton2 = _btnInsert;
			if (ccArrowInsertButton2 != null)
			{
				ccArrowInsertButton2.Click += value2;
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

	internal virtual TextBox txtUpperRemark
	{
		[CompilerGenerated]
		get
		{
			return _txtUpperRemark;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtUpperRemark = value;
		}
	}

	internal virtual Label lblEmployeeRemark
	{
		[CompilerGenerated]
		get
		{
			return _lblEmployeeRemark;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblEmployeeRemark = value;
		}
	}

	internal virtual TextBox txtEmployeeRemark
	{
		[CompilerGenerated]
		get
		{
			return _txtEmployeeRemark;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtEmployeeRemark = value;
		}
	}

	internal virtual Label lblUpperRemark
	{
		[CompilerGenerated]
		get
		{
			return _lblUpperRemark;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblUpperRemark = value;
		}
	}

	internal virtual Label lblUpperRemarkRemark
	{
		[CompilerGenerated]
		get
		{
			return _lblUpperRemarkRemark;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblUpperRemarkRemark = value;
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

	internal virtual RadioButton optATMExcelFormat
	{
		[CompilerGenerated]
		get
		{
			return _optATMExcelFormat;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optATMCHINAExcelFormat_CheckedChanged;
			RadioButton radioButton = _optATMExcelFormat;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optATMExcelFormat = value;
			radioButton = _optATMExcelFormat;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optATMBPIExcelFormat
	{
		[CompilerGenerated]
		get
		{
			return _optATMBPIExcelFormat;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optATMBPIExcelFormat_CheckedChanged;
			RadioButton radioButton = _optATMBPIExcelFormat;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optATMBPIExcelFormat = value;
			radioButton = _optATMBPIExcelFormat;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual DataGridViewTextBoxColumn colPaySlipNo
	{
		[CompilerGenerated]
		get
		{
			return _colPaySlipNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colPaySlipNo = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colBenefitCode
	{
		[CompilerGenerated]
		get
		{
			return _colBenefitCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colBenefitCode = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colEmployee
	{
		[CompilerGenerated]
		get
		{
			return _colEmployee;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colEmployee = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colEmployeeRemark
	{
		[CompilerGenerated]
		get
		{
			return _colEmployeeRemark;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colEmployeeRemark = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colReferenceDate
	{
		[CompilerGenerated]
		get
		{
			return _colReferenceDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colReferenceDate = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colReferenceNo
	{
		[CompilerGenerated]
		get
		{
			return _colReferenceNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colReferenceNo = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colBank
	{
		[CompilerGenerated]
		get
		{
			return _colBank;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colBank = value;
		}
	}

	internal virtual RadioButton optATMAUBExcelFormat
	{
		[CompilerGenerated]
		get
		{
			return _optATMAUBExcelFormat;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optATMAUBExcelFormat_CheckedChanged;
			RadioButton radioButton = _optATMAUBExcelFormat;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optATMAUBExcelFormat = value;
			radioButton = _optATMAUBExcelFormat;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optATMCHINAExcelFormat
	{
		[CompilerGenerated]
		get
		{
			return _optATMCHINAExcelFormat;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optATMExcelFormat_CheckedChanged;
			RadioButton radioButton = _optATMCHINAExcelFormat;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optATMCHINAExcelFormat = value;
			radioButton = _optATMCHINAExcelFormat;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optSummaryExcelFormat2
	{
		[CompilerGenerated]
		get
		{
			return _optSummaryExcelFormat2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optSummaryExcelFormat2_CheckedChanged;
			RadioButton radioButton = _optSummaryExcelFormat2;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optSummaryExcelFormat2 = value;
			radioButton = _optSummaryExcelFormat2;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optATMBDOExcelFormat
	{
		[CompilerGenerated]
		get
		{
			return _optATMBDOExcelFormat;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optATMBDOExcelFormat_CheckedChanged;
			RadioButton radioButton = _optATMBDOExcelFormat;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optATMBDOExcelFormat = value;
			radioButton = _optATMBDOExcelFormat;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	public frmTSPayslip13thMonth()
	{
		Activated += frmTSPayslip_Activated;
		Load += frmTSPayslip_Load;
		strPayslipType = "";
		intNumberTaxPeriod = 0;
		myDAGrid = new SqlDataAdapter();
		myDSGrid = new DataSet();
		myDATripGrid = new SqlDataAdapter();
		myDSTripGrid = new DataSet();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payroll_App.frmTSPayslip13thMonth));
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle19 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle20 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle21 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle22 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle23 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle24 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle25 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle26 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle27 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle28 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle29 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle30 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle31 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle32 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle33 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle34 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle35 = new System.Windows.Forms.DataGridViewCellStyle();
		this._pnlData = new System.Windows.Forms.Panel();
		this._DataGridView1 = new System.Windows.Forms.DataGridView();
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
		this._pnlProgressBar = new System.Windows.Forms.Panel();
		this._prbProgress = new System.Windows.Forms.ProgressBar();
		this._lblUpperRemark = new System.Windows.Forms.Label();
		this._txtUpperRemark = new System.Windows.Forms.TextBox();
		this._lblEmployeeRemark = new System.Windows.Forms.Label();
		this._txtEmployeeRemark = new System.Windows.Forms.TextBox();
		this._picStatus = new System.Windows.Forms.PictureBox();
		this._btnInsert = new Payroll_App.ccArrowInsertButton();
		this._pnlGroup = new System.Windows.Forms.Panel();
		this._cmbDepartment = new System.Windows.Forms.ComboBox();
		this._lblDepartment = new System.Windows.Forms.Label();
		this._cmbGrouping = new System.Windows.Forms.ComboBox();
		this._btnArrowDownDouble = new Payroll_App.ccArrowDoubleDownButton();
		this._lblGrouping = new System.Windows.Forms.Label();
		this._btnReport = new Payroll_App.ccDocumentButton();
		this._lblCode = new System.Windows.Forms.Label();
		this._lblCodeData = new System.Windows.Forms.Label();
		this._grpLine = new System.Windows.Forms.GroupBox();
		this._lblRangeType = new System.Windows.Forms.Label();
		this._lblSalaryType = new System.Windows.Forms.Label();
		this._lblSalaryTypeData = new System.Windows.Forms.Label();
		this._dtpClaimDate = new System.Windows.Forms.DateTimePicker();
		this._lblClaimDate = new System.Windows.Forms.Label();
		this._cmbEmployee = new System.Windows.Forms.ComboBox();
		this._lblEmployee = new System.Windows.Forms.Label();
		this._lblFormNo = new System.Windows.Forms.Label();
		this._lblFormNumber = new System.Windows.Forms.Label();
		this._lblRangeTypeData = new System.Windows.Forms.Label();
		this._picDefault = new System.Windows.Forms.PictureBox();
		this._picProfile = new System.Windows.Forms.PictureBox();
		this._grpFile = new System.Windows.Forms.GroupBox();
		this._txtFilePath = new Payroll_App.ccTextBox();
		this._btnSVPath = new System.Windows.Forms.Button();
		this._grdDetail = new System.Windows.Forms.DataGridView();
		this._colPaySlipNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colBenefitCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEmployee = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEmployeeRemark = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colReferenceDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colReferenceNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colBank = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._lblUpperRemarkRemark = new System.Windows.Forms.Label();
		this._grpRemark = new System.Windows.Forms.GroupBox();
		this._txtRemark = new System.Windows.Forms.TextBox();
		this._grdAdvance = new System.Windows.Forms.DataGridView();
		this._DataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colPeriodYear = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colAdvancePeriodMonth = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colAdvanceDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colAdjustmentCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._grpType = new System.Windows.Forms.GroupBox();
		this._optIncludeAdjustment = new System.Windows.Forms.RadioButton();
		this._optExcludeAdjustment = new System.Windows.Forms.RadioButton();
		this._grpStyle = new System.Windows.Forms.GroupBox();
		this._optATMBDOExcelFormat = new System.Windows.Forms.RadioButton();
		this._optATMCHINAExcelFormat = new System.Windows.Forms.RadioButton();
		this._optATMAUBExcelFormat = new System.Windows.Forms.RadioButton();
		this._optATMBPIExcelFormat = new System.Windows.Forms.RadioButton();
		this._optATMExcelFormat = new System.Windows.Forms.RadioButton();
		this._optVertical = new System.Windows.Forms.RadioButton();
		this._optHalf = new System.Windows.Forms.RadioButton();
		this._optExcelFormat = new System.Windows.Forms.RadioButton();
		this._optVertical2C = new System.Windows.Forms.RadioButton();
		this._optSummaryExcelFormat2 = new System.Windows.Forms.RadioButton();
		this._lblDateSet = new System.Windows.Forms.Label();
		this._lblUpdateDate = new System.Windows.Forms.Label();
		this._picLock = new System.Windows.Forms.PictureBox();
		this._sdlgFile = new System.Windows.Forms.SaveFileDialog();
		this._pnlData.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DataGridView1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._grdAnnual).BeginInit();
		this._pnlProgressBar.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._picStatus).BeginInit();
		this._pnlGroup.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._picDefault).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._picProfile).BeginInit();
		this._grpFile.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._grdDetail).BeginInit();
		this._grpRemark.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._grdAdvance).BeginInit();
		this._grpType.SuspendLayout();
		this._grpStyle.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._picLock).BeginInit();
		base.SuspendLayout();
		this.btnAdd.FlatAppearance.BorderSize = 0;
		this.btnAdd.Location = new System.Drawing.Point(1262, 712);
		this.btnAdd.Margin = new System.Windows.Forms.Padding(4);
		this.btnAdd.TabIndex = 3;
		this.btnUpdate.FlatAppearance.BorderSize = 0;
		this.btnUpdate.Location = new System.Drawing.Point(1262, 712);
		this.btnUpdate.Margin = new System.Windows.Forms.Padding(4);
		this.btnUpdate.TabIndex = 4;
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(1318, 11);
		this.btnClose.Margin = new System.Windows.Forms.Padding(4);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(1286, 11);
		this.btnMinimize.Margin = new System.Windows.Forms.Padding(4);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Margin = new System.Windows.Forms.Padding(4);
		this.btnTitle.Size = new System.Drawing.Size(1266, 25);
		this.btnTitle.Text = "TRANSACTION - PAYSLIP [13TH MONTH]";
		this.btnVoid.FlatAppearance.BorderSize = 0;
		this.btnVoid.Location = new System.Drawing.Point(12, 712);
		this.btnVoid.Margin = new System.Windows.Forms.Padding(4);
		this.btnVoid.TabIndex = 5;
		this.btnVoid.Text = "&DELETE";
		this.btnArrowDown.FlatAppearance.BorderSize = 0;
		this.btnArrowDown.Location = new System.Drawing.Point(1305, 410);
		this.btnArrowDown.Margin = new System.Windows.Forms.Padding(4);
		this.btnArrowDown.TabIndex = 2;
		this.btnArrowUp.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnArrowUp.BackgroundImage");
		this.btnArrowUp.FlatAppearance.BorderSize = 0;
		this.btnArrowUp.Location = new System.Drawing.Point(1305, 380);
		this.btnArrowUp.Margin = new System.Windows.Forms.Padding(4);
		this.btnArrowUp.TabIndex = 1;
		this.btnF5.FlatAppearance.BorderSize = 0;
		this.btnF5.Visible = false;
		this.btnF2.FlatAppearance.BorderSize = 0;
		this.btnF2.Location = new System.Drawing.Point(1204, 14);
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._DataGridView1);
		this._pnlData.Controls.Add(this._grdAnnual);
		this._pnlData.Controls.Add(this._pnlProgressBar);
		this._pnlData.Controls.Add(this._lblUpperRemark);
		this._pnlData.Controls.Add(this._txtUpperRemark);
		this._pnlData.Controls.Add(this._lblEmployeeRemark);
		this._pnlData.Controls.Add(this._txtEmployeeRemark);
		this._pnlData.Controls.Add(this._picStatus);
		this._pnlData.Controls.Add(this._btnInsert);
		this._pnlData.Controls.Add(this._pnlGroup);
		this._pnlData.Controls.Add(this._btnReport);
		this._pnlData.Controls.Add(this._lblCode);
		this._pnlData.Controls.Add(this._lblCodeData);
		this._pnlData.Controls.Add(this._grpLine);
		this._pnlData.Controls.Add(this._lblRangeType);
		this._pnlData.Controls.Add(this._lblSalaryType);
		this._pnlData.Controls.Add(this._lblSalaryTypeData);
		this._pnlData.Controls.Add(this._dtpClaimDate);
		this._pnlData.Controls.Add(this._lblClaimDate);
		this._pnlData.Controls.Add(this._cmbEmployee);
		this._pnlData.Controls.Add(this._lblEmployee);
		this._pnlData.Controls.Add(this._lblFormNo);
		this._pnlData.Controls.Add(this._lblFormNumber);
		this._pnlData.Controls.Add(this._lblRangeTypeData);
		this._pnlData.Controls.Add(this._picDefault);
		this._pnlData.Controls.Add(this._picProfile);
		this._pnlData.Controls.Add(this._grpFile);
		this._pnlData.Controls.Add(this._grdDetail);
		this._pnlData.Controls.Add(this._lblUpperRemarkRemark);
		this._pnlData.Controls.Add(this._grpRemark);
		this._pnlData.Controls.Add(this._grdAdvance);
		this._pnlData.Controls.Add(this._grpType);
		this._pnlData.Controls.Add(this._grpStyle);
		this._pnlData.Location = new System.Drawing.Point(12, 85);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(1330, 620);
		this._pnlData.TabIndex = 0;
		this._DataGridView1.AllowUserToAddRows = false;
		this._DataGridView1.AllowUserToDeleteRows = false;
		dataGridViewCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.Color.White;
		this._DataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
		this._DataGridView1.BackgroundColor = System.Drawing.Color.White;
		this._DataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._DataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this._DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._DataGridView1.DataMember = "RPPayslip";
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._DataGridView1.DefaultCellStyle = dataGridViewCellStyle3;
		this._DataGridView1.EnableHeadersVisualStyles = false;
		this._DataGridView1.GridColor = System.Drawing.Color.White;
		this._DataGridView1.Location = new System.Drawing.Point(91, 497);
		this._DataGridView1.Name = "DataGridView1";
		this._DataGridView1.ReadOnly = true;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._DataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
		this._DataGridView1.RowHeadersVisible = false;
		dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
		this._DataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle5;
		this._DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._DataGridView1.Size = new System.Drawing.Size(168, 37);
		this._DataGridView1.TabIndex = 395;
		this._DataGridView1.TabStop = false;
		this._DataGridView1.Visible = false;
		this._grdAnnual.AllowUserToAddRows = false;
		this._grdAnnual.AllowUserToDeleteRows = false;
		dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle6.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.White;
		this._grdAnnual.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
		this._grdAnnual.BackgroundColor = System.Drawing.Color.White;
		this._grdAnnual.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle7.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle7.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdAnnual.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
		this._grdAnnual.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdAnnual.Columns.AddRange(this._colEmployeeCode, this._colBenefitRefCode, this._colPayrollType, this._colSalaryRate, this._colPeriodMonth, this._colSalaryRateType, this._colDayCode, this._colDate, this._colAbsent, this._colPresent, this._colTardiness, this._colUndertime, this._colDetailCode, this._colDetailName, this._colRemark, this._DataGridViewTextBoxColumn3, this._colMWEAmount, this._colCola, this._colMWECola);
		this._grdAnnual.DataMember = "RPPayslip";
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle8.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle8.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdAnnual.DefaultCellStyle = dataGridViewCellStyle8;
		this._grdAnnual.EnableHeadersVisualStyles = false;
		this._grdAnnual.GridColor = System.Drawing.Color.White;
		this._grdAnnual.Location = new System.Drawing.Point(412, 412);
		this._grdAnnual.Name = "grdAnnual";
		this._grdAnnual.ReadOnly = true;
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle9.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdAnnual.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
		this._grdAnnual.RowHeadersVisible = false;
		dataGridViewCellStyle10.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle10.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle10.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.White;
		this._grdAnnual.RowsDefaultCellStyle = dataGridViewCellStyle10;
		this._grdAnnual.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdAnnual.Size = new System.Drawing.Size(834, 189);
		this._grdAnnual.TabIndex = 394;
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
		dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle11.Format = "N2";
		dataGridViewCellStyle11.NullValue = null;
		this._colAbsent.DefaultCellStyle = dataGridViewCellStyle11;
		this._colAbsent.HeaderText = "ABSENT";
		this._colAbsent.Name = "colAbsent";
		this._colAbsent.ReadOnly = true;
		this._colAbsent.Width = 80;
		this._colPresent.DataPropertyName = "hour_attendance";
		dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle12.Format = "N2";
		this._colPresent.DefaultCellStyle = dataGridViewCellStyle12;
		this._colPresent.HeaderText = "PRESENT";
		this._colPresent.Name = "colPresent";
		this._colPresent.ReadOnly = true;
		this._colPresent.Width = 80;
		this._colTardiness.DataPropertyName = "hour_tardiness";
		dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle13.Format = "N2";
		this._colTardiness.DefaultCellStyle = dataGridViewCellStyle13;
		this._colTardiness.HeaderText = "TARDINESS";
		this._colTardiness.Name = "colTardiness";
		this._colTardiness.ReadOnly = true;
		this._colTardiness.Width = 80;
		this._colUndertime.DataPropertyName = "hour_undertime";
		dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle14.Format = "N2";
		this._colUndertime.DefaultCellStyle = dataGridViewCellStyle14;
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
		dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle15.Format = "N2";
		dataGridViewCellStyle15.NullValue = null;
		this._DataGridViewTextBoxColumn3.DefaultCellStyle = dataGridViewCellStyle15;
		this._DataGridViewTextBoxColumn3.HeaderText = "AMT";
		this._DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3";
		this._DataGridViewTextBoxColumn3.ReadOnly = true;
		this._DataGridViewTextBoxColumn3.Width = 80;
		this._colMWEAmount.DataPropertyName = "mwe_amount";
		dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle16.Format = "N2";
		this._colMWEAmount.DefaultCellStyle = dataGridViewCellStyle16;
		this._colMWEAmount.HeaderText = "MWE AMOUNT";
		this._colMWEAmount.Name = "colMWEAmount";
		this._colMWEAmount.ReadOnly = true;
		this._colMWEAmount.Width = 80;
		this._colCola.DataPropertyName = "cola";
		dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle17.Format = "N2";
		this._colCola.DefaultCellStyle = dataGridViewCellStyle17;
		this._colCola.HeaderText = "COLA";
		this._colCola.Name = "colCola";
		this._colCola.ReadOnly = true;
		this._colCola.Width = 80;
		this._colMWECola.DataPropertyName = "mwe_cola";
		dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle18.Format = "N2";
		this._colMWECola.DefaultCellStyle = dataGridViewCellStyle18;
		this._colMWECola.HeaderText = "MWE COLA";
		this._colMWECola.Name = "colMWECola";
		this._colMWECola.ReadOnly = true;
		this._colMWECola.Width = 80;
		this._pnlProgressBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlProgressBar.Controls.Add(this._prbProgress);
		this._pnlProgressBar.Location = new System.Drawing.Point(506, 268);
		this._pnlProgressBar.Name = "pnlProgressBar";
		this._pnlProgressBar.Size = new System.Drawing.Size(317, 50);
		this._pnlProgressBar.TabIndex = 404;
		this._pnlProgressBar.Visible = false;
		this._prbProgress.Location = new System.Drawing.Point(13, 13);
		this._prbProgress.Name = "prbProgress";
		this._prbProgress.Size = new System.Drawing.Size(289, 23);
		this._prbProgress.TabIndex = 79;
		this._lblUpperRemark.AutoSize = true;
		this._lblUpperRemark.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblUpperRemark.ForeColor = System.Drawing.Color.Black;
		this._lblUpperRemark.Location = new System.Drawing.Point(21, 113);
		this._lblUpperRemark.Name = "lblUpperRemark";
		this._lblUpperRemark.Size = new System.Drawing.Size(86, 15);
		this._lblUpperRemark.TabIndex = 402;
		this._lblUpperRemark.Text = "Upper Remark";
		this._txtUpperRemark.AcceptsReturn = true;
		this._txtUpperRemark.BackColor = System.Drawing.Color.White;
		this._txtUpperRemark.ForeColor = System.Drawing.Color.Black;
		this._txtUpperRemark.Location = new System.Drawing.Point(109, 108);
		this._txtUpperRemark.MaxLength = 100;
		this._txtUpperRemark.Multiline = true;
		this._txtUpperRemark.Name = "txtUpperRemark";
		this._txtUpperRemark.Size = new System.Drawing.Size(150, 23);
		this._txtUpperRemark.TabIndex = 3;
		this._lblEmployeeRemark.BackColor = System.Drawing.Color.Transparent;
		this._lblEmployeeRemark.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEmployeeRemark.ForeColor = System.Drawing.Color.Black;
		this._lblEmployeeRemark.Location = new System.Drawing.Point(769, 85);
		this._lblEmployeeRemark.Name = "lblEmployeeRemark";
		this._lblEmployeeRemark.Size = new System.Drawing.Size(175, 21);
		this._lblEmployeeRemark.TabIndex = 400;
		this._lblEmployeeRemark.Text = "Remark";
		this._lblEmployeeRemark.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._txtEmployeeRemark.AcceptsReturn = true;
		this._txtEmployeeRemark.BackColor = System.Drawing.Color.White;
		this._txtEmployeeRemark.ForeColor = System.Drawing.Color.Black;
		this._txtEmployeeRemark.Location = new System.Drawing.Point(769, 109);
		this._txtEmployeeRemark.MaxLength = 100;
		this._txtEmployeeRemark.Multiline = true;
		this._txtEmployeeRemark.Name = "txtEmployeeRemark";
		this._txtEmployeeRemark.Size = new System.Drawing.Size(175, 23);
		this._txtEmployeeRemark.TabIndex = 2;
		this._picStatus.BackColor = System.Drawing.Color.White;
		this._picStatus.BackgroundImage = Payroll_App.My.Resources.Resources.Official_Worker;
		this._picStatus.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._picStatus.Cursor = System.Windows.Forms.Cursors.Hand;
		this._picStatus.Location = new System.Drawing.Point(265, 44);
		this._picStatus.Name = "picStatus";
		this._picStatus.Size = new System.Drawing.Size(55, 55);
		this._picStatus.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this._picStatus.TabIndex = 398;
		this._picStatus.TabStop = false;
		this._btnInsert.BackgroundImage = Payroll_App.My.Resources.Resources.InsertAll;
		this._btnInsert.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnInsert.FlatAppearance.BorderSize = 0;
		this._btnInsert.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnInsert.Location = new System.Drawing.Point(1291, 141);
		this._btnInsert.Name = "btnInsert";
		this._btnInsert.Size = new System.Drawing.Size(24, 24);
		this._btnInsert.TabIndex = 396;
		this._btnInsert.TabStop = false;
		this._btnInsert.UseVisualStyleBackColor = true;
		this._pnlGroup.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlGroup.Controls.Add(this._cmbDepartment);
		this._pnlGroup.Controls.Add(this._lblDepartment);
		this._pnlGroup.Controls.Add(this._cmbGrouping);
		this._pnlGroup.Controls.Add(this._btnArrowDownDouble);
		this._pnlGroup.Controls.Add(this._lblGrouping);
		this._pnlGroup.Location = new System.Drawing.Point(361, 12);
		this._pnlGroup.Name = "pnlGroup";
		this._pnlGroup.Size = new System.Drawing.Size(660, 50);
		this._pnlGroup.TabIndex = 0;
		this._cmbDepartment.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbDepartment.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbDepartment.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbDepartment.DisplayMember = "name";
		this._cmbDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbDepartment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbDepartment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbDepartment.ForeColor = System.Drawing.Color.Black;
		this._cmbDepartment.Location = new System.Drawing.Point(98, 11);
		this._cmbDepartment.Name = "cmbDepartment";
		this._cmbDepartment.Size = new System.Drawing.Size(224, 23);
		this._cmbDepartment.TabIndex = 1;
		this._cmbDepartment.ValueMember = "code";
		this._lblDepartment.BackColor = System.Drawing.Color.Transparent;
		this._lblDepartment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDepartment.Location = new System.Drawing.Point(9, 12);
		this._lblDepartment.Name = "lblDepartment";
		this._lblDepartment.Size = new System.Drawing.Size(83, 23);
		this._lblDepartment.TabIndex = 164;
		this._lblDepartment.Text = "Department";
		this._lblDepartment.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._cmbGrouping.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbGrouping.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbGrouping.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbGrouping.DisplayMember = "name";
		this._cmbGrouping.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbGrouping.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbGrouping.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbGrouping.ForeColor = System.Drawing.Color.Black;
		this._cmbGrouping.Location = new System.Drawing.Point(407, 11);
		this._cmbGrouping.Name = "cmbGrouping";
		this._cmbGrouping.Size = new System.Drawing.Size(213, 23);
		this._cmbGrouping.TabIndex = 2;
		this._cmbGrouping.ValueMember = "code";
		this._btnArrowDownDouble.BackgroundImage = Payroll_App.My.Resources.Resources.Double_Arrow_Down_Disabled;
		this._btnArrowDownDouble.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnArrowDownDouble.FlatAppearance.BorderSize = 0;
		this._btnArrowDownDouble.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnArrowDownDouble.Location = new System.Drawing.Point(626, 11);
		this._btnArrowDownDouble.Name = "btnArrowDownDouble";
		this._btnArrowDownDouble.Size = new System.Drawing.Size(24, 24);
		this._btnArrowDownDouble.TabIndex = 3;
		this._btnArrowDownDouble.Text = "          &F";
		this._btnArrowDownDouble.UseVisualStyleBackColor = true;
		this._lblGrouping.BackColor = System.Drawing.Color.Transparent;
		this._lblGrouping.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblGrouping.Location = new System.Drawing.Point(328, 12);
		this._lblGrouping.Name = "lblGrouping";
		this._lblGrouping.Size = new System.Drawing.Size(73, 23);
		this._lblGrouping.TabIndex = 166;
		this._lblGrouping.Text = "Grouping";
		this._lblGrouping.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._btnReport.BackgroundImage = Payroll_App.My.Resources.Resources.Document;
		this._btnReport.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnReport.Enabled = false;
		this._btnReport.FlatAppearance.BorderSize = 0;
		this._btnReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnReport.Location = new System.Drawing.Point(302, 140);
		this._btnReport.Name = "btnReport";
		this._btnReport.Size = new System.Drawing.Size(48, 48);
		this._btnReport.TabIndex = 8;
		this._btnReport.UseVisualStyleBackColor = true;
		this._btnReport.Visible = false;
		this._lblCode.BackColor = System.Drawing.Color.Transparent;
		this._lblCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCode.ForeColor = System.Drawing.Color.Black;
		this._lblCode.Location = new System.Drawing.Point(361, 85);
		this._lblCode.Name = "lblCode";
		this._lblCode.Size = new System.Drawing.Size(59, 21);
		this._lblCode.TabIndex = 392;
		this._lblCode.Text = "Code";
		this._lblCode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblCodeData.BackColor = System.Drawing.Color.White;
		this._lblCodeData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblCodeData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCodeData.Location = new System.Drawing.Point(361, 109);
		this._lblCodeData.Name = "lblCodeData";
		this._lblCodeData.Size = new System.Drawing.Size(59, 23);
		this._lblCodeData.TabIndex = 391;
		this._lblCodeData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._grpLine.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpLine.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpLine.Location = new System.Drawing.Point(234, 12);
		this._grpLine.Name = "grpLine";
		this._grpLine.Size = new System.Drawing.Size(265, 10);
		this._grpLine.TabIndex = 175;
		this._grpLine.TabStop = false;
		this._lblRangeType.AutoSize = true;
		this._lblRangeType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblRangeType.ForeColor = System.Drawing.Color.Black;
		this._lblRangeType.Location = new System.Drawing.Point(21, 82);
		this._lblRangeType.Name = "lblRangeType";
		this._lblRangeType.Size = new System.Drawing.Size(69, 15);
		this._lblRangeType.TabIndex = 171;
		this._lblRangeType.Text = "Range Type";
		this._lblSalaryType.AutoSize = true;
		this._lblSalaryType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSalaryType.ForeColor = System.Drawing.Color.Black;
		this._lblSalaryType.Location = new System.Drawing.Point(21, 48);
		this._lblSalaryType.Name = "lblSalaryType";
		this._lblSalaryType.Size = new System.Drawing.Size(68, 15);
		this._lblSalaryType.TabIndex = 170;
		this._lblSalaryType.Text = "Salary Type";
		this._lblSalaryTypeData.BackColor = System.Drawing.Color.White;
		this._lblSalaryTypeData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblSalaryTypeData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSalaryTypeData.Location = new System.Drawing.Point(109, 44);
		this._lblSalaryTypeData.Name = "lblSalaryTypeData";
		this._lblSalaryTypeData.Size = new System.Drawing.Size(150, 23);
		this._lblSalaryTypeData.TabIndex = 169;
		this._lblSalaryTypeData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._dtpClaimDate.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpClaimDate.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpClaimDate.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpClaimDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpClaimDate.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpClaimDate.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpClaimDate.CustomFormat = "MM/dd/yyyy";
		this._dtpClaimDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpClaimDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpClaimDate.Location = new System.Drawing.Point(109, 140);
		this._dtpClaimDate.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
		this._dtpClaimDate.Name = "dtpClaimDate";
		this._dtpClaimDate.Size = new System.Drawing.Size(95, 23);
		this._dtpClaimDate.TabIndex = 4;
		this._dtpClaimDate.Value = new System.DateTime(2017, 10, 22, 12, 0, 0, 0);
		this._lblClaimDate.AutoSize = true;
		this._lblClaimDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblClaimDate.ForeColor = System.Drawing.Color.Black;
		this._lblClaimDate.Location = new System.Drawing.Point(20, 145);
		this._lblClaimDate.Name = "lblClaimDate";
		this._lblClaimDate.Size = new System.Drawing.Size(66, 15);
		this._lblClaimDate.TabIndex = 168;
		this._lblClaimDate.Text = "Claim Date";
		this._cmbEmployee.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbEmployee.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbEmployee.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbEmployee.DisplayMember = "name";
		this._cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbEmployee.ForeColor = System.Drawing.Color.Black;
		this._cmbEmployee.Location = new System.Drawing.Point(426, 109);
		this._cmbEmployee.Name = "cmbEmployee";
		this._cmbEmployee.Size = new System.Drawing.Size(337, 23);
		this._cmbEmployee.TabIndex = 1;
		this._cmbEmployee.ValueMember = "code";
		this._lblEmployee.BackColor = System.Drawing.Color.Transparent;
		this._lblEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEmployee.ForeColor = System.Drawing.Color.Black;
		this._lblEmployee.Location = new System.Drawing.Point(426, 85);
		this._lblEmployee.Name = "lblEmployee";
		this._lblEmployee.Size = new System.Drawing.Size(337, 21);
		this._lblEmployee.TabIndex = 165;
		this._lblEmployee.Text = "Employee";
		this._lblEmployee.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblFormNo.AutoSize = true;
		this._lblFormNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFormNo.Location = new System.Drawing.Point(21, 16);
		this._lblFormNo.Name = "lblFormNo";
		this._lblFormNo.Size = new System.Drawing.Size(58, 15);
		this._lblFormNo.TabIndex = 85;
		this._lblFormNo.Text = "Form No.";
		this._lblFormNumber.BackColor = System.Drawing.Color.White;
		this._lblFormNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblFormNumber.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFormNumber.Location = new System.Drawing.Point(109, 12);
		this._lblFormNumber.Name = "lblFormNumber";
		this._lblFormNumber.Size = new System.Drawing.Size(86, 23);
		this._lblFormNumber.TabIndex = 86;
		this._lblFormNumber.Text = "NEW";
		this._lblFormNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblRangeTypeData.BackColor = System.Drawing.Color.White;
		this._lblRangeTypeData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblRangeTypeData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblRangeTypeData.Location = new System.Drawing.Point(109, 76);
		this._lblRangeTypeData.Name = "lblRangeTypeData";
		this._lblRangeTypeData.Size = new System.Drawing.Size(150, 23);
		this._lblRangeTypeData.TabIndex = 172;
		this._lblRangeTypeData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._picDefault.BackColor = System.Drawing.Color.White;
		this._picDefault.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picDefault.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._picDefault.Location = new System.Drawing.Point(961, 72);
		this._picDefault.Name = "picDefault";
		this._picDefault.Size = new System.Drawing.Size(60, 60);
		this._picDefault.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this._picDefault.TabIndex = 388;
		this._picDefault.TabStop = false;
		this._picProfile.BackColor = System.Drawing.Color.White;
		this._picProfile.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picProfile.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._picProfile.Location = new System.Drawing.Point(961, 72);
		this._picProfile.Name = "picProfile";
		this._picProfile.Size = new System.Drawing.Size(60, 60);
		this._picProfile.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this._picProfile.TabIndex = 389;
		this._picProfile.TabStop = false;
		this._picProfile.Visible = false;
		this._grpFile.Controls.Add(this._txtFilePath);
		this._grpFile.Controls.Add(this._btnSVPath);
		this._grpFile.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpFile.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpFile.Location = new System.Drawing.Point(16, 423);
		this._grpFile.Name = "grpFile";
		this._grpFile.Size = new System.Drawing.Size(334, 68);
		this._grpFile.TabIndex = 9;
		this._grpFile.TabStop = false;
		this._grpFile.Text = "File Path";
		this._txtFilePath.BackColor = System.Drawing.Color.White;
		this._txtFilePath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtFilePath.ForeColor = System.Drawing.Color.Black;
		this._txtFilePath.Location = new System.Drawing.Point(15, 25);
		this._txtFilePath.MaxLength = 500;
		this._txtFilePath.Name = "txtFilePath";
		this._txtFilePath.ReadOnly = true;
		this._txtFilePath.Size = new System.Drawing.Size(255, 23);
		this._txtFilePath.TabIndex = 1;
		this._btnSVPath.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnSVPath.FlatAppearance.BorderSize = 0;
		this._btnSVPath.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnSVPath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnSVPath.ForeColor = System.Drawing.Color.Black;
		this._btnSVPath.Location = new System.Drawing.Point(277, 25);
		this._btnSVPath.Name = "btnSVPath";
		this._btnSVPath.Size = new System.Drawing.Size(30, 23);
		this._btnSVPath.TabIndex = 2;
		this._btnSVPath.Text = "...";
		this._btnSVPath.UseVisualStyleBackColor = false;
		this._grdDetail.AllowUserToAddRows = false;
		this._grdDetail.AllowUserToDeleteRows = false;
		dataGridViewCellStyle19.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle19.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle19.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle19.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle19.SelectionForeColor = System.Drawing.Color.White;
		this._grdDetail.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle19;
		this._grdDetail.BackgroundColor = System.Drawing.Color.White;
		this._grdDetail.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle20.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle20.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle20.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle20.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle20.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle20.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdDetail.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle20;
		this._grdDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdDetail.Columns.AddRange(this._colPaySlipNo, this._colBenefitCode, this._colEmployee, this._colEmployeeRemark, this._colReferenceDate, this._colReferenceNo, this._colBank);
		this._grdDetail.DataMember = "PaySlip_13th_Detail";
		dataGridViewCellStyle21.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle21.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle21.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle21.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle21.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle21.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle21.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdDetail.DefaultCellStyle = dataGridViewCellStyle21;
		this._grdDetail.EnableHeadersVisualStyles = false;
		this._grdDetail.GridColor = System.Drawing.Color.White;
		this._grdDetail.Location = new System.Drawing.Point(361, 140);
		this._grdDetail.Name = "grdDetail";
		this._grdDetail.ReadOnly = true;
		dataGridViewCellStyle22.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle22.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle22.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle22.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle22.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle22.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle22.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdDetail.RowHeadersDefaultCellStyle = dataGridViewCellStyle22;
		this._grdDetail.RowHeadersVisible = false;
		dataGridViewCellStyle23.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle23.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle23.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle23.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle23.SelectionForeColor = System.Drawing.Color.White;
		this._grdDetail.RowsDefaultCellStyle = dataGridViewCellStyle23;
		this._grdDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdDetail.Size = new System.Drawing.Size(921, 460);
		this._grdDetail.TabIndex = 5;
		this._grdDetail.TabStop = false;
		this._colPaySlipNo.DataPropertyName = "payslip_no";
		this._colPaySlipNo.HeaderText = "PAY SLIP NO.";
		this._colPaySlipNo.Name = "colPaySlipNo";
		this._colPaySlipNo.ReadOnly = true;
		this._colPaySlipNo.Visible = false;
		this._colBenefitCode.DataPropertyName = "employee_code";
		dataGridViewCellStyle24.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colBenefitCode.DefaultCellStyle = dataGridViewCellStyle24;
		this._colBenefitCode.HeaderText = "CODE";
		this._colBenefitCode.Name = "colBenefitCode";
		this._colBenefitCode.ReadOnly = true;
		this._colBenefitCode.Width = 50;
		this._colEmployee.DataPropertyName = "employee_name";
		this._colEmployee.HeaderText = "EMPLOYEE";
		this._colEmployee.Name = "colEmployee";
		this._colEmployee.ReadOnly = true;
		this._colEmployee.Width = 350;
		this._colEmployeeRemark.DataPropertyName = "remark";
		this._colEmployeeRemark.HeaderText = "REMARK";
		this._colEmployeeRemark.Name = "colEmployeeRemark";
		this._colEmployeeRemark.ReadOnly = true;
		this._colEmployeeRemark.Width = 180;
		this._colReferenceDate.DataPropertyName = "reference_date";
		dataGridViewCellStyle25.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle25.Format = "d";
		dataGridViewCellStyle25.NullValue = null;
		this._colReferenceDate.DefaultCellStyle = dataGridViewCellStyle25;
		this._colReferenceDate.HeaderText = "REF. DATE";
		this._colReferenceDate.Name = "colReferenceDate";
		this._colReferenceDate.ReadOnly = true;
		this._colReferenceNo.DataPropertyName = "reference_no";
		dataGridViewCellStyle26.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._colReferenceNo.DefaultCellStyle = dataGridViewCellStyle26;
		this._colReferenceNo.HeaderText = "REF. NO.";
		this._colReferenceNo.Name = "colReferenceNo";
		this._colReferenceNo.ReadOnly = true;
		this._colBank.DataPropertyName = "bank";
		dataGridViewCellStyle27.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colBank.DefaultCellStyle = dataGridViewCellStyle27;
		this._colBank.HeaderText = "MOP";
		this._colBank.Name = "colBank";
		this._colBank.ReadOnly = true;
		this._lblUpperRemarkRemark.AutoSize = true;
		this._lblUpperRemarkRemark.Font = new System.Drawing.Font("Calibri", 6f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._lblUpperRemarkRemark.ForeColor = System.Drawing.Color.Black;
		this._lblUpperRemarkRemark.Location = new System.Drawing.Point(109, 130);
		this._lblUpperRemarkRemark.Name = "lblUpperRemarkRemark";
		this._lblUpperRemarkRemark.Size = new System.Drawing.Size(102, 10);
		this._lblUpperRemarkRemark.TabIndex = 403;
		this._lblUpperRemarkRemark.Text = "Is not include in payslip paper";
		this._grpRemark.Controls.Add(this._txtRemark);
		this._grpRemark.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpRemark.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpRemark.Location = new System.Drawing.Point(16, 497);
		this._grpRemark.Name = "grpRemark";
		this._grpRemark.Size = new System.Drawing.Size(325, 104);
		this._grpRemark.TabIndex = 10;
		this._grpRemark.TabStop = false;
		this._grpRemark.Text = "Footer Remark (Vertical Only)";
		this._txtRemark.AcceptsReturn = true;
		this._txtRemark.BackColor = System.Drawing.Color.White;
		this._txtRemark.ForeColor = System.Drawing.Color.Black;
		this._txtRemark.Location = new System.Drawing.Point(17, 22);
		this._txtRemark.MaxLength = 300;
		this._txtRemark.Multiline = true;
		this._txtRemark.Name = "txtRemark";
		this._txtRemark.Size = new System.Drawing.Size(290, 69);
		this._txtRemark.TabIndex = 0;
		this._grdAdvance.AllowUserToAddRows = false;
		this._grdAdvance.AllowUserToDeleteRows = false;
		dataGridViewCellStyle28.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle28.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle28.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle28.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle28.SelectionForeColor = System.Drawing.Color.White;
		this._grdAdvance.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle28;
		this._grdAdvance.BackgroundColor = System.Drawing.Color.White;
		this._grdAdvance.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle29.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle29.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle29.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle29.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle29.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle29.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle29.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdAdvance.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle29;
		this._grdAdvance.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdAdvance.Columns.AddRange(this._DataGridViewTextBoxColumn1, this._colPeriodYear, this._colAdvancePeriodMonth, this._colAdvanceDate, this._DataGridViewTextBoxColumn2, this._colAdjustmentCode, this._colAmount);
		this._grdAdvance.DataMember = "PaySlip_13th_Advance";
		dataGridViewCellStyle30.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle30.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle30.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle30.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle30.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle30.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle30.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdAdvance.DefaultCellStyle = dataGridViewCellStyle30;
		this._grdAdvance.EnableHeadersVisualStyles = false;
		this._grdAdvance.GridColor = System.Drawing.Color.White;
		this._grdAdvance.Location = new System.Drawing.Point(23, 507);
		this._grdAdvance.Name = "grdAdvance";
		this._grdAdvance.ReadOnly = true;
		dataGridViewCellStyle31.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle31.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle31.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle31.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle31.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle31.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle31.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdAdvance.RowHeadersDefaultCellStyle = dataGridViewCellStyle31;
		this._grdAdvance.RowHeadersVisible = false;
		dataGridViewCellStyle32.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle32.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle32.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle32.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle32.SelectionForeColor = System.Drawing.Color.White;
		this._grdAdvance.RowsDefaultCellStyle = dataGridViewCellStyle32;
		this._grdAdvance.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdAdvance.Size = new System.Drawing.Size(172, 61);
		this._grdAdvance.TabIndex = 393;
		this._grdAdvance.TabStop = false;
		this._grdAdvance.Visible = false;
		this._DataGridViewTextBoxColumn1.DataPropertyName = "payslip_no";
		this._DataGridViewTextBoxColumn1.HeaderText = "PAY SLIP NO.";
		this._DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1";
		this._DataGridViewTextBoxColumn1.ReadOnly = true;
		this._DataGridViewTextBoxColumn1.Visible = false;
		this._colPeriodYear.DataPropertyName = "period_year";
		this._colPeriodYear.HeaderText = "YEAR";
		this._colPeriodYear.Name = "colPeriodYear";
		this._colPeriodYear.ReadOnly = true;
		this._colAdvancePeriodMonth.DataPropertyName = "period_month";
		this._colAdvancePeriodMonth.HeaderText = "MONTH";
		this._colAdvancePeriodMonth.Name = "colAdvancePeriodMonth";
		this._colAdvancePeriodMonth.ReadOnly = true;
		this._colAdvanceDate.DataPropertyName = "advance_date";
		dataGridViewCellStyle33.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle33.Format = "d";
		this._colAdvanceDate.DefaultCellStyle = dataGridViewCellStyle33;
		this._colAdvanceDate.HeaderText = "DATE";
		this._colAdvanceDate.Name = "colAdvanceDate";
		this._colAdvanceDate.ReadOnly = true;
		this._DataGridViewTextBoxColumn2.DataPropertyName = "employee_code";
		dataGridViewCellStyle34.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._DataGridViewTextBoxColumn2.DefaultCellStyle = dataGridViewCellStyle34;
		this._DataGridViewTextBoxColumn2.HeaderText = "CODE";
		this._DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2";
		this._DataGridViewTextBoxColumn2.ReadOnly = true;
		this._DataGridViewTextBoxColumn2.Width = 50;
		this._colAdjustmentCode.DataPropertyName = "adjustment_code";
		this._colAdjustmentCode.HeaderText = "ADJUSTMENT";
		this._colAdjustmentCode.Name = "colAdjustmentCode";
		this._colAdjustmentCode.ReadOnly = true;
		this._colAmount.DataPropertyName = "amount";
		dataGridViewCellStyle35.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle35.Format = "N2";
		dataGridViewCellStyle35.NullValue = null;
		this._colAmount.DefaultCellStyle = dataGridViewCellStyle35;
		this._colAmount.HeaderText = "AMOUNT";
		this._colAmount.Name = "colAmount";
		this._colAmount.ReadOnly = true;
		this._grpType.Controls.Add(this._optIncludeAdjustment);
		this._grpType.Controls.Add(this._optExcludeAdjustment);
		this._grpType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpType.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpType.Location = new System.Drawing.Point(17, 342);
		this._grpType.Name = "grpType";
		this._grpType.Size = new System.Drawing.Size(333, 43);
		this._grpType.TabIndex = 8;
		this._grpType.TabStop = false;
		this._grpType.Text = "Type";
		this._optIncludeAdjustment.AutoSize = true;
		this._optIncludeAdjustment.Checked = true;
		this._optIncludeAdjustment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optIncludeAdjustment.ForeColor = System.Drawing.Color.Black;
		this._optIncludeAdjustment.Location = new System.Drawing.Point(174, 16);
		this._optIncludeAdjustment.Name = "optIncludeAdjustment";
		this._optIncludeAdjustment.Size = new System.Drawing.Size(132, 19);
		this._optIncludeAdjustment.TabIndex = 1;
		this._optIncludeAdjustment.TabStop = true;
		this._optIncludeAdjustment.Text = "Include Adjustment";
		this._optIncludeAdjustment.UseVisualStyleBackColor = true;
		this._optExcludeAdjustment.AutoSize = true;
		this._optExcludeAdjustment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optExcludeAdjustment.ForeColor = System.Drawing.Color.Black;
		this._optExcludeAdjustment.Location = new System.Drawing.Point(9, 17);
		this._optExcludeAdjustment.Name = "optExcludeAdjustment";
		this._optExcludeAdjustment.Size = new System.Drawing.Size(134, 19);
		this._optExcludeAdjustment.TabIndex = 0;
		this._optExcludeAdjustment.Text = "Exclude Adjustment";
		this._optExcludeAdjustment.UseVisualStyleBackColor = true;
		this._grpStyle.Controls.Add(this._optATMBDOExcelFormat);
		this._grpStyle.Controls.Add(this._optATMCHINAExcelFormat);
		this._grpStyle.Controls.Add(this._optATMAUBExcelFormat);
		this._grpStyle.Controls.Add(this._optATMBPIExcelFormat);
		this._grpStyle.Controls.Add(this._optATMExcelFormat);
		this._grpStyle.Controls.Add(this._optVertical);
		this._grpStyle.Controls.Add(this._optHalf);
		this._grpStyle.Controls.Add(this._optExcelFormat);
		this._grpStyle.Controls.Add(this._optVertical2C);
		this._grpStyle.Controls.Add(this._optSummaryExcelFormat2);
		this._grpStyle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpStyle.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpStyle.Location = new System.Drawing.Point(17, 194);
		this._grpStyle.Name = "grpStyle";
		this._grpStyle.Size = new System.Drawing.Size(333, 142);
		this._grpStyle.TabIndex = 5;
		this._grpStyle.TabStop = false;
		this._grpStyle.Text = "Style/Format";
		this._optATMBDOExcelFormat.AutoSize = true;
		this._optATMBDOExcelFormat.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optATMBDOExcelFormat.ForeColor = System.Drawing.Color.Black;
		this._optATMBDOExcelFormat.Location = new System.Drawing.Point(6, 116);
		this._optATMBDOExcelFormat.Name = "optATMBDOExcelFormat";
		this._optATMBDOExcelFormat.Size = new System.Drawing.Size(114, 19);
		this._optATMBDOExcelFormat.TabIndex = 5;
		this._optATMBDOExcelFormat.Text = "ATM (BDO) Excel";
		this._optATMBDOExcelFormat.UseVisualStyleBackColor = true;
		this._optATMCHINAExcelFormat.AutoSize = true;
		this._optATMCHINAExcelFormat.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optATMCHINAExcelFormat.ForeColor = System.Drawing.Color.Black;
		this._optATMCHINAExcelFormat.Location = new System.Drawing.Point(6, 96);
		this._optATMCHINAExcelFormat.Name = "optATMCHINAExcelFormat";
		this._optATMCHINAExcelFormat.Size = new System.Drawing.Size(125, 19);
		this._optATMCHINAExcelFormat.TabIndex = 4;
		this._optATMCHINAExcelFormat.Text = "ATM (CHINA) Excel";
		this._optATMCHINAExcelFormat.UseVisualStyleBackColor = true;
		this._optATMAUBExcelFormat.AutoSize = true;
		this._optATMAUBExcelFormat.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optATMAUBExcelFormat.ForeColor = System.Drawing.Color.Black;
		this._optATMAUBExcelFormat.Location = new System.Drawing.Point(6, 76);
		this._optATMAUBExcelFormat.Name = "optATMAUBExcelFormat";
		this._optATMAUBExcelFormat.Size = new System.Drawing.Size(113, 19);
		this._optATMAUBExcelFormat.TabIndex = 3;
		this._optATMAUBExcelFormat.Text = "ATM (AUB) Excel";
		this._optATMAUBExcelFormat.UseVisualStyleBackColor = true;
		this._optATMBPIExcelFormat.AutoSize = true;
		this._optATMBPIExcelFormat.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optATMBPIExcelFormat.ForeColor = System.Drawing.Color.Black;
		this._optATMBPIExcelFormat.Location = new System.Drawing.Point(6, 36);
		this._optATMBPIExcelFormat.Name = "optATMBPIExcelFormat";
		this._optATMBPIExcelFormat.Size = new System.Drawing.Size(107, 19);
		this._optATMBPIExcelFormat.TabIndex = 1;
		this._optATMBPIExcelFormat.Text = "ATM (BPI) Excel";
		this._optATMBPIExcelFormat.UseVisualStyleBackColor = true;
		this._optATMExcelFormat.AutoSize = true;
		this._optATMExcelFormat.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optATMExcelFormat.ForeColor = System.Drawing.Color.Black;
		this._optATMExcelFormat.Location = new System.Drawing.Point(6, 56);
		this._optATMExcelFormat.Name = "optATMExcelFormat";
		this._optATMExcelFormat.Size = new System.Drawing.Size(121, 19);
		this._optATMExcelFormat.TabIndex = 2;
		this._optATMExcelFormat.Text = "ATM (MTBC) Excel";
		this._optATMExcelFormat.UseVisualStyleBackColor = true;
		this._optVertical.AutoSize = true;
		this._optVertical.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optVertical.ForeColor = System.Drawing.Color.Black;
		this._optVertical.Location = new System.Drawing.Point(174, 76);
		this._optVertical.Name = "optVertical";
		this._optVertical.Size = new System.Drawing.Size(132, 19);
		this._optVertical.TabIndex = 9;
		this._optVertical.Text = "Vertical Display (3C)";
		this._optVertical.UseVisualStyleBackColor = true;
		this._optHalf.AutoSize = true;
		this._optHalf.Checked = true;
		this._optHalf.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optHalf.ForeColor = System.Drawing.Color.Black;
		this._optHalf.Location = new System.Drawing.Point(6, 16);
		this._optHalf.Name = "optHalf";
		this._optHalf.Size = new System.Drawing.Size(122, 19);
		this._optHalf.TabIndex = 0;
		this._optHalf.TabStop = true;
		this._optHalf.Text = "Horizontal Display";
		this._optHalf.UseVisualStyleBackColor = true;
		this._optExcelFormat.AutoSize = true;
		this._optExcelFormat.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optExcelFormat.ForeColor = System.Drawing.Color.Black;
		this._optExcelFormat.Location = new System.Drawing.Point(174, 16);
		this._optExcelFormat.Name = "optExcelFormat";
		this._optExcelFormat.Size = new System.Drawing.Size(107, 19);
		this._optExcelFormat.TabIndex = 6;
		this._optExcelFormat.Text = "Summary Excel";
		this._optExcelFormat.UseVisualStyleBackColor = true;
		this._optVertical2C.AutoSize = true;
		this._optVertical2C.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optVertical2C.ForeColor = System.Drawing.Color.Black;
		this._optVertical2C.Location = new System.Drawing.Point(174, 56);
		this._optVertical2C.Name = "optVertical2C";
		this._optVertical2C.Size = new System.Drawing.Size(135, 19);
		this._optVertical2C.TabIndex = 8;
		this._optVertical2C.Text = "Vertical Display  (2C)";
		this._optVertical2C.UseVisualStyleBackColor = true;
		this._optSummaryExcelFormat2.AutoSize = true;
		this._optSummaryExcelFormat2.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optSummaryExcelFormat2.ForeColor = System.Drawing.Color.Black;
		this._optSummaryExcelFormat2.Location = new System.Drawing.Point(174, 36);
		this._optSummaryExcelFormat2.Name = "optSummaryExcelFormat2";
		this._optSummaryExcelFormat2.Size = new System.Drawing.Size(117, 19);
		this._optSummaryExcelFormat2.TabIndex = 7;
		this._optSummaryExcelFormat2.Text = "Summary 2 Excel";
		this._optSummaryExcelFormat2.UseVisualStyleBackColor = true;
		this._lblDateSet.BackColor = System.Drawing.Color.Black;
		this._lblDateSet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblDateSet.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDateSet.ForeColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._lblDateSet.Location = new System.Drawing.Point(12, 59);
		this._lblDateSet.Name = "lblDateSet";
		this._lblDateSet.Size = new System.Drawing.Size(250, 23);
		this._lblDateSet.TabIndex = 91;
		this._lblDateSet.Text = "September 20, 2017";
		this._lblDateSet.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblUpdateDate.AutoSize = true;
		this._lblUpdateDate.Font = new System.Drawing.Font("Calibri Light", 8.25f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._lblUpdateDate.ForeColor = System.Drawing.Color.Gray;
		this._lblUpdateDate.Location = new System.Drawing.Point(1250, 69);
		this._lblUpdateDate.Name = "lblUpdateDate";
		this._lblUpdateDate.Size = new System.Drawing.Size(0, 13);
		this._lblUpdateDate.TabIndex = 122;
		this._picLock.BackgroundImage = Payroll_App.My.Resources.Resources.Lock;
		this._picLock.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picLock.Location = new System.Drawing.Point(268, 46);
		this._picLock.Name = "picLock";
		this._picLock.Size = new System.Drawing.Size(36, 36);
		this._picLock.TabIndex = 123;
		this._picLock.TabStop = false;
		this._picLock.Visible = false;
		this._sdlgFile.Filter = "All Files (*.*)|*.*";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(1360, 750);
		base.Controls.Add(this._picLock);
		base.Controls.Add(this._lblUpdateDate);
		base.Controls.Add(this._lblDateSet);
		base.Controls.Add(this._pnlData);
		base.Margin = new System.Windows.Forms.Padding(4);
		base.Name = "frmTSPayslip13thMonth";
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnF5, 0);
		base.Controls.SetChildIndex(this.btnF2, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this._lblDateSet, 0);
		base.Controls.SetChildIndex(this._lblUpdateDate, 0);
		base.Controls.SetChildIndex(this._picLock, 0);
		base.Controls.SetChildIndex(this.btnUpdate, 0);
		base.Controls.SetChildIndex(this.btnAdd, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this.btnVoid, 0);
		base.Controls.SetChildIndex(this.btnArrowUp, 0);
		base.Controls.SetChildIndex(this.btnArrowDown, 0);
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DataGridView1).EndInit();
		((System.ComponentModel.ISupportInitialize)this._grdAnnual).EndInit();
		this._pnlProgressBar.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._picStatus).EndInit();
		this._pnlGroup.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._picDefault).EndInit();
		((System.ComponentModel.ISupportInitialize)this._picProfile).EndInit();
		this._grpFile.ResumeLayout(false);
		this._grpFile.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._grdDetail).EndInit();
		this._grpRemark.ResumeLayout(false);
		this._grpRemark.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._grdAdvance).EndInit();
		this._grpType.ResumeLayout(false);
		this._grpType.PerformLayout();
		this._grpStyle.ResumeLayout(false);
		this._grpStyle.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._picLock).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public override void AdditionalEdit()
	{
		optExcelFormat.Enabled = true;
		optSummaryExcelFormat2.Enabled = true;
		optATMBPIExcelFormat.Enabled = true;
		optATMExcelFormat.Enabled = true;
		optATMCHINAExcelFormat.Enabled = true;
		optATMBDOExcelFormat.Enabled = true;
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

	private void CheckFromPossibleYearPeriod()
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
		int num = 1;
		int year = DateAndTime.Now.Year;
		checked
		{
			year--;
			intGlobeFromSelectedPeriodMonth = num;
			intGlobeFromSelectedPeriodYear = year;
			string left = strCompanyPeriodSchedule;
			if (Operators.CompareString(left, "R", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left, "I", TextCompare: false) != 0)
				{
					return;
				}
				int num2 = intCompanyPeriodMonth;
				int num3 = 0;
				int num4 = 0;
				int month = 0;
				int num5 = 0;
				do
				{
					array2[num5] = num2;
					num2 = ((num2 == 12) ? 1 : (num2 + 1));
					num5++;
				}
				while (num5 <= 11);
				num2 = intCompanyPeriodMonth;
				int num6 = 0;
				do
				{
					if ((num6 == 0) & (num2 == 12))
					{
						array3[num6] = -1;
						num2 = 1;
						num3 = 2;
					}
					else if ((num6 > 0) & (num2 == 12))
					{
						array3[num6] = 0;
						if (num3 != 2)
						{
							num3 = 1;
						}
						num2 = 1;
					}
					else
					{
						if ((num3 == 0) | (num3 == 2))
						{
							array3[num6] = 0;
						}
						else
						{
							array3[num6] = 1;
						}
						num2++;
					}
					num6++;
				}
				while (num6 <= 11);
				int num7 = 0;
				do
				{
					if (array[num7] == num)
					{
						month = array2[num7];
						num4 = array3[num7];
					}
					num7++;
				}
				while (num7 <= 11);
				DateTime dateTime = (datGlobeFromBeginSelection = new DateTime(year + num4, month, intCompanyPeriodDay));
				datGlobeFromEndSelection = dateTime.AddMonths(12);
				datGlobeFromEndSelection = datGlobeFromEndSelection.AddDays(-1.0);
			}
			else
			{
				DateTime dateTime = (datGlobeFromBeginSelection = new DateTime(year, num, 1));
				datGlobeFromEndSelection = dateTime.AddMonths(12);
				datGlobeFromEndSelection = datGlobeFromEndSelection.AddDays(-1.0);
			}
		}
	}

	private void CheckTaxPeriodAssign(DateTime datFrom, DateTime datEnd, ref int intTaxPeriodYear, ref int intTaxPeriodMonth)
	{
		bool flag = false;
		string left = strCompanyPeriodSchedule;
		if (Operators.CompareString(left, "R", TextCompare: false) != 0)
		{
			if (Operators.CompareString(left, "I", TextCompare: false) != 0)
			{
				return;
			}
			CheckFromPossibleYearPeriod();
			do
			{
				if ((DateTime.Compare(datFrom, datGlobeFromBeginSelection) >= 0) & (DateTime.Compare(datFrom, datGlobeFromEndSelection) <= 0))
				{
					DateTime t = datGlobeFromBeginSelection;
					DateTime t2 = t.AddMonths(1).AddDays(-1.0);
					int num = 1;
					do
					{
						if ((DateTime.Compare(datFrom, t) >= 0) & (DateTime.Compare(datFrom, t2) <= 0))
						{
							intTaxPeriodMonth = num;
							intTaxPeriodYear = t2.Year;
							flag = true;
						}
						t = t2.AddDays(1.0);
						t2 = t.AddMonths(1).AddDays(-1.0);
						num = checked(num + 1);
					}
					while (num <= 12);
				}
				else
				{
					datGlobeFromBeginSelection = datGlobeFromEndSelection.AddDays(1.0);
					datGlobeFromEndSelection = datGlobeFromBeginSelection.AddMonths(12);
					datGlobeFromEndSelection = datGlobeFromEndSelection.AddDays(-1.0);
				}
			}
			while (!flag);
			return;
		}
		DateTime dateTime = datFrom;
		dateTime = new DateTime(dateTime.Year, 1, 1);
		DateTime t3 = dateTime.AddMonths(1).AddDays(-1.0);
		do
		{
			if ((DateTime.Compare(dateTime, datEnd) <= 0) & (DateTime.Compare(t3, datFrom) >= 0))
			{
				intTaxPeriodYear = dateTime.Year;
				intTaxPeriodMonth = dateTime.Month;
				flag = true;
			}
			dateTime = dateTime.AddMonths(1);
			t3 = dateTime.AddMonths(1).AddDays(-1.0);
		}
		while (!flag);
	}

	public void CheckDeparmentAccess()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		SqlConnection sqlConnection2 = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand2 = new SqlCommand();
		sqlCommand.Connection = sqlConnection;
		sqlCommand2.Connection = sqlConnection2;
		sqlConnection.Open();
		sqlConnection2.Open();
		sqlCommand.CommandText = "SELECT employee_code FROM Payslip_13th_Detail WHERE payslip_no = " + lblFormNumber.Text;
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			do
			{
				sqlCommand2.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT TOP 1 department_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.[date] <= '" + Conversions.ToString(datSetEnd) + "' AND employee_code = ", sqlDataReader.GetValue(0)), " ORDER BY [date] DESC "));
				SqlDataReader sqlDataReader2 = sqlCommand2.ExecuteReader();
				if (sqlDataReader2.Read() && !modFunctions.CheckAccessDepartment(Conversions.ToInteger(sqlDataReader2.GetValue(0))))
				{
					blnPass = false;
					modMessages.PayslipAccessError(Strings.Trim(modVariable.strShareUserAccessDepartmentName));
					break;
				}
				sqlDataReader2.Close();
			}
			while (sqlDataReader.Read());
		}
		sqlDataReader.Close();
		sqlConnection2.Close();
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

	private void ExcelConvertPayroll()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		int num = 0;
		string[] array = new string[41]
		{
			"", "A", "B", "C", "D", "E", "F", "G", "H", "I",
			"J", "K", "L", "M", "N", "O", "P", "Q", "R", "S",
			"T", "U", "V", "W", "X", "Y", "Z", "AA", "AB", "AC",
			"AD", "AE", "AF", "AG", "AH", "AI", "AJ", "AK", "AL", "AM",
			"AN"
		};
		string[] array2 = new string[41]
		{
			"", "NO.", "NAME OF EMPLOYEE", "DEPARTMENT", "ATM NO.", "ALIAS", "HR. OF WORK", "RATE", "", "TOTAL REGULAR WAGE",
			"ADJ. BASIC", "OVERTIME", "", "", "", "", "ADJ. OT", "TOTAL BASIC & OT AMOUNT", "COLA", "HR. OF LEAVE",
			"LEAVE", "DE MINIMIS BENEFIT", "OTHER BENEFIT", "OTHER FORM OF COMPENSATION", "SIL", "13TH MONTH PAY", "SEPARATION PAY", "RETIREMENT PAY", "TOTAL BENEFIT AMOUNT", "DEDUCTION",
			"", "", "", "", "", "", "TOTAL AMOUNT", "DEDUCTION", "BENEFIT UO", "ADJUSTMENT",
			"NET AMOUNT"
		};
		string[] array3 = new string[41]
		{
			"", "", "", "", "", "", "", "", "", "",
			"", "OT", "RD", "SPH", "LH", "ND", "", "", "", "",
			"", "", "", "", "", "", "", "", "", "HMO",
			"PAGIBIG", "PHILHEALTH", "SSS", "TAX WITHHELD", "PAG-IBIG LOAN", "SSS LOAN", "", "COMPANY LOAN", "", "",
			""
		};
		double[] array4 = new double[41]
		{
			0.0, 4.0, 35.0, 15.0, 12.0, 10.0, 8.0, 10.0, 2.5, 10.0,
			9.0, 9.0, 9.0, 9.0, 9.0, 9.0, 10.0, 10.0, 7.0, 8.0,
			10.0, 10.0, 10.0, 15.0, 10.0, 12.0, 12.0, 12.0, 12.0, 9.0,
			10.0, 9.0, 9.0, 9.0, 9.0, 9.0, 12.0, 10.0, 12.0, 12.0,
			15.0
		};
		_ = new string[39]
		{
			"", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT", "RIGHT", "RIGHT", "MIDDLE", "LEFT",
			"MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT",
			"MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "LEFT", "LEFT", "LEFT", "LEFT",
			"LEFT", "MIDDLE", "MIDDLE", "RIGHT", "RIGHT", "RIGHT", "RIGHT", "MIDDLE", "MIDDLE"
		};
		string[] array5 = new string[4] { "", "NO.", "NAME OF EMPLOYEE", "DEPARTMENT" };
		double[] array6 = new double[4] { 0.0, 4.0, 35.0, 25.0 };
		_ = new string[4] { "", "LEFT", "LEFT", "LEFT" };
		int num2 = 0;
		string text = "";
		decimal num3 = 0m;
		string text2 = "";
		bool flag = false;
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
		string text3 = "N";
		object objectValue = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Excel.Application"));
		object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Workbooks", new object[0], null, null, null), null, "Add", new object[0], null, null, null));
		object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "Worksheets", new object[1] { 1 }, null, null, null));
		NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A1:B1" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A1" }, null, null, null), null, "Value", new object[1] { "PAYSLIP SUMMARY NO. : " + lblFormNumber.Text.Trim() }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 10 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A2:B2" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A2" }, null, null, null), null, "Value", new object[1] { modFunctions.GetCompanyName() }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A2" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A2" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A2" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT claim_date, from_date, to_date FROM Payslip_13th WHERE payslip_no = " + lblFormNumber.Text.Trim();
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		DateTime dateTime = default;
		DateTime dateTime2 = default;
		DateTime dateTime3 = default;
		if (sqlDataReader.Read())
		{
			dateTime = Conversions.ToDate(sqlDataReader.GetValue(0));
			dateTime2 = Conversions.ToDate(sqlDataReader.GetValue(1));
			dateTime3 = Conversions.ToDate(sqlDataReader.GetValue(2));
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C1:AM1" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C1" }, null, null, null), null, "Value", new object[1] { "CLAIM DATE : " + Strings.Format(dateTime, "MM/dd/yyyy") }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C2:AM2" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C2" }, null, null, null), null, "Value", new object[1] { "DATE : " + Strings.Format(dateTime2, "MM/dd/yyyy") + " - " + Strings.Format(dateTime3, "MM/dd/yyyy") }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C2" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C2" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C2" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A5" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A3:AN3" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A4:AN4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A5:AN5" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A4:AN4" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A4:AN4" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A4:AN4" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A5:AN5" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A5:AN5" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A5:AN5" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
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
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4" }, null, null, null), null, "Value", new object[1] { array2[num] }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
				num++;
			}
			while (num <= 40);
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
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "5" }, null, null, null), null, "Value", new object[1] { array3[num] }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "5" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "5" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "5" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "5" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
				num++;
			}
			while (num <= 40);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "G4:H4" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "K4:O4" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "AC4:AI4" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			num = 3;
			do
			{
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4:" + array[num] + "5" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				num++;
			}
			while (num <= 10);
			num = 16;
			do
			{
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4:" + array[num] + "5" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				num++;
			}
			while (num <= 28);
			num = 36;
			do
			{
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4:" + array[num] + "5" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				num++;
			}
			while (num <= 36);
			num = 38;
			do
			{
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4:" + array[num] + "5" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				num++;
			}
			while (num <= 40);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Rows", new object[1] { 4 }, null, null, null), null, "RowHeight", new object[1] { 15 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "F:G" }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "I:AN" }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
			num = 6;
			DataTable dataTable = myPayslipDSGrid.Tables["RPPayslip"];
			sqlCommand.Connection = sqlConnection;
			sqlConnection.Open();
			sqlCommand.CommandText = "SELECT code, last_name, first_name, middle_name, suffix, alias, department, atm_no FROM (SELECT Employee.code, Employee.last_name, Employee.first_name, Employee.middle_name, Employee.suffix, Employee.alias, (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE employee_code = Employee.code AND [date]  <='" + Conversions.ToString(datSetEnd) + "' ORDER BY [date] DESC) AS department, atm_no FROM Payslip_13th_Detail INNER JOIN Employee ON Payslip_13th_Detail.employee_code = Employee.code WHERE payslip_no = " + lblFormNumber.Text.Trim() + ") AS Employee ORDER BY department ASC, last_name ASC, first_name ASC, middle_name ASC, suffix ASC";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				do
				{
					text = "";
					text3 = "N";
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
					num22 = 0m;
					num23 = 0m;
					num21 = 0m;
					num24 = 0m;
					num25 = 0m;
					num26 = 0m;
					num27 = 0m;
					num28 = 0m;
					num29 = 0m;
					num30 = 0m;
					num32 = 0m;
					num31 = 0m;
					num33 = 0m;
					num34 = 0m;
					num35 = 0m;
					num36 = 0m;
					num3 = 0m;
					text2 = "";
					flag = false;
					num2++;
					DataRow[] array13 = dataTable.Select(Conversions.ToString(Operators.ConcatenateObject("employee_code = ", sqlDataReader.GetValue(0))), "salary_rate ASC, salary_rate_type ASC");
					foreach (DataRow dataRow in array13)
					{
						if (!flag)
						{
							flag = true;
							num3 = Conversions.ToDecimal(dataRow["salary_rate"]);
							text2 = Conversions.ToString(dataRow["salary_rate_type"]);
						}
						if (Conversions.ToBoolean(Operators.NotObject(Operators.AndObject(Operators.CompareObjectEqual(num3, dataRow["salary_rate"], TextCompare: false), Operators.CompareObjectEqual(text2, dataRow["salary_rate_type"], TextCompare: false)))))
						{
							if (!((decimal.Compare(num3, 0m) == 0) & (Operators.CompareString(text2, "", TextCompare: false) == 0)))
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num2 }, null, null, OptimisticSet: false, RValueBase: true);
								text = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))));
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader.GetValue(6) }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[4] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Replace(Conversions.ToString(sqlDataReader.GetValue(7)), "-", "") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[5] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader.GetValue(5) }, null, null, OptimisticSet: false, RValueBase: true);
								decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num5, num6), num8), num9), num10), num11), num12);
								decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num13, num15), num16), num17), num18), num19), num22), num23);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[6] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num4 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[7] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num3 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text2 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[9] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num5, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num6, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[11] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num8, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[12] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num9, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[13] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num10, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[14] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num11, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[15] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num12, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[16] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num7, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[17] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[18] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num13 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[19] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num14 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[20] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num15 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[21] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num16 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[22] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num17 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[23] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num18 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[24] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num19 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[25] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num20 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[26] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num22 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[27] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num23 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[28] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(S" + Conversions.ToString(num) + ":Z" + Conversions.ToString(num) + ",Q" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[29] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num21 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[30] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num24 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[31] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num25 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[32] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num26 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[33] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num27 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[34] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num28 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[35] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num29 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[36] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ")-SUM(AC" + Conversions.ToString(num) + ":AH" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[37] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num30 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[38] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num31 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[39] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { decimal.Add(decimal.Subtract(decimal.Subtract(decimal.Add(num32, num35), num36), num33), num34) }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[40] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ")-SUM(AC" + Conversions.ToString(num) + ":AH" + Conversions.ToString(num) + ") -AJ" + Conversions.ToString(num) + "+AK" + Conversions.ToString(num) + "+AL" + Conversions.ToString(num) }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
								int num37 = 1;
								do
								{
									NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num37] + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
									num37++;
								}
								while (num37 <= 40);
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
								num22 = 0m;
								num23 = 0m;
								num21 = 0m;
								num24 = 0m;
								num25 = 0m;
								num26 = 0m;
								num27 = 0m;
								num28 = 0m;
								num29 = 0m;
								num30 = 0m;
								num32 = 0m;
								num31 = 0m;
								num33 = 0m;
								num34 = 0m;
								num35 = 0m;
								num36 = 0m;
							}
							num3 = Conversions.ToDecimal(dataRow["salary_rate"]);
							text2 = Conversions.ToString(dataRow["salary_rate_type"]);
						}
						object left = dataRow["payroll_type"];
						if (Operators.ConditionalCompareObjectEqual(left, "PA", TextCompare: false))
						{
							object left2 = dataRow["day_type_code"];
							if (Operators.ConditionalCompareObjectEqual(left2, 1, TextCompare: false))
							{
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["hour_attendance"]));
								num5 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num5, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 2, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 34, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 41, TextCompare: false))))
							{
								num9 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num9, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 3, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 5, TextCompare: false))))
							{
								num10 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num10, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 4, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 6, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 7, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 8, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 33, TextCompare: false))))
							{
								num11 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num11, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 9, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 16, TextCompare: false))) || (Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 35, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 36, TextCompare: false))) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 42, TextCompare: false))))
							{
								num8 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num8, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 17, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 32, TextCompare: false))) || (Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 37, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 40, TextCompare: false))) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 43, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 44, TextCompare: false))))
							{
								num12 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num12, dataRow["amount"]), dataRow["mwe_amount"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "PAE", TextCompare: false))
						{
							num13 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num13, dataRow["cola"]), dataRow["mwe_cola"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "PAI", TextCompare: false))
						{
							num6 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num6, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "PAO", TextCompare: false))
						{
							num7 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num7, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "PL", TextCompare: false))
						{
							num14 = Conversions.ToDecimal(Operators.AddObject(num14, dataRow["hour_attendance"]));
							num15 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num15, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "D", TextCompare: false))
						{
							num16 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num16, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "B", TextCompare: false))
						{
							num17 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num17, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "F", TextCompare: false))
						{
							num18 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num18, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "SEP", TextCompare: false))
						{
							if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 3, TextCompare: false))
							{
								num23 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num23, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else
							{
								num22 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num22, dataRow["amount"]), dataRow["mwe_amount"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "I", TextCompare: false))
						{
							num21 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num21, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "DEC", TextCompare: false))
						{
							if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 1, TextCompare: false))
							{
								num24 = Conversions.ToDecimal(Operators.AddObject(num24, dataRow["amount"]));
							}
							else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 2, TextCompare: false))
							{
								num25 = Conversions.ToDecimal(Operators.AddObject(num25, dataRow["amount"]));
							}
							else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 3, TextCompare: false))
							{
								num26 = Conversions.ToDecimal(Operators.AddObject(num26, dataRow["amount"]));
							}
							else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 4, TextCompare: false))
							{
								num27 = Conversions.ToDecimal(Operators.AddObject(num27, dataRow["amount"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "SIL", TextCompare: false))
						{
							num19 = Conversions.ToDecimal(Operators.AddObject(num19, dataRow["amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "13", TextCompare: false))
						{
							num20 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num20, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "LP", TextCompare: false))
						{
							num28 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num28, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "LS", TextCompare: false))
						{
							num29 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num29, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "LC", TextCompare: false))
						{
							num30 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num30, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "A", TextCompare: false))
						{
							num32 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num32, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "BUO", TextCompare: false))
						{
							num31 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num31, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "AWT", TextCompare: false))
						{
							num33 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num33, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "MLE", TextCompare: false))
						{
							num32 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num32, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "DWT", TextCompare: false))
						{
							num34 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num34, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "A13", TextCompare: false))
						{
							num35 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num35, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "D13", TextCompare: false))
						{
							num36 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num36, dataRow["amount"]), dataRow["mwe_amount"]));
						}
					}
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num2 }, null, null, OptimisticSet: false, RValueBase: true);
					text = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))));
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text }, null, null, OptimisticSet: false, RValueBase: true);
					if (Operators.CompareString(text3, "Y", TextCompare: false) == 0)
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 3 }, null, null, OptimisticSet: false, RValueBase: true);
					}
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader.GetValue(6) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[4] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Replace(Conversions.ToString(sqlDataReader.GetValue(7)), "-", "") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[5] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader.GetValue(5) }, null, null, OptimisticSet: false, RValueBase: true);
					decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num5, num6), num8), num9), num10), num11), num12);
					decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num13, num15), num16), num17), num18), num19), num22), num23);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[6] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num4 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[7] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num3 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text2 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[9] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num5, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num6, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[11] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num8, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[12] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num9, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[13] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num10, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[14] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num11, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[15] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num12, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[16] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num7, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[17] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[18] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num13 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[19] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num14 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[20] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num15 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[21] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num16 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[22] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num17 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[23] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num18 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[24] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num19 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[25] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num20 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[26] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num22 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[27] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num23 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[28] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[29] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num21 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[30] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num24 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[31] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num25 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[32] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num26 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[33] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num27 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[34] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num28 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[35] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num29 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[36] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ")-SUM(AC" + Conversions.ToString(num) + ":AI" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[37] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num30 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[38] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num31 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[39] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { decimal.Add(decimal.Subtract(decimal.Subtract(decimal.Add(num32, num35), num36), num33), num34) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[40] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ")-SUM(AC" + Conversions.ToString(num) + ":AI" + Conversions.ToString(num) + ") -AK" + Conversions.ToString(num) + "+AL" + Conversions.ToString(num) + "+AM" + Conversions.ToString(num) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					int num38 = 1;
					do
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num38] + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
						num38++;
					}
					while (num38 <= 40);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":AN" + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					num++;
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "I" + Conversions.ToString(num) + ":AN" + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlDouble }, null, null, OptimisticSet: false, RValueBase: true);
			num++;
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { "TOTAL" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":I" + Conversions.ToString(num) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":AN" + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 11 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":AN" + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			int num39 = 9;
			do
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num39] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(" + array[num39] + "6:" + array[num39] + Conversions.ToString(num - 1) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
				num39++;
			}
			while (num39 <= 40);
			ccTextBox ccTextBox2;
			if (optExcludeAdjustment.Checked)
			{
				object instance5 = objectValue2;
				object[] array14 = new object[1] { (ccTextBox2 = txtFilePath).Text };
				array8 = array14;
				bool[] array15 = new bool[1] { true };
				array10 = array15;
				NewLateBinding.LateCall(instance5, null, "SaveAs", array14, null, null, array15, IgnoreReturn: true);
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
			int num40 = 0;
			int num41 = 0;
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
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A1" }, null, null, null), null, "Value", new object[1] { "PAYSLIP SUMMARY NO. : " + lblFormNumber.Text.Trim() }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 10 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A2:B2" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A2" }, null, null, null), null, "Value", new object[1] { modFunctions.GetCompanyName() }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A2" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A2" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A2" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			int num42 = 0;
			sqlCommand.Connection = sqlConnection;
			sqlConnection.Open();
			sqlCommand.CommandText = "SELECT claim_date, from_date, to_date FROM Payslip_13th WHERE payslip_no = " + lblFormNumber.Text.Trim();
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				dateTime = Conversions.ToDate(sqlDataReader.GetValue(0));
				dateTime2 = Conversions.ToDate(sqlDataReader.GetValue(1));
				dateTime3 = Conversions.ToDate(sqlDataReader.GetValue(2));
			}
			sqlDataReader.Close();
			num = 1;
			do
			{
				object instance6 = objectValue4;
				object[] array16 = new object[1] { num };
				array8 = array16;
				bool[] array17 = new bool[1] { true };
				array10 = array17;
				object instance7 = NewLateBinding.LateGet(instance6, null, "Columns", array16, null, null, array17);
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
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				do
				{
					num40++;
					num41 = num40 + 3;
					object instance8 = objectValue4;
					object[] array18 = new object[1] { num41 };
					array8 = array18;
					bool[] array19 = new bool[1] { true };
					array10 = array19;
					object instance9 = NewLateBinding.LateGet(instance8, null, "Columns", array18, null, null, array19);
					if (array10[0])
					{
						num41 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array8[0]), typeof(int));
					}
					NewLateBinding.LateSetComplex(instance9, null, "ColumnWidth", new object[1] { 14 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + "4" }, null, null, null), null, "Value", new object[1] { NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(0) }, null, null, null) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + "4" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + "4" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + "4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + "4" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + "5" }, null, null, null), null, "Value", new object[1] { NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(1) }, null, null, null) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + "5" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + "5" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + "5" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + "5" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
					if (Operators.ConditionalCompareObjectEqual(sqlDataReader.GetValue(0), 8, TextCompare: false))
					{
						num40++;
						num41 = num40 + 3;
						object instance10 = objectValue4;
						object[] array20 = new object[1] { num41 };
						array8 = array20;
						bool[] array21 = new bool[1] { true };
						array10 = array21;
						object instance11 = NewLateBinding.LateGet(instance10, null, "Columns", array20, null, null, array21);
						if (array10[0])
						{
							num41 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array8[0]), typeof(int));
						}
						NewLateBinding.LateSetComplex(instance11, null, "ColumnWidth", new object[1] { 14 }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + "4" }, null, null, null), null, "Value", new object[1] { 9 }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + "4" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + "4" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + "4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + "4" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + "5" }, null, null, null), null, "Value", new object[1] { "RETURN CONTRIBUTION" }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + "5" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + "5" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + "5" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + "5" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
					}
				}
				while (sqlDataReader.Read());
				num40++;
				num41 = num40 + 3;
				object instance12 = objectValue4;
				object[] array22 = new object[1] { num41 };
				array8 = array22;
				bool[] array23 = new bool[1] { true };
				array10 = array23;
				object instance13 = NewLateBinding.LateGet(instance12, null, "Columns", array22, null, null, array23);
				if (array10[0])
				{
					num41 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array8[0]), typeof(int));
				}
				NewLateBinding.LateSetComplex(instance13, null, "ColumnWidth", new object[1] { 14 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + "4" }, null, null, null), null, "Value", new object[1] { 9 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + "4" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + "4" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + "4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + "4" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + "5" }, null, null, null), null, "Value", new object[1] { "ADVANCE 13TH MONTH PAY" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + "5" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + "5" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + "5" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + "5" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
				num42 = num41;
			}
			else
			{
				num40 = 0;
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "C1:AL1" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "C1" }, null, null, null), null, "Value", new object[1] { "CLAIM DATE : " + Strings.Format(dateTime, "MM/dd/yyyy") }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "C1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "C1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "C1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "C2:AL2" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "C2" }, null, null, null), null, "Value", new object[1] { "DATE : " + Strings.Format(dateTime2, "MM/dd/yyyy") + " - " + Strings.Format(dateTime3, "MM/dd/yyyy") }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "C2" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "C2" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "C2" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A5" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A3:" + array[num41] + "3" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A4:" + array[num41] + "4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A5:" + array[num41] + "5" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A4:" + array[num41] + "4" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A4:" + array[num41] + "4" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A4:" + array[num41] + "4" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A5:" + array[num41] + "5" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A5:" + array[num41] + "5" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A5:" + array[num41] + "5" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			SqlConnection sqlConnection2 = new SqlConnection(modVariable.strConnection);
			SqlCommand sqlCommand2 = new SqlCommand();
			int num43 = 0;
			bool flag2 = false;
			sqlCommand.Connection = sqlConnection;
			sqlConnection.Open();
			sqlCommand2.Connection = sqlConnection2;
			sqlConnection2.Open();
			DataTable dataTable2 = myPayslipDSGrid.Tables["RPPayslip"];
			sqlCommand.CommandText = "SELECT code, last_name, first_name, middle_name, suffix, alias, department, atm_no FROM (SELECT Employee.code, Employee.last_name, Employee.first_name, Employee.middle_name, Employee.suffix, Employee.alias, (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE employee_code = Employee.code AND [date]  <='" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' ORDER BY [date] DESC) AS department, atm_no FROM Payslip_13th_Detail INNER JOIN Employee ON Payslip_13th_Detail.employee_code = Employee.code WHERE payslip_no = " + lblFormNumber.Text.Trim() + ") AS Employee ORDER BY department ASC, last_name ASC, first_name ASC, middle_name ASC, suffix ASC";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				num = 6;
				num2 = 1;
				do
				{
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[1] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num2 }, null, null, OptimisticSet: false, RValueBase: true);
					text = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))));
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[3] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader.GetValue(6) }, null, null, OptimisticSet: false, RValueBase: true);
					sqlCommand2.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT Payroll_Adjustment.adjustment_code, SUM(AMOUNT) AS amount FROM Payroll INNER JOIN Payroll_Adjustment INNER JOIN Adjustment ON Payroll_Adjustment.adjustment_code = Adjustment.code ON Payroll.ref_code = Payroll_Adjustment.ref_code WHERE employee_code = ", sqlDataReader.GetValue(0)), " AND (Adjustment.type = 'O' OR Adjustment.type = 'C') AND Payroll_Adjustment.date_day BETWEEN '"), Strings.Format(datSetBegin, "MM/dd/yyyy")), "' AND '"), Strings.Format(datSetEnd, "MM/dd/yyyy")), "' GROUP BY Payroll_Adjustment.adjustment_code "));
					SqlDataReader sqlDataReader2 = sqlCommand2.ExecuteReader();
					if (sqlDataReader2.Read())
					{
						do
						{
							num43 = 4;
							flag2 = false;
							do
							{
								if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num43] + Conversions.ToString(4) }, null, null, null), null, "Value", new object[0], null, null, null), sqlDataReader2.GetValue(0), TextCompare: false))
								{
									NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num43] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader2.GetValue(1) }, null, null, OptimisticSet: false, RValueBase: true);
									NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num43] + Conversions.ToString(num) }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
									flag2 = true;
								}
								num43++;
							}
							while (!flag2);
						}
						while (sqlDataReader2.Read());
					}
					sqlDataReader2.Close();
					DataRow[] array24 = dataTable2.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("employee_code = ", sqlDataReader.GetValue(0)), " AND payroll_type = 'A' AND detail_code = "), 9)), "");
					foreach (DataRow dataRow2 in array24)
					{
						num43 = 5;
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num43] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { dataRow2["amount"] }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num43] + Conversions.ToString(num) }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
					}
					DataRow[] array25 = dataTable2.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("employee_code = ", sqlDataReader.GetValue(0)), " AND payroll_type = 'A13' AND detail_code = "), 5)), "");
					foreach (DataRow dataRow2 in array25)
					{
						num43 = num42;
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num43] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { dataRow2["amount"] }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num43] + Conversions.ToString(num) }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
					}
					DataRow[] array26 = dataTable2.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("employee_code = ", sqlDataReader.GetValue(0)), " AND payroll_type = 'D13' AND detail_code = "), 1)), "");
					foreach (DataRow dataRow2 in array26)
					{
						num43 = num42;
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num43] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Operators.SubtractObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num43] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[0], null, null, null), dataRow2["amount"]) }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num43] + Conversions.ToString(num) }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
					}
					num2++;
					num++;
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			sqlConnection2.Close();
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "D" + Conversions.ToString(num) + ":" + array[num41] + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlDouble }, null, null, OptimisticSet: false, RValueBase: true);
			num++;
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A" + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { "TOTAL" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":" + array[num41] + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 11 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":" + array[num41] + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			int num44 = num41;
			for (int m = 4; m <= num44; m++)
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[m] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(" + array[m] + "6:" + array[m] + Conversions.ToString(num - 2) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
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
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		int num = 0;
		string[] array = new string[47]
		{
			"", "A", "B", "C", "D", "E", "F", "G", "H", "I",
			"J", "K", "L", "M", "N", "O", "P", "Q", "R", "S",
			"T", "U", "V", "W", "X", "Y", "Z", "AA", "AB", "AC",
			"AD", "AE", "AF", "AG", "AH", "AI", "AJ", "AK", "AL", "AM",
			"AN", "AO", "AP", "AQ", "AR", "AS", "AT"
		};
		string[] array2 = new string[47]
		{
			"", "NO.", "NAME OF EMPLOYEE", "DEPARTMENT", "ATM NO.", "ALIAS", "DAYS OF WORK", "RATE", "", "TOTAL REGULAR WAGE",
			"ADJ. BASIC", "BASIC", "", "", "OTHER", "", "", "OVERTIME", "", "",
			"", "", "ADJ. OT", "TOTAL BASIC & OT AMOUNT", "COLA", "DAYS OF LEAVE", "LEAVE", "DE MINIMIS BENEFIT", "OTHER BENEFIT", "OTHER FORM OF COMPENSATION",
			"SIL", "13TH MONTH PAY", "SEPARATION PAY", "RETIREMENT PAY", "TOTAL BENEFIT AMOUNT", "DEDUCTION", "", "", "", "",
			"", "", "TOTAL AMOUNT", "DEDUCTION", "BENEFIT UO", "ADJUSTMENT", "NET AMOUNT"
		};
		string[] array3 = new string[47]
		{
			"", "", "", "", "", "", "", "", "", "",
			"", "DRIVER", "HELPER", "DAILY", "DRIVER", "HELPER", "DAILY", "OT", "RD", "SPH",
			"LH", "ND", "", "", "", "", "", "", "", "",
			"", "", "", "", "", "HMO", "PAGIBIG", "PHILHEALTH", "SSS", "TAX WITHHELD",
			"PAG-IBIG LOAN", "SSS LOAN", "", "COMPANY LOAN", "", "", ""
		};
		double[] array4 = new double[47]
		{
			0.0, 4.0, 35.0, 15.0, 12.0, 10.0, 8.0, 10.0, 2.5, 10.0,
			11.0, 11.0, 11.0, 11.0, 11.0, 11.0, 9.0, 9.0, 9.0, 9.0,
			9.0, 9.0, 10.0, 10.0, 7.0, 8.0, 10.0, 10.0, 10.0, 15.0,
			10.0, 12.0, 12.0, 12.0, 12.0, 9.0, 10.0, 9.0, 9.0, 9.0,
			9.0, 9.0, 12.0, 10.0, 12.0, 12.0, 15.0
		};
		_ = new string[45]
		{
			"", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT", "RIGHT", "RIGHT", "MIDDLE", "LEFT",
			"MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE",
			"LEFT", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE",
			"MIDDLE", "MIDDLE", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT", "MIDDLE", "MIDDLE", "RIGHT",
			"RIGHT", "RIGHT", "RIGHT", "MIDDLE", "MIDDLE"
		};
		string[] array5 = new string[4] { "", "NO.", "NAME OF EMPLOYEE", "DEPARTMENT" };
		double[] array6 = new double[4] { 0.0, 4.0, 35.0, 25.0 };
		_ = new string[4] { "", "LEFT", "LEFT", "LEFT" };
		int num2 = 0;
		string text = "";
		decimal num3 = 0m;
		string text2 = "";
		bool flag = false;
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
		string text3 = "N";
		object objectValue = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Excel.Application"));
		object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Workbooks", new object[0], null, null, null), null, "Add", new object[0], null, null, null));
		object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "Worksheets", new object[1] { 1 }, null, null, null));
		NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A1:B1" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A1" }, null, null, null), null, "Value", new object[1] { "PAYSLIP SUMMARY NO. : " + lblFormNumber.Text.Trim() }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 10 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A2:B2" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A2" }, null, null, null), null, "Value", new object[1] { modFunctions.GetCompanyName() }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A2" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A2" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A2" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT claim_date, from_date, to_date FROM Payslip WHERE payslip_no = " + lblFormNumber.Text.Trim();
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		DateTime dateTime = default;
		DateTime dateTime2 = default;
		DateTime dateTime3 = default;
		if (sqlDataReader.Read())
		{
			dateTime = Conversions.ToDate(sqlDataReader.GetValue(0));
			dateTime2 = Conversions.ToDate(sqlDataReader.GetValue(1));
			dateTime3 = Conversions.ToDate(sqlDataReader.GetValue(2));
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C1:AT1" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C1" }, null, null, null), null, "Value", new object[1] { "CLAIM DATE : " + Strings.Format(dateTime, "MM/dd/yyyy") }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C2:AT2" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C2" }, null, null, null), null, "Value", new object[1] { "DATE : " + Strings.Format(dateTime2, "MM/dd/yyyy") + " - " + Strings.Format(dateTime3, "MM/dd/yyyy") }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C2" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C2" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C2" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A5" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A3:AT3" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A4:AT4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A5:AT5" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A4:AT4" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A4:AT4" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A4:AT4" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A5:AT5" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A5:AT5" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A5:AT5" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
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
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4" }, null, null, null), null, "Value", new object[1] { array2[num] }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
				num++;
			}
			while (num <= 46);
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
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "5" }, null, null, null), null, "Value", new object[1] { array3[num] }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "5" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "5" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "5" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "5" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
				num++;
			}
			while (num <= 46);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "K4:M4" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "N4:P4" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "G4:H4" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "Q4:U4" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "AI4:AO4" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			num = 3;
			do
			{
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4:" + array[num] + "5" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				num++;
			}
			while (num <= 10);
			num = 22;
			do
			{
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4:" + array[num] + "5" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				num++;
			}
			while (num <= 34);
			num = 42;
			do
			{
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4:" + array[num] + "5" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				num++;
			}
			while (num <= 42);
			num = 44;
			do
			{
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4:" + array[num] + "5" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				num++;
			}
			while (num <= 46);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Rows", new object[1] { 4 }, null, null, null), null, "RowHeight", new object[1] { 15 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "F:G" }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "I:AT" }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
			num = 6;
			DataTable dataTable = myPayslipDSGrid.Tables["RPPayslip"];
			sqlCommand.Connection = sqlConnection;
			sqlConnection.Open();
			sqlCommand.CommandText = "SELECT code, last_name, first_name, middle_name, suffix, alias, department, atm_no FROM (SELECT Employee.code, Employee.last_name, Employee.first_name, Employee.middle_name, Employee.suffix, Employee.alias, (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE employee_code = Employee.code AND [date]  <='" + Conversions.ToString(datSetEnd) + "' ORDER BY [date] DESC) AS department, atm_no FROM Payslip_Detail INNER JOIN Employee ON Payslip_Detail.employee_code = Employee.code WHERE payslip_no = " + lblFormNumber.Text.Trim() + ") AS Employee ORDER BY department ASC, last_name ASC, first_name ASC, middle_name ASC, suffix ASC";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				do
				{
					text = "";
					text3 = "N";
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
					num28 = 0m;
					num29 = 0m;
					num27 = 0m;
					num30 = 0m;
					num31 = 0m;
					num32 = 0m;
					num33 = 0m;
					num34 = 0m;
					num35 = 0m;
					num36 = 0m;
					num38 = 0m;
					num37 = 0m;
					num39 = 0m;
					num40 = 0m;
					num41 = 0m;
					num42 = 0m;
					num3 = 0m;
					text2 = "";
					flag = false;
					num2++;
					DataRow[] array13 = dataTable.Select(Conversions.ToString(Operators.ConcatenateObject("employee_code = ", sqlDataReader.GetValue(0))), "salary_rate ASC, salary_rate_type ASC");
					foreach (DataRow dataRow in array13)
					{
						if (!flag)
						{
							flag = true;
							num3 = Conversions.ToDecimal(dataRow["salary_rate"]);
							text2 = Conversions.ToString(dataRow["salary_rate_type"]);
						}
						if (Conversions.ToBoolean(Operators.NotObject(Operators.AndObject(Operators.CompareObjectEqual(num3, dataRow["salary_rate"], TextCompare: false), Operators.CompareObjectEqual(text2, dataRow["salary_rate_type"], TextCompare: false)))))
						{
							if (!((decimal.Compare(num3, 0m) == 0) & (Operators.CompareString(text2, "", TextCompare: false) == 0)))
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num2 }, null, null, OptimisticSet: false, RValueBase: true);
								text = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))));
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader.GetValue(6) }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[4] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Replace(Conversions.ToString(sqlDataReader.GetValue(7)), "-", "") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[5] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader.GetValue(5) }, null, null, OptimisticSet: false, RValueBase: true);
								decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num5, num6), num14), num15), num16), num17), num18);
								decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num19, num21), num22), num23), num24), num25), num28), num29);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[6] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(decimal.Divide(num4, 8m), "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[7] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num3 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text2 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[9] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num5, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num6, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[11] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num8, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[12] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num9, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[13] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num10, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[14] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num11, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[15] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num12, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[16] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num13, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[17] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num14, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[18] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num15, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[19] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num16, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[20] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num17, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[21] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num18, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[22] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num7, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[23] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":V" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[24] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num19 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[25] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(decimal.Divide(num20, 8m), "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[26] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num21 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[27] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num22 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[28] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num23 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[29] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num24 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[30] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num25 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[31] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num26 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[32] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num28 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[33] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num29 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[34] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(Z" + Conversions.ToString(num) + ":AG" + Conversions.ToString(num) + ",X" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[35] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num27 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[36] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num30 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[37] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num31 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[38] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num32 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[39] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num33 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[40] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num34 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[41] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num35 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[42] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":V" + Conversions.ToString(num) + ",X" + Conversions.ToString(num) + ",Z" + Conversions.ToString(num) + ":AG" + Conversions.ToString(num) + ")-SUM(AI" + Conversions.ToString(num) + ":AO" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[43] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num36 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[44] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num37 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[45] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { decimal.Add(decimal.Subtract(decimal.Subtract(decimal.Add(num38, num41), num42), num39), num40) }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[46] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":V" + Conversions.ToString(num) + ",X" + Conversions.ToString(num) + ",Z" + Conversions.ToString(num) + ":AG" + Conversions.ToString(num) + ")-SUM(AI" + Conversions.ToString(num) + ":AO" + Conversions.ToString(num) + ") -AQ" + Conversions.ToString(num) + "+AR" + Conversions.ToString(num) + "+AS" + Conversions.ToString(num) }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
								int num43 = 1;
								do
								{
									NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num43] + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
									num43++;
								}
								while (num43 <= 46);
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
								num28 = 0m;
								num29 = 0m;
								num27 = 0m;
								num30 = 0m;
								num31 = 0m;
								num32 = 0m;
								num33 = 0m;
								num34 = 0m;
								num35 = 0m;
								num36 = 0m;
								num38 = 0m;
								num37 = 0m;
								num39 = 0m;
								num40 = 0m;
								num41 = 0m;
								num42 = 0m;
							}
							num3 = Conversions.ToDecimal(dataRow["salary_rate"]);
							text2 = Conversions.ToString(dataRow["salary_rate_type"]);
						}
						object left = dataRow["payroll_type"];
						if (Operators.ConditionalCompareObjectEqual(left, "PA", TextCompare: false))
						{
							object left2 = dataRow["day_type_code"];
							if (Operators.ConditionalCompareObjectEqual(left2, 1, TextCompare: false))
							{
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["hour_attendance"]));
								num5 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num5, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 2, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 34, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 41, TextCompare: false))))
							{
								num15 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num15, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 3, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 5, TextCompare: false))))
							{
								num16 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num16, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 4, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 6, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 7, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 8, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 33, TextCompare: false))))
							{
								num17 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num17, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 9, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 16, TextCompare: false))) || (Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 35, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 36, TextCompare: false))) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 42, TextCompare: false))))
							{
								num14 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num14, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 17, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 32, TextCompare: false))) || (Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 37, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 40, TextCompare: false))) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 43, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 44, TextCompare: false))))
							{
								num18 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num18, dataRow["amount"]), dataRow["mwe_amount"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "PAE", TextCompare: false))
						{
							num19 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num19, dataRow["cola"]), dataRow["mwe_cola"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "PAI", TextCompare: false))
						{
							num6 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num6, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "PAO", TextCompare: false))
						{
							num7 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num7, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "PL", TextCompare: false))
						{
							num20 = Conversions.ToDecimal(Operators.AddObject(num20, dataRow["hour_attendance"]));
							num21 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num21, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "D", TextCompare: false))
						{
							num22 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num22, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "TP", TextCompare: false))
						{
							object left3 = dataRow["trip_type_code"];
							if (Operators.ConditionalCompareObjectEqual(left3, 1, TextCompare: false))
							{
								num10 = new decimal(Convert.ToDouble(num10) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 2, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 4, TextCompare: false))))
							{
								num8 = new decimal(Convert.ToDouble(num8) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 3, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 5, TextCompare: false))))
							{
								num9 = new decimal(Convert.ToDouble(num9) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "TPN", TextCompare: false))
						{
							object left4 = dataRow["trip_type_code"];
							if (Operators.ConditionalCompareObjectEqual(left4, 1, TextCompare: false))
							{
								num13 = new decimal(Convert.ToDouble(num13) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left4, 2, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left4, 4, TextCompare: false))))
							{
								num11 = new decimal(Convert.ToDouble(num11) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left4, 3, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left4, 5, TextCompare: false))))
							{
								num12 = new decimal(Convert.ToDouble(num12) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "B", TextCompare: false))
						{
							num23 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num23, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "F", TextCompare: false))
						{
							num24 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num24, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "SEP", TextCompare: false))
						{
							if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 3, TextCompare: false))
							{
								num29 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num29, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else
							{
								num28 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num28, dataRow["amount"]), dataRow["mwe_amount"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "I", TextCompare: false))
						{
							num27 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num27, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "DEC", TextCompare: false))
						{
							if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 1, TextCompare: false))
							{
								num30 = Conversions.ToDecimal(Operators.AddObject(num30, dataRow["amount"]));
							}
							else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 2, TextCompare: false))
							{
								num31 = Conversions.ToDecimal(Operators.AddObject(num31, dataRow["amount"]));
							}
							else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 3, TextCompare: false))
							{
								num32 = Conversions.ToDecimal(Operators.AddObject(num32, dataRow["amount"]));
							}
							else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 4, TextCompare: false))
							{
								num33 = Conversions.ToDecimal(Operators.AddObject(num33, dataRow["amount"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "SIL", TextCompare: false))
						{
							num25 = Conversions.ToDecimal(Operators.AddObject(num25, dataRow["amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "13", TextCompare: false))
						{
							num26 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num26, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "LP", TextCompare: false))
						{
							num34 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num34, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "LS", TextCompare: false))
						{
							num35 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num35, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "LC", TextCompare: false))
						{
							num36 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num36, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "A", TextCompare: false))
						{
							num38 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num38, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "BUO", TextCompare: false))
						{
							num37 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num37, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "AWT", TextCompare: false))
						{
							num39 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num39, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "MLE", TextCompare: false))
						{
							num38 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num38, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "DWT", TextCompare: false))
						{
							num40 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num40, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "A13", TextCompare: false))
						{
							num41 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num41, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "D13", TextCompare: false))
						{
							num42 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num42, dataRow["amount"]), dataRow["mwe_amount"]));
						}
					}
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num2 }, null, null, OptimisticSet: false, RValueBase: true);
					text = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))));
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text }, null, null, OptimisticSet: false, RValueBase: true);
					if (Operators.CompareString(text3, "Y", TextCompare: false) == 0)
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 3 }, null, null, OptimisticSet: false, RValueBase: true);
					}
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader.GetValue(6) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[4] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Replace(Conversions.ToString(sqlDataReader.GetValue(7)), "-", "") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[5] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader.GetValue(5) }, null, null, OptimisticSet: false, RValueBase: true);
					decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num5, num6), num14), num15), num16), num17), num18);
					decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num19, num21), num22), num23), num24), num25), num28), num29);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[6] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(decimal.Divide(num4, 8m), "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[7] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num3 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text2 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[9] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num5, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num6, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[11] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num8, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[12] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num9, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[13] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num10, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[14] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num11, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[15] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num12, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[16] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num13, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[17] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num14, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[18] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num15, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[19] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num16, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[20] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num17, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[21] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num18, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[22] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num7, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[23] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":V" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[24] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num19 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[25] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(decimal.Divide(num20, 8m), "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[26] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num21 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[27] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num22 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[28] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num23 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[29] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num24 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[30] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num25 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[31] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num26 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[32] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num28 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[33] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num29 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[34] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(Z" + Conversions.ToString(num) + ":AG" + Conversions.ToString(num) + ",X" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[35] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num27 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[36] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num30 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[37] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num31 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[38] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num32 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[39] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num33 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[40] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num34 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[41] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num35 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[42] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":V" + Conversions.ToString(num) + ",X" + Conversions.ToString(num) + ",Z" + Conversions.ToString(num) + ":AG" + Conversions.ToString(num) + ")-SUM(AI" + Conversions.ToString(num) + ":AO" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[43] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num36 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[44] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num37 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[45] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { decimal.Add(decimal.Subtract(decimal.Subtract(decimal.Add(num38, num41), num42), num39), num40) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[46] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":V" + Conversions.ToString(num) + ",X" + Conversions.ToString(num) + ",Z" + Conversions.ToString(num) + ":AG" + Conversions.ToString(num) + ")-SUM(AI" + Conversions.ToString(num) + ":AO" + Conversions.ToString(num) + ") -AQ" + Conversions.ToString(num) + "+AR" + Conversions.ToString(num) + "+AS" + Conversions.ToString(num) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					int num44 = 1;
					do
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num44] + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
						num44++;
					}
					while (num44 <= 46);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":AT" + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					num++;
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "I" + Conversions.ToString(num) + ":AT" + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlDouble }, null, null, OptimisticSet: false, RValueBase: true);
			num++;
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { "TOTAL" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":H" + Conversions.ToString(num) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":AT" + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 11 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":AT" + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			int num45 = 9;
			do
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num45] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(" + array[num45] + "6:" + array[num45] + Conversions.ToString(num - 1) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
				num45++;
			}
			while (num45 <= 46);
			if (Operators.CompareString(strTripFeatureON, "N", TextCompare: false) == 0)
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Columns", new object[1] { "K:P" }, null, null, null), null, "EntireColumn", new object[0], null, null, null), null, "Hidden", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			}
			if (Operators.CompareString(strBenefitUOON, "N", TextCompare: false) == 0)
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Columns", new object[1] { "AR" }, null, null, null), null, "Hidden", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			}
			if (Operators.CompareString(strHMOON, "N", TextCompare: false) == 0)
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Columns", new object[1] { "AI" }, null, null, null), null, "Hidden", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			}
			ccTextBox ccTextBox2;
			if (optExcludeAdjustment.Checked)
			{
				object instance5 = objectValue2;
				object[] array14 = new object[1] { (ccTextBox2 = txtFilePath).Text };
				array8 = array14;
				bool[] array15 = new bool[1] { true };
				array10 = array15;
				NewLateBinding.LateCall(instance5, null, "SaveAs", array14, null, null, array15, IgnoreReturn: true);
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
			int num46 = 0;
			int num47 = 0;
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
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A1" }, null, null, null), null, "Value", new object[1] { "PAYSLIP SUMMARY NO. : " + lblFormNumber.Text.Trim() }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 10 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A2:B2" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A2" }, null, null, null), null, "Value", new object[1] { modFunctions.GetCompanyName() }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A2" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A2" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A2" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			int num48 = 0;
			sqlCommand.Connection = sqlConnection;
			sqlConnection.Open();
			sqlCommand.CommandText = "SELECT claim_date, from_date, to_date FROM Payslip WHERE payslip_no = " + lblFormNumber.Text.Trim();
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				dateTime = Conversions.ToDate(sqlDataReader.GetValue(0));
				dateTime2 = Conversions.ToDate(sqlDataReader.GetValue(1));
				dateTime3 = Conversions.ToDate(sqlDataReader.GetValue(2));
			}
			sqlDataReader.Close();
			num = 1;
			do
			{
				object instance6 = objectValue4;
				object[] array16 = new object[1] { num };
				array8 = array16;
				bool[] array17 = new bool[1] { true };
				array10 = array17;
				object instance7 = NewLateBinding.LateGet(instance6, null, "Columns", array16, null, null, array17);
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
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				do
				{
					num46++;
					num47 = num46 + 3;
					object instance8 = objectValue4;
					object[] array18 = new object[1] { num47 };
					array8 = array18;
					bool[] array19 = new bool[1] { true };
					array10 = array19;
					object instance9 = NewLateBinding.LateGet(instance8, null, "Columns", array18, null, null, array19);
					if (array10[0])
					{
						num47 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array8[0]), typeof(int));
					}
					NewLateBinding.LateSetComplex(instance9, null, "ColumnWidth", new object[1] { 14 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + "4" }, null, null, null), null, "Value", new object[1] { NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(0) }, null, null, null) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + "4" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + "4" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + "4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + "4" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + "5" }, null, null, null), null, "Value", new object[1] { NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(1) }, null, null, null) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + "5" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + "5" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + "5" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + "5" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
					if (Operators.ConditionalCompareObjectEqual(sqlDataReader.GetValue(0), 8, TextCompare: false))
					{
						num46++;
						num47 = num46 + 3;
						object instance10 = objectValue4;
						object[] array20 = new object[1] { num47 };
						array8 = array20;
						bool[] array21 = new bool[1] { true };
						array10 = array21;
						object instance11 = NewLateBinding.LateGet(instance10, null, "Columns", array20, null, null, array21);
						if (array10[0])
						{
							num47 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array8[0]), typeof(int));
						}
						NewLateBinding.LateSetComplex(instance11, null, "ColumnWidth", new object[1] { 14 }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + "4" }, null, null, null), null, "Value", new object[1] { 9 }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + "4" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + "4" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + "4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + "4" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + "5" }, null, null, null), null, "Value", new object[1] { "RETURN CONTRIBUTION" }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + "5" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + "5" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + "5" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + "5" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
					}
				}
				while (sqlDataReader.Read());
				num46++;
				num47 = num46 + 3;
				object instance12 = objectValue4;
				object[] array22 = new object[1] { num47 };
				array8 = array22;
				bool[] array23 = new bool[1] { true };
				array10 = array23;
				object instance13 = NewLateBinding.LateGet(instance12, null, "Columns", array22, null, null, array23);
				if (array10[0])
				{
					num47 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array8[0]), typeof(int));
				}
				NewLateBinding.LateSetComplex(instance13, null, "ColumnWidth", new object[1] { 14 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + "4" }, null, null, null), null, "Value", new object[1] { 9 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + "4" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + "4" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + "4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + "4" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + "5" }, null, null, null), null, "Value", new object[1] { "ADVANCE 13TH MONTH PAY" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + "5" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + "5" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + "5" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + "5" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
				num48 = num47;
			}
			else
			{
				num46 = 0;
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "C1:AL1" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "C1" }, null, null, null), null, "Value", new object[1] { "CLAIM DATE : " + Strings.Format(dateTime, "MM/dd/yyyy") }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "C1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "C1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "C1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "C2:AL2" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "C2" }, null, null, null), null, "Value", new object[1] { "DATE : " + Strings.Format(dateTime2, "MM/dd/yyyy") + " - " + Strings.Format(dateTime3, "MM/dd/yyyy") }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "C2" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "C2" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "C2" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A5" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A3:" + array[num47] + "3" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A4:" + array[num47] + "4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A5:" + array[num47] + "5" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A4:" + array[num47] + "4" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A4:" + array[num47] + "4" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A4:" + array[num47] + "4" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A5:" + array[num47] + "5" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A5:" + array[num47] + "5" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A5:" + array[num47] + "5" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			SqlConnection sqlConnection2 = new SqlConnection(modVariable.strConnection);
			SqlCommand sqlCommand2 = new SqlCommand();
			int num49 = 0;
			bool flag2 = false;
			sqlCommand.Connection = sqlConnection;
			sqlConnection.Open();
			sqlCommand2.Connection = sqlConnection2;
			sqlConnection2.Open();
			DataTable dataTable2 = myPayslipDSGrid.Tables["RPPayslip"];
			sqlCommand.CommandText = "SELECT code, last_name, first_name, middle_name, suffix, alias, department, atm_no FROM (SELECT Employee.code, Employee.last_name, Employee.first_name, Employee.middle_name, Employee.suffix, Employee.alias, (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE employee_code = Employee.code AND [date]  <='" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' ORDER BY [date] DESC) AS department, atm_no FROM Payslip_Detail INNER JOIN Employee ON Payslip_Detail.employee_code = Employee.code WHERE payslip_no = " + lblFormNumber.Text.Trim() + ") AS Employee ORDER BY department ASC, last_name ASC, first_name ASC, middle_name ASC, suffix ASC";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				num = 6;
				num2 = 1;
				do
				{
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[1] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num2 }, null, null, OptimisticSet: false, RValueBase: true);
					text = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))));
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[3] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader.GetValue(6) }, null, null, OptimisticSet: false, RValueBase: true);
					sqlCommand2.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT Payroll_Adjustment.adjustment_code, SUM(AMOUNT) AS amount FROM Payroll INNER JOIN Payroll_Adjustment INNER JOIN Adjustment ON Payroll_Adjustment.adjustment_code = Adjustment.code ON Payroll.ref_code = Payroll_Adjustment.ref_code WHERE employee_code = ", sqlDataReader.GetValue(0)), " AND (Adjustment.type = 'O' OR Adjustment.type = 'C') AND Payroll_Adjustment.date_day BETWEEN '"), Strings.Format(datSetBegin, "MM/dd/yyyy")), "' AND '"), Strings.Format(datSetEnd, "MM/dd/yyyy")), "' GROUP BY Payroll_Adjustment.adjustment_code "));
					SqlDataReader sqlDataReader2 = sqlCommand2.ExecuteReader();
					if (sqlDataReader2.Read())
					{
						do
						{
							num49 = 4;
							flag2 = false;
							do
							{
								if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num49] + Conversions.ToString(4) }, null, null, null), null, "Value", new object[0], null, null, null), sqlDataReader2.GetValue(0), TextCompare: false))
								{
									NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num49] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader2.GetValue(1) }, null, null, OptimisticSet: false, RValueBase: true);
									NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num49] + Conversions.ToString(num) }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
									flag2 = true;
								}
								num49++;
							}
							while (!flag2);
						}
						while (sqlDataReader2.Read());
					}
					sqlDataReader2.Close();
					DataRow[] array24 = dataTable2.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("employee_code = ", sqlDataReader.GetValue(0)), " AND payroll_type = 'A' AND detail_code = "), 9)), "");
					foreach (DataRow dataRow2 in array24)
					{
						num49 = 5;
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num49] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { dataRow2["amount"] }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num49] + Conversions.ToString(num) }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
					}
					DataRow[] array25 = dataTable2.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("employee_code = ", sqlDataReader.GetValue(0)), " AND payroll_type = 'A13' AND detail_code = "), 5)), "");
					foreach (DataRow dataRow2 in array25)
					{
						num49 = num48;
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num49] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { dataRow2["amount"] }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num49] + Conversions.ToString(num) }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
					}
					DataRow[] array26 = dataTable2.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("employee_code = ", sqlDataReader.GetValue(0)), " AND payroll_type = 'D13' AND detail_code = "), 1)), "");
					foreach (DataRow dataRow2 in array26)
					{
						num49 = num48;
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num49] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Operators.SubtractObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num49] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[0], null, null, null), dataRow2["amount"]) }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num49] + Conversions.ToString(num) }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
					}
					num2++;
					num++;
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			sqlConnection2.Close();
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "D" + Conversions.ToString(num) + ":" + array[num47] + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlDouble }, null, null, OptimisticSet: false, RValueBase: true);
			num++;
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A" + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { "TOTAL" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":" + array[num47] + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 11 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":" + array[num47] + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			int num50 = num47;
			for (int m = 4; m <= num50; m++)
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[m] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(" + array[m] + "6:" + array[m] + Conversions.ToString(num - 2) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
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

	private void ExcelConvertPayrollATMAUB()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		int num = 0;
		string[] array = new string[40]
		{
			"", "A", "B", "C", "D", "E", "F", "G", "H", "I",
			"J", "K", "L", "M", "N", "O", "P", "Q", "R", "S",
			"T", "U", "V", "W", "X", "Y", "Z", "AA", "AB", "AC",
			"AD", "AE", "AF", "AG", "AH", "AI", "AJ", "AK", "AL", "AM"
		};
		string[] array2 = new string[41]
		{
			"", "NO.", "NAME OF EMPLOYEE", "DEPARTMENT", "ATM NO.", "ALIAS", "HR. OF WORK", "RATE", "", "TOTAL REGULAR WAGE",
			"ADJ. BASIC", "OVERTIME", "", "", "", "", "ADJ. OT", "TOTAL BASIC & OT AMOUNT", "COLA", "HR. OF LEAVE",
			"LEAVE", "DE MINIMIS BENEFIT", "OTHER BENEFIT", "OTHER FORM OF COMPENSATION", "SIL", "13TH MONTH PAY", "SEPARATION PAY", "RETIREMENT PAY", "TOTAL BENEFIT AMOUNT", "DEDUCTION",
			"", "", "", "", "", "", "", "TOTAL AMOUNT", "DEDUCTION", "ADJUSTMENT",
			"NET AMOUNT"
		};
		_ = new string[40]
		{
			"", "", "", "", "", "", "", "", "", "",
			"", "OT", "RD", "SPH", "LH", "ND", "", "", "", "",
			"", "", "", "", "", "", "", "", "", "HMO",
			"PAGIBIG", "PHILHEALTH", "SSS", "TAX WITHHELD", "PAG-IBIG LOAN", "SSS LOAN", "", "COMPANY LOAN", "", ""
		};
		double[] array3 = new double[41]
		{
			0.0, 4.0, 35.0, 15.0, 12.0, 10.0, 8.0, 10.0, 2.5, 10.0,
			9.0, 9.0, 9.0, 9.0, 9.0, 9.0, 10.0, 10.0, 7.0, 8.0,
			10.0, 10.0, 10.0, 15.0, 10.0, 12.0, 12.0, 12.0, 12.0, 9.0,
			10.0, 9.0, 9.0, 9.0, 9.0, 9.0, 9.0, 12.0, 10.0, 12.0,
			15.0
		};
		_ = new string[38]
		{
			"", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT", "RIGHT", "RIGHT", "MIDDLE", "LEFT",
			"MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT",
			"MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "LEFT", "LEFT", "LEFT", "LEFT",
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
		string text3 = "N";
		object objectValue = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Excel.Application"));
		object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Workbooks", new object[0], null, null, null), null, "Add", new object[0], null, null, null));
		object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "Worksheets", new object[1] { 1 }, null, null, null));
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT claim_date, from_date, to_date FROM Payslip_13th WHERE payslip_no = " + lblFormNumber.Text.Trim();
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			Conversions.ToDate(sqlDataReader.GetValue(0));
			Conversions.ToDate(sqlDataReader.GetValue(1));
			Conversions.ToDate(sqlDataReader.GetValue(2));
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		num = 1;
		checked
		{
			object[] array5;
			bool[] array7;
			do
			{
				object instance = objectValue3;
				object[] array4 = new object[1] { num };
				array5 = array4;
				bool[] array6 = new bool[1] { true };
				array7 = array6;
				object instance2 = NewLateBinding.LateGet(instance, null, "Columns", array4, null, null, array6);
				if (array7[0])
				{
					num = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array5[0]), typeof(int));
				}
				NewLateBinding.LateSetComplex(instance2, null, "ColumnWidth", new object[1] { array3[num] }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4" }, null, null, null), null, "Value", new object[1] { array2[num] }, null, null, OptimisticSet: false, RValueBase: true);
				num++;
			}
			while (num <= 38);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "F:G" }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "I:AM" }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
			num = 6;
			DataTable dataTable = myPayslipDSGrid.Tables["RPPayslip"];
			sqlCommand.Connection = sqlConnection;
			sqlConnection.Open();
			sqlCommand.CommandText = "SELECT code, last_name, first_name, middle_name, suffix, alias, department, company_id FROM (SELECT Employee.code, Employee.last_name, Employee.first_name, Employee.middle_name, Employee.suffix, Employee.alias, (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE employee_code = Employee.code AND [date]  <='" + Conversions.ToString(datSetEnd) + "' ORDER BY [date] DESC) AS department, company_id FROM Payslip_13th_Detail INNER JOIN Employee ON Payslip_13th_Detail.employee_code = Employee.code WHERE payslip_no = " + lblFormNumber.Text.Trim() + ") AS Employee ORDER BY department ASC, last_name ASC, first_name ASC, middle_name ASC, suffix ASC";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				do
				{
					text = "";
					text3 = "N";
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
					num39 = 0m;
					num40 = 0m;
					num41 = 0m;
					num3 = 0m;
					text2 = "";
					flag = false;
					num2++;
					DataRow[] array8 = dataTable.Select(Conversions.ToString(Operators.ConcatenateObject("employee_code = ", sqlDataReader.GetValue(0))), "salary_rate ASC, salary_rate_type ASC");
					foreach (DataRow dataRow in array8)
					{
						if (!flag)
						{
							flag = true;
							num3 = Conversions.ToDecimal(dataRow["salary_rate"]);
							text2 = Conversions.ToString(dataRow["salary_rate_type"]);
						}
						if (Conversions.ToBoolean(Operators.NotObject(Operators.AndObject(Operators.CompareObjectEqual(num3, dataRow["salary_rate"], TextCompare: false), Operators.CompareObjectEqual(text2, dataRow["salary_rate_type"], TextCompare: false)))))
						{
							if (!((decimal.Compare(num3, 0m) == 0) & (Operators.CompareString(text2, "", TextCompare: false) == 0)))
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num2 }, null, null, OptimisticSet: false, RValueBase: true);
								text = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))));
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader.GetValue(6) }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[4] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Replace(Conversions.ToString(sqlDataReader.GetValue(7)), "-", "") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[5] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader.GetValue(5) }, null, null, OptimisticSet: false, RValueBase: true);
								if (Operators.CompareString(strTripFeatureON, "Y", TextCompare: false) == 0)
								{
									num5 = decimal.Add(decimal.Add(decimal.Add(num5, num10), num8), num9);
									num14 = decimal.Add(decimal.Add(decimal.Add(num14, num13), num11), num12);
								}
								decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num5, num6), num14), num15), num16), num17), num18);
								decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num19, num21), num22), num23), num24), num25), num27), num28);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[6] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num4 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[7] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num3 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text2 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[9] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num5, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num6, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[11] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num14, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[12] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num15, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[13] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num16, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[14] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num17, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[15] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num18, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[16] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num7, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[17] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[18] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num19 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[19] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num20 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[20] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num21 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[21] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num22 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[22] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num23 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[23] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num24 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[24] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num25 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[25] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num26 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[26] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num27 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[27] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num28 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[28] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ",Q" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[29] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num29 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[30] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num30 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[31] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num31 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[32] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num32 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[33] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num33 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[34] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num34 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[35] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num35 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[36] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ")-SUM(AC" + Conversions.ToString(num) + ":AI" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[37] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num36 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[38] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { decimal.Add(decimal.Subtract(decimal.Subtract(decimal.Add(num37, num40), num41), num38), num39) }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[39] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ")-SUM(AC" + Conversions.ToString(num) + ":AI" + Conversions.ToString(num) + ") -AK" + Conversions.ToString(num) + "+AL" + Conversions.ToString(num) }, null, null, OptimisticSet: false, RValueBase: true);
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
								num39 = 0m;
								num40 = 0m;
								num41 = 0m;
							}
							num3 = Conversions.ToDecimal(dataRow["salary_rate"]);
							text2 = Conversions.ToString(dataRow["salary_rate_type"]);
						}
						object left = dataRow["payroll_type"];
						if (Operators.ConditionalCompareObjectEqual(left, "PA", TextCompare: false))
						{
							object left2 = dataRow["day_type_code"];
							if (Operators.ConditionalCompareObjectEqual(left2, 1, TextCompare: false))
							{
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["hour_attendance"]));
								num5 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num5, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 2, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 34, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 41, TextCompare: false))))
							{
								num15 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num15, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 3, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 5, TextCompare: false))))
							{
								num16 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num16, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 4, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 6, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 7, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 8, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 33, TextCompare: false))))
							{
								num17 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num17, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 9, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 16, TextCompare: false))) || (Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 35, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 36, TextCompare: false))) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 42, TextCompare: false))))
							{
								num14 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num14, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 17, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 32, TextCompare: false))) || (Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 37, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 40, TextCompare: false))) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 43, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 44, TextCompare: false))))
							{
								num18 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num18, dataRow["amount"]), dataRow["mwe_amount"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "PAE", TextCompare: false))
						{
							num19 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num19, dataRow["cola"]), dataRow["mwe_cola"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "PAI", TextCompare: false))
						{
							num6 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num6, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "PAO", TextCompare: false))
						{
							num7 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num7, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "PL", TextCompare: false))
						{
							num20 = Conversions.ToDecimal(Operators.AddObject(num20, dataRow["hour_attendance"]));
							num21 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num21, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "D", TextCompare: false))
						{
							num22 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num22, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "TP", TextCompare: false))
						{
							num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["hour_attendance"]));
							object left3 = dataRow["trip_type_code"];
							if (Operators.ConditionalCompareObjectEqual(left3, 1, TextCompare: false))
							{
								num10 = new decimal(Convert.ToDouble(num10) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, Operators.DivideObject(dataRow["hour_attendance"], 8)));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 2, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 4, TextCompare: false))))
							{
								num8 = new decimal(Convert.ToDouble(num8) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["hour_attendance"]));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 3, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 5, TextCompare: false))))
							{
								num9 = new decimal(Convert.ToDouble(num9) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["hour_attendance"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "TPN", TextCompare: false))
						{
							object left4 = dataRow["trip_type_code"];
							if (Operators.ConditionalCompareObjectEqual(left4, 1, TextCompare: false))
							{
								num13 = new decimal(Convert.ToDouble(num13) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, Operators.DivideObject(dataRow["hour_attendance"], 8)));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left4, 2, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left4, 4, TextCompare: false))))
							{
								num11 = new decimal(Convert.ToDouble(num11) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["hour_attendance"]));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left4, 3, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left4, 5, TextCompare: false))))
							{
								num12 = new decimal(Convert.ToDouble(num12) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["hour_attendance"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "B", TextCompare: false))
						{
							num23 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num23, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "F", TextCompare: false))
						{
							num24 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num24, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "SEP", TextCompare: false))
						{
							if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 3, TextCompare: false))
							{
								num28 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num28, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else
							{
								num27 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num27, dataRow["amount"]), dataRow["mwe_amount"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "I", TextCompare: false))
						{
							num29 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num29, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "DEC", TextCompare: false))
						{
							if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 1, TextCompare: false))
							{
								num30 = Conversions.ToDecimal(Operators.AddObject(num30, dataRow["amount"]));
							}
							else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 2, TextCompare: false))
							{
								num31 = Conversions.ToDecimal(Operators.AddObject(num31, dataRow["amount"]));
							}
							else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 3, TextCompare: false))
							{
								num32 = Conversions.ToDecimal(Operators.AddObject(num32, dataRow["amount"]));
							}
							else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 4, TextCompare: false))
							{
								num33 = Conversions.ToDecimal(Operators.AddObject(num33, dataRow["amount"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "SIL", TextCompare: false))
						{
							num25 = Conversions.ToDecimal(Operators.AddObject(num25, dataRow["amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "13", TextCompare: false))
						{
							num26 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num26, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "LP", TextCompare: false))
						{
							num34 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num34, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "LS", TextCompare: false))
						{
							num35 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num35, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "LC", TextCompare: false))
						{
							num36 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num36, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "A", TextCompare: false))
						{
							num37 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num37, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "BUO", TextCompare: false))
						{
							num37 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num37, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "AWT", TextCompare: false))
						{
							num38 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num38, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "MLE", TextCompare: false))
						{
							num37 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num37, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "DWT", TextCompare: false))
						{
							num39 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num39, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "A13", TextCompare: false))
						{
							num40 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num40, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "D13", TextCompare: false))
						{
							num41 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num41, dataRow["amount"]), dataRow["mwe_amount"]));
						}
					}
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num2 }, null, null, OptimisticSet: false, RValueBase: true);
					text = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))));
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text }, null, null, OptimisticSet: false, RValueBase: true);
					if (Operators.CompareString(text3, "Y", TextCompare: false) == 0)
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 3 }, null, null, OptimisticSet: false, RValueBase: true);
					}
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader.GetValue(6) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[4] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Replace(Conversions.ToString(sqlDataReader.GetValue(7)), "-", "") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[5] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader.GetValue(5) }, null, null, OptimisticSet: false, RValueBase: true);
					if (Operators.CompareString(strTripFeatureON, "Y", TextCompare: false) == 0)
					{
						num5 = decimal.Add(decimal.Add(decimal.Add(num5, num10), num8), num9);
						num14 = decimal.Add(decimal.Add(decimal.Add(num14, num13), num11), num12);
					}
					decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num5, num6), num14), num15), num16), num17), num18);
					decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num19, num21), num22), num23), num24), num25), num27), num28);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[6] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num4 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[7] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num3 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text2 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[9] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num5, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num6, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[11] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num14, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[12] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num15, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[13] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num16, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[14] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num17, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[15] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num18, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[16] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num7, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[17] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[18] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num19 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[19] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num20 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[20] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num21 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[21] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num22 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[22] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num23 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[23] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num24 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[24] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num25 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[25] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num26 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[26] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num27 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[27] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num28 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[28] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[29] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num29 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[30] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num30 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[31] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num31 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[32] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num32 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[33] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num33 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[34] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num34 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[35] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num35 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[36] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ")-SUM(AC" + Conversions.ToString(num) + ":AI" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[37] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num36 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[38] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { decimal.Add(decimal.Subtract(decimal.Subtract(decimal.Add(num37, num40), num41), num38), num39) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[39] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ")-SUM(AC" + Conversions.ToString(num) + ":AI" + Conversions.ToString(num) + ") -AK" + Conversions.ToString(num) + "+AL" + Conversions.ToString(num) }, null, null, OptimisticSet: false, RValueBase: true);
					num++;
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "H" + Conversions.ToString(num) + ":AM" + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlDouble }, null, null, OptimisticSet: false, RValueBase: true);
			num++;
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { "TOTAL" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":I" + Conversions.ToString(num) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":AN" + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 11 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":AN" + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			int num42 = 9;
			do
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num42] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(" + array[num42] + "6:" + array[num42] + Conversions.ToString(num - 1) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
				num42++;
			}
			while (num42 <= 39);
			decimal num43 = 0m;
			string text4 = "";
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
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A1" }, null, null, null), null, "Value", new object[1] { "AUB NetPay Upload File" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A3" }, null, null, null), null, "Value", new object[1] { "Employee No" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "B3" }, null, null, null), null, "Value", new object[1] { "Name" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "C3" }, null, null, null), null, "Value", new object[1] { "Salary" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Columns", new object[1] { "A" }, null, null, null), null, "ColumnWidth", new object[1] { 10 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Columns", new object[1] { "B" }, null, null, null), null, "ColumnWidth", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Columns", new object[1] { "C" }, null, null, null), null, "ColumnWidth", new object[1] { 25 }, null, null, OptimisticSet: false, RValueBase: true);
			string text5 = "";
			string text6 = "";
			string text7 = "";
			string text8 = "";
			sqlCommand.Connection = sqlConnection;
			sqlConnection.Open();
			sqlCommand.CommandText = "SELECT code, last_name, first_name, middle_name, suffix, alias, department, atm_no FROM (SELECT Employee.code, Employee.last_name, Employee.first_name, Employee.middle_name, Employee.suffix, Employee.alias, (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE employee_code = Employee.code AND [date]  <='" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' ORDER BY [date] DESC) AS department, atm_no FROM Payslip_13th_Detail INNER JOIN Employee ON Payslip_13th_Detail.employee_code = Employee.code WHERE payslip_no = " + lblFormNumber.Text.Trim() + ") AS Employee ORDER BY department ASC, last_name ASC, first_name ASC, middle_name ASC, suffix ASC";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				num = 4;
				num2 = 6;
				do
				{
					num43 = 0m;
					text5 = Strings.Trim(Strings.Replace(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(1) }, null, null, null)), "Ñ", "N"));
					text6 = Strings.Trim(Strings.Replace(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(2) }, null, null, null)), "Ñ", "N"));
					text7 = Strings.Trim(Strings.Replace(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(3) }, null, null, null)), "Ñ", "N"));
					text8 = Strings.Trim(Strings.Replace(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(4) }, null, null, null)), "Ñ", "N"));
					text4 = Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(1) }, null, null, null))) + ", " + Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(2) }, null, null, null))) + " " + Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(3) }, null, null, null))) + " " + Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(4) }, null, null, null)));
					text4 = Strings.Trim(text4);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[1] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(7) }, null, null, null))) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text5 + ", " + text6 + " " + text7 + " " + text8 }, null, null, OptimisticSet: false, RValueBase: true);
					num43 = Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[39] + Conversions.ToString(num2) }, null, null, null), null, "Value", new object[0], null, null, null));
					object left5;
					do
					{
						Type typeFromHandle = typeof(Strings);
						object instance3;
						object[] array9 = new object[1] { NewLateBinding.LateGet(instance3 = NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num2 + 1) }, null, null, null), null, "Value", new object[0], null, null, null) };
						array5 = array9;
						bool[] array10 = new bool[1] { true };
						array7 = array10;
						left5 = NewLateBinding.LateGet(null, typeFromHandle, "UCase", array9, null, null, array10);
						if (array7[0])
						{
							NewLateBinding.LateSetComplex(instance3, null, "Value", new object[1] { array5[0] }, null, null, OptimisticSet: true, RValueBase: true);
						}
						if (Operators.ConditionalCompareObjectEqual(left5, Strings.UCase(text4), TextCompare: false))
						{
							num43 = Conversions.ToDecimal(Operators.AddObject(num43, NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[39] + Conversions.ToString(num2 + 1) }, null, null, null), null, "Value", new object[0], null, null, null)));
							num2++;
						}
						left5 = NewLateBinding.LateGet(null, typeof(Strings), "UCase", array5 = new object[1] { NewLateBinding.LateGet(instance3 = NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num2 + 1) }, null, null, null), null, "Value", new object[0], null, null, null) }, null, null, array7 = new bool[1] { true });
						if (array7[0])
						{
							NewLateBinding.LateSetComplex(instance3, null, "Value", new object[1] { array5[0] }, null, null, OptimisticSet: true, RValueBase: true);
						}
					}
					while (!Conversions.ToBoolean(Operators.NotObject(Operators.CompareObjectEqual(left5, Strings.UCase(text4), TextCompare: false))));
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[3] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num43 }, null, null, OptimisticSet: false, RValueBase: true);
					num2++;
					num++;
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			NewLateBinding.LateSet(objectValue4, null, "Name", new object[1] { "Sheet 1" }, null, null);
			NewLateBinding.LateSet(objectValue, null, "DisplayAlerts", new object[1] { false }, null, null);
			NewLateBinding.LateCall(objectValue3, null, "Delete", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateSet(objectValue, null, "DisplayAlerts", new object[1] { true }, null, null);
			ccTextBox ccTextBox2;
			NewLateBinding.LateCall(objectValue2, null, "SaveAs", array5 = new object[1] { (ccTextBox2 = txtFilePath).Text }, null, null, array7 = new bool[1] { true }, IgnoreReturn: true);
			if (array7[0])
			{
				ccTextBox2.Text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array5[0]), typeof(string));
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

	private void ExcelConvertPayrollATMBDO()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		int num = 0;
		string[] array = new string[40]
		{
			"", "A", "B", "C", "D", "E", "F", "G", "H", "I",
			"J", "K", "L", "M", "N", "O", "P", "Q", "R", "S",
			"T", "U", "V", "W", "X", "Y", "Z", "AA", "AB", "AC",
			"AD", "AE", "AF", "AG", "AH", "AI", "AJ", "AK", "AL", "AM"
		};
		string[] array2 = new string[41]
		{
			"", "NO.", "NAME OF EMPLOYEE", "DEPARTMENT", "ATM NO.", "ALIAS", "HR. OF WORK", "RATE", "", "TOTAL REGULAR WAGE",
			"ADJ. BASIC", "OVERTIME", "", "", "", "", "ADJ. OT", "TOTAL BASIC & OT AMOUNT", "COLA", "HR. OF LEAVE",
			"LEAVE", "DE MINIMIS BENEFIT", "OTHER BENEFIT", "OTHER FORM OF COMPENSATION", "SIL", "13TH MONTH PAY", "SEPARATION PAY", "RETIREMENT PAY", "TOTAL BENEFIT AMOUNT", "DEDUCTION",
			"", "", "", "", "", "", "", "TOTAL AMOUNT", "DEDUCTION", "ADJUSTMENT",
			"NET AMOUNT"
		};
		_ = new string[40]
		{
			"", "", "", "", "", "", "", "", "", "",
			"", "OT", "RD", "SPH", "LH", "ND", "", "", "", "",
			"", "", "", "", "", "", "", "", "", "HMO",
			"PAGIBIG", "PHILHEALTH", "SSS", "TAX WITHHELD", "PAG-IBIG LOAN", "SSS LOAN", "", "COMPANY LOAN", "", ""
		};
		double[] array3 = new double[41]
		{
			0.0, 4.0, 35.0, 15.0, 12.0, 10.0, 8.0, 10.0, 2.5, 10.0,
			9.0, 9.0, 9.0, 9.0, 9.0, 9.0, 10.0, 10.0, 7.0, 8.0,
			10.0, 10.0, 10.0, 15.0, 10.0, 12.0, 12.0, 12.0, 12.0, 9.0,
			10.0, 9.0, 9.0, 9.0, 9.0, 9.0, 9.0, 12.0, 10.0, 12.0,
			15.0
		};
		_ = new string[38]
		{
			"", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT", "RIGHT", "RIGHT", "MIDDLE", "LEFT",
			"MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT",
			"MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "LEFT", "LEFT", "LEFT", "LEFT",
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
		string text3 = "N";
		object objectValue = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Excel.Application"));
		object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Workbooks", new object[0], null, null, null), null, "Add", new object[0], null, null, null));
		object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "Worksheets", new object[1] { 1 }, null, null, null));
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT claim_date, from_date, to_date FROM Payslip WHERE payslip_no = " + lblFormNumber.Text.Trim();
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			Conversions.ToDate(sqlDataReader.GetValue(0));
			Conversions.ToDate(sqlDataReader.GetValue(1));
			Conversions.ToDate(sqlDataReader.GetValue(2));
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		num = 1;
		checked
		{
			object[] array5;
			bool[] array7;
			do
			{
				object instance = objectValue3;
				object[] array4 = new object[1] { num };
				array5 = array4;
				bool[] array6 = new bool[1] { true };
				array7 = array6;
				object instance2 = NewLateBinding.LateGet(instance, null, "Columns", array4, null, null, array6);
				if (array7[0])
				{
					num = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array5[0]), typeof(int));
				}
				NewLateBinding.LateSetComplex(instance2, null, "ColumnWidth", new object[1] { array3[num] }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4" }, null, null, null), null, "Value", new object[1] { array2[num] }, null, null, OptimisticSet: false, RValueBase: true);
				num++;
			}
			while (num <= 38);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "F:G" }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "I:AM" }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
			num = 6;
			DataTable dataTable = myPayslipDSGrid.Tables["RPPayslip"];
			sqlCommand.Connection = sqlConnection;
			sqlConnection.Open();
			sqlCommand.CommandText = "SELECT code, last_name, first_name, middle_name, suffix, alias, department, company_id FROM (SELECT Employee.code, Employee.last_name, Employee.first_name, Employee.middle_name, Employee.suffix, Employee.alias, (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE employee_code = Employee.code AND [date]  <='" + Conversions.ToString(datSetEnd) + "' ORDER BY [date] DESC) AS department, company_id FROM Payslip_Detail INNER JOIN Employee ON Payslip_Detail.employee_code = Employee.code WHERE payslip_no = " + lblFormNumber.Text.Trim() + ") AS Employee ORDER BY department ASC, last_name ASC, first_name ASC, middle_name ASC, suffix ASC";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				do
				{
					text = "";
					text3 = "N";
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
					num39 = 0m;
					num40 = 0m;
					num41 = 0m;
					num3 = 0m;
					text2 = "";
					flag = false;
					num2++;
					DataRow[] array8 = dataTable.Select(Conversions.ToString(Operators.ConcatenateObject("employee_code = ", sqlDataReader.GetValue(0))), "salary_rate ASC, salary_rate_type ASC");
					foreach (DataRow dataRow in array8)
					{
						if (!flag)
						{
							flag = true;
							num3 = Conversions.ToDecimal(dataRow["salary_rate"]);
							text2 = Conversions.ToString(dataRow["salary_rate_type"]);
						}
						if (Conversions.ToBoolean(Operators.NotObject(Operators.AndObject(Operators.CompareObjectEqual(num3, dataRow["salary_rate"], TextCompare: false), Operators.CompareObjectEqual(text2, dataRow["salary_rate_type"], TextCompare: false)))))
						{
							if (!((decimal.Compare(num3, 0m) == 0) & (Operators.CompareString(text2, "", TextCompare: false) == 0)))
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num2 }, null, null, OptimisticSet: false, RValueBase: true);
								text = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))));
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader.GetValue(6) }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[4] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Replace(Conversions.ToString(sqlDataReader.GetValue(7)), "-", "") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[5] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader.GetValue(5) }, null, null, OptimisticSet: false, RValueBase: true);
								if (Operators.CompareString(strTripFeatureON, "Y", TextCompare: false) == 0)
								{
									num5 = decimal.Add(decimal.Add(decimal.Add(num5, num10), num8), num9);
									num14 = decimal.Add(decimal.Add(decimal.Add(num14, num13), num11), num12);
								}
								decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num5, num6), num14), num15), num16), num17), num18);
								decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num19, num21), num22), num23), num24), num25), num27), num28);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[6] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num4 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[7] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num3 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text2 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[9] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num5, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num6, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[11] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num14, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[12] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num15, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[13] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num16, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[14] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num17, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[15] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num18, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[16] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num7, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[17] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[18] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num19 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[19] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num20 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[20] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num21 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[21] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num22 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[22] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num23 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[23] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num24 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[24] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num25 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[25] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num26 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[26] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num27 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[27] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num28 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[28] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ",Q" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[29] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num29 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[30] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num30 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[31] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num31 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[32] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num32 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[33] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num33 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[34] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num34 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[35] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num35 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[36] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ")-SUM(AC" + Conversions.ToString(num) + ":AI" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[37] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num36 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[38] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { decimal.Add(decimal.Subtract(decimal.Subtract(decimal.Add(num37, num40), num41), num38), num39) }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[39] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ")-SUM(AC" + Conversions.ToString(num) + ":AI" + Conversions.ToString(num) + ") -AK" + Conversions.ToString(num) + "+AL" + Conversions.ToString(num) }, null, null, OptimisticSet: false, RValueBase: true);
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
								num39 = 0m;
								num40 = 0m;
								num41 = 0m;
							}
							num3 = Conversions.ToDecimal(dataRow["salary_rate"]);
							text2 = Conversions.ToString(dataRow["salary_rate_type"]);
						}
						object left = dataRow["payroll_type"];
						if (Operators.ConditionalCompareObjectEqual(left, "PA", TextCompare: false))
						{
							object left2 = dataRow["day_type_code"];
							if (Operators.ConditionalCompareObjectEqual(left2, 1, TextCompare: false))
							{
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["hour_attendance"]));
								num5 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num5, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 2, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 34, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 41, TextCompare: false))))
							{
								num15 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num15, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 3, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 5, TextCompare: false))))
							{
								num16 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num16, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 4, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 6, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 7, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 8, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 33, TextCompare: false))))
							{
								num17 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num17, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 9, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 16, TextCompare: false))) || (Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 35, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 36, TextCompare: false))) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 42, TextCompare: false))))
							{
								num14 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num14, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 17, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 32, TextCompare: false))) || (Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 37, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 40, TextCompare: false))) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 43, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 44, TextCompare: false))))
							{
								num18 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num18, dataRow["amount"]), dataRow["mwe_amount"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "PAE", TextCompare: false))
						{
							num19 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num19, dataRow["cola"]), dataRow["mwe_cola"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "PAI", TextCompare: false))
						{
							num6 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num6, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "PAO", TextCompare: false))
						{
							num7 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num7, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "PL", TextCompare: false))
						{
							num20 = Conversions.ToDecimal(Operators.AddObject(num20, dataRow["hour_attendance"]));
							num21 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num21, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "D", TextCompare: false))
						{
							num22 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num22, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "TP", TextCompare: false))
						{
							num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["hour_attendance"]));
							object left3 = dataRow["trip_type_code"];
							if (Operators.ConditionalCompareObjectEqual(left3, 1, TextCompare: false))
							{
								num10 = new decimal(Convert.ToDouble(num10) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, Operators.DivideObject(dataRow["hour_attendance"], 8)));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 2, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 4, TextCompare: false))))
							{
								num8 = new decimal(Convert.ToDouble(num8) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["hour_attendance"]));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 3, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 5, TextCompare: false))))
							{
								num9 = new decimal(Convert.ToDouble(num9) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["hour_attendance"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "TPN", TextCompare: false))
						{
							object left4 = dataRow["trip_type_code"];
							if (Operators.ConditionalCompareObjectEqual(left4, 1, TextCompare: false))
							{
								num13 = new decimal(Convert.ToDouble(num13) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, Operators.DivideObject(dataRow["hour_attendance"], 8)));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left4, 2, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left4, 4, TextCompare: false))))
							{
								num11 = new decimal(Convert.ToDouble(num11) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["hour_attendance"]));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left4, 3, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left4, 5, TextCompare: false))))
							{
								num12 = new decimal(Convert.ToDouble(num12) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["hour_attendance"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "B", TextCompare: false))
						{
							num23 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num23, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "F", TextCompare: false))
						{
							num24 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num24, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "SEP", TextCompare: false))
						{
							if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 3, TextCompare: false))
							{
								num28 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num28, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else
							{
								num27 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num27, dataRow["amount"]), dataRow["mwe_amount"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "I", TextCompare: false))
						{
							num29 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num29, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "DEC", TextCompare: false))
						{
							if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 1, TextCompare: false))
							{
								num30 = Conversions.ToDecimal(Operators.AddObject(num30, dataRow["amount"]));
							}
							else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 2, TextCompare: false))
							{
								num31 = Conversions.ToDecimal(Operators.AddObject(num31, dataRow["amount"]));
							}
							else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 3, TextCompare: false))
							{
								num32 = Conversions.ToDecimal(Operators.AddObject(num32, dataRow["amount"]));
							}
							else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 4, TextCompare: false))
							{
								num33 = Conversions.ToDecimal(Operators.AddObject(num33, dataRow["amount"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "SIL", TextCompare: false))
						{
							num25 = Conversions.ToDecimal(Operators.AddObject(num25, dataRow["amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "13", TextCompare: false))
						{
							num26 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num26, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "LP", TextCompare: false))
						{
							num34 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num34, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "LS", TextCompare: false))
						{
							num35 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num35, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "LC", TextCompare: false))
						{
							num36 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num36, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "A", TextCompare: false))
						{
							num37 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num37, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "BUO", TextCompare: false))
						{
							num37 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num37, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "AWT", TextCompare: false))
						{
							num38 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num38, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "MLE", TextCompare: false))
						{
							num37 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num37, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "DWT", TextCompare: false))
						{
							num39 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num39, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "A13", TextCompare: false))
						{
							num40 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num40, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "D13", TextCompare: false))
						{
							num41 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num41, dataRow["amount"]), dataRow["mwe_amount"]));
						}
					}
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num2 }, null, null, OptimisticSet: false, RValueBase: true);
					text = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))));
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text }, null, null, OptimisticSet: false, RValueBase: true);
					if (Operators.CompareString(text3, "Y", TextCompare: false) == 0)
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 3 }, null, null, OptimisticSet: false, RValueBase: true);
					}
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader.GetValue(6) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[4] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Replace(Conversions.ToString(sqlDataReader.GetValue(7)), "-", "") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[5] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader.GetValue(5) }, null, null, OptimisticSet: false, RValueBase: true);
					if (Operators.CompareString(strTripFeatureON, "Y", TextCompare: false) == 0)
					{
						num5 = decimal.Add(decimal.Add(decimal.Add(num5, num10), num8), num9);
						num14 = decimal.Add(decimal.Add(decimal.Add(num14, num13), num11), num12);
					}
					decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num5, num6), num14), num15), num16), num17), num18);
					decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num19, num21), num22), num23), num24), num25), num27), num28);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[6] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num4 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[7] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num3 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text2 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[9] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num5, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num6, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[11] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num14, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[12] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num15, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[13] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num16, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[14] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num17, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[15] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num18, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[16] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num7, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[17] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[18] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num19 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[19] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num20 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[20] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num21 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[21] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num22 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[22] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num23 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[23] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num24 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[24] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num25 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[25] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num26 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[26] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num27 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[27] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num28 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[28] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[29] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num29 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[30] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num30 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[31] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num31 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[32] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num32 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[33] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num33 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[34] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num34 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[35] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num35 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[36] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ")-SUM(AC" + Conversions.ToString(num) + ":AI" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[37] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num36 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[38] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { decimal.Add(decimal.Subtract(decimal.Subtract(decimal.Add(num37, num40), num41), num38), num39) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[39] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ")-SUM(AC" + Conversions.ToString(num) + ":AI" + Conversions.ToString(num) + ") -AK" + Conversions.ToString(num) + "+AL" + Conversions.ToString(num) }, null, null, OptimisticSet: false, RValueBase: true);
					num++;
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "H" + Conversions.ToString(num) + ":AM" + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlDouble }, null, null, OptimisticSet: false, RValueBase: true);
			num++;
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { "TOTAL" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":I" + Conversions.ToString(num) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":AN" + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 11 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":AN" + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			int num42 = 9;
			do
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num42] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(" + array[num42] + "6:" + array[num42] + Conversions.ToString(num - 1) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
				num42++;
			}
			while (num42 <= 39);
			decimal num43 = 0m;
			string text4 = "";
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
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A1" }, null, null, null), null, "Value", new object[1] { "BDO NetPay Upload File" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A3" }, null, null, null), null, "Value", new object[1] { "Employee No" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "B3" }, null, null, null), null, "Value", new object[1] { "Amount" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "C3" }, null, null, null), null, "Value", new object[1] { "Name" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Columns", new object[1] { "A" }, null, null, null), null, "ColumnWidth", new object[1] { 10 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Columns", new object[1] { "B" }, null, null, null), null, "ColumnWidth", new object[1] { 25 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Columns", new object[1] { "C" }, null, null, null), null, "ColumnWidth", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
			string text5 = "";
			string text6 = "";
			string text7 = "";
			string text8 = "";
			sqlCommand.Connection = sqlConnection;
			sqlConnection.Open();
			sqlCommand.CommandText = "SELECT code, last_name, first_name, middle_name, suffix, alias, department, atm_no FROM (SELECT Employee.code, Employee.last_name, Employee.first_name, Employee.middle_name, Employee.suffix, Employee.alias, (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE employee_code = Employee.code AND [date]  <='" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' ORDER BY [date] DESC) AS department, atm_no FROM Payslip_Detail INNER JOIN Employee ON Payslip_Detail.employee_code = Employee.code WHERE payslip_no = " + lblFormNumber.Text.Trim() + ") AS Employee ORDER BY department ASC, last_name ASC, first_name ASC, middle_name ASC, suffix ASC";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				num = 4;
				num2 = 6;
				do
				{
					num43 = 0m;
					text5 = Strings.Trim(Strings.Replace(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(1) }, null, null, null)), "Ñ", "N"));
					text6 = Strings.Trim(Strings.Replace(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(2) }, null, null, null)), "Ñ", "N"));
					text7 = Strings.Trim(Strings.Replace(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(3) }, null, null, null)), "Ñ", "N"));
					text8 = Strings.Trim(Strings.Replace(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(4) }, null, null, null)), "Ñ", "N"));
					text4 = Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(1) }, null, null, null))) + ", " + Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(2) }, null, null, null))) + " " + Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(3) }, null, null, null))) + " " + Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(4) }, null, null, null)));
					text4 = Strings.Trim(text4);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[1] + Conversions.ToString(num) }, null, null, null), null, "NumberFormat", new object[1] { "@" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[1] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(7) }, null, null, null))) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[3] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text5 + ", " + text6 + " " + text7 + " " + text8 }, null, null, OptimisticSet: false, RValueBase: true);
					num43 = Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[39] + Conversions.ToString(num2) }, null, null, null), null, "Value", new object[0], null, null, null));
					object left5;
					do
					{
						Type typeFromHandle = typeof(Strings);
						object instance3;
						object[] array9 = new object[1] { NewLateBinding.LateGet(instance3 = NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num2 + 1) }, null, null, null), null, "Value", new object[0], null, null, null) };
						array5 = array9;
						bool[] array10 = new bool[1] { true };
						array7 = array10;
						left5 = NewLateBinding.LateGet(null, typeFromHandle, "UCase", array9, null, null, array10);
						if (array7[0])
						{
							NewLateBinding.LateSetComplex(instance3, null, "Value", new object[1] { array5[0] }, null, null, OptimisticSet: true, RValueBase: true);
						}
						if (Operators.ConditionalCompareObjectEqual(left5, Strings.UCase(text4), TextCompare: false))
						{
							num43 = Conversions.ToDecimal(Operators.AddObject(num43, NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[39] + Conversions.ToString(num2 + 1) }, null, null, null), null, "Value", new object[0], null, null, null)));
							num2++;
						}
						left5 = NewLateBinding.LateGet(null, typeof(Strings), "UCase", array5 = new object[1] { NewLateBinding.LateGet(instance3 = NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num2 + 1) }, null, null, null), null, "Value", new object[0], null, null, null) }, null, null, array7 = new bool[1] { true });
						if (array7[0])
						{
							NewLateBinding.LateSetComplex(instance3, null, "Value", new object[1] { array5[0] }, null, null, OptimisticSet: true, RValueBase: true);
						}
					}
					while (!Conversions.ToBoolean(Operators.NotObject(Operators.CompareObjectEqual(left5, Strings.UCase(text4), TextCompare: false))));
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num43 }, null, null, OptimisticSet: false, RValueBase: true);
					num2++;
					num++;
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			NewLateBinding.LateSet(objectValue4, null, "Name", new object[1] { "Sheet 1" }, null, null);
			NewLateBinding.LateSet(objectValue, null, "DisplayAlerts", new object[1] { false }, null, null);
			NewLateBinding.LateCall(objectValue3, null, "Delete", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateSet(objectValue, null, "DisplayAlerts", new object[1] { true }, null, null);
			ccTextBox ccTextBox2;
			NewLateBinding.LateCall(objectValue2, null, "SaveAs", array5 = new object[1] { (ccTextBox2 = txtFilePath).Text }, null, null, array7 = new bool[1] { true }, IgnoreReturn: true);
			if (array7[0])
			{
				ccTextBox2.Text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array5[0]), typeof(string));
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
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		int num = 0;
		string[] array = new string[40]
		{
			"", "A", "B", "C", "D", "E", "F", "G", "H", "I",
			"J", "K", "L", "M", "N", "O", "P", "Q", "R", "S",
			"T", "U", "V", "W", "X", "Y", "Z", "AA", "AB", "AC",
			"AD", "AE", "AF", "AG", "AH", "AI", "AJ", "AK", "AL", "AM"
		};
		string[] array2 = new string[40]
		{
			"", "NO.", "NAME OF EMPLOYEE", "DEPARTMENT", "ATM NO.", "ALIAS", "HR. OF WORK", "RATE", "", "TOTAL REGULAR WAGE",
			"ADJ. BASIC", "OVERTIME", "", "", "", "", "ADJ. OT", "TOTAL BASIC & OT AMOUNT", "COLA", "HR. OF LEAVE",
			"LEAVE", "DE MINIMIS BENEFIT", "OTHER BENEFIT", "OTHER FORM OF COMPENSATION", "SIL", "13TH MONTH PAY", "SEPARATION PAY", "RETIREMENT PAY", "TOTAL BENEFIT AMOUNT", "DEDUCTION",
			"", "", "", "", "", "", "TOTAL AMOUNT", "DEDUCTION", "ADJUSTMENT", "NET AMOUNT"
		};
		_ = new string[40]
		{
			"", "", "", "", "", "", "", "", "", "",
			"", "OT", "RD", "SPH", "LH", "ND", "", "", "", "",
			"", "", "", "", "", "", "", "", "", "HMO",
			"PAGIBIG", "PHILHEALTH", "SSS", "TAX WITHHELD", "PAG-IBIG LOAN", "SSS LOAN", "", "COMPANY LOAN", "", ""
		};
		double[] array3 = new double[40]
		{
			0.0, 4.0, 35.0, 15.0, 12.0, 10.0, 8.0, 10.0, 2.5, 10.0,
			9.0, 9.0, 9.0, 9.0, 9.0, 9.0, 10.0, 10.0, 7.0, 8.0,
			10.0, 10.0, 10.0, 15.0, 10.0, 12.0, 12.0, 12.0, 12.0, 9.0,
			10.0, 9.0, 9.0, 9.0, 9.0, 9.0, 12.0, 10.0, 12.0, 15.0
		};
		_ = new string[38]
		{
			"", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT", "RIGHT", "RIGHT", "MIDDLE", "LEFT",
			"MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT",
			"MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "LEFT", "LEFT", "LEFT", "LEFT",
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
		string text3 = "N";
		object objectValue = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Excel.Application"));
		object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Workbooks", new object[0], null, null, null), null, "Add", new object[0], null, null, null));
		object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "Worksheets", new object[1] { 1 }, null, null, null));
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT claim_date, from_date, to_date FROM Payslip_13th WHERE payslip_no = " + lblFormNumber.Text.Trim();
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			Conversions.ToDate(sqlDataReader.GetValue(0));
			Conversions.ToDate(sqlDataReader.GetValue(1));
			Conversions.ToDate(sqlDataReader.GetValue(2));
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		num = 1;
		checked
		{
			object[] array5;
			bool[] array7;
			do
			{
				object instance = objectValue3;
				object[] array4 = new object[1] { num };
				array5 = array4;
				bool[] array6 = new bool[1] { true };
				array7 = array6;
				object instance2 = NewLateBinding.LateGet(instance, null, "Columns", array4, null, null, array6);
				if (array7[0])
				{
					num = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array5[0]), typeof(int));
				}
				NewLateBinding.LateSetComplex(instance2, null, "ColumnWidth", new object[1] { array3[num] }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4" }, null, null, null), null, "Value", new object[1] { array2[num] }, null, null, OptimisticSet: false, RValueBase: true);
				num++;
			}
			while (num <= 38);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "F:G" }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "I:AN" }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
			num = 6;
			DataTable dataTable = myPayslipDSGrid.Tables["RPPayslip"];
			sqlCommand.Connection = sqlConnection;
			sqlConnection.Open();
			sqlCommand.CommandText = "SELECT code, last_name, first_name, middle_name, suffix, alias, department, atm_no FROM (SELECT Employee.code, Employee.last_name, Employee.first_name, Employee.middle_name, Employee.suffix, Employee.alias, (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE employee_code = Employee.code AND [date]  <='" + Conversions.ToString(datSetEnd) + "' ORDER BY [date] DESC) AS department, atm_no FROM Payslip_13th_Detail INNER JOIN Employee ON Payslip_13th_Detail.employee_code = Employee.code WHERE payslip_no = " + lblFormNumber.Text.Trim() + ") AS Employee ORDER BY department ASC, last_name ASC, first_name ASC, middle_name ASC, suffix ASC";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				do
				{
					text = "";
					text3 = "N";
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
					num39 = 0m;
					num40 = 0m;
					num41 = 0m;
					num3 = 0m;
					text2 = "";
					flag = false;
					num2++;
					DataRow[] array8 = dataTable.Select(Conversions.ToString(Operators.ConcatenateObject("employee_code = ", sqlDataReader.GetValue(0))), "salary_rate ASC, salary_rate_type ASC");
					foreach (DataRow dataRow in array8)
					{
						if (!flag)
						{
							flag = true;
							num3 = Conversions.ToDecimal(dataRow["salary_rate"]);
							text2 = Conversions.ToString(dataRow["salary_rate_type"]);
						}
						if (Conversions.ToBoolean(Operators.NotObject(Operators.AndObject(Operators.CompareObjectEqual(num3, dataRow["salary_rate"], TextCompare: false), Operators.CompareObjectEqual(text2, dataRow["salary_rate_type"], TextCompare: false)))))
						{
							if (!((decimal.Compare(num3, 0m) == 0) & (Operators.CompareString(text2, "", TextCompare: false) == 0)))
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num2 }, null, null, OptimisticSet: false, RValueBase: true);
								text = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))));
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader.GetValue(6) }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[4] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Replace(Conversions.ToString(sqlDataReader.GetValue(7)), "-", "") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[5] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader.GetValue(5) }, null, null, OptimisticSet: false, RValueBase: true);
								if (Operators.CompareString(strTripFeatureON, "Y", TextCompare: false) == 0)
								{
									num5 = decimal.Add(decimal.Add(decimal.Add(num5, num10), num8), num9);
									num14 = decimal.Add(decimal.Add(decimal.Add(num14, num13), num11), num12);
								}
								decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num5, num6), num14), num15), num16), num17), num18);
								decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num19, num21), num22), num23), num24), num25), num27), num28);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[6] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num4 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[7] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num3 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text2 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[9] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num5, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num6, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[11] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num14, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[12] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num15, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[13] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num16, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[14] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num17, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[15] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num18, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[16] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num7, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[17] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[18] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num19 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[19] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num20 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[20] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num21 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[21] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num22 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[22] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num23 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[23] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num24 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[24] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num25 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[25] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num26 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[26] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num27 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[27] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num28 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[28] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ",Q" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[29] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num29 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[30] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num30 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[31] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num31 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[32] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num32 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[33] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num33 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[34] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num34 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[35] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num35 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[36] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ")-SUM(AC" + Conversions.ToString(num) + ":AI" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[37] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num36 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[38] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { decimal.Add(decimal.Subtract(decimal.Subtract(decimal.Add(num37, num40), num41), num38), num39) }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[39] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ")-SUM(AC" + Conversions.ToString(num) + ":AI" + Conversions.ToString(num) + ") -AK" + Conversions.ToString(num) + "+AL" + Conversions.ToString(num) }, null, null, OptimisticSet: false, RValueBase: true);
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
								num39 = 0m;
								num40 = 0m;
								num41 = 0m;
							}
							num3 = Conversions.ToDecimal(dataRow["salary_rate"]);
							text2 = Conversions.ToString(dataRow["salary_rate_type"]);
						}
						object left = dataRow["payroll_type"];
						if (Operators.ConditionalCompareObjectEqual(left, "PA", TextCompare: false))
						{
							object left2 = dataRow["day_type_code"];
							if (Operators.ConditionalCompareObjectEqual(left2, 1, TextCompare: false))
							{
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["hour_attendance"]));
								num5 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num5, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 2, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 34, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 41, TextCompare: false))))
							{
								num15 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num15, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 3, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 5, TextCompare: false))))
							{
								num16 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num16, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 4, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 6, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 7, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 8, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 33, TextCompare: false))))
							{
								num17 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num17, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 9, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 16, TextCompare: false))) || (Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 35, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 36, TextCompare: false))) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 42, TextCompare: false))))
							{
								num14 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num14, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 17, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 32, TextCompare: false))) || (Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 37, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 40, TextCompare: false))) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 43, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 44, TextCompare: false))))
							{
								num14 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num14, dataRow["amount"]), dataRow["mwe_amount"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "PAE", TextCompare: false))
						{
							num19 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num19, dataRow["cola"]), dataRow["mwe_cola"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "PAI", TextCompare: false))
						{
							num6 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num6, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "PAO", TextCompare: false))
						{
							num7 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num7, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "PL", TextCompare: false))
						{
							num20 = Conversions.ToDecimal(Operators.AddObject(num20, dataRow["hour_attendance"]));
							num21 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num21, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "D", TextCompare: false))
						{
							num22 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num22, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "TP", TextCompare: false))
						{
							object left3 = dataRow["trip_type_code"];
							if (Operators.ConditionalCompareObjectEqual(left3, 1, TextCompare: false))
							{
								num10 = new decimal(Convert.ToDouble(num10) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, Operators.DivideObject(dataRow["hour_attendance"], 8)));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 2, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 4, TextCompare: false))))
							{
								num8 = new decimal(Convert.ToDouble(num8) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["hour_attendance"]));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 3, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 5, TextCompare: false))))
							{
								num9 = new decimal(Convert.ToDouble(num9) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["hour_attendance"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "TPN", TextCompare: false))
						{
							object left4 = dataRow["trip_type_code"];
							if (Operators.ConditionalCompareObjectEqual(left4, 1, TextCompare: false))
							{
								num13 = new decimal(Convert.ToDouble(num13) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, Operators.DivideObject(dataRow["hour_attendance"], 8)));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left4, 2, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left4, 4, TextCompare: false))))
							{
								num11 = new decimal(Convert.ToDouble(num11) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["hour_attendance"]));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left4, 3, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left4, 5, TextCompare: false))))
							{
								num12 = new decimal(Convert.ToDouble(num12) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["hour_attendance"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "B", TextCompare: false))
						{
							num23 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num23, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "F", TextCompare: false))
						{
							num24 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num24, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "SEP", TextCompare: false))
						{
							if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 3, TextCompare: false))
							{
								num28 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num28, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else
							{
								num27 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num27, dataRow["amount"]), dataRow["mwe_amount"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "I", TextCompare: false))
						{
							num29 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num29, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "DEC", TextCompare: false))
						{
							if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 1, TextCompare: false))
							{
								num30 = Conversions.ToDecimal(Operators.AddObject(num30, dataRow["amount"]));
							}
							else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 2, TextCompare: false))
							{
								num31 = Conversions.ToDecimal(Operators.AddObject(num31, dataRow["amount"]));
							}
							else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 3, TextCompare: false))
							{
								num32 = Conversions.ToDecimal(Operators.AddObject(num32, dataRow["amount"]));
							}
							else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 4, TextCompare: false))
							{
								num33 = Conversions.ToDecimal(Operators.AddObject(num33, dataRow["amount"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "SIL", TextCompare: false))
						{
							num25 = Conversions.ToDecimal(Operators.AddObject(num25, dataRow["amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "13", TextCompare: false))
						{
							num26 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num26, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "LP", TextCompare: false))
						{
							num34 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num34, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "LS", TextCompare: false))
						{
							num35 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num35, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "LC", TextCompare: false))
						{
							num36 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num36, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "A", TextCompare: false))
						{
							num37 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num37, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "BUO", TextCompare: false))
						{
							num37 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num37, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "AWT", TextCompare: false))
						{
							num38 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num38, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "MLE", TextCompare: false))
						{
							num37 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num37, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "DWT", TextCompare: false))
						{
							num39 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num39, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "A13", TextCompare: false))
						{
							num40 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num40, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "D13", TextCompare: false))
						{
							num41 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num41, dataRow["amount"]), dataRow["mwe_amount"]));
						}
					}
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num2 }, null, null, OptimisticSet: false, RValueBase: true);
					text = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))));
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text }, null, null, OptimisticSet: false, RValueBase: true);
					if (Operators.CompareString(text3, "Y", TextCompare: false) == 0)
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 3 }, null, null, OptimisticSet: false, RValueBase: true);
					}
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader.GetValue(6) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[4] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Replace(Conversions.ToString(sqlDataReader.GetValue(7)), "-", "") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[5] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader.GetValue(5) }, null, null, OptimisticSet: false, RValueBase: true);
					if (Operators.CompareString(strTripFeatureON, "Y", TextCompare: false) == 0)
					{
						num5 = decimal.Add(decimal.Add(decimal.Add(num5, num10), num8), num9);
						num14 = decimal.Add(decimal.Add(decimal.Add(num14, num13), num11), num12);
					}
					decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num5, num6), num14), num15), num16), num17), num18);
					decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num19, num21), num22), num23), num24), num25), num27), num28);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[6] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num4 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[7] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num3 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text2 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[9] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num5, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num6, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[11] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num14, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[12] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num15, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[13] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num16, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[14] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num17, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[15] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num18, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[16] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num7, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[17] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[18] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num19 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[19] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num20 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[20] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num21 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[21] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num22 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[22] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num23 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[23] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num24 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[24] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num25 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[25] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num26 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[26] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num27 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[27] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num28 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[28] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[29] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num29 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[30] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num30 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[31] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num31 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[32] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num32 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[33] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num33 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[34] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num34 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[35] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num35 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[36] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ")-SUM(AC" + Conversions.ToString(num) + ":AI" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[37] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num36 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[38] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { decimal.Add(decimal.Subtract(decimal.Subtract(decimal.Add(num37, num40), num41), num38), num39) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[39] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ")-SUM(AC" + Conversions.ToString(num) + ":AI" + Conversions.ToString(num) + ") -AK" + Conversions.ToString(num) + "+AL" + Conversions.ToString(num) }, null, null, OptimisticSet: false, RValueBase: true);
					num++;
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "H" + Conversions.ToString(num) + ":AM" + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlDouble }, null, null, OptimisticSet: false, RValueBase: true);
			num++;
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { "TOTAL" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":I" + Conversions.ToString(num) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":AN" + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 11 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":AN" + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			int num42 = 9;
			do
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num42] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(" + array[num42] + "6:" + array[num42] + Conversions.ToString(num - 1) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
				num42++;
			}
			while (num42 <= 39);
			decimal num43 = 0m;
			string text4 = "";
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
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Columns", new object[1] { "A" }, null, null, null), null, "ColumnWidth", new object[1] { 20 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Columns", new object[1] { "B" }, null, null, null), null, "ColumnWidth", new object[1] { 20 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Columns", new object[1] { "C" }, null, null, null), null, "ColumnWidth", new object[1] { 20 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Columns", new object[1] { "D" }, null, null, null), null, "ColumnWidth", new object[1] { 30 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Columns", new object[1] { "E" }, null, null, null), null, "ColumnWidth", new object[1] { 25 }, null, null, OptimisticSet: false, RValueBase: true);
			sqlCommand.Connection = sqlConnection;
			sqlConnection.Open();
			sqlCommand.CommandText = "SELECT code, last_name, first_name, middle_name, suffix, alias, department, atm_no FROM (SELECT Employee.code, Employee.last_name, Employee.first_name, Employee.middle_name, Employee.suffix, Employee.alias, (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE employee_code = Employee.code AND [date]  <='" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' ORDER BY [date] DESC) AS department, atm_no FROM Payslip_13th_Detail INNER JOIN Employee ON Payslip_13th_Detail.employee_code = Employee.code WHERE payslip_no = " + lblFormNumber.Text.Trim() + ") AS Employee ORDER BY department ASC, last_name ASC, first_name ASC, middle_name ASC, suffix ASC";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				num = 2;
				num2 = 6;
				do
				{
					num43 = 0m;
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[1] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(1) }, null, null, null))) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(2) }, null, null, null))) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[3] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Left(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(3) }, null, null, null)), 1) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[4] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { "'" + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(7))) }, null, null, OptimisticSet: false, RValueBase: true);
					text4 = Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(1) }, null, null, null))) + ", " + Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(2) }, null, null, null))) + " " + Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(3) }, null, null, null))) + " " + Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(4) }, null, null, null)));
					text4 = Strings.Trim(text4);
					num43 = Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[39] + Conversions.ToString(num2) }, null, null, null), null, "Value", new object[0], null, null, null));
					object left5;
					do
					{
						Type typeFromHandle = typeof(Strings);
						object instance3;
						object[] array9 = new object[1] { NewLateBinding.LateGet(instance3 = NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num2 + 1) }, null, null, null), null, "Value", new object[0], null, null, null) };
						array5 = array9;
						bool[] array10 = new bool[1] { true };
						array7 = array10;
						left5 = NewLateBinding.LateGet(null, typeFromHandle, "UCase", array9, null, null, array10);
						if (array7[0])
						{
							NewLateBinding.LateSetComplex(instance3, null, "Value", new object[1] { array5[0] }, null, null, OptimisticSet: true, RValueBase: true);
						}
						if (Operators.ConditionalCompareObjectEqual(left5, Strings.UCase(text4), TextCompare: false))
						{
							num43 = Conversions.ToDecimal(Operators.AddObject(num43, NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[39] + Conversions.ToString(num2 + 1) }, null, null, null), null, "Value", new object[0], null, null, null)));
							num2++;
						}
						left5 = NewLateBinding.LateGet(null, typeof(Strings), "UCase", array5 = new object[1] { NewLateBinding.LateGet(instance3 = NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num2 + 1) }, null, null, null), null, "Value", new object[0], null, null, null) }, null, null, array7 = new bool[1] { true });
						if (array7[0])
						{
							NewLateBinding.LateSetComplex(instance3, null, "Value", new object[1] { array5[0] }, null, null, OptimisticSet: true, RValueBase: true);
						}
					}
					while (!Conversions.ToBoolean(Operators.NotObject(Operators.CompareObjectEqual(left5, Strings.UCase(text4), TextCompare: false))));
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[5] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num43 }, null, null, OptimisticSet: false, RValueBase: true);
					num2++;
					num++;
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			NewLateBinding.LateSet(objectValue4, null, "Name", new object[1] { "Sheet 1" }, null, null);
			NewLateBinding.LateSet(objectValue, null, "DisplayAlerts", new object[1] { false }, null, null);
			NewLateBinding.LateCall(objectValue3, null, "Delete", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateSet(objectValue, null, "DisplayAlerts", new object[1] { true }, null, null);
			ccTextBox ccTextBox2;
			NewLateBinding.LateCall(objectValue2, null, "SaveAs", array5 = new object[1] { (ccTextBox2 = txtFilePath).Text }, null, null, array7 = new bool[1] { true }, IgnoreReturn: true);
			if (array7[0])
			{
				ccTextBox2.Text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array5[0]), typeof(string));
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

	private void ExcelConvertPayrollATMBPI()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		int num = 0;
		string[] array = new string[40]
		{
			"", "A", "B", "C", "D", "E", "F", "G", "H", "I",
			"J", "K", "L", "M", "N", "O", "P", "Q", "R", "S",
			"T", "U", "V", "W", "X", "Y", "Z", "AA", "AB", "AC",
			"AD", "AE", "AF", "AG", "AH", "AI", "AJ", "AK", "AL", "AM"
		};
		_ = new string[40]
		{
			"", "NO.", "NAME OF EMPLOYEE", "DEPARTMENT", "ATM NO.", "ALIAS", "HR. OF WORK", "RATE", "", "TOTAL REGULAR WAGE",
			"ADJ. BASIC", "OVERTIME", "", "", "", "", "ADJ. OT", "TOTAL BASIC & OT AMOUNT", "COLA", "HR. OF LEAVE",
			"LEAVE", "DE MINIMIS BENEFIT", "OTHER BENEFIT", "OTHER FORM OF COMPENSATION", "SIL", "13TH MONTH PAY", "SEPARATION PAY", "RETIREMENT PAY", "TOTAL BENEFIT AMOUNT", "DEDUCTION",
			"", "", "", "", "", "", "TOTAL AMOUNT", "DEDUCTION", "ADJUSTMENT", "NET AMOUNT"
		};
		_ = new string[40]
		{
			"", "", "", "", "", "", "", "", "", "",
			"", "OT", "RD", "SPH", "LH", "ND", "", "", "", "",
			"", "", "", "", "", "", "", "", "", "HMO",
			"PAGIBIG", "PHILHEALTH", "SSS", "TAX WITHHELD", "PAG-IBIG LOAN", "SSS LOAN", "", "COMPANY LOAN", "", ""
		};
		_ = new double[40]
		{
			0.0, 4.0, 35.0, 15.0, 12.0, 10.0, 8.0, 10.0, 2.5, 10.0,
			9.0, 9.0, 9.0, 9.0, 9.0, 9.0, 10.0, 10.0, 7.0, 8.0,
			10.0, 10.0, 10.0, 15.0, 10.0, 12.0, 12.0, 12.0, 12.0, 9.0,
			10.0, 9.0, 9.0, 9.0, 9.0, 9.0, 12.0, 10.0, 12.0, 15.0
		};
		_ = new string[38]
		{
			"", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT", "RIGHT", "RIGHT", "MIDDLE", "LEFT",
			"MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT",
			"MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "LEFT", "LEFT", "LEFT", "LEFT",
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
		string text3 = "N";
		object objectValue = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Excel.Application"));
		object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Workbooks", new object[0], null, null, null), null, "Add", new object[0], null, null, null));
		object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "Worksheets", new object[1] { 1 }, null, null, null));
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT claim_date, from_date, to_date FROM Payslip_13th WHERE payslip_no = " + lblFormNumber.Text.Trim();
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			Conversions.ToDate(sqlDataReader.GetValue(0));
			Conversions.ToDate(sqlDataReader.GetValue(1));
			Conversions.ToDate(sqlDataReader.GetValue(2));
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "F:G" }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "I:AN" }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
		num = 6;
		DataTable dataTable = myPayslipDSGrid.Tables["RPPayslip"];
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT code, last_name, first_name, middle_name, suffix, alias, department, atm_no FROM (SELECT Employee.code, Employee.last_name, Employee.first_name, Employee.middle_name, Employee.suffix, Employee.alias, (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE employee_code = Employee.code AND [date]  <='" + Conversions.ToString(datSetEnd) + "' ORDER BY [date] DESC) AS department, atm_no FROM Payslip_13th_Detail INNER JOIN Employee ON Payslip_13th_Detail.employee_code = Employee.code WHERE payslip_no = " + lblFormNumber.Text.Trim() + ") AS Employee ORDER BY department ASC, last_name ASC, first_name ASC, middle_name ASC, suffix ASC";
		sqlDataReader = sqlCommand.ExecuteReader();
		checked
		{
			if (sqlDataReader.Read())
			{
				do
				{
					text = "";
					text3 = "N";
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
					num39 = 0m;
					num40 = 0m;
					num41 = 0m;
					num3 = 0m;
					text2 = "";
					flag = false;
					num2++;
					DataRow[] array2 = dataTable.Select(Conversions.ToString(Operators.ConcatenateObject("employee_code = ", sqlDataReader.GetValue(0))), "salary_rate ASC, salary_rate_type ASC");
					foreach (DataRow dataRow in array2)
					{
						if (!flag)
						{
							flag = true;
							num3 = Conversions.ToDecimal(dataRow["salary_rate"]);
							text2 = Conversions.ToString(dataRow["salary_rate_type"]);
						}
						if (Conversions.ToBoolean(Operators.NotObject(Operators.AndObject(Operators.CompareObjectEqual(num3, dataRow["salary_rate"], TextCompare: false), Operators.CompareObjectEqual(text2, dataRow["salary_rate_type"], TextCompare: false)))))
						{
							if (!((decimal.Compare(num3, 0m) == 0) & (Operators.CompareString(text2, "", TextCompare: false) == 0)))
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num2 }, null, null, OptimisticSet: false, RValueBase: true);
								text = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))));
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader.GetValue(6) }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[4] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Replace(Conversions.ToString(sqlDataReader.GetValue(7)), "-", "") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[5] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader.GetValue(5) }, null, null, OptimisticSet: false, RValueBase: true);
								if (Operators.CompareString(strTripFeatureON, "Y", TextCompare: false) == 0)
								{
									num5 = decimal.Add(decimal.Add(decimal.Add(num5, num10), num8), num9);
									num14 = decimal.Add(decimal.Add(decimal.Add(num14, num13), num11), num12);
								}
								decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num5, num6), num14), num15), num16), num17), num18);
								decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num19, num21), num22), num23), num24), num25), num27), num28);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[6] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num4 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[7] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num3 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text2 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[9] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num5, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num6, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[11] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num14, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[12] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num15, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[13] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num16, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[14] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num17, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[15] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num18, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[16] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num7, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[17] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[18] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num19 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[19] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num20 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[20] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num21 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[21] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num22 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[22] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num23 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[23] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num24 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[24] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num25 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[25] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num26 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[26] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num27 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[27] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num28 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[28] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":Z" + Conversions.ToString(num) + ",Q" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[29] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num29 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[30] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num30 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[31] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num31 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[32] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num32 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[33] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num33 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[34] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num34 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[35] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num35 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[36] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ")-SUM(AC" + Conversions.ToString(num) + ":AI" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[37] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num36 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[38] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { decimal.Add(decimal.Subtract(decimal.Subtract(decimal.Add(num37, num40), num41), num38), num39) }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[39] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ")-SUM(AC" + Conversions.ToString(num) + ":AI" + Conversions.ToString(num) + ") -AK" + Conversions.ToString(num) + "+AL" + Conversions.ToString(num) }, null, null, OptimisticSet: false, RValueBase: true);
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
								num39 = 0m;
								num40 = 0m;
								num41 = 0m;
							}
							num3 = Conversions.ToDecimal(dataRow["salary_rate"]);
							text2 = Conversions.ToString(dataRow["salary_rate_type"]);
						}
						object left = dataRow["payroll_type"];
						if (Operators.ConditionalCompareObjectEqual(left, "PA", TextCompare: false))
						{
							object left2 = dataRow["day_type_code"];
							if (Operators.ConditionalCompareObjectEqual(left2, 1, TextCompare: false))
							{
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["hour_attendance"]));
								num5 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num5, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 2, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 34, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 41, TextCompare: false))))
							{
								num15 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num15, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 3, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 5, TextCompare: false))))
							{
								num16 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num16, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 4, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 6, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 7, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 8, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 33, TextCompare: false))))
							{
								num17 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num17, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 9, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 16, TextCompare: false))) || (Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 35, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 36, TextCompare: false))) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 42, TextCompare: false))))
							{
								num14 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num14, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 17, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 32, TextCompare: false))) || (Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 37, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 40, TextCompare: false))) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 43, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 44, TextCompare: false))))
							{
								num18 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num18, dataRow["amount"]), dataRow["mwe_amount"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "PAE", TextCompare: false))
						{
							num19 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num19, dataRow["cola"]), dataRow["mwe_cola"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "PAI", TextCompare: false))
						{
							num6 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num6, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "PAO", TextCompare: false))
						{
							num7 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num7, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "PL", TextCompare: false))
						{
							num20 = Conversions.ToDecimal(Operators.AddObject(num20, dataRow["hour_attendance"]));
							num21 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num21, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "D", TextCompare: false))
						{
							num22 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num22, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "TP", TextCompare: false))
						{
							object left3 = dataRow["trip_type_code"];
							if (Operators.ConditionalCompareObjectEqual(left3, 1, TextCompare: false))
							{
								num10 = new decimal(Convert.ToDouble(num10) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, Operators.DivideObject(dataRow["hour_attendance"], 8)));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 2, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 4, TextCompare: false))))
							{
								num8 = new decimal(Convert.ToDouble(num8) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["hour_attendance"]));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 3, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 5, TextCompare: false))))
							{
								num9 = new decimal(Convert.ToDouble(num9) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["hour_attendance"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "TPN", TextCompare: false))
						{
							object left4 = dataRow["trip_type_code"];
							if (Operators.ConditionalCompareObjectEqual(left4, 1, TextCompare: false))
							{
								num13 = new decimal(Convert.ToDouble(num13) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, Operators.DivideObject(dataRow["hour_attendance"], 8)));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left4, 2, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left4, 4, TextCompare: false))))
							{
								num11 = new decimal(Convert.ToDouble(num11) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["hour_attendance"]));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left4, 3, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left4, 5, TextCompare: false))))
							{
								num12 = new decimal(Convert.ToDouble(num12) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["hour_attendance"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "B", TextCompare: false))
						{
							num23 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num23, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "F", TextCompare: false))
						{
							num24 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num24, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "SEP", TextCompare: false))
						{
							if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 3, TextCompare: false))
							{
								num28 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num28, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else
							{
								num27 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num27, dataRow["amount"]), dataRow["mwe_amount"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "I", TextCompare: false))
						{
							num29 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num29, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "DEC", TextCompare: false))
						{
							if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 1, TextCompare: false))
							{
								num30 = Conversions.ToDecimal(Operators.AddObject(num30, dataRow["amount"]));
							}
							else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 2, TextCompare: false))
							{
								num31 = Conversions.ToDecimal(Operators.AddObject(num31, dataRow["amount"]));
							}
							else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 3, TextCompare: false))
							{
								num32 = Conversions.ToDecimal(Operators.AddObject(num32, dataRow["amount"]));
							}
							else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 4, TextCompare: false))
							{
								num33 = Conversions.ToDecimal(Operators.AddObject(num33, dataRow["amount"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "SIL", TextCompare: false))
						{
							num25 = Conversions.ToDecimal(Operators.AddObject(num25, dataRow["amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "13", TextCompare: false))
						{
							num26 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num26, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "LP", TextCompare: false))
						{
							num34 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num34, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "LS", TextCompare: false))
						{
							num35 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num35, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "LC", TextCompare: false))
						{
							num36 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num36, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "A", TextCompare: false))
						{
							num37 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num37, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "BUO", TextCompare: false))
						{
							num37 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num37, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "AWT", TextCompare: false))
						{
							num38 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num38, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "MLE", TextCompare: false))
						{
							num37 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num37, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "DWT", TextCompare: false))
						{
							num39 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num39, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "A13", TextCompare: false))
						{
							num40 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num40, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "D13", TextCompare: false))
						{
							num41 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num41, dataRow["amount"]), dataRow["mwe_amount"]));
						}
					}
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num2 }, null, null, OptimisticSet: false, RValueBase: true);
					text = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))));
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text }, null, null, OptimisticSet: false, RValueBase: true);
					if (Operators.CompareString(text3, "Y", TextCompare: false) == 0)
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 3 }, null, null, OptimisticSet: false, RValueBase: true);
					}
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader.GetValue(6) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[4] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Replace(Conversions.ToString(sqlDataReader.GetValue(7)), "-", "") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[5] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader.GetValue(5) }, null, null, OptimisticSet: false, RValueBase: true);
					if (Operators.CompareString(strTripFeatureON, "Y", TextCompare: false) == 0)
					{
						num5 = decimal.Add(decimal.Add(decimal.Add(num5, num10), num8), num9);
						num14 = decimal.Add(decimal.Add(decimal.Add(num14, num13), num11), num12);
					}
					decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num5, num6), num14), num15), num16), num17), num18);
					decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num19, num21), num22), num23), num24), num25), num27), num28);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[6] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num4 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[7] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num3 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text2 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[9] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num5, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num6, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[11] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num14, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[12] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num15, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[13] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num16, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[14] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num17, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[15] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num18, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[16] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num7, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[17] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[18] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num19 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[19] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num20 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[20] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num21 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[21] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num22 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[22] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num23 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[23] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num24 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[24] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num25 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[25] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num26 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[26] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num27 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[27] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num28 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[28] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[29] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num29 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[30] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num30 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[31] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num31 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[32] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num32 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[33] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num33 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[34] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num34 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[35] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num35 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[36] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ")-SUM(AC" + Conversions.ToString(num) + ":AI" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[37] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num36 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[38] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { decimal.Add(decimal.Subtract(decimal.Subtract(decimal.Add(num37, num40), num41), num38), num39) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[39] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ")-SUM(AC" + Conversions.ToString(num) + ":AI" + Conversions.ToString(num) + ") -AK" + Conversions.ToString(num) + "+AL" + Conversions.ToString(num) }, null, null, OptimisticSet: false, RValueBase: true);
					num++;
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "H" + Conversions.ToString(num) + ":AL" + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlDouble }, null, null, OptimisticSet: false, RValueBase: true);
			num++;
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { "TOTAL" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":I" + Conversions.ToString(num) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":AM" + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 11 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":AM" + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			int num42 = 9;
			do
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num42] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(" + array[num42] + "6:" + array[num42] + Conversions.ToString(num - 1) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
				num42++;
			}
			while (num42 <= 39);
			decimal num43 = 0m;
			string text4 = "";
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
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A1" }, null, null, null), null, "Value", new object[1] { "Account Number" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "B1" }, null, null, null), null, "Value", new object[1] { "First Name" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "C1" }, null, null, null), null, "Value", new object[1] { "Middle Initial" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "D1" }, null, null, null), null, "Value", new object[1] { "Last Name" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "E1" }, null, null, null), null, "Value", new object[1] { "Amount" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Columns", new object[1] { "A" }, null, null, null), null, "ColumnWidth", new object[1] { 10 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Columns", new object[1] { "B" }, null, null, null), null, "ColumnWidth", new object[1] { 20 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Columns", new object[1] { "C" }, null, null, null), null, "ColumnWidth", new object[1] { 20 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Columns", new object[1] { "D" }, null, null, null), null, "ColumnWidth", new object[1] { 20 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Columns", new object[1] { "E" }, null, null, null), null, "ColumnWidth", new object[1] { 25 }, null, null, OptimisticSet: false, RValueBase: true);
			sqlCommand.Connection = sqlConnection;
			sqlConnection.Open();
			sqlCommand.CommandText = "SELECT code, last_name, first_name, middle_name, suffix, alias, department, atm_no FROM (SELECT Employee.code, Employee.last_name, Employee.first_name, Employee.middle_name, Employee.suffix, Employee.alias, (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE employee_code = Employee.code AND [date]  <='" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' ORDER BY [date] DESC) AS department, atm_no FROM Payslip_13th_Detail INNER JOIN Employee ON Payslip_13th_Detail.employee_code = Employee.code WHERE payslip_no = " + lblFormNumber.Text.Trim() + ") AS Employee ORDER BY department ASC, last_name ASC, first_name ASC, middle_name ASC, suffix ASC";
			sqlDataReader = sqlCommand.ExecuteReader();
			object[] array4;
			bool[] array6;
			if (sqlDataReader.Read())
			{
				num = 2;
				num2 = 6;
				do
				{
					num43 = 0m;
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[1] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(7))) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(2) }, null, null, null))) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[3] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Left(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(3) }, null, null, null)), 1) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[4] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(1) }, null, null, null))) }, null, null, OptimisticSet: false, RValueBase: true);
					text4 = Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(1) }, null, null, null))) + ", " + Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(2) }, null, null, null))) + " " + Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(3) }, null, null, null))) + " " + Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(4) }, null, null, null)));
					text4 = Strings.Trim(text4);
					num43 = Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[39] + Conversions.ToString(num2) }, null, null, null), null, "Value", new object[0], null, null, null));
					object left5;
					do
					{
						Type typeFromHandle = typeof(Strings);
						object instance;
						object[] array3 = new object[1] { NewLateBinding.LateGet(instance = NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num2 + 1) }, null, null, null), null, "Value", new object[0], null, null, null) };
						array4 = array3;
						bool[] array5 = new bool[1] { true };
						array6 = array5;
						left5 = NewLateBinding.LateGet(null, typeFromHandle, "UCase", array3, null, null, array5);
						if (array6[0])
						{
							NewLateBinding.LateSetComplex(instance, null, "Value", new object[1] { array4[0] }, null, null, OptimisticSet: true, RValueBase: true);
						}
						if (Operators.ConditionalCompareObjectEqual(left5, Strings.UCase(text4), TextCompare: false))
						{
							num43 = Conversions.ToDecimal(Operators.AddObject(num43, NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[39] + Conversions.ToString(num2 + 1) }, null, null, null), null, "Value", new object[0], null, null, null)));
							num2++;
						}
						left5 = NewLateBinding.LateGet(null, typeof(Strings), "UCase", array4 = new object[1] { NewLateBinding.LateGet(instance = NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num2 + 1) }, null, null, null), null, "Value", new object[0], null, null, null) }, null, null, array6 = new bool[1] { true });
						if (array6[0])
						{
							NewLateBinding.LateSetComplex(instance, null, "Value", new object[1] { array4[0] }, null, null, OptimisticSet: true, RValueBase: true);
						}
					}
					while (!Conversions.ToBoolean(Operators.NotObject(Operators.CompareObjectEqual(left5, Strings.UCase(text4), TextCompare: false))));
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[5] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num43 }, null, null, OptimisticSet: false, RValueBase: true);
					num2++;
					num++;
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			NewLateBinding.LateSet(objectValue4, null, "Name", new object[1] { "Sheet 1" }, null, null);
			NewLateBinding.LateSet(objectValue, null, "DisplayAlerts", new object[1] { false }, null, null);
			NewLateBinding.LateCall(objectValue3, null, "Delete", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateSet(objectValue, null, "DisplayAlerts", new object[1] { true }, null, null);
			ccTextBox ccTextBox2;
			NewLateBinding.LateCall(objectValue2, null, "SaveAs", array4 = new object[1] { (ccTextBox2 = txtFilePath).Text }, null, null, array6 = new bool[1] { true }, IgnoreReturn: true);
			if (array6[0])
			{
				ccTextBox2.Text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[0]), typeof(string));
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

	private void ExcelConvertPayrollATMCHINA()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		int num = 0;
		string[] array = new string[40]
		{
			"", "A", "B", "C", "D", "E", "F", "G", "H", "I",
			"J", "K", "L", "M", "N", "O", "P", "Q", "R", "S",
			"T", "U", "V", "W", "X", "Y", "Z", "AA", "AB", "AC",
			"AD", "AE", "AF", "AG", "AH", "AI", "AJ", "AK", "AL", "AM"
		};
		string[] array2 = new string[40]
		{
			"", "NO.", "NAME OF EMPLOYEE", "DEPARTMENT", "ATM NO.", "ALIAS", "HR. OF WORK", "RATE", "", "TOTAL REGULAR WAGE",
			"ADJ. BASIC", "OVERTIME", "", "", "", "", "ADJ. OT", "TOTAL BASIC & OT AMOUNT", "COLA", "HR. OF LEAVE",
			"LEAVE", "DE MINIMIS BENEFIT", "OTHER BENEFIT", "OTHER FORM OF COMPENSATION", "SIL", "13TH MONTH PAY", "SEPARATION PAY", "RETIREMENT PAY", "TOTAL BENEFIT AMOUNT", "DEDUCTION",
			"", "", "", "", "", "", "TOTAL AMOUNT", "DEDUCTION", "ADJUSTMENT", "NET AMOUNT"
		};
		_ = new string[40]
		{
			"", "", "", "", "", "", "", "", "", "",
			"", "OT", "RD", "SPH", "LH", "ND", "", "", "", "",
			"", "", "", "", "", "", "", "", "", "HMO",
			"PAGIBIG", "PHILHEALTH", "SSS", "TAX WITHHELD", "PAG-IBIG LOAN", "SSS LOAN", "", "COMPANY LOAN", "", ""
		};
		double[] array3 = new double[40]
		{
			0.0, 4.0, 35.0, 15.0, 12.0, 10.0, 8.0, 10.0, 2.5, 10.0,
			9.0, 9.0, 9.0, 9.0, 9.0, 9.0, 10.0, 10.0, 7.0, 8.0,
			10.0, 10.0, 10.0, 15.0, 10.0, 12.0, 12.0, 12.0, 12.0, 9.0,
			10.0, 9.0, 9.0, 9.0, 9.0, 9.0, 12.0, 10.0, 12.0, 15.0
		};
		_ = new string[38]
		{
			"", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT", "RIGHT", "RIGHT", "MIDDLE", "LEFT",
			"MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT",
			"MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "LEFT", "LEFT", "LEFT", "LEFT",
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
		string text3 = "N";
		object objectValue = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Excel.Application"));
		object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Workbooks", new object[0], null, null, null), null, "Add", new object[0], null, null, null));
		object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "Worksheets", new object[1] { 1 }, null, null, null));
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT claim_date, from_date, to_date FROM Payslip_13th WHERE payslip_no = " + lblFormNumber.Text.Trim();
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			Conversions.ToDate(sqlDataReader.GetValue(0));
			Conversions.ToDate(sqlDataReader.GetValue(1));
			Conversions.ToDate(sqlDataReader.GetValue(2));
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		num = 1;
		checked
		{
			object[] array5;
			bool[] array7;
			do
			{
				object instance = objectValue3;
				object[] array4 = new object[1] { num };
				array5 = array4;
				bool[] array6 = new bool[1] { true };
				array7 = array6;
				object instance2 = NewLateBinding.LateGet(instance, null, "Columns", array4, null, null, array6);
				if (array7[0])
				{
					num = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array5[0]), typeof(int));
				}
				NewLateBinding.LateSetComplex(instance2, null, "ColumnWidth", new object[1] { array3[num] }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4" }, null, null, null), null, "Value", new object[1] { array2[num] }, null, null, OptimisticSet: false, RValueBase: true);
				num++;
			}
			while (num <= 38);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "F:G" }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "I:AN" }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
			num = 6;
			DataTable dataTable = myPayslipDSGrid.Tables["RPPayslip"];
			sqlCommand.Connection = sqlConnection;
			sqlConnection.Open();
			sqlCommand.CommandText = "SELECT code, last_name, first_name, middle_name, suffix, alias, department, atm_no FROM (SELECT Employee.code, Employee.last_name, Employee.first_name, Employee.middle_name, Employee.suffix, Employee.alias, (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE employee_code = Employee.code AND [date]  <='" + Conversions.ToString(datSetEnd) + "' ORDER BY [date] DESC) AS department, atm_no FROM Payslip_13th_Detail INNER JOIN Employee ON Payslip_13th_Detail.employee_code = Employee.code WHERE payslip_no = " + lblFormNumber.Text.Trim() + ") AS Employee ORDER BY department ASC, last_name ASC, first_name ASC, middle_name ASC, suffix ASC";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				do
				{
					text = "";
					text3 = "N";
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
					num39 = 0m;
					num40 = 0m;
					num41 = 0m;
					num3 = 0m;
					text2 = "";
					flag = false;
					num2++;
					DataRow[] array8 = dataTable.Select(Conversions.ToString(Operators.ConcatenateObject("employee_code = ", sqlDataReader.GetValue(0))), "salary_rate ASC, salary_rate_type ASC");
					foreach (DataRow dataRow in array8)
					{
						if (!flag)
						{
							flag = true;
							num3 = Conversions.ToDecimal(dataRow["salary_rate"]);
							text2 = Conversions.ToString(dataRow["salary_rate_type"]);
						}
						if (Conversions.ToBoolean(Operators.NotObject(Operators.AndObject(Operators.CompareObjectEqual(num3, dataRow["salary_rate"], TextCompare: false), Operators.CompareObjectEqual(text2, dataRow["salary_rate_type"], TextCompare: false)))))
						{
							if (!((decimal.Compare(num3, 0m) == 0) & (Operators.CompareString(text2, "", TextCompare: false) == 0)))
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num2 }, null, null, OptimisticSet: false, RValueBase: true);
								text = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))));
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader.GetValue(6) }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[4] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Replace(Conversions.ToString(sqlDataReader.GetValue(7)), "-", "") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[5] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader.GetValue(5) }, null, null, OptimisticSet: false, RValueBase: true);
								if (Operators.CompareString(strTripFeatureON, "Y", TextCompare: false) == 0)
								{
									num5 = decimal.Add(decimal.Add(decimal.Add(num5, num10), num8), num9);
									num14 = decimal.Add(decimal.Add(decimal.Add(num14, num13), num11), num12);
								}
								decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num5, num6), num14), num15), num16), num17), num18);
								decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num19, num21), num22), num23), num24), num25), num27), num28);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[6] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num4 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[7] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num3 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text2 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[9] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num5, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num6, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[11] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num14, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[12] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num15, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[13] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num16, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[14] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num17, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[15] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num18, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[16] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num7, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[17] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[18] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num19 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[19] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num20 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[20] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num21 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[21] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num22 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[22] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num23 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[23] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num24 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[24] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num25 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[25] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num26 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[26] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num27 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[27] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num28 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[28] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ",Q" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[29] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num29 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[30] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num30 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[31] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num31 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[32] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num32 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[33] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num33 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[34] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num34 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[35] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num35 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[36] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ")-SUM(AC" + Conversions.ToString(num) + ":AI" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[37] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num36 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[38] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { decimal.Add(decimal.Subtract(decimal.Subtract(decimal.Add(num37, num40), num41), num38), num39) }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[39] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ")-SUM(AC" + Conversions.ToString(num) + ":AI" + Conversions.ToString(num) + ") -AK" + Conversions.ToString(num) + "+AL" + Conversions.ToString(num) }, null, null, OptimisticSet: false, RValueBase: true);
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
								num39 = 0m;
								num40 = 0m;
								num41 = 0m;
							}
							num3 = Conversions.ToDecimal(dataRow["salary_rate"]);
							text2 = Conversions.ToString(dataRow["salary_rate_type"]);
						}
						object left = dataRow["payroll_type"];
						if (Operators.ConditionalCompareObjectEqual(left, "PA", TextCompare: false))
						{
							object left2 = dataRow["day_type_code"];
							if (Operators.ConditionalCompareObjectEqual(left2, 1, TextCompare: false))
							{
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["hour_attendance"]));
								num5 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num5, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 2, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 34, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 41, TextCompare: false))))
							{
								num15 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num15, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 3, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 5, TextCompare: false))))
							{
								num16 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num16, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 4, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 6, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 7, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 8, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 33, TextCompare: false))))
							{
								num17 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num17, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 9, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 16, TextCompare: false))) || (Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 35, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 36, TextCompare: false))) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 42, TextCompare: false))))
							{
								num14 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num14, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 17, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 32, TextCompare: false))) || (Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 37, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 40, TextCompare: false))) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 43, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 44, TextCompare: false))))
							{
								num14 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num14, dataRow["amount"]), dataRow["mwe_amount"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "PAE", TextCompare: false))
						{
							num19 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num19, dataRow["cola"]), dataRow["mwe_cola"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "PAI", TextCompare: false))
						{
							num6 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num6, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "PAO", TextCompare: false))
						{
							num7 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num7, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "PL", TextCompare: false))
						{
							num20 = Conversions.ToDecimal(Operators.AddObject(num20, dataRow["hour_attendance"]));
							num21 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num21, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "D", TextCompare: false))
						{
							num22 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num22, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "TP", TextCompare: false))
						{
							object left3 = dataRow["trip_type_code"];
							if (Operators.ConditionalCompareObjectEqual(left3, 1, TextCompare: false))
							{
								num10 = new decimal(Convert.ToDouble(num10) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, Operators.DivideObject(dataRow["hour_attendance"], 8)));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 2, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 4, TextCompare: false))))
							{
								num8 = new decimal(Convert.ToDouble(num8) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["hour_attendance"]));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 3, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 5, TextCompare: false))))
							{
								num9 = new decimal(Convert.ToDouble(num9) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["hour_attendance"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "TPN", TextCompare: false))
						{
							object left4 = dataRow["trip_type_code"];
							if (Operators.ConditionalCompareObjectEqual(left4, 1, TextCompare: false))
							{
								num13 = new decimal(Convert.ToDouble(num13) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, Operators.DivideObject(dataRow["hour_attendance"], 8)));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left4, 2, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left4, 4, TextCompare: false))))
							{
								num11 = new decimal(Convert.ToDouble(num11) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["hour_attendance"]));
							}
							else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left4, 3, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left4, 5, TextCompare: false))))
							{
								num12 = new decimal(Convert.ToDouble(num12) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
								num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["hour_attendance"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "B", TextCompare: false))
						{
							num23 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num23, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "F", TextCompare: false))
						{
							num24 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num24, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "SEP", TextCompare: false))
						{
							if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 3, TextCompare: false))
							{
								num28 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num28, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else
							{
								num27 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num27, dataRow["amount"]), dataRow["mwe_amount"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "I", TextCompare: false))
						{
							num29 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num29, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "DEC", TextCompare: false))
						{
							if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 1, TextCompare: false))
							{
								num30 = Conversions.ToDecimal(Operators.AddObject(num30, dataRow["amount"]));
							}
							else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 2, TextCompare: false))
							{
								num31 = Conversions.ToDecimal(Operators.AddObject(num31, dataRow["amount"]));
							}
							else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 3, TextCompare: false))
							{
								num32 = Conversions.ToDecimal(Operators.AddObject(num32, dataRow["amount"]));
							}
							else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 4, TextCompare: false))
							{
								num33 = Conversions.ToDecimal(Operators.AddObject(num33, dataRow["amount"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "SIL", TextCompare: false))
						{
							num25 = Conversions.ToDecimal(Operators.AddObject(num25, dataRow["amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "13", TextCompare: false))
						{
							num26 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num26, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "LP", TextCompare: false))
						{
							num34 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num34, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "LS", TextCompare: false))
						{
							num35 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num35, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "LC", TextCompare: false))
						{
							num36 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num36, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "A", TextCompare: false))
						{
							num37 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num37, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "BUO", TextCompare: false))
						{
							num37 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num37, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "AWT", TextCompare: false))
						{
							num38 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num38, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "MLE", TextCompare: false))
						{
							num37 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num37, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "DWT", TextCompare: false))
						{
							num39 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num39, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "A13", TextCompare: false))
						{
							num40 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num40, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "D13", TextCompare: false))
						{
							num41 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num41, dataRow["amount"]), dataRow["mwe_amount"]));
						}
					}
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num2 }, null, null, OptimisticSet: false, RValueBase: true);
					text = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))));
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text }, null, null, OptimisticSet: false, RValueBase: true);
					if (Operators.CompareString(text3, "Y", TextCompare: false) == 0)
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 3 }, null, null, OptimisticSet: false, RValueBase: true);
					}
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader.GetValue(6) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[4] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Replace(Conversions.ToString(sqlDataReader.GetValue(7)), "-", "") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[5] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader.GetValue(5) }, null, null, OptimisticSet: false, RValueBase: true);
					if (Operators.CompareString(strTripFeatureON, "Y", TextCompare: false) == 0)
					{
						num5 = decimal.Add(decimal.Add(decimal.Add(num5, num10), num8), num9);
						num14 = decimal.Add(decimal.Add(decimal.Add(num14, num13), num11), num12);
					}
					decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num5, num6), num14), num15), num16), num17), num18);
					decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num19, num21), num22), num23), num24), num25), num27), num28);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[6] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num4 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[7] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num3 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { text2 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[9] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num5, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num6, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[11] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num14, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[12] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num15, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[13] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num16, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[14] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num17, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[15] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num18, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[16] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Format(num7, "#,##0.00") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[17] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[18] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num19 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[19] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num20 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[20] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num21 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[21] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num22 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[22] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num23 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[23] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num24 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[24] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num25 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[25] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num26 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[26] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num27 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[27] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num28 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[28] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[29] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num29 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[30] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num30 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[31] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num31 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[32] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num32 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[33] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num33 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[34] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num34 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[35] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num35 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[36] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ")-SUM(AC" + Conversions.ToString(num) + ":AI" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[37] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num36 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[38] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { decimal.Add(decimal.Subtract(decimal.Subtract(decimal.Add(num37, num40), num41), num38), num39) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[39] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ")-SUM(AC" + Conversions.ToString(num) + ":AI" + Conversions.ToString(num) + ") -AK" + Conversions.ToString(num) + "+AL" + Conversions.ToString(num) }, null, null, OptimisticSet: false, RValueBase: true);
					num++;
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "H" + Conversions.ToString(num) + ":AM" + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlDouble }, null, null, OptimisticSet: false, RValueBase: true);
			num++;
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { "TOTAL" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":I" + Conversions.ToString(num) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":AN" + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 11 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":AN" + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			int num42 = 9;
			do
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num42] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(" + array[num42] + "6:" + array[num42] + Conversions.ToString(num - 1) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
				num42++;
			}
			while (num42 <= 39);
			decimal num43 = 0m;
			string text4 = "";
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
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Columns", new object[1] { "A" }, null, null, null), null, "ColumnWidth", new object[1] { 20 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Columns", new object[1] { "B" }, null, null, null), null, "ColumnWidth", new object[1] { 20 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Columns", new object[1] { "C" }, null, null, null), null, "ColumnWidth", new object[1] { 20 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Columns", new object[1] { "D" }, null, null, null), null, "ColumnWidth", new object[1] { 30 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Columns", new object[1] { "E" }, null, null, null), null, "ColumnWidth", new object[1] { 25 }, null, null, OptimisticSet: false, RValueBase: true);
			sqlCommand.Connection = sqlConnection;
			sqlConnection.Open();
			sqlCommand.CommandText = "SELECT code, last_name, first_name, middle_name, suffix, alias, department, atm_no FROM (SELECT Employee.code, Employee.last_name, Employee.first_name, Employee.middle_name, Employee.suffix, Employee.alias, (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE employee_code = Employee.code AND [date]  <='" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' ORDER BY [date] DESC) AS department, atm_no FROM Payslip_13th_Detail INNER JOIN Employee ON Payslip_13th_Detail.employee_code = Employee.code WHERE payslip_no = " + lblFormNumber.Text.Trim() + ") AS Employee ORDER BY department ASC, last_name ASC, first_name ASC, middle_name ASC, suffix ASC";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				num = 2;
				num2 = 6;
				do
				{
					num43 = 0m;
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[1] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { "'" + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(7))) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[2] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(1) }, null, null, null))) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[3] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(2) }, null, null, null))) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[4] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Left(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(3) }, null, null, null)), 1) }, null, null, OptimisticSet: false, RValueBase: true);
					text4 = Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(1) }, null, null, null))) + ", " + Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(2) }, null, null, null))) + " " + Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(3) }, null, null, null))) + " " + Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(4) }, null, null, null)));
					text4 = Strings.Trim(text4);
					num43 = Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[39] + Conversions.ToString(num2) }, null, null, null), null, "Value", new object[0], null, null, null));
					object left5;
					do
					{
						Type typeFromHandle = typeof(Strings);
						object instance3;
						object[] array9 = new object[1] { NewLateBinding.LateGet(instance3 = NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num2 + 1) }, null, null, null), null, "Value", new object[0], null, null, null) };
						array5 = array9;
						bool[] array10 = new bool[1] { true };
						array7 = array10;
						left5 = NewLateBinding.LateGet(null, typeFromHandle, "UCase", array9, null, null, array10);
						if (array7[0])
						{
							NewLateBinding.LateSetComplex(instance3, null, "Value", new object[1] { array5[0] }, null, null, OptimisticSet: true, RValueBase: true);
						}
						if (Operators.ConditionalCompareObjectEqual(left5, Strings.UCase(text4), TextCompare: false))
						{
							num43 = Conversions.ToDecimal(Operators.AddObject(num43, NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[39] + Conversions.ToString(num2 + 1) }, null, null, null), null, "Value", new object[0], null, null, null)));
							num2++;
						}
						left5 = NewLateBinding.LateGet(null, typeof(Strings), "UCase", array5 = new object[1] { NewLateBinding.LateGet(instance3 = NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num2 + 1) }, null, null, null), null, "Value", new object[0], null, null, null) }, null, null, array7 = new bool[1] { true });
						if (array7[0])
						{
							NewLateBinding.LateSetComplex(instance3, null, "Value", new object[1] { array5[0] }, null, null, OptimisticSet: true, RValueBase: true);
						}
					}
					while (!Conversions.ToBoolean(Operators.NotObject(Operators.CompareObjectEqual(left5, Strings.UCase(text4), TextCompare: false))));
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[5] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num43 }, null, null, OptimisticSet: false, RValueBase: true);
					num2++;
					num++;
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			NewLateBinding.LateSet(objectValue4, null, "Name", new object[1] { "Sheet 1" }, null, null);
			NewLateBinding.LateSet(objectValue, null, "DisplayAlerts", new object[1] { false }, null, null);
			NewLateBinding.LateCall(objectValue3, null, "Delete", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateSet(objectValue, null, "DisplayAlerts", new object[1] { true }, null, null);
			ccTextBox ccTextBox2;
			NewLateBinding.LateCall(objectValue2, null, "SaveAs", array5 = new object[1] { (ccTextBox2 = txtFilePath).Text }, null, null, array7 = new bool[1] { true }, IgnoreReturn: true);
			if (array7[0])
			{
				ccTextBox2.Text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array5[0]), typeof(string));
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
		DataColumn[] array2 = new DataColumn[11];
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
		DataColumn[] array6 = new DataColumn[9];
		myMonthDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS ref_code, 0 AS period_month, '' AS payroll_type, 0.0 AS salary_rate, '' AS salary_rate_type, 0 AS day_type_code, 0.0 AS hour_absent, 0.0 AS hour_attendance, 0.0 AS hour_tardiness, 0.0 AS hour_undertime, 0 AS detail_code, CONVERT(date, '01/01/0001') AS [date], '' AS detail_name, '' AS remark, 0.0 AS amount, 0.0 AS mwe_amount, 0.0 AS cola, 0.0 AS mwe_cola FROM Payroll WHERE ref_code = 0", selectConnection);
		myMonthDAGrid.Fill(myMonthDSGrid, "RPPayrollContribution");
		array6[0] = myMonthDSGrid.Tables[5].Columns["employee_code"];
		array6[1] = myMonthDSGrid.Tables[5].Columns["ref_code"];
		array6[2] = myMonthDSGrid.Tables[5].Columns["period_month"];
		array6[3] = myMonthDSGrid.Tables[5].Columns["payroll_type"];
		array6[4] = myMonthDSGrid.Tables[5].Columns["salary_rate"];
		array6[5] = myMonthDSGrid.Tables[5].Columns["salary_rate_type"];
		array6[6] = myMonthDSGrid.Tables[5].Columns["day_type_code"];
		array6[7] = myMonthDSGrid.Tables[5].Columns["date"];
		array6[8] = myMonthDSGrid.Tables[5].Columns["detail_code"];
		myMonthDSGrid.Tables[5].PrimaryKey = array6;
		DataColumn[] array7 = new DataColumn[11];
		myMonthDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS ref_code, 0 AS period_month, '' AS payroll_type, 0.0 AS salary_rate, '' AS salary_rate_type, 0 AS day_type_code, 0.0 AS hour_absent, 0.0 AS hour_attendance, 0.0 AS hour_tardiness, 0.0 AS hour_undertime, 0 AS detail_code, CONVERT(date, '01/01/0001') AS [date], '' AS detail_name, '' AS remark, 0.0 AS amount, 0.0 AS mwe_amount, 0.0 AS cola, 0.0 AS mwe_cola, '' AS MWE, 0 AS trip_code, '' AS trip_name, 0 AS trip_type_code, '' AS trip_type_name FROM Payroll WHERE ref_code = 0", selectConnection);
		myMonthDAGrid.Fill(myMonthDSGrid, "RPHiddenBenefit");
		array7[0] = myMonthDSGrid.Tables[6].Columns["employee_code"];
		array7[1] = myMonthDSGrid.Tables[6].Columns["ref_code"];
		array7[2] = myMonthDSGrid.Tables[6].Columns["period_month"];
		array7[3] = myMonthDSGrid.Tables[6].Columns["payroll_type"];
		array7[4] = myMonthDSGrid.Tables[6].Columns["salary_rate"];
		array7[5] = myMonthDSGrid.Tables[6].Columns["salary_rate_type"];
		array7[6] = myMonthDSGrid.Tables[6].Columns["day_type_code"];
		array7[7] = myMonthDSGrid.Tables[6].Columns["date"];
		array7[8] = myMonthDSGrid.Tables[6].Columns["detail_code"];
		array7[9] = myMonthDSGrid.Tables[6].Columns["trip_code"];
		array7[10] = myMonthDSGrid.Tables[6].Columns["trip_type_code"];
		myMonthDSGrid.Tables[6].PrimaryKey = array7;
		DataColumn[] array8 = new DataColumn[8];
		myMonthDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS ref_code, 0 AS period_month, CONVERT(date, '01/01/0001') AS date_day, 0 AS trip_code, '' AS trip_name, 0 AS destination_code, 0 AS trip_type_code, '' AS trip_type_name, '' AS basic_mode, 0.0 AS salary, 0.0 AS eemr, 0.0 AS cola, '' AS mwe, 0.0 AS no_work, 0.0 AS present FROM Payroll WHERE ref_code = 0", selectConnection);
		myMonthDAGrid.Fill(myMonthDSGrid, "RPPayrollTrip");
		array8[0] = myMonthDSGrid.Tables[7].Columns["employee_code"];
		array8[1] = myMonthDSGrid.Tables[7].Columns["ref_code"];
		array8[2] = myMonthDSGrid.Tables[7].Columns["period_month"];
		array8[3] = myMonthDSGrid.Tables[7].Columns["date_day"];
		array8[4] = myMonthDSGrid.Tables[7].Columns["trip_code"];
		array8[5] = myMonthDSGrid.Tables[7].Columns["destination_code"];
		array8[6] = myMonthDSGrid.Tables[7].Columns["trip_type_code"];
		array8[7] = myMonthDSGrid.Tables[7].Columns["basic_mode"];
		myMonthDSGrid.Tables[7].PrimaryKey = array8;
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

	private void CheckPassPayslip()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string text = "";
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		checked
		{
			int num = grdDetail.RowCount - 1;
			for (int i = 0; i <= num; i++)
			{
				if (btnUpdate.Visible)
				{
					sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject("SELECT PaySlip_13th.payslip_no FROM PaySlip_13th INNER JOIN PaySlip_13th_Detail ON PaySlip_13th.payslip_no = PaySlip_13th_Detail.payslip_no WHERE PaySlip_13th.payslip_no <> " + lblFormNumber.Text.Trim() + " AND '" + Strings.Format(datSetBegin, "MM/dd/yyyy") + "' <= to_date And '" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' >= from_date AND salary_type = '" + strSalaryType + "' AND employee_code = ", grdDetail[1, i].Value));
				}
				else
				{
					sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject("SELECT PaySlip_13th.payslip_no FROM PaySlip_13th INNER JOIN PaySlip_13th_Detail ON PaySlip_13th.payslip_no = PaySlip_13th_Detail.payslip_no WHERE '" + Strings.Format(datSetBegin, "MM/dd/yyyy") + "' <= to_date And '" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' >= from_date AND salary_type = '" + strSalaryType + "' AND employee_code = ", grdDetail[1, i].Value));
				}
				SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(text + " Payslip No.: ", sqlDataReader.GetValue(0)), "  "), grdDetail[2, i].Value), '\n'));
					blnPass = false;
				}
				sqlDataReader.Close();
			}
			sqlConnection.Close();
			if (Operators.CompareString(text, "", TextCompare: false) != 0)
			{
				text = "These employees has already been issued payslip.\n" + text;
				modMessagesReturn.CallMessageLongOK(text);
			}
		}
	}

	private void GridDelete()
	{
		myDSGrid.Clear();
	}

	private void GridFill(double dblCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[2];
		myDAGrid = new SqlDataAdapter("SELECT payslip_no, employee_code, RTRIM(RTRIM(Employee.last_name) + ', ' + RTRIM(Employee.first_name) + ' ' + RTRIM(Employee.middle_name) + ' ' + RTRIM(Employee.suffix)) AS employee_name, RTRIM(remark) AS remark, reference_date, RTRIM(reference_no) AS reference_no, RTRIM(bank) AS bank FROM Payslip_13th_Detail INNER JOIN Employee ON Payslip_13th_Detail.employee_code = Employee.code WHERE payslip_no = " + Conversions.ToString(dblCodeNumber), selectConnection);
		myDAGrid.Fill(myDSGrid, "PaySlip_13th_Detail");
		array[0] = myDSGrid.Tables[0].Columns["payslip_no"];
		array[1] = myDSGrid.Tables[0].Columns["employee_code"];
		myDSGrid.Tables[0].PrimaryKey = array;
		grdDetail.DataSource = myDSGrid;
		RefreshButton();
	}

	private void GridUpdatePrimaryKey(double dblCode)
	{
		checked
		{
			int num = myDSGrid.Tables["PaySlip_13th_Detail"].Rows.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				myDSGrid.Tables["PaySlip_13th_Detail"].Rows[i][0] = dblCode;
			}
		}
	}

	private void FillDatabaseRecord(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		string[] array = new string[3] { "INSERT INTO PaySlip_13th_Detail (payslip_no, employee_code, remark, reference_date, reference_no, bank) VALUES (@payslip_no, @employee_code, @remark, @reference_date, @reference_no, @bank)", "UPDATE PaySlip_13th_Detail SET employee_code = @employee_code, remark = @remark, reference_date = @reference_date, reference_no = @reference_no, bank = @bank WHERE payslip_no = @payslip_no AND employee_code = @employee_code", "DELETE PaySlip_13th_Detail WHERE payslip_no = @payslip_no AND employee_code = @employee_code" };
		int num = 0;
		do
		{
			SqlCommand sqlCommand = new SqlCommand(array[num], myConnection, mySQLTransaction);
			sqlCommand.Parameters.Add("@payslip_no", SqlDbType.BigInt, 8, "payslip_no");
			sqlCommand.Parameters.Add("@employee_code", SqlDbType.BigInt, 8, "employee_code");
			sqlCommand.Parameters.Add("@remark", SqlDbType.Char, 100, "remark");
			sqlCommand.Parameters.Add("@reference_date", SqlDbType.Date, 8, "reference_date");
			sqlCommand.Parameters.Add("@reference_no", SqlDbType.Char, 40, "reference_no");
			sqlCommand.Parameters.Add("@bank", SqlDbType.Char, 15, "bank");
			switch (num)
			{
			case 0:
				myDAGrid.InsertCommand = sqlCommand;
				myDAGrid.InsertCommand.Transaction = mySQLTransaction;
				break;
			case 1:
				myDAGrid.UpdateCommand = sqlCommand;
				myDAGrid.UpdateCommand.Transaction = mySQLTransaction;
				break;
			case 2:
				myDAGrid.DeleteCommand = sqlCommand;
				myDAGrid.DeleteCommand.Transaction = mySQLTransaction;
				break;
			}
			num = checked(num + 1);
		}
		while (num <= 2);
		myDAGrid.AcceptChangesDuringUpdate = false;
		myDAGrid.ContinueUpdateOnError = false;
		if (myDSGrid.HasChanges(DataRowState.Added) | myDSGrid.HasChanges(DataRowState.Modified) | myDSGrid.HasChanges(DataRowState.Deleted))
		{
			myDAGrid.Update(myDSGrid.GetChanges(), "PaySlip_13th_Detail");
		}
	}

	private void PayslipAdvanceGridDelete()
	{
		myPayslipAdvanceDSGrid.Clear();
	}

	private void PayslipAdvanceGridFill(double dblCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[4];
		myPayslipAdvanceDAGrid = new SqlDataAdapter("SELECT payslip_no, period_year, period_month, advance_date, employee_code,  adjustment_code, amount FROM PaySlip_13th_Advance WHERE payslip_no = " + Conversions.ToString(dblCodeNumber), selectConnection);
		myPayslipAdvanceDAGrid.Fill(myPayslipAdvanceDSGrid, "PaySlip_13th_Advance");
		array[0] = myPayslipAdvanceDSGrid.Tables[0].Columns["payslip_no"];
		array[1] = myPayslipAdvanceDSGrid.Tables[0].Columns["advance_date"];
		array[2] = myPayslipAdvanceDSGrid.Tables[0].Columns["employee_code"];
		array[3] = myPayslipAdvanceDSGrid.Tables[0].Columns["adjustment_code"];
		myPayslipAdvanceDSGrid.Tables[0].PrimaryKey = array;
		grdAdvance.DataSource = myPayslipAdvanceDSGrid;
	}

	private void PayslipAdvanceGridUpdatePrimaryKey(double dblCode)
	{
		checked
		{
			int num = myPayslipAdvanceDSGrid.Tables["PaySlip_13th_Advance"].Rows.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				myPayslipAdvanceDSGrid.Tables["PaySlip_13th_Advance"].Rows[i][0] = dblCode;
			}
		}
	}

	private void PayslipAdvanceFillDatabaseRecord(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		string[] array = new string[3] { "INSERT INTO PaySlip_13th_Advance (payslip_no, period_year, period_month, advance_date, employee_code, adjustment_code, amount) VALUES (@payslip_no, @period_year, @period_month, @advance_date, @employee_code, @adjustment_code, @amount)", "UPDATE PaySlip_13th_Advance SET period_year = @period_year, period_month = @period_month, amount = @amount WHERE payslip_no = @payslip_no AND advance_date = @advance_date AND employee_code = @employee_code AND adjustment_code = @adjustment_code", "DELETE PaySlip_13th_Advance WHERE payslip_no = @payslip_no AND advance_date = @advance_date AND employee_code = @employee_code AND adjustment_code = @adjustment_code" };
		int num = 0;
		do
		{
			SqlCommand sqlCommand = new SqlCommand(array[num], myConnection, mySQLTransaction);
			sqlCommand.Parameters.Add("@payslip_no", SqlDbType.BigInt, 8, "payslip_no");
			sqlCommand.Parameters.Add("@period_year", SqlDbType.Int, 8, "period_year");
			sqlCommand.Parameters.Add("@period_month", SqlDbType.Int, 8, "period_month");
			sqlCommand.Parameters.Add("@advance_date", SqlDbType.Date, 8, "advance_date");
			sqlCommand.Parameters.Add("@employee_code", SqlDbType.BigInt, 8, "employee_code");
			sqlCommand.Parameters.Add("@adjustment_code", SqlDbType.BigInt, 8, "adjustment_code");
			sqlCommand.Parameters.Add("@amount", SqlDbType.Money, 8, "amount");
			switch (num)
			{
			case 0:
				myPayslipAdvanceDAGrid.InsertCommand = sqlCommand;
				myPayslipAdvanceDAGrid.InsertCommand.Transaction = mySQLTransaction;
				break;
			case 1:
				myPayslipAdvanceDAGrid.UpdateCommand = sqlCommand;
				myPayslipAdvanceDAGrid.UpdateCommand.Transaction = mySQLTransaction;
				break;
			case 2:
				myPayslipAdvanceDAGrid.DeleteCommand = sqlCommand;
				myPayslipAdvanceDAGrid.DeleteCommand.Transaction = mySQLTransaction;
				break;
			}
			num = checked(num + 1);
		}
		while (num <= 2);
		myPayslipAdvanceDAGrid.AcceptChangesDuringUpdate = false;
		myPayslipAdvanceDAGrid.ContinueUpdateOnError = false;
		if (myPayslipAdvanceDSGrid.HasChanges(DataRowState.Added) | myPayslipAdvanceDSGrid.HasChanges(DataRowState.Modified) | myPayslipAdvanceDSGrid.HasChanges(DataRowState.Deleted))
		{
			myPayslipAdvanceDAGrid.Update(myPayslipAdvanceDSGrid.GetChanges(), "PaySlip_13th_Advance");
		}
	}

	public override void RecordIn()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[2];
		bool flag = true;
		DataTable dataTable = myDSGrid.Tables["PaySlip_13th_Detail"];
		txtEmployeeRemark.Text = Strings.Replace(txtEmployeeRemark.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		if (flag)
		{
			sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject("SELECT * FROM Employee_Status WHERE employee_code = ", cmbEmployee.SelectedValue));
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				modMessages.FreezeInfo();
				flag = false;
			}
			sqlDataReader.Close();
		}
		sqlConnection.Close();
		if (!flag)
		{
			return;
		}
		if (btnAdd.Visible)
		{
			array[0] = 0;
		}
		else
		{
			array[0] = lblFormNumber.Text;
		}
		array[1] = RuntimeHelpers.GetObjectValue(cmbEmployee.SelectedValue);
		DataRow dataRow = dataTable.Rows.Find(array);
		if (dataRow != null)
		{
			modMessages.ItemInError();
			cmbEmployee.Focus();
			return;
		}
		dataRow = dataTable.NewRow();
		if (btnAdd.Visible)
		{
			dataRow["payslip_no"] = 0;
		}
		else
		{
			dataRow["payslip_no"] = lblFormNumber.Text;
		}
		dataRow["employee_code"] = RuntimeHelpers.GetObjectValue(cmbEmployee.SelectedValue);
		dataRow["employee_name"] = cmbEmployee.Text.Trim();
		dataRow["remark"] = txtEmployeeRemark.Text.Trim();
		dataRow["reference_no"] = "";
		dataRow["bank"] = "";
		dataTable.Rows.Add(dataRow);
		RefreshButton();
		cmbEmployee.Focus();
	}

	public override void RecordOut()
	{
		object[] array = new object[2];
		DataTable dataTable = myDSGrid.Tables["PaySlip_13th_Detail"];
		array[0] = RuntimeHelpers.GetObjectValue(grdDetail[0, grdDetail.CurrentCell.RowIndex].Value);
		array[1] = RuntimeHelpers.GetObjectValue(grdDetail[1, grdDetail.CurrentCell.RowIndex].Value);
		cmbEmployee.SelectedValue = RuntimeHelpers.GetObjectValue(grdDetail[1, grdDetail.CurrentCell.RowIndex].Value);
		txtEmployeeRemark.Text = Strings.RTrim(Conversions.ToString(grdDetail[3, grdDetail.CurrentCell.RowIndex].Value));
		dataTable.Rows.Find(array)?.Delete();
		RefreshButton();
		cmbEmployee.Focus();
	}

	private void RecordOutAdvance(int intHereEmployeeCode)
	{
		_ = new object[4];
		DataRow[] array = myPayslipAdvanceDSGrid.Tables["PaySlip_13th_Advance"].Select("employee_code = " + Conversions.ToString(intHereEmployeeCode));
		for (int i = 0; i < array.Length; i = checked(i + 1))
		{
			array[i]?.Delete();
		}
	}

	private void RecordOutAdvanceAll(int intHereFormNo)
	{
		_ = new object[4];
		DataRow[] array = myPayslipAdvanceDSGrid.Tables["PaySlip_13th_Advance"].Select("payslip_no = " + Conversions.ToString(intHereFormNo));
		for (int i = 0; i < array.Length; i = checked(i + 1))
		{
			array[i]?.Delete();
		}
	}

	private void RefreshButton()
	{
		if (grdDetail.RowCount > 0)
		{
			btnArrowUp.Enabled = true;
		}
		else
		{
			btnArrowUp.Enabled = false;
		}
		if (cmbEmployee.Items.Count > 0)
		{
			btnArrowDown.Enabled = true;
			btnArrowDownDouble.Enabled = true;
		}
		else
		{
			btnArrowDown.Enabled = false;
			btnArrowDownDouble.Enabled = false;
		}
	}

	public void LoadEmployee()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[2];
		bool flag = false;
		string text = "";
		bool flag2 = true;
		DataTable dataTable = myDSGrid.Tables["PaySlip_13th_Detail"];
		if (!flag2)
		{
			return;
		}
		Enabled = false;
		if (!flag2)
		{
			return;
		}
		cmbEmployee.SelectedIndex = 0;
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		checked
		{
			int num = cmbEmployee.Items.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				flag2 = true;
				sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject("SELECT * FROM Employee_Status WHERE employee_code = ", cmbEmployee.SelectedValue));
				SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					text = ((Operators.CompareString(text, "", TextCompare: false) != 0) ? (text + "Employee: " + cmbEmployee.Text.Trim() + " has been freezed.\n") : ("Employee: " + cmbEmployee.Text.Trim() + " has been freezed.\n"));
					flag2 = false;
				}
				sqlDataReader.Close();
				if (flag2)
				{
					if (btnAdd.Visible)
					{
						array[0] = 0;
					}
					else
					{
						array[0] = lblFormNumber.Text;
					}
					array[1] = RuntimeHelpers.GetObjectValue(cmbEmployee.SelectedValue);
					DataRow dataRow = dataTable.Rows.Find(array);
					if (dataRow == null)
					{
						flag = true;
						dataRow = dataTable.NewRow();
						if (btnAdd.Visible)
						{
							dataRow["payslip_no"] = 0;
						}
						else
						{
							dataRow["payslip_no"] = lblFormNumber.Text;
						}
						dataRow["employee_code"] = RuntimeHelpers.GetObjectValue(cmbEmployee.SelectedValue);
						dataRow["employee_name"] = cmbEmployee.Text.Trim();
						dataRow["remark"] = "";
						dataTable.Rows.Add(dataRow);
					}
				}
				if (cmbEmployee.SelectedIndex + 1 <= cmbEmployee.Items.Count - 1)
				{
					cmbEmployee.SelectedIndex += 1;
				}
			}
			sqlConnection.Close();
			if (Operators.CompareString(text, "", TextCompare: false) != 0)
			{
				modMessagesReturn.CallMessageLongOK(text);
			}
			if (flag)
			{
				modMessages.DoneLoadInfo("Employee");
			}
			Enabled = true;
			RefreshButton();
			cmbDepartment.Focus();
		}
	}

	public void LoadEmployeeAll()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[2];
		bool flag = false;
		string text = "";
		bool flag2 = true;
		DataTable dataTable = myDSGrid.Tables["PaySlip_13th_Detail"];
		if (!flag2)
		{
			return;
		}
		Enabled = false;
		if (!flag2)
		{
			return;
		}
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		cmbDepartment.SelectedIndex = 0;
		checked
		{
			int num = cmbDepartment.Items.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				cmbGrouping.SelectedIndex = 0;
				int num2 = cmbGrouping.Items.Count - 1;
				for (int j = 0; j <= num2; j++)
				{
					if (cmbEmployee.Items.Count > 0)
					{
						cmbEmployee.SelectedIndex = 0;
						int num3 = cmbEmployee.Items.Count - 1;
						for (int k = 0; k <= num3; k++)
						{
							flag2 = true;
							sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject("SELECT * FROM Employee_Status WHERE employee_code = ", cmbEmployee.SelectedValue));
							SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
							if (sqlDataReader.Read())
							{
								text = ((Operators.CompareString(text, "", TextCompare: false) != 0) ? (text + "Employee: " + cmbEmployee.Text.Trim() + " has been freezed.\n") : ("Employee: " + cmbEmployee.Text.Trim() + " has been freezed.\n"));
								flag2 = false;
							}
							sqlDataReader.Close();
							if (flag2)
							{
								if (btnAdd.Visible)
								{
									array[0] = 0;
								}
								else
								{
									array[0] = lblFormNumber.Text;
								}
								array[1] = RuntimeHelpers.GetObjectValue(cmbEmployee.SelectedValue);
								DataRow dataRow = dataTable.Rows.Find(array);
								if (dataRow == null)
								{
									flag = true;
									dataRow = dataTable.NewRow();
									if (btnAdd.Visible)
									{
										dataRow["payslip_no"] = 0;
									}
									else
									{
										dataRow["payslip_no"] = lblFormNumber.Text;
									}
									dataRow["employee_code"] = RuntimeHelpers.GetObjectValue(cmbEmployee.SelectedValue);
									dataRow["employee_name"] = cmbEmployee.Text.Trim();
									dataRow["remark"] = "";
									dataTable.Rows.Add(dataRow);
								}
							}
							if (cmbEmployee.SelectedIndex + 1 <= cmbEmployee.Items.Count - 1)
							{
								cmbEmployee.SelectedIndex += 1;
							}
						}
					}
					if (cmbGrouping.SelectedIndex + 1 <= cmbGrouping.Items.Count - 1)
					{
						cmbGrouping.SelectedIndex += 1;
					}
				}
				if (cmbDepartment.SelectedIndex + 1 <= cmbDepartment.Items.Count - 1)
				{
					cmbDepartment.SelectedIndex += 1;
				}
			}
			sqlConnection.Close();
			if (Operators.CompareString(text, "", TextCompare: false) != 0)
			{
				modMessagesReturn.CallMessageLongOK(text);
			}
			if (flag)
			{
				modMessages.DoneLoadInfo("Employee");
			}
			Enabled = true;
			RefreshButton();
			cmbDepartment.Focus();
		}
	}

	public override void ProcessAdd()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		blnPass = true;
		ValidateData();
		if (blnPass)
		{
			myConnection.Open();
			sqlCommand.Connection = myConnection;
			sqlCommand.CommandText = "SELECT period_year, period_month FROM Payroll_Posting WHERE '" + Strings.Format(datSetBegin, "MM/dd/yyyy") + "' <= to_date  AND '" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' >= from_date";
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				blnPass = false;
				modMessages.PostPeriodError(new DateTime(Conversions.ToInteger(sqlDataReader.GetValue(0)), Conversions.ToInteger(sqlDataReader.GetValue(1)), 1));
			}
			sqlDataReader.Close();
			myConnection.Close();
		}
		if (!blnPass || modMessages.AddMessage() != 1)
		{
			return;
		}
		Enabled = false;
		blnComputeAdvance = true;
		blnPayslipShow = false;
		ProcessPayslip();
		myConnection.Open();
		sqlCommand.Connection = myConnection;
		SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
		sqlCommand.CommandText = "INSERT INTO PaySlip_13th (claim_date, from_date, to_date, upper_remark, tax_period_month, tax_period_year, tax_from_date, tax_to_date, salary_type, range_type, advance_13th_month, advance_weekly_tax, advance_semi_tax, remark, status, approved_by, approval_code, encoded_by) VALUES (@claim_date, @from_date, @to_date, @upper_remark, @tax_period_month, @tax_period_year, @tax_from_date, @tax_to_date, @salary_type, @range_type, @advance_13th_month, @advance_weekly_tax, @advance_semi_tax, @remark, @status, @approved_by, @approval_code, @encoded_by); SELECT SCOPE_IDENTITY()";
		sqlCommand.Parameters.AddWithValue("@claim_date", Strings.Format(dtpClaimDate.Value, "MM/dd/yyyy"));
		sqlCommand.Parameters.AddWithValue("@from_date", Strings.Format(datSetBegin, "MM/dd/yyyy"));
		sqlCommand.Parameters.AddWithValue("@to_date", Strings.Format(datSetEnd, "MM/dd/yyyy"));
		sqlCommand.Parameters.AddWithValue("@upper_remark", txtUpperRemark.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@tax_period_month", intGlobeTaxPeriodMonth);
		sqlCommand.Parameters.AddWithValue("@tax_period_year", intGlobeTaxPeriodYear);
		sqlCommand.Parameters.AddWithValue("@tax_from_date", Strings.Format(datGlobeTaxStartPeriod, "MM/dd/yyyy"));
		sqlCommand.Parameters.AddWithValue("@tax_to_date", Strings.Format(datGlobeTaxEndPeriod, "MM/dd/yyyy"));
		sqlCommand.Parameters.AddWithValue("@salary_type", strSalaryType);
		sqlCommand.Parameters.AddWithValue("@range_type", strRangeType);
		sqlCommand.Parameters.AddWithValue("@advance_13th_month", "N");
		sqlCommand.Parameters.AddWithValue("@advance_weekly_tax", "N");
		sqlCommand.Parameters.AddWithValue("@advance_semi_tax", "N");
		sqlCommand.Parameters.AddWithValue("@remark", txtRemark.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@status", 0);
		sqlCommand.Parameters.AddWithValue("@approved_by", 0);
		sqlCommand.Parameters.AddWithValue("@approval_code", 0);
		sqlCommand.Parameters.AddWithValue("@encoded_by", modVariable.strShareCurrentEmployee);
		lblFormNumber.Text = Conversions.ToString(sqlCommand.ExecuteScalar());
		sqlCommand.Parameters.AddWithValue("@payslip_no", lblFormNumber.Text);
		GridUpdatePrimaryKey(Conversions.ToDouble(lblFormNumber.Text.Trim()));
		FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
		PayslipAdvanceGridUpdatePrimaryKey(Conversions.ToDouble(lblFormNumber.Text.Trim()));
		PayslipAdvanceFillDatabaseRecord(ref myConnection, ref mySQLTransaction);
		modFunctions.AddProcess(strAccessForm, 1, Conversions.ToDecimal(lblFormNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
		mySQLTransaction.Commit();
		myDSGrid.AcceptChanges();
		myPayslipAdvanceDSGrid.AcceptChanges();
		myConnection.Close();
		if (optExcelFormat.Checked)
		{
			txtFilePath.Text = Strings.Replace(txtFilePath.Text, "_NEW", "_" + lblFormNumber.Text.Trim());
			ExcelConvertPayroll();
			Enabled = true;
			modMessages.DoneFileInfo();
		}
		else if (optATMExcelFormat.Checked)
		{
			txtFilePath.Text = Strings.Replace(txtFilePath.Text, "_ATMNEW", "_" + lblFormNumber.Text.Trim());
			ExcelConvertPayrollATMMetro();
			Enabled = true;
			modMessages.DoneFileInfo();
		}
		else if (optATMBPIExcelFormat.Checked)
		{
			txtFilePath.Text = Strings.Replace(txtFilePath.Text, "_ATMNEW", "_" + lblFormNumber.Text.Trim());
			ExcelConvertPayrollATMBPI();
			Enabled = true;
			modMessages.DoneFileInfo();
		}
		else if (optATMAUBExcelFormat.Checked)
		{
			txtFilePath.Text = Strings.Replace(txtFilePath.Text, "_ATMNEW", "_" + lblFormNumber.Text.Trim());
			ExcelConvertPayrollATMAUB();
			Enabled = true;
			modMessages.DoneFileInfo();
		}
		else if (optATMCHINAExcelFormat.Checked)
		{
			txtFilePath.Text = Strings.Replace(txtFilePath.Text, "_ATMNEW", "_" + lblFormNumber.Text.Trim());
			ExcelConvertPayrollATMCHINA();
			Enabled = true;
			modMessages.DoneFileInfo();
		}
		else if (optATMBDOExcelFormat.Checked)
		{
			txtFilePath.Text = Strings.Replace(txtFilePath.Text, "_ATMNEW", "_" + lblFormNumber.Text.Trim());
			ExcelConvertPayrollATMBDO();
			Enabled = true;
			modMessages.DoneFileInfo();
		}
		else
		{
			if (blnPayslipShow)
			{
				ProcessPayslipShow();
			}
			Enabled = true;
		}
		modMessages.DoneAddInfo();
		ModeEnable();
		ModeEdit();
		btnReport.Enabled = true;
		dtpClaimDate.Focus();
	}

	public override void ProcessUpdate()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = myConnection;
		blnPass = true;
		if (Operators.CompareString(modVariable.strShareUserAccessAllDepartment, "Y", TextCompare: false) != 0)
		{
			CheckDeparmentAccess();
		}
		ValidateData();
		if (blnPass)
		{
			myConnection.Open();
			sqlCommand.Connection = myConnection;
			sqlCommand.CommandText = "SELECT period_year, period_month FROM Payroll_Posting WHERE '" + Strings.Format(datSetBegin, "MM/dd/yyyy") + "' <= to_date  AND '" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' >= from_date";
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				blnPass = false;
				modMessages.PostPeriodError(new DateTime(Conversions.ToInteger(sqlDataReader.GetValue(0)), Conversions.ToInteger(sqlDataReader.GetValue(1)), 1));
			}
			sqlDataReader.Close();
			myConnection.Close();
		}
		if (!blnPass || modMessages.UpdateMessage() != 1)
		{
			return;
		}
		Enabled = false;
		blnComputeAdvance = true;
		RecordOutAdvanceAll(Conversions.ToInteger(lblFormNumber.Text.Trim()));
		blnPayslipShow = false;
		ProcessPayslip();
		myConnection.Open();
		SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
		sqlCommand.CommandText = "UPDATE PaySlip_13th SET updated_date = @updated_date, claim_date = @claim_date, from_date = @from_date, to_date = @to_date, upper_remark = @upper_remark, tax_period_month = @tax_period_month, tax_period_year = @tax_period_year, tax_from_date = @tax_from_date, tax_to_date = @tax_to_date, salary_type = @salary_type, range_type = @range_type, advance_13th_month = @advance_13th_month, advance_weekly_tax = @advance_weekly_tax, advance_semi_tax = @advance_semi_tax, remark = @remark WHERE payslip_no = @payslip_no";
		sqlCommand.Parameters.AddWithValue("@updated_date", DateAndTime.Now);
		lblUpdateDate.Text = "UD " + Strings.Format(DateAndTime.Now, "MM/dd/yyyy hh:mm:ss");
		sqlCommand.Parameters.AddWithValue("@payslip_no", lblFormNumber.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@claim_date", Strings.Format(dtpClaimDate.Value, "MM/dd/yyyy"));
		sqlCommand.Parameters.AddWithValue("@from_date", Strings.Format(datSetBegin, "MM/dd/yyyy"));
		sqlCommand.Parameters.AddWithValue("@to_date", Strings.Format(datSetEnd, "MM/dd/yyyy"));
		sqlCommand.Parameters.AddWithValue("@upper_remark", txtUpperRemark.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@tax_period_month", intGlobeTaxPeriodMonth);
		sqlCommand.Parameters.AddWithValue("@tax_period_year", intGlobeTaxPeriodYear);
		sqlCommand.Parameters.AddWithValue("@tax_from_date", Strings.Format(datGlobeTaxStartPeriod, "MM/dd/yyyy"));
		sqlCommand.Parameters.AddWithValue("@tax_to_date", Strings.Format(datGlobeTaxEndPeriod, "MM/dd/yyyy"));
		sqlCommand.Parameters.AddWithValue("@salary_type", strSalaryType);
		sqlCommand.Parameters.AddWithValue("@range_type", strRangeType);
		sqlCommand.Parameters.AddWithValue("@advance_13th_month", "N");
		sqlCommand.Parameters.AddWithValue("@advance_weekly_tax", "N");
		sqlCommand.Parameters.AddWithValue("@advance_semi_tax", "N");
		sqlCommand.Parameters.AddWithValue("@remark", txtRemark.Text.Trim());
		sqlCommand.ExecuteNonQuery();
		FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
		PayslipAdvanceFillDatabaseRecord(ref myConnection, ref mySQLTransaction);
		modFunctions.AddProcess(strAccessForm, 3, Conversions.ToDecimal(lblFormNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
		mySQLTransaction.Commit();
		myDSGrid.AcceptChanges();
		myPayslipAdvanceDSGrid.AcceptChanges();
		myConnection.Close();
		if (optExcelFormat.Checked)
		{
			ExcelConvertPayroll();
			Enabled = true;
			modMessages.DoneFileInfo();
		}
		else if (optATMExcelFormat.Checked)
		{
			ExcelConvertPayrollATMMetro();
			Enabled = true;
			modMessages.DoneFileInfo();
		}
		else if (optATMBPIExcelFormat.Checked)
		{
			ExcelConvertPayrollATMBPI();
			Enabled = true;
			modMessages.DoneFileInfo();
		}
		else if (optATMAUBExcelFormat.Checked)
		{
			ExcelConvertPayrollATMAUB();
			Enabled = true;
			modMessages.DoneFileInfo();
		}
		else if (optATMCHINAExcelFormat.Checked)
		{
			ExcelConvertPayrollATMCHINA();
			Enabled = true;
			modMessages.DoneFileInfo();
		}
		else if (optATMBDOExcelFormat.Checked)
		{
			ExcelConvertPayrollATMBDO();
			Enabled = true;
			modMessages.DoneFileInfo();
		}
		else
		{
			if (blnPayslipShow)
			{
				ProcessPayslipShow();
			}
			Enabled = true;
		}
		modMessages.DoneUpdateInfo();
		dtpClaimDate.Focus();
	}

	public override void ProcessVoid()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		blnPass = true;
		sqlCommand.Connection = myConnection;
		myConnection.Open();
		sqlCommand.Connection = myConnection;
		sqlCommand.CommandText = "SELECT period_year, period_month FROM Payroll_Posting WHERE '" + Strings.Format(datSetBegin, "MM/dd/yyyy") + "' <= to_date  AND '" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' >= from_date";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.PostPeriodError(new DateTime(Conversions.ToInteger(sqlDataReader.GetValue(0)), Conversions.ToInteger(sqlDataReader.GetValue(1)), 1));
			blnPass = false;
		}
		sqlDataReader.Close();
		myConnection.Close();
		if (Operators.CompareString(modVariable.strShareUserAccessAllDepartment, "Y", TextCompare: false) != 0)
		{
			CheckDeparmentAccess();
		}
		if (blnPass && modMessages.DeleteMessage() == 1)
		{
			Enabled = false;
			myConnection.Open();
			sqlCommand.Connection = myConnection;
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.Parameters.AddWithValue("@payslip_no", lblFormNumber.Text.Trim());
			sqlCommand.CommandText = "DELETE FROM PaySlip_13th_Detail WHERE payslip_no = @payslip_no";
			sqlCommand.ExecuteNonQuery();
			sqlCommand.CommandText = "DELETE FROM PaySlip_13th_Advance WHERE payslip_no = @payslip_no";
			sqlCommand.ExecuteNonQuery();
			sqlCommand.CommandText = "DELETE FROM PaySlip_13th WHERE payslip_no = @payslip_no";
			sqlCommand.ExecuteNonQuery();
			modFunctions.AddProcess(strAccessForm, 2, Conversions.ToDecimal(lblFormNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myDSGrid.AcceptChanges();
			myPayslipAdvanceDSGrid.AcceptChanges();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneDeleteInfo();
			Close();
		}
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
			if (btnUpdate.Visible)
			{
				sqlCommand.CommandText = "SELECT SUM(amount) FROM PaySlip_13th_Advance WHERE payslip_no <> " + lblFormNumber.Text.Trim() + " AND adjustment_code = " + Conversions.ToString(5) + " AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND advance_date BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "'";
			}
			else
			{
				sqlCommand.CommandText = "SELECT SUM(amount) FROM PaySlip_13th_Advance WHERE adjustment_code = " + Conversions.ToString(5) + " AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND advance_date BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "'";
			}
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
		dataTable = myPayslipAdvanceDSGrid.Tables["PaySlip_13th_Advance"];
		if (btnAdd.Visible)
		{
			array2[0] = 0;
		}
		else
		{
			array2[0] = lblFormNumber.Text;
		}
		array2[1] = Strings.Format(datSetEnd, "MM/dd/yyyy");
		array2[2] = intEmployeeCode;
		array2[3] = 5;
		dataRow = dataTable.Rows.Find(array2);
		if (dataRow == null)
		{
			dataRow = dataTable.NewRow();
			if (btnAdd.Visible)
			{
				dataRow["payslip_no"] = 0;
			}
			else
			{
				dataRow["payslip_no"] = lblFormNumber.Text;
			}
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
			dataTable = myPayslipAdvanceDSGrid.Tables["PaySlip_13th_Advance"];
			if (btnAdd.Visible)
			{
				array2[0] = 0;
			}
			else
			{
				array2[0] = lblFormNumber.Text;
			}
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
				if (btnAdd.Visible)
				{
					dataRow["payslip_no"] = 0;
				}
				else
				{
					dataRow["payslip_no"] = lblFormNumber.Text;
				}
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
		int companyMonthlyRateMinimumDay = modFunctions.GetCompanyMonthlyRateMinimumDay();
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
		double num17 = default;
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
				num17 = Conversions.ToDouble(sqlDataReader.GetValue(0));
			}
			sqlDataReader.Close();
		}
		else
		{
			num17 = 0.0;
		}
		int num18 = 0;
		int num19 = 0;
		if (Operators.CompareString(strSalaryType, "D", TextCompare: false) == 0)
		{
			num19 = 0;
			num18 = 0;
		}
		else if (Operators.CompareString(strRangeType, "1", TextCompare: false) == 0)
		{
			num19 = 0;
			num18 = 0;
		}
		else if (Operators.CompareString(strRangeType, "2", TextCompare: false) == 0)
		{
			num19 = 1;
			num18 = 1;
		}
		else if (Operators.CompareString(strRangeType, "W", TextCompare: false) == 0)
		{
			num19 = 0;
			num18 = 1;
		}
		if (Operators.CompareString(strRangeType, "N", TextCompare: false) == 0)
		{
			lblRangeTypeData.Text = "";
		}
		else if (Operators.CompareString(strRangeType, "1", TextCompare: false) == 0)
		{
			lblRangeTypeData.Text = "1st Half of the Month";
		}
		else if (Operators.CompareString(strRangeType, "2", TextCompare: false) == 0)
		{
			lblRangeTypeData.Text = "2nd Half of the Month";
		}
		else
		{
			lblRangeTypeData.Text = "Whole Month";
		}
		int num20 = num19;
		int num21 = num18;
		checked
		{
			DateTime dateTime2 = default;
			DateTime dateTime3 = default;
			SqlDataReader sqlDataReader;
			for (int i = num20; i <= num21; i++)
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
					int num22 = 0;
					sqlCommand.CommandText = "SELECT [start_date], end_date FROM Employee_Employment WHERE '" + Conversions.ToString(dateTime2) + "' <= end_date AND '" + Conversions.ToString(dateTime3) + "' >= [start_date] AND employee_code = " + Conversions.ToString(intEmployeeCode);
					sqlDataReader = sqlCommand.ExecuteReader();
					if (sqlDataReader.Read())
					{
						num22 = ((!Operators.ConditionalCompareObjectLess(sqlDataReader.GetValue(0), dateTime2, TextCompare: false)) ? ((int)(DateAndTime.DateDiff(DateInterval.Day, Conversions.ToDate(sqlDataReader.GetValue(0)), Conversions.ToDate(sqlDataReader.GetValue(1))) + 1)) : ((int)(DateAndTime.DateDiff(DateInterval.Day, dateTime2, Conversions.ToDate(sqlDataReader.GetValue(1))) + 1)));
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
					sqlCommand2.CommandText = "SELECT first_half, second_half FROM Payroll WHERE ref_code = " + Conversions.ToString(num17);
					SqlDataReader sqlDataReader2 = sqlCommand2.ExecuteReader();
					if (sqlDataReader2.Read())
					{
						d3 = Conversions.ToDecimal(sqlDataReader2.GetValue(0));
						Conversions.ToDecimal(sqlDataReader2.GetValue(1));
					}
					sqlDataReader2.Close();
					sqlCommand2.CommandText = "SELECT Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM Payroll_Attendance INNER JOIN Payroll ON Payroll_Attendance.ref_code = Payroll.ref_code WHERE day_type_code = " + Conversions.ToString(1) + " AND Payroll_Attendance.ref_code = " + Conversions.ToString(num17) + " AND date_day BETWEEN '" + Strings.Format(dateTime2, "MM/dd/yyyy") + "' AND '" + Strings.Format(dateTime3, "MM/dd/yyyy") + "' GROUP BY  Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, period_month";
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
						num16 = ((num22 < companyMonthlyRateMinimumDay) ? decimal.Multiply(decimal.Multiply(d2, decimal.Divide(num4, 8m)), d) : decimal.Subtract(d2: (decimal.Compare(decimal.Divide(num5, 8m), d3) < 0) ? decimal.Multiply(decimal.Multiply(d2, decimal.Divide(num5, 8m)), d) : decimal.Divide(num8, 2m), d1: decimal.Divide(num8, 2m)));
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
						array[1] = num17;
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
							dataRow["ref_code"] = num17;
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
					sqlCommand.CommandText = "SELECT Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM (SELECT Payroll_Attendance.ref_code, date_day, salary, salary_type, eemr, mwe, day_type_code,  (SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= Payroll_Attendance.date_day AND Day_Type_Rate_Detail.day_type_code = Payroll_Attendance.day_type_code  ORDER BY [date] DESC) AS day_type_rate_value, [absent], present, tardiness, undertime FROM Payroll_Attendance WHERE Payroll_Attendance.ref_code = " + Conversions.ToString(num17) + " AND day_type_code <> " + Conversions.ToString(1) + " AND date_day BETWEEN '" + Conversions.ToString(dateTime2) + "' AND '" + Conversions.ToString(dateTime3) + "') AS Payroll_Attendance INNER JOIN Payroll ON Payroll_Attendance.ref_code = Payroll.ref_code GROUP BY Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month";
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
							array[1] = num17;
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
								dataRow["ref_code"] = num17;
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
							sqlCommand2.CommandText = "SELECT Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM Payroll_Attendance INNER JOIN Payroll ON Payroll_Attendance.ref_code = Payroll.ref_code WHERE date_day BETWEEN '" + Strings.Format(dateTime4, "MM/dd/yyyy") + "' AND '" + Strings.Format(dateTime5, "MM/dd/yyyy") + "' AND day_type_code = " + Conversions.ToString(1) + " AND Payroll_Attendance.ref_code = " + Conversions.ToString(num17) + " AND salary_type = 'M' GROUP BY Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, period_month";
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
								array[1] = num17;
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
									dataRow["ref_code"] = num17;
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
					sqlCommand.CommandText = "SELECT Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM (SELECT Payroll_Attendance.ref_code, date_day, salary, salary_type, eemr, mwe, day_type_code,  (SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= Payroll_Attendance.date_day AND Day_Type_Rate_Detail.day_type_code = Payroll_Attendance.day_type_code  ORDER BY [date] DESC) AS day_type_rate_value, [absent], present, tardiness, undertime FROM Payroll_Attendance WHERE ref_code = " + Conversions.ToString(num17) + " AND salary_type = 'M' AND day_type_code <> " + Conversions.ToString(1) + " AND date_day BETWEEN '" + Conversions.ToString(dateTime2) + "' AND '" + Conversions.ToString(dateTime3) + "') AS Payroll_Attendance INNER JOIN Payroll ON Payroll_Attendance.ref_code = Payroll.ref_code GROUP BY Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month";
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
							array[1] = num17;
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
								dataRow["ref_code"] = num17;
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
						sqlCommand.CommandText = "SELECT Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM (SELECT Payroll_Attendance.ref_code, date_day, salary, salary_type, eemr, mwe, day_type_code,  (SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= Payroll_Attendance.date_day AND Day_Type_Rate_Detail.day_type_code = Payroll_Attendance.day_type_code  ORDER BY [date] DESC) AS day_type_rate_value, [absent], present, tardiness, undertime FROM Payroll_Attendance WHERE ref_code = " + Conversions.ToString(num17) + " AND salary_type = 'D' AND date_day BETWEEN '" + Conversions.ToString(dateTime2) + "' AND '" + Conversions.ToString(dateTime3) + "') AS Payroll_Attendance INNER JOIN Payroll ON Payroll_Attendance.ref_code = Payroll.ref_code GROUP BY Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month";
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
								array[1] = num17;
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
									dataRow["ref_code"] = num17;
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
						array[1] = num17;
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
							dataRow["ref_code"] = num17;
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
				array[1] = num17;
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
						dataRow["ref_code"] = num17;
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
			int num23 = 0;
			do
			{
				sqlCommand.CommandText = "SELECT ref_code, SUM(cola_amount) AS cola_amount, SUM(mwecola_amount) AS  mwecola_amount FROM ( SELECT ref_code, day_type_code, cola, mwe, CASE mwe WHEN 'N' THEN CASE WHEN present > 0 THEN cola " + array3[num23] + " ELSE 0 END ELSE 0 END AS cola_amount, CASE mwe WHEN 'Y' THEN CASE WHEN present > 0 THEN cola " + array3[num23] + " ELSE 0 END ELSE 0 END AS mwecola_amount FROM ( SELECT Payroll_Attendance.ref_code, date_day, day_type_code, cola, mwe, SUM([absent]) AS [absent], SUM(present) AS present FROM Payroll_Attendance INNER JOIN Payroll ON Payroll_Attendance.ref_code = Payroll.ref_code WHERE day_type_code IN (" + array2[num23] + ") AND Payroll.employee_code = " + Conversions.ToString(intEmployeeCode) + " AND Payroll_Attendance.date_day BETWEEN '" + Conversions.ToString(dateTime2) + "' AND '" + Conversions.ToString(dateTime3) + "' GROUP BY Payroll_Attendance.ref_code, date_day, day_type_code, cola, mwe  ) AS Payroll_ECOLA) AS Payroll_ECOLA GROUP BY ref_code";
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					array[0] = intEmployeeCode;
					array[1] = num17;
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
							dataRow["ref_code"] = num17;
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
				num23++;
			}
			while (num23 <= 2);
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
		sqlCommand.CommandText = "SELECT SUM(amount) FROM PaySlip_13th_Advance WHERE adjustment_code = " + Conversions.ToString(5) + " AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND advance_date BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "'";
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
		sqlCommand.CommandText = "SELECT SUM(amount) FROM PaySlip_13th_Advance WHERE (adjustment_code = " + Conversions.ToString(1) + " OR adjustment_code = " + Conversions.ToString(2) + " ) AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND advance_date BETWEEN '" + Conversions.ToString(datHereStart) + "' AND '" + Conversions.ToString(datHereEnd) + "'";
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
		sqlCommand.CommandText = "SELECT SUM(amount) FROM PaySlip_13th_Advance WHERE (adjustment_code = " + Conversions.ToString(5) + ") And employee_code = " + Conversions.ToString(intEmployeeCode) + " And advance_date BETWEEN '" + Conversions.ToString(datHereStart) + "' AND '" + Conversions.ToString(datHereEnd) + "'";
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
		if (intPeriodMonth == 13)
		{
			intPeriodMonth = 13;
		}
		DataTable dataTable = myMonthDSGrid.Tables["RPPayrollAnnual"];
		DataRow[] array2 = dataTable.Select("employee_code = " + Conversions.ToString(intEmployeeCode) + " AND (payroll_type = 'ER' OR payroll_type = '13' OR payroll_type = 'SIL')");
		foreach (DataRow dataRow in array2)
		{
			object left = dataRow["payroll_type"];
			if (Operators.ConditionalCompareObjectEqual(left, "13", TextCompare: false))
			{
				num = Conversions.ToDecimal(Operators.AddObject(num, dataRow["amount"]));
			}
			else if (Operators.ConditionalCompareObjectEqual(left, "SIL", TextCompare: false) && Operators.CompareString(strPayslipType, "2", TextCompare: false) == 0)
			{
				num2 = Conversions.ToDecimal(Operators.AddObject(num2, dataRow["amount"]));
			}
		}
		dataTable = myPayslipDSGrid.Tables["RPPayslip"];
		if (decimal.Compare(num, 0m) > 0)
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
		if (decimal.Compare(num2, 0m) > 0)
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
		if (optIncludeAdjustment.Checked)
		{
			if (decimal.Compare(num3, 0m) != 0)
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
				dataRow["amount"] = num3;
				dataRow["mwe_amount"] = 0;
				dataRow["cola"] = 0;
				dataRow["mwe_cola"] = 0;
				dataRow["trip_code"] = 0;
				dataRow["trip_name"] = "";
				dataRow["trip_type_code"] = 0;
				dataRow["trip_type_name"] = "";
				dataTable.Rows.Add(dataRow);
			}
			if (decimal.Compare(num4, 0m) > 0)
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
				if (dataRow != null)
				{
					modMessages.ItemInError();
					return;
				}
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
				dataRow["amount"] = num4;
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
		DataTable dataTable2 = myPayslipDSGrid.Tables["RPPayslip"];
		dataTable = myMonthDSGrid.Tables["RPPayrollAnnual"];
		DataRow[] array3 = dataTable.Select("employee_code = " + Conversions.ToString(intEmployeeCode) + " AND (payroll_type = 'A')");
		foreach (DataRow dataRow in array3)
		{
			array[0] = intEmployeeCode;
			array[1] = 0;
			array[2] = RuntimeHelpers.GetObjectValue(dataRow["period_month"]);
			array[3] = "A";
			array[4] = 0;
			array[5] = "";
			array[6] = 0;
			array[7] = Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["date"]), "MM/dd/yyyy");
			array[8] = RuntimeHelpers.GetObjectValue(dataRow["detail_code"]);
			array[9] = RuntimeHelpers.GetObjectValue(dataRow["detail_name"]);
			array[10] = 0;
			array[11] = 0;
			DataRow dataRow2 = dataTable2.Rows.Find(array);
			if (dataRow2 == null)
			{
				dataRow2 = dataTable2.NewRow();
				dataRow2["employee_code"] = intEmployeeCode;
				dataRow2["ref_code"] = 0;
				dataRow2["period_month"] = RuntimeHelpers.GetObjectValue(dataRow["period_month"]);
				dataRow2["payroll_type"] = "A";
				dataRow2["salary_rate"] = 0;
				dataRow2["salary_rate_type"] = "";
				dataRow2["day_type_code"] = 0;
				dataRow2["date"] = Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["date"]), "MM/dd/yyyy");
				dataRow2["detail_code"] = RuntimeHelpers.GetObjectValue(dataRow["detail_code"]);
				dataRow2["detail_name"] = RuntimeHelpers.GetObjectValue(dataRow["detail_name"]);
				dataRow2["hour_absent"] = 0;
				dataRow2["hour_attendance"] = 0;
				dataRow2["remark"] = RuntimeHelpers.GetObjectValue(dataRow["remark"]);
				dataRow2["amount"] = RuntimeHelpers.GetObjectValue(dataRow["amount"]);
				dataRow2["mwe_amount"] = RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]);
				dataRow2["cola"] = 0;
				dataRow2["mwe_cola"] = 0;
				dataRow2["trip_code"] = 0;
				dataRow2["trip_name"] = "";
				dataRow2["trip_type_code"] = 0;
				dataRow2["trip_type_name"] = "";
				dataTable2.Rows.Add(dataRow2);
			}
			else
			{
				dataRow2["amount"] = Operators.AddObject(dataRow2["amount"], dataRow["amount"]);
				dataRow2["mwe_amount"] = Operators.AddObject(dataRow2["mwe_amount"], dataRow["mwe_amount"]);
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
		sqlCommand.CommandText = "SELECT SUM(amount) FROM PaySlip_13th_Advance WHERE adjustment_code = " + Conversions.ToString(1) + " AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND advance_date BETWEEN '" + Conversions.ToString(datHereStart) + "' AND '" + Conversions.ToString(datHereEnd) + "'";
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
		sqlCommand.CommandText = "SELECT SUM(amount) FROM PaySlip_13th_Advance WHERE adjustment_code = " + Conversions.ToString(2) + " AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND advance_date BETWEEN '" + Conversions.ToString(datHereStart) + "' AND '" + Conversions.ToString(datHereEnd) + "'";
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
		bool blnGettingAnnual = false;
		string text = "";
		MonthGridDelete();
		MonthFill(0.0);
		PayslipGridDelete();
		PayslipFill(0.0);
		CheckStartPeriodYear();
		pnlProgressBar.Visible = true;
		prbProgress.Value = 0;
		prbProgress.Maximum = grdDetail.RowCount;
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand2.Connection = sqlConnection2;
		checked
		{
			int num = grdDetail.RowCount - 1;
			int num2 = default;
			for (int i = 0; i <= num; i++)
			{
				sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject("SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig FROM Employee WHERE code = ", grdDetail[1, i].Value));
				SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					num2 = Conversions.ToInteger(sqlDataReader.GetValue(0));
					text = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5))));
				}
				sqlDataReader.Close();
				decGlobePrintedFor13thMonth = 0m;
				intGlobeAnnualEmployeeEmploymentCalendarYearDays = 0;
				decGlobeClaimTaxWithheld = 0m;
				decGlobePrintedForSIL = 0m;
				intGlobeAnnualEmployeeEmploymentEndCalendarYearDays = 0;
				sqlConnection2.Open();
				sqlCommand2.CommandText = "SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, Payroll.ref_code, from_date, compute_pagibig, compute_philhealth, compute_SSS, compute_tax FROM Payroll INNER JOIN Employee ON Payroll.employee_code = Employee.code WHERE employee_code = " + Conversions.ToString(num2) + " AND DATEFROMPARTS(period_year, period_month, 1) BETWEEN DATEFROMPARTS(" + Conversions.ToString(intGlobeTaxPeriodStartYear) + ", " + Conversions.ToString(intGlobeTaxPeriodStartMonth) + ", 1) AND DATEFROMPARTS(" + Conversions.ToString(intGlobeTaxPeriodEndYear) + ", " + Conversions.ToString(intGlobeTaxPeriodEndMonth) + ", 1) ORDER BY period_year, period_month";
				SqlDataReader sqlDataReader2 = sqlCommand2.ExecuteReader();
				if (sqlDataReader2.Read())
				{
					do
					{
						text = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader2.GetValue(2))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader2.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader2.GetValue(4))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader2.GetValue(5))));
						DateTime dateTime = Conversions.ToDate(sqlDataReader2.GetValue(11));
						DateTime dateTime2 = dateTime.AddMonths(1).AddDays(-1.0);
						ComputePayrollOther(Conversions.ToDouble(sqlDataReader2.GetValue(10)), Conversions.ToInteger(sqlDataReader2.GetValue(0)), text, dateTime, dateTime2, "ANNUAL", "YES");
						ComputePayroll13thAdjustment(Conversions.ToDouble(sqlDataReader2.GetValue(10)), Conversions.ToInteger(sqlDataReader2.GetValue(0)), text, dateTime, dateTime2, "ANNUAL");
						CheckEmploymentStatus(Conversions.ToInteger(sqlDataReader2.GetValue(0)), dateTime, dateTime2, ref blnGettingAnnual, ref datGlobeEmploymentStart, ref datGlobeEmploymentEnd, ref strGlobeEmploymentBenefit, ref decGlobeEmploymentAmount);
						ComputePayroll(Conversions.ToDouble(sqlDataReader2.GetValue(10)), Conversions.ToInteger(sqlDataReader2.GetValue(0)), text, dateTime, dateTime2, "ANNUAL");
						ComputeIncludeBasicSalary(Conversions.ToDouble(sqlDataReader2.GetValue(10)), Conversions.ToInteger(sqlDataReader2.GetValue(0)), text, dateTime, dateTime2, "ANNUAL");
						if (Operators.CompareString(strTripFeatureON, "Y", TextCompare: false) == 0)
						{
							ComputeTrip(Conversions.ToDouble(sqlDataReader2.GetValue(10)), Conversions.ToInteger(sqlDataReader2.GetValue(0)), text, dateTime, dateTime2, "ANNUAL");
						}
						if (DateTime.Compare(dateTime2, datGlobeTaxEndPeriod) == 0)
						{
							ComputeDeduction(Conversions.ToDouble(sqlDataReader2.GetValue(10)), Conversions.ToInteger(sqlDataReader2.GetValue(0)), text, datGlobeTaxStartPeriod, datGlobeTaxEndPeriod, "ANNUAL", "ANNUAL");
						}
					}
					while (sqlDataReader2.Read());
				}
				sqlDataReader2.Close();
				sqlConnection2.Close();
				PSGetDeduction(num2, intGlobeTaxPeriodMonth, intGlobeTaxPeriodYear);
				prbProgress.Value += 1;
			}
			pnlProgressBar.Visible = false;
			grdAnnual.DataSource = myPayslipDSGrid;
			int num3 = 0;
			decimal num4 = 0m;
			string text2 = "";
			string text3 = "";
			DataRow[] array = myPayslipDSGrid.Tables["RPPayslip"].Select();
			foreach (DataRow dataRow in array)
			{
				if (num3 == 0)
				{
					num3 = Conversions.ToInteger(dataRow["employee_code"]);
				}
				else if (Operators.ConditionalCompareObjectNotEqual(num3, dataRow["employee_code"], TextCompare: false))
				{
					if (decimal.Compare(num4, 0m) < 0)
					{
						text3 = modFunctions.GetEmployeeName(num3);
						text2 = text2 + text3 + " : " + Strings.Format(num4, "#,##0.00") + "\n";
					}
					num3 = Conversions.ToInteger(dataRow["employee_code"]);
					num4 = 0m;
				}
				object left = dataRow["payroll_type"];
				num4 = ((!Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left, "DEC", TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, "LP", TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, "LS", TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, "LC", TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, "DWT", TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, "D13", TextCompare: false)))) ? new decimal(Convert.ToDouble(num4) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "#,##0.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "#,##0.00"))) : new decimal(Convert.ToDouble(num4) - Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "#,##0.00")) - Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "#,##0.00"))));
			}
			if (decimal.Compare(num4, 0m) < 0)
			{
				text3 = modFunctions.GetEmployeeName(num3);
				text2 = text2 + text3 + " : " + Strings.Format(num4, "#,##0.00") + "\n";
			}
			if (blnPass)
			{
				blnPayslipShow = true;
				if (Operators.CompareString(text2, "", TextCompare: false) != 0)
				{
					modMessagesReturn.CallMessageLongOKInfo("This following employee has a negative amount.\n" + text2);
				}
			}
			else
			{
				Enabled = true;
				modMessages.NoRecordInfo();
			}
		}
	}

	private void ProcessPayslipShow()
	{
		frmRPViewerReport frmRPViewerReport2 = new frmRPViewerReport();
		object[] array = new object[1];
		DataTable dataTable = myPayslipDSGrid.Tables["Employee"];
		checked
		{
			int num = grdDetail.RowCount - 1;
			for (int i = 0; i <= num; i++)
			{
				array[0] = RuntimeHelpers.GetObjectValue(grdDetail[1, grdDetail.CurrentCell.RowIndex].Value);
				DataRow dataRow = dataTable.Rows.Find(array);
				if (dataRow != null)
				{
					dataRow["remark"] = Strings.RTrim(Conversions.ToString(grdDetail[3, grdDetail.CurrentCell.RowIndex].Value));
				}
			}
			frmRPViewerReport2.strReportForm = "frmRPPayslip";
			frmRPViewerReport2.strReportTable = "RPPayslip";
			if (optHalf.Checked)
			{
				frmRPViewerReport2.strReportType = "Half";
			}
			else if (optVertical.Checked)
			{
				frmRPViewerReport2.strReportType = "Vertical";
			}
			else
			{
				if (!optVertical2C.Checked)
				{
					return;
				}
				frmRPViewerReport2.strReportType = "Vertical 2C";
			}
			frmRPViewerReport2.myPublicDS = myPayslipDSGrid;
			frmRPViewerReport2.strFormType = "REPORT";
			frmRPViewerReport2.datStartDate = Conversions.ToDate(Strings.Format(datSetBegin, "MM/dd/yyyy"));
			frmRPViewerReport2.datEndDate = Conversions.ToDate(Strings.Format(datSetEnd, "MM/dd/yyyy"));
			if (Operators.CompareString(lblFormNumber.Text.Trim(), "NEW", TextCompare: false) == 0)
			{
				frmRPViewerReport2.intPaySlipNo = Conversions.ToInteger(lblFormNumber.Text.Trim());
				frmRPViewerReport2.datClaimDate = Conversions.ToDate(Strings.Format(dtpClaimDate.Value, "MM/dd/yyyy"));
				frmRPViewerReport2.strFooterRemark = txtRemark.Text.Trim();
			}
			else
			{
				frmRPViewerReport2.intPaySlipNo = Conversions.ToInteger(lblFormNumber.Text.Trim());
				frmRPViewerReport2.datClaimDate = Conversions.ToDate(Strings.Format(modFunctions.GetPayslip13thClaimDate(Conversions.ToDouble(lblFormNumber.Text.Trim())), "MM/dd/yyyy"));
				frmRPViewerReport2.strFooterRemark = modFunctions.GetPayslip13thFooter(Conversions.ToDouble(lblFormNumber.Text.Trim()));
			}
			frmRPViewerReport2.Show();
			frmRPViewerReport2.ProcessReport();
		}
	}

	private void ValidateData()
	{
		txtUpperRemark.Text = Strings.Replace(txtUpperRemark.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtRemark.Text = Strings.Replace(txtRemark.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtFilePath.Text = Strings.Replace(txtFilePath.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		if (optExcelFormat.Checked | optSummaryExcelFormat2.Checked | optATMExcelFormat.Checked | optATMBPIExcelFormat.Checked | optATMAUBExcelFormat.Checked | optATMCHINAExcelFormat.Checked | optATMBDOExcelFormat.Checked)
		{
			ref bool reference = ref blnPass;
			TextBox o = txtFilePath;
			modValidation.NotBlank("FILE PATH", ref reference, ref o);
			txtFilePath = (ccTextBox)o;
		}
		if (grdDetail.RowCount == 0)
		{
			blnPass = false;
		}
		else
		{
			CheckPassPayslip();
		}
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
		decimal d = 0m;
		decimal d2 = 0m;
		decimal d3 = 0m;
		decimal d4 = 0m;
		decimal d5 = 0m;
		decimal d6 = 0m;
		decimal d7 = 0m;
		decimal d8 = 0m;
		decimal d9 = 0m;
		decimal d10 = 0m;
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
		string strProRata = "";
		bool flag = false;
		decimal d11 = 0m;
		decimal d12 = 0m;
		decimal d13 = 0m;
		decimal d14 = 0m;
		int num30 = 0;
		string strManualBase = "";
		decimal decManualBaseAmount = 0m;
		DataTable dataTable;
		if (Operators.CompareString(strComputeMode, "ANNUAL", TextCompare: false) == 0)
		{
			dataTable = myMonthDSGrid.Tables["RPPayrollAnnual"];
			DataRow[] array2 = dataTable.Select("employee_code = " + Conversions.ToString(intEmployeeCode) + " AND payroll_type <> 'D'");
			foreach (DataRow dataRow in array2)
			{
				object left = dataRow["payroll_type"];
				if (Operators.ConditionalCompareObjectEqual(left, "PA", TextCompare: false))
				{
					if (Operators.ConditionalCompareObjectEqual(dataRow["day_type_code"], 1, TextCompare: false))
					{
						if (Operators.ConditionalCompareObjectLessEqual(dataRow["period_month"], intGlobeWithinCurrentEndPeriodMonth, TextCompare: false))
						{
							num20 = Conversions.ToDecimal(Operators.AddObject(num20, dataRow["amount"]));
							num21 = Conversions.ToDecimal(Operators.AddObject(num21, dataRow["mwe_amount"]));
						}
						num2 = Conversions.ToDecimal(Operators.AddObject(num2, dataRow["amount"]));
						num3 = Conversions.ToDecimal(Operators.AddObject(num3, dataRow["mwe_amount"]));
					}
					else
					{
						num14 = Conversions.ToDecimal(Operators.AddObject(num14, dataRow["amount"]));
						num15 = Conversions.ToDecimal(Operators.AddObject(num15, dataRow["mwe_amount"]));
					}
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "PAE", TextCompare: false))
				{
					num16 = Conversions.ToDecimal(Operators.AddObject(num16, dataRow["cola"]));
					num17 = Conversions.ToDecimal(Operators.AddObject(num17, dataRow["mwe_cola"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "PAI", TextCompare: false))
				{
					num2 = Conversions.ToDecimal(Operators.AddObject(num2, dataRow["amount"]));
					num3 = Conversions.ToDecimal(Operators.AddObject(num3, dataRow["mwe_amount"]));
					num20 = Conversions.ToDecimal(Operators.AddObject(num20, dataRow["amount"]));
					num21 = Conversions.ToDecimal(Operators.AddObject(num21, dataRow["mwe_amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "PAO", TextCompare: false))
				{
					num14 = Conversions.ToDecimal(Operators.AddObject(num14, dataRow["amount"]));
					num15 = Conversions.ToDecimal(Operators.AddObject(num15, dataRow["mwe_amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "PL", TextCompare: false))
				{
					num6 = Conversions.ToDecimal(Operators.AddObject(num6, dataRow["amount"]));
					num7 = Conversions.ToDecimal(Operators.AddObject(num7, dataRow["mwe_amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "PLD", TextCompare: false))
				{
					num8 = Conversions.ToDecimal(Operators.AddObject(num8, dataRow["amount"]));
					num9 = Conversions.ToDecimal(Operators.AddObject(num9, dataRow["mwe_amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "TP", TextCompare: false))
				{
					if (Operators.ConditionalCompareObjectLess(dataRow["period_month"], intGlobeWithinCurrentEndPeriodMonth, TextCompare: false))
					{
						num20 = Conversions.ToDecimal(Operators.AddObject(num20, dataRow["amount"]));
						num21 = Conversions.ToDecimal(Operators.AddObject(num21, dataRow["mwe_amount"]));
					}
					num2 = Conversions.ToDecimal(Operators.AddObject(num2, dataRow["amount"]));
					num3 = Conversions.ToDecimal(Operators.AddObject(num3, dataRow["mwe_amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "TPN", TextCompare: false))
				{
					num14 = Conversions.ToDecimal(Operators.AddObject(num14, dataRow["amount"]));
					num15 = Conversions.ToDecimal(Operators.AddObject(num15, dataRow["mwe_amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "B", TextCompare: false))
				{
					num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["amount"]));
					num5 = Conversions.ToDecimal(Operators.AddObject(num5, dataRow["mwe_amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "I", TextCompare: false))
				{
					num10 = Conversions.ToDecimal(Operators.AddObject(num10, dataRow["amount"]));
					num11 = Conversions.ToDecimal(Operators.AddObject(num11, dataRow["mwe_amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "F", TextCompare: false))
				{
					num12 = Conversions.ToDecimal(Operators.AddObject(num12, dataRow["amount"]));
					num13 = Conversions.ToDecimal(Operators.AddObject(num13, dataRow["mwe_amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "SEP", TextCompare: false))
				{
					num18 = Conversions.ToDecimal(Operators.AddObject(num18, dataRow["amount"]));
					num19 = Conversions.ToDecimal(Operators.AddObject(num19, dataRow["mwe_amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "DEC", TextCompare: false))
				{
					if (Operators.ConditionalCompareObjectEqual(dataRow["detail_name"], "Pagibig", TextCompare: false))
					{
						num22 = Conversions.ToDecimal(Operators.AddObject(num22, dataRow["amount"]));
					}
					else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_name"], "Philhealth", TextCompare: false))
					{
						num23 = Conversions.ToDecimal(Operators.AddObject(num23, dataRow["amount"]));
					}
					else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_name"], "SSS", TextCompare: false))
					{
						num24 = Conversions.ToDecimal(Operators.AddObject(num24, dataRow["amount"]));
					}
					else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_name"], "Withholding Tax", TextCompare: false))
					{
						num25 = Conversions.ToDecimal(Operators.AddObject(num25, dataRow["amount"]));
					}
				}
			}
		}
		decimal d15 = 0m;
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT compute_pagibig, compute_philhealth, compute_SSS, compute_tax, employer_pay FROM Payroll WHERE ref_code = " + Conversions.ToString(dblRefCode) + " AND employee_code = " + Conversions.ToString(intEmployeeCode);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			object value = sqlDataReader.GetValue(0);
			if (!Operators.ConditionalCompareObjectEqual(value, "Y", TextCompare: false))
			{
				Operators.ConditionalCompareObjectEqual(value, "N", TextCompare: false);
			}
			object value2 = sqlDataReader.GetValue(1);
			if (!Operators.ConditionalCompareObjectEqual(value2, "Y", TextCompare: false))
			{
				Operators.ConditionalCompareObjectEqual(value2, "N", TextCompare: false);
			}
			object value3 = sqlDataReader.GetValue(2);
			if (!Operators.ConditionalCompareObjectEqual(value3, "Y", TextCompare: false))
			{
				Operators.ConditionalCompareObjectEqual(value3, "N", TextCompare: false);
			}
			object value4 = sqlDataReader.GetValue(3);
			if (!Operators.ConditionalCompareObjectEqual(value4, "Y", TextCompare: false))
			{
				Operators.ConditionalCompareObjectEqual(value4, "N", TextCompare: false);
			}
			object value5 = sqlDataReader.GetValue(4);
			if (Operators.ConditionalCompareObjectEqual(value5, "Y", TextCompare: false))
			{
				flag = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(value5, "N", TextCompare: false))
			{
				flag = false;
			}
		}
		sqlDataReader.Close();
		if (flag)
		{
			sqlCommand.CommandText = "SELECT TOP 1 type, eemr, salary FROM Employee_Salary_Rate WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [date] <= '" + Conversions.ToString(datEndCoverage) + "' ORDER BY [date] DESC";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				object value6 = sqlDataReader.GetValue(0);
				if (Operators.ConditionalCompareObjectEqual(value6, "M", TextCompare: false))
				{
					Conversions.ToDecimal(sqlDataReader.GetValue(2));
				}
				else if (Operators.ConditionalCompareObjectEqual(value6, "D", TextCompare: false))
				{
					Conversions.ToDecimal(Operators.DivideObject(Operators.MultiplyObject(sqlDataReader.GetValue(2), sqlDataReader.GetValue(1)), 12));
				}
			}
			sqlDataReader.Close();
		}
		modFunctions.GetEmployeeManualBase(intEmployeeCode, datEndCoverage, ref strManualBase, ref decManualBaseAmount);
		if (Operators.CompareString(strComputeMode, "ANNUAL", TextCompare: false) == 0)
		{
			num2 = decimal.Add(num2, num);
			num14 = decimal.Add(num14, d8);
			num12 = decimal.Add(num12, d7);
			num22 = decimal.Add(num22, d11);
			num23 = decimal.Add(num23, d12);
			num24 = decimal.Add(num24, d13);
			decimal d16 = 0m;
			decimal d17 = 0m;
			decimal d18 = 0m;
			decimal d19 = 0m;
			decimal d20 = 0m;
			decimal d21 = 0m;
			decimal d22 = 0m;
			decimal d23 = 0m;
			decimal d24 = 0m;
			decimal d25 = 0m;
			sqlCommand.CommandText = "SELECT SUM(nt_basic_salary) AS nt_basic_salary, SUM(nt_holiday) AS nt_holiday, SUM(nt_ot) AS nt_ot, SUM(nt_nd) AS nt_nd, SUM(nt_hazard) AS nt_hazard, SUM(nt_other_benefit) AS nt_other_benefit, SUM(nt_de_minimis) AS nt_de_minimis, SUM(nt_contribution) AS nt_contribution, SUM(nt_other_compensation) AS nt_other_compensation, SUM(t_other_benefit) AS t_other_benefit, SUM(t_basic_salary) AS t_basic_salary, SUM(t_other_compensation) AS t_other_compensation, SUM(tax_withheld) AS tax_withheld FROM Current_Employment WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + " AND period_year = " + Conversions.ToString(intGlobeTaxPeriodStartYear) + " AND (period_month >= " + Conversions.ToString(intGlobeTaxPeriodStartMonth) + " AND period_month <= " + Conversions.ToString(intGlobeTaxPeriodEndMonth) + ") GROUP BY employee_code";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				d24 = Conversions.ToDecimal(sqlDataReader.GetValue(10));
			}
			sqlDataReader.Close();
			bool flag2 = false;
			decimal num31 = CheckEmploymentDayCalendarYear(intEmployeeCode, datBeginCoverage, datEndCoverage);
			if (decimal.Compare(num31, 365m) > 0)
			{
				num31 = 365m;
			}
			intGlobeAnnualEmployeeEmploymentCalendarYearDays = Convert.ToInt32(decimal.Add(new decimal(intGlobeAnnualEmployeeEmploymentCalendarYearDays), num31));
			if (intGlobeAnnualEmployeeEmploymentCalendarYearDays >= 30)
			{
				flag2 = true;
			}
			if (flag2)
			{
				num26 = Conversions.ToDecimal(Strings.Format(decimal.Divide(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num, d), num20), num21), d20), d24), ComputeLeaveWithPayBasic(intEmployeeCode, datBeginCoverage, datEndCoverage)), 12m), "#,##0.00"));
				if (decimal.Compare(num26, decGlobePrintedFor13thMonth) > 0)
				{
					num27 = decimal.Subtract(num26, decGlobePrintedFor13thMonth);
					decGlobePrintedFor13thMonth = decimal.Add(decGlobePrintedFor13thMonth, decimal.Subtract(num26, decGlobePrintedFor13thMonth));
				}
			}
			bool flag3 = false;
			decimal num32 = 0m;
			decimal num33 = 0m;
			decimal num34 = 0m;
			decimal num35 = 0m;
			num31 = CheckEmploymentDayEndCalendarYear(intEmployeeCode, datBeginCoverage, datEndCoverage);
			intGlobeAnnualEmployeeEmploymentEndCalendarYearDays = Convert.ToInt32(decimal.Add(new decimal(intGlobeAnnualEmployeeEmploymentEndCalendarYearDays), num31));
			if (intGlobeAnnualEmployeeEmploymentEndCalendarYearDays >= 365)
			{
				flag3 = true;
			}
			if (flag3)
			{
				num32 = GetLeaveWithPay(intEmployeeCode, datBeginCoverage, datEndCoverage);
				num33 = modFunctions.GetCurrentSIL(datEndCoverage, ref strProRata, intEmployeeCode);
				num35 = modFunctions.GetCurrentSalaryRate(intEmployeeCode, datEndCoverage);
				if (decimal.Compare(num32, 0m) == 0)
				{
					num28 = ((Operators.CompareString(strProRata, "Y", TextCompare: false) != 0) ? Conversions.ToDecimal(Strings.Format(decimal.Multiply(num35, num33), "#,##0.00")) : Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num35) * ((double)intGlobeAnnualEmployeeEmploymentCalendarYearDays / 365.0 * Convert.ToDouble(num33)), "#,##0.00")));
				}
				else
				{
					num32 = decimal.Divide(num32, 8m);
					if (decimal.Compare(num32, num33) < 0)
					{
						num34 = decimal.Subtract(num33, num32);
						num28 = ((Operators.CompareString(strProRata, "Y", TextCompare: false) != 0) ? Conversions.ToDecimal(Strings.Format(decimal.Multiply(num35, num34), "#,##0.00")) : Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num35) * ((double)intGlobeAnnualEmployeeEmploymentCalendarYearDays / 365.0 * Convert.ToDouble(num34)), "#,##0.00")));
					}
					else
					{
						num28 = 0m;
					}
				}
				if (decimal.Compare(num28, decGlobePrintedForSIL) > 0)
				{
					num29 = decimal.Subtract(num28, decGlobePrintedForSIL);
					decGlobePrintedForSIL = decimal.Add(decGlobePrintedForSIL, decimal.Subtract(num28, decGlobePrintedForSIL));
				}
				else
				{
					num29 = 0m;
				}
			}
			else
			{
				num29 = 0m;
			}
			num4 = decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num4, d6), d9), d10), num16), num17), num26), num29), decimal.Subtract(decimal.Subtract(decimal.Add(num6, num7), num8), num9)), decimal.Subtract(decimal.Subtract(decimal.Add(d2, d3), d4), d5));
			num4 = decimal.Add(num4, d15);
			decimal num36 = 0m;
			sqlCommand.CommandText = "SELECT max_other_benefit, max_health_insurance FROM Table_Annual_Tax WHERE Table_Annual_Tax.[date] <='" + Conversions.ToString(datEndCoverage) + "' ORDER BY Table_Annual_Tax.[date] DESC";
			sqlDataReader = sqlCommand.ExecuteReader();
			num36 = ((!sqlDataReader.Read()) ? 0m : Conversions.ToDecimal(sqlDataReader.GetValue(0)));
			sqlDataReader.Close();
			num4 = decimal.Add(num4, d16);
			num4 = decimal.Add(num4, d21);
			num4 = decimal.Add(num4, d14);
			if (decimal.Compare(num4, num36) > 0)
			{
				num12 = decimal.Add(num12, decimal.Subtract(num4, num36));
				num4 = num36;
			}
			decimal.Subtract(decimal.Subtract(decimal.Subtract(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Subtract(decimal.Subtract(decimal.Subtract(decimal.Add(decimal.Add(decimal.Add(num2, num14), num12), num16), num22), num23), num24), d17), d18), d19), d23), d24), d25), num10), num11), d22);
			string text = "";
			int num37 = 0;
			decimal num38 = 0m;
			sqlCommand.CommandText = "SELECT TOP 1 Tax_Status.personal_exemption, no_children FROM Tax_Status INNER JOIN Employee_Tax_Status ON Tax_Status.code = Employee_Tax_Status.tax_status_code AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [date] <= '" + Conversions.ToString(datEndCoverage) + "' ORDER BY Employee_Tax_Status.[date] DESC";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0)));
				num37 = Conversions.ToInteger(sqlDataReader.GetValue(1));
			}
			else
			{
				text = "";
				num37 = 0;
			}
			sqlDataReader.Close();
			sqlCommand.CommandText = "SELECT TOP 1 * FROM Table_Annual_Tax WHERE [date] <= '" + Conversions.ToString(datEndCoverage) + "' ORDER BY [date] DESC";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				switch (text)
				{
				case "Single":
					num38 = Conversions.ToDecimal(sqlDataReader.GetValue(2));
					break;
				case "Married":
					num38 = Conversions.ToDecimal(sqlDataReader.GetValue(3));
					break;
				case "None":
					num38 = 0m;
					break;
				}
				num38 = Conversions.ToDecimal(Operators.AddObject(num38, Operators.MultiplyObject(num37, sqlDataReader.GetValue(4))));
			}
			else
			{
				num38 = 0m;
			}
			sqlDataReader.Close();
		}
		sqlConnection.Close();
		dataTable = ((Operators.CompareString(strTableMode, "MONTH", TextCompare: false) != 0) ? myMonthDSGrid.Tables["RPPayrollAnnual"] : myMonthDSGrid.Tables["RPPayroll"]);
		if (decimal.Compare(num27, 0m) > 0 && Operators.CompareString(strComputeMode, "ANNUAL", TextCompare: false) == 0)
		{
			array[0] = intEmployeeCode;
			array[1] = dblRefCode;
			array[2] = num30;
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
			dataRow["period_month"] = num30;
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
			dataRow["amount"] = num27;
			dataRow["mwe_amount"] = 0;
			dataRow["cola"] = 0;
			dataRow["mwe_cola"] = 0;
			dataRow["trip_code"] = 0;
			dataRow["trip_name"] = "";
			dataRow["trip_type_code"] = 0;
			dataRow["trip_type_name"] = "";
			dataTable.Rows.Add(dataRow);
		}
		if (decimal.Compare(num29, 0m) > 0 && Operators.CompareString(strComputeMode, "ANNUAL", TextCompare: false) == 0)
		{
			array[0] = intEmployeeCode;
			array[1] = dblRefCode;
			array[2] = num30;
			array[3] = "SIL";
			array[4] = 0;
			array[5] = "";
			array[6] = 0;
			array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
			array[8] = 1;
			array[9] = 0;
			array[10] = 0;
			DataRow dataRow = dataTable.Rows.Find(array);
			if (dataRow == null)
			{
				dataRow = dataTable.NewRow();
				dataRow["employee_code"] = intEmployeeCode;
				dataRow["ref_code"] = dblRefCode;
				dataRow["period_month"] = num30;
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
				dataRow["amount"] = num29;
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
		int num2 = (Versioned.IsNumeric(intGlobeTaxPeriodYear) ? intGlobeTaxPeriodYear : 0);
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
									dataRow["hour_attendance"] = num4;
								}
								else
								{
									dataRow["hour_attendance"] = Operators.AddObject(dataRow["hour_attendance"], num4);
								}
								if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["hour_tardiness"])))
								{
									dataRow["hour_tardiness"] = num6;
								}
								else
								{
									dataRow["hour_tardiness"] = Operators.AddObject(dataRow["hour_tardiness"], num6);
								}
								if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["hour_undertime"])))
								{
									dataRow["hour_undertime"] = num6;
								}
								else
								{
									dataRow["hour_undertime"] = Operators.AddObject(dataRow["hour_undertime"], num7);
								}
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
		string[] array6 = new string[9] { "Payroll_Adjustment.remark", "Payroll_Benefit_UO.remark", "'' AS remark", "'' AS remark", "'' AS remark", "'' AS remark", "Company Loan", "Pagibig Loan", "SSS Loan" };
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

	private void ComputePayroll13thAdjustment(double dblRefCode, int intEmployeeCode, string strName, DateTime datBeginCoverage, DateTime datEndCoverage, string strTableMode)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		SqlConnection sqlConnection2 = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand2 = new SqlCommand();
		object[] array = new object[11];
		_ = new object[4];
		string text = "";
		int num = 0;
		int num2 = 0;
		blnPass = true;
		DataTable dataTable = ((Operators.CompareString(strTableMode, "MONTH", TextCompare: false) != 0) ? myMonthDSGrid.Tables["RPPayrollAnnual"] : myMonthDSGrid.Tables["RPPayroll"]);
		string[] array2 = new string[1] { "Payroll_Adjustment_13th" };
		string[] array3 = new string[1] { "Adjustment" };
		string[] array4 = new string[1] { "adjustment_code" };
		(new string[1])[0] = "Payroll_Adjustment_13th.remark";
		string[] array5 = new string[1] { "A" };
		(new string[1])[0] = Conversions.ToString(0);
		string[] array6 = new string[8]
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
		num = 0;
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT * FROM (SELECT employee_code, [date] AS from_date, CASE WHEN LEAD ([date]) OVER (PARTITION BY employee_code ORDER BY [date]) IS NULL THEN '12/31/9999' ELSE DATEADD(DAY, -1, LEAD ([date]) OVER (PARTITION BY employee_code ORDER BY [date])) END  AS to_date, mwe, [type] FROM Employee_Salary_Rate) AS Employee_Salary_Rate WHERE '" + Conversions.ToString(datBeginCoverage) + "' <= to_date AND '" + Conversions.ToString(datEndCoverage) + "' >= from_date AND employee_code = " + Conversions.ToString(intEmployeeCode);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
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
				for (int i = num; i <= 0; i = checked(i + 1))
				{
					sqlCommand2.CommandText = "SELECT " + array2[i] + ".ref_code, " + array4[i] + ", " + array3[i] + ".name AS name, period_month, date_day, remark, SUM(amount) AS amount FROM " + array2[i] + " INNER JOIN " + array3[i] + " ON " + array2[i] + "." + array4[i] + " = " + array3[i] + ".code INNER JOIN Payroll ON " + array2[i] + ".ref_code = Payroll.ref_code WHERE date_day BETWEEN '" + Strings.Format(dateTime, "MM/dd/yyyy") + "' AND '" + Strings.Format(dateTime2, "MM/dd/yyyy") + "' AND " + array2[i] + ".ref_code = " + Conversions.ToString(dblRefCode) + array6[i] + " GROUP BY " + array2[i] + ".ref_code, " + array2[i] + "." + array4[i] + ", " + array3[i] + ".name, period_month, date_day, remark";
					SqlDataReader sqlDataReader2 = sqlCommand2.ExecuteReader();
					if (sqlDataReader2.Read())
					{
						do
						{
							num2 = Conversions.ToInteger(sqlDataReader2.GetValue(3));
							array[0] = intEmployeeCode;
							array[1] = dblRefCode;
							array[2] = num2;
							array[3] = array5[i];
							array[4] = 0;
							array[5] = "";
							array[6] = 0;
							array[7] = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader2.GetValue(4)), "MM/dd/yyyy");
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
								dataRow["payroll_type"] = array5[i];
								dataRow["salary_rate"] = 0;
								dataRow["salary_rate_type"] = "";
								dataRow["day_type_code"] = 0;
								dataRow["date"] = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader2.GetValue(4)), "MM/dd/yyyy");
								dataRow["detail_code"] = RuntimeHelpers.GetObjectValue(sqlDataReader2.GetValue(1));
								dataRow["detail_name"] = RuntimeHelpers.GetObjectValue(sqlDataReader2.GetValue(2));
								dataRow["hour_absent"] = 0;
								dataRow["hour_attendance"] = 0;
								dataRow["remark"] = Strings.Trim(Conversions.ToString(sqlDataReader2.GetValue(5)));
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
				}
				sqlConnection2.Close();
			}
			while (sqlDataReader.Read());
		}
		sqlDataReader.Close();
		sqlConnection.Close();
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

	private void TripFill(double dblCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[7];
		myDATripGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS period_month, CONVERT(date, '01/01/0001') AS date_day, 0 AS trip_code, '' AS trip_name, 0 AS destination_code, '' AS destination_name, 0 AS trip_type_code, '' AS trip_type_name, '' AS basic_mode, 0.0 AS salary, 0.0 AS eemr, 0.0 AS cola, '' AS mwe, 0.0 AS no_work, 0.0 AS present FROM Payroll WHERE ref_code = 0", selectConnection);
		myDATripGrid.Fill(myDSTripGrid, "RPTrip");
		array[0] = myDSTripGrid.Tables[0].Columns["employee_code"];
		array[1] = myDSTripGrid.Tables[0].Columns["period_month"];
		array[2] = myDSTripGrid.Tables[0].Columns["date_day"];
		array[3] = myDSTripGrid.Tables[0].Columns["trip_code"];
		array[4] = myDSTripGrid.Tables[0].Columns["destination_code"];
		array[5] = myDSTripGrid.Tables[0].Columns["trip_type_code"];
		array[6] = myDSTripGrid.Tables[0].Columns["basic_mode"];
		myDSTripGrid.Tables[0].PrimaryKey = array;
		DataColumn[] array2 = new DataColumn[1];
		myDATripGrid = new SqlDataAdapter("SELECT code, name FROM Department", selectConnection);
		myDATripGrid.Fill(myDSTripGrid, "Department");
		array2[0] = myDSTripGrid.Tables[1].Columns["code"];
		myDSTripGrid.Tables[1].PrimaryKey = array2;
		DataColumn[] array3 = new DataColumn[1];
		myDATripGrid = new SqlDataAdapter("SELECT code, name FROM [Grouping]", selectConnection);
		myDATripGrid.Fill(myDSTripGrid, "Grouping");
		array3[0] = myDSTripGrid.Tables[2].Columns["code"];
		myDSTripGrid.Tables[2].PrimaryKey = array3;
		myDATripGrid = new SqlDataAdapter("SELECT code, name FROM Destination", selectConnection);
		myDATripGrid.Fill(myDSTripGrid, "Destination");
		array2[0] = myDSTripGrid.Tables[3].Columns["code"];
		myDSTripGrid.Tables[3].PrimaryKey = array2;
		DataColumn[] array4 = new DataColumn[1];
		myDATripGrid = new SqlDataAdapter("SELECT code, company_id, last_name, first_name, middle_name, suffix, alias, '' AS company_position, 0 AS department_code, '' AS department_name, 0 As grouping_code, '' AS grouping_name FROM Employee WHERE code = 0", selectConnection);
		myDATripGrid.Fill(myDSTripGrid, "Employee_Name");
		array4[0] = myDSTripGrid.Tables[4].Columns["code"];
		myDSTripGrid.Tables[4].PrimaryKey = array4;
	}

	private void TripGridDelete()
	{
		myDSTripGrid.Clear();
	}

	private void GridTripEmployeeFill(string strSQL)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[1];
		myDATripGrid = new SqlDataAdapter(strSQL, selectConnection);
		myDATripGrid.Fill(myDSTripGrid, "Employee_Name");
		array[0] = myDSTripGrid.Tables[3].Columns["code"];
		myDSTripGrid.Tables[3].PrimaryKey = array;
	}

	private void ComputeRPTrip(int intEmployeeCode, DateTime datBeginCoverage, DateTime datEndCoverage)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[7];
		int num = 0;
		string text = "";
		int num2 = 0;
		string text2 = "";
		int num3 = 0;
		string text3 = "";
		decimal num4 = 0m;
		decimal num5 = 0m;
		string text4 = "";
		decimal num6 = 0m;
		decimal num7 = 0m;
		decimal num8 = 0m;
		decimal num9 = 0m;
		decimal num10 = 0m;
		int num11 = 0;
		int num12 = 0;
		bool flag = false;
		string text5 = "";
		int num13 = 0;
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		blnPass = true;
		DataTable dataTable = myDSTripGrid.Tables["RPTrip"];
		sqlCommand.CommandText = "SELECT Payroll_Trip.ref_code, period_month, date_day, ROW_NUMBER() OVER (PARTITION BY Payroll_Trip.ref_code,  period_month, date_day ORDER BY salary DESC) AS ranking_code, trip_code, Trip_Type_Rate.alias AS trip_name, destination_code, Destination.name AS destination_name, trip_type_code, Trip_Type.name AS trip_type_name, salary, eemr, cola, mwe, no_work FROM Payroll_Trip INNER JOIN Payroll ON Payroll_Trip.ref_code = Payroll.ref_code INNER JOIN Trip_Type_Rate ON Payroll_Trip.trip_code = Trip_Type_Rate.code INNER JOIN Trip_Type ON Payroll_Trip.trip_type_code = Trip_Type.code INNER JOIN Destination ON Payroll_Trip.destination_code = Destination.code WHERE Payroll.employee_code = " + Conversions.ToString(intEmployeeCode) + " AND Payroll_Trip.trip_type_code <> 1 AND date_day BETWEEN '" + Conversions.ToString(datBeginCoverage) + "' AND '" + Conversions.ToString(datEndCoverage) + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			do
			{
				num13 = Conversions.ToInteger(sqlDataReader.GetValue(1));
				DateTime dateTime = Conversions.ToDate(sqlDataReader.GetValue(2));
				int num14 = Conversions.ToInteger(sqlDataReader.GetValue(3));
				num = Conversions.ToInteger(sqlDataReader.GetValue(4));
				text = Conversions.ToString(sqlDataReader.GetValue(5));
				num2 = Conversions.ToInteger(sqlDataReader.GetValue(6));
				text2 = Conversions.ToString(sqlDataReader.GetValue(7));
				num3 = Conversions.ToInteger(sqlDataReader.GetValue(8));
				text3 = Conversions.ToString(sqlDataReader.GetValue(9));
				num8 = Conversions.ToDecimal(sqlDataReader.GetValue(10));
				num4 = Conversions.ToDecimal(sqlDataReader.GetValue(11));
				num5 = Conversions.ToDecimal(sqlDataReader.GetValue(12));
				text4 = Conversions.ToString(sqlDataReader.GetValue(13));
				num6 = Conversions.ToDecimal(sqlDataReader.GetValue(14));
				if (num14 == 1)
				{
					num9 = decimal.Subtract(num6, 1m);
					if (decimal.Compare(num9, 0m) > 0)
					{
						num6 = decimal.Subtract(num6, num9);
					}
					num11 = 1;
					num12 = 2;
				}
				else
				{
					num11 = 3;
					num12 = 3;
				}
				int num15 = num11;
				int num16 = num12;
				for (int i = num15; i <= num16; i = checked(i + 1))
				{
					switch (i)
					{
					case 1:
						num10 = num6;
						text5 = "Y";
						break;
					case 2:
						num10 = num9;
						text5 = "N";
						break;
					case 3:
						num10 = num6;
						text5 = "N";
						break;
					}
					if (decimal.Compare(num10, 0m) > 0)
					{
						array[0] = intEmployeeCode;
						array[1] = num13;
						array[2] = Strings.Format(dateTime, "MM/dd/yyyy");
						array[3] = num;
						array[4] = num2;
						array[5] = num3;
						array[6] = text5;
						DataRow dataRow = dataTable.Rows.Find(array);
						if (dataRow == null)
						{
							dataRow = dataTable.NewRow();
							dataRow["employee_code"] = intEmployeeCode;
							dataRow["period_month"] = num13;
							dataRow["date_day"] = Strings.Format(dateTime, "MM/dd/yyyy");
							dataRow["trip_code"] = num;
							dataRow["trip_name"] = text;
							dataRow["destination_code"] = num2;
							dataRow["destination_name"] = text2;
							dataRow["trip_type_code"] = num3;
							dataRow["trip_type_name"] = text3;
							dataRow["basic_mode"] = text5;
							dataRow["salary"] = num8;
							dataRow["eemr"] = num4;
							dataRow["cola"] = num5;
							dataRow["mwe"] = text4;
							dataRow["no_work"] = num10;
							dataRow["present"] = 0;
							dataTable.Rows.Add(dataRow);
						}
						else
						{
							dataRow["no_work"] = Operators.AddObject(dataRow["no_work"], num10);
						}
					}
				}
			}
			while (sqlDataReader.Read());
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT Payroll_Trip.ref_code, period_month, date_day, ROW_NUMBER() OVER (PARTITION BY Payroll_Trip.ref_code,  period_month, date_day ORDER BY salary DESC) AS ranking_code, trip_code, Trip_Type_Rate.alias AS trip_name, destination_code, Destination.name AS destination_name, trip_type_code, Trip_Type.name AS trip_type_name, salary, eemr, cola, mwe, present FROM Payroll_Trip INNER JOIN Payroll ON Payroll_Trip.ref_code = Payroll.ref_code INNER JOIN Trip_Type_Rate ON Payroll_Trip.trip_code = Trip_Type_Rate.code INNER JOIN Trip_Type ON Payroll_Trip.trip_type_code = Trip_Type.code INNER JOIN Destination ON Payroll_Trip.destination_code = Destination.code WHERE Payroll.employee_code = " + Conversions.ToString(intEmployeeCode) + " AND Payroll_Trip.trip_type_code = 1 AND date_day BETWEEN '" + Conversions.ToString(datBeginCoverage) + "' AND '" + Conversions.ToString(datEndCoverage) + "'";
		sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			do
			{
				num13 = Conversions.ToInteger(sqlDataReader.GetValue(1));
				DateTime dateTime = Conversions.ToDate(sqlDataReader.GetValue(2));
				Conversions.ToInteger(sqlDataReader.GetValue(3));
				num = Conversions.ToInteger(sqlDataReader.GetValue(4));
				text = Conversions.ToString(sqlDataReader.GetValue(5));
				num2 = Conversions.ToInteger(sqlDataReader.GetValue(6));
				text2 = Conversions.ToString(sqlDataReader.GetValue(7));
				num3 = Conversions.ToInteger(sqlDataReader.GetValue(8));
				text3 = Conversions.ToString(sqlDataReader.GetValue(9));
				num8 = Conversions.ToDecimal(sqlDataReader.GetValue(10));
				num4 = Conversions.ToDecimal(sqlDataReader.GetValue(11));
				num5 = Conversions.ToDecimal(sqlDataReader.GetValue(12));
				text4 = Conversions.ToString(sqlDataReader.GetValue(13));
				num7 = Conversions.ToDecimal(sqlDataReader.GetValue(14));
				flag = false;
				dataTable = myDSTripGrid.Tables["RPTrip"];
				DataRow[] array2 = dataTable.Select("employee_code = " + Conversions.ToString(intEmployeeCode) + " AND period_month = " + Conversions.ToString(num13) + " AND date_day = '" + Strings.Format(dateTime, "MM/dd/yyyy") + "' AND basic_mode = 'Y'");
				int num17 = 0;
				DataRow dataRow;
				if (num17 < array2.Length)
				{
					dataRow = array2[num17];
					dataRow["date_day"] = RuntimeHelpers.GetObjectValue(dataRow["date_day"]);
					flag = true;
				}
				text5 = ((!flag) ? "Y" : "N");
				array[0] = intEmployeeCode;
				array[1] = num13;
				array[2] = Strings.Format(dateTime, "MM/dd/yyyy");
				array[3] = num;
				array[4] = num2;
				array[5] = num3;
				array[6] = text5;
				dataRow = dataTable.Rows.Find(array);
				if (dataRow == null)
				{
					dataRow = dataTable.NewRow();
					dataRow["employee_code"] = intEmployeeCode;
					dataRow["period_month"] = num13;
					dataRow["date_day"] = Strings.Format(dateTime, "MM/dd/yyyy");
					dataRow["trip_code"] = num;
					dataRow["trip_name"] = text;
					dataRow["destination_code"] = num2;
					dataRow["destination_name"] = text2;
					dataRow["trip_type_code"] = num3;
					dataRow["trip_type_name"] = text3;
					dataRow["basic_mode"] = text5;
					dataRow["salary"] = num8;
					dataRow["eemr"] = num4;
					dataRow["cola"] = num5;
					dataRow["mwe"] = text4;
					dataRow["no_work"] = 0;
					dataRow["present"] = num7;
					dataTable.Rows.Add(dataRow);
				}
				else
				{
					dataRow["present"] = Operators.AddObject(dataRow["present"], num7);
				}
			}
			while (sqlDataReader.Read());
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT Payroll_Attendance.ref_code, period_month, date_day, day_type_code, present FROM Payroll_Attendance INNER JOIN Payroll ON Payroll_Attendance.ref_code = Payroll.ref_code WHERE Payroll.employee_code = " + Conversions.ToString(intEmployeeCode) + " AND date_day BETWEEN '" + Conversions.ToString(datBeginCoverage) + "' AND '" + Conversions.ToString(datEndCoverage) + "'";
		sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			do
			{
				num13 = Conversions.ToInteger(sqlDataReader.GetValue(1));
				DateTime dateTime = Conversions.ToDate(sqlDataReader.GetValue(2));
				num = 0;
				text = "";
				num2 = 0;
				text2 = "";
				num3 = Conversions.ToInteger(sqlDataReader.GetValue(3));
				text3 = "";
				num8 = 0m;
				num4 = 0m;
				num5 = 0m;
				text4 = "";
				num7 = Conversions.ToDecimal(sqlDataReader.GetValue(4));
				text5 = "O";
				array[0] = intEmployeeCode;
				array[1] = num13;
				array[2] = Strings.Format(dateTime, "MM/dd/yyyy");
				array[3] = num;
				array[4] = num2;
				array[5] = num3;
				array[6] = text5;
				DataRow dataRow = dataTable.Rows.Find(array);
				if (dataRow == null)
				{
					dataRow = dataTable.NewRow();
					dataRow["employee_code"] = intEmployeeCode;
					dataRow["period_month"] = num13;
					dataRow["date_day"] = Strings.Format(dateTime, "MM/dd/yyyy");
					dataRow["trip_code"] = num;
					dataRow["trip_name"] = text;
					dataRow["destination_code"] = num2;
					dataRow["destination_name"] = text2;
					dataRow["trip_type_code"] = num3;
					dataRow["trip_type_name"] = text3;
					dataRow["basic_mode"] = text5;
					dataRow["salary"] = num8;
					dataRow["eemr"] = num4;
					dataRow["cola"] = num5;
					dataRow["mwe"] = text4;
					dataRow["no_work"] = 0;
					dataRow["present"] = num7;
					dataTable.Rows.Add(dataRow);
				}
				else
				{
					dataRow["present"] = Operators.AddObject(dataRow["present"], num7);
				}
			}
			while (sqlDataReader.Read());
		}
		sqlDataReader.Close();
		sqlConnection.Close();
	}

	private void ProcessExcelDTR()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		int num = 0;
		object[] array = new object[1];
		TripGridDelete();
		TripFill(0.0);
		DataTable dataTable = myDSTripGrid.Tables["Employee_Name"];
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		checked
		{
			int num2 = grdDetail.RowCount - 1;
			for (int i = 0; i <= num2; i++)
			{
				sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject("SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, alias , (SELECT TOP 1 company_position FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' ORDER BY [date] DESC) AS company_position , (SELECT TOP 1 grouping_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' ORDER BY [date] DESC) AS grouping_code , (SELECT TOP 1 department_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' ORDER BY [date] DESC) AS department_code  FROM Employee INNER JOIN Employee_Salary_Rate ON Employee.code = Employee_Salary_Rate.employee_code INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code INNER JOIN Grouping ON Employee_Salary_Rate.grouping_code = Grouping.code WHERE Employee.code = ", grdDetail[1, i].Value));
				SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					num = Conversions.ToInteger(sqlDataReader.GetValue(0));
					array[0] = num;
					DataRow dataRow = dataTable.Rows.Find(array);
					if (dataRow == null)
					{
						dataRow = dataTable.NewRow();
						dataRow["code"] = num;
						dataRow["last_name"] = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2)));
						dataRow["first_name"] = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3)));
						dataRow["middle_name"] = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4)));
						dataRow["suffix"] = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5)));
						dataRow["alias"] = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(6)));
						dataRow["company_position"] = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(7)));
						dataRow["department_name"] = modFunctions.GetDepartment(Conversions.ToInteger(sqlDataReader.GetValue(9)));
						dataRow["grouping_code"] = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(8));
						dataTable.Rows.Add(dataRow);
					}
				}
				sqlDataReader.Close();
				ComputeRPTrip(num, datSetBegin, datSetEnd);
			}
			sqlConnection.Close();
		}
	}

	private void btnArrowDownDouble_Click(object sender, EventArgs e)
	{
		LoadEmployee();
	}

	private void btnInsert_Click(object sender, EventArgs e)
	{
		LoadEmployeeAll();
	}

	private void btnReport_Click(object sender, EventArgs e)
	{
		txtFilePath.Text = Strings.Replace(txtFilePath.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		blnPass = true;
		if (Operators.CompareString(modVariable.strShareUserAccessAllDepartment, "Y", TextCompare: false) != 0)
		{
			CheckDeparmentAccess();
		}
		if (optExcelFormat.Checked | optSummaryExcelFormat2.Checked | optATMExcelFormat.Checked | optATMBPIExcelFormat.Checked | optATMAUBExcelFormat.Checked | optATMCHINAExcelFormat.Checked | optATMBDOExcelFormat.Checked)
		{
			ref bool reference = ref blnPass;
			TextBox o = txtFilePath;
			modValidation.NotBlank("FILE PATH", ref reference, ref o);
			txtFilePath = (ccTextBox)o;
		}
		if (blnPass)
		{
			blnComputeAdvance = false;
			blnPayslipShow = false;
			ProcessPayslip();
			if (blnPayslipShow)
			{
				ProcessPayslipShow();
			}
		}
	}

	private void btnSVPath_Click(object sender, EventArgs e)
	{
		if (optExcelFormat.Checked)
		{
			sdlgFile.FileName = "PAYSLIPSUMMARY_" + lblFormNumber.Text.Trim() + ".xls";
			if (sdlgFile.ShowDialog() == DialogResult.OK)
			{
				new FileInfo(sdlgFile.FileName);
				txtFilePath.Text = sdlgFile.FileName;
			}
		}
		else if (optSummaryExcelFormat2.Checked)
		{
			sdlgFile.FileName = "PAYSLIPSUMMARY_" + lblFormNumber.Text.Trim() + ".xls";
			if (sdlgFile.ShowDialog() == DialogResult.OK)
			{
				new FileInfo(sdlgFile.FileName);
				txtFilePath.Text = sdlgFile.FileName;
			}
		}
		else
		{
			sdlgFile.FileName = "ATM_" + lblFormNumber.Text.Trim() + ".xls";
			if (sdlgFile.ShowDialog() == DialogResult.OK)
			{
				new FileInfo(sdlgFile.FileName);
				txtFilePath.Text = sdlgFile.FileName;
			}
		}
	}

	private void cmbEmployee_SelectedValueChanged(object sender, EventArgs e)
	{
		int intEmployeeCode = Conversions.ToInteger(cmbEmployee.SelectedValue);
		PictureBox pictureBox = picProfile;
		PictureBox pictureBox2 = picDefault;
		modFunctions.SetEmployeePicture(intEmployeeCode, ref pictureBox, ref pictureBox2);
		picDefault = pictureBox2;
		picProfile = pictureBox;
		if (cmbEmployee.Items.Count > 0)
		{
			lblCodeData.Text = Strings.Format(RuntimeHelpers.GetObjectValue(cmbEmployee.SelectedValue), "####");
		}
		else
		{
			lblCodeData.Text = "";
		}
	}

	private void cmbDepartment_SelectedValueChanged(object sender, EventArgs e)
	{
		ComboBox o = cmbEmployee;
		modFunctions.FillEmployedDepartmentGroupingCombo("Employee", ref o, datSetBegin, datSetEnd, Conversions.ToInteger(cmbDepartment.SelectedValue), Conversions.ToInteger(cmbGrouping.SelectedValue), strSalaryType, "O");
		cmbEmployee = o;
		if (cmbEmployee.Items.Count == 0)
		{
			lblCodeData.Text = "";
		}
		RefreshButton();
	}

	private void cmbGrouping_SelectedValueChanged(object sender, EventArgs e)
	{
		ComboBox o = cmbEmployee;
		modFunctions.FillEmployedDepartmentGroupingCombo("Employee", ref o, datSetBegin, datSetEnd, Conversions.ToInteger(cmbDepartment.SelectedValue), Conversions.ToInteger(cmbGrouping.SelectedValue), strSalaryType, "O");
		cmbEmployee = o;
		if (cmbEmployee.Items.Count == 0)
		{
			lblCodeData.Text = "";
		}
		RefreshButton();
	}

	private void frmTSPayslip_Activated(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		checked
		{
			if (Operators.CompareString(modVariable.strShareSearchCodeNumber, "", TextCompare: false) != 0)
			{
				ModeEdit();
				ModeEnable();
				btnReport.Enabled = true;
				sqlConnection.Open();
				sqlCommand.Connection = sqlConnection;
				sqlCommand.CommandText = "SELECT * FROM PaySlip_13th WHERE payslip_no = " + modVariable.strShareSearchCodeNumber;
				SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					lblFormNumber.Text = Conversions.ToString(sqlDataReader.GetValue(0));
					dtpClaimDate.Value = Conversions.ToDate(Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(1)), "MM/dd/yyyy"));
					datSetBegin = Conversions.ToDate(Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(2)), "MM/dd/yyyy"));
					datSetEnd = Conversions.ToDate(Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(3)), "MM/dd/yyyy"));
					txtUpperRemark.Text = Strings.RTrim(Conversions.ToString(sqlDataReader.GetValue(4)));
					intGlobeTaxPeriodMonth = Conversions.ToInteger(sqlDataReader.GetValue(5));
					intGlobeTaxPeriodYear = Conversions.ToInteger(sqlDataReader.GetValue(6));
					datGlobeTaxStartPeriod = Conversions.ToDate(Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(7)), "MM/dd/yyyy"));
					datGlobeTaxEndPeriod = Conversions.ToDate(Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(8)), "MM/dd/yyyy"));
					CheckTaxPeriodAssign(Conversions.ToDate(sqlDataReader.GetValue(7)), Conversions.ToDate(sqlDataReader.GetValue(8)), ref intGlobeTaxPeriodStartYear, ref intGlobeTaxPeriodStartMonth);
					intGlobeTaxPeriodEndYear = Conversions.ToInteger(sqlDataReader.GetValue(6));
					intGlobeTaxPeriodEndMonth = Conversions.ToInteger(sqlDataReader.GetValue(5));
					strSalaryType = Conversions.ToString(sqlDataReader.GetValue(9));
					strRangeType = Conversions.ToString(sqlDataReader.GetValue(10));
					blnGlobeCheck13thMonth = false;
					blnGlobeCheckWeekTax = false;
					blnGlobeCheckSemiTax = false;
					txtRemark.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(14)));
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(19))))
					{
						lblUpdateDate.Text = "";
					}
					else
					{
						lblUpdateDate.Text = "UD " + Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(19)), "MM/dd/yyyy hh:mm:ss");
					}
				}
				sqlDataReader.Close();
				sqlConnection.Close();
				lblDateSet.Text = Strings.Format(datSetBegin, "MMMM dd, yyyy") + " - " + Strings.Format(datSetEnd, "MMMM dd, yyyy");
				if (intGlobeTaxPeriodMonth == 12)
				{
					if (DateTime.Compare(datSetEnd, datGlobeTaxEndPeriod) < 0)
					{
						blnPeriodEqualYearPeriod = false;
						blnOLDOLDPeriodEqualYearPeriodValue = false;
					}
					else
					{
						blnPeriodEqualYearPeriod = true;
						blnOLDOLDPeriodEqualYearPeriodValue = true;
					}
				}
				if (Operators.CompareString(strSalaryType, "M", TextCompare: false) == 0)
				{
					lblSalaryTypeData.Text = "Monthly";
				}
				else if (Operators.CompareString(strSalaryType, "D", TextCompare: false) == 0)
				{
					lblSalaryTypeData.Text = "Per Day";
				}
				else
				{
					lblSalaryTypeData.Text = "Both";
				}
				if (Operators.CompareString(strRangeType, "N", TextCompare: false) == 0)
				{
					lblRangeTypeData.Text = "";
				}
				else if (Operators.CompareString(strRangeType, "1", TextCompare: false) == 0)
				{
					lblRangeTypeData.Text = "1st Half of the Month";
				}
				else if (Operators.CompareString(strRangeType, "2", TextCompare: false) == 0)
				{
					lblRangeTypeData.Text = "2nd Half of the Month";
				}
				else
				{
					lblRangeTypeData.Text = "Whole Month";
				}
				GridDelete();
				GridFill(Conversions.ToDouble(lblFormNumber.Text));
				ComboBox o = cmbEmployee;
				modFunctions.FillEmployedDepartmentGroupingCombo("Employee", ref o, datSetBegin, datSetEnd, Conversions.ToInteger(cmbDepartment.SelectedValue), Conversions.ToInteger(cmbGrouping.SelectedValue), strSalaryType, "O");
				cmbEmployee = o;
				RefreshButton();
				PayslipAdvanceGridDelete();
				PayslipAdvanceGridFill(Conversions.ToDouble(lblFormNumber.Text));
				picLock.Visible = false;
				if (modFunctions.DeterminePayrollPost(intGlobeTaxPeriodYear, intGlobeTaxPeriodMonth))
				{
					picLock.Visible = true;
					btnUpdate.Enabled = false;
					btnVoid.Enabled = false;
				}
				if (DateTime.Compare(datSetEnd, datGlobeTaxEndPeriod) > 0)
				{
					if (intGlobeTaxPeriodMonth == 12)
					{
						if (modFunctions.DeterminePayrollPost(intGlobeTaxPeriodYear + 1, 1))
						{
							picLock.Visible = true;
							btnUpdate.Enabled = false;
							btnVoid.Enabled = false;
						}
					}
					else if (modFunctions.DeterminePayrollPost(intGlobeTaxPeriodYear, intGlobeTaxPeriodMonth + 1))
					{
						picLock.Visible = true;
						btnUpdate.Enabled = false;
						btnVoid.Enabled = false;
					}
				}
				modVariable.strShareSearchCodeNumber = "";
			}
			else if (modVariable.blnSharePayslipEditor)
			{
				grdDetail[4, modVariable.intSharePayslipEditorRowIndex].Value = modVariable.datSharePayslipReferenceDate;
				grdDetail[5, modVariable.intSharePayslipEditorRowIndex].Value = modVariable.strSharePayslipReferenceNo;
				grdDetail[6, modVariable.intSharePayslipEditorRowIndex].Value = modVariable.strSharePayslipBank;
				modVariable.blnSharePayslipEditor = false;
			}
			else if (Operators.CompareString(modVariable.strShareOverwriteAccess, "Y", TextCompare: false) == 0)
			{
				modVariable.strShareOverwriteAccess = "";
				if (Operators.CompareString(modVariable.strShareFormAccess, "ADD", TextCompare: false) == 0)
				{
					ProcessAdd();
				}
				else if (Operators.CompareString(modVariable.strShareFormAccess, "UPDATE", TextCompare: false) == 0)
				{
					ProcessUpdate();
				}
				else if (Operators.CompareString(modVariable.strShareFormAccess, "DELETE", TextCompare: false) == 0)
				{
					ProcessVoid();
				}
				modVariable.strShareFormAccess = "";
			}
		}
	}

	private void frmTSPayslip_Load(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string text = "";
		ToolTip toolTip = new ToolTip();
		lblDateSet.Text = Strings.Format(datSetBegin, "MMMM dd, yyyy") + " - " + Strings.Format(datSetEnd, "MMMM dd, yyyy");
		toolTip.AutoPopDelay = 5000;
		toolTip.InitialDelay = 1000;
		toolTip.ReshowDelay = 500;
		toolTip.ShowAlways = true;
		toolTip.SetToolTip(btnArrowDownDouble, "Load All Employee within the Department and Grouping (Alt+F)");
		toolTip.SetToolTip(btnInsert, "Load All Employee");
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
		o = cmbGrouping;
		modFunctions.FillGlobalCombo("Grouping", ref o, "", "", "");
		cmbGrouping = o;
		GridFill(0.0);
		PayslipFill(0.0);
		PayslipAdvanceGridFill(0.0);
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
		sqlCommand.CommandText = "SELECT period_schedule, period_other_month, period_other_day, payslip_type FROM Company_Policy WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			strCompanyPeriodSchedule = Conversions.ToString(sqlDataReader.GetValue(0));
			intCompanyPeriodMonth = Conversions.ToInteger(sqlDataReader.GetValue(1));
			intCompanyPeriodDay = Conversions.ToInteger(sqlDataReader.GetValue(2));
			strPayslipType = Conversions.ToString(sqlDataReader.GetValue(3));
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		intNumberTaxPeriod = modFunctions.GetCountTaxPeriod(datSetBegin, datSetEnd);
		if (intGlobeTaxPeriodMonth == 12)
		{
			if (DateTime.Compare(datSetEnd, datGlobeTaxEndPeriod) < 0)
			{
				blnPeriodEqualYearPeriod = false;
				blnOLDOLDPeriodEqualYearPeriodValue = false;
			}
			else
			{
				blnPeriodEqualYearPeriod = true;
				blnOLDOLDPeriodEqualYearPeriodValue = true;
			}
		}
		if (Operators.CompareString(strSalaryType, "M", TextCompare: false) == 0)
		{
			lblSalaryTypeData.Text = "Monthly";
		}
		else if (Operators.CompareString(strSalaryType, "B", TextCompare: false) == 0)
		{
			lblSalaryTypeData.Text = "Both";
		}
		else if (Operators.CompareString(strSalaryType, "D", TextCompare: false) == 0)
		{
			lblSalaryTypeData.Text = "Per Day";
		}
		else
		{
			lblSalaryTypeData.Text = "All";
		}
		if (Operators.CompareString(strRangeType, "N", TextCompare: false) == 0)
		{
			lblRangeTypeData.Text = "";
		}
		else if (Operators.CompareString(strRangeType, "1", TextCompare: false) == 0)
		{
			lblRangeTypeData.Text = "1st Half of the Month";
		}
		else if (Operators.CompareString(strRangeType, "2", TextCompare: false) == 0)
		{
			lblRangeTypeData.Text = "2nd Half of the Month";
		}
		else
		{
			lblRangeTypeData.Text = "Whole Month";
		}
		dtpClaimDate.Value = DateAndTime.Now;
		o = cmbEmployee;
		modFunctions.FillEmployedDepartmentGroupingCombo("Employee", ref o, datSetBegin, datSetEnd, Conversions.ToInteger(cmbDepartment.SelectedValue), Conversions.ToInteger(cmbGrouping.SelectedValue), strSalaryType, "O");
		cmbEmployee = o;
		RefreshButton();
		switch (modFunctions.GetCompanyStylePayslip())
		{
		case "H":
		case null:
		case "":
			optHalf.Checked = true;
			break;
		case "E":
			optExcelFormat.Checked = true;
			break;
		case "2":
			optVertical2C.Checked = true;
			break;
		case "3":
			optVertical.Checked = true;
			break;
		}
		optIncludeAdjustment.Checked = true;
		strTripFeatureON = modFunctions.GetCompanyFeatureTrip();
		strBenefitUOON = modFunctions.GetCompanyBenefitUO();
		strHMOON = modFunctions.GetCompanyHMO();
		strShowLoanBalance = modFunctions.GetCompanyShowLoanBalance();
	}

	private void optHalf_CheckedChanged(object sender, EventArgs e)
	{
		if (optHalf.Checked)
		{
			grpFile.Enabled = false;
			grpRemark.Enabled = false;
		}
	}

	private void optATMAUBExcelFormat_CheckedChanged(object sender, EventArgs e)
	{
		if (optATMAUBExcelFormat.Checked)
		{
			grpFile.Enabled = true;
			grpRemark.Enabled = false;
		}
	}

	private void optATMCHINAExcelFormat_CheckedChanged(object sender, EventArgs e)
	{
		if (optATMExcelFormat.Checked)
		{
			grpFile.Enabled = true;
			grpRemark.Enabled = false;
		}
	}

	private void optATMBPIExcelFormat_CheckedChanged(object sender, EventArgs e)
	{
		if (optATMBPIExcelFormat.Checked)
		{
			grpFile.Enabled = true;
			grpRemark.Enabled = false;
		}
	}

	private void optExcelFormat_CheckedChanged(object sender, EventArgs e)
	{
		if (optExcelFormat.Checked)
		{
			grpFile.Enabled = true;
			grpRemark.Enabled = false;
		}
	}

	private void optSummaryExcelFormat2_CheckedChanged(object sender, EventArgs e)
	{
		if (optSummaryExcelFormat2.Checked)
		{
			grpFile.Enabled = true;
			grpRemark.Enabled = false;
		}
	}

	private void optATMExcelFormat_CheckedChanged(object sender, EventArgs e)
	{
		if (optATMCHINAExcelFormat.Checked)
		{
			grpFile.Enabled = true;
			grpRemark.Enabled = false;
		}
	}

	private void optATMBDOExcelFormat_CheckedChanged(object sender, EventArgs e)
	{
		if (optATMBDOExcelFormat.Checked)
		{
			grpFile.Enabled = true;
			grpRemark.Enabled = false;
		}
	}

	private void optVertical_CheckedChanged(object sender, EventArgs e)
	{
		if (optVertical.Checked)
		{
			grpFile.Enabled = false;
			grpRemark.Enabled = true;
		}
	}

	private void optVertical2C_CheckedChanged(object sender, EventArgs e)
	{
		if (optVertical2C.Checked)
		{
			grpFile.Enabled = false;
			grpRemark.Enabled = true;
		}
	}

	private void grdDetail_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		if (btnUpdate.Visible)
		{
			frmTSPayslipTransactionEditor frmTSPayslipTransactionEditor2 = new frmTSPayslipTransactionEditor();
			AddOwnedForm(frmTSPayslipTransactionEditor2);
			modVariable.intSharePayslipEditorRowIndex = grdDetail.CurrentCell.RowIndex;
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDetail[4, grdDetail.CurrentCell.RowIndex].Value)))
			{
				frmTSPayslipTransactionEditor2.datDate = Conversions.ToDate(Strings.RTrim(Conversions.ToString(grdDetail[4, grdDetail.CurrentCell.RowIndex].Value)));
			}
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDetail[5, grdDetail.CurrentCell.RowIndex].Value)))
			{
				frmTSPayslipTransactionEditor2.strReferenceNo = Strings.RTrim(Conversions.ToString(grdDetail[5, grdDetail.CurrentCell.RowIndex].Value));
			}
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDetail[6, grdDetail.CurrentCell.RowIndex].Value)))
			{
				frmTSPayslipTransactionEditor2.strBank = Strings.RTrim(Conversions.ToString(grdDetail[6, grdDetail.CurrentCell.RowIndex].Value));
			}
			frmTSPayslipTransactionEditor2.ShowDialog();
		}
	}
}
