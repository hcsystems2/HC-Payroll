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
public class frmTSIssueItem : frmAUV
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("grdDetail")]
	private DataGridView _grdDetail;

	[CompilerGenerated]
	[AccessedThroughProperty("lblInvoiceNumber")]
	private Label _lblInvoiceNumber;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFormNo")]
	private Label _lblFormNo;

	[CompilerGenerated]
	[AccessedThroughProperty("btnSearchEmployee")]
	private ccSearchButton _btnSearchEmployee;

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
	[AccessedThroughProperty("lblDate")]
	private Label _lblDate;

	[CompilerGenerated]
	[AccessedThroughProperty("lblTotalData")]
	private Label _lblTotalData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblTotal")]
	private Label _lblTotal;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbItem")]
	private ComboBox _cmbItem;

	[CompilerGenerated]
	[AccessedThroughProperty("lblUnitData")]
	private Label _lblUnitData;

	[CompilerGenerated]
	[AccessedThroughProperty("txtCost")]
	private ccTextBox _txtCost;

	[CompilerGenerated]
	[AccessedThroughProperty("txtRemark")]
	private ccTextBox _txtRemark;

	[CompilerGenerated]
	[AccessedThroughProperty("txtQty")]
	private ccTextBox _txtQty;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDateData")]
	private Label _lblDateData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblItemCode")]
	private Label _lblItemCode;

	[CompilerGenerated]
	[AccessedThroughProperty("lblVoid")]
	private Label _lblVoid;

	[CompilerGenerated]
	[AccessedThroughProperty("picLock")]
	private PictureBox _picLock;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlRemark")]
	private Panel _pnlRemark;

	[CompilerGenerated]
	[AccessedThroughProperty("lblRemarkAll")]
	private Label _lblRemarkAll;

	[CompilerGenerated]
	[AccessedThroughProperty("txtRemarkAll")]
	private TextBox _txtRemarkAll;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[CompilerGenerated]
	[AccessedThroughProperty("lblProduct")]
	private Label _lblProduct;

	[CompilerGenerated]
	[AccessedThroughProperty("lblInQty")]
	private Label _lblInQty;

	[CompilerGenerated]
	[AccessedThroughProperty("lblUnit")]
	private Label _lblUnit;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCost")]
	private Label _lblCost;

	[CompilerGenerated]
	[AccessedThroughProperty("lblRemark")]
	private Label _lblRemark;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAmountData")]
	private Label _lblAmountData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAmount")]
	private Label _lblAmount;

	[CompilerGenerated]
	[AccessedThroughProperty("colItemCode")]
	private DataGridViewTextBoxColumn _colItemCode;

	[CompilerGenerated]
	[AccessedThroughProperty("colItemName")]
	private DataGridViewTextBoxColumn _colItemName;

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
	[AccessedThroughProperty("colFormNo")]
	private DataGridViewTextBoxColumn _colFormNo;

	[CompilerGenerated]
	[AccessedThroughProperty("btnPrint")]
	private ccDocumentButton _btnPrint;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRefresh")]
	private ccSearchButton _btnRefresh;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlNote")]
	private Panel _pnlNote;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNote")]
	private Label _lblNote;

	[CompilerGenerated]
	[AccessedThroughProperty("picRefresh")]
	private PictureBox _picRefresh;

	[CompilerGenerated]
	[AccessedThroughProperty("lbl1")]
	private Label _lbl1;

	[CompilerGenerated]
	[AccessedThroughProperty("lbl2")]
	private Label _lbl2;

	private bool blnPass;

	private SqlDataAdapter myDAGrid;

	private DataSet myDSGrid;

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

	internal virtual Label lblInvoiceNumber
	{
		[CompilerGenerated]
		get
		{
			return _lblInvoiceNumber;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblInvoiceNumber = value;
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

	internal virtual ccSearchButton btnSearchEmployee
	{
		[CompilerGenerated]
		get
		{
			return _btnSearchEmployee;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnSearchEmployee_Click;
			ccSearchButton ccSearchButton2 = _btnSearchEmployee;
			if (ccSearchButton2 != null)
			{
				ccSearchButton2.Click -= value2;
			}
			_btnSearchEmployee = value;
			ccSearchButton2 = _btnSearchEmployee;
			if (ccSearchButton2 != null)
			{
				ccSearchButton2.Click += value2;
			}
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
			_cmbEmployee = value;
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

	internal virtual Label lblTotalData
	{
		[CompilerGenerated]
		get
		{
			return _lblTotalData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblTotalData = value;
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

	internal virtual ComboBox cmbItem
	{
		[CompilerGenerated]
		get
		{
			return _cmbItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = cmbItem_SelectedValueChanged;
			ComboBox comboBox = _cmbItem;
			if (comboBox != null)
			{
				comboBox.SelectedValueChanged -= value2;
			}
			_cmbItem = value;
			comboBox = _cmbItem;
			if (comboBox != null)
			{
				comboBox.SelectedValueChanged += value2;
			}
		}
	}

	internal virtual Label lblUnitData
	{
		[CompilerGenerated]
		get
		{
			return _lblUnitData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblUnitData = value;
		}
	}

	internal virtual ccTextBox txtCost
	{
		[CompilerGenerated]
		get
		{
			return _txtCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = txtCost_TextChanged;
			ccTextBox ccTextBox2 = _txtCost;
			if (ccTextBox2 != null)
			{
				ccTextBox2.TextChanged -= value2;
			}
			_txtCost = value;
			ccTextBox2 = _txtCost;
			if (ccTextBox2 != null)
			{
				ccTextBox2.TextChanged += value2;
			}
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

	internal virtual ccTextBox txtQty
	{
		[CompilerGenerated]
		get
		{
			return _txtQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = txtQty_TextChanged;
			ccTextBox ccTextBox2 = _txtQty;
			if (ccTextBox2 != null)
			{
				ccTextBox2.TextChanged -= value2;
			}
			_txtQty = value;
			ccTextBox2 = _txtQty;
			if (ccTextBox2 != null)
			{
				ccTextBox2.TextChanged += value2;
			}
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

	internal virtual Label lblItemCode
	{
		[CompilerGenerated]
		get
		{
			return _lblItemCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblItemCode = value;
		}
	}

	internal virtual Label lblVoid
	{
		[CompilerGenerated]
		get
		{
			return _lblVoid;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblVoid = value;
		}
	}

	protected virtual PictureBox picLock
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

	internal virtual Panel pnlRemark
	{
		[CompilerGenerated]
		get
		{
			return _pnlRemark;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlRemark = value;
		}
	}

	internal virtual Label lblRemarkAll
	{
		[CompilerGenerated]
		get
		{
			return _lblRemarkAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblRemarkAll = value;
		}
	}

	internal virtual TextBox txtRemarkAll
	{
		[CompilerGenerated]
		get
		{
			return _txtRemarkAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtRemarkAll = value;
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

	internal virtual Label lblProduct
	{
		[CompilerGenerated]
		get
		{
			return _lblProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblProduct = value;
		}
	}

	internal virtual Label lblInQty
	{
		[CompilerGenerated]
		get
		{
			return _lblInQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblInQty = value;
		}
	}

	internal virtual Label lblUnit
	{
		[CompilerGenerated]
		get
		{
			return _lblUnit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblUnit = value;
		}
	}

	internal virtual Label lblCost
	{
		[CompilerGenerated]
		get
		{
			return _lblCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCost = value;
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

	internal virtual Label lblAmountData
	{
		[CompilerGenerated]
		get
		{
			return _lblAmountData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAmountData = value;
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

	internal virtual DataGridViewTextBoxColumn colItemName
	{
		[CompilerGenerated]
		get
		{
			return _colItemName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colItemName = value;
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

	internal virtual ccDocumentButton btnPrint
	{
		[CompilerGenerated]
		get
		{
			return _btnPrint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnPrint_Click;
			ccDocumentButton ccDocumentButton2 = _btnPrint;
			if (ccDocumentButton2 != null)
			{
				ccDocumentButton2.Click -= value2;
			}
			_btnPrint = value;
			ccDocumentButton2 = _btnPrint;
			if (ccDocumentButton2 != null)
			{
				ccDocumentButton2.Click += value2;
			}
		}
	}

	internal virtual ccSearchButton btnRefresh
	{
		[CompilerGenerated]
		get
		{
			return _btnRefresh;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnReset_Click;
			ccSearchButton ccSearchButton2 = _btnRefresh;
			if (ccSearchButton2 != null)
			{
				ccSearchButton2.Click -= value2;
			}
			_btnRefresh = value;
			ccSearchButton2 = _btnRefresh;
			if (ccSearchButton2 != null)
			{
				ccSearchButton2.Click += value2;
			}
		}
	}

	internal virtual Panel pnlNote
	{
		[CompilerGenerated]
		get
		{
			return _pnlNote;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlNote = value;
		}
	}

	internal virtual Label lblNote
	{
		[CompilerGenerated]
		get
		{
			return _lblNote;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNote = value;
		}
	}

	internal virtual PictureBox picRefresh
	{
		[CompilerGenerated]
		get
		{
			return _picRefresh;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_picRefresh = value;
		}
	}

	internal virtual Label lbl1
	{
		[CompilerGenerated]
		get
		{
			return _lbl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lbl1 = value;
		}
	}

	internal virtual Label lbl2
	{
		[CompilerGenerated]
		get
		{
			return _lbl2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lbl2 = value;
		}
	}

	public frmTSIssueItem()
	{
		Activated += frmTSIssuemItem_Activated;
		Load += frmTSIssueItem_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payroll_App.frmTSIssueItem));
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
		this._grdDetail = new System.Windows.Forms.DataGridView();
		this._colItemCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colRemark = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colFormNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._lblInvoiceNumber = new System.Windows.Forms.Label();
		this._lblFormNo = new System.Windows.Forms.Label();
		this._btnSearchEmployee = new Payroll_App.ccSearchButton();
		this._cmbEmployee = new System.Windows.Forms.ComboBox();
		this._lblEmployee = new System.Windows.Forms.Label();
		this._dtpDate = new System.Windows.Forms.DateTimePicker();
		this._lblDate = new System.Windows.Forms.Label();
		this._lblTotalData = new System.Windows.Forms.Label();
		this._lblTotal = new System.Windows.Forms.Label();
		this._pnlData = new System.Windows.Forms.Panel();
		this._btnRefresh = new Payroll_App.ccSearchButton();
		this._cmbItem = new System.Windows.Forms.ComboBox();
		this._lblUnitData = new System.Windows.Forms.Label();
		this._txtCost = new Payroll_App.ccTextBox();
		this._txtRemark = new Payroll_App.ccTextBox();
		this._txtQty = new Payroll_App.ccTextBox();
		this._lblDateData = new System.Windows.Forms.Label();
		this._lblItemCode = new System.Windows.Forms.Label();
		this._lblVoid = new System.Windows.Forms.Label();
		this._picLock = new System.Windows.Forms.PictureBox();
		this._pnlRemark = new System.Windows.Forms.Panel();
		this._lblRemarkAll = new System.Windows.Forms.Label();
		this._txtRemarkAll = new System.Windows.Forms.TextBox();
		this._lblCode = new System.Windows.Forms.Label();
		this._lblProduct = new System.Windows.Forms.Label();
		this._lblInQty = new System.Windows.Forms.Label();
		this._lblUnit = new System.Windows.Forms.Label();
		this._lblCost = new System.Windows.Forms.Label();
		this._lblRemark = new System.Windows.Forms.Label();
		this._lblAmountData = new System.Windows.Forms.Label();
		this._lblAmount = new System.Windows.Forms.Label();
		this._btnPrint = new Payroll_App.ccDocumentButton();
		this._pnlNote = new System.Windows.Forms.Panel();
		this._lblNote = new System.Windows.Forms.Label();
		this._picRefresh = new System.Windows.Forms.PictureBox();
		this._lbl1 = new System.Windows.Forms.Label();
		this._lbl2 = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this._grdDetail).BeginInit();
		this._pnlData.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._picLock).BeginInit();
		this._pnlRemark.SuspendLayout();
		this._pnlNote.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._picRefresh).BeginInit();
		base.SuspendLayout();
		this.btnAdd.FlatAppearance.BorderSize = 0;
		this.btnAdd.Location = new System.Drawing.Point(786, 663);
		this.btnAdd.TabIndex = 9;
		this.btnUpdate.FlatAppearance.BorderSize = 0;
		this.btnUpdate.Location = new System.Drawing.Point(786, 663);
		this.btnUpdate.TabIndex = 10;
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(872, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(842, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(824, 25);
		this.btnTitle.Text = " TRANSACTION - ISSUE ITEM";
		this.btnVoid.FlatAppearance.BorderSize = 0;
		this.btnVoid.Location = new System.Drawing.Point(12, 663);
		this.btnVoid.TabIndex = 11;
		this.btnArrowDown.FlatAppearance.BorderSize = 0;
		this.btnArrowDown.Location = new System.Drawing.Point(872, 377);
		this.btnArrowDown.TabIndex = 7;
		this.btnArrowUp.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnArrowUp.BackgroundImage");
		this.btnArrowUp.FlatAppearance.BorderSize = 0;
		this.btnArrowUp.Location = new System.Drawing.Point(872, 347);
		this.btnArrowUp.TabIndex = 6;
		this.btnF5.FlatAppearance.BorderSize = 0;
		this.btnF5.Location = new System.Drawing.Point(666, 14);
		this.btnF2.FlatAppearance.BorderSize = 0;
		this.btnF2.Location = new System.Drawing.Point(759, 14);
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
		this._grdDetail.Columns.AddRange(this._colItemCode, this._colItemName, this._colUnit, this._colQty, this._colCost, this._colAmount, this._colRemark, this._colFormNo);
		this._grdDetail.DataMember = "Issue_Item_Detail";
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
		this._grdDetail.Location = new System.Drawing.Point(12, 205);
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
		this._grdDetail.Size = new System.Drawing.Size(854, 357);
		this._grdDetail.TabIndex = 5;
		this._grdDetail.TabStop = false;
		this._colItemCode.DataPropertyName = "item_code";
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colItemCode.DefaultCellStyle = dataGridViewCellStyle6;
		this._colItemCode.HeaderText = "ITEM CODE";
		this._colItemCode.Name = "colItemCode";
		this._colItemCode.ReadOnly = true;
		this._colItemCode.Width = 95;
		this._colItemName.DataPropertyName = "item_name";
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._colItemName.DefaultCellStyle = dataGridViewCellStyle7;
		this._colItemName.HeaderText = "ITEM NAME";
		this._colItemName.Name = "colItemName";
		this._colItemName.ReadOnly = true;
		this._colItemName.Width = 205;
		this._colUnit.DataPropertyName = "unit_measure";
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colUnit.DefaultCellStyle = dataGridViewCellStyle8;
		this._colUnit.HeaderText = "UNIT";
		this._colUnit.Name = "colUnit";
		this._colUnit.ReadOnly = true;
		this._colUnit.Width = 55;
		this._colQty.DataPropertyName = "qty";
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle9.Format = "#,###";
		this._colQty.DefaultCellStyle = dataGridViewCellStyle9;
		this._colQty.HeaderText = "QTY";
		this._colQty.Name = "colQty";
		this._colQty.ReadOnly = true;
		this._colQty.Width = 105;
		this._colCost.DataPropertyName = "cost";
		dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle10.Format = "#,##0.00";
		this._colCost.DefaultCellStyle = dataGridViewCellStyle10;
		this._colCost.HeaderText = "COST";
		this._colCost.Name = "colCost";
		this._colCost.ReadOnly = true;
		this._colCost.Width = 105;
		this._colAmount.DataPropertyName = "amount";
		dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle11.Format = "#,##0.00";
		this._colAmount.DefaultCellStyle = dataGridViewCellStyle11;
		this._colAmount.HeaderText = "AMOUNT";
		this._colAmount.Name = "colAmount";
		this._colAmount.ReadOnly = true;
		this._colAmount.Width = 105;
		this._colRemark.DataPropertyName = "remark";
		this._colRemark.HeaderText = "REMARK";
		this._colRemark.Name = "colRemark";
		this._colRemark.ReadOnly = true;
		this._colRemark.Width = 155;
		this._colFormNo.DataPropertyName = "form_no";
		this._colFormNo.HeaderText = "FORM NO.";
		this._colFormNo.Name = "colFormNo";
		this._colFormNo.ReadOnly = true;
		this._colFormNo.Visible = false;
		this._lblInvoiceNumber.BackColor = System.Drawing.Color.White;
		this._lblInvoiceNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblInvoiceNumber.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblInvoiceNumber.Location = new System.Drawing.Point(117, 12);
		this._lblInvoiceNumber.Name = "lblInvoiceNumber";
		this._lblInvoiceNumber.Size = new System.Drawing.Size(90, 23);
		this._lblInvoiceNumber.TabIndex = 131;
		this._lblInvoiceNumber.Text = "NEW";
		this._lblInvoiceNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblFormNo.AutoSize = true;
		this._lblFormNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFormNo.Location = new System.Drawing.Point(16, 15);
		this._lblFormNo.Name = "lblFormNo";
		this._lblFormNo.Size = new System.Drawing.Size(58, 15);
		this._lblFormNo.TabIndex = 132;
		this._lblFormNo.Text = "Form No.";
		this._btnSearchEmployee.BackColor = System.Drawing.Color.Transparent;
		this._btnSearchEmployee.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnSearchEmployee.BackgroundImage");
		this._btnSearchEmployee.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnSearchEmployee.FlatAppearance.BorderSize = 0;
		this._btnSearchEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnSearchEmployee.ForeColor = System.Drawing.Color.Black;
		this._btnSearchEmployee.Location = new System.Drawing.Point(87, 42);
		this._btnSearchEmployee.Name = "btnSearchEmployee";
		this._btnSearchEmployee.Size = new System.Drawing.Size(24, 24);
		this._btnSearchEmployee.TabIndex = 1;
		this._btnSearchEmployee.Text = "                                       &S";
		this._btnSearchEmployee.UseVisualStyleBackColor = false;
		this._cmbEmployee.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbEmployee.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbEmployee.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbEmployee.DisplayMember = "name";
		this._cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbEmployee.ForeColor = System.Drawing.Color.Black;
		this._cmbEmployee.Location = new System.Drawing.Point(117, 44);
		this._cmbEmployee.Name = "cmbEmployee";
		this._cmbEmployee.Size = new System.Drawing.Size(315, 23);
		this._cmbEmployee.TabIndex = 2;
		this._cmbEmployee.ValueMember = "code";
		this._lblEmployee.AutoSize = true;
		this._lblEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEmployee.Location = new System.Drawing.Point(18, 47);
		this._lblEmployee.Name = "lblEmployee";
		this._lblEmployee.Size = new System.Drawing.Size(61, 15);
		this._lblEmployee.TabIndex = 135;
		this._lblEmployee.Text = "Employee";
		this._dtpDate.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDate.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpDate.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpDate.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpDate.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpDate.CustomFormat = "MM/dd/yyyy";
		this._dtpDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpDate.Location = new System.Drawing.Point(342, 12);
		this._dtpDate.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
		this._dtpDate.Name = "dtpDate";
		this._dtpDate.Size = new System.Drawing.Size(90, 23);
		this._dtpDate.TabIndex = 0;
		this._dtpDate.Value = new System.DateTime(2017, 10, 19, 0, 0, 0, 0);
		this._lblDate.AutoSize = true;
		this._lblDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDate.Location = new System.Drawing.Point(273, 15);
		this._lblDate.Name = "lblDate";
		this._lblDate.Size = new System.Drawing.Size(70, 15);
		this._lblDate.TabIndex = 137;
		this._lblDate.Text = "Issued Date";
		this._lblTotalData.BackColor = System.Drawing.Color.White;
		this._lblTotalData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblTotalData.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblTotalData.Location = new System.Drawing.Point(579, 568);
		this._lblTotalData.Name = "lblTotalData";
		this._lblTotalData.Size = new System.Drawing.Size(105, 23);
		this._lblTotalData.TabIndex = 138;
		this._lblTotalData.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this._lblTotal.AutoSize = true;
		this._lblTotal.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblTotal.Location = new System.Drawing.Point(540, 572);
		this._lblTotal.Name = "lblTotal";
		this._lblTotal.Size = new System.Drawing.Size(33, 15);
		this._lblTotal.TabIndex = 139;
		this._lblTotal.Text = "Total";
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._btnRefresh);
		this._pnlData.Controls.Add(this._lblInvoiceNumber);
		this._pnlData.Controls.Add(this._lblFormNo);
		this._pnlData.Controls.Add(this._lblDate);
		this._pnlData.Controls.Add(this._cmbEmployee);
		this._pnlData.Controls.Add(this._dtpDate);
		this._pnlData.Controls.Add(this._lblEmployee);
		this._pnlData.Controls.Add(this._btnSearchEmployee);
		this._pnlData.Location = new System.Drawing.Point(179, 65);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(482, 82);
		this._pnlData.TabIndex = 0;
		this._btnRefresh.BackColor = System.Drawing.Color.Transparent;
		this._btnRefresh.BackgroundImage = Payroll_App.My.Resources.Resources.Reverse;
		this._btnRefresh.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRefresh.ForeColor = System.Drawing.Color.Black;
		this._btnRefresh.Location = new System.Drawing.Point(438, 11);
		this._btnRefresh.Name = "btnRefresh";
		this._btnRefresh.Size = new System.Drawing.Size(24, 24);
		this._btnRefresh.TabIndex = 138;
		this._btnRefresh.Text = "                                       &S";
		this._btnRefresh.UseVisualStyleBackColor = false;
		this._cmbItem.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbItem.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbItem.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbItem.DisplayMember = "name";
		this._cmbItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbItem.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbItem.ForeColor = System.Drawing.Color.Black;
		this._cmbItem.Location = new System.Drawing.Point(110, 176);
		this._cmbItem.Name = "cmbItem";
		this._cmbItem.Size = new System.Drawing.Size(200, 23);
		this._cmbItem.TabIndex = 1;
		this._cmbItem.ValueMember = "code";
		this._lblUnitData.BackColor = System.Drawing.Color.White;
		this._lblUnitData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblUnitData.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblUnitData.Location = new System.Drawing.Point(316, 177);
		this._lblUnitData.Name = "lblUnitData";
		this._lblUnitData.Size = new System.Drawing.Size(50, 23);
		this._lblUnitData.TabIndex = 141;
		this._lblUnitData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._txtCost.BackColor = System.Drawing.Color.White;
		this._txtCost.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtCost.ForeColor = System.Drawing.Color.Black;
		this._txtCost.Location = new System.Drawing.Point(478, 176);
		this._txtCost.MaxLength = 50;
		this._txtCost.Name = "txtCost";
		this._txtCost.Size = new System.Drawing.Size(100, 23);
		this._txtCost.TabIndex = 3;
		this._txtCost.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtRemark.BackColor = System.Drawing.Color.White;
		this._txtRemark.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtRemark.ForeColor = System.Drawing.Color.Black;
		this._txtRemark.Location = new System.Drawing.Point(690, 176);
		this._txtRemark.MaxLength = 20;
		this._txtRemark.Name = "txtRemark";
		this._txtRemark.Size = new System.Drawing.Size(150, 23);
		this._txtRemark.TabIndex = 4;
		this._txtQty.BackColor = System.Drawing.Color.White;
		this._txtQty.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtQty.ForeColor = System.Drawing.Color.Black;
		this._txtQty.Location = new System.Drawing.Point(372, 177);
		this._txtQty.MaxLength = 50;
		this._txtQty.Name = "txtQty";
		this._txtQty.Size = new System.Drawing.Size(100, 23);
		this._txtQty.TabIndex = 2;
		this._txtQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblDateData.BackColor = System.Drawing.Color.White;
		this._lblDateData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblDateData.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDateData.Location = new System.Drawing.Point(12, 42);
		this._lblDateData.Name = "lblDateData";
		this._lblDateData.Size = new System.Drawing.Size(161, 20);
		this._lblDateData.TabIndex = 145;
		this._lblDateData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblDateData.Visible = false;
		this._lblItemCode.BackColor = System.Drawing.Color.White;
		this._lblItemCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblItemCode.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblItemCode.Location = new System.Drawing.Point(12, 176);
		this._lblItemCode.Name = "lblItemCode";
		this._lblItemCode.Size = new System.Drawing.Size(80, 23);
		this._lblItemCode.TabIndex = 146;
		this._lblItemCode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblVoid.BackColor = System.Drawing.Color.White;
		this._lblVoid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblVoid.Font = new System.Drawing.Font("Candara", 9f, System.Drawing.FontStyle.Bold);
		this._lblVoid.ForeColor = System.Drawing.Color.Crimson;
		this._lblVoid.Location = new System.Drawing.Point(786, 55);
		this._lblVoid.Name = "lblVoid";
		this._lblVoid.Size = new System.Drawing.Size(110, 21);
		this._lblVoid.TabIndex = 305;
		this._lblVoid.Text = "VOID!";
		this._lblVoid.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblVoid.Visible = false;
		this._picLock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._picLock.Image = Payroll_App.My.Resources.Resources.Lock;
		this._picLock.Location = new System.Drawing.Point(667, 65);
		this._picLock.Name = "picLock";
		this._picLock.Size = new System.Drawing.Size(50, 50);
		this._picLock.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		this._picLock.TabIndex = 367;
		this._picLock.TabStop = false;
		this._picLock.Visible = false;
		this._pnlRemark.BackColor = System.Drawing.Color.White;
		this._pnlRemark.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlRemark.Controls.Add(this._lblRemarkAll);
		this._pnlRemark.Controls.Add(this._txtRemarkAll);
		this._pnlRemark.Location = new System.Drawing.Point(12, 568);
		this._pnlRemark.Name = "pnlRemark";
		this._pnlRemark.Size = new System.Drawing.Size(350, 89);
		this._pnlRemark.TabIndex = 8;
		this._lblRemarkAll.BackColor = System.Drawing.Color.White;
		this._lblRemarkAll.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblRemarkAll.ForeColor = System.Drawing.Color.Black;
		this._lblRemarkAll.Location = new System.Drawing.Point(16, 5);
		this._lblRemarkAll.Name = "lblRemarkAll";
		this._lblRemarkAll.Size = new System.Drawing.Size(55, 21);
		this._lblRemarkAll.TabIndex = 11;
		this._lblRemarkAll.Text = "REMARK";
		this._lblRemarkAll.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._txtRemarkAll.AcceptsReturn = true;
		this._txtRemarkAll.BackColor = System.Drawing.Color.White;
		this._txtRemarkAll.ForeColor = System.Drawing.Color.Black;
		this._txtRemarkAll.Location = new System.Drawing.Point(19, 29);
		this._txtRemarkAll.MaxLength = 200;
		this._txtRemarkAll.Multiline = true;
		this._txtRemarkAll.Name = "txtRemarkAll";
		this._txtRemarkAll.Size = new System.Drawing.Size(315, 44);
		this._txtRemarkAll.TabIndex = 0;
		this._lblCode.BackColor = System.Drawing.Color.Transparent;
		this._lblCode.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCode.ForeColor = System.Drawing.Color.Black;
		this._lblCode.Location = new System.Drawing.Point(12, 157);
		this._lblCode.Name = "lblCode";
		this._lblCode.Size = new System.Drawing.Size(80, 16);
		this._lblCode.TabIndex = 371;
		this._lblCode.Text = "Code";
		this._lblCode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblProduct.BackColor = System.Drawing.Color.Transparent;
		this._lblProduct.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblProduct.Location = new System.Drawing.Point(110, 157);
		this._lblProduct.Name = "lblProduct";
		this._lblProduct.Size = new System.Drawing.Size(200, 16);
		this._lblProduct.TabIndex = 368;
		this._lblProduct.Text = "Item";
		this._lblProduct.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblInQty.BackColor = System.Drawing.Color.Transparent;
		this._lblInQty.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblInQty.ForeColor = System.Drawing.Color.Black;
		this._lblInQty.Location = new System.Drawing.Point(372, 158);
		this._lblInQty.Name = "lblInQty";
		this._lblInQty.Size = new System.Drawing.Size(100, 16);
		this._lblInQty.TabIndex = 369;
		this._lblInQty.Text = "Qty";
		this._lblInQty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblUnit.BackColor = System.Drawing.Color.Transparent;
		this._lblUnit.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblUnit.ForeColor = System.Drawing.Color.Black;
		this._lblUnit.Location = new System.Drawing.Point(317, 158);
		this._lblUnit.Name = "lblUnit";
		this._lblUnit.Size = new System.Drawing.Size(49, 16);
		this._lblUnit.TabIndex = 370;
		this._lblUnit.Text = "Unit";
		this._lblUnit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblCost.BackColor = System.Drawing.Color.Transparent;
		this._lblCost.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCost.ForeColor = System.Drawing.Color.Black;
		this._lblCost.Location = new System.Drawing.Point(478, 157);
		this._lblCost.Name = "lblCost";
		this._lblCost.Size = new System.Drawing.Size(100, 16);
		this._lblCost.TabIndex = 372;
		this._lblCost.Text = "Cost";
		this._lblCost.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblRemark.BackColor = System.Drawing.Color.Transparent;
		this._lblRemark.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblRemark.ForeColor = System.Drawing.Color.Black;
		this._lblRemark.Location = new System.Drawing.Point(690, 157);
		this._lblRemark.Name = "lblRemark";
		this._lblRemark.Size = new System.Drawing.Size(150, 16);
		this._lblRemark.TabIndex = 373;
		this._lblRemark.Text = "Remark";
		this._lblRemark.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblAmountData.BackColor = System.Drawing.Color.White;
		this._lblAmountData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblAmountData.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAmountData.ForeColor = System.Drawing.Color.Black;
		this._lblAmountData.Location = new System.Drawing.Point(584, 176);
		this._lblAmountData.Name = "lblAmountData";
		this._lblAmountData.Size = new System.Drawing.Size(100, 23);
		this._lblAmountData.TabIndex = 375;
		this._lblAmountData.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this._lblAmount.BackColor = System.Drawing.Color.Transparent;
		this._lblAmount.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAmount.ForeColor = System.Drawing.Color.Black;
		this._lblAmount.Location = new System.Drawing.Point(584, 158);
		this._lblAmount.Name = "lblAmount";
		this._lblAmount.Size = new System.Drawing.Size(100, 16);
		this._lblAmount.TabIndex = 374;
		this._lblAmount.Text = "Amount";
		this._lblAmount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._btnPrint.BackgroundImage = Payroll_App.My.Resources.Resources.Document;
		this._btnPrint.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnPrint.FlatAppearance.BorderSize = 0;
		this._btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnPrint.Location = new System.Drawing.Point(125, 65);
		this._btnPrint.Name = "btnPrint";
		this._btnPrint.Size = new System.Drawing.Size(48, 48);
		this._btnPrint.TabIndex = 376;
		this._btnPrint.UseVisualStyleBackColor = true;
		this._btnPrint.Visible = false;
		this._pnlNote.Controls.Add(this._lblNote);
		this._pnlNote.Controls.Add(this._picRefresh);
		this._pnlNote.Controls.Add(this._lbl1);
		this._pnlNote.Controls.Add(this._lbl2);
		this._pnlNote.Location = new System.Drawing.Point(372, 599);
		this._pnlNote.Name = "pnlNote";
		this._pnlNote.Size = new System.Drawing.Size(208, 58);
		this._pnlNote.TabIndex = 402;
		this._lblNote.AutoSize = true;
		this._lblNote.Font = new System.Drawing.Font("Calibri Light", 9.75f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNote.ForeColor = System.Drawing.Color.Black;
		this._lblNote.Location = new System.Drawing.Point(2, 0);
		this._lblNote.Name = "lblNote";
		this._lblNote.Size = new System.Drawing.Size(38, 15);
		this._lblNote.TabIndex = 396;
		this._lblNote.Text = "Note: ";
		this._picRefresh.BackgroundImage = Payroll_App.My.Resources.Resources.Reverse;
		this._picRefresh.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picRefresh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._picRefresh.Location = new System.Drawing.Point(47, 32);
		this._picRefresh.Name = "picRefresh";
		this._picRefresh.Size = new System.Drawing.Size(20, 20);
		this._picRefresh.TabIndex = 400;
		this._picRefresh.TabStop = false;
		this._lbl1.AutoSize = true;
		this._lbl1.Font = new System.Drawing.Font("Calibri Light", 9.75f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._lbl1.ForeColor = System.Drawing.Color.Black;
		this._lbl1.Location = new System.Drawing.Point(2, 17);
		this._lbl1.Name = "lbl1";
		this._lbl1.Size = new System.Drawing.Size(105, 15);
		this._lbl1.TabIndex = 398;
		this._lbl1.Text = "1. Input Issue Date";
		this._lbl2.AutoSize = true;
		this._lbl2.Font = new System.Drawing.Font("Calibri Light", 9.75f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._lbl2.ForeColor = System.Drawing.Color.Black;
		this._lbl2.Location = new System.Drawing.Point(2, 35);
		this._lbl2.Name = "lbl2";
		this._lbl2.Size = new System.Drawing.Size(198, 15);
		this._lbl2.TabIndex = 399;
		this._lbl2.Text = "2. Click          to refresh Employee List";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(910, 700);
		base.Controls.Add(this._pnlNote);
		base.Controls.Add(this._btnPrint);
		base.Controls.Add(this._lblAmountData);
		base.Controls.Add(this._lblAmount);
		base.Controls.Add(this._lblRemark);
		base.Controls.Add(this._lblCost);
		base.Controls.Add(this._lblCode);
		base.Controls.Add(this._lblProduct);
		base.Controls.Add(this._lblInQty);
		base.Controls.Add(this._lblUnit);
		base.Controls.Add(this._picLock);
		base.Controls.Add(this._lblVoid);
		base.Controls.Add(this._lblItemCode);
		base.Controls.Add(this._lblDateData);
		base.Controls.Add(this._txtQty);
		base.Controls.Add(this._txtRemark);
		base.Controls.Add(this._txtCost);
		base.Controls.Add(this._lblUnitData);
		base.Controls.Add(this._cmbItem);
		base.Controls.Add(this._lblTotal);
		base.Controls.Add(this._lblTotalData);
		base.Controls.Add(this._grdDetail);
		base.Controls.Add(this._pnlData);
		base.Controls.Add(this._pnlRemark);
		base.Name = "frmTSIssueItem";
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnF5, 0);
		base.Controls.SetChildIndex(this.btnF2, 0);
		base.Controls.SetChildIndex(this._pnlRemark, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this._grdDetail, 0);
		base.Controls.SetChildIndex(this._lblTotalData, 0);
		base.Controls.SetChildIndex(this._lblTotal, 0);
		base.Controls.SetChildIndex(this.btnUpdate, 0);
		base.Controls.SetChildIndex(this.btnAdd, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this.btnVoid, 0);
		base.Controls.SetChildIndex(this.btnArrowUp, 0);
		base.Controls.SetChildIndex(this.btnArrowDown, 0);
		base.Controls.SetChildIndex(this._cmbItem, 0);
		base.Controls.SetChildIndex(this._lblUnitData, 0);
		base.Controls.SetChildIndex(this._txtCost, 0);
		base.Controls.SetChildIndex(this._txtRemark, 0);
		base.Controls.SetChildIndex(this._txtQty, 0);
		base.Controls.SetChildIndex(this._lblDateData, 0);
		base.Controls.SetChildIndex(this._lblItemCode, 0);
		base.Controls.SetChildIndex(this._lblVoid, 0);
		base.Controls.SetChildIndex(this._picLock, 0);
		base.Controls.SetChildIndex(this._lblUnit, 0);
		base.Controls.SetChildIndex(this._lblInQty, 0);
		base.Controls.SetChildIndex(this._lblProduct, 0);
		base.Controls.SetChildIndex(this._lblCode, 0);
		base.Controls.SetChildIndex(this._lblCost, 0);
		base.Controls.SetChildIndex(this._lblRemark, 0);
		base.Controls.SetChildIndex(this._lblAmount, 0);
		base.Controls.SetChildIndex(this._lblAmountData, 0);
		base.Controls.SetChildIndex(this._btnPrint, 0);
		base.Controls.SetChildIndex(this._pnlNote, 0);
		((System.ComponentModel.ISupportInitialize)this._grdDetail).EndInit();
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._picLock).EndInit();
		this._pnlRemark.ResumeLayout(false);
		this._pnlRemark.PerformLayout();
		this._pnlNote.ResumeLayout(false);
		this._pnlNote.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._picRefresh).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public override void AdditionalAdd()
	{
		lblVoid.Visible = false;
		picLock.Visible = false;
		btnPrint.Visible = false;
	}

	public override void AdditionalEdit()
	{
		btnPrint.Visible = true;
	}

	private void ClearInfo()
	{
		btnVoid.Enabled = true;
		lblInvoiceNumber.Text = "NEW";
		lblDateData.Text = "";
		dtpDate.Value = DateAndTime.Now;
		cmbEmployee.SelectedIndex = 0;
		txtRemarkAll.Clear();
		cmbItem.SelectedIndex = 0;
		txtQty.Clear();
		txtRemark.Clear();
		GridDelete();
		ComboBox o = cmbEmployee;
		modFunctions.FillGlobalCombo("Employee", ref o, "", "", "");
		cmbEmployee = o;
		o = cmbItem;
		modFunctions.FillGlobalCombo("Item", ref o, "", "", "");
		cmbItem = o;
		RefreshButton();
	}

	private void DetermineDisplayTotal()
	{
		decimal num2;
		if (grdDetail.RowCount > 0)
		{
			DataGridView o = grdDetail;
			decimal num = modFunctions.CheckTotalAmount(ref o, 6);
			grdDetail = o;
			num2 = num;
		}
		else
		{
			num2 = 0m;
		}
		lblTotalData.Text = Strings.Format(num2, "#,##0.00");
	}

	public void GridDelete()
	{
		myDSGrid.Clear();
	}

	public void GridFill(decimal dblInvoiceNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[2];
		myDAGrid = new SqlDataAdapter("SELECT form_no, item_code, RTRIM(name) AS item_name, RTRIM(unit_measure) AS unit_measure, qty, Issue_Item_Detail.cost, amount, RTRIM(remark) AS remark FROM Item INNER JOIN Issue_Item_Detail ON Item.code = Issue_Item_Detail.item_code WHERE Issue_Item_Detail.form_no = " + Conversions.ToString(dblInvoiceNumber), selectConnection);
		myDAGrid.Fill(myDSGrid, "Issue_Item_Detail");
		array[0] = myDSGrid.Tables[0].Columns["form_no"];
		array[1] = myDSGrid.Tables[0].Columns["item_code"];
		myDSGrid.Tables[0].PrimaryKey = array;
		grdDetail.DataSource = myDSGrid;
		RefreshButton();
	}

	public void GridUpdatePrimaryKey(decimal dblInvoiceNumber)
	{
		checked
		{
			int num = myDSGrid.Tables["Issue_Item_Detail"].Rows.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				myDSGrid.Tables["Issue_Item_Detail"].Rows[i][0] = dblInvoiceNumber;
			}
		}
	}

	public void FillDatabaseRecord(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		string[] array = new string[3] { "INSERT INTO Issue_Item_Detail (form_no, item_code, qty, cost, amount, remark) VALUES (@form_no, @item_code, @qty, @cost, @amount, @remark)", "UPDATE Issue_Item_Detail SET qty = @qty, cost = @cost, xamount = @amount, remark = @remark WHERE form_no = @form_no AND item_code = @item_code", "DELETE Issue_Item_Detail WHERE form_no = @form_no AND item_code = @item_code" };
		int num = 0;
		do
		{
			SqlCommand sqlCommand = new SqlCommand(array[num], myConnection, mySQLTransaction);
			sqlCommand.Parameters.Add("@form_no", SqlDbType.BigInt, 8, "form_no");
			sqlCommand.Parameters.Add("@item_code", SqlDbType.BigInt, 8, "item_code");
			sqlCommand.Parameters.Add("@qty", SqlDbType.Money, 8, "qty");
			sqlCommand.Parameters.Add("@cost", SqlDbType.Money, 8, "cost");
			sqlCommand.Parameters.Add("@amount", SqlDbType.Money, 8, "amount");
			sqlCommand.Parameters.Add("@remark", SqlDbType.Char, 50, "remark");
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
			myDAGrid.Update(myDSGrid.GetChanges(), "Issue_Item_Detail");
		}
	}

	public override void PressF5()
	{
		ModeAdd();
		ClearInfo();
		RecheckProduct();
		dtpDate.Focus();
	}

	public override void ProcessAdd()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		blnPass = true;
		ValidateData();
		if (blnPass && modMessages.AddMessage() == 1)
		{
			Enabled = false;
			myConnection.Open();
			sqlCommand.Connection = myConnection;
			SqlTransaction mySQLTransaction = myConnection.BeginTransaction();
			sqlCommand.CommandText = "INSERT INTO Issue_Item (date, employee_code, total_amount, remark, state, encoded_by) VALUES (@date, @employee_code, @total_amount, @remark, @state, @encoded_by); SELECT SCOPE_IDENTITY()";
			lblDateData.Text = Strings.Format(DateAndTime.Now, "MM/dd/yyyy hh:mm:ss tt");
			sqlCommand.Parameters.AddWithValue("@date", DateAndTime.Now);
			sqlCommand.Parameters.AddWithValue("@employee_code", RuntimeHelpers.GetObjectValue(cmbEmployee.SelectedValue));
			sqlCommand.Parameters.AddWithValue("@total_amount", lblTotalData.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@remark", txtRemark.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@state", 0);
			sqlCommand.Parameters.AddWithValue("@encoded_by", modVariable.strShareCurrentEmployee);
			sqlCommand.Transaction = mySQLTransaction;
			lblInvoiceNumber.Text = Conversions.ToString(sqlCommand.ExecuteScalar());
			GridUpdatePrimaryKey(Conversions.ToDecimal(lblInvoiceNumber.Text.Trim()));
			FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
			modFunctions.AddProcess(strAccessForm, 1, Conversions.ToDecimal(lblInvoiceNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myDSGrid.AcceptChanges();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneAddInfo();
			ModeEnable();
			ModeEdit();
			dtpDate.Focus();
		}
	}

	private void ProcessPrint()
	{
		frmRPViewerForm frmRPViewerForm2 = new frmRPViewerForm();
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		blnPass = true;
		Enabled = false;
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT state FROM Issue_Item WHERE form_no = " + lblInvoiceNumber.Text.Trim();
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (!sqlDataReader.Read())
		{
			blnPass = false;
		}
		else
		{
			if (Operators.ConditionalCompareObjectEqual(sqlDataReader.GetValue(0), 1, TextCompare: false))
			{
				frmRPViewerForm2.strReportVoid = "VOID";
			}
			else
			{
				frmRPViewerForm2.strReportVoid = "";
			}
			blnPass = true;
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		if (blnPass)
		{
			AddOwnedForm(frmRPViewerForm2);
			frmRPViewerForm2.strReportArraySql[0] = "SELECT form_no, date, RTRIM(Employee.last_name) + ', ' + RTRIM(Employee.first_name) + ' ' + RTRIM(Employee.middle_name) + ' ' + RTRIM(Employee.suffix) AS employee_name, RTRIM(remark) AS remark, total_amount, CASE state WHEN 0 THEN '' WHEN 1 THEN '' END AS state, RTRIM([User].alias) AS encoded_by FROM Issue_Item INNER JOIN Employee ON Issue_Item.employee_code = Employee.code INNER JOIN [User] ON Issue_Item.encoded_by = [User].code WHERE form_no = " + lblInvoiceNumber.Text.Trim();
			frmRPViewerForm2.strReportArrayTable[0] = "Issue_Item";
			frmRPViewerForm2.strReportArraySql[1] = "SELECT form_no, item_code, Item.name AS item_name, unit_measure, qty, Issue_Item_Detail.cost, amount, remark FROM Item INNER JOIN Issue_Item_Detail ON Item.code = Issue_Item_Detail.item_code WHERE form_no = " + lblInvoiceNumber.Text.Trim();
			frmRPViewerForm2.strReportArrayTable[1] = "Issue_Item_Detail";
			frmRPViewerForm2.dblReportArrayNumber = 1m;
			frmRPViewerForm2.strReportForm = "FormIssueItem";
			frmRPViewerForm2.blnNeedRunSQL = true;
			frmRPViewerForm2.ProcessReport();
			frmRPViewerForm2.ShowDialog();
			Enabled = true;
		}
		else
		{
			Enabled = true;
			modMessages.NoRecordInfo();
		}
	}

	private void ProcessSearchEmployee()
	{
		frmSearchEmployee frmSearchEmployee2 = new frmSearchEmployee();
		frmSearchEmployee2.strCurrentForm = "ISSUE ITEM";
		AddOwnedForm(frmSearchEmployee2);
		frmSearchEmployee2.ShowDialog();
	}

	public override void ProcessUpdate()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		blnPass = true;
		ValidateData();
		if (blnPass && modMessages.UpdateMessage() == 1)
		{
			Enabled = false;
			myConnection.Open();
			sqlCommand.Connection = myConnection;
			SqlTransaction mySQLTransaction = myConnection.BeginTransaction();
			sqlCommand.CommandText = "UPDATE Issue_Item SET updated_date = @updated_date, date = @date, employee_code = @employee_code, encoded_by = @encoded_by FROM Issue_Item WHERE form_no = @form_no";
			lblDateData.Text = " UD - " + Strings.Format(DateAndTime.Now, "MM/dd/yyyy hh:mm:ss tt");
			sqlCommand.Parameters.AddWithValue("@updated_date", DateAndTime.Now);
			sqlCommand.Parameters.AddWithValue("@form_no", lblInvoiceNumber.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@date", DateAndTime.Now);
			sqlCommand.Parameters.AddWithValue("@employee_code", RuntimeHelpers.GetObjectValue(cmbEmployee.SelectedValue));
			sqlCommand.Parameters.AddWithValue("@total_amount", lblTotalData.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@remark", txtRemark.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@encoded_by", modVariable.strShareCurrentEmployee);
			sqlCommand.Transaction = mySQLTransaction;
			sqlCommand.ExecuteNonQuery();
			FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
			modFunctions.AddProcess(strAccessForm, 3, Conversions.ToDecimal(lblInvoiceNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myDSGrid.AcceptChanges();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneUpdateInfo();
			ModeEnable();
			ModeEdit();
			dtpDate.Focus();
		}
	}

	public override void ProcessVoid()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = myConnection;
		if (modMessages.VoidMessage() == 1)
		{
			Enabled = false;
			myConnection.Open();
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.Parameters.AddWithValue("@form_no", lblInvoiceNumber.Text.Trim());
			sqlCommand.CommandText = "UPDATE Issue_Item SET state = 1 FROM Issue_Item WHERE form_no = @form_no";
			sqlCommand.ExecuteNonQuery();
			modFunctions.AddProcess(strAccessForm, 4, Conversions.ToDecimal(lblInvoiceNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myDSGrid.AcceptChanges();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneVoidInfo();
			ModeAdd();
			ClearInfo();
			dtpDate.Focus();
		}
	}

	private void ValidateData()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		txtRemark.Text = Strings.Replace(txtRemark.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtRemarkAll.Text = Strings.Replace(txtRemarkAll.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		if (blnPass & (cmbEmployee.Items.Count > 0))
		{
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT employee_code FROM Employee_Employment WHERE employee_code = ", cmbEmployee.SelectedValue), " AND '"), Strings.Format(dtpDate.Value, "MM/dd/yyyy")), "' >= [start_date] AND '"), Strings.Format(dtpDate.Value, "MM/dd/yyyy")), "' <= end_date"));
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (!sqlDataReader.Read())
			{
				modMessages.EmployedNotError(cmbEmployee.Text.Trim(), "DATE [" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "]");
				dtpDate.Focus();
			}
			sqlDataReader.Close();
			sqlConnection.Close();
		}
		if (grdDetail.RowCount == 0)
		{
			modMessages.BlankItemError("ITEM");
			blnPass = false;
			cmbItem.Focus();
		}
		if (modFunctions.DeterminePost(dtpDate.Value))
		{
			modMessages.PostError(dtpDate.Value);
			blnPass = false;
		}
	}

	private void RecheckProduct()
	{
		TextBox textBox;
		Label label;
		if (cmbItem.Items.Count > 0)
		{
			ComboBox comboBox = cmbItem;
			label = lblUnitData;
			textBox = txtCost;
			modFunctions.DetermineDisplayItem(ref comboBox, ref label, ref textBox);
			txtCost = (ccTextBox)textBox;
			lblUnitData = label;
			cmbItem = comboBox;
			lblItemCode.Text = Conversions.ToString(cmbItem.SelectedValue);
		}
		else
		{
			lblItemCode.Text = "";
		}
		textBox = txtQty;
		TextBox textBox2 = txtCost;
		label = lblAmountData;
		modFunctions.DetermineDisplayAmount(ref textBox, ref textBox2, ref label);
		lblAmountData = label;
		txtCost = (ccTextBox)textBox2;
		txtQty = (ccTextBox)textBox;
	}

	public override void RecordIn()
	{
		object[] array = new object[2];
		bool flag = true;
		txtQty.Text = txtQty.Text.Trim();
		DataTable dataTable = myDSGrid.Tables["Issue_Item_Detail"];
		string strFieldName = lblInQty.Text;
		TextBox o = txtQty;
		modValidation.NotFractionalNumber(strFieldName, ref flag, ref o, blnRequired: true, blnFraction: false);
		txtQty = (ccTextBox)o;
		if (grdDetail.RowCount >= 17)
		{
			flag = false;
			modMessages.IssuedItemInfo();
			cmbItem.Focus();
		}
		if (!flag)
		{
			return;
		}
		if (btnAdd.Visible)
		{
			array[0] = 0;
		}
		else
		{
			array[0] = lblInvoiceNumber.Text.Trim();
		}
		array[1] = RuntimeHelpers.GetObjectValue(cmbItem.SelectedValue);
		DataRow dataRow = dataTable.Rows.Find(array);
		if (dataRow != null)
		{
			modMessages.ItemInError();
			cmbItem.Focus();
			return;
		}
		dataRow = dataTable.NewRow();
		if (btnAdd.Visible)
		{
			dataRow["form_no"] = 0;
		}
		else
		{
			dataRow["form_no"] = lblInvoiceNumber.Text.Trim();
		}
		dataRow["item_code"] = RuntimeHelpers.GetObjectValue(cmbItem.SelectedValue);
		dataRow["item_name"] = cmbItem.Text;
		dataRow["unit_measure"] = lblUnitData.Text;
		dataRow["qty"] = txtQty.Text;
		dataRow["cost"] = txtCost.Text;
		dataRow["amount"] = lblAmountData.Text;
		dataRow["remark"] = txtRemark.Text;
		dataTable.Rows.Add(dataRow);
		txtQty.Clear();
		txtRemark.Clear();
		RefreshButton();
		cmbItem.Focus();
	}

	public override void RecordOut()
	{
		object[] array = new object[2];
		DataTable dataTable = myDSGrid.Tables["Issue_Item_Detail"];
		array[0] = RuntimeHelpers.GetObjectValue(grdDetail[0, grdDetail.CurrentCell.RowIndex].Value);
		array[1] = RuntimeHelpers.GetObjectValue(grdDetail[1, grdDetail.CurrentCell.RowIndex].Value);
		cmbItem.SelectedValue = RuntimeHelpers.GetObjectValue(grdDetail[1, grdDetail.CurrentCell.RowIndex].Value);
		txtQty.Text = Strings.Format(RuntimeHelpers.GetObjectValue(grdDetail[4, grdDetail.CurrentCell.RowIndex].Value), "###.##");
		txtCost.Text = Strings.Format(RuntimeHelpers.GetObjectValue(grdDetail[5, grdDetail.CurrentCell.RowIndex].Value), "###.##");
		txtRemark.Text = Strings.RTrim(Conversions.ToString(grdDetail[7, grdDetail.CurrentCell.RowIndex].Value));
		dataTable.Rows.Find(array)?.Delete();
		RefreshButton();
		cmbItem.Focus();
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
		DetermineDisplayTotal();
	}

	private void btnPrint_Click(object sender, EventArgs e)
	{
		ProcessPrint();
	}

	private void btnReset_Click(object sender, EventArgs e)
	{
		ComboBox o = cmbEmployee;
		modFunctions.FillEmployedCombo("", ref o, dtpDate.Value, dtpDate.Value, "", "A");
		cmbEmployee = o;
	}

	private void btnSearchEmployee_Click(object sender, EventArgs e)
	{
		ProcessSearchEmployee();
	}

	private void cmbItem_SelectedValueChanged(object sender, EventArgs e)
	{
		RecheckProduct();
	}

	private void frmTSIssuemItem_Activated(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string text = "";
		if (Operators.CompareString(modVariable.strShareSearchCodeNumber, "", TextCompare: false) != 0)
		{
			ModeEdit();
			ModeEnable();
			text = " UNION SELECT Item.code, RTRIM(Item.name) AS name FROM Item INNER JOIN Issue_Item_Detail ON Item.code = Issue_Item_Detail.item_code WHERE form_no = " + modVariable.strShareSearchCodeNumber;
			ComboBox o = cmbItem;
			modFunctions.FillGlobalCombo("Item", ref o, "", "", text);
			cmbItem = o;
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandText = "SELECT * FROM Issue_Item WHERE form_no = " + modVariable.strShareSearchCodeNumber;
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				lblInvoiceNumber.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0)));
				dtpDate.Value = Conversions.ToDate(sqlDataReader.GetValue(1));
				cmbEmployee.SelectedValue = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(2));
				txtRemark.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4)));
				if (Operators.ConditionalCompareObjectEqual(sqlDataReader.GetValue(5), 1, TextCompare: false))
				{
					lblVoid.Visible = true;
					btnVoid.Enabled = false;
					btnUpdate.Enabled = false;
				}
				else
				{
					lblVoid.Visible = false;
					btnVoid.Enabled = true;
					btnUpdate.Enabled = true;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(7))))
				{
					lblDateData.Text = "";
				}
				else
				{
					lblDateData.Text = " UD - " + Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(7)), "MM/dd/yyyy hh:mm:ss tt");
				}
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			GridDelete();
			GridFill(Conversions.ToDecimal(lblInvoiceNumber.Text.Trim()));
			modVariable.strShareSearchCodeNumber = "";
			cmbItem.Focus();
		}
		else if (Operators.CompareString(modVariable.strShareSearchEmployeeCodeNumber, "", TextCompare: false) != 0)
		{
			cmbEmployee.SelectedValue = modVariable.strShareSearchEmployeeCodeNumber;
			modVariable.strShareSearchEmployeeCodeNumber = "";
		}
		else if (Operators.CompareString(modVariable.strShareOverwriteAccess, "Y", TextCompare: false) == 0)
		{
			modVariable.strShareOverwriteAccess = "";
			if (Operators.CompareString(modVariable.strShareFormAccess, "ADD", TextCompare: false) == 0)
			{
				ProcessAdd();
			}
			else if (Operators.CompareString(modVariable.strShareFormAccess, "DELETE", TextCompare: false) == 0)
			{
				ProcessVoid();
			}
			modVariable.strShareFormAccess = "";
		}
	}

	private void frmTSIssueItem_Load(object sender, EventArgs e)
	{
		modVariable.strShareOverwriteAccess = "";
		ComboBox o = cmbEmployee;
		modFunctions.FillEmployedCombo("Employee", ref o, DateAndTime.Now, DateAndTime.Now, "", "A");
		cmbEmployee = o;
		o = cmbItem;
		modFunctions.FillGlobalCombo("Item", ref o, "", "", "");
		cmbItem = o;
		GridFill(0m);
		cmbEmployee.SelectedIndex = 0;
		cmbItem.SelectedIndex = 0;
		dtpDate.Value = DateAndTime.Now;
	}

	private void txtCost_TextChanged(object sender, EventArgs e)
	{
		TextBox textBox = txtQty;
		TextBox textBox2 = txtCost;
		Label label = lblAmountData;
		modFunctions.DetermineDisplayAmount(ref textBox, ref textBox2, ref label);
		lblAmountData = label;
		txtCost = (ccTextBox)textBox2;
		txtQty = (ccTextBox)textBox;
	}

	private void txtQty_TextChanged(object sender, EventArgs e)
	{
		TextBox textBox = txtQty;
		TextBox textBox2 = txtCost;
		Label label = lblAmountData;
		modFunctions.DetermineDisplayAmount(ref textBox, ref textBox2, ref label);
		lblAmountData = label;
		txtCost = (ccTextBox)textBox2;
		txtQty = (ccTextBox)textBox;
	}
}
