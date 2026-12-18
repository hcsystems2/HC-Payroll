using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Payroll_App.My.Resources;

namespace Payroll_App;

[DesignerGenerated]
public class frmRFEmployee : frmAUD
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[CompilerGenerated]
	[AccessedThroughProperty("grpName")]
	private GroupBox _grpName;

	[CompilerGenerated]
	[AccessedThroughProperty("lblLastName")]
	private Label _lblLastName;

	[CompilerGenerated]
	[AccessedThroughProperty("txtLastName")]
	private ccTextBox _txtLastName;

	[CompilerGenerated]
	[AccessedThroughProperty("lblMiddleName")]
	private Label _lblMiddleName;

	[CompilerGenerated]
	[AccessedThroughProperty("txtMiddleName")]
	private ccTextBox _txtMiddleName;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFirstName")]
	private Label _lblFirstName;

	[CompilerGenerated]
	[AccessedThroughProperty("txtFirstName")]
	private ccTextBox _txtFirstName;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSuffix")]
	private Label _lblSuffix;

	[CompilerGenerated]
	[AccessedThroughProperty("txtSuffix")]
	private ccTextBox _txtSuffix;

	[CompilerGenerated]
	[AccessedThroughProperty("grpContact")]
	private GroupBox _grpContact;

	[CompilerGenerated]
	[AccessedThroughProperty("lblEmail")]
	private Label _lblEmail;

	[CompilerGenerated]
	[AccessedThroughProperty("txtEmail")]
	private ccTextBox _txtEmail;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPhone")]
	private Label _lblPhone;

	[CompilerGenerated]
	[AccessedThroughProperty("txtPhone")]
	private ccTextBox _txtPhone;

	[CompilerGenerated]
	[AccessedThroughProperty("grpAccount")]
	private GroupBox _grpAccount;

	[CompilerGenerated]
	[AccessedThroughProperty("lblGender")]
	private Label _lblGender;

	[CompilerGenerated]
	[AccessedThroughProperty("lblBirthdate")]
	private Label _lblBirthdate;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCodeNumber")]
	private Label _lblCodeNumber;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlGender")]
	private Panel _pnlGender;

	[CompilerGenerated]
	[AccessedThroughProperty("optFemale")]
	private RadioButton _optFemale;

	[CompilerGenerated]
	[AccessedThroughProperty("optMale")]
	private RadioButton _optMale;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpBirthdate")]
	private DateTimePicker _dtpBirthdate;

	[CompilerGenerated]
	[AccessedThroughProperty("grpGovernmentIDDetail")]
	private GroupBox _grpGovernmentIDDetail;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPagibig")]
	private Label _lblPagibig;

	[CompilerGenerated]
	[AccessedThroughProperty("txtPagibig")]
	private ccTextBox _txtPagibig;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPhilhealth")]
	private Label _lblPhilhealth;

	[CompilerGenerated]
	[AccessedThroughProperty("txtPhilhealth")]
	private ccTextBox _txtPhilhealth;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSSS")]
	private Label _lblSSS;

	[CompilerGenerated]
	[AccessedThroughProperty("txtSSS")]
	private ccTextBox _txtSSS;

	[CompilerGenerated]
	[AccessedThroughProperty("lblTIN")]
	private Label _lblTIN;

	[CompilerGenerated]
	[AccessedThroughProperty("txtTIN")]
	private ccTextBox _txtTIN;

	[CompilerGenerated]
	[AccessedThroughProperty("lblStreet")]
	private Label _lblStreet;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCity")]
	private Label _lblCity;

	[CompilerGenerated]
	[AccessedThroughProperty("lblProvince")]
	private Label _lblProvince;

	[CompilerGenerated]
	[AccessedThroughProperty("txtStreet")]
	private TextBox _txtStreet;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbCity")]
	private ComboBox _cmbCity;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbProvince")]
	private ComboBox _cmbProvince;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbCivilStatus")]
	private ComboBox _cmbCivilStatus;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCivilStatus")]
	private Label _lblCivilStatus;

	[CompilerGenerated]
	[AccessedThroughProperty("btnSalaryRate")]
	private Button _btnSalaryRate;

	[CompilerGenerated]
	[AccessedThroughProperty("btnChildren")]
	private Button _btnChildren;

	[CompilerGenerated]
	[AccessedThroughProperty("btnEmployment")]
	private Button _btnEmployment;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTaxStatus")]
	private Button _btnTaxStatus;

	[CompilerGenerated]
	[AccessedThroughProperty("picDefault")]
	private PictureBox _picDefault;

	[CompilerGenerated]
	[AccessedThroughProperty("picProfile")]
	private PictureBox _picProfile;

	[CompilerGenerated]
	[AccessedThroughProperty("txtPath")]
	private TextBox _txtPath;

	[CompilerGenerated]
	[AccessedThroughProperty("OFDialog")]
	private OpenFileDialog _OFDialog;

	[CompilerGenerated]
	[AccessedThroughProperty("btnDeMinimisBenefit")]
	private Button _btnDeMinimisBenefit;

	[CompilerGenerated]
	[AccessedThroughProperty("txtUnifed")]
	private ccTextBox _txtUnifed;

	[CompilerGenerated]
	[AccessedThroughProperty("lblUnifed")]
	private Label _lblUnifed;

	[CompilerGenerated]
	[AccessedThroughProperty("grpEmergencyContact")]
	private GroupBox _grpEmergencyContact;

	[CompilerGenerated]
	[AccessedThroughProperty("lblEmergencyRelation")]
	private Label _lblEmergencyRelation;

	[CompilerGenerated]
	[AccessedThroughProperty("txtEmergencyRelation")]
	private ccTextBox _txtEmergencyRelation;

	[CompilerGenerated]
	[AccessedThroughProperty("lblEmergencyAddress")]
	private Label _lblEmergencyAddress;

	[CompilerGenerated]
	[AccessedThroughProperty("lblEmergencyName")]
	private Label _lblEmergencyName;

	[CompilerGenerated]
	[AccessedThroughProperty("lblEmergencyPhone")]
	private Label _lblEmergencyPhone;

	[CompilerGenerated]
	[AccessedThroughProperty("txtEmergencyPhone")]
	private ccTextBox _txtEmergencyPhone;

	[CompilerGenerated]
	[AccessedThroughProperty("txtEmergencyName")]
	private ccTextBox _txtEmergencyName;

	[CompilerGenerated]
	[AccessedThroughProperty("lblInfo")]
	private Label _lblInfo;

	[CompilerGenerated]
	[AccessedThroughProperty("txtEmergencyAddress")]
	private ccTextBox _txtEmergencyAddress;

	[CompilerGenerated]
	[AccessedThroughProperty("txtCompanyID")]
	private ccTextBox _txtCompanyID;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCompanyID")]
	private Label _lblCompanyID;

	[CompilerGenerated]
	[AccessedThroughProperty("txtAlias")]
	private ccTextBox _txtAlias;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAlias")]
	private Label _lblAlias;

	[CompilerGenerated]
	[AccessedThroughProperty("btnLeave")]
	private Button _btnLeave;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAsteriskFirstName")]
	private Label _lblAsteriskFirstName;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAsteriskPagibig")]
	private Label _lblAsteriskPagibig;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAsteriskPhilhealth")]
	private Label _lblAsteriskPhilhealth;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAsteriskSSS")]
	private Label _lblAsteriskSSS;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAsteriskTIN")]
	private Label _lblAsteriskTIN;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAsteriskLastName")]
	private Label _lblAsteriskLastName;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAsteriskMiddleName")]
	private Label _lblAsteriskMiddleName;

	[CompilerGenerated]
	[AccessedThroughProperty("grpCompanyIssue")]
	private GroupBox _grpCompanyIssue;

	[CompilerGenerated]
	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[CompilerGenerated]
	[AccessedThroughProperty("lblATMNo")]
	private Label _lblATMNo;

	[CompilerGenerated]
	[AccessedThroughProperty("txtATMNo")]
	private ccTextBox _txtATMNo;

	[CompilerGenerated]
	[AccessedThroughProperty("grpPhilhealth")]
	private GroupBox _grpPhilhealth;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpStartDate")]
	private DateTimePicker _dtpStartDate;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlPhilhealth")]
	private Panel _pnlPhilhealth;

	[CompilerGenerated]
	[AccessedThroughProperty("optYes")]
	private RadioButton _optYes;

	[CompilerGenerated]
	[AccessedThroughProperty("optNo")]
	private RadioButton _optNo;

	[CompilerGenerated]
	[AccessedThroughProperty("lblStartDate")]
	private Label _lblStartDate;

	[CompilerGenerated]
	[AccessedThroughProperty("grpSSS")]
	private GroupBox _grpSSS;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpSSSStartDate")]
	private DateTimePicker _dtpSSSStartDate;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlSSS")]
	private Panel _pnlSSS;

	[CompilerGenerated]
	[AccessedThroughProperty("optSSSYes")]
	private RadioButton _optSSSYes;

	[CompilerGenerated]
	[AccessedThroughProperty("optSSSNo")]
	private RadioButton _optSSSNo;

	[CompilerGenerated]
	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSSSStartDate")]
	private Label _lblSSSStartDate;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFreezeStatus")]
	private Label _lblFreezeStatus;

	[CompilerGenerated]
	[AccessedThroughProperty("btnManualBase")]
	private Button _btnManualBase;

	[CompilerGenerated]
	[AccessedThroughProperty("btnBenefitUO")]
	private Button _btnBenefitUO;

	[CompilerGenerated]
	[AccessedThroughProperty("btnInsurance")]
	private Button _btnInsurance;

	[CompilerGenerated]
	[AccessedThroughProperty("lblLifeMember")]
	private Label _lblLifeMember;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNationalID")]
	private ccTextBox _txtNationalID;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNationalID")]
	private Label _lblNationalID;

	[CompilerGenerated]
	[AccessedThroughProperty("btnOtherInfo")]
	private Button _btnOtherInfo;

	[CompilerGenerated]
	[AccessedThroughProperty("btnDocument")]
	private Button _btnDocument;

	[CompilerGenerated]
	[AccessedThroughProperty("btnAdjustment")]
	private Button _btnAdjustment;

	[CompilerGenerated]
	[AccessedThroughProperty("btnBenefit")]
	private Button _btnBenefit;

	private frmRFEmployeeChildren ChildrenForm;

	private frmRFEmployeeEmployment EmploymentForm;

	private frmRFEmployeeSalaryRate SalaryDetailForm;

	private frmRFEmployeeBenefitUO BenefitUOForm;

	private frmRFEmployeeBenefit BenefitForm;

	private frmRFEmployeeDeMinimisBenefit DeMinimisBenefitDetailForm;

	private frmRFEmployeeAdjustment AdjustmentForm;

	private frmRFEmployeeTaxStatus TaxStatusForm;

	private frmRFEmployeeLeave LeaveForm;

	private frmRFEmployeeManualBase ManualBaseForm;

	private frmRFEmployeeInsurance InsuranceForm;

	private frmRFEmployeeOther EmployeeOtherForm;

	private frmRFEmployeeDocuments EmployeeDocument;

	private bool blnPass;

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

	internal virtual Label lblLastName
	{
		[CompilerGenerated]
		get
		{
			return _lblLastName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblLastName = value;
		}
	}

	internal virtual ccTextBox txtLastName
	{
		[CompilerGenerated]
		get
		{
			return _txtLastName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtLastName = value;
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

	internal virtual ccTextBox txtMiddleName
	{
		[CompilerGenerated]
		get
		{
			return _txtMiddleName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtMiddleName = value;
		}
	}

	internal virtual Label lblFirstName
	{
		[CompilerGenerated]
		get
		{
			return _lblFirstName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblFirstName = value;
		}
	}

	internal virtual ccTextBox txtFirstName
	{
		[CompilerGenerated]
		get
		{
			return _txtFirstName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtFirstName = value;
		}
	}

	internal virtual Label lblSuffix
	{
		[CompilerGenerated]
		get
		{
			return _lblSuffix;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblSuffix = value;
		}
	}

	internal virtual ccTextBox txtSuffix
	{
		[CompilerGenerated]
		get
		{
			return _txtSuffix;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtSuffix = value;
		}
	}

	internal virtual GroupBox grpContact
	{
		[CompilerGenerated]
		get
		{
			return _grpContact;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpContact = value;
		}
	}

	internal virtual Label lblEmail
	{
		[CompilerGenerated]
		get
		{
			return _lblEmail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblEmail = value;
		}
	}

	internal virtual ccTextBox txtEmail
	{
		[CompilerGenerated]
		get
		{
			return _txtEmail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtEmail = value;
		}
	}

	internal virtual Label lblPhone
	{
		[CompilerGenerated]
		get
		{
			return _lblPhone;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblPhone = value;
		}
	}

	internal virtual ccTextBox txtPhone
	{
		[CompilerGenerated]
		get
		{
			return _txtPhone;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtPhone = value;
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

	internal virtual Label lblGender
	{
		[CompilerGenerated]
		get
		{
			return _lblGender;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblGender = value;
		}
	}

	internal virtual Label lblBirthdate
	{
		[CompilerGenerated]
		get
		{
			return _lblBirthdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblBirthdate = value;
		}
	}

	internal virtual Label lblCodeNumber
	{
		[CompilerGenerated]
		get
		{
			return _lblCodeNumber;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCodeNumber = value;
		}
	}

	internal virtual Panel pnlGender
	{
		[CompilerGenerated]
		get
		{
			return _pnlGender;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlGender = value;
		}
	}

	internal virtual RadioButton optFemale
	{
		[CompilerGenerated]
		get
		{
			return _optFemale;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optFemale = value;
		}
	}

	internal virtual RadioButton optMale
	{
		[CompilerGenerated]
		get
		{
			return _optMale;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optMale = value;
		}
	}

	internal virtual DateTimePicker dtpBirthdate
	{
		[CompilerGenerated]
		get
		{
			return _dtpBirthdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_dtpBirthdate = value;
		}
	}

	internal virtual GroupBox grpGovernmentIDDetail
	{
		[CompilerGenerated]
		get
		{
			return _grpGovernmentIDDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpGovernmentIDDetail = value;
		}
	}

	internal virtual Label lblPagibig
	{
		[CompilerGenerated]
		get
		{
			return _lblPagibig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblPagibig = value;
		}
	}

	internal virtual ccTextBox txtPagibig
	{
		[CompilerGenerated]
		get
		{
			return _txtPagibig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtPagibig = value;
		}
	}

	internal virtual Label lblPhilhealth
	{
		[CompilerGenerated]
		get
		{
			return _lblPhilhealth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblPhilhealth = value;
		}
	}

	internal virtual ccTextBox txtPhilhealth
	{
		[CompilerGenerated]
		get
		{
			return _txtPhilhealth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtPhilhealth = value;
		}
	}

	internal virtual Label lblSSS
	{
		[CompilerGenerated]
		get
		{
			return _lblSSS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblSSS = value;
		}
	}

	internal virtual ccTextBox txtSSS
	{
		[CompilerGenerated]
		get
		{
			return _txtSSS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtSSS = value;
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

	internal virtual Label lblStreet
	{
		[CompilerGenerated]
		get
		{
			return _lblStreet;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblStreet = value;
		}
	}

	internal virtual Label lblCity
	{
		[CompilerGenerated]
		get
		{
			return _lblCity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCity = value;
		}
	}

	internal virtual Label lblProvince
	{
		[CompilerGenerated]
		get
		{
			return _lblProvince;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblProvince = value;
		}
	}

	internal virtual TextBox txtStreet
	{
		[CompilerGenerated]
		get
		{
			return _txtStreet;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtStreet = value;
		}
	}

	internal virtual ComboBox cmbCity
	{
		[CompilerGenerated]
		get
		{
			return _cmbCity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbCity = value;
		}
	}

	internal virtual ComboBox cmbProvince
	{
		[CompilerGenerated]
		get
		{
			return _cmbProvince;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = cmbProvince_SelectedIndexChanged;
			ComboBox comboBox = _cmbProvince;
			if (comboBox != null)
			{
				comboBox.SelectedValueChanged -= value2;
			}
			_cmbProvince = value;
			comboBox = _cmbProvince;
			if (comboBox != null)
			{
				comboBox.SelectedValueChanged += value2;
			}
		}
	}

	internal virtual ComboBox cmbCivilStatus
	{
		[CompilerGenerated]
		get
		{
			return _cmbCivilStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbCivilStatus = value;
		}
	}

	internal virtual Label lblCivilStatus
	{
		[CompilerGenerated]
		get
		{
			return _lblCivilStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCivilStatus = value;
		}
	}

	internal virtual Button btnSalaryRate
	{
		[CompilerGenerated]
		get
		{
			return _btnSalaryRate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnSalaryDetail_Click;
			Button button = _btnSalaryRate;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnSalaryRate = value;
			button = _btnSalaryRate;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnChildren
	{
		[CompilerGenerated]
		get
		{
			return _btnChildren;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnChildren_Click;
			Button button = _btnChildren;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnChildren = value;
			button = _btnChildren;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnEmployment
	{
		[CompilerGenerated]
		get
		{
			return _btnEmployment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnEmployment_Click;
			Button button = _btnEmployment;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnEmployment = value;
			button = _btnEmployment;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnTaxStatus
	{
		[CompilerGenerated]
		get
		{
			return _btnTaxStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnTaxStatus_Click;
			Button button = _btnTaxStatus;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnTaxStatus = value;
			button = _btnTaxStatus;
			if (button != null)
			{
				button.Click += value2;
			}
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
			EventHandler value2 = pic_MouseEnter;
			EventHandler value3 = pic_MouseLeave;
			EventHandler value4 = picDefault_DoubleClick;
			PictureBox pictureBox = _picDefault;
			if (pictureBox != null)
			{
				pictureBox.MouseEnter -= value2;
				pictureBox.MouseLeave -= value3;
				pictureBox.Click -= value4;
			}
			_picDefault = value;
			pictureBox = _picDefault;
			if (pictureBox != null)
			{
				pictureBox.MouseEnter += value2;
				pictureBox.MouseLeave += value3;
				pictureBox.Click += value4;
			}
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
			EventHandler value2 = pic_MouseEnter;
			EventHandler value3 = pic_MouseLeave;
			EventHandler value4 = picProfile_DoubleClick;
			PictureBox pictureBox = _picProfile;
			if (pictureBox != null)
			{
				pictureBox.MouseEnter -= value2;
				pictureBox.MouseLeave -= value3;
				pictureBox.Click -= value4;
			}
			_picProfile = value;
			pictureBox = _picProfile;
			if (pictureBox != null)
			{
				pictureBox.MouseEnter += value2;
				pictureBox.MouseLeave += value3;
				pictureBox.Click += value4;
			}
		}
	}

	internal virtual TextBox txtPath
	{
		[CompilerGenerated]
		get
		{
			return _txtPath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtPath = value;
		}
	}

	internal virtual OpenFileDialog OFDialog
	{
		[CompilerGenerated]
		get
		{
			return _OFDialog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_OFDialog = value;
		}
	}

	internal virtual Button btnDeMinimisBenefit
	{
		[CompilerGenerated]
		get
		{
			return _btnDeMinimisBenefit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnDeMinimisBenefit_Click;
			Button button = _btnDeMinimisBenefit;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnDeMinimisBenefit = value;
			button = _btnDeMinimisBenefit;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual ccTextBox txtUnifed
	{
		[CompilerGenerated]
		get
		{
			return _txtUnifed;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtUnifed = value;
		}
	}

	internal virtual Label lblUnifed
	{
		[CompilerGenerated]
		get
		{
			return _lblUnifed;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblUnifed = value;
		}
	}

	internal virtual GroupBox grpEmergencyContact
	{
		[CompilerGenerated]
		get
		{
			return _grpEmergencyContact;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpEmergencyContact = value;
		}
	}

	internal virtual Label lblEmergencyRelation
	{
		[CompilerGenerated]
		get
		{
			return _lblEmergencyRelation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblEmergencyRelation = value;
		}
	}

	internal virtual ccTextBox txtEmergencyRelation
	{
		[CompilerGenerated]
		get
		{
			return _txtEmergencyRelation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtEmergencyRelation = value;
		}
	}

	internal virtual Label lblEmergencyAddress
	{
		[CompilerGenerated]
		get
		{
			return _lblEmergencyAddress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblEmergencyAddress = value;
		}
	}

	internal virtual Label lblEmergencyName
	{
		[CompilerGenerated]
		get
		{
			return _lblEmergencyName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblEmergencyName = value;
		}
	}

	internal virtual Label lblEmergencyPhone
	{
		[CompilerGenerated]
		get
		{
			return _lblEmergencyPhone;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblEmergencyPhone = value;
		}
	}

	internal virtual ccTextBox txtEmergencyPhone
	{
		[CompilerGenerated]
		get
		{
			return _txtEmergencyPhone;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtEmergencyPhone = value;
		}
	}

	internal virtual ccTextBox txtEmergencyName
	{
		[CompilerGenerated]
		get
		{
			return _txtEmergencyName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtEmergencyName = value;
		}
	}

	internal virtual Label lblInfo
	{
		[CompilerGenerated]
		get
		{
			return _lblInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblInfo = value;
		}
	}

	internal virtual ccTextBox txtEmergencyAddress
	{
		[CompilerGenerated]
		get
		{
			return _txtEmergencyAddress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtEmergencyAddress = value;
		}
	}

	internal virtual ccTextBox txtCompanyID
	{
		[CompilerGenerated]
		get
		{
			return _txtCompanyID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtCompanyID = value;
		}
	}

	internal virtual Label lblCompanyID
	{
		[CompilerGenerated]
		get
		{
			return _lblCompanyID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCompanyID = value;
		}
	}

	internal virtual ccTextBox txtAlias
	{
		[CompilerGenerated]
		get
		{
			return _txtAlias;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtAlias = value;
		}
	}

	internal virtual Label lblAlias
	{
		[CompilerGenerated]
		get
		{
			return _lblAlias;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAlias = value;
		}
	}

	internal virtual Button btnLeave
	{
		[CompilerGenerated]
		get
		{
			return _btnLeave;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnLeave_Click;
			Button button = _btnLeave;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnLeave = value;
			button = _btnLeave;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Label lblAsteriskFirstName
	{
		[CompilerGenerated]
		get
		{
			return _lblAsteriskFirstName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAsteriskFirstName = value;
		}
	}

	internal virtual Label lblAsteriskPagibig
	{
		[CompilerGenerated]
		get
		{
			return _lblAsteriskPagibig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAsteriskPagibig = value;
		}
	}

	internal virtual Label lblAsteriskPhilhealth
	{
		[CompilerGenerated]
		get
		{
			return _lblAsteriskPhilhealth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAsteriskPhilhealth = value;
		}
	}

	internal virtual Label lblAsteriskSSS
	{
		[CompilerGenerated]
		get
		{
			return _lblAsteriskSSS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAsteriskSSS = value;
		}
	}

	internal virtual Label lblAsteriskTIN
	{
		[CompilerGenerated]
		get
		{
			return _lblAsteriskTIN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAsteriskTIN = value;
		}
	}

	internal virtual Label lblAsteriskLastName
	{
		[CompilerGenerated]
		get
		{
			return _lblAsteriskLastName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAsteriskLastName = value;
		}
	}

	internal virtual Label lblAsteriskMiddleName
	{
		[CompilerGenerated]
		get
		{
			return _lblAsteriskMiddleName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAsteriskMiddleName = value;
		}
	}

	internal virtual GroupBox grpCompanyIssue
	{
		[CompilerGenerated]
		get
		{
			return _grpCompanyIssue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpCompanyIssue = value;
		}
	}

	internal virtual Label Label4
	{
		[CompilerGenerated]
		get
		{
			return _Label4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label4 = value;
		}
	}

	internal virtual Label lblATMNo
	{
		[CompilerGenerated]
		get
		{
			return _lblATMNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblATMNo = value;
		}
	}

	internal virtual ccTextBox txtATMNo
	{
		[CompilerGenerated]
		get
		{
			return _txtATMNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtATMNo = value;
		}
	}

	internal virtual GroupBox grpPhilhealth
	{
		[CompilerGenerated]
		get
		{
			return _grpPhilhealth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpPhilhealth = value;
		}
	}

	internal virtual DateTimePicker dtpStartDate
	{
		[CompilerGenerated]
		get
		{
			return _dtpStartDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_dtpStartDate = value;
		}
	}

	internal virtual Panel pnlPhilhealth
	{
		[CompilerGenerated]
		get
		{
			return _pnlPhilhealth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlPhilhealth = value;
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

	internal virtual Label lblStartDate
	{
		[CompilerGenerated]
		get
		{
			return _lblStartDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblStartDate = value;
		}
	}

	internal virtual GroupBox grpSSS
	{
		[CompilerGenerated]
		get
		{
			return _grpSSS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpSSS = value;
		}
	}

	internal virtual DateTimePicker dtpSSSStartDate
	{
		[CompilerGenerated]
		get
		{
			return _dtpSSSStartDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_dtpSSSStartDate = value;
		}
	}

	internal virtual Panel pnlSSS
	{
		[CompilerGenerated]
		get
		{
			return _pnlSSS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlSSS = value;
		}
	}

	internal virtual RadioButton optSSSYes
	{
		[CompilerGenerated]
		get
		{
			return _optSSSYes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optSSSYes_CheckedChanged;
			RadioButton radioButton = _optSSSYes;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optSSSYes = value;
			radioButton = _optSSSYes;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optSSSNo
	{
		[CompilerGenerated]
		get
		{
			return _optSSSNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optSSSNo_CheckedChanged;
			RadioButton radioButton = _optSSSNo;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optSSSNo = value;
			radioButton = _optSSSNo;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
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

	internal virtual Label lblSSSStartDate
	{
		[CompilerGenerated]
		get
		{
			return _lblSSSStartDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblSSSStartDate = value;
		}
	}

	internal virtual Label lblFreezeStatus
	{
		[CompilerGenerated]
		get
		{
			return _lblFreezeStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblFreezeStatus = value;
		}
	}

	internal virtual Button btnManualBase
	{
		[CompilerGenerated]
		get
		{
			return _btnManualBase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnManualBase_Click;
			Button button = _btnManualBase;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnManualBase = value;
			button = _btnManualBase;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnBenefitUO
	{
		[CompilerGenerated]
		get
		{
			return _btnBenefitUO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnBenefitUO_Click;
			Button button = _btnBenefitUO;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnBenefitUO = value;
			button = _btnBenefitUO;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnInsurance
	{
		[CompilerGenerated]
		get
		{
			return _btnInsurance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnInsurance_Click;
			Button button = _btnInsurance;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnInsurance = value;
			button = _btnInsurance;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Label lblLifeMember
	{
		[CompilerGenerated]
		get
		{
			return _lblLifeMember;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblLifeMember = value;
		}
	}

	internal virtual ccTextBox txtNationalID
	{
		[CompilerGenerated]
		get
		{
			return _txtNationalID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNationalID = value;
		}
	}

	internal virtual Label lblNationalID
	{
		[CompilerGenerated]
		get
		{
			return _lblNationalID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNationalID = value;
		}
	}

	internal virtual Button btnOtherInfo
	{
		[CompilerGenerated]
		get
		{
			return _btnOtherInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnOtherInfo_Click;
			Button button = _btnOtherInfo;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnOtherInfo = value;
			button = _btnOtherInfo;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnDocument
	{
		[CompilerGenerated]
		get
		{
			return _btnDocument;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnDocument_Click;
			Button button = _btnDocument;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnDocument = value;
			button = _btnDocument;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnAdjustment
	{
		[CompilerGenerated]
		get
		{
			return _btnAdjustment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnAdjustment_Click_1;
			Button button = _btnAdjustment;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnAdjustment = value;
			button = _btnAdjustment;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnBenefit
	{
		[CompilerGenerated]
		get
		{
			return _btnBenefit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnBenefit_Click;
			Button button = _btnBenefit;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnBenefit = value;
			button = _btnBenefit;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	public frmRFEmployee()
	{
		Activated += frmRFEmployee_Activated;
		Load += frmRFEmployee_Load;
		ChildrenForm = new frmRFEmployeeChildren();
		EmploymentForm = new frmRFEmployeeEmployment();
		SalaryDetailForm = new frmRFEmployeeSalaryRate();
		BenefitUOForm = new frmRFEmployeeBenefitUO();
		BenefitForm = new frmRFEmployeeBenefit();
		DeMinimisBenefitDetailForm = new frmRFEmployeeDeMinimisBenefit();
		AdjustmentForm = new frmRFEmployeeAdjustment();
		TaxStatusForm = new frmRFEmployeeTaxStatus();
		LeaveForm = new frmRFEmployeeLeave();
		ManualBaseForm = new frmRFEmployeeManualBase();
		InsuranceForm = new frmRFEmployeeInsurance();
		EmployeeOtherForm = new frmRFEmployeeOther();
		EmployeeDocument = new frmRFEmployeeDocuments();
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
		this._btnAdjustment = new System.Windows.Forms.Button();
		this._btnDocument = new System.Windows.Forms.Button();
		this._btnOtherInfo = new System.Windows.Forms.Button();
		this._btnBenefit = new System.Windows.Forms.Button();
		this._btnInsurance = new System.Windows.Forms.Button();
		this._btnBenefitUO = new System.Windows.Forms.Button();
		this._btnManualBase = new System.Windows.Forms.Button();
		this._grpSSS = new System.Windows.Forms.GroupBox();
		this._dtpSSSStartDate = new System.Windows.Forms.DateTimePicker();
		this._pnlSSS = new System.Windows.Forms.Panel();
		this._optSSSYes = new System.Windows.Forms.RadioButton();
		this._optSSSNo = new System.Windows.Forms.RadioButton();
		this._Label1 = new System.Windows.Forms.Label();
		this._lblSSSStartDate = new System.Windows.Forms.Label();
		this._grpCompanyIssue = new System.Windows.Forms.GroupBox();
		this._Label4 = new System.Windows.Forms.Label();
		this._lblATMNo = new System.Windows.Forms.Label();
		this._txtATMNo = new Payroll_App.ccTextBox();
		this._txtCompanyID = new Payroll_App.ccTextBox();
		this._lblCompanyID = new System.Windows.Forms.Label();
		this._btnLeave = new System.Windows.Forms.Button();
		this._btnDeMinimisBenefit = new System.Windows.Forms.Button();
		this._btnSalaryRate = new System.Windows.Forms.Button();
		this._btnEmployment = new System.Windows.Forms.Button();
		this._btnTaxStatus = new System.Windows.Forms.Button();
		this._grpGovernmentIDDetail = new System.Windows.Forms.GroupBox();
		this._txtNationalID = new Payroll_App.ccTextBox();
		this._lblNationalID = new System.Windows.Forms.Label();
		this._lblAsteriskPagibig = new System.Windows.Forms.Label();
		this._lblAsteriskPhilhealth = new System.Windows.Forms.Label();
		this._lblAsteriskSSS = new System.Windows.Forms.Label();
		this._lblAsteriskTIN = new System.Windows.Forms.Label();
		this._lblUnifed = new System.Windows.Forms.Label();
		this._lblPagibig = new System.Windows.Forms.Label();
		this._txtUnifed = new Payroll_App.ccTextBox();
		this._txtPagibig = new Payroll_App.ccTextBox();
		this._lblPhilhealth = new System.Windows.Forms.Label();
		this._txtPhilhealth = new Payroll_App.ccTextBox();
		this._lblSSS = new System.Windows.Forms.Label();
		this._txtSSS = new Payroll_App.ccTextBox();
		this._lblTIN = new System.Windows.Forms.Label();
		this._txtTIN = new Payroll_App.ccTextBox();
		this._grpAccount = new System.Windows.Forms.GroupBox();
		this._txtAlias = new Payroll_App.ccTextBox();
		this._lblAlias = new System.Windows.Forms.Label();
		this._cmbCivilStatus = new System.Windows.Forms.ComboBox();
		this._lblCivilStatus = new System.Windows.Forms.Label();
		this._dtpBirthdate = new System.Windows.Forms.DateTimePicker();
		this._pnlGender = new System.Windows.Forms.Panel();
		this._optFemale = new System.Windows.Forms.RadioButton();
		this._optMale = new System.Windows.Forms.RadioButton();
		this._lblGender = new System.Windows.Forms.Label();
		this._lblBirthdate = new System.Windows.Forms.Label();
		this._grpContact = new System.Windows.Forms.GroupBox();
		this._lblStreet = new System.Windows.Forms.Label();
		this._lblCity = new System.Windows.Forms.Label();
		this._lblProvince = new System.Windows.Forms.Label();
		this._txtStreet = new System.Windows.Forms.TextBox();
		this._cmbCity = new System.Windows.Forms.ComboBox();
		this._cmbProvince = new System.Windows.Forms.ComboBox();
		this._lblEmail = new System.Windows.Forms.Label();
		this._txtEmail = new Payroll_App.ccTextBox();
		this._lblPhone = new System.Windows.Forms.Label();
		this._txtPhone = new Payroll_App.ccTextBox();
		this._grpName = new System.Windows.Forms.GroupBox();
		this._lblAsteriskLastName = new System.Windows.Forms.Label();
		this._lblAsteriskMiddleName = new System.Windows.Forms.Label();
		this._lblSuffix = new System.Windows.Forms.Label();
		this._txtSuffix = new Payroll_App.ccTextBox();
		this._lblLastName = new System.Windows.Forms.Label();
		this._txtLastName = new Payroll_App.ccTextBox();
		this._lblMiddleName = new System.Windows.Forms.Label();
		this._txtMiddleName = new Payroll_App.ccTextBox();
		this._lblFirstName = new System.Windows.Forms.Label();
		this._txtFirstName = new Payroll_App.ccTextBox();
		this._lblAsteriskFirstName = new System.Windows.Forms.Label();
		this._lblCode = new System.Windows.Forms.Label();
		this._lblCodeNumber = new System.Windows.Forms.Label();
		this._btnChildren = new System.Windows.Forms.Button();
		this._grpEmergencyContact = new System.Windows.Forms.GroupBox();
		this._txtEmergencyAddress = new Payroll_App.ccTextBox();
		this._lblEmergencyRelation = new System.Windows.Forms.Label();
		this._txtEmergencyRelation = new Payroll_App.ccTextBox();
		this._lblEmergencyAddress = new System.Windows.Forms.Label();
		this._lblEmergencyName = new System.Windows.Forms.Label();
		this._lblEmergencyPhone = new System.Windows.Forms.Label();
		this._txtEmergencyPhone = new Payroll_App.ccTextBox();
		this._txtEmergencyName = new Payroll_App.ccTextBox();
		this._lblInfo = new System.Windows.Forms.Label();
		this._grpPhilhealth = new System.Windows.Forms.GroupBox();
		this._lblLifeMember = new System.Windows.Forms.Label();
		this._dtpStartDate = new System.Windows.Forms.DateTimePicker();
		this._pnlPhilhealth = new System.Windows.Forms.Panel();
		this._optYes = new System.Windows.Forms.RadioButton();
		this._optNo = new System.Windows.Forms.RadioButton();
		this._lblStartDate = new System.Windows.Forms.Label();
		this._txtPath = new System.Windows.Forms.TextBox();
		this._picDefault = new System.Windows.Forms.PictureBox();
		this._picProfile = new System.Windows.Forms.PictureBox();
		this._lblFreezeStatus = new System.Windows.Forms.Label();
		this._OFDialog = new System.Windows.Forms.OpenFileDialog();
		this._pnlData.SuspendLayout();
		this._grpSSS.SuspendLayout();
		this._pnlSSS.SuspendLayout();
		this._grpCompanyIssue.SuspendLayout();
		this._grpGovernmentIDDetail.SuspendLayout();
		this._grpAccount.SuspendLayout();
		this._pnlGender.SuspendLayout();
		this._grpContact.SuspendLayout();
		this._grpName.SuspendLayout();
		this._grpEmergencyContact.SuspendLayout();
		this._grpPhilhealth.SuspendLayout();
		this._pnlPhilhealth.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._picDefault).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._picProfile).BeginInit();
		base.SuspendLayout();
		this.btnAdd.FlatAppearance.BorderSize = 0;
		this.btnAdd.Location = new System.Drawing.Point(833, 677);
		this.btnAdd.TabIndex = 1;
		this.btnUpdate.FlatAppearance.BorderSize = 0;
		this.btnUpdate.Location = new System.Drawing.Point(833, 677);
		this.btnUpdate.TabIndex = 8;
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(889, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(859, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(841, 25);
		this.btnTitle.Text = "EMPLOYEE";
		this.btnDelete.FlatAppearance.BorderSize = 0;
		this.btnDelete.Location = new System.Drawing.Point(12, 677);
		this.btnDelete.TabIndex = 9;
		this.btnF2.FlatAppearance.BorderSize = 0;
		this.btnF2.Location = new System.Drawing.Point(772, 14);
		this.btnF5.FlatAppearance.BorderSize = 0;
		this.btnF5.Location = new System.Drawing.Point(679, 14);
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._btnAdjustment);
		this._pnlData.Controls.Add(this._btnDocument);
		this._pnlData.Controls.Add(this._btnOtherInfo);
		this._pnlData.Controls.Add(this._btnBenefit);
		this._pnlData.Controls.Add(this._btnInsurance);
		this._pnlData.Controls.Add(this._btnBenefitUO);
		this._pnlData.Controls.Add(this._btnManualBase);
		this._pnlData.Controls.Add(this._grpSSS);
		this._pnlData.Controls.Add(this._grpCompanyIssue);
		this._pnlData.Controls.Add(this._btnLeave);
		this._pnlData.Controls.Add(this._btnDeMinimisBenefit);
		this._pnlData.Controls.Add(this._btnSalaryRate);
		this._pnlData.Controls.Add(this._btnEmployment);
		this._pnlData.Controls.Add(this._btnTaxStatus);
		this._pnlData.Controls.Add(this._grpGovernmentIDDetail);
		this._pnlData.Controls.Add(this._grpAccount);
		this._pnlData.Controls.Add(this._grpContact);
		this._pnlData.Controls.Add(this._grpName);
		this._pnlData.Controls.Add(this._lblCode);
		this._pnlData.Controls.Add(this._lblCodeNumber);
		this._pnlData.Controls.Add(this._btnChildren);
		this._pnlData.Controls.Add(this._grpEmergencyContact);
		this._pnlData.Controls.Add(this._lblInfo);
		this._pnlData.Controls.Add(this._grpPhilhealth);
		this._pnlData.Controls.Add(this._txtPath);
		this._pnlData.Controls.Add(this._picDefault);
		this._pnlData.Controls.Add(this._picProfile);
		this._pnlData.Controls.Add(this._lblFreezeStatus);
		this._pnlData.Location = new System.Drawing.Point(12, 65);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(900, 606);
		this._pnlData.TabIndex = 0;
		this._btnAdjustment.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnAdjustment.FlatAppearance.BorderSize = 0;
		this._btnAdjustment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnAdjustment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold);
		this._btnAdjustment.Location = new System.Drawing.Point(741, 200);
		this._btnAdjustment.Name = "btnAdjustment";
		this._btnAdjustment.Size = new System.Drawing.Size(147, 23);
		this._btnAdjustment.TabIndex = 393;
		this._btnAdjustment.Text = "ADJUSTMENT";
		this._btnAdjustment.UseVisualStyleBackColor = false;
		this._btnDocument.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnDocument.FlatAppearance.BorderSize = 0;
		this._btnDocument.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnDocument.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnDocument.Location = new System.Drawing.Point(788, 448);
		this._btnDocument.Name = "btnDocument";
		this._btnDocument.Size = new System.Drawing.Size(101, 23);
		this._btnDocument.TabIndex = 392;
		this._btnDocument.Text = "DOCUMENT";
		this._btnDocument.UseVisualStyleBackColor = false;
		this._btnOtherInfo.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnOtherInfo.FlatAppearance.BorderSize = 0;
		this._btnOtherInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnOtherInfo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnOtherInfo.Location = new System.Drawing.Point(788, 419);
		this._btnOtherInfo.Name = "btnOtherInfo";
		this._btnOtherInfo.Size = new System.Drawing.Size(101, 23);
		this._btnOtherInfo.TabIndex = 19;
		this._btnOtherInfo.Text = "OTHER 201 FILE";
		this._btnOtherInfo.UseVisualStyleBackColor = false;
		this._btnBenefit.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnBenefit.FlatAppearance.BorderSize = 0;
		this._btnBenefit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnBenefit.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnBenefit.Location = new System.Drawing.Point(741, 143);
		this._btnBenefit.Name = "btnBenefit";
		this._btnBenefit.Size = new System.Drawing.Size(70, 23);
		this._btnBenefit.TabIndex = 12;
		this._btnBenefit.Text = "BENEFIT";
		this._btnBenefit.UseVisualStyleBackColor = false;
		this._btnInsurance.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnInsurance.FlatAppearance.BorderSize = 0;
		this._btnInsurance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnInsurance.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnInsurance.Location = new System.Drawing.Point(740, 371);
		this._btnInsurance.Name = "btnInsurance";
		this._btnInsurance.Size = new System.Drawing.Size(147, 23);
		this._btnInsurance.TabIndex = 15;
		this._btnInsurance.Text = "I&NSURANCE";
		this._btnInsurance.UseVisualStyleBackColor = false;
		this._btnBenefitUO.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnBenefitUO.FlatAppearance.BorderSize = 0;
		this._btnBenefitUO.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnBenefitUO.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnBenefitUO.Location = new System.Drawing.Point(817, 143);
		this._btnBenefitUO.Name = "btnBenefitUO";
		this._btnBenefitUO.Size = new System.Drawing.Size(70, 23);
		this._btnBenefitUO.TabIndex = 13;
		this._btnBenefitUO.Text = "BENEFIT U&O";
		this._btnBenefitUO.UseVisualStyleBackColor = false;
		this._btnManualBase.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnManualBase.FlatAppearance.BorderSize = 0;
		this._btnManualBase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnManualBase.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnManualBase.Location = new System.Drawing.Point(740, 315);
		this._btnManualBase.Name = "btnManualBase";
		this._btnManualBase.Size = new System.Drawing.Size(147, 23);
		this._btnManualBase.TabIndex = 21;
		this._btnManualBase.Text = "MANUAL BASE";
		this._btnManualBase.UseVisualStyleBackColor = false;
		this._grpSSS.Controls.Add(this._dtpSSSStartDate);
		this._grpSSS.Controls.Add(this._pnlSSS);
		this._grpSSS.Controls.Add(this._Label1);
		this._grpSSS.Controls.Add(this._lblSSSStartDate);
		this._grpSSS.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpSSS.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpSSS.Location = new System.Drawing.Point(564, 499);
		this._grpSSS.Name = "grpSSS";
		this._grpSSS.Size = new System.Drawing.Size(218, 91);
		this._grpSSS.TabIndex = 7;
		this._grpSSS.TabStop = false;
		this._grpSSS.Text = "SSS Start Date Detail";
		this._dtpSSSStartDate.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpSSSStartDate.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpSSSStartDate.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpSSSStartDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpSSSStartDate.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpSSSStartDate.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpSSSStartDate.CustomFormat = "MM/dd/yyyy";
		this._dtpSSSStartDate.Enabled = false;
		this._dtpSSSStartDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpSSSStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpSSSStartDate.Location = new System.Drawing.Point(94, 56);
		this._dtpSSSStartDate.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
		this._dtpSSSStartDate.Name = "dtpSSSStartDate";
		this._dtpSSSStartDate.Size = new System.Drawing.Size(108, 23);
		this._dtpSSSStartDate.TabIndex = 1;
		this._pnlSSS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlSSS.Controls.Add(this._optSSSYes);
		this._pnlSSS.Controls.Add(this._optSSSNo);
		this._pnlSSS.Location = new System.Drawing.Point(94, 20);
		this._pnlSSS.Name = "pnlSSS";
		this._pnlSSS.Size = new System.Drawing.Size(108, 30);
		this._pnlSSS.TabIndex = 0;
		this._optSSSYes.AutoSize = true;
		this._optSSSYes.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optSSSYes.ForeColor = System.Drawing.Color.Black;
		this._optSSSYes.Location = new System.Drawing.Point(57, 5);
		this._optSSSYes.Name = "optSSSYes";
		this._optSSSYes.Size = new System.Drawing.Size(43, 19);
		this._optSSSYes.TabIndex = 1;
		this._optSSSYes.Text = "Yes";
		this._optSSSYes.UseVisualStyleBackColor = true;
		this._optSSSNo.AutoSize = true;
		this._optSSSNo.Checked = true;
		this._optSSSNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optSSSNo.ForeColor = System.Drawing.Color.Black;
		this._optSSSNo.Location = new System.Drawing.Point(10, 5);
		this._optSSSNo.Name = "optSSSNo";
		this._optSSSNo.Size = new System.Drawing.Size(41, 19);
		this._optSSSNo.TabIndex = 0;
		this._optSSSNo.TabStop = true;
		this._optSSSNo.Text = "No";
		this._optSSSNo.UseVisualStyleBackColor = true;
		this._Label1.AutoSize = true;
		this._Label1.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._Label1.ForeColor = System.Drawing.Color.Black;
		this._Label1.Location = new System.Drawing.Point(12, 28);
		this._Label1.Name = "Label1";
		this._Label1.Size = new System.Drawing.Size(68, 15);
		this._Label1.TabIndex = 89;
		this._Label1.Text = "Manual Set";
		this._lblSSSStartDate.AutoSize = true;
		this._lblSSSStartDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSSSStartDate.ForeColor = System.Drawing.Color.Gray;
		this._lblSSSStartDate.Location = new System.Drawing.Point(12, 59);
		this._lblSSSStartDate.Name = "lblSSSStartDate";
		this._lblSSSStartDate.Size = new System.Drawing.Size(63, 15);
		this._lblSSSStartDate.TabIndex = 87;
		this._lblSSSStartDate.Text = "Start Date";
		this._grpCompanyIssue.Controls.Add(this._Label4);
		this._grpCompanyIssue.Controls.Add(this._lblATMNo);
		this._grpCompanyIssue.Controls.Add(this._txtATMNo);
		this._grpCompanyIssue.Controls.Add(this._txtCompanyID);
		this._grpCompanyIssue.Controls.Add(this._lblCompanyID);
		this._grpCompanyIssue.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpCompanyIssue.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpCompanyIssue.Location = new System.Drawing.Point(19, 398);
		this._grpCompanyIssue.Name = "grpCompanyIssue";
		this._grpCompanyIssue.Size = new System.Drawing.Size(539, 61);
		this._grpCompanyIssue.TabIndex = 4;
		this._grpCompanyIssue.TabStop = false;
		this._grpCompanyIssue.Text = "Company Issue Detail";
		this._Label4.AutoSize = true;
		this._Label4.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._Label4.ForeColor = System.Drawing.Color.FromArgb(192, 0, 0);
		this._Label4.Location = new System.Drawing.Point(244, 29);
		this._Label4.Name = "Label4";
		this._Label4.Size = new System.Drawing.Size(13, 15);
		this._Label4.TabIndex = 395;
		this._Label4.Text = "*";
		this._lblATMNo.AutoSize = true;
		this._lblATMNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblATMNo.ForeColor = System.Drawing.Color.Black;
		this._lblATMNo.Location = new System.Drawing.Point(258, 27);
		this._lblATMNo.Name = "lblATMNo";
		this._lblATMNo.Size = new System.Drawing.Size(53, 15);
		this._lblATMNo.TabIndex = 89;
		this._lblATMNo.Text = "ATM No.";
		this._txtATMNo.BackColor = System.Drawing.Color.White;
		this._txtATMNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtATMNo.ForeColor = System.Drawing.Color.Black;
		this._txtATMNo.Location = new System.Drawing.Point(355, 24);
		this._txtATMNo.MaxLength = 20;
		this._txtATMNo.Name = "txtATMNo";
		this._txtATMNo.Size = new System.Drawing.Size(160, 23);
		this._txtATMNo.TabIndex = 1;
		this._txtCompanyID.BackColor = System.Drawing.Color.White;
		this._txtCompanyID.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtCompanyID.ForeColor = System.Drawing.Color.Black;
		this._txtCompanyID.Location = new System.Drawing.Point(115, 24);
		this._txtCompanyID.MaxLength = 20;
		this._txtCompanyID.Name = "txtCompanyID";
		this._txtCompanyID.Size = new System.Drawing.Size(127, 23);
		this._txtCompanyID.TabIndex = 0;
		this._lblCompanyID.AutoSize = true;
		this._lblCompanyID.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCompanyID.ForeColor = System.Drawing.Color.Black;
		this._lblCompanyID.Location = new System.Drawing.Point(15, 27);
		this._lblCompanyID.Name = "lblCompanyID";
		this._lblCompanyID.Size = new System.Drawing.Size(94, 15);
		this._lblCompanyID.TabIndex = 391;
		this._lblCompanyID.Text = "Company ID No.";
		this._btnLeave.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnLeave.FlatAppearance.BorderSize = 0;
		this._btnLeave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnLeave.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnLeave.Location = new System.Drawing.Point(740, 342);
		this._btnLeave.Name = "btnLeave";
		this._btnLeave.Size = new System.Drawing.Size(147, 23);
		this._btnLeave.TabIndex = 17;
		this._btnLeave.Text = "LEA&VE";
		this._btnLeave.UseVisualStyleBackColor = false;
		this._btnDeMinimisBenefit.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnDeMinimisBenefit.FlatAppearance.BorderSize = 0;
		this._btnDeMinimisBenefit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnDeMinimisBenefit.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnDeMinimisBenefit.Location = new System.Drawing.Point(741, 172);
		this._btnDeMinimisBenefit.Name = "btnDeMinimisBenefit";
		this._btnDeMinimisBenefit.Size = new System.Drawing.Size(147, 23);
		this._btnDeMinimisBenefit.TabIndex = 14;
		this._btnDeMinimisBenefit.Text = "DE &MINIMIS BENEFIT";
		this._btnDeMinimisBenefit.UseVisualStyleBackColor = false;
		this._btnSalaryRate.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnSalaryRate.FlatAppearance.BorderSize = 0;
		this._btnSalaryRate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnSalaryRate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnSalaryRate.Location = new System.Drawing.Point(741, 229);
		this._btnSalaryRate.Name = "btnSalaryRate";
		this._btnSalaryRate.Size = new System.Drawing.Size(147, 23);
		this._btnSalaryRate.TabIndex = 18;
		this._btnSalaryRate.Text = "SALARY &RATE";
		this._btnSalaryRate.UseVisualStyleBackColor = false;
		this._btnEmployment.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnEmployment.FlatAppearance.BorderSize = 0;
		this._btnEmployment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnEmployment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnEmployment.Location = new System.Drawing.Point(741, 258);
		this._btnEmployment.Name = "btnEmployment";
		this._btnEmployment.Size = new System.Drawing.Size(147, 23);
		this._btnEmployment.TabIndex = 16;
		this._btnEmployment.Text = "EMPLOYMENT &HISTORY";
		this._btnEmployment.UseVisualStyleBackColor = false;
		this._btnTaxStatus.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnTaxStatus.FlatAppearance.BorderSize = 0;
		this._btnTaxStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTaxStatus.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnTaxStatus.Location = new System.Drawing.Point(740, 287);
		this._btnTaxStatus.Name = "btnTaxStatus";
		this._btnTaxStatus.Size = new System.Drawing.Size(147, 23);
		this._btnTaxStatus.TabIndex = 20;
		this._btnTaxStatus.Text = "TAX &STATUS";
		this._btnTaxStatus.UseVisualStyleBackColor = false;
		this._grpGovernmentIDDetail.Controls.Add(this._txtNationalID);
		this._grpGovernmentIDDetail.Controls.Add(this._lblNationalID);
		this._grpGovernmentIDDetail.Controls.Add(this._lblAsteriskPagibig);
		this._grpGovernmentIDDetail.Controls.Add(this._lblAsteriskPhilhealth);
		this._grpGovernmentIDDetail.Controls.Add(this._lblAsteriskSSS);
		this._grpGovernmentIDDetail.Controls.Add(this._lblAsteriskTIN);
		this._grpGovernmentIDDetail.Controls.Add(this._lblUnifed);
		this._grpGovernmentIDDetail.Controls.Add(this._lblPagibig);
		this._grpGovernmentIDDetail.Controls.Add(this._txtUnifed);
		this._grpGovernmentIDDetail.Controls.Add(this._txtPagibig);
		this._grpGovernmentIDDetail.Controls.Add(this._lblPhilhealth);
		this._grpGovernmentIDDetail.Controls.Add(this._txtPhilhealth);
		this._grpGovernmentIDDetail.Controls.Add(this._lblSSS);
		this._grpGovernmentIDDetail.Controls.Add(this._txtSSS);
		this._grpGovernmentIDDetail.Controls.Add(this._lblTIN);
		this._grpGovernmentIDDetail.Controls.Add(this._txtTIN);
		this._grpGovernmentIDDetail.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpGovernmentIDDetail.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpGovernmentIDDetail.Location = new System.Drawing.Point(19, 465);
		this._grpGovernmentIDDetail.Name = "grpGovernmentIDDetail";
		this._grpGovernmentIDDetail.Size = new System.Drawing.Size(539, 125);
		this._grpGovernmentIDDetail.TabIndex = 5;
		this._grpGovernmentIDDetail.TabStop = false;
		this._grpGovernmentIDDetail.Text = "Government ID Number Detail";
		this._txtNationalID.BackColor = System.Drawing.Color.White;
		this._txtNationalID.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNationalID.ForeColor = System.Drawing.Color.Black;
		this._txtNationalID.Location = new System.Drawing.Point(332, 88);
		this._txtNationalID.MaxLength = 20;
		this._txtNationalID.Name = "txtNationalID";
		this._txtNationalID.Size = new System.Drawing.Size(175, 23);
		this._txtNationalID.TabIndex = 5;
		this._lblNationalID.AutoSize = true;
		this._lblNationalID.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNationalID.ForeColor = System.Drawing.Color.Black;
		this._lblNationalID.Location = new System.Drawing.Point(235, 91);
		this._lblNationalID.Name = "lblNationalID";
		this._lblNationalID.Size = new System.Drawing.Size(67, 15);
		this._lblNationalID.TabIndex = 401;
		this._lblNationalID.Text = "National ID";
		this._lblAsteriskPagibig.AutoSize = true;
		this._lblAsteriskPagibig.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAsteriskPagibig.ForeColor = System.Drawing.Color.FromArgb(192, 0, 0);
		this._lblAsteriskPagibig.Location = new System.Drawing.Point(513, 59);
		this._lblAsteriskPagibig.Name = "lblAsteriskPagibig";
		this._lblAsteriskPagibig.Size = new System.Drawing.Size(13, 15);
		this._lblAsteriskPagibig.TabIndex = 398;
		this._lblAsteriskPagibig.Text = "*";
		this._lblAsteriskPhilhealth.AutoSize = true;
		this._lblAsteriskPhilhealth.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAsteriskPhilhealth.ForeColor = System.Drawing.Color.FromArgb(192, 0, 0);
		this._lblAsteriskPhilhealth.Location = new System.Drawing.Point(513, 29);
		this._lblAsteriskPhilhealth.Name = "lblAsteriskPhilhealth";
		this._lblAsteriskPhilhealth.Size = new System.Drawing.Size(13, 15);
		this._lblAsteriskPhilhealth.TabIndex = 397;
		this._lblAsteriskPhilhealth.Text = "*";
		this._lblAsteriskSSS.AutoSize = true;
		this._lblAsteriskSSS.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAsteriskSSS.ForeColor = System.Drawing.Color.FromArgb(192, 0, 0);
		this._lblAsteriskSSS.Location = new System.Drawing.Point(220, 64);
		this._lblAsteriskSSS.Name = "lblAsteriskSSS";
		this._lblAsteriskSSS.Size = new System.Drawing.Size(13, 15);
		this._lblAsteriskSSS.TabIndex = 396;
		this._lblAsteriskSSS.Text = "*";
		this._lblAsteriskTIN.AutoSize = true;
		this._lblAsteriskTIN.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAsteriskTIN.ForeColor = System.Drawing.Color.FromArgb(192, 0, 0);
		this._lblAsteriskTIN.Location = new System.Drawing.Point(220, 29);
		this._lblAsteriskTIN.Name = "lblAsteriskTIN";
		this._lblAsteriskTIN.Size = new System.Drawing.Size(13, 15);
		this._lblAsteriskTIN.TabIndex = 395;
		this._lblAsteriskTIN.Text = "*";
		this._lblUnifed.AutoSize = true;
		this._lblUnifed.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblUnifed.ForeColor = System.Drawing.Color.Black;
		this._lblUnifed.Location = new System.Drawing.Point(12, 91);
		this._lblUnifed.Name = "lblUnifed";
		this._lblUnifed.Size = new System.Drawing.Size(60, 15);
		this._lblUnifed.TabIndex = 390;
		this._lblUnifed.Text = "Unified ID";
		this._lblPagibig.AutoSize = true;
		this._lblPagibig.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPagibig.ForeColor = System.Drawing.Color.Black;
		this._lblPagibig.Location = new System.Drawing.Point(235, 59);
		this._lblPagibig.Name = "lblPagibig";
		this._lblPagibig.Size = new System.Drawing.Size(45, 15);
		this._lblPagibig.TabIndex = 91;
		this._lblPagibig.Text = "Pagibig";
		this._txtUnifed.BackColor = System.Drawing.Color.White;
		this._txtUnifed.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtUnifed.ForeColor = System.Drawing.Color.Black;
		this._txtUnifed.Location = new System.Drawing.Point(82, 88);
		this._txtUnifed.MaxLength = 20;
		this._txtUnifed.Name = "txtUnifed";
		this._txtUnifed.Size = new System.Drawing.Size(132, 23);
		this._txtUnifed.TabIndex = 2;
		this._txtPagibig.BackColor = System.Drawing.Color.White;
		this._txtPagibig.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtPagibig.ForeColor = System.Drawing.Color.Black;
		this._txtPagibig.Location = new System.Drawing.Point(332, 56);
		this._txtPagibig.MaxLength = 20;
		this._txtPagibig.Name = "txtPagibig";
		this._txtPagibig.Size = new System.Drawing.Size(175, 23);
		this._txtPagibig.TabIndex = 4;
		this._lblPhilhealth.AutoSize = true;
		this._lblPhilhealth.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPhilhealth.ForeColor = System.Drawing.Color.Black;
		this._lblPhilhealth.Location = new System.Drawing.Point(235, 27);
		this._lblPhilhealth.Name = "lblPhilhealth";
		this._lblPhilhealth.Size = new System.Drawing.Size(62, 15);
		this._lblPhilhealth.TabIndex = 89;
		this._lblPhilhealth.Text = "Philhealth";
		this._txtPhilhealth.BackColor = System.Drawing.Color.White;
		this._txtPhilhealth.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtPhilhealth.ForeColor = System.Drawing.Color.Black;
		this._txtPhilhealth.Location = new System.Drawing.Point(332, 24);
		this._txtPhilhealth.MaxLength = 20;
		this._txtPhilhealth.Name = "txtPhilhealth";
		this._txtPhilhealth.Size = new System.Drawing.Size(175, 23);
		this._txtPhilhealth.TabIndex = 3;
		this._lblSSS.AutoSize = true;
		this._lblSSS.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSSS.ForeColor = System.Drawing.Color.Black;
		this._lblSSS.Location = new System.Drawing.Point(12, 59);
		this._lblSSS.Name = "lblSSS";
		this._lblSSS.Size = new System.Drawing.Size(25, 15);
		this._lblSSS.TabIndex = 87;
		this._lblSSS.Text = "SSS";
		this._txtSSS.BackColor = System.Drawing.Color.White;
		this._txtSSS.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtSSS.ForeColor = System.Drawing.Color.Black;
		this._txtSSS.Location = new System.Drawing.Point(82, 56);
		this._txtSSS.MaxLength = 20;
		this._txtSSS.Name = "txtSSS";
		this._txtSSS.Size = new System.Drawing.Size(132, 23);
		this._txtSSS.TabIndex = 1;
		this._lblTIN.AutoSize = true;
		this._lblTIN.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblTIN.ForeColor = System.Drawing.Color.Black;
		this._lblTIN.Location = new System.Drawing.Point(12, 25);
		this._lblTIN.Name = "lblTIN";
		this._lblTIN.Size = new System.Drawing.Size(25, 15);
		this._lblTIN.TabIndex = 85;
		this._lblTIN.Text = "TIN";
		this._txtTIN.BackColor = System.Drawing.Color.White;
		this._txtTIN.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtTIN.ForeColor = System.Drawing.Color.Black;
		this._txtTIN.Location = new System.Drawing.Point(82, 24);
		this._txtTIN.MaxLength = 20;
		this._txtTIN.Name = "txtTIN";
		this._txtTIN.Size = new System.Drawing.Size(132, 23);
		this._txtTIN.TabIndex = 0;
		this._grpAccount.Controls.Add(this._txtAlias);
		this._grpAccount.Controls.Add(this._lblAlias);
		this._grpAccount.Controls.Add(this._cmbCivilStatus);
		this._grpAccount.Controls.Add(this._lblCivilStatus);
		this._grpAccount.Controls.Add(this._dtpBirthdate);
		this._grpAccount.Controls.Add(this._pnlGender);
		this._grpAccount.Controls.Add(this._lblGender);
		this._grpAccount.Controls.Add(this._lblBirthdate);
		this._grpAccount.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpAccount.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpAccount.Location = new System.Drawing.Point(382, 86);
		this._grpAccount.Name = "grpAccount";
		this._grpAccount.Size = new System.Drawing.Size(254, 153);
		this._grpAccount.TabIndex = 1;
		this._grpAccount.TabStop = false;
		this._grpAccount.Text = "Other Detail";
		this._txtAlias.BackColor = System.Drawing.Color.White;
		this._txtAlias.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtAlias.ForeColor = System.Drawing.Color.Black;
		this._txtAlias.Location = new System.Drawing.Point(93, 120);
		this._txtAlias.MaxLength = 20;
		this._txtAlias.Name = "txtAlias";
		this._txtAlias.Size = new System.Drawing.Size(142, 23);
		this._txtAlias.TabIndex = 3;
		this._lblAlias.AutoSize = true;
		this._lblAlias.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAlias.ForeColor = System.Drawing.Color.Black;
		this._lblAlias.Location = new System.Drawing.Point(7, 123);
		this._lblAlias.Name = "lblAlias";
		this._lblAlias.Size = new System.Drawing.Size(32, 15);
		this._lblAlias.TabIndex = 94;
		this._lblAlias.Text = "Alias";
		this._cmbCivilStatus.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbCivilStatus.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbCivilStatus.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbCivilStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbCivilStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbCivilStatus.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbCivilStatus.ForeColor = System.Drawing.Color.Black;
		this._cmbCivilStatus.Items.AddRange(new object[3] { "Single", "Married", "Widowed" });
		this._cmbCivilStatus.Location = new System.Drawing.Point(93, 88);
		this._cmbCivilStatus.Name = "cmbCivilStatus";
		this._cmbCivilStatus.Size = new System.Drawing.Size(142, 23);
		this._cmbCivilStatus.TabIndex = 2;
		this._lblCivilStatus.AutoSize = true;
		this._lblCivilStatus.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCivilStatus.ForeColor = System.Drawing.Color.Black;
		this._lblCivilStatus.Location = new System.Drawing.Point(6, 91);
		this._lblCivilStatus.Name = "lblCivilStatus";
		this._lblCivilStatus.Size = new System.Drawing.Size(66, 15);
		this._lblCivilStatus.TabIndex = 93;
		this._lblCivilStatus.Text = "Civil Status";
		this._dtpBirthdate.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpBirthdate.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpBirthdate.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpBirthdate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpBirthdate.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpBirthdate.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpBirthdate.CustomFormat = "MM/dd/yyyy";
		this._dtpBirthdate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpBirthdate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpBirthdate.Location = new System.Drawing.Point(93, 56);
		this._dtpBirthdate.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
		this._dtpBirthdate.Name = "dtpBirthdate";
		this._dtpBirthdate.Size = new System.Drawing.Size(95, 23);
		this._dtpBirthdate.TabIndex = 1;
		this._pnlGender.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlGender.Controls.Add(this._optFemale);
		this._pnlGender.Controls.Add(this._optMale);
		this._pnlGender.Location = new System.Drawing.Point(93, 20);
		this._pnlGender.Name = "pnlGender";
		this._pnlGender.Size = new System.Drawing.Size(142, 30);
		this._pnlGender.TabIndex = 0;
		this._optFemale.AutoSize = true;
		this._optFemale.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optFemale.ForeColor = System.Drawing.Color.Black;
		this._optFemale.Location = new System.Drawing.Point(68, 5);
		this._optFemale.Name = "optFemale";
		this._optFemale.Size = new System.Drawing.Size(65, 19);
		this._optFemale.TabIndex = 1;
		this._optFemale.Text = "Female";
		this._optFemale.UseVisualStyleBackColor = true;
		this._optMale.AutoSize = true;
		this._optMale.Checked = true;
		this._optMale.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optMale.ForeColor = System.Drawing.Color.Black;
		this._optMale.Location = new System.Drawing.Point(10, 5);
		this._optMale.Name = "optMale";
		this._optMale.Size = new System.Drawing.Size(52, 19);
		this._optMale.TabIndex = 0;
		this._optMale.TabStop = true;
		this._optMale.Text = "Male";
		this._optMale.UseVisualStyleBackColor = true;
		this._lblGender.AutoSize = true;
		this._lblGender.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblGender.ForeColor = System.Drawing.Color.Black;
		this._lblGender.Location = new System.Drawing.Point(6, 28);
		this._lblGender.Name = "lblGender";
		this._lblGender.Size = new System.Drawing.Size(48, 15);
		this._lblGender.TabIndex = 89;
		this._lblGender.Text = "Gender";
		this._lblBirthdate.AutoSize = true;
		this._lblBirthdate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblBirthdate.ForeColor = System.Drawing.Color.Black;
		this._lblBirthdate.Location = new System.Drawing.Point(6, 59);
		this._lblBirthdate.Name = "lblBirthdate";
		this._lblBirthdate.Size = new System.Drawing.Size(59, 15);
		this._lblBirthdate.TabIndex = 87;
		this._lblBirthdate.Text = "Birthdate";
		this._grpContact.Controls.Add(this._lblStreet);
		this._grpContact.Controls.Add(this._lblCity);
		this._grpContact.Controls.Add(this._lblProvince);
		this._grpContact.Controls.Add(this._txtStreet);
		this._grpContact.Controls.Add(this._cmbCity);
		this._grpContact.Controls.Add(this._cmbProvince);
		this._grpContact.Controls.Add(this._lblEmail);
		this._grpContact.Controls.Add(this._txtEmail);
		this._grpContact.Controls.Add(this._lblPhone);
		this._grpContact.Controls.Add(this._txtPhone);
		this._grpContact.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpContact.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpContact.Location = new System.Drawing.Point(19, 200);
		this._grpContact.Name = "grpContact";
		this._grpContact.Size = new System.Drawing.Size(355, 192);
		this._grpContact.TabIndex = 2;
		this._grpContact.TabStop = false;
		this._grpContact.Text = "Contact Detail";
		this._lblStreet.AutoSize = true;
		this._lblStreet.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblStreet.ForeColor = System.Drawing.Color.Black;
		this._lblStreet.Location = new System.Drawing.Point(8, 154);
		this._lblStreet.Name = "lblStreet";
		this._lblStreet.Size = new System.Drawing.Size(42, 15);
		this._lblStreet.TabIndex = 93;
		this._lblStreet.Text = "Street";
		this._lblCity.AutoSize = true;
		this._lblCity.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCity.ForeColor = System.Drawing.Color.Black;
		this._lblCity.Location = new System.Drawing.Point(8, 122);
		this._lblCity.Name = "lblCity";
		this._lblCity.Size = new System.Drawing.Size(63, 15);
		this._lblCity.TabIndex = 92;
		this._lblCity.Text = "City/Town";
		this._lblProvince.AutoSize = true;
		this._lblProvince.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblProvince.ForeColor = System.Drawing.Color.Black;
		this._lblProvince.Location = new System.Drawing.Point(8, 90);
		this._lblProvince.Name = "lblProvince";
		this._lblProvince.Size = new System.Drawing.Size(54, 15);
		this._lblProvince.TabIndex = 91;
		this._lblProvince.Text = "Province";
		this._txtStreet.BackColor = System.Drawing.Color.White;
		this._txtStreet.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtStreet.ForeColor = System.Drawing.Color.Black;
		this._txtStreet.Location = new System.Drawing.Point(93, 152);
		this._txtStreet.MaxLength = 100;
		this._txtStreet.Name = "txtStreet";
		this._txtStreet.Size = new System.Drawing.Size(250, 21);
		this._txtStreet.TabIndex = 4;
		this._cmbCity.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbCity.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbCity.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbCity.DisplayMember = "name";
		this._cmbCity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbCity.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbCity.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbCity.ForeColor = System.Drawing.Color.Black;
		this._cmbCity.Location = new System.Drawing.Point(93, 120);
		this._cmbCity.Name = "cmbCity";
		this._cmbCity.Size = new System.Drawing.Size(250, 23);
		this._cmbCity.TabIndex = 3;
		this._cmbCity.ValueMember = "code";
		this._cmbProvince.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbProvince.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbProvince.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbProvince.DisplayMember = "name";
		this._cmbProvince.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbProvince.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbProvince.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbProvince.ForeColor = System.Drawing.Color.Black;
		this._cmbProvince.Location = new System.Drawing.Point(93, 88);
		this._cmbProvince.Name = "cmbProvince";
		this._cmbProvince.Size = new System.Drawing.Size(250, 23);
		this._cmbProvince.TabIndex = 2;
		this._cmbProvince.ValueMember = "code";
		this._lblEmail.AutoSize = true;
		this._lblEmail.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEmail.ForeColor = System.Drawing.Color.Black;
		this._lblEmail.Location = new System.Drawing.Point(6, 59);
		this._lblEmail.Name = "lblEmail";
		this._lblEmail.Size = new System.Drawing.Size(40, 15);
		this._lblEmail.TabIndex = 87;
		this._lblEmail.Text = "E-mail";
		this._txtEmail.BackColor = System.Drawing.Color.White;
		this._txtEmail.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtEmail.ForeColor = System.Drawing.Color.Black;
		this._txtEmail.Location = new System.Drawing.Point(93, 56);
		this._txtEmail.MaxLength = 40;
		this._txtEmail.Name = "txtEmail";
		this._txtEmail.Size = new System.Drawing.Size(250, 23);
		this._txtEmail.TabIndex = 1;
		this._lblPhone.AutoSize = true;
		this._lblPhone.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPhone.ForeColor = System.Drawing.Color.Black;
		this._lblPhone.Location = new System.Drawing.Point(6, 25);
		this._lblPhone.Name = "lblPhone";
		this._lblPhone.Size = new System.Drawing.Size(42, 15);
		this._lblPhone.TabIndex = 85;
		this._lblPhone.Text = "Phone";
		this._txtPhone.BackColor = System.Drawing.Color.White;
		this._txtPhone.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtPhone.ForeColor = System.Drawing.Color.Black;
		this._txtPhone.Location = new System.Drawing.Point(93, 24);
		this._txtPhone.MaxLength = 15;
		this._txtPhone.Name = "txtPhone";
		this._txtPhone.Size = new System.Drawing.Size(250, 23);
		this._txtPhone.TabIndex = 0;
		this._grpName.Controls.Add(this._lblAsteriskLastName);
		this._grpName.Controls.Add(this._lblAsteriskMiddleName);
		this._grpName.Controls.Add(this._lblSuffix);
		this._grpName.Controls.Add(this._txtSuffix);
		this._grpName.Controls.Add(this._lblLastName);
		this._grpName.Controls.Add(this._txtLastName);
		this._grpName.Controls.Add(this._lblMiddleName);
		this._grpName.Controls.Add(this._txtMiddleName);
		this._grpName.Controls.Add(this._lblFirstName);
		this._grpName.Controls.Add(this._txtFirstName);
		this._grpName.Controls.Add(this._lblAsteriskFirstName);
		this._grpName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpName.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpName.Location = new System.Drawing.Point(19, 38);
		this._grpName.Name = "grpName";
		this._grpName.Size = new System.Drawing.Size(355, 156);
		this._grpName.TabIndex = 0;
		this._grpName.TabStop = false;
		this._grpName.Text = "Name Detail";
		this._lblAsteriskLastName.AutoSize = true;
		this._lblAsteriskLastName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAsteriskLastName.ForeColor = System.Drawing.Color.FromArgb(192, 0, 0);
		this._lblAsteriskLastName.Location = new System.Drawing.Point(336, 91);
		this._lblAsteriskLastName.Name = "lblAsteriskLastName";
		this._lblAsteriskLastName.Size = new System.Drawing.Size(13, 15);
		this._lblAsteriskLastName.TabIndex = 394;
		this._lblAsteriskLastName.Text = "*";
		this._lblAsteriskMiddleName.AutoSize = true;
		this._lblAsteriskMiddleName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAsteriskMiddleName.ForeColor = System.Drawing.Color.FromArgb(192, 0, 0);
		this._lblAsteriskMiddleName.Location = new System.Drawing.Point(336, 59);
		this._lblAsteriskMiddleName.Name = "lblAsteriskMiddleName";
		this._lblAsteriskMiddleName.Size = new System.Drawing.Size(13, 15);
		this._lblAsteriskMiddleName.TabIndex = 393;
		this._lblAsteriskMiddleName.Text = "*";
		this._lblAsteriskMiddleName.Visible = false;
		this._lblSuffix.AutoSize = true;
		this._lblSuffix.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSuffix.ForeColor = System.Drawing.Color.Black;
		this._lblSuffix.Location = new System.Drawing.Point(8, 123);
		this._lblSuffix.Name = "lblSuffix";
		this._lblSuffix.Size = new System.Drawing.Size(37, 15);
		this._lblSuffix.TabIndex = 91;
		this._lblSuffix.Text = "Suffix";
		this._txtSuffix.BackColor = System.Drawing.Color.White;
		this._txtSuffix.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtSuffix.ForeColor = System.Drawing.Color.Black;
		this._txtSuffix.Location = new System.Drawing.Point(93, 120);
		this._txtSuffix.MaxLength = 10;
		this._txtSuffix.Name = "txtSuffix";
		this._txtSuffix.Size = new System.Drawing.Size(240, 23);
		this._txtSuffix.TabIndex = 3;
		this._lblLastName.AutoSize = true;
		this._lblLastName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblLastName.ForeColor = System.Drawing.Color.Black;
		this._lblLastName.Location = new System.Drawing.Point(6, 91);
		this._lblLastName.Name = "lblLastName";
		this._lblLastName.Size = new System.Drawing.Size(65, 15);
		this._lblLastName.TabIndex = 89;
		this._lblLastName.Text = "Last Name";
		this._txtLastName.BackColor = System.Drawing.Color.White;
		this._txtLastName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtLastName.ForeColor = System.Drawing.Color.Black;
		this._txtLastName.Location = new System.Drawing.Point(93, 88);
		this._txtLastName.MaxLength = 40;
		this._txtLastName.Name = "txtLastName";
		this._txtLastName.Size = new System.Drawing.Size(240, 23);
		this._txtLastName.TabIndex = 2;
		this._lblMiddleName.AutoSize = true;
		this._lblMiddleName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblMiddleName.ForeColor = System.Drawing.Color.Black;
		this._lblMiddleName.Location = new System.Drawing.Point(6, 59);
		this._lblMiddleName.Name = "lblMiddleName";
		this._lblMiddleName.Size = new System.Drawing.Size(81, 15);
		this._lblMiddleName.TabIndex = 87;
		this._lblMiddleName.Text = "Middle Name";
		this._txtMiddleName.BackColor = System.Drawing.Color.White;
		this._txtMiddleName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtMiddleName.ForeColor = System.Drawing.Color.Black;
		this._txtMiddleName.Location = new System.Drawing.Point(93, 56);
		this._txtMiddleName.MaxLength = 40;
		this._txtMiddleName.Name = "txtMiddleName";
		this._txtMiddleName.Size = new System.Drawing.Size(240, 23);
		this._txtMiddleName.TabIndex = 1;
		this._lblFirstName.AutoSize = true;
		this._lblFirstName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFirstName.ForeColor = System.Drawing.Color.Black;
		this._lblFirstName.Location = new System.Drawing.Point(6, 25);
		this._lblFirstName.Name = "lblFirstName";
		this._lblFirstName.Size = new System.Drawing.Size(67, 15);
		this._lblFirstName.TabIndex = 85;
		this._lblFirstName.Text = "First Name";
		this._txtFirstName.BackColor = System.Drawing.Color.White;
		this._txtFirstName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtFirstName.ForeColor = System.Drawing.Color.Black;
		this._txtFirstName.Location = new System.Drawing.Point(93, 24);
		this._txtFirstName.MaxLength = 40;
		this._txtFirstName.Name = "txtFirstName";
		this._txtFirstName.Size = new System.Drawing.Size(240, 23);
		this._txtFirstName.TabIndex = 0;
		this._lblAsteriskFirstName.AutoSize = true;
		this._lblAsteriskFirstName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAsteriskFirstName.ForeColor = System.Drawing.Color.FromArgb(192, 0, 0);
		this._lblAsteriskFirstName.Location = new System.Drawing.Point(336, 28);
		this._lblAsteriskFirstName.Name = "lblAsteriskFirstName";
		this._lblAsteriskFirstName.Size = new System.Drawing.Size(13, 15);
		this._lblAsteriskFirstName.TabIndex = 392;
		this._lblAsteriskFirstName.Text = "*";
		this._lblCode.AutoSize = true;
		this._lblCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCode.Location = new System.Drawing.Point(27, 15);
		this._lblCode.Name = "lblCode";
		this._lblCode.Size = new System.Drawing.Size(35, 15);
		this._lblCode.TabIndex = 85;
		this._lblCode.Text = "Code";
		this._lblCodeNumber.BackColor = System.Drawing.Color.White;
		this._lblCodeNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblCodeNumber.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCodeNumber.Location = new System.Drawing.Point(70, 12);
		this._lblCodeNumber.Name = "lblCodeNumber";
		this._lblCodeNumber.Size = new System.Drawing.Size(99, 23);
		this._lblCodeNumber.TabIndex = 86;
		this._lblCodeNumber.Text = "NEW";
		this._lblCodeNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._btnChildren.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnChildren.FlatAppearance.BorderSize = 0;
		this._btnChildren.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnChildren.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnChildren.Location = new System.Drawing.Point(788, 567);
		this._btnChildren.Name = "btnChildren";
		this._btnChildren.Size = new System.Drawing.Size(92, 23);
		this._btnChildren.TabIndex = 11;
		this._btnChildren.Text = "&CHILDREN";
		this._btnChildren.UseVisualStyleBackColor = false;
		this._btnChildren.Visible = false;
		this._grpEmergencyContact.Controls.Add(this._txtEmergencyAddress);
		this._grpEmergencyContact.Controls.Add(this._lblEmergencyRelation);
		this._grpEmergencyContact.Controls.Add(this._txtEmergencyRelation);
		this._grpEmergencyContact.Controls.Add(this._lblEmergencyAddress);
		this._grpEmergencyContact.Controls.Add(this._lblEmergencyName);
		this._grpEmergencyContact.Controls.Add(this._lblEmergencyPhone);
		this._grpEmergencyContact.Controls.Add(this._txtEmergencyPhone);
		this._grpEmergencyContact.Controls.Add(this._txtEmergencyName);
		this._grpEmergencyContact.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpEmergencyContact.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpEmergencyContact.Location = new System.Drawing.Point(382, 243);
		this._grpEmergencyContact.Name = "grpEmergencyContact";
		this._grpEmergencyContact.Size = new System.Drawing.Size(352, 155);
		this._grpEmergencyContact.TabIndex = 3;
		this._grpEmergencyContact.TabStop = false;
		this._grpEmergencyContact.Text = "Emergency Contact Detail";
		this._txtEmergencyAddress.BackColor = System.Drawing.Color.White;
		this._txtEmergencyAddress.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtEmergencyAddress.ForeColor = System.Drawing.Color.Black;
		this._txtEmergencyAddress.Location = new System.Drawing.Point(93, 120);
		this._txtEmergencyAddress.MaxLength = 100;
		this._txtEmergencyAddress.Name = "txtEmergencyAddress";
		this._txtEmergencyAddress.Size = new System.Drawing.Size(237, 23);
		this._txtEmergencyAddress.TabIndex = 3;
		this._lblEmergencyRelation.AutoSize = true;
		this._lblEmergencyRelation.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEmergencyRelation.ForeColor = System.Drawing.Color.Black;
		this._lblEmergencyRelation.Location = new System.Drawing.Point(6, 59);
		this._lblEmergencyRelation.Name = "lblEmergencyRelation";
		this._lblEmergencyRelation.Size = new System.Drawing.Size(52, 15);
		this._lblEmergencyRelation.TabIndex = 95;
		this._lblEmergencyRelation.Text = "Relation";
		this._txtEmergencyRelation.BackColor = System.Drawing.Color.White;
		this._txtEmergencyRelation.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtEmergencyRelation.ForeColor = System.Drawing.Color.Black;
		this._txtEmergencyRelation.Location = new System.Drawing.Point(93, 56);
		this._txtEmergencyRelation.MaxLength = 20;
		this._txtEmergencyRelation.Name = "txtEmergencyRelation";
		this._txtEmergencyRelation.Size = new System.Drawing.Size(237, 23);
		this._txtEmergencyRelation.TabIndex = 1;
		this._lblEmergencyAddress.AutoSize = true;
		this._lblEmergencyAddress.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEmergencyAddress.ForeColor = System.Drawing.Color.Black;
		this._lblEmergencyAddress.Location = new System.Drawing.Point(7, 122);
		this._lblEmergencyAddress.Name = "lblEmergencyAddress";
		this._lblEmergencyAddress.Size = new System.Drawing.Size(51, 15);
		this._lblEmergencyAddress.TabIndex = 93;
		this._lblEmergencyAddress.Text = "Address";
		this._lblEmergencyName.AutoSize = true;
		this._lblEmergencyName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEmergencyName.ForeColor = System.Drawing.Color.Black;
		this._lblEmergencyName.Location = new System.Drawing.Point(7, 27);
		this._lblEmergencyName.Name = "lblEmergencyName";
		this._lblEmergencyName.Size = new System.Drawing.Size(40, 15);
		this._lblEmergencyName.TabIndex = 87;
		this._lblEmergencyName.Text = "Name";
		this._lblEmergencyPhone.AutoSize = true;
		this._lblEmergencyPhone.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEmergencyPhone.ForeColor = System.Drawing.Color.Black;
		this._lblEmergencyPhone.Location = new System.Drawing.Point(7, 90);
		this._lblEmergencyPhone.Name = "lblEmergencyPhone";
		this._lblEmergencyPhone.Size = new System.Drawing.Size(42, 15);
		this._lblEmergencyPhone.TabIndex = 85;
		this._lblEmergencyPhone.Text = "Phone";
		this._txtEmergencyPhone.BackColor = System.Drawing.Color.White;
		this._txtEmergencyPhone.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtEmergencyPhone.ForeColor = System.Drawing.Color.Black;
		this._txtEmergencyPhone.Location = new System.Drawing.Point(93, 88);
		this._txtEmergencyPhone.MaxLength = 100;
		this._txtEmergencyPhone.Name = "txtEmergencyPhone";
		this._txtEmergencyPhone.Size = new System.Drawing.Size(237, 23);
		this._txtEmergencyPhone.TabIndex = 2;
		this._txtEmergencyName.BackColor = System.Drawing.Color.White;
		this._txtEmergencyName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtEmergencyName.ForeColor = System.Drawing.Color.Black;
		this._txtEmergencyName.Location = new System.Drawing.Point(93, 24);
		this._txtEmergencyName.MaxLength = 100;
		this._txtEmergencyName.Name = "txtEmergencyName";
		this._txtEmergencyName.Size = new System.Drawing.Size(237, 23);
		this._txtEmergencyName.TabIndex = 0;
		this._lblInfo.BackColor = System.Drawing.Color.White;
		this._lblInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblInfo.Font = new System.Drawing.Font("Calibri", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblInfo.Location = new System.Drawing.Point(382, 9);
		this._lblInfo.Name = "lblInfo";
		this._lblInfo.Size = new System.Drawing.Size(352, 76);
		this._lblInfo.TabIndex = 390;
		this._lblInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._grpPhilhealth.Controls.Add(this._lblLifeMember);
		this._grpPhilhealth.Controls.Add(this._dtpStartDate);
		this._grpPhilhealth.Controls.Add(this._pnlPhilhealth);
		this._grpPhilhealth.Controls.Add(this._lblStartDate);
		this._grpPhilhealth.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpPhilhealth.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpPhilhealth.Location = new System.Drawing.Point(564, 399);
		this._grpPhilhealth.Name = "grpPhilhealth";
		this._grpPhilhealth.Size = new System.Drawing.Size(218, 91);
		this._grpPhilhealth.TabIndex = 6;
		this._grpPhilhealth.TabStop = false;
		this._grpPhilhealth.Text = "Philhealth Detail";
		this._lblLifeMember.BackColor = System.Drawing.Color.White;
		this._lblLifeMember.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblLifeMember.ForeColor = System.Drawing.Color.Black;
		this._lblLifeMember.Location = new System.Drawing.Point(15, 20);
		this._lblLifeMember.Name = "lblLifeMember";
		this._lblLifeMember.Size = new System.Drawing.Size(73, 35);
		this._lblLifeMember.TabIndex = 88;
		this._lblLifeMember.Text = "Senior Life Member";
		this._lblLifeMember.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._dtpStartDate.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpStartDate.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpStartDate.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpStartDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpStartDate.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpStartDate.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpStartDate.CustomFormat = "MM/dd/yyyy";
		this._dtpStartDate.Enabled = false;
		this._dtpStartDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpStartDate.Location = new System.Drawing.Point(94, 56);
		this._dtpStartDate.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
		this._dtpStartDate.Name = "dtpStartDate";
		this._dtpStartDate.Size = new System.Drawing.Size(108, 23);
		this._dtpStartDate.TabIndex = 1;
		this._pnlPhilhealth.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlPhilhealth.Controls.Add(this._optYes);
		this._pnlPhilhealth.Controls.Add(this._optNo);
		this._pnlPhilhealth.Location = new System.Drawing.Point(94, 20);
		this._pnlPhilhealth.Name = "pnlPhilhealth";
		this._pnlPhilhealth.Size = new System.Drawing.Size(108, 30);
		this._pnlPhilhealth.TabIndex = 0;
		this._optYes.AutoSize = true;
		this._optYes.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optYes.ForeColor = System.Drawing.Color.Black;
		this._optYes.Location = new System.Drawing.Point(57, 5);
		this._optYes.Name = "optYes";
		this._optYes.Size = new System.Drawing.Size(43, 19);
		this._optYes.TabIndex = 1;
		this._optYes.Text = "Yes";
		this._optYes.UseVisualStyleBackColor = true;
		this._optNo.AutoSize = true;
		this._optNo.Checked = true;
		this._optNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optNo.ForeColor = System.Drawing.Color.Black;
		this._optNo.Location = new System.Drawing.Point(10, 5);
		this._optNo.Name = "optNo";
		this._optNo.Size = new System.Drawing.Size(41, 19);
		this._optNo.TabIndex = 0;
		this._optNo.TabStop = true;
		this._optNo.Text = "No";
		this._optNo.UseVisualStyleBackColor = true;
		this._lblStartDate.AutoSize = true;
		this._lblStartDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblStartDate.ForeColor = System.Drawing.Color.Gray;
		this._lblStartDate.Location = new System.Drawing.Point(14, 59);
		this._lblStartDate.Name = "lblStartDate";
		this._lblStartDate.Size = new System.Drawing.Size(63, 15);
		this._lblStartDate.TabIndex = 87;
		this._lblStartDate.Text = "Start Date";
		this._txtPath.BackColor = System.Drawing.Color.White;
		this._txtPath.Enabled = false;
		this._txtPath.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtPath.ForeColor = System.Drawing.Color.Black;
		this._txtPath.Location = new System.Drawing.Point(713, 12);
		this._txtPath.MaxLength = 400;
		this._txtPath.Name = "txtPath";
		this._txtPath.Size = new System.Drawing.Size(21, 21);
		this._txtPath.TabIndex = 386;
		this._txtPath.Visible = false;
		this._picDefault.BackColor = System.Drawing.Color.White;
		this._picDefault.BackgroundImage = Payroll_App.My.Resources.Resources.Worker;
		this._picDefault.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picDefault.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._picDefault.Location = new System.Drawing.Point(750, 9);
		this._picDefault.Name = "picDefault";
		this._picDefault.Size = new System.Drawing.Size(128, 128);
		this._picDefault.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this._picDefault.TabIndex = 384;
		this._picDefault.TabStop = false;
		this._picProfile.BackColor = System.Drawing.Color.White;
		this._picProfile.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picProfile.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._picProfile.Location = new System.Drawing.Point(750, 9);
		this._picProfile.Name = "picProfile";
		this._picProfile.Size = new System.Drawing.Size(128, 128);
		this._picProfile.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this._picProfile.TabIndex = 385;
		this._picProfile.TabStop = false;
		this._picProfile.Visible = false;
		this._lblFreezeStatus.BackColor = System.Drawing.Color.White;
		this._lblFreezeStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblFreezeStatus.Font = new System.Drawing.Font("Century Gothic", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFreezeStatus.ForeColor = System.Drawing.Color.Red;
		this._lblFreezeStatus.Location = new System.Drawing.Point(126, 10);
		this._lblFreezeStatus.Name = "lblFreezeStatus";
		this._lblFreezeStatus.Size = new System.Drawing.Size(245, 26);
		this._lblFreezeStatus.TabIndex = 391;
		this._lblFreezeStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblFreezeStatus.Visible = false;
		this._OFDialog.Filter = "JPG Files (*.jpg)|*.jpg";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(930, 717);
		base.Controls.Add(this._pnlData);
		base.Name = "frmRFEmployee";
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnF5, 0);
		base.Controls.SetChildIndex(this.btnF2, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this.btnUpdate, 0);
		base.Controls.SetChildIndex(this.btnAdd, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this.btnDelete, 0);
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		this._grpSSS.ResumeLayout(false);
		this._grpSSS.PerformLayout();
		this._pnlSSS.ResumeLayout(false);
		this._pnlSSS.PerformLayout();
		this._grpCompanyIssue.ResumeLayout(false);
		this._grpCompanyIssue.PerformLayout();
		this._grpGovernmentIDDetail.ResumeLayout(false);
		this._grpGovernmentIDDetail.PerformLayout();
		this._grpAccount.ResumeLayout(false);
		this._grpAccount.PerformLayout();
		this._pnlGender.ResumeLayout(false);
		this._pnlGender.PerformLayout();
		this._grpContact.ResumeLayout(false);
		this._grpContact.PerformLayout();
		this._grpName.ResumeLayout(false);
		this._grpName.PerformLayout();
		this._grpEmergencyContact.ResumeLayout(false);
		this._grpEmergencyContact.PerformLayout();
		this._grpPhilhealth.ResumeLayout(false);
		this._grpPhilhealth.PerformLayout();
		this._pnlPhilhealth.ResumeLayout(false);
		this._pnlPhilhealth.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._picDefault).EndInit();
		((System.ComponentModel.ISupportInitialize)this._picProfile).EndInit();
		base.ResumeLayout(false);
	}

	private void ClearInfo()
	{
		lblCodeNumber.Text = "NEW";
		picProfile.Visible = false;
		picDefault.Visible = true;
		lblFreezeStatus.Visible = false;
		txtCompanyID.Clear();
		txtLastName.Clear();
		txtFirstName.Clear();
		txtMiddleName.Clear();
		txtSuffix.Clear();
		txtPhone.Clear();
		txtEmail.Clear();
		cmbProvince.SelectedValue = 83;
		txtStreet.Clear();
		txtEmergencyName.Clear();
		txtEmergencyRelation.Clear();
		txtEmergencyPhone.Clear();
		txtEmergencyAddress.Clear();
		txtATMNo.Clear();
		txtTIN.Clear();
		txtSSS.Clear();
		txtPhilhealth.Clear();
		txtPagibig.Clear();
		txtUnifed.Clear();
		txtNationalID.Clear();
		optMale.Checked = true;
		dtpBirthdate.Value = DateAndTime.Now;
		cmbCivilStatus.SelectedIndex = 0;
		txtAlias.Clear();
		optNo.Checked = true;
		optSSSNo.Checked = true;
		ChildrenForm.intPublicEmployeeCode = 0;
		ChildrenForm.ClearInfo();
		ChildrenForm.GridDelete();
		ChildrenForm.GridFill(0m);
		BenefitUOForm.intPublicEmployeeCode = 0;
		BenefitUOForm.ClearInfo();
		BenefitUOForm.GridDelete();
		BenefitUOForm.GridFill(0m);
		BenefitForm.intPublicEmployeeCode = 0;
		BenefitForm.ClearInfo();
		BenefitForm.GridDelete();
		BenefitForm.GridFill(0m);
		DeMinimisBenefitDetailForm.intPublicEmployeeCode = 0;
		DeMinimisBenefitDetailForm.ClearInfo();
		DeMinimisBenefitDetailForm.GridDelete();
		DeMinimisBenefitDetailForm.GridFill(0m);
		AdjustmentForm.intPublicEmployeeCode = 0;
		AdjustmentForm.ClearInfo();
		AdjustmentForm.GridDelete();
		AdjustmentForm.GridFill(0m);
		EmploymentForm.intPublicEmployeeCode = 0;
		EmploymentForm.ClearInfo();
		EmploymentForm.GridDelete();
		EmploymentForm.GridFill(0m);
		SalaryDetailForm.intPublicEmployeeCode = 0;
		SalaryDetailForm.ClearInfo();
		SalaryDetailForm.GridDelete();
		SalaryDetailForm.GridFill(0m);
		TaxStatusForm.intPublicEmployeeCode = 0;
		TaxStatusForm.ClearInfo();
		TaxStatusForm.GridDelete();
		TaxStatusForm.GridFill(0m);
		LeaveForm.intPublicEmployeeCode = 0;
		LeaveForm.ClearInfo();
		LeaveForm.GridDelete();
		LeaveForm.GridFill(0m);
		ManualBaseForm.intPublicEmployeeCode = 0;
		ManualBaseForm.ClearInfo();
		ManualBaseForm.GridDelete();
		ManualBaseForm.GridFill(0m);
		InsuranceForm.intPublicEmployeeCode = 0;
		InsuranceForm.ClearInfo();
		InsuranceForm.GridDelete();
		InsuranceForm.GridFill(0m);
		EmployeeOtherForm.intPublicEmployeeCode = 0;
		EmployeeOtherForm.ClearInfo();
		EmployeeOtherForm.GridEducationDelete();
		EmployeeOtherForm.GridEducationFill(0m);
		EmployeeOtherForm.GridPastDelete();
		EmployeeOtherForm.GridPastFill(0m);
		EmployeeOtherForm.GridChildrenDelete();
		EmployeeOtherForm.GridChildrenFill(0m);
		EmployeeOtherForm.GridNextDelete();
		EmployeeOtherForm.GridNextFill(0m);
		EmployeeOtherForm.GridIDDelete();
		EmployeeOtherForm.GridIDFill(0m);
		EmployeeOtherForm.GridCharacterDelete();
		EmployeeOtherForm.GridCharacterFill(0m);
		EmployeeOtherForm.GridMembershipDelete();
		EmployeeOtherForm.GridMembershipFill(0m);
		EmployeeDocument.intPublicEmployeeCode = 0;
		EmployeeDocument.LoadDetail();
		EmployeeDocument.ClearInfo();
		EmployeeDocument.GridDelete();
		EmployeeDocument.GridFill(0m);
		GetCurrentSalaryRate();
		txtCompanyID.Focus();
	}

	public void GetCurrentSalaryRate()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		double num = 0.0;
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		if ((Operators.CompareString(lblCodeNumber.Text, "", TextCompare: false) != 0) & (Operators.CompareString(lblCodeNumber.Text, "NEW", TextCompare: false) != 0))
		{
			num = Conversions.ToDouble(lblCodeNumber.Text);
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandText = "SELECT RTRIM(Department.name) + ' -  ' + RTRIM(company_position), salary, [type], cola, mwe, [Grouping].name, Department.code FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code INNER JOIN [Grouping] ON Employee_Salary_Rate.grouping_code = [Grouping].code WHERE Employee_Salary_Rate.employee_code = " + Conversions.ToString(num) + " ORDER BY Employee_Salary_Rate.[date] DESC";
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				text = ((!Operators.ConditionalCompareObjectEqual(sqlDataReader.GetValue(4), "Y", TextCompare: false)) ? " " : " MWE ");
				if (Operators.CompareString(modCipher.FindAccess(modVariable.strShareCurrentPosition, "Reference - Employee Salary Rate", "ADD"), "Y", TextCompare: false) == 0)
				{
					if (modFunctions.GetUserAccessDepartmentIndividual(Conversions.ToInteger(sqlDataReader.GetValue(6))))
					{
						if (Operators.ConditionalCompareObjectEqual(sqlDataReader.GetValue(3), 0, TextCompare: false))
						{
							lblInfo.Text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))) + " [" + Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(1)), "#,##0.00") + " ", sqlDataReader.GetValue(2)), "]"), text), Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5)))));
						}
						else
						{
							lblInfo.Text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))) + " [" + Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(1)), "#,##0.00") + " ", sqlDataReader.GetValue(2)), "] COLA "), Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(3)), "#,##0.00")), text), Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5)))));
						}
					}
					else
					{
						lblInfo.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5)));
					}
				}
				else
				{
					lblInfo.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5)));
				}
			}
			sqlDataReader.Close();
			sqlCommand.CommandText = "SELECT SUM(amount) FROM Employee_DeMinimis_Benefit WHERE employee_code = " + Conversions.ToString(num) + " AND '" + Strings.Format(DateAndTime.Now, "MM/dd/yyyy") + "' BETWEEN from_date AND to_date AND pay_period = 'A'";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read() && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0))))
			{
				text2 = "Per Day - " + Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)), "#,##0.00");
			}
			sqlDataReader.Close();
			sqlCommand.CommandText = "SELECT SUM(amount) FROM Employee_DeMinimis_Benefit WHERE employee_code = " + Conversions.ToString(num) + " AND '" + Strings.Format(DateAndTime.Now, "MM/dd/yyyy") + "' BETWEEN from_date AND to_date AND pay_period = 'S'";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read() && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0))))
			{
				text2 = text2 + " Per Semi - " + Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)), "#,##0.00");
			}
			sqlDataReader.Close();
			sqlCommand.CommandText = "SELECT SUM(amount) FROM Employee_DeMinimis_Benefit WHERE employee_code = " + Conversions.ToString(num) + " AND '" + Strings.Format(DateAndTime.Now, "MM/dd/yyyy") + "' BETWEEN from_date AND to_date AND pay_period = 'M'";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read() && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0))))
			{
				text2 = text2 + " Per Month - " + Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)), "#,##0.00");
			}
			sqlDataReader.Close();
			sqlCommand.CommandText = "SELECT SUM(amount) FROM Employee_Benefit WHERE employee_code = " + Conversions.ToString(num) + " AND '" + Strings.Format(DateAndTime.Now, "MM/dd/yyyy") + "' BETWEEN from_date AND to_date AND pay_period = 'A'";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read() && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0))))
			{
				text4 = "Per Day - " + Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)), "#,##0.00");
			}
			sqlDataReader.Close();
			sqlCommand.CommandText = "SELECT SUM(amount) FROM Employee_Benefit WHERE employee_code = " + Conversions.ToString(num) + " AND '" + Strings.Format(DateAndTime.Now, "MM/dd/yyyy") + "' BETWEEN from_date AND to_date AND pay_period = 'R'";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read() && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0))))
			{
				text4 = text4 + " Per Day Ratio - " + Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)), "#,##0.00");
			}
			sqlDataReader.Close();
			sqlCommand.CommandText = "SELECT SUM(amount) FROM Employee_Benefit WHERE employee_code = " + Conversions.ToString(num) + " AND '" + Strings.Format(DateAndTime.Now, "MM/dd/yyyy") + "' BETWEEN from_date AND to_date AND pay_period = 'S'";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read() && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0))))
			{
				text4 = text4 + " Per Semi - " + Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)), "#,##0.00");
			}
			sqlDataReader.Close();
			sqlCommand.CommandText = "SELECT SUM(amount) FROM Employee_Benefit WHERE employee_code = " + Conversions.ToString(num) + " AND '" + Strings.Format(DateAndTime.Now, "MM/dd/yyyy") + "' BETWEEN from_date AND to_date AND pay_period = 'M'";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read() && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0))))
			{
				text4 = text4 + " Per Month - " + Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)), "#,##0.00");
			}
			sqlDataReader.Close();
			sqlCommand.CommandText = "SELECT SUM(amount) FROM Employee_Benefit_UO WHERE employee_code = " + Conversions.ToString(num) + " AND '" + Strings.Format(DateAndTime.Now, "MM/dd/yyyy") + "' BETWEEN from_date AND to_date AND pay_period = 'A'";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read() && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0))))
			{
				text3 = "Per Day - " + Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)), "#,##0.00");
			}
			sqlDataReader.Close();
			sqlCommand.CommandText = "SELECT SUM(amount) FROM Employee_Benefit_UO WHERE employee_code = " + Conversions.ToString(num) + " AND '" + Strings.Format(DateAndTime.Now, "MM/dd/yyyy") + "' BETWEEN from_date AND to_date AND pay_period = 'R'";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read() && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0))))
			{
				text3 = text3 + " Per Day Ratio - " + Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)), "#,##0.00");
			}
			sqlDataReader.Close();
			sqlCommand.CommandText = "SELECT SUM(amount) FROM Employee_Benefit_UO WHERE employee_code = " + Conversions.ToString(num) + " AND '" + Strings.Format(DateAndTime.Now, "MM/dd/yyyy") + "' BETWEEN from_date AND to_date AND pay_period = 'S'";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read() && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0))))
			{
				text3 = text3 + " Per Semi - " + Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)), "#,##0.00");
			}
			sqlDataReader.Close();
			sqlCommand.CommandText = "SELECT SUM(amount) FROM Employee_Benefit_UO WHERE employee_code = " + Conversions.ToString(num) + " AND '" + Strings.Format(DateAndTime.Now, "MM/dd/yyyy") + "' BETWEEN from_date AND to_date AND pay_period = 'M'";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read() && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0))))
			{
				text3 = text3 + " Per Month - " + Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)), "#,##0.00");
			}
			sqlDataReader.Close();
			sqlCommand.CommandText = "SELECT SUM(amount) FROM Employee_Adjustment WHERE employee_code = " + Conversions.ToString(num) + " AND '" + Strings.Format(DateAndTime.Now, "MM/dd/yyyy") + "' BETWEEN from_date AND to_date AND pay_period = 'A'";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read() && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0))))
			{
				text6 = "Per Day - " + Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)), "#,##0.00");
			}
			sqlDataReader.Close();
			sqlCommand.CommandText = "SELECT SUM(amount) FROM Employee_Adjustment WHERE employee_code = " + Conversions.ToString(num) + " AND '" + Strings.Format(DateAndTime.Now, "MM/dd/yyyy") + "' BETWEEN from_date AND to_date AND pay_period = 'R'";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read() && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0))))
			{
				text6 = text6 + " Per Day Ratio - " + Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)), "#,##0.00");
			}
			sqlDataReader.Close();
			sqlCommand.CommandText = "SELECT SUM(amount) FROM Employee_Adjustment WHERE employee_code = " + Conversions.ToString(num) + " AND '" + Strings.Format(DateAndTime.Now, "MM/dd/yyyy") + "' BETWEEN from_date AND to_date AND pay_period = 'S'";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read() && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0))))
			{
				text6 = text6 + " Per Semi - " + Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)), "#,##0.00");
			}
			sqlDataReader.Close();
			sqlCommand.CommandText = "SELECT SUM(amount) FROM Employee_Adjustment WHERE employee_code = " + Conversions.ToString(num) + " AND '" + Strings.Format(DateAndTime.Now, "MM/dd/yyyy") + "' BETWEEN from_date AND to_date AND pay_period = 'M'";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read() && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0))))
			{
				text6 = text6 + " Per Month - " + Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)), "#,##0.00");
			}
			sqlDataReader.Close();
			sqlCommand.CommandText = "SELECT SUM(amount) FROM Employee_Insurance WHERE employee_code = " + Conversions.ToString(num) + " AND '" + Strings.Format(DateAndTime.Now, "MM/dd/yyyy") + "' BETWEEN from_date AND to_date AND pay_period = 'S'";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read() && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0))))
			{
				text5 = text5 + " Per Semi - " + Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)), "#,##0.00");
			}
			sqlDataReader.Close();
			sqlCommand.CommandText = "SELECT SUM(amount) FROM Employee_Insurance WHERE employee_code = " + Conversions.ToString(num) + " AND '" + Strings.Format(DateAndTime.Now, "MM/dd/yyyy") + "' BETWEEN from_date AND to_date AND pay_period = 'M'";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read() && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0))))
			{
				text5 = text5 + " Per Month - " + Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)), "#,##0.00");
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			text2 = Strings.LTrim(text2);
			text4 = Strings.LTrim(text4);
			text3 = Strings.LTrim(text3);
			text5 = Strings.LTrim(text5);
			if (Operators.CompareString(text2, "", TextCompare: false) != 0)
			{
				lblInfo.Text = lblInfo.Text + "\nDe Minimis [" + text2 + "]";
			}
			if (Operators.CompareString(text4, "", TextCompare: false) != 0)
			{
				lblInfo.Text = lblInfo.Text + "\nOther Benefit [" + text4 + "]";
			}
			if (Operators.CompareString(text3, "", TextCompare: false) != 0)
			{
				lblInfo.Text = lblInfo.Text + "\nBenefit UO [" + text3 + "]";
			}
			if (Operators.CompareString(text5, "", TextCompare: false) != 0)
			{
				lblInfo.Text = lblInfo.Text + "\nInsurance [" + text5 + "]";
			}
			if (Operators.CompareString(text6, "", TextCompare: false) != 0)
			{
				lblInfo.Text = lblInfo.Text + "\nAdjustment [" + text6 + "]";
			}
		}
		else
		{
			lblInfo.Text = "";
		}
	}

	private bool CheckEmploymentToAttendance(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction, string strTableName, ref string strMessage, string strTitle)
	{
		int num = 0;
		SqlDataReader sqlDataReader = new SqlCommand("SELECT DISTINCT " + strTableName + ".date_day FROM " + strTableName + " INNER JOIN Payroll ON " + strTableName + ".ref_code = Payroll.ref_code INNER JOIN Employee_Employment ON Payroll.employee_code = Employee_Employment.employee_code WHERE Payroll.employee_code = " + lblCodeNumber.Text + " AND date_day NOT IN ( SELECT " + strTableName + ".date_day FROM " + strTableName + " INNER JOIN Payroll ON " + strTableName + ".ref_code = Payroll.ref_code INNER JOIN Employee_Employment ON Payroll.employee_code = Employee_Employment.employee_code  WHERE Payroll.employee_code = " + lblCodeNumber.Text + " AND " + strTableName + ".date_day BETWEEN Employee_Employment.[start_date] AND Employee_Employment.end_date )", myConnection, mySQLTransaction).ExecuteReader();
		checked
		{
			bool result;
			if (sqlDataReader.Read())
			{
				result = true;
				do
				{
					if (Operators.CompareString(strMessage, "", TextCompare: false) == 0)
					{
						num++;
						if (num == 1)
						{
							strMessage = strMessage + strTitle + "\n";
						}
						strMessage += Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)), "MM/dd/yyyy");
					}
					else
					{
						num++;
						if (num == 1)
						{
							strMessage = strMessage + "\n" + strTitle + "\n";
							strMessage += Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)), "MM/dd/yyyy");
						}
						else
						{
							strMessage = strMessage + ", " + Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)), "MM/dd/yyyy");
						}
					}
				}
				while (sqlDataReader.Read());
			}
			else
			{
				result = false;
			}
			sqlDataReader.Close();
			return result;
		}
	}

	private bool CheckSalaryToEmployment(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		SqlDataReader sqlDataReader = new SqlCommand("SELECT TOP 1 [date] FROM Employee_Salary_Rate WHERE employee_code = " + lblCodeNumber.Text + " AND [date] <= (SELECT TOP 1 [start_date] FROM Employee_Employment WHERE employee_code = " + lblCodeNumber.Text + " ORDER BY [start_date])", myConnection, mySQLTransaction).ExecuteReader();
		bool result = !sqlDataReader.Read();
		sqlDataReader.Close();
		return result;
	}

	private bool CheckSalaryToEmploymentFrom(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		SqlDataReader sqlDataReader = new SqlCommand("SELECT TOP 1 [date] FROM Employee_Salary_Rate WHERE employee_code = " + lblCodeNumber.Text + " AND [date] < (SELECT TOP 1 [start_date] FROM Employee_Employment WHERE employee_code = " + lblCodeNumber.Text + " ORDER BY [start_date])", myConnection, mySQLTransaction).ExecuteReader();
		bool result = (sqlDataReader.Read() ? true : false);
		sqlDataReader.Close();
		return result;
	}

	private bool CheckSalaryLoanEmployment(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		SqlDataReader sqlDataReader = new SqlCommand("SELECT * FROM Company_Loan WHERE employee_code = " + lblCodeNumber.Text.Trim() + " AND form_no NOT IN (SELECT form_no FROM Company_Loan INNER JOIN Employee_Employment ON Company_Loan.employee_code = Employee_Employment.employee_code WHERE Company_Loan.date_granted BETWEEN Employee_Employment.[start_date] AND Employee_Employment.end_date)", myConnection, mySQLTransaction).ExecuteReader();
		bool result = (sqlDataReader.Read() ? true : false);
		sqlDataReader.Close();
		return result;
	}

	private bool CheckTaxStatusToEmployment(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		SqlDataReader sqlDataReader = new SqlCommand("SELECT TOP 1 [date] FROM Employee_Tax_Status WHERE employee_code = " + lblCodeNumber.Text + " AND [date] <= (SELECT TOP 1 [start_date] FROM Employee_Employment WHERE employee_code = " + lblCodeNumber.Text + " ORDER BY [start_date])", myConnection, mySQLTransaction).ExecuteReader();
		bool result = !sqlDataReader.Read();
		sqlDataReader.Close();
		return result;
	}

	private bool CheckTaxStatusToEmploymentFrom(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		SqlDataReader sqlDataReader = new SqlCommand("SELECT TOP 1 [date] FROM Employee_Tax_Status WHERE employee_code = " + lblCodeNumber.Text + " AND [date] < (SELECT TOP 1 [start_date] FROM Employee_Employment WHERE employee_code = " + lblCodeNumber.Text + " ORDER BY [start_date])", myConnection, mySQLTransaction).ExecuteReader();
		bool result = (sqlDataReader.Read() ? true : false);
		sqlDataReader.Close();
		return result;
	}

	private bool CheckPayrollEmployment(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		new SqlConnection(modVariable.strConnection);
		new SqlCommand();
		bool flag = false;
		string text = "";
		bool result = false;
		SqlDataReader sqlDataReader = new SqlCommand("SELECT * FROM Payroll WHERE employee_code = " + lblCodeNumber.Text.Trim() + " AND ref_code NOT IN (SELECT ref_code FROM Payroll INNER JOIN Employee_Employment ON Payroll.employee_code = Employee_Employment.employee_code WHERE Payroll.from_date BETWEEN Employee_Employment.[start_date] AND Employee_Employment.end_date AND Employee_Employment.status = 'O')", myConnection, mySQLTransaction).ExecuteReader();
		checked
		{
			if (sqlDataReader.Read())
			{
				do
				{
					flag = false;
					int num = EmploymentForm.grdDetail.RowCount - 1;
					for (int i = 0; i <= num; i++)
					{
						DateTime dateTime = Conversions.ToDate(EmploymentForm.grdDetail[1, i].Value);
						text = Conversions.ToString(EmploymentForm.grdDetail[3, i].Value);
						if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectLessEqual(sqlDataReader.GetValue(2), dateTime, TextCompare: false), Operators.CompareObjectLessEqual(dateTime, sqlDataReader.GetValue(3), TextCompare: false)), Operators.CompareString(text, "O", TextCompare: false) == 0)))
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						result = true;
						break;
					}
				}
				while (sqlDataReader.Read());
			}
			else
			{
				result = false;
			}
			sqlDataReader.Close();
			return result;
		}
	}

	private bool CheckOffPayrollEmployment(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		new SqlConnection(modVariable.strConnection);
		new SqlCommand();
		bool flag = false;
		string text = "";
		bool result = false;
		SqlDataReader sqlDataReader = new SqlCommand("SELECT * FROM Off_Payroll WHERE employee_code = " + lblCodeNumber.Text.Trim() + " AND ref_code NOT IN (SELECT ref_code FROM Off_Payroll INNER JOIN Employee_Employment ON Off_Payroll.employee_code = Employee_Employment.employee_code WHERE Off_Payroll.from_date BETWEEN Employee_Employment.[start_date] AND Employee_Employment.end_date AND Employee_Employment.status = 'U')", myConnection, mySQLTransaction).ExecuteReader();
		checked
		{
			if (sqlDataReader.Read())
			{
				do
				{
					flag = false;
					int num = EmploymentForm.grdDetail.RowCount - 1;
					for (int i = 0; i <= num; i++)
					{
						DateTime dateTime = Conversions.ToDate(EmploymentForm.grdDetail[1, i].Value);
						text = Conversions.ToString(EmploymentForm.grdDetail[3, i].Value);
						if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectLessEqual(sqlDataReader.GetValue(2), dateTime, TextCompare: false), Operators.CompareObjectLessEqual(dateTime, sqlDataReader.GetValue(3), TextCompare: false)), Operators.CompareString(text, "U", TextCompare: false) == 0)))
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						result = true;
						break;
					}
				}
				while (sqlDataReader.Read());
			}
			else
			{
				result = false;
			}
			sqlDataReader.Close();
			return result;
		}
	}

	public override void ModeAdd()
	{
		btnAdd.Visible = true;
		btnUpdate.Visible = false;
		btnDelete.Visible = false;
		AcceptButton = btnAdd;
	}

	public override void ModeEdit()
	{
		btnAdd.Visible = false;
		btnUpdate.Visible = true;
		btnDelete.Visible = true;
		btnDelete.Enabled = true;
		AcceptButton = btnUpdate;
	}

	private void OpenPictureDialog()
	{
		string strSize = "";
		double num = 0.0;
		if (OFDialog.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		if (Operators.CompareString(new FileInfo(OFDialog.FileName).Extension.ToUpper(), ".JPG", TextCompare: false) != 0)
		{
			txtPath.Clear();
			picDefault.Visible = true;
			picProfile.Visible = false;
			modMessages.FileTypeError("Picture File", "jpg");
			return;
		}
		num = modFileProperty.GetFileSize(OFDialog.FileName, ref strSize);
		switch (strSize)
		{
		case "BYTES":
		case "KB":
			txtPath.Text = OFDialog.FileName;
			picDefault.Visible = false;
			picProfile.Visible = true;
			picProfile.Image = Image.FromFile(txtPath.Text);
			break;
		case "MB":
			if (num > 1.0)
			{
				modMessages.FileSizeError("Image");
				break;
			}
			txtPath.Text = OFDialog.FileName;
			picDefault.Visible = false;
			picProfile.Visible = true;
			picProfile.Image = Image.FromFile(txtPath.Text);
			break;
		case "GB":
		case "TB":
			modMessages.FileSizeError("Image");
			break;
		}
	}

	public override void PressF5()
	{
		ClearInfo();
		ModeAdd();
		txtFirstName.Focus();
	}

	public override void ProcessAdd()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		bool flag = false;
		blnPass = true;
		ValidateData();
		if (!blnPass)
		{
			return;
		}
		myConnection.Open();
		sqlCommand.Connection = myConnection;
		sqlCommand.CommandText = "SELECT * FROM Employee WHERE last_name = '" + txtLastName.Text.Trim() + "' AND first_name='" + txtFirstName.Text.Trim() + "' AND middle_name='" + txtMiddleName.Text.Trim() + "' AND suffix = '" + txtSuffix.Text.Trim() + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			blnPass = false;
			modMessages.ExistError("NAME");
			txtLastName.Focus();
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT * FROM Employee WHERE company_id = '" + txtCompanyID.Text.Trim() + "'";
		SqlDataReader sqlDataReader2 = sqlCommand.ExecuteReader();
		if (sqlDataReader2.Read())
		{
			blnPass = false;
			modMessages.ExistError("COMPANY ID NO.");
			txtCompanyID.Focus();
		}
		sqlDataReader2.Close();
		if (txtATMNo.Text.Trim().Length > 0)
		{
			sqlCommand.CommandText = "SELECT * FROM Employee WHERE atm_no = '" + txtATMNo.Text.Trim() + "'";
			SqlDataReader sqlDataReader3 = sqlCommand.ExecuteReader();
			if (sqlDataReader3.Read())
			{
				blnPass = false;
				modMessages.ExistError("ATM NO.");
				txtATMNo.Focus();
			}
			sqlDataReader3.Close();
		}
		sqlCommand.CommandText = "SELECT * FROM Employee WHERE tin = '" + txtTIN.Text.Trim() + "'";
		SqlDataReader sqlDataReader4 = sqlCommand.ExecuteReader();
		if (sqlDataReader4.Read())
		{
			blnPass = false;
			modMessages.ExistError("TIN No.");
			txtTIN.Focus();
		}
		sqlDataReader4.Close();
		sqlCommand.CommandText = "SELECT * FROM Employee WHERE sss = '" + txtSSS.Text.Trim() + "'";
		SqlDataReader sqlDataReader5 = sqlCommand.ExecuteReader();
		if (sqlDataReader5.Read())
		{
			blnPass = false;
			modMessages.ExistError("SSS No.");
			txtSSS.Focus();
		}
		sqlDataReader5.Close();
		if (txtUnifed.Text.Trim().Length > 0)
		{
			sqlCommand.CommandText = "SELECT * FROM Employee WHERE unifed = '" + txtUnifed.Text.Trim() + "'";
			SqlDataReader sqlDataReader6 = sqlCommand.ExecuteReader();
			if (sqlDataReader6.Read())
			{
				blnPass = false;
				modMessages.ExistError("Unifed No.");
				txtUnifed.Focus();
			}
			sqlDataReader6.Close();
		}
		sqlCommand.CommandText = "SELECT * FROM Employee WHERE philhealth = '" + txtPhilhealth.Text.Trim() + "'";
		SqlDataReader sqlDataReader7 = sqlCommand.ExecuteReader();
		if (sqlDataReader7.Read())
		{
			blnPass = false;
			modMessages.ExistError("Philhealth No.");
			txtPhilhealth.Focus();
		}
		sqlDataReader7.Close();
		sqlCommand.CommandText = "SELECT * FROM Employee WHERE pagibig = '" + txtPagibig.Text.Trim() + "'";
		SqlDataReader sqlDataReader8 = sqlCommand.ExecuteReader();
		if (sqlDataReader8.Read())
		{
			blnPass = false;
			modMessages.ExistError("Pagibig No.");
			txtPagibig.Focus();
		}
		sqlDataReader8.Close();
		if (txtNationalID.Text.Trim().Length > 0)
		{
			sqlCommand.CommandText = "SELECT * FROM Employee WHERE national_id = '" + txtNationalID.Text.Trim() + "'";
			SqlDataReader sqlDataReader9 = sqlCommand.ExecuteReader();
			if (sqlDataReader9.Read())
			{
				blnPass = false;
				modMessages.ExistError("National ID");
				txtNationalID.Focus();
			}
			sqlDataReader9.Close();
		}
		myConnection.Close();
		if (!blnPass || modMessages.AddMessage() != 1)
		{
			return;
		}
		Enabled = false;
		myConnection.Open();
		sqlCommand.Connection = myConnection;
		SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
		sqlCommand.CommandText = "INSERT INTO Employee (company_id, last_name, first_name, middle_name, suffix, gender, birthdate, civil_status, alias, phone, email, province, city, street, emergency_name, emergency_relation, emergency_phone, emergency_address, atm_no, tin, sss, philhealth, pagibig, unifed, national_id, philhealth_lifetime, philhealth_startdate, sss_manual, sss_startdate, picture_path) VALUES (@company_id, @last_name, @first_name, @middle_name, @suffix, @gender, @birthdate, @civil_status, @alias, @phone, @email, @province, @city, @street, @emergency_name, @emergency_relation, @emergency_phone, @emergency_address, @atm_no, @tin, @sss, @philhealth, @pagibig, @unifed, @national_id, @philhealth_lifetime, @philhealth_startdate, @sss_manual, @sss_startdate, @picture_path); SELECT SCOPE_IDENTITY()";
		sqlCommand.Parameters.AddWithValue("@company_id", txtCompanyID.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@last_name", txtLastName.Text);
		sqlCommand.Parameters.AddWithValue("@first_name", txtFirstName.Text);
		sqlCommand.Parameters.AddWithValue("@middle_name", txtMiddleName.Text);
		sqlCommand.Parameters.AddWithValue("@suffix", txtSuffix.Text.Trim());
		if (optMale.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@gender", "M");
		}
		else
		{
			sqlCommand.Parameters.AddWithValue("@gender", "F");
		}
		sqlCommand.Parameters.AddWithValue("@birthdate", Strings.Format(dtpBirthdate.Value, "MM/dd/yyyy"));
		switch (cmbCivilStatus.Text.Trim())
		{
		case "Single":
			sqlCommand.Parameters.AddWithValue("@civil_status", "S");
			break;
		case "Married":
			sqlCommand.Parameters.AddWithValue("@civil_status", "M");
			break;
		case "Widowed":
			sqlCommand.Parameters.AddWithValue("@civil_status", "W");
			break;
		}
		sqlCommand.Parameters.AddWithValue("@alias", txtAlias.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@province", RuntimeHelpers.GetObjectValue(cmbProvince.SelectedValue));
		sqlCommand.Parameters.AddWithValue("@city", RuntimeHelpers.GetObjectValue(cmbCity.SelectedValue));
		sqlCommand.Parameters.AddWithValue("@street", txtStreet.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@emergency_name", txtEmergencyName.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@emergency_relation", txtEmergencyRelation.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@emergency_phone", txtEmergencyPhone.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@emergency_address", txtEmergencyAddress.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@atm_no", txtATMNo.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@tin", txtTIN.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@sss", txtSSS.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@philhealth", txtPhilhealth.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@pagibig", txtPagibig.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@unifed", txtUnifed.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@national_id", txtNationalID.Text.Trim());
		if (optNo.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@philhealth_lifetime", "N");
		}
		else
		{
			sqlCommand.Parameters.AddWithValue("@philhealth_lifetime", "Y");
		}
		sqlCommand.Parameters.AddWithValue("@philhealth_startdate", dtpStartDate.Value);
		if (optSSSNo.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@sss_manual", "N");
		}
		else
		{
			sqlCommand.Parameters.AddWithValue("@sss_manual", "Y");
		}
		sqlCommand.Parameters.AddWithValue("@sss_startdate", dtpSSSStartDate.Value);
		sqlCommand.Parameters.AddWithValue("@picture_path", txtPath.Text.Trim());
		sqlCommand.Transaction = mySQLTransaction;
		lblCodeNumber.Text = Conversions.ToString(sqlCommand.ExecuteScalar());
		sqlCommand.CommandText = "INSERT INTO Employee_Other (employee_code, religion, nationality, height, weight, blood_type, known_illness, allergies, maintenance, spouse_name, spouse_birthdate, spouse_phone, spouse_occupation, spouse_company, spouse_company_address, father_name, father_occupation, father_phone, mother_name, mother_occupation, mother_phone, parent_address) VALUES (@employee_code, @religion, @nationality, @height, @weight, @blood_type, @known_illness, @allergies, @maintenance, @spouse_name, @spouse_birthdate, @spouse_phone, @spouse_occupation, @spouse_company, @spouse_company_address, @father_name, @father_occupation, @father_phone, @mother_name, @mother_occupation, @mother_phone, @parent_address)";
		sqlCommand.Parameters.AddWithValue("@employee_code", lblCodeNumber.Text);
		sqlCommand.Parameters.AddWithValue("@religion", EmployeeOtherForm.txtReligion.Text);
		sqlCommand.Parameters.AddWithValue("@nationality", EmployeeOtherForm.txtNationality.Text);
		sqlCommand.Parameters.AddWithValue("@height", EmployeeOtherForm.txtHeight.Text);
		sqlCommand.Parameters.AddWithValue("@weight", EmployeeOtherForm.txtWeight.Text);
		sqlCommand.Parameters.AddWithValue("@blood_type", EmployeeOtherForm.txtBloodType.Text);
		sqlCommand.Parameters.AddWithValue("@known_illness", EmployeeOtherForm.txtKnownIllness.Text);
		sqlCommand.Parameters.AddWithValue("@allergies", EmployeeOtherForm.txtAllergies.Text);
		sqlCommand.Parameters.AddWithValue("@maintenance", EmployeeOtherForm.txtMaintenance.Text);
		sqlCommand.Parameters.AddWithValue("@spouse_name", EmployeeOtherForm.txtSpouseName.Text);
		sqlCommand.Parameters.AddWithValue("@spouse_birthdate", EmployeeOtherForm.dtpSpouseBirthdate.Value);
		sqlCommand.Parameters.AddWithValue("@spouse_phone", EmployeeOtherForm.txtSpousePhone.Text);
		sqlCommand.Parameters.AddWithValue("@spouse_occupation", EmployeeOtherForm.txtSpouseOccupation.Text);
		sqlCommand.Parameters.AddWithValue("@spouse_company", EmployeeOtherForm.txtSpouseCompany.Text);
		sqlCommand.Parameters.AddWithValue("@spouse_company_address", EmployeeOtherForm.txtSpouseCompanyAddress.Text);
		sqlCommand.Parameters.AddWithValue("@father_name", EmployeeOtherForm.txtFatherName.Text);
		sqlCommand.Parameters.AddWithValue("@father_occupation", EmployeeOtherForm.txtFatherOccupation.Text);
		sqlCommand.Parameters.AddWithValue("@father_phone", EmployeeOtherForm.txtFatherPhone.Text);
		sqlCommand.Parameters.AddWithValue("@mother_name", EmployeeOtherForm.txtMotherName.Text);
		sqlCommand.Parameters.AddWithValue("@mother_occupation", EmployeeOtherForm.txtMotherOccupation.Text);
		sqlCommand.Parameters.AddWithValue("@mother_phone", EmployeeOtherForm.txtMotherPhone.Text);
		sqlCommand.Parameters.AddWithValue("@parent_address", EmployeeOtherForm.txtParentAddress.Text);
		sqlCommand.ExecuteNonQuery();
		ChildrenForm.intPublicEmployeeCode = Conversions.ToInteger(lblCodeNumber.Text.Trim());
		ChildrenForm.GridUpdatePrimaryKey(Conversions.ToInteger(lblCodeNumber.Text.Trim()));
		ChildrenForm.FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
		BenefitUOForm.intPublicEmployeeCode = Conversions.ToInteger(lblCodeNumber.Text.Trim());
		BenefitUOForm.GridUpdatePrimaryKey(Conversions.ToInteger(lblCodeNumber.Text.Trim()));
		BenefitUOForm.FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
		BenefitForm.intPublicEmployeeCode = Conversions.ToInteger(lblCodeNumber.Text.Trim());
		BenefitForm.GridUpdatePrimaryKey(Conversions.ToInteger(lblCodeNumber.Text.Trim()));
		BenefitForm.FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
		DeMinimisBenefitDetailForm.intPublicEmployeeCode = Conversions.ToInteger(lblCodeNumber.Text.Trim());
		DeMinimisBenefitDetailForm.GridUpdatePrimaryKey(Conversions.ToInteger(lblCodeNumber.Text.Trim()));
		DeMinimisBenefitDetailForm.FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
		AdjustmentForm.intPublicEmployeeCode = Conversions.ToInteger(lblCodeNumber.Text.Trim());
		AdjustmentForm.GridUpdatePrimaryKey(Conversions.ToInteger(lblCodeNumber.Text.Trim()));
		AdjustmentForm.FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
		EmploymentForm.intPublicEmployeeCode = Conversions.ToInteger(lblCodeNumber.Text.Trim());
		EmploymentForm.GridUpdatePrimaryKey(Conversions.ToInteger(lblCodeNumber.Text.Trim()));
		EmploymentForm.FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
		SalaryDetailForm.intPublicEmployeeCode = Conversions.ToInteger(lblCodeNumber.Text.Trim());
		SalaryDetailForm.GridUpdatePrimaryKey(Conversions.ToInteger(lblCodeNumber.Text.Trim()));
		SalaryDetailForm.FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
		TaxStatusForm.intPublicEmployeeCode = Conversions.ToInteger(lblCodeNumber.Text.Trim());
		TaxStatusForm.GridUpdatePrimaryKey(Conversions.ToInteger(lblCodeNumber.Text.Trim()));
		TaxStatusForm.FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
		LeaveForm.intPublicEmployeeCode = Conversions.ToInteger(lblCodeNumber.Text.Trim());
		LeaveForm.GridUpdatePrimaryKey(Conversions.ToInteger(lblCodeNumber.Text.Trim()));
		LeaveForm.FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
		ManualBaseForm.intPublicEmployeeCode = Conversions.ToInteger(lblCodeNumber.Text.Trim());
		ManualBaseForm.GridUpdatePrimaryKey(Conversions.ToInteger(lblCodeNumber.Text.Trim()));
		ManualBaseForm.FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
		InsuranceForm.intPublicEmployeeCode = Conversions.ToInteger(lblCodeNumber.Text.Trim());
		InsuranceForm.GridUpdatePrimaryKey(Conversions.ToInteger(lblCodeNumber.Text.Trim()));
		InsuranceForm.FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
		EmployeeOtherForm.intPublicEmployeeCode = Conversions.ToInteger(lblCodeNumber.Text.Trim());
		EmployeeOtherForm.GridEducationUpdatePrimaryKey(Conversions.ToInteger(lblCodeNumber.Text.Trim()));
		EmployeeOtherForm.FillEducationDatabaseRecord(ref myConnection, ref mySQLTransaction);
		EmployeeOtherForm.GridPastUpdatePrimaryKey(Conversions.ToInteger(lblCodeNumber.Text.Trim()));
		EmployeeOtherForm.FillPastDatabaseRecord(ref myConnection, ref mySQLTransaction);
		EmployeeOtherForm.GridChildrenUpdatePrimaryKey(Conversions.ToInteger(lblCodeNumber.Text.Trim()));
		EmployeeOtherForm.FillChildrenDatabaseRecord(ref myConnection, ref mySQLTransaction);
		EmployeeOtherForm.GridNextUpdatePrimaryKey(Conversions.ToInteger(lblCodeNumber.Text.Trim()));
		EmployeeOtherForm.FillNextDatabaseRecord(ref myConnection, ref mySQLTransaction);
		EmployeeOtherForm.GridIDUpdatePrimaryKey(Conversions.ToInteger(lblCodeNumber.Text.Trim()));
		EmployeeOtherForm.FillIDDatabaseRecord(ref myConnection, ref mySQLTransaction);
		EmployeeOtherForm.GridCharacterUpdatePrimaryKey(Conversions.ToInteger(lblCodeNumber.Text.Trim()));
		EmployeeOtherForm.FillCharacterDatabaseRecord(ref myConnection, ref mySQLTransaction);
		EmployeeOtherForm.GridMembershipUpdatePrimaryKey(Conversions.ToInteger(lblCodeNumber.Text.Trim()));
		EmployeeOtherForm.FillMembershipDatabaseRecord(ref myConnection, ref mySQLTransaction);
		EmployeeDocument.intPublicEmployeeCode = Conversions.ToInteger(lblCodeNumber.Text.Trim());
		EmployeeDocument.GridUpdatePrimaryKey(Conversions.ToInteger(lblCodeNumber.Text.Trim()));
		EmployeeDocument.FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
		string strMessage = "";
		bool flag2 = false;
		string[] array = new string[7] { "Payroll_Adjustment", "Payroll_DeMinimis_Benefit", "Payroll_Insurance", "Payroll_Leave", "Payroll_Loan", "Payroll_Other_Form_Compensation", "Payroll" };
		string[] array2 = new string[7] { "Salary Adjustment", "Benefit", "Health and Hospital Insurance", "Leave", "Loan", "Other Form Compensation", "Payroll" };
		int num = 0;
		do
		{
			if (CheckEmploymentToAttendance(ref myConnection, ref mySQLTransaction, array[num], ref strMessage, array2[num]))
			{
				flag2 = true;
				flag = true;
			}
			num = checked(num + 1);
		}
		while (num <= 5);
		if (Operators.CompareString(strMessage, "", TextCompare: false) != 0)
		{
			modMessagesReturn.CallMessageLongOK(strMessage);
		}
		if (Operators.CompareString(modCipher.FindAccess(modVariable.strShareCurrentPosition, "Reference - Employee Salary Rate", "ADD"), "Y", TextCompare: false) == 0 && CheckSalaryToEmployment(ref myConnection, ref mySQLTransaction))
		{
			flag2 = true;
			modMessages.SalaryRateMissingError();
		}
		if (CheckTaxStatusToEmployment(ref myConnection, ref mySQLTransaction))
		{
			flag2 = true;
			modMessages.TaxStatusMissingError();
		}
		if (CheckTaxStatusToEmploymentFrom(ref myConnection, ref mySQLTransaction))
		{
			flag2 = true;
			modMessages.TaxStatusOutofRangeError();
		}
		if (!flag)
		{
			if (CheckPayrollEmployment(ref myConnection, ref mySQLTransaction))
			{
				flag2 = true;
				modMessages.PayrollOutofRangeError("Official");
			}
			if (CheckOffPayrollEmployment(ref myConnection, ref mySQLTransaction))
			{
				flag2 = true;
				modMessages.PayrollOutofRangeError("Unofficial");
			}
		}
		if (flag2)
		{
			mySQLTransaction.Rollback();
			myConnection.Close();
			Enabled = true;
			modMessages.CancelUpdateError("added");
			return;
		}
		modFunctions.AddProcess(strAccessForm, 1, Conversions.ToDecimal(lblCodeNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
		mySQLTransaction.Commit();
		EmploymentForm.myDSGrid.AcceptChanges();
		SalaryDetailForm.myDSGrid.AcceptChanges();
		BenefitUOForm.myDSGrid.AcceptChanges();
		BenefitForm.myDSGrid.AcceptChanges();
		DeMinimisBenefitDetailForm.myDSGrid.AcceptChanges();
		AdjustmentForm.myDSGrid.AcceptChanges();
		TaxStatusForm.myDSGrid.AcceptChanges();
		LeaveForm.myDSGrid.AcceptChanges();
		ManualBaseForm.myDSGrid.AcceptChanges();
		InsuranceForm.myDSGrid.AcceptChanges();
		ChildrenForm.myDSGrid.AcceptChanges();
		EmployeeOtherForm.myDSEducationGrid.AcceptChanges();
		EmployeeOtherForm.myDSPastGrid.AcceptChanges();
		EmployeeOtherForm.myDSChildGrid.AcceptChanges();
		EmployeeOtherForm.myDSNextGrid.AcceptChanges();
		EmployeeOtherForm.myDSIDGrid.AcceptChanges();
		EmployeeOtherForm.myDSCharacterGrid.AcceptChanges();
		EmployeeOtherForm.myDSMembershipGrid.AcceptChanges();
		EmployeeDocument.myDSGrid.AcceptChanges();
		myConnection.Close();
		Enabled = true;
		modMessages.DoneAddInfo();
		ModeEnable();
		ModeEdit();
		GetCurrentSalaryRate();
		txtLastName.Focus();
	}

	public override void ProcessDelete()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = myConnection;
		if (modMessages.DeleteMessage() == 1)
		{
			Enabled = false;
			myConnection.Open();
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.Parameters.AddWithValue("@code", lblCodeNumber.Text.Trim());
			sqlCommand.CommandText = "DELETE FROM Employee_Children WHERE employee_code = @code";
			sqlCommand.ExecuteNonQuery();
			sqlCommand.CommandText = "DELETE FROM Employee_Manual_Base WHERE employee_code = @code";
			sqlCommand.ExecuteNonQuery();
			sqlCommand.CommandText = "DELETE FROM Employee_Reference WHERE employee_code = @code";
			sqlCommand.ExecuteNonQuery();
			sqlCommand.CommandText = "DELETE FROM Employee_File WHERE employee_code = @code";
			sqlCommand.ExecuteNonQuery();
			sqlCommand.CommandText = "DELETE FROM Employee_Employment WHERE employee_code = @code";
			sqlCommand.ExecuteNonQuery();
			sqlCommand.CommandText = "DELETE FROM Employee_DeMinimis_Benefit WHERE employee_code = @code";
			sqlCommand.ExecuteNonQuery();
			sqlCommand.CommandText = "DELETE FROM Employee_Salary_Rate WHERE employee_code = @code";
			sqlCommand.ExecuteNonQuery();
			sqlCommand.CommandText = "DELETE FROM Employee_Tax_Status WHERE employee_code = @code";
			sqlCommand.ExecuteNonQuery();
			sqlCommand.CommandText = "DELETE FROM Employee_Leave WHERE employee_code = @code";
			sqlCommand.ExecuteNonQuery();
			sqlCommand.CommandText = "DELETE FROM Employee_Other WHERE employee_code = @code";
			sqlCommand.ExecuteNonQuery();
			sqlCommand.CommandText = "DELETE FROM Employee_Past_Employment WHERE employee_code = @code";
			sqlCommand.ExecuteNonQuery();
			sqlCommand.CommandText = "DELETE FROM Employee_Child WHERE employee_code = @code";
			sqlCommand.ExecuteNonQuery();
			sqlCommand.CommandText = "DELETE FROM Employee_Next_Kin WHERE employee_code = @code";
			sqlCommand.ExecuteNonQuery();
			sqlCommand.CommandText = "DELETE FROM Employee_Other_ID WHERE employee_code = @code";
			sqlCommand.ExecuteNonQuery();
			sqlCommand.CommandText = "DELETE FROM Employee_Character WHERE employee_code = @code";
			sqlCommand.ExecuteNonQuery();
			sqlCommand.CommandText = "DELETE FROM Employee WHERE code = @code";
			sqlCommand.ExecuteNonQuery();
			modFunctions.AddProcess(strAccessForm, 2, Conversions.ToDecimal(lblCodeNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			EmploymentForm.myDSGrid.AcceptChanges();
			SalaryDetailForm.myDSGrid.AcceptChanges();
			BenefitUOForm.myDSGrid.AcceptChanges();
			BenefitForm.myDSGrid.AcceptChanges();
			DeMinimisBenefitDetailForm.myDSGrid.AcceptChanges();
			AdjustmentForm.myDSGrid.AcceptChanges();
			TaxStatusForm.myDSGrid.AcceptChanges();
			LeaveForm.myDSGrid.AcceptChanges();
			ManualBaseForm.myDSGrid.AcceptChanges();
			InsuranceForm.myDSGrid.AcceptChanges();
			ChildrenForm.myDSGrid.AcceptChanges();
			EmployeeOtherForm.myDSEducationGrid.AcceptChanges();
			EmployeeOtherForm.myDSPastGrid.AcceptChanges();
			EmployeeOtherForm.myDSChildGrid.AcceptChanges();
			EmployeeOtherForm.myDSNextGrid.AcceptChanges();
			EmployeeOtherForm.myDSIDGrid.AcceptChanges();
			EmployeeOtherForm.myDSCharacterGrid.AcceptChanges();
			EmployeeOtherForm.myDSMembershipGrid.AcceptChanges();
			EmployeeDocument.myDSGrid.AcceptChanges();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneDeleteInfo();
			ClearInfo();
			ModeAdd();
			GetCurrentSalaryRate();
			txtLastName.Focus();
		}
	}

	public override void ProcessUpdate()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		bool flag = false;
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.Connection = myConnection;
		blnPass = true;
		ValidateData();
		if (!blnPass)
		{
			return;
		}
		myConnection.Open();
		sqlCommand.CommandText = "SELECT * FROM Employee WHERE code <> " + lblCodeNumber.Text.Trim() + " AND last_name='" + txtLastName.Text + "' AND first_name='" + txtFirstName.Text + "' AND middle_name='" + txtMiddleName.Text + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			blnPass = false;
			modMessages.ExistError("NAME");
			txtLastName.Focus();
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT * FROM Employee WHERE code <> " + lblCodeNumber.Text.Trim() + " AND company_id = '" + txtCompanyID.Text.Trim() + "'";
		SqlDataReader sqlDataReader2 = sqlCommand.ExecuteReader();
		if (sqlDataReader2.Read())
		{
			blnPass = false;
			modMessages.ExistError("COMPANY ID NO.");
			txtCompanyID.Focus();
		}
		sqlDataReader2.Close();
		if (txtATMNo.Text.Trim().Length > 0)
		{
			sqlCommand.CommandText = "SELECT * FROM Employee WHERE code <> " + lblCodeNumber.Text.Trim() + " AND atm_no = '" + txtATMNo.Text.Trim() + "'";
			SqlDataReader sqlDataReader3 = sqlCommand.ExecuteReader();
			if (sqlDataReader3.Read())
			{
				blnPass = false;
				modMessages.ExistError("ATM NO.");
				txtATMNo.Focus();
			}
			sqlDataReader3.Close();
		}
		sqlCommand.CommandText = "SELECT * FROM Employee WHERE code <> " + lblCodeNumber.Text.Trim() + " AND tin = '" + txtTIN.Text.Trim() + "'";
		SqlDataReader sqlDataReader4 = sqlCommand.ExecuteReader();
		if (sqlDataReader4.Read())
		{
			blnPass = false;
			modMessages.ExistError("TIN No.");
			txtTIN.Focus();
		}
		sqlDataReader4.Close();
		sqlCommand.CommandText = "SELECT * FROM Employee WHERE code <> " + lblCodeNumber.Text.Trim() + " AND sss = '" + txtSSS.Text.Trim() + "'";
		SqlDataReader sqlDataReader5 = sqlCommand.ExecuteReader();
		if (sqlDataReader5.Read())
		{
			blnPass = false;
			modMessages.ExistError("SSS No.");
			txtSSS.Focus();
		}
		sqlDataReader5.Close();
		if (txtUnifed.Text.Trim().Length > 0)
		{
			sqlCommand.CommandText = "SELECT * FROM Employee WHERE code <> " + lblCodeNumber.Text.Trim() + " AND unifed = '" + txtUnifed.Text.Trim() + "'";
			SqlDataReader sqlDataReader6 = sqlCommand.ExecuteReader();
			if (sqlDataReader6.Read())
			{
				blnPass = false;
				modMessages.ExistError("Unifed No.");
				txtUnifed.Focus();
			}
			sqlDataReader6.Close();
		}
		sqlCommand.CommandText = "SELECT * FROM Employee WHERE code <> " + lblCodeNumber.Text.Trim() + " AND philhealth = '" + txtPhilhealth.Text.Trim() + "'";
		SqlDataReader sqlDataReader7 = sqlCommand.ExecuteReader();
		if (sqlDataReader7.Read())
		{
			blnPass = false;
			modMessages.ExistError("Philhealth No.");
			txtPhilhealth.Focus();
		}
		sqlDataReader7.Close();
		sqlCommand.CommandText = "SELECT * FROM Employee WHERE code <> " + lblCodeNumber.Text.Trim() + " AND pagibig = '" + txtPagibig.Text.Trim() + "'";
		SqlDataReader sqlDataReader8 = sqlCommand.ExecuteReader();
		if (sqlDataReader8.Read())
		{
			blnPass = false;
			modMessages.ExistError("Pagibig No.");
			txtPagibig.Focus();
		}
		sqlDataReader8.Close();
		if (txtNationalID.Text.Trim().Length > 0)
		{
			sqlCommand.CommandText = "SELECT * FROM Employee WHERE code <> " + lblCodeNumber.Text.Trim() + " AND national_id = '" + txtNationalID.Text.Trim() + "'";
			SqlDataReader sqlDataReader9 = sqlCommand.ExecuteReader();
			if (sqlDataReader9.Read())
			{
				blnPass = false;
				modMessages.ExistError("National ID");
				txtNationalID.Focus();
			}
			sqlDataReader9.Close();
		}
		myConnection.Close();
		if (!blnPass || modMessages.UpdateMessage() != 1)
		{
			return;
		}
		Enabled = false;
		myConnection.Open();
		SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
		sqlCommand.CommandText = "UPDATE Employee SET company_id = @company_id, last_name = @last_name, first_name = @first_name, middle_name = @middle_name, suffix = @suffix, gender = @gender, birthdate = @birthdate, civil_status = @civil_status, alias = @alias, phone = @phone, email = @email, province = @province, city = @city, street = @street, emergency_name = @emergency_name, emergency_relation = @emergency_relation, emergency_phone = @emergency_phone, emergency_address = @emergency_address, atm_no = @atm_no, tin = @tin, sss = @sss, philhealth = @philhealth, pagibig = @pagibig, unifed = @unifed, national_id = @national_id, philhealth_lifetime = @philhealth_lifetime, philhealth_startdate = @philhealth_startdate, sss_manual = @sss_manual, sss_startdate = @sss_startdate, picture_path = @picture_path FROM Employee WHERE code = @code";
		sqlCommand.Parameters.AddWithValue("@code", lblCodeNumber.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@company_id", txtCompanyID.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@last_name", txtLastName.Text);
		sqlCommand.Parameters.AddWithValue("@first_name", txtFirstName.Text);
		sqlCommand.Parameters.AddWithValue("@middle_name", txtMiddleName.Text);
		sqlCommand.Parameters.AddWithValue("@suffix", txtSuffix.Text.Trim());
		if (optMale.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@gender", "M");
		}
		else
		{
			sqlCommand.Parameters.AddWithValue("@gender", "F");
		}
		sqlCommand.Parameters.AddWithValue("@birthdate", Strings.Format(dtpBirthdate.Value, "MM/dd/yyyy"));
		switch (cmbCivilStatus.Text.Trim())
		{
		case "Single":
			sqlCommand.Parameters.AddWithValue("@civil_status", "S");
			break;
		case "Married":
			sqlCommand.Parameters.AddWithValue("@civil_status", "M");
			break;
		case "Widowed":
			sqlCommand.Parameters.AddWithValue("@civil_status", "W");
			break;
		}
		sqlCommand.Parameters.AddWithValue("@alias", txtAlias.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@province", RuntimeHelpers.GetObjectValue(cmbProvince.SelectedValue));
		sqlCommand.Parameters.AddWithValue("@city", RuntimeHelpers.GetObjectValue(cmbCity.SelectedValue));
		sqlCommand.Parameters.AddWithValue("@street", txtStreet.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@emergency_name", txtEmergencyName.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@emergency_relation", txtEmergencyRelation.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@emergency_phone", txtEmergencyPhone.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@emergency_address", txtEmergencyAddress.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@atm_no", txtATMNo.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@tin", txtTIN.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@sss", txtSSS.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@philhealth", txtPhilhealth.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@pagibig", txtPagibig.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@unifed", txtUnifed.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@national_id", txtNationalID.Text.Trim());
		if (optNo.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@philhealth_lifetime", "N");
		}
		else
		{
			sqlCommand.Parameters.AddWithValue("@philhealth_lifetime", "Y");
		}
		sqlCommand.Parameters.AddWithValue("@philhealth_startdate", dtpStartDate.Value);
		if (optSSSNo.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@sss_manual", "N");
		}
		else
		{
			sqlCommand.Parameters.AddWithValue("@sss_manual", "Y");
		}
		sqlCommand.Parameters.AddWithValue("@sss_startdate", dtpSSSStartDate.Value);
		sqlCommand.Parameters.AddWithValue("@picture_path", txtPath.Text.Trim());
		sqlCommand.ExecuteNonQuery();
		sqlCommand.CommandText = "DELETE FROM Employee_Other WHERE employee_code = @code";
		sqlCommand.ExecuteNonQuery();
		sqlCommand.CommandText = "INSERT INTO Employee_Other (employee_code, religion, nationality, height, weight, blood_type, known_illness, allergies, maintenance, spouse_name, spouse_birthdate, spouse_phone, spouse_occupation, spouse_company, spouse_company_address, father_name, father_occupation, father_phone, mother_name, mother_occupation, mother_phone, parent_address) VALUES (@code, @religion, @nationality, @height, @weight, @blood_type, @known_illness, @allergies, @maintenance, @spouse_name, @spouse_birthdate, @spouse_phone, @spouse_occupation, @spouse_company, @spouse_company_address, @father_name, @father_occupation, @father_phone, @mother_name, @mother_occupation, @mother_phone, @parent_address)";
		sqlCommand.Parameters.AddWithValue("@religion", EmployeeOtherForm.txtReligion.Text);
		sqlCommand.Parameters.AddWithValue("@nationality", EmployeeOtherForm.txtNationality.Text);
		sqlCommand.Parameters.AddWithValue("@height", EmployeeOtherForm.txtHeight.Text);
		sqlCommand.Parameters.AddWithValue("@weight", EmployeeOtherForm.txtWeight.Text);
		sqlCommand.Parameters.AddWithValue("@blood_type", EmployeeOtherForm.txtBloodType.Text);
		sqlCommand.Parameters.AddWithValue("@known_illness", EmployeeOtherForm.txtKnownIllness.Text);
		sqlCommand.Parameters.AddWithValue("@allergies", EmployeeOtherForm.txtAllergies.Text);
		sqlCommand.Parameters.AddWithValue("@maintenance", EmployeeOtherForm.txtMaintenance.Text);
		sqlCommand.Parameters.AddWithValue("@spouse_name", EmployeeOtherForm.txtSpouseName.Text);
		sqlCommand.Parameters.AddWithValue("@spouse_birthdate", EmployeeOtherForm.dtpSpouseBirthdate.Value);
		sqlCommand.Parameters.AddWithValue("@spouse_phone", EmployeeOtherForm.txtSpousePhone.Text);
		sqlCommand.Parameters.AddWithValue("@spouse_occupation", EmployeeOtherForm.txtSpouseOccupation.Text);
		sqlCommand.Parameters.AddWithValue("@spouse_company", EmployeeOtherForm.txtSpouseCompany.Text);
		sqlCommand.Parameters.AddWithValue("@spouse_company_address", EmployeeOtherForm.txtSpouseCompanyAddress.Text);
		sqlCommand.Parameters.AddWithValue("@father_name", EmployeeOtherForm.txtFatherName.Text);
		sqlCommand.Parameters.AddWithValue("@father_occupation", EmployeeOtherForm.txtFatherOccupation.Text);
		sqlCommand.Parameters.AddWithValue("@father_phone", EmployeeOtherForm.txtFatherPhone.Text);
		sqlCommand.Parameters.AddWithValue("@mother_name", EmployeeOtherForm.txtMotherName.Text);
		sqlCommand.Parameters.AddWithValue("@mother_occupation", EmployeeOtherForm.txtMotherOccupation.Text);
		sqlCommand.Parameters.AddWithValue("@mother_phone", EmployeeOtherForm.txtMotherPhone.Text);
		sqlCommand.Parameters.AddWithValue("@parent_address", EmployeeOtherForm.txtParentAddress.Text);
		sqlCommand.ExecuteNonQuery();
		ChildrenForm.FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
		BenefitUOForm.FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
		BenefitForm.FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
		DeMinimisBenefitDetailForm.FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
		AdjustmentForm.FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
		EmploymentForm.FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
		SalaryDetailForm.FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
		TaxStatusForm.FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
		LeaveForm.FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
		ManualBaseForm.FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
		InsuranceForm.FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
		EmployeeOtherForm.FillEducationDatabaseRecord(ref myConnection, ref mySQLTransaction);
		EmployeeOtherForm.FillPastDatabaseRecord(ref myConnection, ref mySQLTransaction);
		EmployeeOtherForm.FillChildrenDatabaseRecord(ref myConnection, ref mySQLTransaction);
		EmployeeOtherForm.FillNextDatabaseRecord(ref myConnection, ref mySQLTransaction);
		EmployeeOtherForm.FillIDDatabaseRecord(ref myConnection, ref mySQLTransaction);
		EmployeeOtherForm.FillCharacterDatabaseRecord(ref myConnection, ref mySQLTransaction);
		EmployeeOtherForm.FillMembershipDatabaseRecord(ref myConnection, ref mySQLTransaction);
		EmployeeDocument.FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
		string strMessage = "";
		bool flag2 = false;
		string[] array = new string[8] { "Payroll_Attendance", "Payroll_Adjustment", "Payroll_DeMinimis_Benefit", "Payroll_Other_Benefit", "Payroll_Insurance", "Payroll_Leave", "Payroll_Loan", "Payroll_Other_Form_Compensation" };
		string[] array2 = new string[8] { "Payroll Attendance", "Payroll - Salary Adjustment", "Payroll - De Minimis Benefit", "Payroll - Other Benefit", "Payroll - Health and Hospital Insurance", "Payroll - Leave", "Payroll - Loan", "Payroll - Other Form Compensation" };
		int num = 0;
		do
		{
			if (CheckEmploymentToAttendance(ref myConnection, ref mySQLTransaction, array[num], ref strMessage, array2[num]))
			{
				flag2 = true;
				flag = true;
			}
			num = checked(num + 1);
		}
		while (num <= 7);
		if (Operators.CompareString(strMessage, "", TextCompare: false) != 0)
		{
			strMessage = "This date/s in outside the range of Employment Detail.\nPlease recheck Employment Detail.\n" + strMessage;
			modMessagesReturn.CallMessageLongOK(strMessage);
		}
		if (CheckSalaryLoanEmployment(ref myConnection, ref mySQLTransaction))
		{
			flag2 = true;
			modMessages.LoanMissingError();
		}
		if (Operators.CompareString(modCipher.FindAccess(modVariable.strShareCurrentPosition, "Reference - Employee Salary Rate", "ADD"), "Y", TextCompare: false) == 0 && CheckSalaryToEmployment(ref myConnection, ref mySQLTransaction))
		{
			flag2 = true;
			modMessages.SalaryRateMissingError();
		}
		if (CheckTaxStatusToEmployment(ref myConnection, ref mySQLTransaction))
		{
			flag2 = true;
			modMessages.TaxStatusMissingError();
		}
		if (CheckTaxStatusToEmploymentFrom(ref myConnection, ref mySQLTransaction))
		{
			flag2 = true;
			modMessages.TaxStatusOutofRangeError();
		}
		if (!flag)
		{
			if (CheckPayrollEmployment(ref myConnection, ref mySQLTransaction))
			{
				flag2 = true;
				modMessages.PayrollOutofRangeError("Official");
			}
			if (CheckOffPayrollEmployment(ref myConnection, ref mySQLTransaction))
			{
				flag2 = true;
				modMessages.PayrollOutofRangeError("Unofficial");
			}
		}
		if (flag2)
		{
			mySQLTransaction.Rollback();
			myConnection.Close();
			Enabled = true;
			modMessages.CancelUpdateError("updated");
			return;
		}
		modFunctions.AddProcess(strAccessForm, 3, Conversions.ToDecimal(lblCodeNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
		mySQLTransaction.Commit();
		BenefitUOForm.myDSGrid.AcceptChanges();
		BenefitForm.myDSGrid.AcceptChanges();
		DeMinimisBenefitDetailForm.myDSGrid.AcceptChanges();
		AdjustmentForm.myDSGrid.AcceptChanges();
		EmploymentForm.myDSGrid.AcceptChanges();
		SalaryDetailForm.myDSGrid.AcceptChanges();
		TaxStatusForm.myDSGrid.AcceptChanges();
		LeaveForm.myDSGrid.AcceptChanges();
		ManualBaseForm.myDSGrid.AcceptChanges();
		InsuranceForm.myDSGrid.AcceptChanges();
		ChildrenForm.myDSGrid.AcceptChanges();
		EmployeeOtherForm.myDSEducationGrid.AcceptChanges();
		EmployeeOtherForm.myDSPastGrid.AcceptChanges();
		EmployeeOtherForm.myDSChildGrid.AcceptChanges();
		EmployeeOtherForm.myDSNextGrid.AcceptChanges();
		EmployeeOtherForm.myDSIDGrid.AcceptChanges();
		EmployeeOtherForm.myDSCharacterGrid.AcceptChanges();
		EmployeeOtherForm.myDSMembershipGrid.AcceptChanges();
		EmployeeDocument.myDSGrid.AcceptChanges();
		myConnection.Close();
		Enabled = true;
		modMessages.DoneUpdateInfo();
		GetCurrentSalaryRate();
		txtLastName.Focus();
	}

	private void ValidateData()
	{
		txtCompanyID.Text = Strings.Replace(txtCompanyID.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtLastName.Text = Strings.Replace(txtLastName.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtFirstName.Text = Strings.Replace(txtFirstName.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtMiddleName.Text = Strings.Replace(txtMiddleName.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtSuffix.Text = Strings.Replace(txtSuffix.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtPhone.Text = Strings.Replace(txtPhone.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtEmail.Text = Strings.Replace(txtEmail.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtStreet.Text = Strings.Replace(txtStreet.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtAlias.Text = Strings.Replace(txtAlias.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtTIN.Text = Strings.Replace(txtTIN.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtSSS.Text = Strings.Replace(txtSSS.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtPhilhealth.Text = Strings.Replace(txtPhilhealth.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtPagibig.Text = Strings.Replace(txtPagibig.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtEmergencyName.Text = Strings.Replace(txtEmergencyName.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtEmergencyRelation.Text = Strings.Replace(txtEmergencyRelation.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtEmergencyPhone.Text = Strings.Replace(txtEmergencyPhone.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtEmergencyAddress.Text = Strings.Replace(txtEmergencyAddress.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtUnifed.Text = Strings.Replace(txtUnifed.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtNationalID.Text = Strings.Replace(txtNationalID.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtPath.Text = Strings.Replace(txtPath.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		string strFieldName = lblFirstName.Text;
		ref bool reference = ref blnPass;
		TextBox o = txtFirstName;
		modValidation.NotBlank(strFieldName, ref reference, ref o);
		txtFirstName = (ccTextBox)o;
		string strFieldName2 = lblLastName.Text;
		ref bool reference2 = ref blnPass;
		o = txtLastName;
		modValidation.NotBlank(strFieldName2, ref reference2, ref o);
		txtLastName = (ccTextBox)o;
		string strFieldName3 = lblTIN.Text;
		ref bool reference3 = ref blnPass;
		o = txtTIN;
		modValidation.NotBlank(strFieldName3, ref reference3, ref o);
		txtTIN = (ccTextBox)o;
		string strFieldName4 = lblSSS.Text;
		ref bool reference4 = ref blnPass;
		o = txtSSS;
		modValidation.NotBlank(strFieldName4, ref reference4, ref o);
		txtSSS = (ccTextBox)o;
		string strFieldName5 = lblPhilhealth.Text;
		ref bool reference5 = ref blnPass;
		o = txtPhilhealth;
		modValidation.NotBlank(strFieldName5, ref reference5, ref o);
		txtPhilhealth = (ccTextBox)o;
		string strFieldName6 = lblPagibig.Text;
		ref bool reference6 = ref blnPass;
		o = txtPagibig;
		modValidation.NotBlank(strFieldName6, ref reference6, ref o);
		txtPagibig = (ccTextBox)o;
		string strFieldName7 = lblBirthdate.Text;
		ref bool reference7 = ref blnPass;
		DateTimePicker o2 = dtpBirthdate;
		modValidation.NotDateLater(strFieldName7, ref reference7, ref o2);
		dtpBirthdate = o2;
		ChildrenForm.ValidateData(ref blnPass);
		BenefitUOForm.ValidateData(ref blnPass);
		BenefitForm.ValidateData(ref blnPass);
		DeMinimisBenefitDetailForm.ValidateData(ref blnPass);
		AdjustmentForm.ValidateData(ref blnPass);
		EmploymentForm.ValidateData(ref blnPass);
		SalaryDetailForm.ValidateData(ref blnPass);
		TaxStatusForm.ValidateData(ref blnPass);
		LeaveForm.ValidateData(ref blnPass);
		ManualBaseForm.ValidateData(ref blnPass);
		EmployeeOtherForm.ValidateData(ref blnPass);
		EmployeeDocument.ValidateData(ref blnPass);
	}

	private void btnBenefit_Click(object sender, EventArgs e)
	{
		BenefitForm.ShowDialog();
	}

	private void btnBenefitUO_Click(object sender, EventArgs e)
	{
		BenefitUOForm.ShowDialog();
	}

	private void btnChildren_Click(object sender, EventArgs e)
	{
		ChildrenForm.ShowDialog();
	}

	private void btnIssuedItemInfo_Click(object sender, EventArgs e)
	{
		frmRFEmployeeIssuedItemInfo frmRFEmployeeIssuedItemInfo2 = new frmRFEmployeeIssuedItemInfo();
		AddOwnedForm(frmRFEmployeeIssuedItemInfo2);
		if (btnAdd.Visible)
		{
			frmRFEmployeeIssuedItemInfo2.intPublicEmployeeCode = 0;
		}
		else
		{
			frmRFEmployeeIssuedItemInfo2.intPublicEmployeeCode = Conversions.ToInteger(lblCodeNumber.Text.Trim());
		}
		frmRFEmployeeIssuedItemInfo2.ShowDialog();
	}

	private void btnLoanInfo_Click(object sender, EventArgs e)
	{
		frmRFEmployeeLoanInfo frmRFEmployeeLoanInfo2 = new frmRFEmployeeLoanInfo();
		AddOwnedForm(frmRFEmployeeLoanInfo2);
		if (btnAdd.Visible)
		{
			frmRFEmployeeLoanInfo2.intPublicEmployeeCode = 0;
		}
		else
		{
			frmRFEmployeeLoanInfo2.intPublicEmployeeCode = Conversions.ToInteger(lblCodeNumber.Text.Trim());
		}
		frmRFEmployeeLoanInfo2.ShowDialog();
	}

	private void btnDocument_Click(object sender, EventArgs e)
	{
		EmployeeDocument.ShowDialog();
	}

	private void btnOtherInfo_Click(object sender, EventArgs e)
	{
		if (btnAdd.Visible)
		{
			EmployeeOtherForm.intPublicEmployeeCode = 0;
		}
		else
		{
			EmployeeOtherForm.intPublicEmployeeCode = Conversions.ToInteger(lblCodeNumber.Text.Trim());
		}
		EmployeeOtherForm.ShowDialog();
	}

	private void btnDeMinimisBenefit_Click(object sender, EventArgs e)
	{
		DeMinimisBenefitDetailForm.ShowDialog();
	}

	private void btnAdjustment_Click_1(object sender, EventArgs e)
	{
		AdjustmentForm.ShowDialog();
	}

	private void btnEmployment_Click(object sender, EventArgs e)
	{
		EmploymentForm.ShowDialog();
	}

	private void btnLeave_Click(object sender, EventArgs e)
	{
		LeaveForm.ShowDialog();
	}

	private void btnInsurance_Click(object sender, EventArgs e)
	{
		InsuranceForm.ShowDialog();
	}

	private void btnManualBase_Click(object sender, EventArgs e)
	{
		ManualBaseForm.ShowDialog();
	}

	private void btnSalaryDetail_Click(object sender, EventArgs e)
	{
		SalaryDetailForm.grdEmployment.DataSource = EmploymentForm.myDSGrid;
		SalaryDetailForm.ShowDialog();
	}

	private void btnTaxStatus_Click(object sender, EventArgs e)
	{
		TaxStatusForm.ShowDialog();
	}

	private void cmbProvince_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (cmbProvince.Items.Count > 0)
		{
			ComboBox o = cmbCity;
			modFunctions.FillGlobalCombo("City", ref o, Conversions.ToString(cmbProvince.SelectedValue), "", "");
			cmbCity = o;
			cmbCity.SelectedIndex = 0;
		}
	}

	private void frmRFEmployee_Activated(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		if (Operators.CompareString(modVariable.strShareSearchCodeNumber, "", TextCompare: false) != 0)
		{
			ModeEdit();
			ModeEnable();
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandText = "SELECT * FROM Employee WHERE code=" + modVariable.strShareSearchCodeNumber;
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				lblCodeNumber.Text = Conversions.ToString(sqlDataReader.GetValue(0));
				txtCompanyID.Text = sqlDataReader.GetString(1).Trim();
				txtLastName.Text = sqlDataReader.GetString(2).Trim();
				txtFirstName.Text = sqlDataReader.GetString(3).Trim();
				txtMiddleName.Text = sqlDataReader.GetString(4).Trim();
				txtSuffix.Text = sqlDataReader.GetString(5).Trim();
				if (Operators.CompareString(sqlDataReader.GetString(6).Trim(), "M", TextCompare: false) == 0)
				{
					optMale.Checked = true;
				}
				else
				{
					optFemale.Checked = true;
				}
				dtpBirthdate.Value = Conversions.ToDate(Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(7)), "MM/dd/yyyy"));
				object value = sqlDataReader.GetValue(8);
				if (Operators.ConditionalCompareObjectEqual(value, "S", TextCompare: false))
				{
					cmbCivilStatus.Text = "Single";
				}
				else if (Operators.ConditionalCompareObjectEqual(value, "M", TextCompare: false))
				{
					cmbCivilStatus.Text = "Married";
				}
				else if (Operators.ConditionalCompareObjectEqual(value, "W", TextCompare: false))
				{
					cmbCivilStatus.Text = "Widowed";
				}
				txtAlias.Text = sqlDataReader.GetString(9).Trim();
				txtPhone.Text = sqlDataReader.GetString(10).Trim();
				txtEmail.Text = sqlDataReader.GetString(11).Trim();
				cmbProvince.SelectedValue = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(12));
				cmbCity.SelectedValue = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(13));
				txtStreet.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(14)));
				txtEmergencyName.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(15)));
				txtEmergencyRelation.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(16)));
				txtEmergencyPhone.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(17)));
				txtEmergencyAddress.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(18)));
				txtATMNo.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(19)));
				txtTIN.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(20)));
				txtSSS.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(21)));
				txtPhilhealth.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(22)));
				txtPagibig.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(23)));
				txtUnifed.Text = Conversions.ToString(sqlDataReader.GetValue(24));
				txtNationalID.Text = sqlDataReader.GetString(25).Trim();
				object value2 = sqlDataReader.GetValue(26);
				if (Operators.ConditionalCompareObjectEqual(value2, "N", TextCompare: false))
				{
					optNo.Checked = true;
				}
				else if (Operators.ConditionalCompareObjectEqual(value2, "Y", TextCompare: false))
				{
					optYes.Checked = true;
				}
				dtpStartDate.Value = Conversions.ToDate(sqlDataReader.GetValue(27));
				object value3 = sqlDataReader.GetValue(28);
				if (Operators.ConditionalCompareObjectEqual(value3, "N", TextCompare: false))
				{
					optSSSNo.Checked = true;
				}
				else if (Operators.ConditionalCompareObjectEqual(value3, "Y", TextCompare: false))
				{
					optSSSYes.Checked = true;
				}
				dtpSSSStartDate.Value = Conversions.ToDate(sqlDataReader.GetValue(29));
				txtPath.Text = sqlDataReader.GetString(30).Trim();
				if (modFileProperty.IsExistFilename(txtPath.Text))
				{
					FileStream fileStream = new FileStream(txtPath.Text, FileMode.Open, FileAccess.Read);
					picProfile.Image = Image.FromStream(fileStream);
					fileStream.Close();
					picProfile.Visible = true;
					picDefault.Visible = false;
				}
				else
				{
					picDefault.Visible = true;
					picProfile.Visible = false;
				}
			}
			sqlDataReader.Close();
			sqlCommand.CommandText = "SELECT * FROM Employee_Status WHERE employee_code =" + modVariable.strShareSearchCodeNumber;
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				lblFreezeStatus.Visible = true;
				lblFreezeStatus.Text = "FREEZE " + Strings.RTrim(Conversions.ToString(sqlDataReader.GetValue(2)));
			}
			else
			{
				lblFreezeStatus.Visible = false;
				lblFreezeStatus.Text = "";
			}
			sqlDataReader.Close();
			GetCurrentSalaryRate();
			string[] array = new string[8] { "Company_Loan", "Pagibig_Loan", "SSS_Loan", "Payroll", "Payslip_Detail", "Previous_Employment", "Off_Payroll", "Off_Payslip_Detail" };
			string[] array2 = new string[1] { " WHERE employee_code = " + modVariable.strShareSearchCodeNumber };
			int num = 0;
			do
			{
				if (btnDelete.Enabled)
				{
					sqlCommand.CommandText = "SELECT * FROM " + array[num] + array2[0];
					sqlDataReader = sqlCommand.ExecuteReader();
					if (sqlDataReader.Read())
					{
						btnDelete.Enabled = false;
						sqlDataReader.Close();
						break;
					}
					sqlDataReader.Close();
				}
				num = checked(num + 1);
			}
			while (num <= 7);
			if (Operators.CompareString(modVariable.strShareUserAccessAllDepartment, "N", TextCompare: false) == 0)
			{
				sqlCommand.CommandText = "SELECT TOP 1 * FROM Employee_Salary_Rate WHERE employee_code = " + modVariable.strShareSearchCodeNumber + " ORDER BY [date] DESC";
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					if (modFunctions.CheckAccessDepartment(Conversions.ToInteger(sqlDataReader.GetValue(8))))
					{
						btnDeMinimisBenefit.Enabled = true;
						btnSalaryRate.Enabled = true;
					}
					else
					{
						btnDeMinimisBenefit.Enabled = false;
						btnSalaryRate.Enabled = false;
					}
				}
				sqlDataReader.Close();
			}
			sqlConnection.Close();
			ChildrenForm.ClearInfo();
			ChildrenForm.intPublicEmployeeCode = Conversions.ToInteger(lblCodeNumber.Text.Trim());
			ChildrenForm.GridDelete();
			ChildrenForm.GridFill(Conversions.ToDecimal(lblCodeNumber.Text.Trim()));
			BenefitUOForm.ClearInfo();
			BenefitUOForm.intPublicEmployeeCode = Conversions.ToInteger(lblCodeNumber.Text.Trim());
			BenefitUOForm.GridDelete();
			BenefitUOForm.GridFill(Conversions.ToDecimal(lblCodeNumber.Text.Trim()));
			BenefitForm.ClearInfo();
			BenefitForm.intPublicEmployeeCode = Conversions.ToInteger(lblCodeNumber.Text.Trim());
			BenefitForm.GridDelete();
			BenefitForm.GridFill(Conversions.ToDecimal(lblCodeNumber.Text.Trim()));
			DeMinimisBenefitDetailForm.ClearInfo();
			DeMinimisBenefitDetailForm.intPublicEmployeeCode = Conversions.ToInteger(lblCodeNumber.Text.Trim());
			DeMinimisBenefitDetailForm.GridDelete();
			DeMinimisBenefitDetailForm.GridFill(Conversions.ToDecimal(lblCodeNumber.Text.Trim()));
			AdjustmentForm.ClearInfo();
			AdjustmentForm.intPublicEmployeeCode = Conversions.ToInteger(lblCodeNumber.Text.Trim());
			AdjustmentForm.GridDelete();
			AdjustmentForm.GridFill(Conversions.ToDecimal(lblCodeNumber.Text.Trim()));
			EmploymentForm.ClearInfo();
			EmploymentForm.intPublicEmployeeCode = Conversions.ToInteger(lblCodeNumber.Text.Trim());
			EmploymentForm.GridDelete();
			EmploymentForm.GridFill(Conversions.ToDecimal(lblCodeNumber.Text.Trim()));
			SalaryDetailForm.ClearInfo();
			SalaryDetailForm.intPublicEmployeeCode = Conversions.ToInteger(lblCodeNumber.Text.Trim());
			SalaryDetailForm.GridDelete();
			SalaryDetailForm.GridFill(Conversions.ToDecimal(lblCodeNumber.Text.Trim()));
			TaxStatusForm.ClearInfo();
			TaxStatusForm.intPublicEmployeeCode = Conversions.ToInteger(lblCodeNumber.Text.Trim());
			TaxStatusForm.GridDelete();
			TaxStatusForm.GridFill(Conversions.ToDecimal(lblCodeNumber.Text.Trim()));
			LeaveForm.ClearInfo();
			LeaveForm.intPublicEmployeeCode = Conversions.ToInteger(lblCodeNumber.Text.Trim());
			LeaveForm.GridDelete();
			LeaveForm.GridFill(Conversions.ToDecimal(lblCodeNumber.Text.Trim()));
			ManualBaseForm.ClearInfo();
			ManualBaseForm.intPublicEmployeeCode = Conversions.ToInteger(lblCodeNumber.Text.Trim());
			ManualBaseForm.GridDelete();
			ManualBaseForm.GridFill(Conversions.ToDecimal(lblCodeNumber.Text.Trim()));
			InsuranceForm.ClearInfo();
			InsuranceForm.intPublicEmployeeCode = Conversions.ToInteger(lblCodeNumber.Text.Trim());
			InsuranceForm.GridDelete();
			InsuranceForm.GridFill(Conversions.ToDecimal(lblCodeNumber.Text.Trim()));
			EmployeeOtherForm.ClearInfo();
			EmployeeOtherForm.intPublicEmployeeCode = Conversions.ToInteger(lblCodeNumber.Text.Trim());
			EmployeeOtherForm.FindEmployeeOther();
			EmployeeOtherForm.GridEducationDelete();
			EmployeeOtherForm.GridEducationFill(Conversions.ToDecimal(lblCodeNumber.Text.Trim()));
			EmployeeOtherForm.GridPastDelete();
			EmployeeOtherForm.GridPastFill(Conversions.ToDecimal(lblCodeNumber.Text.Trim()));
			EmployeeOtherForm.GridChildrenDelete();
			EmployeeOtherForm.GridChildrenFill(Conversions.ToDecimal(lblCodeNumber.Text.Trim()));
			EmployeeOtherForm.GridNextDelete();
			EmployeeOtherForm.GridNextFill(Conversions.ToDecimal(lblCodeNumber.Text.Trim()));
			EmployeeOtherForm.GridIDDelete();
			EmployeeOtherForm.GridIDFill(Conversions.ToDecimal(lblCodeNumber.Text.Trim()));
			EmployeeOtherForm.GridCharacterDelete();
			EmployeeOtherForm.GridCharacterFill(Conversions.ToDecimal(lblCodeNumber.Text.Trim()));
			EmployeeOtherForm.GridMembershipDelete();
			EmployeeOtherForm.GridMembershipFill(Conversions.ToDecimal(lblCodeNumber.Text.Trim()));
			EmployeeDocument.intPublicEmployeeCode = Conversions.ToInteger(lblCodeNumber.Text.Trim());
			EmployeeDocument.LoadDetail();
			EmployeeDocument.ClearInfo();
			EmployeeDocument.GridDelete();
			EmployeeDocument.GridFill(Conversions.ToDecimal(lblCodeNumber.Text.Trim()));
			modVariable.strShareSearchCodeNumber = "";
			txtFirstName.Focus();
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
				ProcessDelete();
			}
			modVariable.strShareFormAccess = "";
		}
	}

	private void frmRFEmployee_Load(object sender, EventArgs e)
	{
		txtCompanyID.lblAssign = lblCompanyID;
		txtFirstName.lblAssign = lblFirstName;
		txtMiddleName.lblAssign = lblMiddleName;
		txtLastName.lblAssign = lblLastName;
		txtSuffix.lblAssign = lblSuffix;
		txtAlias.lblAssign = lblAlias;
		txtPhone.lblAssign = lblPhone;
		txtEmail.lblAssign = lblEmail;
		txtATMNo.lblAssign = lblATMNo;
		txtTIN.lblAssign = lblTIN;
		txtSSS.lblAssign = lblSSS;
		txtPhilhealth.lblAssign = lblPhilhealth;
		txtPagibig.lblAssign = lblPagibig;
		txtEmergencyName.lblAssign = lblEmergencyName;
		txtEmergencyRelation.lblAssign = lblEmergencyRelation;
		txtEmergencyPhone.lblAssign = lblEmergencyPhone;
		txtEmergencyAddress.lblAssign = lblEmergencyAddress;
		txtUnifed.lblAssign = lblUnifed;
		txtNationalID.lblAssign = lblNationalID;
		ComboBox o = cmbProvince;
		modFunctions.FillGlobalCombo("Province", ref o, "", "", "");
		cmbProvince = o;
		cmbProvince.SelectedValue = 83;
		cmbCivilStatus.SelectedIndex = 0;
		ChildrenForm.intPublicEmployeeCode = 0;
		ChildrenForm.GridDelete();
		ChildrenForm.GridFill(0m);
		ChildrenForm.dtpBirthdate.Value = DateAndTime.Now;
		BenefitUOForm.intPublicEmployeeCode = 0;
		BenefitUOForm.GridDelete();
		BenefitUOForm.GridFill(0m);
		BenefitUOForm.dtpFrom.Value = DateAndTime.Now;
		BenefitUOForm.LoadCombo();
		if (BenefitUOForm.cmbBenefitUO.Items.Count > 0)
		{
			BenefitUOForm.cmbBenefitUO.SelectedIndex = 0;
		}
		BenefitForm.intPublicEmployeeCode = 0;
		BenefitForm.GridDelete();
		BenefitForm.GridFill(0m);
		BenefitForm.dtpFrom.Value = DateAndTime.Now;
		BenefitForm.LoadCombo();
		if (BenefitForm.cmbBenefit.Items.Count > 0)
		{
			BenefitForm.cmbBenefit.SelectedIndex = 0;
		}
		DeMinimisBenefitDetailForm.intPublicEmployeeCode = 0;
		DeMinimisBenefitDetailForm.GridDelete();
		DeMinimisBenefitDetailForm.GridFill(0m);
		DeMinimisBenefitDetailForm.dtpFrom.Value = DateAndTime.Now;
		DeMinimisBenefitDetailForm.LoadCombo();
		if (DeMinimisBenefitDetailForm.cmbDeMinimisBenefit.Items.Count > 0)
		{
			DeMinimisBenefitDetailForm.cmbDeMinimisBenefit.SelectedIndex = 0;
		}
		AdjustmentForm.intPublicEmployeeCode = 0;
		AdjustmentForm.GridDelete();
		AdjustmentForm.GridFill(0m);
		AdjustmentForm.dtpFrom.Value = DateAndTime.Now;
		AdjustmentForm.LoadCombo();
		if (AdjustmentForm.cmbAdjustment.Items.Count > 0)
		{
			AdjustmentForm.cmbAdjustment.SelectedIndex = 0;
		}
		EmploymentForm.intPublicEmployeeCode = 0;
		EmploymentForm.GridDelete();
		EmploymentForm.GridFill(0m);
		EmploymentForm.dtpStart.Value = DateAndTime.Now;
		EmploymentForm.dtpEnd.Value = DateAndTime.Now;
		EmploymentForm.cmbStatus.SelectedIndex = 0;
		EmploymentForm.cmbType.SelectedIndex = 0;
		SalaryDetailForm.intPublicEmployeeCode = 0;
		SalaryDetailForm.GridDelete();
		SalaryDetailForm.GridFill(0m);
		SalaryDetailForm.dtpDate.Value = DateAndTime.Now;
		SalaryDetailForm.cmbType.SelectedIndex = 0;
		SalaryDetailForm.optYes.Checked = true;
		if (SalaryDetailForm.cmbDepartment.Items.Count > 0)
		{
			SalaryDetailForm.cmbDepartment.SelectedIndex = 0;
		}
		SalaryDetailForm.txtCompanyPosition.Clear();
		if (SalaryDetailForm.cmbGrouping.Items.Count > 0)
		{
			SalaryDetailForm.cmbGrouping.SelectedIndex = 0;
		}
		SalaryDetailForm.cmbSalarySource.SelectedIndex = 0;
		TaxStatusForm.intPublicEmployeeCode = 0;
		TaxStatusForm.GridDelete();
		TaxStatusForm.GridFill(0m);
		TaxStatusForm.dtpDate.Value = DateAndTime.Now;
		LeaveForm.intPublicEmployeeCode = 0;
		LeaveForm.GridDelete();
		LeaveForm.GridFill(0m);
		LeaveForm.dtpDate.Value = DateAndTime.Now;
		ManualBaseForm.intPublicEmployeeCode = 0;
		ManualBaseForm.GridDelete();
		ManualBaseForm.GridFill(0m);
		ManualBaseForm.dtpDate.Value = DateAndTime.Now;
		InsuranceForm.intPublicEmployeeCode = 0;
		InsuranceForm.GridDelete();
		InsuranceForm.GridFill(0m);
		InsuranceForm.LoadCombo();
		if (InsuranceForm.cmbBenefit.Items.Count > 0)
		{
			InsuranceForm.cmbBenefit.SelectedIndex = 0;
		}
		EmployeeOtherForm.intPublicEmployeeCode = 0;
		EmployeeOtherForm.GridEducationDelete();
		EmployeeOtherForm.GridEducationFill(0m);
		EmployeeOtherForm.GridPastDelete();
		EmployeeOtherForm.GridPastFill(0m);
		EmployeeOtherForm.GridChildrenDelete();
		EmployeeOtherForm.GridChildrenFill(0m);
		EmployeeOtherForm.GridNextDelete();
		EmployeeOtherForm.GridNextFill(0m);
		EmployeeOtherForm.GridIDDelete();
		EmployeeOtherForm.GridIDFill(0m);
		EmployeeOtherForm.GridCharacterDelete();
		EmployeeOtherForm.GridCharacterFill(0m);
		EmployeeOtherForm.GridMembershipDelete();
		EmployeeOtherForm.GridMembershipFill(0m);
		EmployeeDocument.intPublicEmployeeCode = 0;
		EmployeeDocument.LoadDetail();
		EmployeeDocument.GridDelete();
		EmployeeDocument.GridFill(0m);
		if (Operators.CompareString(modCipher.FindAccess(modVariable.strShareCurrentPosition, "Reference - Employee Salary Rate", "ADD"), "N", TextCompare: false) == 0)
		{
			btnDeMinimisBenefit.Enabled = false;
			btnSalaryRate.Enabled = false;
			btnBenefit.Enabled = false;
			btnBenefitUO.Enabled = false;
		}
	}

	private void pic_MouseEnter(object sender, EventArgs e)
	{
		Cursor = Cursors.Hand;
	}

	private void pic_MouseLeave(object sender, EventArgs e)
	{
		Cursor = Cursors.Default;
	}

	private void picDefault_DoubleClick(object sender, EventArgs e)
	{
		OpenPictureDialog();
	}

	private void picProfile_DoubleClick(object sender, EventArgs e)
	{
		OpenPictureDialog();
	}

	private void optNo_CheckedChanged(object sender, EventArgs e)
	{
		if (optNo.Checked)
		{
			lblStartDate.ForeColor = Color.Gray;
			dtpStartDate.Enabled = false;
			dtpStartDate.Value = Conversions.ToDate("01/01/1900");
		}
	}

	private void optYes_CheckedChanged(object sender, EventArgs e)
	{
		if (optYes.Checked)
		{
			lblStartDate.ForeColor = Color.Black;
			dtpStartDate.Enabled = true;
			dtpStartDate.Value = DateAndTime.Now;
		}
	}

	private void optSSSNo_CheckedChanged(object sender, EventArgs e)
	{
		if (optSSSNo.Checked)
		{
			lblSSSStartDate.ForeColor = Color.Gray;
			dtpSSSStartDate.Enabled = false;
			dtpSSSStartDate.Value = Conversions.ToDate("01/01/1900");
		}
	}

	private void optSSSYes_CheckedChanged(object sender, EventArgs e)
	{
		if (optSSSYes.Checked)
		{
			lblSSSStartDate.ForeColor = Color.Black;
			dtpSSSStartDate.Enabled = true;
			dtpSSSStartDate.Value = DateAndTime.Now;
		}
	}
}
