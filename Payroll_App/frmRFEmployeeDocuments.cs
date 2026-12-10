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
public class frmRFEmployeeDocuments : frmDetail
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("SaveFileDialog")]
	private SaveFileDialog _SaveFileDialog;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlDigitalFile")]
	private Panel _pnlDigitalFile;

	[CompilerGenerated]
	[AccessedThroughProperty("btnIssuedItem")]
	private Button _btnIssuedItem;

	[CompilerGenerated]
	[AccessedThroughProperty("btnLoanInfo")]
	private Button _btnLoanInfo;

	[CompilerGenerated]
	[AccessedThroughProperty("btnMemo")]
	private Button _btnMemo;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlMemo")]
	private Panel _pnlMemo;

	[CompilerGenerated]
	[AccessedThroughProperty("btnPreviewMemo")]
	private ccPreviewPayslipButton _btnPreviewMemo;

	[CompilerGenerated]
	[AccessedThroughProperty("grdMemo")]
	private DataGridView _grdMemo;

	[CompilerGenerated]
	[AccessedThroughProperty("colType")]
	private DataGridViewTextBoxColumn _colType;

	[CompilerGenerated]
	[AccessedThroughProperty("colFormNo")]
	private DataGridViewTextBoxColumn _colFormNo;

	[CompilerGenerated]
	[AccessedThroughProperty("colMemoType")]
	private DataGridViewTextBoxColumn _colMemoType;

	[CompilerGenerated]
	[AccessedThroughProperty("colBenefitCode")]
	private DataGridViewTextBoxColumn _colBenefitCode;

	[CompilerGenerated]
	[AccessedThroughProperty("colEmployee")]
	private DataGridViewTextBoxColumn _colEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("Column2")]
	private DataGridViewTextBoxColumn _Column2;

	[CompilerGenerated]
	[AccessedThroughProperty("Column1")]
	private DataGridViewTextBoxColumn _Column1;

	[CompilerGenerated]
	[AccessedThroughProperty("colFilePath")]
	private DataGridViewTextBoxColumn _colFilePath;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlLoan")]
	private Panel _pnlLoan;

	[CompilerGenerated]
	[AccessedThroughProperty("lblTotal")]
	private Label _lblTotal;

	[CompilerGenerated]
	[AccessedThroughProperty("lblBalanceData")]
	private Label _lblBalanceData;

	[CompilerGenerated]
	[AccessedThroughProperty("grdLoan")]
	private DataGridView _grdLoan;

	[CompilerGenerated]
	[AccessedThroughProperty("colChildren")]
	private DataGridViewTextBoxColumn _colChildren;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn1")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn1;

	[CompilerGenerated]
	[AccessedThroughProperty("colDate")]
	private DataGridViewTextBoxColumn _colDate;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn2")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn2;

	[CompilerGenerated]
	[AccessedThroughProperty("colStart")]
	private DataGridViewTextBoxColumn _colStart;

	[CompilerGenerated]
	[AccessedThroughProperty("colEnd")]
	private DataGridViewTextBoxColumn _colEnd;

	[CompilerGenerated]
	[AccessedThroughProperty("colInterest")]
	private DataGridViewTextBoxColumn _colInterest;

	[CompilerGenerated]
	[AccessedThroughProperty("colAmountPaid")]
	private DataGridViewTextBoxColumn _colAmountPaid;

	[CompilerGenerated]
	[AccessedThroughProperty("colBalance")]
	private DataGridViewTextBoxColumn _colBalance;

	[CompilerGenerated]
	[AccessedThroughProperty("colPicturePath")]
	private DataGridViewTextBoxColumn _colPicturePath;

	[CompilerGenerated]
	[AccessedThroughProperty("colEmployeeCode")]
	private DataGridViewTextBoxColumn _colEmployeeCode;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlIssuedItem")]
	private Panel _pnlIssuedItem;

	[CompilerGenerated]
	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[CompilerGenerated]
	[AccessedThroughProperty("lblIssuedBalanceData")]
	private Label _lblIssuedBalanceData;

	[CompilerGenerated]
	[AccessedThroughProperty("grdIssuedItem")]
	private DataGridView _grdIssuedItem;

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
	[AccessedThroughProperty("colUnit")]
	private DataGridViewTextBoxColumn _colUnit;

	[CompilerGenerated]
	[AccessedThroughProperty("colQty")]
	private DataGridViewTextBoxColumn _colQty;

	[CompilerGenerated]
	[AccessedThroughProperty("colCost")]
	private DataGridViewTextBoxColumn _colCost;

	[CompilerGenerated]
	[AccessedThroughProperty("colAmount")]
	private DataGridViewTextBoxColumn _colAmount;

	[CompilerGenerated]
	[AccessedThroughProperty("colRemark")]
	private DataGridViewTextBoxColumn _colRemark;

	[CompilerGenerated]
	[AccessedThroughProperty("colItemCode")]
	private DataGridViewTextBoxColumn _colItemCode;

	[CompilerGenerated]
	[AccessedThroughProperty("btnDigital")]
	private Button _btnDigital;

	[CompilerGenerated]
	[AccessedThroughProperty("btnFile")]
	private Button _btnFile;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFileRemark")]
	private Label _lblFileRemark;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFilePath")]
	private Label _lblFilePath;

	[CompilerGenerated]
	[AccessedThroughProperty("txtFilePath")]
	private ccTextBox _txtFilePath;

	[CompilerGenerated]
	[AccessedThroughProperty("grdDigital")]
	private DataGridView _grdDigital;

	[CompilerGenerated]
	[AccessedThroughProperty("txtFileRemark")]
	private ccTextBox _txtFileRemark;

	[CompilerGenerated]
	[AccessedThroughProperty("btnPreviewFile")]
	private ccPreviewPayslipButton _btnPreviewFile;

	[CompilerGenerated]
	[AccessedThroughProperty("colFileRemark")]
	private DataGridViewTextBoxColumn _colFileRemark;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn6")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn6;

	[CompilerGenerated]
	[AccessedThroughProperty("DataGridViewTextBoxColumn7")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn7;

	public int intPublicEmployeeCode;

	public SqlDataAdapter myDAGrid;

	public DataSet myDSGrid;

	private SqlDataAdapter myDAMemoGrid;

	private DataSet myDSMemoGrid;

	private SqlDataAdapter myDALoanGrid;

	private DataSet myDSLoanGrid;

	private SqlDataAdapter myDAIssuedGrid;

	private DataSet myDSIssuedGrid;

	private double dblGridMemoCount;

	internal virtual SaveFileDialog SaveFileDialog
	{
		[CompilerGenerated]
		get
		{
			return _SaveFileDialog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_SaveFileDialog = value;
		}
	}

	internal virtual Panel pnlDigitalFile
	{
		[CompilerGenerated]
		get
		{
			return _pnlDigitalFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlDigitalFile = value;
		}
	}

	internal virtual Button btnIssuedItem
	{
		[CompilerGenerated]
		get
		{
			return _btnIssuedItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnIssuedItem_Click;
			Button button = _btnIssuedItem;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnIssuedItem = value;
			button = _btnIssuedItem;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnLoanInfo
	{
		[CompilerGenerated]
		get
		{
			return _btnLoanInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnLoanInfo_Click;
			Button button = _btnLoanInfo;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnLoanInfo = value;
			button = _btnLoanInfo;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnMemo
	{
		[CompilerGenerated]
		get
		{
			return _btnMemo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnCompany_Click;
			Button button = _btnMemo;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnMemo = value;
			button = _btnMemo;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Panel pnlMemo
	{
		[CompilerGenerated]
		get
		{
			return _pnlMemo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlMemo = value;
		}
	}

	internal virtual ccPreviewPayslipButton btnPreviewMemo
	{
		[CompilerGenerated]
		get
		{
			return _btnPreviewMemo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnPreviewMemo_Click;
			ccPreviewPayslipButton ccPreviewPayslipButton2 = _btnPreviewMemo;
			if (ccPreviewPayslipButton2 != null)
			{
				ccPreviewPayslipButton2.Click -= value2;
			}
			_btnPreviewMemo = value;
			ccPreviewPayslipButton2 = _btnPreviewMemo;
			if (ccPreviewPayslipButton2 != null)
			{
				ccPreviewPayslipButton2.Click += value2;
			}
		}
	}

	protected virtual DataGridView grdMemo
	{
		[CompilerGenerated]
		get
		{
			return _grdMemo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grdMemo = value;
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

	internal virtual DataGridViewTextBoxColumn colFormNo
	{
		[CompilerGenerated]
		get
		{
			return _colFormNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colFormNo = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colMemoType
	{
		[CompilerGenerated]
		get
		{
			return _colMemoType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colMemoType = value;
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

	internal virtual Panel pnlLoan
	{
		[CompilerGenerated]
		get
		{
			return _pnlLoan;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlLoan = value;
		}
	}

	internal virtual Label lblTotal
	{
		[CompilerGenerated]
		get
		{
			return _lblTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblTotal = value;
		}
	}

	internal virtual Label lblBalanceData
	{
		[CompilerGenerated]
		get
		{
			return _lblBalanceData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblBalanceData = value;
		}
	}

	protected virtual DataGridView grdLoan
	{
		[CompilerGenerated]
		get
		{
			return _grdLoan;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grdLoan = value;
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

	internal virtual DataGridViewTextBoxColumn colInterest
	{
		[CompilerGenerated]
		get
		{
			return _colInterest;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colInterest = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colAmountPaid
	{
		[CompilerGenerated]
		get
		{
			return _colAmountPaid;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colAmountPaid = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colBalance
	{
		[CompilerGenerated]
		get
		{
			return _colBalance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colBalance = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colPicturePath
	{
		[CompilerGenerated]
		get
		{
			return _colPicturePath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colPicturePath = value;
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

	internal virtual Panel pnlIssuedItem
	{
		[CompilerGenerated]
		get
		{
			return _pnlIssuedItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlIssuedItem = value;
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

	internal virtual Label lblIssuedBalanceData
	{
		[CompilerGenerated]
		get
		{
			return _lblIssuedBalanceData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblIssuedBalanceData = value;
		}
	}

	protected virtual DataGridView grdIssuedItem
	{
		[CompilerGenerated]
		get
		{
			return _grdIssuedItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grdIssuedItem = value;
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

	internal virtual DataGridViewTextBoxColumn colUnit
	{
		[CompilerGenerated]
		get
		{
			return _colUnit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colUnit = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colQty
	{
		[CompilerGenerated]
		get
		{
			return _colQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colQty = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colCost
	{
		[CompilerGenerated]
		get
		{
			return _colCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colCost = value;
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

	internal virtual Button btnDigital
	{
		[CompilerGenerated]
		get
		{
			return _btnDigital;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnDigital_Click;
			Button button = _btnDigital;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnDigital = value;
			button = _btnDigital;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	protected virtual Button btnFile
	{
		[CompilerGenerated]
		get
		{
			return _btnFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnFile_Click;
			Button button = _btnFile;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnFile = value;
			button = _btnFile;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Label lblFileRemark
	{
		[CompilerGenerated]
		get
		{
			return _lblFileRemark;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblFileRemark = value;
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

	protected virtual DataGridView grdDigital
	{
		[CompilerGenerated]
		get
		{
			return _grdDigital;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grdDigital = value;
		}
	}

	internal virtual ccTextBox txtFileRemark
	{
		[CompilerGenerated]
		get
		{
			return _txtFileRemark;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtFileRemark = value;
		}
	}

	internal virtual ccPreviewPayslipButton btnPreviewFile
	{
		[CompilerGenerated]
		get
		{
			return _btnPreviewFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnPreviewFile_Click;
			ccPreviewPayslipButton ccPreviewPayslipButton2 = _btnPreviewFile;
			if (ccPreviewPayslipButton2 != null)
			{
				ccPreviewPayslipButton2.Click -= value2;
			}
			_btnPreviewFile = value;
			ccPreviewPayslipButton2 = _btnPreviewFile;
			if (ccPreviewPayslipButton2 != null)
			{
				ccPreviewPayslipButton2.Click += value2;
			}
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

	public frmRFEmployeeDocuments()
	{
		Load += frmRFEmployeeDocuments_Load;
		myDAGrid = new SqlDataAdapter();
		myDSGrid = new DataSet();
		myDAMemoGrid = new SqlDataAdapter();
		myDSMemoGrid = new DataSet();
		myDALoanGrid = new SqlDataAdapter();
		myDSLoanGrid = new DataSet();
		myDAIssuedGrid = new SqlDataAdapter();
		myDSIssuedGrid = new DataSet();
		dblGridMemoCount = 0.0;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payroll_App.frmRFEmployeeDocuments));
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
		this._SaveFileDialog = new System.Windows.Forms.SaveFileDialog();
		this._pnlDigitalFile = new System.Windows.Forms.Panel();
		this._btnPreviewFile = new Payroll_App.ccPreviewPayslipButton();
		this._btnFile = new System.Windows.Forms.Button();
		this._lblFileRemark = new System.Windows.Forms.Label();
		this._lblFilePath = new System.Windows.Forms.Label();
		this._txtFilePath = new Payroll_App.ccTextBox();
		this._grdDigital = new System.Windows.Forms.DataGridView();
		this._colFileRemark = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._txtFileRemark = new Payroll_App.ccTextBox();
		this._btnIssuedItem = new System.Windows.Forms.Button();
		this._btnLoanInfo = new System.Windows.Forms.Button();
		this._btnMemo = new System.Windows.Forms.Button();
		this._pnlMemo = new System.Windows.Forms.Panel();
		this._btnPreviewMemo = new Payroll_App.ccPreviewPayslipButton();
		this._grdMemo = new System.Windows.Forms.DataGridView();
		this._colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colFormNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colMemoType = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colBenefitCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEmployee = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colFilePath = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._pnlLoan = new System.Windows.Forms.Panel();
		this._lblTotal = new System.Windows.Forms.Label();
		this._lblBalanceData = new System.Windows.Forms.Label();
		this._grdLoan = new System.Windows.Forms.DataGridView();
		this._colChildren = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colStart = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEnd = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colInterest = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colAmountPaid = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colBalance = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colPicturePath = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEmployeeCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._pnlIssuedItem = new System.Windows.Forms.Panel();
		this._Label1 = new System.Windows.Forms.Label();
		this._lblIssuedBalanceData = new System.Windows.Forms.Label();
		this._grdIssuedItem = new System.Windows.Forms.DataGridView();
		this._DataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colRemark = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colItemCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._btnDigital = new System.Windows.Forms.Button();
		this._pnlDigitalFile.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._grdDigital).BeginInit();
		this._pnlMemo.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._grdMemo).BeginInit();
		this._pnlLoan.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._grdLoan).BeginInit();
		this._pnlIssuedItem.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._grdIssuedItem).BeginInit();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(1038, 530);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(1094, 13);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(1064, 13);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(1046, 25);
		this.btnTitle.Text = " EMPLOYEE - DOCUMENT";
		this.btnArrowDown.FlatAppearance.BorderSize = 0;
		this.btnArrowDown.Location = new System.Drawing.Point(799, 309);
		this.btnArrowUp.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnArrowUp.BackgroundImage");
		this.btnArrowUp.FlatAppearance.BorderSize = 0;
		this.btnArrowUp.Location = new System.Drawing.Point(799, 279);
		this._SaveFileDialog.Filter = "Image Files(*.BMP;*.JPG;*.GIF)|*.BMP;*.JPG;*.PNG|JPG File|*.JPG|BMP File|*.BMP|PNG File|*.PNG|PDF File|*.PDF";
		this._SaveFileDialog.OverwritePrompt = false;
		this._pnlDigitalFile.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlDigitalFile.Controls.Add(this._btnPreviewFile);
		this._pnlDigitalFile.Controls.Add(this._btnFile);
		this._pnlDigitalFile.Controls.Add(this._lblFileRemark);
		this._pnlDigitalFile.Controls.Add(this._lblFilePath);
		this._pnlDigitalFile.Controls.Add(this._txtFilePath);
		this._pnlDigitalFile.Controls.Add(this._grdDigital);
		this._pnlDigitalFile.Controls.Add(this._txtFileRemark);
		this._pnlDigitalFile.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._pnlDigitalFile.ForeColor = System.Drawing.Color.Black;
		this._pnlDigitalFile.Location = new System.Drawing.Point(15, 95);
		this._pnlDigitalFile.Name = "pnlDigitalFile";
		this._pnlDigitalFile.Size = new System.Drawing.Size(1100, 421);
		this._pnlDigitalFile.TabIndex = 85;
		this._btnPreviewFile.BackColor = System.Drawing.Color.Transparent;
		this._btnPreviewFile.BackgroundImage = Payroll_App.My.Resources.Resources.Preview_Disabled;
		this._btnPreviewFile.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		this._btnPreviewFile.Enabled = false;
		this._btnPreviewFile.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
		this._btnPreviewFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnPreviewFile.Location = new System.Drawing.Point(783, 62);
		this._btnPreviewFile.Name = "btnPreviewFile";
		this._btnPreviewFile.Size = new System.Drawing.Size(40, 40);
		this._btnPreviewFile.TabIndex = 419;
		this._btnPreviewFile.UseVisualStyleBackColor = false;
		this._btnFile.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnFile.FlatAppearance.BorderSize = 0;
		this._btnFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnFile.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnFile.ForeColor = System.Drawing.Color.Black;
		this._btnFile.Location = new System.Drawing.Point(731, 32);
		this._btnFile.Name = "btnFile";
		this._btnFile.Size = new System.Drawing.Size(40, 23);
		this._btnFile.TabIndex = 112;
		this._btnFile.Text = "...";
		this._btnFile.UseVisualStyleBackColor = false;
		this._lblFileRemark.BackColor = System.Drawing.Color.Transparent;
		this._lblFileRemark.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFileRemark.Location = new System.Drawing.Point(16, 16);
		this._lblFileRemark.Name = "lblFileRemark";
		this._lblFileRemark.Size = new System.Drawing.Size(350, 16);
		this._lblFileRemark.TabIndex = 115;
		this._lblFileRemark.Text = "File Description";
		this._lblFileRemark.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblFilePath.BackColor = System.Drawing.Color.Transparent;
		this._lblFilePath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFilePath.Location = new System.Drawing.Point(372, 16);
		this._lblFilePath.Name = "lblFilePath";
		this._lblFilePath.Size = new System.Drawing.Size(350, 16);
		this._lblFilePath.TabIndex = 114;
		this._lblFilePath.Text = "File Path";
		this._lblFilePath.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._txtFilePath.BackColor = System.Drawing.Color.White;
		this._txtFilePath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtFilePath.ForeColor = System.Drawing.Color.Black;
		this._txtFilePath.Location = new System.Drawing.Point(372, 33);
		this._txtFilePath.MaxLength = 500;
		this._txtFilePath.Name = "txtFilePath";
		this._txtFilePath.ReadOnly = true;
		this._txtFilePath.Size = new System.Drawing.Size(350, 23);
		this._txtFilePath.TabIndex = 111;
		this._grdDigital.AllowUserToAddRows = false;
		this._grdDigital.AllowUserToDeleteRows = false;
		dataGridViewCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.Color.White;
		this._grdDigital.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
		this._grdDigital.BackgroundColor = System.Drawing.Color.White;
		this._grdDigital.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdDigital.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this._grdDigital.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdDigital.Columns.AddRange(this._colFileRemark, this._DataGridViewTextBoxColumn6, this._DataGridViewTextBoxColumn7);
		this._grdDigital.DataMember = "Employee_File";
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdDigital.DefaultCellStyle = dataGridViewCellStyle3;
		this._grdDigital.EnableHeadersVisualStyles = false;
		this._grdDigital.GridColor = System.Drawing.Color.White;
		this._grdDigital.Location = new System.Drawing.Point(16, 62);
		this._grdDigital.Name = "grdDigital";
		this._grdDigital.ReadOnly = true;
		this._grdDigital.RowHeadersVisible = false;
		dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
		this._grdDigital.RowsDefaultCellStyle = dataGridViewCellStyle4;
		this._grdDigital.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdDigital.Size = new System.Drawing.Size(755, 340);
		this._grdDigital.TabIndex = 113;
		this._grdDigital.TabStop = false;
		this._colFileRemark.DataPropertyName = "file_remark";
		this._colFileRemark.HeaderText = "FILE DESCRIPTION";
		this._colFileRemark.Name = "colFileRemark";
		this._colFileRemark.ReadOnly = true;
		this._colFileRemark.Width = 355;
		this._DataGridViewTextBoxColumn6.DataPropertyName = "file_path";
		dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle5.NullValue = null;
		this._DataGridViewTextBoxColumn6.DefaultCellStyle = dataGridViewCellStyle5;
		this._DataGridViewTextBoxColumn6.HeaderText = "FILE PATH";
		this._DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6";
		this._DataGridViewTextBoxColumn6.ReadOnly = true;
		this._DataGridViewTextBoxColumn6.Width = 355;
		this._DataGridViewTextBoxColumn7.DataPropertyName = "employee_code";
		this._DataGridViewTextBoxColumn7.HeaderText = "CODE";
		this._DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7";
		this._DataGridViewTextBoxColumn7.ReadOnly = true;
		this._DataGridViewTextBoxColumn7.Visible = false;
		this._DataGridViewTextBoxColumn7.Width = 5;
		this._txtFileRemark.BackColor = System.Drawing.Color.White;
		this._txtFileRemark.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtFileRemark.ForeColor = System.Drawing.Color.Black;
		this._txtFileRemark.Location = new System.Drawing.Point(16, 33);
		this._txtFileRemark.MaxLength = 50;
		this._txtFileRemark.Name = "txtFileRemark";
		this._txtFileRemark.Size = new System.Drawing.Size(350, 23);
		this._txtFileRemark.TabIndex = 110;
		this._btnIssuedItem.BackColor = System.Drawing.Color.FromArgb(128, 255, 128);
		this._btnIssuedItem.FlatAppearance.BorderSize = 0;
		this._btnIssuedItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnIssuedItem.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnIssuedItem.ForeColor = System.Drawing.Color.Black;
		this._btnIssuedItem.Location = new System.Drawing.Point(227, 50);
		this._btnIssuedItem.Name = "btnIssuedItem";
		this._btnIssuedItem.Size = new System.Drawing.Size(100, 37);
		this._btnIssuedItem.TabIndex = 79;
		this._btnIssuedItem.Text = "ISSUED ITEM";
		this._btnIssuedItem.UseVisualStyleBackColor = false;
		this._btnLoanInfo.BackColor = System.Drawing.Color.FromArgb(128, 255, 128);
		this._btnLoanInfo.FlatAppearance.BorderSize = 0;
		this._btnLoanInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnLoanInfo.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnLoanInfo.ForeColor = System.Drawing.Color.Black;
		this._btnLoanInfo.Location = new System.Drawing.Point(333, 50);
		this._btnLoanInfo.Name = "btnLoanInfo";
		this._btnLoanInfo.Size = new System.Drawing.Size(100, 37);
		this._btnLoanInfo.TabIndex = 80;
		this._btnLoanInfo.Text = "LOAN INFORMATION";
		this._btnLoanInfo.UseVisualStyleBackColor = false;
		this._btnMemo.BackColor = System.Drawing.Color.FromArgb(128, 255, 128);
		this._btnMemo.FlatAppearance.BorderSize = 0;
		this._btnMemo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnMemo.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnMemo.ForeColor = System.Drawing.Color.Black;
		this._btnMemo.Location = new System.Drawing.Point(121, 50);
		this._btnMemo.Name = "btnMemo";
		this._btnMemo.Size = new System.Drawing.Size(100, 37);
		this._btnMemo.TabIndex = 78;
		this._btnMemo.Text = "MEMO";
		this._btnMemo.UseVisualStyleBackColor = false;
		this._pnlMemo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlMemo.Controls.Add(this._btnPreviewMemo);
		this._pnlMemo.Controls.Add(this._grdMemo);
		this._pnlMemo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._pnlMemo.ForeColor = System.Drawing.Color.Black;
		this._pnlMemo.Location = new System.Drawing.Point(15, 95);
		this._pnlMemo.Name = "pnlMemo";
		this._pnlMemo.Size = new System.Drawing.Size(1100, 421);
		this._pnlMemo.TabIndex = 81;
		this._pnlMemo.Visible = false;
		this._btnPreviewMemo.BackColor = System.Drawing.Color.Transparent;
		this._btnPreviewMemo.BackgroundImage = Payroll_App.My.Resources.Resources.Preview_Disabled;
		this._btnPreviewMemo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		this._btnPreviewMemo.Enabled = false;
		this._btnPreviewMemo.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
		this._btnPreviewMemo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnPreviewMemo.Location = new System.Drawing.Point(1045, 16);
		this._btnPreviewMemo.Name = "btnPreviewMemo";
		this._btnPreviewMemo.Size = new System.Drawing.Size(40, 40);
		this._btnPreviewMemo.TabIndex = 418;
		this._btnPreviewMemo.UseVisualStyleBackColor = false;
		this._grdMemo.AllowUserToAddRows = false;
		this._grdMemo.AllowUserToDeleteRows = false;
		dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle6.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.White;
		this._grdMemo.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
		this._grdMemo.BackgroundColor = System.Drawing.Color.White;
		this._grdMemo.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle7.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle7.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdMemo.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
		this._grdMemo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdMemo.Columns.AddRange(this._colType, this._colFormNo, this._colMemoType, this._colBenefitCode, this._colEmployee, this._Column2, this._Column1, this._colFilePath);
		this._grdMemo.DataMember = "Memo";
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle8.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle8.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle8.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdMemo.DefaultCellStyle = dataGridViewCellStyle8;
		this._grdMemo.EnableHeadersVisualStyles = false;
		this._grdMemo.GridColor = System.Drawing.Color.White;
		this._grdMemo.Location = new System.Drawing.Point(16, 16);
		this._grdMemo.Name = "grdMemo";
		this._grdMemo.ReadOnly = true;
		this._grdMemo.RowHeadersVisible = false;
		dataGridViewCellStyle9.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle9.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle9.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.White;
		this._grdMemo.RowsDefaultCellStyle = dataGridViewCellStyle9;
		this._grdMemo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdMemo.Size = new System.Drawing.Size(1023, 386);
		this._grdMemo.TabIndex = 2;
		this._grdMemo.TabStop = false;
		this._colType.DataPropertyName = "document_type";
		dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colType.DefaultCellStyle = dataGridViewCellStyle10;
		this._colType.HeaderText = "DOC. TYPE";
		this._colType.Name = "colType";
		this._colType.ReadOnly = true;
		this._colType.Width = 130;
		this._colFormNo.DataPropertyName = "form_no";
		this._colFormNo.HeaderText = "FORM NO.";
		this._colFormNo.Name = "colFormNo";
		this._colFormNo.ReadOnly = true;
		this._colFormNo.Width = 90;
		this._colMemoType.DataPropertyName = "memo_type";
		dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colMemoType.DefaultCellStyle = dataGridViewCellStyle11;
		this._colMemoType.HeaderText = "MEMO TYPE";
		this._colMemoType.Name = "colMemoType";
		this._colMemoType.ReadOnly = true;
		this._colMemoType.Width = 95;
		this._colBenefitCode.DataPropertyName = "memo_no";
		dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colBenefitCode.DefaultCellStyle = dataGridViewCellStyle12;
		this._colBenefitCode.HeaderText = "MEMO NO.";
		this._colBenefitCode.Name = "colBenefitCode";
		this._colBenefitCode.ReadOnly = true;
		this._colBenefitCode.Width = 120;
		this._colEmployee.DataPropertyName = "date";
		dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle13.Format = "d";
		this._colEmployee.DefaultCellStyle = dataGridViewCellStyle13;
		this._colEmployee.HeaderText = "ISSUED DATE";
		this._colEmployee.Name = "colEmployee";
		this._colEmployee.ReadOnly = true;
		this._Column2.DataPropertyName = "sender";
		this._Column2.HeaderText = "ISSUED BY";
		this._Column2.Name = "Column2";
		this._Column2.ReadOnly = true;
		this._Column2.Width = 200;
		this._Column1.DataPropertyName = "subject";
		this._Column1.HeaderText = "SUBJECT";
		this._Column1.Name = "Column1";
		this._Column1.ReadOnly = true;
		this._Column1.Width = 240;
		this._colFilePath.DataPropertyName = "file_path";
		this._colFilePath.HeaderText = "FILE PATH";
		this._colFilePath.Name = "colFilePath";
		this._colFilePath.ReadOnly = true;
		this._colFilePath.Visible = false;
		this._pnlLoan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlLoan.Controls.Add(this._lblTotal);
		this._pnlLoan.Controls.Add(this._lblBalanceData);
		this._pnlLoan.Controls.Add(this._grdLoan);
		this._pnlLoan.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._pnlLoan.ForeColor = System.Drawing.Color.Black;
		this._pnlLoan.Location = new System.Drawing.Point(15, 95);
		this._pnlLoan.Name = "pnlLoan";
		this._pnlLoan.Size = new System.Drawing.Size(1100, 421);
		this._pnlLoan.TabIndex = 82;
		this._pnlLoan.Visible = false;
		this._lblTotal.BackColor = System.Drawing.Color.Transparent;
		this._lblTotal.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblTotal.ForeColor = System.Drawing.Color.Black;
		this._lblTotal.Location = new System.Drawing.Point(862, 379);
		this._lblTotal.Name = "lblTotal";
		this._lblTotal.Size = new System.Drawing.Size(80, 23);
		this._lblTotal.TabIndex = 410;
		this._lblTotal.Text = "Total Balance";
		this._lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblBalanceData.BackColor = System.Drawing.Color.White;
		this._lblBalanceData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblBalanceData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblBalanceData.ForeColor = System.Drawing.Color.Black;
		this._lblBalanceData.Location = new System.Drawing.Point(948, 379);
		this._lblBalanceData.Name = "lblBalanceData";
		this._lblBalanceData.Size = new System.Drawing.Size(131, 23);
		this._lblBalanceData.TabIndex = 409;
		this._lblBalanceData.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this._grdLoan.AllowUserToAddRows = false;
		this._grdLoan.AllowUserToDeleteRows = false;
		dataGridViewCellStyle14.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle14.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle14.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle14.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle14.SelectionForeColor = System.Drawing.Color.White;
		this._grdLoan.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle14;
		this._grdLoan.BackgroundColor = System.Drawing.Color.White;
		this._grdLoan.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle15.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle15.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle15.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle15.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle15.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdLoan.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle15;
		this._grdLoan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdLoan.Columns.AddRange(this._colChildren, this._DataGridViewTextBoxColumn1, this._colDate, this._DataGridViewTextBoxColumn2, this._colStart, this._colEnd, this._colInterest, this._colAmountPaid, this._colBalance, this._colPicturePath, this._colEmployeeCode);
		this._grdLoan.DataMember = "Employee_Loan";
		dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle16.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle16.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle16.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle16.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle16.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle16.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdLoan.DefaultCellStyle = dataGridViewCellStyle16;
		this._grdLoan.EnableHeadersVisualStyles = false;
		this._grdLoan.GridColor = System.Drawing.Color.White;
		this._grdLoan.Location = new System.Drawing.Point(-1, -3);
		this._grdLoan.Name = "grdLoan";
		this._grdLoan.ReadOnly = true;
		this._grdLoan.RowHeadersVisible = false;
		dataGridViewCellStyle17.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle17.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle17.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle17.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle17.SelectionForeColor = System.Drawing.Color.White;
		this._grdLoan.RowsDefaultCellStyle = dataGridViewCellStyle17;
		this._grdLoan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdLoan.Size = new System.Drawing.Size(1100, 376);
		this._grdLoan.TabIndex = 77;
		this._grdLoan.TabStop = false;
		this._colChildren.DataPropertyName = "loan_type";
		this._colChildren.HeaderText = "LOAN TYPE";
		this._colChildren.Name = "colChildren";
		this._colChildren.ReadOnly = true;
		this._colChildren.Width = 150;
		this._DataGridViewTextBoxColumn1.DataPropertyName = "form_no";
		dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._DataGridViewTextBoxColumn1.DefaultCellStyle = dataGridViewCellStyle18;
		this._DataGridViewTextBoxColumn1.HeaderText = "FORM NO.";
		this._DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1";
		this._DataGridViewTextBoxColumn1.ReadOnly = true;
		this._DataGridViewTextBoxColumn1.Width = 90;
		this._colDate.DataPropertyName = "date_granted";
		dataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle19.Format = "d";
		dataGridViewCellStyle19.NullValue = null;
		this._colDate.DefaultCellStyle = dataGridViewCellStyle19;
		this._colDate.HeaderText = "DATE GRANTED";
		this._colDate.Name = "colDate";
		this._colDate.ReadOnly = true;
		this._colDate.Width = 120;
		this._DataGridViewTextBoxColumn2.DataPropertyName = "type";
		dataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._DataGridViewTextBoxColumn2.DefaultCellStyle = dataGridViewCellStyle20;
		this._DataGridViewTextBoxColumn2.HeaderText = "TYPE";
		this._DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2";
		this._DataGridViewTextBoxColumn2.ReadOnly = true;
		this._colStart.DataPropertyName = "reference_no";
		dataGridViewCellStyle21.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle21.NullValue = null;
		this._colStart.DefaultCellStyle = dataGridViewCellStyle21;
		this._colStart.HeaderText = "REMARK/REFERENCE";
		this._colStart.Name = "colStart";
		this._colStart.ReadOnly = true;
		this._colStart.Width = 150;
		this._colEnd.DataPropertyName = "amount_loan";
		dataGridViewCellStyle22.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle22.Format = "#,###.##";
		this._colEnd.DefaultCellStyle = dataGridViewCellStyle22;
		this._colEnd.HeaderText = "LOAN AMOUNT";
		this._colEnd.Name = "colEnd";
		this._colEnd.ReadOnly = true;
		this._colEnd.Width = 120;
		this._colInterest.DataPropertyName = "interest";
		dataGridViewCellStyle23.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle23.Format = "N2";
		dataGridViewCellStyle23.NullValue = null;
		this._colInterest.DefaultCellStyle = dataGridViewCellStyle23;
		this._colInterest.HeaderText = "INTEREST";
		this._colInterest.Name = "colInterest";
		this._colInterest.ReadOnly = true;
		this._colAmountPaid.DataPropertyName = "amount_paid";
		dataGridViewCellStyle24.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle24.Format = "#,##0.00";
		this._colAmountPaid.DefaultCellStyle = dataGridViewCellStyle24;
		this._colAmountPaid.HeaderText = "AMOUNT PAID";
		this._colAmountPaid.Name = "colAmountPaid";
		this._colAmountPaid.ReadOnly = true;
		this._colAmountPaid.Width = 120;
		this._colBalance.DataPropertyName = "balance";
		dataGridViewCellStyle25.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle25.Format = "#,##0.00";
		this._colBalance.DefaultCellStyle = dataGridViewCellStyle25;
		this._colBalance.HeaderText = "BALANCE";
		this._colBalance.Name = "colBalance";
		this._colBalance.ReadOnly = true;
		this._colBalance.Width = 120;
		this._colPicturePath.DataPropertyName = "picture_path";
		this._colPicturePath.HeaderText = "PICTURE PATH";
		this._colPicturePath.Name = "colPicturePath";
		this._colPicturePath.ReadOnly = true;
		this._colPicturePath.Visible = false;
		this._colEmployeeCode.DataPropertyName = "employee_code";
		this._colEmployeeCode.HeaderText = "CODE";
		this._colEmployeeCode.Name = "colEmployeeCode";
		this._colEmployeeCode.ReadOnly = true;
		this._colEmployeeCode.Visible = false;
		this._colEmployeeCode.Width = 5;
		this._pnlIssuedItem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlIssuedItem.Controls.Add(this._Label1);
		this._pnlIssuedItem.Controls.Add(this._lblIssuedBalanceData);
		this._pnlIssuedItem.Controls.Add(this._grdIssuedItem);
		this._pnlIssuedItem.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._pnlIssuedItem.ForeColor = System.Drawing.Color.Black;
		this._pnlIssuedItem.Location = new System.Drawing.Point(15, 95);
		this._pnlIssuedItem.Name = "pnlIssuedItem";
		this._pnlIssuedItem.Size = new System.Drawing.Size(1100, 421);
		this._pnlIssuedItem.TabIndex = 83;
		this._pnlIssuedItem.Visible = false;
		this._Label1.BackColor = System.Drawing.Color.Transparent;
		this._Label1.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._Label1.ForeColor = System.Drawing.Color.Black;
		this._Label1.Location = new System.Drawing.Point(559, 384);
		this._Label1.Name = "Label1";
		this._Label1.Size = new System.Drawing.Size(80, 23);
		this._Label1.TabIndex = 410;
		this._Label1.Text = "Total Balance";
		this._Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblIssuedBalanceData.BackColor = System.Drawing.Color.White;
		this._lblIssuedBalanceData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblIssuedBalanceData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblIssuedBalanceData.ForeColor = System.Drawing.Color.Black;
		this._lblIssuedBalanceData.Location = new System.Drawing.Point(645, 384);
		this._lblIssuedBalanceData.Name = "lblIssuedBalanceData";
		this._lblIssuedBalanceData.Size = new System.Drawing.Size(131, 23);
		this._lblIssuedBalanceData.TabIndex = 409;
		this._lblIssuedBalanceData.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this._grdIssuedItem.AllowUserToAddRows = false;
		this._grdIssuedItem.AllowUserToDeleteRows = false;
		dataGridViewCellStyle26.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle26.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle26.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle26.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle26.SelectionForeColor = System.Drawing.Color.White;
		this._grdIssuedItem.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle26;
		this._grdIssuedItem.BackgroundColor = System.Drawing.Color.White;
		this._grdIssuedItem.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle27.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle27.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle27.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle27.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle27.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle27.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle27.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdIssuedItem.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle27;
		this._grdIssuedItem.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdIssuedItem.Columns.AddRange(this._DataGridViewTextBoxColumn3, this._DataGridViewTextBoxColumn4, this._DataGridViewTextBoxColumn5, this._colUnit, this._colQty, this._colCost, this._colAmount, this._colRemark, this._colItemCode);
		this._grdIssuedItem.DataMember = "Employee_Issued_Item";
		dataGridViewCellStyle28.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle28.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle28.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle28.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle28.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle28.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle28.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdIssuedItem.DefaultCellStyle = dataGridViewCellStyle28;
		this._grdIssuedItem.EnableHeadersVisualStyles = false;
		this._grdIssuedItem.GridColor = System.Drawing.Color.White;
		this._grdIssuedItem.Location = new System.Drawing.Point(16, 16);
		this._grdIssuedItem.Name = "grdIssuedItem";
		this._grdIssuedItem.ReadOnly = true;
		this._grdIssuedItem.RowHeadersVisible = false;
		dataGridViewCellStyle29.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle29.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle29.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle29.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle29.SelectionForeColor = System.Drawing.Color.White;
		this._grdIssuedItem.RowsDefaultCellStyle = dataGridViewCellStyle29;
		this._grdIssuedItem.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdIssuedItem.Size = new System.Drawing.Size(996, 360);
		this._grdIssuedItem.TabIndex = 77;
		this._grdIssuedItem.TabStop = false;
		this._DataGridViewTextBoxColumn3.DataPropertyName = "form_no";
		dataGridViewCellStyle30.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._DataGridViewTextBoxColumn3.DefaultCellStyle = dataGridViewCellStyle30;
		this._DataGridViewTextBoxColumn3.HeaderText = "FORM NO.";
		this._DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3";
		this._DataGridViewTextBoxColumn3.ReadOnly = true;
		this._DataGridViewTextBoxColumn3.Width = 90;
		this._DataGridViewTextBoxColumn4.DataPropertyName = "date";
		dataGridViewCellStyle31.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle31.Format = "d";
		dataGridViewCellStyle31.NullValue = null;
		this._DataGridViewTextBoxColumn4.DefaultCellStyle = dataGridViewCellStyle31;
		this._DataGridViewTextBoxColumn4.HeaderText = "DATE";
		this._DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4";
		this._DataGridViewTextBoxColumn4.ReadOnly = true;
		this._DataGridViewTextBoxColumn4.Width = 90;
		this._DataGridViewTextBoxColumn5.DataPropertyName = "item_name";
		dataGridViewCellStyle32.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._DataGridViewTextBoxColumn5.DefaultCellStyle = dataGridViewCellStyle32;
		this._DataGridViewTextBoxColumn5.HeaderText = "ITEM";
		this._DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5";
		this._DataGridViewTextBoxColumn5.ReadOnly = true;
		this._DataGridViewTextBoxColumn5.Width = 220;
		this._colUnit.DataPropertyName = "unit_measure";
		dataGridViewCellStyle33.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colUnit.DefaultCellStyle = dataGridViewCellStyle33;
		this._colUnit.HeaderText = "UNIT";
		this._colUnit.Name = "colUnit";
		this._colUnit.ReadOnly = true;
		this._colUnit.Width = 60;
		this._colQty.DataPropertyName = "qty";
		dataGridViewCellStyle34.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle34.Format = "N2";
		dataGridViewCellStyle34.NullValue = null;
		this._colQty.DefaultCellStyle = dataGridViewCellStyle34;
		this._colQty.HeaderText = "QTY";
		this._colQty.Name = "colQty";
		this._colQty.ReadOnly = true;
		this._colCost.DataPropertyName = "cost";
		dataGridViewCellStyle35.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle35.Format = "#,##0.00";
		this._colCost.DefaultCellStyle = dataGridViewCellStyle35;
		this._colCost.HeaderText = "COST";
		this._colCost.Name = "colCost";
		this._colCost.ReadOnly = true;
		this._colAmount.DataPropertyName = "amount";
		dataGridViewCellStyle36.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle36.Format = "N2";
		dataGridViewCellStyle36.NullValue = null;
		this._colAmount.DefaultCellStyle = dataGridViewCellStyle36;
		this._colAmount.HeaderText = "AMOUNT";
		this._colAmount.Name = "colAmount";
		this._colAmount.ReadOnly = true;
		this._colRemark.DataPropertyName = "remark";
		dataGridViewCellStyle37.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle37.NullValue = null;
		this._colRemark.DefaultCellStyle = dataGridViewCellStyle37;
		this._colRemark.HeaderText = "REMARK";
		this._colRemark.Name = "colRemark";
		this._colRemark.ReadOnly = true;
		this._colRemark.Width = 200;
		this._colItemCode.DataPropertyName = "item_code";
		this._colItemCode.HeaderText = "CODE";
		this._colItemCode.Name = "colItemCode";
		this._colItemCode.ReadOnly = true;
		this._colItemCode.Visible = false;
		this._colItemCode.Width = 5;
		this._btnDigital.BackColor = System.Drawing.Color.FromArgb(192, 255, 192);
		this._btnDigital.FlatAppearance.BorderSize = 0;
		this._btnDigital.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnDigital.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnDigital.ForeColor = System.Drawing.Color.Black;
		this._btnDigital.Location = new System.Drawing.Point(15, 50);
		this._btnDigital.Name = "btnDigital";
		this._btnDigital.Size = new System.Drawing.Size(100, 37);
		this._btnDigital.TabIndex = 84;
		this._btnDigital.Text = "ID/CERTIFICATE DIGITAL FILE";
		this._btnDigital.UseVisualStyleBackColor = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(1130, 567);
		base.Controls.Add(this._btnIssuedItem);
		base.Controls.Add(this._btnLoanInfo);
		base.Controls.Add(this._btnMemo);
		base.Controls.Add(this._btnDigital);
		base.Controls.Add(this._pnlDigitalFile);
		base.Controls.Add(this._pnlMemo);
		base.Controls.Add(this._pnlLoan);
		base.Controls.Add(this._pnlIssuedItem);
		base.Name = "frmRFEmployeeDocuments";
		base.Controls.SetChildIndex(this._pnlIssuedItem, 0);
		base.Controls.SetChildIndex(this._pnlLoan, 0);
		base.Controls.SetChildIndex(this._pnlMemo, 0);
		base.Controls.SetChildIndex(this._pnlDigitalFile, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this.btnArrowUp, 0);
		base.Controls.SetChildIndex(this.btnArrowDown, 0);
		base.Controls.SetChildIndex(this._btnDigital, 0);
		base.Controls.SetChildIndex(this._btnMemo, 0);
		base.Controls.SetChildIndex(this._btnLoanInfo, 0);
		base.Controls.SetChildIndex(this._btnIssuedItem, 0);
		this._pnlDigitalFile.ResumeLayout(false);
		this._pnlDigitalFile.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._grdDigital).EndInit();
		this._pnlMemo.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._grdMemo).EndInit();
		this._pnlLoan.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._grdLoan).EndInit();
		this._pnlIssuedItem.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._grdIssuedItem).EndInit();
		base.ResumeLayout(false);
	}

	private void ClearPanel()
	{
		pnlDigitalFile.Visible = false;
		pnlMemo.Visible = false;
		pnlIssuedItem.Visible = false;
		pnlLoan.Visible = false;
		btnArrowDown.Visible = false;
		btnArrowUp.Visible = false;
	}

	public void ClearInfo()
	{
		txtFileRemark.Clear();
		txtFilePath.Clear();
		GridDelete();
		GridFill(0m);
	}

	public void GridIssuedDelete()
	{
		myDSIssuedGrid.Clear();
	}

	public void GridIssuedFill()
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[2];
		string text = "";
		text = "SELECT Issue_Item.form_no, [date], item_code, Item.name AS item_name, Item.unit_measure, Issue_Item_Detail.qty, Issue_Item_Detail.cost, Issue_Item_Detail.amount, Issue_Item_Detail.remark  FROM Issue_Item INNER JOIN Issue_Item_Detail ON Issue_Item.form_no = Issue_Item_Detail.form_no INNER JOIN Item ON Issue_Item_Detail.item_code = Item.code WHERE state = 0 AND employee_code = " + Conversions.ToString(intPublicEmployeeCode);
		myDAIssuedGrid = new SqlDataAdapter(text, selectConnection);
		myDAIssuedGrid.Fill(myDSIssuedGrid, "Employee_Issued_Item");
		array[0] = myDSIssuedGrid.Tables[0].Columns["form_no"];
		array[1] = myDSIssuedGrid.Tables[0].Columns["item_code"];
		myDSIssuedGrid.Tables[0].PrimaryKey = array;
		grdIssuedItem.DataSource = myDSIssuedGrid;
	}

	public void GridMemoDelete()
	{
		myDSMemoGrid.Clear();
	}

	public void GridMemoFill()
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		DataColumn[] array = new DataColumn[2];
		sqlCommand.CommandText = "SELECT 'Memo' AS document_type, Memo.form_no, CASE type WHEN 'N' THEN 'NTE' WHEN 'D' THEN 'NOD' END AS memo_type, RTRIM(memo_no) AS memo_no, [date], RTRIM(sender) AS sender, RTRIM(subject) AS subject, file_path FROM Memo INNER JOIN Memo_Employee ON Memo.form_no = Memo_Employee.form_no WHERE Memo_Employee.employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " UNION SELECT 'Employee Explanation' AS document_type, Employee_Explanation.form_no, '' AS memo_type, RTRIM(memo_no) AS memo_no, Employee_Explanation.[date], '' AS sender, RTRIM(subject) AS subject, Employee_Explanation.file_path FROM Employee_Explanation INNER JOIN Memo ON Employee_Explanation.nte_form_no = Memo.form_no WHERE employee_code = " + Conversions.ToString(intPublicEmployeeCode);
		myDAMemoGrid = new SqlDataAdapter(sqlCommand.CommandText, selectConnection);
		myDSMemoGrid.Clear();
		myDAMemoGrid.Fill(myDSMemoGrid, "Memo");
		array[0] = myDSMemoGrid.Tables["Memo"].Columns["document_type"];
		array[1] = myDSMemoGrid.Tables["Memo"].Columns["form_no"];
		myDSMemoGrid.Tables["Memo"].PrimaryKey = array;
		grdMemo.DataSource = myDSMemoGrid;
		dblGridMemoCount = grdMemo.RowCount;
		if (grdMemo.RowCount > 0)
		{
			btnPreviewMemo.Enabled = true;
		}
		else
		{
			btnPreviewMemo.Enabled = false;
		}
	}

	public void GridLoanDelete()
	{
		myDSLoanGrid.Clear();
	}

	public void GridLoanFill()
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[3];
		string text = "";
		text = "SELECT employee_code, 'Company Loan' AS loan_type, form_no, date_granted, '' AS [type], RTRIM(remark) AS reference_no, amount_loan, 0 AS interest, amount_paid, amount_loan - amount_paid AS balance, '' AS picture_path FROM Company_Loan WHERE amount_loan <> amount_paid AND employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " UNION SELECT employee_code, 'Pagibig Loan' AS loan_type, form_no, date_granted, CASE [type] WHEN 'C' THEN 'Calamity Loan' WHEN 'R' THEN 'Regular' WHEN 'P' THEN 'Special Loan' END AS [type], reference_no, amount_loan, interest, amount_paid, (amount_loan + interest) - amount_paid AS balance, RTRIM(picture_path) AS picture_path FROM Pagibig_Loan WHERE (amount_loan + interest) <> amount_paid AND employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " UNION SELECT employee_code, 'SSS Loan' AS loan_type, form_no, date_granted, CASE [type] WHEN 'S' THEN 'Salary Loan' WHEN 'C' THEN 'Calamity Loan' WHEN 'E' THEN 'Educational Loan' WHEN 'M' THEN 'Emergency Loan' WHEN 'I' THEN 'Stock Investment Loan' END AS [type], reference_no, amount_loan, interest, amount_paid, (amount_loan + interest) - amount_paid AS balance, RTRIM(picture_path) AS picture_path FROM SSS_Loan WHERE (amount_loan + interest) <> amount_paid AND employee_code = " + Conversions.ToString(intPublicEmployeeCode);
		myDALoanGrid = new SqlDataAdapter(text, selectConnection);
		myDALoanGrid.Fill(myDSLoanGrid, "Employee_Loan");
		array[0] = myDSLoanGrid.Tables[0].Columns["employee_code"];
		array[1] = myDSLoanGrid.Tables[0].Columns["loan_type"];
		array[2] = myDSLoanGrid.Tables[0].Columns["form_no"];
		myDSLoanGrid.Tables[0].PrimaryKey = array;
		grdLoan.DataSource = myDSLoanGrid;
	}

	public void LoadDetail()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string text = "";
		GridIssuedDelete();
		GridIssuedFill();
		GridMemoDelete();
		GridMemoFill();
		GridLoanDelete();
		GridLoanFill();
		text = "SELECT amount_loan - amount_paid AS balance FROM Company_Loan WHERE amount_loan <> amount_paid AND employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " UNION SELECT (amount_loan + interest) - amount_paid AS balance FROM Pagibig_Loan WHERE (amount_loan + interest) <> amount_paid AND employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " UNION SELECT employee_code, 'SSS Loan' AS loan_type, form_no, entry_date, date_granted, CASE [type] WHEN 'S' THEN 'Salary Loan' WHEN 'C' THEN 'Calamity Loan' WHEN 'E' THEN 'Educational Loan' WHEN 'M' THEN 'Emergency Loan' WHEN 'I' THEN 'Stock Investment Loan' END AS [type], reference_no, amount_loan, interest, amount_paid, (amount_loan + interest) - amount_paid AS balance FROM SSS_Loan WHERE (amount_loan + interest) <> amount_paid AND employee_code = " + Conversions.ToString(intPublicEmployeeCode);
		text = "SELECT employee_code, SUM(balance) AS balance FROM (SELECT employee_code, SUM(amount_loan - amount_paid) AS balance FROM Company_Loan WHERE amount_loan <> amount_paid AND employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " GROUP BY employee_code UNION SELECT employee_code, SUM(amount_loan + interest - amount_paid) AS balance FROM Pagibig_Loan WHERE amount_loan <> amount_paid AND employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " GROUP BY employee_code UNION SELECT employee_code, SUM(amount_loan + interest - amount_paid) AS balance FROM SSS_Loan WHERE amount_loan <> amount_paid AND employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " GROUP BY employee_code) AS Employee_Outstanding GROUP BY employee_code";
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = text;
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			lblBalanceData.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(1)), "#,##0.00");
		}
		else
		{
			lblBalanceData.Text = "0.00";
		}
		sqlDataReader.Close();
		text = "SELECT SUM(amount) FROM Issue_Item INNER JOIN Issue_Item_Detail ON Issue_Item.form_no = Issue_Item_Detail.form_no WHERE state = 0 AND employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " GROUP BY employee_code";
		sqlCommand.CommandText = text;
		sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			lblIssuedBalanceData.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)), "#,##0.00");
		}
		else
		{
			lblIssuedBalanceData.Text = "0.00";
		}
		sqlDataReader.Close();
		sqlConnection.Close();
	}

	public void GridDelete()
	{
		myDSGrid.Clear();
	}

	public void GridFill(decimal intCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[2];
		myDAGrid = new SqlDataAdapter("SELECT employee_code, RTRIM(file_remark) AS file_remark, RTRIM(file_path) AS file_path FROM Employee_File WHERE employee_code = " + Conversions.ToString(intCodeNumber) + " ORDER BY file_remark", selectConnection);
		myDAGrid.Fill(myDSGrid, "Employee_File");
		array[0] = myDSGrid.Tables[0].Columns["employee_code"];
		array[1] = myDSGrid.Tables[0].Columns["file_remark"];
		myDSGrid.Tables[0].PrimaryKey = array;
		grdDigital.DataSource = myDSGrid;
		RefreshButton();
	}

	public void GridUpdatePrimaryKey(int intCode)
	{
		checked
		{
			int num = myDSGrid.Tables["Employee_File"].Rows.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				myDSGrid.Tables["Employee_File"].Rows[i][0] = intCode;
			}
		}
	}

	public void FillDatabaseRecord(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		string[] array = new string[3] { "INSERT INTO Employee_File (employee_code, file_remark, file_path) VALUES (@employee_code, @file_remark, @file_path)", "UPDATE Employee_File SET file_path = @file_path WHERE employee_code = @employee_code AND file_remark = @file_remark", "DELETE Employee_File WHERE employee_code = @employee_code AND file_remark = @file_remark" };
		int num = 0;
		do
		{
			SqlCommand sqlCommand = new SqlCommand(array[num], myConnection, mySQLTransaction);
			sqlCommand.Parameters.Add("@employee_code", SqlDbType.Int, 4, "employee_code");
			sqlCommand.Parameters.Add("@file_remark", SqlDbType.Char, 50, "file_remark");
			sqlCommand.Parameters.Add("@file_path", SqlDbType.Char, 500, "file_path");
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
			myDAGrid.Update(myDSGrid.GetChanges(), "Employee_File");
		}
	}

	public override void RecordIn()
	{
		object[] array = new object[2];
		bool blnPass = true;
		DataTable dataTable = myDSGrid.Tables["Employee_File"];
		txtFileRemark.Text = Strings.Replace(txtFileRemark.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtFilePath.Text = Strings.Replace(txtFilePath.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		string strFieldName = lblFileRemark.Text;
		TextBox o = txtFileRemark;
		modValidation.NotBlank(strFieldName, ref blnPass, ref o);
		txtFileRemark = (ccTextBox)o;
		string strFieldName2 = lblFilePath.Text;
		o = txtFilePath;
		modValidation.NotBlank(strFieldName2, ref blnPass, ref o);
		txtFilePath = (ccTextBox)o;
		if (blnPass && !modFileProperty.IsExistFilename(txtFilePath.Text.Trim()))
		{
			blnPass = false;
			modMessages.FileNotExistError("FILE PATH");
			txtFilePath.Focus();
		}
		if (blnPass)
		{
			array[0] = intPublicEmployeeCode;
			array[1] = txtFileRemark.Text.Trim();
			DataRow dataRow = dataTable.Rows.Find(array);
			if (dataRow != null)
			{
				modMessages.ItemInError();
				txtFileRemark.Focus();
				return;
			}
			dataRow = dataTable.NewRow();
			dataRow["employee_code"] = intPublicEmployeeCode;
			dataRow["file_remark"] = txtFileRemark.Text.Trim();
			dataRow["file_path"] = txtFilePath.Text.Trim();
			dataTable.Rows.Add(dataRow);
			RefreshButton();
			txtFileRemark.Clear();
			txtFilePath.Clear();
			txtFileRemark.Focus();
		}
	}

	public override void RecordOut()
	{
		object[] array = new object[2];
		DataTable dataTable = myDSGrid.Tables["Employee_File"];
		array[0] = RuntimeHelpers.GetObjectValue(grdDigital[0, grdDigital.CurrentCell.RowIndex].Value);
		array[1] = RuntimeHelpers.GetObjectValue(grdDigital[1, grdDigital.CurrentCell.RowIndex].Value);
		txtFileRemark.Text = Conversions.ToString(grdDigital[1, grdDigital.CurrentCell.RowIndex].Value);
		txtFilePath.Text = Conversions.ToString(grdDigital[2, grdDigital.CurrentCell.RowIndex].Value);
		dataTable.Rows.Find(array)?.Delete();
		RefreshButton();
		txtFileRemark.Focus();
	}

	public void RefreshButton()
	{
		if (grdDigital.RowCount > 0)
		{
			btnArrowUp.Enabled = true;
			btnPreviewFile.Enabled = true;
		}
		else
		{
			btnArrowUp.Enabled = false;
			btnPreviewFile.Enabled = false;
		}
	}

	public void ValidateData(ref bool blnPass)
	{
	}

	private void btnFile_Click(object sender, EventArgs e)
	{
		if (SaveFileDialog.ShowDialog() == DialogResult.OK)
		{
			txtFilePath.Text = SaveFileDialog.FileName;
		}
	}

	private void btnPreviewFile_Click(object sender, EventArgs e)
	{
		string text = "";
		if (grdDigital.CurrentRow != null)
		{
			text = Conversions.ToString(grdDigital[2, grdDigital.CurrentCell.RowIndex].Value);
		}
		try
		{
			if (File.Exists(text))
			{
				Process.Start(text);
			}
			else
			{
				modMessages.FileNotExistError("File");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Error opening Image or PDF: " + ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnPreviewMemo_Click(object sender, EventArgs e)
	{
		string text = "";
		if (grdMemo.CurrentRow != null)
		{
			text = Conversions.ToString(grdMemo[7, grdMemo.CurrentCell.RowIndex].Value);
		}
		try
		{
			if (File.Exists(text))
			{
				Process.Start(text);
			}
			else
			{
				modMessages.FileNotExistError("File");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Error opening Image or PDF: " + ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnDigital_Click(object sender, EventArgs e)
	{
		ClearPanel();
		pnlDigitalFile.Visible = true;
		btnArrowDown.Visible = true;
		btnArrowUp.Visible = true;
	}

	private void btnCompany_Click(object sender, EventArgs e)
	{
		ClearPanel();
		pnlMemo.Visible = true;
	}

	private void btnLoanInfo_Click(object sender, EventArgs e)
	{
		ClearPanel();
		pnlLoan.Visible = true;
	}

	private void btnIssuedItem_Click(object sender, EventArgs e)
	{
		ClearPanel();
		pnlIssuedItem.Visible = true;
	}

	private void frmRFEmployeeDocuments_Load(object sender, EventArgs e)
	{
		txtFileRemark.lblAssign = lblFileRemark;
		txtFilePath.lblAssign = lblFilePath;
	}
}
