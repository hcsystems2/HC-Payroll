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
public class frmTSBatchAdjustmentSalaryRate : frmAUV
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlGroup")]
	private Panel _pnlGroup;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbDepartment")]
	private ComboBox _cmbDepartment;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDepartment")]
	private Label _lblDepartment;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbGrouping")]
	private ComboBox _cmbGrouping;

	[CompilerGenerated]
	[AccessedThroughProperty("btnArrowDownDouble")]
	private ccArrowDoubleDownButton _btnArrowDownDouble;

	[CompilerGenerated]
	[AccessedThroughProperty("lblGrouping")]
	private Label _lblGrouping;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCodeData")]
	private Label _lblCodeData;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbEmployee")]
	private ComboBox _cmbEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("lblEmployee")]
	private Label _lblEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpDate")]
	private DateTimePicker _dtpDate;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDateSet")]
	private Label _lblDateSet;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDate")]
	private Label _lblDate;

	[CompilerGenerated]
	[AccessedThroughProperty("btnDone")]
	private Button _btnDone;

	[CompilerGenerated]
	[AccessedThroughProperty("btnReject")]
	private Button _btnReject;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlWarning")]
	private Panel _pnlWarning;

	[CompilerGenerated]
	[AccessedThroughProperty("lblWarning")]
	private Label _lblWarning;

	[CompilerGenerated]
	[AccessedThroughProperty("lblWarningDetail")]
	private Label _lblWarningDetail;

	[CompilerGenerated]
	[AccessedThroughProperty("grdEmployee")]
	private DataGridView _grdEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCOLA")]
	private Label _lblCOLA;

	[CompilerGenerated]
	[AccessedThroughProperty("txtCOLA")]
	private ccTextBox _txtCOLA;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSalary")]
	private Label _lblSalary;

	[CompilerGenerated]
	[AccessedThroughProperty("txtSalary")]
	private ccTextBox _txtSalary;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbEEMR")]
	private ccCombo _cmbEEMR;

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
	[AccessedThroughProperty("lblEEMR")]
	private Label _lblEEMR;

	[CompilerGenerated]
	[AccessedThroughProperty("lblType")]
	private Label _lblType;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbType")]
	private ComboBox _cmbType;

	[CompilerGenerated]
	[AccessedThroughProperty("grdDone")]
	private DataGridView _grdDone;

	[CompilerGenerated]
	[AccessedThroughProperty("grdReject")]
	private DataGridView _grdReject;

	[CompilerGenerated]
	[AccessedThroughProperty("grdEmployment")]
	private DataGridView _grdEmployment;

	[CompilerGenerated]
	[AccessedThroughProperty("colStart")]
	private DataGridViewTextBoxColumn _colStart;

	[CompilerGenerated]
	[AccessedThroughProperty("colEnd")]
	private DataGridViewTextBoxColumn _colEnd;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn38")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn38;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn39")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn39;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn40")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn40;

	[CompilerGenerated]
	[AccessedThroughProperty("grdDetail")]
	private DataGridView _grdDetail;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn52")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn52;

	[CompilerGenerated]
	[AccessedThroughProperty("colDate")]
	private DataGridViewTextBoxColumn _colDate;

	[CompilerGenerated]
	[AccessedThroughProperty("colType")]
	private DataGridViewTextBoxColumn _colType;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn41")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn41;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn42")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn42;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn43")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn43;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn44")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn44;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn45")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn45;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn46")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn46;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn47")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn47;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn48")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn48;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn49")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn49;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn50")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn50;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn51")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn51;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn53")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn53;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn54")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn54;

	[CompilerGenerated]
	[AccessedThroughProperty("colRefNo")]
	private DataGridViewTextBoxColumn _colRefNo;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn3")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn3;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn4")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn4;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn5")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn5;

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
	[AccessedThroughProperty("DataGridViewTextBoxColumn10")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn10;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn11")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn11;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn12")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn12;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn13")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn13;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn27")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn27;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn30")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn30;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn31")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn31;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn32")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn32;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn33")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn33;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn34")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn34;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn1")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn1;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn2")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn2;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn14")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn14;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn15")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn15;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn16")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn16;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn17")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn17;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn18")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn18;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn19")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn19;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn20")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn20;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn21")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn21;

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
	[AccessedThroughProperty("DataGridViewTextBoxColumn26")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn26;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn35")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn35;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn36")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn36;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn37")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn37;

	[CompilerGenerated]
	[AccessedThroughProperty("colEmployeeCode")]
	private DataGridViewTextBoxColumn _colEmployeeCode;

	[CompilerGenerated]
	[AccessedThroughProperty("colEmployeeName")]
	private DataGridViewTextBoxColumn _colEmployeeName;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn28")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn28;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn29")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn29;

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
	[AccessedThroughProperty("colStatus")]
	private DataGridViewTextBoxColumn _colStatus;

	[CompilerGenerated]
	[AccessedThroughProperty("colStatusName")]
	private DataGridViewTextBoxColumn _colStatusName;

	[CompilerGenerated]
	[AccessedThroughProperty("colSalarySource")]
	private DataGridViewTextBoxColumn _colSalarySource;

	private int intMonthFirstDay;

	private int intMonthSecondDay;

	public DateTime datSetBegin;

	public DateTime datSetEnd;

	public string strOUType;

	public string strSalaryType;

	public int intGlobeTaxPeriodYear;

	public int intGlobeTaxPeriodMonth;

	public DateTime datGlobeTaxStartPeriod;

	public DateTime datGlobeTaxEndPeriod;

	public int intGlobeFirstHalfDay;

	public int intGlobeSecondHalfDay;

	private SqlDataAdapter myDAGrid;

	private DataSet myDSGrid;

	private SqlDataAdapter mySalaryRateDAGrid;

	private DataSet mySalaryRateDSGrid;

	private SqlDataAdapter myEmploymentDAGrid;

	private DataSet myEmploymentDSGrid;

	private SqlDataAdapter myDoneDAGrid;

	private DataSet myDoneDSGrid;

	private SqlDataAdapter myRejectDAGrid;

	private DataSet myRejectDSGrid;

	private bool blnPass;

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
			_btnArrowDownDouble = value;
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
			EventHandler value2 = cmbEmployee_SelectedIndexChanged;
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

	internal virtual Button btnDone
	{
		[CompilerGenerated]
		get
		{
			return _btnDone;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnDone_Click;
			Button button = _btnDone;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnDone = value;
			button = _btnDone;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnReject
	{
		[CompilerGenerated]
		get
		{
			return _btnReject;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnReject_Click;
			Button button = _btnReject;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnReject = value;
			button = _btnReject;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Panel pnlWarning
	{
		[CompilerGenerated]
		get
		{
			return _pnlWarning;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlWarning = value;
		}
	}

	internal virtual Label lblWarning
	{
		[CompilerGenerated]
		get
		{
			return _lblWarning;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblWarning = value;
		}
	}

	internal virtual Label lblWarningDetail
	{
		[CompilerGenerated]
		get
		{
			return _lblWarningDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblWarningDetail = value;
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

	protected virtual DataGridView grdDone
	{
		[CompilerGenerated]
		get
		{
			return _grdDone;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grdDone = value;
		}
	}

	protected virtual DataGridView grdReject
	{
		[CompilerGenerated]
		get
		{
			return _grdReject;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grdReject = value;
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

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn38
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn38;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn38 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn39
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn39;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn39 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn40
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn40;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn40 = value;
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

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn52
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn52;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn52 = value;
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

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn41
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn41;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn41 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn42
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn42;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn42 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn43
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn43;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn43 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn44
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn44;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn44 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn45
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn45;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn45 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn46
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn46;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn46 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn47
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn47;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn47 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn48
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn48;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn48 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn49
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn49;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn49 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn50
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn50;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn50 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn51
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn51;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn51 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn53
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn53;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn53 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn54
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn54;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn54 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colRefNo
	{
		[CompilerGenerated]
		get
		{
			return _colRefNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colRefNo = value;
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

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn27
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn27 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn30
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn30;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn30 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn31
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn31;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn31 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn32
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn32;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn32 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn33
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn33;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn33 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn34
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn34;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn34 = value;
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

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn35
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn35;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn35 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn36
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn36;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn36 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn37
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn37;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn37 = value;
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

	internal virtual DataGridViewTextBoxColumn colEmployeeName
	{
		[CompilerGenerated]
		get
		{
			return _colEmployeeName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colEmployeeName = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn28
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn28;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn28 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn29
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn29 = value;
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

	public frmTSBatchAdjustmentSalaryRate()
	{
		Load += frmTSBatchAdjustment_Load;
		myDAGrid = new SqlDataAdapter();
		myDSGrid = new DataSet();
		mySalaryRateDAGrid = new SqlDataAdapter();
		mySalaryRateDSGrid = new DataSet();
		myEmploymentDAGrid = new SqlDataAdapter();
		myEmploymentDSGrid = new DataSet();
		myDoneDAGrid = new SqlDataAdapter();
		myDoneDSGrid = new DataSet();
		myRejectDAGrid = new SqlDataAdapter();
		myRejectDSGrid = new DataSet();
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle51 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle52 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle53 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle54 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle55 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle56 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle57 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle58 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle59 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle60 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle61 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle62 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle63 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle64 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle65 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle66 = new System.Windows.Forms.DataGridViewCellStyle();
		this._pnlGroup = new System.Windows.Forms.Panel();
		this._cmbDepartment = new System.Windows.Forms.ComboBox();
		this._lblDepartment = new System.Windows.Forms.Label();
		this._cmbGrouping = new System.Windows.Forms.ComboBox();
		this._btnArrowDownDouble = new Payroll_App.ccArrowDoubleDownButton();
		this._lblGrouping = new System.Windows.Forms.Label();
		this._lblCode = new System.Windows.Forms.Label();
		this._lblCodeData = new System.Windows.Forms.Label();
		this._cmbEmployee = new System.Windows.Forms.ComboBox();
		this._lblEmployee = new System.Windows.Forms.Label();
		this._dtpDate = new System.Windows.Forms.DateTimePicker();
		this._lblDateSet = new System.Windows.Forms.Label();
		this._lblDate = new System.Windows.Forms.Label();
		this._btnDone = new System.Windows.Forms.Button();
		this._btnReject = new System.Windows.Forms.Button();
		this._pnlWarning = new System.Windows.Forms.Panel();
		this._lblWarning = new System.Windows.Forms.Label();
		this._lblWarningDetail = new System.Windows.Forms.Label();
		this._grdEmployee = new System.Windows.Forms.DataGridView();
		this._colEmployeeCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEmployeeName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn28 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn29 = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
		this._colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colStatusName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colSalarySource = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._lblCOLA = new System.Windows.Forms.Label();
		this._txtCOLA = new Payroll_App.ccTextBox();
		this._lblSalary = new System.Windows.Forms.Label();
		this._txtSalary = new Payroll_App.ccTextBox();
		this._cmbEEMR = new Payroll_App.ccCombo();
		this._pnlActive = new System.Windows.Forms.Panel();
		this._optNo = new System.Windows.Forms.RadioButton();
		this._optYes = new System.Windows.Forms.RadioButton();
		this._lblMWE = new System.Windows.Forms.Label();
		this._lblEEMR = new System.Windows.Forms.Label();
		this._lblType = new System.Windows.Forms.Label();
		this._cmbType = new System.Windows.Forms.ComboBox();
		this._grdDone = new System.Windows.Forms.DataGridView();
		this._colRefNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn13 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn27 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn30 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn31 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn32 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn33 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn34 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._grdReject = new System.Windows.Forms.DataGridView();
		this._DataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn14 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn15 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn16 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn17 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn18 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn19 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn20 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn21 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn22 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn23 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn24 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn25 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn26 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn35 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn36 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn37 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._grdEmployment = new System.Windows.Forms.DataGridView();
		this._colStart = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEnd = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn38 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn39 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn40 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._grdDetail = new System.Windows.Forms.DataGridView();
		this._DataGridViewTextBoxColumn52 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn41 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn42 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn43 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn44 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn45 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn46 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn47 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn48 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn49 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn50 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn51 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn53 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn54 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._pnlGroup.SuspendLayout();
		this._pnlWarning.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._grdEmployee).BeginInit();
		this._pnlActive.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._grdDone).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._grdReject).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._grdEmployment).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._grdDetail).BeginInit();
		base.SuspendLayout();
		this.btnAdd.FlatAppearance.BorderSize = 0;
		this.btnAdd.Location = new System.Drawing.Point(1208, 667);
		this.btnAdd.TabIndex = 11;
		this.btnUpdate.FlatAppearance.BorderSize = 0;
		this.btnUpdate.Location = new System.Drawing.Point(507, 667);
		this.btnUpdate.TabIndex = 12;
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(1294, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(1264, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(1246, 25);
		this.btnTitle.Text = " BATCH ADJUSTMENT SALARY RATE";
		this.btnVoid.FlatAppearance.BorderSize = 0;
		this.btnVoid.Location = new System.Drawing.Point(13, 667);
		this.btnVoid.TabIndex = 13;
		this.btnArrowDown.FlatAppearance.BorderSize = 0;
		this.btnArrowDown.Location = new System.Drawing.Point(1294, 336);
		this.btnArrowDown.TabIndex = 10;
		this.btnArrowUp.BackgroundImage = Payroll_App.My.Resources.Resources.Arrow_Up_Disabled;
		this.btnArrowUp.FlatAppearance.BorderSize = 0;
		this.btnArrowUp.Location = new System.Drawing.Point(1294, 306);
		this.btnArrowUp.TabIndex = 9;
		this.btnF5.FlatAppearance.BorderSize = 0;
		this.btnF5.Visible = false;
		this.btnF2.FlatAppearance.BorderSize = 0;
		this.btnF2.Visible = false;
		this._pnlGroup.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlGroup.Controls.Add(this._cmbDepartment);
		this._pnlGroup.Controls.Add(this._lblDepartment);
		this._pnlGroup.Controls.Add(this._cmbGrouping);
		this._pnlGroup.Controls.Add(this._btnArrowDownDouble);
		this._pnlGroup.Controls.Add(this._lblGrouping);
		this._pnlGroup.Location = new System.Drawing.Point(12, 90);
		this._pnlGroup.Name = "pnlGroup";
		this._pnlGroup.Size = new System.Drawing.Size(629, 50);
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
		this._btnArrowDownDouble.Visible = false;
		this._lblGrouping.BackColor = System.Drawing.Color.Transparent;
		this._lblGrouping.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblGrouping.Location = new System.Drawing.Point(328, 12);
		this._lblGrouping.Name = "lblGrouping";
		this._lblGrouping.Size = new System.Drawing.Size(73, 23);
		this._lblGrouping.TabIndex = 166;
		this._lblGrouping.Text = "Grouping";
		this._lblGrouping.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblCode.BackColor = System.Drawing.Color.Transparent;
		this._lblCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCode.ForeColor = System.Drawing.Color.Black;
		this._lblCode.Location = new System.Drawing.Point(13, 159);
		this._lblCode.Name = "lblCode";
		this._lblCode.Size = new System.Drawing.Size(58, 16);
		this._lblCode.TabIndex = 397;
		this._lblCode.Text = "Code";
		this._lblCode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblCode.Visible = false;
		this._lblCodeData.BackColor = System.Drawing.Color.White;
		this._lblCodeData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblCodeData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCodeData.Location = new System.Drawing.Point(12, 177);
		this._lblCodeData.Name = "lblCodeData";
		this._lblCodeData.Size = new System.Drawing.Size(59, 23);
		this._lblCodeData.TabIndex = 396;
		this._lblCodeData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblCodeData.Visible = false;
		this._cmbEmployee.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbEmployee.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbEmployee.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbEmployee.DisplayMember = "name";
		this._cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbEmployee.ForeColor = System.Drawing.Color.Black;
		this._cmbEmployee.Location = new System.Drawing.Point(12, 177);
		this._cmbEmployee.Name = "cmbEmployee";
		this._cmbEmployee.Size = new System.Drawing.Size(330, 23);
		this._cmbEmployee.TabIndex = 1;
		this._cmbEmployee.ValueMember = "code";
		this._lblEmployee.BackColor = System.Drawing.Color.Transparent;
		this._lblEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEmployee.ForeColor = System.Drawing.Color.Black;
		this._lblEmployee.Location = new System.Drawing.Point(12, 158);
		this._lblEmployee.Name = "lblEmployee";
		this._lblEmployee.Size = new System.Drawing.Size(330, 16);
		this._lblEmployee.TabIndex = 394;
		this._lblEmployee.Text = "Employee";
		this._lblEmployee.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._dtpDate.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDate.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpDate.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpDate.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpDate.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpDate.CustomFormat = "MM/dd/yyyy";
		this._dtpDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpDate.Location = new System.Drawing.Point(348, 177);
		this._dtpDate.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
		this._dtpDate.Name = "dtpDate";
		this._dtpDate.Size = new System.Drawing.Size(90, 23);
		this._dtpDate.TabIndex = 2;
		this._dtpDate.Value = new System.DateTime(2017, 10, 19, 0, 0, 0, 0);
		this._lblDateSet.BackColor = System.Drawing.Color.Black;
		this._lblDateSet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblDateSet.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDateSet.ForeColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._lblDateSet.Location = new System.Drawing.Point(12, 59);
		this._lblDateSet.Name = "lblDateSet";
		this._lblDateSet.Size = new System.Drawing.Size(250, 23);
		this._lblDateSet.TabIndex = 412;
		this._lblDateSet.Text = "September 20, 2017";
		this._lblDateSet.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblDate.BackColor = System.Drawing.Color.Transparent;
		this._lblDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDate.ForeColor = System.Drawing.Color.Black;
		this._lblDate.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblDate.Location = new System.Drawing.Point(348, 158);
		this._lblDate.Name = "lblDate";
		this._lblDate.Size = new System.Drawing.Size(90, 16);
		this._lblDate.TabIndex = 415;
		this._lblDate.Text = "Date";
		this._lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._btnDone.BackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		this._btnDone.FlatAppearance.BorderSize = 0;
		this._btnDone.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnDone.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnDone.ForeColor = System.Drawing.Color.White;
		this._btnDone.Location = new System.Drawing.Point(13, 463);
		this._btnDone.Name = "btnDone";
		this._btnDone.Size = new System.Drawing.Size(80, 34);
		this._btnDone.TabIndex = 11;
		this._btnDone.Text = "PROCESSED";
		this._btnDone.UseVisualStyleBackColor = false;
		this._btnReject.BackColor = System.Drawing.Color.FromArgb(192, 255, 192);
		this._btnReject.FlatAppearance.BorderSize = 0;
		this._btnReject.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnReject.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnReject.ForeColor = System.Drawing.Color.Black;
		this._btnReject.Location = new System.Drawing.Point(99, 463);
		this._btnReject.Name = "btnReject";
		this._btnReject.Size = new System.Drawing.Size(80, 34);
		this._btnReject.TabIndex = 417;
		this._btnReject.Text = "REJECTED";
		this._btnReject.UseVisualStyleBackColor = false;
		this._pnlWarning.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlWarning.Controls.Add(this._lblWarning);
		this._pnlWarning.Controls.Add(this._lblWarningDetail);
		this._pnlWarning.Location = new System.Drawing.Point(669, 73);
		this._pnlWarning.Name = "pnlWarning";
		this._pnlWarning.Size = new System.Drawing.Size(422, 67);
		this._pnlWarning.TabIndex = 419;
		this._lblWarning.BackColor = System.Drawing.Color.White;
		this._lblWarning.Font = new System.Drawing.Font("Calibri", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblWarning.ForeColor = System.Drawing.Color.Red;
		this._lblWarning.Location = new System.Drawing.Point(0, 0);
		this._lblWarning.Name = "lblWarning";
		this._lblWarning.Size = new System.Drawing.Size(420, 26);
		this._lblWarning.TabIndex = 80;
		this._lblWarning.Text = "WARNING!";
		this._lblWarning.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblWarningDetail.BackColor = System.Drawing.Color.White;
		this._lblWarningDetail.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblWarningDetail.ForeColor = System.Drawing.Color.Firebrick;
		this._lblWarningDetail.Location = new System.Drawing.Point(0, 26);
		this._lblWarningDetail.Name = "lblWarningDetail";
		this._lblWarningDetail.Size = new System.Drawing.Size(421, 34);
		this._lblWarningDetail.TabIndex = 60;
		this._lblWarningDetail.Text = "IT IS RECOMMEND THAT OTHER USER SHOULD NOT USE TRANSACTION PAYROLL AND REFERENCE EMPLOYEE";
		this._lblWarningDetail.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
		this._grdEmployee.Columns.AddRange(this._colEmployeeCode, this._colEmployeeName, this._DataGridViewTextBoxColumn28, this._DataGridViewTextBoxColumn29, this._colTypeName, this._colEEMR, this._colSalary, this._colCOLA, this._colMWE, this._colRegion, this._colDepartmentCode, this._colDepartment, this._colCompanyPosition, this._colGroupingCode, this._colGrouping, this._colStatus, this._colStatusName, this._colSalarySource);
		this._grdEmployee.DataMember = "Employee_Salary_Rate";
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
		this._grdEmployee.Location = new System.Drawing.Point(13, 219);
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
		this._grdEmployee.Size = new System.Drawing.Size(1275, 238);
		this._grdEmployee.TabIndex = 422;
		this._grdEmployee.TabStop = false;
		this._colEmployeeCode.DataPropertyName = "employee_code";
		this._colEmployeeCode.HeaderText = "CODE";
		this._colEmployeeCode.Name = "colEmployeeCode";
		this._colEmployeeCode.ReadOnly = true;
		this._colEmployeeCode.Visible = false;
		this._colEmployeeCode.Width = 5;
		this._colEmployeeName.DataPropertyName = "employee_name";
		this._colEmployeeName.HeaderText = "EMPLOYEE";
		this._colEmployeeName.Name = "colEmployeeName";
		this._colEmployeeName.ReadOnly = true;
		this._colEmployeeName.Width = 330;
		this._DataGridViewTextBoxColumn28.DataPropertyName = "date";
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle6.Format = "MM/dd/yyyy";
		dataGridViewCellStyle6.NullValue = null;
		this._DataGridViewTextBoxColumn28.DefaultCellStyle = dataGridViewCellStyle6;
		this._DataGridViewTextBoxColumn28.HeaderText = "DATE";
		this._DataGridViewTextBoxColumn28.Name = "DataGridViewTextBoxColumn28";
		this._DataGridViewTextBoxColumn28.ReadOnly = true;
		this._DataGridViewTextBoxColumn29.DataPropertyName = "type";
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._DataGridViewTextBoxColumn29.DefaultCellStyle = dataGridViewCellStyle7;
		this._DataGridViewTextBoxColumn29.HeaderText = "TYPE";
		this._DataGridViewTextBoxColumn29.Name = "DataGridViewTextBoxColumn29";
		this._DataGridViewTextBoxColumn29.ReadOnly = true;
		this._DataGridViewTextBoxColumn29.Visible = false;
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
		this._colDepartment.Width = 190;
		this._colCompanyPosition.DataPropertyName = "company_position";
		this._colCompanyPosition.HeaderText = "COMPANY POSITION";
		this._colCompanyPosition.Name = "colCompanyPosition";
		this._colCompanyPosition.ReadOnly = true;
		this._colCompanyPosition.Width = 195;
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
		this._colSalarySource.HeaderText = "SALARY SOURCE";
		this._colSalarySource.Name = "colSalarySource";
		this._colSalarySource.ReadOnly = true;
		this._lblCOLA.BackColor = System.Drawing.Color.Transparent;
		this._lblCOLA.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCOLA.Location = new System.Drawing.Point(693, 158);
		this._lblCOLA.Name = "lblCOLA";
		this._lblCOLA.Size = new System.Drawing.Size(60, 16);
		this._lblCOLA.TabIndex = 434;
		this._lblCOLA.Text = "COLA";
		this._lblCOLA.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._txtCOLA.BackColor = System.Drawing.Color.White;
		this._txtCOLA.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtCOLA.ForeColor = System.Drawing.Color.Black;
		this._txtCOLA.Location = new System.Drawing.Point(693, 177);
		this._txtCOLA.MaxLength = 19;
		this._txtCOLA.Name = "txtCOLA";
		this._txtCOLA.Size = new System.Drawing.Size(60, 23);
		this._txtCOLA.TabIndex = 6;
		this._txtCOLA.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblSalary.BackColor = System.Drawing.Color.Transparent;
		this._lblSalary.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSalary.Location = new System.Drawing.Point(612, 158);
		this._lblSalary.Name = "lblSalary";
		this._lblSalary.Size = new System.Drawing.Size(75, 16);
		this._lblSalary.TabIndex = 433;
		this._lblSalary.Text = "Salary";
		this._lblSalary.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._txtSalary.BackColor = System.Drawing.Color.White;
		this._txtSalary.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtSalary.ForeColor = System.Drawing.Color.Black;
		this._txtSalary.Location = new System.Drawing.Point(612, 177);
		this._txtSalary.MaxLength = 19;
		this._txtSalary.Name = "txtSalary";
		this._txtSalary.Size = new System.Drawing.Size(75, 23);
		this._txtSalary.TabIndex = 5;
		this._txtSalary.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._cmbEEMR.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbEEMR.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbEEMR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbEEMR.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbEEMR.ForeColor = System.Drawing.Color.Black;
		this._cmbEEMR.FormattingEnabled = true;
		this._cmbEEMR.Items.AddRange(new object[7] { "365", "360", "313", "312", "310", "261", "258" });
		this._cmbEEMR.Location = new System.Drawing.Point(535, 177);
		this._cmbEEMR.Name = "cmbEEMR";
		this._cmbEEMR.Size = new System.Drawing.Size(70, 23);
		this._cmbEEMR.TabIndex = 4;
		this._pnlActive.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlActive.Controls.Add(this._optNo);
		this._pnlActive.Controls.Add(this._optYes);
		this._pnlActive.Location = new System.Drawing.Point(759, 177);
		this._pnlActive.Name = "pnlActive";
		this._pnlActive.Size = new System.Drawing.Size(100, 23);
		this._pnlActive.TabIndex = 7;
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
		this._lblMWE.BackColor = System.Drawing.Color.Transparent;
		this._lblMWE.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblMWE.Location = new System.Drawing.Point(759, 158);
		this._lblMWE.Name = "lblMWE";
		this._lblMWE.Size = new System.Drawing.Size(100, 16);
		this._lblMWE.TabIndex = 432;
		this._lblMWE.Text = "MWE";
		this._lblMWE.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblEEMR.BackColor = System.Drawing.Color.Transparent;
		this._lblEEMR.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEEMR.Location = new System.Drawing.Point(535, 158);
		this._lblEEMR.Name = "lblEEMR";
		this._lblEEMR.Size = new System.Drawing.Size(70, 16);
		this._lblEEMR.TabIndex = 431;
		this._lblEEMR.Text = "EEMR";
		this._lblEEMR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblType.BackColor = System.Drawing.Color.Transparent;
		this._lblType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblType.Location = new System.Drawing.Point(445, 158);
		this._lblType.Name = "lblType";
		this._lblType.Size = new System.Drawing.Size(84, 16);
		this._lblType.TabIndex = 430;
		this._lblType.Text = "Type";
		this._lblType.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._cmbType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbType.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbType.ForeColor = System.Drawing.Color.Black;
		this._cmbType.Items.AddRange(new object[2] { "Monthly", "Daily" });
		this._cmbType.Location = new System.Drawing.Point(444, 177);
		this._cmbType.Name = "cmbType";
		this._cmbType.Size = new System.Drawing.Size(85, 23);
		this._cmbType.TabIndex = 3;
		this._grdDone.AllowUserToAddRows = false;
		this._grdDone.AllowUserToDeleteRows = false;
		dataGridViewCellStyle15.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle15.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle15.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle15.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle15.SelectionForeColor = System.Drawing.Color.White;
		this._grdDone.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle15;
		this._grdDone.BackgroundColor = System.Drawing.Color.White;
		this._grdDone.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle16.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle16.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle16.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle16.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle16.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle16.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdDone.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle16;
		this._grdDone.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdDone.Columns.AddRange(this._colRefNo, this._DataGridViewTextBoxColumn3, this._DataGridViewTextBoxColumn4, this._DataGridViewTextBoxColumn5, this._DataGridViewTextBoxColumn6, this._DataGridViewTextBoxColumn7, this._DataGridViewTextBoxColumn8, this._DataGridViewTextBoxColumn9, this._DataGridViewTextBoxColumn10, this._DataGridViewTextBoxColumn11, this._DataGridViewTextBoxColumn12, this._DataGridViewTextBoxColumn13, this._DataGridViewTextBoxColumn27, this._DataGridViewTextBoxColumn30, this._DataGridViewTextBoxColumn31, this._DataGridViewTextBoxColumn32, this._DataGridViewTextBoxColumn33, this._DataGridViewTextBoxColumn34);
		this._grdDone.DataMember = "Batch_Adjustment_Salary_Rate";
		dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle17.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle17.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle17.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle17.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle17.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdDone.DefaultCellStyle = dataGridViewCellStyle17;
		this._grdDone.EnableHeadersVisualStyles = false;
		this._grdDone.GridColor = System.Drawing.Color.White;
		this._grdDone.Location = new System.Drawing.Point(13, 503);
		this._grdDone.Name = "grdDone";
		this._grdDone.ReadOnly = true;
		dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle18.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle18.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle18.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle18.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle18.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle18.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdDone.RowHeadersDefaultCellStyle = dataGridViewCellStyle18;
		this._grdDone.RowHeadersVisible = false;
		dataGridViewCellStyle19.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle19.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle19.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle19.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle19.SelectionForeColor = System.Drawing.Color.White;
		this._grdDone.RowsDefaultCellStyle = dataGridViewCellStyle19;
		this._grdDone.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdDone.Size = new System.Drawing.Size(1275, 158);
		this._grdDone.TabIndex = 435;
		this._grdDone.TabStop = false;
		this._colRefNo.DataPropertyName = "ref_code";
		this._colRefNo.HeaderText = "REF. NO.";
		this._colRefNo.Name = "colRefNo";
		this._colRefNo.ReadOnly = true;
		this._colRefNo.Width = 80;
		this._DataGridViewTextBoxColumn3.DataPropertyName = "employee_code";
		this._DataGridViewTextBoxColumn3.HeaderText = "CODE";
		this._DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3";
		this._DataGridViewTextBoxColumn3.ReadOnly = true;
		this._DataGridViewTextBoxColumn3.Visible = false;
		this._DataGridViewTextBoxColumn3.Width = 5;
		this._DataGridViewTextBoxColumn4.DataPropertyName = "employee_name";
		this._DataGridViewTextBoxColumn4.HeaderText = "EMPLOYEE";
		this._DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4";
		this._DataGridViewTextBoxColumn4.ReadOnly = true;
		this._DataGridViewTextBoxColumn5.DataPropertyName = "date";
		dataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle20.Format = "MM/dd/yyyy";
		dataGridViewCellStyle20.NullValue = null;
		this._DataGridViewTextBoxColumn5.DefaultCellStyle = dataGridViewCellStyle20;
		this._DataGridViewTextBoxColumn5.HeaderText = "DATE";
		this._DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5";
		this._DataGridViewTextBoxColumn5.ReadOnly = true;
		this._DataGridViewTextBoxColumn6.DataPropertyName = "type";
		dataGridViewCellStyle21.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._DataGridViewTextBoxColumn6.DefaultCellStyle = dataGridViewCellStyle21;
		this._DataGridViewTextBoxColumn6.HeaderText = "TYPE";
		this._DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6";
		this._DataGridViewTextBoxColumn6.ReadOnly = true;
		this._DataGridViewTextBoxColumn6.Visible = false;
		this._DataGridViewTextBoxColumn7.DataPropertyName = "type_name";
		dataGridViewCellStyle22.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._DataGridViewTextBoxColumn7.DefaultCellStyle = dataGridViewCellStyle22;
		this._DataGridViewTextBoxColumn7.HeaderText = "TYPE";
		this._DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7";
		this._DataGridViewTextBoxColumn7.ReadOnly = true;
		this._DataGridViewTextBoxColumn7.Width = 90;
		this._DataGridViewTextBoxColumn8.DataPropertyName = "eemr";
		dataGridViewCellStyle23.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle23.Format = "N2";
		dataGridViewCellStyle23.NullValue = null;
		this._DataGridViewTextBoxColumn8.DefaultCellStyle = dataGridViewCellStyle23;
		this._DataGridViewTextBoxColumn8.HeaderText = "EEMR";
		this._DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8";
		this._DataGridViewTextBoxColumn8.ReadOnly = true;
		this._DataGridViewTextBoxColumn8.Width = 75;
		this._DataGridViewTextBoxColumn9.DataPropertyName = "salary";
		dataGridViewCellStyle24.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle24.Format = "N2";
		dataGridViewCellStyle24.NullValue = null;
		this._DataGridViewTextBoxColumn9.DefaultCellStyle = dataGridViewCellStyle24;
		this._DataGridViewTextBoxColumn9.HeaderText = "SALARY";
		this._DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9";
		this._DataGridViewTextBoxColumn9.ReadOnly = true;
		this._DataGridViewTextBoxColumn9.Width = 80;
		this._DataGridViewTextBoxColumn10.DataPropertyName = "cola";
		dataGridViewCellStyle25.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle25.Format = "N2";
		this._DataGridViewTextBoxColumn10.DefaultCellStyle = dataGridViewCellStyle25;
		this._DataGridViewTextBoxColumn10.HeaderText = "COLA";
		this._DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10";
		this._DataGridViewTextBoxColumn10.ReadOnly = true;
		this._DataGridViewTextBoxColumn10.Width = 70;
		this._DataGridViewTextBoxColumn11.DataPropertyName = "mwe";
		dataGridViewCellStyle26.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._DataGridViewTextBoxColumn11.DefaultCellStyle = dataGridViewCellStyle26;
		this._DataGridViewTextBoxColumn11.HeaderText = "MWE";
		this._DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11";
		this._DataGridViewTextBoxColumn11.ReadOnly = true;
		this._DataGridViewTextBoxColumn11.Width = 105;
		this._DataGridViewTextBoxColumn12.DataPropertyName = "region";
		dataGridViewCellStyle27.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._DataGridViewTextBoxColumn12.DefaultCellStyle = dataGridViewCellStyle27;
		this._DataGridViewTextBoxColumn12.HeaderText = "REGION";
		this._DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12";
		this._DataGridViewTextBoxColumn12.ReadOnly = true;
		this._DataGridViewTextBoxColumn12.Width = 75;
		this._DataGridViewTextBoxColumn13.DataPropertyName = "department_code";
		this._DataGridViewTextBoxColumn13.HeaderText = "DEPARTMENT CODE";
		this._DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13";
		this._DataGridViewTextBoxColumn13.ReadOnly = true;
		this._DataGridViewTextBoxColumn13.Visible = false;
		this._DataGridViewTextBoxColumn27.DataPropertyName = "department_name";
		this._DataGridViewTextBoxColumn27.HeaderText = "DEPARTMENT";
		this._DataGridViewTextBoxColumn27.Name = "DataGridViewTextBoxColumn27";
		this._DataGridViewTextBoxColumn27.ReadOnly = true;
		this._DataGridViewTextBoxColumn27.Width = 150;
		this._DataGridViewTextBoxColumn30.DataPropertyName = "company_position";
		this._DataGridViewTextBoxColumn30.HeaderText = "COMPANY POSITION";
		this._DataGridViewTextBoxColumn30.Name = "DataGridViewTextBoxColumn30";
		this._DataGridViewTextBoxColumn30.ReadOnly = true;
		this._DataGridViewTextBoxColumn30.Width = 195;
		this._DataGridViewTextBoxColumn31.DataPropertyName = "grouping_code";
		this._DataGridViewTextBoxColumn31.HeaderText = "GROUPING CODE";
		this._DataGridViewTextBoxColumn31.Name = "DataGridViewTextBoxColumn31";
		this._DataGridViewTextBoxColumn31.ReadOnly = true;
		this._DataGridViewTextBoxColumn31.Visible = false;
		this._DataGridViewTextBoxColumn32.DataPropertyName = "grouping_name";
		this._DataGridViewTextBoxColumn32.HeaderText = "GROUPING";
		this._DataGridViewTextBoxColumn32.Name = "DataGridViewTextBoxColumn32";
		this._DataGridViewTextBoxColumn32.ReadOnly = true;
		this._DataGridViewTextBoxColumn32.Width = 150;
		this._DataGridViewTextBoxColumn33.DataPropertyName = "status";
		this._DataGridViewTextBoxColumn33.HeaderText = "STATUS";
		this._DataGridViewTextBoxColumn33.Name = "DataGridViewTextBoxColumn33";
		this._DataGridViewTextBoxColumn33.ReadOnly = true;
		this._DataGridViewTextBoxColumn33.Visible = false;
		this._DataGridViewTextBoxColumn34.DataPropertyName = "status_name";
		dataGridViewCellStyle28.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._DataGridViewTextBoxColumn34.DefaultCellStyle = dataGridViewCellStyle28;
		this._DataGridViewTextBoxColumn34.HeaderText = "STATUS";
		this._DataGridViewTextBoxColumn34.Name = "DataGridViewTextBoxColumn34";
		this._DataGridViewTextBoxColumn34.ReadOnly = true;
		this._DataGridViewTextBoxColumn34.Width = 115;
		this._grdReject.AllowUserToAddRows = false;
		this._grdReject.AllowUserToDeleteRows = false;
		dataGridViewCellStyle29.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle29.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle29.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle29.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle29.SelectionForeColor = System.Drawing.Color.White;
		this._grdReject.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle29;
		this._grdReject.BackgroundColor = System.Drawing.Color.White;
		this._grdReject.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle30.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle30.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle30.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle30.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle30.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle30.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle30.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdReject.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle30;
		this._grdReject.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdReject.Columns.AddRange(this._DataGridViewTextBoxColumn1, this._DataGridViewTextBoxColumn2, this._DataGridViewTextBoxColumn14, this._DataGridViewTextBoxColumn15, this._DataGridViewTextBoxColumn16, this._DataGridViewTextBoxColumn17, this._DataGridViewTextBoxColumn18, this._DataGridViewTextBoxColumn19, this._DataGridViewTextBoxColumn20, this._DataGridViewTextBoxColumn21, this._DataGridViewTextBoxColumn22, this._DataGridViewTextBoxColumn23, this._DataGridViewTextBoxColumn24, this._DataGridViewTextBoxColumn25, this._DataGridViewTextBoxColumn26, this._DataGridViewTextBoxColumn35, this._DataGridViewTextBoxColumn36, this._DataGridViewTextBoxColumn37);
		this._grdReject.DataMember = "Batch_Adjustment_Salary_Rate";
		dataGridViewCellStyle31.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle31.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle31.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle31.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle31.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle31.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle31.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdReject.DefaultCellStyle = dataGridViewCellStyle31;
		this._grdReject.EnableHeadersVisualStyles = false;
		this._grdReject.GridColor = System.Drawing.Color.White;
		this._grdReject.Location = new System.Drawing.Point(13, 503);
		this._grdReject.Name = "grdReject";
		this._grdReject.ReadOnly = true;
		dataGridViewCellStyle32.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle32.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle32.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle32.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle32.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle32.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle32.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdReject.RowHeadersDefaultCellStyle = dataGridViewCellStyle32;
		this._grdReject.RowHeadersVisible = false;
		dataGridViewCellStyle33.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle33.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle33.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle33.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle33.SelectionForeColor = System.Drawing.Color.White;
		this._grdReject.RowsDefaultCellStyle = dataGridViewCellStyle33;
		this._grdReject.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdReject.Size = new System.Drawing.Size(1275, 158);
		this._grdReject.TabIndex = 436;
		this._grdReject.TabStop = false;
		this._grdReject.Visible = false;
		this._DataGridViewTextBoxColumn1.DataPropertyName = "ref_code";
		dataGridViewCellStyle34.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._DataGridViewTextBoxColumn1.DefaultCellStyle = dataGridViewCellStyle34;
		this._DataGridViewTextBoxColumn1.HeaderText = "REF. NO.";
		this._DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1";
		this._DataGridViewTextBoxColumn1.ReadOnly = true;
		this._DataGridViewTextBoxColumn1.Width = 80;
		this._DataGridViewTextBoxColumn2.DataPropertyName = "employee_code";
		this._DataGridViewTextBoxColumn2.HeaderText = "CODE";
		this._DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2";
		this._DataGridViewTextBoxColumn2.ReadOnly = true;
		this._DataGridViewTextBoxColumn2.Visible = false;
		this._DataGridViewTextBoxColumn2.Width = 5;
		this._DataGridViewTextBoxColumn14.DataPropertyName = "employee_name";
		this._DataGridViewTextBoxColumn14.HeaderText = "EMPLOYEE";
		this._DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14";
		this._DataGridViewTextBoxColumn14.ReadOnly = true;
		this._DataGridViewTextBoxColumn15.DataPropertyName = "date";
		dataGridViewCellStyle35.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle35.Format = "MM/dd/yyyy";
		dataGridViewCellStyle35.NullValue = null;
		this._DataGridViewTextBoxColumn15.DefaultCellStyle = dataGridViewCellStyle35;
		this._DataGridViewTextBoxColumn15.HeaderText = "DATE";
		this._DataGridViewTextBoxColumn15.Name = "DataGridViewTextBoxColumn15";
		this._DataGridViewTextBoxColumn15.ReadOnly = true;
		this._DataGridViewTextBoxColumn16.DataPropertyName = "type";
		dataGridViewCellStyle36.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._DataGridViewTextBoxColumn16.DefaultCellStyle = dataGridViewCellStyle36;
		this._DataGridViewTextBoxColumn16.HeaderText = "TYPE";
		this._DataGridViewTextBoxColumn16.Name = "DataGridViewTextBoxColumn16";
		this._DataGridViewTextBoxColumn16.ReadOnly = true;
		this._DataGridViewTextBoxColumn16.Visible = false;
		this._DataGridViewTextBoxColumn17.DataPropertyName = "type_name";
		dataGridViewCellStyle37.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._DataGridViewTextBoxColumn17.DefaultCellStyle = dataGridViewCellStyle37;
		this._DataGridViewTextBoxColumn17.HeaderText = "TYPE";
		this._DataGridViewTextBoxColumn17.Name = "DataGridViewTextBoxColumn17";
		this._DataGridViewTextBoxColumn17.ReadOnly = true;
		this._DataGridViewTextBoxColumn17.Width = 90;
		this._DataGridViewTextBoxColumn18.DataPropertyName = "eemr";
		dataGridViewCellStyle38.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle38.Format = "N2";
		dataGridViewCellStyle38.NullValue = null;
		this._DataGridViewTextBoxColumn18.DefaultCellStyle = dataGridViewCellStyle38;
		this._DataGridViewTextBoxColumn18.HeaderText = "EEMR";
		this._DataGridViewTextBoxColumn18.Name = "DataGridViewTextBoxColumn18";
		this._DataGridViewTextBoxColumn18.ReadOnly = true;
		this._DataGridViewTextBoxColumn18.Width = 75;
		this._DataGridViewTextBoxColumn19.DataPropertyName = "salary";
		dataGridViewCellStyle39.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle39.Format = "N2";
		dataGridViewCellStyle39.NullValue = null;
		this._DataGridViewTextBoxColumn19.DefaultCellStyle = dataGridViewCellStyle39;
		this._DataGridViewTextBoxColumn19.HeaderText = "SALARY";
		this._DataGridViewTextBoxColumn19.Name = "DataGridViewTextBoxColumn19";
		this._DataGridViewTextBoxColumn19.ReadOnly = true;
		this._DataGridViewTextBoxColumn19.Width = 80;
		this._DataGridViewTextBoxColumn20.DataPropertyName = "cola";
		dataGridViewCellStyle40.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle40.Format = "N2";
		this._DataGridViewTextBoxColumn20.DefaultCellStyle = dataGridViewCellStyle40;
		this._DataGridViewTextBoxColumn20.HeaderText = "COLA";
		this._DataGridViewTextBoxColumn20.Name = "DataGridViewTextBoxColumn20";
		this._DataGridViewTextBoxColumn20.ReadOnly = true;
		this._DataGridViewTextBoxColumn20.Width = 70;
		this._DataGridViewTextBoxColumn21.DataPropertyName = "mwe";
		dataGridViewCellStyle41.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._DataGridViewTextBoxColumn21.DefaultCellStyle = dataGridViewCellStyle41;
		this._DataGridViewTextBoxColumn21.HeaderText = "MWE";
		this._DataGridViewTextBoxColumn21.Name = "DataGridViewTextBoxColumn21";
		this._DataGridViewTextBoxColumn21.ReadOnly = true;
		this._DataGridViewTextBoxColumn21.Width = 105;
		this._DataGridViewTextBoxColumn22.DataPropertyName = "region";
		dataGridViewCellStyle42.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._DataGridViewTextBoxColumn22.DefaultCellStyle = dataGridViewCellStyle42;
		this._DataGridViewTextBoxColumn22.HeaderText = "REGION";
		this._DataGridViewTextBoxColumn22.Name = "DataGridViewTextBoxColumn22";
		this._DataGridViewTextBoxColumn22.ReadOnly = true;
		this._DataGridViewTextBoxColumn22.Width = 75;
		this._DataGridViewTextBoxColumn23.DataPropertyName = "department_code";
		this._DataGridViewTextBoxColumn23.HeaderText = "DEPARTMENT CODE";
		this._DataGridViewTextBoxColumn23.Name = "DataGridViewTextBoxColumn23";
		this._DataGridViewTextBoxColumn23.ReadOnly = true;
		this._DataGridViewTextBoxColumn23.Visible = false;
		this._DataGridViewTextBoxColumn24.DataPropertyName = "department_name";
		this._DataGridViewTextBoxColumn24.HeaderText = "DEPARTMENT";
		this._DataGridViewTextBoxColumn24.Name = "DataGridViewTextBoxColumn24";
		this._DataGridViewTextBoxColumn24.ReadOnly = true;
		this._DataGridViewTextBoxColumn24.Width = 150;
		this._DataGridViewTextBoxColumn25.DataPropertyName = "company_position";
		this._DataGridViewTextBoxColumn25.HeaderText = "COMPANY POSITION";
		this._DataGridViewTextBoxColumn25.Name = "DataGridViewTextBoxColumn25";
		this._DataGridViewTextBoxColumn25.ReadOnly = true;
		this._DataGridViewTextBoxColumn25.Width = 195;
		this._DataGridViewTextBoxColumn26.DataPropertyName = "grouping_code";
		this._DataGridViewTextBoxColumn26.HeaderText = "GROUPING CODE";
		this._DataGridViewTextBoxColumn26.Name = "DataGridViewTextBoxColumn26";
		this._DataGridViewTextBoxColumn26.ReadOnly = true;
		this._DataGridViewTextBoxColumn26.Visible = false;
		this._DataGridViewTextBoxColumn35.DataPropertyName = "grouping_name";
		this._DataGridViewTextBoxColumn35.HeaderText = "GROUPING";
		this._DataGridViewTextBoxColumn35.Name = "DataGridViewTextBoxColumn35";
		this._DataGridViewTextBoxColumn35.ReadOnly = true;
		this._DataGridViewTextBoxColumn35.Width = 150;
		this._DataGridViewTextBoxColumn36.DataPropertyName = "status";
		this._DataGridViewTextBoxColumn36.HeaderText = "STATUS";
		this._DataGridViewTextBoxColumn36.Name = "DataGridViewTextBoxColumn36";
		this._DataGridViewTextBoxColumn36.ReadOnly = true;
		this._DataGridViewTextBoxColumn36.Visible = false;
		this._DataGridViewTextBoxColumn37.DataPropertyName = "status_name";
		dataGridViewCellStyle43.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._DataGridViewTextBoxColumn37.DefaultCellStyle = dataGridViewCellStyle43;
		this._DataGridViewTextBoxColumn37.HeaderText = "STATUS";
		this._DataGridViewTextBoxColumn37.Name = "DataGridViewTextBoxColumn37";
		this._DataGridViewTextBoxColumn37.ReadOnly = true;
		this._DataGridViewTextBoxColumn37.Width = 115;
		this._grdEmployment.AllowUserToAddRows = false;
		this._grdEmployment.AllowUserToDeleteRows = false;
		dataGridViewCellStyle44.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle44.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle44.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle44.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle44.SelectionForeColor = System.Drawing.Color.White;
		this._grdEmployment.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle44;
		this._grdEmployment.BackgroundColor = System.Drawing.Color.White;
		this._grdEmployment.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle45.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle45.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle45.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle45.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle45.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle45.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle45.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdEmployment.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle45;
		this._grdEmployment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdEmployment.Columns.AddRange(this._colStart, this._colEnd, this._DataGridViewTextBoxColumn38, this._DataGridViewTextBoxColumn39, this._DataGridViewTextBoxColumn40);
		this._grdEmployment.DataMember = "Employee_Employment";
		dataGridViewCellStyle46.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle46.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle46.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle46.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle46.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle46.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle46.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdEmployment.DefaultCellStyle = dataGridViewCellStyle46;
		this._grdEmployment.EnableHeadersVisualStyles = false;
		this._grdEmployment.GridColor = System.Drawing.Color.White;
		this._grdEmployment.Location = new System.Drawing.Point(1087, 151);
		this._grdEmployment.Name = "grdEmployment";
		this._grdEmployment.ReadOnly = true;
		dataGridViewCellStyle47.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle47.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle47.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle47.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle47.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle47.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle47.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdEmployment.RowHeadersDefaultCellStyle = dataGridViewCellStyle47;
		this._grdEmployment.RowHeadersVisible = false;
		dataGridViewCellStyle48.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle48.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle48.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle48.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle48.SelectionForeColor = System.Drawing.Color.White;
		this._grdEmployment.RowsDefaultCellStyle = dataGridViewCellStyle48;
		this._grdEmployment.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdEmployment.Size = new System.Drawing.Size(201, 49);
		this._grdEmployment.TabIndex = 437;
		this._grdEmployment.TabStop = false;
		this._grdEmployment.Visible = false;
		this._colStart.DataPropertyName = "start_date";
		dataGridViewCellStyle49.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle49.Format = "MM/dd/yyyy";
		dataGridViewCellStyle49.NullValue = null;
		this._colStart.DefaultCellStyle = dataGridViewCellStyle49;
		this._colStart.HeaderText = "START";
		this._colStart.Name = "colStart";
		this._colStart.ReadOnly = true;
		this._colEnd.DataPropertyName = "end_date";
		dataGridViewCellStyle50.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle50.Format = "MM/dd/yyyy";
		this._colEnd.DefaultCellStyle = dataGridViewCellStyle50;
		this._colEnd.HeaderText = "END";
		this._colEnd.Name = "colEnd";
		this._colEnd.ReadOnly = true;
		this._DataGridViewTextBoxColumn38.DataPropertyName = "type";
		dataGridViewCellStyle51.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._DataGridViewTextBoxColumn38.DefaultCellStyle = dataGridViewCellStyle51;
		this._DataGridViewTextBoxColumn38.HeaderText = "TYPE";
		this._DataGridViewTextBoxColumn38.Name = "DataGridViewTextBoxColumn38";
		this._DataGridViewTextBoxColumn38.ReadOnly = true;
		this._DataGridViewTextBoxColumn38.Visible = false;
		this._DataGridViewTextBoxColumn39.DataPropertyName = "type_name";
		dataGridViewCellStyle52.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._DataGridViewTextBoxColumn39.DefaultCellStyle = dataGridViewCellStyle52;
		this._DataGridViewTextBoxColumn39.HeaderText = "TYPE";
		this._DataGridViewTextBoxColumn39.Name = "DataGridViewTextBoxColumn39";
		this._DataGridViewTextBoxColumn39.ReadOnly = true;
		this._DataGridViewTextBoxColumn39.Width = 200;
		this._DataGridViewTextBoxColumn40.DataPropertyName = "employee_code";
		this._DataGridViewTextBoxColumn40.HeaderText = "CODE";
		this._DataGridViewTextBoxColumn40.Name = "DataGridViewTextBoxColumn40";
		this._DataGridViewTextBoxColumn40.ReadOnly = true;
		this._DataGridViewTextBoxColumn40.Visible = false;
		this._DataGridViewTextBoxColumn40.Width = 5;
		this._grdDetail.AllowUserToAddRows = false;
		this._grdDetail.AllowUserToDeleteRows = false;
		dataGridViewCellStyle53.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle53.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle53.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle53.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle53.SelectionForeColor = System.Drawing.Color.White;
		this._grdDetail.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle53;
		this._grdDetail.BackgroundColor = System.Drawing.Color.White;
		this._grdDetail.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle54.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle54.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle54.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle54.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle54.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle54.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle54.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdDetail.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle54;
		this._grdDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdDetail.Columns.AddRange(this._DataGridViewTextBoxColumn52, this._colDate, this._colType, this._DataGridViewTextBoxColumn41, this._DataGridViewTextBoxColumn42, this._DataGridViewTextBoxColumn43, this._DataGridViewTextBoxColumn44, this._DataGridViewTextBoxColumn45, this._DataGridViewTextBoxColumn46, this._DataGridViewTextBoxColumn47, this._DataGridViewTextBoxColumn48, this._DataGridViewTextBoxColumn49, this._DataGridViewTextBoxColumn50, this._DataGridViewTextBoxColumn51, this._DataGridViewTextBoxColumn53, this._DataGridViewTextBoxColumn54);
		this._grdDetail.DataMember = "Employee_Salary_Rate";
		dataGridViewCellStyle55.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle55.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle55.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle55.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle55.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle55.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle55.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdDetail.DefaultCellStyle = dataGridViewCellStyle55;
		this._grdDetail.EnableHeadersVisualStyles = false;
		this._grdDetail.GridColor = System.Drawing.Color.White;
		this._grdDetail.Location = new System.Drawing.Point(1176, 69);
		this._grdDetail.Name = "grdDetail";
		this._grdDetail.ReadOnly = true;
		dataGridViewCellStyle56.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle56.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle56.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle56.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle56.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle56.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle56.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdDetail.RowHeadersDefaultCellStyle = dataGridViewCellStyle56;
		this._grdDetail.RowHeadersVisible = false;
		dataGridViewCellStyle57.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle57.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle57.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle57.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle57.SelectionForeColor = System.Drawing.Color.White;
		this._grdDetail.RowsDefaultCellStyle = dataGridViewCellStyle57;
		this._grdDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdDetail.Size = new System.Drawing.Size(112, 76);
		this._grdDetail.TabIndex = 438;
		this._grdDetail.TabStop = false;
		this._grdDetail.Visible = false;
		this._DataGridViewTextBoxColumn52.DataPropertyName = "employee_code";
		this._DataGridViewTextBoxColumn52.HeaderText = "CODE";
		this._DataGridViewTextBoxColumn52.Name = "DataGridViewTextBoxColumn52";
		this._DataGridViewTextBoxColumn52.ReadOnly = true;
		this._DataGridViewTextBoxColumn52.Visible = false;
		this._DataGridViewTextBoxColumn52.Width = 5;
		this._colDate.DataPropertyName = "date";
		dataGridViewCellStyle58.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle58.Format = "MM/dd/yyyy";
		dataGridViewCellStyle58.NullValue = null;
		this._colDate.DefaultCellStyle = dataGridViewCellStyle58;
		this._colDate.HeaderText = "DATE";
		this._colDate.Name = "colDate";
		this._colDate.ReadOnly = true;
		this._colType.DataPropertyName = "type";
		dataGridViewCellStyle59.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colType.DefaultCellStyle = dataGridViewCellStyle59;
		this._colType.HeaderText = "TYPE";
		this._colType.Name = "colType";
		this._colType.ReadOnly = true;
		this._colType.Visible = false;
		this._DataGridViewTextBoxColumn41.DataPropertyName = "type_name";
		dataGridViewCellStyle60.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._DataGridViewTextBoxColumn41.DefaultCellStyle = dataGridViewCellStyle60;
		this._DataGridViewTextBoxColumn41.HeaderText = "TYPE";
		this._DataGridViewTextBoxColumn41.Name = "DataGridViewTextBoxColumn41";
		this._DataGridViewTextBoxColumn41.ReadOnly = true;
		this._DataGridViewTextBoxColumn41.Width = 90;
		this._DataGridViewTextBoxColumn42.DataPropertyName = "eemr";
		dataGridViewCellStyle61.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle61.Format = "N2";
		dataGridViewCellStyle61.NullValue = null;
		this._DataGridViewTextBoxColumn42.DefaultCellStyle = dataGridViewCellStyle61;
		this._DataGridViewTextBoxColumn42.HeaderText = "EEMR";
		this._DataGridViewTextBoxColumn42.Name = "DataGridViewTextBoxColumn42";
		this._DataGridViewTextBoxColumn42.ReadOnly = true;
		this._DataGridViewTextBoxColumn42.Width = 75;
		this._DataGridViewTextBoxColumn43.DataPropertyName = "salary";
		dataGridViewCellStyle62.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle62.Format = "N2";
		dataGridViewCellStyle62.NullValue = null;
		this._DataGridViewTextBoxColumn43.DefaultCellStyle = dataGridViewCellStyle62;
		this._DataGridViewTextBoxColumn43.HeaderText = "SALARY";
		this._DataGridViewTextBoxColumn43.Name = "DataGridViewTextBoxColumn43";
		this._DataGridViewTextBoxColumn43.ReadOnly = true;
		this._DataGridViewTextBoxColumn43.Width = 80;
		this._DataGridViewTextBoxColumn44.DataPropertyName = "cola";
		dataGridViewCellStyle63.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle63.Format = "N2";
		this._DataGridViewTextBoxColumn44.DefaultCellStyle = dataGridViewCellStyle63;
		this._DataGridViewTextBoxColumn44.HeaderText = "COLA";
		this._DataGridViewTextBoxColumn44.Name = "DataGridViewTextBoxColumn44";
		this._DataGridViewTextBoxColumn44.ReadOnly = true;
		this._DataGridViewTextBoxColumn44.Width = 70;
		this._DataGridViewTextBoxColumn45.DataPropertyName = "mwe";
		dataGridViewCellStyle64.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._DataGridViewTextBoxColumn45.DefaultCellStyle = dataGridViewCellStyle64;
		this._DataGridViewTextBoxColumn45.HeaderText = "MWE";
		this._DataGridViewTextBoxColumn45.Name = "DataGridViewTextBoxColumn45";
		this._DataGridViewTextBoxColumn45.ReadOnly = true;
		this._DataGridViewTextBoxColumn45.Width = 105;
		this._DataGridViewTextBoxColumn46.DataPropertyName = "region";
		dataGridViewCellStyle65.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._DataGridViewTextBoxColumn46.DefaultCellStyle = dataGridViewCellStyle65;
		this._DataGridViewTextBoxColumn46.HeaderText = "REGION";
		this._DataGridViewTextBoxColumn46.Name = "DataGridViewTextBoxColumn46";
		this._DataGridViewTextBoxColumn46.ReadOnly = true;
		this._DataGridViewTextBoxColumn46.Width = 75;
		this._DataGridViewTextBoxColumn47.DataPropertyName = "department_code";
		this._DataGridViewTextBoxColumn47.HeaderText = "DEPARTMENT CODE";
		this._DataGridViewTextBoxColumn47.Name = "DataGridViewTextBoxColumn47";
		this._DataGridViewTextBoxColumn47.ReadOnly = true;
		this._DataGridViewTextBoxColumn47.Visible = false;
		this._DataGridViewTextBoxColumn48.DataPropertyName = "department_name";
		this._DataGridViewTextBoxColumn48.HeaderText = "DEPARTMENT";
		this._DataGridViewTextBoxColumn48.Name = "DataGridViewTextBoxColumn48";
		this._DataGridViewTextBoxColumn48.ReadOnly = true;
		this._DataGridViewTextBoxColumn48.Width = 190;
		this._DataGridViewTextBoxColumn49.DataPropertyName = "company_position";
		this._DataGridViewTextBoxColumn49.HeaderText = "COMPANY POSITION";
		this._DataGridViewTextBoxColumn49.Name = "DataGridViewTextBoxColumn49";
		this._DataGridViewTextBoxColumn49.ReadOnly = true;
		this._DataGridViewTextBoxColumn49.Width = 195;
		this._DataGridViewTextBoxColumn50.DataPropertyName = "grouping_code";
		this._DataGridViewTextBoxColumn50.HeaderText = "GROUPING CODE";
		this._DataGridViewTextBoxColumn50.Name = "DataGridViewTextBoxColumn50";
		this._DataGridViewTextBoxColumn50.ReadOnly = true;
		this._DataGridViewTextBoxColumn50.Visible = false;
		this._DataGridViewTextBoxColumn51.DataPropertyName = "grouping_name";
		this._DataGridViewTextBoxColumn51.HeaderText = "GROUPING";
		this._DataGridViewTextBoxColumn51.Name = "DataGridViewTextBoxColumn51";
		this._DataGridViewTextBoxColumn51.ReadOnly = true;
		this._DataGridViewTextBoxColumn51.Width = 155;
		this._DataGridViewTextBoxColumn53.DataPropertyName = "status";
		this._DataGridViewTextBoxColumn53.HeaderText = "STATUS";
		this._DataGridViewTextBoxColumn53.Name = "DataGridViewTextBoxColumn53";
		this._DataGridViewTextBoxColumn53.ReadOnly = true;
		this._DataGridViewTextBoxColumn53.Visible = false;
		this._DataGridViewTextBoxColumn54.DataPropertyName = "status_name";
		dataGridViewCellStyle66.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._DataGridViewTextBoxColumn54.DefaultCellStyle = dataGridViewCellStyle66;
		this._DataGridViewTextBoxColumn54.HeaderText = "STATUS";
		this._DataGridViewTextBoxColumn54.Name = "DataGridViewTextBoxColumn54";
		this._DataGridViewTextBoxColumn54.ReadOnly = true;
		this._DataGridViewTextBoxColumn54.Width = 115;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(1330, 710);
		base.Controls.Add(this._grdDetail);
		base.Controls.Add(this._grdEmployment);
		base.Controls.Add(this._lblCOLA);
		base.Controls.Add(this._txtCOLA);
		base.Controls.Add(this._lblSalary);
		base.Controls.Add(this._txtSalary);
		base.Controls.Add(this._cmbEEMR);
		base.Controls.Add(this._pnlActive);
		base.Controls.Add(this._lblMWE);
		base.Controls.Add(this._lblEEMR);
		base.Controls.Add(this._lblType);
		base.Controls.Add(this._cmbType);
		base.Controls.Add(this._grdEmployee);
		base.Controls.Add(this._pnlWarning);
		base.Controls.Add(this._btnReject);
		base.Controls.Add(this._lblDate);
		base.Controls.Add(this._dtpDate);
		base.Controls.Add(this._btnDone);
		base.Controls.Add(this._lblDateSet);
		base.Controls.Add(this._cmbEmployee);
		base.Controls.Add(this._lblEmployee);
		base.Controls.Add(this._pnlGroup);
		base.Controls.Add(this._lblCodeData);
		base.Controls.Add(this._lblCode);
		base.Controls.Add(this._grdDone);
		base.Controls.Add(this._grdReject);
		base.Name = "frmTSBatchAdjustmentSalaryRate";
		base.Controls.SetChildIndex(this._grdReject, 0);
		base.Controls.SetChildIndex(this._grdDone, 0);
		base.Controls.SetChildIndex(this._lblCode, 0);
		base.Controls.SetChildIndex(this._lblCodeData, 0);
		base.Controls.SetChildIndex(this._pnlGroup, 0);
		base.Controls.SetChildIndex(this._lblEmployee, 0);
		base.Controls.SetChildIndex(this._cmbEmployee, 0);
		base.Controls.SetChildIndex(this._lblDateSet, 0);
		base.Controls.SetChildIndex(this._btnDone, 0);
		base.Controls.SetChildIndex(this._dtpDate, 0);
		base.Controls.SetChildIndex(this._lblDate, 0);
		base.Controls.SetChildIndex(this._btnReject, 0);
		base.Controls.SetChildIndex(this._pnlWarning, 0);
		base.Controls.SetChildIndex(this._grdEmployee, 0);
		base.Controls.SetChildIndex(this._cmbType, 0);
		base.Controls.SetChildIndex(this._lblType, 0);
		base.Controls.SetChildIndex(this._lblEEMR, 0);
		base.Controls.SetChildIndex(this._lblMWE, 0);
		base.Controls.SetChildIndex(this._pnlActive, 0);
		base.Controls.SetChildIndex(this._cmbEEMR, 0);
		base.Controls.SetChildIndex(this._txtSalary, 0);
		base.Controls.SetChildIndex(this._lblSalary, 0);
		base.Controls.SetChildIndex(this._txtCOLA, 0);
		base.Controls.SetChildIndex(this._lblCOLA, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnF5, 0);
		base.Controls.SetChildIndex(this.btnF2, 0);
		base.Controls.SetChildIndex(this.btnArrowUp, 0);
		base.Controls.SetChildIndex(this.btnArrowDown, 0);
		base.Controls.SetChildIndex(this.btnUpdate, 0);
		base.Controls.SetChildIndex(this.btnAdd, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this.btnVoid, 0);
		base.Controls.SetChildIndex(this._grdEmployment, 0);
		base.Controls.SetChildIndex(this._grdDetail, 0);
		this._pnlGroup.ResumeLayout(false);
		this._pnlWarning.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._grdEmployee).EndInit();
		this._pnlActive.ResumeLayout(false);
		this._pnlActive.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._grdDone).EndInit();
		((System.ComponentModel.ISupportInitialize)this._grdReject).EndInit();
		((System.ComponentModel.ISupportInitialize)this._grdEmployment).EndInit();
		((System.ComponentModel.ISupportInitialize)this._grdDetail).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void ClearPanelOther()
	{
		btnDone.BackColor = Color.FromArgb(192, 255, 192);
		btnDone.ForeColor = Color.Black;
		btnReject.BackColor = Color.FromArgb(192, 255, 192);
		btnReject.ForeColor = Color.Black;
	}

	private int CheckEmployed(DateTime datDateDay, double dblEmployeeCode)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = " Select [start_date] FROM Employee_Employment WHERE status = '" + strOUType + "' AND employee_code = " + Conversions.ToString(dblEmployeeCode) + " AND '" + Strings.Format(datDateDay, "MM/dd/yyyy") + "' BETWEEN [start_date] AND end_date";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		int result = (sqlDataReader.Read() ? 1 : 0);
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	private int CheckEmployeeSalaryRate(DateTime datDate, double dblEmployeeCode)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT employee_code FROM Employee_Salary_Rate WHERE [date] = '" + Strings.Format(datDate, "MM/dd/yyyy") + "' AND employee_code = " + Conversions.ToString(dblEmployeeCode);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		int result = (sqlDataReader.Read() ? 1 : 0);
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	private int CheckFailPayslip(DateTime datFrom, DateTime datTo, double dblEmployeeCode)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		string left = strOUType;
		if (Operators.CompareString(left, "O", TextCompare: false) != 0)
		{
			if (Operators.CompareString(left, "U", TextCompare: false) == 0)
			{
				sqlCommand.CommandText = "SELECT Off_PaySlip.payslip_no FROM Off_PaySlip INNER JOIN Off_PaySlip_Detail ON Off_PaySlip.payslip_no = Off_PaySlip_Detail.payslip_no WHERE '" + Strings.Format(datFrom, "MM/dd/yyyy") + "' <= to_date And '" + Strings.Format(datTo, "MM/dd/yyyy") + "' >= from_date AND employee_code = " + Conversions.ToString(dblEmployeeCode);
			}
		}
		else
		{
			sqlCommand.CommandText = "SELECT PaySlip.payslip_no FROM PaySlip INNER JOIN PaySlip_Detail ON PaySlip.payslip_no = PaySlip_Detail.payslip_no WHERE '" + Strings.Format(datFrom, "MM/dd/yyyy") + "' <= to_date And '" + Strings.Format(datTo, "MM/dd/yyyy") + "' >= from_date AND employee_code = " + Conversions.ToString(dblEmployeeCode);
		}
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		int result = ((!sqlDataReader.Read()) ? 1 : 0);
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	private int CheckPayroll(double dblEmployeeCode, ref int intPayrollRefNo, DateTime datEntryDate, ref bool blnExistData)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		string left = strOUType;
		if (Operators.CompareString(left, "O", TextCompare: false) != 0)
		{
			if (Operators.CompareString(left, "U", TextCompare: false) == 0)
			{
				sqlCommand.CommandText = "SELECT ref_code FROM Off_Payroll WHERE period_year = " + Conversions.ToString(intGlobeTaxPeriodYear) + " AND period_month = " + Conversions.ToString(intGlobeTaxPeriodMonth) + " AND employee_code = " + Conversions.ToString(dblEmployeeCode);
			}
		}
		else
		{
			sqlCommand.CommandText = "SELECT ref_code FROM Payroll WHERE period_year = " + Conversions.ToString(intGlobeTaxPeriodYear) + " AND period_month = " + Conversions.ToString(intGlobeTaxPeriodMonth) + " AND employee_code = " + Conversions.ToString(dblEmployeeCode);
		}
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		int num;
		if (sqlDataReader.Read())
		{
			intPayrollRefNo = Conversions.ToInteger(sqlDataReader.GetValue(0));
			num = 1;
		}
		else
		{
			intPayrollRefNo = 0;
			num = 0;
		}
		sqlDataReader.Close();
		if (num == 1)
		{
			if (Conversions.ToBoolean(strOUType))
			{
				sqlCommand.CommandText = "SELECT ref_code FROM Payroll_Attendance WHERE ref_code = " + Conversions.ToString(intPayrollRefNo) + " AND date_day = '" + Strings.Format(datEntryDate, "MM/dd/yyyy") + "'";
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					blnExistData = true;
				}
				else
				{
					blnExistData = false;
				}
				sqlDataReader.Close();
				sqlCommand.CommandText = "SELECT ref_code FROM Payroll_Leave WHERE ref_code = " + Conversions.ToString(intPayrollRefNo) + " AND date_day = '" + Strings.Format(datEntryDate, "MM/dd/yyyy") + "'";
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					blnExistData = true;
				}
				sqlDataReader.Close();
			}
			else
			{
				sqlCommand.CommandText = "SELECT ref_code FROM Off_Payroll_Attendance WHERE ref_code = " + Conversions.ToString(intPayrollRefNo) + " AND date_day = '" + Strings.Format(datEntryDate, "MM/dd/yyyy") + "'";
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					blnExistData = true;
				}
				else
				{
					blnExistData = false;
				}
				sqlDataReader.Close();
				sqlCommand.CommandText = "SELECT ref_code FROM Off_Payroll_Leave WHERE ref_code = " + Conversions.ToString(intPayrollRefNo) + " AND date_day = '" + Strings.Format(datEntryDate, "MM/dd/yyyy") + "'";
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					blnExistData = true;
				}
				sqlDataReader.Close();
			}
		}
		else
		{
			blnExistData = false;
		}
		sqlConnection.Close();
		return num;
	}

	private int CheckPayrollTransaction(double dblEmployeeCode, ref int intPayrollRefNo, DateTime datEntryDate, ref bool blnExistData, ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		string cmdText = "";
		string left = strOUType;
		if (Operators.CompareString(left, "O", TextCompare: false) != 0)
		{
			if (Operators.CompareString(left, "U", TextCompare: false) == 0)
			{
				cmdText = "SELECT ref_code FROM Off_Payroll WHERE period_year = " + Conversions.ToString(intGlobeTaxPeriodYear) + " AND period_month = " + Conversions.ToString(intGlobeTaxPeriodMonth) + " AND employee_code = " + Conversions.ToString(dblEmployeeCode);
			}
		}
		else
		{
			cmdText = "SELECT ref_code FROM Payroll WHERE period_year = " + Conversions.ToString(intGlobeTaxPeriodYear) + " AND period_month = " + Conversions.ToString(intGlobeTaxPeriodMonth) + " AND employee_code = " + Conversions.ToString(dblEmployeeCode);
		}
		SqlCommand sqlCommand = new SqlCommand(cmdText, myConnection, mySQLTransaction);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		int num;
		if (sqlDataReader.Read())
		{
			intPayrollRefNo = Conversions.ToInteger(sqlDataReader.GetValue(0));
			num = 1;
		}
		else
		{
			intPayrollRefNo = 0;
			num = 0;
		}
		sqlDataReader.Close();
		if (num == 1)
		{
			if (Operators.CompareString(strOUType, "O", TextCompare: false) == 0)
			{
				sqlCommand.CommandText = "SELECT ref_code FROM Payroll_Attendance WHERE ref_code = " + Conversions.ToString(intPayrollRefNo) + " AND date_day = '" + Strings.Format(datEntryDate, "MM/dd/yyyy") + "'";
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					blnExistData = true;
				}
				else
				{
					blnExistData = false;
				}
				sqlDataReader.Close();
				sqlCommand.CommandText = "SELECT ref_code FROM Payroll_Leave WHERE ref_code = " + Conversions.ToString(intPayrollRefNo) + " AND date_day = '" + Strings.Format(datEntryDate, "MM/dd/yyyy") + "'";
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					blnExistData = true;
				}
				sqlDataReader.Close();
			}
			else
			{
				sqlCommand.CommandText = "SELECT ref_code FROM Off_Payroll_Attendance WHERE ref_code = " + Conversions.ToString(intPayrollRefNo) + " AND date_day = '" + Strings.Format(datEntryDate, "MM/dd/yyyy") + "'";
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					blnExistData = true;
				}
				else
				{
					blnExistData = false;
				}
				sqlDataReader.Close();
				sqlCommand.CommandText = "SELECT ref_code FROM Off_Payroll_Leave WHERE ref_code = " + Conversions.ToString(intPayrollRefNo) + " AND date_day = '" + Strings.Format(datEntryDate, "MM/dd/yyyy") + "'";
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					blnExistData = true;
				}
				sqlDataReader.Close();
			}
		}
		else
		{
			blnExistData = false;
		}
		return num;
	}

	private int CheckBatchAdjustmentOnProcess(int intGridEmployeeCode, DateTime datGridEntryDate, string strGridItemType, int intGridItemCode)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = "SELECT ref_code FROM Batch_Adjustment_Salary_Rate WHERE employee_code = " + Conversions.ToString(intGridEmployeeCode) + " AND [date] = '" + Strings.Format(datGridEntryDate, "MM/dd/yyyy") + "' AND item_type = '" + strGridItemType + "' AND item_code = " + Conversions.ToString(intGridItemCode) + " AND state = 'O'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		int result = (sqlDataReader.Read() ? 1 : 0);
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	private void GridDelete()
	{
		myDSGrid.Clear();
	}

	private void GridFill()
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[2];
		myDAGrid = new SqlDataAdapter("SELECT employee_code, '' AS employee_name, date, type, '' AS type_name, eemr, salary, cola, mwe, region, department_code, '' AS department_name, company_position, grouping_code, '' AS grouping_name, status, '' AS status_name, salary_source FROM Employee_Salary_Rate WHERE employee_code = 0 ", selectConnection);
		myDAGrid.Fill(myDSGrid, "Employee_Salary_Rate");
		array[0] = myDSGrid.Tables[0].Columns["employee_code"];
		array[1] = myDSGrid.Tables[0].Columns["date"];
		myDSGrid.Tables[0].PrimaryKey = array;
		grdEmployee.DataSource = myDSGrid;
		RefreshButton();
	}

	public void GridDeleteSalary()
	{
		mySalaryRateDSGrid.Clear();
	}

	public void GridFillSalary(decimal intCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[2];
		mySalaryRateDAGrid = new SqlDataAdapter("SELECT employee_code, date, type, CASE type WHEN 'M' THEN 'Monthly' WHEN 'D' THEN 'Daily' END AS type_name, eemr, salary, cola, mwe, RTRIM(region) AS region, department_code, RTRIM(Department.name) AS department_name, RTRIM(company_position) AS company_position, grouping_code, RTRIM(Grouping.name) AS grouping_name, status, CASE status WHEN 'R' THEN 'Regular' WHEN 'C' THEN 'Casual' WHEN 'S' THEN 'Seasonal' WHEN 'CP' THEN 'Contractual/Project-Based' WHEN 'P' THEN 'Probationary' WHEN 'AL' THEN 'Apprentices/Learners' END status_name, salary_source FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code INNER JOIN [Grouping] ON Employee_Salary_Rate.grouping_code = [Grouping].code WHERE employee_code = " + Conversions.ToString(intCodeNumber) + " ORDER BY date", selectConnection);
		mySalaryRateDAGrid.Fill(mySalaryRateDSGrid, "Employee_Salary_Rate");
		array[0] = mySalaryRateDSGrid.Tables[0].Columns["employee_code"];
		array[1] = mySalaryRateDSGrid.Tables[0].Columns["date"];
		mySalaryRateDSGrid.Tables[0].PrimaryKey = array;
		grdDetail.DataSource = mySalaryRateDSGrid;
	}

	public void GridDeleteEmployment()
	{
		myEmploymentDSGrid.Clear();
	}

	public void GridFillEmployment(decimal intCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[2];
		myEmploymentDAGrid = new SqlDataAdapter("SELECT employee_code, [start_date], end_date, status, CASE status WHEN 'O' THEN 'Official' WHEN 'U' THEN 'Unofficial' END AS status_name, type, CASE type WHEN 'N' THEN 'No Benefit' WHEN 'SC' THEN 'Separation Pay Closure' WHEN 'SR' THEN 'Separation Pay Redundancy' WHEN 'R' THEN 'Retirement' END AS type_name, amount, reason_separation, CASE reason_separation WHEN '' THEN 'Employed' WHEN 'T' THEN 'Terminated/Resigned' WHEN 'TR' THEN 'Transferred' WHEN 'R' THEN 'Retirement' WHEN 'D' THEN 'Death' END AS reason_name FROM Employee_Employment WHERE employee_code = " + Conversions.ToString(intCodeNumber) + " ORDER BY [start_date]", selectConnection);
		myEmploymentDAGrid.Fill(myEmploymentDSGrid, "Employee_Employment");
		array[0] = myEmploymentDSGrid.Tables[0].Columns["employee_code"];
		array[1] = myEmploymentDSGrid.Tables[0].Columns["start_date"];
		myEmploymentDSGrid.Tables[0].PrimaryKey = array;
		grdEmployment.DataSource = myEmploymentDSGrid;
	}

	private void GridDeleteDone()
	{
		myDoneDSGrid.Clear();
	}

	private void GridFillDone()
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[2];
		myDoneDAGrid = new SqlDataAdapter("SELECT ref_code, employee_code, RTRIM(last_name) + ', ' + RTRIM(first_name) + ' ' + RTRIM(middle_name) + ' ' + RTRIM(suffix) AS employee_name, date, type, CASE type WHEN 'M' THEN 'Monthly' WHEN 'D' THEN 'Daily' END AS type_name, eemr, salary, cola, mwe, RTRIM(region) AS region, department_code, RTRIM(Department.name) AS department_name, RTRIM(company_position) AS company_position, grouping_code, RTRIM(Grouping.name) AS grouping_name, status, CASE status WHEN 'R' THEN 'Regular' WHEN 'C' THEN 'Casual' WHEN 'S' THEN 'Seasonal' WHEN 'CP' THEN 'Contractual/Project-Based' WHEN 'P' THEN 'Probationary' WHEN 'AL' THEN 'Apprentices/Learners' END status_name, salary_source FROM Batch_Adjustment_Salary_Rate INNER JOIN Department ON Batch_Adjustment_Salary_Rate.department_code = Department.code INNER JOIN [Grouping] ON Batch_Adjustment_Salary_Rate.grouping_code = [Grouping].code INNER JOIN Employee ON Batch_Adjustment_Salary_Rate.employee_code = Employee.code WHERE [date] BETWEEN '" + Strings.Format(datSetBegin, "MM/dd/yyyy") + "' AND '" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' AND state = 'D' ORDER BY date", selectConnection);
		myDoneDAGrid.Fill(myDoneDSGrid, "Batch_Adjustment_Salary_Rate");
		array[0] = myDoneDSGrid.Tables[0].Columns["ref_code"];
		array[1] = myDoneDSGrid.Tables[0].Columns["employee_code"];
		myDoneDSGrid.Tables[0].PrimaryKey = array;
		grdDone.DataSource = myDoneDSGrid;
		RefreshButton();
	}

	private void GridDeleteReject()
	{
		myRejectDSGrid.Clear();
	}

	private void GridFillReject()
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[2];
		myRejectDAGrid = new SqlDataAdapter("SELECT ref_code, employee_code,  RTRIM(last_name) + ', ' + RTRIM(first_name) + ' ' + RTRIM(middle_name) + ' ' + RTRIM(suffix) AS employee_name, date, type, CASE type WHEN 'M' THEN 'Monthly' WHEN 'D' THEN 'Daily' END AS type_name, eemr, salary, cola, mwe, RTRIM(region) AS region, department_code, RTRIM(Department.name) AS department_name, RTRIM(company_position) AS company_position, grouping_code, RTRIM(Grouping.name) AS grouping_name, status, CASE status WHEN 'R' THEN 'Regular' WHEN 'C' THEN 'Casual' WHEN 'S' THEN 'Seasonal' WHEN 'CP' THEN 'Contractual/Project-Based' WHEN 'P' THEN 'Probationary' WHEN 'AL' THEN 'Apprentices/Learners' END status_name, salary_source FROM Batch_Adjustment_Salary_Rate INNER JOIN Department ON Batch_Adjustment_Salary_Rate.department_code = Department.code INNER JOIN [Grouping] ON Batch_Adjustment_Salary_Rate.grouping_code = [Grouping].code INNER JOIN Employee ON Batch_Adjustment_Salary_Rate.employee_code = Employee.code WHERE [date] BETWEEN '" + Strings.Format(datSetBegin, "MM/dd/yyyy") + "' AND '" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' AND state = 'R' ORDER BY date", selectConnection);
		myRejectDAGrid.Fill(myRejectDSGrid, "Batch_Adjustment_Salary_Rate");
		array[0] = myRejectDSGrid.Tables[0].Columns["ref_code"];
		array[1] = myRejectDSGrid.Tables[0].Columns["employee_code"];
		myRejectDSGrid.Tables[0].PrimaryKey = array;
		grdReject.DataSource = myRejectDSGrid;
		RefreshButton();
	}

	public void LoadEmployee()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[1];
		bool flag = false;
		string text = "";
		blnPass = true;
		DataTable dataTable = myDSGrid.Tables["Employee"];
		Enabled = false;
		if (!blnPass)
		{
			return;
		}
		cmbEmployee.SelectedIndex = 0;
		DateTime value = dtpDate.Value;
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		checked
		{
			int num = cmbEmployee.Items.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				blnPass = true;
				if (CheckEmployed(value, Conversions.ToDouble(cmbEmployee.SelectedValue)) == 0)
				{
					if (Operators.CompareString(text, "", TextCompare: false) == 0)
					{
						text = cmbEmployee.Text.Trim() + " has not been employed on " + Strings.Format(value, "MM/dd/yyyy") + ".\n";
					}
					text = text + cmbEmployee.Text.Trim() + "\n";
					blnPass = false;
				}
				if (CheckFailPayslip(value, value, Conversions.ToDouble(cmbEmployee.SelectedValue)) == 0)
				{
					if (Operators.CompareString(text, "", TextCompare: false) == 0)
					{
						text = cmbEmployee.Text.Trim() + " has already have a payslip.\n";
					}
					text = text + cmbEmployee.Text.Trim() + "\n";
					blnPass = false;
				}
				sqlCommand.CommandText = "SELECT * FROM Payroll_Posting WHERE period_year = " + Conversions.ToString(intGlobeTaxPeriodYear) + " AND period_month = " + Conversions.ToString(intGlobeTaxPeriodMonth);
				SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					if (Operators.CompareString(text, "", TextCompare: false) == 0)
					{
						text = "Payroll already been posted.\n";
					}
					text += "Payroll already been posted\n";
					blnPass = false;
				}
				sqlDataReader.Close();
				sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject("SELECT * FROM Employee_Status WHERE employee_code = ", cmbEmployee.SelectedValue));
				SqlDataReader sqlDataReader2 = sqlCommand.ExecuteReader();
				if (sqlDataReader2.Read())
				{
					text = ((Operators.CompareString(text, "", TextCompare: false) != 0) ? (text + "Employee: " + cmbEmployee.Text.Trim() + " has been freezed.\n") : ("Employee: " + cmbEmployee.Text.Trim() + " has been freezed.\n"));
					blnPass = false;
				}
				sqlDataReader2.Close();
				if (blnPass)
				{
					array[0] = RuntimeHelpers.GetObjectValue(cmbEmployee.SelectedValue);
					DataRow dataRow = dataTable.Rows.Find(array);
					if (dataRow == null)
					{
						flag = true;
						dataRow = dataTable.NewRow();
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

	public override void ProcessAdd()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string text = "";
		int intPayrollRefNo = 0;
		string text2 = "";
		int num = 0;
		int num2 = 0;
		string text3 = "";
		string text4 = "";
		decimal num3 = 0m;
		decimal num4 = 0m;
		decimal num5 = 0m;
		string text5 = "";
		string text6 = "";
		int num6 = 0;
		int num7 = 0;
		string text7 = "";
		string text8 = "";
		string text9 = "";
		bool blnExistData = false;
		blnPass = true;
		if (!blnPass || modMessages.AddMessage() != 1)
		{
			return;
		}
		Enabled = false;
		myConnection.Open();
		sqlCommand.Connection = myConnection;
		SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
		num = 0;
		checked
		{
			int num8 = grdEmployee.RowCount - 1;
			for (int i = 0; i <= num8; i++)
			{
				blnPass = true;
				num2 = Conversions.ToInteger(grdEmployee[0, i].Value);
				text3 = Strings.Trim(Conversions.ToString(grdEmployee[1, i].Value));
				DateTime dateTime = Conversions.ToDate(grdEmployee[2, i].Value);
				text4 = Conversions.ToString(grdEmployee[3, i].Value);
				num3 = Conversions.ToDecimal(grdEmployee[5, i].Value);
				num4 = Conversions.ToDecimal(Strings.Trim(Conversions.ToString(grdEmployee[6, i].Value)));
				num5 = Conversions.ToDecimal(Strings.Trim(Conversions.ToString(grdEmployee[7, i].Value)));
				text5 = Strings.Trim(Conversions.ToString(grdEmployee[8, i].Value));
				text6 = Conversions.ToString(grdEmployee[9, i].Value);
				num6 = Conversions.ToInteger(grdEmployee[10, i].Value);
				text7 = Conversions.ToString(grdEmployee[12, i].Value);
				num7 = Conversions.ToInteger(grdEmployee[13, i].Value);
				text8 = Conversions.ToString(grdEmployee[15, i].Value);
				text9 = Conversions.ToString(grdEmployee[17, i].Value);
				if (CheckEmployed(dateTime, num2) == 0)
				{
					text2 = ((Operators.CompareString(text2, "", TextCompare: false) != 0) ? (text2 + text3 + " is not employed on " + Conversions.ToString(dateTime) + "\n") : (text3 + " is not employed on " + Conversions.ToString(dateTime) + "\n"));
					blnPass = false;
				}
				if (CheckFailPayslip(dateTime, dateTime, num2) == 0)
				{
					text2 = ((Operators.CompareString(text2, "", TextCompare: false) != 0) ? (text2 + text3 + " has a payslip [" + Conversions.ToString(dateTime) + "]\n") : (text3 + " has a payslip [" + Conversions.ToString(dateTime) + "]\n"));
					blnPass = false;
				}
				if (CheckEmployeeSalaryRate(dateTime, num2) == 1)
				{
					text2 = ((Operators.CompareString(text2, "", TextCompare: false) != 0) ? (text2 + text3 + " has a salary rate [" + Conversions.ToString(dateTime) + "]\n") : (text3 + " has a salary rate [" + Conversions.ToString(dateTime) + "]\n"));
					blnPass = false;
				}
				CheckPayrollTransaction(num2, ref intPayrollRefNo, dateTime, ref blnExistData, ref myConnection, ref mySQLTransaction);
				if (blnPass)
				{
					sqlCommand.Parameters.Clear();
					if (blnExistData)
					{
						sqlCommand.CommandText = "INSERT INTO Batch_Adjustment_Salary_Rate (employee_code date, type, eemr, salary, cola, mwe, region, department_code, company_position, grouping_code, status, salary_source, state, encoded_by) VALUES (@employee_code, @date, @type, @eemr, @salary, @cola, @mwe, @region, @department_code, @company_position, @grouping_code, @status, @salary_source, @state, @encoded_by); SELECT SCOPE_IDENTITY()";
						sqlCommand.Parameters.AddWithValue("@employee_code", num2);
						sqlCommand.Parameters.AddWithValue("@date", Strings.Format(dateTime, "MM/dd/yyyy"));
						sqlCommand.Parameters.AddWithValue("@type", text4);
						sqlCommand.Parameters.AddWithValue("@eemr", num3);
						sqlCommand.Parameters.AddWithValue("@salary", num4);
						sqlCommand.Parameters.AddWithValue("@cola", num5);
						sqlCommand.Parameters.AddWithValue("@mwe", text5);
						sqlCommand.Parameters.AddWithValue("@region", text6);
						sqlCommand.Parameters.AddWithValue("@department_code", num6);
						sqlCommand.Parameters.AddWithValue("@company_position", text7);
						sqlCommand.Parameters.AddWithValue("@grouping_code", num7);
						sqlCommand.Parameters.AddWithValue("@status", text8);
						sqlCommand.Parameters.AddWithValue("@salary_source", text9);
						sqlCommand.Parameters.AddWithValue("@state", "R");
						sqlCommand.Parameters.AddWithValue("@encoded_by", modVariable.strShareCurrentEmployee);
						text = Conversions.ToString(sqlCommand.ExecuteScalar());
						modFunctions.AddProcess(strAccessForm, 1, Conversions.ToDecimal(text), ref myConnection, ref mySQLTransaction);
					}
					else
					{
						sqlCommand.CommandText = "INSERT INTO Batch_Adjustment_Salary_Rate (employee_code, date, type, eemr, salary, cola, mwe, region, department_code, company_position, grouping_code, status, salary_source, state, encoded_by) VALUES (@employee_code, @date, @type, @eemr, @salary, @cola, @mwe, @region, @department_code, @company_position, @grouping_code, @status, @salary_source, @state, @encoded_by); SELECT SCOPE_IDENTITY()";
						sqlCommand.Parameters.AddWithValue("@employee_code", num2);
						sqlCommand.Parameters.AddWithValue("@date", Strings.Format(dateTime, "MM/dd/yyyy"));
						sqlCommand.Parameters.AddWithValue("@type", text4);
						sqlCommand.Parameters.AddWithValue("@eemr", num3);
						sqlCommand.Parameters.AddWithValue("@salary", num4);
						sqlCommand.Parameters.AddWithValue("@cola", num5);
						sqlCommand.Parameters.AddWithValue("@mwe", text5);
						sqlCommand.Parameters.AddWithValue("@region", text6);
						sqlCommand.Parameters.AddWithValue("@department_code", num6);
						sqlCommand.Parameters.AddWithValue("@company_position", text7);
						sqlCommand.Parameters.AddWithValue("@grouping_code", num7);
						sqlCommand.Parameters.AddWithValue("@status", text8);
						sqlCommand.Parameters.AddWithValue("@salary_source", text9);
						sqlCommand.Parameters.AddWithValue("@state", "D");
						sqlCommand.Parameters.AddWithValue("@encoded_by", modVariable.strShareCurrentEmployee);
						text = Conversions.ToString(sqlCommand.ExecuteScalar());
						num++;
						modFunctions.AddProcess(strAccessForm, 1, Conversions.ToDecimal(text), ref myConnection, ref mySQLTransaction);
						sqlCommand.CommandText = "INSERT INTO Employee_Salary_Rate (employee_code, date, type, eemr, salary, cola, mwe, region, department_code, company_position, grouping_code, status, salary_source) VALUES (@employee_code, @date, @type, @eemr, @salary, @cola, @mwe, @region, @department_code, @company_position, @grouping_code, @status, @salary_source)";
						sqlCommand.ExecuteNonQuery();
					}
				}
			}
			mySQLTransaction.Commit();
			myDSGrid.AcceptChanges();
			myConnection.Close();
			GridDelete();
			GridFill();
			GridDeleteDone();
			GridFillDone();
			GridDeleteReject();
			GridFillReject();
			Enabled = true;
			if (Operators.CompareString(text2, "", TextCompare: false) != 0)
			{
				modMessagesReturn.CallMessageLongOK(text2);
			}
			if (num > 0)
			{
				modMessages.DoneAddInfo();
			}
			dtpDate.Focus();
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
		int num = 0;
		string value = "";
		string value2 = "";
		int num2 = 0;
		string value3 = "";
		int num3 = 0;
		string value4 = "";
		string value5 = "";
		string value6 = "";
		string value7 = "";
		bool flag3 = true;
		DataTable dataTable = myDSGrid.Tables["Employee_Salary_Rate"];
		txtSalary.Text = Strings.Replace(txtSalary.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		string strFieldName = lblSalary.Text;
		TextBox o = txtSalary;
		modValidation.NotNumber(strFieldName, ref flag3, ref o, blnRequired: true);
		txtSalary = (ccTextBox)o;
		string strFieldName2 = lblCOLA.Text;
		o = txtCOLA;
		modValidation.NotNumberZeroOK(strFieldName2, ref flag3, ref o, blnRequired: true, blnFraction: true);
		txtCOLA = (ccTextBox)o;
		num = Conversions.ToInteger(cmbEmployee.SelectedValue);
		if (!flag3)
		{
			return;
		}
		array2[0] = num;
		array2[1] = Strings.Format(dtpDate.Value, "MM/dd/yyyy");
		DataRow dataRow = dataTable.Rows.Find(array2);
		if (dataRow != null)
		{
			modMessages.ItemInError();
			dtpDate.Focus();
			return;
		}
		GridDeleteEmployment();
		GridFillEmployment(new decimal(num));
		GridDeleteSalary();
		GridFillSalary(new decimal(num));
		flag2 = false;
		grdDetail.Sort(grdDetail.Columns["colDate"], ListSortDirection.Ascending);
		checked
		{
			int num4 = grdDetail.RowCount - 1;
			DateTime dateTime = default;
			for (int i = 0; i <= num4; i++)
			{
				if (Operators.ConditionalCompareObjectGreater(grdDetail[1, i].Value, dtpDate.Value, TextCompare: false))
				{
					dateTime = Conversions.ToDate(grdDetail[1, i].Value);
					flag2 = true;
					value = Conversions.ToString(grdDetail[8, i].Value);
					num2 = Conversions.ToInteger(grdDetail[9, i].Value);
					value3 = Conversions.ToString(grdDetail[10, i].Value);
					value2 = Conversions.ToString(grdDetail[11, i].Value);
					num3 = Conversions.ToInteger(grdDetail[12, i].Value);
					value4 = Conversions.ToString(grdDetail[13, i].Value);
					value5 = Conversions.ToString(grdDetail[14, i].Value);
					value6 = Conversions.ToString(grdDetail[15, i].Value);
					value7 = Conversions.ToString(grdDetail[16, i].Value);
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(grdDetail[1, i].Value, dtpDate.Value, TextCompare: false))
				{
					flag3 = false;
					modMessages.SalaryRateExistError();
					dtpDate.Focus();
					return;
				}
				if (i == grdDetail.RowCount - 1)
				{
					value = Conversions.ToString(grdDetail[8, i].Value);
					num2 = Conversions.ToInteger(grdDetail[9, i].Value);
					value3 = Conversions.ToString(grdDetail[10, i].Value);
					value2 = Conversions.ToString(grdDetail[11, i].Value);
					num3 = Conversions.ToInteger(grdDetail[12, i].Value);
					value4 = Conversions.ToString(grdDetail[13, i].Value);
					value5 = Conversions.ToString(grdDetail[14, i].Value);
					value6 = Conversions.ToString(grdDetail[15, i].Value);
					value7 = Conversions.ToString(grdDetail[16, i].Value);
				}
			}
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			int num5 = 0;
			SqlDataReader sqlDataReader;
			do
			{
				if (flag2)
				{
					sqlCommand.CommandText = "SELECT * FROM " + array[num5] + " INNER JOIN Payroll ON " + array[num5] + ".ref_code = Payroll.ref_code WHERE employee_code = " + Conversions.ToString(num) + " AND date_day BETWEEN '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' AND '" + Conversions.ToString(dateTime.AddDays(-1.0)) + "'";
				}
				else
				{
					sqlCommand.CommandText = "SELECT * FROM " + array[num5] + " INNER JOIN Payroll ON " + array[num5] + ".ref_code = Payroll.ref_code WHERE employee_code = " + Conversions.ToString(num) + " AND '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' <= date_day";
				}
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					modMessages.RateUsedError("Salary Rate");
					return;
				}
				sqlDataReader.Close();
				num5++;
			}
			while (num5 <= 1);
			int num6 = 2;
			do
			{
				if (flag2)
				{
					sqlCommand.CommandText = "SELECT * FROM " + array[num6] + " INNER JOIN Off_Payroll ON " + array[num6] + ".ref_code = Off_Payroll.ref_code WHERE employee_code = " + Conversions.ToString(num) + " AND date_day BETWEEN '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' AND '" + Conversions.ToString(dateTime.AddDays(-1.0)) + "'";
				}
				else
				{
					sqlCommand.CommandText = "SELECT * FROM " + array[num6] + " INNER JOIN Off_Payroll ON " + array[num6] + ".ref_code = Off_Payroll.ref_code WHERE employee_code = " + Conversions.ToString(num) + " AND '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' <= date_day";
				}
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					modMessages.RateUsedError("Salary Rate");
					return;
				}
				sqlDataReader.Close();
				num6++;
			}
			while (num6 <= 3);
			if (flag2)
			{
				sqlCommand.CommandText = "SELECT * FROM PaySlip INNER JOIN PaySlip_Detail ON PaySlip.payslip_no = PaySlip_Detail.payslip_no WHERE employee_code = " + Conversions.ToString(num) + " AND to_date BETWEEN '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' AND '" + Conversions.ToString(dateTime.AddDays(-1.0)) + "'";
			}
			else
			{
				sqlCommand.CommandText = "SELECT * FROM PaySlip INNER JOIN PaySlip_Detail ON PaySlip.payslip_no = PaySlip_Detail.payslip_no WHERE employee_code = " + Conversions.ToString(num) + " AND '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' <= to_date";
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
				sqlCommand.CommandText = "SELECT * FROM Off_PaySlip INNER JOIN Off_PaySlip_Detail ON Off_PaySlip.payslip_no = Off_PaySlip_Detail.payslip_no WHERE employee_code = " + Conversions.ToString(num) + " AND to_date BETWEEN '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' AND '" + Conversions.ToString(dateTime.AddDays(-1.0)) + "'";
			}
			else
			{
				sqlCommand.CommandText = "SELECT * FROM Off_PaySlip INNER JOIN Off_PaySlip_Detail ON Off_PaySlip.payslip_no = Off_PaySlip_Detail.payslip_no WHERE employee_code = " + Conversions.ToString(num) + " AND '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' <= to_date";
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
					int num7 = grdEmployment.Rows.Count - 1;
					for (int k = 0; k <= num7; k++)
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
			dataRow["employee_code"] = num;
			dataRow["employee_name"] = cmbEmployee.Text.Trim();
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
			dataRow["region"] = value;
			dataRow["department_code"] = num2;
			dataRow["department_name"] = value3;
			dataRow["company_position"] = value2;
			dataRow["grouping_code"] = num3;
			dataRow["grouping_name"] = value4;
			dataRow["status"] = value5;
			dataRow["status_name"] = value6;
			dataRow["salary_source"] = value7;
			dataTable.Rows.Add(dataRow);
			RefreshButton();
			dtpDate.Value = datSetBegin;
			cmbEEMR.SelectedIndex = 0;
			txtSalary.Clear();
			txtCOLA.Clear();
			optNo.Checked = true;
			dtpDate.Focus();
		}
	}

	public override void RecordOut()
	{
		object[] array = new object[2];
		DataTable dataTable = myDSGrid.Tables["Employee_Salary_Rate"];
		array[0] = RuntimeHelpers.GetObjectValue(grdEmployee[0, grdEmployee.CurrentCell.RowIndex].Value);
		array[1] = RuntimeHelpers.GetObjectValue(grdEmployee[2, grdEmployee.CurrentCell.RowIndex].Value);
		cmbEmployee.SelectedValue = RuntimeHelpers.GetObjectValue(grdEmployee[0, grdEmployee.CurrentCell.RowIndex].Value);
		dtpDate.Value = Conversions.ToDate(grdEmployee[2, grdEmployee.CurrentCell.RowIndex].Value);
		dataTable.Rows.Find(array)?.Delete();
		RefreshButton();
		cmbEmployee.Focus();
	}

	private void RefreshButton()
	{
		if (grdEmployee.RowCount > 0)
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

	private void ValidateData()
	{
		if (modFunctions.DeterminePost(dtpDate.Value))
		{
			modMessages.PostError(dtpDate.Value);
			blnPass = false;
		}
	}

	private void btnDone_Click(object sender, EventArgs e)
	{
		ClearPanelOther();
		btnDone.BackColor = Color.FromArgb(109, 118, 136);
		btnDone.ForeColor = Color.White;
		grdDone.Visible = true;
		grdReject.Visible = false;
	}

	private void btnReject_Click(object sender, EventArgs e)
	{
		ClearPanelOther();
		btnReject.BackColor = Color.FromArgb(109, 118, 136);
		btnReject.ForeColor = Color.White;
		grdDone.Visible = false;
		grdReject.Visible = true;
	}

	private void cmbEmployee_SelectedIndexChanged(object sender, EventArgs e)
	{
		lblCodeData.Text = Conversions.ToString(cmbEmployee.SelectedValue);
	}

	private void cmbDepartment_SelectedValueChanged(object sender, EventArgs e)
	{
		ComboBox o = cmbEmployee;
		modFunctions.FillEmployedDepartmentGroupingCombo("Employee", ref o, datSetBegin, datSetEnd, Conversions.ToInteger(cmbDepartment.SelectedValue), Conversions.ToInteger(cmbGrouping.SelectedValue), strSalaryType, strOUType);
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
		modFunctions.FillEmployedDepartmentGroupingCombo("Employee", ref o, datSetBegin, datSetEnd, Conversions.ToInteger(cmbDepartment.SelectedValue), Conversions.ToInteger(cmbGrouping.SelectedValue), strSalaryType, strOUType);
		cmbEmployee = o;
		if (cmbEmployee.Items.Count == 0)
		{
			lblCodeData.Text = "";
		}
		RefreshButton();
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
		else if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmTSBatchAdjustment_Load(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string left = "";
		ToolTip toolTip = new ToolTip();
		lblDateSet.Text = Strings.Format(datSetBegin, "MMMM dd, yyyy") + " - " + Strings.Format(datSetEnd, "MMMM dd, yyyy");
		toolTip.AutoPopDelay = 5000;
		toolTip.InitialDelay = 1000;
		toolTip.ReshowDelay = 500;
		toolTip.ShowAlways = true;
		toolTip.SetToolTip(btnArrowDownDouble, "Load All Employee within the Department and Grouping (Alt+F)");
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
		o = cmbEmployee;
		modFunctions.FillEmployedDepartmentGroupingCombo("Employee", ref o, datSetBegin, datSetEnd, Conversions.ToInteger(cmbDepartment.SelectedValue), Conversions.ToInteger(cmbGrouping.SelectedValue), strSalaryType, strOUType);
		cmbEmployee = o;
		dtpDate.MinDate = datSetBegin;
		dtpDate.MaxDate = datSetEnd;
		cmbEEMR.lblAssign = lblEEMR;
		cmbType.SelectedIndex = 0;
		cmbEEMR.SelectedIndex = 0;
		GridDelete();
		GridFill();
		GridDeleteDone();
		GridFillDone();
		GridDeleteReject();
		GridFillReject();
		dtpDate.Value = datSetBegin;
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
}
