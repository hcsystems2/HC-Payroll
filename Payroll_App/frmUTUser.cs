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
public class frmUTUser : frmAUD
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
	[AccessedThroughProperty("lblAlias")]
	private Label _lblAlias;

	[CompilerGenerated]
	[AccessedThroughProperty("txtAlias")]
	private ccTextBox _txtAlias;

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
	[AccessedThroughProperty("txtPassword")]
	private ccTextBox _txtPassword;

	[CompilerGenerated]
	[AccessedThroughProperty("lblRetypePassword")]
	private Label _lblRetypePassword;

	[CompilerGenerated]
	[AccessedThroughProperty("txtRetypePassword")]
	private ccTextBox _txtRetypePassword;

	[CompilerGenerated]
	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPassword")]
	private Label _lblPassword;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbPosition")]
	private ComboBox _cmbPosition;

	[CompilerGenerated]
	[AccessedThroughProperty("grpPosition")]
	private GroupBox _grpPosition;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCompanyPosition")]
	private Label _lblCompanyPosition;

	[CompilerGenerated]
	[AccessedThroughProperty("txtCompanyPosition")]
	private ccTextBox _txtCompanyPosition;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDepartment")]
	private Label _lblDepartment;

	[CompilerGenerated]
	[AccessedThroughProperty("txtDepartment")]
	private ccTextBox _txtDepartment;

	[CompilerGenerated]
	[AccessedThroughProperty("txtCode")]
	private ccTextBox _txtCode;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCodeNumber")]
	private Label _lblCodeNumber;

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
	[AccessedThroughProperty("lblActive")]
	private Label _lblActive;

	[CompilerGenerated]
	[AccessedThroughProperty("grpAccess")]
	private GroupBox _grpAccess;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAllDepartment")]
	private Label _lblAllDepartment;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlAllDepartment")]
	private Panel _pnlAllDepartment;

	[CompilerGenerated]
	[AccessedThroughProperty("optDepartmentNo")]
	private RadioButton _optDepartmentNo;

	[CompilerGenerated]
	[AccessedThroughProperty("optDepartmentYes")]
	private RadioButton _optDepartmentYes;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbDepartmentHandle")]
	private ComboBox _cmbDepartmentHandle;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDepartmentHandle")]
	private Label _lblDepartmentHandle;

	[CompilerGenerated]
	[AccessedThroughProperty("btnArrowDown")]
	private ccArrowDownButton _btnArrowDown;

	[CompilerGenerated]
	[AccessedThroughProperty("btnArrowUp")]
	private ccArrowUpButton _btnArrowUp;

	[CompilerGenerated]
	[AccessedThroughProperty("grdDetail")]
	private DataGridView _grdDetail;

	[CompilerGenerated]
	[AccessedThroughProperty("colUserCode")]
	private DataGridViewTextBoxColumn _colUserCode;

	[CompilerGenerated]
	[AccessedThroughProperty("colDepartmentCode")]
	private DataGridViewTextBoxColumn _colDepartmentCode;

	[CompilerGenerated]
	[AccessedThroughProperty("colDepartmentName")]
	private DataGridViewTextBoxColumn _colDepartmentName;

	private bool blnPass;

	public SqlDataAdapter myDAGrid;

	public DataSet myDSGrid;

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

	internal virtual ccTextBox txtPassword
	{
		[CompilerGenerated]
		get
		{
			return _txtPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtPassword = value;
		}
	}

	internal virtual Label lblRetypePassword
	{
		[CompilerGenerated]
		get
		{
			return _lblRetypePassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblRetypePassword = value;
		}
	}

	internal virtual ccTextBox txtRetypePassword
	{
		[CompilerGenerated]
		get
		{
			return _txtRetypePassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtRetypePassword = value;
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

	internal virtual Label lblPassword
	{
		[CompilerGenerated]
		get
		{
			return _lblPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblPassword = value;
		}
	}

	protected virtual ComboBox cmbPosition
	{
		[CompilerGenerated]
		get
		{
			return _cmbPosition;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbPosition = value;
		}
	}

	internal virtual GroupBox grpPosition
	{
		[CompilerGenerated]
		get
		{
			return _grpPosition;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpPosition = value;
		}
	}

	internal virtual Label lblCompanyPosition
	{
		[CompilerGenerated]
		get
		{
			return _lblCompanyPosition;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCompanyPosition = value;
		}
	}

	internal virtual ccTextBox txtCompanyPosition
	{
		[CompilerGenerated]
		get
		{
			return _txtCompanyPosition;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtCompanyPosition = value;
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

	internal virtual ccTextBox txtDepartment
	{
		[CompilerGenerated]
		get
		{
			return _txtDepartment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtDepartment = value;
		}
	}

	internal virtual ccTextBox txtCode
	{
		[CompilerGenerated]
		get
		{
			return _txtCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtCode = value;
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
			_optNo = value;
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
			_optYes = value;
		}
	}

	internal virtual Label lblActive
	{
		[CompilerGenerated]
		get
		{
			return _lblActive;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblActive = value;
		}
	}

	internal virtual GroupBox grpAccess
	{
		[CompilerGenerated]
		get
		{
			return _grpAccess;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpAccess = value;
		}
	}

	internal virtual Label lblAllDepartment
	{
		[CompilerGenerated]
		get
		{
			return _lblAllDepartment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAllDepartment = value;
		}
	}

	internal virtual Panel pnlAllDepartment
	{
		[CompilerGenerated]
		get
		{
			return _pnlAllDepartment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlAllDepartment = value;
		}
	}

	internal virtual RadioButton optDepartmentNo
	{
		[CompilerGenerated]
		get
		{
			return _optDepartmentNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optDepartmentNo_CheckedChanged;
			RadioButton radioButton = _optDepartmentNo;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optDepartmentNo = value;
			radioButton = _optDepartmentNo;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optDepartmentYes
	{
		[CompilerGenerated]
		get
		{
			return _optDepartmentYes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optDepartmentYes_CheckedChanged;
			RadioButton radioButton = _optDepartmentYes;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optDepartmentYes = value;
			radioButton = _optDepartmentYes;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	protected virtual ComboBox cmbDepartmentHandle
	{
		[CompilerGenerated]
		get
		{
			return _cmbDepartmentHandle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbDepartmentHandle = value;
		}
	}

	internal virtual Label lblDepartmentHandle
	{
		[CompilerGenerated]
		get
		{
			return _lblDepartmentHandle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDepartmentHandle = value;
		}
	}

	protected virtual ccArrowDownButton btnArrowDown
	{
		[CompilerGenerated]
		get
		{
			return _btnArrowDown;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnArrowDown_Click;
			ccArrowDownButton ccArrowDownButton2 = _btnArrowDown;
			if (ccArrowDownButton2 != null)
			{
				ccArrowDownButton2.Click -= value2;
			}
			_btnArrowDown = value;
			ccArrowDownButton2 = _btnArrowDown;
			if (ccArrowDownButton2 != null)
			{
				ccArrowDownButton2.Click += value2;
			}
		}
	}

	protected virtual ccArrowUpButton btnArrowUp
	{
		[CompilerGenerated]
		get
		{
			return _btnArrowUp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnArrowUp_Click;
			ccArrowUpButton ccArrowUpButton2 = _btnArrowUp;
			if (ccArrowUpButton2 != null)
			{
				ccArrowUpButton2.Click -= value2;
			}
			_btnArrowUp = value;
			ccArrowUpButton2 = _btnArrowUp;
			if (ccArrowUpButton2 != null)
			{
				ccArrowUpButton2.Click += value2;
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
			_grdDetail = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colUserCode
	{
		[CompilerGenerated]
		get
		{
			return _colUserCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colUserCode = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colDepartmentCode
	{
		[CompilerGenerated]
		get
		{
			return _colDepartmentCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colDepartmentCode = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colDepartmentName
	{
		[CompilerGenerated]
		get
		{
			return _colDepartmentName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colDepartmentName = value;
		}
	}

	public frmUTUser()
	{
		Activated += frmUTUser_Activated;
		Load += frmUTUser_Load;
		myDAGrid = new SqlDataAdapter();
		myDSGrid = new DataSet();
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
		this._grpPosition = new System.Windows.Forms.GroupBox();
		this._lblCompanyPosition = new System.Windows.Forms.Label();
		this._txtCompanyPosition = new Payroll_App.ccTextBox();
		this._lblDepartment = new System.Windows.Forms.Label();
		this._txtDepartment = new Payroll_App.ccTextBox();
		this._grpAccount = new System.Windows.Forms.GroupBox();
		this._pnlActive = new System.Windows.Forms.Panel();
		this._optNo = new System.Windows.Forms.RadioButton();
		this._optYes = new System.Windows.Forms.RadioButton();
		this._lblActive = new System.Windows.Forms.Label();
		this._Label3 = new System.Windows.Forms.Label();
		this._lblPassword = new System.Windows.Forms.Label();
		this._txtPassword = new Payroll_App.ccTextBox();
		this._lblRetypePassword = new System.Windows.Forms.Label();
		this._txtRetypePassword = new Payroll_App.ccTextBox();
		this._cmbPosition = new System.Windows.Forms.ComboBox();
		this._grpContact = new System.Windows.Forms.GroupBox();
		this._lblEmail = new System.Windows.Forms.Label();
		this._txtEmail = new Payroll_App.ccTextBox();
		this._lblPhone = new System.Windows.Forms.Label();
		this._txtPhone = new Payroll_App.ccTextBox();
		this._grpName = new System.Windows.Forms.GroupBox();
		this._lblAlias = new System.Windows.Forms.Label();
		this._txtAlias = new Payroll_App.ccTextBox();
		this._lblLastName = new System.Windows.Forms.Label();
		this._txtLastName = new Payroll_App.ccTextBox();
		this._lblMiddleName = new System.Windows.Forms.Label();
		this._txtMiddleName = new Payroll_App.ccTextBox();
		this._lblFirstName = new System.Windows.Forms.Label();
		this._txtFirstName = new Payroll_App.ccTextBox();
		this._lblCode = new System.Windows.Forms.Label();
		this._txtCode = new Payroll_App.ccTextBox();
		this._lblCodeNumber = new System.Windows.Forms.Label();
		this._grpAccess = new System.Windows.Forms.GroupBox();
		this._lblAllDepartment = new System.Windows.Forms.Label();
		this._btnArrowDown = new Payroll_App.ccArrowDownButton();
		this._grdDetail = new System.Windows.Forms.DataGridView();
		this._colUserCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colDepartmentCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colDepartmentName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._pnlAllDepartment = new System.Windows.Forms.Panel();
		this._optDepartmentNo = new System.Windows.Forms.RadioButton();
		this._optDepartmentYes = new System.Windows.Forms.RadioButton();
		this._lblDepartmentHandle = new System.Windows.Forms.Label();
		this._btnArrowUp = new Payroll_App.ccArrowUpButton();
		this._cmbDepartmentHandle = new System.Windows.Forms.ComboBox();
		this._pnlData.SuspendLayout();
		this._grpPosition.SuspendLayout();
		this._grpAccount.SuspendLayout();
		this._pnlActive.SuspendLayout();
		this._grpContact.SuspendLayout();
		this._grpName.SuspendLayout();
		this._grpAccess.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._grdDetail).BeginInit();
		this._pnlAllDepartment.SuspendLayout();
		base.SuspendLayout();
		this.btnAdd.FlatAppearance.BorderSize = 0;
		this.btnAdd.Location = new System.Drawing.Point(1027, 390);
		this.btnAdd.Margin = new System.Windows.Forms.Padding(4);
		this.btnUpdate.FlatAppearance.BorderSize = 0;
		this.btnUpdate.Location = new System.Drawing.Point(1026, 390);
		this.btnUpdate.Margin = new System.Windows.Forms.Padding(4);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(1083, 12);
		this.btnClose.Margin = new System.Windows.Forms.Padding(4);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(1051, 12);
		this.btnMinimize.Margin = new System.Windows.Forms.Padding(4);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Margin = new System.Windows.Forms.Padding(4);
		this.btnTitle.Size = new System.Drawing.Size(1031, 25);
		this.btnTitle.Text = "UTILITY - USER";
		this.btnDelete.FlatAppearance.BorderSize = 0;
		this.btnDelete.Location = new System.Drawing.Point(12, 390);
		this.btnDelete.Margin = new System.Windows.Forms.Padding(4);
		this.btnF2.FlatAppearance.BorderSize = 0;
		this.btnF2.Location = new System.Drawing.Point(963, 13);
		this.btnF5.FlatAppearance.BorderSize = 0;
		this.btnF5.Location = new System.Drawing.Point(870, 13);
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._grpPosition);
		this._pnlData.Controls.Add(this._grpAccount);
		this._pnlData.Controls.Add(this._grpContact);
		this._pnlData.Controls.Add(this._grpName);
		this._pnlData.Controls.Add(this._lblCode);
		this._pnlData.Controls.Add(this._txtCode);
		this._pnlData.Controls.Add(this._lblCodeNumber);
		this._pnlData.Controls.Add(this._grpAccess);
		this._pnlData.Location = new System.Drawing.Point(12, 65);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(1095, 318);
		this._pnlData.TabIndex = 0;
		this._grpPosition.Controls.Add(this._lblCompanyPosition);
		this._grpPosition.Controls.Add(this._txtCompanyPosition);
		this._grpPosition.Controls.Add(this._lblDepartment);
		this._grpPosition.Controls.Add(this._txtDepartment);
		this._grpPosition.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpPosition.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpPosition.Location = new System.Drawing.Point(380, 206);
		this._grpPosition.Name = "grpPosition";
		this._grpPosition.Size = new System.Drawing.Size(355, 98);
		this._grpPosition.TabIndex = 4;
		this._grpPosition.TabStop = false;
		this._grpPosition.Text = "Position Detail";
		this._lblCompanyPosition.AutoSize = true;
		this._lblCompanyPosition.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCompanyPosition.ForeColor = System.Drawing.Color.Black;
		this._lblCompanyPosition.Location = new System.Drawing.Point(6, 59);
		this._lblCompanyPosition.Name = "lblCompanyPosition";
		this._lblCompanyPosition.Size = new System.Drawing.Size(105, 15);
		this._lblCompanyPosition.TabIndex = 87;
		this._lblCompanyPosition.Text = "Company Position";
		this._txtCompanyPosition.BackColor = System.Drawing.Color.White;
		this._txtCompanyPosition.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtCompanyPosition.ForeColor = System.Drawing.Color.Black;
		this._txtCompanyPosition.Location = new System.Drawing.Point(125, 56);
		this._txtCompanyPosition.MaxLength = 30;
		this._txtCompanyPosition.Name = "txtCompanyPosition";
		this._txtCompanyPosition.Size = new System.Drawing.Size(218, 23);
		this._txtCompanyPosition.TabIndex = 1;
		this._lblDepartment.AutoSize = true;
		this._lblDepartment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDepartment.ForeColor = System.Drawing.Color.Black;
		this._lblDepartment.Location = new System.Drawing.Point(6, 25);
		this._lblDepartment.Name = "lblDepartment";
		this._lblDepartment.Size = new System.Drawing.Size(75, 15);
		this._lblDepartment.TabIndex = 85;
		this._lblDepartment.Text = "Department";
		this._txtDepartment.BackColor = System.Drawing.Color.White;
		this._txtDepartment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtDepartment.ForeColor = System.Drawing.Color.Black;
		this._txtDepartment.Location = new System.Drawing.Point(125, 24);
		this._txtDepartment.MaxLength = 30;
		this._txtDepartment.Name = "txtDepartment";
		this._txtDepartment.Size = new System.Drawing.Size(218, 23);
		this._txtDepartment.TabIndex = 0;
		this._grpAccount.Controls.Add(this._pnlActive);
		this._grpAccount.Controls.Add(this._lblActive);
		this._grpAccount.Controls.Add(this._Label3);
		this._grpAccount.Controls.Add(this._lblPassword);
		this._grpAccount.Controls.Add(this._txtPassword);
		this._grpAccount.Controls.Add(this._lblRetypePassword);
		this._grpAccount.Controls.Add(this._txtRetypePassword);
		this._grpAccount.Controls.Add(this._cmbPosition);
		this._grpAccount.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpAccount.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpAccount.Location = new System.Drawing.Point(380, 44);
		this._grpAccount.Name = "grpAccount";
		this._grpAccount.Size = new System.Drawing.Size(355, 156);
		this._grpAccount.TabIndex = 3;
		this._grpAccount.TabStop = false;
		this._grpAccount.Text = "Account Detail";
		this._pnlActive.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlActive.Controls.Add(this._optNo);
		this._pnlActive.Controls.Add(this._optYes);
		this._pnlActive.Location = new System.Drawing.Point(125, 120);
		this._pnlActive.Name = "pnlActive";
		this._pnlActive.Size = new System.Drawing.Size(108, 30);
		this._pnlActive.TabIndex = 3;
		this._optNo.AutoSize = true;
		this._optNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optNo.ForeColor = System.Drawing.Color.Black;
		this._optNo.Location = new System.Drawing.Point(59, 5);
		this._optNo.Name = "optNo";
		this._optNo.Size = new System.Drawing.Size(41, 19);
		this._optNo.TabIndex = 1;
		this._optNo.Text = "No";
		this._optNo.UseVisualStyleBackColor = true;
		this._optYes.AutoSize = true;
		this._optYes.Checked = true;
		this._optYes.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optYes.ForeColor = System.Drawing.Color.Black;
		this._optYes.Location = new System.Drawing.Point(10, 5);
		this._optYes.Name = "optYes";
		this._optYes.Size = new System.Drawing.Size(43, 19);
		this._optYes.TabIndex = 0;
		this._optYes.TabStop = true;
		this._optYes.Text = "Yes";
		this._optYes.UseVisualStyleBackColor = true;
		this._lblActive.AutoSize = true;
		this._lblActive.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblActive.ForeColor = System.Drawing.Color.Black;
		this._lblActive.Location = new System.Drawing.Point(6, 128);
		this._lblActive.Name = "lblActive";
		this._lblActive.Size = new System.Drawing.Size(41, 15);
		this._lblActive.TabIndex = 91;
		this._lblActive.Text = "Active";
		this._Label3.AutoSize = true;
		this._Label3.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._Label3.ForeColor = System.Drawing.Color.Black;
		this._Label3.Location = new System.Drawing.Point(6, 28);
		this._Label3.Name = "Label3";
		this._Label3.Size = new System.Drawing.Size(51, 15);
		this._Label3.TabIndex = 89;
		this._Label3.Text = "Position";
		this._lblPassword.AutoSize = true;
		this._lblPassword.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPassword.ForeColor = System.Drawing.Color.Black;
		this._lblPassword.Location = new System.Drawing.Point(6, 59);
		this._lblPassword.Name = "lblPassword";
		this._lblPassword.Size = new System.Drawing.Size(59, 15);
		this._lblPassword.TabIndex = 87;
		this._lblPassword.Text = "Password";
		this._txtPassword.BackColor = System.Drawing.Color.White;
		this._txtPassword.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtPassword.ForeColor = System.Drawing.Color.Black;
		this._txtPassword.Location = new System.Drawing.Point(125, 56);
		this._txtPassword.MaxLength = 20;
		this._txtPassword.Name = "txtPassword";
		this._txtPassword.PasswordChar = '*';
		this._txtPassword.Size = new System.Drawing.Size(218, 23);
		this._txtPassword.TabIndex = 1;
		this._lblRetypePassword.AutoSize = true;
		this._lblRetypePassword.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblRetypePassword.ForeColor = System.Drawing.Color.Black;
		this._lblRetypePassword.Location = new System.Drawing.Point(6, 91);
		this._lblRetypePassword.Name = "lblRetypePassword";
		this._lblRetypePassword.Size = new System.Drawing.Size(101, 15);
		this._lblRetypePassword.TabIndex = 85;
		this._lblRetypePassword.Text = "Retype Password";
		this._txtRetypePassword.BackColor = System.Drawing.Color.White;
		this._txtRetypePassword.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtRetypePassword.ForeColor = System.Drawing.Color.Black;
		this._txtRetypePassword.Location = new System.Drawing.Point(125, 88);
		this._txtRetypePassword.MaxLength = 20;
		this._txtRetypePassword.Name = "txtRetypePassword";
		this._txtRetypePassword.PasswordChar = '*';
		this._txtRetypePassword.Size = new System.Drawing.Size(218, 23);
		this._txtRetypePassword.TabIndex = 2;
		this._cmbPosition.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbPosition.DisplayMember = "name";
		this._cmbPosition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbPosition.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbPosition.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbPosition.ForeColor = System.Drawing.Color.Black;
		this._cmbPosition.FormattingEnabled = true;
		this._cmbPosition.Location = new System.Drawing.Point(125, 25);
		this._cmbPosition.Name = "cmbPosition";
		this._cmbPosition.Size = new System.Drawing.Size(218, 23);
		this._cmbPosition.TabIndex = 0;
		this._cmbPosition.ValueMember = "code";
		this._grpContact.Controls.Add(this._lblEmail);
		this._grpContact.Controls.Add(this._txtEmail);
		this._grpContact.Controls.Add(this._lblPhone);
		this._grpContact.Controls.Add(this._txtPhone);
		this._grpContact.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpContact.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpContact.Location = new System.Drawing.Point(19, 206);
		this._grpContact.Name = "grpContact";
		this._grpContact.Size = new System.Drawing.Size(355, 98);
		this._grpContact.TabIndex = 2;
		this._grpContact.TabStop = false;
		this._grpContact.Text = "Contact Detail";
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
		this._txtEmail.MaxLength = 30;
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
		this._txtPhone.MaxLength = 30;
		this._txtPhone.Name = "txtPhone";
		this._txtPhone.Size = new System.Drawing.Size(250, 23);
		this._txtPhone.TabIndex = 0;
		this._grpName.Controls.Add(this._lblAlias);
		this._grpName.Controls.Add(this._txtAlias);
		this._grpName.Controls.Add(this._lblLastName);
		this._grpName.Controls.Add(this._txtLastName);
		this._grpName.Controls.Add(this._lblMiddleName);
		this._grpName.Controls.Add(this._txtMiddleName);
		this._grpName.Controls.Add(this._lblFirstName);
		this._grpName.Controls.Add(this._txtFirstName);
		this._grpName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpName.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpName.Location = new System.Drawing.Point(19, 44);
		this._grpName.Name = "grpName";
		this._grpName.Size = new System.Drawing.Size(355, 156);
		this._grpName.TabIndex = 1;
		this._grpName.TabStop = false;
		this._grpName.Text = "Name Detail";
		this._lblAlias.AutoSize = true;
		this._lblAlias.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAlias.ForeColor = System.Drawing.Color.Black;
		this._lblAlias.Location = new System.Drawing.Point(8, 123);
		this._lblAlias.Name = "lblAlias";
		this._lblAlias.Size = new System.Drawing.Size(32, 15);
		this._lblAlias.TabIndex = 91;
		this._lblAlias.Text = "Alias";
		this._txtAlias.BackColor = System.Drawing.Color.White;
		this._txtAlias.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtAlias.ForeColor = System.Drawing.Color.Black;
		this._txtAlias.Location = new System.Drawing.Point(93, 120);
		this._txtAlias.MaxLength = 30;
		this._txtAlias.Name = "txtAlias";
		this._txtAlias.Size = new System.Drawing.Size(250, 23);
		this._txtAlias.TabIndex = 3;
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
		this._txtLastName.MaxLength = 30;
		this._txtLastName.Name = "txtLastName";
		this._txtLastName.Size = new System.Drawing.Size(250, 23);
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
		this._txtMiddleName.MaxLength = 30;
		this._txtMiddleName.Name = "txtMiddleName";
		this._txtMiddleName.Size = new System.Drawing.Size(250, 23);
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
		this._txtFirstName.MaxLength = 30;
		this._txtFirstName.Name = "txtFirstName";
		this._txtFirstName.Size = new System.Drawing.Size(250, 23);
		this._txtFirstName.TabIndex = 0;
		this._lblCode.AutoSize = true;
		this._lblCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCode.Location = new System.Drawing.Point(27, 15);
		this._lblCode.Name = "lblCode";
		this._lblCode.Size = new System.Drawing.Size(35, 15);
		this._lblCode.TabIndex = 85;
		this._lblCode.Text = "Code";
		this._txtCode.BackColor = System.Drawing.Color.White;
		this._txtCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtCode.ForeColor = System.Drawing.Color.Black;
		this._txtCode.Location = new System.Drawing.Point(111, 12);
		this._txtCode.MaxLength = 10;
		this._txtCode.Name = "txtCode";
		this._txtCode.Size = new System.Drawing.Size(107, 23);
		this._txtCode.TabIndex = 0;
		this._lblCodeNumber.BackColor = System.Drawing.Color.White;
		this._lblCodeNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblCodeNumber.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCodeNumber.Location = new System.Drawing.Point(111, 12);
		this._lblCodeNumber.Name = "lblCodeNumber";
		this._lblCodeNumber.Size = new System.Drawing.Size(106, 22);
		this._lblCodeNumber.TabIndex = 86;
		this._lblCodeNumber.Text = "NEW";
		this._lblCodeNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._grpAccess.Controls.Add(this._lblAllDepartment);
		this._grpAccess.Controls.Add(this._btnArrowDown);
		this._grpAccess.Controls.Add(this._grdDetail);
		this._grpAccess.Controls.Add(this._pnlAllDepartment);
		this._grpAccess.Controls.Add(this._lblDepartmentHandle);
		this._grpAccess.Controls.Add(this._btnArrowUp);
		this._grpAccess.Controls.Add(this._cmbDepartmentHandle);
		this._grpAccess.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpAccess.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpAccess.Location = new System.Drawing.Point(741, 44);
		this._grpAccess.Name = "grpAccess";
		this._grpAccess.Size = new System.Drawing.Size(339, 260);
		this._grpAccess.TabIndex = 5;
		this._grpAccess.TabStop = false;
		this._grpAccess.Text = "Access in Payroll Module";
		this._lblAllDepartment.AutoSize = true;
		this._lblAllDepartment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAllDepartment.ForeColor = System.Drawing.Color.Black;
		this._lblAllDepartment.Location = new System.Drawing.Point(8, 33);
		this._lblAllDepartment.Name = "lblAllDepartment";
		this._lblAllDepartment.Size = new System.Drawing.Size(92, 15);
		this._lblAllDepartment.TabIndex = 90;
		this._lblAllDepartment.Text = "All Department";
		this._btnArrowDown.BackgroundImage = Payroll_App.My.Resources.Resources.Arrow_Down;
		this._btnArrowDown.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnArrowDown.FlatAppearance.BorderSize = 0;
		this._btnArrowDown.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnArrowDown.Location = new System.Drawing.Point(302, 180);
		this._btnArrowDown.Name = "btnArrowDown";
		this._btnArrowDown.Size = new System.Drawing.Size(24, 24);
		this._btnArrowDown.TabIndex = 4;
		this._btnArrowDown.UseVisualStyleBackColor = true;
		this._grdDetail.AllowUserToAddRows = false;
		this._grdDetail.AllowUserToDeleteRows = false;
		dataGridViewCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.Color.White;
		this._grdDetail.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
		this._grdDetail.BackgroundColor = System.Drawing.Color.White;
		this._grdDetail.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdDetail.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this._grdDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdDetail.Columns.AddRange(this._colUserCode, this._colDepartmentCode, this._colDepartmentName);
		this._grdDetail.DataMember = "User_Department";
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdDetail.DefaultCellStyle = dataGridViewCellStyle3;
		this._grdDetail.EnableHeadersVisualStyles = false;
		this._grdDetail.GridColor = System.Drawing.Color.White;
		this._grdDetail.Location = new System.Drawing.Point(11, 112);
		this._grdDetail.Name = "grdDetail";
		this._grdDetail.ReadOnly = true;
		this._grdDetail.RowHeadersVisible = false;
		dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
		this._grdDetail.RowsDefaultCellStyle = dataGridViewCellStyle4;
		this._grdDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdDetail.Size = new System.Drawing.Size(285, 129);
		this._grdDetail.TabIndex = 2;
		this._grdDetail.TabStop = false;
		this._colUserCode.DataPropertyName = "user_code";
		this._colUserCode.HeaderText = "CODE";
		this._colUserCode.Name = "colUserCode";
		this._colUserCode.ReadOnly = true;
		this._colUserCode.Visible = false;
		this._colUserCode.Width = 5;
		this._colDepartmentCode.DataPropertyName = "department_code";
		this._colDepartmentCode.HeaderText = "DEPT CODE";
		this._colDepartmentCode.Name = "colDepartmentCode";
		this._colDepartmentCode.ReadOnly = true;
		this._colDepartmentName.DataPropertyName = "department_name";
		dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._colDepartmentName.DefaultCellStyle = dataGridViewCellStyle5;
		this._colDepartmentName.HeaderText = "DEPARTMENT";
		this._colDepartmentName.Name = "colDepartmentName";
		this._colDepartmentName.ReadOnly = true;
		this._colDepartmentName.Width = 160;
		this._pnlAllDepartment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlAllDepartment.Controls.Add(this._optDepartmentNo);
		this._pnlAllDepartment.Controls.Add(this._optDepartmentYes);
		this._pnlAllDepartment.Location = new System.Drawing.Point(119, 25);
		this._pnlAllDepartment.Name = "pnlAllDepartment";
		this._pnlAllDepartment.Size = new System.Drawing.Size(114, 30);
		this._pnlAllDepartment.TabIndex = 0;
		this._optDepartmentNo.AutoSize = true;
		this._optDepartmentNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optDepartmentNo.ForeColor = System.Drawing.Color.Black;
		this._optDepartmentNo.Location = new System.Drawing.Point(62, 5);
		this._optDepartmentNo.Name = "optDepartmentNo";
		this._optDepartmentNo.Size = new System.Drawing.Size(41, 19);
		this._optDepartmentNo.TabIndex = 1;
		this._optDepartmentNo.Text = "No";
		this._optDepartmentNo.UseVisualStyleBackColor = true;
		this._optDepartmentYes.AutoSize = true;
		this._optDepartmentYes.Checked = true;
		this._optDepartmentYes.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optDepartmentYes.ForeColor = System.Drawing.Color.Black;
		this._optDepartmentYes.Location = new System.Drawing.Point(12, 5);
		this._optDepartmentYes.Name = "optDepartmentYes";
		this._optDepartmentYes.Size = new System.Drawing.Size(43, 19);
		this._optDepartmentYes.TabIndex = 0;
		this._optDepartmentYes.TabStop = true;
		this._optDepartmentYes.Text = "Yes";
		this._optDepartmentYes.UseVisualStyleBackColor = true;
		this._lblDepartmentHandle.AutoSize = true;
		this._lblDepartmentHandle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDepartmentHandle.ForeColor = System.Drawing.Color.Gray;
		this._lblDepartmentHandle.Location = new System.Drawing.Point(100, 59);
		this._lblDepartmentHandle.Name = "lblDepartmentHandle";
		this._lblDepartmentHandle.Size = new System.Drawing.Size(75, 15);
		this._lblDepartmentHandle.TabIndex = 85;
		this._lblDepartmentHandle.Text = "Department";
		this._btnArrowUp.BackgroundImage = Payroll_App.My.Resources.Resources.Arrow_Up_Disabled;
		this._btnArrowUp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnArrowUp.Enabled = false;
		this._btnArrowUp.FlatAppearance.BorderSize = 0;
		this._btnArrowUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnArrowUp.Location = new System.Drawing.Point(302, 150);
		this._btnArrowUp.Name = "btnArrowUp";
		this._btnArrowUp.Size = new System.Drawing.Size(24, 24);
		this._btnArrowUp.TabIndex = 3;
		this._btnArrowUp.UseVisualStyleBackColor = true;
		this._cmbDepartmentHandle.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbDepartmentHandle.DisplayMember = "name";
		this._cmbDepartmentHandle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbDepartmentHandle.Enabled = false;
		this._cmbDepartmentHandle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbDepartmentHandle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbDepartmentHandle.ForeColor = System.Drawing.Color.Black;
		this._cmbDepartmentHandle.FormattingEnabled = true;
		this._cmbDepartmentHandle.Location = new System.Drawing.Point(11, 83);
		this._cmbDepartmentHandle.Name = "cmbDepartmentHandle";
		this._cmbDepartmentHandle.Size = new System.Drawing.Size(251, 23);
		this._cmbDepartmentHandle.TabIndex = 1;
		this._cmbDepartmentHandle.ValueMember = "code";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(1125, 425);
		base.Controls.Add(this._pnlData);
		base.Margin = new System.Windows.Forms.Padding(4);
		base.Name = "frmUTUser";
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
		this._grpPosition.ResumeLayout(false);
		this._grpPosition.PerformLayout();
		this._grpAccount.ResumeLayout(false);
		this._grpAccount.PerformLayout();
		this._pnlActive.ResumeLayout(false);
		this._pnlActive.PerformLayout();
		this._grpContact.ResumeLayout(false);
		this._grpContact.PerformLayout();
		this._grpName.ResumeLayout(false);
		this._grpName.PerformLayout();
		this._grpAccess.ResumeLayout(false);
		this._grpAccess.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._grdDetail).EndInit();
		this._pnlAllDepartment.ResumeLayout(false);
		this._pnlAllDepartment.PerformLayout();
		base.ResumeLayout(false);
	}

	private void ClearInfo()
	{
		txtCode.Clear();
		lblCodeNumber.Text = "";
		txtLastName.Clear();
		txtFirstName.Clear();
		txtMiddleName.Clear();
		txtAlias.Clear();
		txtPhone.Clear();
		txtEmail.Clear();
		cmbPosition.SelectedIndex = 0;
		txtPassword.Clear();
		txtRetypePassword.Clear();
		optYes.Checked = true;
		txtDepartment.Clear();
		txtCompanyPosition.Clear();
		optDepartmentYes.Checked = true;
		GridDelete();
		GridFill(0m);
		txtCode.Focus();
	}

	public void GridDelete()
	{
		myDSGrid.Clear();
	}

	public void GridFill(decimal intCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[2];
		myDAGrid = new SqlDataAdapter("SELECT user_code, department_code, RTRIM(Department.name) AS department_Name FROM User_Department INNER JOIN Department ON User_Department.department_code = Department.code WHERE user_code = " + Conversions.ToString(intCodeNumber) + " ORDER BY Department.name", selectConnection);
		myDAGrid.Fill(myDSGrid, "User_Department");
		array[0] = myDSGrid.Tables[0].Columns["user_code"];
		array[1] = myDSGrid.Tables[0].Columns["department_code"];
		myDSGrid.Tables[0].PrimaryKey = array;
		grdDetail.DataSource = myDSGrid;
		RefreshButton();
	}

	public void GridUpdatePrimaryKey(int intCode)
	{
		checked
		{
			int num = myDSGrid.Tables["User_Department"].Rows.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				myDSGrid.Tables["User_Department"].Rows[i][0] = intCode;
			}
		}
	}

	public void FillDatabaseRecord(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		string[] array = new string[3] { "INSERT INTO User_Department (user_code, department_code) VALUES (@user_code, @department_code)", "UPDATE User_Department SET department_code = @department_code WHERE user_code = @user_code AND department_code = @department_code", "DELETE User_Department WHERE user_code = @user_code AND department_code = @department_code" };
		int num = 0;
		do
		{
			SqlCommand sqlCommand = new SqlCommand(array[num], myConnection, mySQLTransaction);
			sqlCommand.Parameters.Add("@user_code", SqlDbType.Int, 4, "user_code");
			sqlCommand.Parameters.Add("@department_code", SqlDbType.Int, 4, "department_code");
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
			myDAGrid.Update(myDSGrid.GetChanges(), "User_Department");
		}
	}

	private void RecordIn()
	{
		new SqlConnection(modVariable.strConnection);
		new SqlCommand();
		object[] array = new object[2];
		DataTable dataTable = myDSGrid.Tables["User_Department"];
		if (1 == 0)
		{
			return;
		}
		if (btnAdd.Visible)
		{
			array[0] = 0;
		}
		else
		{
			array[0] = lblCodeNumber.Text.Trim();
		}
		array[1] = RuntimeHelpers.GetObjectValue(cmbDepartmentHandle.SelectedValue);
		DataRow dataRow = dataTable.Rows.Find(array);
		if (dataRow != null)
		{
			modMessages.ItemInError();
			cmbDepartmentHandle.Focus();
			return;
		}
		dataRow = dataTable.NewRow();
		if (btnAdd.Visible)
		{
			dataRow["user_code"] = 0;
		}
		else
		{
			dataRow["user_code"] = lblCodeNumber.Text.Trim();
		}
		dataRow["department_code"] = RuntimeHelpers.GetObjectValue(cmbDepartmentHandle.SelectedValue);
		dataRow["department_name"] = cmbDepartmentHandle.Text.Trim();
		dataTable.Rows.Add(dataRow);
		RefreshButton();
		cmbDepartmentHandle.SelectedIndex = 0;
		cmbDepartmentHandle.Focus();
	}

	private void RecordOut()
	{
		new SqlConnection(modVariable.strConnection);
		new SqlCommand();
		object[] array = new object[2];
		DataTable dataTable = myDSGrid.Tables["User_Department"];
		array[0] = RuntimeHelpers.GetObjectValue(grdDetail[0, grdDetail.CurrentCell.RowIndex].Value);
		array[1] = RuntimeHelpers.GetObjectValue(grdDetail[1, grdDetail.CurrentCell.RowIndex].Value);
		cmbDepartmentHandle.SelectedValue = RuntimeHelpers.GetObjectValue(grdDetail[1, grdDetail.CurrentCell.RowIndex].Value);
		dataTable.Rows.Find(array)?.Delete();
		RefreshButton();
		cmbDepartmentHandle.Focus();
	}

	public void RefreshButton()
	{
		if (grdDetail.RowCount > 0)
		{
			btnArrowUp.Enabled = true;
		}
		else
		{
			btnArrowUp.Enabled = false;
		}
	}

	private void RemoveDepartment()
	{
		new SqlConnection(modVariable.strConnection);
		new SqlCommand();
		_ = new object[2];
		DataTable dataTable = myDSGrid.Tables["User_Department"];
		if (!Information.IsNothing(dataTable))
		{
			DataRow[] array = dataTable.Select("user_code >= 0");
			for (int i = 0; i < array.Length; i = checked(i + 1))
			{
				array[i].Delete();
			}
			RefreshButton();
		}
		optYes.Focus();
	}

	public override void ModeAdd()
	{
		txtCode.Visible = true;
		lblCodeNumber.Visible = false;
		btnAdd.Visible = true;
		btnUpdate.Visible = false;
		btnDelete.Visible = false;
		AcceptButton = btnAdd;
	}

	public override void ModeEdit()
	{
		txtCode.Visible = false;
		lblCodeNumber.Visible = true;
		btnAdd.Visible = false;
		btnUpdate.Visible = true;
		btnDelete.Visible = true;
		btnDelete.Enabled = true;
		AcceptButton = btnUpdate;
	}

	public override void PressF5()
	{
		ClearInfo();
		ModeAdd();
		txtCode.Focus();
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
		sqlCommand.CommandText = "SELECT * FROM [User] WHERE code =" + txtCode.Text;
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.ExistError("CODE");
			sqlDataReader.Close();
			myConnection.Close();
			return;
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT * FROM [User] WHERE last_name = '" + txtLastName.Text.Trim() + "' AND first_name='" + txtFirstName.Text.Trim() + "' AND middle_name='" + txtMiddleName.Text.Trim() + "'";
		sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.ExistError("NAME");
			txtLastName.Focus();
			sqlDataReader.Close();
			myConnection.Close();
			return;
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT * FROM [User] WHERE alias = '" + txtAlias.Text.Trim() + "'";
		sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.ExistError("ALIAS");
			txtAlias.Focus();
			sqlDataReader.Close();
			myConnection.Close();
			return;
		}
		sqlDataReader.Close();
		myConnection.Close();
		if (modMessages.AddMessage() == 1)
		{
			Enabled = false;
			string value = modCipher.FindCipher(txtPassword.Text);
			myConnection.Open();
			sqlCommand.Connection = myConnection;
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			lblCodeNumber.Text = txtCode.Text.Trim();
			sqlCommand.CommandText = "INSERT INTO [User] (code, last_name, first_name, middle_name, alias, contact_number, email, position_code, password, active, department, company_position, all_department) VALUES (@code, @last_name, @first_name, @middle_name, @alias, @contact_number, @email, @position_code, @password, @active, @department, @company_position, @all_department)";
			sqlCommand.Parameters.AddWithValue("@code", lblCodeNumber.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@last_name", txtLastName.Text);
			sqlCommand.Parameters.AddWithValue("@first_name", txtFirstName.Text);
			sqlCommand.Parameters.AddWithValue("@middle_name", txtMiddleName.Text);
			sqlCommand.Parameters.AddWithValue("@alias", txtAlias.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@contact_number", txtPhone.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@position_code", Strings.Trim(Conversions.ToString(cmbPosition.SelectedValue)));
			if (optYes.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@active", "Y");
			}
			else
			{
				sqlCommand.Parameters.AddWithValue("@active", "N");
			}
			sqlCommand.Parameters.AddWithValue("@password", value);
			sqlCommand.Parameters.AddWithValue("@department", txtDepartment.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@company_position", txtCompanyPosition.Text.Trim());
			if (optDepartmentYes.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@all_department", "Y");
			}
			else
			{
				sqlCommand.Parameters.AddWithValue("@all_department", "N");
			}
			sqlCommand.Transaction = mySQLTransaction;
			sqlCommand.ExecuteNonQuery();
			GridUpdatePrimaryKey(Conversions.ToInteger(lblCodeNumber.Text.Trim()));
			FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
			modFunctions.AddProcess(strAccessForm, 1, Conversions.ToDecimal(lblCodeNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myDSGrid.AcceptChanges();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneAddInfo();
			ModeEnable();
			ModeEdit();
			txtLastName.Focus();
		}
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
			sqlCommand.CommandText = "DELETE FROM user_Department WHERE user_code = @code";
			sqlCommand.ExecuteNonQuery();
			sqlCommand.CommandText = "DELETE FROM [User] WHERE code = @code";
			sqlCommand.ExecuteNonQuery();
			modFunctions.AddProcess(strAccessForm, 2, Conversions.ToDecimal(lblCodeNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myDSGrid.AcceptChanges();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneDeleteInfo();
			ClearInfo();
			ModeAdd();
			txtLastName.Focus();
		}
	}

	public override void ProcessUpdate()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.Connection = myConnection;
		blnPass = true;
		ValidateData();
		if (!blnPass)
		{
			return;
		}
		myConnection.Open();
		sqlCommand.CommandText = "SELECT * FROM [User] WHERE code <> " + lblCodeNumber.Text.Trim() + " AND last_name='" + txtLastName.Text.Trim() + "' AND first_name='" + txtFirstName.Text.Trim() + "' AND middle_name='" + txtMiddleName.Text.Trim() + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.ExistError("NAME");
			txtLastName.Focus();
			sqlDataReader.Close();
			myConnection.Close();
			return;
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT * FROM [User] WHERE code <> " + lblCodeNumber.Text.Trim() + " AND alias ='" + txtAlias.Text.Trim() + "'";
		sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.ExistError("ALIAS");
			txtAlias.Focus();
			sqlDataReader.Close();
			myConnection.Close();
			return;
		}
		sqlDataReader.Close();
		myConnection.Close();
		if (modMessages.UpdateMessage() == 1)
		{
			string value = modCipher.FindCipher(txtPassword.Text);
			Enabled = false;
			myConnection.Open();
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.CommandText = "UPDATE [User] SET last_name = @last_name, first_name = @first_name, middle_name = @middle_name, alias = @alias, contact_number = @contact_number, email = @email, position_code = @position_code, password = @password, active = @active, department = @department, company_position = @company_position, all_department = @all_department WHERE code = @code";
			sqlCommand.Parameters.AddWithValue("@code", lblCodeNumber.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@last_name", txtLastName.Text);
			sqlCommand.Parameters.AddWithValue("@first_name", txtFirstName.Text);
			sqlCommand.Parameters.AddWithValue("@middle_name", txtMiddleName.Text);
			sqlCommand.Parameters.AddWithValue("@alias", txtAlias.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@contact_number", txtPhone.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@position_code", Strings.Trim(Conversions.ToString(cmbPosition.SelectedValue)));
			if (optYes.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@active", "Y");
			}
			else
			{
				sqlCommand.Parameters.AddWithValue("@active", "N");
			}
			sqlCommand.Parameters.AddWithValue("@password", value);
			sqlCommand.Parameters.AddWithValue("@department", txtDepartment.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@company_position", txtCompanyPosition.Text.Trim());
			if (optDepartmentYes.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@all_department", "Y");
			}
			else
			{
				sqlCommand.Parameters.AddWithValue("@all_department", "N");
			}
			sqlCommand.ExecuteNonQuery();
			FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
			modFunctions.AddProcess(strAccessForm, 3, Conversions.ToDecimal(lblCodeNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myDSGrid.AcceptChanges();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneUpdateInfo();
			txtLastName.Focus();
		}
	}

	private void ValidateData()
	{
		txtCode.Text = Strings.Replace(txtCode.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtLastName.Text = Strings.Replace(txtLastName.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtFirstName.Text = Strings.Replace(txtFirstName.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtMiddleName.Text = Strings.Replace(txtMiddleName.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtAlias.Text = Strings.Replace(txtAlias.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtPhone.Text = Strings.Replace(txtPhone.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtEmail.Text = Strings.Replace(txtEmail.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtPassword.Text = Strings.Replace(txtPassword.Text, "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtRetypePassword.Text = Strings.Replace(txtRetypePassword.Text, "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtDepartment.Text = Strings.Replace(txtDepartment.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtCompanyPosition.Text = Strings.Replace(txtCompanyPosition.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		TextBox o;
		if (btnAdd.Visible)
		{
			string strFieldName = lblCode.Text;
			ref bool reference = ref blnPass;
			o = txtCode;
			modValidation.NotNumber(strFieldName, ref reference, ref o, blnRequired: true);
			txtCode = (ccTextBox)o;
		}
		string strFieldName2 = lblFirstName.Text;
		ref bool reference2 = ref blnPass;
		o = txtFirstName;
		modValidation.NotBlank(strFieldName2, ref reference2, ref o);
		txtFirstName = (ccTextBox)o;
		string strFieldName3 = lblLastName.Text;
		ref bool reference3 = ref blnPass;
		o = txtLastName;
		modValidation.NotBlank(strFieldName3, ref reference3, ref o);
		txtLastName = (ccTextBox)o;
		string strFieldName4 = lblAlias.Text;
		ref bool reference4 = ref blnPass;
		o = txtAlias;
		modValidation.NotBlank(strFieldName4, ref reference4, ref o);
		txtAlias = (ccTextBox)o;
		string strFieldName5 = lblPassword.Text;
		ref bool reference5 = ref blnPass;
		o = txtPassword;
		modValidation.NotBlank(strFieldName5, ref reference5, ref o);
		txtPassword = (ccTextBox)o;
		string strFieldName6 = lblRetypePassword.Text;
		ref bool reference6 = ref blnPass;
		o = txtRetypePassword;
		modValidation.NotBlank(strFieldName6, ref reference6, ref o);
		txtRetypePassword = (ccTextBox)o;
		if (((txtPassword.Text.Length != 0) & (txtRetypePassword.Text.Length != 0)) && Operators.CompareString(txtPassword.Text, txtRetypePassword.Text, TextCompare: false) != 0)
		{
			blnPass = false;
			modMessages.PasswordError();
			txtPassword.Focus();
		}
		if (optDepartmentNo.Checked && grdDetail.RowCount == 0)
		{
			modMessages.BlankItemError("DEPARTMENT");
			blnPass = false;
			cmbDepartmentHandle.Focus();
		}
	}

	private void btnArrowDown_Click(object sender, EventArgs e)
	{
		RecordIn();
	}

	private void btnArrowUp_Click(object sender, EventArgs e)
	{
		RecordOut();
	}

	private void frmUTUser_Activated(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		if (Operators.CompareString(modVariable.strShareSearchCodeNumber, "", TextCompare: false) != 0)
		{
			ModeEdit();
			ModeEnable();
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandText = "SELECT * FROM [User] WHERE code=" + modVariable.strShareSearchCodeNumber;
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				lblCodeNumber.Text = Conversions.ToString(sqlDataReader.GetValue(0));
				txtLastName.Text = sqlDataReader.GetString(1).Trim();
				txtFirstName.Text = sqlDataReader.GetString(2).Trim();
				txtMiddleName.Text = sqlDataReader.GetString(3).Trim();
				txtAlias.Text = sqlDataReader.GetString(4).Trim();
				txtPhone.Text = sqlDataReader.GetString(5).Trim();
				txtEmail.Text = sqlDataReader.GetString(6).Trim();
				cmbPosition.SelectedValue = sqlDataReader.GetInt32(7);
				txtPassword.Text = modCipher.FindUncipher(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(8))));
				txtRetypePassword.Text = modCipher.FindUncipher(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(8))));
				if (Operators.CompareString(sqlDataReader.GetString(9).Trim(), "Y", TextCompare: false) == 0)
				{
					optYes.Checked = true;
				}
				else
				{
					optNo.Checked = true;
				}
				txtDepartment.Text = sqlDataReader.GetString(10).Trim();
				txtCompanyPosition.Text = sqlDataReader.GetString(11).Trim();
				if (Operators.CompareString(sqlDataReader.GetString(12).Trim(), "Y", TextCompare: false) == 0)
				{
					optDepartmentYes.Checked = true;
					cmbDepartmentHandle.SelectedValue = 0;
				}
				else
				{
					optDepartmentNo.Checked = true;
					cmbDepartmentHandle.SelectedIndex = 0;
				}
			}
			sqlDataReader.Close();
			GridDelete();
			GridFill(Conversions.ToDecimal(lblCodeNumber.Text.Trim()));
			string[] array = new string[1] { "Monitor" };
			string[] array2 = new string[1] { " WHERE employee_code = " + modVariable.strShareSearchCodeNumber };
			int num = 0;
			do
			{
				if (btnDelete.Enabled)
				{
					sqlCommand.CommandText = "SELECT employee_code FROM " + array[num] + array2[num];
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
			while (num <= 0);
			sqlConnection.Close();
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

	public override void FormKeyDown(KeyEventArgs e)
	{
		if (e.Alt & (e.KeyCode == Keys.E) & btnArrowDown.Enabled)
		{
			RecordIn();
		}
		else if (e.Alt & (e.KeyCode == Keys.R) & btnArrowUp.Enabled)
		{
			RecordOut();
		}
		else if (e.KeyCode == Keys.F2)
		{
			frmSearchReference frmSearchReference2 = new frmSearchReference();
			AddOwnedForm(frmSearchReference2);
			frmSearchReference2.strCurrentForm = strCurrentForm;
			frmSearchReference2.Show();
		}
		else if (e.KeyCode == Keys.F5)
		{
			PressF5();
		}
		else if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmUTUser_Load(object sender, EventArgs e)
	{
		txtCode.lblAssign = lblCode;
		txtFirstName.lblAssign = lblFirstName;
		txtMiddleName.lblAssign = lblMiddleName;
		txtLastName.lblAssign = lblLastName;
		txtAlias.lblAssign = lblAlias;
		txtPhone.lblAssign = lblPhone;
		txtEmail.lblAssign = lblEmail;
		txtPassword.lblAssign = lblPassword;
		txtRetypePassword.lblAssign = lblRetypePassword;
		txtDepartment.lblAssign = lblDepartment;
		txtCompanyPosition.lblAssign = lblCompanyPosition;
		GridFill(0m);
		ComboBox o = cmbPosition;
		modFunctions.FillGlobalCombo("Position", ref o, "", "", "");
		cmbPosition = o;
		o = cmbDepartmentHandle;
		modFunctions.FillGlobalCombo("Department", ref o, "", "", "");
		cmbDepartmentHandle = o;
		cmbDepartmentHandle.SelectedValue = 0;
	}

	private void optDepartmentYes_CheckedChanged(object sender, EventArgs e)
	{
		if (optDepartmentYes.Checked)
		{
			cmbDepartmentHandle.Enabled = false;
			lblDepartmentHandle.ForeColor = Color.Gray;
			cmbDepartmentHandle.SelectedValue = 0;
			btnArrowDown.Visible = false;
			btnArrowUp.Visible = false;
			RemoveDepartment();
		}
	}

	private void optDepartmentNo_CheckedChanged(object sender, EventArgs e)
	{
		if (optDepartmentNo.Checked)
		{
			cmbDepartmentHandle.Enabled = true;
			lblDepartmentHandle.ForeColor = Color.Black;
			cmbDepartmentHandle.SelectedIndex = 0;
			btnArrowDown.Visible = true;
			btnArrowUp.Visible = true;
		}
	}
}
