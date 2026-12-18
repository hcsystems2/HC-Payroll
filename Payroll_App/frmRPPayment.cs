using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Payroll_App.My;

namespace Payroll_App;

[DesignerGenerated]
public class frmRPPayment : frmOK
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
	[AccessedThroughProperty("pnlType")]
	private Panel _pnlType;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFilePath")]
	private Label _lblFilePath;

	[CompilerGenerated]
	[AccessedThroughProperty("txtFilePath")]
	private ccTextBox _txtFilePath;

	[CompilerGenerated]
	[AccessedThroughProperty("btnSVPath")]
	private Button _btnSVPath;

	[CompilerGenerated]
	[AccessedThroughProperty("grpType")]
	private GroupBox _grpType;

	[CompilerGenerated]
	[AccessedThroughProperty("optLoan")]
	private RadioButton _optLoan;

	[CompilerGenerated]
	[AccessedThroughProperty("optWithheldTax")]
	private RadioButton _optWithheldTax;

	[CompilerGenerated]
	[AccessedThroughProperty("optContribution")]
	private RadioButton _optContribution;

	[CompilerGenerated]
	[AccessedThroughProperty("sdlgFile")]
	private SaveFileDialog _sdlgFile;

	[CompilerGenerated]
	[AccessedThroughProperty("opt1604CF")]
	private RadioButton _opt1604CF;

	[CompilerGenerated]
	[AccessedThroughProperty("grpName")]
	private GroupBox _grpName;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNoofSheets")]
	private ccTextBox _txtNoofSheets;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNoofSheet")]
	private Label _lblNoofSheet;

	[CompilerGenerated]
	[AccessedThroughProperty("optContributionPaymentList")]
	private RadioButton _optContributionPaymentList;

	[CompilerGenerated]
	[AccessedThroughProperty("optContributionIndividual")]
	private RadioButton _optContributionIndividual;

	[CompilerGenerated]
	[AccessedThroughProperty("optContributionIndividualDate")]
	private RadioButton _optContributionIndividualDate;

	[CompilerGenerated]
	[AccessedThroughProperty("grpDetail")]
	private GroupBox _grpDetail;

	[CompilerGenerated]
	[AccessedThroughProperty("optEE")]
	private RadioButton _optEE;

	[CompilerGenerated]
	[AccessedThroughProperty("optEEplusER")]
	private RadioButton _optEEplusER;

	[CompilerGenerated]
	[AccessedThroughProperty("optContributionIndividualStyle2")]
	private RadioButton _optContributionIndividualStyle2;

	[CompilerGenerated]
	[AccessedThroughProperty("optWithheldTaxStyle2")]
	private RadioButton _optWithheldTaxStyle2;

	[CompilerGenerated]
	[AccessedThroughProperty("optSSSLoan")]
	private RadioButton _optSSSLoan;

	[CompilerGenerated]
	[AccessedThroughProperty("optPagibigLoan")]
	private RadioButton _optPagibigLoan;

	[CompilerGenerated]
	[AccessedThroughProperty("optPhilhealth")]
	private RadioButton _optPhilhealth;

	[CompilerGenerated]
	[AccessedThroughProperty("optSSS")]
	private RadioButton _optSSS;

	[CompilerGenerated]
	[AccessedThroughProperty("optPagibig")]
	private RadioButton _optPagibig;

	[CompilerGenerated]
	[AccessedThroughProperty("optER")]
	private RadioButton _optER;

	[CompilerGenerated]
	[AccessedThroughProperty("optEEandER")]
	private RadioButton _optEEandER;

	private bool blnPass;

	private decimal[] arrPagibig;

	private decimal[] arrPhilhealth;

	private decimal[] arrSSS;

	private decimal[] arrWithheld;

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

	private string strLeaveYESBasicInclude;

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

	private DateTime datGlobeBeginCalendarYear;

	private DateTime datGlobeEndCalendarYear;

	private int intGlobeSelectedPeriodMonth;

	private int intGlobeSelectedPeriodYear;

	private DateTime datGlobeGetStartingYearFromCheckPeriod;

	private string strTripFeatureON;

	private SqlDataAdapter myMonthDAGrid;

	private DataSet myMonthDSGrid;

	private SqlDataAdapter myPaymentDAGrid;

	private DataSet myPaymentDSGrid;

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

	internal virtual RadioButton optLoan
	{
		[CompilerGenerated]
		get
		{
			return _optLoan;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = opt1604CF_CheckedChanged;
			RadioButton radioButton = _optLoan;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optLoan = value;
			radioButton = _optLoan;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optWithheldTax
	{
		[CompilerGenerated]
		get
		{
			return _optWithheldTax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = opt1604CF_CheckedChanged;
			RadioButton radioButton = _optWithheldTax;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optWithheldTax = value;
			radioButton = _optWithheldTax;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optContribution
	{
		[CompilerGenerated]
		get
		{
			return _optContribution;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = opt1604CF_CheckedChanged;
			RadioButton radioButton = _optContribution;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optContribution = value;
			radioButton = _optContribution;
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

	internal virtual RadioButton opt1604CF
	{
		[CompilerGenerated]
		get
		{
			return _opt1604CF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = opt1604CF_CheckedChanged;
			RadioButton radioButton = _opt1604CF;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_opt1604CF = value;
			radioButton = _opt1604CF;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpName
	{
		[CompilerGenerated]
		get
		{
			return _grpName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpName = value;
		}
	}

	internal virtual ccTextBox txtNoofSheets
	{
		[CompilerGenerated]
		get
		{
			return _txtNoofSheets;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNoofSheets = value;
		}
	}

	internal virtual Label lblNoofSheet
	{
		[CompilerGenerated]
		get
		{
			return _lblNoofSheet;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNoofSheet = value;
		}
	}

	internal virtual RadioButton optContributionPaymentList
	{
		[CompilerGenerated]
		get
		{
			return _optContributionPaymentList;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = opt1604CF_CheckedChanged;
			RadioButton radioButton = _optContributionPaymentList;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optContributionPaymentList = value;
			radioButton = _optContributionPaymentList;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optContributionIndividual
	{
		[CompilerGenerated]
		get
		{
			return _optContributionIndividual;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = opt1604CF_CheckedChanged;
			RadioButton radioButton = _optContributionIndividual;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optContributionIndividual = value;
			radioButton = _optContributionIndividual;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optContributionIndividualDate
	{
		[CompilerGenerated]
		get
		{
			return _optContributionIndividualDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = opt1604CF_CheckedChanged;
			RadioButton radioButton = _optContributionIndividualDate;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optContributionIndividualDate = value;
			radioButton = _optContributionIndividualDate;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpDetail
	{
		[CompilerGenerated]
		get
		{
			return _grpDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpDetail = value;
		}
	}

	internal virtual RadioButton optEE
	{
		[CompilerGenerated]
		get
		{
			return _optEE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optEE = value;
		}
	}

	internal virtual RadioButton optEEplusER
	{
		[CompilerGenerated]
		get
		{
			return _optEEplusER;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optEEplusER = value;
		}
	}

	internal virtual RadioButton optContributionIndividualStyle2
	{
		[CompilerGenerated]
		get
		{
			return _optContributionIndividualStyle2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = opt1604CF_CheckedChanged;
			RadioButton radioButton = _optContributionIndividualStyle2;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optContributionIndividualStyle2 = value;
			radioButton = _optContributionIndividualStyle2;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optWithheldTaxStyle2
	{
		[CompilerGenerated]
		get
		{
			return _optWithheldTaxStyle2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = opt1604CF_CheckedChanged;
			RadioButton radioButton = _optWithheldTaxStyle2;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optWithheldTaxStyle2 = value;
			radioButton = _optWithheldTaxStyle2;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optSSSLoan
	{
		[CompilerGenerated]
		get
		{
			return _optSSSLoan;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = opt1604CF_CheckedChanged;
			RadioButton radioButton = _optSSSLoan;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optSSSLoan = value;
			radioButton = _optSSSLoan;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optPagibigLoan
	{
		[CompilerGenerated]
		get
		{
			return _optPagibigLoan;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = opt1604CF_CheckedChanged;
			RadioButton radioButton = _optPagibigLoan;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optPagibigLoan = value;
			radioButton = _optPagibigLoan;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optPhilhealth
	{
		[CompilerGenerated]
		get
		{
			return _optPhilhealth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = opt1604CF_CheckedChanged;
			RadioButton radioButton = _optPhilhealth;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optPhilhealth = value;
			radioButton = _optPhilhealth;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optSSS
	{
		[CompilerGenerated]
		get
		{
			return _optSSS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = opt1604CF_CheckedChanged;
			RadioButton radioButton = _optSSS;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optSSS = value;
			radioButton = _optSSS;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optPagibig
	{
		[CompilerGenerated]
		get
		{
			return _optPagibig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = opt1604CF_CheckedChanged;
			RadioButton radioButton = _optPagibig;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optPagibig = value;
			radioButton = _optPagibig;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optER
	{
		[CompilerGenerated]
		get
		{
			return _optER;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optER = value;
		}
	}

	internal virtual RadioButton optEEandER
	{
		[CompilerGenerated]
		get
		{
			return _optEEandER;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optEEandER = value;
		}
	}

	public frmRPPayment()
	{
		Load += frmRPPayment_Load;
		arrPagibig = new decimal[13];
		arrPhilhealth = new decimal[13];
		arrSSS = new decimal[13];
		arrWithheld = new decimal[13];
		decGlobeEmploymentAmount = 0m;
		decGlobePrintedFor13thMonth = 0m;
		intGlobeAnnualEmployeeEmploymentCalendarYearDays = 0;
		strLeaveYESBasicInclude = "";
		decGlobeClaimTaxWithheld = 0m;
		blnGlobeTaxDue = false;
		decGlobeOtherBenefitMax = 0m;
		decGlobeAlphaAddTOtherBenefit = 0m;
		decGlobeAlphaAddTDeMinimis = 0m;
		intGlobeAlphaSelectedYear = 0;
		strGlobeEmployerTIN = "";
		strGlobeEmployerTINExtra = "";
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
		this._pnlData = new System.Windows.Forms.Panel();
		this._nudOtherYear = new Payroll_App.ccNumericUpDown();
		this._lblYear = new System.Windows.Forms.Label();
		this._nudOtherMonth = new Payroll_App.ccNumericUpDown();
		this._lblDeMinimisBenefit = new System.Windows.Forms.Label();
		this._lblDateRangeData = new System.Windows.Forms.Label();
		this._lblPeriod = new System.Windows.Forms.Label();
		this._pnlType = new System.Windows.Forms.Panel();
		this._grpType = new System.Windows.Forms.GroupBox();
		this._optWithheldTaxStyle2 = new System.Windows.Forms.RadioButton();
		this._optSSSLoan = new System.Windows.Forms.RadioButton();
		this._optPagibigLoan = new System.Windows.Forms.RadioButton();
		this._optPhilhealth = new System.Windows.Forms.RadioButton();
		this._optSSS = new System.Windows.Forms.RadioButton();
		this._optPagibig = new System.Windows.Forms.RadioButton();
		this._optContributionIndividualStyle2 = new System.Windows.Forms.RadioButton();
		this._optContributionIndividualDate = new System.Windows.Forms.RadioButton();
		this._optContributionIndividual = new System.Windows.Forms.RadioButton();
		this._optContributionPaymentList = new System.Windows.Forms.RadioButton();
		this._opt1604CF = new System.Windows.Forms.RadioButton();
		this._optLoan = new System.Windows.Forms.RadioButton();
		this._optWithheldTax = new System.Windows.Forms.RadioButton();
		this._optContribution = new System.Windows.Forms.RadioButton();
		this._grpDetail = new System.Windows.Forms.GroupBox();
		this._optEEandER = new System.Windows.Forms.RadioButton();
		this._optER = new System.Windows.Forms.RadioButton();
		this._optEE = new System.Windows.Forms.RadioButton();
		this._optEEplusER = new System.Windows.Forms.RadioButton();
		this._grpName = new System.Windows.Forms.GroupBox();
		this._lblNoofSheet = new System.Windows.Forms.Label();
		this._btnSVPath = new System.Windows.Forms.Button();
		this._txtFilePath = new Payroll_App.ccTextBox();
		this._lblFilePath = new System.Windows.Forms.Label();
		this._txtNoofSheets = new Payroll_App.ccTextBox();
		this._sdlgFile = new System.Windows.Forms.SaveFileDialog();
		this._pnlData.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._nudOtherYear).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._nudOtherMonth).BeginInit();
		this._pnlType.SuspendLayout();
		this._grpType.SuspendLayout();
		this._grpDetail.SuspendLayout();
		this._grpName.SuspendLayout();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(865, 264);
		this.btnOK.Margin = new System.Windows.Forms.Padding(4);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(921, 13);
		this.btnClose.Margin = new System.Windows.Forms.Padding(4);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(891, 13);
		this.btnMinimize.Margin = new System.Windows.Forms.Padding(4);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Margin = new System.Windows.Forms.Padding(4);
		this.btnTitle.Size = new System.Drawing.Size(871, 25);
		this.btnTitle.Text = " REPORT - PAYMENT";
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._nudOtherYear);
		this._pnlData.Controls.Add(this._lblYear);
		this._pnlData.Location = new System.Drawing.Point(689, 27);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(104, 60);
		this._pnlData.TabIndex = 1;
		this._nudOtherYear.ForeColor = System.Drawing.Color.Black;
		this._nudOtherYear.Location = new System.Drawing.Point(19, 28);
		this._nudOtherYear.Maximum = new decimal(new int[4] { 2050, 0, 0, 0 });
		this._nudOtherYear.Minimum = new decimal(new int[4] { 2016, 0, 0, 0 });
		this._nudOtherYear.Name = "nudOtherYear";
		this._nudOtherYear.Size = new System.Drawing.Size(61, 20);
		this._nudOtherYear.TabIndex = 0;
		this._nudOtherYear.Value = new decimal(new int[4] { 2050, 0, 0, 0 });
		this._lblYear.AutoSize = true;
		this._lblYear.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblYear.ForeColor = System.Drawing.Color.Black;
		this._lblYear.Location = new System.Drawing.Point(16, 10);
		this._lblYear.Name = "lblYear";
		this._lblYear.Size = new System.Drawing.Size(70, 15);
		this._lblYear.TabIndex = 90;
		this._lblYear.Text = "Period Year";
		this._nudOtherMonth.Enabled = false;
		this._nudOtherMonth.ForeColor = System.Drawing.Color.Black;
		this._nudOtherMonth.Location = new System.Drawing.Point(101, 245);
		this._nudOtherMonth.Maximum = new decimal(new int[4] { 12, 0, 0, 0 });
		this._nudOtherMonth.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this._nudOtherMonth.Name = "nudOtherMonth";
		this._nudOtherMonth.Size = new System.Drawing.Size(36, 20);
		this._nudOtherMonth.TabIndex = 1;
		this._nudOtherMonth.Value = new decimal(new int[4] { 12, 0, 0, 0 });
		this._nudOtherMonth.Visible = false;
		this._lblDeMinimisBenefit.BackColor = System.Drawing.Color.Transparent;
		this._lblDeMinimisBenefit.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDeMinimisBenefit.ForeColor = System.Drawing.Color.Black;
		this._lblDeMinimisBenefit.Location = new System.Drawing.Point(12, 268);
		this._lblDeMinimisBenefit.Name = "lblDeMinimisBenefit";
		this._lblDeMinimisBenefit.Size = new System.Drawing.Size(265, 16);
		this._lblDeMinimisBenefit.TabIndex = 102;
		this._lblDeMinimisBenefit.Text = "Date Range";
		this._lblDeMinimisBenefit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblDeMinimisBenefit.Visible = false;
		this._lblDateRangeData.BackColor = System.Drawing.Color.White;
		this._lblDateRangeData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblDateRangeData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDateRangeData.ForeColor = System.Drawing.Color.Black;
		this._lblDateRangeData.Location = new System.Drawing.Point(12, 288);
		this._lblDateRangeData.Name = "lblDateRangeData";
		this._lblDateRangeData.Size = new System.Drawing.Size(265, 23);
		this._lblDateRangeData.TabIndex = 91;
		this._lblDateRangeData.Text = "NEW";
		this._lblDateRangeData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblDateRangeData.Visible = false;
		this._lblPeriod.AutoSize = true;
		this._lblPeriod.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPeriod.ForeColor = System.Drawing.Color.Black;
		this._lblPeriod.Location = new System.Drawing.Point(12, 247);
		this._lblPeriod.Name = "lblPeriod";
		this._lblPeriod.Size = new System.Drawing.Size(83, 15);
		this._lblPeriod.TabIndex = 88;
		this._lblPeriod.Text = "Period Month";
		this._lblPeriod.Visible = false;
		this._pnlType.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlType.Controls.Add(this._pnlData);
		this._pnlType.Controls.Add(this._grpType);
		this._pnlType.Controls.Add(this._grpDetail);
		this._pnlType.Controls.Add(this._grpName);
		this._pnlType.Location = new System.Drawing.Point(15, 46);
		this._pnlType.Name = "pnlType";
		this._pnlType.Size = new System.Drawing.Size(930, 210);
		this._pnlType.TabIndex = 0;
		this._grpType.Controls.Add(this._optWithheldTaxStyle2);
		this._grpType.Controls.Add(this._optSSSLoan);
		this._grpType.Controls.Add(this._optPagibigLoan);
		this._grpType.Controls.Add(this._optPhilhealth);
		this._grpType.Controls.Add(this._optSSS);
		this._grpType.Controls.Add(this._optPagibig);
		this._grpType.Controls.Add(this._optContributionIndividualStyle2);
		this._grpType.Controls.Add(this._optContributionIndividualDate);
		this._grpType.Controls.Add(this._optContributionIndividual);
		this._grpType.Controls.Add(this._optContributionPaymentList);
		this._grpType.Controls.Add(this._opt1604CF);
		this._grpType.Controls.Add(this._optLoan);
		this._grpType.Controls.Add(this._optWithheldTax);
		this._grpType.Controls.Add(this._optContribution);
		this._grpType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._grpType.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpType.Location = new System.Drawing.Point(18, 3);
		this._grpType.Name = "grpType";
		this._grpType.Size = new System.Drawing.Size(517, 189);
		this._grpType.TabIndex = 0;
		this._grpType.TabStop = false;
		this._grpType.Text = "Type";
		this._optWithheldTaxStyle2.BackColor = System.Drawing.Color.Transparent;
		this._optWithheldTaxStyle2.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optWithheldTaxStyle2.ForeColor = System.Drawing.Color.Black;
		this._optWithheldTaxStyle2.Location = new System.Drawing.Point(241, 155);
		this._optWithheldTaxStyle2.Name = "optWithheldTaxStyle2";
		this._optWithheldTaxStyle2.Size = new System.Drawing.Size(240, 20);
		this._optWithheldTaxStyle2.TabIndex = 13;
		this._optWithheldTaxStyle2.Text = "Contribution Withheld Tax Individual";
		this._optWithheldTaxStyle2.UseVisualStyleBackColor = false;
		this._optSSSLoan.BackColor = System.Drawing.Color.Transparent;
		this._optSSSLoan.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optSSSLoan.ForeColor = System.Drawing.Color.Black;
		this._optSSSLoan.Location = new System.Drawing.Point(241, 133);
		this._optSSSLoan.Name = "optSSSLoan";
		this._optSSSLoan.Size = new System.Drawing.Size(240, 20);
		this._optSSSLoan.TabIndex = 12;
		this._optSSSLoan.Text = "Contribution SSS Loan Individual (Employee)";
		this._optSSSLoan.UseVisualStyleBackColor = false;
		this._optPagibigLoan.BackColor = System.Drawing.Color.Transparent;
		this._optPagibigLoan.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optPagibigLoan.ForeColor = System.Drawing.Color.Black;
		this._optPagibigLoan.Location = new System.Drawing.Point(241, 112);
		this._optPagibigLoan.Name = "optPagibigLoan";
		this._optPagibigLoan.Size = new System.Drawing.Size(249, 20);
		this._optPagibigLoan.TabIndex = 11;
		this._optPagibigLoan.Text = "Contribution Pagibig Loan Individual";
		this._optPagibigLoan.UseVisualStyleBackColor = false;
		this._optPhilhealth.BackColor = System.Drawing.Color.Transparent;
		this._optPhilhealth.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optPhilhealth.ForeColor = System.Drawing.Color.Black;
		this._optPhilhealth.Location = new System.Drawing.Point(241, 68);
		this._optPhilhealth.Name = "optPhilhealth";
		this._optPhilhealth.Size = new System.Drawing.Size(240, 20);
		this._optPhilhealth.TabIndex = 9;
		this._optPhilhealth.Text = "Contribution Philhealth Individual";
		this._optPhilhealth.UseVisualStyleBackColor = false;
		this._optSSS.BackColor = System.Drawing.Color.Transparent;
		this._optSSS.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optSSS.ForeColor = System.Drawing.Color.Black;
		this._optSSS.Location = new System.Drawing.Point(241, 90);
		this._optSSS.Name = "optSSS";
		this._optSSS.Size = new System.Drawing.Size(240, 20);
		this._optSSS.TabIndex = 10;
		this._optSSS.Text = "Contribution SSS Individual";
		this._optSSS.UseVisualStyleBackColor = false;
		this._optPagibig.BackColor = System.Drawing.Color.Transparent;
		this._optPagibig.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optPagibig.ForeColor = System.Drawing.Color.Black;
		this._optPagibig.Location = new System.Drawing.Point(241, 46);
		this._optPagibig.Name = "optPagibig";
		this._optPagibig.Size = new System.Drawing.Size(240, 20);
		this._optPagibig.TabIndex = 8;
		this._optPagibig.Text = "Contribution Pagibig Individual";
		this._optPagibig.UseVisualStyleBackColor = false;
		this._optContributionIndividualStyle2.BackColor = System.Drawing.Color.Transparent;
		this._optContributionIndividualStyle2.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optContributionIndividualStyle2.ForeColor = System.Drawing.Color.Black;
		this._optContributionIndividualStyle2.Location = new System.Drawing.Point(241, 24);
		this._optContributionIndividualStyle2.Name = "optContributionIndividualStyle2";
		this._optContributionIndividualStyle2.Size = new System.Drawing.Size(264, 20);
		this._optContributionIndividualStyle2.TabIndex = 7;
		this._optContributionIndividualStyle2.Text = "Contribution Individual (Employee) Style 2";
		this._optContributionIndividualStyle2.UseVisualStyleBackColor = false;
		this._optContributionIndividualDate.BackColor = System.Drawing.Color.Transparent;
		this._optContributionIndividualDate.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optContributionIndividualDate.ForeColor = System.Drawing.Color.Black;
		this._optContributionIndividualDate.Location = new System.Drawing.Point(15, 112);
		this._optContributionIndividualDate.Name = "optContributionIndividualDate";
		this._optContributionIndividualDate.Size = new System.Drawing.Size(228, 20);
		this._optContributionIndividualDate.TabIndex = 4;
		this._optContributionIndividualDate.Text = "Contribution Individual (Date)";
		this._optContributionIndividualDate.UseVisualStyleBackColor = false;
		this._optContributionIndividual.BackColor = System.Drawing.Color.Transparent;
		this._optContributionIndividual.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optContributionIndividual.ForeColor = System.Drawing.Color.Black;
		this._optContributionIndividual.Location = new System.Drawing.Point(15, 90);
		this._optContributionIndividual.Name = "optContributionIndividual";
		this._optContributionIndividual.Size = new System.Drawing.Size(228, 20);
		this._optContributionIndividual.TabIndex = 3;
		this._optContributionIndividual.Text = "Contribution Individual (Employee)";
		this._optContributionIndividual.UseVisualStyleBackColor = false;
		this._optContributionPaymentList.BackColor = System.Drawing.Color.Transparent;
		this._optContributionPaymentList.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optContributionPaymentList.ForeColor = System.Drawing.Color.Black;
		this._optContributionPaymentList.Location = new System.Drawing.Point(15, 68);
		this._optContributionPaymentList.Name = "optContributionPaymentList";
		this._optContributionPaymentList.Size = new System.Drawing.Size(189, 20);
		this._optContributionPaymentList.TabIndex = 2;
		this._optContributionPaymentList.Text = "Contribution Payment Detail List";
		this._optContributionPaymentList.UseVisualStyleBackColor = false;
		this._opt1604CF.BackColor = System.Drawing.Color.Transparent;
		this._opt1604CF.Checked = true;
		this._opt1604CF.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._opt1604CF.ForeColor = System.Drawing.Color.Black;
		this._opt1604CF.Location = new System.Drawing.Point(15, 24);
		this._opt1604CF.Name = "opt1604CF";
		this._opt1604CF.Size = new System.Drawing.Size(79, 20);
		this._opt1604CF.TabIndex = 0;
		this._opt1604CF.TabStop = true;
		this._opt1604CF.Text = "1604-CF";
		this._opt1604CF.UseVisualStyleBackColor = false;
		this._optLoan.BackColor = System.Drawing.Color.Transparent;
		this._optLoan.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optLoan.ForeColor = System.Drawing.Color.Black;
		this._optLoan.Location = new System.Drawing.Point(15, 133);
		this._optLoan.Name = "optLoan";
		this._optLoan.Size = new System.Drawing.Size(79, 20);
		this._optLoan.TabIndex = 5;
		this._optLoan.Text = "Loan";
		this._optLoan.UseVisualStyleBackColor = false;
		this._optWithheldTax.BackColor = System.Drawing.Color.Transparent;
		this._optWithheldTax.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optWithheldTax.ForeColor = System.Drawing.Color.Black;
		this._optWithheldTax.Location = new System.Drawing.Point(15, 155);
		this._optWithheldTax.Name = "optWithheldTax";
		this._optWithheldTax.Size = new System.Drawing.Size(116, 20);
		this._optWithheldTax.TabIndex = 6;
		this._optWithheldTax.Text = "Withholding Tax";
		this._optWithheldTax.UseVisualStyleBackColor = false;
		this._optContribution.BackColor = System.Drawing.Color.Transparent;
		this._optContribution.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optContribution.ForeColor = System.Drawing.Color.Black;
		this._optContribution.Location = new System.Drawing.Point(15, 46);
		this._optContribution.Name = "optContribution";
		this._optContribution.Size = new System.Drawing.Size(96, 20);
		this._optContribution.TabIndex = 1;
		this._optContribution.Text = "Contribution";
		this._optContribution.UseVisualStyleBackColor = false;
		this._grpDetail.Controls.Add(this._optEEandER);
		this._grpDetail.Controls.Add(this._optER);
		this._grpDetail.Controls.Add(this._optEE);
		this._grpDetail.Controls.Add(this._optEEplusER);
		this._grpDetail.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._grpDetail.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpDetail.Location = new System.Drawing.Point(545, 94);
		this._grpDetail.Name = "grpDetail";
		this._grpDetail.Size = new System.Drawing.Size(370, 98);
		this._grpDetail.TabIndex = 3;
		this._grpDetail.TabStop = false;
		this._grpDetail.Text = "Contribution Individual Detail";
		this._grpDetail.Visible = false;
		this._optEEandER.BackColor = System.Drawing.Color.Transparent;
		this._optEEandER.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optEEandER.ForeColor = System.Drawing.Color.Black;
		this._optEEandER.Location = new System.Drawing.Point(163, 52);
		this._optEEandER.Name = "optEEandER";
		this._optEEandER.Size = new System.Drawing.Size(186, 20);
		this._optEEandER.TabIndex = 3;
		this._optEEandER.Text = "Employee && Employer Share";
		this._optEEandER.UseVisualStyleBackColor = false;
		this._optER.BackColor = System.Drawing.Color.Transparent;
		this._optER.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optER.ForeColor = System.Drawing.Color.Black;
		this._optER.Location = new System.Drawing.Point(15, 52);
		this._optER.Name = "optER";
		this._optER.Size = new System.Drawing.Size(125, 20);
		this._optER.TabIndex = 2;
		this._optER.Text = "Employer Share";
		this._optER.UseVisualStyleBackColor = false;
		this._optEE.BackColor = System.Drawing.Color.Transparent;
		this._optEE.Checked = true;
		this._optEE.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optEE.ForeColor = System.Drawing.Color.Black;
		this._optEE.Location = new System.Drawing.Point(15, 26);
		this._optEE.Name = "optEE";
		this._optEE.Size = new System.Drawing.Size(125, 20);
		this._optEE.TabIndex = 0;
		this._optEE.TabStop = true;
		this._optEE.Text = "Employee Share";
		this._optEE.UseVisualStyleBackColor = false;
		this._optEEplusER.BackColor = System.Drawing.Color.Transparent;
		this._optEEplusER.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optEEplusER.ForeColor = System.Drawing.Color.Black;
		this._optEEplusER.Location = new System.Drawing.Point(163, 26);
		this._optEEplusER.Name = "optEEplusER";
		this._optEEplusER.Size = new System.Drawing.Size(186, 20);
		this._optEEplusER.TabIndex = 1;
		this._optEEplusER.Text = "Employee + Employer Share";
		this._optEEplusER.UseVisualStyleBackColor = false;
		this._grpName.Controls.Add(this._lblNoofSheet);
		this._grpName.Controls.Add(this._btnSVPath);
		this._grpName.Controls.Add(this._txtFilePath);
		this._grpName.Controls.Add(this._lblFilePath);
		this._grpName.Controls.Add(this._txtNoofSheets);
		this._grpName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._grpName.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpName.Location = new System.Drawing.Point(545, 94);
		this._grpName.Name = "grpName";
		this._grpName.Size = new System.Drawing.Size(370, 96);
		this._grpName.TabIndex = 2;
		this._grpName.TabStop = false;
		this._grpName.Text = "1604-CF Detail";
		this._lblNoofSheet.BackColor = System.Drawing.Color.White;
		this._lblNoofSheet.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNoofSheet.ForeColor = System.Drawing.Color.Black;
		this._lblNoofSheet.Location = new System.Drawing.Point(6, 18);
		this._lblNoofSheet.Name = "lblNoofSheet";
		this._lblNoofSheet.Size = new System.Drawing.Size(83, 36);
		this._lblNoofSheet.TabIndex = 106;
		this._lblNoofSheet.Text = "No. of Sheets Attached";
		this._lblNoofSheet.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._btnSVPath.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnSVPath.FlatAppearance.BorderSize = 0;
		this._btnSVPath.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnSVPath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnSVPath.ForeColor = System.Drawing.Color.Black;
		this._btnSVPath.Location = new System.Drawing.Point(319, 56);
		this._btnSVPath.Name = "btnSVPath";
		this._btnSVPath.Size = new System.Drawing.Size(30, 23);
		this._btnSVPath.TabIndex = 2;
		this._btnSVPath.Text = "...";
		this._btnSVPath.UseVisualStyleBackColor = false;
		this._txtFilePath.BackColor = System.Drawing.Color.White;
		this._txtFilePath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtFilePath.ForeColor = System.Drawing.Color.Black;
		this._txtFilePath.Location = new System.Drawing.Point(95, 56);
		this._txtFilePath.MaxLength = 50;
		this._txtFilePath.Name = "txtFilePath";
		this._txtFilePath.ReadOnly = true;
		this._txtFilePath.Size = new System.Drawing.Size(219, 23);
		this._txtFilePath.TabIndex = 1;
		this._lblFilePath.AutoSize = true;
		this._lblFilePath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFilePath.ForeColor = System.Drawing.Color.Gray;
		this._lblFilePath.Location = new System.Drawing.Point(6, 60);
		this._lblFilePath.Name = "lblFilePath";
		this._lblFilePath.Size = new System.Drawing.Size(54, 15);
		this._lblFilePath.TabIndex = 105;
		this._lblFilePath.Text = "File Path";
		this._txtNoofSheets.BackColor = System.Drawing.Color.White;
		this._txtNoofSheets.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNoofSheets.ForeColor = System.Drawing.Color.Black;
		this._txtNoofSheets.Location = new System.Drawing.Point(95, 24);
		this._txtNoofSheets.MaxLength = 19;
		this._txtNoofSheets.Name = "txtNoofSheets";
		this._txtNoofSheets.Size = new System.Drawing.Size(254, 23);
		this._txtNoofSheets.TabIndex = 0;
		this._sdlgFile.Filter = "All Files (*.xls)|*.xls";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(960, 300);
		base.Controls.Add(this._pnlType);
		base.Controls.Add(this._lblDeMinimisBenefit);
		base.Controls.Add(this._nudOtherMonth);
		base.Controls.Add(this._lblPeriod);
		base.Controls.Add(this._lblDateRangeData);
		base.Margin = new System.Windows.Forms.Padding(4);
		base.Name = "frmRPPayment";
		base.Controls.SetChildIndex(this._lblDateRangeData, 0);
		base.Controls.SetChildIndex(this._lblPeriod, 0);
		base.Controls.SetChildIndex(this._nudOtherMonth, 0);
		base.Controls.SetChildIndex(this._lblDeMinimisBenefit, 0);
		base.Controls.SetChildIndex(this._pnlType, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._nudOtherYear).EndInit();
		((System.ComponentModel.ISupportInitialize)this._nudOtherMonth).EndInit();
		this._pnlType.ResumeLayout(false);
		this._grpType.ResumeLayout(false);
		this._grpDetail.ResumeLayout(false);
		this._grpName.ResumeLayout(false);
		this._grpName.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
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
		myMonthDAGrid = new SqlDataAdapter("SELECT code, last_name, first_name, middle_name, suffix, pagibig, philhealth, sss, tin, (SELECT TOP 1 Tax_Status.name FROM Employee_Tax_Status INNER JOIN Tax_Status ON Employee_Tax_Status.tax_status_code = Tax_Status.code WHERE employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeEndSelection) + "' ORDER BY [date] DESC) AS status, alias FROM Employee", selectConnection);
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
		myMonthDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS ref_code, 0 AS benefit_code, CONVERT(date, '01/01/0001') AS [date], '' AS benefit_name, '' AS pay_period, 0.0 AS max_amount, 0.0 AS amount, 0.0 AS mwe_amount FROM Payroll WHERE ref_code = 0", selectConnection);
		myMonthDAGrid.Fill(myMonthDSGrid, "RPPayrollDeMinimisAnnual");
		array5[0] = myMonthDSGrid.Tables[7].Columns["employee_code"];
		array5[1] = myMonthDSGrid.Tables[7].Columns["ref_code"];
		array5[2] = myMonthDSGrid.Tables[7].Columns["benefit_code"];
		array5[3] = myMonthDSGrid.Tables[7].Columns["date"];
		myMonthDSGrid.Tables[7].PrimaryKey = array5;
		DataColumn[] array7 = new DataColumn[8];
		myMonthDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS ref_code, 0 AS period_month, CONVERT(date, '01/01/0001') AS date_day, 0 AS trip_code, '' AS trip_name, 0 AS destination_code, 0 AS trip_type_code, '' AS trip_type_name, '' AS basic_mode, 0.0 AS salary, 0.0 AS eemr, 0.0 AS cola, '' AS mwe, 0.0 AS no_work, 0.0 AS present FROM Payroll WHERE ref_code = 0", selectConnection);
		myMonthDAGrid.Fill(myMonthDSGrid, "RPPayrollTrip");
		array7[0] = myMonthDSGrid.Tables[8].Columns["employee_code"];
		array7[1] = myMonthDSGrid.Tables[8].Columns["ref_code"];
		array7[2] = myMonthDSGrid.Tables[8].Columns["period_month"];
		array7[3] = myMonthDSGrid.Tables[8].Columns["date_day"];
		array7[4] = myMonthDSGrid.Tables[8].Columns["trip_code"];
		array7[5] = myMonthDSGrid.Tables[8].Columns["destination_code"];
		array7[6] = myMonthDSGrid.Tables[8].Columns["trip_type_code"];
		array7[7] = myMonthDSGrid.Tables[8].Columns["basic_mode"];
		myMonthDSGrid.Tables[8].PrimaryKey = array7;
	}

	private void MonthGridDelete()
	{
		myMonthDSGrid.Clear();
	}

	private void PaymentFill(double dblCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[1];
		myPaymentDAGrid = new SqlDataAdapter("SELECT CONVERT(date, '01/01/0001') AS [date], 0.0 AS pagibig, 0.0 AS philhealth, 0.0 AS sss, 0.0 AS withheld_tax, 0.0 AS pagibig_loan, 0.0 AS sss_loan, 0.0 AS pagibig_payment, 0.0 AS philhealth_payment, 0.0 AS sss_payment, 0.0 AS withheld_tax_payment, 0.0 AS pagibig_loan_payment, 0.0 AS sss_loan_payment, CONVERT(date, '01/01/0001') AS date_paid, '' AS reference_no FROM Payroll WHERE ref_code = 0", selectConnection);
		myPaymentDAGrid.Fill(myPaymentDSGrid, "RPPayment");
		array[0] = myPaymentDSGrid.Tables[0].Columns["date"];
		myPaymentDSGrid.Tables[0].PrimaryKey = array;
		DataColumn[] array2 = new DataColumn[2];
		myPaymentDAGrid = new SqlDataAdapter("SELECT CONVERT(date, '01/01/0001') AS [date], 0 AS employee_code, 0.0 AS pagibig, 0.0 AS philhealth, 0.0 AS sss, 0.0 AS pagibig_loan, 0.0 AS sss_loan, 0.0 AS withheld_tax FROM Payroll WHERE ref_code = 0", selectConnection);
		myPaymentDAGrid.Fill(myPaymentDSGrid, "RPIndividualPayment");
		array2[0] = myPaymentDSGrid.Tables[1].Columns["date"];
		array2[1] = myPaymentDSGrid.Tables[1].Columns["employee_code"];
		myPaymentDSGrid.Tables[1].PrimaryKey = array2;
		DataColumn[] array3 = new DataColumn[1];
		myPaymentDAGrid = new SqlDataAdapter("SELECT code, last_name, first_name, middle_name, suffix, pagibig, philhealth, sss, tin, (SELECT TOP 1 Tax_Status.name FROM Employee_Tax_Status INNER JOIN Tax_Status ON Employee_Tax_Status.tax_status_code = Tax_Status.code WHERE employee_code = Employee.code AND [date] <= '12/31/" + Conversions.ToString(nudOtherYear.Value) + "' ORDER BY [date] DESC) AS status, alias, CASE Employee_Status.status WHEN 1 THEN 'Y' ELSE '' END AS employee_freeze FROM Employee LEFT JOIN Employee_Status ON Employee.code = Employee_Status.employee_code", selectConnection);
		myPaymentDAGrid.Fill(myPaymentDSGrid, "Employee");
		array3[0] = myPaymentDSGrid.Tables[2].Columns["code"];
		myPaymentDSGrid.Tables[2].PrimaryKey = array3;
		DataColumn[] array4 = new DataColumn[2];
		myPaymentDAGrid = new SqlDataAdapter("SELECT CONVERT(date, '01/01/0001') AS [date], 0 AS employee_code, 0.0 AS pagibig, 0.0 AS pagibig_ER, 0.0 AS philhealth, 0.0 AS philhealth_ER, 0.0 AS sss, 0.0 AS sss_ER, 0.0 AS pagibig_loan, 0.0 AS sss_loan, 0.0 AS withheld_tax FROM Payroll WHERE ref_code = 0", selectConnection);
		myPaymentDAGrid.Fill(myPaymentDSGrid, "RPIndividualPaymentDetail");
		array4[0] = myPaymentDSGrid.Tables[3].Columns["date"];
		array4[1] = myPaymentDSGrid.Tables[3].Columns["employee_code"];
		myPaymentDSGrid.Tables[3].PrimaryKey = array4;
	}

	private void PaymentGridDelete()
	{
		myPaymentDSGrid.Clear();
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

	private void Compute1604CF()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string text = "";
		string text2 = "";
		string expression = "";
		string text3 = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		string text9 = "";
		string left = "";
		Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Activator.CreateInstance(Marshal.GetTypeFromCLSID(new Guid("00024500-0000-0000-C000-000000000046")));
		_ = new object[1];
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT first_name, middle_name, last_name, ROD_code, street, City.name AS city, Province.name AS province, zip_code, tin, nature_business, bir_form_signatory, bir_form_title, business_name, taxpayer_type FROM Company_Profile INNER JOIN Province ON Company_Profile.province = Province.code INNER JOIN City ON Company_Profile.city = City.code";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			text2 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1)));
			_ = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2)));
			text5 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3)));
			text = ((Operators.CompareString(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))), "", TextCompare: false) != 0) ? (Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(6)))) : (Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(6)))));
			text4 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(7)));
			expression = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(8)));
			text6 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(9)));
			text7 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(10)));
			text8 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(11)));
			text9 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(12)));
			left = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(13)));
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		if (modFileProperty.IsExistFilename(txtFilePath.Text.Trim()))
		{
			MyProject.Computer.FileSystem.DeleteFile(txtFilePath.Text.Trim());
		}
		MyProject.Computer.FileSystem.CopyFile(modVariable.strExcelFolderPath + "1604-CF.xls", txtFilePath.Text.Trim());
		Excel.Workbook workbook = application.Workbooks.Open(txtFilePath.Text.Trim(), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value));
		Excel.Worksheet worksheet = (Excel.Worksheet)workbook.Worksheets["Sheet1"];
		int num = 27;
		DataRow[] array = myPaymentDSGrid.Tables["RPPayment"].Select("");
		foreach (DataRow dataRow in array)
		{
			int num2 = checked((int)Math.Round((double)num + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["date"]), "MM"))));
			if (Operators.ConditionalCompareObjectNotEqual(dataRow["withheld_tax_payment"], 0, TextCompare: false))
			{
				NewLateBinding.LateSetComplex(worksheet.Cells[num2, 4], null, "Value", new object[1] { dataRow["date_paid"] }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(worksheet.Cells[num2, 8], null, "Value", new object[1] { dataRow["reference_no"] }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(worksheet.Cells[num2, 31], null, "Value", new object[1] { dataRow["withheld_tax_payment"] }, null, null, OptimisticSet: false, RValueBase: true);
			}
			NewLateBinding.LateSetComplex(worksheet.Cells[num2, 15], null, "Value", new object[1] { dataRow["withheld_tax"] }, null, null, OptimisticSet: false, RValueBase: true);
		}
		worksheet = (Excel.Worksheet)workbook.Worksheets["Sheet2"];
		NewLateBinding.LateSetComplex(worksheet.Cells[1, 1], null, "Value", new object[1] { nudOtherYear.Value }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[2, 2], null, "Value", new object[1] { "X" }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[3, 1], null, "Value", new object[1] { Strings.Trim(txtNoofSheets.Text) }, null, null, OptimisticSet: false, RValueBase: true);
		text3 = Strings.Replace(expression, "-", "");
		if (text3.Length == 9)
		{
			text3 = "0000";
		}
		else if (text3.Length == 12)
		{
			text3 = "0" + Strings.Mid(text3, 10, 3);
		}
		else
		{
			text3 = ((text3.Length != 13) ? "" : Strings.Mid(text3, 10, 4));
		}
		expression = Strings.Replace(expression, "-", "");
		NewLateBinding.LateSetComplex(worksheet.Cells[4, 1], null, "Value", new object[1] { Strings.Mid(expression, 1, 3) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[4, 2], null, "Value", new object[1] { Strings.Mid(expression, 4, 3) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[4, 3], null, "Value", new object[1] { Strings.Mid(expression, 7, 3) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[4, 4], null, "Value", new object[1] { text3 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[5, 1], null, "Value", new object[1] { text5 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[6, 1], null, "Value", new object[1] { text6 }, null, null, OptimisticSet: false, RValueBase: true);
		if (Operators.CompareString(left, "I", TextCompare: false) == 0)
		{
			NewLateBinding.LateSetComplex(worksheet.Cells[7, 1], null, "Value", new object[1] { text2 }, null, null, OptimisticSet: false, RValueBase: true);
		}
		else
		{
			NewLateBinding.LateSetComplex(worksheet.Cells[7, 1], null, "Value", new object[1] { text9 }, null, null, OptimisticSet: false, RValueBase: true);
		}
		NewLateBinding.LateSetComplex(worksheet.Cells[9, 1], null, "Value", new object[1] { text }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[10, 1], null, "Value", new object[1] { text4 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[14, 1], null, "Value", new object[1] { "X" }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[15, 1], null, "Value", new object[1] { text7 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[15, 2], null, "Value", new object[1] { text8 }, null, null, OptimisticSet: false, RValueBase: true);
		workbook.Save();
		workbook.Close(RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value));
	}

	private void ComputePayment(int intMonthCounter, string strType)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[1];
		decimal num = 0m;
		decimal num2 = 0m;
		decimal num3 = 0m;
		decimal num4 = 0m;
		decimal num5 = 0m;
		decimal num6 = 0m;
		string text = "";
		int num7 = 0;
		int num8 = 0;
		string[] array2 = new string[6] { "Pagibig_Payment", "Philhealth_Payment", "SSS_Payment", "Withholding_Tax_Payment", "Pagibig_Payment", "SSS_Payment" };
		string[] array3 = new string[6] { "pagibig_period", "philhealth_period", "sss_period", "withholding_tax_period", "pagibig_period", "sss_period" };
		string[] array4 = new string[6] { " AND type = 'R'", "", " AND type = 'R'", "", " AND type = 'L'", " AND type = 'L'" };
		string[] array5 = new string[6] { "pagibig_payment", "philhealth_payment", "sss_payment", "withheld_tax_payment", "pagibig_loan_payment", "sss_loan_payment" };
		switch (strType)
		{
		case "Contribution":
			text = " payroll_type = 'DEC'";
			break;
		case "Loan":
			text = " (payroll_type = 'DEC' OR payroll_type = 'LP' OR payroll_type = 'LS')";
			break;
		case "Withholding Tax":
			text = " payroll_type = 'DEC'";
			break;
		}
		DataTable dataTable = myMonthDSGrid.Tables["RPPayroll"];
		DataRow[] array6 = dataTable.Select("period_month = " + Conversions.ToString(intMonthCounter) + " AND " + text);
		checked
		{
			DataRow dataRow;
			for (int i = 0; i < array6.Length; i++)
			{
				dataRow = array6[i];
				object left = dataRow["payroll_type"];
				if (Operators.ConditionalCompareObjectEqual(left, "DEC", TextCompare: false))
				{
					object left2 = dataRow["detail_code"];
					if (Operators.ConditionalCompareObjectEqual(left2, 1, TextCompare: false))
					{
						num = Conversions.ToDecimal(Operators.AddObject(num, dataRow["amount"]));
					}
					else if (Operators.ConditionalCompareObjectEqual(left2, 2, TextCompare: false))
					{
						num2 = Conversions.ToDecimal(Operators.AddObject(num2, dataRow["amount"]));
					}
					else if (Operators.ConditionalCompareObjectEqual(left2, 3, TextCompare: false))
					{
						num3 = Conversions.ToDecimal(Operators.AddObject(num3, dataRow["amount"]));
					}
					else if (Operators.ConditionalCompareObjectEqual(left2, 4, TextCompare: false))
					{
						num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["amount"]));
					}
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "LP", TextCompare: false))
				{
					num5 = Conversions.ToDecimal(Operators.AddObject(num5, dataRow["amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "LS", TextCompare: false))
				{
					num6 = Conversions.ToDecimal(Operators.AddObject(num6, dataRow["amount"]));
				}
			}
			dataTable = myMonthDSGrid.Tables["RPPayrollContribution"];
			DataRow[] array7 = dataTable.Select("period_month = " + Conversions.ToString(intMonthCounter) + " AND " + text);
			for (int j = 0; j < array7.Length; j++)
			{
				dataRow = array7[j];
				if (Operators.ConditionalCompareObjectEqual(dataRow["payroll_type"], "DEC", TextCompare: false))
				{
					object left3 = dataRow["detail_code"];
					if (Operators.ConditionalCompareObjectEqual(left3, 1, TextCompare: false))
					{
						num = Conversions.ToDecimal(Operators.AddObject(num, dataRow["amount"]));
					}
					else if (Operators.ConditionalCompareObjectEqual(left3, 2, TextCompare: false))
					{
						num2 = Conversions.ToDecimal(Operators.AddObject(num2, dataRow["amount"]));
					}
					else if (Operators.ConditionalCompareObjectEqual(left3, 3, TextCompare: false))
					{
						num3 = Conversions.ToDecimal(Operators.AddObject(num3, dataRow["amount"]));
					}
				}
			}
			dataTable = myPaymentDSGrid.Tables["RPPayment"];
			array[0] = Conversions.ToDate(Conversions.ToString(intMonthCounter) + "/01/" + Conversions.ToString(intGlobeSelectedPeriodYear));
			dataRow = dataTable.Rows.Find(array);
			if (dataRow == null)
			{
				dataRow = dataTable.NewRow();
				dataRow["date"] = Conversions.ToDate(Conversions.ToString(intMonthCounter) + "/01/" + Conversions.ToString(intGlobeSelectedPeriodYear));
				dataRow["pagibig"] = num;
				dataRow["philhealth"] = num2;
				dataRow["sss"] = num3;
				dataRow["withheld_tax"] = num4;
				dataRow["pagibig_loan"] = num5;
				dataRow["sss_loan"] = num6;
				dataRow["pagibig_payment"] = 0;
				dataRow["philhealth_payment"] = 0;
				dataRow["sss_payment"] = 0;
				dataRow["withheld_tax_payment"] = 0;
				dataRow["pagibig_loan_payment"] = 0;
				dataRow["sss_loan_payment"] = 0;
				dataRow["date_paid"] = Conversions.ToDate("01/01/0001");
				dataRow["reference_no"] = "";
				dataTable.Rows.Add(dataRow);
			}
			else
			{
				dataRow["pagibig"] = Operators.AddObject(dataRow["pagibig"], num);
				dataRow["philhealth"] = Operators.AddObject(dataRow["philhealth"], num2);
				dataRow["sss"] = Operators.AddObject(dataRow["sss"], num3);
				dataRow["withheld_tax"] = Operators.AddObject(dataRow["withheld_tax"], num4);
				dataRow["pagibig_loan"] = Operators.AddObject(dataRow["pagibig_loan"], num5);
				dataRow["sss_loan"] = Operators.AddObject(dataRow["sss_loan"], num6);
				dataRow["pagibig_payment"] = Operators.AddObject(dataRow["pagibig_payment"], 0);
				dataRow["philhealth_payment"] = Operators.AddObject(dataRow["philhealth_payment"], 0);
				dataRow["sss_payment"] = Operators.AddObject(dataRow["sss_payment"], 0);
				dataRow["withheld_tax_payment"] = Operators.AddObject(dataRow["withheld_tax_payment"], 0);
				dataRow["pagibig_loan_payment"] = Operators.AddObject(dataRow["pagibig_loan_payment"], 0);
				dataRow["sss_loan_payment"] = Operators.AddObject(dataRow["sss_loan_payment"], 0);
				dataRow["date_paid"] = Conversions.ToDate("01/01/0001");
				dataRow["reference_no"] = "";
			}
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			if (Operators.CompareString(strType, "Contribution", TextCompare: false) == 0)
			{
				num7 = 0;
				num8 = 2;
			}
			else if (Operators.CompareString(strType, "Loan", TextCompare: false) == 0)
			{
				num7 = 4;
				num8 = 5;
			}
			else
			{
				num7 = 3;
				num8 = 3;
			}
			int num9 = num7;
			int num10 = num8;
			for (int k = num9; k <= num10; k++)
			{
				sqlCommand.CommandText = "SELECT SUM(amount) AS amount FROM " + array2[k] + " WHERE " + array3[k] + " = '" + Conversions.ToString(Conversions.ToDate(Conversions.ToString(intMonthCounter) + "/01/" + Conversions.ToString(intGlobeSelectedPeriodYear))) + "' " + array4[k] + " GROUP BY " + array3[k];
				SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read() && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0))))
				{
					array[0] = Conversions.ToDate(Conversions.ToString(intMonthCounter) + "/01/" + Conversions.ToString(intGlobeSelectedPeriodYear));
					dataRow = dataTable.Rows.Find(array);
					if (dataRow == null)
					{
						dataRow[array5[k]] = Operators.AddObject(dataRow[array5[k]], 0);
					}
					else
					{
						dataRow[array5[k]] = Operators.AddObject(dataRow[array5[k]], sqlDataReader.GetValue(0));
					}
				}
				sqlDataReader.Close();
			}
			if (Operators.CompareString(strType, "Withholding Tax", TextCompare: false) == 0)
			{
				sqlCommand.CommandText = "SELECT date_paid, sbr_no FROM Withholding_Tax_Payment WHERE withholding_tax_period = '" + Conversions.ToString(Conversions.ToDate(Conversions.ToString(intMonthCounter) + "/01/" + Conversions.ToString(intGlobeSelectedPeriodYear))) + "'";
				SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read() && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0))))
				{
					array[0] = Conversions.ToDate(Conversions.ToString(intMonthCounter) + "/01/" + Conversions.ToString(intGlobeSelectedPeriodYear));
					dataRow = dataTable.Rows.Find(array);
					if (dataRow != null)
					{
						dataRow["date_paid"] = Conversions.ToDate(sqlDataReader.GetValue(0));
						dataRow["reference_no"] = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(1));
					}
				}
				sqlDataReader.Close();
			}
			sqlConnection.Close();
		}
	}

	private void ComputePaymentIndividual(int intMonthCounter, int intHereEmployeeCode)
	{
		object[] array = new object[2];
		decimal num = 0m;
		decimal num2 = 0m;
		decimal num3 = 0m;
		decimal num4 = 0m;
		decimal num5 = 0m;
		decimal num6 = 0m;
		decimal num7 = 0m;
		decimal num8 = 0m;
		decimal num9 = 0m;
		string text = "";
		_ = new string[6] { "Pagibig_Payment", "Philhealth_Payment", "SSS_Payment", "Withholding_Tax_Payment", "Pagibig_Payment", "SSS_Payment" };
		_ = new string[6] { "pagibig_period", "philhealth_period", "sss_period", "withholding_tax_period", "pagibig_period", "sss_period" };
		_ = new string[6] { " AND type = 'R'", "", " AND type = 'R'", "", " AND type = 'L'", " AND type = 'L'" };
		_ = new string[6] { "pagibig_payment", "philhealth_payment", "sss_payment", "withheld_tax_payment", "pagibig_loan_payment", "sss_loan_payment" };
		text = " (payroll_type = 'DEC' OR payroll_type = 'LP' OR payroll_type = 'LS')";
		DataTable dataTable = myMonthDSGrid.Tables["RPPayroll"];
		DataRow[] array2 = dataTable.Select("employee_code = " + Conversions.ToString(intHereEmployeeCode) + " AND period_month = " + Conversions.ToString(intMonthCounter) + " AND " + text);
		checked
		{
			DataRow dataRow;
			for (int i = 0; i < array2.Length; i++)
			{
				dataRow = array2[i];
				object left = dataRow["payroll_type"];
				if (Operators.ConditionalCompareObjectEqual(left, "DEC", TextCompare: false))
				{
					object left2 = dataRow["detail_code"];
					if (Operators.ConditionalCompareObjectEqual(left2, 1, TextCompare: false))
					{
						if (!optER.Checked)
						{
							num = Conversions.ToDecimal(Operators.AddObject(num, dataRow["amount"]));
						}
					}
					else if (Operators.ConditionalCompareObjectEqual(left2, 2, TextCompare: false))
					{
						if (!optER.Checked)
						{
							num2 = Conversions.ToDecimal(Operators.AddObject(num2, dataRow["amount"]));
						}
					}
					else if (Operators.ConditionalCompareObjectEqual(left2, 3, TextCompare: false))
					{
						if (!optER.Checked)
						{
							num3 = Conversions.ToDecimal(Operators.AddObject(num3, dataRow["amount"]));
						}
					}
					else if (Operators.ConditionalCompareObjectEqual(left2, 4, TextCompare: false))
					{
						num7 = Conversions.ToDecimal(Operators.AddObject(num7, dataRow["amount"]));
					}
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "LP", TextCompare: false))
				{
					num8 = Conversions.ToDecimal(Operators.AddObject(num8, dataRow["amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "LS", TextCompare: false))
				{
					num9 = Conversions.ToDecimal(Operators.AddObject(num9, dataRow["amount"]));
				}
			}
			if (optEEplusER.Checked | optER.Checked)
			{
				dataTable = myMonthDSGrid.Tables["RPPayrollContribution"];
				DataRow[] array3 = dataTable.Select("employee_code = " + Conversions.ToString(intHereEmployeeCode) + " AND period_month = " + Conversions.ToString(intMonthCounter) + " AND " + text);
				for (int j = 0; j < array3.Length; j++)
				{
					dataRow = array3[j];
					if (Operators.ConditionalCompareObjectEqual(dataRow["payroll_type"], "DEC", TextCompare: false))
					{
						object left3 = dataRow["detail_code"];
						if (Operators.ConditionalCompareObjectEqual(left3, 1, TextCompare: false))
						{
							num = Conversions.ToDecimal(Operators.AddObject(num, dataRow["amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left3, 2, TextCompare: false))
						{
							num2 = Conversions.ToDecimal(Operators.AddObject(num2, dataRow["amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left3, 3, TextCompare: false))
						{
							num3 = Conversions.ToDecimal(Operators.AddObject(num3, dataRow["amount"]));
						}
					}
				}
			}
			else if (optEEandER.Checked)
			{
				dataTable = myMonthDSGrid.Tables["RPPayrollContribution"];
				text = " (payroll_type = 'DECER' OR payroll_type = 'LP' OR payroll_type = 'LS')";
				DataRow[] array4 = dataTable.Select("employee_code = " + Conversions.ToString(intHereEmployeeCode) + " AND period_month = " + Conversions.ToString(intMonthCounter) + " AND " + text);
				for (int k = 0; k < array4.Length; k++)
				{
					dataRow = array4[k];
					if (Operators.ConditionalCompareObjectEqual(dataRow["payroll_type"], "DECER", TextCompare: false))
					{
						object left4 = dataRow["detail_code"];
						if (Operators.ConditionalCompareObjectEqual(left4, 1, TextCompare: false))
						{
							num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left4, 2, TextCompare: false))
						{
							num5 = Conversions.ToDecimal(Operators.AddObject(num5, dataRow["amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left4, 3, TextCompare: false))
						{
							num6 = Conversions.ToDecimal(Operators.AddObject(num6, dataRow["amount"]));
						}
					}
				}
			}
			dataTable = myPaymentDSGrid.Tables["RPIndividualPayment"];
			array[0] = Conversions.ToDate(Conversions.ToString(intMonthCounter) + "/01/" + Conversions.ToString(intGlobeSelectedPeriodYear));
			array[1] = intHereEmployeeCode;
			dataRow = dataTable.Rows.Find(array);
			if (dataRow == null)
			{
				dataRow = dataTable.NewRow();
				dataRow["date"] = Conversions.ToDate(Conversions.ToString(intMonthCounter) + "/01/" + Conversions.ToString(intGlobeSelectedPeriodYear));
				dataRow["employee_code"] = intHereEmployeeCode;
				dataRow["pagibig"] = num;
				dataRow["philhealth"] = num2;
				dataRow["sss"] = num3;
				dataRow["pagibig_loan"] = num8;
				dataRow["sss_loan"] = num9;
				dataRow["withheld_tax"] = num7;
				dataTable.Rows.Add(dataRow);
			}
			else
			{
				dataRow["pagibig"] = Operators.AddObject(dataRow["pagibig"], num);
				dataRow["philhealth"] = Operators.AddObject(dataRow["philhealth"], num2);
				dataRow["sss"] = Operators.AddObject(dataRow["sss"], num3);
				dataRow["pagibig_loan"] = Operators.AddObject(dataRow["pagibig_loan"], num8);
				dataRow["sss_loan"] = Operators.AddObject(dataRow["sss_loan"], num9);
				dataRow["withheld_tax"] = Operators.AddObject(dataRow["withheld_tax"], num7);
			}
			dataTable = myPaymentDSGrid.Tables["RPIndividualPaymentDetail"];
			array[0] = Conversions.ToDate(Conversions.ToString(intMonthCounter) + "/01/" + Conversions.ToString(intGlobeSelectedPeriodYear));
			array[1] = intHereEmployeeCode;
			dataRow = dataTable.Rows.Find(array);
			if (dataRow == null)
			{
				dataRow = dataTable.NewRow();
				dataRow["date"] = Conversions.ToDate(Conversions.ToString(intMonthCounter) + "/01/" + Conversions.ToString(intGlobeSelectedPeriodYear));
				dataRow["employee_code"] = intHereEmployeeCode;
				dataRow["pagibig"] = num;
				dataRow["pagibig_ER"] = num4;
				dataRow["philhealth"] = num2;
				dataRow["philhealth_ER"] = num5;
				dataRow["sss"] = num3;
				dataRow["sss_ER"] = num6;
				dataRow["pagibig_loan"] = num8;
				dataRow["sss_loan"] = num9;
				dataRow["withheld_tax"] = num7;
				dataTable.Rows.Add(dataRow);
			}
			else
			{
				dataRow["pagibig"] = Operators.AddObject(dataRow["pagibig"], num);
				dataRow["pagibig_ER"] = Operators.AddObject(dataRow["pagibig_ER"], num4);
				dataRow["philhealth"] = Operators.AddObject(dataRow["philhealth"], num2);
				dataRow["philhealth_ER"] = Operators.AddObject(dataRow["philhealth_ER"], num5);
				dataRow["sss"] = Operators.AddObject(dataRow["sss"], num3);
				dataRow["sss_ER"] = Operators.AddObject(dataRow["sss_ER"], num6);
				dataRow["pagibig_loan"] = Operators.AddObject(dataRow["pagibig_loan"], num8);
				dataRow["sss_loan"] = Operators.AddObject(dataRow["sss_loan"], num9);
				dataRow["withheld_tax"] = Operators.AddObject(dataRow["withheld_tax"], num7);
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
		string strProRata = "";
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		decimal num48 = 0m;
		decimal num49 = 0m;
		decimal num50 = 0m;
		decimal num51 = 0m;
		decimal num52 = 0m;
		decimal num53 = 0m;
		decimal num54 = 0m;
		decimal d = 0m;
		decimal num55 = 0m;
		decimal d2 = 0m;
		bool flag6 = false;
		bool flag7 = false;
		bool flag8 = false;
		bool flag9 = false;
		bool flag10 = false;
		decimal num56 = 0m;
		int num57 = 0;
		decimal num58 = 0m;
		decimal num59 = 0m;
		decimal num60 = 0m;
		decimal num61 = 0m;
		decimal num62 = 0m;
		int num63 = 0;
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
					num60 = Conversions.ToDecimal(Operators.AddObject(num60, dataRow["amount"]));
				}
			}
		}
		dataTable = ((Operators.CompareString(strTableMode, "MONTH", TextCompare: false) != 0) ? myMonthDSGrid.Tables["RPPayrollAnnual"] : myMonthDSGrid.Tables["RPPayroll"]);
		DataRow[] array4 = dataTable.Select("ref_code = " + Conversions.ToString(dblRefCode) + " AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND payroll_type <> 'D'");
		foreach (DataRow dataRow in array4)
		{
			num63 = Conversions.ToInteger(dataRow["period_month"]);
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
		if (num63 == 0)
		{
			sqlCommand.Connection = sqlConnection;
			sqlConnection.Open();
			sqlCommand.CommandText = "SELECT period_month FROM Payroll WHERE ref_code = " + Conversions.ToString(dblRefCode);
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				num63 = Conversions.ToInteger(sqlDataReader.GetValue(0));
			}
			sqlDataReader.Close();
			sqlConnection.Close();
		}
		decimal num64 = 0m;
		if (Operators.CompareString(strComputeMode, "ANNUAL", TextCompare: false) == 0)
		{
			dataTable = myMonthDSGrid.Tables["RPPayrollDeMinimisAnnual"];
			sqlCommand.Connection = sqlConnection;
			sqlConnection.Open();
			sqlCommand.CommandText = "SELECT Benefit.code FROM Benefit WHERE [type] = 'D'";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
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
						num61 = Conversions.ToDecimal(dataRow["max_amount"]);
						object left3 = dataRow["pay_period"];
						if (Operators.ConditionalCompareObjectEqual(left3, "D", TextCompare: false))
						{
							if (Operators.ConditionalCompareObjectGreater(dataRow["amount"], num61, TextCompare: false))
							{
								num64 = Conversions.ToDecimal(Operators.AddObject(num64, Operators.SubtractObject(dataRow["amount"], num61)));
								num9 = decimal.Add(num9, num61);
								num7 = Conversions.ToDecimal(Operators.AddObject(num7, Operators.SubtractObject(dataRow["amount"], num61)));
							}
							else
							{
								num9 = Conversions.ToDecimal(Operators.AddObject(num9, dataRow["amount"]));
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(left3, "M", TextCompare: false))
						{
							num62 = Conversions.ToDecimal(Operators.AddObject(num62, dataRow["amount"]));
						}
						else if (Operators.ConditionalCompareObjectEqual(left3, "Y", TextCompare: false))
						{
							if (Operators.CompareString(strComputeMode, "ANNUAL", TextCompare: false) == 0)
							{
								num62 = Conversions.ToDecimal(Operators.AddObject(num62, dataRow["amount"]));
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
						if (decimal.Compare(num62, decimal.Multiply(num61, 12m)) > 0)
						{
							num64 = decimal.Subtract(decimal.Add(num64, num62), decimal.Multiply(num61, 12m));
							num9 = decimal.Add(num9, decimal.Multiply(num61, 12m));
							num7 = decimal.Add(num7, decimal.Subtract(num62, decimal.Multiply(num61, 12m)));
						}
						else
						{
							num9 = decimal.Add(num9, num62);
						}
						break;
					case "Y":
						if (Operators.CompareString(strComputeMode, "ANNUAL", TextCompare: false) == 0)
						{
							if (decimal.Compare(num62, num61) > 0)
							{
								num64 = decimal.Subtract(decimal.Add(num64, num62), num61);
								num9 = decimal.Add(num9, num61);
								num7 = decimal.Add(num7, decimal.Subtract(num62, num61));
							}
							else
							{
								num9 = decimal.Add(num9, num62);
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
					num48 = Conversions.ToDecimal(sqlDataReader.GetValue(2));
				}
				else if (Operators.ConditionalCompareObjectEqual(value6, "D", TextCompare: false))
				{
					num48 = Conversions.ToDecimal(Operators.DivideObject(Operators.MultiplyObject(sqlDataReader.GetValue(2), sqlDataReader.GetValue(1)), 12));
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
					sqlCommand.CommandText = "SELECT Table_Philhealth.[date], bracket, from_range, to_range, employer, employee, type FROM Table_Philhealth INNER JOIN Table_Philhealth_Detail ON Table_Philhealth.code = Table_Philhealth_Detail.ref_code WHERE (from_range <= " + Conversions.ToString(num48) + " AND to_range >= " + Conversions.ToString(num48) + ") AND Table_Philhealth.[date] <='" + Conversions.ToString(datEndCoverage) + "' ORDER BY Table_Philhealth.[date] DESC";
				}
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					if (!sqlDataReader.IsDBNull(0))
					{
						Conversions.ToInteger(sqlDataReader.GetValue(1));
						if (Operators.CompareString(sqlDataReader.GetString(6).Trim(), "C", TextCompare: false) == 0)
						{
							num53 = ((!flag2) ? Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num48) * (sqlDataReader.GetSqlMoney(5).ToDouble() / 100.0), "#.00")) : Conversions.ToDecimal(Strings.Format(Convert.ToDouble(decimal.Add(num, num2)) * (sqlDataReader.GetSqlMoney(5).ToDouble() / 100.0), "#.00")));
							if (decimal.Compare(num53, Conversion.Int(num53)) == 0)
							{
								num52 = Conversions.ToDecimal(Strings.Format(decimal.Divide(num53, 2m), "#.00"));
								num51 = Conversions.ToDecimal(Strings.Format(decimal.Divide(num53, 2m), "#.00"));
							}
							else
							{
								num54 = 0m;
								num54 = Conversions.ToDecimal(Strings.Format(decimal.Divide(num53, 2m), "#.00"));
								if (decimal.Compare(decimal.Add(num54, num54), num53) > 0)
								{
									num52 = decimal.Subtract(num53, num54);
									num51 = num54;
								}
								else
								{
									num52 = Conversions.ToDecimal(Strings.Format(decimal.Divide(num53, 2m), "#.00"));
									num51 = Conversions.ToDecimal(Strings.Format(decimal.Divide(num53, 2m), "#.00"));
								}
							}
						}
						else if (Operators.CompareString(sqlDataReader.GetString(6).Trim(), "I", TextCompare: false) == 0)
						{
							if (flag2)
							{
								num52 = Conversions.ToDecimal(Strings.Format(Convert.ToDouble(decimal.Add(num, num2)) * (sqlDataReader.GetSqlMoney(5).ToDouble() / 100.0), "#.00"));
								num51 = Conversions.ToDecimal(Strings.Format(Convert.ToDouble(decimal.Add(num, num2)) * (sqlDataReader.GetSqlMoney(4).ToDouble() / 100.0), "#.00"));
							}
							else
							{
								num52 = Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num48) * (sqlDataReader.GetSqlMoney(5).ToDouble() / 100.0), "#.00"));
								num51 = Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num48) * (sqlDataReader.GetSqlMoney(4).ToDouble() / 100.0), "#.00"));
							}
						}
						else
						{
							num52 = Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(5).ToDouble(), "#.00"));
							num51 = Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(4).ToDouble(), "#.00"));
						}
					}
					else
					{
						num52 = 0m;
						num51 = 0m;
					}
				}
				else
				{
					num52 = 0m;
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
					sqlCommand.CommandText = "SELECT Table_Philhealth.[date], bracket, from_range, to_range, employer, employee, type FROM Table_Philhealth INNER JOIN Table_Philhealth_Detail ON Table_Philhealth.code = Table_Philhealth_Detail.ref_code WHERE (from_range <= " + Conversions.ToString(num48) + " AND to_range >= " + Conversions.ToString(num48) + ") AND Table_Philhealth.[date] <='" + Conversions.ToString(datEndCoverage) + "' ORDER BY Table_Philhealth.[date] DESC";
				}
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					if (!sqlDataReader.IsDBNull(0))
					{
						Conversions.ToInteger(sqlDataReader.GetValue(1));
						if (Operators.CompareString(sqlDataReader.GetString(6).Trim(), "C", TextCompare: false) == 0)
						{
							num53 = ((!flag2) ? Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num48) * (sqlDataReader.GetSqlMoney(5).ToDouble() / 100.0), "#.00")) : Conversions.ToDecimal(Strings.Format(Convert.ToDouble(decManualBaseAmount) * (sqlDataReader.GetSqlMoney(5).ToDouble() / 100.0), "#.00")));
							if (decimal.Compare(num53, Conversion.Int(num53)) == 0)
							{
								num52 = Conversions.ToDecimal(Strings.Format(decimal.Divide(num53, 2m), "#.00"));
								num51 = Conversions.ToDecimal(Strings.Format(decimal.Divide(num53, 2m), "#.00"));
							}
							else
							{
								num54 = 0m;
								num54 = Conversions.ToDecimal(Strings.Format(decimal.Divide(num53, 2m), "#.00"));
								if (decimal.Compare(decimal.Add(num54, num54), num53) > 0)
								{
									num52 = decimal.Subtract(num53, num54);
									num51 = num54;
								}
								else
								{
									num52 = Conversions.ToDecimal(Strings.Format(decimal.Divide(num53, 2m), "#.00"));
									num51 = Conversions.ToDecimal(Strings.Format(decimal.Divide(num53, 2m), "#.00"));
								}
							}
						}
						else if (Operators.CompareString(sqlDataReader.GetString(6).Trim(), "I", TextCompare: false) == 0)
						{
							if (flag2)
							{
								num52 = Conversions.ToDecimal(Strings.Format(Convert.ToDouble(decManualBaseAmount) * (sqlDataReader.GetSqlMoney(5).ToDouble() / 100.0), "#.00"));
								num51 = Conversions.ToDecimal(Strings.Format(Convert.ToDouble(decManualBaseAmount) * (sqlDataReader.GetSqlMoney(4).ToDouble() / 100.0), "#.00"));
							}
							else
							{
								num52 = Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num48) * (sqlDataReader.GetSqlMoney(5).ToDouble() / 100.0), "#.00"));
								num51 = Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num48) * (sqlDataReader.GetSqlMoney(4).ToDouble() / 100.0), "#.00"));
							}
						}
						else
						{
							num52 = Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(5).ToDouble(), "#.00"));
							num51 = Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(4).ToDouble(), "#.00"));
						}
					}
					else
					{
						num52 = 0m;
						num51 = 0m;
					}
				}
				else
				{
					num52 = 0m;
					num51 = 0m;
				}
				sqlDataReader.Close();
			}
		}
		if (flag | flag5)
		{
			decimal num65 = 0m;
			decimal num66 = 0m;
			sqlCommand.CommandText = "SELECT TOP 1 max_share_ee, max_share FROM Table_Pagibig WHERE [date] <='" + Conversions.ToString(datEndCoverage) + "' ORDER BY [date] DESC";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				num65 = Conversions.ToDecimal(sqlDataReader.GetValue(0));
				num66 = Conversions.ToDecimal(sqlDataReader.GetValue(1));
			}
			sqlDataReader.Close();
			sqlCommand.CommandText = "SELECT Table_Pagibig.[date], bracket, from_range, to_range, employer, employee FROM Table_Pagibig INNER JOIN Table_Pagibig_Detail ON Table_Pagibig.code = Table_Pagibig_Detail.ref_code WHERE (from_range <= " + Conversions.ToString(decimal.Add(num, num2)) + " AND to_range >= " + Conversions.ToString(decimal.Add(num, num2)) + ") AND Table_Pagibig.[date] <='" + Conversions.ToString(datEndCoverage) + "' ORDER BY Table_Pagibig.[date] DESC";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				if (!sqlDataReader.IsDBNull(0))
				{
					Conversions.ToInteger(sqlDataReader.GetValue(1));
					num49 = ((!flag) ? Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num48) * (sqlDataReader.GetSqlMoney(5).ToDouble() / 100.0), "#.00")) : Conversions.ToDecimal(Strings.Format(Convert.ToDouble(decimal.Add(num, num2)) * (sqlDataReader.GetSqlMoney(5).ToDouble() / 100.0), "#.00")));
					if (decimal.Compare(num49, num65) > 0)
					{
						num49 = num65;
					}
					num50 = ((!flag) ? Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num48) * (sqlDataReader.GetSqlMoney(4).ToDouble() / 100.0), "#.00")) : Conversions.ToDecimal(Strings.Format(Convert.ToDouble(decimal.Add(num, num2)) * (sqlDataReader.GetSqlMoney(4).ToDouble() / 100.0), "#.00")));
					if (decimal.Compare(num50, num66) > 0)
					{
						num50 = num66;
					}
				}
				else
				{
					num49 = 0m;
					num50 = 0m;
				}
			}
			else
			{
				num49 = 0m;
				num50 = 0m;
			}
			sqlDataReader.Close();
			num49 = Conversions.ToDecimal(Strings.Format(num49, "#,###.00"));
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
					num57 = Conversions.ToInteger(sqlDataReader.GetValue(0));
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
				num56 = 0m;
				if (flag6)
				{
					num56 = decimal.Add(decimal.Add(num56, num), num2);
				}
				if (flag7)
				{
					num56 = decimal.Add(decimal.Add(num56, num15), num16);
				}
				if (flag8)
				{
					num56 = decimal.Add(decimal.Add(num56, num17), num18);
				}
				if (flag9)
				{
					num56 = decimal.Add(decimal.Add(num56, num9), num10);
				}
				if (flag10)
				{
					num56 = decimal.Add(decimal.Add(decimal.Add(decimal.Add(num56, num13), num14), num3), num4);
				}
				if (flag3)
				{
					sqlCommand.CommandText = "SELECT bracket, from_range, to_range, employer, employee, ec, mf_employer, mf_employee FROM Table_SSS_Detail WHERE (from_range <= " + Conversions.ToString(num56) + " AND to_range >= " + Conversions.ToString(num56) + ") AND ref_code = " + Conversions.ToString(num57);
				}
				else
				{
					sqlCommand.CommandText = "SELECT bracket, from_range, to_range, employer, employee, ec, mf_employer, mf_employee FROM Table_SSS_Detail WHERE (from_range <= " + Conversions.ToString(num48) + " AND to_range >= " + Conversions.ToString(num48) + ") AND ref_code = " + Conversions.ToString(num57);
				}
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					num55 = Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(4).ToDouble() + sqlDataReader.GetSqlMoney(7).ToDouble(), "#.00"));
					d = Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(3).ToDouble() + sqlDataReader.GetSqlMoney(6).ToDouble(), "#.00"));
					d2 = Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(5).ToDouble(), "#.00"));
				}
				else
				{
					num55 = 0m;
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
					num57 = Conversions.ToInteger(sqlDataReader.GetValue(0));
				}
				sqlDataReader.Close();
				num56 = decimal.Add(0m, decManualBaseAmount);
				if (flag3)
				{
					sqlCommand.CommandText = "SELECT bracket, from_range, to_range, employer, employee, ec, mf_employer, mf_employee FROM Table_SSS_Detail WHERE (from_range <= " + Conversions.ToString(num56) + " AND to_range >= " + Conversions.ToString(num56) + ") AND ref_code = " + Conversions.ToString(num57);
				}
				else
				{
					sqlCommand.CommandText = "SELECT bracket, from_range, to_range, employer, employee, ec, mf_employer, mf_employee FROM Table_SSS_Detail WHERE (from_range <= " + Conversions.ToString(num48) + " AND to_range >= " + Conversions.ToString(num48) + ") AND ref_code = " + Conversions.ToString(num57);
				}
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					num55 = Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(4).ToDouble() + sqlDataReader.GetSqlMoney(7).ToDouble(), "#.00"));
					d = Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(3).ToDouble() + sqlDataReader.GetSqlMoney(6).ToDouble(), "#.00"));
					d2 = Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(5).ToDouble(), "#.00"));
				}
				else
				{
					num55 = 0m;
					d = 0m;
					d2 = 0m;
				}
				sqlDataReader.Close();
			}
		}
		if (Operators.CompareString(strComputeMode, "ANNUAL", TextCompare: false) == 0)
		{
			num21 = decimal.Add(num21, num);
			num33 = decimal.Add(num33, num15);
			num31 = decimal.Add(num31, num13);
			num41 = decimal.Add(num41, num49);
			num42 = decimal.Add(num42, num52);
			num43 = decimal.Add(num43, num55);
			decimal d3 = 0m;
			decimal d4 = 0m;
			decimal d5 = 0m;
			decimal d6 = 0m;
			decimal num67 = 0m;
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
				num67 = Conversions.ToDecimal(sqlDataReader.GetValue(12));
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
			decimal num68 = CheckEmploymentDayCalendarYear(intEmployeeCode, datBeginCoverage, datEndCoverage);
			if (decimal.Compare(num68, 365m) > 0)
			{
				num68 = 365m;
			}
			intGlobeAnnualEmployeeEmploymentCalendarYearDays = Convert.ToInt32(decimal.Add(new decimal(intGlobeAnnualEmployeeEmploymentCalendarYearDays), num68));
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
			decimal num69 = 0m;
			decimal num70 = 0m;
			decimal num71 = 0m;
			decimal num72 = 0m;
			if (intGlobeAnnualEmployeeEmploymentCalendarYearDays >= 365)
			{
				flag12 = true;
			}
			if (flag12)
			{
				num69 = GetLeaveWithPay(intEmployeeCode, datBeginCoverage, datEndCoverage);
				num70 = modFunctions.GetCurrentSIL(datEndCoverage, ref strProRata, intEmployeeCode);
				num72 = modFunctions.GetCurrentSalaryRate(intEmployeeCode, datEndCoverage);
				if (decimal.Compare(num69, 0m) == 0)
				{
					if (Operators.CompareString(strProRata, "Y", TextCompare: false) == 0)
					{
						Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num72) * ((double)intGlobeAnnualEmployeeEmploymentCalendarYearDays / 365.0 * Convert.ToDouble(num70)), "#,##0.00"));
					}
					else
					{
						Conversions.ToDecimal(Strings.Format(decimal.Multiply(num72, num70), "#,##0.00"));
					}
				}
				else
				{
					num69 = decimal.Divide(num69, 8m);
					if (decimal.Compare(num69, num70) < 0)
					{
						num71 = decimal.Subtract(num70, num69);
						if (Operators.CompareString(strProRata, "Y", TextCompare: false) == 0)
						{
							Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num72) * ((double)intGlobeAnnualEmployeeEmploymentCalendarYearDays / 365.0 * Convert.ToDouble(num71)), "#,##0.00"));
						}
						else
						{
							Conversions.ToDecimal(Strings.Format(decimal.Multiply(num72, num71), "#,##0.00"));
						}
					}
					else
					{
						num47 = 0m;
					}
				}
			}
			else
			{
				num47 = 0m;
			}
			num23 = decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num23, num7), num17), num18), num35), num36), num45), num47), decimal.Subtract(decimal.Subtract(decimal.Add(num25, num26), num27), num28)), decimal.Subtract(decimal.Subtract(decimal.Add(num3, num4), num5), num6));
			num23 = decimal.Add(num23, num64);
			decimal num73 = 0m;
			sqlCommand.CommandText = "SELECT max_other_benefit, max_health_insurance FROM Table_Annual_Tax WHERE Table_Annual_Tax.[date] <='" + Conversions.ToString(datEndCoverage) + "' ORDER BY Table_Annual_Tax.[date] DESC";
			sqlDataReader = sqlCommand.ExecuteReader();
			num73 = ((!sqlDataReader.Read()) ? 0m : Conversions.ToDecimal(sqlDataReader.GetValue(0)));
			sqlDataReader.Close();
			num23 = decimal.Add(num23, d3);
			num23 = decimal.Add(num23, d8);
			num23 = decimal.Add(num23, num60);
			if (decimal.Compare(num23, num73) > 0)
			{
				if (blnGlobeTaxDue)
				{
					decGlobeAlphaAddTOtherBenefit = decimal.Subtract(num23, num73);
					decGlobeOtherBenefitMax = decimal.Subtract(num73, d3);
				}
				num31 = decimal.Add(num31, decimal.Subtract(num23, num73));
				num23 = num73;
			}
			num58 = decimal.Subtract(decimal.Subtract(decimal.Subtract(decimal.Add(decimal.Add(decimal.Add(num21, num33), num31), num35), num41), num42), num43);
			num58 = decimal.Add(decimal.Add(decimal.Add(num58, d4), d5), d6);
			num58 = decimal.Add(decimal.Add(decimal.Add(num58, d10), d11), d12);
			num58 = decimal.Subtract(num58, d9);
			string text2 = "";
			int num74 = 0;
			decimal num75 = 0m;
			sqlCommand.CommandText = "SELECT TOP 1 Tax_Status.personal_exemption, no_children FROM Tax_Status INNER JOIN Employee_Tax_Status ON Tax_Status.code = Employee_Tax_Status.tax_status_code AND employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [date] <= '" + Conversions.ToString(datEndCoverage) + "' ORDER BY Employee_Tax_Status.[date] DESC";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				text2 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0)));
				num74 = Conversions.ToInteger(sqlDataReader.GetValue(1));
			}
			else
			{
				text2 = "";
				num74 = 0;
			}
			sqlDataReader.Close();
			sqlCommand.CommandText = "SELECT TOP 1 * FROM Table_Annual_Tax WHERE [date] <= '" + Conversions.ToString(datEndCoverage) + "' ORDER BY [date] DESC";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				switch (text2)
				{
				case "Single":
					num75 = Conversions.ToDecimal(sqlDataReader.GetValue(2));
					break;
				case "Married":
					num75 = Conversions.ToDecimal(sqlDataReader.GetValue(3));
					break;
				case "None":
					num75 = 0m;
					break;
				}
				num75 = Conversions.ToDecimal(Operators.AddObject(num75, Operators.MultiplyObject(num74, sqlDataReader.GetValue(4))));
			}
			else
			{
				num75 = 0m;
			}
			sqlDataReader.Close();
			num58 = decimal.Subtract(num58, num75);
			sqlCommand.CommandText = "SELECT from_range, tax_due, percent_over FROM Table_Annual_Tax INNER JOIN Table_Annual_Tax_Detail ON Table_Annual_Tax.code = Table_Annual_Tax_Detail.ref_code WHERE (from_range <= " + Conversions.ToString(num58) + " AND to_range >= " + Conversions.ToString(num58) + ") AND Table_Annual_Tax.[date] <='" + Conversions.ToString(datEndCoverage) + "' ORDER BY Table_Annual_Tax.[date] DESC";
			sqlDataReader = sqlCommand.ExecuteReader();
			num59 = ((!sqlDataReader.Read()) ? 0m : Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(1).ToDouble() + (Convert.ToDouble(num58) - (sqlDataReader.GetSqlMoney(0).ToDouble() - 0.01)) * (sqlDataReader.GetSqlMoney(2).ToDouble() / 100.0), "#.00")));
			sqlDataReader.Close();
			string text3 = "";
			text3 = Strings.Format(num59, "0.00");
			if (Conversions.ToDouble(Strings.Right(text3, 2)) >= 50.0)
			{
				num59 = decimal.Add(decimal.Truncate(num59), 1m);
			}
			else
			{
				num59 = ((decimal.Compare(decimal.Truncate(new decimal(Conversions.ToDouble(text3))), decimal.Truncate(num59)) <= 0) ? decimal.Truncate(num59) : decimal.Add(decimal.Truncate(num59), 1m));
			}
			if (blnGlobeTaxDue)
			{
				num59 = num59;
			}
			else
			{
				num59 = decimal.Subtract(num59, num44);
				num59 = decimal.Subtract(num59, decimal.Subtract(decimal.Add(num67, d13), decGlobeClaimTaxWithheld));
				decGlobeClaimTaxWithheld = decimal.Add(decimal.Add(decGlobeClaimTaxWithheld, num67), d13);
			}
		}
		else if (flag4)
		{
			num58 = decimal.Subtract(decimal.Subtract(decimal.Subtract(decimal.Add(decimal.Add(decimal.Add(num, num15), num13), num17), num49), num52), num55);
			sqlCommand.CommandText = "SELECT from_range, tax_due, percent_over FROM Table_Withholding_Tax INNER JOIN Table_Withholding_Tax_Detail ON Table_Withholding_Tax.code = Table_Withholding_Tax_Detail.ref_code WHERE (from_range <= " + Conversions.ToString(num58) + " AND to_range >= " + Conversions.ToString(num58) + ") AND Table_Withholding_Tax.[date] <='" + Conversions.ToString(datEndCoverage) + "' ORDER BY Table_Withholding_Tax.[date] DESC";
			sqlDataReader = sqlCommand.ExecuteReader();
			num59 = ((!sqlDataReader.Read()) ? 0m : Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(1).ToDouble() + (Convert.ToDouble(num58) - (sqlDataReader.GetSqlMoney(0).ToDouble() - 0.01)) * (sqlDataReader.GetSqlMoney(2).ToDouble() / 100.0), "#.00")));
			sqlDataReader.Close();
		}
		else
		{
			num59 = 0m;
		}
		sqlConnection.Close();
		dataTable = ((Operators.CompareString(strTableMode, "MONTH", TextCompare: false) != 0) ? myMonthDSGrid.Tables["RPPayrollAnnual"] : myMonthDSGrid.Tables["RPPayroll"]);
		if (decimal.Compare(num46, 0m) > 0 && Operators.CompareString(strComputeMode, "ANNUAL", TextCompare: false) == 0)
		{
			array[0] = intEmployeeCode;
			array[1] = dblRefCode;
			array[2] = num63;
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
			dataRow["period_month"] = num63;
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
			dataRow["trip_name"] = 0;
			dataRow["trip_type_code"] = 0;
			dataRow["trip_type_name"] = 0;
			dataTable.Rows.Add(dataRow);
		}
		if (decimal.Compare(num47, 0m) > 0 && Operators.CompareString(strComputeMode, "ANNUAL", TextCompare: false) == 0)
		{
			array[0] = intEmployeeCode;
			array[1] = dblRefCode;
			array[2] = num63;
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
			dataRow["period_month"] = num63;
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
			dataRow["amount"] = num47;
			dataRow["mwe_amount"] = 0;
			dataRow["cola"] = 0;
			dataRow["mwe_cola"] = 0;
			dataRow["trip_code"] = 0;
			dataRow["trip_name"] = 0;
			dataRow["trip_type_code"] = 0;
			dataRow["trip_type_name"] = 0;
			dataTable.Rows.Add(dataRow);
		}
		string[] array7 = new string[4] { "DEC", "DEC", "DEC", "DEC" };
		string[] array8 = new string[4] { "DECER", "DECER", "DECER", "DECER" };
		string[] array9 = new string[4]
		{
			Conversions.ToString(1),
			Conversions.ToString(2),
			Conversions.ToString(3),
			Conversions.ToString(4)
		};
		string[] array10 = new string[4] { "Pagibig", "Philhealth", "SSS", "Withholding Tax" };
		decimal[] array11 = new decimal[4] { num49, num52, num55, num59 };
		decimal[] array12 = new decimal[3]
		{
			num50,
			num51,
			decimal.Add(d, d2)
		};
		int num76 = 0;
		checked
		{
			do
			{
				array[0] = intEmployeeCode;
				array[1] = dblRefCode;
				array[2] = num63;
				array[3] = array7[num76];
				array[4] = 0;
				array[5] = "";
				array[6] = 0;
				array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
				array[8] = array9[num76];
				array[9] = 0;
				array[10] = 0;
				DataRow dataRow = dataTable.Rows.Find(array);
				if (dataRow == null)
				{
					dataRow = dataTable.NewRow();
					dataRow["employee_code"] = intEmployeeCode;
					dataRow["ref_code"] = dblRefCode;
					dataRow["period_month"] = num63;
					dataRow["payroll_type"] = array7[num76];
					dataRow["salary_rate"] = 0;
					dataRow["salary_rate_type"] = "";
					dataRow["day_type_code"] = 0;
					dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
					dataRow["detail_code"] = array9[num76];
					dataRow["detail_name"] = array10[num76];
					dataRow["hour_absent"] = 0;
					dataRow["hour_attendance"] = 0;
					dataRow["remark"] = "";
					dataRow["amount"] = array11[num76];
					dataRow["mwe_amount"] = 0;
					dataRow["cola"] = 0;
					dataRow["mwe_cola"] = 0;
					dataRow["trip_code"] = 0;
					dataRow["trip_name"] = 0;
					dataRow["trip_type_code"] = 0;
					dataRow["trip_type_name"] = 0;
					dataTable.Rows.Add(dataRow);
				}
				num76++;
			}
			while (num76 <= 3);
			if (Operators.CompareString(strTableMode, "MONTH", TextCompare: false) == 0)
			{
				dataTable = myMonthDSGrid.Tables["RPPayrollContribution"];
				int num77 = 0;
				do
				{
					array[0] = intEmployeeCode;
					array[1] = dblRefCode;
					array[2] = num63;
					array[3] = array7[num77];
					array[4] = 0;
					array[5] = "";
					array[6] = 0;
					array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
					array[8] = array9[num77];
					array[9] = 0;
					array[10] = 0;
					DataRow dataRow = dataTable.Rows.Find(array);
					if (dataRow == null)
					{
						dataRow = dataTable.NewRow();
						dataRow["employee_code"] = intEmployeeCode;
						dataRow["ref_code"] = dblRefCode;
						dataRow["period_month"] = num63;
						dataRow["payroll_type"] = array7[num77];
						dataRow["salary_rate"] = 0;
						dataRow["salary_rate_type"] = "";
						dataRow["day_type_code"] = 0;
						dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
						dataRow["detail_code"] = array9[num77];
						dataRow["detail_name"] = array10[num77];
						dataRow["hour_absent"] = 0;
						dataRow["hour_attendance"] = 0;
						dataRow["remark"] = "";
						dataRow["amount"] = array12[num77];
						dataRow["mwe_amount"] = 0;
						dataRow["cola"] = 0;
						dataRow["mwe_cola"] = 0;
						dataRow["trip_code"] = 0;
						dataRow["trip_name"] = 0;
						dataRow["trip_type_code"] = 0;
						dataRow["trip_type_name"] = 0;
						dataTable.Rows.Add(dataRow);
					}
					num77++;
				}
				while (num77 <= 2);
			}
			if (Operators.CompareString(strTableMode, "MONTH", TextCompare: false) != 0)
			{
				return;
			}
			dataTable = myMonthDSGrid.Tables["RPPayrollContribution"];
			int num78 = 0;
			do
			{
				array[0] = intEmployeeCode;
				array[1] = dblRefCode;
				array[2] = num63;
				array[3] = array8[num78];
				array[4] = 0;
				array[5] = "";
				array[6] = 0;
				array[7] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
				array[8] = array9[num78];
				array[9] = 0;
				array[10] = 0;
				DataRow dataRow = dataTable.Rows.Find(array);
				if (dataRow == null)
				{
					dataRow = dataTable.NewRow();
					dataRow["employee_code"] = intEmployeeCode;
					dataRow["ref_code"] = dblRefCode;
					dataRow["period_month"] = num63;
					dataRow["payroll_type"] = array8[num78];
					dataRow["salary_rate"] = 0;
					dataRow["salary_rate_type"] = "";
					dataRow["day_type_code"] = 0;
					dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
					dataRow["detail_code"] = array9[num78];
					dataRow["detail_name"] = array10[num78];
					dataRow["hour_absent"] = 0;
					dataRow["hour_attendance"] = 0;
					dataRow["remark"] = "";
					dataRow["amount"] = array12[num78];
					dataRow["mwe_amount"] = 0;
					dataRow["cola"] = 0;
					dataRow["mwe_cola"] = 0;
					dataRow["trip_code"] = 0;
					dataRow["trip_name"] = 0;
					dataRow["trip_type_code"] = 0;
					dataRow["trip_type_name"] = 0;
					dataTable.Rows.Add(dataRow);
				}
				num78++;
			}
			while (num78 <= 2);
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
			dataRow["trip_name"] = 0;
			dataRow["trip_type_code"] = 0;
			dataRow["trip_type_name"] = 0;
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
		sqlCommand.CommandText = "SELECT Payroll_Hidden_Benefit.ref_code, SUM(amount) AS amount FROM Payroll_Hidden_Benefit INNER JOIN Payroll ON Payroll_Hidden_Benefit.ref_code = Payroll.ref_code WHERE Payroll_Hidden_Benefit.ref_code = " + Conversions.ToString(dblRefCode) + " AND employee_code = " + Conversions.ToString(intEmployeeCode) + " GROUP BY Payroll_Hidden_Benefit.ref_code";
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
				dataRow["trip_name"] = 0;
				dataRow["trip_type_code"] = 0;
				dataRow["trip_type_name"] = 0;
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
					dataRow["trip_name"] = 0;
					dataRow["trip_type_code"] = 0;
					dataRow["trip_type_name"] = 0;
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
					dataRow["trip_name"] = 0;
					dataRow["trip_type_code"] = 0;
					dataRow["trip_type_name"] = 0;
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
		decimal d3 = 0m;
		decimal num15 = 0m;
		decimal d4 = 0m;
		string companyPeriodSchedule = modFunctions.GetCompanyPeriodSchedule();
		int num16 = modFunctions.GetCompanyMonthlyRateMinimumDay();
		blnPass = true;
		DataTable dataTable = ((Operators.CompareString(strTableMode, "MONTH", TextCompare: false) != 0) ? myMonthDSGrid.Tables["RPPayrollAnnual"] : myMonthDSGrid.Tables["RPPayroll"]);
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		int num17 = 0;
		checked
		{
			int intDayRateCounter = default;
			int intMonthRateCounter = default;
			SqlDataReader sqlDataReader;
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
								dataRow["trip_name"] = 0;
								dataRow["trip_type_code"] = 0;
								dataRow["trip_type_name"] = 0;
								dataTable.Rows.Add(dataRow);
							}
							else
							{
								dataRow["hour_attendance"] = Operators.AddObject(dataRow["hour_attendance"], num4);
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
									dataRow["hour_undertime"] = num7;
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
					int num18 = 0;
					sqlCommand.CommandText = "SELECT [start_date], end_date FROM Employee_Employment WHERE '" + Conversions.ToString(dateTime) + "' <= end_date AND '" + Conversions.ToString(dateTime2) + "' >= [start_date] AND employee_code = " + Conversions.ToString(intEmployeeCode);
					sqlDataReader = sqlCommand.ExecuteReader();
					if (sqlDataReader.Read())
					{
						num18 = ((!Operators.ConditionalCompareObjectLess(sqlDataReader.GetValue(0), dateTime, TextCompare: false)) ? ((int)(DateAndTime.DateDiff(DateInterval.Day, Conversions.ToDate(sqlDataReader.GetValue(0)), Conversions.ToDate(sqlDataReader.GetValue(1))) + 1)) : ((int)(DateAndTime.DateDiff(DateInterval.Day, dateTime, Conversions.ToDate(sqlDataReader.GetValue(1))) + 1)));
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
						d4 = Conversions.ToDecimal(sqlDataReader2.GetValue(0));
						Conversions.ToDecimal(sqlDataReader2.GetValue(1));
					}
					sqlDataReader2.Close();
					sqlCommand2.CommandText = "SELECT Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, period_month, SUM([absent]) AS [absent], SUM(present) AS present, SUM(tardiness) AS tardiness, SUM(undertime) AS undertime FROM Payroll_Attendance INNER JOIN Payroll ON Payroll_Attendance.ref_code = Payroll.ref_code WHERE day_type_code = " + Conversions.ToString(1) + " AND Payroll_Attendance.ref_code = " + Conversions.ToString(dblRefCode) + " AND date_day BETWEEN '" + Strings.Format(dateTime, "MM/dd/yyyy") + "' AND '" + Strings.Format(dateTime2, "MM/dd/yyyy") + "' GROUP BY  Payroll_Attendance.ref_code, salary, salary_type, eemr, mwe, day_type_code, period_month";
					sqlDataReader2 = sqlCommand2.ExecuteReader();
					if (sqlDataReader2.Read())
					{
						num8 = Conversions.ToDecimal(sqlDataReader2.GetValue(1));
						text = Conversions.ToString(sqlDataReader2.GetValue(2));
						d3 = Conversions.ToDecimal(sqlDataReader2.GetValue(3));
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
						d2 = Conversions.ToDecimal(Strings.Format(decimal.Divide(decimal.Multiply(num8, 12m), d3), "#,###.##"));
						if (!((Operators.CompareString(modVariable.strShareCompanyConnectionName, "Kainitz", TextCompare: false) == 0) | (Operators.CompareString(modVariable.strShareCompanyConnectionName, "Signal", TextCompare: false) == 0)))
						{
							if (DateTime.Compare(dateTime, Conversions.ToDate("02/25/2025")) > 0)
							{
								num15 = ((decimal.Compare(decimal.Divide(num4, 8m), new decimal(num16)) < 0) ? decimal.Multiply(decimal.Multiply(d2, decimal.Divide(num4, 8m)), d) : decimal.Subtract(d2: (decimal.Compare(decimal.Divide(num5, 8m), d4) < 0) ? decimal.Multiply(decimal.Multiply(d2, decimal.Divide(num5, 8m)), d) : decimal.Divide(num8, 2m), d1: decimal.Divide(num8, 2m)));
							}
							else
							{
								num15 = ((num18 < num16) ? decimal.Multiply(decimal.Multiply(d2, decimal.Divide(num4, 8m)), d) : decimal.Subtract(d2: (decimal.Compare(decimal.Divide(num5, 8m), d4) < 0) ? decimal.Multiply(decimal.Multiply(d2, decimal.Divide(num5, 8m)), d) : decimal.Divide(num8, 2m), d1: decimal.Divide(num8, 2m)));
							}
						}
						else if (DateTime.Compare(dateTime, Conversions.ToDate("05/25/2025")) > 0)
						{
							num15 = ((decimal.Compare(decimal.Divide(num4, 8m), new decimal(num16)) < 0) ? decimal.Multiply(decimal.Multiply(d2, decimal.Divide(num4, 8m)), d) : decimal.Subtract(d2: (decimal.Compare(decimal.Divide(num5, 8m), d4) < 0) ? decimal.Multiply(decimal.Multiply(d2, decimal.Divide(num5, 8m)), d) : decimal.Divide(num8, 2m), d1: decimal.Divide(num8, 2m)));
						}
						else
						{
							num16 = 11;
							num15 = ((num18 < num16) ? decimal.Multiply(decimal.Multiply(d2, decimal.Divide(num4, 8m)), d) : decimal.Subtract(d2: (decimal.Compare(decimal.Divide(num5, 8m), d4) < 0) ? decimal.Multiply(decimal.Multiply(d2, decimal.Divide(num5, 8m)), d) : decimal.Divide(num8, 2m), d1: decimal.Divide(num8, 2m)));
						}
						if (Operators.CompareString(text2, "Y", TextCompare: false) != 0)
						{
							if (Operators.CompareString(text2, "N", TextCompare: false) == 0)
							{
								num2 = num15;
								num3 = 0m;
							}
						}
						else
						{
							num2 = 0m;
							num3 = num15;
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
							dataRow["trip_name"] = 0;
							dataRow["trip_type_code"] = 0;
							dataRow["trip_type_name"] = 0;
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
							d3 = Conversions.ToDecimal(sqlDataReader.GetValue(3));
							text2 = Conversions.ToString(sqlDataReader.GetValue(4));
							num14 = Conversions.ToInteger(sqlDataReader.GetValue(5));
							d = Conversions.ToDecimal(sqlDataReader.GetValue(6));
							num4 = Conversions.ToDecimal(sqlDataReader.GetValue(9));
							num6 = Conversions.ToDecimal(sqlDataReader.GetValue(10));
							num7 = Conversions.ToDecimal(sqlDataReader.GetValue(11));
							num9 = Conversions.ToInteger(sqlDataReader.GetValue(7));
							d2 = Conversions.ToDecimal(Strings.Format(decimal.Divide(decimal.Multiply(num8, 12m), d3), "#,###.##"));
							num15 = decimal.Multiply(decimal.Multiply(d2, decimal.Divide(num4, 8m)), d);
							if (Operators.CompareString(text2, "Y", TextCompare: false) != 0)
							{
								if (Operators.CompareString(text2, "N", TextCompare: false) == 0)
								{
									num2 = num15;
									num3 = 0m;
								}
							}
							else
							{
								num2 = 0m;
								num3 = num15;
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
								dataRow["trip_name"] = 0;
								dataRow["trip_type_code"] = 0;
								dataRow["trip_type_name"] = 0;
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
								d3 = Conversions.ToDecimal(sqlDataReader2.GetValue(3));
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
								d2 = Conversions.ToDecimal(Strings.Format(decimal.Divide(decimal.Multiply(num8, 12m), d3), "#,###.##"));
								num15 = decimal.Multiply(decimal.Multiply(d2, decimal.Divide(num4, 8m)), d);
								if (Operators.CompareString(text2, "Y", TextCompare: false) != 0)
								{
									if (Operators.CompareString(text2, "N", TextCompare: false) == 0)
									{
										num2 = num15;
										num3 = 0m;
									}
								}
								else
								{
									num2 = 0m;
									num3 = num15;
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
									dataRow["trip_name"] = 0;
									dataRow["trip_type_code"] = 0;
									dataRow["trip_type_name"] = 0;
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
							d3 = Conversions.ToDecimal(sqlDataReader.GetValue(3));
							text2 = Conversions.ToString(sqlDataReader.GetValue(4));
							num14 = Conversions.ToInteger(sqlDataReader.GetValue(5));
							d = Conversions.ToDecimal(sqlDataReader.GetValue(6));
							num4 = Conversions.ToDecimal(sqlDataReader.GetValue(9));
							num6 = Conversions.ToDecimal(sqlDataReader.GetValue(10));
							num7 = Conversions.ToDecimal(sqlDataReader.GetValue(11));
							num9 = Conversions.ToInteger(sqlDataReader.GetValue(7));
							d2 = Conversions.ToDecimal(Strings.Format(decimal.Divide(decimal.Multiply(num8, 12m), d3), "#,###.##"));
							num15 = decimal.Multiply(decimal.Multiply(d2, decimal.Divide(num4, 8m)), d);
							if (Operators.CompareString(text2, "Y", TextCompare: false) != 0)
							{
								if (Operators.CompareString(text2, "N", TextCompare: false) == 0)
								{
									num2 = num15;
									num3 = 0m;
								}
							}
							else
							{
								num2 = 0m;
								num3 = num15;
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
								dataRow["trip_name"] = 0;
								dataRow["trip_type_code"] = 0;
								dataRow["trip_type_name"] = 0;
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
								num15 = decimal.Multiply(decimal.Multiply(num8, decimal.Divide(num4, 8m)), d);
								if (Operators.CompareString(text2, "Y", TextCompare: false) != 0)
								{
									if (Operators.CompareString(text2, "N", TextCompare: false) == 0)
									{
										num2 = num15;
										num3 = 0m;
									}
								}
								else
								{
									num2 = 0m;
									num3 = num15;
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
									dataRow["mwe"] = text2;
									dataRow["trip_code"] = 0;
									dataRow["trip_name"] = 0;
									dataRow["trip_type_code"] = 0;
									dataRow["trip_type_name"] = 0;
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
						Conversions.ToDecimal(sqlDataReader.GetValue(4));
						text2 = Conversions.ToString(sqlDataReader.GetValue(5));
						num10 = Conversions.ToInteger(sqlDataReader.GetValue(6));
						text3 = Conversions.ToString(sqlDataReader.GetValue(7));
						num11 = Conversions.ToDecimal(sqlDataReader.GetValue(8));
						object value = sqlDataReader.GetValue(2);
						if (Operators.ConditionalCompareObjectEqual(value, "M", TextCompare: false))
						{
							d2 = Conversions.ToDecimal(Strings.Format(decimal.Divide(decimal.Multiply(num8, 12m), d3), "#,###.##"));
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
							dataRow["trip_name"] = 0;
							dataRow["trip_type_code"] = 0;
							dataRow["trip_type_name"] = 0;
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
						Conversions.ToDecimal(sqlDataReader.GetValue(4));
						text2 = Conversions.ToString(sqlDataReader.GetValue(5));
						num10 = Conversions.ToInteger(sqlDataReader.GetValue(6));
						text3 = Conversions.ToString(sqlDataReader.GetValue(7));
						num11 = Conversions.ToDecimal(sqlDataReader.GetValue(8));
						object value2 = sqlDataReader.GetValue(2);
						if (Operators.ConditionalCompareObjectEqual(value2, "M", TextCompare: false))
						{
							d2 = Conversions.ToDecimal(Strings.Format(decimal.Divide(decimal.Multiply(num8, 12m), d3), "#,###.##"));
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
							dataRow["trip_name"] = 0;
							dataRow["trip_type_code"] = 0;
							dataRow["trip_type_name"] = 0;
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
				num17++;
			}
			while (num17 <= 1);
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
					dataRow["detail_name"] = "Ecola";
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
					dataRow["trip_name"] = 0;
					dataRow["trip_type_code"] = 0;
					dataRow["trip_type_name"] = 0;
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
			int num19 = 0;
			do
			{
				sqlCommand.CommandText = "SELECT ref_code, SUM(cola_amount) AS cola_amount, SUM(mwecola_amount) AS  mwecola_amount FROM ( SELECT ref_code, day_type_code, cola, mwe, CASE mwe WHEN 'N' THEN CASE WHEN present > 0 THEN cola " + array3[num19] + " ELSE 0 END ELSE 0 END AS cola_amount, CASE mwe WHEN 'Y' THEN CASE WHEN present > 0 THEN cola " + array3[num19] + " ELSE 0 END ELSE 0 END AS mwecola_amount FROM ( SELECT ref_code, date_day, day_type_code, cola, mwe, SUM([absent]) AS [absent], SUM(present) AS present FROM Payroll_Attendance WHERE day_type_code IN (" + array2[num19] + ") AND ref_code = " + Conversions.ToString(dblRefCode) + " GROUP BY ref_code, date_day, day_type_code, cola, mwe  ) AS Payroll_ECOLA) AS Payroll_ECOLA GROUP BY ref_code";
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
						dataRow["trip_name"] = 0;
						dataRow["trip_type_code"] = 0;
						dataRow["trip_type_name"] = 0;
						dataTable.Rows.Add(dataRow);
					}
					else
					{
						dataRow["cola"] = Operators.AddObject(dataRow["cola"], num12);
						dataRow["mwe_cola"] = Operators.AddObject(dataRow["mwe_cola"], num13);
					}
				}
				sqlDataReader.Close();
				num19++;
			}
			while (num19 <= 2);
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
		string[] array3 = new string[8] { "Payroll_Adjustment", "Payroll_DeMinimis_Benefit", "Payroll_Insurance", "Payroll_Other_Benefit", "Payroll_Other_Form_Compensation", "Payroll_Loan", "Payroll_Loan", "Payroll_Loan" };
		string[] array4 = new string[8] { "Adjustment", "Benefit", "Benefit", "Benefit", "Other_Form_Compensation", "Company_Loan", "Pagibig_Loan", "SSS_Loan" };
		string[] array5 = new string[8] { "adjustment_code", "benefit_code", "benefit_code", "benefit_code", "other_form_compensation_code", "C", "P", "S" };
		string[] array6 = new string[8] { "Payroll_Adjustment.remark", "'' AS remark", "'' AS remark", "'' AS remark", "'' AS remark", "Company Loan", "Pagibig Loan", "SSS Loan" };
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
					for (int i = num; i <= 4; i++)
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
									dataRow["trip_name"] = 0;
									dataRow["trip_type_code"] = 0;
									dataRow["trip_type_name"] = 0;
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
			for (int j = num; j <= 7; j++)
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
							dataRow["trip_name"] = 0;
							dataRow["trip_type_code"] = 0;
							dataRow["trip_type_name"] = 0;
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
				dataTable = ((Operators.CompareString(strTableMode, "MONTH", TextCompare: false) != 0) ? myMonthDSGrid.Tables["RPPayrollDeMinimisAnnual"] : myMonthDSGrid.Tables["RPPayrollDeMinimis"]);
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
		string text = "";
		blnPass = true;
		if (opt1604CF.Checked && Operators.CompareString(txtFilePath.Text, "", TextCompare: false) == 0)
		{
			modMessages.BlankError("FILE PATH");
			blnPass = false;
		}
		if (!blnPass)
		{
			return;
		}
		Enabled = false;
		if (optContributionPaymentList.Checked)
		{
			text = "SELECT 'Pag-ibig' AS type, date_paid, pagibig_period AS cover_period, sbr_no, amount FROM Pagibig_Payment WHERE pagibig_period BETWEEN '01/01/" + Conversions.ToString(nudOtherYear.Value) + "' AND '12/31/" + Conversions.ToString(nudOtherYear.Value) + "' UNION  SELECT 'SSS' AS type, date_paid, sss_period AS cover_period, sbr_no, amount FROM SSS_Payment WHERE sss_period BETWEEN '01/01/" + Conversions.ToString(nudOtherYear.Value) + "' AND '12/31/" + Conversions.ToString(nudOtherYear.Value) + "' UNION  SELECT 'Philhealth' AS type, date_paid, philhealth_period AS cover_period, acknowledgement_no AS sbr_no, amount  FROM Philhealth_Payment WHERE philhealth_period BETWEEN '01/01/" + Conversions.ToString(nudOtherYear.Value) + "' AND '12/31/" + Conversions.ToString(nudOtherYear.Value) + "' UNION  SELECT 'Withholding Tax' AS type, date_paid, withholding_tax_period AS cover_period, sbr_no, amount  FROM Withholding_Tax_Payment WHERE withholding_tax_period BETWEEN '01/01/" + Conversions.ToString(nudOtherYear.Value) + "' AND '12/31/" + Conversions.ToString(nudOtherYear.Value) + "'";
			frmRPViewerReport2.strReportForm = "frmRPPayment";
			frmRPViewerReport2.strReportSubTitle = "FOR THE YEAR " + Conversions.ToString(nudOtherYear.Value);
			frmRPViewerReport2.strReportTable = "RPPaymentContributionList";
			frmRPViewerReport2.strReportType = "Payment Contribution List";
			frmRPViewerReport2.strReportSql = text;
			frmRPViewerReport2.dblReportArrayNumber = 0m;
			frmRPViewerReport2.blnNeedRunSQL = true;
			frmRPViewerReport2.strFormType = "REPORT";
			frmRPViewerReport2.Show();
			frmRPViewerReport2.ProcessReport();
			Enabled = true;
			return;
		}
		MonthGridDelete();
		MonthFill(0.0);
		PaymentGridDelete();
		PaymentFill(0.0);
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
		int num = 1;
		checked
		{
			do
			{
				nudOtherMonth.Value = new decimal(num);
				myMonthDSGrid.Tables[6].Clear();
				if (intGlobeSelectedPeriodMonth == 12)
				{
					flag2 = true;
				}
				sqlCommand.CommandText = "SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, Payroll.ref_code, from_date, compute_pagibig, compute_philhealth, compute_SSS, compute_tax FROM Payroll INNER JOIN Employee ON Payroll.employee_code = Employee.code WHERE period_month = " + Conversions.ToString(intGlobeSelectedPeriodMonth) + " AND period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear);
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					do
					{
						string strName = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5))));
						flag = false;
						decGlobePrintedFor13thMonth = 0m;
						intGlobeAnnualEmployeeEmploymentCalendarYearDays = 0;
						decGlobeClaimTaxWithheld = 0m;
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
					}
					while (sqlDataReader.Read());
				}
				sqlDataReader.Close();
				num++;
			}
			while (num <= 12);
			sqlConnection.Close();
			if (optContributionIndividual.Checked | optContributionIndividualStyle2.Checked | optContributionIndividualDate.Checked | optPagibig.Checked | optPhilhealth.Checked | optSSS.Checked | optPagibigLoan.Checked | optSSSLoan.Checked | optWithheldTaxStyle2.Checked)
			{
				sqlConnection.Open();
				sqlCommand.Connection = sqlConnection;
				sqlCommand.CommandText = "SELECT Employee.code, period_month, period_year FROM Payroll INNER JOIN Employee ON Payroll.employee_code = Employee.code WHERE period_month BETWEEN 1 AND 12 AND period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear);
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					do
					{
						ComputePaymentIndividual(Conversions.ToInteger(sqlDataReader.GetValue(1)), Conversions.ToInteger(sqlDataReader.GetValue(0)));
					}
					while (sqlDataReader.Read());
				}
				sqlDataReader.Close();
				sqlConnection.Close();
			}
			else
			{
				int num2 = 1;
				do
				{
					if (optContribution.Checked)
					{
						ComputePayment(num2, "Contribution");
					}
					else if (optLoan.Checked)
					{
						ComputePayment(num2, "Loan");
					}
					else if (optWithheldTax.Checked)
					{
						ComputePayment(num2, "Withholding Tax");
					}
					else if (opt1604CF.Checked)
					{
						ComputePayment(num2, "Withholding Tax");
					}
					num2++;
				}
				while (num2 <= 12);
			}
			if (opt1604CF.Checked)
			{
				Compute1604CF();
				modMessages.DoneFileInfo();
				Enabled = true;
			}
			else if (blnPass)
			{
				frmRPViewerReport2.strReportForm = "frmRPPayment";
				frmRPViewerReport2.strReportSubTitle = "FOR THE YEAR " + Conversions.ToString(nudOtherYear.Value);
				frmRPViewerReport2.myPublicDS = myPaymentDSGrid;
				frmRPViewerReport2.strFormType = "REPORT";
				frmRPViewerReport2.strReportTable = "RPPayment";
				if (optContribution.Checked)
				{
					frmRPViewerReport2.strReportType = "Contribution";
				}
				else if (optLoan.Checked)
				{
					frmRPViewerReport2.strReportType = "Loan";
				}
				else if (optWithheldTax.Checked)
				{
					frmRPViewerReport2.strReportType = "Withholding Tax";
				}
				else if (optContributionIndividual.Checked)
				{
					if (optEEandER.Checked)
					{
						frmRPViewerReport2.strReportType = "Contribution Individual Employee Detail";
						frmRPViewerReport2.strReportTable = "RPIndividualPaymentDetail";
					}
					else
					{
						frmRPViewerReport2.strReportType = "Contribution Individual Employee";
						frmRPViewerReport2.strReportTable = "RPIndividualPayment";
					}
				}
				else if (optContributionIndividualStyle2.Checked)
				{
					frmRPViewerReport2.strReportType = "Contribution Individual Employee Style 2";
					frmRPViewerReport2.strReportTable = "RPIndividualPayment";
				}
				else if (optContributionIndividualDate.Checked)
				{
					frmRPViewerReport2.strReportType = "Contribution Individual Date";
					frmRPViewerReport2.strReportTable = "RPIndividualPayment";
				}
				else if (optPagibig.Checked)
				{
					frmRPViewerReport2.strReportType = "Contribution Individual Pagibig";
					frmRPViewerReport2.strReportTable = "RPIndividualPayment";
				}
				else if (optPhilhealth.Checked)
				{
					frmRPViewerReport2.strReportType = "Contribution Individual Philhealth";
					frmRPViewerReport2.strReportTable = "RPIndividualPayment";
				}
				else if (optSSS.Checked)
				{
					frmRPViewerReport2.strReportType = "Contribution Individual SSS";
					frmRPViewerReport2.strReportTable = "RPIndividualPayment";
				}
				else if (optPagibigLoan.Checked)
				{
					frmRPViewerReport2.strReportType = "Contribution Individual Pagibig Loan";
					frmRPViewerReport2.strReportTable = "RPIndividualPayment";
				}
				else if (optSSSLoan.Checked)
				{
					frmRPViewerReport2.strReportType = "Contribution Individual SSS Loan";
					frmRPViewerReport2.strReportTable = "RPIndividualPayment";
				}
				else if (optWithheldTaxStyle2.Checked)
				{
					frmRPViewerReport2.strReportType = "Contribution Individual Withheld Tax";
					frmRPViewerReport2.strReportTable = "RPIndividualPayment";
				}
				if (!(optContribution.Checked | optLoan.Checked | optWithheldTax.Checked | optWithheldTaxStyle2.Checked))
				{
					if (optEE.Checked)
					{
						frmRPViewerReport2.strReportSubTitle = "FOR THE YEAR " + Conversions.ToString(nudOtherYear.Value) + " (EE Only)";
					}
					else if (optER.Checked)
					{
						frmRPViewerReport2.strReportSubTitle = "FOR THE YEAR " + Conversions.ToString(nudOtherYear.Value) + " (ER Only)";
					}
					else
					{
						frmRPViewerReport2.strReportSubTitle = "FOR THE YEAR " + Conversions.ToString(nudOtherYear.Value) + " (EE + ER Only)";
					}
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
	}

	private void frmRPPayment_Load(object sender, EventArgs e)
	{
		txtNoofSheets.lblAssign = lblNoofSheet;
		txtFilePath.lblAssign = lblFilePath;
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		nudOtherMonth.Value = 12m;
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
		MonthFill(0.0);
		PaymentFill(0.0);
		strTripFeatureON = modFunctions.GetCompanyFeatureTrip();
	}

	private void nudOtherMonth_ValueChanged(object sender, EventArgs e)
	{
		CheckPeriod();
	}

	private void nudOtherYear_ValueChanged(object sender, EventArgs e)
	{
		CheckPeriod();
	}

	private void opt1604CF_CheckedChanged(object sender, EventArgs e)
	{
		if (opt1604CF.Checked)
		{
			txtNoofSheets.Enabled = true;
			txtFilePath.Enabled = true;
			btnSVPath.Enabled = true;
			grpName.Visible = true;
			return;
		}
		txtNoofSheets.Enabled = false;
		txtNoofSheets.Clear();
		txtFilePath.Enabled = false;
		txtFilePath.Clear();
		btnSVPath.Enabled = false;
		if (optContributionIndividual.Checked | optContributionIndividualStyle2.Checked | optContributionIndividualDate.Checked | optPagibig.Checked | optPhilhealth.Checked | optSSS.Checked)
		{
			grpName.Visible = false;
			grpDetail.Visible = true;
		}
		else
		{
			grpName.Visible = true;
			grpDetail.Visible = false;
		}
		if (optPagibig.Checked | optSSS.Checked | optPhilhealth.Checked)
		{
			optEEandER.Enabled = false;
			if (optEEandER.Checked)
			{
				optEEplusER.Checked = true;
			}
		}
		else
		{
			optEEandER.Enabled = true;
		}
	}

	private void btnSVPath_Click(object sender, EventArgs e)
	{
		sdlgFile.FileName = Conversions.ToString(nudOtherYear.Value) + "1604CF";
		if (sdlgFile.ShowDialog() == DialogResult.OK)
		{
			new FileInfo(sdlgFile.FileName);
			txtFilePath.Text = sdlgFile.FileName;
		}
	}
}
