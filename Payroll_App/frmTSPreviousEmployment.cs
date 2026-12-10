using System;
using System.ComponentModel;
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
public class frmTSPreviousEmployment : frmAUV
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("grpTaxable")]
	private GroupBox _grpTaxable;

	[CompilerGenerated]
	[AccessedThroughProperty("lblTBasicSalary")]
	private Label _lblTBasicSalary;

	[CompilerGenerated]
	[AccessedThroughProperty("txtTBasicSalary")]
	private ccTextBox _txtTBasicSalary;

	[CompilerGenerated]
	[AccessedThroughProperty("txtTOtherCompensation")]
	private ccTextBox _txtTOtherCompensation;

	[CompilerGenerated]
	[AccessedThroughProperty("txtT13thMonth")]
	private ccTextBox _txtT13thMonth;

	[CompilerGenerated]
	[AccessedThroughProperty("picDefault")]
	private PictureBox _picDefault;

	[CompilerGenerated]
	[AccessedThroughProperty("picProfile")]
	private PictureBox _picProfile;

	[CompilerGenerated]
	[AccessedThroughProperty("grpNonTaxable")]
	private GroupBox _grpNonTaxable;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNTHazard")]
	private Label _lblNTHazard;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNTHazard")]
	private ccTextBox _txtNTHazard;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNTND")]
	private Label _lblNTND;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNTND")]
	private ccTextBox _txtNTND;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNTOT")]
	private Label _lblNTOT;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNTOT")]
	private ccTextBox _txtNTOT;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNTHoliday")]
	private Label _lblNTHoliday;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNTHoliday")]
	private ccTextBox _txtNTHoliday;

	[CompilerGenerated]
	[AccessedThroughProperty("grpGeneral")]
	private GroupBox _grpGeneral;

	[CompilerGenerated]
	[AccessedThroughProperty("lblEmployee")]
	private Label _lblEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNTBasicSalary")]
	private Label _lblNTBasicSalary;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNTBasicSalary")]
	private ccTextBox _txtNTBasicSalary;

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
	[AccessedThroughProperty("txtNTOtherCompensation")]
	private ccTextBox _txtNTOtherCompensation;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNTContribution")]
	private ccTextBox _txtNTContribution;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNTDeMinimis")]
	private Label _lblNTDeMinimis;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNTDeMinimis")]
	private ccTextBox _txtNTDeMinimis;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNT13thMonth")]
	private ccTextBox _txtNT13thMonth;

	[CompilerGenerated]
	[AccessedThroughProperty("lblTOtherCompensation")]
	private Label _lblTOtherCompensation;

	[CompilerGenerated]
	[AccessedThroughProperty("lblT13thMonth")]
	private Label _lblT13thMonth;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNTOtherCompensation")]
	private Label _lblNTOtherCompensation;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNTContribution")]
	private Label _lblNTContribution;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNT13thMonth")]
	private Label _lblNT13thMonth;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbEmployee")]
	private ComboBox _cmbEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("txtTaxWithheld")]
	private ccTextBox _txtTaxWithheld;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPeriodMonth")]
	private Label _lblPeriodMonth;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlActive")]
	private Panel _pnlActive;

	[CompilerGenerated]
	[AccessedThroughProperty("optNo")]
	private RadioButton _optNo;

	[CompilerGenerated]
	[AccessedThroughProperty("optYes")]
	private RadioButton _optYes;

	[CompilerGenerated]
	[AccessedThroughProperty("lblMWE")]
	private Label _lblMWE;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDateSet")]
	private Label _lblDateSet;

	[CompilerGenerated]
	[AccessedThroughProperty("lblTaxWithheld")]
	private Label _lblTaxWithheld;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDate")]
	private Label _lblDate;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDateData")]
	private Label _lblDateData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblUpdateDate")]
	private Label _lblUpdateDate;

	[CompilerGenerated]
	[AccessedThroughProperty("nudOtherMonth")]
	private ccNumericUpDown _nudOtherMonth;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPeriodYearData")]
	private Label _lblPeriodYearData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPeriodYear")]
	private Label _lblPeriodYear;

	[CompilerGenerated]
	[AccessedThroughProperty("grpPreviousEmployer")]
	private GroupBox _grpPreviousEmployer;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAddress")]
	private Label _lblAddress;

	[CompilerGenerated]
	[AccessedThroughProperty("lblZIPCode")]
	private Label _lblZIPCode;

	[CompilerGenerated]
	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[CompilerGenerated]
	[AccessedThroughProperty("txtTIN")]
	private ccTextBox _txtTIN;

	[CompilerGenerated]
	[AccessedThroughProperty("lblTIN")]
	private Label _lblTIN;

	[CompilerGenerated]
	[AccessedThroughProperty("txtZIPCode")]
	private ccTextBox _txtZIPCode;

	[CompilerGenerated]
	[AccessedThroughProperty("txtAddress")]
	private ccTextBox _txtAddress;

	[CompilerGenerated]
	[AccessedThroughProperty("txtName")]
	private ccTextBox _txtName;

	[CompilerGenerated]
	[AccessedThroughProperty("picLock")]
	private PictureBox _picLock;

	public DateTime datSetBegin;

	public DateTime datSetEnd;

	public int intPeriodMonth;

	public int intPeriodYear;

	private bool blnPass;

	internal virtual GroupBox grpTaxable
	{
		[CompilerGenerated]
		get
		{
			return _grpTaxable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpTaxable = value;
		}
	}

	internal virtual Label lblTBasicSalary
	{
		[CompilerGenerated]
		get
		{
			return _lblTBasicSalary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblTBasicSalary = value;
		}
	}

	internal virtual ccTextBox txtTBasicSalary
	{
		[CompilerGenerated]
		get
		{
			return _txtTBasicSalary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtTBasicSalary = value;
		}
	}

	internal virtual ccTextBox txtTOtherCompensation
	{
		[CompilerGenerated]
		get
		{
			return _txtTOtherCompensation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtTOtherCompensation = value;
		}
	}

	internal virtual ccTextBox txtT13thMonth
	{
		[CompilerGenerated]
		get
		{
			return _txtT13thMonth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtT13thMonth = value;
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

	internal virtual GroupBox grpNonTaxable
	{
		[CompilerGenerated]
		get
		{
			return _grpNonTaxable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpNonTaxable = value;
		}
	}

	internal virtual Label lblNTHazard
	{
		[CompilerGenerated]
		get
		{
			return _lblNTHazard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNTHazard = value;
		}
	}

	internal virtual ccTextBox txtNTHazard
	{
		[CompilerGenerated]
		get
		{
			return _txtNTHazard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNTHazard = value;
		}
	}

	internal virtual Label lblNTND
	{
		[CompilerGenerated]
		get
		{
			return _lblNTND;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNTND = value;
		}
	}

	internal virtual ccTextBox txtNTND
	{
		[CompilerGenerated]
		get
		{
			return _txtNTND;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNTND = value;
		}
	}

	internal virtual Label lblNTOT
	{
		[CompilerGenerated]
		get
		{
			return _lblNTOT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNTOT = value;
		}
	}

	internal virtual ccTextBox txtNTOT
	{
		[CompilerGenerated]
		get
		{
			return _txtNTOT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNTOT = value;
		}
	}

	internal virtual Label lblNTHoliday
	{
		[CompilerGenerated]
		get
		{
			return _lblNTHoliday;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNTHoliday = value;
		}
	}

	internal virtual ccTextBox txtNTHoliday
	{
		[CompilerGenerated]
		get
		{
			return _txtNTHoliday;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNTHoliday = value;
		}
	}

	internal virtual GroupBox grpGeneral
	{
		[CompilerGenerated]
		get
		{
			return _grpGeneral;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpGeneral = value;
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

	internal virtual Label lblNTBasicSalary
	{
		[CompilerGenerated]
		get
		{
			return _lblNTBasicSalary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNTBasicSalary = value;
		}
	}

	internal virtual ccTextBox txtNTBasicSalary
	{
		[CompilerGenerated]
		get
		{
			return _txtNTBasicSalary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNTBasicSalary = value;
		}
	}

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

	internal virtual ccTextBox txtNTOtherCompensation
	{
		[CompilerGenerated]
		get
		{
			return _txtNTOtherCompensation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNTOtherCompensation = value;
		}
	}

	internal virtual ccTextBox txtNTContribution
	{
		[CompilerGenerated]
		get
		{
			return _txtNTContribution;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNTContribution = value;
		}
	}

	internal virtual Label lblNTDeMinimis
	{
		[CompilerGenerated]
		get
		{
			return _lblNTDeMinimis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNTDeMinimis = value;
		}
	}

	internal virtual ccTextBox txtNTDeMinimis
	{
		[CompilerGenerated]
		get
		{
			return _txtNTDeMinimis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNTDeMinimis = value;
		}
	}

	internal virtual ccTextBox txtNT13thMonth
	{
		[CompilerGenerated]
		get
		{
			return _txtNT13thMonth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNT13thMonth = value;
		}
	}

	internal virtual Label lblTOtherCompensation
	{
		[CompilerGenerated]
		get
		{
			return _lblTOtherCompensation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblTOtherCompensation = value;
		}
	}

	internal virtual Label lblT13thMonth
	{
		[CompilerGenerated]
		get
		{
			return _lblT13thMonth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblT13thMonth = value;
		}
	}

	internal virtual Label lblNTOtherCompensation
	{
		[CompilerGenerated]
		get
		{
			return _lblNTOtherCompensation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNTOtherCompensation = value;
		}
	}

	internal virtual Label lblNTContribution
	{
		[CompilerGenerated]
		get
		{
			return _lblNTContribution;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNTContribution = value;
		}
	}

	internal virtual Label lblNT13thMonth
	{
		[CompilerGenerated]
		get
		{
			return _lblNT13thMonth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNT13thMonth = value;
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

	internal virtual ccTextBox txtTaxWithheld
	{
		[CompilerGenerated]
		get
		{
			return _txtTaxWithheld;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtTaxWithheld = value;
		}
	}

	internal virtual Label lblPeriodMonth
	{
		[CompilerGenerated]
		get
		{
			return _lblPeriodMonth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblPeriodMonth = value;
		}
	}

	internal virtual Panel pnlActive
	{
		[CompilerGenerated]
		get
		{
			return _pnlActive;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlActive = value;
		}
	}

	internal virtual RadioButton optNo
	{
		[CompilerGenerated]
		get
		{
			return _optNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optNo_CheckedChanged;
			RadioButton radioButton = _optNo;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optNo = value;
			radioButton = _optNo;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optYes
	{
		[CompilerGenerated]
		get
		{
			return _optYes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optYes_CheckedChanged;
			RadioButton radioButton = _optYes;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optYes = value;
			radioButton = _optYes;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label lblMWE
	{
		[CompilerGenerated]
		get
		{
			return _lblMWE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblMWE = value;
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

	internal virtual Label lblTaxWithheld
	{
		[CompilerGenerated]
		get
		{
			return _lblTaxWithheld;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblTaxWithheld = value;
		}
	}

	internal virtual Label lblDate
	{
		[CompilerGenerated]
		get
		{
			return _lblDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDate = value;
		}
	}

	internal virtual Label lblDateData
	{
		[CompilerGenerated]
		get
		{
			return _lblDateData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDateData = value;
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
			_nudOtherMonth = value;
		}
	}

	internal virtual Label lblPeriodYearData
	{
		[CompilerGenerated]
		get
		{
			return _lblPeriodYearData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblPeriodYearData = value;
		}
	}

	internal virtual Label lblPeriodYear
	{
		[CompilerGenerated]
		get
		{
			return _lblPeriodYear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblPeriodYear = value;
		}
	}

	internal virtual GroupBox grpPreviousEmployer
	{
		[CompilerGenerated]
		get
		{
			return _grpPreviousEmployer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpPreviousEmployer = value;
		}
	}

	internal virtual Label lblAddress
	{
		[CompilerGenerated]
		get
		{
			return _lblAddress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAddress = value;
		}
	}

	internal virtual Label lblZIPCode
	{
		[CompilerGenerated]
		get
		{
			return _lblZIPCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblZIPCode = value;
		}
	}

	internal virtual Label lblName
	{
		[CompilerGenerated]
		get
		{
			return _lblName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblName = value;
		}
	}

	internal virtual ccTextBox txtTIN
	{
		[CompilerGenerated]
		get
		{
			return _txtTIN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtTIN = value;
		}
	}

	internal virtual Label lblTIN
	{
		[CompilerGenerated]
		get
		{
			return _lblTIN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblTIN = value;
		}
	}

	internal virtual ccTextBox txtZIPCode
	{
		[CompilerGenerated]
		get
		{
			return _txtZIPCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtZIPCode = value;
		}
	}

	internal virtual ccTextBox txtAddress
	{
		[CompilerGenerated]
		get
		{
			return _txtAddress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtAddress = value;
		}
	}

	internal virtual ccTextBox txtName
	{
		[CompilerGenerated]
		get
		{
			return _txtName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtName = value;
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

	public frmTSPreviousEmployment()
	{
		Activated += frmTSPreviousEmployment_Activated;
		Load += frmTSPreviousEmployment_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payroll_App.frmTSPreviousEmployment));
		this._grpTaxable = new System.Windows.Forms.GroupBox();
		this._lblTOtherCompensation = new System.Windows.Forms.Label();
		this._lblT13thMonth = new System.Windows.Forms.Label();
		this._lblTBasicSalary = new System.Windows.Forms.Label();
		this._txtTBasicSalary = new Payroll_App.ccTextBox();
		this._txtTOtherCompensation = new Payroll_App.ccTextBox();
		this._txtT13thMonth = new Payroll_App.ccTextBox();
		this._lblTaxWithheld = new System.Windows.Forms.Label();
		this._txtTaxWithheld = new Payroll_App.ccTextBox();
		this._picDefault = new System.Windows.Forms.PictureBox();
		this._picProfile = new System.Windows.Forms.PictureBox();
		this._grpNonTaxable = new System.Windows.Forms.GroupBox();
		this._lblNTOtherCompensation = new System.Windows.Forms.Label();
		this._lblNTContribution = new System.Windows.Forms.Label();
		this._lblNT13thMonth = new System.Windows.Forms.Label();
		this._txtNTOtherCompensation = new Payroll_App.ccTextBox();
		this._txtNTContribution = new Payroll_App.ccTextBox();
		this._lblNTDeMinimis = new System.Windows.Forms.Label();
		this._txtNTDeMinimis = new Payroll_App.ccTextBox();
		this._txtNT13thMonth = new Payroll_App.ccTextBox();
		this._lblNTHazard = new System.Windows.Forms.Label();
		this._txtNTHazard = new Payroll_App.ccTextBox();
		this._lblNTND = new System.Windows.Forms.Label();
		this._txtNTND = new Payroll_App.ccTextBox();
		this._lblNTOT = new System.Windows.Forms.Label();
		this._txtNTOT = new Payroll_App.ccTextBox();
		this._lblNTHoliday = new System.Windows.Forms.Label();
		this._txtNTHoliday = new Payroll_App.ccTextBox();
		this._txtNTBasicSalary = new Payroll_App.ccTextBox();
		this._lblNTBasicSalary = new System.Windows.Forms.Label();
		this._grpGeneral = new System.Windows.Forms.GroupBox();
		this._lblPeriodYearData = new System.Windows.Forms.Label();
		this._lblPeriodYear = new System.Windows.Forms.Label();
		this._nudOtherMonth = new Payroll_App.ccNumericUpDown();
		this._pnlActive = new System.Windows.Forms.Panel();
		this._optNo = new System.Windows.Forms.RadioButton();
		this._optYes = new System.Windows.Forms.RadioButton();
		this._lblMWE = new System.Windows.Forms.Label();
		this._lblPeriodMonth = new System.Windows.Forms.Label();
		this._lblEmployee = new System.Windows.Forms.Label();
		this._cmbEmployee = new System.Windows.Forms.ComboBox();
		this._pnlData = new System.Windows.Forms.Panel();
		this._grpPreviousEmployer = new System.Windows.Forms.GroupBox();
		this._txtTIN = new Payroll_App.ccTextBox();
		this._lblTIN = new System.Windows.Forms.Label();
		this._txtZIPCode = new Payroll_App.ccTextBox();
		this._txtAddress = new Payroll_App.ccTextBox();
		this._txtName = new Payroll_App.ccTextBox();
		this._lblAddress = new System.Windows.Forms.Label();
		this._lblZIPCode = new System.Windows.Forms.Label();
		this._lblName = new System.Windows.Forms.Label();
		this._lblDate = new System.Windows.Forms.Label();
		this._lblDateData = new System.Windows.Forms.Label();
		this._lblFormNo = new System.Windows.Forms.Label();
		this._lblFormNumber = new System.Windows.Forms.Label();
		this._lblDateSet = new System.Windows.Forms.Label();
		this._lblUpdateDate = new System.Windows.Forms.Label();
		this._picLock = new System.Windows.Forms.PictureBox();
		this._grpTaxable.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._picDefault).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._picProfile).BeginInit();
		this._grpNonTaxable.SuspendLayout();
		this._grpGeneral.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._nudOtherMonth).BeginInit();
		this._pnlActive.SuspendLayout();
		this._pnlData.SuspendLayout();
		this._grpPreviousEmployer.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._picLock).BeginInit();
		base.SuspendLayout();
		this.btnAdd.FlatAppearance.BorderSize = 0;
		this.btnAdd.Location = new System.Drawing.Point(502, 643);
		this.btnUpdate.FlatAppearance.BorderSize = 0;
		this.btnUpdate.Location = new System.Drawing.Point(502, 643);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(564, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(534, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(516, 25);
		this.btnTitle.Text = " PREVIOUS EMPLOYMENT";
		this.btnVoid.FlatAppearance.BorderSize = 0;
		this.btnVoid.Location = new System.Drawing.Point(12, 643);
		this.btnVoid.Text = "&DELETE";
		this.btnArrowDown.FlatAppearance.BorderSize = 0;
		this.btnArrowDown.Visible = false;
		this.btnArrowUp.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnArrowUp.BackgroundImage");
		this.btnArrowUp.FlatAppearance.BorderSize = 0;
		this.btnArrowUp.Visible = false;
		this.btnF5.FlatAppearance.BorderSize = 0;
		this.btnF5.Location = new System.Drawing.Point(361, 14);
		this.btnF2.FlatAppearance.BorderSize = 0;
		this.btnF2.Location = new System.Drawing.Point(454, 14);
		this._grpTaxable.Controls.Add(this._lblTOtherCompensation);
		this._grpTaxable.Controls.Add(this._lblT13thMonth);
		this._grpTaxable.Controls.Add(this._lblTBasicSalary);
		this._grpTaxable.Controls.Add(this._txtTBasicSalary);
		this._grpTaxable.Controls.Add(this._txtTOtherCompensation);
		this._grpTaxable.Controls.Add(this._txtT13thMonth);
		this._grpTaxable.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpTaxable.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpTaxable.Location = new System.Drawing.Point(17, 450);
		this._grpTaxable.Name = "grpTaxable";
		this._grpTaxable.Size = new System.Drawing.Size(535, 90);
		this._grpTaxable.TabIndex = 3;
		this._grpTaxable.TabStop = false;
		this._grpTaxable.Text = "Taxable Detail";
		this._lblTOtherCompensation.BackColor = System.Drawing.Color.Transparent;
		this._lblTOtherCompensation.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblTOtherCompensation.ForeColor = System.Drawing.Color.Black;
		this._lblTOtherCompensation.Location = new System.Drawing.Point(277, 19);
		this._lblTOtherCompensation.Name = "lblTOtherCompensation";
		this._lblTOtherCompensation.Size = new System.Drawing.Size(121, 33);
		this._lblTOtherCompensation.TabIndex = 107;
		this._lblTOtherCompensation.Text = "Salaries && Other Form Compensation";
		this._lblTOtherCompensation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblT13thMonth.BackColor = System.Drawing.Color.Transparent;
		this._lblT13thMonth.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblT13thMonth.ForeColor = System.Drawing.Color.Black;
		this._lblT13thMonth.Location = new System.Drawing.Point(10, 19);
		this._lblT13thMonth.Name = "lblT13thMonth";
		this._lblT13thMonth.Size = new System.Drawing.Size(102, 33);
		this._lblT13thMonth.TabIndex = 103;
		this._lblT13thMonth.Text = "13th Month && Other Benefits";
		this._lblT13thMonth.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblTBasicSalary.AutoSize = true;
		this._lblTBasicSalary.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblTBasicSalary.ForeColor = System.Drawing.Color.Black;
		this._lblTBasicSalary.Location = new System.Drawing.Point(10, 60);
		this._lblTBasicSalary.Name = "lblTBasicSalary";
		this._lblTBasicSalary.Size = new System.Drawing.Size(68, 15);
		this._lblTBasicSalary.TabIndex = 95;
		this._lblTBasicSalary.Text = "Basic Salary";
		this._txtTBasicSalary.BackColor = System.Drawing.Color.White;
		this._txtTBasicSalary.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtTBasicSalary.ForeColor = System.Drawing.Color.Black;
		this._txtTBasicSalary.Location = new System.Drawing.Point(143, 56);
		this._txtTBasicSalary.MaxLength = 19;
		this._txtTBasicSalary.Name = "txtTBasicSalary";
		this._txtTBasicSalary.Size = new System.Drawing.Size(120, 23);
		this._txtTBasicSalary.TabIndex = 1;
		this._txtTBasicSalary.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtTOtherCompensation.BackColor = System.Drawing.Color.White;
		this._txtTOtherCompensation.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtTOtherCompensation.ForeColor = System.Drawing.Color.Black;
		this._txtTOtherCompensation.Location = new System.Drawing.Point(404, 24);
		this._txtTOtherCompensation.MaxLength = 19;
		this._txtTOtherCompensation.Name = "txtTOtherCompensation";
		this._txtTOtherCompensation.Size = new System.Drawing.Size(120, 23);
		this._txtTOtherCompensation.TabIndex = 2;
		this._txtTOtherCompensation.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtT13thMonth.BackColor = System.Drawing.Color.White;
		this._txtT13thMonth.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtT13thMonth.ForeColor = System.Drawing.Color.Black;
		this._txtT13thMonth.Location = new System.Drawing.Point(143, 24);
		this._txtT13thMonth.MaxLength = 19;
		this._txtT13thMonth.Name = "txtT13thMonth";
		this._txtT13thMonth.Size = new System.Drawing.Size(120, 23);
		this._txtT13thMonth.TabIndex = 0;
		this._txtT13thMonth.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblTaxWithheld.AutoSize = true;
		this._lblTaxWithheld.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblTaxWithheld.ForeColor = System.Drawing.Color.Black;
		this._lblTaxWithheld.Location = new System.Drawing.Point(180, 91);
		this._lblTaxWithheld.Name = "lblTaxWithheld";
		this._lblTaxWithheld.Size = new System.Drawing.Size(78, 15);
		this._lblTaxWithheld.TabIndex = 96;
		this._lblTaxWithheld.Text = "Tax Withheld";
		this._txtTaxWithheld.BackColor = System.Drawing.Color.White;
		this._txtTaxWithheld.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtTaxWithheld.ForeColor = System.Drawing.Color.Black;
		this._txtTaxWithheld.Location = new System.Drawing.Point(269, 88);
		this._txtTaxWithheld.MaxLength = 19;
		this._txtTaxWithheld.Name = "txtTaxWithheld";
		this._txtTaxWithheld.Size = new System.Drawing.Size(115, 23);
		this._txtTaxWithheld.TabIndex = 3;
		this._txtTaxWithheld.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._picDefault.BackColor = System.Drawing.Color.White;
		this._picDefault.BackgroundImage = Payroll_App.My.Resources.Resources.Worker;
		this._picDefault.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picDefault.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._picDefault.Location = new System.Drawing.Point(441, 51);
		this._picDefault.Name = "picDefault";
		this._picDefault.Size = new System.Drawing.Size(88, 88);
		this._picDefault.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this._picDefault.TabIndex = 384;
		this._picDefault.TabStop = false;
		this._picProfile.BackColor = System.Drawing.Color.White;
		this._picProfile.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picProfile.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._picProfile.Location = new System.Drawing.Point(441, 51);
		this._picProfile.Name = "picProfile";
		this._picProfile.Size = new System.Drawing.Size(88, 88);
		this._picProfile.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this._picProfile.TabIndex = 385;
		this._picProfile.TabStop = false;
		this._picProfile.Visible = false;
		this._grpNonTaxable.Controls.Add(this._lblNTOtherCompensation);
		this._grpNonTaxable.Controls.Add(this._lblNTContribution);
		this._grpNonTaxable.Controls.Add(this._lblNT13thMonth);
		this._grpNonTaxable.Controls.Add(this._txtNTOtherCompensation);
		this._grpNonTaxable.Controls.Add(this._txtNTContribution);
		this._grpNonTaxable.Controls.Add(this._lblNTDeMinimis);
		this._grpNonTaxable.Controls.Add(this._txtNTDeMinimis);
		this._grpNonTaxable.Controls.Add(this._txtNT13thMonth);
		this._grpNonTaxable.Controls.Add(this._lblNTHazard);
		this._grpNonTaxable.Controls.Add(this._txtNTHazard);
		this._grpNonTaxable.Controls.Add(this._lblNTND);
		this._grpNonTaxable.Controls.Add(this._txtNTND);
		this._grpNonTaxable.Controls.Add(this._lblNTOT);
		this._grpNonTaxable.Controls.Add(this._txtNTOT);
		this._grpNonTaxable.Controls.Add(this._lblNTHoliday);
		this._grpNonTaxable.Controls.Add(this._txtNTHoliday);
		this._grpNonTaxable.Controls.Add(this._txtNTBasicSalary);
		this._grpNonTaxable.Controls.Add(this._lblNTBasicSalary);
		this._grpNonTaxable.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpNonTaxable.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpNonTaxable.Location = new System.Drawing.Point(15, 260);
		this._grpNonTaxable.Name = "grpNonTaxable";
		this._grpNonTaxable.Size = new System.Drawing.Size(535, 185);
		this._grpNonTaxable.TabIndex = 2;
		this._grpNonTaxable.TabStop = false;
		this._grpNonTaxable.Text = "Non-Taxable Detail";
		this._lblNTOtherCompensation.BackColor = System.Drawing.Color.Transparent;
		this._lblNTOtherCompensation.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNTOtherCompensation.ForeColor = System.Drawing.Color.Black;
		this._lblNTOtherCompensation.Location = new System.Drawing.Point(277, 116);
		this._lblNTOtherCompensation.Name = "lblNTOtherCompensation";
		this._lblNTOtherCompensation.Size = new System.Drawing.Size(121, 33);
		this._lblNTOtherCompensation.TabIndex = 106;
		this._lblNTOtherCompensation.Text = "Salaries && Other Form Compensation";
		this._lblNTOtherCompensation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblNTContribution.BackColor = System.Drawing.Color.Transparent;
		this._lblNTContribution.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNTContribution.ForeColor = System.Drawing.Color.Black;
		this._lblNTContribution.Location = new System.Drawing.Point(277, 81);
		this._lblNTContribution.Name = "lblNTContribution";
		this._lblNTContribution.Size = new System.Drawing.Size(100, 33);
		this._lblNTContribution.TabIndex = 105;
		this._lblNTContribution.Text = "SSS, GSIS, Pagibig && Union Dues";
		this._lblNTContribution.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblNT13thMonth.BackColor = System.Drawing.Color.Transparent;
		this._lblNT13thMonth.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNT13thMonth.ForeColor = System.Drawing.Color.Black;
		this._lblNT13thMonth.Location = new System.Drawing.Point(277, 18);
		this._lblNT13thMonth.Name = "lblNT13thMonth";
		this._lblNT13thMonth.Size = new System.Drawing.Size(100, 33);
		this._lblNT13thMonth.TabIndex = 104;
		this._lblNT13thMonth.Text = "13th Month && Other Benefits";
		this._lblNT13thMonth.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._txtNTOtherCompensation.BackColor = System.Drawing.Color.White;
		this._txtNTOtherCompensation.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNTOtherCompensation.ForeColor = System.Drawing.Color.Black;
		this._txtNTOtherCompensation.Location = new System.Drawing.Point(404, 120);
		this._txtNTOtherCompensation.MaxLength = 19;
		this._txtNTOtherCompensation.Name = "txtNTOtherCompensation";
		this._txtNTOtherCompensation.Size = new System.Drawing.Size(120, 23);
		this._txtNTOtherCompensation.TabIndex = 8;
		this._txtNTOtherCompensation.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtNTContribution.BackColor = System.Drawing.Color.White;
		this._txtNTContribution.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNTContribution.ForeColor = System.Drawing.Color.Black;
		this._txtNTContribution.Location = new System.Drawing.Point(404, 88);
		this._txtNTContribution.MaxLength = 19;
		this._txtNTContribution.Name = "txtNTContribution";
		this._txtNTContribution.Size = new System.Drawing.Size(120, 23);
		this._txtNTContribution.TabIndex = 7;
		this._txtNTContribution.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblNTDeMinimis.AutoSize = true;
		this._lblNTDeMinimis.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNTDeMinimis.ForeColor = System.Drawing.Color.Black;
		this._lblNTDeMinimis.Location = new System.Drawing.Point(277, 59);
		this._lblNTDeMinimis.Name = "lblNTDeMinimis";
		this._lblNTDeMinimis.Size = new System.Drawing.Size(111, 15);
		this._lblNTDeMinimis.TabIndex = 95;
		this._lblNTDeMinimis.Text = "De Minimis Benefit";
		this._txtNTDeMinimis.BackColor = System.Drawing.Color.White;
		this._txtNTDeMinimis.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNTDeMinimis.ForeColor = System.Drawing.Color.Black;
		this._txtNTDeMinimis.Location = new System.Drawing.Point(404, 56);
		this._txtNTDeMinimis.MaxLength = 19;
		this._txtNTDeMinimis.Name = "txtNTDeMinimis";
		this._txtNTDeMinimis.Size = new System.Drawing.Size(120, 23);
		this._txtNTDeMinimis.TabIndex = 6;
		this._txtNTDeMinimis.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtNT13thMonth.BackColor = System.Drawing.Color.White;
		this._txtNT13thMonth.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNT13thMonth.ForeColor = System.Drawing.Color.Black;
		this._txtNT13thMonth.Location = new System.Drawing.Point(404, 24);
		this._txtNT13thMonth.MaxLength = 19;
		this._txtNT13thMonth.Name = "txtNT13thMonth";
		this._txtNT13thMonth.Size = new System.Drawing.Size(120, 23);
		this._txtNT13thMonth.TabIndex = 5;
		this._txtNT13thMonth.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblNTHazard.AutoSize = true;
		this._lblNTHazard.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNTHazard.ForeColor = System.Drawing.Color.Gray;
		this._lblNTHazard.Location = new System.Drawing.Point(8, 155);
		this._lblNTHazard.Name = "lblNTHazard";
		this._lblNTHazard.Size = new System.Drawing.Size(66, 15);
		this._lblNTHazard.TabIndex = 91;
		this._lblNTHazard.Text = "Hazard Pay";
		this._txtNTHazard.BackColor = System.Drawing.Color.White;
		this._txtNTHazard.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNTHazard.ForeColor = System.Drawing.Color.Black;
		this._txtNTHazard.Location = new System.Drawing.Point(143, 152);
		this._txtNTHazard.MaxLength = 19;
		this._txtNTHazard.Name = "txtNTHazard";
		this._txtNTHazard.Size = new System.Drawing.Size(120, 23);
		this._txtNTHazard.TabIndex = 4;
		this._txtNTHazard.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblNTND.AutoSize = true;
		this._lblNTND.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNTND.ForeColor = System.Drawing.Color.Gray;
		this._lblNTND.Location = new System.Drawing.Point(8, 125);
		this._lblNTND.Name = "lblNTND";
		this._lblNTND.Size = new System.Drawing.Size(124, 15);
		this._lblNTND.TabIndex = 89;
		this._lblNTND.Text = "Night Differential Pay";
		this._txtNTND.BackColor = System.Drawing.Color.White;
		this._txtNTND.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNTND.ForeColor = System.Drawing.Color.Black;
		this._txtNTND.Location = new System.Drawing.Point(143, 120);
		this._txtNTND.MaxLength = 19;
		this._txtNTND.Name = "txtNTND";
		this._txtNTND.Size = new System.Drawing.Size(120, 23);
		this._txtNTND.TabIndex = 3;
		this._txtNTND.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblNTOT.AutoSize = true;
		this._lblNTOT.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNTOT.ForeColor = System.Drawing.Color.Gray;
		this._lblNTOT.Location = new System.Drawing.Point(8, 91);
		this._lblNTOT.Name = "lblNTOT";
		this._lblNTOT.Size = new System.Drawing.Size(82, 15);
		this._lblNTOT.TabIndex = 87;
		this._lblNTOT.Text = "Overtime Pay";
		this._txtNTOT.BackColor = System.Drawing.Color.White;
		this._txtNTOT.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNTOT.ForeColor = System.Drawing.Color.Black;
		this._txtNTOT.Location = new System.Drawing.Point(143, 88);
		this._txtNTOT.MaxLength = 19;
		this._txtNTOT.Name = "txtNTOT";
		this._txtNTOT.Size = new System.Drawing.Size(120, 23);
		this._txtNTOT.TabIndex = 2;
		this._txtNTOT.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblNTHoliday.AutoSize = true;
		this._lblNTHoliday.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNTHoliday.ForeColor = System.Drawing.Color.Gray;
		this._lblNTHoliday.Location = new System.Drawing.Point(8, 59);
		this._lblNTHoliday.Name = "lblNTHoliday";
		this._lblNTHoliday.Size = new System.Drawing.Size(69, 15);
		this._lblNTHoliday.TabIndex = 85;
		this._lblNTHoliday.Text = "Holiday Pay";
		this._txtNTHoliday.BackColor = System.Drawing.Color.White;
		this._txtNTHoliday.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNTHoliday.ForeColor = System.Drawing.Color.Black;
		this._txtNTHoliday.Location = new System.Drawing.Point(143, 56);
		this._txtNTHoliday.MaxLength = 19;
		this._txtNTHoliday.Name = "txtNTHoliday";
		this._txtNTHoliday.Size = new System.Drawing.Size(120, 23);
		this._txtNTHoliday.TabIndex = 1;
		this._txtNTHoliday.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtNTBasicSalary.BackColor = System.Drawing.Color.White;
		this._txtNTBasicSalary.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNTBasicSalary.ForeColor = System.Drawing.Color.Black;
		this._txtNTBasicSalary.Location = new System.Drawing.Point(143, 24);
		this._txtNTBasicSalary.MaxLength = 19;
		this._txtNTBasicSalary.Name = "txtNTBasicSalary";
		this._txtNTBasicSalary.Size = new System.Drawing.Size(120, 23);
		this._txtNTBasicSalary.TabIndex = 0;
		this._txtNTBasicSalary.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblNTBasicSalary.AutoSize = true;
		this._lblNTBasicSalary.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNTBasicSalary.ForeColor = System.Drawing.Color.Gray;
		this._lblNTBasicSalary.Location = new System.Drawing.Point(8, 27);
		this._lblNTBasicSalary.Name = "lblNTBasicSalary";
		this._lblNTBasicSalary.Size = new System.Drawing.Size(68, 15);
		this._lblNTBasicSalary.TabIndex = 87;
		this._lblNTBasicSalary.Text = "Basic Salary";
		this._grpGeneral.Controls.Add(this._lblPeriodYearData);
		this._grpGeneral.Controls.Add(this._lblPeriodYear);
		this._grpGeneral.Controls.Add(this._nudOtherMonth);
		this._grpGeneral.Controls.Add(this._pnlActive);
		this._grpGeneral.Controls.Add(this._lblMWE);
		this._grpGeneral.Controls.Add(this._lblTaxWithheld);
		this._grpGeneral.Controls.Add(this._lblPeriodMonth);
		this._grpGeneral.Controls.Add(this._lblEmployee);
		this._grpGeneral.Controls.Add(this._txtTaxWithheld);
		this._grpGeneral.Controls.Add(this._cmbEmployee);
		this._grpGeneral.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpGeneral.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpGeneral.Location = new System.Drawing.Point(17, 44);
		this._grpGeneral.Name = "grpGeneral";
		this._grpGeneral.Size = new System.Drawing.Size(400, 120);
		this._grpGeneral.TabIndex = 0;
		this._grpGeneral.TabStop = false;
		this._grpGeneral.Text = "General Detail";
		this._lblPeriodYearData.BackColor = System.Drawing.Color.White;
		this._lblPeriodYearData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblPeriodYearData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPeriodYearData.ForeColor = System.Drawing.Color.Black;
		this._lblPeriodYearData.Location = new System.Drawing.Point(99, 58);
		this._lblPeriodYearData.Name = "lblPeriodYearData";
		this._lblPeriodYearData.Size = new System.Drawing.Size(66, 23);
		this._lblPeriodYearData.TabIndex = 389;
		this._lblPeriodYearData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblPeriodYear.AutoSize = true;
		this._lblPeriodYear.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPeriodYear.ForeColor = System.Drawing.Color.Black;
		this._lblPeriodYear.Location = new System.Drawing.Point(10, 61);
		this._lblPeriodYear.Name = "lblPeriodYear";
		this._lblPeriodYear.Size = new System.Drawing.Size(70, 15);
		this._lblPeriodYear.TabIndex = 104;
		this._lblPeriodYear.Text = "Period Year";
		this._nudOtherMonth.ForeColor = System.Drawing.Color.Black;
		this._nudOtherMonth.Location = new System.Drawing.Point(99, 88);
		this._nudOtherMonth.Maximum = new decimal(new int[4] { 12, 0, 0, 0 });
		this._nudOtherMonth.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this._nudOtherMonth.Name = "nudOtherMonth";
		this._nudOtherMonth.Size = new System.Drawing.Size(42, 23);
		this._nudOtherMonth.TabIndex = 1;
		this._nudOtherMonth.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		this._pnlActive.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlActive.Controls.Add(this._optNo);
		this._pnlActive.Controls.Add(this._optYes);
		this._pnlActive.Location = new System.Drawing.Point(269, 56);
		this._pnlActive.Name = "pnlActive";
		this._pnlActive.Size = new System.Drawing.Size(115, 25);
		this._pnlActive.TabIndex = 2;
		this._optNo.AutoSize = true;
		this._optNo.Checked = true;
		this._optNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optNo.ForeColor = System.Drawing.Color.Black;
		this._optNo.Location = new System.Drawing.Point(60, 2);
		this._optNo.Name = "optNo";
		this._optNo.Size = new System.Drawing.Size(41, 19);
		this._optNo.TabIndex = 1;
		this._optNo.TabStop = true;
		this._optNo.Text = "No";
		this._optNo.UseVisualStyleBackColor = true;
		this._optYes.AutoSize = true;
		this._optYes.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optYes.ForeColor = System.Drawing.Color.Black;
		this._optYes.Location = new System.Drawing.Point(11, 2);
		this._optYes.Name = "optYes";
		this._optYes.Size = new System.Drawing.Size(43, 19);
		this._optYes.TabIndex = 0;
		this._optYes.Text = "Yes";
		this._optYes.UseVisualStyleBackColor = true;
		this._lblMWE.BackColor = System.Drawing.Color.Transparent;
		this._lblMWE.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblMWE.ForeColor = System.Drawing.Color.Black;
		this._lblMWE.Location = new System.Drawing.Point(180, 56);
		this._lblMWE.Name = "lblMWE";
		this._lblMWE.Size = new System.Drawing.Size(45, 23);
		this._lblMWE.TabIndex = 103;
		this._lblMWE.Text = "MWE";
		this._lblMWE.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblPeriodMonth.AutoSize = true;
		this._lblPeriodMonth.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPeriodMonth.ForeColor = System.Drawing.Color.Black;
		this._lblPeriodMonth.Location = new System.Drawing.Point(10, 91);
		this._lblPeriodMonth.Name = "lblPeriodMonth";
		this._lblPeriodMonth.Size = new System.Drawing.Size(83, 15);
		this._lblPeriodMonth.TabIndex = 100;
		this._lblPeriodMonth.Text = "Period Month";
		this._lblEmployee.AutoSize = true;
		this._lblEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEmployee.ForeColor = System.Drawing.Color.Black;
		this._lblEmployee.Location = new System.Drawing.Point(10, 27);
		this._lblEmployee.Name = "lblEmployee";
		this._lblEmployee.Size = new System.Drawing.Size(61, 15);
		this._lblEmployee.TabIndex = 91;
		this._lblEmployee.Text = "Employee";
		this._cmbEmployee.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbEmployee.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbEmployee.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbEmployee.DisplayMember = "name";
		this._cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbEmployee.ForeColor = System.Drawing.Color.Black;
		this._cmbEmployee.Location = new System.Drawing.Point(99, 24);
		this._cmbEmployee.Name = "cmbEmployee";
		this._cmbEmployee.Size = new System.Drawing.Size(285, 23);
		this._cmbEmployee.TabIndex = 0;
		this._cmbEmployee.ValueMember = "code";
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._grpPreviousEmployer);
		this._pnlData.Controls.Add(this._lblDate);
		this._pnlData.Controls.Add(this._lblDateData);
		this._pnlData.Controls.Add(this._lblFormNo);
		this._pnlData.Controls.Add(this._lblFormNumber);
		this._pnlData.Controls.Add(this._grpGeneral);
		this._pnlData.Controls.Add(this._picProfile);
		this._pnlData.Controls.Add(this._picDefault);
		this._pnlData.Controls.Add(this._grpNonTaxable);
		this._pnlData.Controls.Add(this._grpTaxable);
		this._pnlData.Location = new System.Drawing.Point(12, 85);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(570, 552);
		this._pnlData.TabIndex = 0;
		this._grpPreviousEmployer.Controls.Add(this._txtTIN);
		this._grpPreviousEmployer.Controls.Add(this._lblTIN);
		this._grpPreviousEmployer.Controls.Add(this._txtZIPCode);
		this._grpPreviousEmployer.Controls.Add(this._txtAddress);
		this._grpPreviousEmployer.Controls.Add(this._txtName);
		this._grpPreviousEmployer.Controls.Add(this._lblAddress);
		this._grpPreviousEmployer.Controls.Add(this._lblZIPCode);
		this._grpPreviousEmployer.Controls.Add(this._lblName);
		this._grpPreviousEmployer.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpPreviousEmployer.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpPreviousEmployer.Location = new System.Drawing.Point(15, 164);
		this._grpPreviousEmployer.Name = "grpPreviousEmployer";
		this._grpPreviousEmployer.Size = new System.Drawing.Size(535, 90);
		this._grpPreviousEmployer.TabIndex = 1;
		this._grpPreviousEmployer.TabStop = false;
		this._grpPreviousEmployer.Text = "Previous Employer Detail";
		this._txtTIN.BackColor = System.Drawing.Color.White;
		this._txtTIN.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtTIN.ForeColor = System.Drawing.Color.Black;
		this._txtTIN.Location = new System.Drawing.Point(414, 24);
		this._txtTIN.MaxLength = 20;
		this._txtTIN.Name = "txtTIN";
		this._txtTIN.Size = new System.Drawing.Size(110, 23);
		this._txtTIN.TabIndex = 1;
		this._lblTIN.AutoSize = true;
		this._lblTIN.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblTIN.ForeColor = System.Drawing.Color.Black;
		this._lblTIN.Location = new System.Drawing.Point(359, 27);
		this._lblTIN.Name = "lblTIN";
		this._lblTIN.Size = new System.Drawing.Size(25, 15);
		this._lblTIN.TabIndex = 108;
		this._lblTIN.Text = "TIN";
		this._txtZIPCode.BackColor = System.Drawing.Color.White;
		this._txtZIPCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtZIPCode.ForeColor = System.Drawing.Color.Black;
		this._txtZIPCode.Location = new System.Drawing.Point(414, 56);
		this._txtZIPCode.MaxLength = 4;
		this._txtZIPCode.Name = "txtZIPCode";
		this._txtZIPCode.Size = new System.Drawing.Size(110, 23);
		this._txtZIPCode.TabIndex = 3;
		this._txtAddress.BackColor = System.Drawing.Color.White;
		this._txtAddress.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtAddress.ForeColor = System.Drawing.Color.Black;
		this._txtAddress.Location = new System.Drawing.Point(76, 56);
		this._txtAddress.MaxLength = 100;
		this._txtAddress.Name = "txtAddress";
		this._txtAddress.Size = new System.Drawing.Size(275, 23);
		this._txtAddress.TabIndex = 2;
		this._txtName.BackColor = System.Drawing.Color.White;
		this._txtName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtName.ForeColor = System.Drawing.Color.Black;
		this._txtName.Location = new System.Drawing.Point(76, 24);
		this._txtName.MaxLength = 100;
		this._txtName.Name = "txtName";
		this._txtName.Size = new System.Drawing.Size(275, 23);
		this._txtName.TabIndex = 0;
		this._lblAddress.AutoSize = true;
		this._lblAddress.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAddress.ForeColor = System.Drawing.Color.Black;
		this._lblAddress.Location = new System.Drawing.Point(10, 61);
		this._lblAddress.Name = "lblAddress";
		this._lblAddress.Size = new System.Drawing.Size(51, 15);
		this._lblAddress.TabIndex = 104;
		this._lblAddress.Text = "Address";
		this._lblZIPCode.AutoSize = true;
		this._lblZIPCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblZIPCode.ForeColor = System.Drawing.Color.Black;
		this._lblZIPCode.Location = new System.Drawing.Point(356, 61);
		this._lblZIPCode.Name = "lblZIPCode";
		this._lblZIPCode.Size = new System.Drawing.Size(54, 15);
		this._lblZIPCode.TabIndex = 100;
		this._lblZIPCode.Text = "ZIP Code";
		this._lblName.AutoSize = true;
		this._lblName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblName.ForeColor = System.Drawing.Color.Black;
		this._lblName.Location = new System.Drawing.Point(10, 27);
		this._lblName.Name = "lblName";
		this._lblName.Size = new System.Drawing.Size(40, 15);
		this._lblName.TabIndex = 91;
		this._lblName.Text = "Name";
		this._lblDate.AutoSize = true;
		this._lblDate.Font = new System.Drawing.Font("Calibri Light", 8.25f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDate.Location = new System.Drawing.Point(472, 4);
		this._lblDate.Name = "lblDate";
		this._lblDate.Size = new System.Drawing.Size(55, 13);
		this._lblDate.TabIndex = 390;
		this._lblDate.Text = "Entry Date";
		this._lblDateData.BackColor = System.Drawing.Color.White;
		this._lblDateData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblDateData.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDateData.ForeColor = System.Drawing.Color.Black;
		this._lblDateData.Location = new System.Drawing.Point(452, 17);
		this._lblDateData.Name = "lblDateData";
		this._lblDateData.Size = new System.Drawing.Size(93, 18);
		this._lblDateData.TabIndex = 389;
		this._lblDateData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblFormNo.AutoSize = true;
		this._lblFormNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFormNo.Location = new System.Drawing.Point(21, 16);
		this._lblFormNo.Name = "lblFormNo";
		this._lblFormNo.Size = new System.Drawing.Size(58, 15);
		this._lblFormNo.TabIndex = 387;
		this._lblFormNo.Text = "Form No.";
		this._lblFormNumber.BackColor = System.Drawing.Color.White;
		this._lblFormNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblFormNumber.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFormNumber.Location = new System.Drawing.Point(110, 12);
		this._lblFormNumber.Name = "lblFormNumber";
		this._lblFormNumber.Size = new System.Drawing.Size(66, 23);
		this._lblFormNumber.TabIndex = 388;
		this._lblFormNumber.Text = "NEW";
		this._lblFormNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblDateSet.BackColor = System.Drawing.Color.Black;
		this._lblDateSet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblDateSet.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDateSet.ForeColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._lblDateSet.Location = new System.Drawing.Point(12, 59);
		this._lblDateSet.Name = "lblDateSet";
		this._lblDateSet.Size = new System.Drawing.Size(233, 23);
		this._lblDateSet.TabIndex = 89;
		this._lblDateSet.Text = "September 20, 2017";
		this._lblDateSet.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblUpdateDate.AutoSize = true;
		this._lblUpdateDate.Font = new System.Drawing.Font("Calibri Light", 8.25f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._lblUpdateDate.ForeColor = System.Drawing.Color.Gray;
		this._lblUpdateDate.Location = new System.Drawing.Point(459, 70);
		this._lblUpdateDate.Name = "lblUpdateDate";
		this._lblUpdateDate.Size = new System.Drawing.Size(0, 13);
		this._lblUpdateDate.TabIndex = 122;
		this._picLock.BackgroundImage = Payroll_App.My.Resources.Resources.Lock;
		this._picLock.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picLock.Location = new System.Drawing.Point(251, 47);
		this._picLock.Name = "picLock";
		this._picLock.Size = new System.Drawing.Size(36, 36);
		this._picLock.TabIndex = 123;
		this._picLock.TabStop = false;
		this._picLock.Visible = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(600, 680);
		base.Controls.Add(this._picLock);
		base.Controls.Add(this._lblUpdateDate);
		base.Controls.Add(this._lblDateSet);
		base.Controls.Add(this._pnlData);
		base.Name = "frmTSPreviousEmployment";
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnF5, 0);
		base.Controls.SetChildIndex(this.btnF2, 0);
		base.Controls.SetChildIndex(this.btnArrowUp, 0);
		base.Controls.SetChildIndex(this.btnArrowDown, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this._lblDateSet, 0);
		base.Controls.SetChildIndex(this.btnUpdate, 0);
		base.Controls.SetChildIndex(this.btnAdd, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this.btnVoid, 0);
		base.Controls.SetChildIndex(this._lblUpdateDate, 0);
		base.Controls.SetChildIndex(this._picLock, 0);
		this._grpTaxable.ResumeLayout(false);
		this._grpTaxable.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._picDefault).EndInit();
		((System.ComponentModel.ISupportInitialize)this._picProfile).EndInit();
		this._grpNonTaxable.ResumeLayout(false);
		this._grpNonTaxable.PerformLayout();
		this._grpGeneral.ResumeLayout(false);
		this._grpGeneral.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._nudOtherMonth).EndInit();
		this._pnlActive.ResumeLayout(false);
		this._pnlActive.PerformLayout();
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		this._grpPreviousEmployer.ResumeLayout(false);
		this._grpPreviousEmployer.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._picLock).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void ClearInfo()
	{
		picLock.Visible = false;
		lblFormNumber.Text = "NEW";
		lblDateData.Text = "";
		lblUpdateDate.Text = "";
		lblPeriodYearData.Text = Strings.Format(intPeriodYear, "0000");
		lblDateSet.Visible = true;
		ComboBox o = cmbEmployee;
		modFunctions.FillEmployedCombo("Employee", ref o, datSetBegin, datSetEnd, "", "O");
		cmbEmployee = o;
		if (cmbEmployee.Items.Count > 0)
		{
			cmbEmployee.SelectedIndex = 0;
		}
		else
		{
			int intEmployeeCode = Conversions.ToInteger(cmbEmployee.SelectedValue);
			PictureBox pictureBox = picProfile;
			PictureBox pictureBox2 = picDefault;
			modFunctions.SetEmployeePicture(intEmployeeCode, ref pictureBox, ref pictureBox2);
			picDefault = pictureBox2;
			picProfile = pictureBox;
		}
		nudOtherMonth.Value = 1m;
		optNo.Checked = true;
		txtName.Clear();
		txtTIN.Clear();
		txtAddress.Clear();
		txtZIPCode.Clear();
		txtNTBasicSalary.Text = "0";
		txtNTHoliday.Text = "0";
		txtNTOT.Text = "0";
		txtNTND.Text = "0";
		txtNTHazard.Text = "0";
		txtNT13thMonth.Text = "0";
		txtNTDeMinimis.Text = "0";
		txtNTContribution.Text = "0";
		txtNTOtherCompensation.Text = "0";
		txtT13thMonth.Clear();
		txtTBasicSalary.Clear();
		txtTOtherCompensation.Clear();
		txtTaxWithheld.Clear();
	}

	public override void PressF5()
	{
		ClearInfo();
		ModeAdd();
		cmbEmployee.Focus();
	}

	public override void ProcessAdd()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		blnPass = true;
		ValidateData();
		if (!blnPass)
		{
			return;
		}
		myConnection.Open();
		sqlCommand.Connection = myConnection;
		sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject("SELECT * FROM Previous_Employment WHERE period_year = " + Conversions.ToString(intPeriodYear) + " AND period_month = " + Conversions.ToString(nudOtherMonth.Value) + " AND employee_code = ", cmbEmployee.SelectedValue));
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.ExistError("PERIOD MONTH");
			nudOtherMonth.Focus();
			return;
		}
		sqlDataReader.Close();
		myConnection.Close();
		if (modMessages.AddMessage() == 1)
		{
			Enabled = false;
			myConnection.Open();
			sqlCommand.Connection = myConnection;
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.CommandText = "INSERT INTO Previous_Employment (entry_date, employee_code, period_year, period_month, mwe, employer_name, employer_tin, employer_address, employer_zip_code, nt_basic_salary, nt_holiday, nt_ot, nt_nd, nt_hazard, nt_13th_month, nt_de_minimis, nt_other_compensation, nt_contribution, t_13th_month, t_basic_salary, t_other_compensation, tax_withheld, encoded_by) VALUES (@entry_date, @employee_code, @period_year, @period_month, @mwe, @employer_name, @employer_tin, @employer_address, @employer_zip_code, @nt_basic_salary, @nt_holiday, @nt_ot, @nt_nd, @nt_hazard, @nt_13th_month, @nt_de_minimis, @nt_other_compensation, @nt_contribution, @t_13th_month, @t_basic_salary, @t_other_compensation, @tax_withheld, @encoded_by); SELECT SCOPE_IDENTITY()";
			sqlCommand.Parameters.AddWithValue("@entry_date", Strings.Format(DateAndTime.Now, "MM/dd/yyyy"));
			lblDateData.Text = Strings.Format(DateAndTime.Now, "MM/dd/yyyy");
			sqlCommand.Parameters.AddWithValue("@employee_code", RuntimeHelpers.GetObjectValue(cmbEmployee.SelectedValue));
			sqlCommand.Parameters.AddWithValue("@period_year", intPeriodYear);
			sqlCommand.Parameters.AddWithValue("@period_month", nudOtherMonth.Value);
			if (optNo.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@mwe", "N");
			}
			else
			{
				sqlCommand.Parameters.AddWithValue("@mwe", "Y");
			}
			sqlCommand.Parameters.AddWithValue("@employer_name", txtName.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@employer_tin", txtTIN.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@employer_address", txtAddress.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@employer_zip_code", txtZIPCode.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@nt_basic_salary", Strings.Format(Conversions.ToDecimal(txtNTBasicSalary.Text.Trim()), "#,##0.00"));
			sqlCommand.Parameters.AddWithValue("@nt_holiday", Strings.Format(Conversions.ToDecimal(txtNTHoliday.Text.Trim()), "#,##0.00"));
			sqlCommand.Parameters.AddWithValue("@nt_ot", Strings.Format(Conversions.ToDecimal(txtNTOT.Text.Trim()), "#,##0.00"));
			sqlCommand.Parameters.AddWithValue("@nt_nd", Strings.Format(Conversions.ToDecimal(txtNTND.Text.Trim()), "#,##0.00"));
			sqlCommand.Parameters.AddWithValue("@nt_hazard", Strings.Format(Conversions.ToDecimal(txtNTHazard.Text.Trim()), "#,##0.00"));
			sqlCommand.Parameters.AddWithValue("@nt_13th_month", Strings.Format(Conversions.ToDecimal(txtNT13thMonth.Text.Trim()), "#,##0.00"));
			sqlCommand.Parameters.AddWithValue("@nt_de_minimis", Strings.Format(Conversions.ToDecimal(txtNTDeMinimis.Text.Trim()), "#,##0.00"));
			sqlCommand.Parameters.AddWithValue("@nt_other_compensation", Strings.Format(Conversions.ToDecimal(txtNTOtherCompensation.Text.Trim()), "#,##0.00"));
			sqlCommand.Parameters.AddWithValue("@nt_contribution", Strings.Format(Conversions.ToDecimal(txtNTContribution.Text.Trim()), "#,##0.00"));
			sqlCommand.Parameters.AddWithValue("@t_13th_month", Strings.Format(Conversions.ToDecimal(txtT13thMonth.Text.Trim()), "#,##0.00"));
			sqlCommand.Parameters.AddWithValue("@t_basic_salary", Strings.Format(Conversions.ToDecimal(txtTBasicSalary.Text.Trim()), "#,##0.00"));
			sqlCommand.Parameters.AddWithValue("@t_other_compensation", Strings.Format(Conversions.ToDecimal(txtTOtherCompensation.Text.Trim()), "#,##0.00"));
			sqlCommand.Parameters.AddWithValue("@tax_withheld", Strings.Format(Conversions.ToDecimal(txtTaxWithheld.Text.Trim()), "#,##0.00"));
			sqlCommand.Parameters.AddWithValue("@encoded_by", Conversions.ToInteger(modVariable.strShareCurrentEmployee));
			lblFormNumber.Text = Conversions.ToString(sqlCommand.ExecuteScalar());
			modFunctions.AddProcess(strAccessForm, 1, Conversions.ToDecimal(lblFormNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneAddInfo();
			ModeEnable();
			ModeEdit();
			cmbEmployee.Focus();
		}
	}

	public override void ProcessVoid()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		blnPass = true;
		sqlCommand.Connection = myConnection;
		if (modFunctions.DeterminePayrollPost(intPeriodYear, intPeriodMonth))
		{
			modMessages.PostPeriodError(new DateTime(Conversions.ToInteger(lblPeriodYearData.Text), Convert.ToInt32(nudOtherMonth.Value), 1));
			blnPass = false;
		}
		if (blnPass && modMessages.DeleteMessage() == 1)
		{
			Enabled = false;
			myConnection.Open();
			sqlCommand.Connection = myConnection;
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.CommandText = "DELETE FROM Previous_Employment WHERE form_no = @form_no";
			sqlCommand.Parameters.AddWithValue("@form_no", lblFormNumber.Text.Trim());
			sqlCommand.ExecuteNonQuery();
			modFunctions.AddProcess(strAccessForm, 2, Conversions.ToDecimal(lblFormNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneDeleteInfo();
			ClearInfo();
			ModeAdd();
			cmbEmployee.Focus();
		}
	}

	public override void ProcessUpdate()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = myConnection;
		blnPass = true;
		ValidateData();
		if (!blnPass)
		{
			return;
		}
		myConnection.Open();
		sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject("SELECT * FROM Previous_Employment WHERE form_no <> " + lblFormNumber.Text.Trim() + " AND period_year = " + Conversions.ToString(intPeriodYear) + " AND period_month = " + Conversions.ToString(nudOtherMonth.Value) + " AND employee_code = ", cmbEmployee.SelectedValue));
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.ExistError("PERIOD MONTH");
			nudOtherMonth.Focus();
			return;
		}
		sqlDataReader.Close();
		myConnection.Close();
		if (modMessages.UpdateMessage() == 1)
		{
			Enabled = false;
			myConnection.Open();
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.CommandText = "UPDATE Previous_Employment SET employee_code = @employee_code, period_year = @period_year, period_month = @period_month, mwe = @mwe, employer_name = @employer_name, employer_tin = @employer_tin, employer_address = @employer_address, employer_zip_code = @employer_zip_code, nt_basic_salary = nt_basic_salary, nt_holiday = @nt_holiday, nt_ot = @nt_ot, nt_nd = @nt_nd, nt_hazard = @nt_hazard, nt_13th_month = @nt_13th_month, nt_de_minimis = @nt_de_minimis, nt_contribution = @nt_contribution, nt_other_compensation = @nt_other_compensation, t_13th_month = @t_13th_month, t_basic_salary = @t_basic_salary, t_other_compensation = @t_other_compensation, tax_withheld = @tax_withheld, encoded_by = @encoded_by, updated_date = @updated_date WHERE form_no = @form_no";
			sqlCommand.Parameters.AddWithValue("@updated_date", DateAndTime.Now);
			lblUpdateDate.Text = "UD " + Strings.Format(DateAndTime.Now, "MM/dd/yyyy hh:mm:ss");
			sqlCommand.Parameters.AddWithValue("@form_no", lblFormNumber.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@employee_code", RuntimeHelpers.GetObjectValue(cmbEmployee.SelectedValue));
			sqlCommand.Parameters.AddWithValue("@period_year", intPeriodYear);
			sqlCommand.Parameters.AddWithValue("@period_month", nudOtherMonth.Value);
			if (optNo.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@mwe", "N");
			}
			else
			{
				sqlCommand.Parameters.AddWithValue("@mwe", "Y");
			}
			sqlCommand.Parameters.AddWithValue("@employer_name", txtName.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@employer_tin", txtTIN.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@employer_address", txtAddress.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@employer_zip_code", txtZIPCode.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@nt_basic_salary", Strings.Format(Conversions.ToDecimal(txtNTBasicSalary.Text.Trim()), "#,##0.00"));
			sqlCommand.Parameters.AddWithValue("@nt_holiday", Strings.Format(Conversions.ToDecimal(txtNTHoliday.Text.Trim()), "#,##0.00"));
			sqlCommand.Parameters.AddWithValue("@nt_ot", Strings.Format(Conversions.ToDecimal(txtNTOT.Text.Trim()), "#,##0.00"));
			sqlCommand.Parameters.AddWithValue("@nt_nd", Strings.Format(Conversions.ToDecimal(txtNTND.Text.Trim()), "#,##0.00"));
			sqlCommand.Parameters.AddWithValue("@nt_hazard", Strings.Format(Conversions.ToDecimal(txtNTHazard.Text.Trim()), "#,##0.00"));
			sqlCommand.Parameters.AddWithValue("@nt_13th_month", Strings.Format(Conversions.ToDecimal(txtNT13thMonth.Text.Trim()), "#,##0.00"));
			sqlCommand.Parameters.AddWithValue("@nt_de_minimis", Strings.Format(Conversions.ToDecimal(txtNTDeMinimis.Text.Trim()), "#,##0.00"));
			sqlCommand.Parameters.AddWithValue("@nt_other_compensation", Strings.Format(Conversions.ToDecimal(txtNTOtherCompensation.Text.Trim()), "#,##0.00"));
			sqlCommand.Parameters.AddWithValue("@nt_contribution", Strings.Format(Conversions.ToDecimal(txtNTContribution.Text.Trim()), "#,##0.00"));
			sqlCommand.Parameters.AddWithValue("@t_13th_month", Strings.Format(Conversions.ToDecimal(txtT13thMonth.Text.Trim()), "#,##0.00"));
			sqlCommand.Parameters.AddWithValue("@t_basic_salary", Strings.Format(Conversions.ToDecimal(txtTBasicSalary.Text.Trim()), "#,##0.00"));
			sqlCommand.Parameters.AddWithValue("@t_other_compensation", Strings.Format(Conversions.ToDecimal(txtTOtherCompensation.Text.Trim()), "#,##0.00"));
			sqlCommand.Parameters.AddWithValue("@tax_withheld", Strings.Format(Conversions.ToDecimal(txtTaxWithheld.Text.Trim()), "#,##0.00"));
			sqlCommand.Parameters.AddWithValue("@encoded_by", Conversions.ToInteger(modVariable.strShareCurrentEmployee));
			sqlCommand.ExecuteNonQuery();
			modFunctions.AddProcess(strAccessForm, 3, Conversions.ToDecimal(lblFormNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneUpdateInfo();
			cmbEmployee.Focus();
		}
	}

	private void ValidateData()
	{
		txtName.Text = Strings.Replace(txtName.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtTIN.Text = Strings.Replace(txtTIN.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtAddress.Text = Strings.Replace(txtAddress.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtZIPCode.Text = Strings.Replace(txtZIPCode.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtNTBasicSalary.Text = Strings.Replace(txtNTBasicSalary.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtNTHoliday.Text = Strings.Replace(txtNTHoliday.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtNTOT.Text = Strings.Replace(txtNTOT.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtNTND.Text = Strings.Replace(txtNTND.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtNTHazard.Text = Strings.Replace(txtNTHazard.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtNT13thMonth.Text = Strings.Replace(txtNT13thMonth.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtNTDeMinimis.Text = Strings.Replace(txtNTDeMinimis.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtNTContribution.Text = Strings.Replace(txtNTContribution.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtNTOtherCompensation.Text = Strings.Replace(txtNTOtherCompensation.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtT13thMonth.Text = Strings.Replace(txtT13thMonth.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtTBasicSalary.Text = Strings.Replace(txtTBasicSalary.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtTOtherCompensation.Text = Strings.Replace(txtTOtherCompensation.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtTaxWithheld.Text = Strings.Replace(txtTaxWithheld.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		if (cmbEmployee.Items.Count == 0)
		{
			modMessages.BlankError("EMPLOYEE");
			blnPass = false;
			cmbEmployee.Focus();
		}
		string strFieldName = lblName.Text;
		ref bool reference = ref blnPass;
		TextBox o = txtName;
		modValidation.NotBlank(strFieldName, ref reference, ref o);
		txtName = (ccTextBox)o;
		string strFieldName2 = lblTIN.Text;
		ref bool reference2 = ref blnPass;
		o = txtTIN;
		modValidation.NotBlank(strFieldName2, ref reference2, ref o);
		txtTIN = (ccTextBox)o;
		string strFieldName3 = lblAddress.Text;
		ref bool reference3 = ref blnPass;
		o = txtAddress;
		modValidation.NotBlank(strFieldName3, ref reference3, ref o);
		txtAddress = (ccTextBox)o;
		string strFieldName4 = lblZIPCode.Text;
		ref bool reference4 = ref blnPass;
		o = txtZIPCode;
		modValidation.NotNumber(strFieldName4, ref reference4, ref o, blnRequired: true);
		txtZIPCode = (ccTextBox)o;
		string strFieldName5 = lblTaxWithheld.Text;
		ref bool reference5 = ref blnPass;
		o = txtTaxWithheld;
		modValidation.NotNumberZeroOK(strFieldName5, ref reference5, ref o, blnRequired: true, blnFraction: true);
		txtTaxWithheld = (ccTextBox)o;
		string strFieldName6 = "[Non-Taxable] " + lblNTBasicSalary.Text;
		ref bool reference6 = ref blnPass;
		o = txtNTBasicSalary;
		modValidation.NotNumberZeroOK(strFieldName6, ref reference6, ref o, blnRequired: true, blnFraction: true);
		txtNTBasicSalary = (ccTextBox)o;
		string strFieldName7 = "[Non-Taxable] " + lblNTHoliday.Text;
		ref bool reference7 = ref blnPass;
		o = txtNTHoliday;
		modValidation.NotNumberZeroOK(strFieldName7, ref reference7, ref o, blnRequired: true, blnFraction: true);
		txtNTHoliday = (ccTextBox)o;
		string strFieldName8 = "[Non-Taxable] " + lblNTOT.Text;
		ref bool reference8 = ref blnPass;
		o = txtNTOT;
		modValidation.NotNumberZeroOK(strFieldName8, ref reference8, ref o, blnRequired: true, blnFraction: true);
		txtNTOT = (ccTextBox)o;
		string strFieldName9 = "[Non-Taxable] " + lblNTND.Text;
		ref bool reference9 = ref blnPass;
		o = txtNTND;
		modValidation.NotNumberZeroOK(strFieldName9, ref reference9, ref o, blnRequired: true, blnFraction: true);
		txtNTND = (ccTextBox)o;
		string strFieldName10 = "[Non-Taxable] " + lblNTHazard.Text;
		ref bool reference10 = ref blnPass;
		o = txtNTHazard;
		modValidation.NotNumberZeroOK(strFieldName10, ref reference10, ref o, blnRequired: true, blnFraction: true);
		txtNTHazard = (ccTextBox)o;
		string strFieldName11 = "[Non-Taxable] " + lblNT13thMonth.Text;
		ref bool reference11 = ref blnPass;
		o = txtNT13thMonth;
		modValidation.NotNumberZeroOK(strFieldName11, ref reference11, ref o, blnRequired: true, blnFraction: true);
		txtNT13thMonth = (ccTextBox)o;
		string strFieldName12 = "[Non-Taxable] " + lblNTDeMinimis.Text;
		ref bool reference12 = ref blnPass;
		o = txtNTDeMinimis;
		modValidation.NotNumberZeroOK(strFieldName12, ref reference12, ref o, blnRequired: true, blnFraction: true);
		txtNTDeMinimis = (ccTextBox)o;
		string strFieldName13 = "[Non-Taxable] " + lblNTContribution.Text;
		ref bool reference13 = ref blnPass;
		o = txtNTContribution;
		modValidation.NotNumberZeroOK(strFieldName13, ref reference13, ref o, blnRequired: true, blnFraction: true);
		txtNTContribution = (ccTextBox)o;
		string strFieldName14 = "[Non-Taxable] " + lblNTOtherCompensation.Text;
		ref bool reference14 = ref blnPass;
		o = txtNTOtherCompensation;
		modValidation.NotNumberZeroOK(strFieldName14, ref reference14, ref o, blnRequired: true, blnFraction: true);
		txtNTOtherCompensation = (ccTextBox)o;
		string strFieldName15 = "[Taxable] " + lblT13thMonth.Text;
		ref bool reference15 = ref blnPass;
		o = txtT13thMonth;
		modValidation.NotNumberZeroOK(strFieldName15, ref reference15, ref o, blnRequired: true, blnFraction: true);
		txtT13thMonth = (ccTextBox)o;
		string strFieldName16 = "[Taxable] " + lblTBasicSalary.Text;
		ref bool reference16 = ref blnPass;
		o = txtTBasicSalary;
		modValidation.NotNumberZeroOK(strFieldName16, ref reference16, ref o, blnRequired: true, blnFraction: true);
		txtTBasicSalary = (ccTextBox)o;
		string strFieldName17 = "[Taxable] " + lblTOtherCompensation.Text;
		ref bool reference17 = ref blnPass;
		o = txtTOtherCompensation;
		modValidation.NotNumberZeroOK(strFieldName17, ref reference17, ref o, blnRequired: true, blnFraction: true);
		txtTOtherCompensation = (ccTextBox)o;
		if (modFunctions.DeterminePost(new DateTime(Conversions.ToInteger(lblPeriodYearData.Text), Convert.ToInt32(nudOtherMonth.Value), 1)))
		{
			modMessages.PostStyle2Error(new DateTime(Conversions.ToInteger(lblPeriodYearData.Text), Convert.ToInt32(nudOtherMonth.Value), 1));
			blnPass = false;
		}
		if (modFunctions.DeterminePayrollPost(intPeriodYear, intPeriodMonth))
		{
			modMessages.PostPeriodError(new DateTime(Conversions.ToInteger(lblPeriodYearData.Text), Convert.ToInt32(nudOtherMonth.Value), 1));
			blnPass = false;
		}
	}

	private void frmTSPreviousEmployment_Activated(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string text = "";
		if (Operators.CompareString(modVariable.strShareSearchCodeNumber, "", TextCompare: false) != 0)
		{
			ModeEdit();
			ModeEnable();
			text = " UNION SELECT code, RTRIM(RTRIM(last_name) + ', ' + RTRIM(first_name) + ' ' + RTRIM(middle_name) + ' ' + RTRIM(suffix)) AS name FROM Employee INNER JOIN Previous_Employment ON Employee.code = Previous_Employment.employee_code WHERE form_no = " + modVariable.strShareSearchCodeNumber;
			ComboBox o = cmbEmployee;
			modFunctions.FillEmployedCombo("Employee", ref o, Conversions.ToDate("01/01/0001"), Conversions.ToDate("01/01/0001"), text, "O");
			cmbEmployee = o;
			lblDateSet.Visible = false;
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandText = "SELECT * FROM Previous_Employment WHERE form_no = " + modVariable.strShareSearchCodeNumber;
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				lblFormNumber.Text = Conversions.ToString(sqlDataReader.GetValue(0));
				lblDateData.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(1)), "MM/dd/yyyy");
				cmbEmployee.SelectedValue = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(2));
				intPeriodYear = Conversions.ToInteger(sqlDataReader.GetValue(3));
				lblPeriodYearData.Text = Strings.Format(intPeriodYear, "0000");
				nudOtherMonth.Value = Conversions.ToDecimal(sqlDataReader.GetValue(4));
				intPeriodMonth = Conversions.ToInteger(sqlDataReader.GetValue(4));
				object value = sqlDataReader.GetValue(5);
				if (Operators.ConditionalCompareObjectEqual(value, "N", TextCompare: false))
				{
					optNo.Checked = true;
				}
				else if (Operators.ConditionalCompareObjectEqual(value, "Y", TextCompare: false))
				{
					optYes.Checked = true;
				}
				txtName.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(6)));
				txtTIN.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(7)));
				txtAddress.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(8)));
				txtZIPCode.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(9)));
				txtNTBasicSalary.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(10)), "#,##0.00");
				txtNTHoliday.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(11)), "#,##0.00");
				txtNTOT.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(12)), "#,##0.00");
				txtNTND.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(13)), "#,##0.00");
				txtNTHazard.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(14)), "#,##0.00");
				txtNT13thMonth.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(15)), "#,##0.00");
				txtNTDeMinimis.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(16)), "#,##0.00");
				txtNTContribution.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(17)), "#,##0.00");
				txtNTOtherCompensation.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(18)), "#,##0.00");
				txtT13thMonth.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(19)), "#,##0.00");
				txtTBasicSalary.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(20)), "#,##0.00");
				txtTOtherCompensation.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(21)), "#,##0.00");
				txtTaxWithheld.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(22)), "#,##0.00");
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(24))))
				{
					lblUpdateDate.Text = "";
				}
				else
				{
					lblUpdateDate.Text = "UD " + Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(24)), "MM/dd/yyyy hh:mm:ss");
				}
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			if (modFunctions.DeterminePost(new DateTime(Conversions.ToInteger(lblPeriodYearData.Text), Convert.ToInt32(nudOtherMonth.Value), 1)))
			{
				picLock.Visible = true;
				btnUpdate.Enabled = false;
				btnVoid.Enabled = false;
			}
			else
			{
				picLock.Visible = false;
			}
			modVariable.strShareSearchCodeNumber = "";
			cmbEmployee.Focus();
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

	private void frmTSPreviousEmployment_Load(object sender, EventArgs e)
	{
		txtName.lblAssign = lblName;
		txtTIN.lblAssign = lblTIN;
		txtAddress.lblAssign = lblAddress;
		txtZIPCode.lblAssign = lblZIPCode;
		txtTaxWithheld.lblAssign = lblTaxWithheld;
		txtNTBasicSalary.lblAssign = lblNTBasicSalary;
		txtNTHoliday.lblAssign = lblNTHoliday;
		txtNTOT.lblAssign = lblNTOT;
		txtNTND.lblAssign = lblNTND;
		txtNTHazard.lblAssign = lblNTHazard;
		txtNT13thMonth.lblAssign = lblNT13thMonth;
		txtNTDeMinimis.lblAssign = lblNTDeMinimis;
		txtNTContribution.lblAssign = lblNTContribution;
		txtNTOtherCompensation.lblAssign = lblNTOtherCompensation;
		txtT13thMonth.lblAssign = lblT13thMonth;
		txtTBasicSalary.lblAssign = lblTBasicSalary;
		txtTOtherCompensation.lblAssign = lblTOtherCompensation;
		ComboBox o = cmbEmployee;
		modFunctions.FillEmployedCombo("Employee", ref o, datSetBegin, datSetEnd, "", "O");
		cmbEmployee = o;
		lblDateSet.Text = Strings.Format(datSetBegin, "MMMM dd, yyyy") + " - " + Strings.Format(datSetEnd, "MMMM dd, yyyy");
		lblPeriodYearData.Text = Strings.Format(intPeriodYear, "0000");
	}

	private void cmbEmployee_SelectedValueChanged(object sender, EventArgs e)
	{
		int intEmployeeCode = Conversions.ToInteger(cmbEmployee.SelectedValue);
		PictureBox pictureBox = picProfile;
		PictureBox pictureBox2 = picDefault;
		modFunctions.SetEmployeePicture(intEmployeeCode, ref pictureBox, ref pictureBox2);
		picDefault = pictureBox2;
		picProfile = pictureBox;
	}

	private void optYes_CheckedChanged(object sender, EventArgs e)
	{
		if (optYes.Checked)
		{
			txtNTBasicSalary.Enabled = true;
			txtNTHoliday.Enabled = true;
			txtNTOT.Enabled = true;
			txtNTND.Enabled = true;
			txtNTHazard.Enabled = true;
			txtTBasicSalary.Enabled = false;
			txtTaxWithheld.Enabled = false;
			txtTBasicSalary.Text = Conversions.ToString(0);
			txtTaxWithheld.Text = Conversions.ToString(0);
		}
	}

	private void optNo_CheckedChanged(object sender, EventArgs e)
	{
		if (optNo.Checked)
		{
			txtNTBasicSalary.Enabled = false;
			txtNTHoliday.Enabled = false;
			txtNTOT.Enabled = false;
			txtNTND.Enabled = false;
			txtNTHazard.Enabled = false;
			txtNTBasicSalary.Text = Conversions.ToString(0);
			txtNTHoliday.Text = Conversions.ToString(0);
			txtNTOT.Text = Conversions.ToString(0);
			txtNTND.Text = Conversions.ToString(0);
			txtNTHazard.Text = Conversions.ToString(0);
			txtTBasicSalary.Enabled = true;
			txtTaxWithheld.Enabled = true;
		}
	}
}
