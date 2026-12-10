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
using System.Text;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Payroll_App.My;

namespace Payroll_App;

[DesignerGenerated]
public class frmRPBIRAlphalist1604CF : frmOK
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
	[AccessedThroughProperty("pnlSchedule")]
	private Panel _pnlSchedule;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFilePath")]
	private Label _lblFilePath;

	[CompilerGenerated]
	[AccessedThroughProperty("grpType")]
	private GroupBox _grpType;

	[CompilerGenerated]
	[AccessedThroughProperty("optFileDAT")]
	private RadioButton _optFileDAT;

	[CompilerGenerated]
	[AccessedThroughProperty("optFile2316")]
	private RadioButton _optFile2316;

	[CompilerGenerated]
	[AccessedThroughProperty("optPaper")]
	private RadioButton _optPaper;

	[CompilerGenerated]
	[AccessedThroughProperty("txtFilePath")]
	private ccTextBox _txtFilePath;

	[CompilerGenerated]
	[AccessedThroughProperty("btnSVPath")]
	private Button _btnSVPath;

	[CompilerGenerated]
	[AccessedThroughProperty("grpSchedule")]
	private GroupBox _grpSchedule;

	[CompilerGenerated]
	[AccessedThroughProperty("opt72")]
	private RadioButton _opt72;

	[CompilerGenerated]
	[AccessedThroughProperty("opt74")]
	private RadioButton _opt74;

	[CompilerGenerated]
	[AccessedThroughProperty("opt73")]
	private RadioButton _opt73;

	[CompilerGenerated]
	[AccessedThroughProperty("opt71")]
	private RadioButton _opt71;

	[CompilerGenerated]
	[AccessedThroughProperty("opt75")]
	private RadioButton _opt75;

	[CompilerGenerated]
	[AccessedThroughProperty("grpKind")]
	private GroupBox _grpKind;

	[CompilerGenerated]
	[AccessedThroughProperty("optLeft")]
	private RadioButton _optLeft;

	[CompilerGenerated]
	[AccessedThroughProperty("optRight")]
	private RadioButton _optRight;

	[CompilerGenerated]
	[AccessedThroughProperty("optShort")]
	private RadioButton _optShort;

	[CompilerGenerated]
	[AccessedThroughProperty("sdlgFile")]
	private SaveFileDialog _sdlgFile;

	[CompilerGenerated]
	[AccessedThroughProperty("sdlgFolder")]
	private FolderBrowserDialog _sdlgFolder;

	[CompilerGenerated]
	[AccessedThroughProperty("grdEmployee")]
	private DataGridView _grdEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("optFile23162018")]
	private RadioButton _optFile23162018;

	[CompilerGenerated]
	[AccessedThroughProperty("prbProgress")]
	private ProgressBar _prbProgress;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlProgressBar")]
	private Panel _pnlProgressBar;

	[CompilerGenerated]
	[AccessedThroughProperty("optPaperAnnexF")]
	private RadioButton _optPaperAnnexF;

	[CompilerGenerated]
	[AccessedThroughProperty("optPD851")]
	private RadioButton _optPD851;

	[CompilerGenerated]
	[AccessedThroughProperty("optFileDAT2021")]
	private RadioButton _optFileDAT2021;

	[CompilerGenerated]
	[AccessedThroughProperty("optSchedule1")]
	private RadioButton _optSchedule1;

	[CompilerGenerated]
	[AccessedThroughProperty("optPaper2316List")]
	private RadioButton _optPaper2316List;

	[CompilerGenerated]
	[AccessedThroughProperty("optSchedule2")]
	private RadioButton _optSchedule2;

	[CompilerGenerated]
	[AccessedThroughProperty("optFile23162021")]
	private RadioButton _optFile23162021;

	[CompilerGenerated]
	[AccessedThroughProperty("optFileDAT72")]
	private RadioButton _optFileDAT72;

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

	private bool blnGlobeTaxDue;

	private decimal decGlobeOtherBenefitMax;

	private decimal decGlobeAlphaAddTOtherBenefit;

	private decimal decGlobeAlphaAddTDeMinimis;

	private int intGlobeAlphaSelectedYear;

	private string strGlobeEmployerTIN;

	private string strGlobeEmployerTINExtra;

	private decimal decGlobeAlphaMinisDeMinimis;

	private decimal decGlobeAlphaPlus13thDeMinimis;

	private DateTime datGlobeBeginCalendarYear;

	private DateTime datGlobeEndCalendarYear;

	private int intGlobeSelectedPeriodMonth;

	private int intGlobeSelectedPeriodYear;

	private DateTime datGlobeGetStartingYearFromCheckPeriod;

	private string strTripFeatureON;

	private SqlDataAdapter myMonthDAGrid;

	private DataSet myMonthDSGrid;

	private SqlDataAdapter myAlphalistDAGrid;

	private DataSet myAlphalistDSGrid;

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

	internal virtual Panel pnlSchedule
	{
		[CompilerGenerated]
		get
		{
			return _pnlSchedule;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlSchedule = value;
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

	internal virtual RadioButton optFileDAT
	{
		[CompilerGenerated]
		get
		{
			return _optFileDAT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optFileDAT_CheckedChanged;
			RadioButton radioButton = _optFileDAT;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optFileDAT = value;
			radioButton = _optFileDAT;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optFile2316
	{
		[CompilerGenerated]
		get
		{
			return _optFile2316;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optFile2316_CheckedChanged;
			RadioButton radioButton = _optFile2316;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optFile2316 = value;
			radioButton = _optFile2316;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optPaper
	{
		[CompilerGenerated]
		get
		{
			return _optPaper;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optPaper_CheckedChanged;
			RadioButton radioButton = _optPaper;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optPaper = value;
			radioButton = _optPaper;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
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

	internal virtual GroupBox grpSchedule
	{
		[CompilerGenerated]
		get
		{
			return _grpSchedule;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpSchedule = value;
		}
	}

	internal virtual RadioButton opt72
	{
		[CompilerGenerated]
		get
		{
			return _opt72;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = opt72_CheckedChanged;
			RadioButton radioButton = _opt72;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_opt72 = value;
			radioButton = _opt72;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton opt74
	{
		[CompilerGenerated]
		get
		{
			return _opt74;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = opt74_CheckedChanged;
			RadioButton radioButton = _opt74;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_opt74 = value;
			radioButton = _opt74;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton opt73
	{
		[CompilerGenerated]
		get
		{
			return _opt73;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = opt73_CheckedChanged;
			RadioButton radioButton = _opt73;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_opt73 = value;
			radioButton = _opt73;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton opt71
	{
		[CompilerGenerated]
		get
		{
			return _opt71;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = opt71_CheckedChanged;
			RadioButton radioButton = _opt71;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_opt71 = value;
			radioButton = _opt71;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton opt75
	{
		[CompilerGenerated]
		get
		{
			return _opt75;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = opt75_CheckedChanged;
			RadioButton radioButton = _opt75;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_opt75 = value;
			radioButton = _opt75;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpKind
	{
		[CompilerGenerated]
		get
		{
			return _grpKind;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpKind = value;
		}
	}

	internal virtual RadioButton optLeft
	{
		[CompilerGenerated]
		get
		{
			return _optLeft;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optLeft = value;
		}
	}

	internal virtual RadioButton optRight
	{
		[CompilerGenerated]
		get
		{
			return _optRight;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optRight = value;
		}
	}

	internal virtual RadioButton optShort
	{
		[CompilerGenerated]
		get
		{
			return _optShort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optShort = value;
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

	internal virtual FolderBrowserDialog sdlgFolder
	{
		[CompilerGenerated]
		get
		{
			return _sdlgFolder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_sdlgFolder = value;
		}
	}

	protected virtual DataGridView grdEmployee
	{
		[CompilerGenerated]
		get
		{
			return _grdEmployee;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grdEmployee = value;
		}
	}

	internal virtual RadioButton optFile23162018
	{
		[CompilerGenerated]
		get
		{
			return _optFile23162018;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optFile23162018_CheckedChanged;
			RadioButton radioButton = _optFile23162018;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optFile23162018 = value;
			radioButton = _optFile23162018;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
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

	internal virtual RadioButton optPaperAnnexF
	{
		[CompilerGenerated]
		get
		{
			return _optPaperAnnexF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optFileAnnexF_CheckedChanged;
			RadioButton radioButton = _optPaperAnnexF;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optPaperAnnexF = value;
			radioButton = _optPaperAnnexF;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optPD851
	{
		[CompilerGenerated]
		get
		{
			return _optPD851;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optPD851_CheckedChanged;
			RadioButton radioButton = _optPD851;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optPD851 = value;
			radioButton = _optPD851;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optFileDAT2021
	{
		[CompilerGenerated]
		get
		{
			return _optFileDAT2021;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optFileDAT_CheckedChanged;
			RadioButton radioButton = _optFileDAT2021;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optFileDAT2021 = value;
			radioButton = _optFileDAT2021;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optSchedule1
	{
		[CompilerGenerated]
		get
		{
			return _optSchedule1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optSchedule1_CheckedChanged;
			RadioButton radioButton = _optSchedule1;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optSchedule1 = value;
			radioButton = _optSchedule1;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optPaper2316List
	{
		[CompilerGenerated]
		get
		{
			return _optPaper2316List;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optPaper2316List_CheckedChanged;
			RadioButton radioButton = _optPaper2316List;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optPaper2316List = value;
			radioButton = _optPaper2316List;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optSchedule2
	{
		[CompilerGenerated]
		get
		{
			return _optSchedule2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optSchedule2_CheckedChanged;
			RadioButton radioButton = _optSchedule2;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optSchedule2 = value;
			radioButton = _optSchedule2;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optFile23162021
	{
		[CompilerGenerated]
		get
		{
			return _optFile23162021;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optFile23162021_CheckedChanged;
			RadioButton radioButton = _optFile23162021;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optFile23162021 = value;
			radioButton = _optFile23162021;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optFileDAT72
	{
		[CompilerGenerated]
		get
		{
			return _optFileDAT72;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optFileDAT_CheckedChanged;
			RadioButton radioButton = _optFileDAT72;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optFileDAT72 = value;
			radioButton = _optFileDAT72;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	public frmRPBIRAlphalist1604CF()
	{
		Load += frmRPBIRAlphalist_Load;
		decGlobeEmploymentAmount = 0m;
		decGlobePrintedFor13thMonth = 0m;
		intGlobeAnnualEmployeeEmploymentCalendarYearDays = 0;
		decGlobePrintedForSIL = 0m;
		intGlobeAnnualEmployeeEmploymentEndCalendarYearDays = 0;
		decGlobeClaimTaxWithheld = 0m;
		blnGlobeTaxDue = false;
		decGlobeOtherBenefitMax = 0m;
		decGlobeAlphaAddTOtherBenefit = 0m;
		decGlobeAlphaAddTDeMinimis = 0m;
		intGlobeAlphaSelectedYear = 0;
		strGlobeEmployerTIN = "";
		strGlobeEmployerTINExtra = "";
		decGlobeAlphaMinisDeMinimis = 0m;
		decGlobeAlphaPlus13thDeMinimis = 0m;
		myMonthDAGrid = new SqlDataAdapter();
		myMonthDSGrid = new DataSet();
		myAlphalistDAGrid = new SqlDataAdapter();
		myAlphalistDSGrid = new DataSet();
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
		this._pnlData = new System.Windows.Forms.Panel();
		this._nudOtherYear = new Payroll_App.ccNumericUpDown();
		this._nudOtherMonth = new Payroll_App.ccNumericUpDown();
		this._grpType = new System.Windows.Forms.GroupBox();
		this._optFileDAT72 = new System.Windows.Forms.RadioButton();
		this._optFile23162021 = new System.Windows.Forms.RadioButton();
		this._optPaper2316List = new System.Windows.Forms.RadioButton();
		this._optFileDAT2021 = new System.Windows.Forms.RadioButton();
		this._optPD851 = new System.Windows.Forms.RadioButton();
		this._optPaperAnnexF = new System.Windows.Forms.RadioButton();
		this._optPaper = new System.Windows.Forms.RadioButton();
		this._optFile23162018 = new System.Windows.Forms.RadioButton();
		this._lblDeMinimisBenefit = new System.Windows.Forms.Label();
		this._lblDateRangeData = new System.Windows.Forms.Label();
		this._lblPeriod = new System.Windows.Forms.Label();
		this._lblYear = new System.Windows.Forms.Label();
		this._optFile2316 = new System.Windows.Forms.RadioButton();
		this._optFileDAT = new System.Windows.Forms.RadioButton();
		this._pnlSchedule = new System.Windows.Forms.Panel();
		this._lblFilePath = new System.Windows.Forms.Label();
		this._grpKind = new System.Windows.Forms.GroupBox();
		this._optLeft = new System.Windows.Forms.RadioButton();
		this._optRight = new System.Windows.Forms.RadioButton();
		this._optShort = new System.Windows.Forms.RadioButton();
		this._txtFilePath = new Payroll_App.ccTextBox();
		this._btnSVPath = new System.Windows.Forms.Button();
		this._grpSchedule = new System.Windows.Forms.GroupBox();
		this._optSchedule2 = new System.Windows.Forms.RadioButton();
		this._optSchedule1 = new System.Windows.Forms.RadioButton();
		this._opt75 = new System.Windows.Forms.RadioButton();
		this._opt72 = new System.Windows.Forms.RadioButton();
		this._opt74 = new System.Windows.Forms.RadioButton();
		this._opt73 = new System.Windows.Forms.RadioButton();
		this._opt71 = new System.Windows.Forms.RadioButton();
		this._sdlgFile = new System.Windows.Forms.SaveFileDialog();
		this._sdlgFolder = new System.Windows.Forms.FolderBrowserDialog();
		this._grdEmployee = new System.Windows.Forms.DataGridView();
		this._prbProgress = new System.Windows.Forms.ProgressBar();
		this._pnlProgressBar = new System.Windows.Forms.Panel();
		this._pnlData.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._nudOtherYear).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._nudOtherMonth).BeginInit();
		this._grpType.SuspendLayout();
		this._pnlSchedule.SuspendLayout();
		this._grpKind.SuspendLayout();
		this._grpSchedule.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._grdEmployee).BeginInit();
		this._pnlProgressBar.SuspendLayout();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(540, 434);
		this.btnOK.Margin = new System.Windows.Forms.Padding(4);
		this.btnOK.TabIndex = 2;
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(598, 12);
		this.btnClose.Margin = new System.Windows.Forms.Padding(4);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(569, 12);
		this.btnMinimize.Margin = new System.Windows.Forms.Padding(4);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Margin = new System.Windows.Forms.Padding(4);
		this.btnTitle.Size = new System.Drawing.Size(551, 25);
		this.btnTitle.Text = " REPORT - BIR ALPHALIST 1604CF";
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._nudOtherYear);
		this._pnlData.Controls.Add(this._nudOtherMonth);
		this._pnlData.Controls.Add(this._grpType);
		this._pnlData.Controls.Add(this._lblDeMinimisBenefit);
		this._pnlData.Controls.Add(this._lblDateRangeData);
		this._pnlData.Controls.Add(this._lblPeriod);
		this._pnlData.Controls.Add(this._lblYear);
		this._pnlData.Location = new System.Drawing.Point(12, 62);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(608, 127);
		this._pnlData.TabIndex = 0;
		this._nudOtherYear.ForeColor = System.Drawing.Color.Black;
		this._nudOtherYear.Location = new System.Drawing.Point(92, 28);
		this._nudOtherYear.Maximum = new decimal(new int[4] { 2050, 0, 0, 0 });
		this._nudOtherYear.Minimum = new decimal(new int[4] { 2016, 0, 0, 0 });
		this._nudOtherYear.Name = "nudOtherYear";
		this._nudOtherYear.Size = new System.Drawing.Size(61, 20);
		this._nudOtherYear.TabIndex = 0;
		this._nudOtherYear.Value = new decimal(new int[4] { 2050, 0, 0, 0 });
		this._nudOtherMonth.Enabled = false;
		this._nudOtherMonth.ForeColor = System.Drawing.Color.Black;
		this._nudOtherMonth.Location = new System.Drawing.Point(248, 28);
		this._nudOtherMonth.Maximum = new decimal(new int[4] { 12, 0, 0, 0 });
		this._nudOtherMonth.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this._nudOtherMonth.Name = "nudOtherMonth";
		this._nudOtherMonth.Size = new System.Drawing.Size(36, 20);
		this._nudOtherMonth.TabIndex = 1;
		this._nudOtherMonth.Value = new decimal(new int[4] { 12, 0, 0, 0 });
		this._grpType.Controls.Add(this._optFileDAT72);
		this._grpType.Controls.Add(this._optFile23162021);
		this._grpType.Controls.Add(this._optPaper2316List);
		this._grpType.Controls.Add(this._optFileDAT2021);
		this._grpType.Controls.Add(this._optPD851);
		this._grpType.Controls.Add(this._optPaperAnnexF);
		this._grpType.Controls.Add(this._optPaper);
		this._grpType.Controls.Add(this._optFile23162018);
		this._grpType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpType.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpType.Location = new System.Drawing.Point(290, 8);
		this._grpType.Name = "grpType";
		this._grpType.Size = new System.Drawing.Size(304, 109);
		this._grpType.TabIndex = 2;
		this._grpType.TabStop = false;
		this._grpType.Text = "Type";
		this._optFileDAT72.AutoSize = true;
		this._optFileDAT72.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optFileDAT72.ForeColor = System.Drawing.Color.Black;
		this._optFileDAT72.Location = new System.Drawing.Point(145, 77);
		this._optFileDAT72.Name = "optFileDAT72";
		this._optFileDAT72.Size = new System.Drawing.Size(97, 19);
		this._optFileDAT72.TabIndex = 9;
		this._optFileDAT72.Text = "File .DAT v7.5";
		this._optFileDAT72.UseVisualStyleBackColor = true;
		this._optFile23162021.AutoSize = true;
		this._optFile23162021.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optFile23162021.ForeColor = System.Drawing.Color.Black;
		this._optFile23162021.Location = new System.Drawing.Point(145, 37);
		this._optFile23162021.Name = "optFile23162021";
		this._optFile23162021.Size = new System.Drawing.Size(147, 19);
		this._optFile23162021.TabIndex = 8;
		this._optFile23162021.Text = "File 2316 ver Jan 2021";
		this._optFile23162021.UseVisualStyleBackColor = true;
		this._optPaper2316List.AutoSize = true;
		this._optPaper2316List.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optPaper2316List.ForeColor = System.Drawing.Color.Black;
		this._optPaper2316List.Location = new System.Drawing.Point(14, 77);
		this._optPaper2316List.Name = "optPaper2316List";
		this._optPaper2316List.Size = new System.Drawing.Size(110, 19);
		this._optPaper2316List.TabIndex = 3;
		this._optPaper2316List.Text = "Paper 2316 List";
		this._optPaper2316List.UseVisualStyleBackColor = true;
		this._optFileDAT2021.AutoSize = true;
		this._optFileDAT2021.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optFileDAT2021.ForeColor = System.Drawing.Color.Black;
		this._optFileDAT2021.Location = new System.Drawing.Point(145, 57);
		this._optFileDAT2021.Name = "optFileDAT2021";
		this._optFileDAT2021.Size = new System.Drawing.Size(97, 19);
		this._optFileDAT2021.TabIndex = 7;
		this._optFileDAT2021.Text = "File .DAT v7.0";
		this._optFileDAT2021.UseVisualStyleBackColor = true;
		this._optPD851.AutoSize = true;
		this._optPD851.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optPD851.ForeColor = System.Drawing.Color.Black;
		this._optPD851.Location = new System.Drawing.Point(14, 57);
		this._optPD851.Name = "optPD851";
		this._optPD851.Size = new System.Drawing.Size(104, 19);
		this._optPD851.TabIndex = 2;
		this._optPD851.Text = "Paper P.D. 851";
		this._optPD851.UseVisualStyleBackColor = true;
		this._optPaperAnnexF.AutoSize = true;
		this._optPaperAnnexF.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optPaperAnnexF.ForeColor = System.Drawing.Color.Black;
		this._optPaperAnnexF.Location = new System.Drawing.Point(14, 37);
		this._optPaperAnnexF.Name = "optPaperAnnexF";
		this._optPaperAnnexF.Size = new System.Drawing.Size(120, 19);
		this._optPaperAnnexF.TabIndex = 1;
		this._optPaperAnnexF.Text = "Paper ANNEX \"F\"";
		this._optPaperAnnexF.UseVisualStyleBackColor = true;
		this._optPaper.AutoSize = true;
		this._optPaper.Checked = true;
		this._optPaper.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optPaper.ForeColor = System.Drawing.Color.Black;
		this._optPaper.Location = new System.Drawing.Point(14, 17);
		this._optPaper.Name = "optPaper";
		this._optPaper.Size = new System.Drawing.Size(107, 19);
		this._optPaper.TabIndex = 0;
		this._optPaper.TabStop = true;
		this._optPaper.Text = "Paper Alphalist";
		this._optPaper.UseVisualStyleBackColor = true;
		this._optFile23162018.AutoSize = true;
		this._optFile23162018.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optFile23162018.ForeColor = System.Drawing.Color.Black;
		this._optFile23162018.Location = new System.Drawing.Point(145, 17);
		this._optFile23162018.Name = "optFile23162018";
		this._optFile23162018.Size = new System.Drawing.Size(147, 19);
		this._optFile23162018.TabIndex = 4;
		this._optFile23162018.Text = "File 2316 ver Jan 2018";
		this._optFile23162018.UseVisualStyleBackColor = true;
		this._lblDeMinimisBenefit.BackColor = System.Drawing.Color.Transparent;
		this._lblDeMinimisBenefit.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDeMinimisBenefit.ForeColor = System.Drawing.Color.Black;
		this._lblDeMinimisBenefit.Location = new System.Drawing.Point(19, 54);
		this._lblDeMinimisBenefit.Name = "lblDeMinimisBenefit";
		this._lblDeMinimisBenefit.Size = new System.Drawing.Size(265, 16);
		this._lblDeMinimisBenefit.TabIndex = 102;
		this._lblDeMinimisBenefit.Text = "Date Range";
		this._lblDeMinimisBenefit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblDateRangeData.BackColor = System.Drawing.Color.White;
		this._lblDateRangeData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblDateRangeData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDateRangeData.ForeColor = System.Drawing.Color.Black;
		this._lblDateRangeData.Location = new System.Drawing.Point(19, 74);
		this._lblDateRangeData.Name = "lblDateRangeData";
		this._lblDateRangeData.Size = new System.Drawing.Size(265, 23);
		this._lblDateRangeData.TabIndex = 91;
		this._lblDateRangeData.Text = "NEW";
		this._lblDateRangeData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblPeriod.AutoSize = true;
		this._lblPeriod.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPeriod.ForeColor = System.Drawing.Color.Black;
		this._lblPeriod.Location = new System.Drawing.Point(159, 30);
		this._lblPeriod.Name = "lblPeriod";
		this._lblPeriod.Size = new System.Drawing.Size(83, 15);
		this._lblPeriod.TabIndex = 88;
		this._lblPeriod.Text = "Period Month";
		this._lblYear.AutoSize = true;
		this._lblYear.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblYear.ForeColor = System.Drawing.Color.Black;
		this._lblYear.Location = new System.Drawing.Point(16, 29);
		this._lblYear.Name = "lblYear";
		this._lblYear.Size = new System.Drawing.Size(70, 15);
		this._lblYear.TabIndex = 90;
		this._lblYear.Text = "Period Year";
		this._optFile2316.AutoSize = true;
		this._optFile2316.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optFile2316.ForeColor = System.Drawing.Color.Black;
		this._optFile2316.Location = new System.Drawing.Point(569, 128);
		this._optFile2316.Name = "optFile2316";
		this._optFile2316.Size = new System.Drawing.Size(146, 19);
		this._optFile2316.TabIndex = 5;
		this._optFile2316.Text = "File 2316 ver. Jul 2008";
		this._optFile2316.UseVisualStyleBackColor = true;
		this._optFile2316.Visible = false;
		this._optFileDAT.AutoSize = true;
		this._optFileDAT.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optFileDAT.ForeColor = System.Drawing.Color.Black;
		this._optFileDAT.Location = new System.Drawing.Point(569, 148);
		this._optFileDAT.Name = "optFileDAT";
		this._optFileDAT.Size = new System.Drawing.Size(97, 19);
		this._optFileDAT.TabIndex = 6;
		this._optFileDAT.Text = "File .DAT v6.1";
		this._optFileDAT.UseVisualStyleBackColor = true;
		this._optFileDAT.Visible = false;
		this._pnlSchedule.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlSchedule.Controls.Add(this._lblFilePath);
		this._pnlSchedule.Controls.Add(this._grpKind);
		this._pnlSchedule.Controls.Add(this._txtFilePath);
		this._pnlSchedule.Controls.Add(this._btnSVPath);
		this._pnlSchedule.Controls.Add(this._grpSchedule);
		this._pnlSchedule.Location = new System.Drawing.Point(12, 186);
		this._pnlSchedule.Name = "pnlSchedule";
		this._pnlSchedule.Size = new System.Drawing.Size(608, 241);
		this._pnlSchedule.TabIndex = 1;
		this._lblFilePath.AutoSize = true;
		this._lblFilePath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFilePath.ForeColor = System.Drawing.Color.Gray;
		this._lblFilePath.Location = new System.Drawing.Point(14, 207);
		this._lblFilePath.Name = "lblFilePath";
		this._lblFilePath.Size = new System.Drawing.Size(54, 15);
		this._lblFilePath.TabIndex = 105;
		this._lblFilePath.Text = "File Path";
		this._grpKind.Controls.Add(this._optLeft);
		this._grpKind.Controls.Add(this._optRight);
		this._grpKind.Controls.Add(this._optShort);
		this._grpKind.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpKind.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpKind.Location = new System.Drawing.Point(505, 8);
		this._grpKind.Name = "grpKind";
		this._grpKind.Size = new System.Drawing.Size(89, 134);
		this._grpKind.TabIndex = 1;
		this._grpKind.TabStop = false;
		this._grpKind.Text = "Kind";
		this._optLeft.BackColor = System.Drawing.Color.Transparent;
		this._optLeft.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optLeft.ForeColor = System.Drawing.Color.Black;
		this._optLeft.Location = new System.Drawing.Point(14, 64);
		this._optLeft.Name = "optLeft";
		this._optLeft.Size = new System.Drawing.Size(66, 19);
		this._optLeft.TabIndex = 1;
		this._optLeft.Text = "Left";
		this._optLeft.UseVisualStyleBackColor = false;
		this._optRight.BackColor = System.Drawing.Color.Transparent;
		this._optRight.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optRight.ForeColor = System.Drawing.Color.Black;
		this._optRight.Location = new System.Drawing.Point(14, 85);
		this._optRight.Name = "optRight";
		this._optRight.Size = new System.Drawing.Size(66, 19);
		this._optRight.TabIndex = 2;
		this._optRight.Text = "Right";
		this._optRight.UseVisualStyleBackColor = false;
		this._optShort.BackColor = System.Drawing.Color.Transparent;
		this._optShort.Checked = true;
		this._optShort.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optShort.ForeColor = System.Drawing.Color.Black;
		this._optShort.Location = new System.Drawing.Point(14, 45);
		this._optShort.Name = "optShort";
		this._optShort.Size = new System.Drawing.Size(66, 19);
		this._optShort.TabIndex = 0;
		this._optShort.TabStop = true;
		this._optShort.Text = "Short";
		this._optShort.UseVisualStyleBackColor = false;
		this._txtFilePath.BackColor = System.Drawing.Color.White;
		this._txtFilePath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtFilePath.ForeColor = System.Drawing.Color.Black;
		this._txtFilePath.Location = new System.Drawing.Point(89, 203);
		this._txtFilePath.MaxLength = 500;
		this._txtFilePath.Name = "txtFilePath";
		this._txtFilePath.ReadOnly = true;
		this._txtFilePath.Size = new System.Drawing.Size(469, 23);
		this._txtFilePath.TabIndex = 2;
		this._btnSVPath.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnSVPath.FlatAppearance.BorderSize = 0;
		this._btnSVPath.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnSVPath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnSVPath.ForeColor = System.Drawing.Color.Black;
		this._btnSVPath.Location = new System.Drawing.Point(564, 203);
		this._btnSVPath.Name = "btnSVPath";
		this._btnSVPath.Size = new System.Drawing.Size(30, 23);
		this._btnSVPath.TabIndex = 3;
		this._btnSVPath.Text = "...";
		this._btnSVPath.UseVisualStyleBackColor = false;
		this._grpSchedule.Controls.Add(this._optSchedule2);
		this._grpSchedule.Controls.Add(this._optSchedule1);
		this._grpSchedule.Controls.Add(this._opt75);
		this._grpSchedule.Controls.Add(this._opt72);
		this._grpSchedule.Controls.Add(this._opt74);
		this._grpSchedule.Controls.Add(this._opt73);
		this._grpSchedule.Controls.Add(this._opt71);
		this._grpSchedule.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpSchedule.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpSchedule.Location = new System.Drawing.Point(12, 8);
		this._grpSchedule.Name = "grpSchedule";
		this._grpSchedule.Size = new System.Drawing.Size(479, 186);
		this._grpSchedule.TabIndex = 0;
		this._grpSchedule.TabStop = false;
		this._grpSchedule.Text = "Schedule";
		this._optSchedule2.BackColor = System.Drawing.Color.Transparent;
		this._optSchedule2.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optSchedule2.ForeColor = System.Drawing.Color.Black;
		this._optSchedule2.Location = new System.Drawing.Point(15, 158);
		this._optSchedule2.Name = "optSchedule2";
		this._optSchedule2.Size = new System.Drawing.Size(310, 20);
		this._optSchedule2.TabIndex = 6;
		this._optSchedule2.Text = "2.0 Alphalist of Minimum Wage Earners";
		this._optSchedule2.UseVisualStyleBackColor = false;
		this._optSchedule1.BackColor = System.Drawing.Color.Transparent;
		this._optSchedule1.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optSchedule1.ForeColor = System.Drawing.Color.Black;
		this._optSchedule1.Location = new System.Drawing.Point(15, 138);
		this._optSchedule1.Name = "optSchedule1";
		this._optSchedule1.Size = new System.Drawing.Size(215, 20);
		this._optSchedule1.TabIndex = 5;
		this._optSchedule1.Text = "1.0 Alphalist of Employees";
		this._optSchedule1.UseVisualStyleBackColor = false;
		this._opt75.BackColor = System.Drawing.Color.Transparent;
		this._opt75.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._opt75.ForeColor = System.Drawing.Color.Black;
		this._opt75.Location = new System.Drawing.Point(15, 105);
		this._opt75.Name = "opt75";
		this._opt75.Size = new System.Drawing.Size(310, 20);
		this._opt75.TabIndex = 4;
		this._opt75.Text = "7.5 Employee who are Minimum Wage Earners";
		this._opt75.UseVisualStyleBackColor = false;
		this._opt72.BackColor = System.Drawing.Color.Transparent;
		this._opt72.Enabled = false;
		this._opt72.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._opt72.ForeColor = System.Drawing.Color.Black;
		this._opt72.Location = new System.Drawing.Point(15, 45);
		this._opt72.Name = "opt72";
		this._opt72.Size = new System.Drawing.Size(456, 20);
		this._opt72.TabIndex = 1;
		this._opt72.Text = "7.2 Employee whole compensation income are exempt from withholding tax";
		this._opt72.UseVisualStyleBackColor = false;
		this._opt74.BackColor = System.Drawing.Color.Transparent;
		this._opt74.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._opt74.ForeColor = System.Drawing.Color.Black;
		this._opt74.Location = new System.Drawing.Point(15, 85);
		this._opt74.Name = "opt74";
		this._opt74.Size = new System.Drawing.Size(472, 20);
		this._opt74.TabIndex = 3;
		this._opt74.Text = "7.4 Employee as of the year end with previous employer within the year";
		this._opt74.UseVisualStyleBackColor = false;
		this._opt73.BackColor = System.Drawing.Color.Transparent;
		this._opt73.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._opt73.ForeColor = System.Drawing.Color.Black;
		this._opt73.Location = new System.Drawing.Point(15, 65);
		this._opt73.Name = "opt73";
		this._opt73.Size = new System.Drawing.Size(456, 20);
		this._opt73.TabIndex = 2;
		this._opt73.Text = "7.3 Employee as of the year end with no previous employer within the year";
		this._opt73.UseVisualStyleBackColor = false;
		this._opt71.BackColor = System.Drawing.Color.Transparent;
		this._opt71.Checked = true;
		this._opt71.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._opt71.ForeColor = System.Drawing.Color.Black;
		this._opt71.Location = new System.Drawing.Point(15, 24);
		this._opt71.Name = "opt71";
		this._opt71.Size = new System.Drawing.Size(288, 20);
		this._opt71.TabIndex = 0;
		this._opt71.TabStop = true;
		this._opt71.Text = "7.1 Employee terminated before the year end";
		this._opt71.UseVisualStyleBackColor = false;
		this._sdlgFile.Filter = "All Files (*.dat)|*.dat";
		this._grdEmployee.AllowUserToAddRows = false;
		this._grdEmployee.AllowUserToDeleteRows = false;
		dataGridViewCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.Color.White;
		this._grdEmployee.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
		this._grdEmployee.BackgroundColor = System.Drawing.Color.White;
		this._grdEmployee.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdEmployee.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this._grdEmployee.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdEmployee.DataMember = "RPPayrollAnnual";
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdEmployee.DefaultCellStyle = dataGridViewCellStyle3;
		this._grdEmployee.EnableHeadersVisualStyles = false;
		this._grdEmployee.GridColor = System.Drawing.Color.White;
		this._grdEmployee.Location = new System.Drawing.Point(12, 434);
		this._grdEmployee.Name = "grdEmployee";
		this._grdEmployee.ReadOnly = true;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdEmployee.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
		this._grdEmployee.RowHeadersVisible = false;
		dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
		this._grdEmployee.RowsDefaultCellStyle = dataGridViewCellStyle5;
		this._grdEmployee.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdEmployee.Size = new System.Drawing.Size(518, 26);
		this._grdEmployee.TabIndex = 78;
		this._grdEmployee.TabStop = false;
		this._grdEmployee.Visible = false;
		this._prbProgress.Location = new System.Drawing.Point(13, 13);
		this._prbProgress.Name = "prbProgress";
		this._prbProgress.Size = new System.Drawing.Size(289, 23);
		this._prbProgress.TabIndex = 79;
		this._pnlProgressBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlProgressBar.Controls.Add(this._prbProgress);
		this._pnlProgressBar.Location = new System.Drawing.Point(159, 217);
		this._pnlProgressBar.Name = "pnlProgressBar";
		this._pnlProgressBar.Size = new System.Drawing.Size(317, 50);
		this._pnlProgressBar.TabIndex = 80;
		this._pnlProgressBar.Visible = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(635, 471);
		base.Controls.Add(this._pnlProgressBar);
		base.Controls.Add(this._optFile2316);
		base.Controls.Add(this._optFileDAT);
		base.Controls.Add(this._pnlData);
		base.Controls.Add(this._pnlSchedule);
		base.Controls.Add(this._grdEmployee);
		base.Margin = new System.Windows.Forms.Padding(4);
		base.Name = "frmRPBIRAlphalist1604CF";
		base.Controls.SetChildIndex(this._grdEmployee, 0);
		base.Controls.SetChildIndex(this._pnlSchedule, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this._optFileDAT, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this._optFile2316, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this._pnlProgressBar, 0);
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._nudOtherYear).EndInit();
		((System.ComponentModel.ISupportInitialize)this._nudOtherMonth).EndInit();
		this._grpType.ResumeLayout(false);
		this._grpType.PerformLayout();
		this._pnlSchedule.ResumeLayout(false);
		this._pnlSchedule.PerformLayout();
		this._grpKind.ResumeLayout(false);
		this._grpSchedule.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._grdEmployee).EndInit();
		this._pnlProgressBar.ResumeLayout(false);
		base.ResumeLayout(false);
		base.PerformLayout();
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

	private void AlphalistFill(double dblCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[1];
		myAlphalistDAGrid = new SqlDataAdapter("SELECT code, CONVERT(date, '01/01/0001') AS from_date, CONVERT(date, '01/01/0001') AS to_date, last_name, first_name, middle_name, suffix, 0.0 AS EEMR, 0.0 AS salary, '' AS salary_type, '' AS mwe, '' AS region, '' AS nationality, '' AS reason_separation, '' AS employment_status, '' AS separated, '' AS previous_employment, 0 AS ref_code, '' AS salary_source FROM Employee WHERE code = 0", selectConnection);
		myAlphalistDAGrid.Fill(myAlphalistDSGrid, "EmployeeCalendar");
		array[0] = myAlphalistDSGrid.Tables[0].Columns["code"];
		myAlphalistDSGrid.Tables[0].PrimaryKey = array;
		DataColumn[] array2 = new DataColumn[1];
		myAlphalistDAGrid = new SqlDataAdapter("SELECT code, last_name, first_name, middle_name, suffix, pagibig, philhealth, sss, tin FROM Employee", selectConnection);
		myAlphalistDAGrid.Fill(myAlphalistDSGrid, "Employee");
		array2[0] = myAlphalistDSGrid.Tables[1].Columns["code"];
		myAlphalistDSGrid.Tables[1].PrimaryKey = array2;
		DataColumn[] array3 = new DataColumn[1];
		myAlphalistDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0.0 AS NT13THMonth, 0.0 AS NTDeminimis, 0.0 AS NTContribution, 0.0 AS NTOtherForm, 0.0 AS TBasicSalary, 0.0 AS T13THMonth, 0.0 AS TOtherForm, 0.0 AS Tax_Due, 0.0 AS Tax_Withheld, 0.0 AS PD13thMonth FROM Payroll WHERE ref_code = 0", selectConnection);
		myAlphalistDAGrid.Fill(myAlphalistDSGrid, "RPAlphalist71");
		array3[0] = myAlphalistDSGrid.Tables[2].Columns["employee_code"];
		myAlphalistDSGrid.Tables[2].PrimaryKey = array3;
		DataColumn[] array4 = new DataColumn[1];
		myAlphalistDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0.0 AS NT13THMonth, 0.0 AS NTDeminimis, 0.0 AS NTContribution, 0.0 AS NTOtherForm, 0.0 AS TBasicSalary, 0.0 AS T13THMonth, 0.0 AS TOtherForm, 0.0 AS Tax_Due, 0.0 AS Tax_Withheld, 0.0 AS PD13thMonth FROM Payroll WHERE ref_code = 0", selectConnection);
		myAlphalistDAGrid.Fill(myAlphalistDSGrid, "RPAlphalist73");
		array4[0] = myAlphalistDSGrid.Tables[3].Columns["employee_code"];
		myAlphalistDSGrid.Tables[3].PrimaryKey = array4;
		DataColumn[] array5 = new DataColumn[1];
		myAlphalistDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0.0 AS PVNT13THMonth, 0.0 AS PVNTDeminimis, 0.0 AS PVNTContribution, 0.0 AS PVNTOtherForm, 0.0 AS PVTBasicSalary, 0.0 AS PVT13THMonth, 0.0 AS PVTOtherForm, 0.0 AS NT13THMonth, 0.0 AS NTDeminimis, 0.0 AS NTContribution, 0.0 AS NTOtherForm, 0.0 AS PTax_Withheld, 0.0 AS TBasicSalary, 0.0 AS T13THMonth, 0.0 AS TOtherForm, 0.0 AS Tax_Due, 0.0 AS Tax_Withheld, 0.0 AS PD13thMonth FROM Payroll WHERE ref_code = 0", selectConnection);
		myAlphalistDAGrid.Fill(myAlphalistDSGrid, "RPAlphalist74");
		array5[0] = myAlphalistDSGrid.Tables[4].Columns["employee_code"];
		myAlphalistDSGrid.Tables[4].PrimaryKey = array5;
		DataColumn[] array6 = new DataColumn[1];
		myAlphalistDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0.0 AS PVNTBasic, 0.0 AS PVNTHoliday, 0.0 AS PVNTOvertime, 0.0 AS PVNTND, 0.0 AS PVNTHazard, 0.0 AS PVNT13THMonth, 0.0 AS PVNTDeminimis, 0.0 AS PVNTContribution, 0.0 AS PVNTOtherForm, 0.0 AS PVT13THMonth, 0.0 AS PVTOtherForm, 0.0 AS BasicDay, 0.0 AS BasicMonth, 0.0 AS BasicYear, 0.0 AS NTHoliday, 0.0 AS NTOvertime, 0.0 AS NTND, 0.0 AS NTHazard, 0.0 AS NT13THMonth, 0.0 AS NTDeminimis, 0.0 AS NTContribution, 0.0 AS NTOtherForm, 0.0 AS T13THMonth, 0.0 AS TOtherForm, 0.0 AS Tax_Due, 0.0 AS PTax_Withheld, 0.0 AS Tax_Withheld, 0.0 AS PD13thMonth FROM Payroll WHERE ref_code = 0", selectConnection);
		myAlphalistDAGrid.Fill(myAlphalistDSGrid, "RPAlphalist75");
		array6[0] = myAlphalistDSGrid.Tables[5].Columns["employee_code"];
		myAlphalistDSGrid.Tables[5].PrimaryKey = array6;
		DataColumn[] array7 = new DataColumn[1];
		myAlphalistDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0.0 AS PVNTBasic, 0.0 AS PVNT13THMonth, 0.0 AS PVNTDeminimis, 0.0 AS PVNTContribution, 0.0 AS PVNTOtherForm, 0.0 AS PVTBasicSalary, 0.0 AS PVT13THMonth, 0.0 AS PVTOtherForm, 0.0 AS NTHoliday, 0.0 AS NTOvertime, 0.0 AS NTND, 0.0 AS NTHazard, 0.0 AS NTBasicSalary, 0.0 AS NT13THMonth, 0.0 AS NTDeminimis, 0.0 AS NTContribution, 0.0 AS NTOtherForm, 0.0 AS PTax_Withheld, 0.0 AS TBasicSalary, 0.0 AS T13THMonth, 0.0 AS TOtherForm, 0.0 AS Tax_Due, 0.0 AS Tax_Withheld, 0.0 AS PD13thMonth FROM Payroll WHERE ref_code = 0", selectConnection);
		myAlphalistDAGrid.Fill(myAlphalistDSGrid, "RPAlphalist1");
		array7[0] = myAlphalistDSGrid.Tables[6].Columns["employee_code"];
		myAlphalistDSGrid.Tables[6].PrimaryKey = array7;
		DataColumn[] array8 = new DataColumn[1];
		myAlphalistDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0.0 AS PVNTBasic, 0.0 AS PVNTHoliday, 0.0 AS PVNTOvertime, 0.0 AS PVNTND, 0.0 AS PVNTHazard, 0.0 AS PVNT13THMonth, 0.0 AS PVNTDeminimis, 0.0 AS PVNTContribution, 0.0 AS PVNTOtherForm, 0.0 AS PVT13THMonth, 0.0 AS PVTOtherForm, 0.0 AS BasicDay, 0.0 AS BasicMonth, 0.0 AS BasicYear, 0.0 AS NTHoliday, 0.0 AS NTOvertime, 0.0 AS NTND, 0.0 AS NTHazard, 0.0 AS NTBasicSalary, 0.0 AS NT13THMonth, 0.0 AS NTDeminimis, 0.0 AS NTContribution, 0.0 AS NTOtherForm, 0.0 AS T13THMonth, 0.0 AS TOtherForm, 0.0 AS Tax_Due, 0.0 AS PTax_Withheld, 0.0 AS Tax_Withheld, 0.0 AS PD13thMonth FROM Payroll WHERE ref_code = 0", selectConnection);
		myAlphalistDAGrid.Fill(myAlphalistDSGrid, "RPAlphalist2");
		array8[0] = myAlphalistDSGrid.Tables[7].Columns["employee_code"];
		myAlphalistDSGrid.Tables[7].PrimaryKey = array8;
	}

	private void AlphaListGridDelete()
	{
		myAlphalistDSGrid.Clear();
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

	private void ComputeAlphalist(int intHereEmployeeCode, string strType)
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
		decimal num7 = 0m;
		decimal num8 = 0m;
		decimal d = 0m;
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
		decimal d2 = 0m;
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
		decimal d3 = 0m;
		decimal num49 = 0m;
		decimal num50 = 0m;
		decimal num51 = 0m;
		decimal num52 = 0m;
		decimal num53 = 0m;
		decimal num54 = 0m;
		decimal num55 = 0m;
		decimal num56 = 0m;
		decimal num57 = 0m;
		string[] array2 = new string[2] { "RPPayrollAnnual", "RPPayroll" };
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = "SELECT SUM(nt_basic_salary) AS nt_basic_salary, SUM(nt_holiday) AS nt_holiday, SUM(nt_ot) AS nt_ot, SUM(nt_nd) AS nt_nd, SUM(nt_hazard) AS nt_hazard, SUM(nt_other_benefit) AS nt_other_benefit, SUM(nt_de_minimis) AS nt_de_minimis, SUM(nt_contribution) AS nt_contribution, SUM(nt_other_compensation) AS nt_other_compensation, SUM(t_other_benefit) AS t_other_benefit, SUM(t_basic_salary) AS t_basic_salary, SUM(t_other_compensation) AS t_other_compensation, SUM(tax_withheld) AS tax_withheld FROM Current_Employment WHERE employee_code = " + Conversions.ToString(intHereEmployeeCode) + " AND period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear) + " GROUP BY employee_code";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			num39 = Conversions.ToDecimal(sqlDataReader.GetValue(0));
			num40 = Conversions.ToDecimal(sqlDataReader.GetValue(1));
			num41 = Conversions.ToDecimal(sqlDataReader.GetValue(2));
			num42 = Conversions.ToDecimal(sqlDataReader.GetValue(3));
			num43 = Conversions.ToDecimal(sqlDataReader.GetValue(4));
			num44 = Conversions.ToDecimal(sqlDataReader.GetValue(5));
			num45 = Conversions.ToDecimal(sqlDataReader.GetValue(6));
			num46 = Conversions.ToDecimal(sqlDataReader.GetValue(7));
			num47 = Conversions.ToDecimal(sqlDataReader.GetValue(8));
			num48 = Conversions.ToDecimal(sqlDataReader.GetValue(9));
			d3 = Conversions.ToDecimal(sqlDataReader.GetValue(10));
			num49 = Conversions.ToDecimal(sqlDataReader.GetValue(11));
			num50 = Conversions.ToDecimal(sqlDataReader.GetValue(12));
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		if ((Operators.CompareString(strType, "7.4", TextCompare: false) == 0) | (Operators.CompareString(strType, "7.5", TextCompare: false) == 0))
		{
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandText = "SELECT SUM(nt_basic_salary) AS nt_basic_salary, SUM(nt_holiday) AS nt_holiday, SUM(nt_ot) AS nt_ot, SUM(nt_nd) AS nt_nd, SUM(nt_hazard) AS nt_hazard, SUM(nt_13th_month) AS nt_13th_month, SUM(nt_de_minimis) AS nt_de_minimis, SUM(nt_contribution) AS nt_contribution, SUM(nt_other_compensation) AS nt_other_compensation, SUM(t_13th_month) AS t_13th_month, SUM(t_basic_salary) AS t_basic_salary, SUM(t_other_compensation) AS t_other_compensation, SUM(tax_withheld) AS tax_withheld FROM Previous_Employment WHERE employee_code = " + Conversions.ToString(intHereEmployeeCode) + " AND period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear) + " GROUP BY employee_code";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				num26 = Conversions.ToDecimal(sqlDataReader.GetValue(0));
				num27 = Conversions.ToDecimal(sqlDataReader.GetValue(1));
				num28 = Conversions.ToDecimal(sqlDataReader.GetValue(2));
				num29 = Conversions.ToDecimal(sqlDataReader.GetValue(3));
				num30 = Conversions.ToDecimal(sqlDataReader.GetValue(4));
				num31 = Conversions.ToDecimal(sqlDataReader.GetValue(5));
				num32 = Conversions.ToDecimal(sqlDataReader.GetValue(6));
				num33 = Conversions.ToDecimal(sqlDataReader.GetValue(7));
				num34 = Conversions.ToDecimal(sqlDataReader.GetValue(8));
				num35 = Conversions.ToDecimal(sqlDataReader.GetValue(9));
				num36 = Conversions.ToDecimal(sqlDataReader.GetValue(10));
				num37 = Conversions.ToDecimal(sqlDataReader.GetValue(11));
				num38 = Conversions.ToDecimal(sqlDataReader.GetValue(12));
			}
			sqlDataReader.Close();
			sqlConnection.Close();
		}
		int num58 = 0;
		DataTable dataTable;
		do
		{
			dataTable = myMonthDSGrid.Tables[array2[num58]];
			DataRow[] array3 = dataTable.Select("employee_code = " + Conversions.ToString(intHereEmployeeCode));
			foreach (DataRow dataRow in array3)
			{
				object left = dataRow["payroll_type"];
				if (Operators.ConditionalCompareObjectEqual(left, "PA", TextCompare: false))
				{
					if (Operators.ConditionalCompareObjectEqual(dataRow["day_type_code"], 1, TextCompare: false))
					{
						num6 = new decimal(Convert.ToDouble(num6) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
						num23 = new decimal(Convert.ToDouble(num23) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
					}
					else
					{
						num8 = new decimal(Convert.ToDouble(num8) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
						num24 = new decimal(Convert.ToDouble(num24) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
					}
					if (Operators.CompareString(strType, "7.5", TextCompare: false) == 0)
					{
						object left2 = dataRow["day_type_code"];
						if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 3, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 4, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 7, TextCompare: false))))
						{
							num54 = new decimal(Convert.ToDouble(num54) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
							num54 = new decimal(Convert.ToDouble(num54) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
						}
						else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 2, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 5, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 6, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 8, TextCompare: false)) || (Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 9, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 16, TextCompare: false))) || (Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 25, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 32, TextCompare: false))) || (Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 34, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 36, TextCompare: false))) || (Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 39, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 40, TextCompare: false)))))
						{
							num55 = new decimal(Convert.ToDouble(num55) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
							num55 = new decimal(Convert.ToDouble(num55) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
						}
						else if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 17, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 24, TextCompare: false))) || (Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 37, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 38, TextCompare: false)))))
						{
							num56 = new decimal(Convert.ToDouble(num56) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
							num56 = new decimal(Convert.ToDouble(num56) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
						}
						num57 = 0m;
					}
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "PAE", TextCompare: false))
				{
					num7 = new decimal(Convert.ToDouble(num7) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["cola"]), "####.00")));
					num16 = new decimal(Convert.ToDouble(num16) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_cola"]), "####.00")));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "PL", TextCompare: false))
				{
					num2 = new decimal(Convert.ToDouble(num2) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
					num15 = new decimal(Convert.ToDouble(num15) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "PLD", TextCompare: false))
				{
					num2 = new decimal(Convert.ToDouble(num2) - Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
					num15 = new decimal(Convert.ToDouble(num15) - Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
					num3 = new decimal(Convert.ToDouble(num3) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
					num17 = new decimal(Convert.ToDouble(num17) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "PAI", TextCompare: false))
				{
					num6 = new decimal(Convert.ToDouble(num6) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
					num23 = new decimal(Convert.ToDouble(num23) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "PAO", TextCompare: false))
				{
					num8 = new decimal(Convert.ToDouble(num8) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
					num24 = new decimal(Convert.ToDouble(num24) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "D", TextCompare: false))
				{
					num3 = new decimal(Convert.ToDouble(num3) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
					num17 = new decimal(Convert.ToDouble(num17) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "TP", TextCompare: false))
				{
					num6 = new decimal(Convert.ToDouble(num6) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
					num23 = new decimal(Convert.ToDouble(num23) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "TPN", TextCompare: false))
				{
					num8 = new decimal(Convert.ToDouble(num8) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
					num24 = new decimal(Convert.ToDouble(num24) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "B", TextCompare: false))
				{
					num2 = new decimal(Convert.ToDouble(num2) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
					num15 = new decimal(Convert.ToDouble(num15) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "I", TextCompare: false))
				{
					num3 = new decimal(Convert.ToDouble(num3) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
					num17 = new decimal(Convert.ToDouble(num17) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
					num52 = new decimal(Convert.ToDouble(num52) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
					num52 = new decimal(Convert.ToDouble(num52) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "F", TextCompare: false))
				{
					object left3 = dataRow["detail_code"];
					if (Operators.ConditionalCompareObjectEqual(left3, 1, TextCompare: false))
					{
						num9 = new decimal(Convert.ToDouble(num9) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
						num19 = new decimal(Convert.ToDouble(num19) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left3, 2, TextCompare: false))
					{
						num10 = new decimal(Convert.ToDouble(num10) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
						num20 = new decimal(Convert.ToDouble(num20) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left3, 3, TextCompare: false))
					{
						num11 = new decimal(Convert.ToDouble(num11) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
						num21 = new decimal(Convert.ToDouble(num21) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
					}
					else
					{
						num12 = new decimal(Convert.ToDouble(num12) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
						num22 = new decimal(Convert.ToDouble(num22) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
					}
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "13", TextCompare: false))
				{
					num2 = new decimal(Convert.ToDouble(num2) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
					num15 = new decimal(Convert.ToDouble(num15) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
					num = new decimal(Convert.ToDouble(num) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "#,###.00")));
					num = new decimal(Convert.ToDouble(num) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "#,###.00")));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "SIL", TextCompare: false))
				{
					num2 = new decimal(Convert.ToDouble(num2) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
					num15 = new decimal(Convert.ToDouble(num15) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "SEP", TextCompare: false))
				{
					num5 = new decimal(Convert.ToDouble(num5) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
					num18 = new decimal(Convert.ToDouble(num18) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "DEC", TextCompare: false))
				{
					if (Operators.ConditionalCompareObjectNotEqual(dataRow["detail_code"], 4, TextCompare: false))
					{
						num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["amount"]));
					}
					else if (num58 == 1)
					{
						num13 = Conversions.ToDecimal(Operators.AddObject(num13, dataRow["amount"]));
					}
					else
					{
						num14 = Conversions.ToDecimal(Operators.AddObject(num14, dataRow["amount"]));
					}
				}
			}
			num58 = checked(num58 + 1);
		}
		while (num58 <= 1);
		dataTable = myMonthDSGrid.Tables["RPHiddenBenefit"];
		DataRow[] array4 = dataTable.Select("employee_code = " + Conversions.ToString(intHereEmployeeCode));
		foreach (DataRow dataRow in array4)
		{
			num53 = new decimal(Convert.ToDouble(num53) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
		}
		if ((Operators.CompareString(strType, "7.1", TextCompare: false) == 0) | (Operators.CompareString(strType, "7.3", TextCompare: false) == 0))
		{
			dataTable = ((Operators.CompareString(strType, "7.1", TextCompare: false) != 0) ? myAlphalistDSGrid.Tables["RPAlphalist73"] : myAlphalistDSGrid.Tables["RPAlphalist71"]);
			array[0] = intHereEmployeeCode;
			DataRow dataRow = dataTable.Rows.Find(array);
			if (dataRow == null)
			{
				dataRow = dataTable.NewRow();
				dataRow["employee_code"] = intHereEmployeeCode;
				dataRow["PD13THMonth"] = num;
				if (decimal.Compare(decGlobeOtherBenefitMax, 0m) > 0)
				{
					dataRow["NT13THMonth"] = decGlobeOtherBenefitMax;
				}
				else
				{
					dataRow["NT13THMonth"] = decimal.Add(decimal.Add(num2, num15), num53);
					dataRow["NT13THMonth"] = Operators.AddObject(dataRow["NT13THMonth"], num44);
				}
				dataRow["NT13THMonth"] = Operators.AddObject(dataRow["NT13THMonth"], decGlobeAlphaPlus13thDeMinimis);
				dataRow["NTDeminimis"] = decimal.Subtract(decimal.Add(num3, num17), decGlobeAlphaMinisDeMinimis);
				dataRow["NTOtherForm"] = decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num5, num18), num23), num16), d2), num24), num19), num20), num21);
				dataRow["NTDeminimis"] = Operators.AddObject(dataRow["NTDeminimis"], num45);
				num4 = decimal.Add(num4, num46);
				dataRow["NTContribution"] = num4;
				dataRow["NTOtherForm"] = Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(dataRow["NTOtherForm"], num39), num40), num41), num42), num43), num47);
				num6 = decimal.Add(num6, d3);
				num12 = decimal.Add(num12, num49);
				num25 = num4;
				if (decimal.Compare(num6, num4) >= 0)
				{
					dataRow["TBasicSalary"] = decimal.Subtract(num6, num4);
					num25 = decimal.Subtract(num25, num4);
				}
				else
				{
					num25 = decimal.Subtract(num25, num6);
					dataRow["TBasicSalary"] = 0;
				}
				if (decimal.Compare(num25, 0m) > 0)
				{
					if (decimal.Compare(num7, num25) >= 0)
					{
						num7 = decimal.Subtract(num7, num25);
						num25 = decimal.Subtract(num25, num25);
					}
					else
					{
						num25 = decimal.Subtract(num25, num7);
						num7 = 0m;
					}
					if (decimal.Compare(num8, num25) >= 0)
					{
						num8 = decimal.Subtract(num8, num25);
						num25 = decimal.Subtract(num25, num25);
					}
					else
					{
						num25 = decimal.Subtract(num25, num8);
						num8 = 0m;
					}
					if (decimal.Compare(num12, num25) >= 0)
					{
						num12 = decimal.Subtract(num12, num25);
						num25 = decimal.Subtract(num25, num25);
					}
					else
					{
						num25 = decimal.Subtract(num25, num12);
						num8 = 0m;
					}
					if (decimal.Compare(num9, num25) >= 0)
					{
						num9 = decimal.Subtract(num9, num25);
						num25 = decimal.Subtract(num25, num25);
					}
					else
					{
						num25 = decimal.Subtract(num25, num9);
						num8 = 0m;
					}
					if (decimal.Compare(num10, num25) >= 0)
					{
						num10 = decimal.Subtract(num10, num25);
						num25 = decimal.Subtract(num25, num25);
					}
					else
					{
						num25 = decimal.Subtract(num25, num10);
						num8 = 0m;
					}
					if (decimal.Compare(num11, num25) >= 0)
					{
						num11 = decimal.Subtract(num11, num25);
						num25 = decimal.Subtract(num25, num25);
					}
					else
					{
						num25 = decimal.Subtract(num25, num11);
						num8 = 0m;
					}
					if (Operators.ConditionalCompareObjectGreaterEqual(dataRow["NTOtherForm"], num25, TextCompare: false))
					{
						dataRow["NTOtherForm"] = Operators.SubtractObject(dataRow["NTOtherForm"], num25);
						num25 = decimal.Subtract(num25, num25);
					}
					else
					{
						num25 = Conversions.ToDecimal(Operators.SubtractObject(num25, dataRow["NTOtherForm"]));
						dataRow["NTOtherForm"] = 0;
					}
				}
				num51 = num52;
				if (Operators.ConditionalCompareObjectGreaterEqual(dataRow["TBasicSalary"], num52, TextCompare: false))
				{
					dataRow["TBasicSalary"] = Operators.SubtractObject(dataRow["TBasicSalary"], num52);
					num51 = decimal.Subtract(num51, num52);
				}
				else
				{
					num51 = Conversions.ToDecimal(Operators.SubtractObject(num51, dataRow["TBasicSalary"]));
					dataRow["TBasicSalary"] = 0;
				}
				if (decimal.Compare(num51, 0m) > 0)
				{
					if (decimal.Compare(num7, num51) >= 0)
					{
						num7 = decimal.Subtract(num7, num51);
						num51 = decimal.Subtract(num51, num51);
					}
					else
					{
						num51 = decimal.Subtract(num51, num7);
						num7 = 0m;
					}
					if (decimal.Compare(num8, num51) >= 0)
					{
						num8 = decimal.Subtract(num8, num51);
						num51 = decimal.Subtract(num51, num51);
					}
					else
					{
						num51 = decimal.Subtract(num51, num8);
						num8 = 0m;
					}
					if (decimal.Compare(num12, num51) >= 0)
					{
						num12 = decimal.Subtract(num12, num51);
						num51 = decimal.Subtract(num51, num51);
					}
					else
					{
						num51 = decimal.Subtract(num51, num12);
						num8 = 0m;
					}
					if (decimal.Compare(num9, num51) >= 0)
					{
						num9 = decimal.Subtract(num9, num51);
						num51 = decimal.Subtract(num51, num51);
					}
					else
					{
						num51 = decimal.Subtract(num51, num9);
						num8 = 0m;
					}
					if (decimal.Compare(num10, num51) >= 0)
					{
						num10 = decimal.Subtract(num10, num51);
						num51 = decimal.Subtract(num51, num51);
					}
					else
					{
						num51 = decimal.Subtract(num51, num10);
						num8 = 0m;
					}
					if (decimal.Compare(num11, num51) >= 0)
					{
						num11 = decimal.Subtract(num11, num51);
						num51 = decimal.Subtract(num51, num51);
					}
					else
					{
						num51 = decimal.Subtract(num51, num11);
						num8 = 0m;
					}
					if (Operators.ConditionalCompareObjectGreaterEqual(dataRow["NTOtherForm"], num51, TextCompare: false))
					{
						dataRow["NTOtherForm"] = Operators.SubtractObject(dataRow["NTOtherForm"], num51);
						num51 = decimal.Subtract(num51, num51);
					}
					else
					{
						num51 = Conversions.ToDecimal(Operators.SubtractObject(num51, dataRow["NTOtherForm"]));
						dataRow["NTOtherForm"] = 0;
					}
				}
				dataRow["T13THMonth"] = decimal.Add(d, decGlobeAlphaAddTOtherBenefit);
				dataRow["TOtherForm"] = decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num7, num8), num12), num9), num10), num11);
				dataRow["Tax_Due"] = num13;
				dataRow["Tax_Withheld"] = num14;
				dataRow["T13THMonth"] = Operators.AddObject(dataRow["T13THMonth"], num48);
				dataRow["Tax_Withheld"] = Operators.AddObject(dataRow["Tax_Withheld"], num50);
				dataTable.Rows.Add(dataRow);
			}
			else
			{
				modMessages.ItemInError();
			}
		}
		else if (Operators.CompareString(strType, "7.4", TextCompare: false) == 0)
		{
			dataTable = myAlphalistDSGrid.Tables["RPAlphalist74"];
			array[0] = intHereEmployeeCode;
			DataRow dataRow = dataTable.Rows.Find(array);
			if (dataRow == null)
			{
				dataRow = dataTable.NewRow();
				dataRow["employee_code"] = intHereEmployeeCode;
				dataRow["PVNT13THMonth"] = num31;
				dataRow["PVNTDeminimis"] = num32;
				dataRow["PVNTContribution"] = num33;
				dataRow["PVNTOtherForm"] = decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num34, num26), num27), num28), num29), num30);
				dataRow["PVTBasicSalary"] = num36;
				dataRow["PVT13THMonth"] = num35;
				dataRow["PVTOtherForm"] = num37;
				dataRow["PTax_Withheld"] = num38;
				dataRow["PD13THMonth"] = num;
				if (decimal.Compare(decGlobeOtherBenefitMax, 0m) > 0)
				{
					dataRow["NT13THMonth"] = decGlobeOtherBenefitMax;
				}
				else
				{
					dataRow["NT13THMonth"] = decimal.Add(decimal.Add(decimal.Add(num2, num15), num53), num16);
					dataRow["NT13THMonth"] = Operators.AddObject(dataRow["NT13THMonth"], num44);
				}
				dataRow["NT13THMonth"] = Operators.AddObject(dataRow["NT13THMonth"], decGlobeAlphaPlus13thDeMinimis);
				dataRow["NTDeminimis"] = decimal.Subtract(decimal.Add(num3, num17), decGlobeAlphaMinisDeMinimis);
				dataRow["NTContribution"] = num4;
				dataRow["NTOtherForm"] = decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num5, num18), num23), num16), d2), num24), num19), num20), num21);
				dataRow["NTDeminimis"] = Operators.AddObject(dataRow["NTDeminimis"], num45);
				num4 = decimal.Add(num4, num46);
				dataRow["NTOtherForm"] = Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(dataRow["NTOtherForm"], num39), num40), num41), num42), num43), num47);
				num6 = decimal.Add(num6, d3);
				num12 = decimal.Add(num12, num49);
				num25 = num4;
				if (decimal.Compare(num6, num4) >= 0)
				{
					dataRow["TBasicSalary"] = decimal.Subtract(num6, num4);
					num25 = decimal.Subtract(num25, num4);
				}
				else
				{
					num25 = decimal.Subtract(num25, num6);
					dataRow["TBasicSalary"] = 0;
				}
				if (decimal.Compare(num25, 0m) > 0)
				{
					if (decimal.Compare(num7, num25) >= 0)
					{
						num7 = decimal.Subtract(num7, num25);
						num25 = decimal.Subtract(num25, num25);
					}
					else
					{
						num25 = decimal.Subtract(num25, num7);
						num7 = 0m;
					}
					if (decimal.Compare(num8, num25) >= 0)
					{
						num8 = decimal.Subtract(num8, num25);
						num25 = decimal.Subtract(num25, num25);
					}
					else
					{
						num25 = decimal.Subtract(num25, num8);
						num8 = 0m;
					}
					if (decimal.Compare(num12, num25) >= 0)
					{
						num12 = decimal.Subtract(num12, num25);
						num25 = decimal.Subtract(num25, num25);
					}
					else
					{
						num25 = decimal.Subtract(num25, num12);
						num8 = 0m;
					}
					if (decimal.Compare(num9, num25) >= 0)
					{
						num9 = decimal.Subtract(num9, num25);
						num25 = decimal.Subtract(num25, num25);
					}
					else
					{
						num25 = decimal.Subtract(num25, num9);
						num8 = 0m;
					}
					if (decimal.Compare(num10, num25) >= 0)
					{
						num10 = decimal.Subtract(num10, num25);
						num25 = decimal.Subtract(num25, num25);
					}
					else
					{
						num25 = decimal.Subtract(num25, num10);
						num8 = 0m;
					}
					if (decimal.Compare(num11, num25) >= 0)
					{
						num11 = decimal.Subtract(num11, num25);
						num25 = decimal.Subtract(num25, num25);
					}
					else
					{
						num25 = decimal.Subtract(num25, num11);
						num8 = 0m;
					}
					if (Operators.ConditionalCompareObjectGreaterEqual(dataRow["NTOtherForm"], num25, TextCompare: false))
					{
						dataRow["NTOtherForm"] = Operators.SubtractObject(dataRow["NTOtherForm"], num25);
						num25 = decimal.Subtract(num25, num25);
					}
					else
					{
						num25 = Conversions.ToDecimal(Operators.SubtractObject(num25, dataRow["NTOtherForm"]));
						dataRow["NTOtherForm"] = 0;
					}
				}
				dataRow["T13THMonth"] = decimal.Add(d, decGlobeAlphaAddTOtherBenefit);
				dataRow["TOtherForm"] = decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num7, num8), num9), num10), num11), num12);
				dataRow["T13THMonth"] = Operators.AddObject(dataRow["T13THMonth"], num48);
				dataRow["Tax_Due"] = num13;
				dataRow["Tax_Withheld"] = num14;
				dataRow["Tax_Withheld"] = Operators.AddObject(dataRow["Tax_Withheld"], num50);
				dataTable.Rows.Add(dataRow);
			}
			else
			{
				modMessages.ItemInError();
			}
		}
		else
		{
			if (Operators.CompareString(strType, "7.5", TextCompare: false) != 0)
			{
				return;
			}
			dataTable = myAlphalistDSGrid.Tables["RPAlphalist75"];
			array[0] = intHereEmployeeCode;
			DataRow dataRow = dataTable.Rows.Find(array);
			if (dataRow == null)
			{
				dataRow = dataTable.NewRow();
				dataRow["employee_code"] = intHereEmployeeCode;
				dataRow["PVNTBasic"] = num26;
				dataRow["PVNTHoliday"] = num27;
				dataRow["PVNTOvertime"] = num28;
				dataRow["PVNTND"] = num29;
				dataRow["PVNTHazard"] = num30;
				dataRow["PVNT13THMonth"] = num31;
				dataRow["PVNTDeminimis"] = num32;
				dataRow["PVNTContribution"] = num33;
				dataRow["PVNTOtherForm"] = num34;
				dataRow["PVT13THMonth"] = num35;
				dataRow["PVTOtherForm"] = decimal.Add(num37, num36);
				dataRow["PTax_Withheld"] = num38;
				dataRow["PD13THMonth"] = num;
				if (decimal.Compare(decGlobeOtherBenefitMax, 0m) > 0)
				{
					dataRow["NT13THMonth"] = decGlobeOtherBenefitMax;
				}
				else
				{
					dataRow["NT13THMonth"] = decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num2, num15), num53), num7), num16), num44);
				}
				dataRow["NT13THMonth"] = Operators.AddObject(dataRow["NT13THMonth"], decGlobeAlphaPlus13thDeMinimis);
				dataRow["NTDeminimis"] = decimal.Subtract(decimal.Add(num3, num17), decGlobeAlphaMinisDeMinimis);
				dataRow["NTContribution"] = num4;
				dataRow["NTOtherForm"] = decimal.Subtract(decimal.Add(decimal.Add(decimal.Add(num5, num18), num6), num23), num4);
				dataRow["Tax_Due"] = num13;
				dataRow["BasicDay"] = 0;
				dataRow["BasicMonth"] = 0;
				dataRow["BasicYear"] = 0;
				dataRow["NTHoliday"] = num54;
				dataRow["NTOvertime"] = num55;
				dataRow["NTND"] = num56;
				dataRow["NTHazard"] = num57;
				dataRow["NTDeminimis"] = Operators.AddObject(dataRow["NTDeminimis"], num45);
				dataRow["NTContribution"] = Operators.AddObject(dataRow["NTContribution"], num46);
				dataRow["NTOtherForm"] = Operators.SubtractObject(Operators.AddObject(Operators.AddObject(dataRow["NTOtherForm"], num47), num39), num46);
				dataRow["NTHoliday"] = Operators.AddObject(dataRow["NTHoliday"], num40);
				dataRow["NTOvertime"] = Operators.AddObject(dataRow["NTOvertime"], num41);
				dataRow["NTND"] = Operators.AddObject(dataRow["NTND"], num42);
				dataRow["NTHazard"] = Operators.AddObject(dataRow["NTHazard"], num43);
				dataRow["T13THMonth"] = decimal.Add(decimal.Add(d, d2), decGlobeAlphaAddTOtherBenefit);
				dataRow["TOtherForm"] = decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num9, num19), num10), num20), num11), num21), num12), num22);
				dataRow["Tax_Withheld"] = num14;
				dataRow["T13THMonth"] = Operators.AddObject(dataRow["T13THMonth"], num48);
				dataRow["TOtherForm"] = Operators.AddObject(dataRow["TOtherForm"], num49);
				dataRow["Tax_Withheld"] = Operators.AddObject(dataRow["Tax_Withheld"], num50);
				dataTable.Rows.Add(dataRow);
			}
			else
			{
				modMessages.ItemInError();
			}
		}
	}

	private void ComputeAlphalist2021(int intHereEmployeeCode, string strType)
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
		decimal num7 = 0m;
		decimal num8 = 0m;
		decimal d = 0m;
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
		decimal d2 = 0m;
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
		decimal d3 = 0m;
		decimal num49 = 0m;
		decimal num50 = 0m;
		decimal num51 = 0m;
		decimal num52 = 0m;
		decimal num53 = 0m;
		decimal num54 = 0m;
		decimal num55 = 0m;
		decimal num56 = 0m;
		decimal num57 = 0m;
		decimal num58 = 0m;
		decimal num59 = 0m;
		string[] array2 = new string[14]
		{
			"", "", "", "", "", "", "", "", "", "",
			"", "", "", ""
		};
		decimal num60 = 0m;
		decimal num61 = 0m;
		decimal num62 = 0m;
		decimal num63 = 0m;
		decimal num64 = 0m;
		string[] array3 = new string[2] { "RPPayrollAnnual", "RPPayroll" };
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = "SELECT SUM(nt_basic_salary) AS nt_basic_salary, SUM(nt_holiday) AS nt_holiday, SUM(nt_ot) AS nt_ot, SUM(nt_nd) AS nt_nd, SUM(nt_hazard) AS nt_hazard, SUM(nt_other_benefit) AS nt_other_benefit, SUM(nt_de_minimis) AS nt_de_minimis, SUM(nt_contribution) AS nt_contribution, SUM(nt_other_compensation) AS nt_other_compensation, SUM(t_other_benefit) AS t_other_benefit, SUM(t_basic_salary) AS t_basic_salary, SUM(t_other_compensation) AS t_other_compensation, SUM(tax_withheld) AS tax_withheld FROM Current_Employment WHERE employee_code = " + Conversions.ToString(intHereEmployeeCode) + " AND period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear) + " GROUP BY employee_code";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			num39 = Conversions.ToDecimal(sqlDataReader.GetValue(0));
			num40 = Conversions.ToDecimal(sqlDataReader.GetValue(1));
			num41 = Conversions.ToDecimal(sqlDataReader.GetValue(2));
			num42 = Conversions.ToDecimal(sqlDataReader.GetValue(3));
			num43 = Conversions.ToDecimal(sqlDataReader.GetValue(4));
			num44 = Conversions.ToDecimal(sqlDataReader.GetValue(5));
			num45 = Conversions.ToDecimal(sqlDataReader.GetValue(6));
			num46 = Conversions.ToDecimal(sqlDataReader.GetValue(7));
			num47 = Conversions.ToDecimal(sqlDataReader.GetValue(8));
			num48 = Conversions.ToDecimal(sqlDataReader.GetValue(9));
			d3 = Conversions.ToDecimal(sqlDataReader.GetValue(10));
			num49 = Conversions.ToDecimal(sqlDataReader.GetValue(11));
			num50 = Conversions.ToDecimal(sqlDataReader.GetValue(12));
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT SUM(nt_basic_salary) AS nt_basic_salary, SUM(nt_holiday) AS nt_holiday, SUM(nt_ot) AS nt_ot, SUM(nt_nd) AS nt_nd, SUM(nt_hazard) AS nt_hazard, SUM(nt_13th_month) AS nt_13th_month, SUM(nt_de_minimis) AS nt_de_minimis, SUM(nt_contribution) AS nt_contribution, SUM(nt_other_compensation) AS nt_other_compensation, SUM(t_13th_month) AS t_13th_month, SUM(t_basic_salary) AS t_basic_salary, SUM(t_other_compensation) AS t_other_compensation, SUM(tax_withheld) AS tax_withheld FROM Previous_Employment WHERE employee_code = " + Conversions.ToString(intHereEmployeeCode) + " AND period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear) + " GROUP BY employee_code";
		sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			num26 = Conversions.ToDecimal(sqlDataReader.GetValue(0));
			num27 = Conversions.ToDecimal(sqlDataReader.GetValue(1));
			num28 = Conversions.ToDecimal(sqlDataReader.GetValue(2));
			num29 = Conversions.ToDecimal(sqlDataReader.GetValue(3));
			num30 = Conversions.ToDecimal(sqlDataReader.GetValue(4));
			num31 = Conversions.ToDecimal(sqlDataReader.GetValue(5));
			num32 = Conversions.ToDecimal(sqlDataReader.GetValue(6));
			num33 = Conversions.ToDecimal(sqlDataReader.GetValue(7));
			num34 = Conversions.ToDecimal(sqlDataReader.GetValue(8));
			num35 = Conversions.ToDecimal(sqlDataReader.GetValue(9));
			num36 = Conversions.ToDecimal(sqlDataReader.GetValue(10));
			num37 = Conversions.ToDecimal(sqlDataReader.GetValue(11));
			num38 = Conversions.ToDecimal(sqlDataReader.GetValue(12));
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
		int num65 = 1;
		checked
		{
			do
			{
				DateTime dateTime2 = dateTime.AddMonths(1).AddDays(-1.0);
				sqlCommand.CommandText = "SELECT mwe FROM Employee_Salary_Rate WHERE employee_code = " + Conversions.ToString(intHereEmployeeCode) + " AND [date] <= '" + Conversions.ToString(dateTime2) + "' ORDER BY [date] DESC";
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					if (Operators.CompareString(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))), "Y", TextCompare: false) == 0)
					{
						array2[num65] = "Yes";
					}
					else
					{
						array2[num65] = "No";
					}
				}
				else
				{
					array2[num65] = "Yes";
				}
				sqlDataReader.Close();
				dateTime = dateTime.AddMonths(1);
				num65++;
			}
			while (num65 <= 12);
			sqlConnection.Close();
			num61 = 0m;
			num60 = 0m;
			num62 = 0m;
			num63 = 0m;
			num64 = 0m;
			num24 = 0m;
			num54 = 0m;
			num55 = 0m;
			int num66 = 0;
			DataTable dataTable;
			do
			{
				dataTable = myMonthDSGrid.Tables[array3[num66]];
				DataRow[] array4 = dataTable.Select("employee_code = " + Conversions.ToString(intHereEmployeeCode));
				foreach (DataRow dataRow in array4)
				{
					object left2 = dataRow["payroll_type"];
					if (Operators.ConditionalCompareObjectEqual(left2, "PA", TextCompare: false))
					{
						if (Operators.ConditionalCompareObjectEqual(dataRow["day_type_code"], 1, TextCompare: false))
						{
							num6 = new decimal(Convert.ToDouble(num6) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
							num23 = new decimal(Convert.ToDouble(num23) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
						}
						else
						{
							num8 = new decimal(Convert.ToDouble(num8) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
							num24 = new decimal(Convert.ToDouble(num24) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
						}
						object left3 = dataRow["day_type_code"];
						if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 3, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 4, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 7, TextCompare: false))))
						{
							num52 = new decimal(Convert.ToDouble(num52) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
							num53 = new decimal(Convert.ToDouble(num53) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
						}
						else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 2, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 5, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 6, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left3, 8, TextCompare: false)) || (Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left3, 9, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left3, 16, TextCompare: false))) || (Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left3, 25, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left3, 32, TextCompare: false))) || (Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left3, 34, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left3, 36, TextCompare: false))) || (Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left3, 39, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left3, 40, TextCompare: false)))))
						{
							num54 = new decimal(Convert.ToDouble(num54) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
							num55 = new decimal(Convert.ToDouble(num55) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
						}
						else if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left3, 17, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left3, 24, TextCompare: false))) || (Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left3, 37, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left3, 38, TextCompare: false)))))
						{
							num56 = new decimal(Convert.ToDouble(num56) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
							num57 = new decimal(Convert.ToDouble(num57) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
						}
						num58 = 0m;
						num59 = 0m;
					}
					else if (Operators.ConditionalCompareObjectEqual(left2, "PAE", TextCompare: false))
					{
						num7 = new decimal(Convert.ToDouble(num7) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["cola"]), "####.00")));
						num16 = new decimal(Convert.ToDouble(num16) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_cola"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left2, "PL", TextCompare: false))
					{
						num2 = new decimal(Convert.ToDouble(num2) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
						num15 = new decimal(Convert.ToDouble(num15) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left2, "PLD", TextCompare: false))
					{
						num2 = new decimal(Convert.ToDouble(num2) - Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
						num15 = new decimal(Convert.ToDouble(num15) - Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
						num3 = new decimal(Convert.ToDouble(num3) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
						num17 = new decimal(Convert.ToDouble(num17) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left2, "PAI", TextCompare: false))
					{
						num6 = new decimal(Convert.ToDouble(num6) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
						num23 = new decimal(Convert.ToDouble(num23) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left2, "PAO", TextCompare: false))
					{
						num8 = new decimal(Convert.ToDouble(num8) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
						num24 = new decimal(Convert.ToDouble(num24) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
						num54 = new decimal(Convert.ToDouble(num54) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
						num55 = new decimal(Convert.ToDouble(num55) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left2, "D", TextCompare: false))
					{
						num3 = new decimal(Convert.ToDouble(num3) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
						num17 = new decimal(Convert.ToDouble(num17) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left2, "TP", TextCompare: false))
					{
						num6 = new decimal(Convert.ToDouble(num6) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
						num23 = new decimal(Convert.ToDouble(num23) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left2, "TPN", TextCompare: false))
					{
						num8 = new decimal(Convert.ToDouble(num8) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
						num24 = new decimal(Convert.ToDouble(num24) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left2, "B", TextCompare: false))
					{
						num2 = new decimal(Convert.ToDouble(num2) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
						num15 = new decimal(Convert.ToDouble(num15) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left2, "I", TextCompare: false))
					{
						num3 = new decimal(Convert.ToDouble(num3) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
						num17 = new decimal(Convert.ToDouble(num17) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
						num63 = new decimal(Convert.ToDouble(num63) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
						num64 = new decimal(Convert.ToDouble(num64) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left2, "F", TextCompare: false))
					{
						object left4 = dataRow["detail_code"];
						if (Operators.ConditionalCompareObjectEqual(left4, 1, TextCompare: false))
						{
							num9 = new decimal(Convert.ToDouble(num9) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
							num19 = new decimal(Convert.ToDouble(num19) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
						}
						else if (Operators.ConditionalCompareObjectEqual(left4, 2, TextCompare: false))
						{
							num10 = new decimal(Convert.ToDouble(num10) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
							num20 = new decimal(Convert.ToDouble(num20) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
						}
						else if (Operators.ConditionalCompareObjectEqual(left4, 3, TextCompare: false))
						{
							num11 = new decimal(Convert.ToDouble(num11) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
							num21 = new decimal(Convert.ToDouble(num21) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
						}
						else
						{
							num12 = new decimal(Convert.ToDouble(num12) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
							num22 = new decimal(Convert.ToDouble(num22) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
						}
					}
					else if (Operators.ConditionalCompareObjectEqual(left2, "13", TextCompare: false))
					{
						num2 = new decimal(Convert.ToDouble(num2) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
						num15 = new decimal(Convert.ToDouble(num15) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
						num = new decimal(Convert.ToDouble(num) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
						num = new decimal(Convert.ToDouble(num) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left2, "SIL", TextCompare: false))
					{
						num2 = new decimal(Convert.ToDouble(num2) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
						num15 = new decimal(Convert.ToDouble(num15) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
					}
					else if (Operators.ConditionalCompareObjectEqual(left2, "SEP", TextCompare: false))
					{
						num5 = new decimal(Convert.ToDouble(num5) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
						num18 = new decimal(Convert.ToDouble(num18) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
					}
					else
					{
						if (!Operators.ConditionalCompareObjectEqual(left2, "DEC", TextCompare: false))
						{
							continue;
						}
						if (Operators.ConditionalCompareObjectNotEqual(dataRow["detail_code"], 4, TextCompare: false))
						{
							if (Operators.CompareString(array2[Conversions.ToInteger(dataRow["period_month"])], "Yes", TextCompare: false) == 0)
							{
								num60 = Conversions.ToDecimal(Operators.AddObject(num60, dataRow["amount"]));
							}
							else
							{
								num61 = Conversions.ToDecimal(Operators.AddObject(num61, dataRow["amount"]));
							}
							num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["amount"]));
						}
						else if (num66 == 1)
						{
							num13 = Conversions.ToDecimal(Operators.AddObject(num13, dataRow["amount"]));
						}
						else
						{
							num14 = Conversions.ToDecimal(Operators.AddObject(num14, dataRow["amount"]));
						}
					}
				}
				num66++;
			}
			while (num66 <= 1);
			dataTable = myMonthDSGrid.Tables["RPHiddenBenefit"];
			DataRow[] array5 = dataTable.Select("employee_code = " + Conversions.ToString(intHereEmployeeCode));
			foreach (DataRow dataRow in array5)
			{
				num51 = new decimal(Convert.ToDouble(num51) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
			}
			if (Operators.CompareString(strType, "1", TextCompare: false) == 0)
			{
				dataTable = myAlphalistDSGrid.Tables["RPAlphalist1"];
				array[0] = intHereEmployeeCode;
				DataRow dataRow = dataTable.Rows.Find(array);
				if (dataRow == null)
				{
					dataRow = dataTable.NewRow();
					dataRow["employee_code"] = intHereEmployeeCode;
					dataRow["PVNTBasic"] = num26;
					dataRow["NTHoliday"] = num52;
					dataRow["NTOvertime"] = num54;
					dataRow["NTND"] = num56;
					dataRow["NTHazard"] = num58;
					dataRow["PVNT13THMonth"] = num31;
					dataRow["PVNTDeminimis"] = num32;
					dataRow["PVNTContribution"] = num33;
					dataRow["PVNTOtherForm"] = decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num34, num26), num27), num28), num29), num30);
					dataRow["PVTBasicSalary"] = num36;
					dataRow["PVT13THMonth"] = num35;
					dataRow["PVTOtherForm"] = num37;
					dataRow["PTax_Withheld"] = num38;
					dataRow["PD13THMonth"] = num;
					if (decimal.Compare(decGlobeOtherBenefitMax, 0m) > 0)
					{
						dataRow["NT13THMonth"] = decGlobeOtherBenefitMax;
					}
					else
					{
						dataRow["NT13THMonth"] = decimal.Add(decimal.Add(decimal.Add(num2, num15), num51), num16);
						dataRow["NT13THMonth"] = Operators.AddObject(dataRow["NT13THMonth"], num44);
					}
					dataRow["NT13THMonth"] = Operators.AddObject(dataRow["NT13THMonth"], decGlobeAlphaPlus13thDeMinimis);
					dataRow["NTDeminimis"] = decimal.Subtract(decimal.Add(num3, num17), decGlobeAlphaMinisDeMinimis);
					dataRow["NTOtherForm"] = decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num5, num18), num23), d2), num24), num19), num20), num21);
					dataRow["NTDeminimis"] = Operators.AddObject(dataRow["NTDeminimis"], num45);
					num4 = decimal.Add(num4, num46);
					dataRow["NTContribution"] = num4;
					dataRow["NTOtherForm"] = Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(dataRow["NTOtherForm"], num39), num40), num41), num42), num43), num47);
					num6 = decimal.Add(num6, d3);
					num12 = decimal.Add(num12, num49);
					dataRow["NTHoliday"] = num53;
					dataRow["NTOvertime"] = num55;
					dataRow["NTND"] = num57;
					dataRow["NTHazard"] = num59;
					dataRow["NTBasicSalary"] = 0;
					if (decimal.Compare(num60, 0m) > 0)
					{
						dataRow["NTOtherForm"] = Operators.SubtractObject(dataRow["NTOtherForm"], num60);
					}
					if (decimal.Compare(num64, 0m) > 0)
					{
						dataRow["NTOtherForm"] = Operators.SubtractObject(dataRow["NTOtherForm"], num64);
					}
					num61 = decimal.Add(num61, num46);
					num25 = num61;
					if (decimal.Compare(num46, 0m) > 0)
					{
						num46 = num46;
					}
					if (decimal.Compare(num6, num61) >= 0)
					{
						dataRow["TBasicSalary"] = decimal.Subtract(num6, num61);
						num25 = decimal.Subtract(num25, num61);
					}
					else
					{
						num25 = decimal.Subtract(num25, num6);
						dataRow["TBasicSalary"] = 0;
					}
					num62 = num63;
					if (Operators.ConditionalCompareObjectGreaterEqual(dataRow["TBasicSalary"], num63, TextCompare: false))
					{
						dataRow["TBasicSalary"] = Operators.SubtractObject(dataRow["TBasicSalary"], num63);
						num62 = decimal.Subtract(num62, num63);
					}
					else
					{
						num62 = Conversions.ToDecimal(Operators.SubtractObject(num62, dataRow["TBasicSalary"]));
						dataRow["TBasicSalary"] = 0;
					}
					if (decimal.Compare(num25, 0m) > 0)
					{
						if (decimal.Compare(num7, num25) >= 0)
						{
							num7 = decimal.Subtract(num7, num25);
							num25 = decimal.Subtract(num25, num25);
						}
						else
						{
							num25 = decimal.Subtract(num25, num7);
							num7 = 0m;
						}
						if (decimal.Compare(num8, num25) >= 0)
						{
							num8 = decimal.Subtract(num8, num25);
							num25 = decimal.Subtract(num25, num25);
						}
						else
						{
							num25 = decimal.Subtract(num25, num8);
							num8 = 0m;
						}
						if (decimal.Compare(num12, num25) >= 0)
						{
							num12 = decimal.Subtract(num12, num25);
							num25 = decimal.Subtract(num25, num25);
						}
						else
						{
							num25 = decimal.Subtract(num25, num12);
							num8 = 0m;
						}
						if (decimal.Compare(num9, num25) >= 0)
						{
							num9 = decimal.Subtract(num9, num25);
							num25 = decimal.Subtract(num25, num25);
						}
						else
						{
							num25 = decimal.Subtract(num25, num9);
							num8 = 0m;
						}
						if (decimal.Compare(num10, num25) >= 0)
						{
							num10 = decimal.Subtract(num10, num25);
							num25 = decimal.Subtract(num25, num25);
						}
						else
						{
							num25 = decimal.Subtract(num25, num10);
							num8 = 0m;
						}
						if (decimal.Compare(num11, num25) >= 0)
						{
							num11 = decimal.Subtract(num11, num25);
							num25 = decimal.Subtract(num25, num25);
						}
						else
						{
							num25 = decimal.Subtract(num25, num11);
							num8 = 0m;
						}
						if (Operators.ConditionalCompareObjectGreaterEqual(dataRow["NTOtherForm"], num25, TextCompare: false))
						{
							dataRow["NTOtherForm"] = Operators.SubtractObject(dataRow["NTOtherForm"], num25);
							num25 = decimal.Subtract(num25, num25);
						}
						else
						{
							num25 = Conversions.ToDecimal(Operators.SubtractObject(num25, dataRow["NTOtherForm"]));
							dataRow["NTOtherForm"] = 0;
						}
					}
					if (decimal.Compare(num62, 0m) > 0)
					{
						if (decimal.Compare(num7, num62) >= 0)
						{
							num7 = decimal.Subtract(num7, num62);
							num62 = decimal.Subtract(num62, num62);
						}
						else
						{
							num62 = decimal.Subtract(num62, num7);
							num7 = 0m;
						}
						if (decimal.Compare(num8, num62) >= 0)
						{
							num8 = decimal.Subtract(num8, num62);
							num62 = decimal.Subtract(num62, num62);
						}
						else
						{
							num62 = decimal.Subtract(num62, num8);
							num8 = 0m;
						}
						if (decimal.Compare(num12, num62) >= 0)
						{
							num12 = decimal.Subtract(num12, num62);
							num62 = decimal.Subtract(num62, num62);
						}
						else
						{
							num62 = decimal.Subtract(num62, num12);
							num8 = 0m;
						}
						if (decimal.Compare(num9, num62) >= 0)
						{
							num9 = decimal.Subtract(num9, num62);
							num62 = decimal.Subtract(num62, num62);
						}
						else
						{
							num62 = decimal.Subtract(num62, num9);
							num8 = 0m;
						}
						if (decimal.Compare(num10, num62) >= 0)
						{
							num10 = decimal.Subtract(num10, num62);
							num62 = decimal.Subtract(num62, num62);
						}
						else
						{
							num62 = decimal.Subtract(num62, num10);
							num8 = 0m;
						}
						if (decimal.Compare(num11, num62) >= 0)
						{
							num11 = decimal.Subtract(num11, num62);
							num62 = decimal.Subtract(num62, num62);
						}
						else
						{
							num62 = decimal.Subtract(num62, num11);
							num8 = 0m;
						}
						if (Operators.ConditionalCompareObjectGreaterEqual(dataRow["NTOtherForm"], num62, TextCompare: false))
						{
							dataRow["NTOtherForm"] = Operators.SubtractObject(dataRow["NTOtherForm"], num62);
							num62 = decimal.Subtract(num62, num62);
						}
						else
						{
							num62 = Conversions.ToDecimal(Operators.SubtractObject(num62, dataRow["NTOtherForm"]));
							dataRow["NTOtherForm"] = 0;
						}
					}
					dataRow["T13THMonth"] = decimal.Add(d, decGlobeAlphaAddTOtherBenefit);
					dataRow["TOtherForm"] = decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num7, num8), num9), num10), num11), num12);
					dataRow["T13THMonth"] = Operators.AddObject(dataRow["T13THMonth"], num48);
					dataRow["Tax_Due"] = num13;
					dataRow["Tax_Withheld"] = num14;
					dataRow["Tax_Withheld"] = Operators.AddObject(dataRow["Tax_Withheld"], num50);
					if (Operators.CompareString(modVariable.strShareCompanyConnectionName, "Kainitz", TextCompare: false) == 0)
					{
						if (decimal.Compare(nudOtherYear.Value, 2023m) == 0)
						{
							switch (intHereEmployeeCode)
							{
							case 8:
								dataRow["Tax_Withheld"] = 3065.5;
								break;
							case 9:
								dataRow["Tax_Withheld"] = 3065.5;
								break;
							case 17:
								dataRow["Tax_Withheld"] = 21630;
								break;
							case 18:
								dataRow["Tax_Withheld"] = 60148;
								break;
							case 19:
								dataRow["Tax_Withheld"] = 141523.65;
								break;
							case 46:
								dataRow["Tax_Withheld"] = 3065.5;
								break;
							}
						}
						else if (decimal.Compare(nudOtherYear.Value, 2024m) == 0)
						{
							switch (intHereEmployeeCode)
							{
							case 8:
								dataRow["Tax_Withheld"] = 0;
								break;
							case 9:
								dataRow["Tax_Withheld"] = 0;
								break;
							case 17:
								dataRow["Tax_Withheld"] = 26326.76;
								break;
							case 18:
								dataRow["Tax_Withheld"] = 18464;
								break;
							case 19:
								dataRow["Tax_Withheld"] = 4703;
								break;
							case 21:
								dataRow["Tax_Withheld"] = 0;
								break;
							case 46:
								dataRow["Tax_Withheld"] = 0;
								break;
							}
						}
					}
					dataTable.Rows.Add(dataRow);
				}
				else
				{
					modMessages.ItemInError();
				}
			}
			else
			{
				if (Operators.CompareString(strType, "2", TextCompare: false) != 0)
				{
					return;
				}
				dataTable = myAlphalistDSGrid.Tables["RPAlphalist2"];
				array[0] = intHereEmployeeCode;
				DataRow dataRow = dataTable.Rows.Find(array);
				if (dataRow == null)
				{
					dataRow = dataTable.NewRow();
					dataRow["employee_code"] = intHereEmployeeCode;
					dataRow["PVNTBasic"] = num26;
					dataRow["PVNTHoliday"] = num27;
					dataRow["PVNTOvertime"] = num28;
					dataRow["PVNTND"] = num29;
					dataRow["PVNTHazard"] = num30;
					dataRow["PVNT13THMonth"] = num31;
					dataRow["PVNTDeminimis"] = num32;
					dataRow["PVNTContribution"] = num33;
					dataRow["PVNTOtherForm"] = num34;
					dataRow["PVT13THMonth"] = num35;
					dataRow["PVTOtherForm"] = decimal.Add(num37, num36);
					dataRow["PTax_Withheld"] = num38;
					dataRow["PD13THMonth"] = num;
					if (decimal.Compare(decGlobeOtherBenefitMax, 0m) > 0)
					{
						dataRow["NT13THMonth"] = decGlobeOtherBenefitMax;
					}
					else
					{
						dataRow["NT13THMonth"] = decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num2, num15), num51), num7), num16), num44);
					}
					dataRow["NTDeminimis"] = decimal.Add(num3, num17);
					dataRow["NTContribution"] = num4;
					dataRow["NTOtherForm"] = decimal.Add(num5, num18);
					dataRow["Tax_Due"] = num13;
					dataRow["BasicDay"] = 0;
					dataRow["BasicMonth"] = 0;
					dataRow["BasicYear"] = 0;
					dataRow["NTHoliday"] = decimal.Add(num52, num53);
					dataRow["NTOvertime"] = decimal.Add(num54, num55);
					dataRow["NTND"] = decimal.Add(num56, num57);
					dataRow["NTHazard"] = decimal.Add(num58, num59);
					dataRow["NTBasicSalary"] = decimal.Subtract(decimal.Add(num6, num23), num4);
					dataRow["NTDeminimis"] = Operators.AddObject(dataRow["NTDeminimis"], num45);
					dataRow["NTContribution"] = Operators.AddObject(dataRow["NTContribution"], num46);
					dataRow["NTOtherForm"] = Operators.AddObject(dataRow["NTOtherForm"], num47);
					dataRow["NTBasicSalary"] = Operators.SubtractObject(Operators.AddObject(dataRow["NTBasicSalary"], num39), num46);
					dataRow["NTHoliday"] = Operators.AddObject(dataRow["NTHoliday"], num40);
					dataRow["NTOvertime"] = Operators.AddObject(dataRow["NTOvertime"], num41);
					dataRow["NTND"] = Operators.AddObject(dataRow["NTND"], num42);
					dataRow["NTHazard"] = Operators.AddObject(dataRow["NTHazard"], num43);
					dataRow["T13THMonth"] = decimal.Add(decimal.Add(d, d2), decGlobeAlphaAddTOtherBenefit);
					dataRow["TOtherForm"] = decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num9, num19), num10), num20), num11), num21), num12), num22);
					dataRow["Tax_Withheld"] = num14;
					dataRow["T13THMonth"] = Operators.AddObject(dataRow["T13THMonth"], num48);
					dataRow["TOtherForm"] = Operators.AddObject(dataRow["TOtherForm"], num49);
					dataRow["Tax_Withheld"] = Operators.AddObject(dataRow["Tax_Withheld"], num50);
					dataTable.Rows.Add(dataRow);
				}
				else
				{
					modMessages.ItemInError();
				}
			}
		}
	}

	private void ComputeFile()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		int num = 0;
		string text = "";
		string value = "";
		string value2 = "";
		string value3 = "";
		string text2 = "";
		string text3 = "";
		decimal num2 = 0m;
		decimal num3 = 0m;
		string text4 = "";
		string text5 = "";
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
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT first_name, middle_name, last_name, ROD_code, street, City.name AS city, Province.name AS province, zip_code FROM Company_Profile INNER JOIN Province ON Company_Profile.province = Province.code INNER JOIN City ON Company_Profile.city = City.code";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			_ = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1)));
			_ = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2)));
			text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3)));
			if (Operators.CompareString(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))), "", TextCompare: false) == 0)
			{
				_ = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(6)));
			}
			else
			{
				_ = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(6)));
			}
			Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(7)));
		}
		sqlDataReader.Close();
		FileStream stream = new FileStream(txtFilePath.Text, FileMode.Create);
		StreamWriter streamWriter = new StreamWriter(stream, Encoding.ASCII);
		streamWriter.WriteLine("H1604CF," + strGlobeEmployerTIN + "," + strGlobeEmployerTINExtra + ",12/31/" + Conversions.ToString(nudOtherYear.Value) + ",N,0," + text);
		num = 1;
		DataRow[] array = myAlphalistDSGrid.Tables["RPAlphalist71"].Select();
		pnlProgressBar.Visible = true;
		prbProgress.Value = 0;
		prbProgress.Maximum = array.Length;
		DataRow[] array2 = array;
		checked
		{
			DateTime dateTime = default;
			DateTime dateTime2 = default;
			foreach (DataRow dataRow in array2)
			{
				DataRow[] array3 = myAlphalistDSGrid.Tables["EmployeeCalendar"].Select(Conversions.ToString(Operators.ConcatenateObject("code =", dataRow["employee_code"])));
				foreach (DataRow obj in array3)
				{
					value = Strings.Trim(Conversions.ToString(obj["last_name"]));
					value2 = Strings.Trim(Conversions.ToString(obj["first_name"]));
					value3 = Strings.Trim(Conversions.ToString(obj["middle_name"]));
					dateTime = Conversions.ToDate(obj["from_date"]);
					dateTime2 = Conversions.ToDate(obj["to_date"]);
				}
				DataRow[] array4 = myAlphalistDSGrid.Tables["Employee"].Select(Conversions.ToString(Operators.ConcatenateObject("code =", dataRow["employee_code"])));
				for (int k = 0; k < array4.Length; k++)
				{
					text2 = Strings.Trim(Conversions.ToString(array4[k]["tin"]));
					text3 = Strings.Replace(text2, "-", "");
					if (text3.Length != 9)
					{
						if (text3.Length != 12)
						{
							text3 = ((text3.Length != 13) ? "" : Strings.Mid(text3, 10, 4));
						}
						else
						{
							text3 = "0" + Strings.Mid(text3, 10, 3);
						}
					}
					else
					{
						text3 = "0000";
					}
					text2 = Strings.Mid(Strings.Replace(text2, "-", ""), 1, 9);
				}
				if (Operators.ConditionalCompareObjectGreater(Operators.SubtractObject(dataRow["Tax_Due"], dataRow["Tax_Withheld"]), 0, TextCompare: false))
				{
					num12 = Conversions.ToDecimal(Operators.SubtractObject(dataRow["Tax_Due"], dataRow["Tax_Withheld"]));
					num13 = 0m;
					num30 = decimal.Add(num30, num12);
				}
				else
				{
					num12 = 0m;
					num13 = Conversions.ToDecimal(Operators.SubtractObject(dataRow["Tax_Withheld"], dataRow["Tax_Due"]));
					num31 = decimal.Add(num31, num13);
				}
				num7 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(dataRow["NT13THMonth"], dataRow["NTDeMinimis"]), dataRow["NTContribution"]), dataRow["NTOtherForm"]), dataRow["TBasicSalary"]), dataRow["T13THMonth"]), dataRow["TOtherForm"]));
				num8 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(Operators.AddObject(dataRow["NT13THMonth"], dataRow["NTDeMinimis"]), dataRow["NTContribution"]), dataRow["NTOtherForm"]));
				num9 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(dataRow["TBasicSalary"], dataRow["T13THMonth"]), dataRow["TOtherForm"]));
				num14 = decimal.Add(num14, num7);
				num15 = decimal.Add(num15, num8);
				num29 = decimal.Add(num29, num9);
				num20 = Conversions.ToDecimal(Operators.AddObject(num20, dataRow["NT13THMonth"]));
				num21 = Conversions.ToDecimal(Operators.AddObject(num21, dataRow["NTDeMinimis"]));
				num22 = Conversions.ToDecimal(Operators.AddObject(num22, dataRow["NTContribution"]));
				num23 = Conversions.ToDecimal(Operators.AddObject(num23, dataRow["NTOtherForm"]));
				num24 = Conversions.ToDecimal(Operators.AddObject(num24, dataRow["TBasicSalary"]));
				num25 = Conversions.ToDecimal(Operators.AddObject(num25, dataRow["T13THMonth"]));
				num26 = Conversions.ToDecimal(Operators.AddObject(num26, dataRow["TOtherForm"]));
				num27 = Conversions.ToDecimal(Operators.AddObject(num27, dataRow["Tax_Due"]));
				num28 = Conversions.ToDecimal(Operators.AddObject(num28, dataRow["Tax_Withheld"]));
				streamWriter.WriteLine("D7.1,1604CF," + strGlobeEmployerTIN + "," + strGlobeEmployerTINExtra + ",12/31/" + Conversions.ToString(intGlobeAlphaSelectedYear) + "," + Conversions.ToString(num) + "," + text2 + "," + text3 + ",\"" + Strings.UCase(value) + "\",\"" + Strings.UCase(value2) + "\",\"" + Strings.UCase(value3) + "\"," + Strings.Format(dateTime, "MM/dd/yyyy") + "," + Strings.Format(dateTime2, "MM/dd/yyyy") + "," + Strings.Format(num7, "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NT13THMonth"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTDeMinimis"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTContribution"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTOtherForm"]), "0.00") + "," + Strings.Format(num8, "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["TBasicSalary"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["T13THMonth"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["TOtherForm"]), "0.00") + "," + Strings.Format(num9, "0.00") + ",,0.00,0.00," + Strings.Format(num9, "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["Tax_Due"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["Tax_Withheld"]), "0.00") + "," + Strings.Format(num12, "0.00") + "," + Strings.Format(num13, "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["Tax_Due"]), "0.00") + ",Y");
				num++;
				prbProgress.Value += 1;
			}
			streamWriter.WriteLine("C7.1,1604CF," + strGlobeEmployerTIN + "," + strGlobeEmployerTINExtra + ",12/31/" + Conversions.ToString(intGlobeAlphaSelectedYear) + "," + Strings.Format(num14, "0.00") + "," + Strings.Format(num20, "0.00") + "," + Strings.Format(num21, "0.00") + "," + Strings.Format(num22, "0.00") + "," + Strings.Format(num23, "0.00") + "," + Strings.Format(num15, "0.00") + "," + Strings.Format(num24, "0.00") + "," + Strings.Format(num25, "0.00") + "," + Strings.Format(num26, "0.00") + "," + Strings.Format(num29, "0.00") + ",0.00,0.00," + Strings.Format(num29, "0.00") + "," + Strings.Format(num27, "0.00") + "," + Strings.Format(num28, "0.00") + "," + Strings.Format(num30, "0.00") + "," + Strings.Format(num31, "0.00") + "," + Strings.Format(num27, "0.00"));
			num14 = 0m;
			num15 = 0m;
			num29 = 0m;
			num48 = 0m;
			num49 = 0m;
			num32 = 0m;
			num33 = 0m;
			num34 = 0m;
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
			num35 = 0m;
			num36 = 0m;
			num37 = 0m;
			num38 = 0m;
			num39 = 0m;
			num40 = 0m;
			num41 = 0m;
			num42 = 0m;
			num43 = 0m;
			num44 = 0m;
			num45 = 0m;
			num46 = 0m;
			num47 = 0m;
			num48 = 0m;
			num49 = 0m;
			num30 = 0m;
			num31 = 0m;
			num = 1;
			array = myAlphalistDSGrid.Tables["RPAlphalist73"].Select();
			prbProgress.Value = 0;
			prbProgress.Maximum = array.Length;
			DataRow[] array5 = array;
			foreach (DataRow dataRow in array5)
			{
				DataRow[] array6 = myAlphalistDSGrid.Tables["Employee"].Select(Conversions.ToString(Operators.ConcatenateObject("code =", dataRow["employee_code"])));
				foreach (DataRow obj2 in array6)
				{
					value = Strings.Trim(Conversions.ToString(obj2["last_name"]));
					value2 = Strings.Trim(Conversions.ToString(obj2["first_name"]));
					value3 = Strings.Trim(Conversions.ToString(obj2["middle_name"]));
					text2 = Strings.Trim(Conversions.ToString(obj2["tin"]));
					text3 = Strings.Replace(text2, "-", "");
					if (text3.Length != 9)
					{
						if (text3.Length != 12)
						{
							text3 = ((text3.Length != 13) ? "" : Strings.Mid(text3, 10, 4));
						}
						else
						{
							text3 = "0" + Strings.Mid(text3, 10, 3);
						}
					}
					else
					{
						text3 = "0000";
					}
					text2 = Strings.Mid(Strings.Replace(text2, "-", ""), 1, 9);
				}
				if (Operators.ConditionalCompareObjectGreater(Operators.SubtractObject(dataRow["Tax_Due"], dataRow["Tax_Withheld"]), 0, TextCompare: false))
				{
					num12 = Conversions.ToDecimal(Operators.SubtractObject(dataRow["Tax_Due"], dataRow["Tax_Withheld"]));
					num13 = 0m;
					num30 = decimal.Add(num30, num12);
				}
				else
				{
					num12 = 0m;
					num13 = Conversions.ToDecimal(Operators.SubtractObject(dataRow["Tax_Withheld"], dataRow["Tax_Due"]));
					num31 = decimal.Add(num31, num13);
				}
				num7 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(dataRow["NT13THMonth"], dataRow["NTDeMinimis"]), dataRow["NTContribution"]), dataRow["NTOtherForm"]), dataRow["TBasicSalary"]), dataRow["T13THMonth"]), dataRow["TOtherForm"]));
				num8 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(Operators.AddObject(dataRow["NT13THMonth"], dataRow["NTDeMinimis"]), dataRow["NTContribution"]), dataRow["NTOtherForm"]));
				num9 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(dataRow["TBasicSalary"], dataRow["T13THMonth"]), dataRow["TOtherForm"]));
				num14 = decimal.Add(num14, num7);
				num15 = decimal.Add(num15, num8);
				num29 = decimal.Add(num29, num9);
				num20 = Conversions.ToDecimal(Operators.AddObject(num20, dataRow["NT13THMonth"]));
				num21 = Conversions.ToDecimal(Operators.AddObject(num21, dataRow["NTDeMinimis"]));
				num22 = Conversions.ToDecimal(Operators.AddObject(num22, dataRow["NTContribution"]));
				num23 = Conversions.ToDecimal(Operators.AddObject(num23, dataRow["NTOtherForm"]));
				num24 = Conversions.ToDecimal(Operators.AddObject(num24, dataRow["TBasicSalary"]));
				num25 = Conversions.ToDecimal(Operators.AddObject(num25, dataRow["T13THMonth"]));
				num26 = Conversions.ToDecimal(Operators.AddObject(num26, dataRow["TOtherForm"]));
				num27 = Conversions.ToDecimal(Operators.AddObject(num27, dataRow["Tax_Due"]));
				num28 = Conversions.ToDecimal(Operators.AddObject(num28, dataRow["Tax_Withheld"]));
				streamWriter.WriteLine("D7.3,1604CF," + strGlobeEmployerTIN + "," + strGlobeEmployerTINExtra + ",12/31/" + Conversions.ToString(intGlobeAlphaSelectedYear) + "," + Conversions.ToString(num) + "," + text2 + "," + text3 + ",\"" + Strings.UCase(value) + "\",\"" + Strings.UCase(value2) + "\",\"" + Strings.UCase(value3) + "\"," + Strings.Format(num7, "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NT13THMonth"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTDeMinimis"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTContribution"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTOtherForm"]), "0.00") + "," + Strings.Format(num8, "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["TBasicSalary"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["T13THMonth"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["TOtherForm"]), "0.00") + "," + Strings.Format(num9, "0.00") + ",,0.00,0.00," + Strings.Format(num9, "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["Tax_Due"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["Tax_Withheld"]), "0.00") + "," + Strings.Format(num12, "0.00") + "," + Strings.Format(num13, "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["Tax_Due"]), "0.00") + ",Y");
				num++;
				prbProgress.Value += 1;
			}
			streamWriter.WriteLine("C7.3,1604CF," + strGlobeEmployerTIN + "," + strGlobeEmployerTINExtra + ",12/31/" + Conversions.ToString(intGlobeAlphaSelectedYear) + "," + Strings.Format(num14, "0.00") + "," + Strings.Format(num20, "0.00") + "," + Strings.Format(num21, "0.00") + "," + Strings.Format(num22, "0.00") + "," + Strings.Format(num23, "0.00") + "," + Strings.Format(num15, "0.00") + "," + Strings.Format(num24, "0.00") + "," + Strings.Format(num25, "0.00") + "," + Strings.Format(num26, "0.00") + "," + Strings.Format(num29, "0.00") + ",0.00,0.00," + Strings.Format(num29, "0.00") + "," + Strings.Format(num27, "0.00") + "," + Strings.Format(num28, "0.00") + "," + Strings.Format(num30, "0.00") + "," + Strings.Format(num31, "0.00") + "," + Strings.Format(num27, "0.00"));
			num14 = 0m;
			num15 = 0m;
			num29 = 0m;
			num48 = 0m;
			num49 = 0m;
			num32 = 0m;
			num33 = 0m;
			num34 = 0m;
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
			num35 = 0m;
			num36 = 0m;
			num37 = 0m;
			num38 = 0m;
			num39 = 0m;
			num40 = 0m;
			num41 = 0m;
			num42 = 0m;
			num43 = 0m;
			num44 = 0m;
			num45 = 0m;
			num46 = 0m;
			num47 = 0m;
			num48 = 0m;
			num49 = 0m;
			num30 = 0m;
			num31 = 0m;
			num = 1;
			array = myAlphalistDSGrid.Tables["RPAlphalist74"].Select();
			prbProgress.Value = 0;
			prbProgress.Maximum = array.Length;
			DataRow[] array7 = array;
			foreach (DataRow dataRow in array7)
			{
				DataRow[] array8 = myAlphalistDSGrid.Tables["Employee"].Select(Conversions.ToString(Operators.ConcatenateObject("code =", dataRow["employee_code"])));
				foreach (DataRow obj3 in array8)
				{
					value = Strings.Trim(Conversions.ToString(obj3["last_name"]));
					value2 = Strings.Trim(Conversions.ToString(obj3["first_name"]));
					value3 = Strings.Trim(Conversions.ToString(obj3["middle_name"]));
					text2 = Strings.Trim(Conversions.ToString(obj3["tin"]));
					text3 = Strings.Replace(text2, "-", "");
					if (text3.Length != 9)
					{
						if (text3.Length != 12)
						{
							text3 = ((text3.Length != 13) ? "" : Strings.Mid(text3, 10, 4));
						}
						else
						{
							text3 = "0" + Strings.Mid(text3, 10, 3);
						}
					}
					else
					{
						text3 = "0000";
					}
					text2 = Strings.Mid(Strings.Replace(text2, "-", ""), 1, 9);
				}
				num40 = Conversions.ToDecimal(Operators.AddObject(num40, dataRow["PVNT13THMonth"]));
				num41 = Conversions.ToDecimal(Operators.AddObject(num41, dataRow["PVNTDeMinimis"]));
				num42 = Conversions.ToDecimal(Operators.AddObject(num42, dataRow["PVNTContribution"]));
				num43 = Conversions.ToDecimal(Operators.AddObject(num43, dataRow["PVNTOtherForm"]));
				num45 = Conversions.ToDecimal(Operators.AddObject(num45, dataRow["PVTBasicSalary"]));
				num44 = Conversions.ToDecimal(Operators.AddObject(num44, dataRow["PVT13THMonth"]));
				num46 = Conversions.ToDecimal(Operators.AddObject(num46, dataRow["PVTOtherForm"]));
				num47 = Conversions.ToDecimal(Operators.AddObject(num47, dataRow["PTax_Withheld"]));
				num10 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(Operators.AddObject(dataRow["PVNT13THMonth"], dataRow["PVNTDeMinimis"]), dataRow["PVNTContribution"]), dataRow["PVNTOtherForm"]));
				num11 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(dataRow["PVTBasicSalary"], dataRow["PVT13THMonth"]), dataRow["PVTOtherForm"]));
				num48 = decimal.Add(num48, num10);
				num49 = decimal.Add(num49, num11);
				if (Operators.ConditionalCompareObjectGreater(Operators.SubtractObject(dataRow["Tax_Due"], Operators.AddObject(dataRow["Tax_Withheld"], dataRow["PTax_Withheld"])), 0, TextCompare: false))
				{
					num12 = Conversions.ToDecimal(Operators.SubtractObject(dataRow["Tax_Due"], Operators.AddObject(dataRow["Tax_Withheld"], dataRow["PTax_Withheld"])));
					num13 = 0m;
					num30 = decimal.Add(num30, num12);
				}
				else
				{
					num12 = 0m;
					num13 = Conversions.ToDecimal(Operators.SubtractObject(Operators.AddObject(dataRow["Tax_Withheld"], dataRow["PTax_Withheld"]), dataRow["Tax_Due"]));
					num31 = decimal.Add(num31, num13);
				}
				num7 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(dataRow["PVNT13THMonth"], dataRow["PVNTDeMinimis"]), dataRow["PVNTContribution"]), dataRow["PVNTOtherForm"]), dataRow["PVTBasicSalary"]), dataRow["PVT13THMonth"]), dataRow["PVTOtherForm"]), dataRow["NT13THMonth"]), dataRow["NTDeMinimis"]), dataRow["NTContribution"]), dataRow["NTOtherForm"]), dataRow["TBasicSalary"]), dataRow["T13THMonth"]), dataRow["TOtherForm"]));
				num8 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(Operators.AddObject(dataRow["NT13THMonth"], dataRow["NTDeMinimis"]), dataRow["NTContribution"]), dataRow["NTOtherForm"]));
				num9 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(dataRow["TBasicSalary"], dataRow["T13THMonth"]), dataRow["TOtherForm"]));
				num14 = decimal.Add(num14, num7);
				num15 = decimal.Add(num15, num8);
				num29 = decimal.Add(num29, num9);
				num20 = Conversions.ToDecimal(Operators.AddObject(num20, dataRow["NT13THMonth"]));
				num21 = Conversions.ToDecimal(Operators.AddObject(num21, dataRow["NTDeMinimis"]));
				num22 = Conversions.ToDecimal(Operators.AddObject(num22, dataRow["NTContribution"]));
				num23 = Conversions.ToDecimal(Operators.AddObject(num23, dataRow["NTOtherForm"]));
				num24 = Conversions.ToDecimal(Operators.AddObject(num24, dataRow["TBasicSalary"]));
				num25 = Conversions.ToDecimal(Operators.AddObject(num25, dataRow["T13THMonth"]));
				num26 = Conversions.ToDecimal(Operators.AddObject(num26, dataRow["TOtherForm"]));
				num27 = Conversions.ToDecimal(Operators.AddObject(num27, dataRow["Tax_Due"]));
				num28 = Conversions.ToDecimal(Operators.AddObject(num28, dataRow["Tax_Withheld"]));
				num47 = Conversions.ToDecimal(Operators.AddObject(num47, dataRow["PTax_Withheld"]));
				streamWriter.WriteLine("D7.4,1604CF," + strGlobeEmployerTIN + "," + strGlobeEmployerTINExtra + ",12/31/" + Conversions.ToString(intGlobeAlphaSelectedYear) + "," + Conversions.ToString(num) + "," + text2 + "," + text3 + ",\"" + Strings.UCase(value) + "\",\"" + Strings.UCase(value2) + "\",\"" + Strings.UCase(value3) + "\"," + Strings.Format(num7, "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNT13THMonth"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTDeMinimis"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTContribution"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTOtherForm"]), "0.00") + "," + Strings.Format(num10, "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVTBasicSalary"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVT13THMonth"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVTOtherForm"]), "0.00") + "," + Strings.Format(num11, "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NT13THMonth"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTDeMinimis"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTContribution"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTOtherForm"]), "0.00") + "," + Strings.Format(num8, "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["TBasicSalary"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["T13THMonth"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["TOtherForm"]), "0.00") + "," + Strings.Format(num9, "0.00") + "," + Strings.Format(decimal.Add(num9, num11), "0.00") + ",,0.00,0.00," + Strings.Format(decimal.Add(num9, num11), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["Tax_Due"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PTax_Withheld"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["Tax_Withheld"]), "0.00") + "," + Strings.Format(num12, "0.00") + "," + Strings.Format(num13, "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["Tax_Due"]), "0.00"));
				num++;
				prbProgress.Value += 1;
			}
			streamWriter.WriteLine("C7.4,1604CF," + strGlobeEmployerTIN + "," + strGlobeEmployerTINExtra + ",12/31/" + Conversions.ToString(intGlobeAlphaSelectedYear) + "," + Strings.Format(num14, "0.00") + "," + Strings.Format(num40, "0.00") + "," + Strings.Format(num41, "0.00") + "," + Strings.Format(num42, "0.00") + "," + Strings.Format(num43, "0.00") + "," + Strings.Format(num48, "0.00") + "," + Strings.Format(num45, "0.00") + "," + Strings.Format(num44, "0.00") + "," + Strings.Format(num46, "0.00") + "," + Strings.Format(num49, "0.00") + "," + Strings.Format(num20, "0.00") + "," + Strings.Format(num21, "0.00") + "," + Strings.Format(num22, "0.00") + "," + Strings.Format(num23, "0.00") + "," + Strings.Format(num15, "0.00") + "," + Strings.Format(num24, "0.00") + "," + Strings.Format(num25, "0.00") + "," + Strings.Format(num26, "0.00") + "," + Strings.Format(num29, "0.00") + "," + Strings.Format(decimal.Add(num29, num49), "0.00") + ",0.00,0.00," + Strings.Format(decimal.Add(num29, num49), "0.00") + "," + Strings.Format(num27, "0.00") + "," + Strings.Format(num47, "0.00") + "," + Strings.Format(num28, "0.00") + "," + Strings.Format(num30, "0.00") + "," + Strings.Format(num31, "0.00") + "," + Strings.Format(num27, "0.00"));
			num14 = 0m;
			num15 = 0m;
			num29 = 0m;
			num48 = 0m;
			num49 = 0m;
			num32 = 0m;
			num33 = 0m;
			num34 = 0m;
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
			num35 = 0m;
			num36 = 0m;
			num37 = 0m;
			num38 = 0m;
			num39 = 0m;
			num40 = 0m;
			num41 = 0m;
			num42 = 0m;
			num43 = 0m;
			num44 = 0m;
			num45 = 0m;
			num46 = 0m;
			num47 = 0m;
			num48 = 0m;
			num49 = 0m;
			num30 = 0m;
			num31 = 0m;
			num = 1;
			array = myAlphalistDSGrid.Tables["RPAlphalist75"].Select();
			prbProgress.Value = 0;
			prbProgress.Maximum = array.Length;
			DataRow[] array9 = array;
			foreach (DataRow dataRow in array9)
			{
				DataRow[] array10 = myAlphalistDSGrid.Tables["EmployeeCalendar"].Select(Conversions.ToString(Operators.ConcatenateObject("code =", dataRow["employee_code"])));
				foreach (DataRow obj4 in array10)
				{
					dateTime = Conversions.ToDate(obj4["from_date"]);
					dateTime2 = Conversions.ToDate(obj4["to_date"]);
					num2 = Conversions.ToDecimal(obj4["eemr"]);
					num3 = Conversions.ToDecimal(obj4["salary"]);
					text4 = Strings.Trim(Conversions.ToString(obj4["salary_type"]));
					text5 = Strings.Trim(Conversions.ToString(obj4["region"]));
					if (Operators.CompareString(text4, "M", TextCompare: false) == 0)
					{
						num4 = Conversions.ToDecimal(Convert.ToDouble(num4) == Conversions.ToDouble(Strings.Format(decimal.Divide(decimal.Multiply(num3, 12m), num2), "0.00")));
						num5 = num3;
						num6 = decimal.Multiply(num3, 12m);
					}
					else
					{
						num4 = num3;
						num5 = Conversions.ToDecimal(Strings.Format(decimal.Divide(decimal.Multiply(num3, num2), 12m), "0.00"));
						num6 = decimal.Multiply(num3, num2);
					}
					num32 = decimal.Add(num32, num4);
					num33 = decimal.Add(num33, num5);
					num34 = decimal.Add(num34, num6);
				}
				DataRow[] array11 = myAlphalistDSGrid.Tables["Employee"].Select(Conversions.ToString(Operators.ConcatenateObject("code =", dataRow["employee_code"])));
				foreach (DataRow obj5 in array11)
				{
					value = Strings.Trim(Conversions.ToString(obj5["last_name"]));
					value2 = Strings.Trim(Conversions.ToString(obj5["first_name"]));
					value3 = Strings.Trim(Conversions.ToString(obj5["middle_name"]));
					text2 = Strings.Trim(Conversions.ToString(obj5["tin"]));
					text3 = Strings.Replace(text2, "-", "");
					if (text3.Length != 9)
					{
						if (text3.Length != 12)
						{
							text3 = ((text3.Length != 13) ? "" : Strings.Mid(text3, 10, 4));
						}
						else
						{
							text3 = "0" + Strings.Mid(text3, 10, 3);
						}
					}
					else
					{
						text3 = "0000";
					}
					text2 = Strings.Mid(Strings.Replace(text2, "-", ""), 1, 9);
				}
				num35 = Conversions.ToDecimal(Operators.AddObject(num35, dataRow["PVNTBasic"]));
				num36 = Conversions.ToDecimal(Operators.AddObject(num36, dataRow["PVNTHoliday"]));
				num37 = Conversions.ToDecimal(Operators.AddObject(num37, dataRow["PVNTOvertime"]));
				num38 = Conversions.ToDecimal(Operators.AddObject(num38, dataRow["PVNTND"]));
				num39 = Conversions.ToDecimal(Operators.AddObject(num39, dataRow["PVNTHazard"]));
				num40 = Conversions.ToDecimal(Operators.AddObject(num40, dataRow["PVNT13THMonth"]));
				num41 = Conversions.ToDecimal(Operators.AddObject(num41, dataRow["PVNTDeMinimis"]));
				num42 = Conversions.ToDecimal(Operators.AddObject(num42, dataRow["PVNTContribution"]));
				num43 = Conversions.ToDecimal(Operators.AddObject(num43, dataRow["PVNTOtherForm"]));
				num44 = Conversions.ToDecimal(Operators.AddObject(num44, dataRow["PVT13THMonth"]));
				num46 = Conversions.ToDecimal(Operators.AddObject(num46, dataRow["PVTOtherForm"]));
				num47 = Conversions.ToDecimal(Operators.AddObject(num47, dataRow["PTax_Withheld"]));
				num10 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(dataRow["PVNTBasic"], dataRow["PVNTHoliday"]), dataRow["PVNTOvertime"]), dataRow["PVNTND"]), dataRow["PVNTHazard"]), dataRow["PVNT13THMonth"]), dataRow["PVNTDeMinimis"]), dataRow["PVNTContribution"]), dataRow["PVNTOtherForm"]));
				num11 = Conversions.ToDecimal(Operators.AddObject(dataRow["PVT13THMonth"], dataRow["PVTOtherForm"]));
				num48 = decimal.Add(num48, num10);
				num49 = decimal.Add(num49, num11);
				if (Operators.ConditionalCompareObjectGreater(Operators.SubtractObject(dataRow["Tax_Due"], Operators.AddObject(dataRow["Tax_Withheld"], dataRow["PTax_Withheld"])), 0, TextCompare: false))
				{
					num12 = Conversions.ToDecimal(Operators.SubtractObject(dataRow["Tax_Due"], Operators.AddObject(dataRow["Tax_Withheld"], dataRow["PTax_Withheld"])));
					num13 = 0m;
					num30 = decimal.Add(num30, num12);
				}
				else
				{
					num12 = 0m;
					num13 = Conversions.ToDecimal(Operators.SubtractObject(Operators.AddObject(dataRow["Tax_Withheld"], dataRow["PTax_Withheld"]), dataRow["Tax_Due"]));
					num31 = decimal.Add(num31, num13);
				}
				num8 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(dataRow["NTHoliday"], dataRow["NTOvertime"]), dataRow["NTND"]), dataRow["NTHazard"]), dataRow["NT13THMonth"]), dataRow["NTDeMinimis"]), dataRow["NTContribution"]), dataRow["NTOtherForm"]));
				num9 = Conversions.ToDecimal(Operators.AddObject(dataRow["T13THMonth"], dataRow["TOtherForm"]));
				num14 = decimal.Add(num14, num7);
				num15 = decimal.Add(num15, num8);
				num29 = decimal.Add(num29, num9);
				num16 = Conversions.ToDecimal(Operators.AddObject(num16, dataRow["NTHoliday"]));
				num17 = Conversions.ToDecimal(Operators.AddObject(num17, dataRow["NTOvertime"]));
				num18 = Conversions.ToDecimal(Operators.AddObject(num18, dataRow["NTND"]));
				num19 = Conversions.ToDecimal(Operators.AddObject(num19, dataRow["NTHazard"]));
				num20 = Conversions.ToDecimal(Operators.AddObject(num20, dataRow["NT13THMonth"]));
				num21 = Conversions.ToDecimal(Operators.AddObject(num21, dataRow["NTDeMinimis"]));
				num22 = Conversions.ToDecimal(Operators.AddObject(num22, dataRow["NTContribution"]));
				num23 = Conversions.ToDecimal(Operators.AddObject(num23, dataRow["NTOtherForm"]));
				num25 = Conversions.ToDecimal(Operators.AddObject(num25, dataRow["T13THMonth"]));
				num26 = Conversions.ToDecimal(Operators.AddObject(num26, dataRow["TOtherForm"]));
				num27 = Conversions.ToDecimal(Operators.AddObject(num27, dataRow["Tax_Due"]));
				num28 = Conversions.ToDecimal(Operators.AddObject(num28, dataRow["Tax_Withheld"]));
				num47 = Conversions.ToDecimal(Operators.AddObject(num47, dataRow["PTax_Withheld"]));
				streamWriter.WriteLine("D7.5,1604CF," + strGlobeEmployerTIN + "," + strGlobeEmployerTINExtra + ",12/31/" + Conversions.ToString(intGlobeAlphaSelectedYear) + "," + Conversions.ToString(num) + "," + text2 + "," + text3 + ",\"" + Strings.UCase(value) + "\",\"" + Strings.UCase(value2) + "\",\"" + Strings.UCase(value3) + "\"," + text5 + "," + Strings.Format(decimal.Add(num10, num11), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTBasic"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTHoliday"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTOvertime"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTND"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTHazard"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNT13THMonth"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTDeMinimis"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTContribution"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTOtherForm"]), "0.00") + "," + Strings.Format(num10, "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVT13THMonth"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVTOtherForm"]), "0.00") + "," + Strings.Format(num11, "0.00") + "," + Strings.Format(dateTime, "MM/dd/yyyy") + "," + Strings.Format(dateTime2, "MM/dd/yyyy") + "," + Strings.Format(decimal.Add(num8, num9), "0.00") + "," + Strings.Format(num4, "0.00") + "," + Strings.Format(num5, "0.00") + "," + Strings.Format(num6, "0.00") + "," + Strings.Format(num2, "0.##") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTHoliday"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTOvertime"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTND"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTHazard"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NT13THMonth"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTDeMinimis"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTContribution"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTOtherForm"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["T13THMonth"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["TOtherForm"]), "0.00") + "," + Strings.Format(num9, "0.00") + "," + Strings.Format(decimal.Add(num9, num11), "0.00") + ",,0.00,0.00," + Strings.Format(decimal.Add(num9, num11), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["Tax_Due"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PTax_Withheld"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["Tax_Withheld"]), "0.00") + "," + Strings.Format(num12, "0.00") + "," + Strings.Format(num13, "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["Tax_Due"]), "0.00"));
				num++;
				prbProgress.Value += 1;
			}
			streamWriter.WriteLine("C7.5,1604CF," + strGlobeEmployerTIN + "," + strGlobeEmployerTINExtra + ",12/31/" + Conversions.ToString(intGlobeAlphaSelectedYear) + "," + Strings.Format(decimal.Add(num48, num49), "0.00") + "," + Strings.Format(num35, "0.00") + "," + Strings.Format(num36, "0.00") + "," + Strings.Format(num37, "0.00") + "," + Strings.Format(num38, "0.00") + "," + Strings.Format(num39, "0.00") + "," + Strings.Format(num40, "0.00") + "," + Strings.Format(num41, "0.00") + "," + Strings.Format(num42, "0.00") + "," + Strings.Format(num43, "0.00") + "," + Strings.Format(num48, "0.00") + "," + Strings.Format(num44, "0.00") + "," + Strings.Format(num46, "0.00") + "," + Strings.Format(num49, "0.00") + "," + Strings.Format(decimal.Add(num15, num29), "0.00") + "," + Strings.Format(num32, "0.00") + "," + Strings.Format(num33, "0.00") + "," + Strings.Format(num34, "0.00") + "," + Strings.Format(num16, "0.00") + "," + Strings.Format(num17, "0.00") + "," + Strings.Format(num18, "0.00") + "," + Strings.Format(num19, "0.00") + "," + Strings.Format(num20, "0.00") + "," + Strings.Format(num21, "0.00") + "," + Strings.Format(num22, "0.00") + "," + Strings.Format(num23, "0.00") + "," + Strings.Format(num25, "0.00") + "," + Strings.Format(num26, "0.00") + "," + Strings.Format(num29, "0.00") + "," + Strings.Format(decimal.Add(num29, num49), "0.00") + ",0.00,0.00," + Strings.Format(decimal.Add(num29, num49), "0.00") + "," + Strings.Format(num27, "0.00") + "," + Strings.Format(num47, "0.00") + "," + Strings.Format(num28, "0.00") + "," + Strings.Format(num30, "0.00") + "," + Strings.Format(num31, "0.00") + "," + Strings.Format(num27, "0.00"));
			streamWriter.Close();
			pnlProgressBar.Visible = false;
		}
	}

	private void ComputeFile2021()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		int num = 0;
		string text = "";
		string value = "";
		string value2 = "";
		string value3 = "";
		string text2 = "";
		string text3 = "";
		decimal num2 = 0m;
		decimal num3 = 0m;
		string text4 = "";
		string text5 = "";
		string value4 = "";
		string text6 = "";
		string text7 = "";
		decimal num4 = 0m;
		decimal num5 = 0m;
		decimal num6 = 0m;
		decimal d = 0m;
		decimal num7 = 0m;
		decimal num8 = 0m;
		decimal num9 = 0m;
		decimal num10 = 0m;
		decimal num11 = 0m;
		decimal num12 = 0m;
		decimal num13 = 0m;
		decimal num14 = 0m;
		decimal d2 = 0m;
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
		decimal num52 = 0m;
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT first_name, middle_name, last_name, ROD_code, street, City.name AS city, Province.name AS province, zip_code FROM Company_Profile INNER JOIN Province ON Company_Profile.province = Province.code INNER JOIN City ON Company_Profile.city = City.code";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			_ = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1)));
			_ = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2)));
			text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3)));
			if (Operators.CompareString(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))), "", TextCompare: false) == 0)
			{
				_ = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(6)));
			}
			else
			{
				_ = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(6)));
			}
			Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(7)));
		}
		sqlDataReader.Close();
		FileStream stream = new FileStream(txtFilePath.Text, FileMode.Create);
		StreamWriter streamWriter = new StreamWriter(stream, Encoding.ASCII);
		streamWriter.WriteLine("H1604C," + strGlobeEmployerTIN + "," + strGlobeEmployerTINExtra + ",12/31/" + Conversions.ToString(nudOtherYear.Value) + ",N,0," + text);
		num = 1;
		DataRow[] array = myAlphalistDSGrid.Tables["RPAlphalist1"].Select();
		prbProgress.Value = 0;
		prbProgress.Maximum = array.Length;
		DataRow[] array2 = array;
		checked
		{
			DateTime dateTime = default;
			DateTime dateTime2 = default;
			foreach (DataRow dataRow in array2)
			{
				DataRow[] array3 = myAlphalistDSGrid.Tables["EmployeeCalendar"].Select(Conversions.ToString(Operators.ConcatenateObject("code =", dataRow["employee_code"])));
				foreach (DataRow obj in array3)
				{
					dateTime = Conversions.ToDate(obj["from_date"]);
					dateTime2 = Conversions.ToDate(obj["to_date"]);
					text5 = Conversions.ToString(obj["region"]);
					text6 = Conversions.ToString(obj["reason_separation"]);
					text7 = Conversions.ToString(obj["employment_status"]);
				}
				DataRow[] array4 = myAlphalistDSGrid.Tables["Employee"].Select(Conversions.ToString(Operators.ConcatenateObject("code =", dataRow["employee_code"])));
				foreach (DataRow obj2 in array4)
				{
					value = Strings.Trim(Conversions.ToString(obj2["last_name"]));
					value2 = Strings.Trim(Conversions.ToString(obj2["first_name"]));
					value3 = Strings.Trim(Conversions.ToString(obj2["middle_name"]));
					text2 = Strings.Trim(Conversions.ToString(obj2["tin"]));
					text3 = Strings.Replace(text2, "-", "");
					if (text3.Length != 9)
					{
						if (text3.Length != 12)
						{
							text3 = ((text3.Length != 13) ? "" : Strings.Mid(text3, 10, 4));
						}
						else
						{
							text3 = "0" + Strings.Mid(text3, 10, 3);
						}
					}
					else
					{
						text3 = "0000";
					}
					text2 = Strings.Mid(Strings.Replace(text2, "-", ""), 1, 9);
				}
				num38 = Conversions.ToDecimal(Operators.AddObject(num38, dataRow["PVNTBasic"]));
				num43 = Conversions.ToDecimal(Operators.AddObject(num43, dataRow["PVNT13THMonth"]));
				num44 = Conversions.ToDecimal(Operators.AddObject(num44, dataRow["PVNTDeMinimis"]));
				num45 = Conversions.ToDecimal(Operators.AddObject(num45, dataRow["PVNTContribution"]));
				num46 = Conversions.ToDecimal(Operators.AddObject(num46, dataRow["PVNTOtherForm"]));
				num48 = Conversions.ToDecimal(Operators.AddObject(num48, dataRow["PVTBasicSalary"]));
				num47 = Conversions.ToDecimal(Operators.AddObject(num47, dataRow["PVT13THMonth"]));
				num49 = Conversions.ToDecimal(Operators.AddObject(num49, dataRow["PVTOtherForm"]));
				num50 = Conversions.ToDecimal(Operators.AddObject(num50, dataRow["PTax_Withheld"]));
				num11 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(Operators.AddObject(dataRow["PVNT13THMonth"], dataRow["PVNTDeMinimis"]), dataRow["PVNTContribution"]), dataRow["PVNTOtherForm"]));
				num12 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(dataRow["PVTBasicSalary"], dataRow["PVT13THMonth"]), dataRow["PVTOtherForm"]));
				num51 = decimal.Add(num51, num11);
				num52 = decimal.Add(num52, num12);
				if (Operators.ConditionalCompareObjectGreater(Operators.SubtractObject(dataRow["Tax_Due"], Operators.AddObject(dataRow["Tax_Withheld"], dataRow["PTax_Withheld"])), 0, TextCompare: false))
				{
					num13 = Conversions.ToDecimal(Operators.SubtractObject(dataRow["Tax_Due"], Operators.AddObject(dataRow["Tax_Withheld"], dataRow["PTax_Withheld"])));
					num14 = 0m;
					num33 = decimal.Add(num33, num13);
				}
				else
				{
					num13 = 0m;
					num14 = Conversions.ToDecimal(Operators.SubtractObject(Operators.AddObject(dataRow["Tax_Withheld"], dataRow["PTax_Withheld"]), dataRow["Tax_Due"]));
					num34 = decimal.Add(num34, num14);
				}
				num7 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(dataRow["PVNT13THMonth"], dataRow["PVNTDeMinimis"]), dataRow["PVNTContribution"]), dataRow["PVNTOtherForm"]), dataRow["PVTBasicSalary"]), dataRow["PVT13THMonth"]), dataRow["PVTOtherForm"]));
				num8 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(dataRow["NTBasicSalary"], dataRow["NT13THMonth"]), dataRow["NTDeMinimis"]), dataRow["NTContribution"]), dataRow["NTOtherForm"]), dataRow["TBasicSalary"]), dataRow["T13THMonth"]), dataRow["TOtherForm"]));
				d = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(dataRow["PVNT13THMonth"], dataRow["PVNTDeMinimis"]), dataRow["PVNTContribution"]), dataRow["PVNTOtherForm"]), dataRow["PVTBasicSalary"]), dataRow["PVT13THMonth"]), dataRow["PVTOtherForm"]), dataRow["NTBasicSalary"]), dataRow["NT13THMonth"]), dataRow["NTDeMinimis"]), dataRow["NTContribution"]), dataRow["NTOtherForm"]), dataRow["TBasicSalary"]), dataRow["T13THMonth"]), dataRow["TOtherForm"]));
				num9 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(dataRow["NTBasicSalary"], dataRow["NT13THMonth"]), dataRow["NTDeMinimis"]), dataRow["NTContribution"]), dataRow["NTOtherForm"]));
				num10 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(dataRow["TBasicSalary"], dataRow["T13THMonth"]), dataRow["TOtherForm"]));
				num15 = decimal.Add(num15, num7);
				num16 = decimal.Add(num16, num8);
				d2 = decimal.Add(d2, d);
				num17 = decimal.Add(num17, num9);
				num32 = decimal.Add(num32, num10);
				num22 = Conversions.ToDecimal(Operators.AddObject(num22, dataRow["NTBasicSalary"]));
				num23 = Conversions.ToDecimal(Operators.AddObject(num23, dataRow["NT13THMonth"]));
				num24 = Conversions.ToDecimal(Operators.AddObject(num24, dataRow["NTDeMinimis"]));
				num25 = Conversions.ToDecimal(Operators.AddObject(num25, dataRow["NTContribution"]));
				num26 = Conversions.ToDecimal(Operators.AddObject(num26, dataRow["NTOtherForm"]));
				num27 = Conversions.ToDecimal(Operators.AddObject(num27, dataRow["TBasicSalary"]));
				num28 = Conversions.ToDecimal(Operators.AddObject(num28, dataRow["T13THMonth"]));
				num29 = Conversions.ToDecimal(Operators.AddObject(num29, dataRow["TOtherForm"]));
				num30 = Conversions.ToDecimal(Operators.AddObject(num30, dataRow["Tax_Due"]));
				num31 = Conversions.ToDecimal(Operators.AddObject(num31, dataRow["Tax_Withheld"]));
				num50 = Conversions.ToDecimal(Operators.AddObject(num50, dataRow["PTax_Withheld"]));
				streamWriter.WriteLine("D1,1604C," + strGlobeEmployerTIN + "," + strGlobeEmployerTINExtra + ",12/31/" + Conversions.ToString(intGlobeAlphaSelectedYear) + "," + Conversions.ToString(num) + "," + text2 + "," + text3 + ",\"" + Strings.UCase(value) + "\",\"" + Strings.UCase(value2) + "\",\"" + Strings.UCase(value3) + "\"," + text5 + "," + Strings.Format(num7, "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTBasic"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNT13THMonth"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTDeMinimis"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTContribution"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTOtherForm"]), "0.00") + "," + Strings.Format(num11, "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVTBasicSalary"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVT13THMonth"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVTOtherForm"]), "0.00") + "," + Strings.Format(num12, "0.00") + "," + Strings.Format(dateTime, "MM/dd/yyyy") + "," + Strings.Format(dateTime2, "MM/dd/yyyy") + "," + Strings.Format(num8, "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTBasicSalary"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NT13THMonth"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTDeMinimis"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTContribution"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTOtherForm"]), "0.00") + "," + Strings.Format(num9, "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["TBasicSalary"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["T13THMonth"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["TOtherForm"]), "0.00") + "," + Strings.Format(num10, "0.00") + "," + Strings.Format(decimal.Add(num10, num12), "0.00") + "," + Strings.Format(decimal.Add(num10, num12), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["Tax_Due"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PTax_Withheld"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["Tax_Withheld"]), "0.00") + "," + Strings.Format(num13, "0.00") + "," + Strings.Format(num14, "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["Tax_Due"]), "0.00") + "," + Strings.UCase(value4) + "," + text7 + "," + text6);
				num++;
				prbProgress.Value += 1;
			}
			streamWriter.WriteLine("C1,1604C," + strGlobeEmployerTIN + "," + strGlobeEmployerTINExtra + ",12/31/" + Conversions.ToString(intGlobeAlphaSelectedYear) + "," + Strings.Format(num15, "0.00") + "," + Strings.Format(num38, "0.00") + "," + Strings.Format(num43, "0.00") + "," + Strings.Format(num44, "0.00") + "," + Strings.Format(num45, "0.00") + "," + Strings.Format(num46, "0.00") + "," + Strings.Format(num51, "0.00") + "," + Strings.Format(num48, "0.00") + "," + Strings.Format(num47, "0.00") + "," + Strings.Format(num49, "0.00") + "," + Strings.Format(num52, "0.00") + "," + Strings.Format(num16, "0.00") + "," + Strings.Format(num22, "0.00") + "," + Strings.Format(num23, "0.00") + "," + Strings.Format(num24, "0.00") + "," + Strings.Format(num25, "0.00") + "," + Strings.Format(num26, "0.00") + "," + Strings.Format(num17, "0.00") + "," + Strings.Format(num27, "0.00") + "," + Strings.Format(num28, "0.00") + "," + Strings.Format(num29, "0.00") + "," + Strings.Format(num32, "0.00") + "," + Strings.Format(decimal.Add(num32, num52), "0.00") + "," + Strings.Format(decimal.Add(num32, num52), "0.00") + "," + Strings.Format(num30, "0.00") + "," + Strings.Format(num50, "0.00") + "," + Strings.Format(num31, "0.00") + "," + Strings.Format(num33, "0.00") + "," + Strings.Format(num34, "0.00") + "," + Strings.Format(num30, "0.00"));
			d2 = 0m;
			num15 = 0m;
			num16 = 0m;
			num17 = 0m;
			num32 = 0m;
			num51 = 0m;
			num52 = 0m;
			num35 = 0m;
			num36 = 0m;
			num37 = 0m;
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
			num38 = 0m;
			num39 = 0m;
			num40 = 0m;
			num41 = 0m;
			num42 = 0m;
			num43 = 0m;
			num44 = 0m;
			num45 = 0m;
			num46 = 0m;
			num47 = 0m;
			num48 = 0m;
			num49 = 0m;
			num50 = 0m;
			num51 = 0m;
			num52 = 0m;
			num33 = 0m;
			num34 = 0m;
			num = 1;
			array = myAlphalistDSGrid.Tables["RPAlphalist2"].Select();
			prbProgress.Value = 0;
			prbProgress.Maximum = array.Length;
			DataRow[] array5 = array;
			foreach (DataRow dataRow in array5)
			{
				DataRow[] array6 = myAlphalistDSGrid.Tables["EmployeeCalendar"].Select(Conversions.ToString(Operators.ConcatenateObject("code =", dataRow["employee_code"])));
				foreach (DataRow obj3 in array6)
				{
					dateTime = Conversions.ToDate(obj3["from_date"]);
					dateTime2 = Conversions.ToDate(obj3["to_date"]);
					num2 = Conversions.ToDecimal(obj3["eemr"]);
					num3 = Conversions.ToDecimal(obj3["salary"]);
					text4 = Strings.Trim(Conversions.ToString(obj3["salary_type"]));
					text5 = Strings.Trim(Conversions.ToString(obj3["region"]));
					if (Operators.CompareString(text4, "M", TextCompare: false) == 0)
					{
						num4 = Conversions.ToDecimal(Strings.Format(decimal.Divide(decimal.Multiply(num3, 12m), num2), "0.00"));
						num5 = num3;
						num6 = decimal.Multiply(num3, 12m);
					}
					else
					{
						num4 = num3;
						num5 = Conversions.ToDecimal(Strings.Format(decimal.Divide(decimal.Multiply(num3, num2), 12m), "0.00"));
						num6 = decimal.Multiply(num3, num2);
					}
					num35 = decimal.Add(num35, num4);
					num36 = decimal.Add(num36, num5);
					num37 = decimal.Add(num37, num6);
				}
				DataRow[] array7 = myAlphalistDSGrid.Tables["Employee"].Select(Conversions.ToString(Operators.ConcatenateObject("code =", dataRow["employee_code"])));
				foreach (DataRow obj4 in array7)
				{
					value = Strings.Trim(Conversions.ToString(obj4["last_name"]));
					value2 = Strings.Trim(Conversions.ToString(obj4["first_name"]));
					value3 = Strings.Trim(Conversions.ToString(obj4["middle_name"]));
					text2 = Strings.Trim(Conversions.ToString(obj4["tin"]));
					text3 = Strings.Replace(text2, "-", "");
					if (text3.Length != 9)
					{
						if (text3.Length != 12)
						{
							text3 = ((text3.Length != 13) ? "" : Strings.Mid(text3, 10, 4));
						}
						else
						{
							text3 = "0" + Strings.Mid(text3, 10, 3);
						}
					}
					else
					{
						text3 = "0000";
					}
					text2 = Strings.Mid(Strings.Replace(text2, "-", ""), 1, 9);
				}
				num38 = Conversions.ToDecimal(Operators.AddObject(num38, dataRow["PVNTBasic"]));
				num39 = Conversions.ToDecimal(Operators.AddObject(num39, dataRow["PVNTHoliday"]));
				num40 = Conversions.ToDecimal(Operators.AddObject(num40, dataRow["PVNTOvertime"]));
				num41 = Conversions.ToDecimal(Operators.AddObject(num41, dataRow["PVNTND"]));
				num42 = Conversions.ToDecimal(Operators.AddObject(num42, dataRow["PVNTHazard"]));
				num43 = Conversions.ToDecimal(Operators.AddObject(num43, dataRow["PVNT13THMonth"]));
				num44 = Conversions.ToDecimal(Operators.AddObject(num44, dataRow["PVNTDeMinimis"]));
				num45 = Conversions.ToDecimal(Operators.AddObject(num45, dataRow["PVNTContribution"]));
				num46 = Conversions.ToDecimal(Operators.AddObject(num46, dataRow["PVNTOtherForm"]));
				num47 = Conversions.ToDecimal(Operators.AddObject(num47, dataRow["PVT13THMonth"]));
				num49 = Conversions.ToDecimal(Operators.AddObject(num49, dataRow["PVTOtherForm"]));
				num50 = Conversions.ToDecimal(Operators.AddObject(num50, dataRow["PTax_Withheld"]));
				num11 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(dataRow["PVNTBasic"], dataRow["PVNTHoliday"]), dataRow["PVNTOvertime"]), dataRow["PVNTND"]), dataRow["PVNTHazard"]), dataRow["PVNT13THMonth"]), dataRow["PVNTDeMinimis"]), dataRow["PVNTContribution"]), dataRow["PVNTOtherForm"]));
				num12 = Conversions.ToDecimal(Operators.AddObject(dataRow["PVT13THMonth"], dataRow["PVTOtherForm"]));
				num51 = decimal.Add(num51, num11);
				num52 = decimal.Add(num52, num12);
				if (Operators.ConditionalCompareObjectGreater(Operators.SubtractObject(dataRow["Tax_Due"], Operators.AddObject(dataRow["Tax_Withheld"], dataRow["PTax_Withheld"])), 0, TextCompare: false))
				{
					num13 = Conversions.ToDecimal(Operators.SubtractObject(dataRow["Tax_Due"], Operators.AddObject(dataRow["Tax_Withheld"], dataRow["PTax_Withheld"])));
					num14 = 0m;
					num33 = decimal.Add(num33, num13);
				}
				else
				{
					num13 = 0m;
					num14 = Conversions.ToDecimal(Operators.SubtractObject(Operators.AddObject(dataRow["Tax_Withheld"], dataRow["PTax_Withheld"]), dataRow["Tax_Due"]));
					num34 = decimal.Add(num34, num14);
				}
				num9 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(dataRow["NTHoliday"], dataRow["NTOvertime"]), dataRow["NTND"]), dataRow["NTHazard"]), dataRow["NTBasicSalary"]), dataRow["NT13THMonth"]), dataRow["NTDeMinimis"]), dataRow["NTContribution"]), dataRow["NTOtherForm"]));
				num10 = Conversions.ToDecimal(Operators.AddObject(dataRow["T13THMonth"], dataRow["TOtherForm"]));
				d2 = decimal.Add(d2, d);
				num17 = decimal.Add(num17, num9);
				num32 = decimal.Add(num32, num10);
				num18 = Conversions.ToDecimal(Operators.AddObject(num18, dataRow["NTHoliday"]));
				num19 = Conversions.ToDecimal(Operators.AddObject(num19, dataRow["NTOvertime"]));
				num20 = Conversions.ToDecimal(Operators.AddObject(num20, dataRow["NTND"]));
				num21 = Conversions.ToDecimal(Operators.AddObject(num21, dataRow["NTHazard"]));
				num22 = Conversions.ToDecimal(Operators.AddObject(num22, dataRow["NTBasicSalary"]));
				num23 = Conversions.ToDecimal(Operators.AddObject(num23, dataRow["NT13THMonth"]));
				num24 = Conversions.ToDecimal(Operators.AddObject(num24, dataRow["NTDeMinimis"]));
				num25 = Conversions.ToDecimal(Operators.AddObject(num25, dataRow["NTContribution"]));
				num26 = Conversions.ToDecimal(Operators.AddObject(num26, dataRow["NTOtherForm"]));
				num28 = Conversions.ToDecimal(Operators.AddObject(num28, dataRow["T13THMonth"]));
				num29 = Conversions.ToDecimal(Operators.AddObject(num29, dataRow["TOtherForm"]));
				num30 = Conversions.ToDecimal(Operators.AddObject(num30, dataRow["Tax_Due"]));
				num31 = Conversions.ToDecimal(Operators.AddObject(num31, dataRow["Tax_Withheld"]));
				num50 = Conversions.ToDecimal(Operators.AddObject(num50, dataRow["PTax_Withheld"]));
				streamWriter.WriteLine("D2,1604C," + strGlobeEmployerTIN + "," + strGlobeEmployerTINExtra + ",12/31/" + Conversions.ToString(intGlobeAlphaSelectedYear) + "," + Conversions.ToString(num) + "," + text2 + "," + text3 + ",\"" + Strings.UCase(value) + "\",\"" + Strings.UCase(value2) + "\",\"" + Strings.UCase(value3) + "\"," + text5 + "," + Strings.Format(decimal.Add(num11, num12), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTBasic"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTHoliday"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTOvertime"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTND"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTHazard"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNT13THMonth"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTDeMinimis"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTContribution"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTOtherForm"]), "0.00") + "," + Strings.Format(num11, "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVT13THMonth"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVTOtherForm"]), "0.00") + "," + Strings.Format(num12, "0.00") + "," + Strings.Format(dateTime, "MM/dd/yyyy") + "," + Strings.Format(dateTime2, "MM/dd/yyyy") + "," + Strings.Format(decimal.Add(num9, num10), "0.00") + "," + Strings.Format(num4, "0.00") + "," + Strings.Format(num5, "0.00") + "," + Strings.Format(num6, "0.00") + "," + Strings.Format(num2, "0.##") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTHoliday"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTOvertime"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTND"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTHazard"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NT13THMonth"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTDeMinimis"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTContribution"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTOtherForm"]), "0.00") + "," + Strings.Format(num9, "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["T13THMonth"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["TOtherForm"]), "0.00") + "," + Strings.Format(num10, "0.00") + "," + Strings.Format(decimal.Add(num10, num12), "0.00") + "," + Strings.Format(decimal.Add(num10, num12), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["Tax_Due"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PTax_Withheld"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["Tax_Withheld"]), "0.00") + "," + Strings.Format(num13, "0.00") + "," + Strings.Format(num14, "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["Tax_Due"]), "0.00") + "," + Strings.UCase(value4) + "," + text7 + "," + text6);
				num++;
				prbProgress.Value += 1;
			}
			streamWriter.WriteLine("C2,1604C," + strGlobeEmployerTIN + "," + strGlobeEmployerTINExtra + ",12/31/" + Conversions.ToString(intGlobeAlphaSelectedYear) + "," + Strings.Format(decimal.Add(num51, num52), "0.00") + "," + Strings.Format(num38, "0.00") + "," + Strings.Format(num39, "0.00") + "," + Strings.Format(num40, "0.00") + "," + Strings.Format(num41, "0.00") + "," + Strings.Format(num42, "0.00") + "," + Strings.Format(num43, "0.00") + "," + Strings.Format(num44, "0.00") + "," + Strings.Format(num45, "0.00") + "," + Strings.Format(num46, "0.00") + "," + Strings.Format(num51, "0.00") + "," + Strings.Format(num47, "0.00") + "," + Strings.Format(num49, "0.00") + "," + Strings.Format(num52, "0.00") + "," + Strings.Format(decimal.Add(num17, num32), "0.00") + "," + Strings.Format(num35, "0.00") + "," + Strings.Format(num36, "0.00") + "," + Strings.Format(num37, "0.00") + "," + Strings.Format(num18, "0.00") + "," + Strings.Format(num19, "0.00") + "," + Strings.Format(num20, "0.00") + "," + Strings.Format(num21, "0.00") + "," + Strings.Format(num23, "0.00") + "," + Strings.Format(num24, "0.00") + "," + Strings.Format(num25, "0.00") + "," + Strings.Format(num26, "0.00") + "," + Strings.Format(num17, "0.00") + "," + Strings.Format(num28, "0.00") + "," + Strings.Format(num29, "0.00") + "," + Strings.Format(num32, "0.00") + "," + Strings.Format(decimal.Add(num32, num52), "0.00") + "," + Strings.Format(decimal.Add(num32, num52), "0.00") + "," + Strings.Format(num30, "0.00") + "," + Strings.Format(num50, "0.00") + "," + Strings.Format(num31, "0.00") + "," + Strings.Format(num33, "0.00") + "," + Strings.Format(num34, "0.00") + "," + Strings.Format(num30, "0.00"));
			streamWriter.Close();
			pnlProgressBar.Visible = false;
		}
	}

	private void ComputeFile202172()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		int num = 0;
		string value = "";
		string value2 = "";
		string value3 = "";
		string text = "";
		string text2 = "";
		decimal num2 = 0m;
		decimal num3 = 0m;
		string text3 = "";
		string text4 = "";
		string value4 = "FILIPINO";
		string text5 = "";
		string text6 = "";
		decimal num4 = 0m;
		decimal num5 = 0m;
		decimal num6 = 0m;
		decimal d = 0m;
		decimal num7 = 0m;
		decimal num8 = 0m;
		decimal num9 = 0m;
		decimal num10 = 0m;
		decimal num11 = 0m;
		decimal num12 = 0m;
		decimal num13 = 0m;
		decimal num14 = 0m;
		decimal d2 = 0m;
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
		decimal num52 = 0m;
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT first_name, middle_name, last_name, ROD_code, street, City.name AS city, Province.name AS province, zip_code FROM Company_Profile INNER JOIN Province ON Company_Profile.province = Province.code INNER JOIN City ON Company_Profile.city = City.code";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			_ = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1)));
			_ = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2)));
			Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3)));
			if (Operators.CompareString(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))), "", TextCompare: false) == 0)
			{
				_ = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(6)));
			}
			else
			{
				_ = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(6)));
			}
			Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(7)));
		}
		sqlDataReader.Close();
		FileStream stream = new FileStream(txtFilePath.Text, FileMode.Create);
		StreamWriter streamWriter = new StreamWriter(stream, Encoding.ASCII);
		streamWriter.WriteLine("H1604C," + strGlobeEmployerTIN + "," + strGlobeEmployerTINExtra + ",12/31/" + Conversions.ToString(nudOtherYear.Value));
		num = 1;
		DataRow[] array = myAlphalistDSGrid.Tables["RPAlphalist1"].Select();
		prbProgress.Value = 0;
		prbProgress.Maximum = array.Length;
		DataRow[] array2 = array;
		checked
		{
			DateTime dateTime = default;
			DateTime dateTime2 = default;
			foreach (DataRow dataRow in array2)
			{
				DataRow[] array3 = myAlphalistDSGrid.Tables["EmployeeCalendar"].Select(Conversions.ToString(Operators.ConcatenateObject("code =", dataRow["employee_code"])));
				foreach (DataRow obj in array3)
				{
					dateTime = Conversions.ToDate(obj["from_date"]);
					dateTime2 = Conversions.ToDate(obj["to_date"]);
					text4 = Conversions.ToString(obj["region"]);
					text5 = Conversions.ToString(obj["reason_separation"]);
					if (Operators.CompareString(text5, "", TextCompare: false) == 0)
					{
						text5 = "NA";
					}
					text6 = Conversions.ToString(obj["employment_status"]);
					Conversions.ToString(obj["salary_source"]);
				}
				DataRow[] array4 = myAlphalistDSGrid.Tables["Employee"].Select(Conversions.ToString(Operators.ConcatenateObject("code =", dataRow["employee_code"])));
				foreach (DataRow obj2 in array4)
				{
					value = Strings.Trim(Conversions.ToString(obj2["last_name"]));
					value2 = Strings.Trim(Conversions.ToString(obj2["first_name"]));
					value3 = Strings.Trim(Conversions.ToString(obj2["middle_name"]));
					text = Strings.Trim(Conversions.ToString(obj2["tin"]));
					text2 = Strings.Replace(text, "-", "");
					if (text2.Length != 9)
					{
						if (text2.Length != 12)
						{
							text2 = ((text2.Length != 13) ? "" : Strings.Mid(text2, 10, 4));
						}
						else
						{
							text2 = "0" + Strings.Mid(text2, 10, 3);
						}
					}
					else
					{
						text2 = "0000";
					}
					text = Strings.Mid(Strings.Replace(text, "-", ""), 1, 9);
				}
				object left = dataRow["employee_code"];
				Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left, 8, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, 9, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, 17, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, 18, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, 19, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, 46, TextCompare: false)));
				num38 = Conversions.ToDecimal(Operators.AddObject(num38, dataRow["PVNTBasic"]));
				num43 = Conversions.ToDecimal(Operators.AddObject(num43, dataRow["PVNT13THMonth"]));
				num44 = Conversions.ToDecimal(Operators.AddObject(num44, dataRow["PVNTDeMinimis"]));
				num45 = Conversions.ToDecimal(Operators.AddObject(num45, dataRow["PVNTContribution"]));
				num46 = Conversions.ToDecimal(Operators.AddObject(num46, dataRow["PVNTOtherForm"]));
				num48 = Conversions.ToDecimal(Operators.AddObject(num48, dataRow["PVTBasicSalary"]));
				num47 = Conversions.ToDecimal(Operators.AddObject(num47, dataRow["PVT13THMonth"]));
				num49 = Conversions.ToDecimal(Operators.AddObject(num49, dataRow["PVTOtherForm"]));
				num50 = Conversions.ToDecimal(Operators.AddObject(num50, dataRow["PTax_Withheld"]));
				num11 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(Operators.AddObject(dataRow["PVNT13THMonth"], dataRow["PVNTDeMinimis"]), dataRow["PVNTContribution"]), dataRow["PVNTOtherForm"]));
				num12 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(dataRow["PVTBasicSalary"], dataRow["PVT13THMonth"]), dataRow["PVTOtherForm"]));
				num51 = decimal.Add(num51, num11);
				num52 = decimal.Add(num52, num12);
				if (Operators.ConditionalCompareObjectGreater(Operators.SubtractObject(dataRow["Tax_Due"], Operators.AddObject(dataRow["Tax_Withheld"], dataRow["PTax_Withheld"])), 0, TextCompare: false))
				{
					num13 = Conversions.ToDecimal(Operators.SubtractObject(dataRow["Tax_Due"], Operators.AddObject(dataRow["Tax_Withheld"], dataRow["PTax_Withheld"])));
					num14 = 0m;
					num33 = decimal.Add(num33, num13);
				}
				else
				{
					num13 = 0m;
					num14 = Conversions.ToDecimal(Operators.SubtractObject(Operators.AddObject(dataRow["Tax_Withheld"], dataRow["PTax_Withheld"]), dataRow["Tax_Due"]));
					num34 = decimal.Add(num34, num14);
				}
				num7 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(dataRow["PVNT13THMonth"], dataRow["PVNTDeMinimis"]), dataRow["PVNTContribution"]), dataRow["PVNTOtherForm"]), dataRow["PVTBasicSalary"]), dataRow["PVT13THMonth"]), dataRow["PVTOtherForm"]));
				num8 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(dataRow["NTBasicSalary"], dataRow["NT13THMonth"]), dataRow["NTDeMinimis"]), dataRow["NTContribution"]), dataRow["NTOtherForm"]), dataRow["TBasicSalary"]), dataRow["T13THMonth"]), dataRow["TOtherForm"]));
				d = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(dataRow["PVNT13THMonth"], dataRow["PVNTDeMinimis"]), dataRow["PVNTContribution"]), dataRow["PVNTOtherForm"]), dataRow["PVTBasicSalary"]), dataRow["PVT13THMonth"]), dataRow["PVTOtherForm"]), dataRow["NTBasicSalary"]), dataRow["NT13THMonth"]), dataRow["NTDeMinimis"]), dataRow["NTContribution"]), dataRow["NTOtherForm"]), dataRow["TBasicSalary"]), dataRow["T13THMonth"]), dataRow["TOtherForm"]));
				num9 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(dataRow["NTBasicSalary"], dataRow["NT13THMonth"]), dataRow["NTDeMinimis"]), dataRow["NTContribution"]), dataRow["NTOtherForm"]));
				num10 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(dataRow["TBasicSalary"], dataRow["T13THMonth"]), dataRow["TOtherForm"]));
				num15 = decimal.Add(num15, num7);
				num16 = decimal.Add(num16, num8);
				d2 = decimal.Add(d2, d);
				num17 = decimal.Add(num17, num9);
				num32 = decimal.Add(num32, num10);
				num22 = Conversions.ToDecimal(Operators.AddObject(num22, dataRow["NTBasicSalary"]));
				num23 = Conversions.ToDecimal(Operators.AddObject(num23, dataRow["NT13THMonth"]));
				num24 = Conversions.ToDecimal(Operators.AddObject(num24, dataRow["NTDeMinimis"]));
				num25 = Conversions.ToDecimal(Operators.AddObject(num25, dataRow["NTContribution"]));
				num26 = Conversions.ToDecimal(Operators.AddObject(num26, dataRow["NTOtherForm"]));
				num27 = Conversions.ToDecimal(Operators.AddObject(num27, dataRow["TBasicSalary"]));
				num28 = Conversions.ToDecimal(Operators.AddObject(num28, dataRow["T13THMonth"]));
				num29 = Conversions.ToDecimal(Operators.AddObject(num29, dataRow["TOtherForm"]));
				num30 = Conversions.ToDecimal(Operators.AddObject(num30, dataRow["Tax_Due"]));
				num31 = Conversions.ToDecimal(Operators.AddObject(num31, dataRow["Tax_Withheld"]));
				num50 = Conversions.ToDecimal(Operators.AddObject(num50, dataRow["PTax_Withheld"]));
				streamWriter.WriteLine("D1,1604C," + strGlobeEmployerTIN + "," + strGlobeEmployerTINExtra + ",12/31/" + Conversions.ToString(intGlobeAlphaSelectedYear) + "," + Conversions.ToString(num) + "," + text + "," + text2 + ",\"" + Strings.UCase(value) + "\",\"" + Strings.UCase(value2) + "\",\"" + Strings.UCase(value3) + "\"," + text4 + "," + Strings.Format(num7, "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTBasic"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNT13THMonth"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTDeMinimis"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTContribution"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTOtherForm"]), "0.00") + "," + Strings.Format(num11, "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVTBasicSalary"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVT13THMonth"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVTOtherForm"]), "0.00") + "," + Strings.Format(num12, "0.00") + "," + Strings.Format(dateTime, "MM/dd/yyyy") + "," + Strings.Format(dateTime2, "MM/dd/yyyy") + "," + Strings.Format(num8, "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTBasicSalary"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NT13THMonth"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTDeMinimis"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTContribution"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTOtherForm"]), "0.00") + "," + Strings.Format(num9, "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["TBasicSalary"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["T13THMonth"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["TOtherForm"]), "0.00") + "," + Strings.Format(num10, "0.00") + "," + Strings.Format(decimal.Add(num10, num12), "0.00") + "," + Strings.Format(decimal.Add(num10, num12), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["Tax_Due"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PTax_Withheld"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["Tax_Withheld"]), "0.00") + "," + Strings.Format(num13, "0.00") + "," + Strings.Format(num14, "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["Tax_Due"]), "0.00") + "," + Strings.UCase(value4) + "," + text6 + "," + text5 + ",Y,0.00");
				num++;
				prbProgress.Value += 1;
			}
			streamWriter.WriteLine("C1,1604C," + strGlobeEmployerTIN + "," + strGlobeEmployerTINExtra + ",12/31/" + Conversions.ToString(intGlobeAlphaSelectedYear) + "," + Strings.Format(num15, "0.00") + "," + Strings.Format(num38, "0.00") + "," + Strings.Format(num43, "0.00") + "," + Strings.Format(num44, "0.00") + "," + Strings.Format(num45, "0.00") + "," + Strings.Format(num46, "0.00") + "," + Strings.Format(num51, "0.00") + "," + Strings.Format(num48, "0.00") + "," + Strings.Format(num47, "0.00") + "," + Strings.Format(num49, "0.00") + "," + Strings.Format(num52, "0.00") + "," + Strings.Format(num16, "0.00") + "," + Strings.Format(num22, "0.00") + "," + Strings.Format(num23, "0.00") + "," + Strings.Format(num24, "0.00") + "," + Strings.Format(num25, "0.00") + "," + Strings.Format(num26, "0.00") + "," + Strings.Format(num17, "0.00") + "," + Strings.Format(num27, "0.00") + "," + Strings.Format(num28, "0.00") + "," + Strings.Format(num29, "0.00") + "," + Strings.Format(num32, "0.00") + "," + Strings.Format(decimal.Add(num32, num52), "0.00") + "," + Strings.Format(decimal.Add(num32, num52), "0.00") + "," + Strings.Format(num30, "0.00") + "," + Strings.Format(num50, "0.00") + "," + Strings.Format(num31, "0.00") + "," + Strings.Format(num33, "0.00") + "," + Strings.Format(num34, "0.00") + "," + Strings.Format(num30, "0.00") + ",0.00");
			d2 = 0m;
			num15 = 0m;
			num16 = 0m;
			num17 = 0m;
			num32 = 0m;
			num51 = 0m;
			num52 = 0m;
			num35 = 0m;
			num36 = 0m;
			num37 = 0m;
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
			num38 = 0m;
			num39 = 0m;
			num40 = 0m;
			num41 = 0m;
			num42 = 0m;
			num43 = 0m;
			num44 = 0m;
			num45 = 0m;
			num46 = 0m;
			num47 = 0m;
			num48 = 0m;
			num49 = 0m;
			num50 = 0m;
			num51 = 0m;
			num52 = 0m;
			num33 = 0m;
			num34 = 0m;
			num = 1;
			array = myAlphalistDSGrid.Tables["RPAlphalist2"].Select();
			prbProgress.Value = 0;
			prbProgress.Maximum = array.Length;
			DataRow[] array5 = array;
			foreach (DataRow dataRow in array5)
			{
				DataRow[] array6 = myAlphalistDSGrid.Tables["EmployeeCalendar"].Select(Conversions.ToString(Operators.ConcatenateObject("code =", dataRow["employee_code"])));
				foreach (DataRow obj3 in array6)
				{
					dateTime = Conversions.ToDate(obj3["from_date"]);
					dateTime2 = Conversions.ToDate(obj3["to_date"]);
					num2 = Conversions.ToDecimal(obj3["eemr"]);
					num3 = Conversions.ToDecimal(obj3["salary"]);
					text3 = Strings.Trim(Conversions.ToString(obj3["salary_type"]));
					text4 = Strings.Trim(Conversions.ToString(obj3["region"]));
					if (Operators.CompareString(text3, "M", TextCompare: false) == 0)
					{
						num4 = Conversions.ToDecimal(Strings.Format(decimal.Divide(decimal.Multiply(num3, 12m), num2), "0.00"));
						num5 = num3;
						num6 = decimal.Multiply(num3, 12m);
					}
					else
					{
						num4 = num3;
						num5 = Conversions.ToDecimal(Strings.Format(decimal.Divide(decimal.Multiply(num3, num2), 12m), "0.00"));
						num6 = decimal.Multiply(num3, num2);
					}
					num35 = decimal.Add(num35, num4);
					num36 = decimal.Add(num36, num5);
					num37 = decimal.Add(num37, num6);
				}
				DataRow[] array7 = myAlphalistDSGrid.Tables["Employee"].Select(Conversions.ToString(Operators.ConcatenateObject("code =", dataRow["employee_code"])));
				foreach (DataRow obj4 in array7)
				{
					value = Strings.Trim(Conversions.ToString(obj4["last_name"]));
					value2 = Strings.Trim(Conversions.ToString(obj4["first_name"]));
					value3 = Strings.Trim(Conversions.ToString(obj4["middle_name"]));
					text = Strings.Trim(Conversions.ToString(obj4["tin"]));
					text = Strings.Replace(text, " ", "");
					text2 = Strings.Replace(text, "-", "");
					if (text2.Length != 9)
					{
						if (text2.Length != 12)
						{
							text2 = ((text2.Length != 13) ? "" : Strings.Mid(text2, 10, 4));
						}
						else
						{
							text2 = "0" + Strings.Mid(text2, 10, 3);
						}
					}
					else
					{
						text2 = "0000";
					}
					text = Strings.Mid(Strings.Replace(text, "-", ""), 1, 9);
				}
				num38 = Conversions.ToDecimal(Operators.AddObject(num38, dataRow["PVNTBasic"]));
				num39 = Conversions.ToDecimal(Operators.AddObject(num39, dataRow["PVNTHoliday"]));
				num40 = Conversions.ToDecimal(Operators.AddObject(num40, dataRow["PVNTOvertime"]));
				num41 = Conversions.ToDecimal(Operators.AddObject(num41, dataRow["PVNTND"]));
				num42 = Conversions.ToDecimal(Operators.AddObject(num42, dataRow["PVNTHazard"]));
				num43 = Conversions.ToDecimal(Operators.AddObject(num43, dataRow["PVNT13THMonth"]));
				num44 = Conversions.ToDecimal(Operators.AddObject(num44, dataRow["PVNTDeMinimis"]));
				num45 = Conversions.ToDecimal(Operators.AddObject(num45, dataRow["PVNTContribution"]));
				num46 = Conversions.ToDecimal(Operators.AddObject(num46, dataRow["PVNTOtherForm"]));
				num47 = Conversions.ToDecimal(Operators.AddObject(num47, dataRow["PVT13THMonth"]));
				num49 = Conversions.ToDecimal(Operators.AddObject(num49, dataRow["PVTOtherForm"]));
				num50 = Conversions.ToDecimal(Operators.AddObject(num50, dataRow["PTax_Withheld"]));
				num11 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(dataRow["PVNTBasic"], dataRow["PVNTHoliday"]), dataRow["PVNTOvertime"]), dataRow["PVNTND"]), dataRow["PVNTHazard"]), dataRow["PVNT13THMonth"]), dataRow["PVNTDeMinimis"]), dataRow["PVNTContribution"]), dataRow["PVNTOtherForm"]));
				num12 = Conversions.ToDecimal(Operators.AddObject(dataRow["PVT13THMonth"], dataRow["PVTOtherForm"]));
				num51 = decimal.Add(num51, num11);
				num52 = decimal.Add(num52, num12);
				if (Operators.ConditionalCompareObjectGreater(Operators.SubtractObject(dataRow["Tax_Due"], Operators.AddObject(dataRow["Tax_Withheld"], dataRow["PTax_Withheld"])), 0, TextCompare: false))
				{
					num13 = Conversions.ToDecimal(Operators.SubtractObject(dataRow["Tax_Due"], Operators.AddObject(dataRow["Tax_Withheld"], dataRow["PTax_Withheld"])));
					num14 = 0m;
					num33 = decimal.Add(num33, num13);
				}
				else
				{
					num13 = 0m;
					num14 = Conversions.ToDecimal(Operators.SubtractObject(Operators.AddObject(dataRow["Tax_Withheld"], dataRow["PTax_Withheld"]), dataRow["Tax_Due"]));
					num34 = decimal.Add(num34, num14);
				}
				num9 = Conversions.ToDecimal(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(dataRow["NTHoliday"], dataRow["NTOvertime"]), dataRow["NTND"]), dataRow["NTHazard"]), dataRow["NTBasicSalary"]), dataRow["NT13THMonth"]), dataRow["NTDeMinimis"]), dataRow["NTContribution"]), dataRow["NTOtherForm"]));
				num10 = Conversions.ToDecimal(Operators.AddObject(dataRow["T13THMonth"], dataRow["TOtherForm"]));
				d2 = decimal.Add(d2, d);
				num17 = decimal.Add(num17, num9);
				num32 = decimal.Add(num32, num10);
				num18 = Conversions.ToDecimal(Operators.AddObject(num18, dataRow["NTHoliday"]));
				num19 = Conversions.ToDecimal(Operators.AddObject(num19, dataRow["NTOvertime"]));
				num20 = Conversions.ToDecimal(Operators.AddObject(num20, dataRow["NTND"]));
				num21 = Conversions.ToDecimal(Operators.AddObject(num21, dataRow["NTHazard"]));
				num22 = Conversions.ToDecimal(Operators.AddObject(num22, dataRow["NTBasicSalary"]));
				num23 = Conversions.ToDecimal(Operators.AddObject(num23, dataRow["NT13THMonth"]));
				num24 = Conversions.ToDecimal(Operators.AddObject(num24, dataRow["NTDeMinimis"]));
				num25 = Conversions.ToDecimal(Operators.AddObject(num25, dataRow["NTContribution"]));
				num26 = Conversions.ToDecimal(Operators.AddObject(num26, dataRow["NTOtherForm"]));
				num28 = Conversions.ToDecimal(Operators.AddObject(num28, dataRow["T13THMonth"]));
				num29 = Conversions.ToDecimal(Operators.AddObject(num29, dataRow["TOtherForm"]));
				num30 = Conversions.ToDecimal(Operators.AddObject(num30, dataRow["Tax_Due"]));
				num31 = Conversions.ToDecimal(Operators.AddObject(num31, dataRow["Tax_Withheld"]));
				num50 = Conversions.ToDecimal(Operators.AddObject(num50, dataRow["PTax_Withheld"]));
				streamWriter.WriteLine("D2,1604C," + strGlobeEmployerTIN + "," + strGlobeEmployerTINExtra + ",12/31/" + Conversions.ToString(intGlobeAlphaSelectedYear) + "," + Conversions.ToString(num) + "," + text + "," + text2 + ",\"" + Strings.UCase(value) + "\",\"" + Strings.UCase(value2) + "\",\"" + Strings.UCase(value3) + "\"," + text4 + "," + Strings.Format(decimal.Add(num11, num12), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTBasic"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTHoliday"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTOvertime"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTND"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTHazard"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNT13THMonth"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTDeMinimis"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTContribution"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVNTOtherForm"]), "0.00") + "," + Strings.Format(num11, "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVT13THMonth"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PVTOtherForm"]), "0.00") + "," + Strings.Format(num12, "0.00") + "," + Strings.Format(dateTime, "MM/dd/yyyy") + "," + Strings.Format(dateTime2, "MM/dd/yyyy") + "," + Strings.Format(decimal.Add(num9, num10), "0.00") + "," + Strings.Format(num4, "0.00") + "," + Strings.Format(num5, "0.00") + "," + Strings.Format(num6, "0.00") + "," + Strings.Format(num2, "0.##") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTHoliday"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTOvertime"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTND"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTHazard"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NT13THMonth"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTDeMinimis"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTContribution"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTOtherForm"]), "0.00") + "," + Strings.Format(num9, "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["T13THMonth"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["TOtherForm"]), "0.00") + "," + Strings.Format(num10, "0.00") + "," + Strings.Format(decimal.Add(num10, num12), "0.00") + "," + Strings.Format(decimal.Add(num10, num12), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["Tax_Due"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PTax_Withheld"]), "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["Tax_Withheld"]), "0.00") + "," + Strings.Format(num13, "0.00") + "," + Strings.Format(num14, "0.00") + "," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["Tax_Due"]), "0.00") + "," + Strings.UCase(value4) + "," + text6 + "," + text5 + ",Y,0.00," + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["NTBasicSalary"]), "0.00"));
				num++;
				prbProgress.Value += 1;
			}
			streamWriter.WriteLine("C2,1604C," + strGlobeEmployerTIN + "," + strGlobeEmployerTINExtra + ",12/31/" + Conversions.ToString(intGlobeAlphaSelectedYear) + "," + Strings.Format(decimal.Add(num51, num52), "0.00") + "," + Strings.Format(num38, "0.00") + "," + Strings.Format(num39, "0.00") + "," + Strings.Format(num40, "0.00") + "," + Strings.Format(num41, "0.00") + "," + Strings.Format(num42, "0.00") + "," + Strings.Format(num43, "0.00") + "," + Strings.Format(num44, "0.00") + "," + Strings.Format(num45, "0.00") + "," + Strings.Format(num46, "0.00") + "," + Strings.Format(num51, "0.00") + "," + Strings.Format(num47, "0.00") + "," + Strings.Format(num49, "0.00") + "," + Strings.Format(num52, "0.00") + "," + Strings.Format(decimal.Add(num17, num32), "0.00") + "," + Strings.Format(num35, "0.00") + "," + Strings.Format(num36, "0.00") + "," + Strings.Format(num37, "0.00") + "," + Strings.Format(num18, "0.00") + "," + Strings.Format(num19, "0.00") + "," + Strings.Format(num20, "0.00") + "," + Strings.Format(num21, "0.00") + "," + Strings.Format(num23, "0.00") + "," + Strings.Format(num24, "0.00") + "," + Strings.Format(num25, "0.00") + "," + Strings.Format(num26, "0.00") + "," + Strings.Format(num17, "0.00") + "," + Strings.Format(num28, "0.00") + "," + Strings.Format(num29, "0.00") + "," + Strings.Format(num32, "0.00") + "," + Strings.Format(decimal.Add(num32, num52), "0.00") + "," + Strings.Format(decimal.Add(num32, num52), "0.00") + "," + Strings.Format(num30, "0.00") + "," + Strings.Format(num50, "0.00") + "," + Strings.Format(num31, "0.00") + "," + Strings.Format(num33, "0.00") + "," + Strings.Format(num34, "0.00") + "," + Strings.Format(num30, "0.00") + ",0.00," + Strings.Format(num22, "0.00"));
			streamWriter.Close();
			pnlProgressBar.Visible = false;
		}
	}

	private void Compute2316(int intHereEmployeeCode, string strType, DateTime datHereBegin, DateTime datHereEnd)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		_ = new object[1];
		decimal num = 0m;
		decimal num2 = 0m;
		decimal num3 = 0m;
		decimal num4 = 0m;
		decimal num5 = 0m;
		decimal num6 = 0m;
		decimal d = 0m;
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
		decimal d2 = 0m;
		string text = "";
		string expression = "";
		string text2 = "";
		string text3 = "";
		decimal d3 = 0m;
		decimal d4 = 0m;
		decimal d5 = 0m;
		decimal num22 = 0m;
		decimal d6 = 0m;
		decimal d7 = 0m;
		decimal d8 = 0m;
		decimal d9 = 0m;
		decimal d10 = 0m;
		decimal d11 = 0m;
		decimal d12 = 0m;
		decimal d13 = 0m;
		decimal d14 = 0m;
		decimal d15 = 0m;
		decimal d16 = 0m;
		decimal d17 = 0m;
		decimal num23 = 0m;
		decimal num24 = 0m;
		decimal num25 = 0m;
		decimal num26 = 0m;
		decimal num27 = 0m;
		decimal num28 = 0m;
		decimal num29 = 0m;
		decimal d18 = 0m;
		string[] array = new string[2] { "RPPayrollAnnual", "RPPayroll" };
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = "SELECT SUM(nt_basic_salary) AS nt_basic_salary, SUM(nt_holiday) AS nt_holiday, SUM(nt_ot) AS nt_ot, SUM(nt_nd) AS nt_nd, SUM(nt_hazard) AS nt_hazard, SUM(nt_other_benefit) AS nt_other_benefit, SUM(nt_de_minimis) AS nt_de_minimis, SUM(nt_contribution) AS nt_contribution, SUM(nt_other_compensation) AS nt_other_compensation, SUM(t_other_benefit) AS t_other_benefit, SUM(t_basic_salary) AS t_basic_salary, SUM(t_other_compensation) AS t_other_compensation, SUM(tax_withheld) AS tax_withheld FROM Current_Employment WHERE employee_code = " + Conversions.ToString(intHereEmployeeCode) + " And period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear) + " GROUP BY employee_code";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			d6 = Conversions.ToDecimal(sqlDataReader.GetValue(0));
			d7 = Conversions.ToDecimal(sqlDataReader.GetValue(1));
			d8 = Conversions.ToDecimal(sqlDataReader.GetValue(2));
			d9 = Conversions.ToDecimal(sqlDataReader.GetValue(3));
			d10 = Conversions.ToDecimal(sqlDataReader.GetValue(4));
			d11 = Conversions.ToDecimal(sqlDataReader.GetValue(5));
			d12 = Conversions.ToDecimal(sqlDataReader.GetValue(6));
			d13 = Conversions.ToDecimal(sqlDataReader.GetValue(7));
			d14 = Conversions.ToDecimal(sqlDataReader.GetValue(8));
			d15 = Conversions.ToDecimal(sqlDataReader.GetValue(9));
			d16 = Conversions.ToDecimal(sqlDataReader.GetValue(10));
			d17 = Conversions.ToDecimal(sqlDataReader.GetValue(11));
			Conversions.ToDecimal(sqlDataReader.GetValue(12));
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		if ((Operators.CompareString(strType, "7.4", TextCompare: false) == 0) | (Operators.CompareString(strType, "7.5", TextCompare: false) == 0))
		{
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandText = "Select employee_code, employer_name, employer_tin, employer_address, employer_zip_code, SUM(nt_basic_salary) As nt_basic_salary, SUM(nt_holiday) As nt_holiday, SUM(nt_ot) As nt_ot, SUM(nt_nd) As nt_nd, SUM(nt_hazard) As nt_hazard, SUM(nt_13th_month) As nt_13th_month, SUM(nt_de_minimis) As nt_de_minimis, SUM(nt_contribution) As nt_contribution, SUM(nt_other_compensation) As nt_other_compensation, SUM(t_13th_month) As t_13th_month, SUM(t_basic_salary) As t_basic_salary, SUM(t_other_compensation) As t_other_compensation, SUM(tax_withheld) As tax_withheld FROM Previous_Employment WHERE employee_code = " + Conversions.ToString(intHereEmployeeCode) + " And period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear) + " GROUP BY employee_code, employer_name, employer_tin, employer_address, employer_zip_code";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				text = Conversions.ToString(sqlDataReader.GetValue(1));
				expression = Conversions.ToString(sqlDataReader.GetValue(2));
				text2 = Conversions.ToString(sqlDataReader.GetValue(3));
				text3 = Conversions.ToString(sqlDataReader.GetValue(4));
				Conversions.ToDecimal(sqlDataReader.GetValue(5));
				Conversions.ToDecimal(sqlDataReader.GetValue(6));
				Conversions.ToDecimal(sqlDataReader.GetValue(7));
				Conversions.ToDecimal(sqlDataReader.GetValue(8));
				Conversions.ToDecimal(sqlDataReader.GetValue(9));
				Conversions.ToDecimal(sqlDataReader.GetValue(10));
				Conversions.ToDecimal(sqlDataReader.GetValue(11));
				Conversions.ToDecimal(sqlDataReader.GetValue(12));
				Conversions.ToDecimal(sqlDataReader.GetValue(13));
				d3 = Conversions.ToDecimal(sqlDataReader.GetValue(14));
				d4 = Conversions.ToDecimal(sqlDataReader.GetValue(15));
				d5 = Conversions.ToDecimal(sqlDataReader.GetValue(16));
				num22 = Conversions.ToDecimal(sqlDataReader.GetValue(17));
			}
			sqlDataReader.Close();
			sqlConnection.Close();
		}
		DataRow[] array2 = myMonthDSGrid.Tables["RPHiddenBenefit"].Select("employee_code = " + Conversions.ToString(intHereEmployeeCode));
		foreach (DataRow dataRow in array2)
		{
			num23 = Conversions.ToDecimal(Operators.AddObject(num23, dataRow["amount"]));
		}
		int num30 = 0;
		do
		{
			DataRow[] array3 = myMonthDSGrid.Tables[array[num30]].Select("employee_code = " + Conversions.ToString(intHereEmployeeCode));
			foreach (DataRow dataRow in array3)
			{
				object left = dataRow["payroll_type"];
				if (Operators.ConditionalCompareObjectEqual(left, "PA", TextCompare: false))
				{
					object left2 = dataRow["day_type_code"];
					if (Operators.ConditionalCompareObjectEqual(left2, 1, TextCompare: false))
					{
						num6 = Conversions.ToDecimal(Operators.AddObject(num6, dataRow["amount"]));
						num21 = Conversions.ToDecimal(Operators.AddObject(num21, dataRow["mwe_amount"]));
					}
					else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 3, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 4, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 7, TextCompare: false))))
					{
						num24 = Conversions.ToDecimal(Operators.AddObject(num24, dataRow["amount"]));
						num25 = Conversions.ToDecimal(Operators.AddObject(num25, dataRow["mwe_amount"]));
					}
					else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 2, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 5, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 6, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 8, TextCompare: false)) || (Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 9, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 16, TextCompare: false))) || (Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 25, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 32, TextCompare: false)))))
					{
						num26 = Conversions.ToDecimal(Operators.AddObject(num26, dataRow["amount"]));
						num27 = Conversions.ToDecimal(Operators.AddObject(num27, dataRow["mwe_amount"]));
					}
					else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 17, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 24, TextCompare: false))))
					{
						num28 = Conversions.ToDecimal(Operators.AddObject(num28, dataRow["amount"]));
						num29 = Conversions.ToDecimal(Operators.AddObject(num29, dataRow["mwe_amount"]));
					}
					d18 = 0m;
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "PAE", TextCompare: false))
				{
					num2 = Conversions.ToDecimal(Operators.AddObject(num2, dataRow["cola"]));
					num14 = Conversions.ToDecimal(Operators.AddObject(num14, dataRow["mwe_cola"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "PL", TextCompare: false))
				{
					num = Conversions.ToDecimal(Operators.AddObject(num, dataRow["amount"]));
					num13 = Conversions.ToDecimal(Operators.AddObject(num13, dataRow["mwe_amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "PLD", TextCompare: false))
				{
					num = Conversions.ToDecimal(Operators.SubtractObject(num, dataRow["amount"]));
					num13 = Conversions.ToDecimal(Operators.SubtractObject(num13, dataRow["mwe_amount"]));
					num3 = Conversions.ToDecimal(Operators.AddObject(num3, dataRow["amount"]));
					num15 = Conversions.ToDecimal(Operators.AddObject(num15, dataRow["mwe_amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "PAI", TextCompare: false))
				{
					num6 = Conversions.ToDecimal(Operators.AddObject(num6, dataRow["amount"]));
					num21 = Conversions.ToDecimal(Operators.AddObject(num21, dataRow["mwe_amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "PAO", TextCompare: false))
				{
					num26 = Conversions.ToDecimal(Operators.AddObject(num26, dataRow["amount"]));
					num27 = Conversions.ToDecimal(Operators.AddObject(num27, dataRow["mwe_amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "D", TextCompare: false))
				{
					num3 = Conversions.ToDecimal(Operators.AddObject(num3, dataRow["amount"]));
					num15 = Conversions.ToDecimal(Operators.AddObject(num15, dataRow["mwe_amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "TP", TextCompare: false))
				{
					num6 = new decimal(Convert.ToDouble(num6) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
					num21 = new decimal(Convert.ToDouble(num21) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "TPN", TextCompare: false))
				{
					num26 = new decimal(Convert.ToDouble(num26) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
					num27 = new decimal(Convert.ToDouble(num27) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "B", TextCompare: false))
				{
					num = Conversions.ToDecimal(Operators.AddObject(num, dataRow["amount"]));
					num13 = Conversions.ToDecimal(Operators.AddObject(num13, dataRow["mwe_amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "I", TextCompare: false))
				{
					num3 = Conversions.ToDecimal(Operators.AddObject(num3, dataRow["amount"]));
					num15 = Conversions.ToDecimal(Operators.AddObject(num15, dataRow["mwe_amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "F", TextCompare: false))
				{
					object left3 = dataRow["detail_code"];
					if (Operators.ConditionalCompareObjectEqual(left3, 1, TextCompare: false))
					{
						num7 = Conversions.ToDecimal(Operators.AddObject(num7, dataRow["amount"]));
						num17 = Conversions.ToDecimal(Operators.AddObject(num17, dataRow["mwe_amount"]));
					}
					else if (Operators.ConditionalCompareObjectEqual(left3, 2, TextCompare: false))
					{
						num8 = Conversions.ToDecimal(Operators.AddObject(num8, dataRow["amount"]));
						num18 = Conversions.ToDecimal(Operators.AddObject(num18, dataRow["mwe_amount"]));
					}
					else if (Operators.ConditionalCompareObjectEqual(left3, 3, TextCompare: false))
					{
						num9 = Conversions.ToDecimal(Operators.AddObject(num9, dataRow["amount"]));
						num19 = Conversions.ToDecimal(Operators.AddObject(num19, dataRow["mwe_amount"]));
					}
					else
					{
						num10 = Conversions.ToDecimal(Operators.AddObject(num10, dataRow["amount"]));
						num20 = Conversions.ToDecimal(Operators.AddObject(num20, dataRow["mwe_amount"]));
					}
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "13", TextCompare: false))
				{
					num = Conversions.ToDecimal(Operators.AddObject(num, dataRow["amount"]));
					num13 = Conversions.ToDecimal(Operators.AddObject(num13, dataRow["mwe_amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "SIL", TextCompare: false))
				{
					num = Conversions.ToDecimal(Operators.AddObject(num, dataRow["amount"]));
					num13 = Conversions.ToDecimal(Operators.AddObject(num13, dataRow["mwe_amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "SEP", TextCompare: false))
				{
					num5 = Conversions.ToDecimal(Operators.AddObject(num5, dataRow["amount"]));
					num16 = Conversions.ToDecimal(Operators.AddObject(num16, dataRow["mwe_amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "DEC", TextCompare: false))
				{
					if (Operators.ConditionalCompareObjectNotEqual(dataRow["detail_code"], 4, TextCompare: false))
					{
						num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["amount"]));
					}
					else if (num30 == 1)
					{
						num11 = Conversions.ToDecimal(Operators.AddObject(num11, dataRow["amount"]));
					}
					else
					{
						num12 = Conversions.ToDecimal(Operators.AddObject(num12, dataRow["amount"]));
					}
				}
			}
			num30 = checked(num30 + 1);
		}
		while (num30 <= 1);
		Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Activator.CreateInstance(Marshal.GetTypeFromCLSID(new Guid("00024500-0000-0000-C000-000000000046")));
		decimal num31 = 0m;
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string expression2 = "";
		string text7 = "";
		string text8 = "";
		string text9 = "";
		string text10 = "";
		string text11 = "";
		string expression3 = "";
		string text12 = "";
		string expression4 = "";
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "Select first_name, middle_name, last_name, ROD_code, street, City.name As city, Province.name As province, zip_code, tin, taxpayer_type, business_name FROM Company_Profile INNER JOIN Province On Company_Profile.province = Province.code INNER JOIN City On Company_Profile.city = City.code";
		sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			text5 = ((!Operators.ConditionalCompareObjectEqual(sqlDataReader.GetValue(9), "I", TextCompare: false)) ? Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(10))) : (Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1)))));
			text6 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2)));
			text9 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3)));
			text4 = ((Operators.CompareString(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))), "", TextCompare: false) != 0) ? (Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(6)))) : (Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(6)))));
			text8 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(7)));
			expression2 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(8)));
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "Select first_name, middle_name, last_name, suffix, tin, birthdate, civil_status, street, City.name As city, Province.name As province FROM Employee INNER JOIN Province On Employee.province = Province.code INNER JOIN City On Employee.city = City.code WHERE Employee.code = " + Conversions.ToString(intHereEmployeeCode);
		sqlDataReader = sqlCommand.ExecuteReader();
		DateTime dateTime = default;
		if (sqlDataReader.Read())
		{
			text10 = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))));
			text11 = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))));
			expression3 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4)));
			dateTime = Conversions.ToDate(sqlDataReader.GetValue(5));
			expression4 = Conversions.ToString(sqlDataReader.GetValue(6));
			text12 = ((Operators.CompareString(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(7))), "", TextCompare: false) != 0) ? (Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(7))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(8))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(9)))) : (Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(8))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(9)))));
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		if (modFileProperty.IsExistFilename(txtFilePath.Text.Trim() + "\\" + text10 + ".xls"))
		{
			MyProject.Computer.FileSystem.DeleteFile(txtFilePath.Text.Trim() + "\\" + text10 + ".xls");
		}
		MyProject.Computer.FileSystem.CopyFile(modVariable.strExcelFolderPath + "2316.xls", txtFilePath.Text.Trim() + "\\" + text10 + ".xls");
		Excel.Workbook workbook = application.Workbooks.Open(txtFilePath.Text.Trim() + "\\" + text10 + ".xls", RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value));
		Excel.Worksheet worksheet = (Excel.Worksheet)workbook.Worksheets["Sheet1"];
		NewLateBinding.LateSetComplex(worksheet.Cells[1, 2], null, "Value", new object[1] { intGlobeAlphaSelectedYear }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[2, 2], null, "Value", new object[1] { Strings.Format(datHereBegin, "MM dd") }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[2, 3], null, "Value", new object[1] { Strings.Format(datHereEnd, "MM dd") }, null, null, OptimisticSet: false, RValueBase: true);
		expression3 = Strings.Replace(expression3, "-", "");
		NewLateBinding.LateSetComplex(worksheet.Cells[3, 2], null, "Value", new object[1] { Strings.Mid(expression3, 1, 3) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[3, 3], null, "Value", new object[1] { Strings.Mid(expression3, 4, 3) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[3, 4], null, "Value", new object[1] { Strings.Mid(expression3, 7, 3) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[3, 5], null, "Value", new object[1] { "0000" }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[4, 2], null, "Value", new object[1] { text10 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[4, 3], null, "Value", new object[1] { text9 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[6, 2], null, "Value", new object[1] { text12 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[7, 2], null, "Value", new object[1] { Strings.Format(dateTime, "MM     dd     yyyy") }, null, null, OptimisticSet: false, RValueBase: true);
		expression4 = Strings.Replace(expression4, "0", "");
		expression4 = Strings.Replace(expression4, "H", "S");
		if (Operators.CompareString(expression4, "S", TextCompare: false) == 0)
		{
			NewLateBinding.LateSetComplex(worksheet.Cells[9, 2], null, "Value", new object[1] { "X" }, null, null, OptimisticSet: false, RValueBase: true);
		}
		else
		{
			NewLateBinding.LateSetComplex(worksheet.Cells[9, 3], null, "Value", new object[1] { "X" }, null, null, OptimisticSet: false, RValueBase: true);
		}
		text7 = Strings.Replace(expression2, "-", "");
		if (text7.Length == 9)
		{
			text7 = "0000";
		}
		else if (text7.Length == 12)
		{
			text7 = "0" + Strings.Mid(text7, 10, 3);
		}
		else
		{
			text7 = ((text7.Length != 13) ? "" : Strings.Mid(text7, 10, 4));
		}
		expression2 = Strings.Replace(expression2, "-", "");
		NewLateBinding.LateSetComplex(worksheet.Cells[15, 2], null, "Value", new object[1] { Strings.Mid(expression2, 1, 3) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[15, 3], null, "Value", new object[1] { Strings.Mid(expression2, 4, 3) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[15, 4], null, "Value", new object[1] { Strings.Mid(expression2, 7, 3) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[15, 5], null, "Value", new object[1] { text7 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[16, 2], null, "Value", new object[1] { text5 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[17, 2], null, "Value", new object[1] { text4 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[17, 3], null, "Value", new object[1] { text8 }, null, null, OptimisticSet: false, RValueBase: true);
		if (Operators.CompareString(text, "", TextCompare: false) != 0)
		{
			expression = Strings.Replace(expression, "-", "");
			NewLateBinding.LateSetComplex(worksheet.Cells[18, 2], null, "Value", new object[1] { Strings.Mid(expression, 1, 3) }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[18, 3], null, "Value", new object[1] { Strings.Mid(expression, 4, 3) }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[18, 4], null, "Value", new object[1] { Strings.Mid(expression, 7, 3) }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[18, 2], null, "Value", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[19, 2], null, "Value", new object[1] { text }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[20, 2], null, "Value", new object[1] { text2 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[20, 3], null, "Value", new object[1] { text3 }, null, null, OptimisticSet: false, RValueBase: true);
		}
		NewLateBinding.LateSetComplex(worksheet.Cells[26, 2], null, "Value", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[27, 2], null, "Value", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
		num21 = decimal.Add(num21, d6);
		num25 = decimal.Add(num25, d7);
		num27 = decimal.Add(num27, d8);
		num29 = decimal.Add(num29, d9);
		d18 = decimal.Add(d18, d10);
		num4 = decimal.Add(num4, d13);
		num6 = decimal.Add(num6, d16);
		if (decimal.Compare(num6, 0m) > 0)
		{
			NewLateBinding.LateSetComplex(worksheet.Cells[32, 2], null, "Value", new object[1] { num21 }, null, null, OptimisticSet: false, RValueBase: true);
		}
		else
		{
			NewLateBinding.LateSetComplex(worksheet.Cells[32, 2], null, "Value", new object[1] { decimal.Subtract(decimal.Subtract(num21, num4), d13) }, null, null, OptimisticSet: false, RValueBase: true);
		}
		num31 = num4;
		if (decimal.Compare(num6, num4) >= 0)
		{
			NewLateBinding.LateSetComplex(worksheet.Cells[42, 2], null, "Value", new object[1] { decimal.Subtract(num6, num4) }, null, null, OptimisticSet: false, RValueBase: true);
			num31 = decimal.Subtract(num31, num4);
		}
		else
		{
			num31 = decimal.Subtract(num31, num6);
			NewLateBinding.LateSetComplex(worksheet.Cells[42, 2], null, "Value", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
		}
		if (decimal.Compare(num31, 0m) > 0)
		{
			if (decimal.Compare(num21, num31) >= 0)
			{
				NewLateBinding.LateSetComplex(worksheet.Cells[32, 2], null, "Value", new object[1] { decimal.Subtract(num21, num31) }, null, null, OptimisticSet: false, RValueBase: true);
				num31 = decimal.Subtract(num31, num31);
			}
			else
			{
				num31 = decimal.Subtract(num31, num21);
				NewLateBinding.LateSetComplex(worksheet.Cells[32, 2], null, "Value", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
			}
			if (decimal.Compare(num25, num31) >= 0)
			{
				NewLateBinding.LateSetComplex(worksheet.Cells[33, 2], null, "Value", new object[1] { decimal.Subtract(num25, num31) }, null, null, OptimisticSet: false, RValueBase: true);
				num31 = decimal.Subtract(num31, num31);
			}
			else
			{
				num31 = decimal.Subtract(num31, num25);
				NewLateBinding.LateSetComplex(worksheet.Cells[33, 2], null, "Value", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
			}
			if (decimal.Compare(num27, num31) >= 0)
			{
				NewLateBinding.LateSetComplex(worksheet.Cells[34, 2], null, "Value", new object[1] { decimal.Subtract(num27, num31) }, null, null, OptimisticSet: false, RValueBase: true);
				num31 = decimal.Subtract(num31, num31);
			}
			else
			{
				num31 = decimal.Subtract(num31, num27);
				NewLateBinding.LateSetComplex(worksheet.Cells[34, 2], null, "Value", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
			}
			if (decimal.Compare(num29, num31) >= 0)
			{
				NewLateBinding.LateSetComplex(worksheet.Cells[35, 2], null, "Value", new object[1] { decimal.Subtract(num29, num31) }, null, null, OptimisticSet: false, RValueBase: true);
				num31 = decimal.Subtract(num31, num31);
			}
			else
			{
				num31 = decimal.Subtract(num31, num29);
				NewLateBinding.LateSetComplex(worksheet.Cells[35, 2], null, "Value", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
			}
			if (decimal.Compare(num2, num31) >= 0)
			{
				NewLateBinding.LateSetComplex(worksheet.Cells[45, 2], null, "Value", new object[1] { decimal.Subtract(num2, num31) }, null, null, OptimisticSet: false, RValueBase: true);
				num31 = decimal.Subtract(num31, num31);
			}
			else
			{
				num31 = decimal.Subtract(num31, num2);
				NewLateBinding.LateSetComplex(worksheet.Cells[45, 2], null, "Value", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
			}
			NewLateBinding.LateSetComplex(worksheet.Cells[36, 2], null, "Value", new object[1] { d18 }, null, null, OptimisticSet: false, RValueBase: true);
			if (decimal.Compare(num31, 0m) > 0)
			{
				NewLateBinding.LateSetComplex(worksheet.Cells[42, 2], null, "Value", new object[1] { Operators.SubtractObject(NewLateBinding.LateGet(worksheet.Cells[42, 2], null, "Value", new object[0], null, null, null), num31) }, null, null, OptimisticSet: false, RValueBase: true);
			}
		}
		else
		{
			NewLateBinding.LateSetComplex(worksheet.Cells[32, 2], null, "Value", new object[1] { num21 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[33, 2], null, "Value", new object[1] { num25 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[34, 2], null, "Value", new object[1] { num27 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[35, 2], null, "Value", new object[1] { num29 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[36, 2], null, "Value", new object[1] { d18 }, null, null, OptimisticSet: false, RValueBase: true);
		}
		if (decimal.Compare(decGlobeOtherBenefitMax, 0m) > 0)
		{
			NewLateBinding.LateSetComplex(worksheet.Cells[37, 2], null, "Value", new object[1] { decGlobeOtherBenefitMax }, null, null, OptimisticSet: false, RValueBase: true);
		}
		else
		{
			NewLateBinding.LateSetComplex(worksheet.Cells[37, 2], null, "Value", new object[1] { decimal.Add(decimal.Add(decimal.Add(num, num13), num23), d11) }, null, null, OptimisticSet: false, RValueBase: true);
		}
		NewLateBinding.LateSetComplex(worksheet.Cells[38, 2], null, "Value", new object[1] { decimal.Add(decimal.Add(num3, num15), d12) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[39, 2], null, "Value", new object[1] { num4 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[40, 2], null, "Value", new object[1] { decimal.Add(decimal.Add(decimal.Add(num5, num16), num14), d14) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[41, 2], null, "Value", new object[1] { Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(NewLateBinding.LateGet(worksheet.Cells[32, 2], null, "Value", new object[0], null, null, null), NewLateBinding.LateGet(worksheet.Cells[33, 2], null, "Value", new object[0], null, null, null)), NewLateBinding.LateGet(worksheet.Cells[34, 2], null, "Value", new object[0], null, null, null)), NewLateBinding.LateGet(worksheet.Cells[35, 2], null, "Value", new object[0], null, null, null)), NewLateBinding.LateGet(worksheet.Cells[36, 2], null, "Value", new object[0], null, null, null)), NewLateBinding.LateGet(worksheet.Cells[37, 2], null, "Value", new object[0], null, null, null)), NewLateBinding.LateGet(worksheet.Cells[38, 2], null, "Value", new object[0], null, null, null)), NewLateBinding.LateGet(worksheet.Cells[39, 2], null, "Value", new object[0], null, null, null)), NewLateBinding.LateGet(worksheet.Cells[40, 2], null, "Value", new object[0], null, null, null)) }, null, null, OptimisticSet: false, RValueBase: true);
		if (Conversions.ToBoolean(Operators.NotObject(Operators.CompareObjectGreater(NewLateBinding.LateGet(worksheet.Cells[45, 2], null, "Value", new object[0], null, null, null), 0, TextCompare: false))))
		{
			NewLateBinding.LateSetComplex(worksheet.Cells[45, 2], null, "Value", new object[1] { num2 }, null, null, OptimisticSet: false, RValueBase: true);
		}
		NewLateBinding.LateSetComplex(worksheet.Cells[47, 2], null, "Value", new object[1] { decimal.Add(decimal.Add(num10, num20), d17) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[48, 2], null, "Value", new object[1] { decimal.Add(num8, num18) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[49, 2], null, "Value", new object[1] { decimal.Add(num7, num17) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[50, 2], null, "Value", new object[1] { decimal.Add(num9, num19) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[51, 2], null, "Value", new object[1] { decimal.Add(decimal.Add(decimal.Add(d, d2), decGlobeAlphaAddTOtherBenefit), d15) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[53, 2], null, "Value", new object[1] { decimal.Add(decimal.Add(num24, num26), num28) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[55, 2], null, "Value", new object[1] { Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(NewLateBinding.LateGet(worksheet.Cells[42, 2], null, "Value", new object[0], null, null, null), NewLateBinding.LateGet(worksheet.Cells[45, 2], null, "Value", new object[0], null, null, null)), NewLateBinding.LateGet(worksheet.Cells[47, 2], null, "Value", new object[0], null, null, null)), NewLateBinding.LateGet(worksheet.Cells[48, 2], null, "Value", new object[0], null, null, null)), NewLateBinding.LateGet(worksheet.Cells[49, 2], null, "Value", new object[0], null, null, null)), NewLateBinding.LateGet(worksheet.Cells[50, 2], null, "Value", new object[0], null, null, null)), NewLateBinding.LateGet(worksheet.Cells[51, 2], null, "Value", new object[0], null, null, null)), NewLateBinding.LateGet(worksheet.Cells[53, 2], null, "Value", new object[0], null, null, null)) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[21, 2], null, "Value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(worksheet.Cells[41, 2], null, "Value", new object[0], null, null, null), NewLateBinding.LateGet(worksheet.Cells[55, 2], null, "Value", new object[0], null, null, null)) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[22, 2], null, "Value", new object[1] { NewLateBinding.LateGet(worksheet.Cells[41, 2], null, "Value", new object[0], null, null, null) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[23, 2], null, "Value", new object[1] { NewLateBinding.LateGet(worksheet.Cells[55, 2], null, "Value", new object[0], null, null, null) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[24, 2], null, "Value", new object[1] { decimal.Add(decimal.Add(d3, d4), d5) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[25, 2], null, "Value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(worksheet.Cells[23, 2], null, "Value", new object[0], null, null, null), NewLateBinding.LateGet(worksheet.Cells[24, 2], null, "Value", new object[0], null, null, null)) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[28, 2], null, "Value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(worksheet.Cells[23, 2], null, "Value", new object[0], null, null, null), NewLateBinding.LateGet(worksheet.Cells[24, 2], null, "Value", new object[0], null, null, null)) }, null, null, OptimisticSet: false, RValueBase: true);
		if (decimal.Compare(num11, decimal.Add(num12, num22)) > 0)
		{
			NewLateBinding.LateSetComplex(worksheet.Cells[29, 2], null, "Value", new object[1] { num11 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[30, 2], null, "Value", new object[1] { decimal.Subtract(num11, num22) }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[30, 3], null, "Value", new object[1] { num22 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[31, 2], null, "Value", new object[1] { num11 }, null, null, OptimisticSet: false, RValueBase: true);
		}
		else
		{
			NewLateBinding.LateSetComplex(worksheet.Cells[29, 2], null, "Value", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[30, 2], null, "Value", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[30, 3], null, "Value", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[31, 2], null, "Value", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
		}
		NewLateBinding.LateSetComplex(worksheet.Cells[56, 2], null, "Value", new object[1] { text6 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[57, 2], null, "Value", new object[1] { text11 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[58, 2], null, "Value", new object[1] { text6 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[59, 2], null, "Value", new object[1] { text11 }, null, null, OptimisticSet: false, RValueBase: true);
		workbook.Save();
		workbook.Close(RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value));
	}

	private void Compute23162018(int intHereEmployeeCode, string strType, DateTime datHereBegin, DateTime datHereEnd, string strFileName)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		_ = new object[1];
		decimal num = 0m;
		decimal num2 = 0m;
		decimal num3 = 0m;
		decimal num4 = 0m;
		decimal num5 = 0m;
		decimal num6 = 0m;
		decimal d = 0m;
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
		decimal d2 = 0m;
		string text = "";
		string expression = "";
		string text2 = "";
		string text3 = "";
		decimal d3 = 0m;
		decimal d4 = 0m;
		decimal d5 = 0m;
		decimal num22 = 0m;
		decimal d6 = 0m;
		decimal d7 = 0m;
		decimal d8 = 0m;
		decimal d9 = 0m;
		decimal d10 = 0m;
		decimal d11 = 0m;
		decimal d12 = 0m;
		decimal d13 = 0m;
		decimal d14 = 0m;
		decimal d15 = 0m;
		decimal d16 = 0m;
		decimal d17 = 0m;
		decimal num23 = 0m;
		decimal num24 = 0m;
		decimal num25 = 0m;
		decimal num26 = 0m;
		decimal num27 = 0m;
		decimal num28 = 0m;
		decimal num29 = 0m;
		decimal d18 = 0m;
		decimal num30 = 0m;
		decimal num31 = 0m;
		string[] array = new string[2] { "RPPayrollAnnual", "RPPayroll" };
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = "Select SUM(nt_basic_salary) As nt_basic_salary, SUM(nt_holiday) As nt_holiday, SUM(nt_ot) As nt_ot, SUM(nt_nd) As nt_nd, SUM(nt_hazard) As nt_hazard, SUM(nt_other_benefit) As nt_other_benefit, SUM(nt_de_minimis) As nt_de_minimis, SUM(nt_contribution) As nt_contribution, SUM(nt_other_compensation) As nt_other_compensation, SUM(t_other_benefit) As t_other_benefit, SUM(t_basic_salary) As t_basic_salary, SUM(t_other_compensation) As t_other_compensation, SUM(tax_withheld) As tax_withheld FROM Current_Employment WHERE employee_code = " + Conversions.ToString(intHereEmployeeCode) + " And period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear) + " GROUP BY employee_code";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			d6 = Conversions.ToDecimal(sqlDataReader.GetValue(0));
			d7 = Conversions.ToDecimal(sqlDataReader.GetValue(1));
			d8 = Conversions.ToDecimal(sqlDataReader.GetValue(2));
			d9 = Conversions.ToDecimal(sqlDataReader.GetValue(3));
			d10 = Conversions.ToDecimal(sqlDataReader.GetValue(4));
			d11 = Conversions.ToDecimal(sqlDataReader.GetValue(5));
			d12 = Conversions.ToDecimal(sqlDataReader.GetValue(6));
			d13 = Conversions.ToDecimal(sqlDataReader.GetValue(7));
			d14 = Conversions.ToDecimal(sqlDataReader.GetValue(8));
			d15 = Conversions.ToDecimal(sqlDataReader.GetValue(9));
			d16 = Conversions.ToDecimal(sqlDataReader.GetValue(10));
			d17 = Conversions.ToDecimal(sqlDataReader.GetValue(11));
			Conversions.ToDecimal(sqlDataReader.GetValue(12));
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		if ((Operators.CompareString(strType, "7.4", TextCompare: false) == 0) | (Operators.CompareString(strType, "7.5", TextCompare: false) == 0) | (Operators.CompareString(strType, "1", TextCompare: false) == 0) | (Operators.CompareString(strType, "2", TextCompare: false) == 0))
		{
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandText = "Select employee_code, employer_name, employer_tin, employer_address, employer_zip_code, SUM(nt_basic_salary) As nt_basic_salary, SUM(nt_holiday) As nt_holiday, SUM(nt_ot) As nt_ot, SUM(nt_nd) As nt_nd, SUM(nt_hazard) As nt_hazard, SUM(nt_13th_month) As nt_13th_month, SUM(nt_de_minimis) As nt_de_minimis, SUM(nt_contribution) As nt_contribution, SUM(nt_other_compensation) As nt_other_compensation, SUM(t_13th_month) As t_13th_month, SUM(t_basic_salary) As t_basic_salary, SUM(t_other_compensation) As t_other_compensation, SUM(tax_withheld) As tax_withheld FROM Previous_Employment WHERE employee_code = " + Conversions.ToString(intHereEmployeeCode) + " And period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear) + " GROUP BY employee_code, employer_name, employer_tin, employer_address, employer_zip_code";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				text = Conversions.ToString(sqlDataReader.GetValue(1));
				expression = Conversions.ToString(sqlDataReader.GetValue(2));
				text2 = Conversions.ToString(sqlDataReader.GetValue(3));
				text3 = Conversions.ToString(sqlDataReader.GetValue(4));
				Conversions.ToDecimal(sqlDataReader.GetValue(5));
				Conversions.ToDecimal(sqlDataReader.GetValue(6));
				Conversions.ToDecimal(sqlDataReader.GetValue(7));
				Conversions.ToDecimal(sqlDataReader.GetValue(8));
				Conversions.ToDecimal(sqlDataReader.GetValue(9));
				Conversions.ToDecimal(sqlDataReader.GetValue(10));
				Conversions.ToDecimal(sqlDataReader.GetValue(11));
				Conversions.ToDecimal(sqlDataReader.GetValue(12));
				Conversions.ToDecimal(sqlDataReader.GetValue(13));
				d3 = Conversions.ToDecimal(sqlDataReader.GetValue(14));
				d4 = Conversions.ToDecimal(sqlDataReader.GetValue(15));
				d5 = Conversions.ToDecimal(sqlDataReader.GetValue(16));
				num22 = Conversions.ToDecimal(sqlDataReader.GetValue(17));
			}
			sqlDataReader.Close();
			sqlConnection.Close();
		}
		DataRow[] array2 = myMonthDSGrid.Tables["RPHiddenBenefit"].Select("employee_code = " + Conversions.ToString(intHereEmployeeCode));
		foreach (DataRow dataRow in array2)
		{
			num23 = Conversions.ToDecimal(Operators.AddObject(num23, dataRow["amount"]));
		}
		int num32 = 0;
		do
		{
			DataRow[] array3 = myMonthDSGrid.Tables[array[num32]].Select("employee_code = " + Conversions.ToString(intHereEmployeeCode));
			if (intHereEmployeeCode == 115)
			{
				intHereEmployeeCode = 115;
			}
			DataRow[] array4 = array3;
			foreach (DataRow dataRow in array4)
			{
				object left = dataRow["payroll_type"];
				if (Operators.ConditionalCompareObjectEqual(left, "PA", TextCompare: false))
				{
					object left2 = dataRow["day_type_code"];
					if (Operators.ConditionalCompareObjectEqual(left2, 1, TextCompare: false))
					{
						num6 = new decimal(Convert.ToDouble(num6) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
						num21 = new decimal(Convert.ToDouble(num21) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
					}
					else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 3, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 4, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 7, TextCompare: false))))
					{
						num24 = new decimal(Convert.ToDouble(num24) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
						num25 = new decimal(Convert.ToDouble(num25) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
					}
					else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 2, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 5, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 6, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left2, 8, TextCompare: false)) || (Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 9, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 16, TextCompare: false))) || (Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 25, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 32, TextCompare: false)))))
					{
						num26 = new decimal(Convert.ToDouble(num26) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
						num27 = new decimal(Convert.ToDouble(num27) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
					}
					else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectGreaterEqual(left2, 17, TextCompare: false)) && Conversions.ToBoolean(Operators.CompareObjectLessEqual(left2, 24, TextCompare: false))))
					{
						num28 = new decimal(Convert.ToDouble(num28) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
						num29 = new decimal(Convert.ToDouble(num29) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
					}
					d18 = 0m;
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "PAE", TextCompare: false))
				{
					num2 = Conversions.ToDecimal(Operators.AddObject(num2, dataRow["cola"]));
					num14 = Conversions.ToDecimal(Operators.AddObject(num14, dataRow["mwe_cola"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "PL", TextCompare: false))
				{
					num = new decimal(Convert.ToDouble(num) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
					num13 = new decimal(Convert.ToDouble(num13) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "PLD", TextCompare: false))
				{
					num = new decimal(Convert.ToDouble(num) - Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
					num13 = new decimal(Convert.ToDouble(num13) - Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
					num3 = new decimal(Convert.ToDouble(num3) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
					num15 = new decimal(Convert.ToDouble(num15) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "PAI", TextCompare: false))
				{
					num6 = new decimal(Convert.ToDouble(num6) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
					num21 = new decimal(Convert.ToDouble(num21) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "PAO", TextCompare: false))
				{
					num26 = new decimal(Convert.ToDouble(num26) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
					num27 = new decimal(Convert.ToDouble(num27) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "D", TextCompare: false))
				{
					num3 = new decimal(Convert.ToDouble(num3) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
					num15 = new decimal(Convert.ToDouble(num15) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "TP", TextCompare: false))
				{
					num6 = new decimal(Convert.ToDouble(num6) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
					num21 = new decimal(Convert.ToDouble(num21) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "TPN", TextCompare: false))
				{
					num26 = new decimal(Convert.ToDouble(num26) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
					num27 = new decimal(Convert.ToDouble(num27) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "B", TextCompare: false))
				{
					num = new decimal(Convert.ToDouble(num) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
					num13 = new decimal(Convert.ToDouble(num13) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "I", TextCompare: false))
				{
					num3 = new decimal(Convert.ToDouble(num3) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
					num15 = new decimal(Convert.ToDouble(num15) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
					num30 = Conversions.ToDecimal(Operators.AddObject(num30, dataRow["amount"]));
					num31 = Conversions.ToDecimal(Operators.AddObject(num31, dataRow["mwe_amount"]));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "F", TextCompare: false))
				{
					object left3 = dataRow["detail_code"];
					if (Operators.ConditionalCompareObjectEqual(left3, 1, TextCompare: false))
					{
						num7 = Conversions.ToDecimal(Operators.AddObject(num7, dataRow["amount"]));
						num17 = Conversions.ToDecimal(Operators.AddObject(num17, dataRow["mwe_amount"]));
					}
					else if (Operators.ConditionalCompareObjectEqual(left3, 2, TextCompare: false))
					{
						num8 = Conversions.ToDecimal(Operators.AddObject(num8, dataRow["amount"]));
						num18 = Conversions.ToDecimal(Operators.AddObject(num18, dataRow["mwe_amount"]));
					}
					else if (Operators.ConditionalCompareObjectEqual(left3, 3, TextCompare: false))
					{
						num9 = Conversions.ToDecimal(Operators.AddObject(num9, dataRow["amount"]));
						num19 = Conversions.ToDecimal(Operators.AddObject(num19, dataRow["mwe_amount"]));
					}
					else
					{
						num10 = Conversions.ToDecimal(Operators.AddObject(num10, dataRow["amount"]));
						num20 = Conversions.ToDecimal(Operators.AddObject(num20, dataRow["mwe_amount"]));
					}
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "13", TextCompare: false))
				{
					num = new decimal(Convert.ToDouble(num) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
					num13 = new decimal(Convert.ToDouble(num13) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "SIL", TextCompare: false))
				{
					num = new decimal(Convert.ToDouble(num) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
					num13 = new decimal(Convert.ToDouble(num13) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "SEP", TextCompare: false))
				{
					num5 = new decimal(Convert.ToDouble(num5) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["amount"]), "####.00")));
					num16 = new decimal(Convert.ToDouble(num16) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["mwe_amount"]), "####.00")));
				}
				else if (Operators.ConditionalCompareObjectEqual(left, "DEC", TextCompare: false))
				{
					if (Operators.ConditionalCompareObjectNotEqual(dataRow["detail_code"], 4, TextCompare: false))
					{
						num4 = Conversions.ToDecimal(Operators.AddObject(num4, dataRow["amount"]));
					}
					else if (num32 == 1)
					{
						num11 = Conversions.ToDecimal(Operators.AddObject(num11, dataRow["amount"]));
					}
					else
					{
						num12 = Conversions.ToDecimal(Operators.AddObject(num12, dataRow["amount"]));
					}
				}
			}
			num32 = checked(num32 + 1);
		}
		while (num32 <= 1);
		Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Activator.CreateInstance(Marshal.GetTypeFromCLSID(new Guid("00024500-0000-0000-C000-000000000046")));
		decimal num33 = 0m;
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string expression2 = "";
		string text7 = "";
		string text8 = "";
		string text9 = "";
		string text10 = "";
		string text11 = "";
		string expression3 = "";
		string text12 = "";
		string text13 = "";
		string text14 = "";
		DateTime dateTime = new DateTime(datGlobeEndCalendarYear.Year, 12, 31);
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "Select first_name, middle_name, last_name, ROD_code, street, City.name As city, Province.name As province, zip_code, tin, taxpayer_type, business_name FROM Company_Profile INNER JOIN Province On Company_Profile.province = Province.code INNER JOIN City On Company_Profile.city = City.code";
		sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			text5 = ((!Operators.ConditionalCompareObjectEqual(sqlDataReader.GetValue(9), "I", TextCompare: false)) ? Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(10))) : (Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1)))));
			text6 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2)));
			text9 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3)));
			text4 = ((Operators.CompareString(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))), "", TextCompare: false) != 0) ? (Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(6)))) : (Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(6)))));
			text8 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(7)));
			expression2 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(8)));
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "Select first_name, middle_name, last_name, suffix, tin, birthdate, civil_status, street, City.name As city, Province.name As province FROM Employee INNER JOIN Province On Employee.province = Province.code INNER JOIN City On Employee.city = City.code WHERE Employee.code = " + Conversions.ToString(intHereEmployeeCode);
		sqlDataReader = sqlCommand.ExecuteReader();
		DateTime dateTime2 = default;
		if (sqlDataReader.Read())
		{
			text10 = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))));
			text13 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2)));
			text11 = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))));
			expression3 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4)));
			dateTime2 = Conversions.ToDate(sqlDataReader.GetValue(5));
			Conversions.ToString(sqlDataReader.GetValue(6));
			text12 = ((Operators.CompareString(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(7))), "", TextCompare: false) != 0) ? (Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(7))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(8))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(9)))) : (Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(8))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(9)))));
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		text14 = text13 + "_" + Strings.Replace(expression3, "-", "") + "_" + Strings.Format(dateTime, "MMddyyyy");
		if (modFileProperty.IsExistFilename(txtFilePath.Text.Trim() + "\\" + text14 + ".xls"))
		{
			MyProject.Computer.FileSystem.DeleteFile(txtFilePath.Text.Trim() + "\\" + text14 + ".xls");
		}
		MyProject.Computer.FileSystem.CopyFile(modVariable.strExcelFolderPath + strFileName + ".xls", txtFilePath.Text.Trim() + "\\" + text14 + ".xls");
		Excel.Workbook workbook = application.Workbooks.Open(txtFilePath.Text.Trim() + "\\" + text14 + ".xls", RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value));
		Excel.Worksheet worksheet = (Excel.Worksheet)workbook.Worksheets["Sheet1"];
		NewLateBinding.LateSetComplex(worksheet.Cells[1, 2], null, "Value", new object[1] { intGlobeAlphaSelectedYear }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[2, 2], null, "Value", new object[1] { Strings.Format(datHereBegin, "MM   dd") }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[2, 3], null, "Value", new object[1] { Strings.Format(datHereEnd, "MM   dd") }, null, null, OptimisticSet: false, RValueBase: true);
		expression3 = Strings.Replace(expression3, "-", "");
		if (Operators.CompareString(Strings.Mid(expression3, 1, 1), "0", TextCompare: false) == 0)
		{
			NewLateBinding.LateSetComplex(worksheet.Cells[3, 2], null, "Value", new object[1] { "'" + Strings.Mid(expression3, 1, 3) }, null, null, OptimisticSet: false, RValueBase: true);
		}
		else
		{
			NewLateBinding.LateSetComplex(worksheet.Cells[3, 2], null, "Value", new object[1] { Strings.Mid(expression3, 1, 3) }, null, null, OptimisticSet: false, RValueBase: true);
		}
		if (Operators.CompareString(Strings.Mid(expression3, 4, 1), "0", TextCompare: false) == 0)
		{
			NewLateBinding.LateSetComplex(worksheet.Cells[3, 3], null, "Value", new object[1] { "'" + Strings.Mid(expression3, 4, 3) }, null, null, OptimisticSet: false, RValueBase: true);
		}
		else
		{
			NewLateBinding.LateSetComplex(worksheet.Cells[3, 3], null, "Value", new object[1] { Strings.Mid(expression3, 4, 3) }, null, null, OptimisticSet: false, RValueBase: true);
		}
		if (Operators.CompareString(Strings.Mid(expression3, 7, 1), "0", TextCompare: false) == 0)
		{
			NewLateBinding.LateSetComplex(worksheet.Cells[3, 4], null, "Value", new object[1] { "'" + Strings.Mid(expression3, 7, 3) }, null, null, OptimisticSet: false, RValueBase: true);
		}
		else
		{
			NewLateBinding.LateSetComplex(worksheet.Cells[3, 4], null, "Value", new object[1] { Strings.Mid(expression3, 7, 3) }, null, null, OptimisticSet: false, RValueBase: true);
		}
		NewLateBinding.LateSetComplex(worksheet.Cells[3, 5], null, "Value", new object[1] { "0000" }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[4, 2], null, "Value", new object[1] { text10 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[4, 3], null, "Value", new object[1] { text9 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[6, 2], null, "Value", new object[1] { text12 }, null, null, OptimisticSet: false, RValueBase: true);
		if (Operators.CompareString(strFileName, "2316 2018", TextCompare: false) == 0)
		{
			NewLateBinding.LateSetComplex(worksheet.Cells[7, 2], null, "Value", new object[1] { Strings.Format(dateTime2, "MM    dd") }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[7, 4], null, "Value", new object[1] { Strings.Format(dateTime2, "yyyy") }, null, null, OptimisticSet: false, RValueBase: true);
		}
		else
		{
			NewLateBinding.LateSetComplex(worksheet.Cells[7, 2], null, "Value", new object[1] { Strings.Format(dateTime2, "MM         dd         yyyy") }, null, null, OptimisticSet: false, RValueBase: true);
		}
		text7 = Strings.Replace(expression2, "-", "");
		if (text7.Length == 9)
		{
			text7 = "0000";
		}
		else if (text7.Length == 12)
		{
			text7 = "0" + Strings.Mid(text7, 10, 3);
		}
		else
		{
			text7 = ((text7.Length != 13) ? "" : Strings.Mid(text7, 10, 4));
		}
		expression2 = Strings.Replace(expression2, "-", "");
		NewLateBinding.LateSetComplex(worksheet.Cells[12, 2], null, "Value", new object[1] { Strings.Mid(expression2, 1, 3) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[12, 3], null, "Value", new object[1] { Strings.Mid(expression2, 4, 3) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[12, 4], null, "Value", new object[1] { Strings.Mid(expression2, 7, 3) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[12, 5], null, "Value", new object[1] { text7 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[13, 2], null, "Value", new object[1] { text5 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[14, 2], null, "Value", new object[1] { text4 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[14, 3], null, "Value", new object[1] { text8 }, null, null, OptimisticSet: false, RValueBase: true);
		if (Operators.CompareString(text, "", TextCompare: false) != 0)
		{
			expression = Strings.Replace(expression, "-", "");
			expression = Strings.Replace(expression, " ", "");
			NewLateBinding.LateSetComplex(worksheet.Cells[16, 2], null, "Value", new object[1] { Strings.Mid(expression, 1, 3) }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[16, 3], null, "Value", new object[1] { Strings.Mid(expression, 4, 3) }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[16, 4], null, "Value", new object[1] { Strings.Mid(expression, 7, 3) }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[17, 2], null, "Value", new object[1] { text }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[18, 2], null, "Value", new object[1] { text2 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[18, 3], null, "Value", new object[1] { text3 }, null, null, OptimisticSet: false, RValueBase: true);
		}
		num21 = decimal.Add(num21, d6);
		num25 = decimal.Add(num25, d7);
		num27 = decimal.Add(num27, d8);
		num29 = decimal.Add(num29, d9);
		d18 = decimal.Add(d18, d10);
		num4 = decimal.Add(num4, d13);
		num6 = decimal.Add(num6, d16);
		if (decimal.Compare(num6, 0m) > 0)
		{
			NewLateBinding.LateSetComplex(worksheet.Cells[27, 2], null, "Value", new object[1] { decimal.Subtract(num21, num31) }, null, null, OptimisticSet: false, RValueBase: true);
		}
		else
		{
			NewLateBinding.LateSetComplex(worksheet.Cells[27, 2], null, "Value", new object[1] { decimal.Subtract(decimal.Subtract(decimal.Subtract(num21, num4), d13), num31) }, null, null, OptimisticSet: false, RValueBase: true);
		}
		if (decimal.Compare(num6, num30) >= 0)
		{
			num6 = decimal.Subtract(num6, num30);
		}
		else
		{
			decimal.Subtract(num30, num6);
			num6 = 0m;
		}
		num33 = num4;
		if (decimal.Compare(num6, num4) >= 0)
		{
			NewLateBinding.LateSetComplex(worksheet.Cells[37, 2], null, "Value", new object[1] { decimal.Subtract(num6, num4) }, null, null, OptimisticSet: false, RValueBase: true);
			num33 = decimal.Subtract(num33, num4);
		}
		else
		{
			num33 = decimal.Subtract(num33, num6);
			NewLateBinding.LateSetComplex(worksheet.Cells[37, 2], null, "Value", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
		}
		if (decimal.Compare(num33, 0m) > 0)
		{
			if (decimal.Compare(num21, num33) >= 0)
			{
				NewLateBinding.LateSetComplex(worksheet.Cells[27, 2], null, "Value", new object[1] { decimal.Subtract(num21, num33) }, null, null, OptimisticSet: false, RValueBase: true);
				num33 = decimal.Subtract(num33, num33);
			}
			else
			{
				num33 = decimal.Subtract(num33, num21);
				NewLateBinding.LateSetComplex(worksheet.Cells[27, 2], null, "Value", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
			}
			if (decimal.Compare(num25, num33) >= 0)
			{
				NewLateBinding.LateSetComplex(worksheet.Cells[28, 2], null, "Value", new object[1] { decimal.Subtract(num25, num33) }, null, null, OptimisticSet: false, RValueBase: true);
				num33 = decimal.Subtract(num33, num33);
			}
			else
			{
				num33 = decimal.Subtract(num33, num25);
				NewLateBinding.LateSetComplex(worksheet.Cells[28, 2], null, "Value", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
			}
			if (decimal.Compare(num27, num33) >= 0)
			{
				NewLateBinding.LateSetComplex(worksheet.Cells[29, 2], null, "Value", new object[1] { decimal.Subtract(num27, num33) }, null, null, OptimisticSet: false, RValueBase: true);
				num33 = decimal.Subtract(num33, num33);
			}
			else
			{
				num33 = decimal.Subtract(num33, num27);
				NewLateBinding.LateSetComplex(worksheet.Cells[29, 2], null, "Value", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
			}
			if (decimal.Compare(num29, num33) >= 0)
			{
				NewLateBinding.LateSetComplex(worksheet.Cells[30, 2], null, "Value", new object[1] { decimal.Subtract(num29, num33) }, null, null, OptimisticSet: false, RValueBase: true);
				num33 = decimal.Subtract(num33, num33);
			}
			else
			{
				num33 = decimal.Subtract(num33, num29);
				NewLateBinding.LateSetComplex(worksheet.Cells[30, 2], null, "Value", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
			}
			if (decimal.Compare(num2, num33) >= 0)
			{
				NewLateBinding.LateSetComplex(worksheet.Cells[40, 2], null, "Value", new object[1] { decimal.Subtract(num2, num33) }, null, null, OptimisticSet: false, RValueBase: true);
				num33 = decimal.Subtract(num33, num33);
			}
			else
			{
				num33 = decimal.Subtract(num33, num2);
				NewLateBinding.LateSetComplex(worksheet.Cells[40, 2], null, "Value", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
			}
			NewLateBinding.LateSetComplex(worksheet.Cells[31, 2], null, "Value", new object[1] { d18 }, null, null, OptimisticSet: false, RValueBase: true);
			if (decimal.Compare(num33, 0m) > 0)
			{
				NewLateBinding.LateSetComplex(worksheet.Cells[37, 2], null, "Value", new object[1] { Operators.SubtractObject(NewLateBinding.LateGet(worksheet.Cells[37, 2], null, "Value", new object[0], null, null, null), num33) }, null, null, OptimisticSet: false, RValueBase: true);
			}
		}
		else
		{
			NewLateBinding.LateSetComplex(worksheet.Cells[27, 2], null, "Value", new object[1] { num21 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[28, 2], null, "Value", new object[1] { num25 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[29, 2], null, "Value", new object[1] { num27 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[30, 2], null, "Value", new object[1] { num29 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[31, 2], null, "Value", new object[1] { d18 }, null, null, OptimisticSet: false, RValueBase: true);
		}
		if (decimal.Compare(decGlobeOtherBenefitMax, 0m) > 0)
		{
			NewLateBinding.LateSetComplex(worksheet.Cells[32, 2], null, "Value", new object[1] { decGlobeOtherBenefitMax }, null, null, OptimisticSet: false, RValueBase: true);
		}
		else
		{
			NewLateBinding.LateSetComplex(worksheet.Cells[32, 2], null, "Value", new object[1] { decimal.Add(decimal.Add(decimal.Add(num, num13), num23), d11) }, null, null, OptimisticSet: false, RValueBase: true);
		}
		NewLateBinding.LateSetComplex(worksheet.Cells[33, 2], null, "Value", new object[1] { decimal.Add(decimal.Add(num3, num15), d12) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[34, 2], null, "Value", new object[1] { num4 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[35, 2], null, "Value", new object[1] { decimal.Add(decimal.Add(decimal.Add(num5, num16), num14), d14) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[36, 2], null, "Value", new object[1] { Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(NewLateBinding.LateGet(worksheet.Cells[27, 2], null, "Value", new object[0], null, null, null), NewLateBinding.LateGet(worksheet.Cells[28, 2], null, "Value", new object[0], null, null, null)), NewLateBinding.LateGet(worksheet.Cells[29, 2], null, "Value", new object[0], null, null, null)), NewLateBinding.LateGet(worksheet.Cells[30, 2], null, "Value", new object[0], null, null, null)), NewLateBinding.LateGet(worksheet.Cells[31, 2], null, "Value", new object[0], null, null, null)), NewLateBinding.LateGet(worksheet.Cells[32, 2], null, "Value", new object[0], null, null, null)), NewLateBinding.LateGet(worksheet.Cells[33, 2], null, "Value", new object[0], null, null, null)), NewLateBinding.LateGet(worksheet.Cells[34, 2], null, "Value", new object[0], null, null, null)), NewLateBinding.LateGet(worksheet.Cells[35, 2], null, "Value", new object[0], null, null, null)) }, null, null, OptimisticSet: false, RValueBase: true);
		if (Conversions.ToBoolean(Operators.NotObject(Operators.CompareObjectGreater(NewLateBinding.LateGet(worksheet.Cells[40, 2], null, "Value", new object[0], null, null, null), 0, TextCompare: false))))
		{
			NewLateBinding.LateSetComplex(worksheet.Cells[40, 2], null, "Value", new object[1] { num2 }, null, null, OptimisticSet: false, RValueBase: true);
		}
		NewLateBinding.LateSetComplex(worksheet.Cells[42, 2], null, "Value", new object[1] { decimal.Add(decimal.Add(num10, num20), d17) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[43, 2], null, "Value", new object[1] { decimal.Add(num8, num18) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[44, 2], null, "Value", new object[1] { decimal.Add(num7, num17) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[45, 2], null, "Value", new object[1] { decimal.Add(num9, num19) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[46, 2], null, "Value", new object[1] { decimal.Add(decimal.Add(decimal.Add(d, d2), decGlobeAlphaAddTOtherBenefit), d15) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[48, 2], null, "Value", new object[1] { decimal.Add(decimal.Add(num24, num26), num28) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[50, 2], null, "Value", new object[1] { Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(NewLateBinding.LateGet(worksheet.Cells[37, 2], null, "Value", new object[0], null, null, null), NewLateBinding.LateGet(worksheet.Cells[40, 2], null, "Value", new object[0], null, null, null)), NewLateBinding.LateGet(worksheet.Cells[42, 2], null, "Value", new object[0], null, null, null)), NewLateBinding.LateGet(worksheet.Cells[43, 2], null, "Value", new object[0], null, null, null)), NewLateBinding.LateGet(worksheet.Cells[44, 2], null, "Value", new object[0], null, null, null)), NewLateBinding.LateGet(worksheet.Cells[45, 2], null, "Value", new object[0], null, null, null)), NewLateBinding.LateGet(worksheet.Cells[46, 2], null, "Value", new object[0], null, null, null)), NewLateBinding.LateGet(worksheet.Cells[48, 2], null, "Value", new object[0], null, null, null)) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[19, 2], null, "Value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(worksheet.Cells[36, 2], null, "Value", new object[0], null, null, null), NewLateBinding.LateGet(worksheet.Cells[50, 2], null, "Value", new object[0], null, null, null)) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[20, 2], null, "Value", new object[1] { NewLateBinding.LateGet(worksheet.Cells[36, 2], null, "Value", new object[0], null, null, null) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[21, 2], null, "Value", new object[1] { NewLateBinding.LateGet(worksheet.Cells[50, 2], null, "Value", new object[0], null, null, null) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[22, 2], null, "Value", new object[1] { decimal.Add(decimal.Add(d3, d4), d5) }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[23, 2], null, "Value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(worksheet.Cells[21, 2], null, "Value", new object[0], null, null, null), NewLateBinding.LateGet(worksheet.Cells[22, 2], null, "Value", new object[0], null, null, null)) }, null, null, OptimisticSet: false, RValueBase: true);
		if (decimal.Compare(num11, decimal.Add(num12, num22)) >= 0)
		{
			NewLateBinding.LateSetComplex(worksheet.Cells[24, 2], null, "Value", new object[1] { num11 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[25, 2], null, "Value", new object[1] { decimal.Subtract(num11, num22) }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[25, 3], null, "Value", new object[1] { num22 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[26, 2], null, "Value", new object[1] { num11 }, null, null, OptimisticSet: false, RValueBase: true);
		}
		else if (decimal.Compare(num11, 0m) > 0)
		{
			NewLateBinding.LateSetComplex(worksheet.Cells[24, 2], null, "Value", new object[1] { num11 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[25, 2], null, "Value", new object[1] { decimal.Subtract(num11, num22) }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[25, 3], null, "Value", new object[1] { num22 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[26, 2], null, "Value", new object[1] { num11 }, null, null, OptimisticSet: false, RValueBase: true);
		}
		else
		{
			NewLateBinding.LateSetComplex(worksheet.Cells[24, 2], null, "Value", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[25, 2], null, "Value", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[25, 3], null, "Value", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[26, 2], null, "Value", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
		}
		NewLateBinding.LateSetComplex(worksheet.Cells[51, 2], null, "Value", new object[1] { text6 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[52, 2], null, "Value", new object[1] { text11 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[53, 2], null, "Value", new object[1] { text6 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(worksheet.Cells[54, 2], null, "Value", new object[1] { text11 }, null, null, OptimisticSet: false, RValueBase: true);
		if (Operators.ConditionalCompareObjectLessEqual(NewLateBinding.LateGet(worksheet.Cells[37, 2], null, "Value", new object[0], null, null, null), 250000, TextCompare: false))
		{
			NewLateBinding.LateSetComplex(worksheet.Cells[27, 2], null, "Value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(worksheet.Cells[27, 2], null, "Value", new object[0], null, null, null), NewLateBinding.LateGet(worksheet.Cells[37, 2], null, "Value", new object[0], null, null, null)) }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(worksheet.Cells[37, 2], null, "Value", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
		}
		workbook.Save();
		workbook.Close(RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value));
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
			DataRow[] array2 = dataTable.Select("employee_code = " + Conversions.ToString(intEmployeeCode) + " And payroll_type <> 'D'");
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
			if (decimal.Compare(num61, 0m) > 0)
			{
				decGlobeAlphaMinisDeMinimis = num61;
			}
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
			sqlCommand.CommandText = "SELECT TOP 1 max_share_ee, max_share FROM Table_Pagibig WHERE [date] <='" + Conversions.ToString(datEndCoverage) + "' ORDER BY [date] DESC";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				num64 = Conversions.ToDecimal(sqlDataReader.GetValue(0));
				Conversions.ToDecimal(sqlDataReader.GetValue(1));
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
		if (Operators.CompareString(strComputeMode, "ANNUAL", TextCompare: false) == 0)
		{
			num21 = decimal.Add(num21, num);
			num33 = decimal.Add(num33, num15);
			num31 = decimal.Add(num31, num13);
			num41 = decimal.Add(num41, num50);
			num42 = decimal.Add(num42, num51);
			num43 = decimal.Add(num43, num54);
			decimal num65 = 0m;
			decimal d = 0m;
			decimal d2 = 0m;
			decimal d3 = 0m;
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
				num65 = Conversions.ToDecimal(sqlDataReader.GetValue(5));
				Conversions.ToDecimal(sqlDataReader.GetValue(6));
				Conversions.ToDecimal(sqlDataReader.GetValue(7));
				Conversions.ToDecimal(sqlDataReader.GetValue(8));
				d = Conversions.ToDecimal(sqlDataReader.GetValue(9));
				d2 = Conversions.ToDecimal(sqlDataReader.GetValue(10));
				d3 = Conversions.ToDecimal(sqlDataReader.GetValue(11));
				num66 = Conversions.ToDecimal(sqlDataReader.GetValue(12));
			}
			sqlDataReader.Close();
			decimal d4 = 0m;
			decimal d5 = 0m;
			decimal d6 = 0m;
			decimal d7 = 0m;
			decimal d8 = 0m;
			decimal d9 = 0m;
			decimal d10 = 0m;
			sqlCommand.CommandText = "SELECT SUM(nt_basic_salary) AS nt_basic_salary, SUM(nt_holiday) AS nt_holiday, SUM(nt_ot) AS nt_ot, SUM(nt_nd) AS nt_nd, SUM(nt_hazard) AS nt_hazard, SUM(nt_other_benefit) AS nt_other_benefit, SUM(nt_de_minimis) AS nt_de_minimis, SUM(nt_contribution) AS nt_contribution, SUM(nt_other_compensation) AS nt_other_compensation, SUM(t_other_benefit) AS t_other_benefit, SUM(t_basic_salary) AS t_basic_salary, SUM(t_other_compensation) AS t_other_compensation, SUM(tax_withheld) AS tax_withheld FROM Current_Employment WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + " AND period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear) + " AND period_month <= " + Conversions.ToString(intGlobeWithinCurrentEndPeriodMonth) + " GROUP BY employee_code";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				d4 = Conversions.ToDecimal(sqlDataReader.GetValue(0));
				Conversions.ToDecimal(sqlDataReader.GetValue(1));
				Conversions.ToDecimal(sqlDataReader.GetValue(2));
				Conversions.ToDecimal(sqlDataReader.GetValue(3));
				Conversions.ToDecimal(sqlDataReader.GetValue(4));
				d5 = Conversions.ToDecimal(sqlDataReader.GetValue(5));
				Conversions.ToDecimal(sqlDataReader.GetValue(6));
				d6 = Conversions.ToDecimal(sqlDataReader.GetValue(7));
				Conversions.ToDecimal(sqlDataReader.GetValue(8));
				d7 = Conversions.ToDecimal(sqlDataReader.GetValue(9));
				d8 = Conversions.ToDecimal(sqlDataReader.GetValue(10));
				d9 = Conversions.ToDecimal(sqlDataReader.GetValue(11));
				d10 = Conversions.ToDecimal(sqlDataReader.GetValue(12));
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
				num45 = Conversions.ToDecimal(Strings.Format(decimal.Divide(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num, num2), num39), num40), d4), d8), ComputeLeaveWithPayBasic(intEmployeeCode, datBeginCoverage, datEndCoverage)), 12m), "#,##0.00"));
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
			num23 = decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num23, num7), num35), num36), num45), num48), decimal.Subtract(decimal.Subtract(decimal.Add(num25, num26), num27), num28)), decimal.Subtract(decimal.Subtract(decimal.Add(num3, num4), num5), num6));
			decimal num72 = 0m;
			sqlCommand.CommandText = "SELECT max_other_benefit, max_health_insurance FROM Table_Annual_Tax WHERE Table_Annual_Tax.[date] <='" + Conversions.ToString(datEndCoverage) + "' ORDER BY Table_Annual_Tax.[date] DESC";
			sqlDataReader = sqlCommand.ExecuteReader();
			num72 = ((!sqlDataReader.Read()) ? 0m : Conversions.ToDecimal(sqlDataReader.GetValue(0)));
			sqlDataReader.Close();
			num23 = decimal.Add(num23, num65);
			num23 = decimal.Add(num23, d5);
			num23 = decimal.Add(num23, num59);
			if (decimal.Compare(num23, num72) > 0)
			{
				if (blnGlobeTaxDue)
				{
					decGlobeAlphaAddTOtherBenefit = decimal.Subtract(num23, num72);
					decGlobeOtherBenefitMax = decimal.Subtract(num72, num65);
				}
				num31 = decimal.Add(num31, decimal.Subtract(num23, num72));
				num23 = num72;
				if (decimal.Compare(num65, num72) == 0)
				{
					num46 = 0m;
				}
			}
			else
			{
				decGlobeAlphaPlus13thDeMinimis = num61;
			}
			num57 = decimal.Subtract(decimal.Subtract(decimal.Subtract(decimal.Add(decimal.Add(decimal.Add(num21, num33), num31), num35), num41), num42), num43);
			num57 = decimal.Add(decimal.Add(decimal.Add(num57, d), d2), d3);
			num57 = decimal.Add(decimal.Add(decimal.Add(num57, d7), d8), d9);
			num57 = decimal.Subtract(decimal.Subtract(num57, num29), num30);
			num57 = decimal.Subtract(num57, d6);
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
			if (blnGlobeTaxDue)
			{
				num58 = num58;
			}
			else
			{
				num58 = decimal.Subtract(num58, num44);
				num58 = decimal.Subtract(num58, decimal.Subtract(decimal.Add(num66, d10), decGlobeClaimTaxWithheld));
				decGlobeClaimTaxWithheld = decimal.Add(decimal.Add(decGlobeClaimTaxWithheld, num66), d10);
			}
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
			dataRow["trip_code"] = 0;
			dataRow["trip_name"] = 0;
			dataRow["trip_type_code"] = 0;
			dataRow["trip_type_name"] = 0;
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
			dataRow["trip_code"] = 0;
			dataRow["trip_name"] = 0;
			dataRow["trip_type_code"] = 0;
			dataRow["trip_type_name"] = 0;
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
				dataRow["trip_code"] = 0;
				dataRow["trip_name"] = 0;
				dataRow["trip_type_code"] = 0;
				dataRow["trip_type_name"] = 0;
				dataTable.Rows.Add(dataRow);
				num75 = checked(num75 + 1);
				continue;
			}
			modMessages.ItemInError();
			break;
		}
		while (num75 <= 3);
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
									dataRow["hour_tardiness"] = num6;
									dataRow["hour_undertime"] = num7;
									dataRow["remark"] = "";
									dataRow["amount"] = num2;
									dataRow["mwe_amount"] = num3;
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
						d3 = Conversions.ToDecimal(sqlDataReader.GetValue(3));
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

	public void ChanceEmployeeCalendarEndPost()
	{
		_ = new object[1];
		DateTime dateTime = new DateTime(Convert.ToInt32(nudOtherYear.Value), 1, 1);
		DateTime dateTime2 = new DateTime(Convert.ToInt32(nudOtherYear.Value), 12, 31);
		DataRow[] array = myAlphalistDSGrid.Tables["EmployeeCalendar"].Select("");
		foreach (DataRow dataRow in array)
		{
			if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(dataRow["from_date"], datGlobeBeginCalendarYear, TextCompare: false), Operators.CompareObjectEqual(dataRow["to_date"], datGlobeEndCalendarYear, TextCompare: false))))
			{
				dataRow["from_date"] = new DateTime(Convert.ToInt32(nudOtherYear.Value), 1, 1);
				dataRow["to_date"] = new DateTime(Convert.ToInt32(nudOtherYear.Value), 12, 31);
			}
			else if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(dataRow["from_date"], datGlobeBeginCalendarYear, TextCompare: false), Operators.CompareObjectLess(dataRow["from_date"], dateTime, TextCompare: false))))
			{
				dataRow["from_date"] = new DateTime(Convert.ToInt32(nudOtherYear.Value), 1, 1);
			}
			else if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(dataRow["to_date"], datGlobeEndCalendarYear, TextCompare: false), Operators.CompareObjectGreater(dataRow["to_date"], dateTime2, TextCompare: false))))
			{
				dataRow["to_date"] = new DateTime(Convert.ToInt32(nudOtherYear.Value), 12, 31);
			}
		}
	}

	public void GetEmployeeCalendar()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		int num = 0;
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		int num2 = 0;
		int num3 = 0;
		decimal num4 = 0m;
		decimal num5 = 0m;
		string text5 = "";
		string value = "";
		string text6 = "";
		string value2 = "";
		string text7 = "";
		string text8 = "";
		object[] array = new object[1];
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
		sqlCommand.CommandText = "SELECT Employee_Employment.employee_code, Employee_Employment.start_date, Employee_Employment.end_date, Employee.last_name, Employee.first_name, Employee.middle_name, Employee.suffix, Employee_Employment.reason_separation, '' AS nationality, (SELECT TOP 1 salary_source FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee_Employment.employee_code AND Employee_Salary_Rate.[date] <= Employee_Employment.end_date  ORDER BY [date] DESC) AS salary_source  FROM Employee INNER JOIN Employee_Employment ON Employee.code = Employee_Employment.employee_code WHERE status = 'O' AND '" + Conversions.ToString(dateTime) + "' <= end_date AND '" + Conversions.ToString(dateTime2) + "' >= [start_date] ORDER BY employee_code, [start_date]";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		checked
		{
			DataTable dataTable;
			if (sqlDataReader.Read())
			{
				num = Conversions.ToInteger(sqlDataReader.GetValue(0));
				DateTime dateTime3 = Conversions.ToDate(sqlDataReader.GetValue(1));
				DateTime dateTime4 = Conversions.ToDate(sqlDataReader.GetValue(2));
				text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3)));
				text2 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4)));
				text3 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5)));
				text4 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(6)));
				text6 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(7)));
				text7 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(8)));
				text8 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(9)));
				do
				{
					if (Operators.ConditionalCompareObjectNotEqual(num, sqlDataReader.GetValue(0), TextCompare: false))
					{
						if (DateTime.Compare(dateTime3, dateTime) < 0)
						{
							dateTime3 = dateTime;
						}
						dataTable = myAlphalistDSGrid.Tables["EmployeeCalendar"];
						array[0] = num;
						DataRow dataRow = dataTable.Rows.Find(array);
						if (dataRow == null)
						{
							dataRow = dataTable.NewRow();
							dataRow["code"] = num;
							dataRow["from_date"] = dateTime3;
							dataRow["to_date"] = dateTime4;
							dataRow["last_name"] = text;
							dataRow["first_name"] = text2;
							dataRow["middle_name"] = text3;
							dataRow["suffix"] = text4;
							dataRow["eemr"] = 0;
							dataRow["salary"] = 0;
							dataRow["salary_type"] = "";
							dataRow["mwe"] = "";
							if (DateTime.Compare(dateTime4, dateTime2) < 0)
							{
								dataRow["separated"] = "Y";
							}
							else
							{
								dataRow["separated"] = "N";
							}
							dataRow["previous_employment"] = "";
							dataRow["nationality"] = text7;
							dataRow["reason_separation"] = text6;
							dataRow["employment_status"] = "";
							dataRow["salary_source"] = text8;
							dataRow["ref_code"] = 0;
							dataTable.Rows.Add(dataRow);
						}
						num2 = 0;
						num = Conversions.ToInteger(sqlDataReader.GetValue(0));
						dateTime3 = Conversions.ToDate(sqlDataReader.GetValue(1));
						text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3)));
						text2 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4)));
						text3 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5)));
						text4 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(6)));
						text6 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(7)));
						text7 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(8)));
						text8 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(9)));
					}
					dateTime4 = ((DateTime.Compare(Conversions.ToDate(sqlDataReader.GetValue(2)), dateTime2) <= 0) ? Conversions.ToDate(sqlDataReader.GetValue(2)) : dateTime2);
					num2++;
				}
				while (sqlDataReader.Read());
				if (num2 >= 1)
				{
					if (DateTime.Compare(dateTime3, dateTime) < 0)
					{
						dateTime3 = dateTime;
					}
					dataTable = myAlphalistDSGrid.Tables["EmployeeCalendar"];
					array[0] = num;
					DataRow dataRow = dataTable.Rows.Find(array);
					if (dataRow == null)
					{
						dataRow = dataTable.NewRow();
						dataRow["code"] = num;
						dataRow["from_date"] = dateTime3;
						dataRow["to_date"] = dateTime4;
						dataRow["last_name"] = text;
						dataRow["first_name"] = text2;
						dataRow["middle_name"] = text3;
						dataRow["suffix"] = text4;
						dataRow["eemr"] = 0;
						dataRow["salary"] = 0;
						dataRow["salary_type"] = "";
						dataRow["mwe"] = "";
						if (DateTime.Compare(dateTime4, dateTime2) < 0)
						{
							dataRow["separated"] = "Y";
						}
						else
						{
							dataRow["separated"] = "N";
						}
						dataRow["previous_employment"] = "";
						dataRow["nationality"] = text7;
						dataRow["reason_separation"] = text6;
						dataRow["employment_status"] = "";
						dataRow["salary_source"] = text8;
						dataRow["ref_code"] = 0;
						dataTable.Rows.Add(dataRow);
					}
				}
			}
			sqlDataReader.Close();
			dataTable = myAlphalistDSGrid.Tables["EmployeeCalendar"];
			DataRow[] array2 = dataTable.Select("");
			foreach (DataRow dataRow in array2)
			{
				num4 = 0m;
				num5 = 0m;
				text5 = "";
				sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT eemr, salary, [type], region, status FROM Employee_Salary_Rate WHERE employee_code = ", dataRow["code"]), " AND [date] <= '"), dateTime2), "' ORDER BY [date] desc"));
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					num4 = Conversions.ToDecimal(sqlDataReader.GetValue(0));
					num5 = Conversions.ToDecimal(sqlDataReader.GetValue(1));
					text5 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2)));
					value = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3)));
					value2 = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4)));
				}
				sqlDataReader.Close();
				if (Operators.CompareString(text5, "", TextCompare: false) != 0)
				{
					dataRow["EEMR"] = num4;
					dataRow["salary"] = num5;
					dataRow["salary_type"] = text5;
					dataRow["region"] = value;
					dataRow["employment_status"] = value2;
				}
			}
			DataRow[] array3 = dataTable.Select("");
			foreach (DataRow dataRow in array3)
			{
				num3 = 0;
				sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT [date], mwe FROM Employee_Salary_Rate WHERE employee_code = ", dataRow["code"]), " AND [date] <= '"), dateTime2), "' ORDER BY [date] desc"));
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					do
					{
						if (Operators.ConditionalCompareObjectEqual(sqlDataReader.GetValue(1), "N", TextCompare: false))
						{
							num3++;
						}
					}
					while (!Operators.ConditionalCompareObjectLessEqual(sqlDataReader.GetValue(0), dateTime, TextCompare: false) && sqlDataReader.Read());
				}
				sqlDataReader.Close();
				if (num3 > 0)
				{
					dataRow["mwe"] = "N";
				}
				else
				{
					dataRow["mwe"] = "Y";
				}
			}
			DataRow[] array4 = dataTable.Select("");
			foreach (DataRow dataRow in array4)
			{
				num3 = 0;
				sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT ref_code FROM Payroll WHERE employee_code = ", dataRow["code"]), " AND period_month = "), intGlobeSelectedPeriodMonth), " AND period_year = "), intGlobeSelectedPeriodYear));
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					dataRow["ref_code"] = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0));
				}
				else
				{
					dataRow["ref_code"] = 0;
				}
				sqlDataReader.Close();
			}
			DataRow[] array5 = dataTable.Select("");
			foreach (DataRow dataRow in array5)
			{
				num3 = 0;
				sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT employee_code, SUM(t_13th_month) AS t_13th_month, SUM (t_basic_salary) AS t_basic_salary, SUM(t_other_compensation) AS t_other_compensation FROM Previous_Employment WHERE employee_code = ", dataRow["code"]), " AND period_year = "), intGlobeSelectedPeriodYear), " GROUP BY employee_code"));
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					dataRow["previous_employment"] = "Y";
					if (Operators.ConditionalCompareObjectGreater(Operators.AddObject(Operators.AddObject(sqlDataReader.GetValue(1), sqlDataReader.GetValue(2)), sqlDataReader.GetValue(3)), 0, TextCompare: false))
					{
						dataRow["mwe"] = "N";
					}
				}
				else
				{
					dataRow["previous_employment"] = "N";
				}
				sqlDataReader.Close();
			}
			DataRow[] array6 = dataTable.Select("mwe = 'Y'");
			foreach (DataRow dataRow in array6)
			{
				sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT SUM(Payroll_Other_Form_Compensation.amount) AS amount FROM Payroll INNER JOIN Payroll_Other_Form_Compensation ON Payroll.ref_code = Payroll_Other_Form_Compensation.ref_code WHERE from_date BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "' AND employee_code = ", dataRow["code"]), " GROUP BY employee_code"));
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read() && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0))) && Operators.ConditionalCompareObjectGreater(sqlDataReader.GetValue(0), 0, TextCompare: false))
				{
					dataRow["mwe"] = "N";
				}
				sqlDataReader.Close();
			}
			sqlConnection.Close();
			grdEmployee.DataSource = myMonthDSGrid;
			if (grdEmployee.RowCount > 0)
			{
				blnPass = true;
			}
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
		bool flag = false;
		bool blnGettingAnnual = false;
		bool flag2 = false;
		decimal num = 0m;
		int num2 = 0;
		int num3 = 0;
		blnPass = true;
		if (optFile2316.Checked | optFile23162018.Checked | optFile23162021.Checked)
		{
			if (!modFileProperty.IsExistPath(txtFilePath.Text.Trim()))
			{
				modMessages.BlankError("FOLDER PATH");
				blnPass = false;
			}
			else if (modFileProperty.IsExistFilename(txtFilePath.Text.Trim()))
			{
				modMessages.FileExistFolderError();
				blnPass = false;
			}
		}
		else if ((optFileDAT.Checked | optFileDAT2021.Checked | optFileDAT72.Checked) && Operators.CompareString(txtFilePath.Text, "", TextCompare: false) == 0)
		{
			modMessages.BlankError("FILE PATH");
			blnPass = false;
		}
		if (!blnPass)
		{
			return;
		}
		Enabled = false;
		MonthGridDelete();
		MonthFill(0.0);
		AlphaListGridDelete();
		AlphalistFill(0.0);
		intGlobeAlphaSelectedYear = Convert.ToInt32(nudOtherYear.Value);
		GetEmployeeCalendar();
		sqlCommand.Connection = sqlConnection;
		if (intGlobeSelectedPeriodMonth == 12)
		{
			flag2 = true;
		}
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
		DataTable dataTable = myAlphalistDSGrid.Tables["EmployeeCalendar"];
		string[] array = new string[6] { "separated = 'Y'", "separated = 'N' AND previous_employment = 'N' AND mwe = 'N'", "separated = 'N' AND previous_employment = 'Y' AND mwe = 'N'", "separated = 'N' AND mwe = 'Y'", "mwe = 'N'", "mwe = 'Y'" };
		int num4 = 0;
		int num5 = 0;
		if (optFileDAT.Checked | optPaperAnnexF.Checked | optPD851.Checked)
		{
			num4 = 0;
			num5 = 3;
		}
		else if (optPaper2316List.Checked)
		{
			num4 = 2;
			num5 = 1;
		}
		else if (optFileDAT2021.Checked | optFileDAT72.Checked)
		{
			num4 = 4;
			num5 = 5;
		}
		else if (opt71.Checked)
		{
			num4 = 0;
			num5 = 0;
		}
		else if (opt73.Checked)
		{
			num4 = 1;
			num5 = 1;
		}
		else if (opt74.Checked)
		{
			num4 = 2;
			num5 = 2;
		}
		else if (opt75.Checked)
		{
			num4 = 3;
			num5 = 3;
		}
		else if (optSchedule1.Checked)
		{
			num4 = 4;
			num5 = 4;
		}
		else if (optSchedule2.Checked)
		{
			num4 = 5;
			num5 = 5;
		}
		int num6 = num4;
		int num7 = num5;
		checked
		{
			for (int i = num6; i <= num7; i++)
			{
				DataRow[] array2 = dataTable.Select(array[i]);
				pnlProgressBar.Visible = true;
				prbProgress.Minimum = 0;
				prbProgress.Value = 0;
				prbProgress.Maximum = array2.Length;
				DataRow[] array3 = array2;
				foreach (DataRow dataRow in array3)
				{
					string strName = Strings.Trim(Strings.Trim(Conversions.ToString(dataRow["last_name"])) + ", " + Strings.Trim(Conversions.ToString(dataRow["first_name"])) + " " + Strings.Trim(Conversions.ToString(dataRow["middle_name"])) + " " + Strings.Trim(Conversions.ToString(dataRow["suffix"])));
					blnGlobeTaxDue = false;
					decGlobeAlphaAddTOtherBenefit = 0m;
					decGlobeOtherBenefitMax = 0m;
					decGlobeAlphaMinisDeMinimis = 0m;
					decGlobeAlphaPlus13thDeMinimis = 0m;
					flag = false;
					decGlobePrintedFor13thMonth = 0m;
					intGlobeAnnualEmployeeEmploymentCalendarYearDays = 0;
					decGlobeClaimTaxWithheld = 0m;
					decGlobePrintedForSIL = 0m;
					intGlobeAnnualEmployeeEmploymentEndCalendarYearDays = 0;
					CheckEmploymentStatus(Conversions.ToInteger(dataRow["code"]), datGlobeBeginSelection, datGlobeEndSelection, ref flag, ref datGlobeEmploymentStart, ref datGlobeEmploymentEnd, ref strGlobeEmploymentBenefit, ref decGlobeEmploymentAmount);
					intGlobeAnnualCurrentEndPeriodMonth = intGlobeWithinCurrentEndPeriodMonth;
					ComputePayrollOther(Conversions.ToDouble(dataRow["ref_code"]), Conversions.ToInteger(dataRow["code"]), strName, datGlobeBeginSelection, datGlobeEndSelection, "MONTH", "YES");
					if (flag && !((Operators.CompareString(strGlobeEmploymentBenefit, "", TextCompare: false) == 0) | (Operators.CompareString(strGlobeEmploymentBenefit, "N", TextCompare: false) == 0)))
					{
						ComputeEmploymentSeparationBenefit(Conversions.ToDouble(dataRow["ref_code"]), Conversions.ToInteger(dataRow["code"]), strName, datGlobeBeginSelection, datGlobeEndSelection, "MONTH");
					}
					ComputePayroll(Conversions.ToDouble(dataRow["ref_code"]), Conversions.ToInteger(dataRow["code"]), strName, datGlobeBeginSelection, datGlobeEndSelection, "MONTH");
					ComputeIncludeBasicSalary(Conversions.ToDouble(dataRow["ref_code"]), Conversions.ToInteger(dataRow["code"]), strName, datGlobeBeginSelection, datGlobeEndSelection, "MONTH");
					ComputeHiddenBenefit(Conversions.ToDouble(dataRow["ref_code"]), Conversions.ToInteger(dataRow["code"]), strName, datGlobeBeginSelection, datGlobeEndSelection);
					if (Operators.CompareString(strTripFeatureON, "Y", TextCompare: false) == 0)
					{
						ComputeTrip(Conversions.ToDouble(dataRow["ref_code"]), Conversions.ToInteger(dataRow["code"]), strName, datGlobeBeginSelection, datGlobeEndSelection, "MONTH");
					}
					if (flag | flag2)
					{
						sqlConnection.Open();
						sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, Payroll.ref_code, from_date, compute_pagibig, compute_philhealth, compute_SSS, compute_tax FROM Payroll INNER JOIN Employee ON Payroll.employee_code = Employee.code WHERE employee_code = ", dataRow["code"]), " AND period_month >= 1 AND period_month <= "), intGlobeSelectedPeriodMonth - 1), " AND period_year = "), intGlobeSelectedPeriodYear), " ORDER BY period_month"));
						SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
						if (sqlDataReader.Read())
						{
							do
							{
								strName = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5))));
								DateTime dateTime3 = Conversions.ToDate(sqlDataReader.GetValue(11));
								DateTime dateTime4 = dateTime3.AddMonths(1).AddDays(-1.0);
								ComputePayrollOther(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, dateTime3, dateTime4, "ANNUAL", "YES");
								CheckEmploymentStatus(Conversions.ToInteger(sqlDataReader.GetValue(0)), dateTime3, dateTime4, ref blnGettingAnnual, ref datGlobeEmploymentStart, ref datGlobeEmploymentEnd, ref strGlobeEmploymentBenefit, ref decGlobeEmploymentAmount);
								if (blnGettingAnnual && !((Operators.CompareString(strGlobeEmploymentBenefit, "", TextCompare: false) == 0) | (Operators.CompareString(strGlobeEmploymentBenefit, "N", TextCompare: false) == 0)))
								{
									ComputeEmploymentSeparationBenefit(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, dateTime3, dateTime4, "ANNUAL");
								}
								ComputePayroll(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, dateTime3, dateTime4, "ANNUAL");
								ComputeIncludeBasicSalary(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, dateTime3, dateTime4, "ANNUAL");
								ComputeHiddenBenefit(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, dateTime3, dateTime4);
								if (Operators.CompareString(strTripFeatureON, "Y", TextCompare: false) == 0)
								{
									ComputeTrip(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, dateTime3, dateTime4, "ANNUAL");
								}
								if (blnGettingAnnual)
								{
									ComputeDeduction(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, dateTime3, dateTime4, "ANNUAL", "ANNUAL");
								}
								else
								{
									ComputeDeduction(Conversions.ToDouble(sqlDataReader.GetValue(10)), Conversions.ToInteger(sqlDataReader.GetValue(0)), strName, dateTime3, dateTime4, "ANNUAL", "MONTH");
								}
							}
							while (sqlDataReader.Read());
						}
						sqlDataReader.Close();
						sqlConnection.Close();
						if ((intGlobeAnnualCurrentEndPeriodMonth < 12) & (intGlobeSelectedPeriodMonth == 12))
						{
							intGlobeWithinCurrentEndPeriodMonth = 12;
						}
						else
						{
							intGlobeWithinCurrentEndPeriodMonth = intGlobeAnnualCurrentEndPeriodMonth;
						}
						blnGlobeTaxDue = true;
						ComputeDeduction(Conversions.ToDouble(dataRow["ref_code"]), Conversions.ToInteger(dataRow["code"]), strName, datGlobeBeginSelection, datGlobeEndSelection, "MONTH", "ANNUAL");
					}
					else
					{
						ComputeDeduction(Conversions.ToDouble(dataRow["ref_code"]), Conversions.ToInteger(dataRow["code"]), strName, datGlobeBeginSelection, datGlobeEndSelection, "MONTH", "MONTH");
					}
					if (Operators.CompareString(strCompanyPeriodSchedule, "I", TextCompare: false) == 0)
					{
						ChanceEmployeeCalendarEndPost();
					}
					if (optPaper.Checked)
					{
						if (opt71.Checked)
						{
							ComputeAlphalist(Conversions.ToInteger(dataRow["code"]), "7.1");
						}
						else if (opt73.Checked)
						{
							ComputeAlphalist(Conversions.ToInteger(dataRow["code"]), "7.3");
						}
						else if (opt74.Checked)
						{
							ComputeAlphalist(Conversions.ToInteger(dataRow["code"]), "7.4");
						}
						else if (opt75.Checked)
						{
							ComputeAlphalist(Conversions.ToInteger(dataRow["code"]), "7.5");
						}
						else if (optSchedule1.Checked)
						{
							ComputeAlphalist2021(Conversions.ToInteger(dataRow["code"]), "1");
						}
						else if (optSchedule2.Checked)
						{
							ComputeAlphalist2021(Conversions.ToInteger(dataRow["code"]), "2");
						}
					}
					else if (optFileDAT.Checked | optPaperAnnexF.Checked | optPD851.Checked)
					{
						switch (i)
						{
						case 0:
							ComputeAlphalist(Conversions.ToInteger(dataRow["code"]), "7.1");
							break;
						case 1:
							ComputeAlphalist(Conversions.ToInteger(dataRow["code"]), "7.3");
							break;
						case 2:
							ComputeAlphalist(Conversions.ToInteger(dataRow["code"]), "7.4");
							break;
						case 3:
							ComputeAlphalist(Conversions.ToInteger(dataRow["code"]), "7.5");
							break;
						}
					}
					else if (!optPaper2316List.Checked)
					{
						if (optFileDAT2021.Checked | optFileDAT72.Checked)
						{
							switch (i)
							{
							case 4:
								ComputeAlphalist2021(Conversions.ToInteger(dataRow["code"]), "1");
								break;
							case 5:
								ComputeAlphalist2021(Conversions.ToInteger(dataRow["code"]), "2");
								break;
							}
						}
						else if (optFile2316.Checked)
						{
							if (opt71.Checked)
							{
								Compute2316(Conversions.ToInteger(dataRow["code"]), "7.1", Conversions.ToDate(dataRow["from_date"]), Conversions.ToDate(dataRow["to_date"]));
							}
							else if (opt73.Checked)
							{
								Compute2316(Conversions.ToInteger(dataRow["code"]), "7.3", Conversions.ToDate(dataRow["from_date"]), Conversions.ToDate(dataRow["to_date"]));
							}
							else if (opt74.Checked)
							{
								Compute2316(Conversions.ToInteger(dataRow["code"]), "7.4", Conversions.ToDate(dataRow["from_date"]), Conversions.ToDate(dataRow["to_date"]));
							}
							else if (opt75.Checked)
							{
								Compute2316(Conversions.ToInteger(dataRow["code"]), "7.5", Conversions.ToDate(dataRow["from_date"]), Conversions.ToDate(dataRow["to_date"]));
							}
						}
						else if (optFile23162018.Checked)
						{
							if (opt71.Checked)
							{
								Compute23162018(Conversions.ToInteger(dataRow["code"]), "7.1", Conversions.ToDate(dataRow["from_date"]), Conversions.ToDate(dataRow["to_date"]), "2316 2018");
							}
							else if (opt73.Checked)
							{
								Compute23162018(Conversions.ToInteger(dataRow["code"]), "7.3", Conversions.ToDate(dataRow["from_date"]), Conversions.ToDate(dataRow["to_date"]), "2316 2018");
							}
							else if (opt74.Checked)
							{
								Compute23162018(Conversions.ToInteger(dataRow["code"]), "7.4", Conversions.ToDate(dataRow["from_date"]), Conversions.ToDate(dataRow["to_date"]), "2316 2018");
							}
							else if (opt75.Checked)
							{
								Compute23162018(Conversions.ToInteger(dataRow["code"]), "7.5", Conversions.ToDate(dataRow["from_date"]), Conversions.ToDate(dataRow["to_date"]), "2316 2018");
							}
							else if (optSchedule1.Checked)
							{
								Compute23162018(Conversions.ToInteger(dataRow["code"]), "1", Conversions.ToDate(dataRow["from_date"]), Conversions.ToDate(dataRow["to_date"]), "2316 2018");
							}
							else if (optSchedule2.Checked)
							{
								Compute23162018(Conversions.ToInteger(dataRow["code"]), "2", Conversions.ToDate(dataRow["from_date"]), Conversions.ToDate(dataRow["to_date"]), "2316 2018");
							}
						}
						else if (optFile23162021.Checked)
						{
							if (opt71.Checked)
							{
								Compute23162018(Conversions.ToInteger(dataRow["code"]), "7.1", Conversions.ToDate(dataRow["from_date"]), Conversions.ToDate(dataRow["to_date"]), "2316 2021");
							}
							else if (opt73.Checked)
							{
								Compute23162018(Conversions.ToInteger(dataRow["code"]), "7.3", Conversions.ToDate(dataRow["from_date"]), Conversions.ToDate(dataRow["to_date"]), "2316 2021");
							}
							else if (opt74.Checked)
							{
								Compute23162018(Conversions.ToInteger(dataRow["code"]), "7.4", Conversions.ToDate(dataRow["from_date"]), Conversions.ToDate(dataRow["to_date"]), "2316 2021");
							}
							else if (opt75.Checked)
							{
								Compute23162018(Conversions.ToInteger(dataRow["code"]), "7.5", Conversions.ToDate(dataRow["from_date"]), Conversions.ToDate(dataRow["to_date"]), "2316 2021");
							}
							else if (optSchedule1.Checked)
							{
								Compute23162018(Conversions.ToInteger(dataRow["code"]), "1", Conversions.ToDate(dataRow["from_date"]), Conversions.ToDate(dataRow["to_date"]), "2316 2021");
							}
							else if (optSchedule2.Checked)
							{
								Compute23162018(Conversions.ToInteger(dataRow["code"]), "2", Conversions.ToDate(dataRow["from_date"]), Conversions.ToDate(dataRow["to_date"]), "2316 2021");
							}
						}
					}
					prbProgress.Value += 1;
				}
				pnlProgressBar.Visible = false;
			}
			if (optFileDAT.Checked)
			{
				ComputeFile();
				modMessages.DoneFileInfo();
				Enabled = true;
				return;
			}
			if (optFileDAT2021.Checked)
			{
				ComputeFile2021();
				modMessages.DoneFileInfo();
				Enabled = true;
				return;
			}
			if (optFileDAT72.Checked)
			{
				ComputeFile202172();
				modMessages.DoneFileInfo();
				Enabled = true;
				return;
			}
			if (optFile2316.Checked | optFile23162018.Checked | optFile23162021.Checked)
			{
				modMessages.DoneFileInfo();
				Enabled = true;
				return;
			}
			if (optPD851.Checked)
			{
				string[] array4 = new string[4] { "1", "3", "4", "5" };
				int num8 = 0;
				do
				{
					dataTable = myAlphalistDSGrid.Tables["RPAlphalist7" + array4[num8]];
					DataRow[] array2 = dataTable.Select("");
					DataRow[] array5 = array2;
					foreach (DataRow dataRow in array5)
					{
						if (Operators.ConditionalCompareObjectGreater(dataRow["PD13THMonth"], 0, TextCompare: false))
						{
							num2++;
						}
						if (num8 > 0)
						{
							num3++;
						}
						num = new decimal(Convert.ToDouble(num) + Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["PD13THMonth"]), "####.00")));
					}
					num8++;
				}
				while (num8 <= 3);
			}
			if (blnPass)
			{
				frmRPViewerReport2.strReportForm = "frmRPAlphalist";
				DateTime dateTime5 = new DateTime(Convert.ToInt32(nudOtherYear.Value), 12, 31);
				frmRPViewerReport2.strReportSubTitle = "AS OF " + Strings.UCase(Strings.Format(dateTime5, "MMMM dd, yyyy"));
				frmRPViewerReport2.myPublicDS = myAlphalistDSGrid;
				frmRPViewerReport2.strFormType = "REPORT";
				if (optPaperAnnexF.Checked)
				{
					frmRPViewerReport2.strReportTable = "Employee";
					frmRPViewerReport2.strReportType = "Annex";
				}
				else if (optPaper2316List.Checked)
				{
					frmRPViewerReport2.strReportTable = "Employee";
					frmRPViewerReport2.strReportType = "2316 List";
					frmRPViewerReport2.strReportSubTitle = Conversions.ToString(nudOtherYear.Value);
				}
				else if (optPD851.Checked)
				{
					frmRPViewerReport2.strReportForm = "frmRPAlphalistPD851";
					frmRPViewerReport2.intPD851Year = Convert.ToInt32(nudOtherYear.Value);
					frmRPViewerReport2.decPD85113thMonthPay = num;
					frmRPViewerReport2.intPD851TotalEmployee = num3;
					frmRPViewerReport2.intPD851TotalEmployeeReceived = num2;
				}
				else if (opt71.Checked)
				{
					frmRPViewerReport2.strReportTable = "RPAlphalist71";
					frmRPViewerReport2.strReportType = "7.1";
				}
				else if (opt72.Checked)
				{
					frmRPViewerReport2.strReportType = "7.2";
				}
				else if (opt73.Checked)
				{
					frmRPViewerReport2.strReportTable = "RPAlphalist71";
					frmRPViewerReport2.strReportType = "7.3";
				}
				else if (opt74.Checked)
				{
					frmRPViewerReport2.strReportTable = "RPAlphalist74";
					if (optLeft.Checked)
					{
						frmRPViewerReport2.strReportType = "7.4Left";
					}
					else
					{
						frmRPViewerReport2.strReportType = "7.4Right";
					}
				}
				else if (opt75.Checked)
				{
					frmRPViewerReport2.strReportTable = "RPAlphalist75";
					if (optLeft.Checked)
					{
						frmRPViewerReport2.strReportType = "7.5Left";
					}
					else
					{
						frmRPViewerReport2.strReportType = "7.5Right";
					}
				}
				else if (optSchedule1.Checked)
				{
					frmRPViewerReport2.strReportTable = "RPAlphalist1";
					if (optLeft.Checked)
					{
						frmRPViewerReport2.strReportType = "1Left";
					}
					else
					{
						frmRPViewerReport2.strReportType = "1Right";
					}
				}
				else if (optSchedule2.Checked)
				{
					frmRPViewerReport2.strReportTable = "RPAlphalist2";
					if (optLeft.Checked)
					{
						frmRPViewerReport2.strReportType = "2Left";
					}
					else
					{
						frmRPViewerReport2.strReportType = "2Right";
					}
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

	private void frmRPBIRAlphalist_Load(object sender, EventArgs e)
	{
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
		AlphalistFill(0.0);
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

	private void opt71_CheckedChanged(object sender, EventArgs e)
	{
		if (opt71.Checked)
		{
			optShort.Enabled = true;
			optLeft.Enabled = false;
			optRight.Enabled = false;
			optShort.Checked = true;
		}
	}

	private void opt72_CheckedChanged(object sender, EventArgs e)
	{
		if (opt72.Checked)
		{
			optShort.Enabled = true;
			optLeft.Enabled = false;
			optRight.Enabled = false;
			optShort.Checked = true;
		}
	}

	private void opt73_CheckedChanged(object sender, EventArgs e)
	{
		if (opt73.Checked)
		{
			optShort.Enabled = true;
			optLeft.Enabled = false;
			optRight.Enabled = false;
			optShort.Checked = true;
		}
	}

	private void opt74_CheckedChanged(object sender, EventArgs e)
	{
		if (opt74.Checked)
		{
			optShort.Enabled = false;
			optLeft.Enabled = true;
			optRight.Enabled = true;
			if (optShort.Checked)
			{
				optLeft.Checked = true;
			}
		}
	}

	private void opt75_CheckedChanged(object sender, EventArgs e)
	{
		if (opt75.Checked)
		{
			optShort.Enabled = false;
			optLeft.Enabled = true;
			optRight.Enabled = true;
			if (optShort.Checked)
			{
				optLeft.Checked = true;
			}
		}
	}

	private void optSchedule1_CheckedChanged(object sender, EventArgs e)
	{
		if (optSchedule1.Checked)
		{
			optShort.Enabled = false;
			optLeft.Enabled = true;
			optRight.Enabled = true;
			if (optShort.Checked)
			{
				optLeft.Checked = true;
			}
		}
	}

	private void optSchedule2_CheckedChanged(object sender, EventArgs e)
	{
		if (optSchedule2.Checked)
		{
			optShort.Enabled = false;
			optLeft.Enabled = true;
			optRight.Enabled = true;
			if (optShort.Checked)
			{
				optLeft.Checked = true;
			}
		}
	}

	private void optFileDAT_CheckedChanged(object sender, EventArgs e)
	{
		if (optFileDAT.Checked | optFileDAT2021.Checked | optFileDAT72.Checked)
		{
			grpSchedule.Enabled = false;
			grpKind.Enabled = false;
			lblFilePath.Text = "File Path";
			btnSVPath.Enabled = true;
			txtFilePath.Enabled = true;
		}
	}

	private void optFileAnnexF_CheckedChanged(object sender, EventArgs e)
	{
		if (optPaperAnnexF.Checked)
		{
			grpSchedule.Enabled = false;
			grpKind.Enabled = false;
			lblFilePath.Text = "File Path";
			btnSVPath.Enabled = false;
			txtFilePath.Enabled = false;
			txtFilePath.Clear();
		}
	}

	private void optPD851_CheckedChanged(object sender, EventArgs e)
	{
		if (optPD851.Checked)
		{
			grpSchedule.Enabled = false;
			grpKind.Enabled = false;
			lblFilePath.Text = "File Path";
			btnSVPath.Enabled = false;
			txtFilePath.Enabled = false;
			txtFilePath.Clear();
		}
	}

	private void optPaper2316List_CheckedChanged(object sender, EventArgs e)
	{
		if (optPaper2316List.Checked)
		{
			grpSchedule.Enabled = false;
			grpKind.Enabled = false;
			lblFilePath.Text = "File Path";
			btnSVPath.Enabled = false;
			txtFilePath.Enabled = false;
			txtFilePath.Clear();
		}
	}

	private void optFile2316_CheckedChanged(object sender, EventArgs e)
	{
		if (optFile2316.Checked)
		{
			grpSchedule.Enabled = true;
			grpKind.Enabled = false;
			lblFilePath.Text = "Folder Path";
			btnSVPath.Enabled = true;
			txtFilePath.Enabled = true;
		}
	}

	private void optFile23162018_CheckedChanged(object sender, EventArgs e)
	{
		if (optFile23162018.Checked)
		{
			grpSchedule.Enabled = true;
			grpKind.Enabled = false;
			lblFilePath.Text = "Folder Path";
			btnSVPath.Enabled = true;
			txtFilePath.Enabled = true;
		}
	}

	private void optFile23162021_CheckedChanged(object sender, EventArgs e)
	{
		if (optFile23162021.Checked)
		{
			grpSchedule.Enabled = true;
			grpKind.Enabled = false;
			lblFilePath.Text = "Folder Path";
			btnSVPath.Enabled = true;
			txtFilePath.Enabled = true;
		}
	}

	private void optPaper_CheckedChanged(object sender, EventArgs e)
	{
		if (optPaper.Checked)
		{
			grpSchedule.Enabled = true;
			grpKind.Enabled = true;
			btnSVPath.Enabled = false;
			txtFilePath.Enabled = false;
			txtFilePath.Clear();
		}
	}

	private void btnSVPath_Click(object sender, EventArgs e)
	{
		if (optFileDAT.Checked)
		{
			sdlgFile.FileName = strGlobeEmployerTIN + strGlobeEmployerTINExtra + "1231" + Conversions.ToString(nudOtherYear.Value) + "1604CF";
			if (sdlgFile.ShowDialog() == DialogResult.OK)
			{
				new FileInfo(sdlgFile.FileName);
				txtFilePath.Text = sdlgFile.FileName;
			}
		}
		else if (optFileDAT2021.Checked | optFileDAT72.Checked)
		{
			sdlgFile.FileName = strGlobeEmployerTIN + strGlobeEmployerTINExtra + "1231" + Conversions.ToString(nudOtherYear.Value) + "1604C";
			if (sdlgFile.ShowDialog() == DialogResult.OK)
			{
				new FileInfo(sdlgFile.FileName);
				txtFilePath.Text = sdlgFile.FileName;
			}
		}
		else if (sdlgFolder.ShowDialog() == DialogResult.OK)
		{
			txtFilePath.Text = sdlgFolder.SelectedPath;
		}
	}
}
