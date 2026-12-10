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
public class frmTSBatchAdjustment : frmAUV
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
	[AccessedThroughProperty("grdEmployee")]
	private DataGridView _grdEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpDate")]
	private DateTimePicker _dtpDate;

	[CompilerGenerated]
	[AccessedThroughProperty("txtAmount")]
	private ccTextBox _txtAmount;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAmount")]
	private Label _lblAmount;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbDeMinimisBenefit")]
	private ComboBox _cmbDeMinimisBenefit;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDeMinimisBenefit")]
	private Label _lblDeMinimisBenefit;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbOtherForm")]
	private ComboBox _cmbOtherForm;

	[CompilerGenerated]
	[AccessedThroughProperty("lblOtherForm")]
	private Label _lblOtherForm;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbAdjustment")]
	private ComboBox _cmbAdjustment;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAdjustment")]
	private Label _lblAdjustment;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbOtherBenefit")]
	private ComboBox _cmbOtherBenefit;

	[CompilerGenerated]
	[AccessedThroughProperty("lblOtherBenefit")]
	private Label _lblOtherBenefit;

	[CompilerGenerated]
	[AccessedThroughProperty("lblRemark")]
	private Label _lblRemark;

	[CompilerGenerated]
	[AccessedThroughProperty("txtRemark")]
	private ccTextBox _txtRemark;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDateSet")]
	private Label _lblDateSet;

	[CompilerGenerated]
	[AccessedThroughProperty("lblType")]
	private Label _lblType;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbType")]
	private ComboBox _cmbType;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDate")]
	private Label _lblDate;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlType")]
	private Panel _pnlType;

	[CompilerGenerated]
	[AccessedThroughProperty("grdDone")]
	private DataGridView _grdDone;

	[CompilerGenerated]
	[AccessedThroughProperty("btnDone")]
	private Button _btnDone;

	[CompilerGenerated]
	[AccessedThroughProperty("btnOnProcess")]
	private Button _btnOnProcess;

	[CompilerGenerated]
	[AccessedThroughProperty("grdProcess")]
	private DataGridView _grdProcess;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbHiddenBenefit")]
	private ComboBox _cmbHiddenBenefit;

	[CompilerGenerated]
	[AccessedThroughProperty("lblHiddenBenefit")]
	private Label _lblHiddenBenefit;

	[CompilerGenerated]
	[AccessedThroughProperty("btnReject")]
	private Button _btnReject;

	[CompilerGenerated]
	[AccessedThroughProperty("grdReject")]
	private DataGridView _grdReject;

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
	[AccessedThroughProperty("lblIncluded")]
	private Label _lblIncluded;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbIncluded")]
	private ComboBox _cmbIncluded;

	[CompilerGenerated]
	[AccessedThroughProperty("colBenefitCode")]
	private DataGridViewTextBoxColumn _colBenefitCode;

	[CompilerGenerated]
	[AccessedThroughProperty("colEmployee")]
	private DataGridViewTextBoxColumn _colEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("colEDate")]
	private DataGridViewTextBoxColumn _colEDate;

	[CompilerGenerated]
	[AccessedThroughProperty("colEType")]
	private DataGridViewTextBoxColumn _colEType;

	[CompilerGenerated]
	[AccessedThroughProperty("colEItemTypeName")]
	private DataGridViewTextBoxColumn _colEItemTypeName;

	[CompilerGenerated]
	[AccessedThroughProperty("colEItemCode")]
	private DataGridViewTextBoxColumn _colEItemCode;

	[CompilerGenerated]
	[AccessedThroughProperty("colEItemName")]
	private DataGridViewTextBoxColumn _colEItemName;

	[CompilerGenerated]
	[AccessedThroughProperty("colIncluded")]
	private DataGridViewTextBoxColumn _colIncluded;

	[CompilerGenerated]
	[AccessedThroughProperty("colERemark")]
	private DataGridViewTextBoxColumn _colERemark;

	[CompilerGenerated]
	[AccessedThroughProperty("colEAmount")]
	private DataGridViewTextBoxColumn _colEAmount;

	[CompilerGenerated]
	[AccessedThroughProperty("colTransactionNo")]
	private DataGridViewTextBoxColumn _colTransactionNo;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn1")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn1;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn2")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn2;

	[CompilerGenerated]
	[AccessedThroughProperty("colDate")]
	private DataGridViewTextBoxColumn _colDate;

	[CompilerGenerated]
	[AccessedThroughProperty("colType")]
	private DataGridViewTextBoxColumn _colType;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn14")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn14;

	[CompilerGenerated]
	[AccessedThroughProperty("colItemCode")]
	private DataGridViewTextBoxColumn _colItemCode;

	[CompilerGenerated]
	[AccessedThroughProperty("colDescription")]
	private DataGridViewTextBoxColumn _colDescription;

	[CompilerGenerated]
	[AccessedThroughProperty("colProcessIncluded")]
	private DataGridViewTextBoxColumn _colProcessIncluded;

	[CompilerGenerated]
	[AccessedThroughProperty("colRemark")]
	private DataGridViewTextBoxColumn _colRemark;

	[CompilerGenerated]
	[AccessedThroughProperty("colAmount")]
	private DataGridViewTextBoxColumn _colAmount;

	[CompilerGenerated]
	[AccessedThroughProperty("colState")]
	private DataGridViewTextBoxColumn _colState;

	[CompilerGenerated]
	[AccessedThroughProperty("colEncodedBy")]
	private DataGridViewTextBoxColumn _colEncodedBy;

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
	[AccessedThroughProperty("colItemTypeName")]
	private DataGridViewTextBoxColumn _colItemTypeName;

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
	[AccessedThroughProperty("colRejectedIncluded")]
	private DataGridViewTextBoxColumn _colRejectedIncluded;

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

	private SqlDataAdapter myOnProcessDAGrid;

	private DataSet myOnProcessDSGrid;

	private SqlDataAdapter myDoneDAGrid;

	private DataSet myDoneDSGrid;

	private SqlDataAdapter myRejectDAGrid;

	private DataSet myRejectDSGrid;

	private SqlDataAdapter myLoanDAGrid;

	private DataSet myLoanDSGrid;

	private bool blnPass;

	private string strAdvanceContribution;

	private string strAdvanceType;

	private int intAdvanceFirstDay;

	private int intAdvanceDayWeek;

	private decimal decAdvanceAmount;

	private string strIncludeMonthly;

	private string strIncludeDaily;

	private string[] strAdvancesRemark;

	private string[] strAdvancesBase;

	private decimal[] decAdvancesAmount;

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

	internal virtual ccTextBox txtAmount
	{
		[CompilerGenerated]
		get
		{
			return _txtAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtAmount = value;
		}
	}

	internal virtual Label lblAmount
	{
		[CompilerGenerated]
		get
		{
			return _lblAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAmount = value;
		}
	}

	internal virtual ComboBox cmbDeMinimisBenefit
	{
		[CompilerGenerated]
		get
		{
			return _cmbDeMinimisBenefit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbDeMinimisBenefit = value;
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

	internal virtual ComboBox cmbOtherForm
	{
		[CompilerGenerated]
		get
		{
			return _cmbOtherForm;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbOtherForm = value;
		}
	}

	internal virtual Label lblOtherForm
	{
		[CompilerGenerated]
		get
		{
			return _lblOtherForm;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblOtherForm = value;
		}
	}

	internal virtual ComboBox cmbAdjustment
	{
		[CompilerGenerated]
		get
		{
			return _cmbAdjustment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbAdjustment = value;
		}
	}

	internal virtual Label lblAdjustment
	{
		[CompilerGenerated]
		get
		{
			return _lblAdjustment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAdjustment = value;
		}
	}

	internal virtual ComboBox cmbOtherBenefit
	{
		[CompilerGenerated]
		get
		{
			return _cmbOtherBenefit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbOtherBenefit = value;
		}
	}

	internal virtual Label lblOtherBenefit
	{
		[CompilerGenerated]
		get
		{
			return _lblOtherBenefit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblOtherBenefit = value;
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
			EventHandler value2 = cmbType_SelectedIndexChanged;
			ComboBox comboBox = _cmbType;
			if (comboBox != null)
			{
				comboBox.SelectedIndexChanged -= value2;
			}
			_cmbType = value;
			comboBox = _cmbType;
			if (comboBox != null)
			{
				comboBox.SelectedIndexChanged += value2;
			}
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

	internal virtual Button btnOnProcess
	{
		[CompilerGenerated]
		get
		{
			return _btnOnProcess;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnOnProcess_Click;
			Button button = _btnOnProcess;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnOnProcess = value;
			button = _btnOnProcess;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	protected virtual DataGridView grdProcess
	{
		[CompilerGenerated]
		get
		{
			return _grdProcess;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grdProcess = value;
		}
	}

	internal virtual ComboBox cmbHiddenBenefit
	{
		[CompilerGenerated]
		get
		{
			return _cmbHiddenBenefit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbHiddenBenefit = value;
		}
	}

	internal virtual Label lblHiddenBenefit
	{
		[CompilerGenerated]
		get
		{
			return _lblHiddenBenefit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblHiddenBenefit = value;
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

	internal virtual Label lblIncluded
	{
		[CompilerGenerated]
		get
		{
			return _lblIncluded;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblIncluded = value;
		}
	}

	internal virtual ComboBox cmbIncluded
	{
		[CompilerGenerated]
		get
		{
			return _cmbIncluded;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbIncluded = value;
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

	internal virtual DataGridViewTextBoxColumn colEDate
	{
		[CompilerGenerated]
		get
		{
			return _colEDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colEDate = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colEType
	{
		[CompilerGenerated]
		get
		{
			return _colEType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colEType = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colEItemTypeName
	{
		[CompilerGenerated]
		get
		{
			return _colEItemTypeName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colEItemTypeName = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colEItemCode
	{
		[CompilerGenerated]
		get
		{
			return _colEItemCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colEItemCode = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colEItemName
	{
		[CompilerGenerated]
		get
		{
			return _colEItemName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colEItemName = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colIncluded
	{
		[CompilerGenerated]
		get
		{
			return _colIncluded;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colIncluded = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colERemark
	{
		[CompilerGenerated]
		get
		{
			return _colERemark;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colERemark = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colEAmount
	{
		[CompilerGenerated]
		get
		{
			return _colEAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colEAmount = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colTransactionNo
	{
		[CompilerGenerated]
		get
		{
			return _colTransactionNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colTransactionNo = value;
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

	internal virtual DataGridViewTextBoxColumn colItemCode
	{
		[CompilerGenerated]
		get
		{
			return _colItemCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colItemCode = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colDescription
	{
		[CompilerGenerated]
		get
		{
			return _colDescription;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colDescription = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colProcessIncluded
	{
		[CompilerGenerated]
		get
		{
			return _colProcessIncluded;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colProcessIncluded = value;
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

	internal virtual DataGridViewTextBoxColumn colState
	{
		[CompilerGenerated]
		get
		{
			return _colState;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colState = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colEncodedBy
	{
		[CompilerGenerated]
		get
		{
			return _colEncodedBy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colEncodedBy = value;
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

	internal virtual DataGridViewTextBoxColumn colItemTypeName
	{
		[CompilerGenerated]
		get
		{
			return _colItemTypeName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colItemTypeName = value;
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

	internal virtual DataGridViewTextBoxColumn colRejectedIncluded
	{
		[CompilerGenerated]
		get
		{
			return _colRejectedIncluded;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colRejectedIncluded = value;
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

	public frmTSBatchAdjustment()
	{
		Load += frmTSBatchAdjustment_Load;
		myDAGrid = new SqlDataAdapter();
		myDSGrid = new DataSet();
		myOnProcessDAGrid = new SqlDataAdapter();
		myOnProcessDSGrid = new DataSet();
		myDoneDAGrid = new SqlDataAdapter();
		myDoneDSGrid = new DataSet();
		myRejectDAGrid = new SqlDataAdapter();
		myRejectDSGrid = new DataSet();
		myLoanDAGrid = new SqlDataAdapter();
		myLoanDSGrid = new DataSet();
		strAdvanceContribution = "";
		strAdvanceType = "";
		intAdvanceFirstDay = 0;
		intAdvanceDayWeek = 0;
		decAdvanceAmount = 0m;
		strIncludeMonthly = "";
		strIncludeDaily = "";
		strAdvancesRemark = new string[4] { "", "", "", "" };
		strAdvancesBase = new string[4] { "", "", "", "" };
		decAdvancesAmount = new decimal[4];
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
		this._grdEmployee = new System.Windows.Forms.DataGridView();
		this._colBenefitCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEmployee = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEType = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEItemTypeName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEItemCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colIncluded = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colERemark = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._dtpDate = new System.Windows.Forms.DateTimePicker();
		this._txtAmount = new Payroll_App.ccTextBox();
		this._lblAmount = new System.Windows.Forms.Label();
		this._cmbDeMinimisBenefit = new System.Windows.Forms.ComboBox();
		this._lblDeMinimisBenefit = new System.Windows.Forms.Label();
		this._cmbOtherForm = new System.Windows.Forms.ComboBox();
		this._lblOtherForm = new System.Windows.Forms.Label();
		this._cmbAdjustment = new System.Windows.Forms.ComboBox();
		this._lblAdjustment = new System.Windows.Forms.Label();
		this._cmbOtherBenefit = new System.Windows.Forms.ComboBox();
		this._lblOtherBenefit = new System.Windows.Forms.Label();
		this._lblRemark = new System.Windows.Forms.Label();
		this._txtRemark = new Payroll_App.ccTextBox();
		this._lblDateSet = new System.Windows.Forms.Label();
		this._lblType = new System.Windows.Forms.Label();
		this._cmbType = new System.Windows.Forms.ComboBox();
		this._lblDate = new System.Windows.Forms.Label();
		this._pnlType = new System.Windows.Forms.Panel();
		this._cmbHiddenBenefit = new System.Windows.Forms.ComboBox();
		this._lblHiddenBenefit = new System.Windows.Forms.Label();
		this._grdDone = new System.Windows.Forms.DataGridView();
		this._colTransactionNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn14 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colItemCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colProcessIncluded = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colRemark = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colState = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEncodedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._btnDone = new System.Windows.Forms.Button();
		this._btnOnProcess = new System.Windows.Forms.Button();
		this._grdProcess = new System.Windows.Forms.DataGridView();
		this._DataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colItemTypeName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn13 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn27 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._btnReject = new System.Windows.Forms.Button();
		this._grdReject = new System.Windows.Forms.DataGridView();
		this._DataGridViewTextBoxColumn15 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn16 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn17 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn18 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn19 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn20 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn21 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn22 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colRejectedIncluded = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn23 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn24 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn25 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn26 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._pnlWarning = new System.Windows.Forms.Panel();
		this._lblWarning = new System.Windows.Forms.Label();
		this._lblWarningDetail = new System.Windows.Forms.Label();
		this._lblIncluded = new System.Windows.Forms.Label();
		this._cmbIncluded = new System.Windows.Forms.ComboBox();
		this._pnlGroup.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._grdEmployee).BeginInit();
		this._pnlType.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._grdDone).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._grdProcess).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._grdReject).BeginInit();
		this._pnlWarning.SuspendLayout();
		base.SuspendLayout();
		this.btnAdd.FlatAppearance.BorderSize = 0;
		this.btnAdd.Location = new System.Drawing.Point(1161, 667);
		this.btnAdd.TabIndex = 11;
		this.btnUpdate.FlatAppearance.BorderSize = 0;
		this.btnUpdate.Location = new System.Drawing.Point(507, 667);
		this.btnUpdate.TabIndex = 12;
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(1247, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(1217, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(1199, 25);
		this.btnTitle.Text = " BATCH ADJUSTMENT";
		this.btnVoid.FlatAppearance.BorderSize = 0;
		this.btnVoid.Location = new System.Drawing.Point(13, 667);
		this.btnVoid.TabIndex = 13;
		this.btnArrowDown.FlatAppearance.BorderSize = 0;
		this.btnArrowDown.Location = new System.Drawing.Point(1247, 288);
		this.btnArrowDown.TabIndex = 10;
		this.btnArrowUp.BackgroundImage = Payroll_App.My.Resources.Resources.Arrow_Up_Disabled;
		this.btnArrowUp.FlatAppearance.BorderSize = 0;
		this.btnArrowUp.Location = new System.Drawing.Point(1247, 258);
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
		this._pnlGroup.Size = new System.Drawing.Size(633, 50);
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
		this._lblCodeData.BackColor = System.Drawing.Color.White;
		this._lblCodeData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblCodeData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCodeData.Location = new System.Drawing.Point(12, 177);
		this._lblCodeData.Name = "lblCodeData";
		this._lblCodeData.Size = new System.Drawing.Size(59, 23);
		this._lblCodeData.TabIndex = 396;
		this._lblCodeData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._cmbEmployee.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbEmployee.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbEmployee.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbEmployee.DisplayMember = "name";
		this._cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbEmployee.ForeColor = System.Drawing.Color.Black;
		this._cmbEmployee.Location = new System.Drawing.Point(77, 177);
		this._cmbEmployee.Name = "cmbEmployee";
		this._cmbEmployee.Size = new System.Drawing.Size(337, 23);
		this._cmbEmployee.TabIndex = 1;
		this._cmbEmployee.ValueMember = "code";
		this._lblEmployee.BackColor = System.Drawing.Color.Transparent;
		this._lblEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEmployee.ForeColor = System.Drawing.Color.Black;
		this._lblEmployee.Location = new System.Drawing.Point(77, 158);
		this._lblEmployee.Name = "lblEmployee";
		this._lblEmployee.Size = new System.Drawing.Size(337, 16);
		this._lblEmployee.TabIndex = 394;
		this._lblEmployee.Text = "Employee";
		this._lblEmployee.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
		this._grdEmployee.Columns.AddRange(this._colBenefitCode, this._colEmployee, this._colEDate, this._colEType, this._colEItemTypeName, this._colEItemCode, this._colEItemName, this._colIncluded, this._colERemark, this._colEAmount);
		this._grdEmployee.DataMember = "Employee";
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
		this._grdEmployee.Location = new System.Drawing.Point(12, 206);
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
		this._grdEmployee.Size = new System.Drawing.Size(1229, 166);
		this._grdEmployee.TabIndex = 8;
		this._grdEmployee.TabStop = false;
		this._colBenefitCode.DataPropertyName = "employee_code";
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colBenefitCode.DefaultCellStyle = dataGridViewCellStyle6;
		this._colBenefitCode.HeaderText = "CODE";
		this._colBenefitCode.Name = "colBenefitCode";
		this._colBenefitCode.ReadOnly = true;
		this._colBenefitCode.Width = 50;
		this._colEmployee.DataPropertyName = "employee_name";
		this._colEmployee.HeaderText = "EMPLOYEE";
		this._colEmployee.Name = "colEmployee";
		this._colEmployee.ReadOnly = true;
		this._colEmployee.Width = 350;
		this._colEDate.DataPropertyName = "date";
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle7.Format = "d";
		this._colEDate.DefaultCellStyle = dataGridViewCellStyle7;
		this._colEDate.HeaderText = "DATE";
		this._colEDate.Name = "colEDate";
		this._colEDate.ReadOnly = true;
		this._colEDate.Width = 95;
		this._colEType.DataPropertyName = "item_type";
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colEType.DefaultCellStyle = dataGridViewCellStyle8;
		this._colEType.HeaderText = "TYPE";
		this._colEType.Name = "colEType";
		this._colEType.ReadOnly = true;
		this._colEType.Visible = false;
		this._colEType.Width = 175;
		this._colEItemTypeName.DataPropertyName = "item_type_name";
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colEItemTypeName.DefaultCellStyle = dataGridViewCellStyle9;
		this._colEItemTypeName.HeaderText = "TYPE";
		this._colEItemTypeName.Name = "colEItemTypeName";
		this._colEItemTypeName.ReadOnly = true;
		this._colEItemTypeName.Width = 175;
		this._colEItemCode.DataPropertyName = "item_code";
		this._colEItemCode.HeaderText = "ITEM CODE";
		this._colEItemCode.Name = "colEItemCode";
		this._colEItemCode.ReadOnly = true;
		this._colEItemCode.Visible = false;
		this._colEItemName.DataPropertyName = "item_name";
		this._colEItemName.HeaderText = "DESCRIPTION";
		this._colEItemName.Name = "colEItemName";
		this._colEItemName.ReadOnly = true;
		this._colEItemName.Width = 245;
		this._colIncluded.DataPropertyName = "included";
		dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colIncluded.DefaultCellStyle = dataGridViewCellStyle10;
		this._colIncluded.HeaderText = "INCLUDED";
		this._colIncluded.Name = "colIncluded";
		this._colIncluded.ReadOnly = true;
		this._colIncluded.Width = 50;
		this._colERemark.DataPropertyName = "remark";
		dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._colERemark.DefaultCellStyle = dataGridViewCellStyle11;
		this._colERemark.HeaderText = "REMARK";
		this._colERemark.Name = "colERemark";
		this._colERemark.ReadOnly = true;
		this._colERemark.Width = 125;
		this._colEAmount.DataPropertyName = "amount";
		dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle12.Format = "#,##0.00";
		this._colEAmount.DefaultCellStyle = dataGridViewCellStyle12;
		this._colEAmount.HeaderText = "AMOUNT";
		this._colEAmount.Name = "colEAmount";
		this._colEAmount.ReadOnly = true;
		this._colEAmount.Width = 90;
		this._dtpDate.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDate.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpDate.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpDate.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpDate.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpDate.CustomFormat = "MM/dd/yyyy";
		this._dtpDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpDate.Location = new System.Drawing.Point(420, 177);
		this._dtpDate.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
		this._dtpDate.Name = "dtpDate";
		this._dtpDate.Size = new System.Drawing.Size(90, 23);
		this._dtpDate.TabIndex = 2;
		this._dtpDate.Value = new System.DateTime(2017, 10, 19, 0, 0, 0, 0);
		this._txtAmount.BackColor = System.Drawing.Color.White;
		this._txtAmount.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtAmount.ForeColor = System.Drawing.Color.Black;
		this._txtAmount.Location = new System.Drawing.Point(1117, 177);
		this._txtAmount.MaxLength = 19;
		this._txtAmount.Name = "txtAmount";
		this._txtAmount.Size = new System.Drawing.Size(90, 23);
		this._txtAmount.TabIndex = 7;
		this._txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblAmount.BackColor = System.Drawing.Color.Transparent;
		this._lblAmount.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAmount.ForeColor = System.Drawing.Color.Black;
		this._lblAmount.Location = new System.Drawing.Point(1117, 158);
		this._lblAmount.Name = "lblAmount";
		this._lblAmount.Size = new System.Drawing.Size(90, 16);
		this._lblAmount.TabIndex = 401;
		this._lblAmount.Text = "Amount";
		this._lblAmount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._cmbDeMinimisBenefit.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbDeMinimisBenefit.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbDeMinimisBenefit.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbDeMinimisBenefit.DisplayMember = "name";
		this._cmbDeMinimisBenefit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbDeMinimisBenefit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbDeMinimisBenefit.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbDeMinimisBenefit.ForeColor = System.Drawing.Color.Black;
		this._cmbDeMinimisBenefit.Location = new System.Drawing.Point(0, 19);
		this._cmbDeMinimisBenefit.Name = "cmbDeMinimisBenefit";
		this._cmbDeMinimisBenefit.Size = new System.Drawing.Size(240, 23);
		this._cmbDeMinimisBenefit.TabIndex = 402;
		this._cmbDeMinimisBenefit.ValueMember = "code";
		this._cmbDeMinimisBenefit.Visible = false;
		this._lblDeMinimisBenefit.BackColor = System.Drawing.Color.Transparent;
		this._lblDeMinimisBenefit.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDeMinimisBenefit.ForeColor = System.Drawing.Color.Black;
		this._lblDeMinimisBenefit.Location = new System.Drawing.Point(0, 0);
		this._lblDeMinimisBenefit.Name = "lblDeMinimisBenefit";
		this._lblDeMinimisBenefit.Size = new System.Drawing.Size(240, 16);
		this._lblDeMinimisBenefit.TabIndex = 403;
		this._lblDeMinimisBenefit.Text = "DeMinimis Benefit";
		this._lblDeMinimisBenefit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblDeMinimisBenefit.Visible = false;
		this._cmbOtherForm.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbOtherForm.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbOtherForm.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbOtherForm.DisplayMember = "name";
		this._cmbOtherForm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbOtherForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbOtherForm.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbOtherForm.ForeColor = System.Drawing.Color.Black;
		this._cmbOtherForm.Location = new System.Drawing.Point(0, 19);
		this._cmbOtherForm.Name = "cmbOtherForm";
		this._cmbOtherForm.Size = new System.Drawing.Size(240, 23);
		this._cmbOtherForm.TabIndex = 404;
		this._cmbOtherForm.ValueMember = "code";
		this._cmbOtherForm.Visible = false;
		this._lblOtherForm.BackColor = System.Drawing.Color.Transparent;
		this._lblOtherForm.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblOtherForm.ForeColor = System.Drawing.Color.Black;
		this._lblOtherForm.Location = new System.Drawing.Point(0, 0);
		this._lblOtherForm.Name = "lblOtherForm";
		this._lblOtherForm.Size = new System.Drawing.Size(240, 16);
		this._lblOtherForm.TabIndex = 405;
		this._lblOtherForm.Text = "Other Form of Compensation";
		this._lblOtherForm.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblOtherForm.Visible = false;
		this._cmbAdjustment.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbAdjustment.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbAdjustment.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbAdjustment.DisplayMember = "name";
		this._cmbAdjustment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbAdjustment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbAdjustment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbAdjustment.ForeColor = System.Drawing.Color.Black;
		this._cmbAdjustment.Location = new System.Drawing.Point(0, 19);
		this._cmbAdjustment.Name = "cmbAdjustment";
		this._cmbAdjustment.Size = new System.Drawing.Size(240, 23);
		this._cmbAdjustment.TabIndex = 406;
		this._cmbAdjustment.ValueMember = "code";
		this._cmbAdjustment.Visible = false;
		this._lblAdjustment.BackColor = System.Drawing.Color.Transparent;
		this._lblAdjustment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAdjustment.ForeColor = System.Drawing.Color.Black;
		this._lblAdjustment.Location = new System.Drawing.Point(0, 0);
		this._lblAdjustment.Name = "lblAdjustment";
		this._lblAdjustment.Size = new System.Drawing.Size(240, 16);
		this._lblAdjustment.TabIndex = 407;
		this._lblAdjustment.Text = "Adjustment";
		this._lblAdjustment.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblAdjustment.Visible = false;
		this._cmbOtherBenefit.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbOtherBenefit.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbOtherBenefit.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbOtherBenefit.DisplayMember = "name";
		this._cmbOtherBenefit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbOtherBenefit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbOtherBenefit.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbOtherBenefit.ForeColor = System.Drawing.Color.Black;
		this._cmbOtherBenefit.Location = new System.Drawing.Point(0, 19);
		this._cmbOtherBenefit.Name = "cmbOtherBenefit";
		this._cmbOtherBenefit.Size = new System.Drawing.Size(240, 23);
		this._cmbOtherBenefit.TabIndex = 0;
		this._cmbOtherBenefit.ValueMember = "code";
		this._cmbOtherBenefit.Visible = false;
		this._lblOtherBenefit.BackColor = System.Drawing.Color.Transparent;
		this._lblOtherBenefit.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblOtherBenefit.ForeColor = System.Drawing.Color.Black;
		this._lblOtherBenefit.Location = new System.Drawing.Point(0, 0);
		this._lblOtherBenefit.Name = "lblOtherBenefit";
		this._lblOtherBenefit.Size = new System.Drawing.Size(240, 16);
		this._lblOtherBenefit.TabIndex = 409;
		this._lblOtherBenefit.Text = "Other Benefit";
		this._lblOtherBenefit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblOtherBenefit.Visible = false;
		this._lblRemark.BackColor = System.Drawing.Color.Transparent;
		this._lblRemark.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblRemark.ForeColor = System.Drawing.Color.Black;
		this._lblRemark.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblRemark.Location = new System.Drawing.Point(992, 159);
		this._lblRemark.Name = "lblRemark";
		this._lblRemark.Size = new System.Drawing.Size(119, 16);
		this._lblRemark.TabIndex = 411;
		this._lblRemark.Text = "Remark";
		this._lblRemark.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._txtRemark.BackColor = System.Drawing.Color.White;
		this._txtRemark.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtRemark.ForeColor = System.Drawing.Color.Black;
		this._txtRemark.Location = new System.Drawing.Point(992, 177);
		this._txtRemark.MaxLength = 50;
		this._txtRemark.Name = "txtRemark";
		this._txtRemark.Size = new System.Drawing.Size(119, 23);
		this._txtRemark.TabIndex = 6;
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
		this._lblType.BackColor = System.Drawing.Color.Transparent;
		this._lblType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblType.ForeColor = System.Drawing.Color.Black;
		this._lblType.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblType.Location = new System.Drawing.Point(516, 158);
		this._lblType.Name = "lblType";
		this._lblType.Size = new System.Drawing.Size(168, 16);
		this._lblType.TabIndex = 413;
		this._lblType.Text = "Type";
		this._lblType.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._cmbType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbType.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbType.ForeColor = System.Drawing.Color.Black;
		this._cmbType.Items.AddRange(new object[4] { "De Minimis Benefit", "Other Benefit", "Adjustment", "Other Form of Compensation" });
		this._cmbType.Location = new System.Drawing.Point(516, 177);
		this._cmbType.Name = "cmbType";
		this._cmbType.Size = new System.Drawing.Size(168, 23);
		this._cmbType.TabIndex = 3;
		this._lblDate.BackColor = System.Drawing.Color.Transparent;
		this._lblDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDate.ForeColor = System.Drawing.Color.Black;
		this._lblDate.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblDate.Location = new System.Drawing.Point(420, 158);
		this._lblDate.Name = "lblDate";
		this._lblDate.Size = new System.Drawing.Size(90, 16);
		this._lblDate.TabIndex = 415;
		this._lblDate.Text = "Date";
		this._lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._pnlType.Controls.Add(this._cmbOtherBenefit);
		this._pnlType.Controls.Add(this._cmbDeMinimisBenefit);
		this._pnlType.Controls.Add(this._cmbOtherForm);
		this._pnlType.Controls.Add(this._cmbAdjustment);
		this._pnlType.Controls.Add(this._cmbHiddenBenefit);
		this._pnlType.Controls.Add(this._lblDeMinimisBenefit);
		this._pnlType.Controls.Add(this._lblOtherForm);
		this._pnlType.Controls.Add(this._lblAdjustment);
		this._pnlType.Controls.Add(this._lblOtherBenefit);
		this._pnlType.Controls.Add(this._lblHiddenBenefit);
		this._pnlType.Location = new System.Drawing.Point(690, 159);
		this._pnlType.Name = "pnlType";
		this._pnlType.Size = new System.Drawing.Size(240, 41);
		this._pnlType.TabIndex = 4;
		this._cmbHiddenBenefit.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbHiddenBenefit.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbHiddenBenefit.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbHiddenBenefit.DisplayMember = "name";
		this._cmbHiddenBenefit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbHiddenBenefit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbHiddenBenefit.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbHiddenBenefit.ForeColor = System.Drawing.Color.Black;
		this._cmbHiddenBenefit.Location = new System.Drawing.Point(0, 19);
		this._cmbHiddenBenefit.Name = "cmbHiddenBenefit";
		this._cmbHiddenBenefit.Size = new System.Drawing.Size(240, 23);
		this._cmbHiddenBenefit.TabIndex = 410;
		this._cmbHiddenBenefit.ValueMember = "code";
		this._cmbHiddenBenefit.Visible = false;
		this._lblHiddenBenefit.BackColor = System.Drawing.Color.Transparent;
		this._lblHiddenBenefit.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblHiddenBenefit.ForeColor = System.Drawing.Color.Black;
		this._lblHiddenBenefit.Location = new System.Drawing.Point(0, 0);
		this._lblHiddenBenefit.Name = "lblHiddenBenefit";
		this._lblHiddenBenefit.Size = new System.Drawing.Size(241, 16);
		this._lblHiddenBenefit.TabIndex = 411;
		this._lblHiddenBenefit.Text = "Hidden Benefit";
		this._lblHiddenBenefit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblHiddenBenefit.Visible = false;
		this._grdDone.AllowUserToAddRows = false;
		this._grdDone.AllowUserToDeleteRows = false;
		dataGridViewCellStyle13.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle13.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle13.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle13.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle13.SelectionForeColor = System.Drawing.Color.White;
		this._grdDone.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle13;
		this._grdDone.BackgroundColor = System.Drawing.Color.White;
		this._grdDone.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle14.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle14.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle14.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle14.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle14.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdDone.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle14;
		this._grdDone.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdDone.Columns.AddRange(this._colTransactionNo, this._DataGridViewTextBoxColumn1, this._DataGridViewTextBoxColumn2, this._colDate, this._colType, this._DataGridViewTextBoxColumn14, this._colItemCode, this._colDescription, this._colProcessIncluded, this._colRemark, this._colAmount, this._colState, this._colEncodedBy);
		this._grdDone.DataMember = "Batch_Adjustment";
		dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle15.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle15.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle15.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle15.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdDone.DefaultCellStyle = dataGridViewCellStyle15;
		this._grdDone.EnableHeadersVisualStyles = false;
		this._grdDone.GridColor = System.Drawing.Color.White;
		this._grdDone.Location = new System.Drawing.Point(16, 424);
		this._grdDone.Name = "grdDone";
		this._grdDone.ReadOnly = true;
		dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle16.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle16.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle16.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle16.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle16.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle16.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdDone.RowHeadersDefaultCellStyle = dataGridViewCellStyle16;
		this._grdDone.RowHeadersVisible = false;
		dataGridViewCellStyle17.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle17.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle17.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle17.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle17.SelectionForeColor = System.Drawing.Color.White;
		this._grdDone.RowsDefaultCellStyle = dataGridViewCellStyle17;
		this._grdDone.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdDone.Size = new System.Drawing.Size(1225, 237);
		this._grdDone.TabIndex = 413;
		this._grdDone.TabStop = false;
		this._colTransactionNo.DataPropertyName = "ref_code";
		this._colTransactionNo.HeaderText = "REF. NO.";
		this._colTransactionNo.Name = "colTransactionNo";
		this._colTransactionNo.ReadOnly = true;
		this._colTransactionNo.Width = 80;
		this._DataGridViewTextBoxColumn1.DataPropertyName = "employee_code";
		dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._DataGridViewTextBoxColumn1.DefaultCellStyle = dataGridViewCellStyle18;
		this._DataGridViewTextBoxColumn1.HeaderText = "CODE";
		this._DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1";
		this._DataGridViewTextBoxColumn1.ReadOnly = true;
		this._DataGridViewTextBoxColumn1.Visible = false;
		this._DataGridViewTextBoxColumn1.Width = 50;
		this._DataGridViewTextBoxColumn2.DataPropertyName = "employee_name";
		this._DataGridViewTextBoxColumn2.HeaderText = "EMPLOYEE";
		this._DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2";
		this._DataGridViewTextBoxColumn2.ReadOnly = true;
		this._DataGridViewTextBoxColumn2.Width = 200;
		this._colDate.DataPropertyName = "date";
		dataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle19.Format = "d";
		dataGridViewCellStyle19.NullValue = null;
		this._colDate.DefaultCellStyle = dataGridViewCellStyle19;
		this._colDate.HeaderText = "DATE";
		this._colDate.Name = "colDate";
		this._colDate.ReadOnly = true;
		this._colDate.Width = 80;
		this._colType.DataPropertyName = "item_type";
		dataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colType.DefaultCellStyle = dataGridViewCellStyle20;
		this._colType.HeaderText = "TYPE";
		this._colType.Name = "colType";
		this._colType.ReadOnly = true;
		this._colType.Visible = false;
		this._colType.Width = 50;
		this._DataGridViewTextBoxColumn14.DataPropertyName = "item_type_name";
		dataGridViewCellStyle21.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._DataGridViewTextBoxColumn14.DefaultCellStyle = dataGridViewCellStyle21;
		this._DataGridViewTextBoxColumn14.HeaderText = "TYPE";
		this._DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14";
		this._DataGridViewTextBoxColumn14.ReadOnly = true;
		this._DataGridViewTextBoxColumn14.Width = 175;
		this._colItemCode.DataPropertyName = "item_code";
		dataGridViewCellStyle22.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._colItemCode.DefaultCellStyle = dataGridViewCellStyle22;
		this._colItemCode.HeaderText = "ITEM";
		this._colItemCode.Name = "colItemCode";
		this._colItemCode.ReadOnly = true;
		this._colItemCode.Visible = false;
		this._colItemCode.Width = 130;
		this._colDescription.DataPropertyName = "item_name";
		this._colDescription.HeaderText = "DESCRIPTION";
		this._colDescription.Name = "colDescription";
		this._colDescription.ReadOnly = true;
		this._colDescription.Width = 160;
		this._colProcessIncluded.DataPropertyName = "included";
		dataGridViewCellStyle23.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colProcessIncluded.DefaultCellStyle = dataGridViewCellStyle23;
		this._colProcessIncluded.HeaderText = "INCLUDED";
		this._colProcessIncluded.Name = "colProcessIncluded";
		this._colProcessIncluded.ReadOnly = true;
		this._colProcessIncluded.Width = 70;
		this._colRemark.DataPropertyName = "remark";
		dataGridViewCellStyle24.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._colRemark.DefaultCellStyle = dataGridViewCellStyle24;
		this._colRemark.HeaderText = "REMARK";
		this._colRemark.Name = "colRemark";
		this._colRemark.ReadOnly = true;
		this._colRemark.Width = 200;
		this._colAmount.DataPropertyName = "amount";
		dataGridViewCellStyle25.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle25.Format = "#,##0.00";
		this._colAmount.DefaultCellStyle = dataGridViewCellStyle25;
		this._colAmount.HeaderText = "AMOUNT";
		this._colAmount.Name = "colAmount";
		this._colAmount.ReadOnly = true;
		this._colAmount.Width = 95;
		this._colState.DataPropertyName = "state";
		this._colState.HeaderText = "STATE";
		this._colState.Name = "colState";
		this._colState.ReadOnly = true;
		this._colState.Visible = false;
		this._colEncodedBy.DataPropertyName = "encoded_by";
		this._colEncodedBy.HeaderText = "ENCODED";
		this._colEncodedBy.Name = "colEncodedBy";
		this._colEncodedBy.ReadOnly = true;
		this._colEncodedBy.Visible = false;
		this._btnDone.BackColor = System.Drawing.Color.FromArgb(192, 255, 192);
		this._btnDone.FlatAppearance.BorderSize = 0;
		this._btnDone.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnDone.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnDone.ForeColor = System.Drawing.Color.Black;
		this._btnDone.Location = new System.Drawing.Point(102, 384);
		this._btnDone.Name = "btnDone";
		this._btnDone.Size = new System.Drawing.Size(80, 34);
		this._btnDone.TabIndex = 11;
		this._btnDone.Text = "PROCESSED";
		this._btnDone.UseVisualStyleBackColor = false;
		this._btnOnProcess.BackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		this._btnOnProcess.FlatAppearance.BorderSize = 0;
		this._btnOnProcess.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnOnProcess.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnOnProcess.ForeColor = System.Drawing.Color.White;
		this._btnOnProcess.Location = new System.Drawing.Point(16, 384);
		this._btnOnProcess.Name = "btnOnProcess";
		this._btnOnProcess.Size = new System.Drawing.Size(80, 34);
		this._btnOnProcess.TabIndex = 10;
		this._btnOnProcess.Text = "ON PROCESS";
		this._btnOnProcess.UseVisualStyleBackColor = false;
		this._grdProcess.AllowUserToAddRows = false;
		this._grdProcess.AllowUserToDeleteRows = false;
		dataGridViewCellStyle26.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle26.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle26.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle26.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle26.SelectionForeColor = System.Drawing.Color.White;
		this._grdProcess.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle26;
		this._grdProcess.BackgroundColor = System.Drawing.Color.White;
		this._grdProcess.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle27.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle27.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle27.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle27.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle27.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle27.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle27.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdProcess.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle27;
		this._grdProcess.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdProcess.Columns.AddRange(this._DataGridViewTextBoxColumn3, this._DataGridViewTextBoxColumn4, this._DataGridViewTextBoxColumn5, this._DataGridViewTextBoxColumn6, this._DataGridViewTextBoxColumn7, this._colItemTypeName, this._DataGridViewTextBoxColumn8, this._DataGridViewTextBoxColumn9, this._DataGridViewTextBoxColumn10, this._DataGridViewTextBoxColumn11, this._DataGridViewTextBoxColumn12, this._DataGridViewTextBoxColumn13, this._DataGridViewTextBoxColumn27);
		this._grdProcess.DataMember = "Batch_Adjustment";
		dataGridViewCellStyle28.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle28.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle28.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle28.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle28.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle28.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle28.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdProcess.DefaultCellStyle = dataGridViewCellStyle28;
		this._grdProcess.EnableHeadersVisualStyles = false;
		this._grdProcess.GridColor = System.Drawing.Color.White;
		this._grdProcess.Location = new System.Drawing.Point(16, 424);
		this._grdProcess.Name = "grdProcess";
		this._grdProcess.ReadOnly = true;
		dataGridViewCellStyle29.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle29.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle29.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle29.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle29.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle29.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle29.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdProcess.RowHeadersDefaultCellStyle = dataGridViewCellStyle29;
		this._grdProcess.RowHeadersVisible = false;
		dataGridViewCellStyle30.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle30.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle30.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle30.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle30.SelectionForeColor = System.Drawing.Color.White;
		this._grdProcess.RowsDefaultCellStyle = dataGridViewCellStyle30;
		this._grdProcess.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdProcess.Size = new System.Drawing.Size(1225, 237);
		this._grdProcess.TabIndex = 416;
		this._grdProcess.TabStop = false;
		this._DataGridViewTextBoxColumn3.DataPropertyName = "ref_code";
		this._DataGridViewTextBoxColumn3.HeaderText = "REF. NO.";
		this._DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3";
		this._DataGridViewTextBoxColumn3.ReadOnly = true;
		this._DataGridViewTextBoxColumn3.Width = 80;
		this._DataGridViewTextBoxColumn4.DataPropertyName = "employee_code";
		dataGridViewCellStyle31.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._DataGridViewTextBoxColumn4.DefaultCellStyle = dataGridViewCellStyle31;
		this._DataGridViewTextBoxColumn4.HeaderText = "CODE";
		this._DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4";
		this._DataGridViewTextBoxColumn4.ReadOnly = true;
		this._DataGridViewTextBoxColumn4.Visible = false;
		this._DataGridViewTextBoxColumn4.Width = 50;
		this._DataGridViewTextBoxColumn5.DataPropertyName = "employee_name";
		this._DataGridViewTextBoxColumn5.HeaderText = "EMPLOYEE";
		this._DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5";
		this._DataGridViewTextBoxColumn5.ReadOnly = true;
		this._DataGridViewTextBoxColumn5.Width = 200;
		this._DataGridViewTextBoxColumn6.DataPropertyName = "date";
		dataGridViewCellStyle32.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle32.Format = "d";
		dataGridViewCellStyle32.NullValue = null;
		this._DataGridViewTextBoxColumn6.DefaultCellStyle = dataGridViewCellStyle32;
		this._DataGridViewTextBoxColumn6.HeaderText = "DATE";
		this._DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6";
		this._DataGridViewTextBoxColumn6.ReadOnly = true;
		this._DataGridViewTextBoxColumn6.Width = 80;
		this._DataGridViewTextBoxColumn7.DataPropertyName = "item_type";
		dataGridViewCellStyle33.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._DataGridViewTextBoxColumn7.DefaultCellStyle = dataGridViewCellStyle33;
		this._DataGridViewTextBoxColumn7.HeaderText = "TYPE";
		this._DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7";
		this._DataGridViewTextBoxColumn7.ReadOnly = true;
		this._DataGridViewTextBoxColumn7.Visible = false;
		this._DataGridViewTextBoxColumn7.Width = 50;
		this._colItemTypeName.DataPropertyName = "item_type_name";
		dataGridViewCellStyle34.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._colItemTypeName.DefaultCellStyle = dataGridViewCellStyle34;
		this._colItemTypeName.HeaderText = "TYPE";
		this._colItemTypeName.Name = "colItemTypeName";
		this._colItemTypeName.ReadOnly = true;
		this._colItemTypeName.Width = 175;
		this._DataGridViewTextBoxColumn8.DataPropertyName = "item_code";
		dataGridViewCellStyle35.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._DataGridViewTextBoxColumn8.DefaultCellStyle = dataGridViewCellStyle35;
		this._DataGridViewTextBoxColumn8.HeaderText = "ITEM";
		this._DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8";
		this._DataGridViewTextBoxColumn8.ReadOnly = true;
		this._DataGridViewTextBoxColumn8.Visible = false;
		this._DataGridViewTextBoxColumn8.Width = 130;
		this._DataGridViewTextBoxColumn9.DataPropertyName = "item_name";
		this._DataGridViewTextBoxColumn9.HeaderText = "DESCRIPTION";
		this._DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9";
		this._DataGridViewTextBoxColumn9.ReadOnly = true;
		this._DataGridViewTextBoxColumn9.Width = 160;
		this._DataGridViewTextBoxColumn10.DataPropertyName = "included";
		this._DataGridViewTextBoxColumn10.HeaderText = "INCLUDED";
		this._DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10";
		this._DataGridViewTextBoxColumn10.ReadOnly = true;
		this._DataGridViewTextBoxColumn10.Width = 70;
		this._DataGridViewTextBoxColumn11.DataPropertyName = "remark";
		dataGridViewCellStyle36.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._DataGridViewTextBoxColumn11.DefaultCellStyle = dataGridViewCellStyle36;
		this._DataGridViewTextBoxColumn11.HeaderText = "REMARK";
		this._DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11";
		this._DataGridViewTextBoxColumn11.ReadOnly = true;
		this._DataGridViewTextBoxColumn11.Width = 200;
		this._DataGridViewTextBoxColumn12.DataPropertyName = "amount";
		dataGridViewCellStyle37.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle37.Format = "#,##0.00";
		this._DataGridViewTextBoxColumn12.DefaultCellStyle = dataGridViewCellStyle37;
		this._DataGridViewTextBoxColumn12.HeaderText = "AMOUNT";
		this._DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12";
		this._DataGridViewTextBoxColumn12.ReadOnly = true;
		this._DataGridViewTextBoxColumn12.Width = 95;
		this._DataGridViewTextBoxColumn13.DataPropertyName = "state";
		this._DataGridViewTextBoxColumn13.HeaderText = "STATE";
		this._DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13";
		this._DataGridViewTextBoxColumn13.ReadOnly = true;
		this._DataGridViewTextBoxColumn13.Visible = false;
		this._DataGridViewTextBoxColumn27.DataPropertyName = "encoded_by";
		this._DataGridViewTextBoxColumn27.HeaderText = "ENCODED";
		this._DataGridViewTextBoxColumn27.Name = "DataGridViewTextBoxColumn27";
		this._DataGridViewTextBoxColumn27.ReadOnly = true;
		this._DataGridViewTextBoxColumn27.Visible = false;
		this._btnReject.BackColor = System.Drawing.Color.FromArgb(192, 255, 192);
		this._btnReject.FlatAppearance.BorderSize = 0;
		this._btnReject.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnReject.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnReject.ForeColor = System.Drawing.Color.Black;
		this._btnReject.Location = new System.Drawing.Point(188, 384);
		this._btnReject.Name = "btnReject";
		this._btnReject.Size = new System.Drawing.Size(80, 34);
		this._btnReject.TabIndex = 417;
		this._btnReject.Text = "REJECTED";
		this._btnReject.UseVisualStyleBackColor = false;
		this._grdReject.AllowUserToAddRows = false;
		this._grdReject.AllowUserToDeleteRows = false;
		dataGridViewCellStyle38.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle38.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle38.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle38.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle38.SelectionForeColor = System.Drawing.Color.White;
		this._grdReject.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle38;
		this._grdReject.BackgroundColor = System.Drawing.Color.White;
		this._grdReject.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle39.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle39.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle39.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle39.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle39.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle39.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle39.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdReject.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle39;
		this._grdReject.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdReject.Columns.AddRange(this._DataGridViewTextBoxColumn15, this._DataGridViewTextBoxColumn16, this._DataGridViewTextBoxColumn17, this._DataGridViewTextBoxColumn18, this._DataGridViewTextBoxColumn19, this._DataGridViewTextBoxColumn20, this._DataGridViewTextBoxColumn21, this._DataGridViewTextBoxColumn22, this._colRejectedIncluded, this._DataGridViewTextBoxColumn23, this._DataGridViewTextBoxColumn24, this._DataGridViewTextBoxColumn25, this._DataGridViewTextBoxColumn26);
		this._grdReject.DataMember = "Batch_Adjustment";
		dataGridViewCellStyle40.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle40.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle40.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle40.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle40.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle40.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle40.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdReject.DefaultCellStyle = dataGridViewCellStyle40;
		this._grdReject.EnableHeadersVisualStyles = false;
		this._grdReject.GridColor = System.Drawing.Color.White;
		this._grdReject.Location = new System.Drawing.Point(16, 424);
		this._grdReject.Name = "grdReject";
		this._grdReject.ReadOnly = true;
		dataGridViewCellStyle41.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle41.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle41.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle41.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle41.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle41.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle41.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdReject.RowHeadersDefaultCellStyle = dataGridViewCellStyle41;
		this._grdReject.RowHeadersVisible = false;
		dataGridViewCellStyle42.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle42.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle42.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle42.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle42.SelectionForeColor = System.Drawing.Color.White;
		this._grdReject.RowsDefaultCellStyle = dataGridViewCellStyle42;
		this._grdReject.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdReject.Size = new System.Drawing.Size(1225, 237);
		this._grdReject.TabIndex = 418;
		this._grdReject.TabStop = false;
		this._grdReject.Visible = false;
		this._DataGridViewTextBoxColumn15.DataPropertyName = "ref_code";
		this._DataGridViewTextBoxColumn15.HeaderText = "REF. NO.";
		this._DataGridViewTextBoxColumn15.Name = "DataGridViewTextBoxColumn15";
		this._DataGridViewTextBoxColumn15.ReadOnly = true;
		this._DataGridViewTextBoxColumn15.Width = 80;
		this._DataGridViewTextBoxColumn16.DataPropertyName = "employee_code";
		dataGridViewCellStyle43.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._DataGridViewTextBoxColumn16.DefaultCellStyle = dataGridViewCellStyle43;
		this._DataGridViewTextBoxColumn16.HeaderText = "CODE";
		this._DataGridViewTextBoxColumn16.Name = "DataGridViewTextBoxColumn16";
		this._DataGridViewTextBoxColumn16.ReadOnly = true;
		this._DataGridViewTextBoxColumn16.Visible = false;
		this._DataGridViewTextBoxColumn16.Width = 50;
		this._DataGridViewTextBoxColumn17.DataPropertyName = "employee_name";
		this._DataGridViewTextBoxColumn17.HeaderText = "EMPLOYEE";
		this._DataGridViewTextBoxColumn17.Name = "DataGridViewTextBoxColumn17";
		this._DataGridViewTextBoxColumn17.ReadOnly = true;
		this._DataGridViewTextBoxColumn17.Width = 200;
		this._DataGridViewTextBoxColumn18.DataPropertyName = "date";
		dataGridViewCellStyle44.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle44.Format = "d";
		dataGridViewCellStyle44.NullValue = null;
		this._DataGridViewTextBoxColumn18.DefaultCellStyle = dataGridViewCellStyle44;
		this._DataGridViewTextBoxColumn18.HeaderText = "DATE";
		this._DataGridViewTextBoxColumn18.Name = "DataGridViewTextBoxColumn18";
		this._DataGridViewTextBoxColumn18.ReadOnly = true;
		this._DataGridViewTextBoxColumn18.Width = 80;
		this._DataGridViewTextBoxColumn19.DataPropertyName = "item_type";
		dataGridViewCellStyle45.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._DataGridViewTextBoxColumn19.DefaultCellStyle = dataGridViewCellStyle45;
		this._DataGridViewTextBoxColumn19.HeaderText = "TYPE";
		this._DataGridViewTextBoxColumn19.Name = "DataGridViewTextBoxColumn19";
		this._DataGridViewTextBoxColumn19.ReadOnly = true;
		this._DataGridViewTextBoxColumn19.Visible = false;
		this._DataGridViewTextBoxColumn19.Width = 50;
		this._DataGridViewTextBoxColumn20.DataPropertyName = "item_type_name";
		dataGridViewCellStyle46.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._DataGridViewTextBoxColumn20.DefaultCellStyle = dataGridViewCellStyle46;
		this._DataGridViewTextBoxColumn20.HeaderText = "TYPE";
		this._DataGridViewTextBoxColumn20.Name = "DataGridViewTextBoxColumn20";
		this._DataGridViewTextBoxColumn20.ReadOnly = true;
		this._DataGridViewTextBoxColumn20.Width = 175;
		this._DataGridViewTextBoxColumn21.DataPropertyName = "item_code";
		dataGridViewCellStyle47.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._DataGridViewTextBoxColumn21.DefaultCellStyle = dataGridViewCellStyle47;
		this._DataGridViewTextBoxColumn21.HeaderText = "ITEM";
		this._DataGridViewTextBoxColumn21.Name = "DataGridViewTextBoxColumn21";
		this._DataGridViewTextBoxColumn21.ReadOnly = true;
		this._DataGridViewTextBoxColumn21.Visible = false;
		this._DataGridViewTextBoxColumn21.Width = 130;
		this._DataGridViewTextBoxColumn22.DataPropertyName = "item_name";
		this._DataGridViewTextBoxColumn22.HeaderText = "DESCRIPTION";
		this._DataGridViewTextBoxColumn22.Name = "DataGridViewTextBoxColumn22";
		this._DataGridViewTextBoxColumn22.ReadOnly = true;
		this._DataGridViewTextBoxColumn22.Width = 160;
		this._colRejectedIncluded.DataPropertyName = "included";
		dataGridViewCellStyle48.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colRejectedIncluded.DefaultCellStyle = dataGridViewCellStyle48;
		this._colRejectedIncluded.HeaderText = "INCLUDED";
		this._colRejectedIncluded.Name = "colRejectedIncluded";
		this._colRejectedIncluded.ReadOnly = true;
		this._colRejectedIncluded.Width = 70;
		this._DataGridViewTextBoxColumn23.DataPropertyName = "remark";
		dataGridViewCellStyle49.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._DataGridViewTextBoxColumn23.DefaultCellStyle = dataGridViewCellStyle49;
		this._DataGridViewTextBoxColumn23.HeaderText = "REMARK";
		this._DataGridViewTextBoxColumn23.Name = "DataGridViewTextBoxColumn23";
		this._DataGridViewTextBoxColumn23.ReadOnly = true;
		this._DataGridViewTextBoxColumn23.Width = 200;
		this._DataGridViewTextBoxColumn24.DataPropertyName = "amount";
		dataGridViewCellStyle50.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle50.Format = "#,##0.00";
		this._DataGridViewTextBoxColumn24.DefaultCellStyle = dataGridViewCellStyle50;
		this._DataGridViewTextBoxColumn24.HeaderText = "AMOUNT";
		this._DataGridViewTextBoxColumn24.Name = "DataGridViewTextBoxColumn24";
		this._DataGridViewTextBoxColumn24.ReadOnly = true;
		this._DataGridViewTextBoxColumn24.Width = 95;
		this._DataGridViewTextBoxColumn25.DataPropertyName = "state";
		this._DataGridViewTextBoxColumn25.HeaderText = "STATE";
		this._DataGridViewTextBoxColumn25.Name = "DataGridViewTextBoxColumn25";
		this._DataGridViewTextBoxColumn25.ReadOnly = true;
		this._DataGridViewTextBoxColumn25.Visible = false;
		this._DataGridViewTextBoxColumn26.DataPropertyName = "encoded_by";
		this._DataGridViewTextBoxColumn26.HeaderText = "ENCODED";
		this._DataGridViewTextBoxColumn26.Name = "DataGridViewTextBoxColumn26";
		this._DataGridViewTextBoxColumn26.ReadOnly = true;
		this._DataGridViewTextBoxColumn26.Visible = false;
		this._pnlWarning.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlWarning.Controls.Add(this._lblWarning);
		this._pnlWarning.Controls.Add(this._lblWarningDetail);
		this._pnlWarning.Location = new System.Drawing.Point(669, 90);
		this._pnlWarning.Name = "pnlWarning";
		this._pnlWarning.Size = new System.Drawing.Size(422, 50);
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
		this._lblWarningDetail.Location = new System.Drawing.Point(0, 14);
		this._lblWarningDetail.Name = "lblWarningDetail";
		this._lblWarningDetail.Size = new System.Drawing.Size(421, 34);
		this._lblWarningDetail.TabIndex = 60;
		this._lblWarningDetail.Text = "IT IS RECOMMEND THAT OTHER USER SHOULD NOT USE TRANSACTION PAYROLL";
		this._lblWarningDetail.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblIncluded.BackColor = System.Drawing.Color.Transparent;
		this._lblIncluded.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblIncluded.ForeColor = System.Drawing.Color.Black;
		this._lblIncluded.Location = new System.Drawing.Point(936, 139);
		this._lblIncluded.Name = "lblIncluded";
		this._lblIncluded.Size = new System.Drawing.Size(50, 35);
		this._lblIncluded.TabIndex = 421;
		this._lblIncluded.Text = "Included in 1601C";
		this._lblIncluded.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._cmbIncluded.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbIncluded.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbIncluded.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbIncluded.DisplayMember = "name";
		this._cmbIncluded.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbIncluded.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbIncluded.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbIncluded.ForeColor = System.Drawing.Color.Black;
		this._cmbIncluded.Items.AddRange(new object[2] { "Yes", "No" });
		this._cmbIncluded.Location = new System.Drawing.Point(936, 177);
		this._cmbIncluded.Name = "cmbIncluded";
		this._cmbIncluded.Size = new System.Drawing.Size(50, 23);
		this._cmbIncluded.TabIndex = 5;
		this._cmbIncluded.ValueMember = "code";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(1290, 710);
		base.Controls.Add(this._cmbIncluded);
		base.Controls.Add(this._pnlWarning);
		base.Controls.Add(this._btnReject);
		base.Controls.Add(this._pnlType);
		base.Controls.Add(this._cmbType);
		base.Controls.Add(this._lblType);
		base.Controls.Add(this._lblRemark);
		base.Controls.Add(this._lblDate);
		base.Controls.Add(this._dtpDate);
		base.Controls.Add(this._btnDone);
		base.Controls.Add(this._btnOnProcess);
		base.Controls.Add(this._txtRemark);
		base.Controls.Add(this._lblAmount);
		base.Controls.Add(this._txtAmount);
		base.Controls.Add(this._lblDateSet);
		base.Controls.Add(this._grdEmployee);
		base.Controls.Add(this._lblCode);
		base.Controls.Add(this._lblCodeData);
		base.Controls.Add(this._cmbEmployee);
		base.Controls.Add(this._lblEmployee);
		base.Controls.Add(this._pnlGroup);
		base.Controls.Add(this._grdReject);
		base.Controls.Add(this._lblIncluded);
		base.Controls.Add(this._grdProcess);
		base.Controls.Add(this._grdDone);
		base.Name = "frmTSBatchAdjustment";
		base.Controls.SetChildIndex(this._grdDone, 0);
		base.Controls.SetChildIndex(this._grdProcess, 0);
		base.Controls.SetChildIndex(this._lblIncluded, 0);
		base.Controls.SetChildIndex(this._grdReject, 0);
		base.Controls.SetChildIndex(this._pnlGroup, 0);
		base.Controls.SetChildIndex(this._lblEmployee, 0);
		base.Controls.SetChildIndex(this._cmbEmployee, 0);
		base.Controls.SetChildIndex(this._lblCodeData, 0);
		base.Controls.SetChildIndex(this._lblCode, 0);
		base.Controls.SetChildIndex(this._grdEmployee, 0);
		base.Controls.SetChildIndex(this._lblDateSet, 0);
		base.Controls.SetChildIndex(this._txtAmount, 0);
		base.Controls.SetChildIndex(this._lblAmount, 0);
		base.Controls.SetChildIndex(this._txtRemark, 0);
		base.Controls.SetChildIndex(this._btnOnProcess, 0);
		base.Controls.SetChildIndex(this._btnDone, 0);
		base.Controls.SetChildIndex(this._dtpDate, 0);
		base.Controls.SetChildIndex(this._lblDate, 0);
		base.Controls.SetChildIndex(this._lblRemark, 0);
		base.Controls.SetChildIndex(this._lblType, 0);
		base.Controls.SetChildIndex(this._cmbType, 0);
		base.Controls.SetChildIndex(this._pnlType, 0);
		base.Controls.SetChildIndex(this._btnReject, 0);
		base.Controls.SetChildIndex(this._pnlWarning, 0);
		base.Controls.SetChildIndex(this._cmbIncluded, 0);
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
		this._pnlGroup.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._grdEmployee).EndInit();
		this._pnlType.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._grdDone).EndInit();
		((System.ComponentModel.ISupportInitialize)this._grdProcess).EndInit();
		((System.ComponentModel.ISupportInitialize)this._grdReject).EndInit();
		this._pnlWarning.ResumeLayout(false);
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public void GetAdvanceContribution()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT advance_contribution, advance_type, first_day, day_week, amount, include_monthly, include_daily, remark_1, remark_2, remark_3, base_1, base_2, base_3, amount_1, amount_2, amount_3 FROM Company_Advance_Contribution WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			strAdvanceContribution = Conversions.ToString(sqlDataReader.GetValue(0));
			string left = strAdvanceContribution;
			if (Operators.CompareString(left, "N", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left, "Y", TextCompare: false) == 0)
				{
					strAdvanceType = Conversions.ToString(sqlDataReader.GetValue(1));
					intAdvanceFirstDay = Conversions.ToInteger(sqlDataReader.GetValue(2));
					intAdvanceDayWeek = Conversions.ToInteger(sqlDataReader.GetValue(3));
					if (intAdvanceDayWeek == 7)
					{
						intAdvanceDayWeek = 0;
					}
					decAdvanceAmount = Conversions.ToDecimal(Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(4)), "#,##0.00"));
				}
			}
			else
			{
				strAdvanceType = "";
				intAdvanceFirstDay = 0;
				intAdvanceDayWeek = 0;
				decAdvanceAmount = 0m;
			}
			strIncludeMonthly = Conversions.ToString(sqlDataReader.GetValue(5));
			strIncludeDaily = Conversions.ToString(sqlDataReader.GetValue(6));
			strAdvancesRemark[0] = Conversions.ToString(sqlDataReader.GetValue(7));
			strAdvancesRemark[1] = Conversions.ToString(sqlDataReader.GetValue(8));
			strAdvancesRemark[2] = Conversions.ToString(sqlDataReader.GetValue(9));
			strAdvancesBase[0] = Conversions.ToString(sqlDataReader.GetValue(10));
			strAdvancesBase[1] = Conversions.ToString(sqlDataReader.GetValue(11));
			strAdvancesBase[2] = Conversions.ToString(sqlDataReader.GetValue(12));
			decAdvancesAmount[0] = Conversions.ToDecimal(sqlDataReader.GetValue(13));
			decAdvancesAmount[1] = Conversions.ToDecimal(sqlDataReader.GetValue(14));
			decAdvancesAmount[2] = Conversions.ToDecimal(sqlDataReader.GetValue(15));
		}
		sqlDataReader.Close();
		sqlConnection.Close();
	}

	public void AutomaticLoadAdvanceContribution(int intPayrollRefNo, int intEmployeeCode, decimal decSalaryRate, string strSalaryType, decimal decEEMR, ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		SqlCommand sqlCommand = new SqlCommand();
		string text = "";
		string companyPeriodSchedule = modFunctions.GetCompanyPeriodSchedule();
		bool flag = false;
		bool flag2 = false;
		int num = 0;
		int num2 = 0;
		string left = "";
		string strManualBase = "";
		decimal num3 = 0m;
		decimal decManualBaseAmount = 0m;
		Conversions.ToString(0);
		decimal num4 = 0m;
		int num5 = 0;
		decimal num6 = 0m;
		decimal num7 = 0m;
		decimal num8 = 0m;
		decimal num9 = 0m;
		decimal num10 = 0m;
		decimal num11 = 0m;
		sqlCommand.Connection = myConnection;
		sqlCommand.Transaction = mySQLTransaction;
		DateTime t = default;
		if ((Operators.CompareString(strAdvanceType, "W", TextCompare: false) == 0) | (Operators.CompareString(strAdvanceType, "D", TextCompare: false) == 0))
		{
			int num12 = 1;
			switch (strAdvanceType)
			{
			case "S":
				if (Operators.CompareString(companyPeriodSchedule, "R", TextCompare: false) == 0)
				{
					t = datSetEnd.AddDays(15.0);
					DateTime dateTime = datSetEnd;
				}
				else
				{
					t = datSetEnd.AddDays(-14.0);
					DateTime dateTime = datSetEnd;
				}
				break;
			case "W":
			case "D":
			{
				int dayOfWeek = (int)datSetEnd.DayOfWeek;
				int num13 = checked(num12 - dayOfWeek);
				DateTime dateTime;
				if (num13 == 0)
				{
					t = datSetEnd;
					dateTime = datSetEnd.AddDays(6.0);
					break;
				}
				t = datSetEnd.AddDays(num13);
				dateTime = t.AddDays(6.0);
				if ((DateTime.Compare(datSetEnd, t) >= 0) & (DateTime.Compare(datSetEnd, dateTime) <= 0))
				{
					break;
				}
				do
				{
					if (DateTime.Compare(datSetEnd, t) < 0)
					{
						t = t.AddDays(-7.0);
						dateTime = dateTime.AddDays(-7.0);
					}
					else
					{
						t = t.AddDays(7.0);
						dateTime = dateTime.AddDays(7.0);
					}
					if ((DateTime.Compare(datSetEnd, t) >= 0) & (DateTime.Compare(datSetEnd, dateTime) <= 0))
					{
						flag = true;
					}
				}
				while (!flag);
				break;
			}
			}
		}
		if (Operators.CompareString(strIncludeMonthly, "Y", TextCompare: false) == 0 && Operators.CompareString(strSalaryType, "M", TextCompare: false) == 0)
		{
			left = "Y";
		}
		if (Operators.CompareString(strIncludeDaily, "Y", TextCompare: false) == 0 && Operators.CompareString(strSalaryType, "D", TextCompare: false) == 0)
		{
			left = "Y";
		}
		checked
		{
			if (Operators.CompareString(strAdvanceType, "D", TextCompare: false) == 0)
			{
				modFunctions.GetEmployeeManualBase(intEmployeeCode, datSetEnd, ref strManualBase, ref decManualBaseAmount);
				if (Operators.CompareString(strManualBase, "Y", TextCompare: false) == 0)
				{
					num4 = decEEMR;
					num3 = decManualBaseAmount;
				}
				else
				{
					decManualBaseAmount = decSalaryRate;
					num4 = decEEMR;
					num3 = ((Operators.CompareString(strSalaryType, "D", TextCompare: false) != 0) ? decManualBaseAmount : decimal.Divide(decimal.Multiply(decManualBaseAmount, num4), 12m));
				}
				sqlCommand.CommandText = "SELECT code, [date], basic_salary, overtime_salary, cola, deminimis_benefit, other_compensation FROM Table_SSS WHERE [date] <='" + Conversions.ToString(datSetEnd) + "' ORDER BY [date] DESC";
				SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					num5 = Conversions.ToInteger(sqlDataReader.GetValue(0));
				}
				sqlDataReader.Close();
				sqlCommand.CommandText = "SELECT bracket, from_range, to_range, employer, employee, ec, mf_employer, mf_employee FROM Table_SSS_Detail WHERE (from_range <= " + Conversions.ToString(num3) + " AND to_range >= " + Conversions.ToString(num3) + ") AND ref_code = " + Conversions.ToString(num5);
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					num6 = Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(4).ToDouble(), "#.00"));
					num6 = new decimal(Convert.ToDouble(num6) + Conversions.ToDouble(Strings.Format(sqlDataReader.GetSqlMoney(7).ToDouble(), "#.00")));
				}
				else
				{
					num6 = 0m;
				}
				sqlDataReader.Close();
				sqlCommand.CommandText = "SELECT Table_Philhealth.[date], bracket, from_range, to_range, employer, employee, type FROM Table_Philhealth INNER JOIN Table_Philhealth_Detail ON Table_Philhealth.code = Table_Philhealth_Detail.ref_code WHERE (from_range <= " + Conversions.ToString(num3) + " AND to_range >= " + Conversions.ToString(num3) + ") AND Table_Philhealth.[date] <='" + Conversions.ToString(datSetEnd) + "' ORDER BY Table_Philhealth.[date] DESC";
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					if (!sqlDataReader.IsDBNull(0))
					{
						Conversions.ToInteger(sqlDataReader.GetValue(1));
						if (Operators.CompareString(sqlDataReader.GetString(6).Trim(), "C", TextCompare: false) == 0)
						{
							num7 = Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num3) * (sqlDataReader.GetSqlMoney(5).ToDouble() / 100.0), "#.00"));
							if (decimal.Compare(num7, Conversion.Int(num7)) == 0)
							{
								num8 = Conversions.ToDecimal(Strings.Format(decimal.Divide(num7, 2m), "#.00"));
								Conversions.ToDecimal(Strings.Format(decimal.Divide(num7, 2m), "#.00"));
							}
							else
							{
								num9 = 0m;
								num9 = Conversions.ToDecimal(Strings.Format(decimal.Divide(num7, 2m), "#.00"));
								if (decimal.Compare(decimal.Add(num9, num9), num7) > 0)
								{
									num8 = decimal.Subtract(num7, num9);
								}
								else
								{
									num8 = Conversions.ToDecimal(Strings.Format(decimal.Divide(num7, 2m), "#.00"));
									Conversions.ToDecimal(Strings.Format(decimal.Divide(num7, 2m), "#.00"));
								}
							}
						}
						else if (Operators.CompareString(sqlDataReader.GetString(6).Trim(), "I", TextCompare: false) == 0)
						{
							num8 = Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num3) * (sqlDataReader.GetSqlMoney(5).ToDouble() / 100.0), "#.00"));
							Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num3) * (sqlDataReader.GetSqlMoney(4).ToDouble() / 100.0), "#.00"));
						}
						else
						{
							num8 = Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(5).ToDouble(), "#.00"));
							Conversions.ToDecimal(Strings.Format(sqlDataReader.GetSqlMoney(4).ToDouble(), "#.00"));
						}
					}
					else
					{
						num8 = 0m;
					}
				}
				else
				{
					num8 = 0m;
				}
				sqlDataReader.Close();
				num10 = num8;
				decimal num14 = 0m;
				sqlCommand.CommandText = "SELECT TOP 1 max_share_ee, max_share FROM Table_Pagibig WHERE [date] <='" + Conversions.ToString(datSetEnd) + "' ORDER BY [date] DESC";
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					num14 = Conversions.ToDecimal(sqlDataReader.GetValue(0));
					Conversions.ToDecimal(sqlDataReader.GetValue(1));
				}
				sqlDataReader.Close();
				sqlCommand.CommandText = "SELECT Table_Pagibig.[date], bracket, from_range, to_range, employer, employee FROM Table_Pagibig INNER JOIN Table_Pagibig_Detail ON Table_Pagibig.code = Table_Pagibig_Detail.ref_code WHERE (from_range <= " + Conversions.ToString(num3) + " AND to_range >= " + Conversions.ToString(num3) + ") AND Table_Pagibig.[date] <='" + Conversions.ToString(datSetEnd) + "' ORDER BY Table_Pagibig.[date] DESC";
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					if (!sqlDataReader.IsDBNull(0))
					{
						Conversions.ToInteger(sqlDataReader.GetValue(1));
						num11 = Conversions.ToDecimal(Strings.Format(Convert.ToDouble(num3) * (sqlDataReader.GetSqlMoney(5).ToDouble() / 100.0), "#.00"));
						if (decimal.Compare(num11, num14) > 0)
						{
							num11 = num14;
						}
					}
					else
					{
						num11 = 0m;
					}
				}
				else
				{
					num11 = 0m;
				}
				sqlDataReader.Close();
				int num15 = 0;
				do
				{
					switch (strAdvancesBase[num15])
					{
					case "S":
						decAdvancesAmount[num15] = decimal.Negate(num6);
						break;
					case "H":
						decAdvancesAmount[num15] = decimal.Negate(num10);
						break;
					case "P":
						decAdvancesAmount[num15] = decimal.Negate(num11);
						break;
					}
					num15++;
				}
				while (num15 <= 2);
			}
			if (!((Operators.CompareString(strAdvanceContribution, "Y", TextCompare: false) == 0) & (Operators.CompareString(left, "Y", TextCompare: false) == 0)))
			{
				return;
			}
			switch (strAdvanceType)
			{
			case "S":
			{
				bool flag3 = true;
				DateTime dateTime2 = new DateTime(DateAndTime.Year(datSetBegin), DateAndTime.Month(datSetBegin), intAdvanceFirstDay);
				if ((DateTime.Compare(dateTime2, datSetBegin) < 0) & (Operators.CompareString(companyPeriodSchedule, "R", TextCompare: false) != 0))
				{
					dateTime2 = dateTime2.AddMonths(1);
				}
				if (CheckEmployed(dateTime2, intEmployeeCode) == 0)
				{
					text = cmbEmployee.Text.Trim() + " has not been employed on " + Strings.Format(dateTime2, "MM/dd/yyyy") + ".\n";
					flag3 = false;
				}
				if (CheckFailPayslip(dateTime2, dateTime2, intEmployeeCode) == 0)
				{
					text += modMessagesReturn.PayslipExistError(Strings.Format(dateTime2, "MM/dd/yyyy"));
					flag3 = false;
				}
				if (flag3)
				{
					sqlCommand.Parameters.Clear();
					sqlCommand.CommandText = "INSERT INTO Payroll_Adjustment (ref_code, date_day, adjustment_code, remark, amount) VALUES (@ref_code, @date_day, @adjustment_code, @remark, @amount)";
					sqlCommand.Parameters.AddWithValue("@ref_code", intPayrollRefNo);
					sqlCommand.Parameters.AddWithValue("@date_day", Strings.Format(dateTime2, "MM/dd/yyyy"));
					sqlCommand.Parameters.AddWithValue("@adjustment_code", 8);
					sqlCommand.Parameters.AddWithValue("@remark", "");
					sqlCommand.Parameters.AddWithValue("@amount", decAdvanceAmount);
					sqlCommand.ExecuteNonQuery();
				}
				break;
			}
			case "W":
			case "D":
			{
				DateTime dateTime2 = datSetBegin;
				int dayOfWeek = unchecked((int)dateTime2.DayOfWeek);
				int num13 = intAdvanceDayWeek - dayOfWeek;
				dateTime2 = ((num13 <= 0) ? dateTime2.AddDays(7 + num13) : dateTime2.AddDays(num13));
				num2 = 0;
				while (num2 != 3)
				{
					bool flag3 = true;
					if (CheckEmployed(dateTime2, intEmployeeCode) == 0)
					{
						text = cmbEmployee.Text.Trim() + " has not been employed on " + Strings.Format(dateTime2, "MM/dd/yyyy") + ".\n";
						flag2 = true;
						flag3 = false;
					}
					if (CheckFailPayslip(dateTime2, dateTime2, intEmployeeCode) == 0)
					{
						text += modMessagesReturn.PayslipExistError(Strings.Format(dateTime2, "MM/dd/yyyy"));
						flag2 = true;
						flag3 = false;
					}
					if (flag3)
					{
						sqlCommand.Parameters.Clear();
						string left2 = strAdvanceType;
						if (Operators.CompareString(left2, "W", TextCompare: false) != 0)
						{
							if (Operators.CompareString(left2, "D", TextCompare: false) == 0 && Operators.CompareString(strAdvancesBase[num2], "N", TextCompare: false) != 0)
							{
								sqlCommand.CommandText = "INSERT INTO Payroll_Adjustment (ref_code, date_day, adjustment_code, remark, amount) VALUES (@ref_code, @date_day, @adjustment_code, @remark, @amount)";
								sqlCommand.Parameters.AddWithValue("@ref_code", intPayrollRefNo);
								sqlCommand.Parameters.AddWithValue("@date_day", Strings.Format(dateTime2, "MM/dd/yyyy"));
								sqlCommand.Parameters.AddWithValue("@adjustment_code", 8);
								sqlCommand.Parameters.AddWithValue("@remark", Strings.Trim(strAdvancesRemark[num2]));
								sqlCommand.Parameters.AddWithValue("@amount", decAdvancesAmount[num2]);
								sqlCommand.ExecuteNonQuery();
							}
						}
						else
						{
							sqlCommand.CommandText = "INSERT INTO Payroll_Adjustment (ref_code, date_day, adjustment_code, remark, amount) VALUES (@ref_code, @date_day, @adjustment_code, @remark, @amount)";
							sqlCommand.Parameters.AddWithValue("@ref_code", intPayrollRefNo);
							sqlCommand.Parameters.AddWithValue("@date_day", Strings.Format(dateTime2, "MM/dd/yyyy"));
							sqlCommand.Parameters.AddWithValue("@adjustment_code", 8);
							sqlCommand.Parameters.AddWithValue("@remark", "");
							sqlCommand.Parameters.AddWithValue("@amount", decAdvanceAmount);
							sqlCommand.ExecuteNonQuery();
						}
						num++;
						num2++;
					}
					dateTime2 = dateTime2.AddDays(7.0);
					if (DateTime.Compare(dateTime2, t) >= 0)
					{
						flag2 = true;
					}
					if (flag2)
					{
						break;
					}
				}
				break;
			}
			}
		}
	}

	private void AutomaticLoadLoan(int intPayrollRefNo, int intEmployeeCode, ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		SqlCommand sqlCommand = new SqlCommand();
		string companyPeriodSchedule = modFunctions.GetCompanyPeriodSchedule();
		_ = new object[4];
		int[] array = new int[2];
		decimal num = 0m;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		bool flag = false;
		string text = "";
		decimal num5 = 0m;
		decimal num6 = 0m;
		decimal num7 = 0m;
		int num8 = 0;
		int num9 = 0;
		decimal num10 = 0m;
		_ = datSetBegin;
		sqlCommand.Connection = myConnection;
		sqlCommand.Transaction = mySQLTransaction;
		DataRow[] array2 = myLoanDSGrid.Tables["Loan"].Select("employee_code = " + Conversions.ToString(intEmployeeCode), "loan_type, form_no");
		checked
		{
			foreach (DataRow dataRow in array2)
			{
				num = 0m;
				num7 = 0m;
				num6 = Conversions.ToDecimal(dataRow["amortization"]);
				text = Conversions.ToString(dataRow["value_amount"]);
				num5 = ((Operators.CompareString(text, "W", TextCompare: false) != 0) ? Conversions.ToDecimal(Strings.Format(decimal.Divide(num6, 2m), "#,###.00")) : num6);
				object left = dataRow["type_schedule"];
				if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(left, "M", TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, "S", TextCompare: false))))
				{
					array[0] = Conversions.ToInteger(dataRow["first_day"]);
					array[1] = Conversions.ToInteger(dataRow["second_day"]);
					num4 = ((!Operators.ConditionalCompareObjectEqual(dataRow["type_schedule"], "M", TextCompare: false)) ? 1 : 0);
					int num11 = num4;
					for (int j = 0; j <= num11; j++)
					{
						DateTime dateTime;
						if (Operators.CompareString(companyPeriodSchedule, "R", TextCompare: false) == 0)
						{
							dateTime = new DateTime(datSetBegin.Year, datSetBegin.Month, array[j]);
						}
						else if (array[j] < datSetBegin.Day)
						{
							dateTime = datSetBegin.AddMonths(1);
							dateTime = new DateTime(dateTime.Year, dateTime.Month, array[j]);
						}
						else
						{
							dateTime = new DateTime(datSetBegin.Year, datSetBegin.Month, array[j]);
						}
						flag = (Operators.ConditionalCompareObjectGreaterEqual(dateTime, dataRow["start_deduction"], TextCompare: false) ? true : false);
						num8 = CheckEmployed(dateTime, intEmployeeCode);
						if ((num8 == 1) & flag)
						{
							if (CheckFailPayslip(dateTime, dateTime, intEmployeeCode) != 1)
							{
								continue;
							}
							sqlCommand.Parameters.Clear();
							sqlCommand.CommandText = "INSERT INTO Payroll_Loan (ref_code, date_day, loan_type, form_no, amount) VALUES (@ref_code, @date_day, @loan_type, @form_no, @amount)";
							sqlCommand.Parameters.AddWithValue("@ref_code", intPayrollRefNo);
							sqlCommand.Parameters.AddWithValue("@date_day", Strings.Format(dateTime, "MM/dd/yyyy"));
							sqlCommand.Parameters.AddWithValue("@loan_type", RuntimeHelpers.GetObjectValue(dataRow["loan_type"]));
							sqlCommand.Parameters.AddWithValue("@form_no", RuntimeHelpers.GetObjectValue(dataRow["form_no"]));
							if (Operators.CompareString(text, "W", TextCompare: false) == 0)
							{
								if (Operators.ConditionalCompareObjectGreater(Operators.SubtractObject(Operators.SubtractObject(dataRow["payable"], num), dataRow["amortization"]), 0, TextCompare: false))
								{
									num10 = Conversions.ToDecimal(dataRow["amortization"]);
									num = decimal.Add(num, num10);
									sqlCommand.Parameters.AddWithValue("@amount", num10);
								}
								else
								{
									num10 = Conversions.ToDecimal(Operators.SubtractObject(dataRow["payable"], num));
									num = decimal.Add(num, num10);
									sqlCommand.Parameters.AddWithValue("@amount", num10);
								}
							}
							else if (Operators.ConditionalCompareObjectGreaterEqual(Operators.SubtractObject(Operators.SubtractObject(dataRow["payable"], num), num5), 0, TextCompare: false))
							{
								num10 = num5;
								num = decimal.Add(num, num10);
								num7 = decimal.Add(num7, num10);
								if (decimal.Compare(decimal.Subtract(num6, num7), num5) != 0)
								{
									num5 = decimal.Subtract(num6, num7);
								}
								sqlCommand.Parameters.AddWithValue("@amount", num10);
							}
							else
							{
								num10 = Conversions.ToDecimal(Operators.SubtractObject(dataRow["payable"], num));
								num = decimal.Add(num, num10);
								num7 = decimal.Add(num7, num10);
								if (decimal.Compare(decimal.Subtract(num6, num7), num5) != 0)
								{
									num5 = decimal.Subtract(num6, num7);
								}
								sqlCommand.Parameters.AddWithValue("@amount", num10);
							}
							if (decimal.Compare(num10, 0m) > 0)
							{
								sqlCommand.ExecuteNonQuery();
								object left2 = dataRow["loan_type"];
								if (Operators.ConditionalCompareObjectEqual(left2, "C", TextCompare: false))
								{
									sqlCommand.CommandText = "UPDATE Company_Loan SET amount_paid = amount_paid + @amount FROM Company_Loan WHERE form_no = @form_no";
									sqlCommand.ExecuteNonQuery();
								}
								else if (Operators.ConditionalCompareObjectEqual(left2, "P", TextCompare: false))
								{
									sqlCommand.CommandText = "UPDATE Pagibig_Loan SET amount_paid = amount_paid + @amount FROM Pagibig_Loan WHERE form_no = @form_no";
									sqlCommand.ExecuteNonQuery();
								}
								else if (Operators.ConditionalCompareObjectEqual(left2, "S", TextCompare: false))
								{
									sqlCommand.CommandText = "UPDATE SSS_Loan SET amount_paid = amount_paid + @amount FROM SSS_Loan WHERE form_no = @form_no";
									sqlCommand.ExecuteNonQuery();
								}
							}
						}
						else if (num8 != 1 && Operators.ConditionalCompareObjectGreater(Operators.SubtractObject(dataRow["payable"], num), 0, TextCompare: false) && Operators.ConditionalCompareObjectEqual(dataRow["type_schedule"], "S", TextCompare: false) && j != 0)
						{
							_ = 1;
						}
					}
				}
				else
				{
					if (!Operators.ConditionalCompareObjectEqual(left, "W", TextCompare: false))
					{
						continue;
					}
					num2 = Conversions.ToInteger(dataRow["day_week"]);
					num3 = unchecked((int)datSetBegin.DayOfWeek);
					DateTime dateTime;
					if (num2 == num3)
					{
						dateTime = datSetBegin;
					}
					else
					{
						dateTime = ((num2 <= num3) ? datSetBegin.AddDays(-(num3 - num2)).AddDays(7.0) : datSetBegin.AddDays(num2 - num3));
					}
					if (DateTime.Compare(dateTime, datSetEnd) > 0)
					{
						continue;
					}
					num9 = 0;
					do
					{
						flag = (Operators.ConditionalCompareObjectGreaterEqual(dateTime, dataRow["start_deduction"], TextCompare: false) ? true : false);
						if (((CheckEmployed(dateTime, intEmployeeCode) == 1) & flag) && CheckFailPayslip(dateTime, dateTime, intEmployeeCode) == 1)
						{
							sqlCommand.Parameters.Clear();
							sqlCommand.CommandText = "INSERT INTO Payroll_Loan (ref_code, date_day, loan_type, form_no, amount) VALUES (@ref_code, @date_day, @loan_type, @form_no, @amount)";
							sqlCommand.Parameters.AddWithValue("@ref_code", intPayrollRefNo);
							sqlCommand.Parameters.AddWithValue("@date_day", Strings.Format(dateTime, "MM/dd/yyyy"));
							sqlCommand.Parameters.AddWithValue("@loan_type", RuntimeHelpers.GetObjectValue(dataRow["loan_type"]));
							sqlCommand.Parameters.AddWithValue("@form_no", RuntimeHelpers.GetObjectValue(dataRow["form_no"]));
							if (Operators.ConditionalCompareObjectGreaterEqual(Operators.SubtractObject(Operators.SubtractObject(dataRow["payable"], num), dataRow["amortization"]), 0, TextCompare: false))
							{
								num10 = Conversions.ToDecimal(dataRow["amortization"]);
								num = decimal.Add(num, num10);
								sqlCommand.Parameters.AddWithValue("@amount", num10);
							}
							else
							{
								num10 = Conversions.ToDecimal(Operators.SubtractObject(dataRow["payable"], num));
								num = decimal.Add(num, num10);
								sqlCommand.Parameters.AddWithValue("@amount", num10);
							}
							if (decimal.Compare(num10, 0m) > 0)
							{
								sqlCommand.ExecuteNonQuery();
								object left3 = dataRow["loan_type"];
								if (Operators.ConditionalCompareObjectEqual(left3, "C", TextCompare: false))
								{
									sqlCommand.CommandText = "UPDATE Company_Loan SET amount_paid = amount_paid + @amount FROM Company_Loan WHERE form_no = @form_no";
									sqlCommand.ExecuteNonQuery();
								}
								else if (Operators.ConditionalCompareObjectEqual(left3, "P", TextCompare: false))
								{
									sqlCommand.CommandText = "UPDATE Pagibig_Loan SET amount_paid = amount_paid + @amount FROM Pagibig_Loan WHERE form_no = @form_no";
									sqlCommand.ExecuteNonQuery();
								}
								else if (Operators.ConditionalCompareObjectEqual(left3, "S", TextCompare: false))
								{
									sqlCommand.CommandText = "UPDATE SSS_Loan SET amount_paid = amount_paid + @amount FROM SSS_Loan FROM Payroll_Loan WHERE form_no = @form_no";
									sqlCommand.ExecuteNonQuery();
								}
							}
							num9++;
						}
						dateTime = dateTime.AddDays(7.0);
					}
					while (!Operators.ConditionalCompareObjectLessEqual(Operators.SubtractObject(dataRow["payable"], num), 0, TextCompare: false) && !Conversions.ToBoolean(Operators.AndObject(Operators.OrObject(Operators.CompareObjectEqual(dataRow["loan_type"], "P", TextCompare: false), Operators.CompareObjectEqual(dataRow["loan_type"], "S", TextCompare: false)), num9 == 4)) && DateTime.Compare(dateTime, datSetEnd) <= 0);
				}
			}
		}
	}

	private void ClearPanel()
	{
		lblDeMinimisBenefit.Visible = false;
		lblAdjustment.Visible = false;
		lblOtherBenefit.Visible = false;
		lblOtherForm.Visible = false;
		lblHiddenBenefit.Visible = false;
		cmbDeMinimisBenefit.Visible = false;
		cmbAdjustment.Visible = false;
		cmbOtherBenefit.Visible = false;
		cmbOtherForm.Visible = false;
		cmbHiddenBenefit.Visible = false;
	}

	private void ClearPanelOther()
	{
		btnOnProcess.BackColor = Color.FromArgb(192, 255, 192);
		btnOnProcess.ForeColor = Color.Black;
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

	private int CheckPayroll(double dblEmployeeCode, ref int intPayrollRefNo, DateTime datEntryDate, string strItemType, int intItemCode, ref bool blnExistData)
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
			if (Operators.CompareString(strOUType, "O", TextCompare: false) == 0)
			{
				switch (strItemType)
				{
				case "D":
					sqlCommand.CommandText = "SELECT ref_code FROM Payroll_DeMinimis_Benefit WHERE ref_code = " + Conversions.ToString(intPayrollRefNo) + " AND date_day = '" + Strings.Format(datEntryDate, "MM/dd/yyyy") + "' AND benefit_code = " + Conversions.ToString(intItemCode);
					break;
				case "A":
					sqlCommand.CommandText = "SELECT ref_code FROM Payroll_Adjustment WHERE ref_code = " + Conversions.ToString(intPayrollRefNo) + " AND date_day = '" + Strings.Format(datEntryDate, "MM/dd/yyyy") + "' AND adjustment_code = " + Conversions.ToString(intItemCode);
					break;
				case "O":
					sqlCommand.CommandText = "SELECT ref_code FROM Payroll_Other_Benefit WHERE ref_code = " + Conversions.ToString(intPayrollRefNo) + " AND date_day = '" + Strings.Format(datEntryDate, "MM/dd/yyyy") + "' AND benefit_code = " + Conversions.ToString(intItemCode);
					break;
				case "F":
					sqlCommand.CommandText = "SELECT ref_code FROM Payroll_Other_Form_Compensation WHERE ref_code = " + Conversions.ToString(intPayrollRefNo) + " AND date_day = '" + Strings.Format(datEntryDate, "MM/dd/yyyy") + "' AND other_form_compensation_code = " + Conversions.ToString(intItemCode);
					break;
				case "H":
					sqlCommand.CommandText = "SELECT ref_code FROM Payroll_Hidden_Benefit WHERE ref_code = " + Conversions.ToString(intPayrollRefNo) + " AND date_day = '" + Strings.Format(datEntryDate, "MM/dd/yyyy") + "' AND benefit_code = " + Conversions.ToString(intItemCode);
					break;
				}
			}
			else
			{
				switch (strItemType)
				{
				case "D":
					sqlCommand.CommandText = "SELECT ref_code FROM Off_Payroll_DeMinimis_Benefit WHERE ref_code = " + Conversions.ToString(intPayrollRefNo) + " AND date_day = '" + Strings.Format(datEntryDate, "MM/dd/yyyy") + "' AND benefit_code = " + Conversions.ToString(intItemCode);
					break;
				case "A":
					sqlCommand.CommandText = "SELECT ref_code FROM Off_Payroll_Adjustment WHERE ref_code = " + Conversions.ToString(intPayrollRefNo) + " AND date_day = '" + Strings.Format(datEntryDate, "MM/dd/yyyy") + "' AND adjustment_code = " + Conversions.ToString(intItemCode);
					break;
				case "O":
					sqlCommand.CommandText = "SELECT ref_code FROM Off_Payroll_Other_Benefit WHERE ref_code = " + Conversions.ToString(intPayrollRefNo) + " AND date_day = '" + Strings.Format(datEntryDate, "MM/dd/yyyy") + "' AND benefit_code = " + Conversions.ToString(intItemCode);
					break;
				case "F":
					sqlCommand.CommandText = "SELECT ref_code FROM Off_Payroll_Other_Form_Compensation WHERE ref_code = " + Conversions.ToString(intPayrollRefNo) + " AND date_day = '" + Strings.Format(datEntryDate, "MM/dd/yyyy") + "' AND other_form_compensation_code = " + Conversions.ToString(intItemCode);
					break;
				case "H":
					sqlCommand.CommandText = "SELECT ref_code FROM Off_Payroll_Hidden_Benefit WHERE ref_code = " + Conversions.ToString(intPayrollRefNo) + " AND date_day = '" + Strings.Format(datEntryDate, "MM/dd/yyyy") + "' AND benefit_code = " + Conversions.ToString(intItemCode);
					break;
				}
			}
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
		}
		else
		{
			blnExistData = false;
		}
		sqlConnection.Close();
		return num;
	}

	private int CheckPayrollTransaction(double dblEmployeeCode, ref int intPayrollRefNo, DateTime datEntryDate, string strItemType, int intItemCode, ref bool blnExistData, ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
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
			string left2 = strOUType;
			if (Operators.CompareString(left2, "O", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left2, "U", TextCompare: false) == 0)
				{
					switch (strItemType)
					{
					case "D":
						sqlCommand.CommandText = "SELECT ref_code FROM Off_Payroll_DeMinimis_Benefit WHERE ref_code = " + Conversions.ToString(intPayrollRefNo) + " AND date_day = '" + Strings.Format(datEntryDate, "MM/dd/yyyy") + "' AND benefit_code = " + Conversions.ToString(intItemCode);
						break;
					case "A":
						sqlCommand.CommandText = "SELECT ref_code FROM Off_Payroll_Adjustment WHERE ref_code = " + Conversions.ToString(intPayrollRefNo) + " AND date_day = '" + Strings.Format(datEntryDate, "MM/dd/yyyy") + "' AND adjustment_code = " + Conversions.ToString(intItemCode);
						break;
					case "O":
						sqlCommand.CommandText = "SELECT ref_code FROM Off_Payroll_Other_Benefit WHERE ref_code = " + Conversions.ToString(intPayrollRefNo) + " AND date_day = '" + Strings.Format(datEntryDate, "MM/dd/yyyy") + "' AND benefit_code = " + Conversions.ToString(intItemCode);
						break;
					case "F":
						sqlCommand.CommandText = "SELECT ref_code FROM Off_Payroll_Other_Form_Compensation WHERE ref_code = " + Conversions.ToString(intPayrollRefNo) + " AND date_day = '" + Strings.Format(datEntryDate, "MM/dd/yyyy") + "' AND other_form_compensation_code = " + Conversions.ToString(intItemCode);
						break;
					case "H":
						sqlCommand.CommandText = "SELECT ref_code FROM Off_Payroll_Hidden_Benefit WHERE ref_code = " + Conversions.ToString(intPayrollRefNo) + " AND date_day = '" + Strings.Format(datEntryDate, "MM/dd/yyyy") + "' AND benefit_code = " + Conversions.ToString(intItemCode);
						break;
					}
				}
			}
			else
			{
				switch (strItemType)
				{
				case "D":
					sqlCommand.CommandText = "SELECT ref_code FROM Payroll_DeMinimis_Benefit WHERE ref_code = " + Conversions.ToString(intPayrollRefNo) + " AND date_day = '" + Strings.Format(datEntryDate, "MM/dd/yyyy") + "' AND benefit_code = " + Conversions.ToString(intItemCode);
					break;
				case "A":
					sqlCommand.CommandText = "SELECT ref_code FROM Payroll_Adjustment WHERE ref_code = " + Conversions.ToString(intPayrollRefNo) + " AND date_day = '" + Strings.Format(datEntryDate, "MM/dd/yyyy") + "' AND adjustment_code = " + Conversions.ToString(intItemCode);
					break;
				case "O":
					sqlCommand.CommandText = "SELECT ref_code FROM Payroll_Other_Benefit WHERE ref_code = " + Conversions.ToString(intPayrollRefNo) + " AND date_day = '" + Strings.Format(datEntryDate, "MM/dd/yyyy") + "' AND benefit_code = " + Conversions.ToString(intItemCode);
					break;
				case "F":
					sqlCommand.CommandText = "SELECT ref_code FROM Payroll_Other_Form_Compensation WHERE ref_code = " + Conversions.ToString(intPayrollRefNo) + " AND date_day = '" + Strings.Format(datEntryDate, "MM/dd/yyyy") + "' AND other_form_compensation_code = " + Conversions.ToString(intItemCode);
					break;
				case "H":
					sqlCommand.CommandText = "SELECT ref_code FROM Payroll_Hidden_Benefit WHERE ref_code = " + Conversions.ToString(intPayrollRefNo) + " AND date_day = '" + Strings.Format(datEntryDate, "MM/dd/yyyy") + "' AND benefit_code = " + Conversions.ToString(intItemCode);
					break;
				}
			}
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
		sqlCommand.CommandText = "SELECT ref_code FROM Batch_Adjustment WHERE employee_code = " + Conversions.ToString(intGridEmployeeCode) + " AND [date] = '" + Strings.Format(datGridEntryDate, "MM/dd/yyyy") + "' AND item_type = '" + strGridItemType + "' AND item_code = " + Conversions.ToString(intGridItemCode) + " AND state = 'O'";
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
		DataColumn[] array = new DataColumn[4];
		myDAGrid = new SqlDataAdapter("SELECT code AS employee_code, RTRIM(RTRIM(Employee.last_name) + ', ' + RTRIM(Employee.first_name) + ' ' + RTRIM(Employee.middle_name) + ' ' + RTRIM(Employee.suffix)) AS employee_name, '01/01/1900' AS [date], '' AS item_type, '' AS item_type_name, 0 AS item_code, '' AS item_name, '' AS included, '' AS remark, 0.0 AS amount FROM Employee WHERE code = 0 ", selectConnection);
		myDAGrid.Fill(myDSGrid, "Employee");
		array[0] = myDSGrid.Tables[0].Columns["employee_code"];
		array[1] = myDSGrid.Tables[0].Columns["date"];
		array[2] = myDSGrid.Tables[0].Columns["item_type"];
		array[3] = myDSGrid.Tables[0].Columns["item_code"];
		myDSGrid.Tables[0].PrimaryKey = array;
		grdEmployee.DataSource = myDSGrid;
		RefreshButton();
	}

	private void GridDeleteDone()
	{
		myDoneDSGrid.Clear();
	}

	private void GridFillDone()
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[2];
		myDoneDAGrid = new SqlDataAdapter("SELECT ref_code, employee_code, RTRIM(RTRIM(Employee.last_name) + ', ' + RTRIM(Employee.first_name) + ' ' + RTRIM(Employee.middle_name) + ' ' + RTRIM(Employee.suffix)) AS employee_name, [date], item_type, 'De Minimis Benefit' AS item_type_name, item_code, RTRIM(Benefit.name) AS item_name, RTRIM(included) AS included, RTRIM(remark) AS remark, amount FROM Employee INNER JOIN Batch_Adjustment ON Employee.code = Batch_Adjustment.employee_code INNER JOIN Benefit ON Batch_Adjustment.item_code = Benefit.code AND Batch_Adjustment.item_type = Benefit.type WHERE Benefit.type = 'D' AND [date] BETWEEN '" + Strings.Format(datSetBegin, "MM/dd/yyyy") + "' AND '" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' AND state = 'D' UNION SELECT ref_code, employee_code, RTRIM(RTRIM(Employee.last_name) + ', ' + RTRIM(Employee.first_name) + ' ' + RTRIM(Employee.middle_name) + ' ' + RTRIM(Employee.suffix)) AS employee_name, [date], item_type, 'Other Benefit' AS item_type_name, item_code, RTRIM(Benefit.name) AS item_name, RTRIM(included) AS included, RTRIM(remark) AS remark, amount FROM Employee INNER JOIN Batch_Adjustment ON Employee.code = Batch_Adjustment.employee_code INNER JOIN Benefit ON Batch_Adjustment.item_code = Benefit.code AND Batch_Adjustment.item_type = Benefit.type WHERE Benefit.type = 'O' AND [date] BETWEEN '" + Strings.Format(datSetBegin, "MM/dd/yyyy") + "' AND '" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' AND state = 'D' UNION SELECT ref_code, employee_code, RTRIM(RTRIM(Employee.last_name) + ', ' + RTRIM(Employee.first_name) + ' ' + RTRIM(Employee.middle_name) + ' ' + RTRIM(Employee.suffix)) AS employee_name, [date], item_type, 'Other Form of Compensation' AS item_type_name, item_code, RTRIM(Other_Form_Compensation.name) AS item_name, RTRIM(remark) AS remark, RTRIM(included) AS included, amount FROM Employee INNER JOIN Batch_Adjustment ON Employee.code = Batch_Adjustment.employee_code INNER JOIN Other_Form_Compensation ON Batch_Adjustment.item_code = Other_Form_Compensation.code WHERE Batch_Adjustment.item_type = 'F' AND [date] BETWEEN '" + Strings.Format(datSetBegin, "MM/dd/yyyy") + "' AND '" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' AND state = 'D' UNION SELECT ref_code, employee_code, RTRIM(RTRIM(Employee.last_name) + ', ' + RTRIM(Employee.first_name) + ' ' + RTRIM(Employee.middle_name) + ' ' + RTRIM(Employee.suffix)) AS employee_name, [date], item_type, 'Adjustment' AS item_type_name, item_code, RTRIM(Adjustment.name) AS item_name, RTRIM(remark) AS remark, RTRIM(included) AS included, amount FROM Employee INNER JOIN Batch_Adjustment ON Employee.code = Batch_Adjustment.employee_code INNER JOIN Adjustment ON Batch_Adjustment.item_code = Adjustment.code WHERE Batch_Adjustment.item_type = 'A' AND [date] BETWEEN '" + Strings.Format(datSetBegin, "MM/dd/yyyy") + "' AND '" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' AND state = 'D' UNION SELECT ref_code, employee_code, RTRIM(RTRIM(Employee.last_name) + ', ' + RTRIM(Employee.first_name) + ' ' + RTRIM(Employee.middle_name) + ' ' + RTRIM(Employee.suffix)) AS employee_name, [date], item_type, 'Management Incentive' AS item_type_name, item_code, RTRIM(Benefit.name) AS item_name, RTRIM(remark) AS remark, RTRIM(included) AS included, amount FROM Employee INNER JOIN Batch_Adjustment ON Employee.code = Batch_Adjustment.employee_code INNER JOIN Benefit ON Batch_Adjustment.item_code = Benefit.code AND Batch_Adjustment.item_type = 'H' WHERE Benefit.type = 'O' AND [date] BETWEEN '" + Strings.Format(datSetBegin, "MM/dd/yyyy") + "' AND '" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' AND state = 'D'", selectConnection);
		myDoneDAGrid.Fill(myDoneDSGrid, "Batch_Adjustment");
		array[0] = myDoneDSGrid.Tables[0].Columns["ref_code"];
		array[1] = myDoneDSGrid.Tables[0].Columns["employee_code"];
		myDoneDSGrid.Tables[0].PrimaryKey = array;
		grdDone.DataSource = myDoneDSGrid;
		RefreshButton();
	}

	private void GridDeleteLoan()
	{
		myLoanDSGrid.Clear();
	}

	private void GridFillLoan(string strSQL)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[2];
		myLoanDAGrid = new SqlDataAdapter(strSQL, selectConnection);
		myLoanDAGrid.Fill(myLoanDSGrid, "Loan");
		array[0] = myLoanDSGrid.Tables[0].Columns["loan_type"];
		array[1] = myLoanDSGrid.Tables[0].Columns["form_no"];
		myLoanDSGrid.Tables[0].PrimaryKey = array;
	}

	private void GridDeleteOnProcess()
	{
		myOnProcessDSGrid.Clear();
	}

	private void GridFillOnProcess()
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[2];
		myOnProcessDAGrid = new SqlDataAdapter("SELECT ref_code, employee_code, RTRIM(RTRIM(Employee.last_name) + ', ' + RTRIM(Employee.first_name) + ' ' + RTRIM(Employee.middle_name) + ' ' + RTRIM(Employee.suffix)) AS employee_name, [date], item_type, 'De Minimis Benefit' AS item_type_name, item_code, RTRIM(Benefit.name) AS item_name, RTRIM(included) AS included, RTRIM(remark) AS remark, amount FROM Employee INNER JOIN Batch_Adjustment ON Employee.code = Batch_Adjustment.employee_code INNER JOIN Benefit ON Batch_Adjustment.item_code = Benefit.code AND Batch_Adjustment.item_type = Benefit.type WHERE Benefit.type = 'D' AND [date] BETWEEN '" + Strings.Format(datSetBegin, "MM/dd/yyyy") + "' AND '" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' AND state = 'O' UNION SELECT ref_code, employee_code, RTRIM(RTRIM(Employee.last_name) + ', ' + RTRIM(Employee.first_name) + ' ' + RTRIM(Employee.middle_name) + ' ' + RTRIM(Employee.suffix)) AS employee_name, [date], item_type, 'Other Benefit' AS item_type_name, item_code, RTRIM(Benefit.name) AS item_name, RTRIM(included) AS included, RTRIM(remark) AS remark, amount FROM Employee INNER JOIN Batch_Adjustment ON Employee.code = Batch_Adjustment.employee_code INNER JOIN Benefit ON Batch_Adjustment.item_code = Benefit.code AND Batch_Adjustment.item_type = Benefit.type WHERE Benefit.type = 'O' AND [date] BETWEEN '" + Strings.Format(datSetBegin, "MM/dd/yyyy") + "' AND '" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' AND state = 'O' UNION SELECT ref_code, employee_code, RTRIM(RTRIM(Employee.last_name) + ', ' + RTRIM(Employee.first_name) + ' ' + RTRIM(Employee.middle_name) + ' ' + RTRIM(Employee.suffix)) AS employee_name, [date], item_type, 'Other Form of Compensation' AS item_type_name, item_code, RTRIM(Other_Form_Compensation.name) AS item_name, RTRIM(included) AS included, RTRIM(remark) AS remark, amount FROM Employee INNER JOIN Batch_Adjustment ON Employee.code = Batch_Adjustment.employee_code INNER JOIN Other_Form_Compensation ON Batch_Adjustment.item_code = Other_Form_Compensation.code WHERE Batch_Adjustment.item_type = 'F' AND [date] BETWEEN '" + Strings.Format(datSetBegin, "MM/dd/yyyy") + "' AND '" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' AND state = 'O' UNION SELECT ref_code, employee_code, RTRIM(RTRIM(Employee.last_name) + ', ' + RTRIM(Employee.first_name) + ' ' + RTRIM(Employee.middle_name) + ' ' + RTRIM(Employee.suffix)) AS employee_name, [date], item_type, 'Adjustment' AS item_type_name, item_code, RTRIM(Adjustment.name) AS item_name, RTRIM(included) AS included, RTRIM(remark) AS remark, amount FROM Employee INNER JOIN Batch_Adjustment ON Employee.code = Batch_Adjustment.employee_code INNER JOIN Adjustment ON Batch_Adjustment.item_code = Adjustment.code WHERE Batch_Adjustment.item_type = 'A' AND [date] BETWEEN '" + Strings.Format(datSetBegin, "MM/dd/yyyy") + "' AND '" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' AND state = 'O' UNION SELECT ref_code, employee_code, RTRIM(RTRIM(Employee.last_name) + ', ' + RTRIM(Employee.first_name) + ' ' + RTRIM(Employee.middle_name) + ' ' + RTRIM(Employee.suffix)) AS employee_name, [date], item_type, 'Management Incentive' AS item_type_name, item_code, RTRIM(Benefit.name) AS item_name, RTRIM(included) AS included, RTRIM(remark) AS remark, amount FROM Employee INNER JOIN Batch_Adjustment ON Employee.code = Batch_Adjustment.employee_code INNER JOIN Benefit ON Batch_Adjustment.item_code = Benefit.code AND Batch_Adjustment.item_type = 'H' WHERE Benefit.type = 'O' AND [date] BETWEEN '" + Strings.Format(datSetBegin, "MM/dd/yyyy") + "' AND '" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' AND state = 'O'", selectConnection);
		myOnProcessDAGrid.Fill(myOnProcessDSGrid, "Batch_Adjustment");
		array[0] = myOnProcessDSGrid.Tables[0].Columns["ref_code"];
		array[1] = myOnProcessDSGrid.Tables[0].Columns["employee_code"];
		myOnProcessDSGrid.Tables[0].PrimaryKey = array;
		grdProcess.DataSource = myOnProcessDSGrid;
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
		myRejectDAGrid = new SqlDataAdapter("SELECT ref_code, employee_code, RTRIM(RTRIM(Employee.last_name) + ', ' + RTRIM(Employee.first_name) + ' ' + RTRIM(Employee.middle_name) + ' ' + RTRIM(Employee.suffix)) AS employee_name, [date], item_type, 'De Minimis Benefit' AS item_type_name, item_code, RTRIM(Benefit.name) AS item_name, RTRIM(included) AS included, RTRIM(remark) AS remark, amount FROM Employee INNER JOIN Batch_Adjustment ON Employee.code = Batch_Adjustment.employee_code INNER JOIN Benefit ON Batch_Adjustment.item_code = Benefit.code AND Batch_Adjustment.item_type = Benefit.type WHERE Benefit.type = 'D' AND [date] BETWEEN '" + Strings.Format(datSetBegin, "MM/dd/yyyy") + "' AND '" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' AND state = 'R' UNION SELECT ref_code, employee_code, RTRIM(RTRIM(Employee.last_name) + ', ' + RTRIM(Employee.first_name) + ' ' + RTRIM(Employee.middle_name) + ' ' + RTRIM(Employee.suffix)) AS employee_name, [date], item_type, 'Other Benefit' AS item_type_name, item_code, RTRIM(Benefit.name) AS item_name, RTRIM(included) AS included, RTRIM(remark) AS remark, amount FROM Employee INNER JOIN Batch_Adjustment ON Employee.code = Batch_Adjustment.employee_code INNER JOIN Benefit ON Batch_Adjustment.item_code = Benefit.code AND Batch_Adjustment.item_type = Benefit.type WHERE Benefit.type = 'O' AND [date] BETWEEN '" + Strings.Format(datSetBegin, "MM/dd/yyyy") + "' AND '" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' AND state = 'R' UNION SELECT ref_code, employee_code, RTRIM(RTRIM(Employee.last_name) + ', ' + RTRIM(Employee.first_name) + ' ' + RTRIM(Employee.middle_name) + ' ' + RTRIM(Employee.suffix)) AS employee_name, [date], item_type, 'Other Form of Compensation' AS item_type_name, item_code, RTRIM(Other_Form_Compensation.name) AS item_name, RTRIM(included) AS included, RTRIM(remark) AS remark, amount FROM Employee INNER JOIN Batch_Adjustment ON Employee.code = Batch_Adjustment.employee_code INNER JOIN Other_Form_Compensation ON Batch_Adjustment.item_code = Other_Form_Compensation.code WHERE Batch_Adjustment.item_type = 'F' AND [date] BETWEEN '" + Strings.Format(datSetBegin, "MM/dd/yyyy") + "' AND '" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' AND state = 'R' UNION SELECT ref_code, employee_code, RTRIM(RTRIM(Employee.last_name) + ', ' + RTRIM(Employee.first_name) + ' ' + RTRIM(Employee.middle_name) + ' ' + RTRIM(Employee.suffix)) AS employee_name, [date], item_type, 'Adjustment' AS item_type_name, item_code, RTRIM(Adjustment.name) AS item_name, RTRIM(included) AS included, RTRIM(remark) AS remark, amount FROM Employee INNER JOIN Batch_Adjustment ON Employee.code = Batch_Adjustment.employee_code INNER JOIN Adjustment ON Batch_Adjustment.item_code = Adjustment.code WHERE Batch_Adjustment.item_type = 'A' AND [date] BETWEEN '" + Strings.Format(datSetBegin, "MM/dd/yyyy") + "' AND '" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' AND state = 'R' UNION SELECT ref_code, employee_code, RTRIM(RTRIM(Employee.last_name) + ', ' + RTRIM(Employee.first_name) + ' ' + RTRIM(Employee.middle_name) + ' ' + RTRIM(Employee.suffix)) AS employee_name, [date], item_type, 'Management Incentive' AS item_type_name, item_code, RTRIM(Benefit.name) AS item_name, RTRIM(included) AS included, RTRIM(remark) AS remark, amount FROM Employee INNER JOIN Batch_Adjustment ON Employee.code = Batch_Adjustment.employee_code INNER JOIN Benefit ON Batch_Adjustment.item_code = Benefit.code AND Batch_Adjustment.item_type = 'H' WHERE Benefit.type = 'O' AND [date] BETWEEN '" + Strings.Format(datSetBegin, "MM/dd/yyyy") + "' AND '" + Strings.Format(datSetEnd, "MM/dd/yyyy") + "' AND state = 'R'", selectConnection);
		myRejectDAGrid.Fill(myRejectDSGrid, "Batch_Adjustment");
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
		string text3 = "";
		int num = 0;
		int value = 0;
		int num2 = 0;
		string text4 = "";
		string text5 = "";
		int num3 = 0;
		string text6 = "";
		string text7 = "";
		string text8 = "";
		decimal num4 = 0m;
		string text9 = "";
		decimal decEEMR = 0m;
		decimal decSalary = 0m;
		bool blnExistData = false;
		string text10 = "";
		blnPass = true;
		if (!blnPass || modMessages.AddMessage() != 1)
		{
			return;
		}
		Enabled = false;
		myConnection.Open();
		sqlCommand.Connection = myConnection;
		GetAdvanceContribution();
		text10 = "SELECT 'C' AS loan_type, form_no, 'Company Loan - ' + CONVERT(varchar(30), form_no, 0) AS detail, amount_loan, amount_loan - amount_paid AS payable, amortization, start_deduction, type_schedule, first_day, second_day, day_week, value_amount, employee_code FROM Company_Loan WHERE status = 1 AND amount_loan - amount_paid > 0 AND start_deduction <= '" + Conversions.ToString(datSetEnd) + "' UNION  SELECT 'P' AS loan_type, form_no, 'Pagibig Loan - ' + CONVERT(varchar(30), form_no, 0) AS detail, amount_loan + interest AS amount_loan, amount_loan + interest - amount_paid AS payable, amortization, start_deduction, type_schedule, first_day, second_day, day_week, value_amount, employee_code FROM Pagibig_Loan WHERE status = 1 AND amount_loan + interest - amount_paid > 0 AND start_deduction <= '" + Conversions.ToString(datSetEnd) + "' UNION  SELECT 'S' AS loan_type, form_no, 'SSS Loan - ' + CONVERT(varchar(30), form_no, 0) AS detail, amount_loan + interest AS amount_loan, amount_loan + interest - amount_paid AS payable, amortization, start_deduction, type_schedule, first_day, second_day, day_week, value_amount, employee_code FROM SSS_Loan WHERE status = 1 AND amount_loan + interest - amount_paid > 0 AND start_deduction <= '" + Conversions.ToString(datSetEnd) + "'";
		GridDeleteLoan();
		GridFillLoan(text10);
		SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
		num = 0;
		checked
		{
			int num5 = grdEmployee.RowCount - 1;
			for (int i = 0; i <= num5; i++)
			{
				blnPass = true;
				bool flag = false;
				num2 = Conversions.ToInteger(grdEmployee[0, i].Value);
				text4 = Strings.Trim(Conversions.ToString(grdEmployee[1, i].Value));
				DateTime dateTime = Conversions.ToDate(grdEmployee[2, i].Value);
				text5 = Conversions.ToString(grdEmployee[3, i].Value);
				num3 = Conversions.ToInteger(grdEmployee[5, i].Value);
				text6 = Strings.Trim(Conversions.ToString(grdEmployee[6, i].Value));
				text7 = Strings.Trim(Conversions.ToString(grdEmployee[7, i].Value));
				text8 = Strings.Trim(Conversions.ToString(grdEmployee[8, i].Value));
				num4 = Conversions.ToDecimal(grdEmployee[9, i].Value);
				if (CheckEmployed(dateTime, num2) == 0)
				{
					text3 = ((Operators.CompareString(text3, "", TextCompare: false) != 0) ? (text3 + text4 + " is not employed on " + Conversions.ToString(dateTime) + "\n") : (text4 + " is not employed on " + Conversions.ToString(dateTime) + "\n"));
					blnPass = false;
				}
				if (CheckFailPayslip(dateTime, dateTime, num2) == 0)
				{
					text3 = ((Operators.CompareString(text3, "", TextCompare: false) != 0) ? (text3 + text4 + " has a payslip [" + Conversions.ToString(dateTime) + "]\n") : (text4 + " has a payslip [" + Conversions.ToString(dateTime) + "]\n"));
					blnPass = false;
				}
				flag = CheckPayrollTransaction(num2, ref intPayrollRefNo, dateTime, text5, num3, ref blnExistData, ref myConnection, ref mySQLTransaction) != 0;
				sqlCommand.CommandText = "SELECT ref_code FROM Batch_Adjustment WHERE employee_code = " + Conversions.ToString(num2) + " AND [date] = '" + Strings.Format(dateTime, "MM/dd/yyyy") + "' AND item_type = '" + text5 + "' AND item_code = " + Conversions.ToString(num3) + " AND state = 'O'";
				SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					blnPass = false;
				}
				sqlDataReader.Close();
				if (blnPass)
				{
					if (!flag)
					{
						modFunctions.GetEmployeeCurrentSalary(num2, datSetEnd, ref text9, ref decEEMR, ref decSalary);
						sqlCommand.Parameters.Clear();
						if (Operators.CompareString(strOUType, "O", TextCompare: false) == 0)
						{
							sqlCommand.CommandText = "INSERT INTO Payroll (employee_code, from_date, end_date, period_month, period_year, first_half, second_half, compute_pagibig, compute_philhealth, compute_sss, compute_tax, employer_pay, encoded_by) VALUES (@employee_code, @from_date, @end_date, @period_month, @period_year, @first_half, @second_half, @compute_pagibig, @compute_philhealth, @compute_sss, @compute_tax, @employer_pay, @encoded_by); SELECT SCOPE_IDENTITY()";
						}
						else
						{
							sqlCommand.CommandText = "INSERT INTO Off_Payroll (employee_code, from_date, end_date, period_month, period_year, first_half, second_half, compute_pagibig, compute_philhealth, compute_sss, compute_tax, encoded_by) VALUES (@employee_code, @from_date, @end_date, @period_month, @period_year, @first_half, @second_half, @compute_pagibig, @compute_philhealth, @compute_sss, @compute_tax, @encoded_by); SELECT SCOPE_IDENTITY()";
						}
						sqlCommand.Parameters.AddWithValue("@employee_code", num2);
						sqlCommand.Parameters.AddWithValue("@from_date", datSetBegin);
						sqlCommand.Parameters.AddWithValue("@end_date", datSetEnd);
						sqlCommand.Parameters.AddWithValue("@period_month", intGlobeTaxPeriodMonth);
						sqlCommand.Parameters.AddWithValue("@period_year", intGlobeTaxPeriodYear);
						sqlCommand.Parameters.AddWithValue("@first_half", intGlobeFirstHalfDay);
						sqlCommand.Parameters.AddWithValue("@second_half", intGlobeSecondHalfDay);
						sqlCommand.Parameters.AddWithValue("@compute_pagibig", "Y");
						sqlCommand.Parameters.AddWithValue("@compute_philhealth", "Y");
						sqlCommand.Parameters.AddWithValue("@compute_sss", "Y");
						sqlCommand.Parameters.AddWithValue("@compute_tax", "Y");
						sqlCommand.Parameters.AddWithValue("@employer_pay", "N");
						sqlCommand.Parameters.AddWithValue("@encoded_by", Conversions.ToInteger(modVariable.strShareCurrentEmployee));
						sqlCommand.ExecuteNonQuery();
						flag = CheckPayrollTransaction(num2, ref intPayrollRefNo, dateTime, text5, num3, ref blnExistData, ref myConnection, ref mySQLTransaction) != 0;
						modFunctions.AddProcess("Transaction - Payroll", 1, new decimal(value), ref myConnection, ref mySQLTransaction);
						if (Operators.CompareString(strOUType, "O", TextCompare: false) == 0)
						{
							AutomaticLoadAdvanceContribution(intPayrollRefNo, num2, decSalary, text9, decEEMR, ref myConnection, ref mySQLTransaction);
							AutomaticLoadLoan(intPayrollRefNo, num2, ref myConnection, ref mySQLTransaction);
						}
					}
					sqlCommand.Parameters.Clear();
					if (!flag)
					{
						sqlCommand.CommandText = "INSERT INTO Batch_Adjustment (employee_code, date, item_type, item_code, included, remark, amount, state, encoded_by) VALUES (@employee_code, @date, @item_type, @item_code, @included, @remark, @amount, @state, @encoded_by); SELECT SCOPE_IDENTITY()";
						sqlCommand.Parameters.AddWithValue("@employee_code", num2);
						sqlCommand.Parameters.AddWithValue("@date", Strings.Format(dateTime, "MM/dd/yyyy"));
						sqlCommand.Parameters.AddWithValue("@item_type", text5);
						sqlCommand.Parameters.AddWithValue("@item_code", num3);
						if (Operators.CompareString(text7, "Yes", TextCompare: false) != 0)
						{
							if (Operators.CompareString(text7, "No", TextCompare: false) == 0)
							{
								sqlCommand.Parameters.AddWithValue("@included", "N");
							}
						}
						else
						{
							sqlCommand.Parameters.AddWithValue("@included", "Y");
						}
						sqlCommand.Parameters.AddWithValue("@remark", text8);
						sqlCommand.Parameters.AddWithValue("@amount", num4);
						if (flag)
						{
							sqlCommand.Parameters.AddWithValue("@state", "D");
						}
						else
						{
							sqlCommand.Parameters.AddWithValue("@state", "O");
						}
						sqlCommand.Parameters.AddWithValue("@encoded_by", modVariable.strShareCurrentEmployee);
						text = Conversions.ToString(sqlCommand.ExecuteScalar());
						num++;
						modFunctions.AddProcess(strAccessForm, 1, Conversions.ToDecimal(text), ref myConnection, ref mySQLTransaction);
					}
					else if (!blnExistData)
					{
						sqlCommand.CommandText = "INSERT INTO Batch_Adjustment (employee_code, date, item_type, item_code, included, remark, amount, state, encoded_by) VALUES (@employee_code, @date, @item_type, @item_code, @included, @remark, @amount, @state, @encoded_by); SELECT SCOPE_IDENTITY()";
						sqlCommand.Parameters.AddWithValue("@employee_code", num2);
						sqlCommand.Parameters.AddWithValue("@date", Strings.Format(dateTime, "MM/dd/yyyy"));
						sqlCommand.Parameters.AddWithValue("@item_type", text5);
						sqlCommand.Parameters.AddWithValue("@item_code", num3);
						if (Operators.CompareString(text7, "Yes", TextCompare: false) != 0)
						{
							if (Operators.CompareString(text7, "No", TextCompare: false) == 0)
							{
								sqlCommand.Parameters.AddWithValue("@included", "N");
							}
						}
						else
						{
							sqlCommand.Parameters.AddWithValue("@included", "Y");
						}
						sqlCommand.Parameters.AddWithValue("@remark", text8);
						sqlCommand.Parameters.AddWithValue("@amount", num4);
						sqlCommand.Parameters.AddWithValue("@state", "D");
						sqlCommand.Parameters.AddWithValue("@encoded_by", modVariable.strShareCurrentEmployee);
						text = Conversions.ToString(sqlCommand.ExecuteScalar());
						num++;
						modFunctions.AddProcess(strAccessForm, 1, Conversions.ToDecimal(text), ref myConnection, ref mySQLTransaction);
						sqlCommand.Parameters.AddWithValue("@ref_code", intPayrollRefNo);
						sqlCommand.Parameters.AddWithValue("@date_day", Strings.Format(dateTime, "MM/dd/yyyy"));
						string left = strOUType;
						if (Operators.CompareString(left, "O", TextCompare: false) != 0)
						{
							if (Operators.CompareString(left, "U", TextCompare: false) == 0)
							{
								text2 = "Off_";
							}
						}
						else
						{
							text2 = "";
						}
						switch (text5)
						{
						case "D":
							sqlCommand.CommandText = "INSERT INTO " + text2 + "Payroll_DeMinimis_Benefit (ref_code, date_day, benefit_code, pay_period, remark, amount) VALUES (@ref_code, @date_day, @benefit_code, @pay_period, @remark, @amount)";
							sqlCommand.Parameters.AddWithValue("@pay_period", "");
							sqlCommand.Parameters.AddWithValue("@benefit_code", num3);
							break;
						case "A":
							sqlCommand.CommandText = "INSERT INTO " + text2 + "Payroll_Adjustment (ref_code, date_day, adjustment_code, remark, amount) VALUES (@ref_code, @date_day, @adjustment_code, @remark, @amount)";
							sqlCommand.Parameters.AddWithValue("@adjustment_code", num3);
							break;
						case "O":
							sqlCommand.CommandText = "INSERT INTO " + text2 + "Payroll_Other_Benefit (ref_code, date_day, benefit_code, remark, amount) VALUES (@ref_code, @date_day, @benefit_code, @remark, @amount)";
							sqlCommand.Parameters.AddWithValue("@benefit_code", num3);
							break;
						case "F":
							sqlCommand.CommandText = "INSERT INTO " + text2 + "Payroll_Other_Form_Compensation (ref_code, date_day, other_form_compensation_code, remark, amount) VALUES (@ref_code, @date_day, @other_form_compensation_code, @remark, @amount)";
							sqlCommand.Parameters.AddWithValue("@other_form_compensation_code", num3);
							break;
						case "H":
							if (Operators.CompareString(strOUType, "O", TextCompare: false) == 0)
							{
								sqlCommand.CommandText = "INSERT INTO Payroll_Hidden_Benefit (ref_code, date_day, benefit_code, included, remark, amount) VALUES (@ref_code, @date_day, @benefit_code, @included, @remark, @amount)";
								sqlCommand.Parameters.AddWithValue("@benefit_code", num3);
							}
							else
							{
								sqlCommand.CommandText = "INSERT INTO Off_Payroll_Hidden_Benefit (ref_code, date_day, benefit_code, remark, amount) VALUES (@ref_code, @date_day, @benefit_code, @remark, @amount)";
								sqlCommand.Parameters.AddWithValue("@benefit_code", num3);
							}
							break;
						}
						sqlCommand.ExecuteNonQuery();
					}
					else
					{
						text3 = ((Operators.CompareString(text3, "", TextCompare: false) != 0) ? (text3 + text4 + ": [" + text6 + ", " + Strings.Format(dateTime, "MM/dd/yyyy") + "] has already a data.\n") : (text4 + ": [" + text6 + ", " + Strings.Format(dateTime, "MM/dd/yyyy") + "] has already a data.\n"));
					}
				}
				else
				{
					text3 = ((Operators.CompareString(text3, "", TextCompare: false) != 0) ? (text3 + text4 + ": [" + text6 + ", " + Strings.Format(dateTime, "MM/dd/yyyy") + "] has ON PROCESS data.\n") : (text4 + ": [" + text6 + ", " + Strings.Format(dateTime, "MM/dd/yyyy") + "] has a ON PROCESS data.\n"));
				}
			}
			mySQLTransaction.Commit();
			myDSGrid.AcceptChanges();
			myConnection.Close();
			GridDelete();
			GridFill();
			GridDeleteDone();
			GridFillDone();
			GridDeleteOnProcess();
			GridFillOnProcess();
			GridDeleteReject();
			GridFillReject();
			Enabled = true;
			if (Operators.CompareString(text3, "", TextCompare: false) != 0)
			{
				modMessagesReturn.CallMessageLongOK(text3);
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
		object[] array = new object[4];
		string text = "";
		int num = 0;
		string value = "";
		blnPass = true;
		DataTable dataTable = myDSGrid.Tables["Employee"];
		DateTime value2 = dtpDate.Value;
		if (CheckEmployed(value2, Conversions.ToDouble(cmbEmployee.SelectedValue)) == 0)
		{
			modMessages.VariableError("Employee has not been employed on " + Strings.Format(value2, "MM/dd/yyyy") + ".");
			blnPass = false;
		}
		if (CheckFailPayslip(value2, value2, Conversions.ToDouble(cmbEmployee.SelectedValue)) == 0)
		{
			modMessages.VariableError("Employee has already have a payslip.");
			blnPass = false;
		}
		if (cmbEmployee.Items.Count == 0)
		{
			modMessages.BlankError("Employee");
			blnPass = false;
			cmbEmployee.Focus();
		}
		ValidateData();
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		if (blnPass)
		{
			sqlCommand.CommandText = "SELECT * FROM Payroll_Posting WHERE period_year = " + Conversions.ToString(intGlobeTaxPeriodYear) + " AND period_month = " + Conversions.ToString(intGlobeTaxPeriodMonth);
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				modMessages.VariableError("Payroll already been posted");
				blnPass = false;
			}
			sqlDataReader.Close();
		}
		if (blnPass)
		{
			sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject("SELECT * FROM Employee_Status WHERE employee_code = ", cmbEmployee.SelectedValue));
			SqlDataReader sqlDataReader2 = sqlCommand.ExecuteReader();
			if (sqlDataReader2.Read())
			{
				modMessages.FreezeInfo();
				blnPass = false;
			}
			sqlDataReader2.Close();
		}
		sqlConnection.Close();
		if (blnPass)
		{
			switch (cmbType.Text.Trim())
			{
			case "De Minimis Benefit":
				text = "D";
				num = Conversions.ToInteger(cmbDeMinimisBenefit.SelectedValue);
				value = cmbDeMinimisBenefit.Text.Trim();
				break;
			case "Adjustment":
				text = "A";
				array[2] = "A";
				num = Conversions.ToInteger(cmbAdjustment.SelectedValue);
				value = cmbAdjustment.Text.Trim();
				break;
			case "Other Benefit":
				text = "O";
				num = Conversions.ToInteger(cmbOtherBenefit.SelectedValue);
				value = cmbOtherBenefit.Text.Trim();
				break;
			case "Other Form of Compensation":
				text = "F";
				num = Conversions.ToInteger(cmbOtherForm.SelectedValue);
				value = cmbOtherForm.Text.Trim();
				break;
			case "Management Incentive":
				text = "H";
				num = Conversions.ToInteger(cmbHiddenBenefit.SelectedValue);
				value = cmbHiddenBenefit.Text.Trim();
				break;
			}
			array[0] = RuntimeHelpers.GetObjectValue(cmbEmployee.SelectedValue);
			array[1] = Strings.Format(dtpDate.Value, "MM/dd/yyyy");
			array[2] = text;
			array[3] = num;
			DataRow dataRow = dataTable.Rows.Find(array);
			if (dataRow != null)
			{
				modMessages.ItemInError();
				cmbEmployee.Focus();
				return;
			}
			dataRow = dataTable.NewRow();
			dataRow["employee_code"] = RuntimeHelpers.GetObjectValue(cmbEmployee.SelectedValue);
			dataRow["employee_name"] = cmbEmployee.Text.Trim();
			dataRow["date"] = Strings.Format(dtpDate.Value, "MM/dd/yyyy");
			dataRow["item_type"] = text;
			dataRow["item_type_name"] = cmbType.Text.Trim();
			dataRow["item_code"] = num;
			dataRow["item_name"] = value;
			dataRow["included"] = cmbIncluded.Text.Trim();
			dataRow["remark"] = txtRemark.Text.Trim();
			dataRow["amount"] = txtAmount.Text.Trim();
			dataTable.Rows.Add(dataRow);
			RefreshButton();
			cmbEmployee.Focus();
		}
	}

	public override void RecordOut()
	{
		object[] array = new object[4];
		DataTable dataTable = myDSGrid.Tables["Employee"];
		array[0] = RuntimeHelpers.GetObjectValue(grdEmployee[0, grdEmployee.CurrentCell.RowIndex].Value);
		array[1] = RuntimeHelpers.GetObjectValue(grdEmployee[2, grdEmployee.CurrentCell.RowIndex].Value);
		array[2] = RuntimeHelpers.GetObjectValue(grdEmployee[3, grdEmployee.CurrentCell.RowIndex].Value);
		array[3] = RuntimeHelpers.GetObjectValue(grdEmployee[5, grdEmployee.CurrentCell.RowIndex].Value);
		cmbEmployee.SelectedValue = RuntimeHelpers.GetObjectValue(grdEmployee[0, grdEmployee.CurrentCell.RowIndex].Value);
		dtpDate.Value = Conversions.ToDate(grdEmployee[2, grdEmployee.CurrentCell.RowIndex].Value);
		object value = grdEmployee[3, grdEmployee.CurrentCell.RowIndex].Value;
		if (Operators.ConditionalCompareObjectEqual(value, "D", TextCompare: false))
		{
			cmbType.Text = "De Minimis Benefit";
			cmbDeMinimisBenefit.SelectedValue = RuntimeHelpers.GetObjectValue(grdEmployee[5, grdEmployee.CurrentCell.RowIndex].Value);
		}
		else if (Operators.ConditionalCompareObjectEqual(value, "A", TextCompare: false))
		{
			cmbType.Text = "Adjustment";
			cmbAdjustment.SelectedValue = RuntimeHelpers.GetObjectValue(grdEmployee[5, grdEmployee.CurrentCell.RowIndex].Value);
		}
		else if (Operators.ConditionalCompareObjectEqual(value, "O", TextCompare: false))
		{
			cmbType.Text = "Other Benefit";
			cmbOtherBenefit.SelectedValue = RuntimeHelpers.GetObjectValue(grdEmployee[5, grdEmployee.CurrentCell.RowIndex].Value);
		}
		else if (Operators.ConditionalCompareObjectEqual(value, "F", TextCompare: false))
		{
			cmbType.Text = "Other Form of Compensation";
			cmbOtherForm.SelectedValue = RuntimeHelpers.GetObjectValue(grdEmployee[5, grdEmployee.CurrentCell.RowIndex].Value);
		}
		else if (Operators.ConditionalCompareObjectEqual(value, "H", TextCompare: false))
		{
			cmbType.Text = "Management Incentive";
			cmbHiddenBenefit.SelectedValue = RuntimeHelpers.GetObjectValue(grdEmployee[5, grdEmployee.CurrentCell.RowIndex].Value);
		}
		if (Operators.ConditionalCompareObjectEqual(grdEmployee[3, grdEmployee.CurrentCell.RowIndex].Value, "H", TextCompare: false))
		{
			cmbIncluded.Text = Conversions.ToString(grdEmployee[7, grdEmployee.CurrentCell.RowIndex].Value);
			txtRemark.Text = Conversions.ToString(grdEmployee[8, grdEmployee.CurrentCell.RowIndex].Value);
			txtAmount.Text = Strings.Format(RuntimeHelpers.GetObjectValue(grdEmployee[9, grdEmployee.CurrentCell.RowIndex].Value), "#,##0.00");
		}
		else
		{
			txtRemark.Text = Conversions.ToString(grdEmployee[7, grdEmployee.CurrentCell.RowIndex].Value);
			txtAmount.Text = Strings.Format(RuntimeHelpers.GetObjectValue(grdEmployee[8, grdEmployee.CurrentCell.RowIndex].Value), "#,##0.00");
		}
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
		txtRemark.Text = Strings.Replace(txtRemark.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtAmount.Text = Strings.Replace(txtAmount.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		switch (cmbType.Text.Trim())
		{
		case "De Minimis Benefit":
		{
			if (cmbDeMinimisBenefit.Items.Count == 0)
			{
				modMessages.BlankError("De Minimis Benefit Item");
				blnPass = false;
				return;
			}
			string strFieldName2 = lblAmount.Text;
			ref bool reference2 = ref blnPass;
			TextBox o = txtAmount;
			modValidation.NotNumber(strFieldName2, ref reference2, ref o, blnRequired: true);
			txtAmount = (ccTextBox)o;
			break;
		}
		case "Adjustment":
			if (cmbAdjustment.Items.Count == 0)
			{
				modMessages.BlankError("Adjustment Item");
				blnPass = false;
				return;
			}
			if (Conversions.ToBoolean(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.CompareObjectGreaterEqual(cmbAdjustment.SelectedValue, 11, TextCompare: false), Operators.CompareObjectEqual(cmbAdjustment.SelectedValue, 8, TextCompare: false)), Operators.CompareObjectEqual(cmbAdjustment.SelectedValue, 3, TextCompare: false)), Operators.CompareObjectEqual(cmbAdjustment.SelectedValue, 4, TextCompare: false)), Operators.CompareObjectEqual(cmbAdjustment.SelectedValue, 6, TextCompare: false)), Operators.CompareObjectEqual(cmbAdjustment.SelectedValue, 7, TextCompare: false))))
			{
				string strFieldName5 = lblAmount.Text;
				ref bool reference5 = ref blnPass;
				TextBox o = txtAmount;
				modValidation.NotNumberNegativeOK(strFieldName5, ref reference5, ref o, blnRequired: true);
				txtAmount = (ccTextBox)o;
			}
			else
			{
				string strFieldName6 = lblAmount.Text;
				ref bool reference6 = ref blnPass;
				TextBox o = txtAmount;
				modValidation.NotNumber(strFieldName6, ref reference6, ref o, blnRequired: true);
				txtAmount = (ccTextBox)o;
			}
			break;
		case "Other Benefit":
		{
			if (cmbOtherBenefit.Items.Count == 0)
			{
				modMessages.BlankError("Other Benefit Item");
				blnPass = false;
				return;
			}
			string strFieldName3 = lblAmount.Text;
			ref bool reference3 = ref blnPass;
			TextBox o = txtAmount;
			modValidation.NotNumber(strFieldName3, ref reference3, ref o, blnRequired: true);
			txtAmount = (ccTextBox)o;
			break;
		}
		case "Other Form of Compensation":
		{
			if (cmbOtherForm.Items.Count == 0)
			{
				modMessages.BlankError("Other Form of Compensation Item");
				blnPass = false;
				return;
			}
			string strFieldName4 = lblAmount.Text;
			ref bool reference4 = ref blnPass;
			TextBox o = txtAmount;
			modValidation.NotNumber(strFieldName4, ref reference4, ref o, blnRequired: true);
			txtAmount = (ccTextBox)o;
			break;
		}
		case "Management Incentive":
		{
			if (cmbHiddenBenefit.Items.Count == 0)
			{
				modMessages.BlankError("Management Incentive Item");
				blnPass = false;
				return;
			}
			string strFieldName = lblAmount.Text;
			ref bool reference = ref blnPass;
			TextBox o = txtAmount;
			modValidation.NotNumber(strFieldName, ref reference, ref o, blnRequired: true);
			txtAmount = (ccTextBox)o;
			break;
		}
		}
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
		grdProcess.Visible = false;
		grdDone.Visible = true;
		grdReject.Visible = false;
	}

	private void btnOnProcess_Click(object sender, EventArgs e)
	{
		ClearPanelOther();
		btnOnProcess.BackColor = Color.FromArgb(109, 118, 136);
		btnOnProcess.ForeColor = Color.White;
		grdProcess.Visible = true;
		grdDone.Visible = false;
		grdReject.Visible = false;
	}

	private void btnReject_Click(object sender, EventArgs e)
	{
		ClearPanelOther();
		btnReject.BackColor = Color.FromArgb(109, 118, 136);
		btnReject.ForeColor = Color.White;
		grdProcess.Visible = false;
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

	private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
	{
		ClearPanel();
		switch (cmbType.Text.Trim())
		{
		case "De Minimis Benefit":
			lblDeMinimisBenefit.Visible = true;
			cmbDeMinimisBenefit.Visible = true;
			lblIncluded.ForeColor = Color.Gray;
			cmbIncluded.Enabled = false;
			cmbIncluded.SelectedIndex = 0;
			break;
		case "Adjustment":
			lblAdjustment.Visible = true;
			cmbAdjustment.Visible = true;
			lblIncluded.ForeColor = Color.Gray;
			cmbIncluded.Enabled = false;
			cmbIncluded.SelectedIndex = 0;
			break;
		case "Other Benefit":
			lblOtherBenefit.Visible = true;
			cmbOtherBenefit.Visible = true;
			lblIncluded.ForeColor = Color.Gray;
			cmbIncluded.Enabled = false;
			cmbIncluded.SelectedIndex = 0;
			break;
		case "Other Form of Compensation":
			lblOtherForm.Visible = true;
			cmbOtherForm.Visible = true;
			lblIncluded.ForeColor = Color.Gray;
			cmbIncluded.Enabled = false;
			cmbIncluded.SelectedIndex = 0;
			break;
		case "Management Incentive":
			lblHiddenBenefit.Visible = true;
			cmbHiddenBenefit.Visible = true;
			if (Operators.CompareString(strOUType, "O", TextCompare: false) == 0)
			{
				lblIncluded.ForeColor = Color.Black;
				cmbIncluded.Enabled = true;
				cmbIncluded.SelectedIndex = 0;
			}
			else
			{
				lblIncluded.ForeColor = Color.Gray;
				cmbIncluded.Enabled = false;
				cmbIncluded.Text = "No";
				cmbIncluded.SelectedIndex = 1;
			}
			break;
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
		else if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmTSBatchAdjustment_Load(object sender, EventArgs e)
	{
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
		o = cmbDeMinimisBenefit;
		modFunctions.FillGlobalCombo("De Minimis Benefit", ref o, "", "", "");
		cmbDeMinimisBenefit = o;
		o = cmbAdjustment;
		modFunctions.FillGlobalCombo("Salary Adjustment", ref o, "", "", "");
		cmbAdjustment = o;
		o = cmbOtherBenefit;
		modFunctions.FillGlobalCombo("Other Benefit", ref o, "", "", "");
		cmbOtherBenefit = o;
		o = cmbOtherForm;
		modFunctions.FillGlobalCombo("Other Form Compensation", ref o, "", "", "");
		cmbOtherForm = o;
		o = cmbHiddenBenefit;
		modFunctions.FillGlobalCombo("Other Benefit", ref o, "", "", "");
		cmbHiddenBenefit = o;
		cmbType.SelectedIndex = 0;
		cmbIncluded.SelectedIndex = 0;
		lblDeMinimisBenefit.Visible = true;
		cmbDeMinimisBenefit.Visible = true;
		o = cmbEmployee;
		modFunctions.FillEmployedDepartmentGroupingCombo("Employee", ref o, datSetBegin, datSetEnd, Conversions.ToInteger(cmbDepartment.SelectedValue), Conversions.ToInteger(cmbGrouping.SelectedValue), strSalaryType, strOUType);
		cmbEmployee = o;
		dtpDate.MinDate = datSetBegin;
		dtpDate.MaxDate = datSetEnd;
		GridDelete();
		GridFill();
		GridDeleteDone();
		GridFillDone();
		GridDeleteOnProcess();
		GridFillOnProcess();
		GridDeleteReject();
		GridFillReject();
		dtpDate.Value = datSetBegin;
		if ((Operators.CompareString(modCipher.FindAccess(modVariable.strShareCurrentPosition, "Transaction - Payroll Management Incentive", "ADD"), "Y", TextCompare: false) == 0) | (Operators.CompareString(modCipher.FindAccess(modVariable.strShareCurrentPosition, "Transaction - Payroll Management Incentive", "UPDATE"), "Y", TextCompare: false) == 0) | (Operators.CompareString(modCipher.FindAccess(modVariable.strShareCurrentPosition, "Transaction - Payroll Management Incentive", "DELETE"), "Y", TextCompare: false) == 0))
		{
			cmbType.Items.Add("Management Incentive");
		}
	}
}
