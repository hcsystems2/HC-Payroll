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
public class frmRFEmployeeSalaryRate : frmDetail
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpDate")]
	private DateTimePicker _dtpDate;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDate")]
	private Label _lblDate;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbType")]
	private ComboBox _cmbType;

	[CompilerGenerated]
	[AccessedThroughProperty("lblType")]
	private Label _lblType;

	[CompilerGenerated]
	[AccessedThroughProperty("grdDetail")]
	private DataGridView _grdDetail;

	[CompilerGenerated]
	[AccessedThroughProperty("lblEEMR")]
	private Label _lblEEMR;

	[CompilerGenerated]
	[AccessedThroughProperty("lblMWE")]
	private Label _lblMWE;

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
	[AccessedThroughProperty("cmbEEMR")]
	private ccCombo _cmbEEMR;

	[CompilerGenerated]
	[AccessedThroughProperty("txtSalary")]
	private ccTextBox _txtSalary;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSalary")]
	private Label _lblSalary;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCOLA")]
	private Label _lblCOLA;

	[CompilerGenerated]
	[AccessedThroughProperty("txtCOLA")]
	private ccTextBox _txtCOLA;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbGrouping")]
	private ComboBox _cmbGrouping;

	[CompilerGenerated]
	[AccessedThroughProperty("txtCompanyPosition")]
	private ccTextBox _txtCompanyPosition;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbDepartment")]
	private ComboBox _cmbDepartment;

	[CompilerGenerated]
	[AccessedThroughProperty("lblGrouping")]
	private Label _lblGrouping;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCompanyPosition")]
	private Label _lblCompanyPosition;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDepartment")]
	private Label _lblDepartment;

	[CompilerGenerated]
	[AccessedThroughProperty("colStart")]
	private DataGridViewTextBoxColumn _colStart;

	[CompilerGenerated]
	[AccessedThroughProperty("colEnd")]
	private DataGridViewTextBoxColumn _colEnd;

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
	[AccessedThroughProperty("grdEmployment")]
	private DataGridView _grdEmployment;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbRegion")]
	private ccCombo _cmbRegion;

	[CompilerGenerated]
	[AccessedThroughProperty("lblRegion")]
	private Label _lblRegion;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbStatus")]
	private ComboBox _cmbStatus;

	[CompilerGenerated]
	[AccessedThroughProperty("lblStatus")]
	private Label _lblStatus;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSalarySource")]
	private Label _lblSalarySource;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbSalarySource")]
	private ComboBox _cmbSalarySource;

	[CompilerGenerated]
	[AccessedThroughProperty("colDate")]
	private DataGridViewTextBoxColumn _colDate;

	[CompilerGenerated]
	[AccessedThroughProperty("colType")]
	private DataGridViewTextBoxColumn _colType;

	[CompilerGenerated]
	[AccessedThroughProperty("colTypeName")]
	private DataGridViewTextBoxColumn _colTypeName;

	[CompilerGenerated]
	[AccessedThroughProperty("colEEMR")]
	private DataGridViewTextBoxColumn _colEEMR;

	[CompilerGenerated]
	[AccessedThroughProperty("colSalary")]
	private DataGridViewTextBoxColumn _colSalary;

	[CompilerGenerated]
	[AccessedThroughProperty("colCOLA")]
	private DataGridViewTextBoxColumn _colCOLA;

	[CompilerGenerated]
	[AccessedThroughProperty("colMWE")]
	private DataGridViewTextBoxColumn _colMWE;

	[CompilerGenerated]
	[AccessedThroughProperty("colRegion")]
	private DataGridViewTextBoxColumn _colRegion;

	[CompilerGenerated]
	[AccessedThroughProperty("colDepartmentCode")]
	private DataGridViewTextBoxColumn _colDepartmentCode;

	[CompilerGenerated]
	[AccessedThroughProperty("colDepartment")]
	private DataGridViewTextBoxColumn _colDepartment;

	[CompilerGenerated]
	[AccessedThroughProperty("colCompanyPosition")]
	private DataGridViewTextBoxColumn _colCompanyPosition;

	[CompilerGenerated]
	[AccessedThroughProperty("colGroupingCode")]
	private DataGridViewTextBoxColumn _colGroupingCode;

	[CompilerGenerated]
	[AccessedThroughProperty("colGrouping")]
	private DataGridViewTextBoxColumn _colGrouping;

	[CompilerGenerated]
	[AccessedThroughProperty("colEmployeeCode")]
	private DataGridViewTextBoxColumn _colEmployeeCode;

	[CompilerGenerated]
	[AccessedThroughProperty("colStatus")]
	private DataGridViewTextBoxColumn _colStatus;

	[CompilerGenerated]
	[AccessedThroughProperty("colStatusName")]
	private DataGridViewTextBoxColumn _colStatusName;

	[CompilerGenerated]
	[AccessedThroughProperty("colSalarySource")]
	private DataGridViewTextBoxColumn _colSalarySource;

	[CompilerGenerated]
	[AccessedThroughProperty("colSalarySouceD")]
	private DataGridViewTextBoxColumn _colSalarySouceD;

	public int intPublicEmployeeCode;

	private int intMonthFirstDay;

	private int intMonthSecondDay;

	public SqlDataAdapter myDAGrid;

	public DataSet myDSGrid;

	private bool blnPass;

	internal virtual DateTimePicker dtpDate
	{
		[CompilerGenerated]
		get
		{
			return _dtpDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_dtpDate = value;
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

	internal virtual Label lblType
	{
		[CompilerGenerated]
		get
		{
			return _lblType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblType = value;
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

	internal virtual Label lblEEMR
	{
		[CompilerGenerated]
		get
		{
			return _lblEEMR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblEEMR = value;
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

	internal virtual ccCombo cmbEEMR
	{
		[CompilerGenerated]
		get
		{
			return _cmbEEMR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbEEMR = value;
		}
	}

	internal virtual ccTextBox txtSalary
	{
		[CompilerGenerated]
		get
		{
			return _txtSalary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtSalary = value;
		}
	}

	internal virtual Label lblSalary
	{
		[CompilerGenerated]
		get
		{
			return _lblSalary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblSalary = value;
		}
	}

	internal virtual Label lblCOLA
	{
		[CompilerGenerated]
		get
		{
			return _lblCOLA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCOLA = value;
		}
	}

	internal virtual ccTextBox txtCOLA
	{
		[CompilerGenerated]
		get
		{
			return _txtCOLA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtCOLA = value;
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
			_cmbGrouping = value;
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

	public virtual DataGridView grdEmployment
	{
		[CompilerGenerated]
		get
		{
			return _grdEmployment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grdEmployment = value;
		}
	}

	internal virtual ccCombo cmbRegion
	{
		[CompilerGenerated]
		get
		{
			return _cmbRegion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbRegion = value;
		}
	}

	internal virtual Label lblRegion
	{
		[CompilerGenerated]
		get
		{
			return _lblRegion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblRegion = value;
		}
	}

	internal virtual ComboBox cmbStatus
	{
		[CompilerGenerated]
		get
		{
			return _cmbStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbStatus = value;
		}
	}

	internal virtual Label lblStatus
	{
		[CompilerGenerated]
		get
		{
			return _lblStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblStatus = value;
		}
	}

	internal virtual Label lblSalarySource
	{
		[CompilerGenerated]
		get
		{
			return _lblSalarySource;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblSalarySource = value;
		}
	}

	internal virtual ComboBox cmbSalarySource
	{
		[CompilerGenerated]
		get
		{
			return _cmbSalarySource;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbSalarySource = value;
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

	internal virtual DataGridViewTextBoxColumn colType
	{
		[CompilerGenerated]
		get
		{
			return _colType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colType = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colTypeName
	{
		[CompilerGenerated]
		get
		{
			return _colTypeName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colTypeName = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colEEMR
	{
		[CompilerGenerated]
		get
		{
			return _colEEMR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colEEMR = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colSalary
	{
		[CompilerGenerated]
		get
		{
			return _colSalary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colSalary = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colCOLA
	{
		[CompilerGenerated]
		get
		{
			return _colCOLA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colCOLA = value;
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

	internal virtual DataGridViewTextBoxColumn colRegion
	{
		[CompilerGenerated]
		get
		{
			return _colRegion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colRegion = value;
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

	internal virtual DataGridViewTextBoxColumn colDepartment
	{
		[CompilerGenerated]
		get
		{
			return _colDepartment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colDepartment = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colCompanyPosition
	{
		[CompilerGenerated]
		get
		{
			return _colCompanyPosition;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colCompanyPosition = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colGroupingCode
	{
		[CompilerGenerated]
		get
		{
			return _colGroupingCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colGroupingCode = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colGrouping
	{
		[CompilerGenerated]
		get
		{
			return _colGrouping;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colGrouping = value;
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

	internal virtual DataGridViewTextBoxColumn colStatus
	{
		[CompilerGenerated]
		get
		{
			return _colStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colStatus = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colStatusName
	{
		[CompilerGenerated]
		get
		{
			return _colStatusName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colStatusName = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colSalarySource
	{
		[CompilerGenerated]
		get
		{
			return _colSalarySource;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colSalarySource = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colSalarySouceD
	{
		[CompilerGenerated]
		get
		{
			return _colSalarySouceD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colSalarySouceD = value;
		}
	}

	public frmRFEmployeeSalaryRate()
	{
		Load += frmRFEmployeeSalaryDetail_Load;
		Activated += frmRFEmployeeSalaryRate_Activated;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payroll_App.frmRFEmployeeSalaryRate));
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
		this._dtpDate = new System.Windows.Forms.DateTimePicker();
		this._lblDate = new System.Windows.Forms.Label();
		this._cmbType = new System.Windows.Forms.ComboBox();
		this._lblType = new System.Windows.Forms.Label();
		this._grdDetail = new System.Windows.Forms.DataGridView();
		this._colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colTypeName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEEMR = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colSalary = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colCOLA = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colMWE = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colRegion = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colDepartmentCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colDepartment = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colCompanyPosition = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colGroupingCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colGrouping = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEmployeeCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colStatusName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colSalarySource = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colSalarySouceD = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._lblEEMR = new System.Windows.Forms.Label();
		this._lblMWE = new System.Windows.Forms.Label();
		this._pnlActive = new System.Windows.Forms.Panel();
		this._optNo = new System.Windows.Forms.RadioButton();
		this._optYes = new System.Windows.Forms.RadioButton();
		this._cmbEEMR = new Payroll_App.ccCombo();
		this._txtSalary = new Payroll_App.ccTextBox();
		this._lblSalary = new System.Windows.Forms.Label();
		this._lblCOLA = new System.Windows.Forms.Label();
		this._txtCOLA = new Payroll_App.ccTextBox();
		this._cmbGrouping = new System.Windows.Forms.ComboBox();
		this._txtCompanyPosition = new Payroll_App.ccTextBox();
		this._cmbDepartment = new System.Windows.Forms.ComboBox();
		this._lblGrouping = new System.Windows.Forms.Label();
		this._lblCompanyPosition = new System.Windows.Forms.Label();
		this._lblDepartment = new System.Windows.Forms.Label();
		this._grdEmployment = new System.Windows.Forms.DataGridView();
		this._colStart = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEnd = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._cmbRegion = new Payroll_App.ccCombo();
		this._lblRegion = new System.Windows.Forms.Label();
		this._cmbStatus = new System.Windows.Forms.ComboBox();
		this._lblStatus = new System.Windows.Forms.Label();
		this._lblSalarySource = new System.Windows.Forms.Label();
		this._cmbSalarySource = new System.Windows.Forms.ComboBox();
		((System.ComponentModel.ISupportInitialize)this._grdDetail).BeginInit();
		this._pnlActive.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._grdEmployment).BeginInit();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(1208, 563);
		this.btnOK.TabIndex = 14;
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(1294, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(1264, 13);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(1246, 25);
		this.btnTitle.Text = "SALARY RATE";
		this.btnArrowDown.FlatAppearance.BorderSize = 0;
		this.btnArrowDown.Location = new System.Drawing.Point(1294, 324);
		this.btnArrowDown.TabIndex = 13;
		this.btnArrowUp.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnArrowUp.BackgroundImage");
		this.btnArrowUp.FlatAppearance.BorderSize = 0;
		this.btnArrowUp.Location = new System.Drawing.Point(1294, 294);
		this.btnArrowUp.TabIndex = 12;
		this._dtpDate.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDate.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpDate.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpDate.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpDate.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpDate.CustomFormat = "MM/dd/yyyy";
		this._dtpDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpDate.Location = new System.Drawing.Point(15, 92);
		this._dtpDate.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
		this._dtpDate.Name = "dtpDate";
		this._dtpDate.Size = new System.Drawing.Size(95, 23);
		this._dtpDate.TabIndex = 0;
		this._lblDate.BackColor = System.Drawing.Color.Transparent;
		this._lblDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDate.Location = new System.Drawing.Point(15, 73);
		this._lblDate.Name = "lblDate";
		this._lblDate.Size = new System.Drawing.Size(95, 16);
		this._lblDate.TabIndex = 95;
		this._lblDate.Text = "Date";
		this._lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._cmbType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbType.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbType.ForeColor = System.Drawing.Color.Black;
		this._cmbType.Items.AddRange(new object[2] { "Monthly", "Daily" });
		this._cmbType.Location = new System.Drawing.Point(115, 92);
		this._cmbType.Name = "cmbType";
		this._cmbType.Size = new System.Drawing.Size(85, 23);
		this._cmbType.TabIndex = 1;
		this._lblType.BackColor = System.Drawing.Color.Transparent;
		this._lblType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblType.Location = new System.Drawing.Point(116, 73);
		this._lblType.Name = "lblType";
		this._lblType.Size = new System.Drawing.Size(84, 16);
		this._lblType.TabIndex = 98;
		this._lblType.Text = "Type";
		this._lblType.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdDetail.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this._grdDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdDetail.Columns.AddRange(this._colDate, this._colType, this._colTypeName, this._colEEMR, this._colSalary, this._colCOLA, this._colMWE, this._colRegion, this._colDepartmentCode, this._colDepartment, this._colCompanyPosition, this._colGroupingCode, this._colGrouping, this._colEmployeeCode, this._colStatus, this._colStatusName, this._colSalarySource, this._colSalarySouceD);
		this._grdDetail.DataMember = "Employee_Salary_Rate";
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdDetail.DefaultCellStyle = dataGridViewCellStyle3;
		this._grdDetail.EnableHeadersVisualStyles = false;
		this._grdDetail.GridColor = System.Drawing.Color.White;
		this._grdDetail.Location = new System.Drawing.Point(12, 121);
		this._grdDetail.Name = "grdDetail";
		this._grdDetail.ReadOnly = true;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdDetail.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
		this._grdDetail.RowHeadersVisible = false;
		dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
		this._grdDetail.RowsDefaultCellStyle = dataGridViewCellStyle5;
		this._grdDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdDetail.Size = new System.Drawing.Size(1276, 436);
		this._grdDetail.TabIndex = 11;
		this._grdDetail.TabStop = false;
		this._colDate.DataPropertyName = "date";
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle6.Format = "MM/dd/yyyy";
		dataGridViewCellStyle6.NullValue = null;
		this._colDate.DefaultCellStyle = dataGridViewCellStyle6;
		this._colDate.HeaderText = "DATE";
		this._colDate.Name = "colDate";
		this._colDate.ReadOnly = true;
		this._colType.DataPropertyName = "type";
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colType.DefaultCellStyle = dataGridViewCellStyle7;
		this._colType.HeaderText = "TYPE";
		this._colType.Name = "colType";
		this._colType.ReadOnly = true;
		this._colType.Visible = false;
		this._colTypeName.DataPropertyName = "type_name";
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colTypeName.DefaultCellStyle = dataGridViewCellStyle8;
		this._colTypeName.HeaderText = "TYPE";
		this._colTypeName.Name = "colTypeName";
		this._colTypeName.ReadOnly = true;
		this._colTypeName.Width = 90;
		this._colEEMR.DataPropertyName = "eemr";
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle9.Format = "N2";
		dataGridViewCellStyle9.NullValue = null;
		this._colEEMR.DefaultCellStyle = dataGridViewCellStyle9;
		this._colEEMR.HeaderText = "EEMR";
		this._colEEMR.Name = "colEEMR";
		this._colEEMR.ReadOnly = true;
		this._colEEMR.Width = 75;
		this._colSalary.DataPropertyName = "salary";
		dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle10.Format = "N2";
		dataGridViewCellStyle10.NullValue = null;
		this._colSalary.DefaultCellStyle = dataGridViewCellStyle10;
		this._colSalary.HeaderText = "SALARY";
		this._colSalary.Name = "colSalary";
		this._colSalary.ReadOnly = true;
		this._colSalary.Width = 80;
		this._colCOLA.DataPropertyName = "cola";
		dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle11.Format = "N2";
		this._colCOLA.DefaultCellStyle = dataGridViewCellStyle11;
		this._colCOLA.HeaderText = "COLA";
		this._colCOLA.Name = "colCOLA";
		this._colCOLA.ReadOnly = true;
		this._colCOLA.Width = 70;
		this._colMWE.DataPropertyName = "mwe";
		dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colMWE.DefaultCellStyle = dataGridViewCellStyle12;
		this._colMWE.HeaderText = "MWE";
		this._colMWE.Name = "colMWE";
		this._colMWE.ReadOnly = true;
		this._colMWE.Width = 105;
		this._colRegion.DataPropertyName = "region";
		dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colRegion.DefaultCellStyle = dataGridViewCellStyle13;
		this._colRegion.HeaderText = "REGION";
		this._colRegion.Name = "colRegion";
		this._colRegion.ReadOnly = true;
		this._colRegion.Width = 75;
		this._colDepartmentCode.DataPropertyName = "department_code";
		this._colDepartmentCode.HeaderText = "DEPARTMENT CODE";
		this._colDepartmentCode.Name = "colDepartmentCode";
		this._colDepartmentCode.ReadOnly = true;
		this._colDepartmentCode.Visible = false;
		this._colDepartment.DataPropertyName = "department_name";
		this._colDepartment.HeaderText = "DEPARTMENT";
		this._colDepartment.Name = "colDepartment";
		this._colDepartment.ReadOnly = true;
		this._colDepartment.Width = 155;
		this._colCompanyPosition.DataPropertyName = "company_position";
		this._colCompanyPosition.HeaderText = "COMPANY POSITION";
		this._colCompanyPosition.Name = "colCompanyPosition";
		this._colCompanyPosition.ReadOnly = true;
		this._colCompanyPosition.Width = 155;
		this._colGroupingCode.DataPropertyName = "grouping_code";
		this._colGroupingCode.HeaderText = "GROUPING CODE";
		this._colGroupingCode.Name = "colGroupingCode";
		this._colGroupingCode.ReadOnly = true;
		this._colGroupingCode.Visible = false;
		this._colGrouping.DataPropertyName = "grouping_name";
		this._colGrouping.HeaderText = "GROUPING";
		this._colGrouping.Name = "colGrouping";
		this._colGrouping.ReadOnly = true;
		this._colGrouping.Width = 155;
		this._colEmployeeCode.DataPropertyName = "employee_code";
		this._colEmployeeCode.HeaderText = "CODE";
		this._colEmployeeCode.Name = "colEmployeeCode";
		this._colEmployeeCode.ReadOnly = true;
		this._colEmployeeCode.Visible = false;
		this._colEmployeeCode.Width = 5;
		this._colStatus.DataPropertyName = "status";
		this._colStatus.HeaderText = "STATUS";
		this._colStatus.Name = "colStatus";
		this._colStatus.ReadOnly = true;
		this._colStatus.Visible = false;
		this._colStatusName.DataPropertyName = "status_name";
		dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._colStatusName.DefaultCellStyle = dataGridViewCellStyle14;
		this._colStatusName.HeaderText = "STATUS";
		this._colStatusName.Name = "colStatusName";
		this._colStatusName.ReadOnly = true;
		this._colStatusName.Width = 115;
		this._colSalarySource.DataPropertyName = "salary_source";
		this._colSalarySource.HeaderText = "SALARY SOUCE";
		this._colSalarySource.Name = "colSalarySource";
		this._colSalarySource.ReadOnly = true;
		this._colSalarySource.Visible = false;
		this._colSalarySouceD.DataPropertyName = "salary_source_name";
		this._colSalarySouceD.HeaderText = "SALARY SOURCE";
		this._colSalarySouceD.Name = "colSalarySouceD";
		this._colSalarySouceD.ReadOnly = true;
		this._colSalarySouceD.Width = 65;
		this._lblEEMR.BackColor = System.Drawing.Color.Transparent;
		this._lblEEMR.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEEMR.Location = new System.Drawing.Point(206, 73);
		this._lblEEMR.Name = "lblEEMR";
		this._lblEEMR.Size = new System.Drawing.Size(70, 16);
		this._lblEEMR.TabIndex = 99;
		this._lblEEMR.Text = "EEMR";
		this._lblEEMR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblMWE.BackColor = System.Drawing.Color.Transparent;
		this._lblMWE.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblMWE.Location = new System.Drawing.Point(430, 73);
		this._lblMWE.Name = "lblMWE";
		this._lblMWE.Size = new System.Drawing.Size(100, 16);
		this._lblMWE.TabIndex = 101;
		this._lblMWE.Text = "MWE";
		this._lblMWE.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._pnlActive.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlActive.Controls.Add(this._optNo);
		this._pnlActive.Controls.Add(this._optYes);
		this._pnlActive.Location = new System.Drawing.Point(430, 92);
		this._pnlActive.Name = "pnlActive";
		this._pnlActive.Size = new System.Drawing.Size(100, 23);
		this._pnlActive.TabIndex = 5;
		this._optNo.AutoSize = true;
		this._optNo.Checked = true;
		this._optNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optNo.ForeColor = System.Drawing.Color.Black;
		this._optNo.Location = new System.Drawing.Point(53, 1);
		this._optNo.Name = "optNo";
		this._optNo.Size = new System.Drawing.Size(41, 19);
		this._optNo.TabIndex = 1;
		this._optNo.TabStop = true;
		this._optNo.Text = "No";
		this._optNo.UseVisualStyleBackColor = true;
		this._optYes.AutoSize = true;
		this._optYes.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optYes.ForeColor = System.Drawing.Color.Black;
		this._optYes.Location = new System.Drawing.Point(4, 1);
		this._optYes.Name = "optYes";
		this._optYes.Size = new System.Drawing.Size(43, 19);
		this._optYes.TabIndex = 0;
		this._optYes.Text = "Yes";
		this._optYes.UseVisualStyleBackColor = true;
		this._cmbEEMR.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbEEMR.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbEEMR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbEEMR.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbEEMR.ForeColor = System.Drawing.Color.Black;
		this._cmbEEMR.FormattingEnabled = true;
		this._cmbEEMR.Items.AddRange(new object[7] { "365", "360", "313", "312", "310", "261", "258" });
		this._cmbEEMR.Location = new System.Drawing.Point(206, 92);
		this._cmbEEMR.Name = "cmbEEMR";
		this._cmbEEMR.Size = new System.Drawing.Size(70, 23);
		this._cmbEEMR.TabIndex = 2;
		this._txtSalary.BackColor = System.Drawing.Color.White;
		this._txtSalary.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtSalary.ForeColor = System.Drawing.Color.Black;
		this._txtSalary.Location = new System.Drawing.Point(283, 92);
		this._txtSalary.MaxLength = 19;
		this._txtSalary.Name = "txtSalary";
		this._txtSalary.Size = new System.Drawing.Size(75, 23);
		this._txtSalary.TabIndex = 3;
		this._txtSalary.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblSalary.BackColor = System.Drawing.Color.Transparent;
		this._lblSalary.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSalary.Location = new System.Drawing.Point(283, 73);
		this._lblSalary.Name = "lblSalary";
		this._lblSalary.Size = new System.Drawing.Size(75, 16);
		this._lblSalary.TabIndex = 105;
		this._lblSalary.Text = "Salary";
		this._lblSalary.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblCOLA.BackColor = System.Drawing.Color.Transparent;
		this._lblCOLA.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCOLA.Location = new System.Drawing.Point(364, 73);
		this._lblCOLA.Name = "lblCOLA";
		this._lblCOLA.Size = new System.Drawing.Size(60, 16);
		this._lblCOLA.TabIndex = 107;
		this._lblCOLA.Text = "COLA";
		this._lblCOLA.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._txtCOLA.BackColor = System.Drawing.Color.White;
		this._txtCOLA.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtCOLA.ForeColor = System.Drawing.Color.Black;
		this._txtCOLA.Location = new System.Drawing.Point(364, 92);
		this._txtCOLA.MaxLength = 19;
		this._txtCOLA.Name = "txtCOLA";
		this._txtCOLA.Size = new System.Drawing.Size(60, 23);
		this._txtCOLA.TabIndex = 4;
		this._txtCOLA.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._cmbGrouping.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbGrouping.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbGrouping.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbGrouping.DisplayMember = "name";
		this._cmbGrouping.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbGrouping.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbGrouping.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbGrouping.ForeColor = System.Drawing.Color.Black;
		this._cmbGrouping.Location = new System.Drawing.Point(929, 89);
		this._cmbGrouping.Name = "cmbGrouping";
		this._cmbGrouping.Size = new System.Drawing.Size(140, 23);
		this._cmbGrouping.TabIndex = 8;
		this._cmbGrouping.ValueMember = "code";
		this._txtCompanyPosition.BackColor = System.Drawing.Color.White;
		this._txtCompanyPosition.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtCompanyPosition.ForeColor = System.Drawing.Color.Black;
		this._txtCompanyPosition.Location = new System.Drawing.Point(773, 90);
		this._txtCompanyPosition.MaxLength = 40;
		this._txtCompanyPosition.Name = "txtCompanyPosition";
		this._txtCompanyPosition.Size = new System.Drawing.Size(150, 23);
		this._txtCompanyPosition.TabIndex = 7;
		this._cmbDepartment.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbDepartment.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbDepartment.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbDepartment.DisplayMember = "name";
		this._cmbDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbDepartment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbDepartment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbDepartment.ForeColor = System.Drawing.Color.Black;
		this._cmbDepartment.Location = new System.Drawing.Point(612, 92);
		this._cmbDepartment.Name = "cmbDepartment";
		this._cmbDepartment.Size = new System.Drawing.Size(155, 23);
		this._cmbDepartment.TabIndex = 6;
		this._cmbDepartment.ValueMember = "code";
		this._lblGrouping.BackColor = System.Drawing.Color.Transparent;
		this._lblGrouping.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblGrouping.Location = new System.Drawing.Point(929, 70);
		this._lblGrouping.Name = "lblGrouping";
		this._lblGrouping.Size = new System.Drawing.Size(140, 16);
		this._lblGrouping.TabIndex = 113;
		this._lblGrouping.Text = "Grouping";
		this._lblGrouping.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblCompanyPosition.BackColor = System.Drawing.Color.Transparent;
		this._lblCompanyPosition.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCompanyPosition.Location = new System.Drawing.Point(773, 71);
		this._lblCompanyPosition.Name = "lblCompanyPosition";
		this._lblCompanyPosition.Size = new System.Drawing.Size(150, 16);
		this._lblCompanyPosition.TabIndex = 112;
		this._lblCompanyPosition.Text = "Company Position";
		this._lblCompanyPosition.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblDepartment.BackColor = System.Drawing.Color.Transparent;
		this._lblDepartment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDepartment.Location = new System.Drawing.Point(612, 73);
		this._lblDepartment.Name = "lblDepartment";
		this._lblDepartment.Size = new System.Drawing.Size(155, 16);
		this._lblDepartment.TabIndex = 111;
		this._lblDepartment.Text = "Department";
		this._lblDepartment.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._grdEmployment.AllowUserToAddRows = false;
		this._grdEmployment.AllowUserToDeleteRows = false;
		dataGridViewCellStyle15.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle15.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle15.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle15.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle15.SelectionForeColor = System.Drawing.Color.White;
		this._grdEmployment.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle15;
		this._grdEmployment.BackgroundColor = System.Drawing.Color.White;
		this._grdEmployment.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle16.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle16.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle16.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle16.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle16.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle16.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdEmployment.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle16;
		this._grdEmployment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdEmployment.Columns.AddRange(this._colStart, this._colEnd, this._DataGridViewTextBoxColumn1, this._DataGridViewTextBoxColumn2, this._DataGridViewTextBoxColumn3);
		this._grdEmployment.DataMember = "Employee_Employment";
		dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle17.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle17.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle17.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle17.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle17.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdEmployment.DefaultCellStyle = dataGridViewCellStyle17;
		this._grdEmployment.EnableHeadersVisualStyles = false;
		this._grdEmployment.GridColor = System.Drawing.Color.White;
		this._grdEmployment.Location = new System.Drawing.Point(49, 341);
		this._grdEmployment.Name = "grdEmployment";
		this._grdEmployment.ReadOnly = true;
		dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle18.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle18.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle18.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle18.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle18.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle18.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdEmployment.RowHeadersDefaultCellStyle = dataGridViewCellStyle18;
		this._grdEmployment.RowHeadersVisible = false;
		dataGridViewCellStyle19.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle19.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle19.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle19.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle19.SelectionForeColor = System.Drawing.Color.White;
		this._grdEmployment.RowsDefaultCellStyle = dataGridViewCellStyle19;
		this._grdEmployment.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdEmployment.Size = new System.Drawing.Size(427, 147);
		this._grdEmployment.TabIndex = 114;
		this._grdEmployment.TabStop = false;
		this._grdEmployment.Visible = false;
		this._colStart.DataPropertyName = "start_date";
		dataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle20.Format = "MM/dd/yyyy";
		dataGridViewCellStyle20.NullValue = null;
		this._colStart.DefaultCellStyle = dataGridViewCellStyle20;
		this._colStart.HeaderText = "START";
		this._colStart.Name = "colStart";
		this._colStart.ReadOnly = true;
		this._colEnd.DataPropertyName = "end_date";
		dataGridViewCellStyle21.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle21.Format = "MM/dd/yyyy";
		this._colEnd.DefaultCellStyle = dataGridViewCellStyle21;
		this._colEnd.HeaderText = "END";
		this._colEnd.Name = "colEnd";
		this._colEnd.ReadOnly = true;
		this._DataGridViewTextBoxColumn1.DataPropertyName = "type";
		dataGridViewCellStyle22.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._DataGridViewTextBoxColumn1.DefaultCellStyle = dataGridViewCellStyle22;
		this._DataGridViewTextBoxColumn1.HeaderText = "TYPE";
		this._DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1";
		this._DataGridViewTextBoxColumn1.ReadOnly = true;
		this._DataGridViewTextBoxColumn1.Visible = false;
		this._DataGridViewTextBoxColumn2.DataPropertyName = "type_name";
		dataGridViewCellStyle23.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._DataGridViewTextBoxColumn2.DefaultCellStyle = dataGridViewCellStyle23;
		this._DataGridViewTextBoxColumn2.HeaderText = "TYPE";
		this._DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2";
		this._DataGridViewTextBoxColumn2.ReadOnly = true;
		this._DataGridViewTextBoxColumn2.Width = 200;
		this._DataGridViewTextBoxColumn3.DataPropertyName = "employee_code";
		this._DataGridViewTextBoxColumn3.HeaderText = "CODE";
		this._DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3";
		this._DataGridViewTextBoxColumn3.ReadOnly = true;
		this._DataGridViewTextBoxColumn3.Visible = false;
		this._DataGridViewTextBoxColumn3.Width = 5;
		this._cmbRegion.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbRegion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbRegion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbRegion.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbRegion.ForeColor = System.Drawing.Color.Black;
		this._cmbRegion.FormattingEnabled = true;
		this._cmbRegion.Items.AddRange(new object[17]
		{
			"I", "II", "III", "IV-A", "IV-B", "V", "VI", "VII", "VIII", "IX",
			"X", "XI", "XII", "XIII", "ARMM", "CAR", "NCR"
		});
		this._cmbRegion.Location = new System.Drawing.Point(536, 92);
		this._cmbRegion.Name = "cmbRegion";
		this._cmbRegion.Size = new System.Drawing.Size(70, 23);
		this._cmbRegion.TabIndex = 5;
		this._lblRegion.BackColor = System.Drawing.Color.Transparent;
		this._lblRegion.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblRegion.Location = new System.Drawing.Point(536, 73);
		this._lblRegion.Name = "lblRegion";
		this._lblRegion.Size = new System.Drawing.Size(70, 16);
		this._lblRegion.TabIndex = 116;
		this._lblRegion.Text = "Region";
		this._lblRegion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._cmbStatus.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbStatus.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbStatus.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbStatus.DisplayMember = "name";
		this._cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbStatus.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbStatus.ForeColor = System.Drawing.Color.Black;
		this._cmbStatus.Items.AddRange(new object[6] { "Regular", "Casual", "Contractual/Project-Based", "Seasonal", "Probationary", "Apprentices/Learners" });
		this._cmbStatus.Location = new System.Drawing.Point(1075, 89);
		this._cmbStatus.Name = "cmbStatus";
		this._cmbStatus.Size = new System.Drawing.Size(120, 23);
		this._cmbStatus.TabIndex = 9;
		this._cmbStatus.ValueMember = "code";
		this._lblStatus.BackColor = System.Drawing.Color.Transparent;
		this._lblStatus.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblStatus.Location = new System.Drawing.Point(1075, 70);
		this._lblStatus.Name = "lblStatus";
		this._lblStatus.Size = new System.Drawing.Size(120, 16);
		this._lblStatus.TabIndex = 128;
		this._lblStatus.Text = "Status";
		this._lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblSalarySource.BackColor = System.Drawing.Color.Transparent;
		this._lblSalarySource.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSalarySource.Location = new System.Drawing.Point(1201, 53);
		this._lblSalarySource.Name = "lblSalarySource";
		this._lblSalarySource.Size = new System.Drawing.Size(60, 33);
		this._lblSalarySource.TabIndex = 129;
		this._lblSalarySource.Text = "Salary Source";
		this._lblSalarySource.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._cmbSalarySource.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbSalarySource.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbSalarySource.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbSalarySource.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbSalarySource.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbSalarySource.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbSalarySource.ForeColor = System.Drawing.Color.Black;
		this._cmbSalarySource.Items.AddRange(new object[2] { "Primary", "Secondary" });
		this._cmbSalarySource.Location = new System.Drawing.Point(1201, 89);
		this._cmbSalarySource.Name = "cmbSalarySource";
		this._cmbSalarySource.Size = new System.Drawing.Size(60, 23);
		this._cmbSalarySource.TabIndex = 10;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(1330, 600);
		base.Controls.Add(this._cmbSalarySource);
		base.Controls.Add(this._lblSalarySource);
		base.Controls.Add(this._lblStatus);
		base.Controls.Add(this._cmbStatus);
		base.Controls.Add(this._lblRegion);
		base.Controls.Add(this._cmbRegion);
		base.Controls.Add(this._grdEmployment);
		base.Controls.Add(this._cmbGrouping);
		base.Controls.Add(this._txtCompanyPosition);
		base.Controls.Add(this._cmbDepartment);
		base.Controls.Add(this._lblGrouping);
		base.Controls.Add(this._lblCompanyPosition);
		base.Controls.Add(this._lblDepartment);
		base.Controls.Add(this._lblCOLA);
		base.Controls.Add(this._txtCOLA);
		base.Controls.Add(this._lblSalary);
		base.Controls.Add(this._txtSalary);
		base.Controls.Add(this._cmbEEMR);
		base.Controls.Add(this._pnlActive);
		base.Controls.Add(this._lblMWE);
		base.Controls.Add(this._lblEEMR);
		base.Controls.Add(this._grdDetail);
		base.Controls.Add(this._lblType);
		base.Controls.Add(this._cmbType);
		base.Controls.Add(this._lblDate);
		base.Controls.Add(this._dtpDate);
		base.Name = "frmRFEmployeeSalaryRate";
		base.Controls.SetChildIndex(this._dtpDate, 0);
		base.Controls.SetChildIndex(this._lblDate, 0);
		base.Controls.SetChildIndex(this._cmbType, 0);
		base.Controls.SetChildIndex(this._lblType, 0);
		base.Controls.SetChildIndex(this._grdDetail, 0);
		base.Controls.SetChildIndex(this._lblEEMR, 0);
		base.Controls.SetChildIndex(this._lblMWE, 0);
		base.Controls.SetChildIndex(this._pnlActive, 0);
		base.Controls.SetChildIndex(this._cmbEEMR, 0);
		base.Controls.SetChildIndex(this._txtSalary, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this.btnArrowUp, 0);
		base.Controls.SetChildIndex(this.btnArrowDown, 0);
		base.Controls.SetChildIndex(this._lblSalary, 0);
		base.Controls.SetChildIndex(this._txtCOLA, 0);
		base.Controls.SetChildIndex(this._lblCOLA, 0);
		base.Controls.SetChildIndex(this._lblDepartment, 0);
		base.Controls.SetChildIndex(this._lblCompanyPosition, 0);
		base.Controls.SetChildIndex(this._lblGrouping, 0);
		base.Controls.SetChildIndex(this._cmbDepartment, 0);
		base.Controls.SetChildIndex(this._txtCompanyPosition, 0);
		base.Controls.SetChildIndex(this._cmbGrouping, 0);
		base.Controls.SetChildIndex(this._grdEmployment, 0);
		base.Controls.SetChildIndex(this._cmbRegion, 0);
		base.Controls.SetChildIndex(this._lblRegion, 0);
		base.Controls.SetChildIndex(this._cmbStatus, 0);
		base.Controls.SetChildIndex(this._lblStatus, 0);
		base.Controls.SetChildIndex(this._lblSalarySource, 0);
		base.Controls.SetChildIndex(this._cmbSalarySource, 0);
		((System.ComponentModel.ISupportInitialize)this._grdDetail).EndInit();
		this._pnlActive.ResumeLayout(false);
		this._pnlActive.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._grdEmployment).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public void ClearInfo()
	{
		dtpDate.Value = DateAndTime.Now;
		cmbType.SelectedIndex = 0;
		cmbEEMR.SelectedIndex = 0;
		txtCOLA.Clear();
		optNo.Checked = true;
		cmbRegion.SelectedIndex = 0;
		if (cmbDepartment.Items.Count > 0)
		{
			cmbDepartment.SelectedIndex = 0;
		}
		txtCompanyPosition.Clear();
		if (cmbGrouping.Items.Count > 0)
		{
			cmbGrouping.SelectedIndex = 0;
		}
		GridDelete();
		GridFill(0m);
	}

	public void GridDelete()
	{
		myDSGrid.Clear();
	}

	public void GridFill(decimal intCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[2];
		myDAGrid = new SqlDataAdapter("SELECT employee_code, date, type, CASE type WHEN 'M' THEN 'Monthly' WHEN 'D' THEN 'Daily' END AS type_name, eemr, salary, cola, mwe, RTRIM(region) AS region, department_code, RTRIM(Department.name) AS department_name, RTRIM(company_position) AS company_position, grouping_code, RTRIM(Grouping.name) AS grouping_name, status, CASE status WHEN 'R' THEN 'Regular' WHEN 'C' THEN 'Casual' WHEN 'S' THEN 'Seasonal' WHEN 'CP' THEN 'Contractual/Project-Based' WHEN 'P' THEN 'Probationary' WHEN 'AL' THEN 'Apprentices/Learners' END status_name, salary_source, CASE salary_source WHEN 'P' THEN 'Primary' WHEN 'S' THEN 'Secondary' END salary_source_name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code INNER JOIN [Grouping] ON Employee_Salary_Rate.grouping_code = [Grouping].code WHERE employee_code = " + Conversions.ToString(intCodeNumber) + " ORDER BY date", selectConnection);
		myDAGrid.Fill(myDSGrid, "Employee_Salary_Rate");
		array[0] = myDSGrid.Tables[0].Columns["employee_code"];
		array[1] = myDSGrid.Tables[0].Columns["date"];
		myDSGrid.Tables[0].PrimaryKey = array;
		grdDetail.DataSource = myDSGrid;
		RefreshButton();
	}

	public void GridUpdatePrimaryKey(int intCode)
	{
		checked
		{
			int num = myDSGrid.Tables["Employee_Salary_Rate"].Rows.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				myDSGrid.Tables["Employee_Salary_Rate"].Rows[i][0] = intCode;
			}
		}
	}

	public void FillDatabaseRecord(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		string[] array = new string[3] { "INSERT INTO Employee_Salary_Rate (employee_code, date, type, eemr, salary, cola, mwe, region, department_code, company_position, grouping_code, status, salary_source) VALUES (@employee_code, @date, @type, @eemr, @salary, @cola, @mwe, @region, @department_code, @company_position, @grouping_code, @status, @salary_source)", "UPDATE Employee_Salary_Rate SET type = @type, eemr = @eemr, salary = @salary, cola = @cola, mwe = @mwe, region = @region, department_code = @department_code, company_position = @company_position, grouping_code = @grouping_code, status = @status, salary_source = @salary_source WHERE employee_code = @employee_code AND date = @date", "DELETE Employee_Salary_Rate WHERE employee_code = @employee_code AND date = @date" };
		int num = 0;
		do
		{
			SqlCommand sqlCommand = new SqlCommand(array[num], myConnection, mySQLTransaction);
			sqlCommand.Parameters.Add("@employee_code", SqlDbType.Int, 4, "employee_code");
			sqlCommand.Parameters.Add("@date", SqlDbType.Date, 8, "date");
			sqlCommand.Parameters.Add("@type", SqlDbType.Char, 1, "type");
			sqlCommand.Parameters.Add("@eemr", SqlDbType.Money, 8, "eemr");
			sqlCommand.Parameters.Add("@salary", SqlDbType.Money, 8, "salary");
			sqlCommand.Parameters.Add("@cola", SqlDbType.Money, 8, "cola");
			sqlCommand.Parameters.Add("@mwe", SqlDbType.Char, 1, "mwe");
			sqlCommand.Parameters.Add("@region", SqlDbType.Char, 10, "region");
			sqlCommand.Parameters.Add("@department_code", SqlDbType.Int, 4, "department_code");
			sqlCommand.Parameters.Add("@company_position", SqlDbType.Char, 40, "company_position");
			sqlCommand.Parameters.Add("@grouping_code", SqlDbType.Int, 4, "grouping_code");
			sqlCommand.Parameters.Add("@status", SqlDbType.Char, 2, "status");
			sqlCommand.Parameters.Add("@salary_source", SqlDbType.Char, 1, "salary_source");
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
			myDAGrid.Update(myDSGrid.GetChanges(), "Employee_Salary_Rate");
		}
	}

	public override void RecordIn()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string[] array = new string[4] { "Payroll_Attendance", "Payroll_Leave", "Off_Payroll_Attendance", "Off_Payroll_Leave" };
		object[] array2 = new object[2];
		string left = "";
		bool flag = false;
		bool flag2 = false;
		bool flag3 = true;
		DataTable dataTable = myDSGrid.Tables["Employee_Salary_Rate"];
		txtSalary.Text = Strings.Replace(txtSalary.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtCompanyPosition.Text = Strings.Replace(txtCompanyPosition.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		string strFieldName = lblSalary.Text;
		TextBox o = txtSalary;
		modValidation.NotNumber(strFieldName, ref flag3, ref o, blnRequired: true);
		txtSalary = (ccTextBox)o;
		string strFieldName2 = lblCOLA.Text;
		o = txtCOLA;
		modValidation.NotNumberZeroOK(strFieldName2, ref flag3, ref o, blnRequired: true, blnFraction: true);
		txtCOLA = (ccTextBox)o;
		string strFieldName3 = lblCompanyPosition.Text;
		o = txtCompanyPosition;
		modValidation.NotBlank(strFieldName3, ref flag3, ref o);
		txtCompanyPosition = (ccTextBox)o;
		if (!flag3)
		{
			return;
		}
		array2[0] = intPublicEmployeeCode;
		array2[1] = Strings.Format(dtpDate.Value, "MM/dd/yyyy");
		DataRow dataRow = dataTable.Rows.Find(array2);
		if (dataRow != null)
		{
			modMessages.ItemInError();
			dtpDate.Focus();
			return;
		}
		flag2 = false;
		grdDetail.Sort(grdDetail.Columns["colDate"], ListSortDirection.Ascending);
		checked
		{
			int num = grdDetail.RowCount - 1;
			DateTime dateTime = default;
			for (int i = 0; i <= num; i++)
			{
				if (Operators.ConditionalCompareObjectGreater(grdDetail[1, i].Value, dtpDate.Value, TextCompare: false))
				{
					dateTime = Conversions.ToDate(grdDetail[1, i].Value);
					flag2 = true;
					break;
				}
			}
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			int num2 = 0;
			SqlDataReader sqlDataReader;
			do
			{
				if (flag2)
				{
					sqlCommand.CommandText = "SELECT * FROM " + array[num2] + " INNER JOIN Payroll ON " + array[num2] + ".ref_code = Payroll.ref_code WHERE employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " AND date_day BETWEEN '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' AND '" + Conversions.ToString(dateTime.AddDays(-1.0)) + "'";
				}
				else
				{
					sqlCommand.CommandText = "SELECT * FROM " + array[num2] + " INNER JOIN Payroll ON " + array[num2] + ".ref_code = Payroll.ref_code WHERE employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " AND '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' <= date_day";
				}
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					modMessages.RateUsedError("Salary Rate");
					return;
				}
				sqlDataReader.Close();
				num2++;
			}
			while (num2 <= 1);
			int num3 = 2;
			do
			{
				if (flag2)
				{
					sqlCommand.CommandText = "SELECT * FROM " + array[num3] + " INNER JOIN Off_Payroll ON " + array[num3] + ".ref_code = Off_Payroll.ref_code WHERE employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " AND date_day BETWEEN '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' AND '" + Conversions.ToString(dateTime.AddDays(-1.0)) + "'";
				}
				else
				{
					sqlCommand.CommandText = "SELECT * FROM " + array[num3] + " INNER JOIN Off_Payroll ON " + array[num3] + ".ref_code = Off_Payroll.ref_code WHERE employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " AND '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' <= date_day";
				}
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					modMessages.RateUsedError("Salary Rate");
					return;
				}
				sqlDataReader.Close();
				num3++;
			}
			while (num3 <= 3);
			if (flag2)
			{
				sqlCommand.CommandText = "SELECT * FROM PaySlip INNER JOIN PaySlip_Detail ON PaySlip.payslip_no = PaySlip_Detail.payslip_no WHERE employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " AND to_date BETWEEN '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' AND '" + Conversions.ToString(dateTime.AddDays(-1.0)) + "'";
			}
			else
			{
				sqlCommand.CommandText = "SELECT * FROM PaySlip INNER JOIN PaySlip_Detail ON PaySlip.payslip_no = PaySlip_Detail.payslip_no WHERE employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " AND '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' <= to_date";
			}
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				modMessages.IssuedError("Payslip for this employee");
				return;
			}
			sqlDataReader.Close();
			if (flag2)
			{
				sqlCommand.CommandText = "SELECT * FROM Off_PaySlip INNER JOIN Off_PaySlip_Detail ON Off_PaySlip.payslip_no = Off_PaySlip_Detail.payslip_no WHERE employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " AND to_date BETWEEN '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' AND '" + Conversions.ToString(dateTime.AddDays(-1.0)) + "'";
			}
			else
			{
				sqlCommand.CommandText = "SELECT * FROM Off_PaySlip INNER JOIN Off_PaySlip_Detail ON Off_PaySlip.payslip_no = Off_PaySlip_Detail.payslip_no WHERE employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " AND '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' <= to_date";
			}
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				modMessages.IssuedError("Unofficial Payslip for this employee");
				return;
			}
			sqlDataReader.Close();
			if (Operators.CompareString(cmbType.Text, "Monthly", TextCompare: false) == 0)
			{
				DataRow[] array3 = dataTable.Select("[date] < '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "'");
				for (int j = 0; j < array3.Length; j++)
				{
					left = Conversions.ToString(array3[j]["type"]);
				}
				if (!((dtpDate.Value.Day == intMonthFirstDay) | (dtpDate.Value.Day == intMonthSecondDay)))
				{
					int num4 = grdEmployment.Rows.Count - 1;
					for (int k = 0; k <= num4; k++)
					{
						Operators.ConditionalCompareObjectEqual(grdEmployment[1, k].Value, dtpDate.Value, TextCompare: false);
					}
					if (!flag & (Operators.CompareString(left, "D", TextCompare: false) == 0))
					{
						modMessages.RateTypeError(Strings.Format(dtpDate.Value, "MM/dd/yyyy"));
						return;
					}
					if (!flag & (Operators.CompareString(left, "", TextCompare: false) == 0))
					{
						modMessages.RateTypeStyle2Error(Strings.Format(dtpDate.Value, "MM/dd/yyyy"));
						return;
					}
				}
			}
			sqlConnection.Close();
			dataRow = dataTable.NewRow();
			dataRow["employee_code"] = intPublicEmployeeCode;
			dataRow["date"] = Strings.Format(dtpDate.Value, "MM/dd/yyyy");
			string left2 = cmbType.Text;
			if (Operators.CompareString(left2, "Monthly", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left2, "Daily", TextCompare: false) == 0)
				{
					dataRow["type"] = "D";
				}
			}
			else
			{
				dataRow["type"] = "M";
			}
			dataRow["type_name"] = cmbType.Text.Trim();
			dataRow["eemr"] = cmbEEMR.Text.Trim();
			dataRow["salary"] = txtSalary.Text.Trim();
			dataRow["cola"] = txtCOLA.Text.Trim();
			if (optYes.Checked)
			{
				dataRow["mwe"] = "Y";
			}
			else
			{
				dataRow["mwe"] = "N";
			}
			dataRow["region"] = cmbRegion.Text.Trim();
			dataRow["department_code"] = RuntimeHelpers.GetObjectValue(cmbDepartment.SelectedValue);
			dataRow["department_name"] = cmbDepartment.Text.Trim();
			dataRow["company_position"] = txtCompanyPosition.Text.Trim();
			dataRow["grouping_code"] = RuntimeHelpers.GetObjectValue(cmbGrouping.SelectedValue);
			dataRow["grouping_name"] = cmbGrouping.Text.Trim();
			switch (cmbStatus.Text.Trim())
			{
			case "Regular":
				dataRow["status"] = "R";
				break;
			case "Casual":
				dataRow["status"] = "C";
				break;
			case "Seasonal":
				dataRow["status"] = "S";
				break;
			case "Contractual/Project-Based":
				dataRow["status"] = "CP";
				break;
			case "Probationary":
				dataRow["status"] = "p";
				break;
			case "Apprentices/Learners":
				dataRow["status"] = "AL";
				break;
			}
			dataRow["status_name"] = cmbStatus.Text.Trim();
			string left3 = cmbSalarySource.Text.Trim();
			if (Operators.CompareString(left3, "Primary", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left3, "Secondary", TextCompare: false) == 0)
				{
					dataRow["salary_source"] = "S";
				}
			}
			else
			{
				dataRow["salary_source"] = "P";
			}
			dataRow["salary_source_name"] = cmbSalarySource.Text.Trim();
			dataTable.Rows.Add(dataRow);
			RefreshButton();
			dtpDate.Value = DateAndTime.Now;
			cmbEEMR.SelectedIndex = 0;
			txtSalary.Clear();
			txtCOLA.Clear();
			optNo.Checked = true;
			cmbDepartment.SelectedIndex = 0;
			txtCompanyPosition.Clear();
			cmbGrouping.SelectedIndex = 0;
			dtpDate.Focus();
		}
	}

	public override void RecordOut()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string[] array = new string[4] { "Payroll_Attendance", "Payroll_Leave", "Off_Payroll_Attendance", "Off_Payroll_Leave" };
		object[] array2 = new object[2];
		bool flag = false;
		DateTime dateTime = Conversions.ToDate(grdDetail[1, grdDetail.CurrentCell.RowIndex].Value);
		DataTable dataTable = myDSGrid.Tables["Employee_Salary_Rate"];
		flag = false;
		grdDetail.Sort(grdDetail.Columns["colDate"], ListSortDirection.Ascending);
		checked
		{
			int num = grdDetail.RowCount - 1;
			DateTime dateTime2 = default;
			for (int i = 0; i <= num; i++)
			{
				if (Operators.ConditionalCompareObjectGreater(grdDetail[1, i].Value, dateTime, TextCompare: false))
				{
					dateTime2 = Conversions.ToDate(grdDetail[1, i].Value);
					flag = true;
					break;
				}
			}
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			int num2 = 0;
			SqlDataReader sqlDataReader;
			do
			{
				if (flag)
				{
					sqlCommand.CommandText = "SELECT * FROM " + array[num2] + " INNER JOIN Payroll ON " + array[num2] + ".ref_code = Payroll.ref_code WHERE employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " AND date_day BETWEEN '" + Strings.Format(dateTime, "MM/dd/yyyy") + "' AND '" + Strings.Format(dateTime2.AddDays(-1.0), "MM/dd/yyyy") + "'";
				}
				else
				{
					sqlCommand.CommandText = "SELECT * FROM " + array[num2] + " INNER JOIN Payroll ON " + array[num2] + ".ref_code = Payroll.ref_code WHERE employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " AND '" + Strings.Format(dateTime, "MM/dd/yyyy") + "' <= date_day";
				}
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					modMessages.RateUsedError("Salary Rate");
					return;
				}
				sqlDataReader.Close();
				num2++;
			}
			while (num2 <= 1);
			int num3 = 2;
			do
			{
				if (flag)
				{
					sqlCommand.CommandText = "SELECT * FROM " + array[num3] + " INNER JOIN Off_Payroll ON " + array[num3] + ".ref_code = Off_Payroll.ref_code WHERE employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " AND date_day BETWEEN '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' AND '" + Conversions.ToString(dateTime2.AddDays(-1.0)) + "'";
				}
				else
				{
					sqlCommand.CommandText = "SELECT * FROM " + array[num3] + " INNER JOIN Off_Payroll ON " + array[num3] + ".ref_code = Off_Payroll.ref_code WHERE employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " AND '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' <= date_day";
				}
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					modMessages.RateUsedError("Salary Rate");
					return;
				}
				sqlDataReader.Close();
				num3++;
			}
			while (num3 <= 3);
			if (flag)
			{
				sqlCommand.CommandText = "SELECT * FROM PaySlip INNER JOIN PaySlip_Detail ON PaySlip.payslip_no = PaySlip_Detail.payslip_no WHERE employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " AND to_date BETWEEN '" + Strings.Format(dateTime, "MM/dd/yyyy") + "' AND '" + Strings.Format(dateTime2.AddDays(-1.0), "MM/dd/yyyy") + "'";
			}
			else
			{
				sqlCommand.CommandText = "SELECT * FROM PaySlip INNER JOIN PaySlip_Detail ON PaySlip.payslip_no = PaySlip_Detail.payslip_no WHERE employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " AND '" + Strings.Format(dateTime, "MM/dd/yyyy") + "' <= to_date";
			}
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				modMessages.IssuedError("Payslip for this employee");
				return;
			}
			sqlDataReader.Close();
			if (flag)
			{
				sqlCommand.CommandText = "SELECT * FROM Off_PaySlip INNER JOIN Off_PaySlip_Detail ON Off_PaySlip.payslip_no = Off_PaySlip_Detail.payslip_no WHERE employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " AND to_date BETWEEN '" + Strings.Format(dateTime, "MM/dd/yyyy") + "' AND '" + Strings.Format(dateTime2.AddDays(-1.0), "MM/dd/yyyy") + "'";
			}
			else
			{
				sqlCommand.CommandText = "SELECT * FROM Off_PaySlip INNER JOIN Off_PaySlip_Detail ON Off_PaySlip.payslip_no = Off_PaySlip_Detail.payslip_no WHERE employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " AND '" + Strings.Format(dateTime, "MM/dd/yyyy") + "' <= to_date";
			}
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				modMessages.IssuedError("Unofficial Payslip for this employee");
				return;
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			array2[0] = RuntimeHelpers.GetObjectValue(grdDetail[0, grdDetail.CurrentCell.RowIndex].Value);
			array2[1] = RuntimeHelpers.GetObjectValue(grdDetail[1, grdDetail.CurrentCell.RowIndex].Value);
			dtpDate.Value = Conversions.ToDate(grdDetail[1, grdDetail.CurrentCell.RowIndex].Value);
			cmbType.Text = Conversions.ToString(grdDetail[3, grdDetail.CurrentCell.RowIndex].Value);
			cmbEEMR.Text = Conversions.ToString(grdDetail[4, grdDetail.CurrentCell.RowIndex].Value);
			txtSalary.Text = Strings.Format(RuntimeHelpers.GetObjectValue(grdDetail[5, grdDetail.CurrentCell.RowIndex].Value), "#,###.##");
			txtCOLA.Text = Strings.Format(RuntimeHelpers.GetObjectValue(grdDetail[6, grdDetail.CurrentCell.RowIndex].Value), "#,##0.##");
			if (Operators.ConditionalCompareObjectEqual(grdDetail[7, grdDetail.CurrentCell.RowIndex].Value, "Y", TextCompare: false))
			{
				optYes.Checked = true;
			}
			else
			{
				optNo.Checked = true;
			}
			cmbRegion.Text = Strings.Trim(Conversions.ToString(grdDetail[8, grdDetail.CurrentCell.RowIndex].Value));
			cmbDepartment.SelectedValue = RuntimeHelpers.GetObjectValue(grdDetail[9, grdDetail.CurrentCell.RowIndex].Value);
			txtCompanyPosition.Text = Conversions.ToString(grdDetail[11, grdDetail.CurrentCell.RowIndex].Value);
			cmbGrouping.SelectedValue = RuntimeHelpers.GetObjectValue(grdDetail[12, grdDetail.CurrentCell.RowIndex].Value);
			cmbStatus.Text = Conversions.ToString(grdDetail[14, grdDetail.CurrentCell.RowIndex].Value);
			cmbSalarySource.Text = Conversions.ToString(grdDetail[16, grdDetail.CurrentCell.RowIndex].Value);
			dataTable.Rows.Find(array2)?.Delete();
			RefreshButton();
			dtpDate.Focus();
		}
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

	public void ValidateData(ref bool blnPass)
	{
	}

	private void frmRFEmployeeSalaryDetail_Load(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string left = "";
		txtCompanyPosition.lblAssign = lblCompanyPosition;
		cmbEEMR.lblAssign = lblEEMR;
		ComboBox o = cmbDepartment;
		modFunctions.FillGlobalCombo("Department", ref o, "", "", "");
		cmbDepartment = o;
		o = cmbGrouping;
		modFunctions.FillGlobalCombo("Grouping", ref o, "", "", "");
		cmbGrouping = o;
		cmbType.SelectedIndex = 0;
		cmbEEMR.SelectedIndex = 0;
		cmbRegion.SelectedIndex = 0;
		cmbStatus.SelectedIndex = 0;
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = "SELECT period_schedule, period_other_month, period_other_day FROM Company_Policy WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		int month = default;
		int day = default;
		if (sqlDataReader.Read())
		{
			left = Conversions.ToString(sqlDataReader.GetValue(0));
			month = Conversions.ToInteger(sqlDataReader.GetValue(1));
			day = Conversions.ToInteger(sqlDataReader.GetValue(2));
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		if (Operators.CompareString(left, "R", TextCompare: false) != 0)
		{
			if (Operators.CompareString(left, "I", TextCompare: false) == 0)
			{
				DateTime dateTime = new DateTime(2018, month, day);
				intMonthFirstDay = day;
				if (intMonthFirstDay > 15)
				{
					dateTime = dateTime.AddDays(-15.0);
					intMonthSecondDay = dateTime.Day;
					dateTime = dateTime.AddDays(15.0).AddDays(15.0);
				}
				else
				{
					intMonthSecondDay = dateTime.AddDays(15.0).Day;
				}
			}
		}
		else
		{
			intMonthFirstDay = 1;
			intMonthSecondDay = 16;
		}
	}

	private void grdDetail_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		if (grdDetail.RowCount > 0)
		{
			frmRFEmployeeSalaryRateEdit frmRFEmployeeSalaryRateEdit2 = new frmRFEmployeeSalaryRateEdit();
			AddOwnedForm(frmRFEmployeeSalaryRateEdit2);
			modVariable.intShareRowIndex = grdDetail.CurrentCell.RowIndex;
			modVariable.strShareEmpRegion = Strings.Trim(Conversions.ToString(grdDetail[8, grdDetail.CurrentCell.RowIndex].Value));
			modVariable.intShareEmpDepartmentCode = Conversions.ToInteger(grdDetail[9, grdDetail.CurrentCell.RowIndex].Value);
			modVariable.strShareEmpCompanyPosition = Conversions.ToString(grdDetail[11, grdDetail.CurrentCell.RowIndex].Value);
			modVariable.intShareEmpGroupCode = Conversions.ToInteger(grdDetail[12, grdDetail.CurrentCell.RowIndex].Value);
			modVariable.strShareEmpStatus = Conversions.ToString(grdDetail[15, grdDetail.CurrentCell.RowIndex].Value);
			frmRFEmployeeSalaryRateEdit2.ShowDialog();
		}
	}

	private void frmRFEmployeeSalaryRate_Activated(object sender, EventArgs e)
	{
		if (modVariable.blnShareEmpSalaryEdit)
		{
			grdDetail[8, modVariable.intShareRowIndex].Value = modVariable.strShareEmpRegion;
			grdDetail[9, modVariable.intShareRowIndex].Value = modVariable.intShareEmpDepartmentCode;
			grdDetail[10, modVariable.intShareRowIndex].Value = modVariable.strShareEmpDepartmentName;
			grdDetail[11, modVariable.intShareRowIndex].Value = modVariable.strShareEmpCompanyPosition;
			grdDetail[12, modVariable.intShareRowIndex].Value = modVariable.intShareEmpGroupCode;
			grdDetail[13, modVariable.intShareRowIndex].Value = modVariable.strShareEmpGroupName;
			switch (modVariable.strShareEmpStatus)
			{
			case "Regular":
				grdDetail[14, modVariable.intShareRowIndex].Value = "R";
				break;
			case "Casual":
				grdDetail[14, modVariable.intShareRowIndex].Value = "C";
				break;
			case "Contractual/Project-Based":
				grdDetail[14, modVariable.intShareRowIndex].Value = "CP";
				break;
			case "Seasonal":
				grdDetail[14, modVariable.intShareRowIndex].Value = "S";
				break;
			case "Probationary":
				grdDetail[14, modVariable.intShareRowIndex].Value = "P";
				break;
			case "Apprentices/Learners":
				grdDetail[14, modVariable.intShareRowIndex].Value = "AL";
				break;
			}
			grdDetail[15, modVariable.intShareRowIndex].Value = modVariable.strShareEmpStatus;
			cmbRegion.Text = modVariable.strShareEmpRegion;
			cmbDepartment.SelectedValue = modVariable.intShareEmpDepartmentCode;
			txtCompanyPosition.Text = modVariable.strShareEmpCompanyPosition;
			cmbGrouping.SelectedValue = modVariable.intShareEmpGroupCode;
			cmbStatus.Text = modVariable.strShareEmpStatus;
			modVariable.blnShareEmpSalaryEdit = false;
		}
	}
}
