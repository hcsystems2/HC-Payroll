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
public class frmTSOffPayslip : frmAUV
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
	[AccessedThroughProperty("chk13thMonth")]
	private CheckBox _chk13thMonth;

	[CompilerGenerated]
	[AccessedThroughProperty("grdAdvance")]
	private DataGridView _grdAdvance;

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
	[AccessedThroughProperty("chkNo13thMonthPay")]
	private CheckBox _chkNo13thMonthPay;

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
	[AccessedThroughProperty("txtUpperRemark")]
	private TextBox _txtUpperRemark;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlProgressBar")]
	private Panel _pnlProgressBar;

	[CompilerGenerated]
	[AccessedThroughProperty("prbProgress")]
	private ProgressBar _prbProgress;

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
	[AccessedThroughProperty("colMOP")]
	private DataGridViewTextBoxColumn _colMOP;

	[CompilerGenerated]
	[AccessedThroughProperty("optExcelTrip")]
	private RadioButton _optExcelTrip;

	public DateTime datSetBegin;

	public DateTime datSetEnd;

	public string strSalaryType;

	public string strRangeType;

	public int intGlobeTaxPeriodYear;

	public int intGlobeTaxPeriodMonth;

	public DateTime datGlobeTaxStartPeriod;

	public DateTime datGlobeTaxEndPeriod;

	public bool blnPeriodEqualYearPeriod;

	public bool blnOLDOLDPeriodEqualYearPeriodValue;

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

	private decimal decGlobePrintedFor13thMonth;

	private int intGlobeAnnualEmployeeEmploymentCalendarYearDays;

	private string strLeaveYESBasicInclude;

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

	private bool blnGlobeNo13thMonth;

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

	private string strBenefitUOON;

	private string strHMOON;

	private string strSourceRate;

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

	internal virtual CheckBox chk13thMonth
	{
		[CompilerGenerated]
		get
		{
			return _chk13thMonth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = chk13thMonth_CheckedChanged;
			CheckBox checkBox = _chk13thMonth;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
			}
			_chk13thMonth = value;
			checkBox = _chk13thMonth;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
			}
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

	internal virtual CheckBox chkNo13thMonthPay
	{
		[CompilerGenerated]
		get
		{
			return _chkNo13thMonthPay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = chkNo13thMonthPay_CheckedChanged;
			CheckBox checkBox = _chkNo13thMonthPay;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
			}
			_chkNo13thMonthPay = value;
			checkBox = _chkNo13thMonthPay;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
			}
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

	internal virtual DataGridViewTextBoxColumn colMOP
	{
		[CompilerGenerated]
		get
		{
			return _colMOP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colMOP = value;
		}
	}

	internal virtual RadioButton optExcelTrip
	{
		[CompilerGenerated]
		get
		{
			return _optExcelTrip;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optExcelTrip_CheckedChanged;
			RadioButton radioButton = _optExcelTrip;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optExcelTrip = value;
			radioButton = _optExcelTrip;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	public frmTSOffPayslip()
	{
		Activated += frmTSPayslip_Activated;
		Load += frmTSPayslip_Load;
		myDAGrid = new SqlDataAdapter();
		myDSGrid = new DataSet();
		myDATripGrid = new SqlDataAdapter();
		myDSTripGrid = new DataSet();
		blnComputeAdvance = true;
		blnPayslipShow = false;
		decGlobePrintedFor13thMonth = 0m;
		intGlobeAnnualEmployeeEmploymentCalendarYearDays = 0;
		strLeaveYESBasicInclude = "";
		decGlobePrintedForSIL = 0m;
		intGlobeAnnualEmployeeEmploymentEndCalendarYearDays = 0;
		decGlobeClaimTaxWithheld = 0m;
		blnGlobeCheck13thMonth = false;
		blnGlobeCheckWeekTax = false;
		blnGlobeCheckSemiTax = false;
		blnGlobeNo13thMonth = false;
		myMonthDAGrid = new SqlDataAdapter();
		myMonthDSGrid = new DataSet();
		myPayslipDAGrid = new SqlDataAdapter();
		myPayslipDSGrid = new DataSet();
		myPayslipAdvanceDAGrid = new SqlDataAdapter();
		myPayslipAdvanceDSGrid = new DataSet();
		blnInsideGet13thMonth = false;
		blnInsideGetAnnual = false;
		strInsideName = "";
		strSourceRate = "";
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payroll_App.frmTSOffPayslip));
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
		this._grpStyle = new System.Windows.Forms.GroupBox();
		this._optATMBPIExcelFormat = new System.Windows.Forms.RadioButton();
		this._optVertical = new System.Windows.Forms.RadioButton();
		this._optHalf = new System.Windows.Forms.RadioButton();
		this._optExcelFormat = new System.Windows.Forms.RadioButton();
		this._optVertical2C = new System.Windows.Forms.RadioButton();
		this._optExcelTrip = new System.Windows.Forms.RadioButton();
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
		this._chk13thMonth = new System.Windows.Forms.CheckBox();
		this._picDefault = new System.Windows.Forms.PictureBox();
		this._picProfile = new System.Windows.Forms.PictureBox();
		this._chkNo13thMonthPay = new System.Windows.Forms.CheckBox();
		this._DataGridView1 = new System.Windows.Forms.DataGridView();
		this._grpRemark = new System.Windows.Forms.GroupBox();
		this._txtRemark = new System.Windows.Forms.TextBox();
		this._grdDetail = new System.Windows.Forms.DataGridView();
		this._colPaySlipNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colBenefitCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEmployee = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEmployeeRemark = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colReferenceDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colReferenceNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colMOP = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._grpFile = new System.Windows.Forms.GroupBox();
		this._txtFilePath = new Payroll_App.ccTextBox();
		this._btnSVPath = new System.Windows.Forms.Button();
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
		this._lblDateSet = new System.Windows.Forms.Label();
		this._lblUpdateDate = new System.Windows.Forms.Label();
		this._picLock = new System.Windows.Forms.PictureBox();
		this._sdlgFile = new System.Windows.Forms.SaveFileDialog();
		this._pnlProgressBar = new System.Windows.Forms.Panel();
		this._prbProgress = new System.Windows.Forms.ProgressBar();
		this._pnlData.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._picStatus).BeginInit();
		this._pnlGroup.SuspendLayout();
		this._grpStyle.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._picDefault).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._picProfile).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._DataGridView1).BeginInit();
		this._grpRemark.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._grdDetail).BeginInit();
		this._grpFile.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._grdAnnual).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._grdAdvance).BeginInit();
		this._grpType.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._picLock).BeginInit();
		this._pnlProgressBar.SuspendLayout();
		base.SuspendLayout();
		this.btnAdd.FlatAppearance.BorderSize = 0;
		this.btnAdd.Location = new System.Drawing.Point(1262, 680);
		this.btnAdd.Margin = new System.Windows.Forms.Padding(4);
		this.btnAdd.TabIndex = 3;
		this.btnUpdate.FlatAppearance.BorderSize = 0;
		this.btnUpdate.Location = new System.Drawing.Point(1262, 680);
		this.btnUpdate.Margin = new System.Windows.Forms.Padding(4);
		this.btnUpdate.TabIndex = 4;
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(1318, 13);
		this.btnClose.Margin = new System.Windows.Forms.Padding(4);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(1286, 13);
		this.btnMinimize.Margin = new System.Windows.Forms.Padding(4);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Margin = new System.Windows.Forms.Padding(4);
		this.btnTitle.Size = new System.Drawing.Size(1266, 25);
		this.btnTitle.Text = "TRANSACTION - UNOFFICIAL PAYSLIP";
		this.btnVoid.FlatAppearance.BorderSize = 0;
		this.btnVoid.Location = new System.Drawing.Point(12, 680);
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
		this._pnlData.Controls.Add(this._lblUpperRemark);
		this._pnlData.Controls.Add(this._txtUpperRemark);
		this._pnlData.Controls.Add(this._lblEmployeeRemark);
		this._pnlData.Controls.Add(this._txtEmployeeRemark);
		this._pnlData.Controls.Add(this._picStatus);
		this._pnlData.Controls.Add(this._btnInsert);
		this._pnlData.Controls.Add(this._pnlGroup);
		this._pnlData.Controls.Add(this._btnReport);
		this._pnlData.Controls.Add(this._grpStyle);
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
		this._pnlData.Controls.Add(this._chk13thMonth);
		this._pnlData.Controls.Add(this._picDefault);
		this._pnlData.Controls.Add(this._picProfile);
		this._pnlData.Controls.Add(this._chkNo13thMonthPay);
		this._pnlData.Controls.Add(this._DataGridView1);
		this._pnlData.Controls.Add(this._grpRemark);
		this._pnlData.Controls.Add(this._grdDetail);
		this._pnlData.Controls.Add(this._grpFile);
		this._pnlData.Controls.Add(this._grdAnnual);
		this._pnlData.Controls.Add(this._grdAdvance);
		this._pnlData.Controls.Add(this._grpType);
		this._pnlData.Location = new System.Drawing.Point(12, 85);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(1330, 589);
		this._pnlData.TabIndex = 0;
		this._lblUpperRemark.AutoSize = true;
		this._lblUpperRemark.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblUpperRemark.ForeColor = System.Drawing.Color.Black;
		this._lblUpperRemark.Location = new System.Drawing.Point(21, 111);
		this._lblUpperRemark.Name = "lblUpperRemark";
		this._lblUpperRemark.Size = new System.Drawing.Size(86, 15);
		this._lblUpperRemark.TabIndex = 404;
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
		this._lblEmployeeRemark.Location = new System.Drawing.Point(782, 85);
		this._lblEmployeeRemark.Name = "lblEmployeeRemark";
		this._lblEmployeeRemark.Size = new System.Drawing.Size(175, 21);
		this._lblEmployeeRemark.TabIndex = 402;
		this._lblEmployeeRemark.Text = "Remark";
		this._lblEmployeeRemark.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._txtEmployeeRemark.AcceptsReturn = true;
		this._txtEmployeeRemark.BackColor = System.Drawing.Color.White;
		this._txtEmployeeRemark.ForeColor = System.Drawing.Color.Black;
		this._txtEmployeeRemark.Location = new System.Drawing.Point(782, 109);
		this._txtEmployeeRemark.MaxLength = 100;
		this._txtEmployeeRemark.Multiline = true;
		this._txtEmployeeRemark.Name = "txtEmployeeRemark";
		this._txtEmployeeRemark.Size = new System.Drawing.Size(175, 23);
		this._txtEmployeeRemark.TabIndex = 2;
		this._picStatus.BackColor = System.Drawing.Color.White;
		this._picStatus.BackgroundImage = Payroll_App.My.Resources.Resources.Unofficial_Worker;
		this._picStatus.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._picStatus.Cursor = System.Windows.Forms.Cursors.Hand;
		this._picStatus.Location = new System.Drawing.Point(265, 44);
		this._picStatus.Name = "picStatus";
		this._picStatus.Size = new System.Drawing.Size(55, 55);
		this._picStatus.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this._picStatus.TabIndex = 397;
		this._picStatus.TabStop = false;
		this._btnInsert.BackgroundImage = Payroll_App.My.Resources.Resources.InsertAll_Disabled;
		this._btnInsert.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnInsert.FlatAppearance.BorderSize = 0;
		this._btnInsert.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnInsert.Location = new System.Drawing.Point(1292, 140);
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
		this._pnlGroup.ForeColor = System.Drawing.Color.Black;
		this._pnlGroup.Location = new System.Drawing.Point(361, 12);
		this._pnlGroup.Name = "pnlGroup";
		this._pnlGroup.Size = new System.Drawing.Size(658, 50);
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
		this._cmbDepartment.Size = new System.Drawing.Size(206, 23);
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
		this._cmbGrouping.Location = new System.Drawing.Point(389, 11);
		this._cmbGrouping.Name = "cmbGrouping";
		this._cmbGrouping.Size = new System.Drawing.Size(227, 23);
		this._cmbGrouping.TabIndex = 2;
		this._cmbGrouping.ValueMember = "code";
		this._btnArrowDownDouble.BackgroundImage = Payroll_App.My.Resources.Resources.Double_Arrow_Down_Disabled;
		this._btnArrowDownDouble.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnArrowDownDouble.FlatAppearance.BorderSize = 0;
		this._btnArrowDownDouble.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnArrowDownDouble.Location = new System.Drawing.Point(622, 10);
		this._btnArrowDownDouble.Name = "btnArrowDownDouble";
		this._btnArrowDownDouble.Size = new System.Drawing.Size(24, 24);
		this._btnArrowDownDouble.TabIndex = 3;
		this._btnArrowDownDouble.Text = "          &F";
		this._btnArrowDownDouble.UseVisualStyleBackColor = true;
		this._lblGrouping.BackColor = System.Drawing.Color.Transparent;
		this._lblGrouping.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblGrouping.Location = new System.Drawing.Point(310, 10);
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
		this._btnReport.Location = new System.Drawing.Point(295, 108);
		this._btnReport.Name = "btnReport";
		this._btnReport.Size = new System.Drawing.Size(48, 48);
		this._btnReport.TabIndex = 8;
		this._btnReport.UseVisualStyleBackColor = true;
		this._btnReport.Visible = false;
		this._grpStyle.Controls.Add(this._optATMBPIExcelFormat);
		this._grpStyle.Controls.Add(this._optVertical);
		this._grpStyle.Controls.Add(this._optHalf);
		this._grpStyle.Controls.Add(this._optExcelFormat);
		this._grpStyle.Controls.Add(this._optVertical2C);
		this._grpStyle.Controls.Add(this._optExcelTrip);
		this._grpStyle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpStyle.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpStyle.Location = new System.Drawing.Point(17, 217);
		this._grpStyle.Name = "grpStyle";
		this._grpStyle.Size = new System.Drawing.Size(325, 90);
		this._grpStyle.TabIndex = 7;
		this._grpStyle.TabStop = false;
		this._grpStyle.Text = "Style";
		this._optATMBPIExcelFormat.AutoSize = true;
		this._optATMBPIExcelFormat.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optATMBPIExcelFormat.ForeColor = System.Drawing.Color.Black;
		this._optATMBPIExcelFormat.Location = new System.Drawing.Point(12, 41);
		this._optATMBPIExcelFormat.Name = "optATMBPIExcelFormat";
		this._optATMBPIExcelFormat.Size = new System.Drawing.Size(150, 19);
		this._optATMBPIExcelFormat.TabIndex = 1;
		this._optATMBPIExcelFormat.Text = "ATM (BPI) Excel Format";
		this._optATMBPIExcelFormat.UseVisualStyleBackColor = true;
		this._optVertical.AutoSize = true;
		this._optVertical.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optVertical.ForeColor = System.Drawing.Color.Black;
		this._optVertical.Location = new System.Drawing.Point(168, 66);
		this._optVertical.Name = "optVertical";
		this._optVertical.Size = new System.Drawing.Size(132, 19);
		this._optVertical.TabIndex = 5;
		this._optVertical.Text = "Vertical Display (3C)";
		this._optVertical.UseVisualStyleBackColor = true;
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
		this._optExcelFormat.AutoSize = true;
		this._optExcelFormat.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optExcelFormat.ForeColor = System.Drawing.Color.Black;
		this._optExcelFormat.Location = new System.Drawing.Point(12, 64);
		this._optExcelFormat.Name = "optExcelFormat";
		this._optExcelFormat.Size = new System.Drawing.Size(150, 19);
		this._optExcelFormat.TabIndex = 2;
		this._optExcelFormat.Text = "Summary Excel Format";
		this._optExcelFormat.UseVisualStyleBackColor = true;
		this._optVertical2C.AutoSize = true;
		this._optVertical2C.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optVertical2C.ForeColor = System.Drawing.Color.Black;
		this._optVertical2C.Location = new System.Drawing.Point(168, 41);
		this._optVertical2C.Name = "optVertical2C";
		this._optVertical2C.Size = new System.Drawing.Size(135, 19);
		this._optVertical2C.TabIndex = 4;
		this._optVertical2C.Text = "Vertical Display  (2C)";
		this._optVertical2C.UseVisualStyleBackColor = true;
		this._optExcelTrip.AutoSize = true;
		this._optExcelTrip.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optExcelTrip.ForeColor = System.Drawing.Color.Black;
		this._optExcelTrip.Location = new System.Drawing.Point(169, 16);
		this._optExcelTrip.Name = "optExcelTrip";
		this._optExcelTrip.Size = new System.Drawing.Size(150, 19);
		this._optExcelTrip.TabIndex = 3;
		this._optExcelTrip.Text = "DTR Excel Format (Trip)";
		this._optExcelTrip.UseVisualStyleBackColor = true;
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
		this._grpLine.Location = new System.Drawing.Point(24, 113);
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
		this._lblClaimDate.Location = new System.Drawing.Point(21, 145);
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
		this._cmbEmployee.Size = new System.Drawing.Size(350, 23);
		this._cmbEmployee.TabIndex = 1;
		this._cmbEmployee.ValueMember = "code";
		this._lblEmployee.BackColor = System.Drawing.Color.Transparent;
		this._lblEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEmployee.ForeColor = System.Drawing.Color.Black;
		this._lblEmployee.Location = new System.Drawing.Point(426, 85);
		this._lblEmployee.Name = "lblEmployee";
		this._lblEmployee.Size = new System.Drawing.Size(350, 21);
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
		this._chk13thMonth.AutoSize = true;
		this._chk13thMonth.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chk13thMonth.ForeColor = System.Drawing.Color.Black;
		this._chk13thMonth.Location = new System.Drawing.Point(25, 196);
		this._chk13thMonth.Name = "chk13thMonth";
		this._chk13thMonth.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this._chk13thMonth.Size = new System.Drawing.Size(262, 19);
		this._chk13thMonth.TabIndex = 6;
		this._chk13thMonth.Text = "                                 Advance 13th Month Pay";
		this._chk13thMonth.UseVisualStyleBackColor = true;
		this._picDefault.BackColor = System.Drawing.Color.White;
		this._picDefault.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picDefault.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._picDefault.Location = new System.Drawing.Point(963, 72);
		this._picDefault.Name = "picDefault";
		this._picDefault.Size = new System.Drawing.Size(60, 60);
		this._picDefault.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this._picDefault.TabIndex = 388;
		this._picDefault.TabStop = false;
		this._picProfile.BackColor = System.Drawing.Color.White;
		this._picProfile.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picProfile.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._picProfile.Location = new System.Drawing.Point(963, 72);
		this._picProfile.Name = "picProfile";
		this._picProfile.Size = new System.Drawing.Size(60, 60);
		this._picProfile.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this._picProfile.TabIndex = 389;
		this._picProfile.TabStop = false;
		this._picProfile.Visible = false;
		this._chkNo13thMonthPay.AutoSize = true;
		this._chkNo13thMonthPay.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkNo13thMonthPay.ForeColor = System.Drawing.Color.Black;
		this._chkNo13thMonthPay.Location = new System.Drawing.Point(25, 171);
		this._chkNo13thMonthPay.Name = "chkNo13thMonthPay";
		this._chkNo13thMonthPay.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this._chkNo13thMonthPay.Size = new System.Drawing.Size(262, 19);
		this._chkNo13thMonthPay.TabIndex = 5;
		this._chkNo13thMonthPay.Text = "                                           No 13th Month Pay";
		this._chkNo13thMonthPay.UseVisualStyleBackColor = true;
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
		this._DataGridView1.Location = new System.Drawing.Point(91, 507);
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
		this._DataGridView1.Size = new System.Drawing.Size(136, 27);
		this._DataGridView1.TabIndex = 395;
		this._DataGridView1.TabStop = false;
		this._DataGridView1.Visible = false;
		this._grpRemark.Controls.Add(this._txtRemark);
		this._grpRemark.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpRemark.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpRemark.Location = new System.Drawing.Point(17, 419);
		this._grpRemark.Name = "grpRemark";
		this._grpRemark.Size = new System.Drawing.Size(325, 155);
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
		this._txtRemark.Size = new System.Drawing.Size(290, 120);
		this._txtRemark.TabIndex = 0;
		this._grdDetail.AllowUserToAddRows = false;
		this._grdDetail.AllowUserToDeleteRows = false;
		dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle6.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.White;
		this._grdDetail.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
		this._grdDetail.BackgroundColor = System.Drawing.Color.White;
		this._grdDetail.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle7.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle7.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdDetail.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
		this._grdDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdDetail.Columns.AddRange(this._colPaySlipNo, this._colBenefitCode, this._colEmployee, this._colEmployeeRemark, this._colReferenceDate, this._colReferenceNo, this._colMOP);
		this._grdDetail.DataMember = "Off_Payslip_Detail";
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle8.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle8.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdDetail.DefaultCellStyle = dataGridViewCellStyle8;
		this._grdDetail.EnableHeadersVisualStyles = false;
		this._grdDetail.GridColor = System.Drawing.Color.White;
		this._grdDetail.Location = new System.Drawing.Point(361, 140);
		this._grdDetail.Name = "grdDetail";
		this._grdDetail.ReadOnly = true;
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle9.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdDetail.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
		this._grdDetail.RowHeadersVisible = false;
		dataGridViewCellStyle10.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle10.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle10.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.White;
		this._grdDetail.RowsDefaultCellStyle = dataGridViewCellStyle10;
		this._grdDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdDetail.Size = new System.Drawing.Size(921, 434);
		this._grdDetail.TabIndex = 11;
		this._grdDetail.TabStop = false;
		this._colPaySlipNo.DataPropertyName = "payslip_no";
		this._colPaySlipNo.HeaderText = "PAY SLIP NO.";
		this._colPaySlipNo.Name = "colPaySlipNo";
		this._colPaySlipNo.ReadOnly = true;
		this._colPaySlipNo.Visible = false;
		this._colBenefitCode.DataPropertyName = "employee_code";
		dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colBenefitCode.DefaultCellStyle = dataGridViewCellStyle11;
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
		dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle12.Format = "d";
		dataGridViewCellStyle12.NullValue = null;
		this._colReferenceDate.DefaultCellStyle = dataGridViewCellStyle12;
		this._colReferenceDate.HeaderText = "REF. DATE";
		this._colReferenceDate.Name = "colReferenceDate";
		this._colReferenceDate.ReadOnly = true;
		this._colReferenceNo.DataPropertyName = "reference_no";
		dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._colReferenceNo.DefaultCellStyle = dataGridViewCellStyle13;
		this._colReferenceNo.HeaderText = "REF. NO.";
		this._colReferenceNo.Name = "colReferenceNo";
		this._colReferenceNo.ReadOnly = true;
		this._colMOP.DataPropertyName = "bank";
		dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colMOP.DefaultCellStyle = dataGridViewCellStyle14;
		this._colMOP.HeaderText = "MOP";
		this._colMOP.Name = "colMOP";
		this._colMOP.ReadOnly = true;
		this._grpFile.Controls.Add(this._txtFilePath);
		this._grpFile.Controls.Add(this._btnSVPath);
		this._grpFile.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpFile.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpFile.Location = new System.Drawing.Point(17, 350);
		this._grpFile.Name = "grpFile";
		this._grpFile.Size = new System.Drawing.Size(325, 68);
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
		this._grdAnnual.AllowUserToAddRows = false;
		this._grdAnnual.AllowUserToDeleteRows = false;
		dataGridViewCellStyle15.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle15.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle15.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle15.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle15.SelectionForeColor = System.Drawing.Color.White;
		this._grdAnnual.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle15;
		this._grdAnnual.BackgroundColor = System.Drawing.Color.White;
		this._grdAnnual.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle16.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle16.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle16.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle16.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle16.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle16.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdAnnual.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle16;
		this._grdAnnual.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdAnnual.Columns.AddRange(this._colEmployeeCode, this._colBenefitRefCode, this._colPayrollType, this._colSalaryRate, this._colPeriodMonth, this._colSalaryRateType, this._colDayCode, this._colDate, this._colAbsent, this._colPresent, this._colTardiness, this._colUndertime, this._colDetailCode, this._colDetailName, this._colRemark, this._DataGridViewTextBoxColumn3, this._colMWEAmount, this._colCola, this._colMWECola);
		this._grdAnnual.DataMember = "RPPayslip";
		dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle17.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle17.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle17.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle17.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle17.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdAnnual.DefaultCellStyle = dataGridViewCellStyle17;
		this._grdAnnual.EnableHeadersVisualStyles = false;
		this._grdAnnual.GridColor = System.Drawing.Color.White;
		this._grdAnnual.Location = new System.Drawing.Point(23, 481);
		this._grdAnnual.Name = "grdAnnual";
		this._grdAnnual.ReadOnly = true;
		dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle18.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle18.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle18.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle18.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle18.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle18.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdAnnual.RowHeadersDefaultCellStyle = dataGridViewCellStyle18;
		this._grdAnnual.RowHeadersVisible = false;
		dataGridViewCellStyle19.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle19.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle19.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle19.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle19.SelectionForeColor = System.Drawing.Color.White;
		this._grdAnnual.RowsDefaultCellStyle = dataGridViewCellStyle19;
		this._grdAnnual.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdAnnual.Size = new System.Drawing.Size(969, 93);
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
		dataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle20.Format = "N2";
		dataGridViewCellStyle20.NullValue = null;
		this._colAbsent.DefaultCellStyle = dataGridViewCellStyle20;
		this._colAbsent.HeaderText = "ABSENT";
		this._colAbsent.Name = "colAbsent";
		this._colAbsent.ReadOnly = true;
		this._colAbsent.Width = 80;
		this._colPresent.DataPropertyName = "hour_attendance";
		dataGridViewCellStyle21.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle21.Format = "N2";
		this._colPresent.DefaultCellStyle = dataGridViewCellStyle21;
		this._colPresent.HeaderText = "PRESENT";
		this._colPresent.Name = "colPresent";
		this._colPresent.ReadOnly = true;
		this._colPresent.Width = 80;
		this._colTardiness.DataPropertyName = "hour_tardiness";
		dataGridViewCellStyle22.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle22.Format = "N2";
		this._colTardiness.DefaultCellStyle = dataGridViewCellStyle22;
		this._colTardiness.HeaderText = "TARDINESS";
		this._colTardiness.Name = "colTardiness";
		this._colTardiness.ReadOnly = true;
		this._colTardiness.Width = 80;
		this._colUndertime.DataPropertyName = "hour_undertime";
		dataGridViewCellStyle23.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle23.Format = "N2";
		this._colUndertime.DefaultCellStyle = dataGridViewCellStyle23;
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
		this._DataGridViewTextBoxColumn3.DataPropertyName = "amount";
		dataGridViewCellStyle24.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle24.Format = "N2";
		dataGridViewCellStyle24.NullValue = null;
		this._DataGridViewTextBoxColumn3.DefaultCellStyle = dataGridViewCellStyle24;
		this._DataGridViewTextBoxColumn3.HeaderText = "AMT";
		this._DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3";
		this._DataGridViewTextBoxColumn3.ReadOnly = true;
		this._DataGridViewTextBoxColumn3.Width = 80;
		this._colMWEAmount.DataPropertyName = "mwe_amount";
		dataGridViewCellStyle25.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle25.Format = "N2";
		this._colMWEAmount.DefaultCellStyle = dataGridViewCellStyle25;
		this._colMWEAmount.HeaderText = "MWE AMOUNT";
		this._colMWEAmount.Name = "colMWEAmount";
		this._colMWEAmount.ReadOnly = true;
		this._colMWEAmount.Width = 80;
		this._colCola.DataPropertyName = "cola";
		dataGridViewCellStyle26.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle26.Format = "N2";
		this._colCola.DefaultCellStyle = dataGridViewCellStyle26;
		this._colCola.HeaderText = "COLA";
		this._colCola.Name = "colCola";
		this._colCola.ReadOnly = true;
		this._colCola.Width = 80;
		this._colMWECola.DataPropertyName = "mwe_cola";
		dataGridViewCellStyle27.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle27.Format = "N2";
		this._colMWECola.DefaultCellStyle = dataGridViewCellStyle27;
		this._colMWECola.HeaderText = "MWE COLA";
		this._colMWECola.Name = "colMWECola";
		this._colMWECola.ReadOnly = true;
		this._colMWECola.Width = 80;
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
		this._grdAdvance.DataMember = "Off_PaySlip_Advance";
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
		this._grdAdvance.Size = new System.Drawing.Size(301, 61);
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
		this._grpType.Location = new System.Drawing.Point(17, 304);
		this._grpType.Name = "grpType";
		this._grpType.Size = new System.Drawing.Size(326, 45);
		this._grpType.TabIndex = 8;
		this._grpType.TabStop = false;
		this._grpType.Text = "Type";
		this._optIncludeAdjustment.AutoSize = true;
		this._optIncludeAdjustment.Checked = true;
		this._optIncludeAdjustment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optIncludeAdjustment.ForeColor = System.Drawing.Color.Black;
		this._optIncludeAdjustment.Location = new System.Drawing.Point(168, 16);
		this._optIncludeAdjustment.Name = "optIncludeAdjustment";
		this._optIncludeAdjustment.Size = new System.Drawing.Size(132, 19);
		this._optIncludeAdjustment.TabIndex = 1;
		this._optIncludeAdjustment.TabStop = true;
		this._optIncludeAdjustment.Text = "Include Adjustment";
		this._optIncludeAdjustment.UseVisualStyleBackColor = true;
		this._optExcludeAdjustment.AutoSize = true;
		this._optExcludeAdjustment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optExcludeAdjustment.ForeColor = System.Drawing.Color.Black;
		this._optExcludeAdjustment.Location = new System.Drawing.Point(27, 16);
		this._optExcludeAdjustment.Name = "optExcludeAdjustment";
		this._optExcludeAdjustment.Size = new System.Drawing.Size(134, 19);
		this._optExcludeAdjustment.TabIndex = 0;
		this._optExcludeAdjustment.Text = "Exclude Adjustment";
		this._optExcludeAdjustment.UseVisualStyleBackColor = true;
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
		this._pnlProgressBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlProgressBar.Controls.Add(this._prbProgress);
		this._pnlProgressBar.Location = new System.Drawing.Point(522, 332);
		this._pnlProgressBar.Name = "pnlProgressBar";
		this._pnlProgressBar.Size = new System.Drawing.Size(317, 50);
		this._pnlProgressBar.TabIndex = 405;
		this._pnlProgressBar.Visible = false;
		this._prbProgress.Location = new System.Drawing.Point(13, 13);
		this._prbProgress.Name = "prbProgress";
		this._prbProgress.Size = new System.Drawing.Size(289, 23);
		this._prbProgress.TabIndex = 79;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(1360, 715);
		base.Controls.Add(this._pnlProgressBar);
		base.Controls.Add(this._picLock);
		base.Controls.Add(this._lblUpdateDate);
		base.Controls.Add(this._lblDateSet);
		base.Controls.Add(this._pnlData);
		base.Margin = new System.Windows.Forms.Padding(4);
		base.Name = "frmTSOffPayslip";
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnF5, 0);
		base.Controls.SetChildIndex(this.btnF2, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this._lblDateSet, 0);
		base.Controls.SetChildIndex(this._lblUpdateDate, 0);
		base.Controls.SetChildIndex(this.btnUpdate, 0);
		base.Controls.SetChildIndex(this.btnAdd, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this.btnVoid, 0);
		base.Controls.SetChildIndex(this.btnArrowUp, 0);
		base.Controls.SetChildIndex(this.btnArrowDown, 0);
		base.Controls.SetChildIndex(this._picLock, 0);
		base.Controls.SetChildIndex(this._pnlProgressBar, 0);
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._picStatus).EndInit();
		this._pnlGroup.ResumeLayout(false);
		this._grpStyle.ResumeLayout(false);
		this._grpStyle.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._picDefault).EndInit();
		((System.ComponentModel.ISupportInitialize)this._picProfile).EndInit();
		((System.ComponentModel.ISupportInitialize)this._DataGridView1).EndInit();
		this._grpRemark.ResumeLayout(false);
		this._grpRemark.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._grdDetail).EndInit();
		this._grpFile.ResumeLayout(false);
		this._grpFile.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._grdAnnual).EndInit();
		((System.ComponentModel.ISupportInitialize)this._grdAdvance).EndInit();
		this._grpType.ResumeLayout(false);
		this._grpType.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._picLock).EndInit();
		this._pnlProgressBar.ResumeLayout(false);
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public override void AdditionalEdit()
	{
		optATMBPIExcelFormat.Enabled = true;
		optExcelFormat.Enabled = true;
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
		sqlCommand.CommandText = "SELECT employee_code FROM Off_Payslip_Detail WHERE payslip_no = " + lblFormNumber.Text;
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
		sqlCommand.CommandText = "SELECT start_date, end_date, type FROM Employee_Employment WHERE status = 'U' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [start_date] <= '" + Conversions.ToString(datCurrentMonthEnd) + "' AND end_date >= '" + Conversions.ToString(datCurrentMonthStart) + "'";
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
		sqlCommand.CommandText = "SELECT start_date, end_date, type FROM Employee_Employment WHERE status = 'U' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [start_date] <= '" + Conversions.ToString(datCurrentMonthEnd) + "' AND end_date >= '" + Conversions.ToString(datCurrentMonthStart) + "'";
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
		sqlCommand.CommandText = "SELECT start_date, end_date, type FROM Employee_Employment WHERE status = 'U' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [start_date] <= '" + Conversions.ToString(datCurrentMonthEnd) + "' AND end_date >= '" + Conversions.ToString(datCurrentMonthStart) + "'";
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
		sqlCommand.CommandText = "SELECT start_date, end_date, type FROM Employee_Employment WHERE status = 'U' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [start_date] <= '" + Conversions.ToString(datCurrentMonthEnd) + "' AND end_date >= '" + Conversions.ToString(datCurrentMonthStart) + "'";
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
		string[] array = new string[39]
		{
			"", "A", "B", "C", "D", "E", "F", "G", "H", "I",
			"J", "K", "L", "M", "N", "O", "P", "Q", "R", "S",
			"T", "U", "V", "W", "X", "Y", "Z", "AA", "AB", "AC",
			"AD", "AE", "AF", "AG", "AH", "AI", "AJ", "AK", "AL"
		};
		string[] array2 = new string[39]
		{
			"", "NO.", "NAME OF EMPLOYEE", "DEPARTMENT", "ATM NO.", "ALIAS", "HR. OF WORK", "RATE", "", "TOTAL REGULAR WAGE",
			"ADJ. BASIC", "OVERTIME", "", "", "", "", "ADJ. OT", "TOTAL BASIC & OT AMOUNT", "COLA", "HR. OF LEAVE",
			"LEAVE", "DE MINIMIS BENEFIT", "OTHER BENEFIT", "OTHER FORM OF COMPENSATION", "SIL", "13TH MONTH PAY", "SEPARATION PAY", "RETIREMENT PAY", "BENEFIT AMOUNT", "DEDUCTION",
			"", "", "", "", "", "TOTAL AMOUNT", "DEDUCTION", "ADJUSTMENT", "NET AMOUNT"
		};
		string[] array3 = new string[39]
		{
			"", "", "", "", "", "", "", "", "", "",
			"", "OT", "RD", "SPH", "LH", "ND", "", "", "", "",
			"", "", "", "", "", "", "", "", "", "PAGIBIG",
			"PHILHEALTH", "SSS", "TAX WITHHELD", "PAG-IBIG LOAN", "SSS LOAN", "", "COMPANY LOAN", "", ""
		};
		double[] array4 = new double[39]
		{
			0.0, 4.0, 35.0, 15.0, 12.0, 10.0, 8.0, 10.0, 2.5, 10.0,
			9.0, 9.0, 9.0, 9.0, 9.0, 9.0, 10.0, 10.0, 7.0, 8.0,
			10.0, 10.0, 10.0, 15.0, 10.0, 12.0, 12.0, 12.0, 12.0, 9.0,
			10.0, 9.0, 9.0, 9.0, 9.0, 12.0, 10.0, 12.0, 15.0
		};
		_ = new string[37]
		{
			"", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT", "RIGHT", "RIGHT", "MIDDLE", "LEFT",
			"MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT",
			"MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "LEFT", "LEFT", "LEFT", "LEFT",
			"MIDDLE", "MIDDLE", "RIGHT", "RIGHT", "RIGHT", "MIDDLE", "MIDDLE"
		};
		string[] array5 = new string[4] { "", "NO.", "NAME OF EMPLOYEE", "DEPARTMENT" };
		double[] array6 = new double[4] { 0.0, 4.0, 35.0, 15.0 };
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
		sqlCommand.CommandText = "SELECT claim_date, from_date, to_date FROM Off_Payslip WHERE payslip_no = " + lblFormNumber.Text.Trim();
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
		NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C1:AL1" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C1" }, null, null, null), null, "Value", new object[1] { "CLAIM DATE : " + Strings.Format(dateTime, "MM/dd/yyyy") }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C2:AL2" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C2" }, null, null, null), null, "Value", new object[1] { "DATE : " + Strings.Format(dateTime2, "MM/dd/yyyy") + " - " + Strings.Format(dateTime3, "MM/dd/yyyy") }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C2" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C2" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C2" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A5" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A3:AL3" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A4:AL4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A5:AL5" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A4:AL4" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A4:AL4" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A4:AL4" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A5:AL5" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A5:AL5" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A5:AL5" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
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
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 34 }, null, null, OptimisticSet: false, RValueBase: true);
				num++;
			}
			while (num <= 38);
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
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "5" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 34 }, null, null, OptimisticSet: false, RValueBase: true);
				num++;
			}
			while (num <= 38);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "G4:H4" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "K4:O4" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "AC4:AH4" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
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
			num = 35;
			do
			{
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4:" + array[num] + "5" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				num++;
			}
			while (num <= 35);
			num = 37;
			do
			{
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4:" + array[num] + "5" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				num++;
			}
			while (num <= 38);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Rows", new object[1] { 4 }, null, null, null), null, "RowHeight", new object[1] { 15 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "F:G" }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "I:AL" }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
			num = 6;
			DataTable dataTable = myPayslipDSGrid.Tables["RPPayslip"];
			sqlCommand.Connection = sqlConnection;
			sqlConnection.Open();
			sqlCommand.CommandText = "SELECT code, last_name, first_name, middle_name, suffix, alias, department, atm_no FROM (SELECT Employee.code, Employee.last_name, Employee.first_name, Employee.middle_name, Employee.suffix, Employee.alias, (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE employee_code = Employee.code AND [date]  <='" + Conversions.ToString(datSetEnd) + "' ORDER BY [date] DESC) AS department, atm_no FROM Off_Payslip_Detail INNER JOIN Employee ON Off_Payslip_Detail.employee_code = Employee.code WHERE payslip_no = " + lblFormNumber.Text.Trim() + ") AS Employee ORDER BY department ASC, last_name ASC, first_name ASC, middle_name ASC, suffix ASC";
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
								decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num13, num15), num16), num17), num18), num19), num21), num22);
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
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[26] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num21 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[27] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num22 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[28] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[29] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num23 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[30] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num24 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[31] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num25 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[32] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num26 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[33] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num27 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[34] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num28 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[35] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ")-SUM(AC" + Conversions.ToString(num) + ":AH" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[36] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num29 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[37] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { decimal.Add(decimal.Subtract(decimal.Subtract(decimal.Add(num30, num33), num34), num31), num32) }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[38] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ")-SUM(AC" + Conversions.ToString(num) + ":AH" + Conversions.ToString(num) + ") -AJ" + Conversions.ToString(num) + "+AK" + Conversions.ToString(num) }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
								int num35 = 1;
								do
								{
									NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num35] + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
									num35++;
								}
								while (num35 <= 38);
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
								num33 = 0m;
								num34 = 0m;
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
								num22 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num22, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else
							{
								num21 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num21, dataRow["amount"]), dataRow["mwe_amount"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "DEC", TextCompare: false))
						{
							if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 1, TextCompare: false))
							{
								num23 = Conversions.ToDecimal(Operators.AddObject(num23, dataRow["amount"]));
							}
							else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 2, TextCompare: false))
							{
								num24 = Conversions.ToDecimal(Operators.AddObject(num24, dataRow["amount"]));
							}
							else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 3, TextCompare: false))
							{
								num25 = Conversions.ToDecimal(Operators.AddObject(num25, dataRow["amount"]));
							}
							else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 4, TextCompare: false))
							{
								num26 = Conversions.ToDecimal(Operators.AddObject(num26, dataRow["amount"]));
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
							num27 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num27, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "LS", TextCompare: false))
						{
							num28 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num28, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "LC", TextCompare: false))
						{
							num29 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num29, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "A", TextCompare: false))
						{
							num30 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num30, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "AWT", TextCompare: false))
						{
							num31 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num31, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "DWT", TextCompare: false))
						{
							num32 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num32, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "A13", TextCompare: false))
						{
							num33 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num33, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "D13", TextCompare: false))
						{
							num34 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num34, dataRow["amount"]), dataRow["mwe_amount"]));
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
					decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num13, num15), num16), num17), num18), num19), num21), num22);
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
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[26] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num21 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[27] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num22 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[28] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[29] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num23 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[30] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num24 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[31] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num25 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[32] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num26 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[33] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num27 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[34] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num28 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[35] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ")-SUM(AC" + Conversions.ToString(num) + ":AH" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[36] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num29 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[37] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { decimal.Add(decimal.Subtract(decimal.Subtract(decimal.Add(num30, num33), num34), num31), num32) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[38] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ")-SUM(AC" + Conversions.ToString(num) + ":AH" + Conversions.ToString(num) + ") -AJ" + Conversions.ToString(num) + "+AK" + Conversions.ToString(num) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					int num36 = 1;
					do
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num36] + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
						num36++;
					}
					while (num36 <= 38);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":AL" + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					num++;
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "I" + Conversions.ToString(num) + ":AR" + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlDouble }, null, null, OptimisticSet: false, RValueBase: true);
			num++;
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { "TOTAL" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":H" + Conversions.ToString(num) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":AR" + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 11 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":AR" + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			int num37 = 9;
			do
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num37] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(" + array[num37] + "6:" + array[num37] + Conversions.ToString(num - 1) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
				num37++;
			}
			while (num37 <= 38);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Columns", new object[1] { "AC:AH" }, null, null, null), null, "EntireColumn", new object[0], null, null, null), null, "Hidden", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Columns", new object[1] { "X" }, null, null, null), null, "EntireColumn", new object[0], null, null, null), null, "Hidden", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Columns", new object[1] { "Z:AA" }, null, null, null), null, "EntireColumn", new object[0], null, null, null), null, "Hidden", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Columns", new object[1] { "AJ" }, null, null, null), null, "EntireColumn", new object[0], null, null, null), null, "Hidden", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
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
			int num38 = 0;
			int num39 = 0;
			int num40 = 0;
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
			sqlCommand.Connection = sqlConnection;
			sqlConnection.Open();
			sqlCommand.CommandText = "SELECT claim_date, from_date, to_date FROM Off_Payslip WHERE payslip_no = " + lblFormNumber.Text.Trim();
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
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num] + "5" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 34 }, null, null, OptimisticSet: false, RValueBase: true);
				num++;
			}
			while (num <= 3);
			sqlCommand.CommandText = "SELECT code, RTRIM(name) AS name FROM Adjustment WHERE type = 'O' OR type = 'C'";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				do
				{
					num39++;
					num40 = num39 + 3;
					object instance8 = objectValue4;
					object[] array18 = new object[1] { num40 };
					array8 = array18;
					bool[] array19 = new bool[1] { true };
					array10 = array19;
					object instance9 = NewLateBinding.LateGet(instance8, null, "Columns", array18, null, null, array19);
					if (array10[0])
					{
						num40 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array8[0]), typeof(int));
					}
					NewLateBinding.LateSetComplex(instance9, null, "ColumnWidth", new object[1] { 14 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num40] + "4" }, null, null, null), null, "Value", new object[1] { NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(0) }, null, null, null) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num40] + "4" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num40] + "4" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num40] + "4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num40] + "4" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 34 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num40] + "5" }, null, null, null), null, "Value", new object[1] { NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(1) }, null, null, null) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num40] + "5" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num40] + "5" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num40] + "5" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num40] + "5" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 34 }, null, null, OptimisticSet: false, RValueBase: true);
				}
				while (sqlDataReader.Read());
				num39++;
				num40 = num39 + 3;
				object instance10 = objectValue4;
				object[] array20 = new object[1] { num40 };
				array8 = array20;
				bool[] array21 = new bool[1] { true };
				array10 = array21;
				object instance11 = NewLateBinding.LateGet(instance10, null, "Columns", array20, null, null, array21);
				if (array10[0])
				{
					num40 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array8[0]), typeof(int));
				}
				NewLateBinding.LateSetComplex(instance11, null, "ColumnWidth", new object[1] { 14 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num40] + "4" }, null, null, null), null, "Value", new object[1] { 9 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num40] + "4" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num40] + "4" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num40] + "4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num40] + "4" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 34 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num40] + "5" }, null, null, null), null, "Value", new object[1] { "ADVANCE 13TH MONTH PAY" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num40] + "5" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num40] + "5" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num40] + "5" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num40] + "5" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 34 }, null, null, OptimisticSet: false, RValueBase: true);
				num38 = num40;
			}
			else
			{
				num39 = 0;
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
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A3:" + array[num40] + "3" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A4:" + array[num40] + "4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A5:" + array[num40] + "5" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A4:" + array[num40] + "4" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A4:" + array[num40] + "4" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A4:" + array[num40] + "4" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A5:" + array[num40] + "5" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A5:" + array[num40] + "5" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A5:" + array[num40] + "5" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			SqlConnection sqlConnection2 = new SqlConnection(modVariable.strConnection);
			SqlCommand sqlCommand2 = new SqlCommand();
			int num41 = 0;
			bool flag2 = false;
			sqlCommand.Connection = sqlConnection;
			sqlConnection.Open();
			sqlCommand2.Connection = sqlConnection2;
			sqlConnection2.Open();
			DataTable dataTable2 = myPayslipDSGrid.Tables["RPPayslip"];
			sqlCommand.CommandText = "SELECT code, last_name, first_name, middle_name, suffix, alias, department, atm_no FROM (SELECT Employee.code, Employee.last_name, Employee.first_name, Employee.middle_name, Employee.suffix, Employee.alias, (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE employee_code = Employee.code AND [date]  <='" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' ORDER BY [date] DESC) AS department, atm_no FROM Off_Payslip_Detail INNER JOIN Employee ON Off_Payslip_Detail.employee_code = Employee.code WHERE payslip_no = " + lblFormNumber.Text.Trim() + ") AS Employee ORDER BY department ASC, last_name ASC, first_name ASC, middle_name ASC, suffix ASC";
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
					sqlCommand2.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT Off_Payroll_Adjustment.adjustment_code, SUM(AMOUNT) AS amount FROM Off_Payroll INNER JOIN Off_Payroll_Adjustment INNER JOIN Adjustment ON Off_Payroll_Adjustment.adjustment_code = Adjustment.code ON Off_Payroll.ref_code = Off_Payroll_Adjustment.ref_code WHERE employee_code = ", sqlDataReader.GetValue(0)), " AND (Adjustment.type = 'O' OR Adjustment.type = 'C') AND Off_Payroll_Adjustment.date_day BETWEEN '"), Strings.Format(datSetBegin, "MM/dd/yyyy")), "' AND '"), Strings.Format(datSetEnd, "MM/dd/yyyy")), "' GROUP BY Off_Payroll_Adjustment.adjustment_code "));
					SqlDataReader sqlDataReader2 = sqlCommand2.ExecuteReader();
					if (sqlDataReader2.Read())
					{
						do
						{
							num41 = 4;
							flag2 = false;
							do
							{
								if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + Conversions.ToString(4) }, null, null, null), null, "Value", new object[0], null, null, null), sqlDataReader2.GetValue(0), TextCompare: false))
								{
									NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader2.GetValue(1) }, null, null, OptimisticSet: false, RValueBase: true);
									NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + Conversions.ToString(num) }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
									flag2 = true;
								}
								num41++;
							}
							while (!flag2);
						}
						while (sqlDataReader2.Read());
					}
					sqlDataReader2.Close();
					DataRow[] array22 = dataTable2.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("employee_code = ", sqlDataReader.GetValue(0)), " AND payroll_type = 'A13' AND detail_code = "), 5)), "");
					foreach (DataRow dataRow2 in array22)
					{
						num41 = num38;
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { dataRow2["amount"] }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + Conversions.ToString(num) }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
					}
					DataRow[] array23 = dataTable2.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("employee_code = ", sqlDataReader.GetValue(0)), " AND payroll_type = 'D13' AND detail_code = "), 1)), "");
					foreach (DataRow dataRow2 in array23)
					{
						num41 = num38;
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Operators.SubtractObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[0], null, null, null), dataRow2["amount"]) }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num41] + Conversions.ToString(num) }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
					}
					num2++;
					num++;
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			sqlConnection2.Close();
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "D" + Conversions.ToString(num) + ":" + array[num40] + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlDouble }, null, null, OptimisticSet: false, RValueBase: true);
			num++;
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A" + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { "TOTAL" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":" + array[num40] + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 11 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":" + array[num40] + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			int num42 = num40;
			for (int l = 4; l <= num42; l++)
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
		double[] array6 = new double[4] { 0.0, 4.0, 35.0, 15.0 };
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
		sqlCommand.CommandText = "SELECT claim_date, from_date, to_date FROM Off_Payslip WHERE payslip_no = " + lblFormNumber.Text.Trim();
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
		NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C1:AR1" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C1" }, null, null, null), null, "Value", new object[1] { "CLAIM DATE : " + Strings.Format(dateTime, "MM/dd/yyyy") }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C1" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "C2:AR2" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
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
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "4" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 34 }, null, null, OptimisticSet: false, RValueBase: true);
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
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "5" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 34 }, null, null, OptimisticSet: false, RValueBase: true);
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
			sqlCommand.CommandText = "SELECT code, last_name, first_name, middle_name, suffix, alias, department, atm_no FROM (SELECT Employee.code, Employee.last_name, Employee.first_name, Employee.middle_name, Employee.suffix, Employee.alias, (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE employee_code = Employee.code AND [date]  <='" + Conversions.ToString(datSetEnd) + "' ORDER BY [date] DESC) AS department, atm_no FROM Off_Payslip_Detail INNER JOIN Employee ON Off_Payslip_Detail.employee_code = Employee.code WHERE payslip_no = " + lblFormNumber.Text.Trim() + ") AS Employee ORDER BY department ASC, last_name ASC, first_name ASC, middle_name ASC, suffix ASC";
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
								decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num19, num21), num22), num23), num24), num25), num27), num28);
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
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[32] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num27 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[33] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num28 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[34] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(Z" + Conversions.ToString(num) + ":AG" + Conversions.ToString(num) + ",X" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[35] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[36] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num29 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[37] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num30 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[38] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num31 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[39] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num32 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[40] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num33 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[41] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num34 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[42] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":V" + Conversions.ToString(num) + ",X" + Conversions.ToString(num) + ",Z" + Conversions.ToString(num) + ":AG" + Conversions.ToString(num) + ")-SUM(AI" + Conversions.ToString(num) + ":AO" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[43] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num35 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[44] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[45] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { decimal.Add(decimal.Subtract(decimal.Subtract(decimal.Add(num36, num39), num40), num37), num38) }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[46] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":V" + Conversions.ToString(num) + ",X" + Conversions.ToString(num) + ",Z" + Conversions.ToString(num) + ":AG" + Conversions.ToString(num) + ")-SUM(AI" + Conversions.ToString(num) + ":AO" + Conversions.ToString(num) + ") -AQ" + Conversions.ToString(num) + "+AR" + Conversions.ToString(num) + "+AS" + Conversions.ToString(num) }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
								int num41 = 1;
								do
								{
									NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num41] + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
									num41++;
								}
								while (num41 <= 46);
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
								num28 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num28, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else
							{
								num27 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num27, dataRow["amount"]), dataRow["mwe_amount"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "DEC", TextCompare: false))
						{
							if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 1, TextCompare: false))
							{
								num29 = Conversions.ToDecimal(Operators.AddObject(num29, dataRow["amount"]));
							}
							else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 2, TextCompare: false))
							{
								num30 = Conversions.ToDecimal(Operators.AddObject(num30, dataRow["amount"]));
							}
							else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 3, TextCompare: false))
							{
								num31 = Conversions.ToDecimal(Operators.AddObject(num31, dataRow["amount"]));
							}
							else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 4, TextCompare: false))
							{
								num32 = Conversions.ToDecimal(Operators.AddObject(num32, dataRow["amount"]));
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
							num33 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num33, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "LS", TextCompare: false))
						{
							num34 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num34, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "LC", TextCompare: false))
						{
							num35 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num35, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "A", TextCompare: false))
						{
							num36 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num36, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "AWT", TextCompare: false))
						{
							num37 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num37, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "DWT", TextCompare: false))
						{
							num38 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num38, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "A13", TextCompare: false))
						{
							num39 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num39, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "D13", TextCompare: false))
						{
							num40 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num40, dataRow["amount"]), dataRow["mwe_amount"]));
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
					decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num19, num21), num22), num23), num24), num25), num27), num28);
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
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[32] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num27 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[33] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num28 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[34] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(Z" + Conversions.ToString(num) + ":AG" + Conversions.ToString(num) + ",X" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[35] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[36] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num29 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[37] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num30 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[38] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num31 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[39] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num32 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[40] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num33 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[41] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num34 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[42] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":V" + Conversions.ToString(num) + ",X" + Conversions.ToString(num) + ",Z" + Conversions.ToString(num) + ":AG" + Conversions.ToString(num) + ")-SUM(AI" + Conversions.ToString(num) + ":AO" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[43] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num35 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[44] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[45] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { decimal.Add(decimal.Subtract(decimal.Subtract(decimal.Add(num36, num39), num40), num37), num38) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[46] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":V" + Conversions.ToString(num) + ",X" + Conversions.ToString(num) + ",Z" + Conversions.ToString(num) + ":AG" + Conversions.ToString(num) + ")-SUM(AI" + Conversions.ToString(num) + ":AO" + Conversions.ToString(num) + ") -AQ" + Conversions.ToString(num) + "+AR" + Conversions.ToString(num) + "+AS" + Conversions.ToString(num) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					int num42 = 1;
					do
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num42] + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
						num42++;
					}
					while (num42 <= 46);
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
			int num43 = 9;
			do
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num43] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(" + array[num43] + "6:" + array[num43] + Conversions.ToString(num - 1) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
				num43++;
			}
			while (num43 <= 46);
			if (Operators.CompareString(strTripFeatureON, "N", TextCompare: false) == 0)
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Columns", new object[1] { "K:P" }, null, null, null), null, "EntireColumn", new object[0], null, null, null), null, "Hidden", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			}
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Columns", new object[1] { "AI:AN" }, null, null, null), null, "EntireColumn", new object[0], null, null, null), null, "Hidden", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Columns", new object[1] { "AD" }, null, null, null), null, "EntireColumn", new object[0], null, null, null), null, "Hidden", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Columns", new object[1] { "AF:AG" }, null, null, null), null, "EntireColumn", new object[0], null, null, null), null, "Hidden", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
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
			int num44 = 0;
			int num45 = 0;
			int num46 = 0;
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
			sqlCommand.Connection = sqlConnection;
			sqlConnection.Open();
			sqlCommand.CommandText = "SELECT claim_date, from_date, to_date FROM Off_Payslip WHERE payslip_no = " + lblFormNumber.Text.Trim();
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
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num] + "5" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 34 }, null, null, OptimisticSet: false, RValueBase: true);
				num++;
			}
			while (num <= 3);
			sqlCommand.CommandText = "SELECT code, RTRIM(name) AS name FROM Adjustment WHERE type = 'O' OR type = 'C'";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				do
				{
					num45++;
					num46 = num45 + 3;
					object instance8 = objectValue4;
					object[] array18 = new object[1] { num46 };
					array8 = array18;
					bool[] array19 = new bool[1] { true };
					array10 = array19;
					object instance9 = NewLateBinding.LateGet(instance8, null, "Columns", array18, null, null, array19);
					if (array10[0])
					{
						num46 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array8[0]), typeof(int));
					}
					NewLateBinding.LateSetComplex(instance9, null, "ColumnWidth", new object[1] { 14 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num46] + "4" }, null, null, null), null, "Value", new object[1] { NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(0) }, null, null, null) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num46] + "4" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num46] + "4" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num46] + "4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num46] + "4" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 34 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num46] + "5" }, null, null, null), null, "Value", new object[1] { NewLateBinding.LateGet(null, typeof(Strings), "UCase", new object[1] { sqlDataReader.GetValue(1) }, null, null, null) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num46] + "5" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num46] + "5" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num46] + "5" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num46] + "5" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 34 }, null, null, OptimisticSet: false, RValueBase: true);
				}
				while (sqlDataReader.Read());
				num45++;
				num46 = num45 + 3;
				object instance10 = objectValue4;
				object[] array20 = new object[1] { num46 };
				array8 = array20;
				bool[] array21 = new bool[1] { true };
				array10 = array21;
				object instance11 = NewLateBinding.LateGet(instance10, null, "Columns", array20, null, null, array21);
				if (array10[0])
				{
					num46 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array8[0]), typeof(int));
				}
				NewLateBinding.LateSetComplex(instance11, null, "ColumnWidth", new object[1] { 14 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num46] + "4" }, null, null, null), null, "Value", new object[1] { 9 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num46] + "4" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num46] + "4" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num46] + "4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num46] + "4" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 34 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num46] + "5" }, null, null, null), null, "Value", new object[1] { "ADVANCE 13TH MONTH PAY" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num46] + "5" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num46] + "5" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num46] + "5" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num46] + "5" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 34 }, null, null, OptimisticSet: false, RValueBase: true);
				num44 = num46;
			}
			else
			{
				num45 = 0;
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
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A3:" + array[num46] + "3" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A4:" + array[num46] + "4" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A5:" + array[num46] + "5" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A4:" + array[num46] + "4" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A4:" + array[num46] + "4" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A4:" + array[num46] + "4" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A5:" + array[num46] + "5" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Tahoma" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A5:" + array[num46] + "5" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A5:" + array[num46] + "5" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			SqlConnection sqlConnection2 = new SqlConnection(modVariable.strConnection);
			SqlCommand sqlCommand2 = new SqlCommand();
			int num47 = 0;
			bool flag2 = false;
			sqlCommand.Connection = sqlConnection;
			sqlConnection.Open();
			sqlCommand2.Connection = sqlConnection2;
			sqlConnection2.Open();
			DataTable dataTable2 = myPayslipDSGrid.Tables["RPPayslip"];
			sqlCommand.CommandText = "SELECT code, last_name, first_name, middle_name, suffix, alias, department, atm_no FROM (SELECT Employee.code, Employee.last_name, Employee.first_name, Employee.middle_name, Employee.suffix, Employee.alias, (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE employee_code = Employee.code AND [date]  <='" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' ORDER BY [date] DESC) AS department, atm_no FROM Off_Payslip_Detail INNER JOIN Employee ON Off_Payslip_Detail.employee_code = Employee.code WHERE payslip_no = " + lblFormNumber.Text.Trim() + ") AS Employee ORDER BY department ASC, last_name ASC, first_name ASC, middle_name ASC, suffix ASC";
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
					sqlCommand2.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT Off_Payroll_Adjustment.adjustment_code, SUM(AMOUNT) AS amount FROM Off_Payroll INNER JOIN Off_Payroll_Adjustment INNER JOIN Adjustment ON Off_Payroll_Adjustment.adjustment_code = Adjustment.code ON Off_Payroll.ref_code = Off_Payroll_Adjustment.ref_code WHERE employee_code = ", sqlDataReader.GetValue(0)), " AND (Adjustment.type = 'O' OR Adjustment.type = 'C') AND Off_Payroll_Adjustment.date_day BETWEEN '"), Strings.Format(datSetBegin, "MM/dd/yyyy")), "' AND '"), Strings.Format(datSetEnd, "MM/dd/yyyy")), "' GROUP BY Off_Payroll_Adjustment.adjustment_code "));
					SqlDataReader sqlDataReader2 = sqlCommand2.ExecuteReader();
					if (sqlDataReader2.Read())
					{
						do
						{
							num47 = 4;
							flag2 = false;
							do
							{
								if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + Conversions.ToString(4) }, null, null, null), null, "Value", new object[0], null, null, null), sqlDataReader2.GetValue(0), TextCompare: false))
								{
									NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader2.GetValue(1) }, null, null, OptimisticSet: false, RValueBase: true);
									NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + Conversions.ToString(num) }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
									flag2 = true;
								}
								num47++;
							}
							while (!flag2);
						}
						while (sqlDataReader2.Read());
					}
					sqlDataReader2.Close();
					DataRow[] array22 = dataTable2.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("employee_code = ", sqlDataReader.GetValue(0)), " AND payroll_type = 'A13' AND detail_code = "), 5)), "");
					foreach (DataRow dataRow2 in array22)
					{
						num47 = num44;
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { dataRow2["amount"] }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + Conversions.ToString(num) }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
					}
					DataRow[] array23 = dataTable2.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("employee_code = ", sqlDataReader.GetValue(0)), " AND payroll_type = 'D13' AND detail_code = "), 1)), "");
					foreach (DataRow dataRow2 in array23)
					{
						num47 = num44;
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Operators.SubtractObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[0], null, null, null), dataRow2["amount"]) }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { array[num47] + Conversions.ToString(num) }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
					}
					num2++;
					num++;
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			sqlConnection2.Close();
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "D" + Conversions.ToString(num) + ":" + array[num46] + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlDouble }, null, null, OptimisticSet: false, RValueBase: true);
			num++;
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A" + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { "TOTAL" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":" + array[num46] + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 11 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue4, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":" + array[num46] + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			int num48 = num46;
			for (int l = 4; l <= num48; l++)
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

	private void ExcelConvertPayrollATMBPI()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		int num = 0;
		string[] array = new string[39]
		{
			"", "A", "B", "C", "D", "E", "F", "G", "H", "I",
			"J", "K", "L", "M", "N", "O", "P", "Q", "R", "S",
			"T", "U", "V", "W", "X", "Y", "Z", "AA", "AB", "AC",
			"AD", "AE", "AF", "AG", "AH", "AI", "AJ", "AK", "AL"
		};
		_ = new string[39]
		{
			"", "NO.", "NAME OF EMPLOYEE", "DEPARTMENT", "ATM NO.", "ALIAS", "HR. OF WORK", "RATE", "", "TOTAL REGULAR WAGE",
			"ADJ. BASIC", "OVERTIME", "", "", "", "", "ADJ. OT", "TOTAL BASIC & OT AMOUNT", "COLA", "HR. OF LEAVE",
			"LEAVE", "DE MINIMIS BENEFIT", "OTHER BENEFIT", "OTHER FORM OF COMPENSATION", "SIL", "13TH MONTH PAY", "SEPARATION PAY", "RETIREMENT PAY", "BENEFIT AMOUNT", "DEDUCTION",
			"", "", "", "", "", "TOTAL AMOUNT", "DEDUCTION", "ADJUSTMENT", "NET AMOUNT"
		};
		_ = new string[39]
		{
			"", "", "", "", "", "", "", "", "", "",
			"", "OT", "RD", "SPH", "LH", "ND", "", "", "", "",
			"", "", "", "", "", "", "", "", "", "PAGIBIG",
			"PHILHEALTH", "SSS", "TAX WITHHELD", "PAG-IBIG LOAN", "SSS LOAN", "", "COMPANY LOAN", "", ""
		};
		_ = new double[39]
		{
			0.0, 4.0, 35.0, 15.0, 12.0, 10.0, 8.0, 10.0, 2.5, 10.0,
			9.0, 9.0, 9.0, 9.0, 9.0, 9.0, 10.0, 10.0, 7.0, 8.0,
			10.0, 10.0, 10.0, 15.0, 10.0, 12.0, 12.0, 12.0, 12.0, 9.0,
			10.0, 9.0, 9.0, 9.0, 9.0, 12.0, 10.0, 12.0, 15.0
		};
		_ = new string[37]
		{
			"", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT", "RIGHT", "RIGHT", "MIDDLE", "LEFT",
			"MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT",
			"MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "LEFT", "LEFT", "LEFT", "LEFT",
			"MIDDLE", "MIDDLE", "RIGHT", "RIGHT", "RIGHT", "MIDDLE", "MIDDLE"
		};
		_ = new string[4] { "", "NO.", "NAME OF EMPLOYEE", "DEPARTMENT" };
		_ = new double[4] { 0.0, 4.0, 35.0, 15.0 };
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
		string text3 = "N";
		object objectValue = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Excel.Application"));
		object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Workbooks", new object[0], null, null, null), null, "Add", new object[0], null, null, null));
		object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "Worksheets", new object[1] { 1 }, null, null, null));
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "F:G" }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "I:AL" }, null, null, null), null, "NumberFormat", new object[1] { "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)" }, null, null, OptimisticSet: false, RValueBase: true);
		num = 6;
		DataTable dataTable = myPayslipDSGrid.Tables["RPPayslip"];
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT code, last_name, first_name, middle_name, suffix, alias, department, atm_no FROM (SELECT Employee.code, Employee.last_name, Employee.first_name, Employee.middle_name, Employee.suffix, Employee.alias, (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE employee_code = Employee.code AND [date]  <='" + Conversions.ToString(datSetEnd) + "' ORDER BY [date] DESC) AS department, atm_no FROM Off_Payslip_Detail INNER JOIN Employee ON Off_Payslip_Detail.employee_code = Employee.code WHERE payslip_no = " + lblFormNumber.Text.Trim() + ") AS Employee ORDER BY department ASC, last_name ASC, first_name ASC, middle_name ASC, suffix ASC";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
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
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[28] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[29] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num29 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[30] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num30 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[31] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num31 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[32] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num32 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[33] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num33 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[34] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num34 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[35] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ")-SUM(AC" + Conversions.ToString(num) + ":AH" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[36] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num35 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[37] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { decimal.Add(decimal.Subtract(decimal.Subtract(decimal.Add(num36, num39), num40), num37), num38) }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[38] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ")-SUM(AC" + Conversions.ToString(num) + ":AH" + Conversions.ToString(num) + ") -AJ" + Conversions.ToString(num) + "+AK" + Conversions.ToString(num) }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
								int num41 = 1;
								do
								{
									NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num41] + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
									num41++;
								}
								while (num41 <= 38);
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
								num28 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num28, dataRow["amount"]), dataRow["mwe_amount"]));
							}
							else
							{
								num27 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num27, dataRow["amount"]), dataRow["mwe_amount"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "DEC", TextCompare: false))
						{
							if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 1, TextCompare: false))
							{
								num29 = Conversions.ToDecimal(Operators.AddObject(num29, dataRow["amount"]));
							}
							else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 2, TextCompare: false))
							{
								num30 = Conversions.ToDecimal(Operators.AddObject(num30, dataRow["amount"]));
							}
							else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 3, TextCompare: false))
							{
								num31 = Conversions.ToDecimal(Operators.AddObject(num31, dataRow["amount"]));
							}
							else if (Operators.ConditionalCompareObjectEqual(dataRow["detail_code"], 4, TextCompare: false))
							{
								num32 = Conversions.ToDecimal(Operators.AddObject(num32, dataRow["amount"]));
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
							num33 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num33, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "LS", TextCompare: false))
						{
							num34 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num34, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "LC", TextCompare: false))
						{
							num35 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num35, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "A", TextCompare: false))
						{
							num36 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num36, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "AWT", TextCompare: false))
						{
							num37 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num37, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "DWT", TextCompare: false))
						{
							num38 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num38, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "A13", TextCompare: false))
						{
							num39 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num39, dataRow["amount"]), dataRow["mwe_amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "D13", TextCompare: false))
						{
							num40 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(num40, dataRow["amount"]), dataRow["mwe_amount"]));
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
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[28] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[29] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num29 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[30] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num30 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[31] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num31 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[32] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num32 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[33] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num33 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[34] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num34 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[35] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ")-SUM(AC" + Conversions.ToString(num) + ":AH" + Conversions.ToString(num) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[36] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num35 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[37] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { decimal.Add(decimal.Subtract(decimal.Subtract(decimal.Add(num36, num39), num40), num37), num38) }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[38] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(I" + Conversions.ToString(num) + ":P" + Conversions.ToString(num) + ",R" + Conversions.ToString(num) + ",T" + Conversions.ToString(num) + ":AA" + Conversions.ToString(num) + ")-SUM(AC" + Conversions.ToString(num) + ":AH" + Conversions.ToString(num) + ") -AJ" + Conversions.ToString(num) + "+AK" + Conversions.ToString(num) }, null, null, OptimisticSet: false, RValueBase: true);
					num++;
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			num++;
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { "TOTAL" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":H" + Conversions.ToString(num) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":AL" + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 11 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":AL" + Conversions.ToString(num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			int num42 = 9;
			do
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num42] + Conversions.ToString(num) }, null, null, null), null, "Formula", new object[1] { "=Sum(" + array[num42] + "6:" + array[num42] + Conversions.ToString(num - 1) + ")" }, null, null, OptimisticSet: false, RValueBase: true);
				num42++;
			}
			while (num42 <= 38);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Columns", new object[1] { "AC:AH" }, null, null, null), null, "EntireColumn", new object[0], null, null, null), null, "Hidden", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Columns", new object[1] { "X" }, null, null, null), null, "EntireColumn", new object[0], null, null, null), null, "Hidden", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Columns", new object[1] { "Z:AA" }, null, null, null), null, "EntireColumn", new object[0], null, null, null), null, "Hidden", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Columns", new object[1] { "AJ" }, null, null, null), null, "EntireColumn", new object[0], null, null, null), null, "Hidden", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			object[] array4;
			ccTextBox ccTextBox2;
			bool[] array6;
			if (optExcludeAdjustment.Checked)
			{
				object instance = objectValue2;
				object[] array3 = new object[1] { (ccTextBox2 = txtFilePath).Text };
				array4 = array3;
				bool[] array5 = new bool[1] { true };
				array6 = array5;
				NewLateBinding.LateCall(instance, null, "SaveAs", array3, null, null, array5, IgnoreReturn: true);
				if (array6[0])
				{
					ccTextBox2.Text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[0]), typeof(string));
				}
				objectValue3 = null;
				objectValue2 = null;
				NewLateBinding.LateCall(objectValue, null, "Quit", new object[0], null, null, null, IgnoreReturn: true);
				objectValue = null;
				GC.Collect();
				return;
			}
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
			sqlCommand.Connection = sqlConnection;
			SqlConnection sqlConnection2 = new SqlConnection(modVariable.strConnection);
			SqlCommand sqlCommand2 = new SqlCommand();
			sqlCommand.Connection = sqlConnection;
			sqlConnection.Open();
			sqlCommand2.Connection = sqlConnection2;
			sqlConnection2.Open();
			sqlCommand.CommandText = "SELECT code, last_name, first_name, middle_name, suffix, alias, department, atm_no FROM (SELECT Employee.code, Employee.last_name, Employee.first_name, Employee.middle_name, Employee.suffix, Employee.alias, (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE employee_code = Employee.code AND [date]  <='" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' ORDER BY [date] DESC) AS department, atm_no FROM Off_Payslip_Detail INNER JOIN Employee ON Off_Payslip_Detail.employee_code = Employee.code WHERE payslip_no = " + lblFormNumber.Text.Trim() + ") AS Employee ORDER BY department ASC, last_name ASC, first_name ASC, middle_name ASC, suffix ASC";
			sqlDataReader = sqlCommand.ExecuteReader();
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
					num43 = Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[38] + Conversions.ToString(num2) }, null, null, null), null, "Value", new object[0], null, null, null));
					object left5;
					do
					{
						Type typeFromHandle = typeof(Strings);
						object instance2;
						object[] array7 = new object[1] { NewLateBinding.LateGet(instance2 = NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num2 + 1) }, null, null, null), null, "Value", new object[0], null, null, null) };
						array4 = array7;
						bool[] array8 = new bool[1] { true };
						array6 = array8;
						left5 = NewLateBinding.LateGet(null, typeFromHandle, "UCase", array7, null, null, array8);
						if (array6[0])
						{
							NewLateBinding.LateSetComplex(instance2, null, "Value", new object[1] { array4[0] }, null, null, OptimisticSet: true, RValueBase: true);
						}
						if (Operators.ConditionalCompareObjectEqual(left5, Strings.UCase(text4), TextCompare: false))
						{
							num43 = Conversions.ToDecimal(Operators.AddObject(num43, NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[38] + Conversions.ToString(num2 + 1) }, null, null, null), null, "Value", new object[0], null, null, null)));
							num2++;
						}
						left5 = NewLateBinding.LateGet(null, typeof(Strings), "UCase", array4 = new object[1] { NewLateBinding.LateGet(instance2 = NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num2 + 1) }, null, null, null), null, "Value", new object[0], null, null, null) }, null, null, array6 = new bool[1] { true });
						if (array6[0])
						{
							NewLateBinding.LateSetComplex(instance2, null, "Value", new object[1] { array4[0] }, null, null, OptimisticSet: true, RValueBase: true);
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
			sqlConnection2.Close();
			NewLateBinding.LateSet(objectValue4, null, "Name", new object[1] { "Sheet 1" }, null, null);
			NewLateBinding.LateSet(objectValue, null, "DisplayAlerts", new object[1] { false }, null, null);
			NewLateBinding.LateCall(objectValue3, null, "Delete", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateSet(objectValue, null, "DisplayAlerts", new object[1] { true }, null, null);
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

	private void MonthFill(double dblCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[11];
		myMonthDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS ref_code, 0 AS period_month, '' AS payroll_type, 0.0 AS salary_rate, '' AS salary_rate_type, 0 AS day_type_code, 0.0 AS hour_absent, 0.0 AS hour_attendance, 0.0 AS hour_tardiness, 0.0 AS hour_undertime, 0 AS detail_code, CONVERT(date, '01/01/0001') AS [date], '' AS detail_name, '' AS remark, 0.0 AS amount, 0.0 AS mwe_amount, 0.0 AS cola, 0.0 AS mwe_cola, 0 AS trip_code, '' AS trip_name, 0 AS trip_type_code, '' AS trip_type_name FROM Off_Payroll WHERE ref_code = 0", selectConnection);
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
		myMonthDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS ref_code, 0 AS period_month, '' AS payroll_type, 0.0 AS salary_rate, '' AS salary_rate_type, 0 AS day_type_code, 0.0 AS hour_absent, 0.0 AS hour_attendance, 0.0 AS hour_tardiness, 0.0 AS hour_undertime, 0 AS detail_code, CONVERT(date, '01/01/0001') AS [date], '' AS detail_name, '' AS remark, 0.0 AS amount, 0.0 AS mwe_amount, 0.0 AS cola, 0.0 AS mwe_cola, 0 AS trip_code, '' AS trip_name, 0 AS trip_type_code, '' AS trip_type_name FROM Off_Payroll WHERE ref_code = 0", selectConnection);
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
		myMonthDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS ref_code, 0 AS benefit_code, CONVERT(date, '01/01/0001') AS [date], '' AS benefit_name, '' AS pay_period, 0.0 AS max_amount, 0.0 AS amount, 0.0 AS mwe_amount FROM Off_Payroll WHERE ref_code = 0", selectConnection);
		myMonthDAGrid.Fill(myMonthDSGrid, "RPPayrollDeMinimis");
		array5[0] = myMonthDSGrid.Tables[4].Columns["employee_code"];
		array5[1] = myMonthDSGrid.Tables[4].Columns["ref_code"];
		array5[2] = myMonthDSGrid.Tables[4].Columns["benefit_code"];
		array5[3] = myMonthDSGrid.Tables[4].Columns["date"];
		myMonthDSGrid.Tables[4].PrimaryKey = array5;
		myMonthDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS ref_code, 0 AS period_month, '' AS payroll_type, 0.0 AS salary_rate, '' AS salary_rate_type, 0 AS day_type_code, 0.0 AS hour_absent, 0.0 AS hour_attendance, 0.0 AS hour_tardiness, 0.0 AS hour_undertime, 0 AS detail_code, CONVERT(date, '01/01/0001') AS [date], '' AS detail_name, '' AS remark, 0.0 AS amount, 0.0 AS mwe_amount, 0.0 AS cola, 0.0 AS mwe_cola, 0 AS trip_code, '' AS trip_name, 0 AS trip_type_code, '' AS trip_type_name FROM Off_Payroll WHERE ref_code = 0", selectConnection);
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
		DataColumn[] array6 = new DataColumn[8];
		myMonthDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS ref_code, 0 AS period_month, CONVERT(date, '01/01/0001') AS date_day, 0 AS trip_code, '' AS trip_name, 0 AS destination_code, 0 AS trip_type_code, '' AS trip_type_name, '' AS basic_mode, 0.0 AS salary, 0.0 AS eemr, 0.0 AS cola, '' AS mwe, 0.0 AS no_work, 0.0 AS present FROM Off_Payroll WHERE ref_code = 0", selectConnection);
		myMonthDAGrid.Fill(myMonthDSGrid, "RPPayrollTrip");
		array6[0] = myMonthDSGrid.Tables[6].Columns["employee_code"];
		array6[1] = myMonthDSGrid.Tables[6].Columns["ref_code"];
		array6[2] = myMonthDSGrid.Tables[6].Columns["period_month"];
		array6[3] = myMonthDSGrid.Tables[6].Columns["date_day"];
		array6[4] = myMonthDSGrid.Tables[6].Columns["trip_code"];
		array6[5] = myMonthDSGrid.Tables[6].Columns["destination_code"];
		array6[6] = myMonthDSGrid.Tables[6].Columns["trip_type_code"];
		array6[7] = myMonthDSGrid.Tables[6].Columns["basic_mode"];
		myMonthDSGrid.Tables[6].PrimaryKey = array6;
	}

	private void MonthGridDelete()
	{
		myMonthDSGrid.Clear();
	}

	private void PayslipFill(double dblCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[12];
		myPayslipDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS ref_code, 0 AS period_month, '' AS payroll_type, 0.0 AS salary_rate, '' AS salary_rate_type, 0 AS day_type_code, 0.0 AS hour_absent, 0.0 AS hour_attendance, 0.0 AS hour_tardiness, 0.0 AS hour_undertime, 0 AS detail_code, CONVERT(date, '01/01/0001') AS [date], '' AS detail_name, '' AS remark, 0.0 AS amount, 0.0 AS mwe_amount, 0.0 AS cola, 0.0 AS mwe_cola, 0 AS trip_code, '' AS trip_name, 0 AS trip_type_code, '' AS trip_type_name FROM Off_Payroll WHERE ref_code = 0", selectConnection);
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
		DataColumn[] array2 = new DataColumn[11];
		myPayslipDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS ref_code, 0 AS period_month, '' AS payroll_type, 0.0 AS salary_rate, '' AS salary_rate_type, 0 AS day_type_code, 0.0 AS hour_absent, 0.0 AS hour_attendance, 0.0 AS hour_tardiness, 0.0 AS hour_undertime, 0 AS detail_code, CONVERT(date, '01/01/0001') AS [date], '' AS detail_name, '' AS remark, 0.0 AS amount, 0.0 AS mwe_amount, 0.0 AS cola, 0.0 AS mwe_cola, 0 AS trip_code, '' AS trip_name, 0 AS trip_type_code, '' AS trip_type_name FROM Off_Payroll WHERE ref_code = 0", selectConnection);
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
		array2[9] = myPayslipDSGrid.Tables[1].Columns["trip_code"];
		array2[10] = myPayslipDSGrid.Tables[1].Columns["trip_type_code"];
		myPayslipDSGrid.Tables[1].PrimaryKey = array2;
		DataColumn[] array3 = new DataColumn[1];
		myPayslipDAGrid = new SqlDataAdapter("SELECT code, last_name, first_name, middle_name, suffix, pagibig, philhealth, sss, tin,  atm_no, (SELECT TOP 1 Tax_Status.name FROM Employee_Tax_Status INNER JOIN Tax_Status ON Employee_Tax_Status.tax_status_code = Tax_Status.code WHERE employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datSetEnd) + "' ORDER BY [date] DESC) AS status, alias, (SELECT TOP 1 Employee_Salary_Rate.company_position FROM Employee_Salary_Rate WHERE employee_code = Employee.code AND [date]  <='" + Conversions.ToString(datSetEnd) + "' ORDER BY [date] DESC) AS position, (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE employee_code = Employee.code AND [date]  <='" + Conversions.ToString(datSetEnd) + "' ORDER BY [date] DESC) AS department, '' AS remark FROM Employee", selectConnection);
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
		myPayslipDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS ref_code, 0 AS period_month, CONVERT(date, '01/01/0001') AS date_day, 0 AS trip_code, '' AS trip_name, 0 AS destination_code, 0 AS trip_type_code, '' AS trip_type_name, '' AS basic_mode, 0.0 AS salary, 0.0 AS eemr, 0.0 AS cola, '' AS mwe, 0.0 AS no_work, 0.0 AS present FROM Off_Payroll WHERE ref_code = 0", selectConnection);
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
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		checked
		{
			int num = grdDetail.RowCount - 1;
			for (int i = 0; i <= num; i++)
			{
				if (btnUpdate.Visible)
				{
					sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject("SELECT Off_Payslip.payslip_no FROM Off_Payslip INNER JOIN Off_Payslip_Detail ON Off_Payslip.payslip_no = Off_Payslip_Detail.payslip_no WHERE Off_Payslip.payslip_no <> " + lblFormNumber.Text.Trim() + " AND '" + Strings.Format(datSetBegin, "MM/dd/yyyy") + "' <= to_date And '" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' >= from_date AND salary_type = '" + strSalaryType + "' AND employee_code = ", grdDetail[1, i].Value));
				}
				else
				{
					sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject("SELECT Off_Payslip.payslip_no FROM Off_Payslip INNER JOIN Off_Payslip_Detail ON Off_Payslip.payslip_no = Off_Payslip_Detail.payslip_no WHERE '" + Strings.Format(datSetBegin, "MM/dd/yyyy") + "' <= to_date And '" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' >= from_date AND salary_type = '" + strSalaryType + "' AND employee_code = ", grdDetail[1, i].Value));
				}
				SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					modMessages.PayslipError(Conversions.ToString(grdDetail[2, i].Value), Conversions.ToString(sqlDataReader.GetValue(0)));
					blnPass = false;
					cmbEmployee.Focus();
				}
				sqlDataReader.Close();
			}
			sqlConnection.Close();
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
		myDAGrid = new SqlDataAdapter("SELECT payslip_no, employee_code, RTRIM(RTRIM(Employee.last_name) + ', ' + RTRIM(Employee.first_name) + ' ' + RTRIM(Employee.middle_name) + ' ' + RTRIM(Employee.suffix)) AS employee_name, RTRIM(remark) AS remark, reference_date, RTRIM(reference_no) AS reference_no, RTRIM(bank) AS bank FROM Off_Payslip_Detail INNER JOIN Employee ON Off_Payslip_Detail.employee_code = Employee.code WHERE payslip_no = " + Conversions.ToString(dblCodeNumber), selectConnection);
		myDAGrid.Fill(myDSGrid, "Off_Payslip_Detail");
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
			int num = myDSGrid.Tables["Off_Payslip_Detail"].Rows.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				myDSGrid.Tables["Off_Payslip_Detail"].Rows[i][0] = dblCode;
			}
		}
	}

	private void FillDatabaseRecord(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		string[] array = new string[3] { "INSERT INTO Off_Payslip_Detail (payslip_no, employee_code, remark, reference_date, reference_no, bank) VALUES (@payslip_no, @employee_code, @remark, @reference_date, @reference_no, @bank)", "UPDATE Off_Payslip_Detail SET employee_code = @employee_code, remark = @remark, reference_date = @reference_date, reference_no = @reference_no, bank = @bank WHERE payslip_no = @payslip_no AND employee_code = @employee_code", "DELETE Off_Payslip_Detail WHERE payslip_no = @payslip_no AND employee_code = @employee_code" };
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
			myDAGrid.Update(myDSGrid.GetChanges(), "Off_Payslip_Detail");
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
		myPayslipAdvanceDAGrid = new SqlDataAdapter("SELECT payslip_no, period_year, period_month, advance_date, employee_code,  adjustment_code, amount FROM Off_PaySlip_Advance WHERE payslip_no = " + Conversions.ToString(dblCodeNumber), selectConnection);
		myPayslipAdvanceDAGrid.Fill(myPayslipAdvanceDSGrid, "Off_PaySlip_Advance");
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
			int num = myPayslipAdvanceDSGrid.Tables["Off_PaySlip_Advance"].Rows.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				myPayslipAdvanceDSGrid.Tables["Off_PaySlip_Advance"].Rows[i][0] = dblCode;
			}
		}
	}

	private void PayslipAdvanceFillDatabaseRecord(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		string[] array = new string[3] { "INSERT INTO Off_PaySlip_Advance (payslip_no, period_year, period_month, advance_date, employee_code, adjustment_code, amount) VALUES (@payslip_no, @period_year, @period_month, @advance_date, @employee_code, @adjustment_code, @amount)", "UPDATE Off_PaySlip_Advance SET period_year = @period_year, period_month = @period_month, amount = @amount WHERE payslip_no = @payslip_no AND advance_date = @advance_date AND employee_code = @employee_code AND adjustment_code = @adjustment_code", "DELETE Off_PaySlip_Advance WHERE payslip_no = @payslip_no AND advance_date = @advance_date AND employee_code = @employee_code AND adjustment_code = @adjustment_code" };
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
			myPayslipAdvanceDAGrid.Update(myPayslipAdvanceDSGrid.GetChanges(), "Off_PaySlip_Advance");
		}
	}

	public override void RecordIn()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[2];
		bool flag = false;
		bool flag2 = true;
		DataTable dataTable = myDSGrid.Tables["Off_Payslip_Detail"];
		txtEmployeeRemark.Text = Strings.Replace(txtEmployeeRemark.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT * FROM Off_Payroll WHERE employee_code = ", cmbEmployee.SelectedValue), " AND '"), Strings.Format(datSetBegin, "MM/dd/yyyy")), "' <= end_date AND '"), Strings.Format(datSetEnd, "MM/dd/yyyy")), "' >= from_date"));
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (!sqlDataReader.Read())
		{
			modMessages.PayrollExistError(Strings.Format(datSetBegin, "MM/dd/yyyy") + " - " + Strings.Format(datSetEnd, "MM/dd/yyyy"));
			cmbEmployee.Focus();
			flag2 = false;
		}
		else
		{
			do
			{
				if (Operators.ConditionalCompareObjectLessEqual(datSetEnd, sqlDataReader.GetValue(3), TextCompare: false))
				{
					flag = true;
				}
			}
			while (sqlDataReader.Read());
			if (!flag)
			{
				modMessages.PayrollExistSomeError(Strings.Format(datSetBegin, "MM/dd/yyyy") + " - " + Strings.Format(datSetEnd, "MM/dd/yyyy"));
				cmbEmployee.Focus();
				flag2 = false;
			}
		}
		sqlDataReader.Close();
		if (flag2)
		{
			sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject("SELECT * FROM Employee_Status WHERE employee_code = ", cmbEmployee.SelectedValue));
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				modMessages.FreezeInfo();
				flag2 = false;
			}
			sqlDataReader.Close();
		}
		sqlConnection.Close();
		if (!flag2)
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
		DataTable dataTable = myDSGrid.Tables["Off_Payslip_Detail"];
		array[0] = RuntimeHelpers.GetObjectValue(grdDetail[0, grdDetail.CurrentCell.RowIndex].Value);
		array[1] = RuntimeHelpers.GetObjectValue(grdDetail[1, grdDetail.CurrentCell.RowIndex].Value);
		cmbEmployee.SelectedValue = RuntimeHelpers.GetObjectValue(grdDetail[1, grdDetail.CurrentCell.RowIndex].Value);
		txtEmployeeRemark.Text = Strings.Trim(Conversions.ToString(grdDetail[3, grdDetail.CurrentCell.RowIndex].Value));
		dataTable.Rows.Find(array)?.Delete();
		RefreshButton();
		cmbEmployee.Focus();
	}

	private void RecordOutAdvanceAll(int intHereFormNo)
	{
		_ = new object[4];
		DataRow[] array = myPayslipAdvanceDSGrid.Tables["Off_PaySlip_Advance"].Select("payslip_no = " + Conversions.ToString(intHereFormNo));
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
		bool flag2 = false;
		string text = "";
		bool flag3 = true;
		DataTable dataTable = myDSGrid.Tables["Off_Payslip_Detail"];
		if (!flag3)
		{
			return;
		}
		Enabled = false;
		if (!flag3)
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
				flag3 = true;
				sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT * FROM Off_Payroll WHERE employee_code = ", cmbEmployee.SelectedValue), " AND '"), Strings.Format(datSetBegin, "MM/dd/yyyy")), "' <= end_date AND '"), Strings.Format(datSetEnd, "MM/dd/yyyy")), "' >= from_date"));
				SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
				if (!sqlDataReader.Read())
				{
					if (Operators.CompareString(text, "", TextCompare: false) == 0)
					{
						text = "Unofficial Payroll Date: " + Strings.Format(datSetBegin, "MM/dd/yyyy") + " - " + Strings.Format(datSetEnd, "MM/dd/yyyy") + " has not been created for this employee.\n";
					}
					text = text + cmbEmployee.Text.Trim() + "\n";
					flag3 = false;
				}
				else
				{
					do
					{
						if (Operators.ConditionalCompareObjectLessEqual(datSetEnd, sqlDataReader.GetValue(3), TextCompare: false))
						{
							flag2 = true;
						}
					}
					while (sqlDataReader.Read());
					if (!flag2)
					{
						if (Operators.CompareString(text, "", TextCompare: false) == 0)
						{
							text = "Unofficial Payroll Date: " + Strings.Format(datSetBegin, "MM/dd/yyyy") + " - " + Strings.Format(datSetEnd, "MM/dd/yyyy") + " has not been created for this employee.\n";
						}
						text = text + cmbEmployee.Text.Trim() + "\n";
						flag3 = false;
					}
				}
				sqlDataReader.Close();
				sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject("SELECT * FROM Employee_Status WHERE employee_code = ", cmbEmployee.SelectedValue));
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					text = ((Operators.CompareString(text, "", TextCompare: false) != 0) ? (text + "Employee: " + cmbEmployee.Text.Trim() + " has been freezed.\n") : ("Employee: " + cmbEmployee.Text.Trim() + " has been freezed.\n"));
					flag3 = false;
				}
				sqlDataReader.Close();
				if (flag3)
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
		bool flag2 = false;
		string text = "";
		bool flag3 = true;
		DataTable dataTable = myDSGrid.Tables["Off_Payslip_Detail"];
		if (!flag3)
		{
			return;
		}
		Enabled = false;
		if (!flag3)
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
							flag3 = true;
							sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT * FROM Off_Payroll WHERE employee_code = ", cmbEmployee.SelectedValue), " AND '"), Strings.Format(datSetBegin, "MM/dd/yyyy")), "' <= end_date AND '"), Strings.Format(datSetEnd, "MM/dd/yyyy")), "' >= from_date"));
							SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
							if (!sqlDataReader.Read())
							{
								if (Operators.CompareString(text, "", TextCompare: false) == 0)
								{
									text = "Unofficial Payroll Date: " + Strings.Format(datSetBegin, "MM/dd/yyyy") + " - " + Strings.Format(datSetEnd, "MM/dd/yyyy") + " has not been created for this employee.\n";
								}
								text = text + cmbEmployee.Text.Trim() + "\n";
								flag3 = false;
							}
							else
							{
								do
								{
									if (Operators.ConditionalCompareObjectLessEqual(datSetEnd, sqlDataReader.GetValue(3), TextCompare: false))
									{
										flag2 = true;
									}
								}
								while (sqlDataReader.Read());
								if (!flag2)
								{
									if (Operators.CompareString(text, "", TextCompare: false) == 0)
									{
										text = "Unofficial Payroll Date: " + Strings.Format(datSetBegin, "MM/dd/yyyy") + " - " + Strings.Format(datSetEnd, "MM/dd/yyyy") + " has not been created for this employee.\n";
									}
									text = text + cmbEmployee.Text.Trim() + "\n";
									flag3 = false;
								}
							}
							sqlDataReader.Close();
							sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject("SELECT * FROM Employee_Status WHERE employee_code = ", cmbEmployee.SelectedValue));
							sqlDataReader = sqlCommand.ExecuteReader();
							if (sqlDataReader.Read())
							{
								text = ((Operators.CompareString(text, "", TextCompare: false) != 0) ? (text + "Employee: " + cmbEmployee.Text.Trim() + " has been freezed.\n") : ("Employee: " + cmbEmployee.Text.Trim() + " has been freezed.\n"));
								flag3 = false;
							}
							sqlDataReader.Close();
							if (flag3)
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
			sqlCommand.CommandText = "SELECT period_year, period_month FROM Off_Payroll_Posting WHERE '" + Strings.Format(datSetBegin, "MM/dd/yyyy") + "' <= to_date  AND '" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' >= from_date";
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
		if (chkNo13thMonthPay.Checked)
		{
			blnGlobeNo13thMonth = true;
		}
		else
		{
			blnGlobeNo13thMonth = false;
		}
		blnPayslipShow = false;
		ProcessPayslip();
		myConnection.Open();
		sqlCommand.Connection = myConnection;
		SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
		sqlCommand.CommandText = "INSERT INTO Off_Payslip (claim_date, from_date, to_date, upper_remark, tax_period_month, tax_period_year, tax_from_date, tax_to_date, salary_type, range_type, advance_13th_month, advance_weekly_tax, advance_semi_tax, no_13th_month, remark, status, approved_by, approval_code, encoded_by) VALUES (@claim_date, @from_date, @to_date, @upper_remark, @tax_period_month, @tax_period_year, @tax_from_date, @tax_to_date, @salary_type, @range_type, @advance_13th_month, @advance_weekly_tax, @advance_semi_tax, @no_13th_month, @remark, @status, @approved_by, @approval_code, @encoded_by); SELECT SCOPE_IDENTITY()";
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
		if (chk13thMonth.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@advance_13th_month", "Y");
		}
		else
		{
			sqlCommand.Parameters.AddWithValue("@advance_13th_month", "N");
		}
		sqlCommand.Parameters.AddWithValue("@advance_weekly_tax", "N");
		sqlCommand.Parameters.AddWithValue("@advance_semi_tax", "N");
		if (chkNo13thMonthPay.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@no_13th_month", "Y");
		}
		else
		{
			sqlCommand.Parameters.AddWithValue("@no_13th_month", "N");
		}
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
			ExcelConvertPayrollTrip();
			Enabled = true;
			modMessages.DoneFileInfo();
		}
		else if (optATMBPIExcelFormat.Checked)
		{
			txtFilePath.Text = Strings.Replace(txtFilePath.Text, "_NEW", "_" + lblFormNumber.Text.Trim());
			ExcelConvertPayrollATMBPI();
			Enabled = true;
			modMessages.DoneFileInfo();
		}
		else if (optExcelTrip.Checked)
		{
			txtFilePath.Text = Strings.Replace(txtFilePath.Text, "_NEW", "_" + lblFormNumber.Text.Trim());
			ProcessExcelDTR();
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
			sqlCommand.CommandText = "SELECT period_year, period_month FROM Off_Payroll_Posting WHERE '" + Strings.Format(datSetBegin, "MM/dd/yyyy") + "' <= to_date  AND '" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' >= from_date";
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
		if (chk13thMonth.Checked)
		{
			blnGlobeCheck13thMonth = true;
		}
		else
		{
			blnGlobeCheck13thMonth = false;
		}
		blnGlobeCheckWeekTax = false;
		blnGlobeCheckSemiTax = false;
		if (chkNo13thMonthPay.Checked)
		{
			blnGlobeNo13thMonth = true;
		}
		else
		{
			blnGlobeNo13thMonth = false;
		}
		RecordOutAdvanceAll(Conversions.ToInteger(lblFormNumber.Text.Trim()));
		blnPayslipShow = false;
		ProcessPayslip();
		myConnection.Open();
		SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
		sqlCommand.CommandText = "UPDATE Off_Payslip SET updated_date = @updated_date, claim_date = @claim_date, from_date = @from_date, to_date = @to_date, upper_remark = @upper_remark, tax_period_month = @tax_period_month, tax_period_year = @tax_period_year, tax_from_date = @tax_from_date, tax_to_date = @tax_to_date, salary_type = @salary_type, range_type = @range_type, advance_13th_month = @advance_13th_month, advance_weekly_tax = @advance_weekly_tax, advance_semi_tax = @advance_semi_tax, no_13th_month = @no_13th_month, remark = @remark WHERE payslip_no = @payslip_no";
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
		if (chk13thMonth.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@advance_13th_month", "Y");
		}
		else
		{
			sqlCommand.Parameters.AddWithValue("@advance_13th_month", "N");
		}
		sqlCommand.Parameters.AddWithValue("@advance_weekly_tax", "N");
		sqlCommand.Parameters.AddWithValue("@advance_semi_tax", "N");
		if (chkNo13thMonthPay.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@no_13th_month", "Y");
		}
		else
		{
			sqlCommand.Parameters.AddWithValue("@no_13th_month", "N");
		}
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
			ExcelConvertPayrollTrip();
			Enabled = true;
			modMessages.DoneFileInfo();
		}
		else if (optATMBPIExcelFormat.Checked)
		{
			ExcelConvertPayrollATMBPI();
			Enabled = true;
			modMessages.DoneFileInfo();
		}
		else if (optExcelTrip.Checked)
		{
			ProcessExcelDTR();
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
		sqlCommand.CommandText = "SELECT period_year, period_month FROM Off_Payroll_Posting WHERE '" + Strings.Format(datSetBegin, "MM/dd/yyyy") + "' <= to_date  AND '" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' >= from_date";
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
			sqlCommand.CommandText = "DELETE FROM Off_Payslip_Detail WHERE payslip_no = @payslip_no";
			sqlCommand.ExecuteNonQuery();
			sqlCommand.CommandText = "DELETE FROM Off_PaySlip_Advance WHERE payslip_no = @payslip_no";
			sqlCommand.ExecuteNonQuery();
			sqlCommand.CommandText = "DELETE FROM Off_Payslip WHERE payslip_no = @payslip_no";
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
		sqlCommand.CommandText = "SELECT start_date, end_date, type FROM Employee_Employment WHERE status = 'U' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [start_date] <= '" + Conversions.ToString(datCurrentMonthEnd) + "' AND end_date >= '" + Conversions.ToString(datCurrentMonthStart) + "'";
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
				sqlCommand.CommandText = "SELECT SUM(amount) FROM Off_PaySlip_Advance WHERE payslip_no <> " + lblFormNumber.Text.Trim() + " AND adjustment_code = " + Conversions.ToString(5) + " AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND advance_date BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "'";
			}
			else
			{
				sqlCommand.CommandText = "SELECT SUM(amount) FROM Off_PaySlip_Advance WHERE adjustment_code = " + Conversions.ToString(5) + " AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND advance_date BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "'";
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
		dataTable = myPayslipAdvanceDSGrid.Tables["Off_PaySlip_Advance"];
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
			dataTable = myPayslipAdvanceDSGrid.Tables["Off_PaySlip_Advance"];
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
		sqlCommand.CommandText = "SELECT period_month FROM Off_Payroll INNER JOIN Off_Payroll_Adjustment ON Off_Payroll.ref_code = Off_Payroll_Adjustment.ref_code WHERE date_day BETWEEN '" + Conversions.ToString(datBeginCoverage) + "' AND '" + Conversions.ToString(datEndCoverage) + "' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND (Off_Payroll_Adjustment.adjustment_code = 3 OR Off_Payroll_Adjustment.adjustment_code = 4 OR Off_Payroll_Adjustment.adjustment_code = " + Conversions.ToString(6) + " OR Off_Payroll_Adjustment.adjustment_code = " + Conversions.ToString(7) + ")";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			num4 = Conversions.ToInteger(sqlDataReader.GetValue(0));
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT adjustment_code, SUM(amount) AS amount FROM Off_Payroll_Adjustment INNER JOIN Off_Payroll ON Off_Payroll_Adjustment.ref_code = Off_Payroll.ref_code WHERE date_day BETWEEN '" + Conversions.ToString(datBeginCoverage) + "' AND '" + Conversions.ToString(datEndCoverage) + "' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND (Off_Payroll_Adjustment.adjustment_code = 3 OR Off_Payroll_Adjustment.adjustment_code = 4)  GROUP BY Off_Payroll_Adjustment.ref_code, adjustment_code";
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
		sqlCommand.CommandText = "SELECT adjustment_code, SUM(amount) AS amount FROM Off_Payroll_Adjustment INNER JOIN Off_Payroll ON Off_Payroll_Adjustment.ref_code = Off_Payroll.ref_code WHERE date_day BETWEEN '" + Conversions.ToString(datBeginCoverage) + "' AND '" + Conversions.ToString(datEndCoverage) + "' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND (Off_Payroll_Adjustment.adjustment_code = " + Conversions.ToString(6) + " OR Off_Payroll_Adjustment.adjustment_code = " + Conversions.ToString(7) + ")  GROUP BY Off_Payroll_Adjustment.ref_code, adjustment_code";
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
				sqlCommand.CommandText = "SELECT ref_code FROM Off_Payroll WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + " AND from_date = '" + Conversions.ToString(dateTime) + "'";
			}
			else
			{
				sqlCommand.CommandText = "SELECT ref_code FROM Off_Payroll WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + " AND from_date = '" + Conversions.ToString(datBeginCoverage) + "'";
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
					if (Operators.CompareString(strSourceRate, "2", TextCompare: false) == 0)
					{
						sqlCommand.CommandText = "SELECT Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, cola, mwe, day_type_code, day_type_rate_value, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM (SELECT Off_Payroll_Attendance.ref_code, date_day, salary, salary_type, eemr, cola, mwe, day_type_code,  (SELECT TOP 1 rate_value FROM Day_Type_Rate_UO INNER JOIN Day_Type_Rate_UO_Detail ON Day_Type_Rate_UO.code = Day_Type_Rate_UO_Detail.ref_code WHERE Day_Type_Rate_UO.[date] <= Off_Payroll_Attendance.date_day AND Day_Type_Rate_UO_Detail.day_type_code = Off_Payroll_Attendance.day_type_code  ORDER BY [date] DESC) AS day_type_rate_value, [absent], present, tardiness, undertime FROM Off_Payroll_Attendance INNER JOIN Off_Payroll ON Off_Payroll_Attendance.ref_code = Off_Payroll.ref_code WHERE Off_Payroll.employee_code = " + Conversions.ToString(intEmployeeCode) + " AND date_day BETWEEN '" + Conversions.ToString(dateTime2) + "' AND '" + Conversions.ToString(dateTime3) + "') AS Off_Payroll_Attendance INNER JOIN Off_Payroll ON Off_Payroll_Attendance.ref_code = Off_Payroll.ref_code GROUP BY Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, cola, mwe, day_type_code, day_type_rate_value, period_month";
					}
					else
					{
						sqlCommand.CommandText = "SELECT Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, cola, mwe, day_type_code, day_type_rate_value, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM (SELECT Off_Payroll_Attendance.ref_code, date_day, salary, salary_type, eemr, cola, mwe, day_type_code,  (SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= Off_Payroll_Attendance.date_day AND Day_Type_Rate_Detail.day_type_code = Off_Payroll_Attendance.day_type_code  ORDER BY [date] DESC) AS day_type_rate_value, [absent], present, tardiness, undertime FROM Off_Payroll_Attendance INNER JOIN Off_Payroll ON Off_Payroll_Attendance.ref_code = Off_Payroll.ref_code WHERE Off_Payroll.employee_code = " + Conversions.ToString(intEmployeeCode) + " AND date_day BETWEEN '" + Conversions.ToString(dateTime2) + "' AND '" + Conversions.ToString(dateTime3) + "') AS Off_Payroll_Attendance INNER JOIN Off_Payroll ON Off_Payroll_Attendance.ref_code = Off_Payroll.ref_code GROUP BY Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, cola, mwe, day_type_code, day_type_rate_value, period_month";
					}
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
					sqlCommand2.CommandText = "SELECT first_half, second_half FROM Off_Payroll WHERE ref_code = " + Conversions.ToString(num18);
					SqlDataReader sqlDataReader2 = sqlCommand2.ExecuteReader();
					if (sqlDataReader2.Read())
					{
						d3 = Conversions.ToDecimal(sqlDataReader2.GetValue(0));
						Conversions.ToDecimal(sqlDataReader2.GetValue(1));
					}
					sqlDataReader2.Close();
					sqlCommand2.CommandText = "SELECT Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM Off_Payroll_Attendance INNER JOIN Off_Payroll ON Off_Payroll_Attendance.ref_code = Off_Payroll.ref_code WHERE day_type_code = " + Conversions.ToString(1) + " AND Off_Payroll_Attendance.ref_code = " + Conversions.ToString(num18) + " AND date_day BETWEEN '" + Strings.Format(dateTime2, "MM/dd/yyyy") + "' AND '" + Strings.Format(dateTime3, "MM/dd/yyyy") + "' GROUP BY  Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, period_month";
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
						if (Operators.CompareString(strSourceRate, "2", TextCompare: false) == 0)
						{
							sqlCommand3.CommandText = "SELECT TOP 1 rate_value FROM Day_Type_Rate_UO INNER JOIN Day_Type_Rate_UO_Detail ON Day_Type_Rate_UO.code = Day_Type_Rate_UO_Detail.ref_code WHERE Day_Type_Rate_UO.[date] <= '" + Strings.Format(dateTime3, "MM/dd/yyyy") + "' AND Day_Type_Rate_UO_Detail.day_type_code = " + Conversions.ToString(1) + " ORDER BY [date] DESC";
						}
						else
						{
							sqlCommand3.CommandText = "SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= '" + Strings.Format(dateTime3, "MM/dd/yyyy") + "' AND Day_Type_Rate_Detail.day_type_code = " + Conversions.ToString(1) + " ORDER BY [date] DESC";
						}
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
					if (Operators.CompareString(strSourceRate, "2", TextCompare: false) == 0)
					{
						sqlCommand.CommandText = "SELECT Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM (SELECT Off_Payroll_Attendance.ref_code, date_day, salary, salary_type, eemr, mwe, day_type_code,  (SELECT TOP 1 rate_value FROM Day_Type_Rate_UO INNER JOIN Day_Type_Rate_UO_Detail ON Day_Type_Rate_UO.code = Day_Type_Rate_UO_Detail.ref_code WHERE Day_Type_Rate_UO.[date] <= Off_Payroll_Attendance.date_day AND Day_Type_Rate_UO_Detail.day_type_code = Off_Payroll_Attendance.day_type_code  ORDER BY [date] DESC) AS day_type_rate_value, [absent], present, tardiness, undertime FROM Off_Payroll_Attendance WHERE Off_Payroll_Attendance.ref_code = " + Conversions.ToString(num18) + " AND day_type_code <> " + Conversions.ToString(1) + " AND date_day BETWEEN '" + Conversions.ToString(dateTime2) + "' AND '" + Conversions.ToString(dateTime3) + "') AS Off_Payroll_Attendance INNER JOIN Off_Payroll ON Off_Payroll_Attendance.ref_code = Off_Payroll.ref_code GROUP BY Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month";
					}
					else
					{
						sqlCommand.CommandText = "SELECT Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM (SELECT Off_Payroll_Attendance.ref_code, date_day, salary, salary_type, eemr, mwe, day_type_code,  (SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= Off_Payroll_Attendance.date_day AND Day_Type_Rate_Detail.day_type_code = Off_Payroll_Attendance.day_type_code  ORDER BY [date] DESC) AS day_type_rate_value, [absent], present, tardiness, undertime FROM Off_Payroll_Attendance WHERE Off_Payroll_Attendance.ref_code = " + Conversions.ToString(num18) + " AND day_type_code <> " + Conversions.ToString(1) + " AND date_day BETWEEN '" + Conversions.ToString(dateTime2) + "' AND '" + Conversions.ToString(dateTime3) + "') AS Off_Payroll_Attendance INNER JOIN Off_Payroll ON Off_Payroll_Attendance.ref_code = Off_Payroll.ref_code GROUP BY Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month";
					}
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
							sqlCommand2.CommandText = "SELECT Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM Off_Payroll_Attendance INNER JOIN Off_Payroll ON Off_Payroll_Attendance.ref_code = Off_Payroll.ref_code WHERE date_day BETWEEN '" + Strings.Format(dateTime4, "MM/dd/yyyy") + "' AND '" + Strings.Format(dateTime5, "MM/dd/yyyy") + "' AND day_type_code = " + Conversions.ToString(1) + " AND Off_Payroll_Attendance.ref_code = " + Conversions.ToString(num18) + " AND salary_type = 'M' GROUP BY Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, period_month";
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
								if (Operators.CompareString(strSourceRate, "2", TextCompare: false) == 0)
								{
									sqlCommand3.CommandText = "SELECT TOP 1 rate_value FROM Day_Type_Rate_UO INNER JOIN Day_Type_Rate_UO_Detail ON Day_Type_Rate_UO.code = Day_Type_Rate_UO_Detail.ref_code WHERE Day_Type_Rate_UO.[date] <= '" + Strings.Format(dateTime5, "MM/dd/yyyy") + "' AND Day_Type_Rate_UO_Detail.day_type_code = " + Conversions.ToString(1) + " ORDER BY [date] DESC";
								}
								else
								{
									sqlCommand3.CommandText = "SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= '" + Strings.Format(dateTime5, "MM/dd/yyyy") + "' AND Day_Type_Rate_Detail.day_type_code = " + Conversions.ToString(1) + " ORDER BY [date] DESC";
								}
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
					if (Operators.CompareString(strSourceRate, "2", TextCompare: false) == 0)
					{
						sqlCommand.CommandText = "SELECT Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM (SELECT Off_Payroll_Attendance.ref_code, date_day, salary, salary_type, eemr, mwe, day_type_code,  (SELECT TOP 1 rate_value FROM Day_Type_Rate_UO INNER JOIN Day_Type_Rate_UO_Detail ON Day_Type_Rate_UO.code = Day_Type_Rate_UO_Detail.ref_code WHERE Day_Type_Rate_UO.[date] <= Off_Payroll_Attendance.date_day AND Day_Type_Rate_UO_Detail.day_type_code = Off_Payroll_Attendance.day_type_code  ORDER BY [date] DESC) AS day_type_rate_value, [absent], present, tardiness, undertime FROM Off_Payroll_Attendance WHERE ref_code = " + Conversions.ToString(num18) + " AND salary_type = 'M' AND day_type_code <> " + Conversions.ToString(1) + " AND date_day BETWEEN '" + Conversions.ToString(dateTime2) + "' AND '" + Conversions.ToString(dateTime3) + "') AS Off_Payroll_Attendance INNER JOIN Off_Payroll ON Off_Payroll_Attendance.ref_code = Off_Payroll.ref_code GROUP BY Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month";
					}
					else
					{
						sqlCommand.CommandText = "SELECT Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM (SELECT Off_Payroll_Attendance.ref_code, date_day, salary, salary_type, eemr, mwe, day_type_code,  (SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= Off_Payroll_Attendance.date_day AND Day_Type_Rate_Detail.day_type_code = Off_Payroll_Attendance.day_type_code  ORDER BY [date] DESC) AS day_type_rate_value, [absent], present, tardiness, undertime FROM Off_Payroll_Attendance WHERE ref_code = " + Conversions.ToString(num18) + " AND salary_type = 'M' AND day_type_code <> " + Conversions.ToString(1) + " AND date_day BETWEEN '" + Conversions.ToString(dateTime2) + "' AND '" + Conversions.ToString(dateTime3) + "') AS Off_Payroll_Attendance INNER JOIN Off_Payroll ON Off_Payroll_Attendance.ref_code = Off_Payroll.ref_code GROUP BY Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month";
					}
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
						if (Operators.CompareString(strSourceRate, "2", TextCompare: false) == 0)
						{
							sqlCommand.CommandText = "SELECT Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM (SELECT Off_Payroll_Attendance.ref_code, date_day, salary, salary_type, eemr, mwe, day_type_code,  (SELECT TOP 1 rate_value FROM Day_Type_Rate_UO INNER JOIN Day_Type_Rate_UO_Detail ON Day_Type_Rate_UO.code = Day_Type_Rate_UO_Detail.ref_code WHERE Day_Type_Rate_UO.[date] <= Off_Payroll_Attendance.date_day AND Day_Type_Rate_UO_Detail.day_type_code = Off_Payroll_Attendance.day_type_code  ORDER BY [date] DESC) AS day_type_rate_value, [absent], present, tardiness, undertime FROM Off_Payroll_Attendance WHERE ref_code = " + Conversions.ToString(num18) + " AND salary_type = 'D' AND date_day BETWEEN '" + Conversions.ToString(dateTime2) + "' AND '" + Conversions.ToString(dateTime3) + "') AS Off_Payroll_Attendance INNER JOIN Off_Payroll ON Off_Payroll_Attendance.ref_code = Off_Payroll.ref_code GROUP BY Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month";
						}
						else
						{
							sqlCommand.CommandText = "SELECT Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM (SELECT Off_Payroll_Attendance.ref_code, date_day, salary, salary_type, eemr, mwe, day_type_code,  (SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= Off_Payroll_Attendance.date_day AND Day_Type_Rate_Detail.day_type_code = Off_Payroll_Attendance.day_type_code  ORDER BY [date] DESC) AS day_type_rate_value, [absent], present, tardiness, undertime FROM Off_Payroll_Attendance WHERE ref_code = " + Conversions.ToString(num18) + " AND salary_type = 'D' AND date_day BETWEEN '" + Conversions.ToString(dateTime2) + "' AND '" + Conversions.ToString(dateTime3) + "') AS Off_Payroll_Attendance INNER JOIN Off_Payroll ON Off_Payroll_Attendance.ref_code = Off_Payroll.ref_code GROUP BY Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month";
						}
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
				sqlCommand.CommandText = "SELECT Off_Payroll_Leave.ref_code, salary, salary_type, eemr, cola, mwe, benefit_code, Benefit.name, SUM(leave_hour) AS leave_hour FROM Off_Payroll_Leave INNER JOIN Benefit ON Off_Payroll_Leave.benefit_code = Benefit.code INNER JOIN Off_Payroll ON Off_Payroll_Leave.ref_code = Off_Payroll.ref_code WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + " AND leave_with_pay = 'Y' AND Off_Payroll_Leave.date_day BETWEEN '" + Conversions.ToString(dateTime2) + "' AND '" + Conversions.ToString(dateTime3) + "' GROUP BY Off_Payroll_Leave.ref_code, salary, salary_type, eemr, cola, mwe, benefit_code, Benefit.name";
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
			sqlCommand.CommandText = "SELECT ref_code, SUM(cola_amount) AS cola_amount, SUM(mwecola_amount) AS  mwecola_amount FROM ( SELECT ref_code, cola, mwe, CASE mwe WHEN 'N' THEN CASE WHEN present > 0 THEN cola ELSE 0 END ELSE 0 END AS cola_amount, CASE mwe WHEN 'Y' THEN CASE WHEN present > 0 THEN cola ELSE 0 END ELSE 0 END AS mwecola_amount FROM ( SELECT Off_Payroll_Attendance.ref_code, date_day, cola, mwe, SUM([absent]) AS [absent], SUM(present) AS present FROM Off_Payroll_Attendance INNER JOIN Off_Payroll ON Off_Payroll_Attendance.ref_code = Off_Payroll.ref_code WHERE day_type_code NOT IN (3, 4, 7, 17, 19, 20, 23, 33, 37, 6, 8, 22, 24, 34, 38) AND Off_Payroll.employee_code = " + Conversions.ToString(intEmployeeCode) + " AND Off_Payroll_Attendance.date_day BETWEEN '" + Conversions.ToString(dateTime2) + "' AND '" + Conversions.ToString(dateTime3) + "' GROUP BY Off_Payroll_Attendance.ref_code, date_day, cola, mwe  ) AS Payroll_ECOLA) AS Payroll_ECOLA GROUP BY ref_code";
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
				sqlCommand.CommandText = "SELECT ref_code, SUM(cola_amount) AS cola_amount, SUM(mwecola_amount) AS  mwecola_amount FROM ( SELECT ref_code, day_type_code, cola, mwe, CASE mwe WHEN 'N' THEN CASE WHEN present > 0 THEN cola " + array3[num24] + " ELSE 0 END ELSE 0 END AS cola_amount, CASE mwe WHEN 'Y' THEN CASE WHEN present > 0 THEN cola " + array3[num24] + " ELSE 0 END ELSE 0 END AS mwecola_amount FROM ( SELECT Off_Payroll_Attendance.ref_code, date_day, day_type_code, cola, mwe, SUM([absent]) AS [absent], SUM(present) AS present FROM Off_Payroll_Attendance INNER JOIN Off_Payroll ON Off_Payroll_Attendance.ref_code = Off_Payroll.ref_code WHERE day_type_code IN (" + array2[num24] + ") AND Off_Payroll.employee_code = " + Conversions.ToString(intEmployeeCode) + " AND Off_Payroll_Attendance.date_day BETWEEN '" + Conversions.ToString(dateTime2) + "' AND '" + Conversions.ToString(dateTime3) + "' GROUP BY Off_Payroll_Attendance.ref_code, date_day, day_type_code, cola, mwe  ) AS Payroll_ECOLA) AS Payroll_ECOLA GROUP BY ref_code";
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
		string[] array2 = new string[8] { "Off_Payroll_Adjustment", "Off_Payroll_DeMinimis_Benefit", "Off_Payroll_Insurance", "Off_Payroll_Other_Benefit", "Off_Payroll_Other_Form_Compensation", "Off_Payroll_Loan", "Off_Payroll_Loan", "Off_Payroll_Loan" };
		string[] array3 = new string[8] { "Adjustment", "Benefit", "Benefit", "Benefit", "Other_Form_Compensation", "Company_Loan", "Pagibig_Loan", "SSS_Loan" };
		string[] array4 = new string[8] { "adjustment_code", "benefit_code", "benefit_code", "benefit_code", "other_form_compensation_code", "C", "P", "S" };
		string[] array5 = new string[8] { "Off_Payroll_Adjustment.remark", "'' AS remark", "'' AS remark", "'' AS remark", "'' AS remark", "Company Loan", "Pagibig Loan", "SSS Loan" };
		string[] array6 = new string[8] { "A", "D", "I", "B", "F", "LC", "LP", "LS" };
		string[] array7 = new string[8]
		{
			Conversions.ToString(0),
			Conversions.ToString(0),
			Conversions.ToString(0),
			Conversions.ToString(0),
			Conversions.ToString(0),
			Conversions.ToString(1),
			Conversions.ToString(2),
			Conversions.ToString(3)
		};
		string[] array8 = new string[7]
		{
			" AND NOT (adjustment_code = " + Conversions.ToString(3) + " OR adjustment_code = " + Conversions.ToString(4) + " OR adjustment_code = " + Conversions.ToString(6) + " OR adjustment_code = " + Conversions.ToString(7) + ") ",
			"",
			"",
			"",
			"",
			"",
			""
		};
		num = ((!optIncludeAdjustment.Checked) ? 1 : 0);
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
					for (int i = num; i <= 4; i++)
					{
						if (i == 0)
						{
							sqlCommand2.CommandText = "SELECT " + array2[i] + ".ref_code, " + array4[i] + ", " + array3[i] + ".name AS name, period_month, SUM(amount) AS amount, remark FROM " + array2[i] + " INNER JOIN " + array3[i] + " ON " + array2[i] + "." + array4[i] + " = " + array3[i] + ".code INNER JOIN Off_Payroll ON " + array2[i] + ".ref_code = Off_Payroll.ref_code WHERE date_day BETWEEN '" + Strings.Format(dateTime, "MM/dd/yyyy") + "' AND '" + Strings.Format(dateTime2, "MM/dd/yyyy") + "' AND Off_Payroll.employee_code = " + Conversions.ToString(intEmployeeCode) + array8[i] + " GROUP BY " + array2[i] + ".ref_code, " + array2[i] + "." + array4[i] + ", " + array3[i] + ".name, period_month, remark";
						}
						else
						{
							sqlCommand2.CommandText = "SELECT " + array2[i] + ".ref_code, " + array4[i] + ", " + array3[i] + ".name AS name, period_month, SUM(amount) AS amount FROM " + array2[i] + " INNER JOIN " + array3[i] + " ON " + array2[i] + "." + array4[i] + " = " + array3[i] + ".code INNER JOIN Off_Payroll ON " + array2[i] + ".ref_code = Off_Payroll.ref_code WHERE date_day BETWEEN '" + Strings.Format(dateTime, "MM/dd/yyyy") + "' AND '" + Strings.Format(dateTime2, "MM/dd/yyyy") + "' AND Off_Payroll.employee_code = " + Conversions.ToString(intEmployeeCode) + array8[i] + " GROUP BY " + array2[i] + ".ref_code, " + array2[i] + "." + array4[i] + ", " + array3[i] + ".name, period_month";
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
			num = ((!optIncludeAdjustment.Checked) ? 6 : 5);
			for (int j = num; j <= 7; j++)
			{
				sqlCommand.CommandText = "SELECT " + array2[j] + ".ref_code, period_month, SUM(amount) AS amount FROM " + array2[j] + " INNER JOIN " + array3[j] + " ON " + array2[j] + ".form_no = " + array3[j] + ".form_no INNER JOIN Off_Payroll ON " + array2[j] + ".ref_code = Off_Payroll.ref_code WHERE " + array2[j] + ".loan_type = '" + array4[j] + "' AND date_day BETWEEN '" + Strings.Format(datBeginCoverage, "MM/dd/yyyy") + "' AND '" + Strings.Format(datEndCoverage, "MM/dd/yyyy") + "' AND Off_Payroll.employee_code = " + Conversions.ToString(intEmployeeCode) + " GROUP BY " + array2[j] + ".ref_code, period_month";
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
						array[9] = "";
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
		sqlCommand.CommandText = "SELECT Off_Payroll_Trip.ref_code, period_month, date_day, ROW_NUMBER() OVER (PARTITION BY Off_Payroll_Trip.ref_code,  period_month, date_day ORDER BY salary DESC) AS ranking_code, trip_code, Trip_Type_Rate.alias AS trip_name, destination_code, trip_type_code, Trip_Type.name AS trip_type_name, salary, eemr, cola, mwe, no_work FROM Off_Payroll_Trip INNER JOIN Off_Payroll ON Off_Payroll_Trip.ref_code = Off_Payroll.ref_code INNER JOIN Trip_Type_Rate ON Off_Payroll_Trip.trip_code = Trip_Type_Rate.code INNER JOIN Trip_Type ON Off_Payroll_Trip.trip_type_code = Trip_Type.code WHERE Off_Payroll_Trip.trip_type_code <> 1 AND Off_Payroll.employee_code = " + Conversions.ToString(intEmployeeCode) + " AND date_day BETWEEN '" + Conversions.ToString(datBeginCoverage) + "' AND '" + Conversions.ToString(datEndCoverage) + "'";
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
		sqlCommand.CommandText = "SELECT Off_Payroll_Trip.ref_code, period_month, date_day, ROW_NUMBER() OVER (PARTITION BY Off_Payroll_Trip.ref_code,  period_month, date_day ORDER BY salary DESC) AS ranking_code, trip_code, Trip_Type_Rate.alias AS trip_name, destination_code, trip_type_code, Trip_Type.name AS trip_type_name, salary, eemr, cola, mwe, present FROM Off_Payroll_Trip INNER JOIN Off_Payroll ON Off_Payroll_Trip.ref_code = Off_Payroll.ref_code INNER JOIN Trip_Type_Rate ON Off_Payroll_Trip.trip_code = Trip_Type_Rate.code INNER JOIN Trip_Type ON Off_Payroll_Trip.trip_type_code = Trip_Type.code WHERE Off_Payroll_Trip.trip_type_code = 1 AND Off_Payroll.employee_code = " + Conversions.ToString(intEmployeeCode) + " AND date_day BETWEEN '" + Conversions.ToString(datBeginCoverage) + "' AND '" + Conversions.ToString(datEndCoverage) + "'";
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
			array[5] = "";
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
		sqlCommand.CommandText = "SELECT SUM(amount) FROM Off_PaySlip_Advance WHERE adjustment_code = " + Conversions.ToString(5) + " AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND advance_date BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "'";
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
		sqlCommand.CommandText = "SELECT SUM(amount) FROM Off_PaySlip_Advance WHERE (adjustment_code = " + Conversions.ToString(1) + " OR adjustment_code = " + Conversions.ToString(2) + " ) AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND advance_date BETWEEN '" + Conversions.ToString(datHereStart) + "' AND '" + Conversions.ToString(datHereEnd) + "'";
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
		sqlCommand.CommandText = "SELECT SUM(amount) FROM Off_PaySlip_Advance WHERE (adjustment_code = " + Conversions.ToString(5) + ") And employee_code = " + Conversions.ToString(intEmployeeCode) + " And advance_date BETWEEN '" + Conversions.ToString(datHereStart) + "' AND '" + Conversions.ToString(datHereEnd) + "'";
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
		DataTable dataTable = myMonthDSGrid.Tables["RPPayroll"];
		DataRow[] array2 = dataTable.Select("employee_code = " + Conversions.ToString(intEmployeeCode) + " AND (payroll_type = 'ER' OR payroll_type = 'DEC' OR payroll_type = '13' OR payroll_type = 'SIL')");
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
		}
		dataTable = myPayslipDSGrid.Tables["RPPayslip"];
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
			if (dataRow == null)
			{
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
			else
			{
				modMessages.ItemInError();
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
		sqlCommand.CommandText = "SELECT SUM(amount) FROM Off_PaySlip_Advance WHERE adjustment_code = " + Conversions.ToString(1) + " AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND advance_date BETWEEN '" + Conversions.ToString(datHereStart) + "' AND '" + Conversions.ToString(datHereEnd) + "'";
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
		sqlCommand.CommandText = "SELECT SUM(amount) FROM Off_PaySlip_Advance WHERE adjustment_code = " + Conversions.ToString(2) + " AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND advance_date BETWEEN '" + Conversions.ToString(datHereStart) + "' AND '" + Conversions.ToString(datHereEnd) + "'";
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
		pnlProgressBar.Visible = true;
		prbProgress.Value = 0;
		prbProgress.Maximum = grdDetail.RowCount;
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand2.Connection = sqlConnection2;
		sqlCommand.CommandText = "SELECT leave_include_basic FROM Table_Benefit WHERE [date] <= '" + Conversions.ToString(datGlobeEndSelection) + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			strLeaveYESBasicInclude = Conversions.ToString(sqlDataReader.GetValue(0));
		}
		else
		{
			strLeaveYESBasicInclude = "N";
		}
		sqlDataReader.Close();
		checked
		{
			int num = grdDetail.RowCount - 1;
			int num2 = default;
			DateTime dateTime3 = default;
			DateTime dateTime4 = default;
			for (int i = 0; i <= num; i++)
			{
				sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject("SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig FROM Employee WHERE code = ", grdDetail[1, i].Value));
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					num2 = Conversions.ToInteger(sqlDataReader.GetValue(0));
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
					PSCheckEmploymentStatus(num2, datGlobeTaxStartPeriod, datGlobeTaxEndPeriod, ref flag, ref datGlobeEmploymentStart, ref datGlobeEmploymentEnd, ref strGlobeEmploymentBenefit);
					if (Operators.CompareString(strTripFeatureON, "Y", TextCompare: false) == 0)
					{
						PSComputeTrip(num2, strName, datSetBegin, datGlobeTaxEndPeriod, "MONTH");
					}
					PSCheckEmploymentStatus(num2, datGlobeTaxEndPeriod.AddDays(1.0), datSetEnd, ref flag, ref datGlobeEmploymentStart, ref datGlobeEmploymentEnd, ref strGlobeEmploymentBenefit);
					if (flag)
					{
						flag3 = true;
					}
					if (Operators.CompareString(strTripFeatureON, "Y", TextCompare: false) == 0)
					{
						PSComputeTrip(num2, strName, datGlobeTaxEndPeriod.AddDays(1.0), datSetEnd, "MONTH");
					}
				}
				else
				{
					PSCheckEmploymentStatus(num2, datSetBegin, datSetEnd, ref flag, ref datGlobeEmploymentStart, ref datGlobeEmploymentEnd, ref strGlobeEmploymentBenefit);
					if (Operators.CompareString(strTripFeatureON, "Y", TextCompare: false) == 0)
					{
						PSComputeTrip(num2, strName, datSetBegin, datSetEnd, "MONTH");
					}
				}
				PSComputePayrollOther(num2, strName, datSetBegin, datSetEnd, "MONTH", "YES");
				PSComputePayroll(num2, strName, datSetBegin, datSetEnd, "MONTH");
				PSComputeIncludeBasicSalary(num2, strName, datSetBegin, datSetEnd, "MONTH");
				if ((DateTime.Compare(datSetBegin, datGlobeTaxEndPeriod) <= 0) & (DateTime.Compare(datGlobeTaxEndPeriod, datSetEnd) <= 0))
				{
					flag2 = true;
				}
				if (flag)
				{
					flag2 = true;
				}
				if (flag2)
				{
					if (intGlobeTaxPeriodMonth == 12)
					{
						blnInsideGet13thMonth = true;
					}
					sqlCommand.CommandText = "SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, Off_Payroll.ref_code, from_date, compute_pagibig, compute_philhealth, compute_SSS, compute_tax FROM Off_Payroll INNER JOIN Employee ON Off_Payroll.employee_code = Employee.code WHERE Off_Payroll.employee_code = " + Conversions.ToString(num2) + " AND period_month = " + Conversions.ToString(intGlobeTaxPeriodMonth) + " AND period_year = " + Conversions.ToString(intGlobeTaxPeriodYear);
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
							CheckEmploymentStatus(Conversions.ToInteger(sqlDataReader.GetValue(0)), datGlobeTaxStartPeriod, datGlobeTaxEndPeriod, ref blnInsideGetAnnual, ref datGlobeEmploymentStart, ref datGlobeEmploymentEnd, ref strGlobeEmploymentBenefit);
							intGlobeAnnualCurrentEndPeriodMonth = intGlobeWithinCurrentEndPeriodMonth;
							ComputePayrollOther(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datGlobeTaxStartPeriod, datGlobeTaxEndPeriod, "MONTH", "YES");
							ComputePayroll(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datGlobeTaxStartPeriod, datGlobeTaxEndPeriod, "MONTH");
							ComputeIncludeBasicSalary(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datGlobeTaxStartPeriod, datGlobeTaxEndPeriod, "MONTH");
							if (Operators.CompareString(strTripFeatureON, "Y", TextCompare: false) == 0)
							{
								ComputeTrip(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, datGlobeTaxStartPeriod, datGlobeTaxEndPeriod, "MONTH");
							}
							if (blnInsideGetAnnual | blnInsideGet13thMonth)
							{
								sqlConnection2.Open();
								sqlCommand2.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, Off_Payroll.ref_code, from_date, compute_pagibig, compute_philhealth, compute_SSS, compute_tax FROM Off_Payroll INNER JOIN Employee ON Off_Payroll.employee_code = Employee.code WHERE employee_code = ", sqlDataReader.GetValue(0)), " AND period_month >= 1 AND period_month <= "), intGlobeTaxPeriodMonth - 1), " AND period_year = "), intGlobeTaxPeriodYear), " ORDER BY period_month"));
								SqlDataReader sqlDataReader2 = sqlCommand2.ExecuteReader();
								if (sqlDataReader2.Read())
								{
									do
									{
										strName = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader2.GetValue(2))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader2.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader2.GetValue(4))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader2.GetValue(5))));
										DateTime dateTime = Conversions.ToDate(sqlDataReader2.GetValue(11));
										DateTime dateTime2 = dateTime.AddMonths(1).AddDays(-1.0);
										ComputePayrollOther(Conversions.ToDouble(sqlDataReader2.GetValue(10)), Conversions.ToInteger(sqlDataReader2.GetValue(0)), strName, dateTime, dateTime2, "ANNUAL", "YES");
										CheckEmploymentStatus(Conversions.ToInteger(sqlDataReader2.GetValue(0)), dateTime, dateTime2, ref blnGettingAnnual, ref datGlobeEmploymentStart, ref datGlobeEmploymentEnd, ref strGlobeEmploymentBenefit);
										ComputePayroll(Conversions.ToDouble(sqlDataReader2.GetValue(10)), Conversions.ToInteger(sqlDataReader2.GetValue(0)), strName, dateTime, dateTime2, "ANNUAL");
										ComputeIncludeBasicSalary(Conversions.ToDouble(sqlDataReader2.GetValue(10)), Conversions.ToInteger(sqlDataReader2.GetValue(0)), strName, dateTime, dateTime2, "ANNUAL");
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
					PSGetDeduction(num2, intGlobeTaxPeriodMonth, intGlobeTaxPeriodYear);
				}
				if (flag3)
				{
					MonthGridDelete();
					int num3 = intGlobeTaxPeriodMonth;
					int num4 = intGlobeTaxPeriodYear;
					dateTime3 = datGlobeTaxStartPeriod;
					dateTime4 = datGlobeTaxEndPeriod;
					if (num3 == 13)
					{
						num3 = 1;
						num4++;
					}
					else
					{
						num3++;
					}
					dateTime3 = datGlobeTaxStartPeriod.AddMonths(1);
					dateTime4 = dateTime3.AddMonths(1).AddDays(-1.0);
					if (num3 == 12)
					{
						blnInsideGet13thMonth = true;
					}
					sqlCommand.CommandText = "SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, Off_Payroll.ref_code, from_date, compute_pagibig, compute_philhealth, compute_SSS, compute_tax FROM Off_Payroll INNER JOIN Employee ON Off_Payroll.employee_code = Employee.code WHERE Off_Payroll.employee_code = " + Conversions.ToString(num2) + " AND period_month = " + Conversions.ToString(num3) + " AND period_year = " + Conversions.ToString(num4);
					sqlDataReader = sqlCommand.ExecuteReader();
					if (sqlDataReader.Read())
					{
						do
						{
							strInsideName = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5))));
							blnInsideGetAnnual = false;
							decGlobePrintedFor13thMonth = 0m;
							CheckEmploymentStatus(Conversions.ToInteger(sqlDataReader.GetValue(0)), dateTime3, dateTime4, ref blnInsideGetAnnual, ref datGlobeEmploymentStart, ref datGlobeEmploymentEnd, ref strGlobeEmploymentBenefit);
							intGlobeAnnualCurrentEndPeriodMonth = intGlobeWithinCurrentEndPeriodMonth;
							ComputePayrollOther(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, dateTime3, dateTime4, "MONTH", "YES");
							ComputePayroll(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, dateTime3, dateTime4, "MONTH");
							ComputeIncludeBasicSalary(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, dateTime3, dateTime4, "MONTH");
							if (blnInsideGetAnnual | blnInsideGet13thMonth)
							{
								sqlConnection2.Open();
								sqlCommand2.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, Off_Payroll.ref_code, from_date, compute_pagibig, compute_philhealth, compute_SSS, compute_tax FROM Off_Payroll INNER JOIN Employee ON Off_Payroll.employee_code = Employee.code WHERE employee_code = ", sqlDataReader.GetValue(0)), " AND period_month >= 1 AND period_month <= "), num3 - 1), " AND period_year = "), num4), " ORDER BY period_month"));
								SqlDataReader sqlDataReader2 = sqlCommand2.ExecuteReader();
								if (sqlDataReader2.Read())
								{
									do
									{
										strName = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader2.GetValue(2))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader2.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader2.GetValue(4))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader2.GetValue(5))));
										DateTime dateTime = Conversions.ToDate(sqlDataReader2.GetValue(11));
										DateTime dateTime2 = dateTime.AddMonths(1).AddDays(-1.0);
										ComputePayrollOther(Conversions.ToDouble(sqlDataReader2.GetValue(10)), Conversions.ToInteger(sqlDataReader2.GetValue(0)), strName, dateTime, dateTime2, "ANNUAL", "YES");
										CheckEmploymentStatus(Conversions.ToInteger(sqlDataReader2.GetValue(0)), dateTime, dateTime2, ref blnGettingAnnual, ref datGlobeEmploymentStart, ref datGlobeEmploymentEnd, ref strGlobeEmploymentBenefit);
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
								if ((intGlobeAnnualCurrentEndPeriodMonth < 12) & (num3 == 12))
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
					PSGetDeduction(num2, num3, num4);
				}
				bool flag4 = false;
				bool flag5 = false;
				if (btnAdd.Visible)
				{
					flag4 = false;
					flag5 = false;
				}
				else
				{
					flag4 = blnGlobeCheckWeekTax;
					flag5 = blnGlobeCheckSemiTax;
				}
				_ = optIncludeAdjustment.Checked;
				if (!flag2 & !flag3)
				{
					if (blnComputeAdvance)
					{
						if (flag4)
						{
							PSComputeAdvanceDeduction(num2, "W", datSetEnd);
						}
						else if (flag5)
						{
							PSComputeAdvanceDeduction(num2, "S", datSetEnd);
						}
					}
					else
					{
						PSGetSubtractAdvanceTax(num2, datSetBegin, datSetEnd);
					}
				}
				else
				{
					if (flag2)
					{
						PSGetAddAdvanceTax(num2, intGlobeTaxPeriodMonth, datGlobeTaxStartPeriod, datGlobeTaxEndPeriod);
					}
					if (flag3)
					{
						PSGetAddAdvanceTax(num2, intGlobeTaxPeriodMonth + 1, dateTime3, dateTime4);
					}
				}
				int intAdvanceMonthStart = 0;
				int intAdvanceMonthEnd = 0;
				bool flag6 = false;
				flag6 = ((!btnAdd.Visible) ? blnGlobeCheck13thMonth : (chk13thMonth.Checked ? true : false));
				if (blnComputeAdvance)
				{
					if (flag6)
					{
						MonthGridDelete();
						MonthFill(0.0);
						CheckEmploymentStatusAdvance13thMonth(num2, datGlobeTaxStartPeriod, datGlobeTaxEndPeriod, ref flag, ref datGlobeEmploymentStart, ref datGlobeEmploymentEnd, ref intAdvanceMonthStart, ref intAdvanceMonthEnd);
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
							sqlCommand.CommandText = "SELECT ref_code, employee_code, from_date FROM Off_Payroll WHERE Off_Payroll.employee_code = " + Conversions.ToString(num2) + " AND period_month >= " + Conversions.ToString(intAdvanceMonthStart) + " AND period_month <= " + Conversions.ToString(intAdvanceMonthEnd) + " AND period_year = " + Conversions.ToString(intGlobeTaxPeriodYear);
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
							PSComputeAdvance13thMonth(num2, datGlobeEmploymentStart, datGlobeEmploymentEnd);
						}
						else
						{
							_ = optIncludeAdjustment.Checked;
							PSComputeSubtractAdvance13thMonth(num2, datGlobeEmploymentStart, datGlobeEmploymentEnd);
						}
					}
					else
					{
						CheckEmploymentStatusAdvance13thMonth(num2, datGlobeTaxStartPeriod, datGlobeTaxEndPeriod, ref flag, ref datGlobeEmploymentStart, ref datGlobeEmploymentEnd, ref intAdvanceMonthStart, ref intAdvanceMonthEnd);
						blnPeriodEqualYearPeriod = blnOLDOLDPeriodEqualYearPeriodValue;
						if (DateTime.Compare(datSetEnd, datGlobeEmploymentEnd) == 0)
						{
							blnPeriodEqualYearPeriod = true;
						}
						if ((flag | (intGlobeTaxPeriodMonth == 12)) && blnPeriodEqualYearPeriod)
						{
							PSComputeSubtractAdvance13thMonth(num2, datGlobeEmploymentStart, datGlobeEmploymentEnd);
						}
					}
				}
				else
				{
					CheckEmploymentStatusAdvance13thMonth(num2, datGlobeTaxStartPeriod, datGlobeTaxEndPeriod, ref flag, ref datGlobeEmploymentStart, ref datGlobeEmploymentEnd, ref intAdvanceMonthStart, ref intAdvanceMonthEnd);
					blnPeriodEqualYearPeriod = blnOLDOLDPeriodEqualYearPeriodValue;
					if (DateTime.Compare(datSetEnd, datGlobeEmploymentEnd) == 0)
					{
						blnPeriodEqualYearPeriod = true;
					}
					if ((flag | (intGlobeTaxPeriodMonth == 12)) && blnPeriodEqualYearPeriod)
					{
						PSComputeSubtractAdvance13thMonth(num2, datGlobeEmploymentStart, datGlobeEmploymentEnd);
					}
				}
				prbProgress.Value += 1;
			}
			pnlProgressBar.Visible = false;
			grdAnnual.DataSource = myPayslipDSGrid;
			int num5 = 0;
			decimal num6 = 0m;
			string text = "";
			string text2 = "";
			DataRow[] array = myPayslipDSGrid.Tables["RPPayslip"].Select();
			foreach (DataRow dataRow in array)
			{
				if (num5 == 0)
				{
					num5 = Conversions.ToInteger(dataRow["employee_code"]);
				}
				else if (Operators.ConditionalCompareObjectNotEqual(num5, dataRow["employee_code"], TextCompare: false))
				{
					if (decimal.Compare(num6, 0m) < 0)
					{
						text2 = modFunctions.GetEmployeeName(num5);
						text = text + text2 + " : " + Strings.Format(num6, "#,##0.00") + "\n";
					}
					num5 = Conversions.ToInteger(dataRow["employee_code"]);
					num6 = 0m;
				}
				object left = dataRow["payroll_type"];
				num6 = ((!Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left, "DEC", TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, "LP", TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, "LS", TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, "LC", TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, "DWT", TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, "D13", TextCompare: false)))) ? new decimal(Convert.ToDouble(num6) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "#,##0.00")) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "#,##0.00"))) : new decimal(Convert.ToDouble(num6) - Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "#,##0.00")) - Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "#,##0.00"))));
			}
			if (decimal.Compare(num6, 0m) < 0)
			{
				text2 = modFunctions.GetEmployeeName(num5);
				text = text + text2 + " : " + Strings.Format(num6, "#,##0.00") + "\n";
			}
			if (blnPass)
			{
				blnPayslipShow = true;
				if (Operators.CompareString(text, "", TextCompare: false) != 0)
				{
					modMessagesReturn.CallMessageLongOKInfo("This following employee has a negative amount.\n" + text);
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
			frmRPViewerReport2.strReportForm = "frmRPOffPayslip";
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
				frmRPViewerReport2.datClaimDate = Conversions.ToDate(Strings.Format(modFunctions.GetOffPayslipClaimDate(Conversions.ToDouble(lblFormNumber.Text.Trim())), "MM/dd/yyyy"));
				frmRPViewerReport2.strFooterRemark = modFunctions.GetOffPayslipFooter(Conversions.ToDouble(lblFormNumber.Text.Trim()));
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
		if (optExcelFormat.Checked | optATMBPIExcelFormat.Checked)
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

	public void CheckEmploymentStatus(int intEmployeeCode, DateTime datCurrentMonthStart, DateTime datCurrentMonthEnd, ref bool blnGettingAnnual, ref DateTime datStart, ref DateTime datEnd, ref string strBenefit)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string text = "";
		bool flag = false;
		blnGettingAnnual = false;
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT start_date, end_date, type FROM Employee_Employment WHERE status = 'U' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [start_date] <= '" + Conversions.ToString(datCurrentMonthEnd) + "' AND end_date >= '" + Conversions.ToString(datCurrentMonthStart) + "'";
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

	public void CheckEmploymentStatusAdvance13thMonth(int intEmployeeCode, DateTime datCurrentMonthStart, DateTime datCurrentMonthEnd, ref bool blnGettingAnnual, ref DateTime datStart, ref DateTime datEnd, ref int intAdvanceMonthStart, ref int intAdvanceMonthEnd)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string text = "";
		bool flag = false;
		blnGettingAnnual = false;
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT start_date, end_date, type FROM Employee_Employment WHERE status = 'U' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [start_date] <= '" + Conversions.ToString(datCurrentMonthEnd) + "' AND end_date >= '" + Conversions.ToString(datCurrentMonthStart) + "'";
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
		decimal num49 = 0m;
		decimal num50 = 0m;
		decimal num51 = 0m;
		int num52 = 0;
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
		}
		dataTable = ((Operators.CompareString(strTableMode, "MONTH", TextCompare: false) != 0) ? myMonthDSGrid.Tables["RPPayrollAnnual"] : myMonthDSGrid.Tables["RPPayroll"]);
		DataRow[] array3 = dataTable.Select("ref_code = " + Conversions.ToString(dblRefCode) + " AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND payroll_type <> 'D'");
		foreach (DataRow dataRow in array3)
		{
			num52 = Conversions.ToInteger(dataRow["period_month"]);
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
		if (Operators.CompareString(strComputeMode, "ANNUAL", TextCompare: false) == 0)
		{
			dataTable = myMonthDSGrid.Tables["RPPayrollDeMinimis"];
			sqlCommand.Connection = sqlConnection;
			sqlConnection.Open();
			sqlCommand.CommandText = "SELECT Benefit.code FROM Benefit WHERE [type] = 'D'";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				decimal num53 = default;
				decimal num54 = default;
				do
				{
					DataRow[] array4 = dataTable.Select(Conversions.ToString(Operators.ConcatenateObject("employee_code = " + Conversions.ToString(intEmployeeCode) + " AND benefit_code = ", sqlDataReader.GetValue(0))));
					string text = "";
					DataRow[] array5 = array4;
					foreach (DataRow dataRow in array5)
					{
						if (Operators.CompareString(text, "", TextCompare: false) == 0)
						{
							text = Conversions.ToString(dataRow["pay_period"]);
						}
						num53 = Conversions.ToDecimal(dataRow["max_amount"]);
						object left3 = dataRow["pay_period"];
						if (Operators.ConditionalCompareObjectEqual(left3, "D", TextCompare: false))
						{
							if (Operators.ConditionalCompareObjectGreater(dataRow["amount"], num53, TextCompare: false))
							{
								num9 = decimal.Add(num9, num53);
								num7 = Conversions.ToDecimal(Operators.AddObject(num7, Operators.SubtractObject(dataRow["amount"], num53)));
							}
							else
							{
								num9 = Conversions.ToDecimal(Operators.AddObject(num9, dataRow["amount"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left3, "M", TextCompare: false))
						{
							num54 = Conversions.ToDecimal(Operators.AddObject(num54, dataRow["amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left3, "Y", TextCompare: false))
						{
							if (Operators.CompareString(strComputeMode, "ANNUAL", TextCompare: false) == 0)
							{
								num54 = Conversions.ToDecimal(Operators.AddObject(num54, dataRow["amount"]));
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
						if (decimal.Compare(num54, decimal.Multiply(num53, 12m)) > 0)
						{
							num9 = decimal.Add(num9, num53);
							num7 = decimal.Add(num7, decimal.Subtract(num54, num53));
						}
						else
						{
							num9 = decimal.Add(num9, num54);
						}
						break;
					case "Y":
						if (Operators.CompareString(strComputeMode, "ANNUAL", TextCompare: false) == 0)
						{
							if (decimal.Compare(num54, num53) > 0)
							{
								num9 = decimal.Add(num9, num53);
								num7 = decimal.Add(num7, decimal.Subtract(num54, num53));
							}
							else
							{
								num9 = decimal.Add(num9, num54);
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
		sqlCommand.CommandText = "SELECT compute_pagibig, compute_philhealth, compute_SSS, compute_tax FROM Off_Payroll WHERE ref_code = " + Conversions.ToString(dblRefCode) + " AND employee_code = " + Conversions.ToString(intEmployeeCode);
		sqlDataReader = sqlCommand.ExecuteReader();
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
		}
		sqlDataReader.Close();
		num50 = 0m;
		num49 = 0m;
		num51 = 0m;
		if (Operators.CompareString(strComputeMode, "ANNUAL", TextCompare: false) == 0)
		{
			num21 = decimal.Add(num21, num);
			num33 = decimal.Add(num33, num15);
			num31 = decimal.Add(num31, num13);
			num41 = decimal.Add(num41, num49);
			num42 = decimal.Add(num42, num50);
			num43 = decimal.Add(num43, num51);
			decimal d = 0m;
			decimal d2 = 0m;
			bool flag = false;
			decimal num55 = CheckEmploymentDayCalendarYear(intEmployeeCode, datBeginCoverage, datEndCoverage);
			if (decimal.Compare(num55, 365m) > 0)
			{
				num55 = 365m;
			}
			intGlobeAnnualEmployeeEmploymentCalendarYearDays = Convert.ToInt32(decimal.Add(new decimal(intGlobeAnnualEmployeeEmploymentCalendarYearDays), num55));
			if (intGlobeAnnualEmployeeEmploymentCalendarYearDays >= 30)
			{
				flag = true;
			}
			if (blnGlobeNo13thMonth)
			{
				flag = false;
			}
			if (flag)
			{
				num45 = decimal.Add(decimal.Add(decimal.Add(num, num2), num39), num40);
				string strShareCompanyConnectionName = modVariable.strShareCompanyConnectionName;
				if (Operators.CompareString(strShareCompanyConnectionName, "HomeCartel", TextCompare: false) == 0 || Operators.CompareString(strShareCompanyConnectionName, "Potato", TextCompare: false) == 0)
				{
					num45 = decimal.Add(decimal.Add(num45, d), d2);
				}
				num46 = Conversions.ToDecimal(Strings.Format(decimal.Divide(num45, 12m), "#,##0.00"));
				if (decimal.Compare(num46, decGlobePrintedFor13thMonth) > 0)
				{
					num47 = decimal.Subtract(num46, decGlobePrintedFor13thMonth);
					decGlobePrintedFor13thMonth = decimal.Add(decGlobePrintedFor13thMonth, decimal.Subtract(num46, decGlobePrintedFor13thMonth));
				}
			}
			if ((Operators.CompareString(modVariable.strShareCompanyConnectionName, "JTGO", TextCompare: false) == 0) | (Operators.CompareString(modVariable.strShareCompanyConnectionName, "JTGOPotato", TextCompare: false) == 0))
			{
				num47 = 0m;
				decGlobePrintedFor13thMonth = 0m;
			}
			num55 = CheckEmploymentDayEndCalendarYear(intEmployeeCode, datBeginCoverage, datEndCoverage);
			intGlobeAnnualEmployeeEmploymentEndCalendarYearDays = Convert.ToInt32(decimal.Add(new decimal(intGlobeAnnualEmployeeEmploymentEndCalendarYearDays), num55));
			_ = intGlobeAnnualEmployeeEmploymentEndCalendarYearDays;
			_ = 365;
			num48 = 0m;
			num23 = decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num23, num7), num17), num18), num35), num36), num46), num48), decimal.Subtract(decimal.Subtract(decimal.Add(num25, num26), num27), num28)), decimal.Subtract(decimal.Subtract(decimal.Add(num3, num4), num5), num6));
		}
		sqlConnection.Close();
		dataTable = ((Operators.CompareString(strTableMode, "MONTH", TextCompare: false) != 0) ? myMonthDSGrid.Tables["RPPayrollAnnual"] : myMonthDSGrid.Tables["RPPayroll"]);
		if (decimal.Compare(num47, 0m) > 0 && Operators.CompareString(strComputeMode, "ANNUAL", TextCompare: false) == 0)
		{
			array[0] = intEmployeeCode;
			array[1] = dblRefCode;
			array[2] = num52;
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
			dataRow["period_month"] = num52;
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
			dataRow["amount"] = num47;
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
			array[2] = num52;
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
				dataRow["period_month"] = num52;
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
			else
			{
				modMessages.ItemInError();
			}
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
		sqlCommand.CommandText = "SELECT period_month FROM Off_Payroll INNER JOIN Off_Payroll_Adjustment ON Off_Payroll.ref_code = Off_Payroll_Adjustment.ref_code WHERE Off_Payroll_Adjustment.ref_code = " + Conversions.ToString(dblRefCode) + " AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND (Off_Payroll_Adjustment.adjustment_code = " + Conversions.ToString(3) + " OR Off_Payroll_Adjustment.adjustment_code = " + Conversions.ToString(4) + " OR Off_Payroll_Adjustment.adjustment_code = " + Conversions.ToString(6) + " OR Off_Payroll_Adjustment.adjustment_code = " + Conversions.ToString(7) + ")";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			num4 = Conversions.ToInteger(sqlDataReader.GetValue(0));
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT adjustment_code, SUM(amount) AS amount FROM Off_Payroll_Adjustment INNER JOIN Off_Payroll ON Off_Payroll_Adjustment.ref_code = Off_Payroll.ref_code WHERE Off_Payroll_Adjustment.ref_code = " + Conversions.ToString(dblRefCode) + " AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND (Off_Payroll_Adjustment.adjustment_code = " + Conversions.ToString(3) + " OR Off_Payroll_Adjustment.adjustment_code = " + Conversions.ToString(4) + ")  GROUP BY Off_Payroll_Adjustment.ref_code, adjustment_code";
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
		sqlCommand.CommandText = "SELECT adjustment_code, SUM(amount) AS amount FROM Off_Payroll_Adjustment INNER JOIN Off_Payroll ON Off_Payroll_Adjustment.ref_code = Off_Payroll.ref_code WHERE Off_Payroll_Adjustment.ref_code = " + Conversions.ToString(dblRefCode) + " AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND (Off_Payroll_Adjustment.adjustment_code = " + Conversions.ToString(6) + " OR Off_Payroll_Adjustment.adjustment_code = " + Conversions.ToString(7) + ")  GROUP BY Off_Payroll_Adjustment.ref_code, adjustment_code";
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
					if (Operators.CompareString(strSourceRate, "2", TextCompare: false) == 0)
					{
						sqlCommand.CommandText = "SELECT Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, cola, mwe, day_type_code, day_type_rate_value, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM (SELECT ref_code, date_day, salary, salary_type, eemr, cola, mwe, day_type_code,  (SELECT TOP 1 rate_value FROM Day_Type_Rate_UO INNER JOIN Day_Type_Rate_UO_Detail ON Day_Type_Rate_UO.code = Day_Type_Rate_UO_Detail.ref_code WHERE Day_Type_Rate_UO.[date] <= Off_Payroll_Attendance.date_day AND Day_Type_Rate_UO_Detail.day_type_code = Off_Payroll_Attendance.day_type_code  ORDER BY [date] DESC) AS day_type_rate_value, [absent], present, tardiness, undertime FROM Off_Payroll_Attendance WHERE Off_Payroll_Attendance.ref_code = " + Conversions.ToString(dblRefCode) + " AND date_day BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "') AS Off_Payroll_Attendance INNER JOIN Off_Payroll ON Off_Payroll_Attendance.ref_code = Off_Payroll.ref_code GROUP BY Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, cola, mwe, day_type_code, day_type_rate_value, period_month";
					}
					else
					{
						sqlCommand.CommandText = "SELECT Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, cola, mwe, day_type_code, day_type_rate_value, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM (SELECT ref_code, date_day, salary, salary_type, eemr, cola, mwe, day_type_code,  (SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= Off_Payroll_Attendance.date_day AND Day_Type_Rate_Detail.day_type_code = Off_Payroll_Attendance.day_type_code  ORDER BY [date] DESC) AS day_type_rate_value, [absent], present, tardiness, undertime FROM Off_Payroll_Attendance WHERE Off_Payroll_Attendance.ref_code = " + Conversions.ToString(dblRefCode) + " AND date_day BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "') AS Off_Payroll_Attendance INNER JOIN Off_Payroll ON Off_Payroll_Attendance.ref_code = Off_Payroll.ref_code GROUP BY Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, cola, mwe, day_type_code, day_type_rate_value, period_month";
					}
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
					sqlCommand2.CommandText = "SELECT first_half, second_half FROM Off_Payroll WHERE ref_code = " + Conversions.ToString(dblRefCode);
					SqlDataReader sqlDataReader2 = sqlCommand2.ExecuteReader();
					if (sqlDataReader2.Read())
					{
						d3 = Conversions.ToDecimal(sqlDataReader2.GetValue(0));
						Conversions.ToDecimal(sqlDataReader2.GetValue(1));
					}
					sqlDataReader2.Close();
					sqlCommand2.CommandText = "SELECT Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM Off_Payroll_Attendance INNER JOIN Off_Payroll ON Off_Payroll_Attendance.ref_code = Off_Payroll.ref_code WHERE day_type_code = " + Conversions.ToString(1) + " AND Off_Payroll_Attendance.ref_code = " + Conversions.ToString(dblRefCode) + " AND date_day BETWEEN '" + Strings.Format(dateTime, "MM/dd/yyyy") + "' AND '" + Strings.Format(dateTime2, "MM/dd/yyyy") + "' GROUP BY  Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, period_month";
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
						if (Operators.CompareString(strSourceRate, "2", TextCompare: false) == 0)
						{
							sqlCommand3.CommandText = "SELECT TOP 1 rate_value FROM Day_Type_Rate_UO INNER JOIN Day_Type_Rate_UO_Detail ON Day_Type_Rate_UO.code = Day_Type_Rate_UO_Detail.ref_code WHERE Day_Type_Rate_UO.[date] <= '" + Strings.Format(dateTime2, "MM/dd/yyyy") + "' AND Day_Type_Rate_UO_Detail.day_type_code = " + Conversions.ToString(1) + " ORDER BY [date] DESC";
						}
						else
						{
							sqlCommand3.CommandText = "SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= '" + Strings.Format(dateTime2, "MM/dd/yyyy") + "' AND Day_Type_Rate_Detail.day_type_code = " + Conversions.ToString(1) + " ORDER BY [date] DESC";
						}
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
					if (Operators.CompareString(strSourceRate, "2", TextCompare: false) == 0)
					{
						sqlCommand.CommandText = "SELECT Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM (SELECT ref_code, date_day, salary, salary_type, eemr, mwe, day_type_code,  (SELECT TOP 1 rate_value FROM Day_Type_Rate_UO INNER JOIN Day_Type_Rate_UO_Detail ON Day_Type_Rate_UO.code = Day_Type_Rate_UO_Detail.ref_code WHERE Day_Type_Rate_UO.[date] <= Off_Payroll_Attendance.date_day AND Day_Type_Rate_UO_Detail.day_type_code = Off_Payroll_Attendance.day_type_code  ORDER BY [date] DESC) AS day_type_rate_value, [absent], present, tardiness, undertime FROM Off_Payroll_Attendance WHERE Off_Payroll_Attendance.ref_code = " + Conversions.ToString(dblRefCode) + " AND day_type_code <> " + Conversions.ToString(1) + " AND date_day BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "') AS Off_Payroll_Attendance INNER JOIN Off_Payroll ON Off_Payroll_Attendance.ref_code = Off_Payroll.ref_code GROUP BY Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month";
					}
					else
					{
						sqlCommand.CommandText = "SELECT Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM (SELECT ref_code, date_day, salary, salary_type, eemr, mwe, day_type_code,  (SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= Off_Payroll_Attendance.date_day AND Day_Type_Rate_Detail.day_type_code = Off_Payroll_Attendance.day_type_code  ORDER BY [date] DESC) AS day_type_rate_value, [absent], present, tardiness, undertime FROM Off_Payroll_Attendance WHERE Off_Payroll_Attendance.ref_code = " + Conversions.ToString(dblRefCode) + " AND day_type_code <> " + Conversions.ToString(1) + " AND date_day BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "') AS Off_Payroll_Attendance INNER JOIN Off_Payroll ON Off_Payroll_Attendance.ref_code = Off_Payroll.ref_code GROUP BY Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month";
					}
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
							sqlCommand2.CommandText = "SELECT Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM Off_Payroll_Attendance INNER JOIN Off_Payroll ON Off_Payroll_Attendance.ref_code = Off_Payroll.ref_code WHERE date_day BETWEEN '" + Strings.Format(dateTime3, "MM/dd/yyyy") + "' AND '" + Strings.Format(dateTime4, "MM/dd/yyyy") + "' AND day_type_code = " + Conversions.ToString(1) + " AND Off_Payroll.ref_code = " + Conversions.ToString(dblRefCode) + " AND salary_type = 'M' GROUP BY Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, period_month";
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
								if (Operators.CompareString(strSourceRate, "2", TextCompare: false) == 0)
								{
									sqlCommand3.CommandText = "SELECT TOP 1 rate_value FROM Day_Type_Rate_UO INNER JOIN Day_Type_Rate_UO_Detail ON Day_Type_Rate_UO.code = Day_Type_Rate_UO_Detail.ref_code WHERE Day_Type_Rate_UO.[date] <= '" + Strings.Format(dateTime4, "MM/dd/yyyy") + "' AND Day_Type_Rate_UO_Detail.day_type_code = " + Conversions.ToString(1) + " ORDER BY [date] DESC";
								}
								else
								{
									sqlCommand3.CommandText = "SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= '" + Strings.Format(dateTime4, "MM/dd/yyyy") + "' AND Day_Type_Rate_Detail.day_type_code = " + Conversions.ToString(1) + " ORDER BY [date] DESC";
								}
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
					if (Operators.CompareString(strSourceRate, "2", TextCompare: false) == 0)
					{
						sqlCommand.CommandText = "SELECT Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM (SELECT ref_code, date_day, salary, salary_type, eemr, mwe, day_type_code,  (SELECT TOP 1 rate_value FROM Day_Type_Rate_UO INNER JOIN Day_Type_Rate_UO_Detail ON Day_Type_Rate_UO.code = Day_Type_Rate_UO_Detail.ref_code WHERE Day_Type_Rate_UO.[date] <= Off_Payroll_Attendance.date_day AND Day_Type_Rate_UO_Detail.day_type_code = Off_Payroll_Attendance.day_type_code  ORDER BY [date] DESC) AS day_type_rate_value, [absent], present, tardiness, undertime FROM Off_Payroll_Attendance WHERE ref_code = " + Conversions.ToString(dblRefCode) + " AND salary_type = 'M' AND day_type_code <> " + Conversions.ToString(1) + " AND date_day BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "') AS Off_Payroll_Attendance INNER JOIN Off_Payroll ON Off_Payroll_Attendance.ref_code = Off_Payroll.ref_code GROUP BY Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month";
					}
					else
					{
						sqlCommand.CommandText = "SELECT Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM (SELECT ref_code, date_day, salary, salary_type, eemr, mwe, day_type_code,  (SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= Off_Payroll_Attendance.date_day AND Day_Type_Rate_Detail.day_type_code = Off_Payroll_Attendance.day_type_code  ORDER BY [date] DESC) AS day_type_rate_value, [absent], present, tardiness, undertime FROM Off_Payroll_Attendance WHERE ref_code = " + Conversions.ToString(dblRefCode) + " AND salary_type = 'M' AND day_type_code <> " + Conversions.ToString(1) + " AND date_day BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "') AS Off_Payroll_Attendance INNER JOIN Off_Payroll ON Off_Payroll_Attendance.ref_code = Off_Payroll.ref_code GROUP BY Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month";
					}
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
						if (Operators.CompareString(strSourceRate, "2", TextCompare: false) == 0)
						{
							sqlCommand.CommandText = "SELECT Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM (SELECT ref_code, date_day, salary, salary_type, eemr, mwe, day_type_code,  (SELECT TOP 1 rate_value FROM Day_Type_Rate_UO INNER JOIN Day_Type_Rate_UO_Detail ON Day_Type_Rate_UO.code = Day_Type_Rate_UO_Detail.ref_code WHERE Day_Type_Rate_UO.[date] <= Off_Payroll_Attendance.date_day AND Day_Type_Rate_UO_Detail.day_type_code = Off_Payroll_Attendance.day_type_code  ORDER BY [date] DESC) AS day_type_rate_value, [absent], present, tardiness, undertime FROM Off_Payroll_Attendance WHERE ref_code = " + Conversions.ToString(dblRefCode) + " AND salary_type = 'D' AND date_day BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "') AS Off_Payroll_Attendance INNER JOIN Off_Payroll ON Off_Payroll_Attendance.ref_code = Off_Payroll.ref_code GROUP BY Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month";
						}
						else
						{
							sqlCommand.CommandText = "SELECT Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM (SELECT ref_code, date_day, salary, salary_type, eemr, mwe, day_type_code,  (SELECT TOP 1 rate_value FROM Day_Type_Rate INNER JOIN Day_Type_Rate_Detail ON Day_Type_Rate.code = Day_Type_Rate_Detail.ref_code WHERE Day_Type_Rate.[date] <= Off_Payroll_Attendance.date_day AND Day_Type_Rate_Detail.day_type_code = Off_Payroll_Attendance.day_type_code  ORDER BY [date] DESC) AS day_type_rate_value, [absent], present, tardiness, undertime FROM Off_Payroll_Attendance WHERE ref_code = " + Conversions.ToString(dblRefCode) + " AND salary_type = 'D' AND date_day BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "') AS Off_Payroll_Attendance INNER JOIN Off_Payroll ON Off_Payroll_Attendance.ref_code = Off_Payroll.ref_code GROUP BY Off_Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, day_type_rate_value, period_month";
						}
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
				sqlCommand.CommandText = "SELECT ref_code, salary, salary_type, eemr, cola, mwe, benefit_code, Benefit.name, SUM(leave_hour) AS leave_hour FROM Off_Payroll_Leave INNER JOIN Benefit ON Off_Payroll_Leave.benefit_code = Benefit.code WHERE ref_code = " + Conversions.ToString(dblRefCode) + " AND leave_with_pay = 'Y' AND date_day BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "' GROUP BY ref_code, salary, salary_type, eemr, cola, mwe, benefit_code, Benefit.name";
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
			sqlCommand.CommandText = "SELECT ref_code, SUM(cola_amount) AS cola_amount, SUM(mwecola_amount) AS  mwecola_amount FROM ( SELECT ref_code, cola, mwe, CASE mwe WHEN 'N' THEN CASE WHEN present > 0 THEN cola ELSE 0 END ELSE 0 END AS cola_amount, CASE mwe WHEN 'Y' THEN CASE WHEN present > 0 THEN cola ELSE 0 END ELSE 0 END AS mwecola_amount FROM ( SELECT ref_code, date_day, cola, mwe, SUM([absent]) AS [absent], SUM(present) AS present FROM Off_Payroll_Attendance WHERE day_type_code NOT IN (3, 4, 7, 17, 19, 20, 23, 33, 37, 6, 8, 22, 24, 34, 38) AND ref_code = " + Conversions.ToString(dblRefCode) + " GROUP BY ref_code, date_day, cola, mwe  ) AS Payroll_ECOLA) AS Payroll_ECOLA GROUP BY ref_code";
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
				sqlCommand.CommandText = "SELECT ref_code, SUM(cola_amount) AS cola_amount, SUM(mwecola_amount) AS  mwecola_amount FROM ( SELECT ref_code, day_type_code, cola, mwe, CASE mwe WHEN 'N' THEN CASE WHEN present > 0 THEN cola " + array3[num20] + " ELSE 0 END ELSE 0 END AS cola_amount, CASE mwe WHEN 'Y' THEN CASE WHEN present > 0 THEN cola " + array3[num20] + " ELSE 0 END ELSE 0 END AS mwecola_amount FROM ( SELECT ref_code, date_day, day_type_code, cola, mwe, SUM([absent]) AS [absent], SUM(present) AS present FROM Off_Payroll_Attendance WHERE day_type_code IN (" + array2[num20] + ") AND ref_code = " + Conversions.ToString(dblRefCode) + " GROUP BY ref_code, date_day, day_type_code, cola, mwe  ) AS Payroll_ECOLA) AS Payroll_ECOLA GROUP BY ref_code";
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
		string[] array3 = new string[8] { "Off_Payroll_Adjustment", "Off_Payroll_DeMinimis_Benefit", "Off_Payroll_Insurance", "Off_Payroll_Other_Benefit", "Off_Payroll_Other_Form_Compensation", "Off_Payroll_Loan", "Off_Payroll_Loan", "Off_Payroll_Loan" };
		string[] array4 = new string[8] { "Adjustment", "Benefit", "Benefit", "Benefit", "Other_Form_Compensation", "Company_Loan", "Pagibig_Loan", "SSS_Loan" };
		string[] array5 = new string[8] { "adjustment_code", "benefit_code", "benefit_code", "benefit_code", "other_form_compensation_code", "C", "P", "S" };
		string[] array6 = new string[8] { "Off_Payroll_Adjustment.remark", "'' AS remark", "'' AS remark", "'' AS remark", "'' AS remark", "Company Loan", "Pagibig Loan", "SSS Loan" };
		string[] array7 = new string[8] { "A", "D", "I", "B", "F", "LC", "LP", "LS" };
		string[] array8 = new string[8]
		{
			Conversions.ToString(0),
			Conversions.ToString(0),
			Conversions.ToString(0),
			Conversions.ToString(0),
			Conversions.ToString(0),
			Conversions.ToString(1),
			Conversions.ToString(2),
			Conversions.ToString(3)
		};
		string[] array9 = new string[7]
		{
			" AND NOT (adjustment_code = " + Conversions.ToString(3) + " OR adjustment_code = " + Conversions.ToString(4) + " OR adjustment_code = " + Conversions.ToString(6) + " OR adjustment_code = " + Conversions.ToString(7) + ") ",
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
					for (int i = num; i <= 4; i++)
					{
						sqlCommand2.CommandText = "SELECT " + array3[i] + ".ref_code, " + array5[i] + ", " + array4[i] + ".name AS name, period_month, SUM(amount) AS amount FROM " + array3[i] + " INNER JOIN " + array4[i] + " ON " + array3[i] + "." + array5[i] + " = " + array4[i] + ".code INNER JOIN Off_Payroll ON " + array3[i] + ".ref_code = Off_Payroll.ref_code WHERE date_day BETWEEN '" + Strings.Format(dateTime, "MM/dd/yyyy") + "' AND '" + Strings.Format(dateTime2, "MM/dd/yyyy") + "' AND " + array3[i] + ".ref_code = " + Conversions.ToString(dblRefCode) + array9[i] + " GROUP BY " + array3[i] + ".ref_code, " + array3[i] + "." + array5[i] + ", " + array4[i] + ".name, period_month";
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
			num = 5;
			for (int j = num; j <= 7; j++)
			{
				sqlCommand.CommandText = "SELECT " + array3[j] + ".ref_code, period_month, SUM(amount) AS amount FROM " + array3[j] + " INNER JOIN " + array4[j] + " ON " + array3[j] + ".form_no = " + array4[j] + ".form_no INNER JOIN Off_Payroll ON " + array3[j] + ".ref_code = Off_Payroll.ref_code WHERE " + array3[j] + ".loan_type = '" + array5[j] + "' AND " + array3[j] + ".ref_code = " + Conversions.ToString(dblRefCode) + " GROUP BY " + array3[j] + ".ref_code, period_month";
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
						sqlCommand2.CommandText = "SELECT ref_code, benefit_code, Off_Payroll_DeMinimis_Benefit.date_day, Benefit.name AS name, (SELECT TOP 1 Table_Benefit_Detail.period FROM Table_Benefit INNER JOIN Table_Benefit_Detail ON Table_Benefit.code = Table_Benefit_Detail.ref_code WHERE Table_Benefit_Detail.benefit_code = Benefit.code ORDER BY [date] DESC) AS pay_period,  (SELECT TOP 1 Table_Benefit_Detail.amount FROM Table_Benefit INNER JOIN Table_Benefit_Detail ON Table_Benefit.code = Table_Benefit_Detail.ref_code WHERE Table_Benefit_Detail.benefit_code = Benefit.code ORDER BY [date] DESC) AS max_amount,  amount FROM Benefit INNER JOIN Off_Payroll_DeMinimis_Benefit ON Off_Payroll_DeMinimis_Benefit.benefit_code = Benefit.code  WHERE date_day BETWEEN '" + Strings.Format(dateTime, "MM/dd/yyyy") + "' AND '" + Strings.Format(dateTime2, "MM/dd/yyyy") + "' AND Off_Payroll_DeMinimis_Benefit.ref_code = " + Conversions.ToString(dblRefCode);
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
				sqlCommand.CommandText = "SELECT Off_Payroll_Trip.ref_code, period_month, date_day, ROW_NUMBER() OVER (PARTITION BY Off_Payroll_Trip.ref_code,  period_month, date_day ORDER BY salary DESC) AS ranking_code, trip_code, Trip_Type_Rate.alias AS trip_name, destination_code, trip_type_code, Trip_Type.name AS trip_type_name, salary, eemr, cola, mwe, no_work FROM Off_Payroll_Trip INNER JOIN Off_Payroll ON Off_Payroll_Trip.ref_code = Off_Payroll.ref_code INNER JOIN Trip_Type_Rate ON Off_Payroll_Trip.trip_code = Trip_Type_Rate.code INNER JOIN Trip_Type ON Off_Payroll_Trip.trip_type_code = Trip_Type.code WHERE Off_Payroll_Trip.trip_type_code <> 1 AND Off_Payroll_Trip.ref_code = " + Conversions.ToString(dblRefCode) + " AND date_day BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "'";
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
				sqlCommand.CommandText = "SELECT Off_Payroll_Trip.ref_code, period_month, date_day, ROW_NUMBER() OVER (PARTITION BY Off_Payroll_Trip.ref_code,  period_month, date_day ORDER BY salary DESC) AS ranking_code, trip_code, Trip_Type_Rate.alias AS trip_name, destination_code, trip_type_code, Trip_Type.name AS trip_type_name, salary, eemr, cola, mwe, present FROM Off_Payroll_Trip INNER JOIN Off_Payroll ON Off_Payroll_Trip.ref_code = Off_Payroll.ref_code INNER JOIN Trip_Type_Rate ON Off_Payroll_Trip.trip_code = Trip_Type_Rate.code INNER JOIN Trip_Type ON Off_Payroll_Trip.trip_type_code = Trip_Type.code WHERE Off_Payroll_Trip.trip_type_code = 1 AND Off_Payroll_Trip.ref_code = " + Conversions.ToString(dblRefCode) + " AND date_day BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "'";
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
		sqlCommand.CommandText = "SELECT start_date, end_date, type FROM Employee_Employment WHERE status = 'U' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [start_date] <= '" + Conversions.ToString(datCurrentMonthEnd) + "' AND end_date >= '" + Conversions.ToString(datCurrentMonthStart) + "'";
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
		sqlCommand.CommandText = "SELECT SUM(leave_hour) AS leave_hour FROM Off_Payroll_Leave WHERE benefit_code = " + Conversions.ToString(1) + " AND leave_with_pay = 'Y' AND date_day BETWEEN  '" + Strings.Format(dateTime, "MM/dd/yyyy") + "' AND '" + Strings.Format(dateTime2, "MM/dd/yyyy") + "' AND ref_code in (SELECT ref_code FROM Off_Payroll WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + ") GROUP BY benefit_code";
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
		myDATripGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS period_month, CONVERT(date, '01/01/0001') AS date_day, 0 AS trip_code, '' AS trip_name, 0 AS destination_code, '' AS destination_name, 0 AS trip_type_code, '' AS trip_type_name, '' AS basic_mode, 0.0 AS salary, 0.0 AS eemr, 0.0 AS cola, '' AS mwe, 0.0 AS no_work, 0.0 AS present FROM Off_Payroll WHERE ref_code = 0", selectConnection);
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

	private void ExcelTripDTR(DateTime datHereBegin, DateTime datHereEnd)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 1;
		int num4 = 0;
		string text = "";
		string text2 = "";
		decimal num5 = 0m;
		decimal num6 = 0m;
		decimal num7 = 0m;
		string[] array = new string[25]
		{
			"", "A", "B", "C", "D", "E", "F", "G", "H", "I",
			"J", "K", "L", "M", "N", "O", "P", "Q", "R", "S",
			"T", "U", "V", "W", "X"
		};
		double[] array2 = new double[21]
		{
			0.0, 5.14, 3.14, 6.0, 4.43, 4.43, 4.43, 4.43, 4.43, 4.43,
			4.43, 4.43, 4.43, 4.43, 4.43, 4.43, 4.43, 4.43, 4.43, 4.43,
			4.43
		};
		string[] array3 = new string[20]
		{
			"", "DATE", "", "LOCATION", "BASIC (AMOUNT)", "", "", "", "", "OTHER (AMOUNT)",
			"", "", "", "", "DAY", "", "", "HRS.", "", ""
		};
		string[] array4 = new string[20]
		{
			"", "", "", "", "DRIVER", "HELPER", "D. PICK UP", "H. PICK UP", "DAILY", "DRIVER",
			"HELPER", "D. PICK UP", "H. PICK UP", "DAILY", "BASIC", "LH", "SPH", "OT", "ND", "NDOT"
		};
		string[] array5 = new string[7] { "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" };
		checked
		{
			num = (int)DateAndTime.DateDiff(DateInterval.Day, datHereBegin, datHereEnd);
			if (num == 0)
			{
				num = 1;
			}
			object objectValue = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Excel.Application"));
			object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Workbooks", new object[0], null, null, null), null, "Add", new object[0], null, null, null));
			object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "Worksheets", new object[1] { 1 }, null, null, null));
			NewLateBinding.LateCall(objectValue3, null, "ResetAllPageBreaks", new object[0], null, null, null, IgnoreReturn: true);
			object instance = NewLateBinding.LateGet(objectValue3, null, "Pagesetup", new object[0], null, null, null);
			NewLateBinding.LateSetComplex(instance, null, "LeftMargin", new object[1] { 5 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(instance, null, "RightMargin", new object[1] { 5 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(instance, null, "TopMargin", new object[1] { 5 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(instance, null, "BottomMargin", new object[1] { 5 }, null, null, OptimisticSet: false, RValueBase: true);
			instance = null;
			DataTable dataTable = myDSTripGrid.Tables["RPTrip"];
			DataRow[] array6 = myDSTripGrid.Tables["Employee_name"].Select("", "department_name ASC, last_name ASC, first_name ASC, middle_name ASC, suffix ASC");
			pnlProgressBar.Visible = true;
			prbProgress.Value = 0;
			prbProgress.Maximum = array6.Length;
			DataRow[] array7 = array6;
			object[] array9;
			bool[] array11;
			foreach (DataRow dataRow in array7)
			{
				if (num4 != 0)
				{
					num3 = num3 + 15 + num;
				}
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(1 + num3) + ":" + array[19] + Conversions.ToString(1 + num3) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(1 + num3) }, null, null, null), null, "Value", new object[1] { modFunctions.GetCompanyName() }, null, null, OptimisticSet: false, RValueBase: true);
				if (num3 == 1)
				{
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(1) + ":" + array[19] + Conversions.ToString(1) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				}
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(1 + num3) + ":" + array[1] + Conversions.ToString(1 + num3 + num + 14) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[19] + Conversions.ToString(1 + num3) + ":" + array[19] + Conversions.ToString(1 + num3 + num + 14) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(1 + num3) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(1 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Calibri" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(1 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 9 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(1 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(2 + num3) + ":" + array[19] + Conversions.ToString(2 + num3) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(2 + num3) }, null, null, null), null, "Value", new object[1] { Strings.Format(datHereBegin, "MM/dd/yyyy") + " - " + Strings.Format(datHereEnd, "MM/dd/yyyy") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(2 + num3) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(2 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Calibri" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(2 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 9 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(2 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Rows", new object[1] { 3 + num3 }, null, null, null), null, "RowHeight", new object[1] { 4 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(4 + num3) + ":" + array[2] + Conversions.ToString(4 + num3) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(4 + num3) }, null, null, null), null, "Value", new object[1] { "Employee" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(4 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Calibri" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(4 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 9 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(5 + num3) + ":" + array[2] + Conversions.ToString(5 + num3) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(5 + num3) }, null, null, null), null, "Value", new object[1] { "Department" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(5 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Calibri" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(5 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 9 }, null, null, OptimisticSet: false, RValueBase: true);
				text = Strings.Trim(Strings.Trim(Conversions.ToString(dataRow["last_name"])) + ", " + Strings.Trim(Conversions.ToString(dataRow["first_name"])) + " " + Strings.Trim(Conversions.ToString(dataRow["middle_name"])) + " " + Strings.Trim(Conversions.ToString(dataRow["suffix"])));
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(4 + num3) + ":" + array[7] + Conversions.ToString(4 + num3) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(4 + num3) }, null, null, null), null, "Value", new object[1] { text }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(4 + num3) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlLeft }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(4 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Calibri" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(4 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 9 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(4 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(5 + num3) + ":" + array[7] + Conversions.ToString(5 + num3) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(5 + num3) }, null, null, null), null, "Value", new object[1] { dataRow["department_name"] }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(5 + num3) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlLeft }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(5 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Calibri" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(5 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 9 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(5 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(4 + num3) + ":" + array[9] + Conversions.ToString(4 + num3) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(4 + num3) }, null, null, null), null, "Value", new object[1] { "Position" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(4 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Calibri" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(4 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 9 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(5 + num3) + ":" + array[9] + Conversions.ToString(5 + num3) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(5 + num3) }, null, null, null), null, "Value", new object[1] { "Alias" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(5 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Calibri" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(5 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 9 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(4 + num3) + ":" + array[19] + Conversions.ToString(4 + num3) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(4 + num3) }, null, null, null), null, "Value", new object[1] { dataRow["company_position"] }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(4 + num3) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlLeft }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(4 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Calibri" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(4 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 9 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(4 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(5 + num3) + ":" + array[19] + Conversions.ToString(5 + num3) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(5 + num3) }, null, null, null), null, "Value", new object[1] { dataRow["alias"] }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(5 + num3) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlLeft }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(5 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Calibri" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(5 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 9 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(5 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				int num8 = 1;
				do
				{
					object instance2 = objectValue3;
					object[] array8 = new object[1] { num8 };
					array9 = array8;
					bool[] array10 = new bool[1] { true };
					array11 = array10;
					object instance3 = NewLateBinding.LateGet(instance2, null, "Columns", array8, null, null, array10);
					if (array11[0])
					{
						num8 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array9[0]), typeof(int));
					}
					NewLateBinding.LateSetComplex(instance3, null, "ColumnWidth", new object[1] { array2[num8] }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num8] + Conversions.ToString(7 + num3) }, null, null, null), null, "Value", new object[1] { array3[num8] }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num8] + Conversions.ToString(7 + num3) }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num8] + Conversions.ToString(8 + num3) }, null, null, null), null, "Value", new object[1] { array4[num8] }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num8] + Conversions.ToString(8 + num3) }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num8] + Conversions.ToString(7 + num3) + ":" + array[num8] + Conversions.ToString(Conversions.ToDouble(Conversions.ToString(7 + num3)) + (double)num + 2.0) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					if (num8 == 1)
					{
						NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[4] + Conversions.ToString(7 + num3) + ":" + array[8] + Conversions.ToString(7 + num3) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
						NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[9] + Conversions.ToString(7 + num3) + ":" + array[13] + Conversions.ToString(7 + num3) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
						NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[14] + Conversions.ToString(7 + num3) + ":" + array[16] + Conversions.ToString(7 + num3) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
						NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[17] + Conversions.ToString(7 + num3) + ":" + array[19] + Conversions.ToString(7 + num3) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
						NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(7 + num3) + ":" + array[1] + Conversions.ToString(8 + num3) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
						NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(7 + num3) + ":" + array[2] + Conversions.ToString(8 + num3) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
						NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(7 + num3) + ":" + array[3] + Conversions.ToString(8 + num3) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(7 + num3) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(7 + num3) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(7 + num3) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(7 + num3) }, null, null, null), null, "VerticalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(7 + num3) }, null, null, null), null, "VerticalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(7 + num3) }, null, null, null), null, "VerticalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num8] + Conversions.ToString(7 + num3) + ":" + array[num8] + Conversions.ToString(Conversions.ToDouble(Conversions.ToString(7 + num3)) + (double)num + 2.0) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(7 + num3) + ":" + array[19] + Conversions.ToString(7 + num3) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeTop }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(7 + num3) + ":" + array[19] + Conversions.ToString(7 + num3) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(7 + num3) + ":" + array[19] + Conversions.ToString(7 + num3) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(7 + num3) + ":" + array[19] + Conversions.ToString(7 + num3) }, null, null, null), null, "VerticalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(7 + num3) + ":" + array[19] + Conversions.ToString(7 + num3) }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(7 + num3) + ":" + array[19] + Conversions.ToString(7 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Calibri" }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(7 + num3) + ":" + array[19] + Conversions.ToString(7 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 6 }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(7 + num3) + ":" + array[19] + Conversions.ToString(7 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(8 + num3) + ":" + array[19] + Conversions.ToString(8 + num3) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeTop }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(8 + num3) + ":" + array[19] + Conversions.ToString(8 + num3) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(8 + num3) + ":" + array[19] + Conversions.ToString(8 + num3) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(8 + num3) + ":" + array[19] + Conversions.ToString(8 + num3) }, null, null, null), null, "VerticalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(8 + num3) + ":" + array[19] + Conversions.ToString(8 + num3) }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(8 + num3) + ":" + array[19] + Conversions.ToString(8 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Calibri" }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(8 + num3) + ":" + array[19] + Conversions.ToString(8 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 6 }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(8 + num3) + ":" + array[19] + Conversions.ToString(8 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
					}
					num8++;
				}
				while (num8 <= 19);
				num2 = 9 + num3;
				DateTime dateTime = new DateTime(datHereBegin.Year, datHereBegin.Month, datHereBegin.Day, 0, 0, 0);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) + ":" + array[19] + Conversions.ToString(num2 + num) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) + ":" + array[19] + Conversions.ToString(num2 + num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Calibri" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) + ":" + array[19] + Conversions.ToString(num2 + num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 7 }, null, null, OptimisticSet: false, RValueBase: true);
				do
				{
					DataRow[] array12 = dataTable.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("employee_code = ", dataRow["code"]), " AND date_day = '"), Strings.Format(dateTime, "MM/dd/yyyy")), "'")), "date_day ASC");
					foreach (DataRow dataRow2 in array12)
					{
						if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), "", TextCompare: false))
						{
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Strings.RTrim(Conversions.ToString(dataRow2["destination_name"])) }, null, null, OptimisticSet: false, RValueBase: true);
						}
						else if (!Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), Strings.RTrim(Conversions.ToString(dataRow2["destination_name"])), TextCompare: false))
						{
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { "Multiple" }, null, null, OptimisticSet: false, RValueBase: true);
						}
						if (Operators.ConditionalCompareObjectEqual(dataRow2["basic_mode"], "Y", TextCompare: false))
						{
							num5 = ((!Operators.ConditionalCompareObjectEqual(dataRow2["trip_type_code"], 1, TextCompare: false)) ? Conversions.ToDecimal(Operators.MultiplyObject(dataRow2["salary"], dataRow2["no_work"])) : Conversions.ToDecimal(Operators.MultiplyObject(dataRow2["salary"], Operators.DivideObject(dataRow2["present"], 8))));
							object left = dataRow2["trip_type_code"];
							if (Operators.ConditionalCompareObjectEqual(left, 1, TextCompare: false))
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), num5) }, null, null, OptimisticSet: false, RValueBase: true);
							}
							else if (Operators.ConditionalCompareObjectEqual(left, 2, TextCompare: false))
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[4] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[4] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), num5) }, null, null, OptimisticSet: false, RValueBase: true);
							}
							else if (Operators.ConditionalCompareObjectEqual(left, 3, TextCompare: false))
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[5] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[5] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), num5) }, null, null, OptimisticSet: false, RValueBase: true);
							}
							else if (Operators.ConditionalCompareObjectEqual(left, 4, TextCompare: false))
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[6] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[6] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), num5) }, null, null, OptimisticSet: false, RValueBase: true);
							}
							else if (Operators.ConditionalCompareObjectEqual(left, 5, TextCompare: false))
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[7] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[7] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), num5) }, null, null, OptimisticSet: false, RValueBase: true);
							}
							continue;
						}
						if (Operators.ConditionalCompareObjectEqual(dataRow2["basic_mode"], "N", TextCompare: false))
						{
							num5 = ((!Operators.ConditionalCompareObjectEqual(dataRow2["trip_type_code"], 1, TextCompare: false)) ? Conversions.ToDecimal(Operators.MultiplyObject(dataRow2["salary"], dataRow2["no_work"])) : Conversions.ToDecimal(Operators.MultiplyObject(dataRow2["salary"], Operators.DivideObject(dataRow2["present"], 8))));
							object left2 = dataRow2["trip_type_code"];
							if (Operators.ConditionalCompareObjectEqual(left2, 1, TextCompare: false))
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[13] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[13] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), num5) }, null, null, OptimisticSet: false, RValueBase: true);
							}
							else if (Operators.ConditionalCompareObjectEqual(left2, 2, TextCompare: false))
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[9] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[9] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), num5) }, null, null, OptimisticSet: false, RValueBase: true);
							}
							else if (Operators.ConditionalCompareObjectEqual(left2, 3, TextCompare: false))
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), num5) }, null, null, OptimisticSet: false, RValueBase: true);
							}
							else if (Operators.ConditionalCompareObjectEqual(left2, 4, TextCompare: false))
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[11] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[11] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), num5) }, null, null, OptimisticSet: false, RValueBase: true);
							}
							else if (Operators.ConditionalCompareObjectEqual(left2, 5, TextCompare: false))
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[12] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[12] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), num5) }, null, null, OptimisticSet: false, RValueBase: true);
							}
							continue;
						}
						object left3 = dataRow2["trip_type_code"];
						if (Operators.ConditionalCompareObjectEqual(left3, 1, TextCompare: false))
						{
							num6 = Conversions.ToDecimal(Operators.DivideObject(dataRow2["present"], 8));
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[14] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[14] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), num6) }, null, null, OptimisticSet: false, RValueBase: true);
						}
						else if (Operators.ConditionalCompareObjectEqual(left3, 4, TextCompare: false))
						{
							num6 = Conversions.ToDecimal(Operators.DivideObject(dataRow2["present"], 8));
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[15] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[15] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), num6) }, null, null, OptimisticSet: false, RValueBase: true);
						}
						else if (Operators.ConditionalCompareObjectEqual(left3, 33, TextCompare: false))
						{
							num6 = Conversions.ToDecimal(Operators.DivideObject(dataRow2["present"], 8));
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[16] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[16] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), num6) }, null, null, OptimisticSet: false, RValueBase: true);
						}
						else if (Operators.ConditionalCompareObjectEqual(left3, 9, TextCompare: false))
						{
							num7 = Conversions.ToDecimal(dataRow2["present"]);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[17] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[17] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), num7) }, null, null, OptimisticSet: false, RValueBase: true);
						}
						else if (Operators.ConditionalCompareObjectEqual(left3, 17, TextCompare: false))
						{
							num7 = Conversions.ToDecimal(dataRow2["present"]);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[18] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[18] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), num7) }, null, null, OptimisticSet: false, RValueBase: true);
						}
						else if (Operators.ConditionalCompareObjectEqual(left3, 25, TextCompare: false))
						{
							num7 = Conversions.ToDecimal(dataRow2["present"]);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[19] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[19] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), num7) }, null, null, OptimisticSet: false, RValueBase: true);
						}
					}
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Strings.Format(dateTime, "MM/dd") }, null, null, OptimisticSet: false, RValueBase: true);
					text2 = Conversions.ToString(unchecked((int)dateTime.DayOfWeek));
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { array5[Conversions.ToInteger(text2)] }, null, null, OptimisticSet: false, RValueBase: true);
					string left4 = array5[Conversions.ToInteger(text2)];
					if (Operators.CompareString(left4, "Sat", TextCompare: false) == 0 || Operators.CompareString(left4, "Sun", TextCompare: false) == 0)
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num2) }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 19 }, null, null, OptimisticSet: false, RValueBase: true);
					}
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) + ":" + array[19] + Conversions.ToString(num2) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					num2++;
					dateTime = dateTime.AddDays(1.0);
				}
				while (DateTime.Compare(dateTime, datHereEnd) <= 0);
				object instance4 = NewLateBinding.LateGet(objectValue3, null, "Rows", array9 = new object[1] { num2 }, null, null, array11 = new bool[1] { true });
				if (array11[0])
				{
					num2 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array9[0]), typeof(int));
				}
				NewLateBinding.LateSetComplex(instance4, null, "RowHeight", new object[1] { 4 }, null, null, OptimisticSet: false, RValueBase: true);
				num2++;
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) + ":" + array[19] + Conversions.ToString(num2) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2 + 1) + ":" + array[19] + Conversions.ToString(num2 + 1) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) + ":" + array[1] + Conversions.ToString(num2 + 1) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num2) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlLeft }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { "I CERTIFY on my honor that the above is true and correct report of number of hours of work performed, record of which was made daily at the time of arrival and at departure from office." }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Calibri" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
				num2 += 2;
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(num2) + ":" + array[17] + Conversions.ToString(num2) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				num2++;
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) + ":" + array[19] + Conversions.ToString(num2) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { "SIGNATURE" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Calibri" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2 + 1) + ":" + array[19] + Conversions.ToString(num2 + 1) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Rows", new object[1] { num2 + 1 }, null, null, null), null, "RowHeight", new object[1] { 4 }, null, null, OptimisticSet: false, RValueBase: true);
				num4++;
				prbProgress.Value = num4;
			}
			pnlProgressBar.Visible = false;
			ccTextBox ccTextBox2;
			NewLateBinding.LateCall(objectValue2, null, "SaveAs", array9 = new object[1] { (ccTextBox2 = txtFilePath).Text }, null, null, array11 = new bool[1] { true }, IgnoreReturn: true);
			if (array11[0])
			{
				ccTextBox2.Text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array9[0]), typeof(string));
			}
			objectValue3 = null;
			objectValue2 = null;
			NewLateBinding.LateCall(objectValue, null, "Quit", new object[0], null, null, null, IgnoreReturn: true);
			objectValue = null;
			GC.Collect();
		}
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
		sqlCommand.CommandText = "SELECT Off_Payroll_Trip.ref_code, period_month, date_day, ROW_NUMBER() OVER (PARTITION BY Off_Payroll_Trip.ref_code,  period_month, date_day ORDER BY salary DESC) AS ranking_code, trip_code, Trip_Type_Rate.alias AS trip_name, destination_code, Destination.name AS destination_name, trip_type_code, Trip_Type.name AS trip_type_name, salary, eemr, cola, mwe, no_work FROM Off_Payroll_Trip INNER JOIN Off_Payroll ON Off_Payroll_Trip.ref_code = Off_Payroll.ref_code INNER JOIN Trip_Type_Rate ON Off_Payroll_Trip.trip_code = Trip_Type_Rate.code INNER JOIN Trip_Type ON Off_Payroll_Trip.trip_type_code = Trip_Type.code INNER JOIN Destination ON Off_Payroll_Trip.destination_code = Destination.code WHERE Off_Payroll.employee_code = " + Conversions.ToString(intEmployeeCode) + " AND Off_Payroll_Trip.trip_type_code <> 1 AND date_day BETWEEN '" + Conversions.ToString(datBeginCoverage) + "' AND '" + Conversions.ToString(datEndCoverage) + "'";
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
		sqlCommand.CommandText = "SELECT Off_Payroll_Trip.ref_code, period_month, date_day, ROW_NUMBER() OVER (PARTITION BY Off_Payroll_Trip.ref_code,  period_month, date_day ORDER BY salary DESC) AS ranking_code, trip_code, Trip_Type_Rate.alias AS trip_name, destination_code, Destination.name AS destination_name, trip_type_code, Trip_Type.name AS trip_type_name, salary, eemr, cola, mwe, present FROM Off_Payroll_Trip INNER JOIN Off_Payroll ON Off_Payroll_Trip.ref_code = Off_Payroll.ref_code INNER JOIN Trip_Type_Rate ON Off_Payroll_Trip.trip_code = Trip_Type_Rate.code INNER JOIN Trip_Type ON Off_Payroll_Trip.trip_type_code = Trip_Type.code INNER JOIN Destination ON Off_Payroll_Trip.destination_code = Destination.code WHERE Off_Payroll.employee_code = " + Conversions.ToString(intEmployeeCode) + " AND Off_Payroll_Trip.trip_type_code = 1 AND date_day BETWEEN '" + Conversions.ToString(datBeginCoverage) + "' AND '" + Conversions.ToString(datEndCoverage) + "'";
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
		sqlCommand.CommandText = "SELECT Off_Payroll_Attendance.ref_code, period_month, date_day, day_type_code, present FROM Off_Payroll_Attendance INNER JOIN Off_Payroll ON Off_Payroll_Attendance.ref_code = Off_Payroll.ref_code WHERE Off_Payroll.employee_code = " + Conversions.ToString(intEmployeeCode) + " AND date_day BETWEEN '" + Conversions.ToString(datBeginCoverage) + "' AND '" + Conversions.ToString(datEndCoverage) + "'";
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
			ExcelTripDTR(datSetBegin, datSetEnd);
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
		if (optExcelFormat.Checked | optATMBPIExcelFormat.Checked)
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
			sdlgFile.FileName = "OFFPAYSLIPSUMMARY_" + lblFormNumber.Text.Trim() + ".xls";
			if (sdlgFile.ShowDialog() == DialogResult.OK)
			{
				new FileInfo(sdlgFile.FileName);
				txtFilePath.Text = sdlgFile.FileName;
			}
		}
		else if (optExcelTrip.Checked)
		{
			sdlgFile.FileName = "TRIP_" + lblFormNumber.Text.Trim() + ".xls";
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

	private void chk13thMonth_CheckedChanged(object sender, EventArgs e)
	{
		if (chk13thMonth.Checked)
		{
			chkNo13thMonthPay.Enabled = false;
		}
		else
		{
			chkNo13thMonthPay.Enabled = true;
		}
	}

	private void chkNo13thMonthPay_CheckedChanged(object sender, EventArgs e)
	{
		if (chkNo13thMonthPay.Checked)
		{
			chk13thMonth.Enabled = false;
		}
		else
		{
			chk13thMonth.Enabled = true;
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
		lblCodeData.Text = Strings.Format(RuntimeHelpers.GetObjectValue(cmbEmployee.SelectedValue), "####");
	}

	private void cmbDepartment_SelectedValueChanged(object sender, EventArgs e)
	{
		ComboBox o = cmbEmployee;
		modFunctions.FillEmployedDepartmentGroupingCombo("Employee", ref o, datSetBegin, datSetEnd, Conversions.ToInteger(cmbDepartment.SelectedValue), Conversions.ToInteger(cmbGrouping.SelectedValue), strSalaryType, "U");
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
		modFunctions.FillEmployedDepartmentGroupingCombo("Employee", ref o, datSetBegin, datSetEnd, Conversions.ToInteger(cmbDepartment.SelectedValue), Conversions.ToInteger(cmbGrouping.SelectedValue), strSalaryType, "U");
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
				chk13thMonth.Checked = false;
				sqlConnection.Open();
				sqlCommand.Connection = sqlConnection;
				sqlCommand.CommandText = "SELECT * FROM Off_Payslip WHERE payslip_no = " + modVariable.strShareSearchCodeNumber;
				SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					lblFormNumber.Text = Conversions.ToString(sqlDataReader.GetValue(0));
					dtpClaimDate.Value = Conversions.ToDate(Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(1)), "MM/dd/yyyy"));
					datSetBegin = Conversions.ToDate(Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(2)), "MM/dd/yyyy"));
					datSetEnd = Conversions.ToDate(Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(3)), "MM/dd/yyyy"));
					txtUpperRemark.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(4)));
					intGlobeTaxPeriodMonth = Conversions.ToInteger(sqlDataReader.GetValue(5));
					intGlobeTaxPeriodYear = Conversions.ToInteger(sqlDataReader.GetValue(6));
					datGlobeTaxStartPeriod = Conversions.ToDate(Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(7)), "MM/dd/yyyy"));
					datGlobeTaxEndPeriod = Conversions.ToDate(Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(8)), "MM/dd/yyyy"));
					strSalaryType = Conversions.ToString(sqlDataReader.GetValue(9));
					strRangeType = Conversions.ToString(sqlDataReader.GetValue(10));
					object value = sqlDataReader.GetValue(11);
					if (Operators.ConditionalCompareObjectEqual(value, "Y", TextCompare: false))
					{
						chk13thMonth.Checked = true;
						blnGlobeCheck13thMonth = true;
					}
					else if (Operators.ConditionalCompareObjectEqual(value, "N", TextCompare: false))
					{
						chk13thMonth.Checked = false;
						blnGlobeCheck13thMonth = false;
					}
					object value2 = sqlDataReader.GetValue(12);
					if (Operators.ConditionalCompareObjectEqual(value2, "Y", TextCompare: false))
					{
						blnGlobeCheckWeekTax = true;
					}
					else if (Operators.ConditionalCompareObjectEqual(value2, "N", TextCompare: false))
					{
						blnGlobeCheckWeekTax = false;
					}
					object value3 = sqlDataReader.GetValue(13);
					if (Operators.ConditionalCompareObjectEqual(value3, "Y", TextCompare: false))
					{
						blnGlobeCheckSemiTax = true;
					}
					else if (Operators.ConditionalCompareObjectEqual(value3, "N", TextCompare: false))
					{
						blnGlobeCheckSemiTax = false;
					}
					object value4 = sqlDataReader.GetValue(14);
					if (Operators.ConditionalCompareObjectEqual(value4, "Y", TextCompare: false))
					{
						chkNo13thMonthPay.Checked = true;
						blnGlobeNo13thMonth = true;
					}
					else if (Operators.ConditionalCompareObjectEqual(value4, "N", TextCompare: false))
					{
						chkNo13thMonthPay.Checked = false;
						blnGlobeNo13thMonth = false;
					}
					txtRemark.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(15)));
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(20))))
					{
						lblUpdateDate.Text = "";
					}
					else
					{
						lblUpdateDate.Text = "UD " + Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(20)), "MM/dd/yyyy hh:mm:ss");
					}
				}
				sqlDataReader.Close();
				sqlConnection.Close();
				lblDateSet.Text = Strings.Format(datSetBegin, "MMMM dd, yyyy") + " - " + Strings.Format(datSetEnd, "MMMM dd, yyyy");
				if (intGlobeTaxPeriodMonth == 12)
				{
					if (DateTime.Compare(datSetEnd, datGlobeTaxEndPeriod) < 0)
					{
						chk13thMonth.Enabled = true;
					}
					else
					{
						chk13thMonth.Enabled = false;
					}
				}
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
				else
				{
					lblSalaryTypeData.Text = "Per Day";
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
				modFunctions.FillEmployedDepartmentGroupingCombo("Employee", ref o, datSetBegin, datSetEnd, Conversions.ToInteger(cmbDepartment.SelectedValue), Conversions.ToInteger(cmbGrouping.SelectedValue), strSalaryType, "U");
				cmbEmployee = o;
				RefreshButton();
				PayslipAdvanceGridDelete();
				PayslipAdvanceGridFill(Conversions.ToDouble(lblFormNumber.Text));
				picLock.Visible = false;
				if (modFunctions.DetermineUnofficialPayrollPost(intGlobeTaxPeriodYear, intGlobeTaxPeriodMonth))
				{
					picLock.Visible = true;
					btnUpdate.Enabled = false;
					btnVoid.Enabled = false;
				}
				if (DateTime.Compare(datSetEnd, datGlobeTaxEndPeriod) > 0)
				{
					if (intGlobeTaxPeriodMonth == 12)
					{
						if (modFunctions.DetermineUnofficialPayrollPost(intGlobeTaxPeriodYear + 1, 1))
						{
							picLock.Visible = true;
							btnUpdate.Enabled = false;
							btnVoid.Enabled = false;
						}
					}
					else if (modFunctions.DetermineUnofficialPayrollPost(intGlobeTaxPeriodYear, intGlobeTaxPeriodMonth + 1))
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
		if (intGlobeTaxPeriodMonth == 12)
		{
			if (DateTime.Compare(datSetEnd, datGlobeTaxEndPeriod) < 0)
			{
				chk13thMonth.Enabled = true;
				chk13thMonth.Checked = false;
			}
			else
			{
				chk13thMonth.Enabled = false;
				chk13thMonth.Checked = false;
			}
		}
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
		else
		{
			lblSalaryTypeData.Text = "Per Day";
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
		modFunctions.FillEmployedDepartmentGroupingCombo("Employee", ref o, datSetBegin, datSetEnd, Conversions.ToInteger(cmbDepartment.SelectedValue), Conversions.ToInteger(cmbGrouping.SelectedValue), strSalaryType, "U");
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
		strTripFeatureON = modFunctions.GetCompanyFeatureTrip();
		strSourceRate = modFunctions.GetCompanySourceRate();
	}

	private void optHalf_CheckedChanged(object sender, EventArgs e)
	{
		if (optHalf.Checked)
		{
			grpFile.Enabled = false;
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

	private void optExcelTrip_CheckedChanged(object sender, EventArgs e)
	{
		if (optExcelTrip.Checked)
		{
			grpFile.Enabled = true;
			grpRemark.Enabled = false;
		}
	}

	private void optVertical_CheckedChanged(object sender, EventArgs e)
	{
		if (optHalf.Checked)
		{
			grpFile.Enabled = false;
			grpRemark.Enabled = true;
		}
	}

	private void optVertical2C_CheckedChanged(object sender, EventArgs e)
	{
		if (optHalf.Checked)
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
