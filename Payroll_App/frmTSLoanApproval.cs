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
public class frmTSLoanApproval : frmAUD
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblReference")]
	private Label _lblReference;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAmountData")]
	private Label _lblAmountData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAmount")]
	private Label _lblAmount;

	[CompilerGenerated]
	[AccessedThroughProperty("lblReferenceData")]
	private Label _lblReferenceData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblLoansType")]
	private Label _lblLoansType;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFormData")]
	private Label _lblFormData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDateData")]
	private Label _lblDateData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFormNoData")]
	private Label _lblFormNoData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblEmployeeData")]
	private Label _lblEmployeeData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblEmployee")]
	private Label _lblEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFormNo")]
	private Label _lblFormNo;

	[CompilerGenerated]
	[AccessedThroughProperty("lblApprovalNumber")]
	private Label _lblApprovalNumber;

	[CompilerGenerated]
	[AccessedThroughProperty("lblLoansTypeData")]
	private Label _lblLoansTypeData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDate")]
	private Label _lblDate;

	[CompilerGenerated]
	[AccessedThroughProperty("grdDetail")]
	private DataGridView _grdDetail;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPicture")]
	private Label _lblPicture;

	[CompilerGenerated]
	[AccessedThroughProperty("picPicture")]
	private PictureBox _picPicture;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPicturePath")]
	private Label _lblPicturePath;

	[CompilerGenerated]
	[AccessedThroughProperty("colLoanType")]
	private DataGridViewTextBoxColumn _colLoanType;

	[CompilerGenerated]
	[AccessedThroughProperty("colFormNo")]
	private DataGridViewTextBoxColumn _colFormNo;

	[CompilerGenerated]
	[AccessedThroughProperty("colEmployee")]
	private DataGridViewTextBoxColumn _colEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("colDateGranted")]
	private DataGridViewTextBoxColumn _colDateGranted;

	[CompilerGenerated]
	[AccessedThroughProperty("colReference")]
	private DataGridViewTextBoxColumn _colReference;

	[CompilerGenerated]
	[AccessedThroughProperty("colAmount")]
	private DataGridViewTextBoxColumn _colAmount;

	[CompilerGenerated]
	[AccessedThroughProperty("colPriorDeduction")]
	private DataGridViewTextBoxColumn _colPriorDeduction;

	[CompilerGenerated]
	[AccessedThroughProperty("colInterest")]
	private DataGridViewTextBoxColumn _colInterest;

	[CompilerGenerated]
	[AccessedThroughProperty("colAmortization")]
	private DataGridViewTextBoxColumn _colAmortization;

	[CompilerGenerated]
	[AccessedThroughProperty("colTypeSchedule")]
	private DataGridViewTextBoxColumn _colTypeSchedule;

	[CompilerGenerated]
	[AccessedThroughProperty("colStartDeduction")]
	private DataGridViewTextBoxColumn _colStartDeduction;

	[CompilerGenerated]
	[AccessedThroughProperty("colFirstDay")]
	private DataGridViewTextBoxColumn _colFirstDay;

	[CompilerGenerated]
	[AccessedThroughProperty("colSecondDay")]
	private DataGridViewTextBoxColumn _colSecondDay;

	[CompilerGenerated]
	[AccessedThroughProperty("colDayWeek")]
	private DataGridViewTextBoxColumn _colDayWeek;

	[CompilerGenerated]
	[AccessedThroughProperty("colValueAmount")]
	private DataGridViewTextBoxColumn _colValueAmount;

	[CompilerGenerated]
	[AccessedThroughProperty("colPicturePath")]
	private DataGridViewTextBoxColumn _colPicturePath;

	[CompilerGenerated]
	[AccessedThroughProperty("colType")]
	private DataGridViewTextBoxColumn _colType;

	[CompilerGenerated]
	[AccessedThroughProperty("lblTypeData")]
	private Label _lblTypeData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblType")]
	private Label _lblType;

	private decimal dblGridCount;

	private bool blnClickOK;

	private bool blnPass;

	private decimal dblModuleCode;

	private SqlDataAdapter myDAGrid;

	private DataSet myDSGrid;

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

	internal virtual Label lblReference
	{
		[CompilerGenerated]
		get
		{
			return _lblReference;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblReference = value;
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

	internal virtual Label lblReferenceData
	{
		[CompilerGenerated]
		get
		{
			return _lblReferenceData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblReferenceData = value;
		}
	}

	internal virtual Label lblLoansType
	{
		[CompilerGenerated]
		get
		{
			return _lblLoansType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblLoansType = value;
		}
	}

	internal virtual Label lblFormData
	{
		[CompilerGenerated]
		get
		{
			return _lblFormData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblFormData = value;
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

	internal virtual Label lblFormNoData
	{
		[CompilerGenerated]
		get
		{
			return _lblFormNoData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblFormNoData = value;
		}
	}

	internal virtual Label lblEmployeeData
	{
		[CompilerGenerated]
		get
		{
			return _lblEmployeeData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblEmployeeData = value;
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

	internal virtual Label lblApprovalNumber
	{
		[CompilerGenerated]
		get
		{
			return _lblApprovalNumber;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblApprovalNumber = value;
		}
	}

	internal virtual Label lblLoansTypeData
	{
		[CompilerGenerated]
		get
		{
			return _lblLoansTypeData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblLoansTypeData = value;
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

	internal virtual DataGridView grdDetail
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

	internal virtual Label lblPicture
	{
		[CompilerGenerated]
		get
		{
			return _lblPicture;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblPicture = value;
		}
	}

	internal virtual PictureBox picPicture
	{
		[CompilerGenerated]
		get
		{
			return _picPicture;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = picPicture_DoubleClick;
			PictureBox pictureBox = _picPicture;
			if (pictureBox != null)
			{
				pictureBox.DoubleClick -= value2;
			}
			_picPicture = value;
			pictureBox = _picPicture;
			if (pictureBox != null)
			{
				pictureBox.DoubleClick += value2;
			}
		}
	}

	internal virtual Label lblPicturePath
	{
		[CompilerGenerated]
		get
		{
			return _lblPicturePath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblPicturePath = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colLoanType
	{
		[CompilerGenerated]
		get
		{
			return _colLoanType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colLoanType = value;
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

	internal virtual DataGridViewTextBoxColumn colDateGranted
	{
		[CompilerGenerated]
		get
		{
			return _colDateGranted;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colDateGranted = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colReference
	{
		[CompilerGenerated]
		get
		{
			return _colReference;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colReference = value;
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

	internal virtual DataGridViewTextBoxColumn colPriorDeduction
	{
		[CompilerGenerated]
		get
		{
			return _colPriorDeduction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colPriorDeduction = value;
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

	internal virtual DataGridViewTextBoxColumn colAmortization
	{
		[CompilerGenerated]
		get
		{
			return _colAmortization;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colAmortization = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colTypeSchedule
	{
		[CompilerGenerated]
		get
		{
			return _colTypeSchedule;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colTypeSchedule = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colStartDeduction
	{
		[CompilerGenerated]
		get
		{
			return _colStartDeduction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colStartDeduction = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colFirstDay
	{
		[CompilerGenerated]
		get
		{
			return _colFirstDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colFirstDay = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colSecondDay
	{
		[CompilerGenerated]
		get
		{
			return _colSecondDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colSecondDay = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colDayWeek
	{
		[CompilerGenerated]
		get
		{
			return _colDayWeek;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colDayWeek = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colValueAmount
	{
		[CompilerGenerated]
		get
		{
			return _colValueAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colValueAmount = value;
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

	internal virtual Label lblTypeData
	{
		[CompilerGenerated]
		get
		{
			return _lblTypeData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblTypeData = value;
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

	protected override Button btnAdd
	{
		[CompilerGenerated]
		get
		{
			return base.btnAdd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnAdd_MouseEnter;
			EventHandler value3 = btnAdd_MouseLeave;
			Button button = base.btnAdd;
			if (button != null)
			{
				button.MouseEnter -= value2;
				button.MouseLeave -= value3;
			}
			base.btnAdd = value;
			button = base.btnAdd;
			if (button != null)
			{
				button.MouseEnter += value2;
				button.MouseLeave += value3;
			}
		}
	}

	protected override Button btnDelete
	{
		[CompilerGenerated]
		get
		{
			return base.btnDelete;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnDelete_MouseEnter;
			EventHandler value3 = btnDelete_MouseLeave;
			Button button = base.btnDelete;
			if (button != null)
			{
				button.MouseEnter -= value2;
				button.MouseLeave -= value3;
			}
			base.btnDelete = value;
			button = base.btnDelete;
			if (button != null)
			{
				button.MouseEnter += value2;
				button.MouseLeave += value3;
			}
		}
	}

	public frmTSLoanApproval()
	{
		Load += frmTSLoanApproval_Load;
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
		this._grdDetail = new System.Windows.Forms.DataGridView();
		this._colLoanType = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colFormNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEmployee = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colDateGranted = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colReference = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colPriorDeduction = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colInterest = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colAmortization = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colTypeSchedule = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colStartDeduction = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colFirstDay = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colSecondDay = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colDayWeek = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colValueAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colPicturePath = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._pnlData = new System.Windows.Forms.Panel();
		this._lblTypeData = new System.Windows.Forms.Label();
		this._lblType = new System.Windows.Forms.Label();
		this._lblPicture = new System.Windows.Forms.Label();
		this._picPicture = new System.Windows.Forms.PictureBox();
		this._lblReference = new System.Windows.Forms.Label();
		this._lblAmountData = new System.Windows.Forms.Label();
		this._lblAmount = new System.Windows.Forms.Label();
		this._lblReferenceData = new System.Windows.Forms.Label();
		this._lblLoansType = new System.Windows.Forms.Label();
		this._lblDateData = new System.Windows.Forms.Label();
		this._lblFormNoData = new System.Windows.Forms.Label();
		this._lblEmployeeData = new System.Windows.Forms.Label();
		this._lblEmployee = new System.Windows.Forms.Label();
		this._lblFormNo = new System.Windows.Forms.Label();
		this._lblLoansTypeData = new System.Windows.Forms.Label();
		this._lblDate = new System.Windows.Forms.Label();
		this._lblPicturePath = new System.Windows.Forms.Label();
		this._lblFormData = new System.Windows.Forms.Label();
		this._lblApprovalNumber = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this._grdDetail).BeginInit();
		this._pnlData.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._picPicture).BeginInit();
		base.SuspendLayout();
		this.btnAdd.BackColor = System.Drawing.Color.Transparent;
		this.btnAdd.BackgroundImage = Payroll_App.My.Resources.Resources.Approved_Disabled;
		this.btnAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.btnAdd.Enabled = false;
		this.btnAdd.FlatAppearance.BorderSize = 0;
		this.btnAdd.Location = new System.Drawing.Point(1239, 495);
		this.btnAdd.Margin = new System.Windows.Forms.Padding(2);
		this.btnAdd.Size = new System.Drawing.Size(64, 70);
		this.btnAdd.Text = "";
		this.btnUpdate.FlatAppearance.BorderSize = 0;
		this.btnUpdate.Location = new System.Drawing.Point(556, 495);
		this.btnUpdate.Margin = new System.Windows.Forms.Padding(2);
		this.btnUpdate.Size = new System.Drawing.Size(64, 70);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(1279, 12);
		this.btnClose.Margin = new System.Windows.Forms.Padding(2);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(1251, 12);
		this.btnMinimize.Margin = new System.Windows.Forms.Padding(2);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Margin = new System.Windows.Forms.Padding(2);
		this.btnTitle.Size = new System.Drawing.Size(1235, 25);
		this.btnTitle.Text = " PAYROLL - LOAN APPROVAL";
		this.btnDelete.BackColor = System.Drawing.Color.Transparent;
		this.btnDelete.BackgroundImage = Payroll_App.My.Resources.Resources.Reject_Disabled;
		this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.btnDelete.Enabled = false;
		this.btnDelete.FlatAppearance.BorderSize = 0;
		this.btnDelete.Location = new System.Drawing.Point(1162, 496);
		this.btnDelete.Margin = new System.Windows.Forms.Padding(2);
		this.btnDelete.Size = new System.Drawing.Size(64, 70);
		this.btnDelete.Text = "";
		this.btnDelete.Visible = true;
		this.btnF2.FlatAppearance.BorderSize = 0;
		this.btnF2.Visible = false;
		this.btnF5.FlatAppearance.BorderSize = 0;
		this.btnF5.Visible = false;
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
		this._grdDetail.Columns.AddRange(this._colLoanType, this._colFormNo, this._colEmployee, this._colDateGranted, this._colReference, this._colAmount, this._colPriorDeduction, this._colInterest, this._colAmortization, this._colTypeSchedule, this._colStartDeduction, this._colFirstDay, this._colSecondDay, this._colDayWeek, this._colValueAmount, this._colPicturePath, this._colType);
		this._grdDetail.DataMember = "Loans";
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
		this._grdDetail.Location = new System.Drawing.Point(12, 53);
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
		this._grdDetail.Size = new System.Drawing.Size(1291, 354);
		this._grdDetail.TabIndex = 76;
		this._grdDetail.TabStop = false;
		this._colLoanType.DataPropertyName = "loan_type";
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colLoanType.DefaultCellStyle = dataGridViewCellStyle6;
		this._colLoanType.HeaderText = "LOAN TYPE";
		this._colLoanType.Name = "colLoanType";
		this._colLoanType.ReadOnly = true;
		this._colFormNo.DataPropertyName = "form_no";
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colFormNo.DefaultCellStyle = dataGridViewCellStyle7;
		this._colFormNo.HeaderText = "FORM NO";
		this._colFormNo.Name = "colFormNo";
		this._colFormNo.ReadOnly = true;
		this._colFormNo.Width = 70;
		this._colEmployee.DataPropertyName = "employee_name";
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._colEmployee.DefaultCellStyle = dataGridViewCellStyle8;
		this._colEmployee.HeaderText = "EMPLOYEE";
		this._colEmployee.Name = "colEmployee";
		this._colEmployee.ReadOnly = true;
		this._colEmployee.Width = 200;
		this._colDateGranted.DataPropertyName = "date_granted";
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle9.Format = "MM/dd/yyyy";
		this._colDateGranted.DefaultCellStyle = dataGridViewCellStyle9;
		this._colDateGranted.HeaderText = "DATE GRANTED";
		this._colDateGranted.Name = "colDateGranted";
		this._colDateGranted.ReadOnly = true;
		this._colDateGranted.Width = 80;
		this._colReference.DataPropertyName = "reference";
		this._colReference.HeaderText = "REFERENCE";
		this._colReference.Name = "colReference";
		this._colReference.ReadOnly = true;
		this._colReference.Width = 150;
		this._colAmount.DataPropertyName = "amount_loan";
		dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle10.Format = "#,##0.00";
		this._colAmount.DefaultCellStyle = dataGridViewCellStyle10;
		this._colAmount.HeaderText = "AMOUNT LOAN";
		this._colAmount.Name = "colAmount";
		this._colAmount.ReadOnly = true;
		this._colAmount.Width = 90;
		this._colPriorDeduction.DataPropertyName = "prior_deduction";
		dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle11.Format = "#,##0.00";
		this._colPriorDeduction.DefaultCellStyle = dataGridViewCellStyle11;
		this._colPriorDeduction.HeaderText = "PRIOR DEDUCTION";
		this._colPriorDeduction.Name = "colPriorDeduction";
		this._colPriorDeduction.ReadOnly = true;
		this._colPriorDeduction.Width = 80;
		this._colInterest.DataPropertyName = "interest";
		dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle12.Format = "#,###.##";
		this._colInterest.DefaultCellStyle = dataGridViewCellStyle12;
		this._colInterest.HeaderText = "INTEREST";
		this._colInterest.Name = "colInterest";
		this._colInterest.ReadOnly = true;
		this._colInterest.Width = 80;
		this._colAmortization.DataPropertyName = "amortization";
		dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle13.Format = "#,##0.00";
		this._colAmortization.DefaultCellStyle = dataGridViewCellStyle13;
		this._colAmortization.HeaderText = "AMORTIZATION";
		this._colAmortization.Name = "colAmortization";
		this._colAmortization.ReadOnly = true;
		this._colTypeSchedule.DataPropertyName = "type_schedule";
		dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._colTypeSchedule.DefaultCellStyle = dataGridViewCellStyle14;
		this._colTypeSchedule.HeaderText = "TYPE OF SCHEDULE";
		this._colTypeSchedule.Name = "colTypeSchedule";
		this._colTypeSchedule.ReadOnly = true;
		this._colTypeSchedule.Width = 90;
		this._colStartDeduction.DataPropertyName = "start_deduction";
		dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle15.Format = "d";
		this._colStartDeduction.DefaultCellStyle = dataGridViewCellStyle15;
		this._colStartDeduction.HeaderText = "START DEDUCTION";
		this._colStartDeduction.Name = "colStartDeduction";
		this._colStartDeduction.ReadOnly = true;
		this._colFirstDay.DataPropertyName = "first_day";
		dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colFirstDay.DefaultCellStyle = dataGridViewCellStyle16;
		this._colFirstDay.HeaderText = "1ST DAY";
		this._colFirstDay.Name = "colFirstDay";
		this._colFirstDay.ReadOnly = true;
		this._colFirstDay.Width = 50;
		this._colSecondDay.DataPropertyName = "second_day";
		dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle17.Format = "###";
		this._colSecondDay.DefaultCellStyle = dataGridViewCellStyle17;
		this._colSecondDay.HeaderText = "2ND DAY";
		this._colSecondDay.Name = "colSecondDay";
		this._colSecondDay.ReadOnly = true;
		this._colSecondDay.Width = 50;
		this._colDayWeek.DataPropertyName = "day_week";
		this._colDayWeek.HeaderText = "DAY WEEK";
		this._colDayWeek.Name = "colDayWeek";
		this._colDayWeek.ReadOnly = true;
		this._colDayWeek.Width = 60;
		this._colValueAmount.DataPropertyName = "value_amount";
		dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colValueAmount.DefaultCellStyle = dataGridViewCellStyle18;
		this._colValueAmount.HeaderText = "VALUE AMOUNT";
		this._colValueAmount.Name = "colValueAmount";
		this._colValueAmount.ReadOnly = true;
		this._colValueAmount.Width = 60;
		this._colPicturePath.DataPropertyName = "picture_path";
		this._colPicturePath.HeaderText = "PICTURE PATH";
		this._colPicturePath.Name = "colPicturePath";
		this._colPicturePath.ReadOnly = true;
		this._colPicturePath.Visible = false;
		this._colPicturePath.Width = 5;
		this._colType.DataPropertyName = "type";
		this._colType.HeaderText = "TYPE";
		this._colType.Name = "colType";
		this._colType.ReadOnly = true;
		this._colType.Visible = false;
		this._pnlData.BackColor = System.Drawing.Color.White;
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._lblTypeData);
		this._pnlData.Controls.Add(this._lblType);
		this._pnlData.Controls.Add(this._lblPicture);
		this._pnlData.Controls.Add(this._picPicture);
		this._pnlData.Controls.Add(this._lblReference);
		this._pnlData.Controls.Add(this._lblAmountData);
		this._pnlData.Controls.Add(this._lblAmount);
		this._pnlData.Controls.Add(this._lblReferenceData);
		this._pnlData.Controls.Add(this._lblLoansType);
		this._pnlData.Controls.Add(this._lblDateData);
		this._pnlData.Controls.Add(this._lblFormNoData);
		this._pnlData.Controls.Add(this._lblEmployeeData);
		this._pnlData.Controls.Add(this._lblEmployee);
		this._pnlData.Controls.Add(this._lblFormNo);
		this._pnlData.Controls.Add(this._lblLoansTypeData);
		this._pnlData.Controls.Add(this._lblDate);
		this._pnlData.Controls.Add(this._lblPicturePath);
		this._pnlData.Location = new System.Drawing.Point(12, 414);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(539, 152);
		this._pnlData.TabIndex = 308;
		this._lblTypeData.BackColor = System.Drawing.Color.White;
		this._lblTypeData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblTypeData.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblTypeData.ForeColor = System.Drawing.Color.Black;
		this._lblTypeData.Location = new System.Drawing.Point(370, 117);
		this._lblTypeData.Name = "lblTypeData";
		this._lblTypeData.Size = new System.Drawing.Size(150, 22);
		this._lblTypeData.TabIndex = 394;
		this._lblTypeData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblType.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblType.ForeColor = System.Drawing.Color.Black;
		this._lblType.Location = new System.Drawing.Point(278, 117);
		this._lblType.Name = "lblType";
		this._lblType.Size = new System.Drawing.Size(87, 24);
		this._lblType.TabIndex = 393;
		this._lblType.Text = "TYPE";
		this._lblType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblPicture.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPicture.ForeColor = System.Drawing.Color.Black;
		this._lblPicture.Location = new System.Drawing.Point(433, 113);
		this._lblPicture.Name = "lblPicture";
		this._lblPicture.Size = new System.Drawing.Size(87, 24);
		this._lblPicture.TabIndex = 391;
		this._lblPicture.Text = "PICTURE";
		this._lblPicture.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblPicture.Visible = false;
		this._picPicture.BackColor = System.Drawing.Color.White;
		this._picPicture.BackgroundImage = Payroll_App.My.Resources.Resources.Worker;
		this._picPicture.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picPicture.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._picPicture.Location = new System.Drawing.Point(465, 114);
		this._picPicture.Name = "picPicture";
		this._picPicture.Size = new System.Drawing.Size(25, 23);
		this._picPicture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this._picPicture.TabIndex = 390;
		this._picPicture.TabStop = false;
		this._picPicture.Visible = false;
		this._lblReference.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblReference.ForeColor = System.Drawing.Color.Black;
		this._lblReference.Location = new System.Drawing.Point(278, 15);
		this._lblReference.Name = "lblReference";
		this._lblReference.Size = new System.Drawing.Size(87, 22);
		this._lblReference.TabIndex = 326;
		this._lblReference.Text = "REFERENCE";
		this._lblReference.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblAmountData.BackColor = System.Drawing.Color.White;
		this._lblAmountData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblAmountData.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAmountData.ForeColor = System.Drawing.Color.Black;
		this._lblAmountData.Location = new System.Drawing.Point(370, 49);
		this._lblAmountData.Name = "lblAmountData";
		this._lblAmountData.Size = new System.Drawing.Size(150, 22);
		this._lblAmountData.TabIndex = 323;
		this._lblAmountData.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this._lblAmount.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAmount.ForeColor = System.Drawing.Color.Black;
		this._lblAmount.Location = new System.Drawing.Point(278, 47);
		this._lblAmount.Name = "lblAmount";
		this._lblAmount.Size = new System.Drawing.Size(87, 24);
		this._lblAmount.TabIndex = 324;
		this._lblAmount.Text = "AMOUNT";
		this._lblAmount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblReferenceData.BackColor = System.Drawing.Color.White;
		this._lblReferenceData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblReferenceData.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblReferenceData.ForeColor = System.Drawing.Color.Black;
		this._lblReferenceData.Location = new System.Drawing.Point(370, 15);
		this._lblReferenceData.Name = "lblReferenceData";
		this._lblReferenceData.Size = new System.Drawing.Size(150, 22);
		this._lblReferenceData.TabIndex = 325;
		this._lblReferenceData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblLoansType.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblLoansType.ForeColor = System.Drawing.Color.Black;
		this._lblLoansType.Location = new System.Drawing.Point(24, 15);
		this._lblLoansType.Name = "lblLoansType";
		this._lblLoansType.Size = new System.Drawing.Size(87, 22);
		this._lblLoansType.TabIndex = 322;
		this._lblLoansType.Text = "LOAN TYPE";
		this._lblLoansType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblDateData.BackColor = System.Drawing.Color.White;
		this._lblDateData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblDateData.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDateData.ForeColor = System.Drawing.Color.Black;
		this._lblDateData.Location = new System.Drawing.Point(117, 117);
		this._lblDateData.Name = "lblDateData";
		this._lblDateData.Size = new System.Drawing.Size(150, 22);
		this._lblDateData.TabIndex = 317;
		this._lblDateData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblFormNoData.BackColor = System.Drawing.Color.White;
		this._lblFormNoData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblFormNoData.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFormNoData.ForeColor = System.Drawing.Color.Black;
		this._lblFormNoData.Location = new System.Drawing.Point(117, 49);
		this._lblFormNoData.Name = "lblFormNoData";
		this._lblFormNoData.Size = new System.Drawing.Size(150, 22);
		this._lblFormNoData.TabIndex = 316;
		this._lblFormNoData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblEmployeeData.BackColor = System.Drawing.Color.White;
		this._lblEmployeeData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblEmployeeData.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEmployeeData.ForeColor = System.Drawing.Color.Black;
		this._lblEmployeeData.Location = new System.Drawing.Point(117, 83);
		this._lblEmployeeData.Name = "lblEmployeeData";
		this._lblEmployeeData.Size = new System.Drawing.Size(403, 22);
		this._lblEmployeeData.TabIndex = 314;
		this._lblEmployeeData.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblEmployee.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEmployee.ForeColor = System.Drawing.Color.Black;
		this._lblEmployee.Location = new System.Drawing.Point(25, 83);
		this._lblEmployee.Name = "lblEmployee";
		this._lblEmployee.Size = new System.Drawing.Size(70, 22);
		this._lblEmployee.TabIndex = 59;
		this._lblEmployee.Text = "EMPLOYEE";
		this._lblEmployee.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblFormNo.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFormNo.ForeColor = System.Drawing.Color.Black;
		this._lblFormNo.Location = new System.Drawing.Point(25, 47);
		this._lblFormNo.Name = "lblFormNo";
		this._lblFormNo.Size = new System.Drawing.Size(87, 24);
		this._lblFormNo.TabIndex = 318;
		this._lblFormNo.Text = "FORM NO.";
		this._lblFormNo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblLoansTypeData.BackColor = System.Drawing.Color.White;
		this._lblLoansTypeData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblLoansTypeData.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblLoansTypeData.ForeColor = System.Drawing.Color.Black;
		this._lblLoansTypeData.Location = new System.Drawing.Point(117, 15);
		this._lblLoansTypeData.Name = "lblLoansTypeData";
		this._lblLoansTypeData.Size = new System.Drawing.Size(150, 22);
		this._lblLoansTypeData.TabIndex = 321;
		this._lblLoansTypeData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblDate.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDate.ForeColor = System.Drawing.Color.Black;
		this._lblDate.Location = new System.Drawing.Point(24, 117);
		this._lblDate.Name = "lblDate";
		this._lblDate.Size = new System.Drawing.Size(94, 21);
		this._lblDate.TabIndex = 319;
		this._lblDate.Text = "DATE GRANTED";
		this._lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblPicturePath.BackColor = System.Drawing.Color.White;
		this._lblPicturePath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblPicturePath.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPicturePath.ForeColor = System.Drawing.Color.Black;
		this._lblPicturePath.Location = new System.Drawing.Point(370, 115);
		this._lblPicturePath.Name = "lblPicturePath";
		this._lblPicturePath.Size = new System.Drawing.Size(150, 22);
		this._lblPicturePath.TabIndex = 392;
		this._lblPicturePath.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this._lblPicturePath.Visible = false;
		this._lblFormData.BackColor = System.Drawing.Color.White;
		this._lblFormData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblFormData.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFormData.ForeColor = System.Drawing.Color.Black;
		this._lblFormData.Location = new System.Drawing.Point(539, 430);
		this._lblFormData.Name = "lblFormData";
		this._lblFormData.Size = new System.Drawing.Size(90, 22);
		this._lblFormData.TabIndex = 320;
		this._lblFormData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblFormData.Visible = false;
		this._lblApprovalNumber.BackColor = System.Drawing.Color.White;
		this._lblApprovalNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblApprovalNumber.Font = new System.Drawing.Font("Tahoma", 24f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblApprovalNumber.Location = new System.Drawing.Point(539, 464);
		this._lblApprovalNumber.Name = "lblApprovalNumber";
		this._lblApprovalNumber.Size = new System.Drawing.Size(153, 22);
		this._lblApprovalNumber.TabIndex = 306;
		this._lblApprovalNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblApprovalNumber.Visible = false;
		base.AcceptButton = null;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(1320, 577);
		base.Controls.Add(this._pnlData);
		base.Controls.Add(this._grdDetail);
		base.Controls.Add(this._lblFormData);
		base.Controls.Add(this._lblApprovalNumber);
		base.Margin = new System.Windows.Forms.Padding(2);
		base.Name = "frmTSLoanApproval";
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnF5, 0);
		base.Controls.SetChildIndex(this.btnF2, 0);
		base.Controls.SetChildIndex(this._lblApprovalNumber, 0);
		base.Controls.SetChildIndex(this.btnUpdate, 0);
		base.Controls.SetChildIndex(this.btnAdd, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this._lblFormData, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this.btnDelete, 0);
		base.Controls.SetChildIndex(this._grdDetail, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		((System.ComponentModel.ISupportInitialize)this._grdDetail).EndInit();
		this._pnlData.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._picPicture).EndInit();
		base.ResumeLayout(false);
	}

	public void ClearInfo()
	{
		lblLoansTypeData.Text = "";
		lblFormNoData.Text = "";
		lblEmployeeData.Text = "";
		lblDateData.Text = "";
		lblReferenceData.Text = "";
		lblAmountData.Text = "";
		btnAdd.Enabled = false;
		btnDelete.Enabled = false;
		GridDelete();
		GridFill();
		btnAdd.BackColor = Color.Transparent;
		btnDelete.BackColor = Color.Transparent;
	}

	public void GridDelete()
	{
		myDSGrid.Clear();
	}

	public void GridFill()
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[2];
		string text = "";
		text = "SELECT 'Company Loan' AS loan_type, form_no, RTRIM(RTRIM(last_name) + ', ' + RTRIM(first_name) + ' ' + RTRIM(middle_name) + ' ' + RTRIM(suffix)) AS employee_name, date_granted, RTRIM(remark) AS reference, amount_loan, 0.0 AS prior_deduction, 0.0 AS interest, amortization, CASE type_schedule WHEN 'M' THEN 'Monthly' WHEN 'S' THEN 'Semi-Monthly' WHEN 'W' THEN 'Weekly' END AS type_schedule, start_deduction, first_day, second_day, CASE day_week WHEN 1 THEN 'Mon.' WHEN 2 THEN 'Tues.' WHEN 3 THEN 'Wed.' WHEN 4 THEN 'Thurs.' WHEN 5 THEN 'Fri.' WHEN 6 THEN 'Sat.' WHEN 7 THEN 'Sun.' END day_week, CASE value_amount WHEN 'W' THEN 'Whole' WHEN 'S' THEN 'Split' END AS value_amount, '' AS picture_path, '' AS type FROM Company_Loan INNER JOIN Employee ON Company_Loan.employee_code = Employee.code WHERE status = 0 UNION SELECT 'Pagibig Loan' AS loan_type, form_no, RTRIM(RTRIM(last_name) + ', ' + RTRIM(first_name) + ' ' + RTRIM(middle_name) + ' ' + RTRIM(suffix)) AS employee_name, date_granted, RTRIM(reference_no) AS reference, amount_loan, prior_deduction, interest, amortization, CASE type_schedule WHEN 'M' THEN 'Monthly' WHEN 'S' THEN 'Semi-Monthly' WHEN 'W' THEN 'Weekly' END AS type_schedule, start_deduction, first_day, second_day, CASE day_week WHEN 1 THEN 'Mon.' WHEN 2 THEN 'Tues.' WHEN 3 THEN 'Wed.' WHEN 4 THEN 'Thurs.' WHEN 5 THEN 'Fri.' WHEN 6 THEN 'Sat.' WHEN 7 THEN 'Sun.' END day_week, CASE value_amount WHEN 'W' THEN 'Whole' WHEN 'S' THEN 'Split' END AS value_amount, Pagibig_Loan.picture_path, CASE type WHEN 'C' THEN 'Calamity' WHEN 'R' THEN 'Regular' WHEN 'P' THEN 'Special' END AS type FROM Pagibig_Loan INNER JOIN Employee ON Pagibig_Loan.employee_code = Employee.code WHERE status = 0 UNION SELECT 'SSS Loan' AS loan_type, form_no, RTRIM(RTRIM(last_name) + ', ' + RTRIM(first_name) + ' ' + RTRIM(middle_name) + ' ' + RTRIM(suffix)) AS employee_name, date_granted, RTRIM(reference_no) AS reference, amount_loan, prior_deduction, interest, amortization, CASE type_schedule WHEN 'M' THEN 'Monthly' WHEN 'S' THEN 'Semi-Monthly' WHEN 'W' THEN 'Weekly' END AS type_schedule, start_deduction,  first_day, second_day, CASE day_week WHEN 1 THEN 'Mon.' WHEN 2 THEN 'Tues.' WHEN 3 THEN 'Wed.' WHEN 4 THEN 'Thurs.' WHEN 5 THEN 'Fri.' WHEN 6 THEN 'Sat.' WHEN 7 THEN 'Sun.' END day_week, CASE value_amount WHEN 'W' THEN 'Whole' WHEN 'S' THEN 'Split' END AS value_amount, SSS_Loan.picture_path, CASE type WHEN 'S' THEN 'Salary' WHEN 'C' THEN 'Calamity' WHEN 'E' THEN 'Educational' WHEN 'M' THEN 'Emergency' WHEN 'I' THEN 'Stock Investment' END AS type FROM SSS_Loan INNER JOIN Employee ON SSS_Loan.employee_code = Employee.code WHERE status = 0";
		myDAGrid = new SqlDataAdapter(text, selectConnection);
		myDAGrid.Fill(myDSGrid, "Loans");
		array[0] = myDSGrid.Tables[0].Columns["loan_type"];
		array[1] = myDSGrid.Tables[0].Columns["form_no"];
		myDSGrid.Tables[0].PrimaryKey = array;
		grdDetail.DataSource = myDSGrid;
	}

	public override void ProcessAdd()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		ValidateData();
		if (blnPass && modMessages.ApprovedMessage("loan") == 1)
		{
			Enabled = false;
			myConnection.Open();
			sqlCommand.Connection = myConnection;
			SqlTransaction mySQLTransaction = myConnection.BeginTransaction();
			sqlCommand.Parameters.AddWithValue("@form_no", lblFormNoData.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@encoded_by", modVariable.strShareCurrentEmployee);
			sqlCommand.Transaction = mySQLTransaction;
			if (Operators.CompareString(lblLoansTypeData.Text, "Company Loan", TextCompare: false) == 0)
			{
				sqlCommand.CommandText = "UPDATE Company_Loan SET status = 1, approved_by = @encoded_by FROM Company_Loan WHERE form_no = @form_no";
			}
			else if (Operators.CompareString(lblLoansTypeData.Text, "Pagibig Loan", TextCompare: false) == 0)
			{
				sqlCommand.CommandText = "UPDATE Pagibig_Loan SET status = 1, approved_by = @encoded_by FROM Pagibig_Loan WHERE form_no = @form_no";
			}
			else if (Operators.CompareString(lblLoansTypeData.Text, "SSS Loan", TextCompare: false) == 0)
			{
				sqlCommand.CommandText = "UPDATE SSS_Loan SET status = 1, approved_by = @encoded_by FROM SSS_Loan WHERE form_no = @form_no";
			}
			sqlCommand.ExecuteNonQuery();
			modFunctions.AddProcess(strAccessForm, 5, Conversions.ToDecimal(lblFormNoData.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneApprovedInfo();
			ClearInfo();
			grdDetail.Focus();
		}
	}

	public override void ProcessDelete()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		ValidateData();
		if (blnPass && modMessages.RejectMessage("loan") == 1)
		{
			Enabled = false;
			myConnection.Open();
			sqlCommand.Connection = myConnection;
			SqlTransaction mySQLTransaction = myConnection.BeginTransaction();
			switch (lblLoansTypeData.Text.Trim())
			{
			case "Company Loan":
				sqlCommand.CommandText = "UPDATE Company_Loan SET status = -1, approved_by = @encoded_by WHERE form_no = @form_no";
				break;
			case "Pagibig Loan":
				sqlCommand.CommandText = "UPDATE Pagibig_Loan SET status = -1, approved_by = @encoded_by WHERE form_no = @form_no";
				break;
			case "SSS Loan":
				sqlCommand.CommandText = "UPDATE SSS_Loan SET status = -1, approved_by = @encoded_by WHERE form_no = @form_no";
				break;
			}
			sqlCommand.Parameters.AddWithValue("@form_no", lblFormNoData.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@encoded_by", modVariable.strShareCurrentEmployee);
			sqlCommand.Transaction = mySQLTransaction;
			sqlCommand.ExecuteNonQuery();
			modFunctions.AddProcess(strAccessForm, 6, Conversions.ToDecimal(lblFormNoData.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneRejectedInfo();
			ClearInfo();
			grdDetail.Focus();
		}
	}

	private void ValidateData()
	{
		blnPass = true;
		if (modFunctions.DeterminePost(DateAndTime.Now))
		{
			modMessages.PostError(DateAndTime.Now);
			blnPass = false;
		}
	}

	public override void FormKeyDown(KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmTSLoanApproval_Load(object sender, EventArgs e)
	{
		ToolTip toolTip = new ToolTip();
		toolTip.AutoPopDelay = 5000;
		toolTip.InitialDelay = 1000;
		toolTip.ReshowDelay = 500;
		toolTip.ShowAlways = true;
		toolTip.SetToolTip(btnAdd, "Approve Transaction");
		toolTip.SetToolTip(btnDelete, "Reject Transaction");
		modVariable.strShareOverwriteAccess = "";
		grdDetail.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
		GridFill();
	}

	private void grdDetail_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		if (grdDetail.RowCount > 0)
		{
			lblLoansTypeData.Text = Conversions.ToString(grdDetail[0, grdDetail.CurrentCell.RowIndex].Value);
			lblFormNoData.Text = Conversions.ToString(grdDetail[1, grdDetail.CurrentCell.RowIndex].Value);
			lblEmployeeData.Text = Conversions.ToString(grdDetail[2, grdDetail.CurrentCell.RowIndex].Value);
			lblDateData.Text = Strings.Format(RuntimeHelpers.GetObjectValue(grdDetail[3, grdDetail.CurrentCell.RowIndex].Value), "MM/dd/yyyy");
			lblReferenceData.Text = Conversions.ToString(grdDetail[4, grdDetail.CurrentCell.RowIndex].Value);
			lblAmountData.Text = Strings.Format(RuntimeHelpers.GetObjectValue(grdDetail[5, grdDetail.CurrentCell.RowIndex].Value), "#,##0.00");
			lblPicturePath.Text = Strings.Trim(Conversions.ToString(grdDetail[15, grdDetail.CurrentCell.RowIndex].Value));
			lblTypeData.Text = Strings.Trim(Conversions.ToString(grdDetail[16, grdDetail.CurrentCell.RowIndex].Value));
			btnAdd.Enabled = true;
			btnDelete.Enabled = true;
			btnAdd.BackgroundImage = Resources.Approved;
			btnDelete.BackgroundImage = Resources.Reject;
		}
		else
		{
			lblLoansType.Text = "";
			lblLoansTypeData.Text = "";
			lblFormNo.Text = "";
			lblFormNoData.Text = "";
			lblEmployee.Text = "";
			lblEmployeeData.Text = "";
			lblDateData.Text = "";
			lblDateData.Text = "";
			lblReference.Text = "";
			lblReferenceData.Text = "";
			lblAmount.Text = "";
			lblAmountData.Text = "";
			lblPicturePath.Text = "";
			lblTypeData.Text = "";
			btnAdd.Enabled = false;
			btnDelete.Enabled = false;
			btnAdd.BackgroundImage = Resources.Approved_Disabled;
			btnDelete.BackgroundImage = Resources.Reject_Disabled;
		}
		if (Operators.CompareString(lblPicturePath.Text, "", TextCompare: false) == 0)
		{
			picPicture.Visible = false;
			lblPicture.Visible = false;
		}
		else if (modFileProperty.IsExistFilename(lblPicturePath.Text.Trim()))
		{
			picPicture.Image = Image.FromFile(lblPicturePath.Text.Trim());
			picPicture.Visible = true;
			lblPicture.Visible = true;
		}
		else
		{
			picPicture.Visible = false;
			lblPicture.Visible = false;
		}
	}

	private void btnAdd_MouseEnter(object sender, EventArgs e)
	{
		btnAdd.Cursor = Cursors.Hand;
	}

	private void btnAdd_MouseLeave(object sender, EventArgs e)
	{
		btnAdd.Cursor = Cursors.Default;
	}

	private void btnDelete_MouseEnter(object sender, EventArgs e)
	{
		btnDelete.Cursor = Cursors.Hand;
	}

	private void btnDelete_MouseLeave(object sender, EventArgs e)
	{
		btnDelete.Cursor = Cursors.Default;
	}

	private void picPicture_DoubleClick(object sender, EventArgs e)
	{
		frmRFEmployeeFileInfo frmRFEmployeeFileInfo2 = new frmRFEmployeeFileInfo();
		AddOwnedForm(frmRFEmployeeFileInfo2);
		frmRFEmployeeFileInfo2.strPicturePath = Strings.Trim(lblPicturePath.Text);
		frmRFEmployeeFileInfo2.ShowDialog();
	}
}
