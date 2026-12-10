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
using Payroll_App.My.Resources;

namespace Payroll_App;

[DesignerGenerated]
public class frmRFEmployeeOther : frmDetail
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("grdOtherPersonal")]
	private GroupBox _grdOtherPersonal;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNationaltiy")]
	private Label _lblNationaltiy;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNationality")]
	private ccTextBox _txtNationality;

	[CompilerGenerated]
	[AccessedThroughProperty("lblWeight")]
	private Label _lblWeight;

	[CompilerGenerated]
	[AccessedThroughProperty("txtWeight")]
	private ccTextBox _txtWeight;

	[CompilerGenerated]
	[AccessedThroughProperty("lblHeight")]
	private Label _lblHeight;

	[CompilerGenerated]
	[AccessedThroughProperty("txtHeight")]
	private ccTextBox _txtHeight;

	[CompilerGenerated]
	[AccessedThroughProperty("lblReligion")]
	private Label _lblReligion;

	[CompilerGenerated]
	[AccessedThroughProperty("txtReligion")]
	private ccTextBox _txtReligion;

	[CompilerGenerated]
	[AccessedThroughProperty("grpSpouse")]
	private GroupBox _grpSpouse;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSpouseBirthdate")]
	private Label _lblSpouseBirthdate;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSpouseName")]
	private Label _lblSpouseName;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSpousePhone")]
	private Label _lblSpousePhone;

	[CompilerGenerated]
	[AccessedThroughProperty("txtSpousePhone")]
	private ccTextBox _txtSpousePhone;

	[CompilerGenerated]
	[AccessedThroughProperty("txtSpouseName")]
	private ccTextBox _txtSpouseName;

	[CompilerGenerated]
	[AccessedThroughProperty("grpParent")]
	private GroupBox _grpParent;

	[CompilerGenerated]
	[AccessedThroughProperty("lblParentAddress")]
	private Label _lblParentAddress;

	[CompilerGenerated]
	[AccessedThroughProperty("txtParentAddress")]
	private TextBox _txtParentAddress;

	[CompilerGenerated]
	[AccessedThroughProperty("txtMotherPhone")]
	private ccTextBox _txtMotherPhone;

	[CompilerGenerated]
	[AccessedThroughProperty("txtMotherOccupation")]
	private ccTextBox _txtMotherOccupation;

	[CompilerGenerated]
	[AccessedThroughProperty("txtMotherName")]
	private ccTextBox _txtMotherName;

	[CompilerGenerated]
	[AccessedThroughProperty("lblMother")]
	private Label _lblMother;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFather")]
	private Label _lblFather;

	[CompilerGenerated]
	[AccessedThroughProperty("txtFatherPhone")]
	private ccTextBox _txtFatherPhone;

	[CompilerGenerated]
	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[CompilerGenerated]
	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[CompilerGenerated]
	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[CompilerGenerated]
	[AccessedThroughProperty("txtFatherOccupation")]
	private ccTextBox _txtFatherOccupation;

	[CompilerGenerated]
	[AccessedThroughProperty("txtFatherName")]
	private ccTextBox _txtFatherName;

	[CompilerGenerated]
	[AccessedThroughProperty("txtSpouseCompanyAddress")]
	private ccTextBox _txtSpouseCompanyAddress;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSpouseAddress")]
	private Label _lblSpouseAddress;

	[CompilerGenerated]
	[AccessedThroughProperty("txtSpouseCompany")]
	private ccTextBox _txtSpouseCompany;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSpouseCompany")]
	private Label _lblSpouseCompany;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSpouseOccupation")]
	private Label _lblSpouseOccupation;

	[CompilerGenerated]
	[AccessedThroughProperty("txtSpouseOccupation")]
	private ccTextBox _txtSpouseOccupation;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpSpouseBirthdate")]
	private DateTimePicker _dtpSpouseBirthdate;

	[CompilerGenerated]
	[AccessedThroughProperty("grdPastEmployment")]
	private DataGridView _grdPastEmployment;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlEmployment")]
	private Panel _pnlEmployment;

	[CompilerGenerated]
	[AccessedThroughProperty("lblInclusiveDate")]
	private Label _lblInclusiveDate;

	[CompilerGenerated]
	[AccessedThroughProperty("txtInclusiveDate")]
	private ccTextBox _txtInclusiveDate;

	[CompilerGenerated]
	[AccessedThroughProperty("txtReasonLeaving")]
	private ccTextBox _txtReasonLeaving;

	[CompilerGenerated]
	[AccessedThroughProperty("lblReasonLeaving")]
	private Label _lblReasonLeaving;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPosition")]
	private Label _lblPosition;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCompany")]
	private Label _lblCompany;

	[CompilerGenerated]
	[AccessedThroughProperty("txtPosition")]
	private ccTextBox _txtPosition;

	[CompilerGenerated]
	[AccessedThroughProperty("txtCompany")]
	private ccTextBox _txtCompany;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlEducation")]
	private Panel _pnlEducation;

	[CompilerGenerated]
	[AccessedThroughProperty("txtSchool")]
	private ccTextBox _txtSchool;

	[CompilerGenerated]
	[AccessedThroughProperty("grdEducation")]
	private DataGridView _grdEducation;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFrom")]
	private Label _lblFrom;

	[CompilerGenerated]
	[AccessedThroughProperty("txtFrom")]
	private ccTextBox _txtFrom;

	[CompilerGenerated]
	[AccessedThroughProperty("txtCourse")]
	private ccTextBox _txtCourse;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCourse")]
	private Label _lblCourse;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSchool")]
	private Label _lblSchool;

	[CompilerGenerated]
	[AccessedThroughProperty("lblLevel")]
	private Label _lblLevel;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbLevel")]
	private ComboBox _cmbLevel;

	[CompilerGenerated]
	[AccessedThroughProperty("tabInfo")]
	private TabControl _tabInfo;

	[CompilerGenerated]
	[AccessedThroughProperty("tabEducation")]
	private TabPage _tabEducation;

	[CompilerGenerated]
	[AccessedThroughProperty("tabEmployment")]
	private TabPage _tabEmployment;

	[CompilerGenerated]
	[AccessedThroughProperty("tabCharacterReference")]
	private TabPage _tabCharacterReference;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlCharacterReference")]
	private Panel _pnlCharacterReference;

	[CompilerGenerated]
	[AccessedThroughProperty("txtCharacterCompany")]
	private ccTextBox _txtCharacterCompany;

	[CompilerGenerated]
	[AccessedThroughProperty("txtCharacterName")]
	private ccTextBox _txtCharacterName;

	[CompilerGenerated]
	[AccessedThroughProperty("grdCharacter")]
	private DataGridView _grdCharacter;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCharacterPosition")]
	private Label _lblCharacterPosition;

	[CompilerGenerated]
	[AccessedThroughProperty("txtCharacterPosition")]
	private ccTextBox _txtCharacterPosition;

	[CompilerGenerated]
	[AccessedThroughProperty("txtCharacterRelation")]
	private ccTextBox _txtCharacterRelation;

	[CompilerGenerated]
	[AccessedThroughProperty("lblChracterRelation")]
	private Label _lblChracterRelation;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCharacterCompany")]
	private Label _lblCharacterCompany;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCharacterName")]
	private Label _lblCharacterName;

	[CompilerGenerated]
	[AccessedThroughProperty("lblContacted")]
	private Label _lblContacted;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbContacted")]
	private ComboBox _cmbContacted;

	[CompilerGenerated]
	[AccessedThroughProperty("tabChildren")]
	private TabPage _tabChildren;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlChildren")]
	private Panel _pnlChildren;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpChildrenBirthdate")]
	private DateTimePicker _dtpChildrenBirthdate;

	[CompilerGenerated]
	[AccessedThroughProperty("txtChildrenSchool")]
	private ccTextBox _txtChildrenSchool;

	[CompilerGenerated]
	[AccessedThroughProperty("txtChildrenName")]
	private ccTextBox _txtChildrenName;

	[CompilerGenerated]
	[AccessedThroughProperty("grdChildren")]
	private DataGridView _grdChildren;

	[CompilerGenerated]
	[AccessedThroughProperty("lblChildrenOccupation")]
	private Label _lblChildrenOccupation;

	[CompilerGenerated]
	[AccessedThroughProperty("txtChildrenOccupation")]
	private ccTextBox _txtChildrenOccupation;

	[CompilerGenerated]
	[AccessedThroughProperty("lblChildrenBirthdate")]
	private Label _lblChildrenBirthdate;

	[CompilerGenerated]
	[AccessedThroughProperty("lblChildrenSchool")]
	private Label _lblChildrenSchool;

	[CompilerGenerated]
	[AccessedThroughProperty("lblChildrenName")]
	private Label _lblChildrenName;

	[CompilerGenerated]
	[AccessedThroughProperty("grpMedical")]
	private GroupBox _grpMedical;

	[CompilerGenerated]
	[AccessedThroughProperty("lblMaintenance")]
	private Label _lblMaintenance;

	[CompilerGenerated]
	[AccessedThroughProperty("txtMaintenance")]
	private ccTextBox _txtMaintenance;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAllergies")]
	private Label _lblAllergies;

	[CompilerGenerated]
	[AccessedThroughProperty("txtAllergies")]
	private ccTextBox _txtAllergies;

	[CompilerGenerated]
	[AccessedThroughProperty("lblKnownIllness")]
	private Label _lblKnownIllness;

	[CompilerGenerated]
	[AccessedThroughProperty("txtKnownIllness")]
	private ccTextBox _txtKnownIllness;

	[CompilerGenerated]
	[AccessedThroughProperty("lblBloodType")]
	private Label _lblBloodType;

	[CompilerGenerated]
	[AccessedThroughProperty("txtBloodType")]
	private ccTextBox _txtBloodType;

	[CompilerGenerated]
	[AccessedThroughProperty("lblHighestLevel")]
	private Label _lblHighestLevel;

	[CompilerGenerated]
	[AccessedThroughProperty("txtHighestLevel")]
	private ccTextBox _txtHighestLevel;

	[CompilerGenerated]
	[AccessedThroughProperty("txtCompanyAddress")]
	private ccTextBox _txtCompanyAddress;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCompanyAddress")]
	private Label _lblCompanyAddress;

	[CompilerGenerated]
	[AccessedThroughProperty("colChildren")]
	private DataGridViewTextBoxColumn _colChildren;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn15")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn15;

	[CompilerGenerated]
	[AccessedThroughProperty("colDate")]
	private DataGridViewTextBoxColumn _colDate;

	[CompilerGenerated]
	[AccessedThroughProperty("colEnd")]
	private DataGridViewTextBoxColumn _colEnd;

	[CompilerGenerated]
	[AccessedThroughProperty("colStart")]
	private DataGridViewTextBoxColumn _colStart;

	[CompilerGenerated]
	[AccessedThroughProperty("colEmployeeCode")]
	private DataGridViewTextBoxColumn _colEmployeeCode;

	[CompilerGenerated]
	[AccessedThroughProperty("lblEnd")]
	private Label _lblEnd;

	[CompilerGenerated]
	[AccessedThroughProperty("txtEnd")]
	private ccTextBox _txtEnd;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn1")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn1;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn2")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn2;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn3")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn3;

	[CompilerGenerated]
	[AccessedThroughProperty("Column3")]
	private DataGridViewTextBoxColumn _Column3;

	[CompilerGenerated]
	[AccessedThroughProperty("Column2")]
	private DataGridViewTextBoxColumn _Column2;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn4")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn4;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn5")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn5;

	[CompilerGenerated]
	[AccessedThroughProperty("tabID")]
	private TabPage _tabID;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlOtherID")]
	private Panel _pnlOtherID;

	[CompilerGenerated]
	[AccessedThroughProperty("lblIDType")]
	private Label _lblIDType;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbType")]
	private ComboBox _cmbType;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpExpiry")]
	private DateTimePicker _dtpExpiry;

	[CompilerGenerated]
	[AccessedThroughProperty("lblExpiry")]
	private Label _lblExpiry;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpIssue")]
	private DateTimePicker _dtpIssue;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNumber")]
	private ccTextBox _txtNumber;

	[CompilerGenerated]
	[AccessedThroughProperty("grdOtherID")]
	private DataGridView _grdOtherID;

	[CompilerGenerated]
	[AccessedThroughProperty("lblRemark")]
	private Label _lblRemark;

	[CompilerGenerated]
	[AccessedThroughProperty("txtRemark")]
	private ccTextBox _txtRemark;

	[CompilerGenerated]
	[AccessedThroughProperty("lblIssue")]
	private Label _lblIssue;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNumber")]
	private Label _lblNumber;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn6")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn6;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn7")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn7;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn8")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn8;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn9")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn9;

	[CompilerGenerated]
	[AccessedThroughProperty("Column1")]
	private DataGridViewTextBoxColumn _Column1;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn10")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn10;

	[CompilerGenerated]
	[AccessedThroughProperty("tabNextKin")]
	private TabPage _tabNextKin;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlNextKin")]
	private Panel _pnlNextKin;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpNextKin")]
	private DateTimePicker _dtpNextKin;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNextSchool")]
	private ccTextBox _txtNextSchool;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNextKin")]
	private ccTextBox _txtNextKin;

	[CompilerGenerated]
	[AccessedThroughProperty("grdNextKin")]
	private DataGridView _grdNextKin;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNextOccupation")]
	private Label _lblNextOccupation;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNextOccupation")]
	private ccTextBox _txtNextOccupation;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNextBirthdate")]
	private Label _lblNextBirthdate;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNextSchool")]
	private Label _lblNextSchool;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNextName")]
	private Label _lblNextName;

	[CompilerGenerated]
	[AccessedThroughProperty("lblRelation")]
	private Label _lblRelation;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbRelation")]
	private ComboBox _cmbRelation;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn11")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn11;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn14")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn14;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn12")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn12;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn13")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn13;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn16")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn16;

	[CompilerGenerated]
	[AccessedThroughProperty("Column4")]
	private DataGridViewTextBoxColumn _Column4;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn17")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn17;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn18")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn18;

	[CompilerGenerated]
	[AccessedThroughProperty("Column5")]
	private DataGridViewTextBoxColumn _Column5;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn19")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn19;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn21")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn21;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn20")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn20;

	[CompilerGenerated]
	[AccessedThroughProperty("Column6")]
	private DataGridViewTextBoxColumn _Column6;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn22")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn22;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn23")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn23;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn24")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn24;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn25")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn25;

	[CompilerGenerated]
	[AccessedThroughProperty("tabPolicy")]
	private TabPage _tabPolicy;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbCompany")]
	private ComboBox _cmbCompany;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPolicyCompany")]
	private Label _lblPolicyCompany;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPolicyNo")]
	private Label _lblPolicyNo;

	[CompilerGenerated]
	[AccessedThroughProperty("txtPolicyNo")]
	private ccTextBox _txtPolicyNo;

	[CompilerGenerated]
	[AccessedThroughProperty("grdMembership")]
	private DataGridView _grdMembership;

	[CompilerGenerated]
	[AccessedThroughProperty("colOtherCompanyCode")]
	private DataGridViewTextBoxColumn _colOtherCompanyCode;

	[CompilerGenerated]
	[AccessedThroughProperty("colFileRemark")]
	private DataGridViewTextBoxColumn _colFileRemark;

	[CompilerGenerated]
	[AccessedThroughProperty("colFilePath")]
	private DataGridViewTextBoxColumn _colFilePath;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn26")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn26;

	public int intPublicEmployeeCode;

	public SqlDataAdapter myDAEducationGrid;

	public DataSet myDSEducationGrid;

	public SqlDataAdapter myDAPastGrid;

	public DataSet myDSPastGrid;

	public SqlDataAdapter myDAChildGrid;

	public DataSet myDSChildGrid;

	public SqlDataAdapter myDANextGrid;

	public DataSet myDSNextGrid;

	public SqlDataAdapter myDAIDGrid;

	public DataSet myDSIDGrid;

	public SqlDataAdapter myDACharacterGrid;

	public DataSet myDSCharacterGrid;

	public SqlDataAdapter myDAMembershipGrid;

	public DataSet myDSMembershipGrid;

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

	internal virtual GroupBox grdOtherPersonal
	{
		[CompilerGenerated]
		get
		{
			return _grdOtherPersonal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grdOtherPersonal = value;
		}
	}

	internal virtual Label lblNationaltiy
	{
		[CompilerGenerated]
		get
		{
			return _lblNationaltiy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNationaltiy = value;
		}
	}

	internal virtual ccTextBox txtNationality
	{
		[CompilerGenerated]
		get
		{
			return _txtNationality;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNationality = value;
		}
	}

	internal virtual Label lblWeight
	{
		[CompilerGenerated]
		get
		{
			return _lblWeight;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblWeight = value;
		}
	}

	internal virtual ccTextBox txtWeight
	{
		[CompilerGenerated]
		get
		{
			return _txtWeight;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtWeight = value;
		}
	}

	internal virtual Label lblHeight
	{
		[CompilerGenerated]
		get
		{
			return _lblHeight;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblHeight = value;
		}
	}

	internal virtual ccTextBox txtHeight
	{
		[CompilerGenerated]
		get
		{
			return _txtHeight;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtHeight = value;
		}
	}

	internal virtual Label lblReligion
	{
		[CompilerGenerated]
		get
		{
			return _lblReligion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblReligion = value;
		}
	}

	internal virtual ccTextBox txtReligion
	{
		[CompilerGenerated]
		get
		{
			return _txtReligion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtReligion = value;
		}
	}

	internal virtual GroupBox grpSpouse
	{
		[CompilerGenerated]
		get
		{
			return _grpSpouse;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpSpouse = value;
		}
	}

	internal virtual Label lblSpouseBirthdate
	{
		[CompilerGenerated]
		get
		{
			return _lblSpouseBirthdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblSpouseBirthdate = value;
		}
	}

	internal virtual Label lblSpouseName
	{
		[CompilerGenerated]
		get
		{
			return _lblSpouseName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblSpouseName = value;
		}
	}

	internal virtual Label lblSpousePhone
	{
		[CompilerGenerated]
		get
		{
			return _lblSpousePhone;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblSpousePhone = value;
		}
	}

	internal virtual ccTextBox txtSpousePhone
	{
		[CompilerGenerated]
		get
		{
			return _txtSpousePhone;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtSpousePhone = value;
		}
	}

	internal virtual ccTextBox txtSpouseName
	{
		[CompilerGenerated]
		get
		{
			return _txtSpouseName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtSpouseName = value;
		}
	}

	internal virtual GroupBox grpParent
	{
		[CompilerGenerated]
		get
		{
			return _grpParent;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpParent = value;
		}
	}

	internal virtual Label lblParentAddress
	{
		[CompilerGenerated]
		get
		{
			return _lblParentAddress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblParentAddress = value;
		}
	}

	internal virtual TextBox txtParentAddress
	{
		[CompilerGenerated]
		get
		{
			return _txtParentAddress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtParentAddress = value;
		}
	}

	internal virtual ccTextBox txtMotherPhone
	{
		[CompilerGenerated]
		get
		{
			return _txtMotherPhone;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtMotherPhone = value;
		}
	}

	internal virtual ccTextBox txtMotherOccupation
	{
		[CompilerGenerated]
		get
		{
			return _txtMotherOccupation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtMotherOccupation = value;
		}
	}

	internal virtual ccTextBox txtMotherName
	{
		[CompilerGenerated]
		get
		{
			return _txtMotherName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtMotherName = value;
		}
	}

	internal virtual Label lblMother
	{
		[CompilerGenerated]
		get
		{
			return _lblMother;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblMother = value;
		}
	}

	internal virtual Label lblFather
	{
		[CompilerGenerated]
		get
		{
			return _lblFather;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblFather = value;
		}
	}

	internal virtual ccTextBox txtFatherPhone
	{
		[CompilerGenerated]
		get
		{
			return _txtFatherPhone;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtFatherPhone = value;
		}
	}

	internal virtual Label Label3
	{
		[CompilerGenerated]
		get
		{
			return _Label3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label3 = value;
		}
	}

	internal virtual Label Label5
	{
		[CompilerGenerated]
		get
		{
			return _Label5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label5 = value;
		}
	}

	internal virtual Label Label6
	{
		[CompilerGenerated]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label6 = value;
		}
	}

	internal virtual ccTextBox txtFatherOccupation
	{
		[CompilerGenerated]
		get
		{
			return _txtFatherOccupation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtFatherOccupation = value;
		}
	}

	internal virtual ccTextBox txtFatherName
	{
		[CompilerGenerated]
		get
		{
			return _txtFatherName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtFatherName = value;
		}
	}

	internal virtual ccTextBox txtSpouseCompanyAddress
	{
		[CompilerGenerated]
		get
		{
			return _txtSpouseCompanyAddress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtSpouseCompanyAddress = value;
		}
	}

	internal virtual Label lblSpouseAddress
	{
		[CompilerGenerated]
		get
		{
			return _lblSpouseAddress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblSpouseAddress = value;
		}
	}

	internal virtual ccTextBox txtSpouseCompany
	{
		[CompilerGenerated]
		get
		{
			return _txtSpouseCompany;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtSpouseCompany = value;
		}
	}

	internal virtual Label lblSpouseCompany
	{
		[CompilerGenerated]
		get
		{
			return _lblSpouseCompany;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblSpouseCompany = value;
		}
	}

	internal virtual Label lblSpouseOccupation
	{
		[CompilerGenerated]
		get
		{
			return _lblSpouseOccupation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblSpouseOccupation = value;
		}
	}

	internal virtual ccTextBox txtSpouseOccupation
	{
		[CompilerGenerated]
		get
		{
			return _txtSpouseOccupation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtSpouseOccupation = value;
		}
	}

	internal virtual DateTimePicker dtpSpouseBirthdate
	{
		[CompilerGenerated]
		get
		{
			return _dtpSpouseBirthdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_dtpSpouseBirthdate = value;
		}
	}

	protected virtual DataGridView grdPastEmployment
	{
		[CompilerGenerated]
		get
		{
			return _grdPastEmployment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grdPastEmployment = value;
		}
	}

	internal virtual Panel pnlEmployment
	{
		[CompilerGenerated]
		get
		{
			return _pnlEmployment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlEmployment = value;
		}
	}

	internal virtual Label lblInclusiveDate
	{
		[CompilerGenerated]
		get
		{
			return _lblInclusiveDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblInclusiveDate = value;
		}
	}

	internal virtual ccTextBox txtInclusiveDate
	{
		[CompilerGenerated]
		get
		{
			return _txtInclusiveDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtInclusiveDate = value;
		}
	}

	internal virtual ccTextBox txtReasonLeaving
	{
		[CompilerGenerated]
		get
		{
			return _txtReasonLeaving;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtReasonLeaving = value;
		}
	}

	internal virtual Label lblReasonLeaving
	{
		[CompilerGenerated]
		get
		{
			return _lblReasonLeaving;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblReasonLeaving = value;
		}
	}

	internal virtual Label lblPosition
	{
		[CompilerGenerated]
		get
		{
			return _lblPosition;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblPosition = value;
		}
	}

	internal virtual Label lblCompany
	{
		[CompilerGenerated]
		get
		{
			return _lblCompany;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCompany = value;
		}
	}

	internal virtual ccTextBox txtPosition
	{
		[CompilerGenerated]
		get
		{
			return _txtPosition;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtPosition = value;
		}
	}

	internal virtual ccTextBox txtCompany
	{
		[CompilerGenerated]
		get
		{
			return _txtCompany;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtCompany = value;
		}
	}

	internal virtual Panel pnlEducation
	{
		[CompilerGenerated]
		get
		{
			return _pnlEducation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlEducation = value;
		}
	}

	internal virtual ccTextBox txtSchool
	{
		[CompilerGenerated]
		get
		{
			return _txtSchool;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtSchool = value;
		}
	}

	protected virtual DataGridView grdEducation
	{
		[CompilerGenerated]
		get
		{
			return _grdEducation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grdEducation = value;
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

	internal virtual ccTextBox txtFrom
	{
		[CompilerGenerated]
		get
		{
			return _txtFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtFrom = value;
		}
	}

	internal virtual ccTextBox txtCourse
	{
		[CompilerGenerated]
		get
		{
			return _txtCourse;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtCourse = value;
		}
	}

	internal virtual Label lblCourse
	{
		[CompilerGenerated]
		get
		{
			return _lblCourse;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCourse = value;
		}
	}

	internal virtual Label lblSchool
	{
		[CompilerGenerated]
		get
		{
			return _lblSchool;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblSchool = value;
		}
	}

	internal virtual Label lblLevel
	{
		[CompilerGenerated]
		get
		{
			return _lblLevel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblLevel = value;
		}
	}

	internal virtual ComboBox cmbLevel
	{
		[CompilerGenerated]
		get
		{
			return _cmbLevel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbLevel = value;
		}
	}

	internal virtual TabControl tabInfo
	{
		[CompilerGenerated]
		get
		{
			return _tabInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = tabInfo_SelectedIndexChanged;
			TabControl tabControl = _tabInfo;
			if (tabControl != null)
			{
				tabControl.SelectedIndexChanged -= value2;
			}
			_tabInfo = value;
			tabControl = _tabInfo;
			if (tabControl != null)
			{
				tabControl.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage tabEducation
	{
		[CompilerGenerated]
		get
		{
			return _tabEducation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_tabEducation = value;
		}
	}

	internal virtual TabPage tabEmployment
	{
		[CompilerGenerated]
		get
		{
			return _tabEmployment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_tabEmployment = value;
		}
	}

	internal virtual TabPage tabCharacterReference
	{
		[CompilerGenerated]
		get
		{
			return _tabCharacterReference;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_tabCharacterReference = value;
		}
	}

	internal virtual Panel pnlCharacterReference
	{
		[CompilerGenerated]
		get
		{
			return _pnlCharacterReference;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlCharacterReference = value;
		}
	}

	internal virtual ccTextBox txtCharacterCompany
	{
		[CompilerGenerated]
		get
		{
			return _txtCharacterCompany;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtCharacterCompany = value;
		}
	}

	internal virtual ccTextBox txtCharacterName
	{
		[CompilerGenerated]
		get
		{
			return _txtCharacterName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtCharacterName = value;
		}
	}

	protected virtual DataGridView grdCharacter
	{
		[CompilerGenerated]
		get
		{
			return _grdCharacter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grdCharacter = value;
		}
	}

	internal virtual Label lblCharacterPosition
	{
		[CompilerGenerated]
		get
		{
			return _lblCharacterPosition;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCharacterPosition = value;
		}
	}

	internal virtual ccTextBox txtCharacterPosition
	{
		[CompilerGenerated]
		get
		{
			return _txtCharacterPosition;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtCharacterPosition = value;
		}
	}

	internal virtual ccTextBox txtCharacterRelation
	{
		[CompilerGenerated]
		get
		{
			return _txtCharacterRelation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtCharacterRelation = value;
		}
	}

	internal virtual Label lblChracterRelation
	{
		[CompilerGenerated]
		get
		{
			return _lblChracterRelation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblChracterRelation = value;
		}
	}

	internal virtual Label lblCharacterCompany
	{
		[CompilerGenerated]
		get
		{
			return _lblCharacterCompany;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCharacterCompany = value;
		}
	}

	internal virtual Label lblCharacterName
	{
		[CompilerGenerated]
		get
		{
			return _lblCharacterName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCharacterName = value;
		}
	}

	internal virtual Label lblContacted
	{
		[CompilerGenerated]
		get
		{
			return _lblContacted;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblContacted = value;
		}
	}

	internal virtual ComboBox cmbContacted
	{
		[CompilerGenerated]
		get
		{
			return _cmbContacted;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbContacted = value;
		}
	}

	internal virtual TabPage tabChildren
	{
		[CompilerGenerated]
		get
		{
			return _tabChildren;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_tabChildren = value;
		}
	}

	internal virtual Panel pnlChildren
	{
		[CompilerGenerated]
		get
		{
			return _pnlChildren;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlChildren = value;
		}
	}

	internal virtual DateTimePicker dtpChildrenBirthdate
	{
		[CompilerGenerated]
		get
		{
			return _dtpChildrenBirthdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_dtpChildrenBirthdate = value;
		}
	}

	internal virtual ccTextBox txtChildrenSchool
	{
		[CompilerGenerated]
		get
		{
			return _txtChildrenSchool;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtChildrenSchool = value;
		}
	}

	internal virtual ccTextBox txtChildrenName
	{
		[CompilerGenerated]
		get
		{
			return _txtChildrenName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtChildrenName = value;
		}
	}

	protected virtual DataGridView grdChildren
	{
		[CompilerGenerated]
		get
		{
			return _grdChildren;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grdChildren = value;
		}
	}

	internal virtual Label lblChildrenOccupation
	{
		[CompilerGenerated]
		get
		{
			return _lblChildrenOccupation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblChildrenOccupation = value;
		}
	}

	internal virtual ccTextBox txtChildrenOccupation
	{
		[CompilerGenerated]
		get
		{
			return _txtChildrenOccupation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtChildrenOccupation = value;
		}
	}

	internal virtual Label lblChildrenBirthdate
	{
		[CompilerGenerated]
		get
		{
			return _lblChildrenBirthdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblChildrenBirthdate = value;
		}
	}

	internal virtual Label lblChildrenSchool
	{
		[CompilerGenerated]
		get
		{
			return _lblChildrenSchool;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblChildrenSchool = value;
		}
	}

	internal virtual Label lblChildrenName
	{
		[CompilerGenerated]
		get
		{
			return _lblChildrenName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblChildrenName = value;
		}
	}

	internal virtual GroupBox grpMedical
	{
		[CompilerGenerated]
		get
		{
			return _grpMedical;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpMedical = value;
		}
	}

	internal virtual Label lblMaintenance
	{
		[CompilerGenerated]
		get
		{
			return _lblMaintenance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblMaintenance = value;
		}
	}

	internal virtual ccTextBox txtMaintenance
	{
		[CompilerGenerated]
		get
		{
			return _txtMaintenance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtMaintenance = value;
		}
	}

	internal virtual Label lblAllergies
	{
		[CompilerGenerated]
		get
		{
			return _lblAllergies;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAllergies = value;
		}
	}

	internal virtual ccTextBox txtAllergies
	{
		[CompilerGenerated]
		get
		{
			return _txtAllergies;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtAllergies = value;
		}
	}

	internal virtual Label lblKnownIllness
	{
		[CompilerGenerated]
		get
		{
			return _lblKnownIllness;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblKnownIllness = value;
		}
	}

	internal virtual ccTextBox txtKnownIllness
	{
		[CompilerGenerated]
		get
		{
			return _txtKnownIllness;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtKnownIllness = value;
		}
	}

	internal virtual Label lblBloodType
	{
		[CompilerGenerated]
		get
		{
			return _lblBloodType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblBloodType = value;
		}
	}

	internal virtual ccTextBox txtBloodType
	{
		[CompilerGenerated]
		get
		{
			return _txtBloodType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtBloodType = value;
		}
	}

	internal virtual Label lblHighestLevel
	{
		[CompilerGenerated]
		get
		{
			return _lblHighestLevel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblHighestLevel = value;
		}
	}

	internal virtual ccTextBox txtHighestLevel
	{
		[CompilerGenerated]
		get
		{
			return _txtHighestLevel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtHighestLevel = value;
		}
	}

	internal virtual ccTextBox txtCompanyAddress
	{
		[CompilerGenerated]
		get
		{
			return _txtCompanyAddress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtCompanyAddress = value;
		}
	}

	internal virtual Label lblCompanyAddress
	{
		[CompilerGenerated]
		get
		{
			return _lblCompanyAddress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCompanyAddress = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colChildren
	{
		[CompilerGenerated]
		get
		{
			return _colChildren;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colChildren = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn15
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn15 = value;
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

	internal virtual DataGridViewTextBoxColumn colEnd
	{
		[CompilerGenerated]
		get
		{
			return _colEnd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colEnd = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colStart
	{
		[CompilerGenerated]
		get
		{
			return _colStart;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colStart = value;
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

	internal virtual Label lblEnd
	{
		[CompilerGenerated]
		get
		{
			return _lblEnd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblEnd = value;
		}
	}

	internal virtual ccTextBox txtEnd
	{
		[CompilerGenerated]
		get
		{
			return _txtEnd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtEnd = value;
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

	internal virtual DataGridViewTextBoxColumn Column3
	{
		[CompilerGenerated]
		get
		{
			return _Column3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Column3 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column2
	{
		[CompilerGenerated]
		get
		{
			return _Column2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Column2 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn4
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn4 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn5
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn5 = value;
		}
	}

	internal virtual TabPage tabID
	{
		[CompilerGenerated]
		get
		{
			return _tabID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_tabID = value;
		}
	}

	internal virtual Panel pnlOtherID
	{
		[CompilerGenerated]
		get
		{
			return _pnlOtherID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlOtherID = value;
		}
	}

	internal virtual Label lblIDType
	{
		[CompilerGenerated]
		get
		{
			return _lblIDType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblIDType = value;
		}
	}

	internal virtual ComboBox cmbType
	{
		[CompilerGenerated]
		get
		{
			return _cmbType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbType = value;
		}
	}

	internal virtual DateTimePicker dtpExpiry
	{
		[CompilerGenerated]
		get
		{
			return _dtpExpiry;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_dtpExpiry = value;
		}
	}

	internal virtual Label lblExpiry
	{
		[CompilerGenerated]
		get
		{
			return _lblExpiry;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblExpiry = value;
		}
	}

	internal virtual DateTimePicker dtpIssue
	{
		[CompilerGenerated]
		get
		{
			return _dtpIssue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_dtpIssue = value;
		}
	}

	internal virtual ccTextBox txtNumber
	{
		[CompilerGenerated]
		get
		{
			return _txtNumber;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNumber = value;
		}
	}

	protected virtual DataGridView grdOtherID
	{
		[CompilerGenerated]
		get
		{
			return _grdOtherID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grdOtherID = value;
		}
	}

	internal virtual Label lblRemark
	{
		[CompilerGenerated]
		get
		{
			return _lblRemark;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblRemark = value;
		}
	}

	internal virtual ccTextBox txtRemark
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

	internal virtual Label lblIssue
	{
		[CompilerGenerated]
		get
		{
			return _lblIssue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblIssue = value;
		}
	}

	internal virtual Label lblNumber
	{
		[CompilerGenerated]
		get
		{
			return _lblNumber;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNumber = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn6
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn6 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn7
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn7 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn8
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn8 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn9
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn9 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column1
	{
		[CompilerGenerated]
		get
		{
			return _Column1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Column1 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn10
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn10 = value;
		}
	}

	internal virtual TabPage tabNextKin
	{
		[CompilerGenerated]
		get
		{
			return _tabNextKin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_tabNextKin = value;
		}
	}

	internal virtual Panel pnlNextKin
	{
		[CompilerGenerated]
		get
		{
			return _pnlNextKin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlNextKin = value;
		}
	}

	internal virtual DateTimePicker dtpNextKin
	{
		[CompilerGenerated]
		get
		{
			return _dtpNextKin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_dtpNextKin = value;
		}
	}

	internal virtual ccTextBox txtNextSchool
	{
		[CompilerGenerated]
		get
		{
			return _txtNextSchool;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNextSchool = value;
		}
	}

	internal virtual ccTextBox txtNextKin
	{
		[CompilerGenerated]
		get
		{
			return _txtNextKin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNextKin = value;
		}
	}

	protected virtual DataGridView grdNextKin
	{
		[CompilerGenerated]
		get
		{
			return _grdNextKin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grdNextKin = value;
		}
	}

	internal virtual Label lblNextOccupation
	{
		[CompilerGenerated]
		get
		{
			return _lblNextOccupation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNextOccupation = value;
		}
	}

	internal virtual ccTextBox txtNextOccupation
	{
		[CompilerGenerated]
		get
		{
			return _txtNextOccupation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNextOccupation = value;
		}
	}

	internal virtual Label lblNextBirthdate
	{
		[CompilerGenerated]
		get
		{
			return _lblNextBirthdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNextBirthdate = value;
		}
	}

	internal virtual Label lblNextSchool
	{
		[CompilerGenerated]
		get
		{
			return _lblNextSchool;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNextSchool = value;
		}
	}

	internal virtual Label lblNextName
	{
		[CompilerGenerated]
		get
		{
			return _lblNextName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNextName = value;
		}
	}

	internal virtual Label lblRelation
	{
		[CompilerGenerated]
		get
		{
			return _lblRelation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblRelation = value;
		}
	}

	internal virtual ComboBox cmbRelation
	{
		[CompilerGenerated]
		get
		{
			return _cmbRelation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbRelation = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn11
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn11 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn14
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn14 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn12
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn12 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn13
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn13 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn16
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn16 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column4
	{
		[CompilerGenerated]
		get
		{
			return _Column4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Column4 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn17
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn17 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn18
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn18 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column5
	{
		[CompilerGenerated]
		get
		{
			return _Column5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Column5 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn19
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn19 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn21
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn21 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn20
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn20 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column6
	{
		[CompilerGenerated]
		get
		{
			return _Column6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Column6 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn22
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn22 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn23
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn23 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn24
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn24 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn25
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn25 = value;
		}
	}

	internal virtual TabPage tabPolicy
	{
		[CompilerGenerated]
		get
		{
			return _tabPolicy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_tabPolicy = value;
		}
	}

	internal virtual ComboBox cmbCompany
	{
		[CompilerGenerated]
		get
		{
			return _cmbCompany;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbCompany = value;
		}
	}

	internal virtual Label lblPolicyCompany
	{
		[CompilerGenerated]
		get
		{
			return _lblPolicyCompany;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblPolicyCompany = value;
		}
	}

	internal virtual Label lblPolicyNo
	{
		[CompilerGenerated]
		get
		{
			return _lblPolicyNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblPolicyNo = value;
		}
	}

	internal virtual ccTextBox txtPolicyNo
	{
		[CompilerGenerated]
		get
		{
			return _txtPolicyNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtPolicyNo = value;
		}
	}

	protected virtual DataGridView grdMembership
	{
		[CompilerGenerated]
		get
		{
			return _grdMembership;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grdMembership = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colOtherCompanyCode
	{
		[CompilerGenerated]
		get
		{
			return _colOtherCompanyCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colOtherCompanyCode = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colFileRemark
	{
		[CompilerGenerated]
		get
		{
			return _colFileRemark;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colFileRemark = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colFilePath
	{
		[CompilerGenerated]
		get
		{
			return _colFilePath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colFilePath = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn26
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn26 = value;
		}
	}

	public frmRFEmployeeOther()
	{
		Load += frmRFEmployeeChildren_Load;
		myDAEducationGrid = new SqlDataAdapter();
		myDSEducationGrid = new DataSet();
		myDAPastGrid = new SqlDataAdapter();
		myDSPastGrid = new DataSet();
		myDAChildGrid = new SqlDataAdapter();
		myDSChildGrid = new DataSet();
		myDANextGrid = new SqlDataAdapter();
		myDSNextGrid = new DataSet();
		myDAIDGrid = new SqlDataAdapter();
		myDSIDGrid = new DataSet();
		myDACharacterGrid = new SqlDataAdapter();
		myDSCharacterGrid = new DataSet();
		myDAMembershipGrid = new SqlDataAdapter();
		myDSMembershipGrid = new DataSet();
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle36 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle37 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle38 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle39 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle40 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle41 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle42 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle43 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle44 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle45 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle46 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle47 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle48 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle49 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle50 = new System.Windows.Forms.DataGridViewCellStyle();
		this._pnlData = new System.Windows.Forms.Panel();
		this._grpMedical = new System.Windows.Forms.GroupBox();
		this._lblBloodType = new System.Windows.Forms.Label();
		this._txtBloodType = new Payroll_App.ccTextBox();
		this._lblMaintenance = new System.Windows.Forms.Label();
		this._txtMaintenance = new Payroll_App.ccTextBox();
		this._lblAllergies = new System.Windows.Forms.Label();
		this._txtAllergies = new Payroll_App.ccTextBox();
		this._lblKnownIllness = new System.Windows.Forms.Label();
		this._txtKnownIllness = new Payroll_App.ccTextBox();
		this._lblWeight = new System.Windows.Forms.Label();
		this._txtWeight = new Payroll_App.ccTextBox();
		this._lblHeight = new System.Windows.Forms.Label();
		this._txtHeight = new Payroll_App.ccTextBox();
		this._tabInfo = new System.Windows.Forms.TabControl();
		this._tabEducation = new System.Windows.Forms.TabPage();
		this._pnlEducation = new System.Windows.Forms.Panel();
		this._lblEnd = new System.Windows.Forms.Label();
		this._txtEnd = new Payroll_App.ccTextBox();
		this._lblHighestLevel = new System.Windows.Forms.Label();
		this._txtHighestLevel = new Payroll_App.ccTextBox();
		this._txtSchool = new Payroll_App.ccTextBox();
		this._grdEducation = new System.Windows.Forms.DataGridView();
		this._DataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._lblFrom = new System.Windows.Forms.Label();
		this._txtFrom = new Payroll_App.ccTextBox();
		this._txtCourse = new Payroll_App.ccTextBox();
		this._lblCourse = new System.Windows.Forms.Label();
		this._lblSchool = new System.Windows.Forms.Label();
		this._lblLevel = new System.Windows.Forms.Label();
		this._cmbLevel = new System.Windows.Forms.ComboBox();
		this._tabEmployment = new System.Windows.Forms.TabPage();
		this._pnlEmployment = new System.Windows.Forms.Panel();
		this._txtCompanyAddress = new Payroll_App.ccTextBox();
		this._lblCompanyAddress = new System.Windows.Forms.Label();
		this._txtPosition = new Payroll_App.ccTextBox();
		this._txtCompany = new Payroll_App.ccTextBox();
		this._grdPastEmployment = new System.Windows.Forms.DataGridView();
		this._colChildren = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn15 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEnd = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colStart = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEmployeeCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._lblInclusiveDate = new System.Windows.Forms.Label();
		this._txtInclusiveDate = new Payroll_App.ccTextBox();
		this._txtReasonLeaving = new Payroll_App.ccTextBox();
		this._lblReasonLeaving = new System.Windows.Forms.Label();
		this._lblPosition = new System.Windows.Forms.Label();
		this._lblCompany = new System.Windows.Forms.Label();
		this._tabChildren = new System.Windows.Forms.TabPage();
		this._pnlChildren = new System.Windows.Forms.Panel();
		this._dtpChildrenBirthdate = new System.Windows.Forms.DateTimePicker();
		this._txtChildrenSchool = new Payroll_App.ccTextBox();
		this._txtChildrenName = new Payroll_App.ccTextBox();
		this._grdChildren = new System.Windows.Forms.DataGridView();
		this._DataGridViewTextBoxColumn11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn14 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn13 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn16 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._lblChildrenOccupation = new System.Windows.Forms.Label();
		this._txtChildrenOccupation = new Payroll_App.ccTextBox();
		this._lblChildrenBirthdate = new System.Windows.Forms.Label();
		this._lblChildrenSchool = new System.Windows.Forms.Label();
		this._lblChildrenName = new System.Windows.Forms.Label();
		this._tabNextKin = new System.Windows.Forms.TabPage();
		this._pnlNextKin = new System.Windows.Forms.Panel();
		this._dtpNextKin = new System.Windows.Forms.DateTimePicker();
		this._txtNextSchool = new Payroll_App.ccTextBox();
		this._txtNextKin = new Payroll_App.ccTextBox();
		this._grdNextKin = new System.Windows.Forms.DataGridView();
		this._DataGridViewTextBoxColumn20 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn22 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn23 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn24 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn25 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._lblNextOccupation = new System.Windows.Forms.Label();
		this._txtNextOccupation = new Payroll_App.ccTextBox();
		this._lblNextBirthdate = new System.Windows.Forms.Label();
		this._lblNextSchool = new System.Windows.Forms.Label();
		this._lblNextName = new System.Windows.Forms.Label();
		this._lblRelation = new System.Windows.Forms.Label();
		this._cmbRelation = new System.Windows.Forms.ComboBox();
		this._tabID = new System.Windows.Forms.TabPage();
		this._pnlOtherID = new System.Windows.Forms.Panel();
		this._lblIDType = new System.Windows.Forms.Label();
		this._cmbType = new System.Windows.Forms.ComboBox();
		this._dtpExpiry = new System.Windows.Forms.DateTimePicker();
		this._lblExpiry = new System.Windows.Forms.Label();
		this._dtpIssue = new System.Windows.Forms.DateTimePicker();
		this._txtNumber = new Payroll_App.ccTextBox();
		this._grdOtherID = new System.Windows.Forms.DataGridView();
		this._Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn17 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn18 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn19 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn21 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._lblRemark = new System.Windows.Forms.Label();
		this._txtRemark = new Payroll_App.ccTextBox();
		this._lblIssue = new System.Windows.Forms.Label();
		this._lblNumber = new System.Windows.Forms.Label();
		this._tabCharacterReference = new System.Windows.Forms.TabPage();
		this._pnlCharacterReference = new System.Windows.Forms.Panel();
		this._cmbContacted = new System.Windows.Forms.ComboBox();
		this._lblContacted = new System.Windows.Forms.Label();
		this._txtCharacterCompany = new Payroll_App.ccTextBox();
		this._txtCharacterName = new Payroll_App.ccTextBox();
		this._grdCharacter = new System.Windows.Forms.DataGridView();
		this._DataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._lblCharacterPosition = new System.Windows.Forms.Label();
		this._txtCharacterPosition = new Payroll_App.ccTextBox();
		this._txtCharacterRelation = new Payroll_App.ccTextBox();
		this._lblChracterRelation = new System.Windows.Forms.Label();
		this._lblCharacterCompany = new System.Windows.Forms.Label();
		this._lblCharacterName = new System.Windows.Forms.Label();
		this._tabPolicy = new System.Windows.Forms.TabPage();
		this._cmbCompany = new System.Windows.Forms.ComboBox();
		this._lblPolicyCompany = new System.Windows.Forms.Label();
		this._lblPolicyNo = new System.Windows.Forms.Label();
		this._txtPolicyNo = new Payroll_App.ccTextBox();
		this._grdMembership = new System.Windows.Forms.DataGridView();
		this._colOtherCompanyCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colFileRemark = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colFilePath = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn26 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._grpParent = new System.Windows.Forms.GroupBox();
		this._lblParentAddress = new System.Windows.Forms.Label();
		this._txtParentAddress = new System.Windows.Forms.TextBox();
		this._txtMotherPhone = new Payroll_App.ccTextBox();
		this._txtMotherOccupation = new Payroll_App.ccTextBox();
		this._txtMotherName = new Payroll_App.ccTextBox();
		this._lblMother = new System.Windows.Forms.Label();
		this._lblFather = new System.Windows.Forms.Label();
		this._txtFatherPhone = new Payroll_App.ccTextBox();
		this._Label3 = new System.Windows.Forms.Label();
		this._Label5 = new System.Windows.Forms.Label();
		this._Label6 = new System.Windows.Forms.Label();
		this._txtFatherOccupation = new Payroll_App.ccTextBox();
		this._txtFatherName = new Payroll_App.ccTextBox();
		this._grdOtherPersonal = new System.Windows.Forms.GroupBox();
		this._lblNationaltiy = new System.Windows.Forms.Label();
		this._txtNationality = new Payroll_App.ccTextBox();
		this._lblReligion = new System.Windows.Forms.Label();
		this._txtReligion = new Payroll_App.ccTextBox();
		this._grpSpouse = new System.Windows.Forms.GroupBox();
		this._txtSpouseCompanyAddress = new Payroll_App.ccTextBox();
		this._lblSpouseAddress = new System.Windows.Forms.Label();
		this._txtSpouseCompany = new Payroll_App.ccTextBox();
		this._lblSpouseCompany = new System.Windows.Forms.Label();
		this._lblSpouseOccupation = new System.Windows.Forms.Label();
		this._txtSpouseOccupation = new Payroll_App.ccTextBox();
		this._dtpSpouseBirthdate = new System.Windows.Forms.DateTimePicker();
		this._lblSpouseBirthdate = new System.Windows.Forms.Label();
		this._lblSpouseName = new System.Windows.Forms.Label();
		this._lblSpousePhone = new System.Windows.Forms.Label();
		this._txtSpousePhone = new Payroll_App.ccTextBox();
		this._txtSpouseName = new Payroll_App.ccTextBox();
		this._pnlData.SuspendLayout();
		this._grpMedical.SuspendLayout();
		this._tabInfo.SuspendLayout();
		this._tabEducation.SuspendLayout();
		this._pnlEducation.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._grdEducation).BeginInit();
		this._tabEmployment.SuspendLayout();
		this._pnlEmployment.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._grdPastEmployment).BeginInit();
		this._tabChildren.SuspendLayout();
		this._pnlChildren.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._grdChildren).BeginInit();
		this._tabNextKin.SuspendLayout();
		this._pnlNextKin.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._grdNextKin).BeginInit();
		this._tabID.SuspendLayout();
		this._pnlOtherID.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._grdOtherID).BeginInit();
		this._tabCharacterReference.SuspendLayout();
		this._pnlCharacterReference.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._grdCharacter).BeginInit();
		this._tabPolicy.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._grdMembership).BeginInit();
		this._grpParent.SuspendLayout();
		this._grdOtherPersonal.SuspendLayout();
		this._grpSpouse.SuspendLayout();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(984, 655);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(1040, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(1010, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(992, 25);
		this.btnTitle.Text = " EMPLOYEE [OTHER INFO]";
		this.btnArrowDown.FlatAppearance.BorderSize = 0;
		this.btnArrowDown.Location = new System.Drawing.Point(1006, 505);
		this.btnArrowUp.BackgroundImage = Payroll_App.My.Resources.Resources.Arrow_Up_Disabled;
		this.btnArrowUp.FlatAppearance.BorderSize = 0;
		this.btnArrowUp.Location = new System.Drawing.Point(1006, 475);
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._grpMedical);
		this._pnlData.Controls.Add(this._tabInfo);
		this._pnlData.Controls.Add(this._grpParent);
		this._pnlData.Controls.Add(this._grdOtherPersonal);
		this._pnlData.Controls.Add(this._grpSpouse);
		this._pnlData.Location = new System.Drawing.Point(12, 54);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(1052, 595);
		this._pnlData.TabIndex = 0;
		this._grpMedical.Controls.Add(this._lblBloodType);
		this._grpMedical.Controls.Add(this._txtBloodType);
		this._grpMedical.Controls.Add(this._lblMaintenance);
		this._grpMedical.Controls.Add(this._txtMaintenance);
		this._grpMedical.Controls.Add(this._lblAllergies);
		this._grpMedical.Controls.Add(this._txtAllergies);
		this._grpMedical.Controls.Add(this._lblKnownIllness);
		this._grpMedical.Controls.Add(this._txtKnownIllness);
		this._grpMedical.Controls.Add(this._lblWeight);
		this._grpMedical.Controls.Add(this._txtWeight);
		this._grpMedical.Controls.Add(this._lblHeight);
		this._grpMedical.Controls.Add(this._txtHeight);
		this._grpMedical.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpMedical.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpMedical.Location = new System.Drawing.Point(19, 110);
		this._grpMedical.Name = "grpMedical";
		this._grpMedical.Size = new System.Drawing.Size(338, 165);
		this._grpMedical.TabIndex = 1;
		this._grpMedical.TabStop = false;
		this._grpMedical.Text = "Medical Detail";
		this._lblBloodType.AutoSize = true;
		this._lblBloodType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblBloodType.ForeColor = System.Drawing.Color.Black;
		this._lblBloodType.Location = new System.Drawing.Point(204, 27);
		this._lblBloodType.Name = "lblBloodType";
		this._lblBloodType.Size = new System.Drawing.Size(67, 15);
		this._lblBloodType.TabIndex = 91;
		this._lblBloodType.Text = "Blood Type";
		this._txtBloodType.BackColor = System.Drawing.Color.White;
		this._txtBloodType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtBloodType.ForeColor = System.Drawing.Color.Black;
		this._txtBloodType.Location = new System.Drawing.Point(277, 24);
		this._txtBloodType.MaxLength = 5;
		this._txtBloodType.Name = "txtBloodType";
		this._txtBloodType.Size = new System.Drawing.Size(40, 23);
		this._txtBloodType.TabIndex = 2;
		this._lblMaintenance.AutoSize = true;
		this._lblMaintenance.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblMaintenance.ForeColor = System.Drawing.Color.Black;
		this._lblMaintenance.Location = new System.Drawing.Point(6, 127);
		this._lblMaintenance.Name = "lblMaintenance";
		this._lblMaintenance.Size = new System.Drawing.Size(78, 15);
		this._lblMaintenance.TabIndex = 89;
		this._lblMaintenance.Text = "Maintenance";
		this._txtMaintenance.BackColor = System.Drawing.Color.White;
		this._txtMaintenance.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtMaintenance.ForeColor = System.Drawing.Color.Black;
		this._txtMaintenance.Location = new System.Drawing.Point(93, 124);
		this._txtMaintenance.MaxLength = 50;
		this._txtMaintenance.Name = "txtMaintenance";
		this._txtMaintenance.Size = new System.Drawing.Size(224, 23);
		this._txtMaintenance.TabIndex = 5;
		this._lblAllergies.AutoSize = true;
		this._lblAllergies.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAllergies.ForeColor = System.Drawing.Color.Black;
		this._lblAllergies.Location = new System.Drawing.Point(6, 95);
		this._lblAllergies.Name = "lblAllergies";
		this._lblAllergies.Size = new System.Drawing.Size(54, 15);
		this._lblAllergies.TabIndex = 87;
		this._lblAllergies.Text = "Allergies";
		this._txtAllergies.BackColor = System.Drawing.Color.White;
		this._txtAllergies.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtAllergies.ForeColor = System.Drawing.Color.Black;
		this._txtAllergies.Location = new System.Drawing.Point(93, 92);
		this._txtAllergies.MaxLength = 50;
		this._txtAllergies.Name = "txtAllergies";
		this._txtAllergies.Size = new System.Drawing.Size(224, 23);
		this._txtAllergies.TabIndex = 4;
		this._lblKnownIllness.AutoSize = true;
		this._lblKnownIllness.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblKnownIllness.ForeColor = System.Drawing.Color.Black;
		this._lblKnownIllness.Location = new System.Drawing.Point(6, 63);
		this._lblKnownIllness.Name = "lblKnownIllness";
		this._lblKnownIllness.Size = new System.Drawing.Size(81, 15);
		this._lblKnownIllness.TabIndex = 85;
		this._lblKnownIllness.Text = "Known Illness";
		this._txtKnownIllness.BackColor = System.Drawing.Color.White;
		this._txtKnownIllness.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtKnownIllness.ForeColor = System.Drawing.Color.Black;
		this._txtKnownIllness.Location = new System.Drawing.Point(93, 60);
		this._txtKnownIllness.MaxLength = 50;
		this._txtKnownIllness.Name = "txtKnownIllness";
		this._txtKnownIllness.Size = new System.Drawing.Size(224, 23);
		this._txtKnownIllness.TabIndex = 3;
		this._lblWeight.AutoSize = true;
		this._lblWeight.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblWeight.ForeColor = System.Drawing.Color.Black;
		this._lblWeight.Location = new System.Drawing.Point(105, 27);
		this._lblWeight.Name = "lblWeight";
		this._lblWeight.Size = new System.Drawing.Size(47, 15);
		this._lblWeight.TabIndex = 89;
		this._lblWeight.Text = "Weight";
		this._txtWeight.BackColor = System.Drawing.Color.White;
		this._txtWeight.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtWeight.ForeColor = System.Drawing.Color.Black;
		this._txtWeight.Location = new System.Drawing.Point(158, 24);
		this._txtWeight.MaxLength = 10;
		this._txtWeight.Name = "txtWeight";
		this._txtWeight.Size = new System.Drawing.Size(40, 23);
		this._txtWeight.TabIndex = 1;
		this._lblHeight.AutoSize = true;
		this._lblHeight.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblHeight.ForeColor = System.Drawing.Color.Black;
		this._lblHeight.Location = new System.Drawing.Point(6, 27);
		this._lblHeight.Name = "lblHeight";
		this._lblHeight.Size = new System.Drawing.Size(43, 15);
		this._lblHeight.TabIndex = 87;
		this._lblHeight.Text = "Height";
		this._txtHeight.BackColor = System.Drawing.Color.White;
		this._txtHeight.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtHeight.ForeColor = System.Drawing.Color.Black;
		this._txtHeight.Location = new System.Drawing.Point(55, 24);
		this._txtHeight.MaxLength = 10;
		this._txtHeight.Name = "txtHeight";
		this._txtHeight.Size = new System.Drawing.Size(40, 23);
		this._txtHeight.TabIndex = 0;
		this._tabInfo.Controls.Add(this._tabEducation);
		this._tabInfo.Controls.Add(this._tabEmployment);
		this._tabInfo.Controls.Add(this._tabChildren);
		this._tabInfo.Controls.Add(this._tabNextKin);
		this._tabInfo.Controls.Add(this._tabID);
		this._tabInfo.Controls.Add(this._tabCharacterReference);
		this._tabInfo.Controls.Add(this._tabPolicy);
		this._tabInfo.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._tabInfo.Location = new System.Drawing.Point(37, 300);
		this._tabInfo.Name = "tabInfo";
		this._tabInfo.SelectedIndex = 0;
		this._tabInfo.Size = new System.Drawing.Size(949, 279);
		this._tabInfo.TabIndex = 4;
		this._tabEducation.Controls.Add(this._pnlEducation);
		this._tabEducation.Location = new System.Drawing.Point(4, 22);
		this._tabEducation.Name = "tabEducation";
		this._tabEducation.Padding = new System.Windows.Forms.Padding(3);
		this._tabEducation.Size = new System.Drawing.Size(941, 253);
		this._tabEducation.TabIndex = 0;
		this._tabEducation.Text = "Education Info";
		this._tabEducation.UseVisualStyleBackColor = true;
		this._pnlEducation.Controls.Add(this._lblEnd);
		this._pnlEducation.Controls.Add(this._txtEnd);
		this._pnlEducation.Controls.Add(this._lblHighestLevel);
		this._pnlEducation.Controls.Add(this._txtHighestLevel);
		this._pnlEducation.Controls.Add(this._txtSchool);
		this._pnlEducation.Controls.Add(this._grdEducation);
		this._pnlEducation.Controls.Add(this._lblFrom);
		this._pnlEducation.Controls.Add(this._txtFrom);
		this._pnlEducation.Controls.Add(this._txtCourse);
		this._pnlEducation.Controls.Add(this._lblCourse);
		this._pnlEducation.Controls.Add(this._lblSchool);
		this._pnlEducation.Controls.Add(this._lblLevel);
		this._pnlEducation.Controls.Add(this._cmbLevel);
		this._pnlEducation.Location = new System.Drawing.Point(10, 10);
		this._pnlEducation.Name = "pnlEducation";
		this._pnlEducation.Size = new System.Drawing.Size(909, 237);
		this._pnlEducation.TabIndex = 0;
		this._lblEnd.BackColor = System.Drawing.Color.Transparent;
		this._lblEnd.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEnd.ForeColor = System.Drawing.Color.Black;
		this._lblEnd.Location = new System.Drawing.Point(428, 1);
		this._lblEnd.Name = "lblEnd";
		this._lblEnd.Size = new System.Drawing.Size(60, 16);
		this._lblEnd.TabIndex = 129;
		this._lblEnd.Text = "End";
		this._lblEnd.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._txtEnd.BackColor = System.Drawing.Color.White;
		this._txtEnd.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtEnd.ForeColor = System.Drawing.Color.Black;
		this._txtEnd.Location = new System.Drawing.Point(428, 20);
		this._txtEnd.MaxLength = 4;
		this._txtEnd.Name = "txtEnd";
		this._txtEnd.Size = new System.Drawing.Size(60, 23);
		this._txtEnd.TabIndex = 3;
		this._lblHighestLevel.BackColor = System.Drawing.Color.Transparent;
		this._lblHighestLevel.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblHighestLevel.ForeColor = System.Drawing.Color.Black;
		this._lblHighestLevel.Location = new System.Drawing.Point(700, 1);
		this._lblHighestLevel.Name = "lblHighestLevel";
		this._lblHighestLevel.Size = new System.Drawing.Size(135, 16);
		this._lblHighestLevel.TabIndex = 127;
		this._lblHighestLevel.Text = "Highest Lvl. Completed";
		this._lblHighestLevel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._txtHighestLevel.BackColor = System.Drawing.Color.White;
		this._txtHighestLevel.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtHighestLevel.ForeColor = System.Drawing.Color.Black;
		this._txtHighestLevel.Location = new System.Drawing.Point(700, 20);
		this._txtHighestLevel.MaxLength = 10;
		this._txtHighestLevel.Name = "txtHighestLevel";
		this._txtHighestLevel.Size = new System.Drawing.Size(135, 23);
		this._txtHighestLevel.TabIndex = 5;
		this._txtSchool.BackColor = System.Drawing.Color.White;
		this._txtSchool.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtSchool.ForeColor = System.Drawing.Color.Black;
		this._txtSchool.Location = new System.Drawing.Point(137, 20);
		this._txtSchool.MaxLength = 50;
		this._txtSchool.Name = "txtSchool";
		this._txtSchool.Size = new System.Drawing.Size(220, 23);
		this._txtSchool.TabIndex = 1;
		this._grdEducation.AllowUserToAddRows = false;
		this._grdEducation.AllowUserToDeleteRows = false;
		dataGridViewCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.Color.White;
		this._grdEducation.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
		this._grdEducation.BackgroundColor = System.Drawing.Color.White;
		this._grdEducation.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdEducation.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this._grdEducation.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdEducation.Columns.AddRange(this._DataGridViewTextBoxColumn1, this._DataGridViewTextBoxColumn2, this._DataGridViewTextBoxColumn3, this._Column3, this._Column2, this._DataGridViewTextBoxColumn4, this._DataGridViewTextBoxColumn5);
		this._grdEducation.DataMember = "Employee_Education";
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdEducation.DefaultCellStyle = dataGridViewCellStyle3;
		this._grdEducation.EnableHeadersVisualStyles = false;
		this._grdEducation.GridColor = System.Drawing.Color.White;
		this._grdEducation.Location = new System.Drawing.Point(1, 49);
		this._grdEducation.Name = "grdEducation";
		this._grdEducation.ReadOnly = true;
		this._grdEducation.RowHeadersVisible = false;
		dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
		this._grdEducation.RowsDefaultCellStyle = dataGridViewCellStyle4;
		this._grdEducation.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdEducation.Size = new System.Drawing.Size(895, 185);
		this._grdEducation.TabIndex = 6;
		this._grdEducation.TabStop = false;
		this._DataGridViewTextBoxColumn1.DataPropertyName = "school_level";
		this._DataGridViewTextBoxColumn1.HeaderText = "LEVEL";
		this._DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1";
		this._DataGridViewTextBoxColumn1.ReadOnly = true;
		this._DataGridViewTextBoxColumn1.Width = 135;
		this._DataGridViewTextBoxColumn2.DataPropertyName = "school";
		dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle5.NullValue = null;
		this._DataGridViewTextBoxColumn2.DefaultCellStyle = dataGridViewCellStyle5;
		this._DataGridViewTextBoxColumn2.HeaderText = "SCHOOL";
		this._DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2";
		this._DataGridViewTextBoxColumn2.ReadOnly = true;
		this._DataGridViewTextBoxColumn2.Width = 225;
		this._DataGridViewTextBoxColumn3.DataPropertyName = "from_date";
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._DataGridViewTextBoxColumn3.DefaultCellStyle = dataGridViewCellStyle6;
		this._DataGridViewTextBoxColumn3.HeaderText = "FROM";
		this._DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3";
		this._DataGridViewTextBoxColumn3.ReadOnly = true;
		this._DataGridViewTextBoxColumn3.Width = 65;
		this._Column3.DataPropertyName = "end_date";
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._Column3.DefaultCellStyle = dataGridViewCellStyle7;
		this._Column3.HeaderText = "END";
		this._Column3.Name = "Column3";
		this._Column3.ReadOnly = true;
		this._Column3.Width = 65;
		this._Column2.DataPropertyName = "course";
		this._Column2.HeaderText = "COURSE";
		this._Column2.Name = "Column2";
		this._Column2.ReadOnly = true;
		this._Column2.Width = 200;
		this._DataGridViewTextBoxColumn4.DataPropertyName = "highest_level";
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle8.NullValue = null;
		this._DataGridViewTextBoxColumn4.DefaultCellStyle = dataGridViewCellStyle8;
		this._DataGridViewTextBoxColumn4.HeaderText = "HIGHEST LVL. COMPLETE";
		this._DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4";
		this._DataGridViewTextBoxColumn4.ReadOnly = true;
		this._DataGridViewTextBoxColumn4.Width = 145;
		this._DataGridViewTextBoxColumn5.DataPropertyName = "employee_code";
		this._DataGridViewTextBoxColumn5.HeaderText = "CODE";
		this._DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5";
		this._DataGridViewTextBoxColumn5.ReadOnly = true;
		this._DataGridViewTextBoxColumn5.Visible = false;
		this._DataGridViewTextBoxColumn5.Width = 5;
		this._lblFrom.BackColor = System.Drawing.Color.Transparent;
		this._lblFrom.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFrom.ForeColor = System.Drawing.Color.Black;
		this._lblFrom.Location = new System.Drawing.Point(362, 1);
		this._lblFrom.Name = "lblFrom";
		this._lblFrom.Size = new System.Drawing.Size(60, 16);
		this._lblFrom.TabIndex = 125;
		this._lblFrom.Text = "From";
		this._lblFrom.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._txtFrom.BackColor = System.Drawing.Color.White;
		this._txtFrom.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtFrom.ForeColor = System.Drawing.Color.Black;
		this._txtFrom.Location = new System.Drawing.Point(362, 20);
		this._txtFrom.MaxLength = 4;
		this._txtFrom.Name = "txtFrom";
		this._txtFrom.Size = new System.Drawing.Size(60, 23);
		this._txtFrom.TabIndex = 2;
		this._txtCourse.BackColor = System.Drawing.Color.White;
		this._txtCourse.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtCourse.ForeColor = System.Drawing.Color.Black;
		this._txtCourse.Location = new System.Drawing.Point(494, 20);
		this._txtCourse.MaxLength = 50;
		this._txtCourse.Name = "txtCourse";
		this._txtCourse.Size = new System.Drawing.Size(200, 23);
		this._txtCourse.TabIndex = 4;
		this._lblCourse.BackColor = System.Drawing.Color.Transparent;
		this._lblCourse.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCourse.ForeColor = System.Drawing.Color.Black;
		this._lblCourse.Location = new System.Drawing.Point(494, 1);
		this._lblCourse.Name = "lblCourse";
		this._lblCourse.Size = new System.Drawing.Size(200, 16);
		this._lblCourse.TabIndex = 123;
		this._lblCourse.Text = "Course";
		this._lblCourse.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblSchool.BackColor = System.Drawing.Color.Transparent;
		this._lblSchool.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSchool.ForeColor = System.Drawing.Color.Black;
		this._lblSchool.Location = new System.Drawing.Point(137, 1);
		this._lblSchool.Name = "lblSchool";
		this._lblSchool.Size = new System.Drawing.Size(220, 16);
		this._lblSchool.TabIndex = 121;
		this._lblSchool.Text = "School";
		this._lblSchool.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblLevel.BackColor = System.Drawing.Color.Transparent;
		this._lblLevel.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblLevel.Location = new System.Drawing.Point(1, 1);
		this._lblLevel.Name = "lblLevel";
		this._lblLevel.Size = new System.Drawing.Size(130, 16);
		this._lblLevel.TabIndex = 118;
		this._lblLevel.Text = "Level";
		this._lblLevel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._cmbLevel.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbLevel.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbLevel.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbLevel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbLevel.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbLevel.ForeColor = System.Drawing.Color.Black;
		this._cmbLevel.Items.AddRange(new object[5] { "0-Elementary", "1-High School", "2-Vocational", "3-College", "4-Post-Graduate" });
		this._cmbLevel.Location = new System.Drawing.Point(1, 20);
		this._cmbLevel.Name = "cmbLevel";
		this._cmbLevel.Size = new System.Drawing.Size(130, 23);
		this._cmbLevel.TabIndex = 0;
		this._tabEmployment.Controls.Add(this._pnlEmployment);
		this._tabEmployment.Location = new System.Drawing.Point(4, 22);
		this._tabEmployment.Name = "tabEmployment";
		this._tabEmployment.Padding = new System.Windows.Forms.Padding(3);
		this._tabEmployment.Size = new System.Drawing.Size(941, 253);
		this._tabEmployment.TabIndex = 1;
		this._tabEmployment.Text = "Employment Info";
		this._tabEmployment.UseVisualStyleBackColor = true;
		this._pnlEmployment.Controls.Add(this._txtCompanyAddress);
		this._pnlEmployment.Controls.Add(this._lblCompanyAddress);
		this._pnlEmployment.Controls.Add(this._txtPosition);
		this._pnlEmployment.Controls.Add(this._txtCompany);
		this._pnlEmployment.Controls.Add(this._grdPastEmployment);
		this._pnlEmployment.Controls.Add(this._lblInclusiveDate);
		this._pnlEmployment.Controls.Add(this._txtInclusiveDate);
		this._pnlEmployment.Controls.Add(this._txtReasonLeaving);
		this._pnlEmployment.Controls.Add(this._lblReasonLeaving);
		this._pnlEmployment.Controls.Add(this._lblPosition);
		this._pnlEmployment.Controls.Add(this._lblCompany);
		this._pnlEmployment.Location = new System.Drawing.Point(10, 10);
		this._pnlEmployment.Name = "pnlEmployment";
		this._pnlEmployment.Size = new System.Drawing.Size(906, 237);
		this._pnlEmployment.TabIndex = 0;
		this._txtCompanyAddress.BackColor = System.Drawing.Color.White;
		this._txtCompanyAddress.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtCompanyAddress.ForeColor = System.Drawing.Color.Black;
		this._txtCompanyAddress.Location = new System.Drawing.Point(207, 20);
		this._txtCompanyAddress.MaxLength = 50;
		this._txtCompanyAddress.Name = "txtCompanyAddress";
		this._txtCompanyAddress.Size = new System.Drawing.Size(150, 23);
		this._txtCompanyAddress.TabIndex = 1;
		this._lblCompanyAddress.BackColor = System.Drawing.Color.Transparent;
		this._lblCompanyAddress.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCompanyAddress.ForeColor = System.Drawing.Color.Black;
		this._lblCompanyAddress.Location = new System.Drawing.Point(207, 1);
		this._lblCompanyAddress.Name = "lblCompanyAddress";
		this._lblCompanyAddress.Size = new System.Drawing.Size(150, 16);
		this._lblCompanyAddress.TabIndex = 127;
		this._lblCompanyAddress.Text = "Address";
		this._lblCompanyAddress.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._txtPosition.BackColor = System.Drawing.Color.White;
		this._txtPosition.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtPosition.ForeColor = System.Drawing.Color.Black;
		this._txtPosition.Location = new System.Drawing.Point(363, 20);
		this._txtPosition.MaxLength = 50;
		this._txtPosition.Name = "txtPosition";
		this._txtPosition.Size = new System.Drawing.Size(150, 23);
		this._txtPosition.TabIndex = 2;
		this._txtCompany.BackColor = System.Drawing.Color.White;
		this._txtCompany.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtCompany.ForeColor = System.Drawing.Color.Black;
		this._txtCompany.Location = new System.Drawing.Point(1, 20);
		this._txtCompany.MaxLength = 50;
		this._txtCompany.Name = "txtCompany";
		this._txtCompany.Size = new System.Drawing.Size(200, 23);
		this._txtCompany.TabIndex = 0;
		this._grdPastEmployment.AllowUserToAddRows = false;
		this._grdPastEmployment.AllowUserToDeleteRows = false;
		dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle9.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle9.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.White;
		this._grdPastEmployment.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle9;
		this._grdPastEmployment.BackgroundColor = System.Drawing.Color.White;
		this._grdPastEmployment.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle10.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle10.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdPastEmployment.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
		this._grdPastEmployment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdPastEmployment.Columns.AddRange(this._colChildren, this._DataGridViewTextBoxColumn15, this._colDate, this._colEnd, this._colStart, this._colEmployeeCode);
		this._grdPastEmployment.DataMember = "Employee_Past_Employment";
		dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle11.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle11.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle11.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle11.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle11.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdPastEmployment.DefaultCellStyle = dataGridViewCellStyle11;
		this._grdPastEmployment.EnableHeadersVisualStyles = false;
		this._grdPastEmployment.GridColor = System.Drawing.Color.White;
		this._grdPastEmployment.Location = new System.Drawing.Point(1, 49);
		this._grdPastEmployment.Name = "grdPastEmployment";
		this._grdPastEmployment.ReadOnly = true;
		this._grdPastEmployment.RowHeadersVisible = false;
		dataGridViewCellStyle12.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle12.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle12.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle12.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle12.SelectionForeColor = System.Drawing.Color.White;
		this._grdPastEmployment.RowsDefaultCellStyle = dataGridViewCellStyle12;
		this._grdPastEmployment.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdPastEmployment.Size = new System.Drawing.Size(902, 185);
		this._grdPastEmployment.TabIndex = 5;
		this._grdPastEmployment.TabStop = false;
		this._colChildren.DataPropertyName = "company";
		this._colChildren.HeaderText = "COMPANY";
		this._colChildren.Name = "colChildren";
		this._colChildren.ReadOnly = true;
		this._colChildren.Width = 205;
		this._DataGridViewTextBoxColumn15.DataPropertyName = "address";
		this._DataGridViewTextBoxColumn15.HeaderText = "ADDRESS";
		this._DataGridViewTextBoxColumn15.Name = "DataGridViewTextBoxColumn15";
		this._DataGridViewTextBoxColumn15.ReadOnly = true;
		this._DataGridViewTextBoxColumn15.Width = 155;
		this._colDate.DataPropertyName = "position";
		dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle13.NullValue = null;
		this._colDate.DefaultCellStyle = dataGridViewCellStyle13;
		this._colDate.HeaderText = "POSITION";
		this._colDate.Name = "colDate";
		this._colDate.ReadOnly = true;
		this._colDate.Width = 155;
		this._colEnd.DataPropertyName = "inclusive_date";
		dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colEnd.DefaultCellStyle = dataGridViewCellStyle14;
		this._colEnd.HeaderText = "INCLUSIVE DATE";
		this._colEnd.Name = "colEnd";
		this._colEnd.ReadOnly = true;
		this._colEnd.Width = 155;
		this._colStart.DataPropertyName = "reason_leaving";
		dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle15.NullValue = null;
		this._colStart.DefaultCellStyle = dataGridViewCellStyle15;
		this._colStart.HeaderText = "REASON FOR LEAVING";
		this._colStart.Name = "colStart";
		this._colStart.ReadOnly = true;
		this._colStart.Width = 200;
		this._colEmployeeCode.DataPropertyName = "employee_code";
		this._colEmployeeCode.HeaderText = "CODE";
		this._colEmployeeCode.Name = "colEmployeeCode";
		this._colEmployeeCode.ReadOnly = true;
		this._colEmployeeCode.Visible = false;
		this._colEmployeeCode.Width = 5;
		this._lblInclusiveDate.BackColor = System.Drawing.Color.Transparent;
		this._lblInclusiveDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblInclusiveDate.ForeColor = System.Drawing.Color.Black;
		this._lblInclusiveDate.Location = new System.Drawing.Point(519, 1);
		this._lblInclusiveDate.Name = "lblInclusiveDate";
		this._lblInclusiveDate.Size = new System.Drawing.Size(150, 16);
		this._lblInclusiveDate.TabIndex = 125;
		this._lblInclusiveDate.Text = "Inclusive Date";
		this._lblInclusiveDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._txtInclusiveDate.BackColor = System.Drawing.Color.White;
		this._txtInclusiveDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtInclusiveDate.ForeColor = System.Drawing.Color.Black;
		this._txtInclusiveDate.Location = new System.Drawing.Point(519, 20);
		this._txtInclusiveDate.MaxLength = 50;
		this._txtInclusiveDate.Name = "txtInclusiveDate";
		this._txtInclusiveDate.Size = new System.Drawing.Size(150, 23);
		this._txtInclusiveDate.TabIndex = 3;
		this._txtReasonLeaving.BackColor = System.Drawing.Color.White;
		this._txtReasonLeaving.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtReasonLeaving.ForeColor = System.Drawing.Color.Black;
		this._txtReasonLeaving.Location = new System.Drawing.Point(675, 20);
		this._txtReasonLeaving.MaxLength = 50;
		this._txtReasonLeaving.Name = "txtReasonLeaving";
		this._txtReasonLeaving.Size = new System.Drawing.Size(200, 23);
		this._txtReasonLeaving.TabIndex = 4;
		this._lblReasonLeaving.BackColor = System.Drawing.Color.Transparent;
		this._lblReasonLeaving.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblReasonLeaving.ForeColor = System.Drawing.Color.Black;
		this._lblReasonLeaving.Location = new System.Drawing.Point(675, 1);
		this._lblReasonLeaving.Name = "lblReasonLeaving";
		this._lblReasonLeaving.Size = new System.Drawing.Size(200, 16);
		this._lblReasonLeaving.TabIndex = 123;
		this._lblReasonLeaving.Text = "Reason Leaving";
		this._lblReasonLeaving.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblPosition.BackColor = System.Drawing.Color.Transparent;
		this._lblPosition.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPosition.ForeColor = System.Drawing.Color.Black;
		this._lblPosition.Location = new System.Drawing.Point(363, 1);
		this._lblPosition.Name = "lblPosition";
		this._lblPosition.Size = new System.Drawing.Size(150, 16);
		this._lblPosition.TabIndex = 121;
		this._lblPosition.Text = "Position";
		this._lblPosition.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblCompany.BackColor = System.Drawing.Color.Transparent;
		this._lblCompany.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCompany.Location = new System.Drawing.Point(1, 1);
		this._lblCompany.Name = "lblCompany";
		this._lblCompany.Size = new System.Drawing.Size(200, 16);
		this._lblCompany.TabIndex = 118;
		this._lblCompany.Text = "Company";
		this._lblCompany.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._tabChildren.Controls.Add(this._pnlChildren);
		this._tabChildren.Location = new System.Drawing.Point(4, 22);
		this._tabChildren.Name = "tabChildren";
		this._tabChildren.Size = new System.Drawing.Size(941, 253);
		this._tabChildren.TabIndex = 4;
		this._tabChildren.Text = "Children";
		this._tabChildren.UseVisualStyleBackColor = true;
		this._pnlChildren.Controls.Add(this._dtpChildrenBirthdate);
		this._pnlChildren.Controls.Add(this._txtChildrenSchool);
		this._pnlChildren.Controls.Add(this._txtChildrenName);
		this._pnlChildren.Controls.Add(this._grdChildren);
		this._pnlChildren.Controls.Add(this._lblChildrenOccupation);
		this._pnlChildren.Controls.Add(this._txtChildrenOccupation);
		this._pnlChildren.Controls.Add(this._lblChildrenBirthdate);
		this._pnlChildren.Controls.Add(this._lblChildrenSchool);
		this._pnlChildren.Controls.Add(this._lblChildrenName);
		this._pnlChildren.Location = new System.Drawing.Point(10, 10);
		this._pnlChildren.Name = "pnlChildren";
		this._pnlChildren.Size = new System.Drawing.Size(766, 240);
		this._pnlChildren.TabIndex = 0;
		this._dtpChildrenBirthdate.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpChildrenBirthdate.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpChildrenBirthdate.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpChildrenBirthdate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpChildrenBirthdate.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpChildrenBirthdate.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpChildrenBirthdate.CustomFormat = "MM/dd/yyyy";
		this._dtpChildrenBirthdate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpChildrenBirthdate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpChildrenBirthdate.Location = new System.Drawing.Point(207, 20);
		this._dtpChildrenBirthdate.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
		this._dtpChildrenBirthdate.Name = "dtpChildrenBirthdate";
		this._dtpChildrenBirthdate.Size = new System.Drawing.Size(95, 23);
		this._dtpChildrenBirthdate.TabIndex = 1;
		this._txtChildrenSchool.BackColor = System.Drawing.Color.White;
		this._txtChildrenSchool.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtChildrenSchool.ForeColor = System.Drawing.Color.Black;
		this._txtChildrenSchool.Location = new System.Drawing.Point(308, 20);
		this._txtChildrenSchool.MaxLength = 50;
		this._txtChildrenSchool.Name = "txtChildrenSchool";
		this._txtChildrenSchool.Size = new System.Drawing.Size(200, 23);
		this._txtChildrenSchool.TabIndex = 2;
		this._txtChildrenName.BackColor = System.Drawing.Color.White;
		this._txtChildrenName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtChildrenName.ForeColor = System.Drawing.Color.Black;
		this._txtChildrenName.Location = new System.Drawing.Point(1, 20);
		this._txtChildrenName.MaxLength = 50;
		this._txtChildrenName.Name = "txtChildrenName";
		this._txtChildrenName.Size = new System.Drawing.Size(200, 23);
		this._txtChildrenName.TabIndex = 0;
		this._grdChildren.AllowUserToAddRows = false;
		this._grdChildren.AllowUserToDeleteRows = false;
		dataGridViewCellStyle16.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle16.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle16.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle16.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle16.SelectionForeColor = System.Drawing.Color.White;
		this._grdChildren.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle16;
		this._grdChildren.BackgroundColor = System.Drawing.Color.White;
		this._grdChildren.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle17.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle17.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle17.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle17.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle17.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdChildren.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle17;
		this._grdChildren.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdChildren.Columns.AddRange(this._DataGridViewTextBoxColumn11, this._DataGridViewTextBoxColumn14, this._DataGridViewTextBoxColumn12, this._DataGridViewTextBoxColumn13, this._DataGridViewTextBoxColumn16);
		this._grdChildren.DataMember = "Employee_Child";
		dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle18.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle18.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle18.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle18.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle18.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle18.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdChildren.DefaultCellStyle = dataGridViewCellStyle18;
		this._grdChildren.EnableHeadersVisualStyles = false;
		this._grdChildren.GridColor = System.Drawing.Color.White;
		this._grdChildren.Location = new System.Drawing.Point(1, 49);
		this._grdChildren.Name = "grdChildren";
		this._grdChildren.ReadOnly = true;
		this._grdChildren.RowHeadersVisible = false;
		dataGridViewCellStyle19.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle19.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle19.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle19.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle19.SelectionForeColor = System.Drawing.Color.White;
		this._grdChildren.RowsDefaultCellStyle = dataGridViewCellStyle19;
		this._grdChildren.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdChildren.Size = new System.Drawing.Size(752, 188);
		this._grdChildren.TabIndex = 4;
		this._grdChildren.TabStop = false;
		this._DataGridViewTextBoxColumn11.DataPropertyName = "children";
		this._DataGridViewTextBoxColumn11.HeaderText = "NAME";
		this._DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11";
		this._DataGridViewTextBoxColumn11.ReadOnly = true;
		this._DataGridViewTextBoxColumn11.Width = 205;
		this._DataGridViewTextBoxColumn14.DataPropertyName = "birthdate";
		dataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle20.Format = "d";
		dataGridViewCellStyle20.NullValue = null;
		this._DataGridViewTextBoxColumn14.DefaultCellStyle = dataGridViewCellStyle20;
		this._DataGridViewTextBoxColumn14.HeaderText = "BIRTHDATE";
		this._DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14";
		this._DataGridViewTextBoxColumn14.ReadOnly = true;
		this._DataGridViewTextBoxColumn14.Width = 105;
		this._DataGridViewTextBoxColumn12.DataPropertyName = "school";
		dataGridViewCellStyle21.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle21.NullValue = null;
		this._DataGridViewTextBoxColumn12.DefaultCellStyle = dataGridViewCellStyle21;
		this._DataGridViewTextBoxColumn12.HeaderText = "EMPLOYER/SCHOOL";
		this._DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12";
		this._DataGridViewTextBoxColumn12.ReadOnly = true;
		this._DataGridViewTextBoxColumn12.Width = 205;
		this._DataGridViewTextBoxColumn13.DataPropertyName = "occupation";
		dataGridViewCellStyle22.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._DataGridViewTextBoxColumn13.DefaultCellStyle = dataGridViewCellStyle22;
		this._DataGridViewTextBoxColumn13.HeaderText = "OCCUPATION";
		this._DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13";
		this._DataGridViewTextBoxColumn13.ReadOnly = true;
		this._DataGridViewTextBoxColumn13.Width = 205;
		this._DataGridViewTextBoxColumn16.DataPropertyName = "employee_code";
		this._DataGridViewTextBoxColumn16.HeaderText = "CODE";
		this._DataGridViewTextBoxColumn16.Name = "DataGridViewTextBoxColumn16";
		this._DataGridViewTextBoxColumn16.ReadOnly = true;
		this._DataGridViewTextBoxColumn16.Visible = false;
		this._DataGridViewTextBoxColumn16.Width = 5;
		this._lblChildrenOccupation.BackColor = System.Drawing.Color.Transparent;
		this._lblChildrenOccupation.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblChildrenOccupation.ForeColor = System.Drawing.Color.Black;
		this._lblChildrenOccupation.Location = new System.Drawing.Point(514, 1);
		this._lblChildrenOccupation.Name = "lblChildrenOccupation";
		this._lblChildrenOccupation.Size = new System.Drawing.Size(200, 16);
		this._lblChildrenOccupation.TabIndex = 125;
		this._lblChildrenOccupation.Text = "Occupation";
		this._lblChildrenOccupation.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._txtChildrenOccupation.BackColor = System.Drawing.Color.White;
		this._txtChildrenOccupation.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtChildrenOccupation.ForeColor = System.Drawing.Color.Black;
		this._txtChildrenOccupation.Location = new System.Drawing.Point(514, 20);
		this._txtChildrenOccupation.MaxLength = 50;
		this._txtChildrenOccupation.Name = "txtChildrenOccupation";
		this._txtChildrenOccupation.Size = new System.Drawing.Size(200, 23);
		this._txtChildrenOccupation.TabIndex = 3;
		this._lblChildrenBirthdate.BackColor = System.Drawing.Color.Transparent;
		this._lblChildrenBirthdate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblChildrenBirthdate.ForeColor = System.Drawing.Color.Black;
		this._lblChildrenBirthdate.Location = new System.Drawing.Point(207, 1);
		this._lblChildrenBirthdate.Name = "lblChildrenBirthdate";
		this._lblChildrenBirthdate.Size = new System.Drawing.Size(95, 16);
		this._lblChildrenBirthdate.TabIndex = 123;
		this._lblChildrenBirthdate.Text = "Birthdate";
		this._lblChildrenBirthdate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblChildrenSchool.BackColor = System.Drawing.Color.Transparent;
		this._lblChildrenSchool.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblChildrenSchool.ForeColor = System.Drawing.Color.Black;
		this._lblChildrenSchool.Location = new System.Drawing.Point(308, 1);
		this._lblChildrenSchool.Name = "lblChildrenSchool";
		this._lblChildrenSchool.Size = new System.Drawing.Size(200, 16);
		this._lblChildrenSchool.TabIndex = 121;
		this._lblChildrenSchool.Text = "Employer/School";
		this._lblChildrenSchool.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblChildrenName.BackColor = System.Drawing.Color.Transparent;
		this._lblChildrenName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblChildrenName.Location = new System.Drawing.Point(1, 1);
		this._lblChildrenName.Name = "lblChildrenName";
		this._lblChildrenName.Size = new System.Drawing.Size(200, 16);
		this._lblChildrenName.TabIndex = 118;
		this._lblChildrenName.Text = "Name";
		this._lblChildrenName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._tabNextKin.Controls.Add(this._pnlNextKin);
		this._tabNextKin.Location = new System.Drawing.Point(4, 22);
		this._tabNextKin.Name = "tabNextKin";
		this._tabNextKin.Size = new System.Drawing.Size(941, 253);
		this._tabNextKin.TabIndex = 6;
		this._tabNextKin.Text = "Next of Kin";
		this._tabNextKin.UseVisualStyleBackColor = true;
		this._pnlNextKin.Controls.Add(this._dtpNextKin);
		this._pnlNextKin.Controls.Add(this._txtNextSchool);
		this._pnlNextKin.Controls.Add(this._txtNextKin);
		this._pnlNextKin.Controls.Add(this._grdNextKin);
		this._pnlNextKin.Controls.Add(this._lblNextOccupation);
		this._pnlNextKin.Controls.Add(this._txtNextOccupation);
		this._pnlNextKin.Controls.Add(this._lblNextBirthdate);
		this._pnlNextKin.Controls.Add(this._lblNextSchool);
		this._pnlNextKin.Controls.Add(this._lblNextName);
		this._pnlNextKin.Controls.Add(this._lblRelation);
		this._pnlNextKin.Controls.Add(this._cmbRelation);
		this._pnlNextKin.Location = new System.Drawing.Point(10, 10);
		this._pnlNextKin.Name = "pnlNextKin";
		this._pnlNextKin.Size = new System.Drawing.Size(928, 240);
		this._pnlNextKin.TabIndex = 1;
		this._dtpNextKin.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpNextKin.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpNextKin.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpNextKin.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpNextKin.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpNextKin.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpNextKin.CustomFormat = "MM/dd/yyyy";
		this._dtpNextKin.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpNextKin.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpNextKin.Location = new System.Drawing.Point(345, 20);
		this._dtpNextKin.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
		this._dtpNextKin.Name = "dtpNextKin";
		this._dtpNextKin.Size = new System.Drawing.Size(95, 23);
		this._dtpNextKin.TabIndex = 2;
		this._txtNextSchool.BackColor = System.Drawing.Color.White;
		this._txtNextSchool.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNextSchool.ForeColor = System.Drawing.Color.Black;
		this._txtNextSchool.Location = new System.Drawing.Point(446, 20);
		this._txtNextSchool.MaxLength = 50;
		this._txtNextSchool.Name = "txtNextSchool";
		this._txtNextSchool.Size = new System.Drawing.Size(200, 23);
		this._txtNextSchool.TabIndex = 3;
		this._txtNextKin.BackColor = System.Drawing.Color.White;
		this._txtNextKin.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNextKin.ForeColor = System.Drawing.Color.Black;
		this._txtNextKin.Location = new System.Drawing.Point(1, 20);
		this._txtNextKin.MaxLength = 50;
		this._txtNextKin.Name = "txtNextKin";
		this._txtNextKin.Size = new System.Drawing.Size(200, 23);
		this._txtNextKin.TabIndex = 0;
		this._grdNextKin.AllowUserToAddRows = false;
		this._grdNextKin.AllowUserToDeleteRows = false;
		dataGridViewCellStyle23.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle23.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle23.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle23.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle23.SelectionForeColor = System.Drawing.Color.White;
		this._grdNextKin.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle23;
		this._grdNextKin.BackgroundColor = System.Drawing.Color.White;
		this._grdNextKin.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle24.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle24.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle24.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle24.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle24.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle24.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle24.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdNextKin.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle24;
		this._grdNextKin.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdNextKin.Columns.AddRange(this._DataGridViewTextBoxColumn20, this._Column6, this._DataGridViewTextBoxColumn22, this._DataGridViewTextBoxColumn23, this._DataGridViewTextBoxColumn24, this._DataGridViewTextBoxColumn25);
		this._grdNextKin.DataMember = "Employee_Next_Kin";
		dataGridViewCellStyle25.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle25.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle25.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle25.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle25.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle25.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle25.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdNextKin.DefaultCellStyle = dataGridViewCellStyle25;
		this._grdNextKin.EnableHeadersVisualStyles = false;
		this._grdNextKin.GridColor = System.Drawing.Color.White;
		this._grdNextKin.Location = new System.Drawing.Point(1, 49);
		this._grdNextKin.Name = "grdNextKin";
		this._grdNextKin.ReadOnly = true;
		this._grdNextKin.RowHeadersVisible = false;
		dataGridViewCellStyle26.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle26.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle26.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle26.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle26.SelectionForeColor = System.Drawing.Color.White;
		this._grdNextKin.RowsDefaultCellStyle = dataGridViewCellStyle26;
		this._grdNextKin.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdNextKin.Size = new System.Drawing.Size(908, 188);
		this._grdNextKin.TabIndex = 5;
		this._grdNextKin.TabStop = false;
		this._DataGridViewTextBoxColumn20.DataPropertyName = "next_kin";
		this._DataGridViewTextBoxColumn20.HeaderText = "NAME";
		this._DataGridViewTextBoxColumn20.Name = "DataGridViewTextBoxColumn20";
		this._DataGridViewTextBoxColumn20.ReadOnly = true;
		this._DataGridViewTextBoxColumn20.Width = 205;
		this._Column6.DataPropertyName = "relation";
		this._Column6.HeaderText = "RELATION";
		this._Column6.Name = "Column6";
		this._Column6.ReadOnly = true;
		this._Column6.Width = 155;
		this._DataGridViewTextBoxColumn22.DataPropertyName = "birthdate";
		dataGridViewCellStyle27.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle27.Format = "d";
		dataGridViewCellStyle27.NullValue = null;
		this._DataGridViewTextBoxColumn22.DefaultCellStyle = dataGridViewCellStyle27;
		this._DataGridViewTextBoxColumn22.HeaderText = "BIRTHDATE";
		this._DataGridViewTextBoxColumn22.Name = "DataGridViewTextBoxColumn22";
		this._DataGridViewTextBoxColumn22.ReadOnly = true;
		this._DataGridViewTextBoxColumn22.Width = 105;
		this._DataGridViewTextBoxColumn23.DataPropertyName = "school";
		dataGridViewCellStyle28.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle28.NullValue = null;
		this._DataGridViewTextBoxColumn23.DefaultCellStyle = dataGridViewCellStyle28;
		this._DataGridViewTextBoxColumn23.HeaderText = "EMPLOYER/SCHOOL";
		this._DataGridViewTextBoxColumn23.Name = "DataGridViewTextBoxColumn23";
		this._DataGridViewTextBoxColumn23.ReadOnly = true;
		this._DataGridViewTextBoxColumn23.Width = 205;
		this._DataGridViewTextBoxColumn24.DataPropertyName = "occupation";
		dataGridViewCellStyle29.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._DataGridViewTextBoxColumn24.DefaultCellStyle = dataGridViewCellStyle29;
		this._DataGridViewTextBoxColumn24.HeaderText = "OCCUPATION";
		this._DataGridViewTextBoxColumn24.Name = "DataGridViewTextBoxColumn24";
		this._DataGridViewTextBoxColumn24.ReadOnly = true;
		this._DataGridViewTextBoxColumn24.Width = 205;
		this._DataGridViewTextBoxColumn25.DataPropertyName = "employee_code";
		this._DataGridViewTextBoxColumn25.HeaderText = "CODE";
		this._DataGridViewTextBoxColumn25.Name = "DataGridViewTextBoxColumn25";
		this._DataGridViewTextBoxColumn25.ReadOnly = true;
		this._DataGridViewTextBoxColumn25.Visible = false;
		this._DataGridViewTextBoxColumn25.Width = 5;
		this._lblNextOccupation.BackColor = System.Drawing.Color.Transparent;
		this._lblNextOccupation.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNextOccupation.ForeColor = System.Drawing.Color.Black;
		this._lblNextOccupation.Location = new System.Drawing.Point(652, 1);
		this._lblNextOccupation.Name = "lblNextOccupation";
		this._lblNextOccupation.Size = new System.Drawing.Size(200, 16);
		this._lblNextOccupation.TabIndex = 125;
		this._lblNextOccupation.Text = "Occupation";
		this._lblNextOccupation.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._txtNextOccupation.BackColor = System.Drawing.Color.White;
		this._txtNextOccupation.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNextOccupation.ForeColor = System.Drawing.Color.Black;
		this._txtNextOccupation.Location = new System.Drawing.Point(652, 20);
		this._txtNextOccupation.MaxLength = 50;
		this._txtNextOccupation.Name = "txtNextOccupation";
		this._txtNextOccupation.Size = new System.Drawing.Size(200, 23);
		this._txtNextOccupation.TabIndex = 4;
		this._lblNextBirthdate.BackColor = System.Drawing.Color.Transparent;
		this._lblNextBirthdate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNextBirthdate.ForeColor = System.Drawing.Color.Black;
		this._lblNextBirthdate.Location = new System.Drawing.Point(345, 1);
		this._lblNextBirthdate.Name = "lblNextBirthdate";
		this._lblNextBirthdate.Size = new System.Drawing.Size(95, 16);
		this._lblNextBirthdate.TabIndex = 123;
		this._lblNextBirthdate.Text = "Birthdate";
		this._lblNextBirthdate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblNextSchool.BackColor = System.Drawing.Color.Transparent;
		this._lblNextSchool.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNextSchool.ForeColor = System.Drawing.Color.Black;
		this._lblNextSchool.Location = new System.Drawing.Point(446, 1);
		this._lblNextSchool.Name = "lblNextSchool";
		this._lblNextSchool.Size = new System.Drawing.Size(200, 16);
		this._lblNextSchool.TabIndex = 121;
		this._lblNextSchool.Text = "Employer/School";
		this._lblNextSchool.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblNextName.BackColor = System.Drawing.Color.Transparent;
		this._lblNextName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNextName.Location = new System.Drawing.Point(1, 1);
		this._lblNextName.Name = "lblNextName";
		this._lblNextName.Size = new System.Drawing.Size(200, 16);
		this._lblNextName.TabIndex = 118;
		this._lblNextName.Text = "Name";
		this._lblNextName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblRelation.BackColor = System.Drawing.Color.Transparent;
		this._lblRelation.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblRelation.Location = new System.Drawing.Point(207, 1);
		this._lblRelation.Name = "lblRelation";
		this._lblRelation.Size = new System.Drawing.Size(130, 16);
		this._lblRelation.TabIndex = 127;
		this._lblRelation.Text = "Relation";
		this._lblRelation.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._cmbRelation.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbRelation.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbRelation.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbRelation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbRelation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbRelation.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbRelation.ForeColor = System.Drawing.Color.Black;
		this._cmbRelation.Items.AddRange(new object[5] { "Sibling", "Aunt/Uncle", "Niece/Nephew", "Grandparent", "Grandchildrren" });
		this._cmbRelation.Location = new System.Drawing.Point(207, 20);
		this._cmbRelation.Name = "cmbRelation";
		this._cmbRelation.Size = new System.Drawing.Size(130, 23);
		this._cmbRelation.TabIndex = 1;
		this._tabID.Controls.Add(this._pnlOtherID);
		this._tabID.Location = new System.Drawing.Point(4, 22);
		this._tabID.Name = "tabID";
		this._tabID.Size = new System.Drawing.Size(941, 253);
		this._tabID.TabIndex = 5;
		this._tabID.Text = "Other ID";
		this._tabID.UseVisualStyleBackColor = true;
		this._pnlOtherID.Controls.Add(this._lblIDType);
		this._pnlOtherID.Controls.Add(this._cmbType);
		this._pnlOtherID.Controls.Add(this._dtpExpiry);
		this._pnlOtherID.Controls.Add(this._lblExpiry);
		this._pnlOtherID.Controls.Add(this._dtpIssue);
		this._pnlOtherID.Controls.Add(this._txtNumber);
		this._pnlOtherID.Controls.Add(this._grdOtherID);
		this._pnlOtherID.Controls.Add(this._lblRemark);
		this._pnlOtherID.Controls.Add(this._txtRemark);
		this._pnlOtherID.Controls.Add(this._lblIssue);
		this._pnlOtherID.Controls.Add(this._lblNumber);
		this._pnlOtherID.Location = new System.Drawing.Point(10, 10);
		this._pnlOtherID.Name = "pnlOtherID";
		this._pnlOtherID.Size = new System.Drawing.Size(799, 240);
		this._pnlOtherID.TabIndex = 1;
		this._lblIDType.BackColor = System.Drawing.Color.Transparent;
		this._lblIDType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblIDType.Location = new System.Drawing.Point(0, 1);
		this._lblIDType.Name = "lblIDType";
		this._lblIDType.Size = new System.Drawing.Size(130, 16);
		this._lblIDType.TabIndex = 129;
		this._lblIDType.Text = "ID Type";
		this._lblIDType.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._cmbType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbType.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbType.ForeColor = System.Drawing.Color.Black;
		this._cmbType.Items.AddRange(new object[3] { "Driver`s License", "Passport", "PIC" });
		this._cmbType.Location = new System.Drawing.Point(0, 20);
		this._cmbType.Name = "cmbType";
		this._cmbType.Size = new System.Drawing.Size(130, 23);
		this._cmbType.TabIndex = 0;
		this._dtpExpiry.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpExpiry.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpExpiry.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpExpiry.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpExpiry.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpExpiry.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpExpiry.CustomFormat = "MM/dd/yyyy";
		this._dtpExpiry.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpExpiry.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpExpiry.Location = new System.Drawing.Point(443, 20);
		this._dtpExpiry.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
		this._dtpExpiry.Name = "dtpExpiry";
		this._dtpExpiry.Size = new System.Drawing.Size(95, 23);
		this._dtpExpiry.TabIndex = 3;
		this._lblExpiry.BackColor = System.Drawing.Color.Transparent;
		this._lblExpiry.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblExpiry.ForeColor = System.Drawing.Color.Black;
		this._lblExpiry.Location = new System.Drawing.Point(443, 1);
		this._lblExpiry.Name = "lblExpiry";
		this._lblExpiry.Size = new System.Drawing.Size(95, 16);
		this._lblExpiry.TabIndex = 127;
		this._lblExpiry.Text = "Expiry Date";
		this._lblExpiry.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._dtpIssue.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpIssue.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpIssue.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpIssue.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpIssue.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpIssue.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpIssue.CustomFormat = "MM/dd/yyyy";
		this._dtpIssue.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpIssue.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpIssue.Location = new System.Drawing.Point(342, 20);
		this._dtpIssue.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
		this._dtpIssue.Name = "dtpIssue";
		this._dtpIssue.Size = new System.Drawing.Size(95, 23);
		this._dtpIssue.TabIndex = 2;
		this._txtNumber.BackColor = System.Drawing.Color.White;
		this._txtNumber.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNumber.ForeColor = System.Drawing.Color.Black;
		this._txtNumber.Location = new System.Drawing.Point(136, 20);
		this._txtNumber.MaxLength = 50;
		this._txtNumber.Name = "txtNumber";
		this._txtNumber.Size = new System.Drawing.Size(200, 23);
		this._txtNumber.TabIndex = 1;
		this._grdOtherID.AllowUserToAddRows = false;
		this._grdOtherID.AllowUserToDeleteRows = false;
		dataGridViewCellStyle30.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle30.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle30.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle30.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle30.SelectionForeColor = System.Drawing.Color.White;
		this._grdOtherID.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle30;
		this._grdOtherID.BackgroundColor = System.Drawing.Color.White;
		this._grdOtherID.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle31.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle31.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle31.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle31.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle31.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle31.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle31.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdOtherID.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle31;
		this._grdOtherID.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdOtherID.Columns.AddRange(this._Column4, this._DataGridViewTextBoxColumn17, this._DataGridViewTextBoxColumn18, this._Column5, this._DataGridViewTextBoxColumn19, this._DataGridViewTextBoxColumn21);
		this._grdOtherID.DataMember = "Employee_Other_ID";
		dataGridViewCellStyle32.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle32.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle32.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle32.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle32.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle32.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle32.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdOtherID.DefaultCellStyle = dataGridViewCellStyle32;
		this._grdOtherID.EnableHeadersVisualStyles = false;
		this._grdOtherID.GridColor = System.Drawing.Color.White;
		this._grdOtherID.Location = new System.Drawing.Point(1, 49);
		this._grdOtherID.Name = "grdOtherID";
		this._grdOtherID.ReadOnly = true;
		this._grdOtherID.RowHeadersVisible = false;
		dataGridViewCellStyle33.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle33.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle33.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle33.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle33.SelectionForeColor = System.Drawing.Color.White;
		this._grdOtherID.RowsDefaultCellStyle = dataGridViewCellStyle33;
		this._grdOtherID.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdOtherID.Size = new System.Drawing.Size(785, 188);
		this._grdOtherID.TabIndex = 5;
		this._grdOtherID.TabStop = false;
		this._Column4.DataPropertyName = "type";
		dataGridViewCellStyle34.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._Column4.DefaultCellStyle = dataGridViewCellStyle34;
		this._Column4.HeaderText = "TYPE";
		this._Column4.Name = "Column4";
		this._Column4.ReadOnly = true;
		this._Column4.Width = 135;
		this._DataGridViewTextBoxColumn17.DataPropertyName = "number";
		this._DataGridViewTextBoxColumn17.HeaderText = "NUMBER";
		this._DataGridViewTextBoxColumn17.Name = "DataGridViewTextBoxColumn17";
		this._DataGridViewTextBoxColumn17.ReadOnly = true;
		this._DataGridViewTextBoxColumn17.Width = 205;
		this._DataGridViewTextBoxColumn18.DataPropertyName = "issue_date";
		dataGridViewCellStyle35.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle35.Format = "d";
		dataGridViewCellStyle35.NullValue = null;
		this._DataGridViewTextBoxColumn18.DefaultCellStyle = dataGridViewCellStyle35;
		this._DataGridViewTextBoxColumn18.HeaderText = "ISSUE DATE";
		this._DataGridViewTextBoxColumn18.Name = "DataGridViewTextBoxColumn18";
		this._DataGridViewTextBoxColumn18.ReadOnly = true;
		this._DataGridViewTextBoxColumn18.Width = 105;
		this._Column5.DataPropertyName = "expiry_date";
		dataGridViewCellStyle36.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle36.Format = "d";
		dataGridViewCellStyle36.NullValue = null;
		this._Column5.DefaultCellStyle = dataGridViewCellStyle36;
		this._Column5.HeaderText = "EXPIRTY DATE";
		this._Column5.Name = "Column5";
		this._Column5.ReadOnly = true;
		this._DataGridViewTextBoxColumn19.DataPropertyName = "remark";
		dataGridViewCellStyle37.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle37.NullValue = null;
		this._DataGridViewTextBoxColumn19.DefaultCellStyle = dataGridViewCellStyle37;
		this._DataGridViewTextBoxColumn19.HeaderText = "REMARKS";
		this._DataGridViewTextBoxColumn19.Name = "DataGridViewTextBoxColumn19";
		this._DataGridViewTextBoxColumn19.ReadOnly = true;
		this._DataGridViewTextBoxColumn19.Width = 205;
		this._DataGridViewTextBoxColumn21.DataPropertyName = "employee_code";
		this._DataGridViewTextBoxColumn21.HeaderText = "CODE";
		this._DataGridViewTextBoxColumn21.Name = "DataGridViewTextBoxColumn21";
		this._DataGridViewTextBoxColumn21.ReadOnly = true;
		this._DataGridViewTextBoxColumn21.Visible = false;
		this._DataGridViewTextBoxColumn21.Width = 5;
		this._lblRemark.BackColor = System.Drawing.Color.Transparent;
		this._lblRemark.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblRemark.ForeColor = System.Drawing.Color.Black;
		this._lblRemark.Location = new System.Drawing.Point(544, 1);
		this._lblRemark.Name = "lblRemark";
		this._lblRemark.Size = new System.Drawing.Size(200, 16);
		this._lblRemark.TabIndex = 125;
		this._lblRemark.Text = "Remarks";
		this._lblRemark.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._txtRemark.BackColor = System.Drawing.Color.White;
		this._txtRemark.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtRemark.ForeColor = System.Drawing.Color.Black;
		this._txtRemark.Location = new System.Drawing.Point(544, 20);
		this._txtRemark.MaxLength = 50;
		this._txtRemark.Name = "txtRemark";
		this._txtRemark.Size = new System.Drawing.Size(200, 23);
		this._txtRemark.TabIndex = 4;
		this._lblIssue.BackColor = System.Drawing.Color.Transparent;
		this._lblIssue.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblIssue.ForeColor = System.Drawing.Color.Black;
		this._lblIssue.Location = new System.Drawing.Point(342, 1);
		this._lblIssue.Name = "lblIssue";
		this._lblIssue.Size = new System.Drawing.Size(95, 16);
		this._lblIssue.TabIndex = 123;
		this._lblIssue.Text = "Issue Date";
		this._lblIssue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblNumber.BackColor = System.Drawing.Color.Transparent;
		this._lblNumber.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNumber.Location = new System.Drawing.Point(136, 1);
		this._lblNumber.Name = "lblNumber";
		this._lblNumber.Size = new System.Drawing.Size(200, 16);
		this._lblNumber.TabIndex = 118;
		this._lblNumber.Text = "ID Number";
		this._lblNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._tabCharacterReference.Controls.Add(this._pnlCharacterReference);
		this._tabCharacterReference.Location = new System.Drawing.Point(4, 22);
		this._tabCharacterReference.Name = "tabCharacterReference";
		this._tabCharacterReference.Size = new System.Drawing.Size(941, 253);
		this._tabCharacterReference.TabIndex = 2;
		this._tabCharacterReference.Text = "Character Reference";
		this._tabCharacterReference.UseVisualStyleBackColor = true;
		this._pnlCharacterReference.Controls.Add(this._cmbContacted);
		this._pnlCharacterReference.Controls.Add(this._lblContacted);
		this._pnlCharacterReference.Controls.Add(this._txtCharacterCompany);
		this._pnlCharacterReference.Controls.Add(this._txtCharacterName);
		this._pnlCharacterReference.Controls.Add(this._grdCharacter);
		this._pnlCharacterReference.Controls.Add(this._lblCharacterPosition);
		this._pnlCharacterReference.Controls.Add(this._txtCharacterPosition);
		this._pnlCharacterReference.Controls.Add(this._txtCharacterRelation);
		this._pnlCharacterReference.Controls.Add(this._lblChracterRelation);
		this._pnlCharacterReference.Controls.Add(this._lblCharacterCompany);
		this._pnlCharacterReference.Controls.Add(this._lblCharacterName);
		this._pnlCharacterReference.Location = new System.Drawing.Point(10, 10);
		this._pnlCharacterReference.Name = "pnlCharacterReference";
		this._pnlCharacterReference.Size = new System.Drawing.Size(810, 240);
		this._pnlCharacterReference.TabIndex = 0;
		this._cmbContacted.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbContacted.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbContacted.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbContacted.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbContacted.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbContacted.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbContacted.ForeColor = System.Drawing.Color.Black;
		this._cmbContacted.Items.AddRange(new object[2] { "No", "Yes" });
		this._cmbContacted.Location = new System.Drawing.Point(684, 20);
		this._cmbContacted.Name = "cmbContacted";
		this._cmbContacted.Size = new System.Drawing.Size(80, 23);
		this._cmbContacted.TabIndex = 4;
		this._lblContacted.BackColor = System.Drawing.Color.Transparent;
		this._lblContacted.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblContacted.ForeColor = System.Drawing.Color.Black;
		this._lblContacted.Location = new System.Drawing.Point(685, 1);
		this._lblContacted.Name = "lblContacted";
		this._lblContacted.Size = new System.Drawing.Size(79, 16);
		this._lblContacted.TabIndex = 396;
		this._lblContacted.Text = "Contacted";
		this._lblContacted.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._txtCharacterCompany.BackColor = System.Drawing.Color.White;
		this._txtCharacterCompany.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtCharacterCompany.ForeColor = System.Drawing.Color.Black;
		this._txtCharacterCompany.Location = new System.Drawing.Point(206, 20);
		this._txtCharacterCompany.MaxLength = 50;
		this._txtCharacterCompany.Name = "txtCharacterCompany";
		this._txtCharacterCompany.Size = new System.Drawing.Size(200, 23);
		this._txtCharacterCompany.TabIndex = 1;
		this._txtCharacterName.BackColor = System.Drawing.Color.White;
		this._txtCharacterName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtCharacterName.ForeColor = System.Drawing.Color.Black;
		this._txtCharacterName.Location = new System.Drawing.Point(1, 20);
		this._txtCharacterName.MaxLength = 50;
		this._txtCharacterName.Name = "txtCharacterName";
		this._txtCharacterName.Size = new System.Drawing.Size(200, 23);
		this._txtCharacterName.TabIndex = 0;
		this._grdCharacter.AllowUserToAddRows = false;
		this._grdCharacter.AllowUserToDeleteRows = false;
		dataGridViewCellStyle38.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle38.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle38.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle38.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle38.SelectionForeColor = System.Drawing.Color.White;
		this._grdCharacter.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle38;
		this._grdCharacter.BackgroundColor = System.Drawing.Color.White;
		this._grdCharacter.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle39.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle39.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle39.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle39.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle39.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle39.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle39.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdCharacter.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle39;
		this._grdCharacter.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdCharacter.Columns.AddRange(this._DataGridViewTextBoxColumn6, this._DataGridViewTextBoxColumn7, this._DataGridViewTextBoxColumn8, this._DataGridViewTextBoxColumn9, this._Column1, this._DataGridViewTextBoxColumn10);
		this._grdCharacter.DataMember = "Employee_Character";
		dataGridViewCellStyle40.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle40.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle40.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle40.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle40.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle40.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle40.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdCharacter.DefaultCellStyle = dataGridViewCellStyle40;
		this._grdCharacter.EnableHeadersVisualStyles = false;
		this._grdCharacter.GridColor = System.Drawing.Color.White;
		this._grdCharacter.Location = new System.Drawing.Point(1, 49);
		this._grdCharacter.Name = "grdCharacter";
		this._grdCharacter.ReadOnly = true;
		this._grdCharacter.RowHeadersVisible = false;
		dataGridViewCellStyle41.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle41.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle41.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle41.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle41.SelectionForeColor = System.Drawing.Color.White;
		this._grdCharacter.RowsDefaultCellStyle = dataGridViewCellStyle41;
		this._grdCharacter.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdCharacter.Size = new System.Drawing.Size(798, 188);
		this._grdCharacter.TabIndex = 393;
		this._grdCharacter.TabStop = false;
		this._DataGridViewTextBoxColumn6.DataPropertyName = "name";
		this._DataGridViewTextBoxColumn6.HeaderText = "NAME";
		this._DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6";
		this._DataGridViewTextBoxColumn6.ReadOnly = true;
		this._DataGridViewTextBoxColumn6.Width = 205;
		this._DataGridViewTextBoxColumn7.DataPropertyName = "company";
		dataGridViewCellStyle42.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle42.NullValue = null;
		this._DataGridViewTextBoxColumn7.DefaultCellStyle = dataGridViewCellStyle42;
		this._DataGridViewTextBoxColumn7.HeaderText = "COMPANY";
		this._DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7";
		this._DataGridViewTextBoxColumn7.ReadOnly = true;
		this._DataGridViewTextBoxColumn7.Width = 205;
		this._DataGridViewTextBoxColumn8.DataPropertyName = "position";
		dataGridViewCellStyle43.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._DataGridViewTextBoxColumn8.DefaultCellStyle = dataGridViewCellStyle43;
		this._DataGridViewTextBoxColumn8.HeaderText = "POSITION";
		this._DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8";
		this._DataGridViewTextBoxColumn8.ReadOnly = true;
		this._DataGridViewTextBoxColumn8.Width = 135;
		this._DataGridViewTextBoxColumn9.DataPropertyName = "relation";
		dataGridViewCellStyle44.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle44.NullValue = null;
		this._DataGridViewTextBoxColumn9.DefaultCellStyle = dataGridViewCellStyle44;
		this._DataGridViewTextBoxColumn9.HeaderText = "RELATION";
		this._DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9";
		this._DataGridViewTextBoxColumn9.ReadOnly = true;
		this._DataGridViewTextBoxColumn9.Width = 135;
		this._Column1.DataPropertyName = "contacted";
		dataGridViewCellStyle45.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._Column1.DefaultCellStyle = dataGridViewCellStyle45;
		this._Column1.HeaderText = "CONTACTED";
		this._Column1.Name = "Column1";
		this._Column1.ReadOnly = true;
		this._Column1.Width = 80;
		this._DataGridViewTextBoxColumn10.DataPropertyName = "employee_code";
		this._DataGridViewTextBoxColumn10.HeaderText = "CODE";
		this._DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10";
		this._DataGridViewTextBoxColumn10.ReadOnly = true;
		this._DataGridViewTextBoxColumn10.Visible = false;
		this._DataGridViewTextBoxColumn10.Width = 5;
		this._lblCharacterPosition.BackColor = System.Drawing.Color.Transparent;
		this._lblCharacterPosition.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCharacterPosition.ForeColor = System.Drawing.Color.Black;
		this._lblCharacterPosition.Location = new System.Drawing.Point(412, 1);
		this._lblCharacterPosition.Name = "lblCharacterPosition";
		this._lblCharacterPosition.Size = new System.Drawing.Size(130, 16);
		this._lblCharacterPosition.TabIndex = 125;
		this._lblCharacterPosition.Text = "Position";
		this._lblCharacterPosition.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._txtCharacterPosition.BackColor = System.Drawing.Color.White;
		this._txtCharacterPosition.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtCharacterPosition.ForeColor = System.Drawing.Color.Black;
		this._txtCharacterPosition.Location = new System.Drawing.Point(412, 20);
		this._txtCharacterPosition.MaxLength = 50;
		this._txtCharacterPosition.Name = "txtCharacterPosition";
		this._txtCharacterPosition.Size = new System.Drawing.Size(130, 23);
		this._txtCharacterPosition.TabIndex = 2;
		this._txtCharacterRelation.BackColor = System.Drawing.Color.White;
		this._txtCharacterRelation.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtCharacterRelation.ForeColor = System.Drawing.Color.Black;
		this._txtCharacterRelation.Location = new System.Drawing.Point(548, 20);
		this._txtCharacterRelation.MaxLength = 30;
		this._txtCharacterRelation.Name = "txtCharacterRelation";
		this._txtCharacterRelation.Size = new System.Drawing.Size(130, 23);
		this._txtCharacterRelation.TabIndex = 3;
		this._lblChracterRelation.BackColor = System.Drawing.Color.Transparent;
		this._lblChracterRelation.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblChracterRelation.ForeColor = System.Drawing.Color.Black;
		this._lblChracterRelation.Location = new System.Drawing.Point(548, 1);
		this._lblChracterRelation.Name = "lblChracterRelation";
		this._lblChracterRelation.Size = new System.Drawing.Size(130, 16);
		this._lblChracterRelation.TabIndex = 123;
		this._lblChracterRelation.Text = "Relation";
		this._lblChracterRelation.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblCharacterCompany.BackColor = System.Drawing.Color.Transparent;
		this._lblCharacterCompany.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCharacterCompany.ForeColor = System.Drawing.Color.Black;
		this._lblCharacterCompany.Location = new System.Drawing.Point(206, 1);
		this._lblCharacterCompany.Name = "lblCharacterCompany";
		this._lblCharacterCompany.Size = new System.Drawing.Size(200, 16);
		this._lblCharacterCompany.TabIndex = 121;
		this._lblCharacterCompany.Text = "Company";
		this._lblCharacterCompany.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblCharacterName.BackColor = System.Drawing.Color.Transparent;
		this._lblCharacterName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCharacterName.Location = new System.Drawing.Point(1, 1);
		this._lblCharacterName.Name = "lblCharacterName";
		this._lblCharacterName.Size = new System.Drawing.Size(200, 16);
		this._lblCharacterName.TabIndex = 118;
		this._lblCharacterName.Text = "Name";
		this._lblCharacterName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._tabPolicy.Controls.Add(this._cmbCompany);
		this._tabPolicy.Controls.Add(this._lblPolicyCompany);
		this._tabPolicy.Controls.Add(this._lblPolicyNo);
		this._tabPolicy.Controls.Add(this._txtPolicyNo);
		this._tabPolicy.Controls.Add(this._grdMembership);
		this._tabPolicy.Location = new System.Drawing.Point(4, 22);
		this._tabPolicy.Name = "tabPolicy";
		this._tabPolicy.Size = new System.Drawing.Size(941, 253);
		this._tabPolicy.TabIndex = 7;
		this._tabPolicy.Text = "Policy/Membership";
		this._tabPolicy.UseVisualStyleBackColor = true;
		this._cmbCompany.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbCompany.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbCompany.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbCompany.DisplayMember = "name";
		this._cmbCompany.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbCompany.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbCompany.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbCompany.ForeColor = System.Drawing.Color.Black;
		this._cmbCompany.Location = new System.Drawing.Point(7, 29);
		this._cmbCompany.Name = "cmbCompany";
		this._cmbCompany.Size = new System.Drawing.Size(353, 23);
		this._cmbCompany.TabIndex = 115;
		this._cmbCompany.ValueMember = "code";
		this._lblPolicyCompany.BackColor = System.Drawing.Color.Transparent;
		this._lblPolicyCompany.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPolicyCompany.Location = new System.Drawing.Point(10, 10);
		this._lblPolicyCompany.Name = "lblPolicyCompany";
		this._lblPolicyCompany.Size = new System.Drawing.Size(350, 16);
		this._lblPolicyCompany.TabIndex = 114;
		this._lblPolicyCompany.Text = "Company";
		this._lblPolicyCompany.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblPolicyNo.BackColor = System.Drawing.Color.Transparent;
		this._lblPolicyNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPolicyNo.Location = new System.Drawing.Point(366, 10);
		this._lblPolicyNo.Name = "lblPolicyNo";
		this._lblPolicyNo.Size = new System.Drawing.Size(350, 16);
		this._lblPolicyNo.TabIndex = 113;
		this._lblPolicyNo.Text = "Policy No./Membership No.";
		this._lblPolicyNo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._txtPolicyNo.BackColor = System.Drawing.Color.White;
		this._txtPolicyNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtPolicyNo.ForeColor = System.Drawing.Color.Black;
		this._txtPolicyNo.Location = new System.Drawing.Point(366, 27);
		this._txtPolicyNo.MaxLength = 40;
		this._txtPolicyNo.Name = "txtPolicyNo";
		this._txtPolicyNo.Size = new System.Drawing.Size(350, 23);
		this._txtPolicyNo.TabIndex = 111;
		this._grdMembership.AllowUserToAddRows = false;
		this._grdMembership.AllowUserToDeleteRows = false;
		dataGridViewCellStyle46.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle46.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle46.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle46.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle46.SelectionForeColor = System.Drawing.Color.White;
		this._grdMembership.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle46;
		this._grdMembership.BackgroundColor = System.Drawing.Color.White;
		this._grdMembership.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle47.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle47.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle47.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle47.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle47.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle47.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle47.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdMembership.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle47;
		this._grdMembership.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdMembership.Columns.AddRange(this._colOtherCompanyCode, this._colFileRemark, this._colFilePath, this._DataGridViewTextBoxColumn26);
		this._grdMembership.DataMember = "Employee_Reference";
		dataGridViewCellStyle48.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle48.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle48.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle48.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle48.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle48.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle48.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdMembership.DefaultCellStyle = dataGridViewCellStyle48;
		this._grdMembership.EnableHeadersVisualStyles = false;
		this._grdMembership.GridColor = System.Drawing.Color.White;
		this._grdMembership.Location = new System.Drawing.Point(7, 56);
		this._grdMembership.Name = "grdMembership";
		this._grdMembership.ReadOnly = true;
		this._grdMembership.RowHeadersVisible = false;
		dataGridViewCellStyle49.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle49.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle49.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle49.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle49.SelectionForeColor = System.Drawing.Color.White;
		this._grdMembership.RowsDefaultCellStyle = dataGridViewCellStyle49;
		this._grdMembership.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdMembership.Size = new System.Drawing.Size(755, 186);
		this._grdMembership.TabIndex = 112;
		this._grdMembership.TabStop = false;
		this._colOtherCompanyCode.DataPropertyName = "other_company_code";
		this._colOtherCompanyCode.Frozen = true;
		this._colOtherCompanyCode.HeaderText = "";
		this._colOtherCompanyCode.Name = "colOtherCompanyCode";
		this._colOtherCompanyCode.ReadOnly = true;
		this._colOtherCompanyCode.Visible = false;
		this._colOtherCompanyCode.Width = 5;
		this._colFileRemark.DataPropertyName = "company_name";
		this._colFileRemark.HeaderText = "COMPANY";
		this._colFileRemark.Name = "colFileRemark";
		this._colFileRemark.ReadOnly = true;
		this._colFileRemark.Width = 355;
		this._colFilePath.DataPropertyName = "membership_no";
		dataGridViewCellStyle50.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle50.NullValue = null;
		this._colFilePath.DefaultCellStyle = dataGridViewCellStyle50;
		this._colFilePath.HeaderText = "POLICY NO./MEMBERSHIP NO.";
		this._colFilePath.Name = "colFilePath";
		this._colFilePath.ReadOnly = true;
		this._colFilePath.Width = 355;
		this._DataGridViewTextBoxColumn26.DataPropertyName = "employee_code";
		this._DataGridViewTextBoxColumn26.HeaderText = "CODE";
		this._DataGridViewTextBoxColumn26.Name = "DataGridViewTextBoxColumn26";
		this._DataGridViewTextBoxColumn26.ReadOnly = true;
		this._DataGridViewTextBoxColumn26.Visible = false;
		this._DataGridViewTextBoxColumn26.Width = 5;
		this._grpParent.Controls.Add(this._lblParentAddress);
		this._grpParent.Controls.Add(this._txtParentAddress);
		this._grpParent.Controls.Add(this._txtMotherPhone);
		this._grpParent.Controls.Add(this._txtMotherOccupation);
		this._grpParent.Controls.Add(this._txtMotherName);
		this._grpParent.Controls.Add(this._lblMother);
		this._grpParent.Controls.Add(this._lblFather);
		this._grpParent.Controls.Add(this._txtFatherPhone);
		this._grpParent.Controls.Add(this._Label3);
		this._grpParent.Controls.Add(this._Label5);
		this._grpParent.Controls.Add(this._Label6);
		this._grpParent.Controls.Add(this._txtFatherOccupation);
		this._grpParent.Controls.Add(this._txtFatherName);
		this._grpParent.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpParent.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpParent.Location = new System.Drawing.Point(363, 152);
		this._grpParent.Name = "grpParent";
		this._grpParent.Size = new System.Drawing.Size(669, 140);
		this._grpParent.TabIndex = 3;
		this._grpParent.TabStop = false;
		this._grpParent.Text = "Parent Detail";
		this._lblParentAddress.AutoSize = true;
		this._lblParentAddress.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblParentAddress.ForeColor = System.Drawing.Color.Black;
		this._lblParentAddress.Location = new System.Drawing.Point(546, 19);
		this._lblParentAddress.Name = "lblParentAddress";
		this._lblParentAddress.Size = new System.Drawing.Size(51, 15);
		this._lblParentAddress.TabIndex = 100;
		this._lblParentAddress.Text = "Address";
		this._txtParentAddress.BackColor = System.Drawing.Color.White;
		this._txtParentAddress.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtParentAddress.ForeColor = System.Drawing.Color.Black;
		this._txtParentAddress.Location = new System.Drawing.Point(493, 41);
		this._txtParentAddress.MaxLength = 50;
		this._txtParentAddress.Multiline = true;
		this._txtParentAddress.Name = "txtParentAddress";
		this._txtParentAddress.Size = new System.Drawing.Size(159, 87);
		this._txtParentAddress.TabIndex = 6;
		this._txtMotherPhone.BackColor = System.Drawing.Color.White;
		this._txtMotherPhone.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtMotherPhone.ForeColor = System.Drawing.Color.Black;
		this._txtMotherPhone.Location = new System.Drawing.Point(287, 105);
		this._txtMotherPhone.MaxLength = 30;
		this._txtMotherPhone.Name = "txtMotherPhone";
		this._txtMotherPhone.Size = new System.Drawing.Size(200, 23);
		this._txtMotherPhone.TabIndex = 5;
		this._txtMotherOccupation.BackColor = System.Drawing.Color.White;
		this._txtMotherOccupation.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtMotherOccupation.ForeColor = System.Drawing.Color.Black;
		this._txtMotherOccupation.Location = new System.Drawing.Point(287, 73);
		this._txtMotherOccupation.MaxLength = 50;
		this._txtMotherOccupation.Name = "txtMotherOccupation";
		this._txtMotherOccupation.Size = new System.Drawing.Size(200, 23);
		this._txtMotherOccupation.TabIndex = 4;
		this._txtMotherName.BackColor = System.Drawing.Color.White;
		this._txtMotherName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtMotherName.ForeColor = System.Drawing.Color.Black;
		this._txtMotherName.Location = new System.Drawing.Point(287, 41);
		this._txtMotherName.MaxLength = 50;
		this._txtMotherName.Name = "txtMotherName";
		this._txtMotherName.Size = new System.Drawing.Size(200, 23);
		this._txtMotherName.TabIndex = 3;
		this._lblMother.AutoSize = true;
		this._lblMother.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblMother.ForeColor = System.Drawing.Color.Black;
		this._lblMother.Location = new System.Drawing.Point(358, 19);
		this._lblMother.Name = "lblMother";
		this._lblMother.Size = new System.Drawing.Size(49, 15);
		this._lblMother.TabIndex = 95;
		this._lblMother.Text = "Mother";
		this._lblFather.AutoSize = true;
		this._lblFather.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFather.ForeColor = System.Drawing.Color.Black;
		this._lblFather.Location = new System.Drawing.Point(159, 19);
		this._lblFather.Name = "lblFather";
		this._lblFather.Size = new System.Drawing.Size(43, 15);
		this._lblFather.TabIndex = 94;
		this._lblFather.Text = "Father";
		this._txtFatherPhone.BackColor = System.Drawing.Color.White;
		this._txtFatherPhone.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtFatherPhone.ForeColor = System.Drawing.Color.Black;
		this._txtFatherPhone.Location = new System.Drawing.Point(79, 105);
		this._txtFatherPhone.MaxLength = 30;
		this._txtFatherPhone.Name = "txtFatherPhone";
		this._txtFatherPhone.Size = new System.Drawing.Size(200, 23);
		this._txtFatherPhone.TabIndex = 2;
		this._Label3.AutoSize = true;
		this._Label3.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._Label3.ForeColor = System.Drawing.Color.Black;
		this._Label3.Location = new System.Drawing.Point(7, 108);
		this._Label3.Name = "Label3";
		this._Label3.Size = new System.Drawing.Size(42, 15);
		this._Label3.TabIndex = 93;
		this._Label3.Text = "Phone";
		this._Label5.AutoSize = true;
		this._Label5.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._Label5.ForeColor = System.Drawing.Color.Black;
		this._Label5.Location = new System.Drawing.Point(7, 44);
		this._Label5.Name = "Label5";
		this._Label5.Size = new System.Drawing.Size(40, 15);
		this._Label5.TabIndex = 87;
		this._Label5.Text = "Name";
		this._Label6.AutoSize = true;
		this._Label6.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._Label6.ForeColor = System.Drawing.Color.Black;
		this._Label6.Location = new System.Drawing.Point(7, 75);
		this._Label6.Name = "Label6";
		this._Label6.Size = new System.Drawing.Size(68, 15);
		this._Label6.TabIndex = 85;
		this._Label6.Text = "Occupation";
		this._txtFatherOccupation.BackColor = System.Drawing.Color.White;
		this._txtFatherOccupation.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtFatherOccupation.ForeColor = System.Drawing.Color.Black;
		this._txtFatherOccupation.Location = new System.Drawing.Point(79, 73);
		this._txtFatherOccupation.MaxLength = 50;
		this._txtFatherOccupation.Name = "txtFatherOccupation";
		this._txtFatherOccupation.Size = new System.Drawing.Size(200, 23);
		this._txtFatherOccupation.TabIndex = 1;
		this._txtFatherName.BackColor = System.Drawing.Color.White;
		this._txtFatherName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtFatherName.ForeColor = System.Drawing.Color.Black;
		this._txtFatherName.Location = new System.Drawing.Point(79, 41);
		this._txtFatherName.MaxLength = 50;
		this._txtFatherName.Name = "txtFatherName";
		this._txtFatherName.Size = new System.Drawing.Size(200, 23);
		this._txtFatherName.TabIndex = 0;
		this._grdOtherPersonal.Controls.Add(this._lblNationaltiy);
		this._grdOtherPersonal.Controls.Add(this._txtNationality);
		this._grdOtherPersonal.Controls.Add(this._lblReligion);
		this._grdOtherPersonal.Controls.Add(this._txtReligion);
		this._grdOtherPersonal.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grdOtherPersonal.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grdOtherPersonal.Location = new System.Drawing.Point(19, 12);
		this._grdOtherPersonal.Name = "grdOtherPersonal";
		this._grdOtherPersonal.Size = new System.Drawing.Size(338, 92);
		this._grdOtherPersonal.TabIndex = 0;
		this._grdOtherPersonal.TabStop = false;
		this._grdOtherPersonal.Text = "Other Personal Detail";
		this._lblNationaltiy.AutoSize = true;
		this._lblNationaltiy.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNationaltiy.ForeColor = System.Drawing.Color.Black;
		this._lblNationaltiy.Location = new System.Drawing.Point(6, 59);
		this._lblNationaltiy.Name = "lblNationaltiy";
		this._lblNationaltiy.Size = new System.Drawing.Size(67, 15);
		this._lblNationaltiy.TabIndex = 91;
		this._lblNationaltiy.Text = "Nationality";
		this._txtNationality.BackColor = System.Drawing.Color.White;
		this._txtNationality.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNationality.ForeColor = System.Drawing.Color.Black;
		this._txtNationality.Location = new System.Drawing.Point(93, 56);
		this._txtNationality.MaxLength = 50;
		this._txtNationality.Name = "txtNationality";
		this._txtNationality.Size = new System.Drawing.Size(224, 23);
		this._txtNationality.TabIndex = 1;
		this._lblReligion.AutoSize = true;
		this._lblReligion.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblReligion.ForeColor = System.Drawing.Color.Black;
		this._lblReligion.Location = new System.Drawing.Point(6, 25);
		this._lblReligion.Name = "lblReligion";
		this._lblReligion.Size = new System.Drawing.Size(50, 15);
		this._lblReligion.TabIndex = 85;
		this._lblReligion.Text = "Religion";
		this._txtReligion.BackColor = System.Drawing.Color.White;
		this._txtReligion.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtReligion.ForeColor = System.Drawing.Color.Black;
		this._txtReligion.Location = new System.Drawing.Point(93, 24);
		this._txtReligion.MaxLength = 50;
		this._txtReligion.Name = "txtReligion";
		this._txtReligion.Size = new System.Drawing.Size(224, 23);
		this._txtReligion.TabIndex = 0;
		this._grpSpouse.Controls.Add(this._txtSpouseCompanyAddress);
		this._grpSpouse.Controls.Add(this._lblSpouseAddress);
		this._grpSpouse.Controls.Add(this._txtSpouseCompany);
		this._grpSpouse.Controls.Add(this._lblSpouseCompany);
		this._grpSpouse.Controls.Add(this._lblSpouseOccupation);
		this._grpSpouse.Controls.Add(this._txtSpouseOccupation);
		this._grpSpouse.Controls.Add(this._dtpSpouseBirthdate);
		this._grpSpouse.Controls.Add(this._lblSpouseBirthdate);
		this._grpSpouse.Controls.Add(this._lblSpouseName);
		this._grpSpouse.Controls.Add(this._lblSpousePhone);
		this._grpSpouse.Controls.Add(this._txtSpousePhone);
		this._grpSpouse.Controls.Add(this._txtSpouseName);
		this._grpSpouse.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpSpouse.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpSpouse.Location = new System.Drawing.Point(363, 12);
		this._grpSpouse.Name = "grpSpouse";
		this._grpSpouse.Size = new System.Drawing.Size(669, 123);
		this._grpSpouse.TabIndex = 2;
		this._grpSpouse.TabStop = false;
		this._grpSpouse.Text = "Spouse/Partner Detail";
		this._txtSpouseCompanyAddress.BackColor = System.Drawing.Color.White;
		this._txtSpouseCompanyAddress.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtSpouseCompanyAddress.ForeColor = System.Drawing.Color.Black;
		this._txtSpouseCompanyAddress.Location = new System.Drawing.Point(415, 88);
		this._txtSpouseCompanyAddress.MaxLength = 50;
		this._txtSpouseCompanyAddress.Name = "txtSpouseCompanyAddress";
		this._txtSpouseCompanyAddress.Size = new System.Drawing.Size(237, 23);
		this._txtSpouseCompanyAddress.TabIndex = 5;
		this._lblSpouseAddress.AutoSize = true;
		this._lblSpouseAddress.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSpouseAddress.ForeColor = System.Drawing.Color.Black;
		this._lblSpouseAddress.Location = new System.Drawing.Point(300, 90);
		this._lblSpouseAddress.Name = "lblSpouseAddress";
		this._lblSpouseAddress.Size = new System.Drawing.Size(105, 15);
		this._lblSpouseAddress.TabIndex = 102;
		this._lblSpouseAddress.Text = "Company Address";
		this._txtSpouseCompany.BackColor = System.Drawing.Color.White;
		this._txtSpouseCompany.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtSpouseCompany.ForeColor = System.Drawing.Color.Black;
		this._txtSpouseCompany.Location = new System.Drawing.Point(415, 56);
		this._txtSpouseCompany.MaxLength = 50;
		this._txtSpouseCompany.Name = "txtSpouseCompany";
		this._txtSpouseCompany.Size = new System.Drawing.Size(237, 23);
		this._txtSpouseCompany.TabIndex = 4;
		this._lblSpouseCompany.AutoSize = true;
		this._lblSpouseCompany.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSpouseCompany.ForeColor = System.Drawing.Color.Black;
		this._lblSpouseCompany.Location = new System.Drawing.Point(300, 58);
		this._lblSpouseCompany.Name = "lblSpouseCompany";
		this._lblSpouseCompany.Size = new System.Drawing.Size(94, 15);
		this._lblSpouseCompany.TabIndex = 100;
		this._lblSpouseCompany.Text = "Company Name";
		this._lblSpouseOccupation.AutoSize = true;
		this._lblSpouseOccupation.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSpouseOccupation.ForeColor = System.Drawing.Color.Black;
		this._lblSpouseOccupation.Location = new System.Drawing.Point(300, 26);
		this._lblSpouseOccupation.Name = "lblSpouseOccupation";
		this._lblSpouseOccupation.Size = new System.Drawing.Size(68, 15);
		this._lblSpouseOccupation.TabIndex = 99;
		this._lblSpouseOccupation.Text = "Occupation";
		this._txtSpouseOccupation.BackColor = System.Drawing.Color.White;
		this._txtSpouseOccupation.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtSpouseOccupation.ForeColor = System.Drawing.Color.Black;
		this._txtSpouseOccupation.Location = new System.Drawing.Point(415, 24);
		this._txtSpouseOccupation.MaxLength = 50;
		this._txtSpouseOccupation.Name = "txtSpouseOccupation";
		this._txtSpouseOccupation.Size = new System.Drawing.Size(237, 23);
		this._txtSpouseOccupation.TabIndex = 3;
		this._dtpSpouseBirthdate.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpSpouseBirthdate.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpSpouseBirthdate.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpSpouseBirthdate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpSpouseBirthdate.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpSpouseBirthdate.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpSpouseBirthdate.CustomFormat = "MM/dd/yyyy";
		this._dtpSpouseBirthdate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpSpouseBirthdate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpSpouseBirthdate.Location = new System.Drawing.Point(77, 56);
		this._dtpSpouseBirthdate.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
		this._dtpSpouseBirthdate.Name = "dtpSpouseBirthdate";
		this._dtpSpouseBirthdate.Size = new System.Drawing.Size(95, 23);
		this._dtpSpouseBirthdate.TabIndex = 1;
		this._lblSpouseBirthdate.AutoSize = true;
		this._lblSpouseBirthdate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSpouseBirthdate.ForeColor = System.Drawing.Color.Black;
		this._lblSpouseBirthdate.Location = new System.Drawing.Point(6, 59);
		this._lblSpouseBirthdate.Name = "lblSpouseBirthdate";
		this._lblSpouseBirthdate.Size = new System.Drawing.Size(59, 15);
		this._lblSpouseBirthdate.TabIndex = 95;
		this._lblSpouseBirthdate.Text = "Birthdate";
		this._lblSpouseName.AutoSize = true;
		this._lblSpouseName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSpouseName.ForeColor = System.Drawing.Color.Black;
		this._lblSpouseName.Location = new System.Drawing.Point(7, 27);
		this._lblSpouseName.Name = "lblSpouseName";
		this._lblSpouseName.Size = new System.Drawing.Size(40, 15);
		this._lblSpouseName.TabIndex = 87;
		this._lblSpouseName.Text = "Name";
		this._lblSpousePhone.AutoSize = true;
		this._lblSpousePhone.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSpousePhone.ForeColor = System.Drawing.Color.Black;
		this._lblSpousePhone.Location = new System.Drawing.Point(7, 90);
		this._lblSpousePhone.Name = "lblSpousePhone";
		this._lblSpousePhone.Size = new System.Drawing.Size(42, 15);
		this._lblSpousePhone.TabIndex = 85;
		this._lblSpousePhone.Text = "Phone";
		this._txtSpousePhone.BackColor = System.Drawing.Color.White;
		this._txtSpousePhone.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtSpousePhone.ForeColor = System.Drawing.Color.Black;
		this._txtSpousePhone.Location = new System.Drawing.Point(77, 88);
		this._txtSpousePhone.MaxLength = 30;
		this._txtSpousePhone.Name = "txtSpousePhone";
		this._txtSpousePhone.Size = new System.Drawing.Size(211, 23);
		this._txtSpousePhone.TabIndex = 2;
		this._txtSpouseName.BackColor = System.Drawing.Color.White;
		this._txtSpouseName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtSpouseName.ForeColor = System.Drawing.Color.Black;
		this._txtSpouseName.Location = new System.Drawing.Point(77, 24);
		this._txtSpouseName.MaxLength = 50;
		this._txtSpouseName.Name = "txtSpouseName";
		this._txtSpouseName.Size = new System.Drawing.Size(211, 23);
		this._txtSpouseName.TabIndex = 0;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(1076, 690);
		base.Controls.Add(this._pnlData);
		base.Name = "frmRFEmployeeOther";
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this.btnArrowUp, 0);
		base.Controls.SetChildIndex(this.btnArrowDown, 0);
		this._pnlData.ResumeLayout(false);
		this._grpMedical.ResumeLayout(false);
		this._grpMedical.PerformLayout();
		this._tabInfo.ResumeLayout(false);
		this._tabEducation.ResumeLayout(false);
		this._pnlEducation.ResumeLayout(false);
		this._pnlEducation.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._grdEducation).EndInit();
		this._tabEmployment.ResumeLayout(false);
		this._pnlEmployment.ResumeLayout(false);
		this._pnlEmployment.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._grdPastEmployment).EndInit();
		this._tabChildren.ResumeLayout(false);
		this._pnlChildren.ResumeLayout(false);
		this._pnlChildren.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._grdChildren).EndInit();
		this._tabNextKin.ResumeLayout(false);
		this._pnlNextKin.ResumeLayout(false);
		this._pnlNextKin.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._grdNextKin).EndInit();
		this._tabID.ResumeLayout(false);
		this._pnlOtherID.ResumeLayout(false);
		this._pnlOtherID.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._grdOtherID).EndInit();
		this._tabCharacterReference.ResumeLayout(false);
		this._pnlCharacterReference.ResumeLayout(false);
		this._pnlCharacterReference.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._grdCharacter).EndInit();
		this._tabPolicy.ResumeLayout(false);
		this._tabPolicy.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._grdMembership).EndInit();
		this._grpParent.ResumeLayout(false);
		this._grpParent.PerformLayout();
		this._grdOtherPersonal.ResumeLayout(false);
		this._grdOtherPersonal.PerformLayout();
		this._grpSpouse.ResumeLayout(false);
		this._grpSpouse.PerformLayout();
		base.ResumeLayout(false);
	}

	public void ClearInfo()
	{
		txtReligion.Clear();
		txtNationality.Clear();
		txtHeight.Clear();
		txtWeight.Clear();
		txtBloodType.Clear();
		txtKnownIllness.Clear();
		txtAllergies.Clear();
		txtMaintenance.Clear();
		txtSpouseName.Clear();
		dtpSpouseBirthdate.Value = DateAndTime.Now;
		txtSpousePhone.Clear();
		txtSpouseOccupation.Clear();
		txtSpouseCompany.Clear();
		txtSpouseCompanyAddress.Clear();
		txtFatherName.Clear();
		txtFatherOccupation.Clear();
		txtFatherPhone.Clear();
		txtMotherName.Clear();
		txtMotherOccupation.Clear();
		txtMotherPhone.Clear();
		txtParentAddress.Clear();
		cmbLevel.SelectedIndex = 0;
		txtSchool.Clear();
		txtFrom.Clear();
		txtCourse.Clear();
		txtHighestLevel.Clear();
		txtCompany.Clear();
		txtCompanyAddress.Clear();
		txtPosition.Clear();
		txtInclusiveDate.Clear();
		txtReasonLeaving.Clear();
		txtChildrenName.Clear();
		dtpChildrenBirthdate.Value = DateAndTime.Now;
		txtChildrenSchool.Clear();
		txtChildrenOccupation.Clear();
		txtNextKin.Clear();
		cmbRelation.SelectedValue = 0;
		dtpNextKin.Value = DateAndTime.Now;
		txtNextSchool.Clear();
		txtNextOccupation.Clear();
		cmbType.SelectedIndex = 0;
		txtNumber.Clear();
		dtpIssue.Value = DateAndTime.Now;
		dtpExpiry.Value = DateAndTime.Now;
		txtRemark.Clear();
		txtCharacterName.Clear();
		txtCharacterCompany.Clear();
		txtCharacterPosition.Clear();
		txtCharacterRelation.Clear();
		txtPolicyNo.Clear();
		GridEducationDelete();
		GridEducationFill(0m);
		GridPastDelete();
		GridPastFill(0m);
		GridChildrenDelete();
		GridChildrenFill(0m);
		GridIDDelete();
		GridIDFill(0m);
		GridCharacterDelete();
		GridCharacterFill(0m);
		GridMembershipDelete();
		GridMembershipFill(0m);
	}

	public void FindEmployeeOther()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = "SELECT * FROM Employee_Other WHERE employee_code = " + Conversions.ToString(intPublicEmployeeCode);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			txtReligion.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1)));
			txtNationality.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2)));
			txtHeight.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3)));
			txtWeight.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4)));
			txtBloodType.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5)));
			txtKnownIllness.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(6)));
			txtAllergies.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(7)));
			txtMaintenance.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(8)));
			txtSpouseName.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(9)));
			dtpSpouseBirthdate.Value = Conversions.ToDate(sqlDataReader.GetValue(10));
			txtSpousePhone.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(11)));
			txtSpouseOccupation.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(12)));
			txtSpouseCompany.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(13)));
			txtSpouseCompanyAddress.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(14)));
			txtFatherName.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(15)));
			txtFatherOccupation.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(16)));
			txtFatherPhone.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(17)));
			txtMotherName.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(18)));
			txtMotherOccupation.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(19)));
			txtMotherPhone.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(20)));
			txtParentAddress.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(21)));
		}
		sqlDataReader.Close();
		sqlConnection.Close();
	}

	public void GridEducationDelete()
	{
		myDSEducationGrid.Clear();
	}

	public void GridEducationFill(decimal intCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[3];
		myDAEducationGrid = new SqlDataAdapter("SELECT employee_code, RTRIM(school_level) AS school_level, RTRIM(school) AS school, from_date, end_date, RTRIM(course) AS course, RTRIM(highest_level) AS highest_level FROM Employee_Education WHERE employee_code = " + Conversions.ToString(intCodeNumber) + " ORDER BY from_date", selectConnection);
		myDAEducationGrid.Fill(myDSEducationGrid, "Employee_Education");
		array[0] = myDSEducationGrid.Tables[0].Columns["employee_code"];
		array[1] = myDSEducationGrid.Tables[0].Columns["school_level"];
		array[2] = myDSEducationGrid.Tables[0].Columns["school"];
		myDSEducationGrid.Tables[0].PrimaryKey = array;
		grdEducation.DataSource = myDSEducationGrid;
		RefreshButton();
	}

	public void GridEducationUpdatePrimaryKey(int intCode)
	{
		checked
		{
			int num = myDSEducationGrid.Tables["Employee_Education"].Rows.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				myDSEducationGrid.Tables["Employee_Education"].Rows[i][0] = intCode;
			}
		}
	}

	public void FillEducationDatabaseRecord(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		string[] array = new string[3] { "INSERT INTO Employee_Education (employee_code, school_level, school, from_date, end_date, course, highest_level) VALUES (@employee_code, @school_level, @school, @from_date, @end_date, @course, @highest_level)", "UPDATE Employee_Past_Employee_EducationEmployment SET school_level = @school_level, school = @school, from_date = @from_date, end_date = @end_date, course = @course, highest_level = @highest_level WHERE employee_code = @employee_code AND school_level = @school_level AND school = @school", "DELETE Employee_Education WHERE employee_code = @employee_code AND school_level = @school_level AND school = @school" };
		int num = 0;
		do
		{
			SqlCommand sqlCommand = new SqlCommand(array[num], myConnection, mySQLTransaction);
			sqlCommand.Parameters.Add("@employee_code", SqlDbType.Int, 4, "employee_code");
			sqlCommand.Parameters.Add("@school_level", SqlDbType.Char, 20, "school_level");
			sqlCommand.Parameters.Add("@school", SqlDbType.Char, 50, "school");
			sqlCommand.Parameters.Add("@from_date", SqlDbType.Int, 8, "from_date");
			sqlCommand.Parameters.Add("@end_date", SqlDbType.Int, 8, "end_date");
			sqlCommand.Parameters.Add("@course", SqlDbType.Char, 50, "course");
			sqlCommand.Parameters.Add("@highest_level", SqlDbType.Char, 10, "highest_level");
			switch (num)
			{
			case 0:
				myDAEducationGrid.InsertCommand = sqlCommand;
				myDAEducationGrid.InsertCommand.Transaction = mySQLTransaction;
				break;
			case 1:
				myDAEducationGrid.UpdateCommand = sqlCommand;
				myDAEducationGrid.UpdateCommand.Transaction = mySQLTransaction;
				break;
			case 2:
				myDAEducationGrid.DeleteCommand = sqlCommand;
				myDAEducationGrid.DeleteCommand.Transaction = mySQLTransaction;
				break;
			}
			num = checked(num + 1);
		}
		while (num <= 2);
		myDAEducationGrid.AcceptChangesDuringUpdate = false;
		myDAEducationGrid.ContinueUpdateOnError = false;
		if (myDSEducationGrid.HasChanges(DataRowState.Added) | myDSEducationGrid.HasChanges(DataRowState.Modified) | myDSEducationGrid.HasChanges(DataRowState.Deleted))
		{
			myDAEducationGrid.Update(myDSEducationGrid.GetChanges(), "Employee_Education");
		}
	}

	public void GridPastDelete()
	{
		myDSPastGrid.Clear();
	}

	public void GridPastFill(decimal intCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[2];
		myDAPastGrid = new SqlDataAdapter("SELECT employee_code, RTRIM(company) AS company, RTRIM(address) AS address, RTRIM(position) AS position, RTRIM(inclusive_date) AS inclusive_date, RTRIM(reason_leaving) AS reason_leaving FROM Employee_Past_Employment WHERE employee_code = " + Conversions.ToString(intCodeNumber) + " ORDER BY company", selectConnection);
		myDAPastGrid.Fill(myDSPastGrid, "Employee_Past_Employment");
		array[0] = myDSPastGrid.Tables[0].Columns["employee_code"];
		array[1] = myDSPastGrid.Tables[0].Columns["company"];
		myDSPastGrid.Tables[0].PrimaryKey = array;
		grdPastEmployment.DataSource = myDSPastGrid;
		RefreshButton();
	}

	public void GridPastUpdatePrimaryKey(int intCode)
	{
		checked
		{
			int num = myDSPastGrid.Tables["Employee_Past_Employment"].Rows.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				myDSPastGrid.Tables["Employee_Past_Employment"].Rows[i][0] = intCode;
			}
		}
	}

	public void FillPastDatabaseRecord(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		string[] array = new string[3] { "INSERT INTO Employee_Past_Employment (employee_code, company, address, position, inclusive_date, reason_leaving) VALUES (@employee_code, @company, @address, @position, @inclusive_date, @reason_leaving)", "UPDATE Employee_Past_Employment SET company = @company, address = @address, position = @position, inclusive_date = @inclusive_date, reason_leaving = @reason_leaving WHERE employee_code = @employee_code AND company = @company", "DELETE Employee_Past_Employment WHERE employee_code = @employee_code AND company = @company" };
		int num = 0;
		do
		{
			SqlCommand sqlCommand = new SqlCommand(array[num], myConnection, mySQLTransaction);
			sqlCommand.Parameters.Add("@employee_code", SqlDbType.Int, 4, "employee_code");
			sqlCommand.Parameters.Add("@company", SqlDbType.Char, 50, "company");
			sqlCommand.Parameters.Add("@address", SqlDbType.Char, 50, "address");
			sqlCommand.Parameters.Add("@position", SqlDbType.Char, 50, "position");
			sqlCommand.Parameters.Add("@inclusive_date", SqlDbType.Char, 50, "inclusive_date");
			sqlCommand.Parameters.Add("@reason_leaving", SqlDbType.Char, 50, "reason_leaving");
			switch (num)
			{
			case 0:
				myDAPastGrid.InsertCommand = sqlCommand;
				myDAPastGrid.InsertCommand.Transaction = mySQLTransaction;
				break;
			case 1:
				myDAPastGrid.UpdateCommand = sqlCommand;
				myDAPastGrid.UpdateCommand.Transaction = mySQLTransaction;
				break;
			case 2:
				myDAPastGrid.DeleteCommand = sqlCommand;
				myDAPastGrid.DeleteCommand.Transaction = mySQLTransaction;
				break;
			}
			num = checked(num + 1);
		}
		while (num <= 2);
		myDAPastGrid.AcceptChangesDuringUpdate = false;
		myDAPastGrid.ContinueUpdateOnError = false;
		if (myDSPastGrid.HasChanges(DataRowState.Added) | myDSPastGrid.HasChanges(DataRowState.Modified) | myDSPastGrid.HasChanges(DataRowState.Deleted))
		{
			myDAPastGrid.Update(myDSPastGrid.GetChanges(), "Employee_Past_Employment");
		}
	}

	public void GridChildrenDelete()
	{
		myDSChildGrid.Clear();
	}

	public void GridChildrenFill(decimal intCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[2];
		myDAChildGrid = new SqlDataAdapter("SELECT employee_code, RTRIM(children) AS children, birthdate, RTRIM(school) AS school, RTRIM(occupation) AS occupation FROM Employee_Child WHERE employee_code = " + Conversions.ToString(intCodeNumber) + " ORDER BY children", selectConnection);
		myDAChildGrid.Fill(myDSChildGrid, "Employee_Child");
		array[0] = myDSChildGrid.Tables[0].Columns["employee_code"];
		array[1] = myDSChildGrid.Tables[0].Columns["children"];
		myDSChildGrid.Tables[0].PrimaryKey = array;
		grdChildren.DataSource = myDSChildGrid;
		RefreshButton();
	}

	public void GridChildrenUpdatePrimaryKey(int intCode)
	{
		checked
		{
			int num = myDSChildGrid.Tables["Employee_Child"].Rows.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				myDSChildGrid.Tables["Employee_Child"].Rows[i][0] = intCode;
			}
		}
	}

	public void FillChildrenDatabaseRecord(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		string[] array = new string[3] { "INSERT INTO Employee_Child (employee_code, children, birthdate, school, occupation) VALUES (@employee_code, @children, @birthdate, @school, @occupation)", "UPDATE Employee_Child SET birthdate = @birthdate, school = @school, occupation = @occupation WHERE employee_code = @employee_code AND children = @children", "DELETE Employee_Child WHERE employee_code = @employee_code AND children = @children" };
		int num = 0;
		do
		{
			SqlCommand sqlCommand = new SqlCommand(array[num], myConnection, mySQLTransaction);
			sqlCommand.Parameters.Add("@employee_code", SqlDbType.Int, 4, "employee_code");
			sqlCommand.Parameters.Add("@children", SqlDbType.Char, 50, "children");
			sqlCommand.Parameters.Add("@birthdate", SqlDbType.Date, 8, "birthdate");
			sqlCommand.Parameters.Add("@school", SqlDbType.Char, 50, "school");
			sqlCommand.Parameters.Add("@occupation", SqlDbType.Char, 50, "occupation");
			switch (num)
			{
			case 0:
				myDAChildGrid.InsertCommand = sqlCommand;
				myDAChildGrid.InsertCommand.Transaction = mySQLTransaction;
				break;
			case 1:
				myDAChildGrid.UpdateCommand = sqlCommand;
				myDAChildGrid.UpdateCommand.Transaction = mySQLTransaction;
				break;
			case 2:
				myDAChildGrid.DeleteCommand = sqlCommand;
				myDAChildGrid.DeleteCommand.Transaction = mySQLTransaction;
				break;
			}
			num = checked(num + 1);
		}
		while (num <= 2);
		myDAChildGrid.AcceptChangesDuringUpdate = false;
		myDAChildGrid.ContinueUpdateOnError = false;
		if (myDSChildGrid.HasChanges(DataRowState.Added) | myDSChildGrid.HasChanges(DataRowState.Modified) | myDSChildGrid.HasChanges(DataRowState.Deleted))
		{
			myDAChildGrid.Update(myDSChildGrid.GetChanges(), "Employee_Child");
		}
	}

	public void GridNextDelete()
	{
		myDSNextGrid.Clear();
	}

	public void GridNextFill(decimal intCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[2];
		myDANextGrid = new SqlDataAdapter("SELECT employee_code, RTRIM(next_kin) AS next_kin, RTRIM(relation) AS relation, birthdate, RTRIM(school) AS school, RTRIM(occupation) AS occupation FROM Employee_Next_Kin WHERE employee_code = " + Conversions.ToString(intCodeNumber) + " ORDER BY next_kin", selectConnection);
		myDANextGrid.Fill(myDSNextGrid, "Employee_Next_Kin");
		array[0] = myDSNextGrid.Tables[0].Columns["employee_code"];
		array[1] = myDSNextGrid.Tables[0].Columns["next_kin"];
		myDSNextGrid.Tables[0].PrimaryKey = array;
		grdNextKin.DataSource = myDSNextGrid;
		RefreshButton();
	}

	public void GridNextUpdatePrimaryKey(int intCode)
	{
		checked
		{
			int num = myDSNextGrid.Tables["Employee_Next_Kin"].Rows.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				myDSNextGrid.Tables["Employee_Next_Kin"].Rows[i][0] = intCode;
			}
		}
	}

	public void FillNextDatabaseRecord(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		string[] array = new string[3] { "INSERT INTO Employee_Next_Kin (employee_code, next_kin, relation, birthdate, school, occupation) VALUES (@employee_code, @next_kin, @relation, @birthdate, @school, @occupation)", "UPDATE Employee_Next_Kin SET relation = @relation, birthdate = @birthdate, school = @school, occupation = @occupation WHERE employee_code = @employee_code AND next_kin = @next_kin", "DELETE Employee_Next_Kin WHERE employee_code = @employee_code AND next_kin = @next_kin" };
		int num = 0;
		do
		{
			SqlCommand sqlCommand = new SqlCommand(array[num], myConnection, mySQLTransaction);
			sqlCommand.Parameters.Add("@employee_code", SqlDbType.Int, 4, "employee_code");
			sqlCommand.Parameters.Add("@next_kin", SqlDbType.Char, 50, "next_kin");
			sqlCommand.Parameters.Add("@relation", SqlDbType.Char, 20, "relation");
			sqlCommand.Parameters.Add("@birthdate", SqlDbType.Date, 8, "birthdate");
			sqlCommand.Parameters.Add("@school", SqlDbType.Char, 50, "school");
			sqlCommand.Parameters.Add("@occupation", SqlDbType.Char, 50, "occupation");
			switch (num)
			{
			case 0:
				myDANextGrid.InsertCommand = sqlCommand;
				myDANextGrid.InsertCommand.Transaction = mySQLTransaction;
				break;
			case 1:
				myDANextGrid.UpdateCommand = sqlCommand;
				myDANextGrid.UpdateCommand.Transaction = mySQLTransaction;
				break;
			case 2:
				myDANextGrid.DeleteCommand = sqlCommand;
				myDANextGrid.DeleteCommand.Transaction = mySQLTransaction;
				break;
			}
			num = checked(num + 1);
		}
		while (num <= 2);
		myDANextGrid.AcceptChangesDuringUpdate = false;
		myDANextGrid.ContinueUpdateOnError = false;
		if (myDSNextGrid.HasChanges(DataRowState.Added) | myDSNextGrid.HasChanges(DataRowState.Modified) | myDSNextGrid.HasChanges(DataRowState.Deleted))
		{
			myDANextGrid.Update(myDSNextGrid.GetChanges(), "Employee_Next_Kin");
		}
	}

	public void GridIDDelete()
	{
		myDSIDGrid.Clear();
	}

	public void GridIDFill(decimal intCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[3];
		myDAIDGrid = new SqlDataAdapter("SELECT employee_code, RTRIM(type) AS type, RTRIM(number) AS number, issue_date, expiry_date, RTRIM(remark) AS remark FROM Employee_Other_ID WHERE employee_code = " + Conversions.ToString(intCodeNumber) + " ORDER BY type, issue_date DESC", selectConnection);
		myDAIDGrid.Fill(myDSIDGrid, "Employee_Other_ID");
		array[0] = myDSIDGrid.Tables[0].Columns["employee_code"];
		array[1] = myDSIDGrid.Tables[0].Columns["type"];
		array[2] = myDSIDGrid.Tables[0].Columns["number"];
		myDSIDGrid.Tables[0].PrimaryKey = array;
		grdOtherID.DataSource = myDSIDGrid;
		RefreshButton();
	}

	public void GridIDUpdatePrimaryKey(int intCode)
	{
		checked
		{
			int num = myDSIDGrid.Tables["Employee_Other_ID"].Rows.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				myDSIDGrid.Tables["Employee_Other_ID"].Rows[i][0] = intCode;
			}
		}
	}

	public void FillIDDatabaseRecord(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		string[] array = new string[3] { "INSERT INTO Employee_Other_ID (employee_code, type, number, issue_date, expiry_date, remark) VALUES (@employee_code, @type, @number, @issue_date, @expiry_date, @remark)", "UPDATE Employee_Other_ID SET issue_date = @issue_date, expiry_date = @expiry_date, remark = @remark WHERE employee_code = @employee_code AND type = @type AND number = @number", "DELETE Employee_Other_ID WHERE employee_code = @employee_code AND type = @type AND number = @number" };
		int num = 0;
		do
		{
			SqlCommand sqlCommand = new SqlCommand(array[num], myConnection, mySQLTransaction);
			sqlCommand.Parameters.Add("@employee_code", SqlDbType.Int, 4, "employee_code");
			sqlCommand.Parameters.Add("@type", SqlDbType.Char, 30, "type");
			sqlCommand.Parameters.Add("@number", SqlDbType.Char, 30, "number");
			sqlCommand.Parameters.Add("@issue_date", SqlDbType.Date, 8, "issue_date");
			sqlCommand.Parameters.Add("@expiry_date", SqlDbType.Date, 8, "expiry_date");
			sqlCommand.Parameters.Add("@remark", SqlDbType.Char, 30, "remark");
			switch (num)
			{
			case 0:
				myDAIDGrid.InsertCommand = sqlCommand;
				myDAIDGrid.InsertCommand.Transaction = mySQLTransaction;
				break;
			case 1:
				myDAIDGrid.UpdateCommand = sqlCommand;
				myDAIDGrid.UpdateCommand.Transaction = mySQLTransaction;
				break;
			case 2:
				myDAIDGrid.DeleteCommand = sqlCommand;
				myDAIDGrid.DeleteCommand.Transaction = mySQLTransaction;
				break;
			}
			num = checked(num + 1);
		}
		while (num <= 2);
		myDAIDGrid.AcceptChangesDuringUpdate = false;
		myDAIDGrid.ContinueUpdateOnError = false;
		if (myDSIDGrid.HasChanges(DataRowState.Added) | myDSIDGrid.HasChanges(DataRowState.Modified) | myDSIDGrid.HasChanges(DataRowState.Deleted))
		{
			myDAIDGrid.Update(myDSIDGrid.GetChanges(), "Employee_Other_ID");
		}
	}

	public void GridCharacterDelete()
	{
		myDSCharacterGrid.Clear();
	}

	public void GridCharacterFill(decimal intCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[2];
		myDACharacterGrid = new SqlDataAdapter("SELECT employee_code, RTRIM(name) AS name, RTRIM(company) AS company, RTRIM(position) AS position, RTRIM(relation) AS relation, contacted FROM Employee_Character WHERE employee_code = " + Conversions.ToString(intCodeNumber) + " ORDER BY name", selectConnection);
		myDACharacterGrid.Fill(myDSCharacterGrid, "Employee_Character");
		array[0] = myDSCharacterGrid.Tables[0].Columns["employee_code"];
		array[1] = myDSCharacterGrid.Tables[0].Columns["name"];
		myDSCharacterGrid.Tables[0].PrimaryKey = array;
		grdCharacter.DataSource = myDSCharacterGrid;
		RefreshButton();
	}

	public void GridCharacterUpdatePrimaryKey(int intCode)
	{
		checked
		{
			int num = myDSCharacterGrid.Tables["Employee_Character"].Rows.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				myDSCharacterGrid.Tables["Employee_Character"].Rows[i][0] = intCode;
			}
		}
	}

	public void FillCharacterDatabaseRecord(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		string[] array = new string[3] { "INSERT INTO Employee_Character (employee_code, name, company, position, relation, contacted) VALUES (@employee_code, @name, @company, @position, @relation, @contacted)", "UPDATE Employee_Character SET position = @position, relation = @relation, contacted = @contacted WHERE employee_code = @employee_code AND name = @name", "DELETE Employee_Character WHERE employee_code = @employee_code AND name = @name" };
		int num = 0;
		do
		{
			SqlCommand sqlCommand = new SqlCommand(array[num], myConnection, mySQLTransaction);
			sqlCommand.Parameters.Add("@employee_code", SqlDbType.Int, 4, "employee_code");
			sqlCommand.Parameters.Add("@name", SqlDbType.Char, 50, "name");
			sqlCommand.Parameters.Add("@company", SqlDbType.Char, 50, "company");
			sqlCommand.Parameters.Add("@position", SqlDbType.Char, 50, "position");
			sqlCommand.Parameters.Add("@relation", SqlDbType.Char, 30, "relation");
			sqlCommand.Parameters.Add("@contacted", SqlDbType.Char, 1, "contacted");
			switch (num)
			{
			case 0:
				myDACharacterGrid.InsertCommand = sqlCommand;
				myDACharacterGrid.InsertCommand.Transaction = mySQLTransaction;
				break;
			case 1:
				myDACharacterGrid.UpdateCommand = sqlCommand;
				myDACharacterGrid.UpdateCommand.Transaction = mySQLTransaction;
				break;
			case 2:
				myDACharacterGrid.DeleteCommand = sqlCommand;
				myDACharacterGrid.DeleteCommand.Transaction = mySQLTransaction;
				break;
			}
			num = checked(num + 1);
		}
		while (num <= 2);
		myDACharacterGrid.AcceptChangesDuringUpdate = false;
		myDACharacterGrid.ContinueUpdateOnError = false;
		if (myDSCharacterGrid.HasChanges(DataRowState.Added) | myDSCharacterGrid.HasChanges(DataRowState.Modified) | myDSCharacterGrid.HasChanges(DataRowState.Deleted))
		{
			myDACharacterGrid.Update(myDSCharacterGrid.GetChanges(), "Employee_Character");
		}
	}

	public void GridMembershipDelete()
	{
		myDSMembershipGrid.Clear();
	}

	public void GridMembershipFill(decimal intCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[2];
		myDAMembershipGrid = new SqlDataAdapter("SELECT employee_code, other_company_code, RTRIM(Other_Company.name) AS company_name, RTRIM(membership_no) AS membership_no FROM Employee_Reference INNER JOIN Other_Company ON Employee_Reference.other_company_code = Other_Company.code WHERE employee_code = " + Conversions.ToString(intCodeNumber) + " ORDER BY Other_Company.name", selectConnection);
		myDAMembershipGrid.Fill(myDSMembershipGrid, "Employee_Reference");
		array[0] = myDSMembershipGrid.Tables[0].Columns["employee_code"];
		array[1] = myDSMembershipGrid.Tables[0].Columns["other_company_code"];
		myDSMembershipGrid.Tables[0].PrimaryKey = array;
		grdMembership.DataSource = myDSMembershipGrid;
		RefreshButton();
	}

	public void GridMembershipUpdatePrimaryKey(int intCode)
	{
		checked
		{
			int num = myDSMembershipGrid.Tables["Employee_Reference"].Rows.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				myDSMembershipGrid.Tables["Employee_Reference"].Rows[i][0] = intCode;
			}
		}
	}

	public void FillMembershipDatabaseRecord(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		string[] array = new string[3] { "INSERT INTO Employee_Reference (employee_code, other_company_code, membership_no) VALUES (@employee_code, @other_company_code, @membership_no)", "UPDATE Employee_Reference SET membership_no = @membership_no WHERE employee_code = @employee_code AND other_company_code = @other_company_code", "DELETE Employee_Reference WHERE employee_code = @employee_code AND other_company_code = @other_company_code" };
		int num = 0;
		do
		{
			SqlCommand sqlCommand = new SqlCommand(array[num], myConnection, mySQLTransaction);
			sqlCommand.Parameters.Add("@employee_code", SqlDbType.Int, 4, "employee_code");
			sqlCommand.Parameters.Add("@other_company_code", SqlDbType.Char, 40, "other_company_code");
			sqlCommand.Parameters.Add("@membership_no", SqlDbType.Char, 40, "membership_no");
			switch (num)
			{
			case 0:
				myDAMembershipGrid.InsertCommand = sqlCommand;
				myDAMembershipGrid.InsertCommand.Transaction = mySQLTransaction;
				break;
			case 1:
				myDAMembershipGrid.UpdateCommand = sqlCommand;
				myDAMembershipGrid.UpdateCommand.Transaction = mySQLTransaction;
				break;
			case 2:
				myDAMembershipGrid.DeleteCommand = sqlCommand;
				myDAMembershipGrid.DeleteCommand.Transaction = mySQLTransaction;
				break;
			}
			num = checked(num + 1);
		}
		while (num <= 2);
		myDAMembershipGrid.AcceptChangesDuringUpdate = false;
		myDAMembershipGrid.ContinueUpdateOnError = false;
		if (myDSMembershipGrid.HasChanges(DataRowState.Added) | myDSMembershipGrid.HasChanges(DataRowState.Modified) | myDSMembershipGrid.HasChanges(DataRowState.Deleted))
		{
			myDAMembershipGrid.Update(myDSMembershipGrid.GetChanges(), "Employee_Reference");
		}
	}

	public override void RecordIn()
	{
		switch (tabInfo.SelectedIndex)
		{
		case 0:
			RecordEducationIn();
			break;
		case 1:
			RecordPastIn();
			break;
		case 2:
			RecordChildIn();
			break;
		case 3:
			RecordNextIn();
			break;
		case 4:
			RecordIDIn();
			break;
		case 5:
			RecordCharacterIn();
			break;
		case 6:
			RecordMembershipIn();
			break;
		}
	}

	public override void RecordOut()
	{
		switch (tabInfo.SelectedIndex)
		{
		case 0:
			RecordEducationOut();
			break;
		case 1:
			RecordPastOut();
			break;
		case 2:
			RecordChildOut();
			break;
		case 3:
			RecordNextOut();
			break;
		case 4:
			RecordIDOut();
			break;
		case 5:
			RecordCharacterOut();
			break;
		case 6:
			RecordMembershipOut();
			break;
		}
	}

	private void RecordEducationIn()
	{
		object[] array = new object[3];
		bool flag = true;
		DataTable dataTable = myDSEducationGrid.Tables["Employee_Education"];
		txtSchool.Text = Strings.Replace(txtSchool.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtCourse.Text = Strings.Replace(txtCourse.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtHighestLevel.Text = Strings.Replace(txtHighestLevel.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		if (Operators.CompareString(cmbLevel.Text, null, TextCompare: false) == 0)
		{
			modMessages.BlankError(lblLevel.Text);
			flag = false;
			cmbLevel.Focus();
		}
		string strFieldName = lblSchool.Text;
		TextBox o = txtSchool;
		modValidation.NotBlank(strFieldName, ref flag, ref o);
		txtSchool = (ccTextBox)o;
		string strFieldName2 = lblFrom.Text;
		o = txtFrom;
		modValidation.NotYearNoLimit(strFieldName2, ref flag, ref o, blnRequired: true);
		txtFrom = (ccTextBox)o;
		string strFieldName3 = lblEnd.Text;
		o = txtEnd;
		modValidation.NotYearNoLimit(strFieldName3, ref flag, ref o, blnRequired: true);
		txtEnd = (ccTextBox)o;
		string strFieldName4 = lblHighestLevel.Text;
		o = txtHighestLevel;
		modValidation.NotBlank(strFieldName4, ref flag, ref o);
		txtHighestLevel = (ccTextBox)o;
		if (flag && Conversions.ToInteger(txtFrom.Text) > Conversions.ToInteger(txtEnd.Text))
		{
			modMessages.GreaterError("End", "From");
			flag = false;
			txtFrom.Focus();
		}
		if (flag)
		{
			array[0] = intPublicEmployeeCode;
			array[1] = cmbLevel.Text.Trim();
			array[2] = txtSchool.Text.Trim();
			DataRow dataRow = dataTable.Rows.Find(array);
			if (dataRow != null)
			{
				modMessages.ItemInError();
				cmbLevel.Focus();
				return;
			}
			dataRow = dataTable.NewRow();
			dataRow["employee_code"] = intPublicEmployeeCode;
			dataRow["school_level"] = cmbLevel.Text.Trim();
			dataRow["school"] = txtSchool.Text.Trim();
			dataRow["from_date"] = txtFrom.Text.Trim();
			dataRow["end_date"] = txtEnd.Text.Trim();
			dataRow["course"] = txtCourse.Text.Trim();
			dataRow["highest_level"] = txtHighestLevel.Text.Trim();
			dataTable.Rows.Add(dataRow);
			RefreshButton();
			cmbLevel.SelectedIndex = 0;
			txtSchool.Clear();
			txtFrom.Clear();
			txtEnd.Clear();
			txtCourse.Clear();
			txtHighestLevel.Clear();
			cmbLevel.Focus();
		}
	}

	private void RecordEducationOut()
	{
		object[] array = new object[3];
		DataTable dataTable = myDSEducationGrid.Tables["Employee_Education"];
		array[0] = RuntimeHelpers.GetObjectValue(grdEducation[0, grdEducation.CurrentCell.RowIndex].Value);
		array[1] = RuntimeHelpers.GetObjectValue(grdEducation[1, grdEducation.CurrentCell.RowIndex].Value);
		array[2] = RuntimeHelpers.GetObjectValue(grdEducation[2, grdEducation.CurrentCell.RowIndex].Value);
		cmbLevel.Text = Strings.Trim(Conversions.ToString(grdEducation[1, grdEducation.CurrentCell.RowIndex].Value));
		txtSchool.Text = Strings.Trim(Conversions.ToString(grdEducation[2, grdEducation.CurrentCell.RowIndex].Value));
		txtFrom.Text = Strings.Trim(Conversions.ToString(grdEducation[3, grdEducation.CurrentCell.RowIndex].Value));
		txtEnd.Text = Strings.Trim(Conversions.ToString(grdEducation[4, grdEducation.CurrentCell.RowIndex].Value));
		txtCourse.Text = Strings.Trim(Conversions.ToString(grdEducation[5, grdEducation.CurrentCell.RowIndex].Value));
		txtHighestLevel.Text = Strings.Trim(Conversions.ToString(grdEducation[6, grdEducation.CurrentCell.RowIndex].Value));
		dataTable.Rows.Find(array)?.Delete();
		RefreshButton();
		cmbLevel.Focus();
	}

	private void RecordPastIn()
	{
		object[] array = new object[2];
		bool flag = true;
		DataTable dataTable = myDSPastGrid.Tables["Employee_Past_Employment"];
		txtCompany.Text = Strings.Replace(txtCompany.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtCompanyAddress.Text = Strings.Replace(txtCompanyAddress.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtPosition.Text = Strings.Replace(txtPosition.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtInclusiveDate.Text = Strings.Replace(txtInclusiveDate.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtReasonLeaving.Text = Strings.Replace(txtReasonLeaving.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		string strFieldName = lblCompany.Text;
		TextBox o = txtCompany;
		modValidation.NotBlank(strFieldName, ref flag, ref o);
		txtCompany = (ccTextBox)o;
		string strFieldName2 = lblCompanyAddress.Text;
		o = txtCompanyAddress;
		modValidation.NotBlank(strFieldName2, ref flag, ref o);
		txtCompanyAddress = (ccTextBox)o;
		string strFieldName3 = lblPosition.Text;
		o = txtPosition;
		modValidation.NotBlank(strFieldName3, ref flag, ref o);
		txtPosition = (ccTextBox)o;
		string strFieldName4 = lblInclusiveDate.Text;
		o = txtInclusiveDate;
		modValidation.NotBlank(strFieldName4, ref flag, ref o);
		txtInclusiveDate = (ccTextBox)o;
		if (flag)
		{
			array[0] = intPublicEmployeeCode;
			array[1] = txtCompany.Text;
			DataRow dataRow = dataTable.Rows.Find(array);
			if (dataRow != null)
			{
				modMessages.ItemInError();
				txtCompany.Focus();
				return;
			}
			dataRow = dataTable.NewRow();
			dataRow["employee_code"] = intPublicEmployeeCode;
			dataRow["company"] = txtCompany.Text.Trim();
			dataRow["address"] = txtCompanyAddress.Text.Trim();
			dataRow["position"] = txtPosition.Text.Trim();
			dataRow["inclusive_date"] = txtInclusiveDate.Text.Trim();
			dataRow["reason_leaving"] = txtReasonLeaving.Text.Trim();
			dataTable.Rows.Add(dataRow);
			RefreshButton();
			txtCompany.Clear();
			txtCompanyAddress.Clear();
			txtPosition.Clear();
			txtInclusiveDate.Clear();
			txtReasonLeaving.Clear();
			txtCompany.Focus();
		}
	}

	private void RecordPastOut()
	{
		object[] array = new object[2];
		DataTable dataTable = myDSPastGrid.Tables["Employee_Past_Employment"];
		array[0] = RuntimeHelpers.GetObjectValue(grdPastEmployment[0, grdPastEmployment.CurrentCell.RowIndex].Value);
		array[1] = RuntimeHelpers.GetObjectValue(grdPastEmployment[1, grdPastEmployment.CurrentCell.RowIndex].Value);
		txtCompany.Text = Strings.Trim(Conversions.ToString(grdPastEmployment[1, grdPastEmployment.CurrentCell.RowIndex].Value));
		txtCompanyAddress.Text = Strings.Trim(Conversions.ToString(grdPastEmployment[2, grdPastEmployment.CurrentCell.RowIndex].Value));
		txtPosition.Text = Strings.Trim(Conversions.ToString(grdPastEmployment[3, grdPastEmployment.CurrentCell.RowIndex].Value));
		txtInclusiveDate.Text = Strings.Trim(Conversions.ToString(grdPastEmployment[4, grdPastEmployment.CurrentCell.RowIndex].Value));
		txtReasonLeaving.Text = Strings.Trim(Conversions.ToString(grdPastEmployment[5, grdPastEmployment.CurrentCell.RowIndex].Value));
		dataTable.Rows.Find(array)?.Delete();
		RefreshButton();
		txtCompany.Focus();
	}

	private void RecordChildIn()
	{
		object[] array = new object[2];
		bool flag = true;
		DataTable dataTable = myDSChildGrid.Tables["Employee_Child"];
		txtChildrenName.Text = Strings.Replace(txtChildrenName.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtChildrenSchool.Text = Strings.Replace(txtChildrenSchool.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtChildrenOccupation.Text = Strings.Replace(txtChildrenOccupation.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		string strFieldName = lblChildrenName.Text;
		TextBox o = txtChildrenName;
		modValidation.NotBlank(strFieldName, ref flag, ref o);
		txtChildrenName = (ccTextBox)o;
		if (flag)
		{
			array[0] = intPublicEmployeeCode;
			array[1] = txtChildrenName.Text.Trim();
			DataRow dataRow = dataTable.Rows.Find(array);
			if (dataRow != null)
			{
				modMessages.ItemInError();
				txtChildrenName.Focus();
				return;
			}
			dataRow = dataTable.NewRow();
			dataRow["employee_code"] = intPublicEmployeeCode;
			dataRow["children"] = txtChildrenName.Text.Trim();
			dataRow["birthdate"] = Strings.Format(dtpChildrenBirthdate.Value, "MM/dd/yyyy");
			dataRow["school"] = txtChildrenSchool.Text.Trim();
			dataRow["occupation"] = txtChildrenOccupation.Text.Trim();
			dataTable.Rows.Add(dataRow);
			RefreshButton();
			txtChildrenName.Clear();
			dtpChildrenBirthdate.Value = DateAndTime.Now;
			txtChildrenSchool.Clear();
			txtChildrenOccupation.Clear();
			txtChildrenName.Focus();
		}
	}

	private void RecordChildOut()
	{
		object[] array = new object[2];
		DataTable dataTable = myDSChildGrid.Tables["Employee_Child"];
		array[0] = RuntimeHelpers.GetObjectValue(grdChildren[0, grdChildren.CurrentCell.RowIndex].Value);
		array[1] = RuntimeHelpers.GetObjectValue(grdChildren[1, grdChildren.CurrentCell.RowIndex].Value);
		txtChildrenName.Text = Strings.Trim(Conversions.ToString(grdChildren[1, grdChildren.CurrentCell.RowIndex].Value));
		dtpChildrenBirthdate.Value = Conversions.ToDate(grdChildren[2, grdChildren.CurrentCell.RowIndex].Value);
		txtChildrenSchool.Text = Strings.Trim(Conversions.ToString(grdChildren[3, grdChildren.CurrentCell.RowIndex].Value));
		txtChildrenOccupation.Text = Strings.Trim(Conversions.ToString(grdChildren[4, grdChildren.CurrentCell.RowIndex].Value));
		dataTable.Rows.Find(array)?.Delete();
		RefreshButton();
		txtChildrenName.Focus();
	}

	private void RecordNextIn()
	{
		object[] array = new object[2];
		bool flag = true;
		DataTable dataTable = myDSNextGrid.Tables["Employee_Next_Kin"];
		txtNextKin.Text = Strings.Replace(txtNextKin.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtNextSchool.Text = Strings.Replace(txtNextSchool.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtNextOccupation.Text = Strings.Replace(txtNextOccupation.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		string strFieldName = lblNextName.Text;
		TextBox o = txtNextKin;
		modValidation.NotBlank(strFieldName, ref flag, ref o);
		txtNextKin = (ccTextBox)o;
		if (flag)
		{
			array[0] = intPublicEmployeeCode;
			array[1] = txtNextKin.Text.Trim();
			DataRow dataRow = dataTable.Rows.Find(array);
			if (dataRow != null)
			{
				modMessages.ItemInError();
				txtNextKin.Focus();
				return;
			}
			dataRow = dataTable.NewRow();
			dataRow["employee_code"] = intPublicEmployeeCode;
			dataRow["next_kin"] = txtNextKin.Text.Trim();
			dataRow["relation"] = cmbRelation.Text.Trim();
			dataRow["birthdate"] = Strings.Format(dtpNextKin.Value, "MM/dd/yyyy");
			dataRow["school"] = txtNextSchool.Text.Trim();
			dataRow["occupation"] = txtNextOccupation.Text.Trim();
			dataTable.Rows.Add(dataRow);
			RefreshButton();
			txtNextKin.Clear();
			dtpNextKin.Value = DateAndTime.Now;
			txtNextSchool.Clear();
			txtNextOccupation.Clear();
			txtNextKin.Focus();
		}
	}

	private void RecordNextOut()
	{
		object[] array = new object[2];
		DataTable dataTable = myDSNextGrid.Tables["Employee_Next_Kin"];
		array[0] = RuntimeHelpers.GetObjectValue(grdNextKin[0, grdNextKin.CurrentCell.RowIndex].Value);
		array[1] = RuntimeHelpers.GetObjectValue(grdNextKin[1, grdNextKin.CurrentCell.RowIndex].Value);
		txtChildrenName.Text = Strings.Trim(Conversions.ToString(grdNextKin[1, grdNextKin.CurrentCell.RowIndex].Value));
		cmbRelation.Text = Strings.Trim(Conversions.ToString(grdNextKin[2, grdNextKin.CurrentCell.RowIndex].Value));
		dtpChildrenBirthdate.Value = Conversions.ToDate(grdNextKin[3, grdNextKin.CurrentCell.RowIndex].Value);
		txtChildrenSchool.Text = Strings.Trim(Conversions.ToString(grdNextKin[4, grdNextKin.CurrentCell.RowIndex].Value));
		txtChildrenOccupation.Text = Strings.Trim(Conversions.ToString(grdNextKin[5, grdNextKin.CurrentCell.RowIndex].Value));
		dataTable.Rows.Find(array)?.Delete();
		RefreshButton();
		txtNextKin.Focus();
	}

	private void RecordIDIn()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[3];
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.Connection = sqlConnection;
		bool flag = true;
		DataTable dataTable = myDSIDGrid.Tables["Employee_Other_ID"];
		txtNumber.Text = Strings.Replace(txtNumber.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtRemark.Text = Strings.Replace(txtRemark.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		if (Operators.CompareString(cmbType.Text, null, TextCompare: false) == 0)
		{
			modMessages.BlankError(lblIDType.Text);
			flag = false;
			cmbType.Focus();
		}
		string strFieldName = lblNumber.Text;
		TextBox o = txtNumber;
		modValidation.NotBlank(strFieldName, ref flag, ref o);
		txtNumber = (ccTextBox)o;
		string strFieldName2 = lblIssue.Text;
		string strFieldName3 = lblExpiry.Text;
		DateTimePicker o2 = dtpIssue;
		DateTimePicker p = dtpExpiry;
		modValidation.NotDateRange(strFieldName2, strFieldName3, ref flag, ref o2, ref p);
		dtpExpiry = p;
		dtpIssue = o2;
		if (flag)
		{
			if (intPublicEmployeeCode == 0)
			{
				sqlConnection.Open();
				sqlCommand.CommandText = "SELECT * FROM Employee_Other_ID WHERE type = '" + cmbType.Text.Trim() + "' AND number = '" + txtNumber.Text.Trim() + "'";
				SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					flag = false;
					modMessages.ExistError(cmbType.Text.Trim());
					txtNumber.Focus();
				}
				sqlDataReader.Close();
				sqlConnection.Close();
			}
			else
			{
				sqlConnection.Open();
				sqlCommand.CommandText = "SELECT * FROM Employee_Other_ID WHERE employee_code <> " + Conversions.ToString(intPublicEmployeeCode) + " AND type = '" + cmbType.Text.Trim() + "' AND number = '" + txtNumber.Text.Trim() + "'";
				SqlDataReader sqlDataReader2 = sqlCommand.ExecuteReader();
				if (sqlDataReader2.Read())
				{
					flag = false;
					modMessages.ExistError(cmbType.Text.Trim());
					txtNumber.Focus();
				}
				sqlDataReader2.Close();
				sqlConnection.Close();
			}
		}
		if (flag)
		{
			array[0] = intPublicEmployeeCode;
			array[1] = cmbType.Text.Trim();
			array[2] = txtNumber.Text.Trim();
			DataRow dataRow = dataTable.Rows.Find(array);
			if (dataRow != null)
			{
				modMessages.ItemInError();
				cmbType.Focus();
				return;
			}
			dataRow = dataTable.NewRow();
			dataRow["employee_code"] = intPublicEmployeeCode;
			dataRow["type"] = cmbType.Text.Trim();
			dataRow["number"] = txtNumber.Text.Trim();
			dataRow["issue_date"] = dtpIssue.Value;
			dataRow["expiry_date"] = dtpExpiry.Value;
			dataRow["remark"] = txtRemark.Text.Trim();
			dataTable.Rows.Add(dataRow);
			RefreshButton();
			cmbType.SelectedIndex = 0;
			txtNumber.Clear();
			txtFrom.Clear();
			txtEnd.Clear();
			txtRemark.Clear();
			cmbType.Focus();
		}
	}

	private void RecordIDOut()
	{
		object[] array = new object[3];
		DataTable dataTable = myDSIDGrid.Tables["Employee_Other_ID"];
		array[0] = RuntimeHelpers.GetObjectValue(grdOtherID[0, grdOtherID.CurrentCell.RowIndex].Value);
		array[1] = RuntimeHelpers.GetObjectValue(grdOtherID[1, grdOtherID.CurrentCell.RowIndex].Value);
		array[2] = RuntimeHelpers.GetObjectValue(grdOtherID[2, grdOtherID.CurrentCell.RowIndex].Value);
		cmbType.Text = Strings.Trim(Conversions.ToString(grdOtherID[1, grdOtherID.CurrentCell.RowIndex].Value));
		txtNumber.Text = Strings.Trim(Conversions.ToString(grdOtherID[2, grdOtherID.CurrentCell.RowIndex].Value));
		dtpIssue.Value = Conversions.ToDate(grdOtherID[3, grdOtherID.CurrentCell.RowIndex].Value);
		dtpExpiry.Value = Conversions.ToDate(grdOtherID[4, grdOtherID.CurrentCell.RowIndex].Value);
		txtRemark.Text = Strings.Trim(Conversions.ToString(grdOtherID[5, grdOtherID.CurrentCell.RowIndex].Value));
		dataTable.Rows.Find(array)?.Delete();
		RefreshButton();
		cmbType.Focus();
	}

	private void RecordCharacterIn()
	{
		object[] array = new object[2];
		bool flag = true;
		DataTable dataTable = myDSCharacterGrid.Tables["Employee_Character"];
		txtCharacterName.Text = Strings.Replace(txtCharacterName.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtCharacterCompany.Text = Strings.Replace(txtCharacterCompany.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtCharacterPosition.Text = Strings.Replace(txtCharacterPosition.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtCharacterRelation.Text = Strings.Replace(txtCharacterRelation.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		string strFieldName = lblCharacterName.Text;
		TextBox o = txtCharacterName;
		modValidation.NotBlank(strFieldName, ref flag, ref o);
		txtCharacterName = (ccTextBox)o;
		string strFieldName2 = lblCharacterCompany.Text;
		o = txtCharacterCompany;
		modValidation.NotBlank(strFieldName2, ref flag, ref o);
		txtCharacterCompany = (ccTextBox)o;
		string strFieldName3 = lblCharacterPosition.Text;
		o = txtCharacterPosition;
		modValidation.NotBlank(strFieldName3, ref flag, ref o);
		txtCharacterPosition = (ccTextBox)o;
		if (!flag)
		{
			return;
		}
		array[0] = intPublicEmployeeCode;
		array[1] = txtCharacterName.Text.Trim();
		DataRow dataRow = dataTable.Rows.Find(array);
		if (dataRow != null)
		{
			modMessages.ItemInError();
			txtCharacterName.Focus();
			return;
		}
		dataRow = dataTable.NewRow();
		dataRow["employee_code"] = intPublicEmployeeCode;
		dataRow["name"] = txtCharacterName.Text.Trim();
		dataRow["company"] = txtCharacterCompany.Text.Trim();
		dataRow["position"] = txtCharacterPosition.Text.Trim();
		dataRow["relation"] = txtCharacterRelation.Text.Trim();
		string left = cmbContacted.Text.Trim();
		if (Operators.CompareString(left, "Yes", TextCompare: false) != 0)
		{
			if (Operators.CompareString(left, "No", TextCompare: false) == 0)
			{
				dataRow["contacted"] = "N";
			}
		}
		else
		{
			dataRow["contacted"] = "Y";
		}
		dataTable.Rows.Add(dataRow);
		RefreshButton();
		txtCharacterName.Clear();
		txtCharacterCompany.Clear();
		txtCharacterPosition.Clear();
		txtCharacterRelation.Clear();
		txtCharacterName.Focus();
	}

	private void RecordCharacterOut()
	{
		object[] array = new object[2];
		DataTable dataTable = myDSCharacterGrid.Tables["Employee_Character"];
		array[0] = RuntimeHelpers.GetObjectValue(grdCharacter[0, grdCharacter.CurrentCell.RowIndex].Value);
		array[1] = RuntimeHelpers.GetObjectValue(grdCharacter[1, grdCharacter.CurrentCell.RowIndex].Value);
		txtCharacterName.Text = Strings.Trim(Conversions.ToString(grdCharacter[1, grdCharacter.CurrentCell.RowIndex].Value));
		txtCharacterCompany.Text = Strings.Trim(Conversions.ToString(grdCharacter[2, grdCharacter.CurrentCell.RowIndex].Value));
		txtCharacterPosition.Text = Strings.Trim(Conversions.ToString(grdCharacter[3, grdCharacter.CurrentCell.RowIndex].Value));
		txtCharacterRelation.Text = Strings.Trim(Conversions.ToString(grdCharacter[4, grdCharacter.CurrentCell.RowIndex].Value));
		string left = Strings.Trim(Conversions.ToString(grdCharacter[5, grdCharacter.CurrentCell.RowIndex].Value));
		if (Operators.CompareString(left, "Y", TextCompare: false) != 0)
		{
			if (Operators.CompareString(left, "N", TextCompare: false) == 0)
			{
				cmbContacted.Text = "No";
			}
		}
		else
		{
			cmbContacted.Text = "Yes";
		}
		dataTable.Rows.Find(array)?.Delete();
		RefreshButton();
		txtCharacterName.Focus();
	}

	private void RecordMembershipIn()
	{
		object[] array = new object[2];
		bool flag = true;
		DataTable dataTable = myDSMembershipGrid.Tables["Employee_Reference"];
		txtPolicyNo.Text = Strings.Replace(txtPolicyNo.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		string strFieldName = lblPolicyNo.Text;
		TextBox o = txtPolicyNo;
		modValidation.NotBlank(strFieldName, ref flag, ref o);
		txtPolicyNo = (ccTextBox)o;
		if (Operators.ConditionalCompareObjectEqual(cmbCompany.SelectedValue, 0, TextCompare: false))
		{
			modMessages.BlankError("COMPANY");
		}
		if (flag)
		{
			array[0] = intPublicEmployeeCode;
			array[1] = RuntimeHelpers.GetObjectValue(cmbCompany.SelectedValue);
			DataRow dataRow = dataTable.Rows.Find(array);
			if (dataRow != null)
			{
				modMessages.ItemInError();
				cmbCompany.Focus();
				return;
			}
			dataRow = dataTable.NewRow();
			dataRow["employee_code"] = intPublicEmployeeCode;
			dataRow["other_company_code"] = RuntimeHelpers.GetObjectValue(cmbCompany.SelectedValue);
			dataRow["company_name"] = cmbCompany.Text.Trim();
			dataRow["membership_no"] = txtPolicyNo.Text.Trim();
			dataTable.Rows.Add(dataRow);
			RefreshButton();
			txtPolicyNo.Clear();
			cmbCompany.Focus();
		}
	}

	private void RecordMembershipOut()
	{
		object[] array = new object[2];
		DataTable dataTable = myDSMembershipGrid.Tables["Employee_Reference"];
		array[0] = RuntimeHelpers.GetObjectValue(grdMembership[0, grdMembership.CurrentCell.RowIndex].Value);
		array[1] = RuntimeHelpers.GetObjectValue(grdMembership[1, grdMembership.CurrentCell.RowIndex].Value);
		cmbCompany.SelectedValue = RuntimeHelpers.GetObjectValue(grdMembership[1, grdMembership.CurrentCell.RowIndex].Value);
		txtPolicyNo.Text = Conversions.ToString(grdMembership[3, grdMembership.CurrentCell.RowIndex].Value);
		dataTable.Rows.Find(array)?.Delete();
		RefreshButton();
		cmbCompany.Focus();
	}

	public void RefreshButton()
	{
		switch (tabInfo.SelectedIndex)
		{
		case 0:
			if (grdEducation.RowCount > 0)
			{
				btnArrowUp.Enabled = true;
			}
			else
			{
				btnArrowUp.Enabled = false;
			}
			break;
		case 1:
			if (grdPastEmployment.RowCount > 0)
			{
				btnArrowUp.Enabled = true;
			}
			else
			{
				btnArrowUp.Enabled = false;
			}
			break;
		case 2:
			if (grdChildren.RowCount > 0)
			{
				btnArrowUp.Enabled = true;
			}
			else
			{
				btnArrowUp.Enabled = false;
			}
			break;
		case 3:
			if (grdNextKin.RowCount > 0)
			{
				btnArrowUp.Enabled = true;
			}
			else
			{
				btnArrowUp.Enabled = false;
			}
			break;
		case 4:
			if (grdOtherID.RowCount > 0)
			{
				btnArrowUp.Enabled = true;
			}
			else
			{
				btnArrowUp.Enabled = false;
			}
			break;
		case 5:
			if (grdCharacter.RowCount > 0)
			{
				btnArrowUp.Enabled = true;
			}
			else
			{
				btnArrowUp.Enabled = false;
			}
			break;
		case 6:
			if (grdMembership.RowCount > 0)
			{
				btnArrowUp.Enabled = true;
			}
			else
			{
				btnArrowUp.Enabled = false;
			}
			break;
		}
	}

	public void ValidateData(ref bool blnPass)
	{
		txtReligion.Text = Strings.Replace(txtReligion.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtNationality.Text = Strings.Replace(txtNationality.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtHeight.Text = Strings.Replace(txtHeight.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtWeight.Text = Strings.Replace(txtWeight.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtBloodType.Text = Strings.Replace(txtBloodType.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtKnownIllness.Text = Strings.Replace(txtKnownIllness.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtAllergies.Text = Strings.Replace(txtAllergies.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtMaintenance.Text = Strings.Replace(txtMaintenance.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtSpouseName.Text = Strings.Replace(txtSpouseName.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtSpouseOccupation.Text = Strings.Replace(txtSpouseOccupation.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtSpouseCompany.Text = Strings.Replace(txtSpouseCompany.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtFatherName.Text = Strings.Replace(txtFatherName.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtFatherOccupation.Text = Strings.Replace(txtFatherOccupation.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtFatherPhone.Text = Strings.Replace(txtFatherPhone.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtMotherName.Text = Strings.Replace(txtMotherName.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtMotherOccupation.Text = Strings.Replace(txtMotherOccupation.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtMotherPhone.Text = Strings.Replace(txtMotherPhone.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtParentAddress.Text = Strings.Replace(txtParentAddress.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
	}

	private void frmRFEmployeeChildren_Load(object sender, EventArgs e)
	{
		txtChildrenName.lblAssign = lblChildrenName;
		txtPolicyNo.lblAssign = lblPolicyNo;
		ComboBox o = cmbCompany;
		modFunctions.FillGlobalCombo("Other Company", ref o, "", "", "");
		cmbCompany = o;
	}

	private void tabInfo_SelectedIndexChanged(object sender, EventArgs e)
	{
		switch (tabInfo.SelectedIndex)
		{
		case 0:
			if (grdEducation.RowCount > 0)
			{
				btnArrowUp.Enabled = true;
			}
			else
			{
				btnArrowUp.Enabled = false;
			}
			break;
		case 1:
			if (grdPastEmployment.RowCount > 0)
			{
				btnArrowUp.Enabled = true;
			}
			else
			{
				btnArrowUp.Enabled = false;
			}
			break;
		case 2:
			if (grdChildren.RowCount > 0)
			{
				btnArrowUp.Enabled = true;
			}
			else
			{
				btnArrowUp.Enabled = false;
			}
			break;
		case 3:
			if (grdNextKin.RowCount > 0)
			{
				btnArrowUp.Enabled = true;
			}
			else
			{
				btnArrowUp.Enabled = false;
			}
			break;
		case 4:
			if (grdOtherID.RowCount > 0)
			{
				btnArrowUp.Enabled = true;
			}
			else
			{
				btnArrowUp.Enabled = false;
			}
			break;
		case 5:
			if (grdCharacter.RowCount > 0)
			{
				btnArrowUp.Enabled = true;
			}
			else
			{
				btnArrowUp.Enabled = false;
			}
			break;
		case 6:
			if (grdMembership.RowCount > 0)
			{
				btnArrowUp.Enabled = true;
			}
			else
			{
				btnArrowUp.Enabled = false;
			}
			break;
		}
	}
}
