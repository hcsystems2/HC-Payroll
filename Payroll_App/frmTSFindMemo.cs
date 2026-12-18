using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Payroll_App.My.Resources;

namespace Payroll_App;

[DesignerGenerated]
public class frmTSFindMemo : frmDialogOK
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("grdMemo")]
	private DataGridView _grdMemo;

	[CompilerGenerated]
	[AccessedThroughProperty("grdEmployee")]
	private DataGridView _grdEmployee;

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
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblMemoNo")]
	private Label _lblMemoNo;

	[CompilerGenerated]
	[AccessedThroughProperty("txtMemoNo")]
	private ccTextBox _txtMemoNo;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpDate")]
	private DateTimePicker _dtpDate;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDateGranted")]
	private Label _lblDateGranted;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFirstName")]
	private Label _lblFirstName;

	[CompilerGenerated]
	[AccessedThroughProperty("txtFirst")]
	private ccTextBox _txtFirst;

	[CompilerGenerated]
	[AccessedThroughProperty("txtSender")]
	private ccTextBox _txtSender;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSender")]
	private Label _lblSender;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSubject")]
	private Label _lblSubject;

	[CompilerGenerated]
	[AccessedThroughProperty("txtSubject")]
	private ccTextBox _txtSubject;

	[CompilerGenerated]
	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[CompilerGenerated]
	[AccessedThroughProperty("txtFormNo")]
	private ccTextBox _txtFormNo;

	[CompilerGenerated]
	[AccessedThroughProperty("btnFind")]
	private Button _btnFind;

	[CompilerGenerated]
	[AccessedThroughProperty("txtLast")]
	private ccTextBox _txtLast;

	[CompilerGenerated]
	[AccessedThroughProperty("txtMiddle")]
	private ccTextBox _txtMiddle;

	[CompilerGenerated]
	[AccessedThroughProperty("lblLastName")]
	private Label _lblLastName;

	[CompilerGenerated]
	[AccessedThroughProperty("lblMiddleName")]
	private Label _lblMiddleName;

	[CompilerGenerated]
	[AccessedThroughProperty("btnPreviewMemo")]
	private ccPreviewPayslipButton _btnPreviewMemo;

	[CompilerGenerated]
	[AccessedThroughProperty("colFormNo")]
	private DataGridViewTextBoxColumn _colFormNo;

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

	private bool blnPass;

	public decimal dblGridCount;

	private SqlDataAdapter myDAGrid;

	private DataSet myDSGrid;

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
			EventHandler value2 = grdMemo_SelectionChanged;
			DataGridViewCellEventHandler value3 = grdMemo_CellDoubleClick;
			DataGridView dataGridView = _grdMemo;
			if (dataGridView != null)
			{
				dataGridView.SelectionChanged -= value2;
				dataGridView.CellDoubleClick -= value3;
			}
			_grdMemo = value;
			dataGridView = _grdMemo;
			if (dataGridView != null)
			{
				dataGridView.SelectionChanged += value2;
				dataGridView.CellDoubleClick += value3;
			}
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

	internal virtual Label lblMemoNo
	{
		[CompilerGenerated]
		get
		{
			return _lblMemoNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblMemoNo = value;
		}
	}

	internal virtual ccTextBox txtMemoNo
	{
		[CompilerGenerated]
		get
		{
			return _txtMemoNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtMemoNo = value;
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

	internal virtual Label lblDateGranted
	{
		[CompilerGenerated]
		get
		{
			return _lblDateGranted;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDateGranted = value;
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

	internal virtual ccTextBox txtFirst
	{
		[CompilerGenerated]
		get
		{
			return _txtFirst;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtFirst = value;
		}
	}

	internal virtual ccTextBox txtSender
	{
		[CompilerGenerated]
		get
		{
			return _txtSender;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtSender = value;
		}
	}

	internal virtual Label lblSender
	{
		[CompilerGenerated]
		get
		{
			return _lblSender;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblSender = value;
		}
	}

	internal virtual Label lblSubject
	{
		[CompilerGenerated]
		get
		{
			return _lblSubject;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblSubject = value;
		}
	}

	internal virtual ccTextBox txtSubject
	{
		[CompilerGenerated]
		get
		{
			return _txtSubject;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtSubject = value;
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

	internal virtual ccTextBox txtFormNo
	{
		[CompilerGenerated]
		get
		{
			return _txtFormNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtFormNo = value;
		}
	}

	protected virtual Button btnFind
	{
		[CompilerGenerated]
		get
		{
			return _btnFind;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnFind_Click;
			Button button = _btnFind;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnFind = value;
			button = _btnFind;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual ccTextBox txtLast
	{
		[CompilerGenerated]
		get
		{
			return _txtLast;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtLast = value;
		}
	}

	internal virtual ccTextBox txtMiddle
	{
		[CompilerGenerated]
		get
		{
			return _txtMiddle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtMiddle = value;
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

	public frmTSFindMemo()
	{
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
		this._grdMemo = new System.Windows.Forms.DataGridView();
		this._grdEmployee = new System.Windows.Forms.DataGridView();
		this._DataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._DataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._pnlData = new System.Windows.Forms.Panel();
		this._lblLastName = new System.Windows.Forms.Label();
		this._lblMiddleName = new System.Windows.Forms.Label();
		this._txtLast = new Payroll_App.ccTextBox();
		this._txtMiddle = new Payroll_App.ccTextBox();
		this._Label1 = new System.Windows.Forms.Label();
		this._txtFormNo = new Payroll_App.ccTextBox();
		this._btnFind = new System.Windows.Forms.Button();
		this._lblFirstName = new System.Windows.Forms.Label();
		this._txtFirst = new Payroll_App.ccTextBox();
		this._txtSender = new Payroll_App.ccTextBox();
		this._lblSender = new System.Windows.Forms.Label();
		this._lblSubject = new System.Windows.Forms.Label();
		this._txtSubject = new Payroll_App.ccTextBox();
		this._dtpDate = new System.Windows.Forms.DateTimePicker();
		this._lblDateGranted = new System.Windows.Forms.Label();
		this._lblMemoNo = new System.Windows.Forms.Label();
		this._txtMemoNo = new Payroll_App.ccTextBox();
		this._btnPreviewMemo = new Payroll_App.ccPreviewPayslipButton();
		this._colFormNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colBenefitCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEmployee = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colFilePath = new System.Windows.Forms.DataGridViewTextBoxColumn();
		((System.ComponentModel.ISupportInitialize)this._grdMemo).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._grdEmployee).BeginInit();
		this._pnlData.SuspendLayout();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(663, 446);
		this.btnOK.TabIndex = 3;
		this.btnOK.Visible = false;
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(719, 13);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(689, 13);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(671, 25);
		this.btnTitle.Text = " NTE MEMO";
		this._grdMemo.AllowUserToAddRows = false;
		this._grdMemo.AllowUserToDeleteRows = false;
		dataGridViewCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.Color.White;
		this._grdMemo.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
		this._grdMemo.BackgroundColor = System.Drawing.Color.White;
		this._grdMemo.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdMemo.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this._grdMemo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdMemo.Columns.AddRange(this._colFormNo, this._colBenefitCode, this._colEmployee, this._Column2, this._Column1, this._colFilePath);
		this._grdMemo.DataMember = "Memo";
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdMemo.DefaultCellStyle = dataGridViewCellStyle3;
		this._grdMemo.EnableHeadersVisualStyles = false;
		this._grdMemo.GridColor = System.Drawing.Color.White;
		this._grdMemo.Location = new System.Drawing.Point(12, 225);
		this._grdMemo.Name = "grdMemo";
		this._grdMemo.ReadOnly = true;
		this._grdMemo.RowHeadersVisible = false;
		dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
		this._grdMemo.RowsDefaultCellStyle = dataGridViewCellStyle4;
		this._grdMemo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdMemo.Size = new System.Drawing.Size(664, 159);
		this._grdMemo.TabIndex = 1;
		this._grdMemo.TabStop = false;
		this._grdEmployee.AllowUserToAddRows = false;
		this._grdEmployee.AllowUserToDeleteRows = false;
		dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
		this._grdEmployee.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
		this._grdEmployee.BackgroundColor = System.Drawing.Color.White;
		this._grdEmployee.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle6.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle6.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdEmployee.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
		this._grdEmployee.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdEmployee.Columns.AddRange(this._DataGridViewTextBoxColumn1, this._DataGridViewTextBoxColumn2, this._DataGridViewTextBoxColumn3);
		this._grdEmployee.DataMember = "Memo_Employee";
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle7.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle7.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdEmployee.DefaultCellStyle = dataGridViewCellStyle7;
		this._grdEmployee.EnableHeadersVisualStyles = false;
		this._grdEmployee.GridColor = System.Drawing.Color.White;
		this._grdEmployee.Location = new System.Drawing.Point(12, 390);
		this._grdEmployee.Name = "grdEmployee";
		this._grdEmployee.ReadOnly = true;
		this._grdEmployee.RowHeadersVisible = false;
		dataGridViewCellStyle8.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle8.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle8.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.White;
		this._grdEmployee.RowsDefaultCellStyle = dataGridViewCellStyle8;
		this._grdEmployee.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdEmployee.Size = new System.Drawing.Size(328, 81);
		this._grdEmployee.TabIndex = 2;
		this._grdEmployee.TabStop = false;
		this._DataGridViewTextBoxColumn1.DataPropertyName = "form_no";
		this._DataGridViewTextBoxColumn1.HeaderText = "FORM NO.";
		this._DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1";
		this._DataGridViewTextBoxColumn1.ReadOnly = true;
		this._DataGridViewTextBoxColumn1.Visible = false;
		this._DataGridViewTextBoxColumn2.DataPropertyName = "employee_code";
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._DataGridViewTextBoxColumn2.DefaultCellStyle = dataGridViewCellStyle9;
		this._DataGridViewTextBoxColumn2.HeaderText = "CODE";
		this._DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2";
		this._DataGridViewTextBoxColumn2.ReadOnly = true;
		this._DataGridViewTextBoxColumn2.Width = 50;
		this._DataGridViewTextBoxColumn3.DataPropertyName = "employee_name";
		this._DataGridViewTextBoxColumn3.HeaderText = "EMPLOYEE";
		this._DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3";
		this._DataGridViewTextBoxColumn3.ReadOnly = true;
		this._DataGridViewTextBoxColumn3.Width = 250;
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._lblLastName);
		this._pnlData.Controls.Add(this._lblMiddleName);
		this._pnlData.Controls.Add(this._txtLast);
		this._pnlData.Controls.Add(this._txtMiddle);
		this._pnlData.Controls.Add(this._Label1);
		this._pnlData.Controls.Add(this._txtFormNo);
		this._pnlData.Controls.Add(this._btnFind);
		this._pnlData.Controls.Add(this._lblFirstName);
		this._pnlData.Controls.Add(this._txtFirst);
		this._pnlData.Controls.Add(this._txtSender);
		this._pnlData.Controls.Add(this._lblSender);
		this._pnlData.Controls.Add(this._lblSubject);
		this._pnlData.Controls.Add(this._txtSubject);
		this._pnlData.Controls.Add(this._dtpDate);
		this._pnlData.Controls.Add(this._lblDateGranted);
		this._pnlData.Controls.Add(this._lblMemoNo);
		this._pnlData.Controls.Add(this._txtMemoNo);
		this._pnlData.Location = new System.Drawing.Point(12, 65);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(731, 144);
		this._pnlData.TabIndex = 0;
		this._lblLastName.AutoSize = true;
		this._lblLastName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblLastName.ForeColor = System.Drawing.Color.Black;
		this._lblLastName.Location = new System.Drawing.Point(328, 111);
		this._lblLastName.Name = "lblLastName";
		this._lblLastName.Size = new System.Drawing.Size(65, 15);
		this._lblLastName.TabIndex = 408;
		this._lblLastName.Text = "Last Name";
		this._lblMiddleName.AutoSize = true;
		this._lblMiddleName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblMiddleName.ForeColor = System.Drawing.Color.Black;
		this._lblMiddleName.Location = new System.Drawing.Point(328, 79);
		this._lblMiddleName.Name = "lblMiddleName";
		this._lblMiddleName.Size = new System.Drawing.Size(81, 15);
		this._lblMiddleName.TabIndex = 407;
		this._lblMiddleName.Text = "Middle Name";
		this._txtLast.BackColor = System.Drawing.Color.White;
		this._txtLast.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtLast.ForeColor = System.Drawing.Color.Black;
		this._txtLast.Location = new System.Drawing.Point(420, 108);
		this._txtLast.MaxLength = 50;
		this._txtLast.Name = "txtLast";
		this._txtLast.Size = new System.Drawing.Size(209, 23);
		this._txtLast.TabIndex = 7;
		this._txtMiddle.BackColor = System.Drawing.Color.White;
		this._txtMiddle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtMiddle.ForeColor = System.Drawing.Color.Black;
		this._txtMiddle.Location = new System.Drawing.Point(420, 76);
		this._txtMiddle.MaxLength = 50;
		this._txtMiddle.Name = "txtMiddle";
		this._txtMiddle.Size = new System.Drawing.Size(209, 23);
		this._txtMiddle.TabIndex = 6;
		this._Label1.AutoSize = true;
		this._Label1.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._Label1.ForeColor = System.Drawing.Color.Black;
		this._Label1.Location = new System.Drawing.Point(9, 15);
		this._Label1.Name = "Label1";
		this._Label1.Size = new System.Drawing.Size(58, 15);
		this._Label1.TabIndex = 404;
		this._Label1.Text = "Form No.";
		this._txtFormNo.BackColor = System.Drawing.Color.White;
		this._txtFormNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtFormNo.ForeColor = System.Drawing.Color.Black;
		this._txtFormNo.Location = new System.Drawing.Point(101, 12);
		this._txtFormNo.MaxLength = 19;
		this._txtFormNo.Name = "txtFormNo";
		this._txtFormNo.Size = new System.Drawing.Size(209, 23);
		this._txtFormNo.TabIndex = 0;
		this._btnFind.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnFind.FlatAppearance.BorderSize = 0;
		this._btnFind.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnFind.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnFind.ForeColor = System.Drawing.Color.Black;
		this._btnFind.Location = new System.Drawing.Point(635, 12);
		this._btnFind.Name = "btnFind";
		this._btnFind.Size = new System.Drawing.Size(80, 22);
		this._btnFind.TabIndex = 8;
		this._btnFind.Text = "&FIND";
		this._btnFind.UseVisualStyleBackColor = false;
		this._lblFirstName.AutoSize = true;
		this._lblFirstName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFirstName.ForeColor = System.Drawing.Color.Black;
		this._lblFirstName.Location = new System.Drawing.Point(329, 47);
		this._lblFirstName.Name = "lblFirstName";
		this._lblFirstName.Size = new System.Drawing.Size(67, 15);
		this._lblFirstName.TabIndex = 401;
		this._lblFirstName.Text = "First Name";
		this._txtFirst.BackColor = System.Drawing.Color.White;
		this._txtFirst.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtFirst.ForeColor = System.Drawing.Color.Black;
		this._txtFirst.Location = new System.Drawing.Point(420, 44);
		this._txtFirst.MaxLength = 50;
		this._txtFirst.Name = "txtFirst";
		this._txtFirst.Size = new System.Drawing.Size(209, 23);
		this._txtFirst.TabIndex = 5;
		this._txtSender.BackColor = System.Drawing.Color.White;
		this._txtSender.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtSender.ForeColor = System.Drawing.Color.Black;
		this._txtSender.Location = new System.Drawing.Point(101, 108);
		this._txtSender.MaxLength = 50;
		this._txtSender.Name = "txtSender";
		this._txtSender.Size = new System.Drawing.Size(209, 23);
		this._txtSender.TabIndex = 3;
		this._lblSender.AutoSize = true;
		this._lblSender.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSender.ForeColor = System.Drawing.Color.Black;
		this._lblSender.Location = new System.Drawing.Point(9, 111);
		this._lblSender.Name = "lblSender";
		this._lblSender.Size = new System.Drawing.Size(57, 15);
		this._lblSender.TabIndex = 399;
		this._lblSender.Text = "Issued By";
		this._lblSubject.AutoSize = true;
		this._lblSubject.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSubject.ForeColor = System.Drawing.Color.Black;
		this._lblSubject.Location = new System.Drawing.Point(329, 15);
		this._lblSubject.Name = "lblSubject";
		this._lblSubject.Size = new System.Drawing.Size(47, 15);
		this._lblSubject.TabIndex = 397;
		this._lblSubject.Text = "Subject";
		this._txtSubject.BackColor = System.Drawing.Color.White;
		this._txtSubject.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtSubject.ForeColor = System.Drawing.Color.Black;
		this._txtSubject.Location = new System.Drawing.Point(420, 12);
		this._txtSubject.MaxLength = 50;
		this._txtSubject.Name = "txtSubject";
		this._txtSubject.Size = new System.Drawing.Size(209, 23);
		this._txtSubject.TabIndex = 4;
		this._dtpDate.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDate.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpDate.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpDate.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpDate.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpDate.Checked = false;
		this._dtpDate.CustomFormat = "MM/dd/yyyy";
		this._dtpDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpDate.Location = new System.Drawing.Point(101, 76);
		this._dtpDate.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
		this._dtpDate.Name = "dtpDate";
		this._dtpDate.ShowCheckBox = true;
		this._dtpDate.Size = new System.Drawing.Size(112, 23);
		this._dtpDate.TabIndex = 2;
		this._dtpDate.Value = new System.DateTime(2017, 10, 22, 12, 0, 0, 0);
		this._lblDateGranted.AutoSize = true;
		this._lblDateGranted.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDateGranted.ForeColor = System.Drawing.Color.Black;
		this._lblDateGranted.Location = new System.Drawing.Point(9, 82);
		this._lblDateGranted.Name = "lblDateGranted";
		this._lblDateGranted.Size = new System.Drawing.Size(33, 15);
		this._lblDateGranted.TabIndex = 114;
		this._lblDateGranted.Text = "Date";
		this._lblMemoNo.AutoSize = true;
		this._lblMemoNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblMemoNo.ForeColor = System.Drawing.Color.Black;
		this._lblMemoNo.Location = new System.Drawing.Point(10, 47);
		this._lblMemoNo.Name = "lblMemoNo";
		this._lblMemoNo.Size = new System.Drawing.Size(65, 15);
		this._lblMemoNo.TabIndex = 112;
		this._lblMemoNo.Text = "Memo No.";
		this._txtMemoNo.BackColor = System.Drawing.Color.White;
		this._txtMemoNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtMemoNo.ForeColor = System.Drawing.Color.Black;
		this._txtMemoNo.Location = new System.Drawing.Point(101, 44);
		this._txtMemoNo.MaxLength = 20;
		this._txtMemoNo.Name = "txtMemoNo";
		this._txtMemoNo.Size = new System.Drawing.Size(209, 23);
		this._txtMemoNo.TabIndex = 1;
		this._btnPreviewMemo.BackColor = System.Drawing.Color.Transparent;
		this._btnPreviewMemo.BackgroundImage = Payroll_App.My.Resources.Resources.Preview_Disabled;
		this._btnPreviewMemo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		this._btnPreviewMemo.Enabled = false;
		this._btnPreviewMemo.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
		this._btnPreviewMemo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnPreviewMemo.Location = new System.Drawing.Point(703, 225);
		this._btnPreviewMemo.Name = "btnPreviewMemo";
		this._btnPreviewMemo.Size = new System.Drawing.Size(40, 40);
		this._btnPreviewMemo.TabIndex = 417;
		this._btnPreviewMemo.UseVisualStyleBackColor = false;
		this._colFormNo.DataPropertyName = "form_no";
		this._colFormNo.HeaderText = "FORM NO.";
		this._colFormNo.Name = "colFormNo";
		this._colFormNo.ReadOnly = true;
		this._colFormNo.Width = 90;
		this._colBenefitCode.DataPropertyName = "memo_no";
		dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colBenefitCode.DefaultCellStyle = dataGridViewCellStyle10;
		this._colBenefitCode.HeaderText = "MEMO NO.";
		this._colBenefitCode.Name = "colBenefitCode";
		this._colBenefitCode.ReadOnly = true;
		this._colEmployee.DataPropertyName = "date";
		dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle11.Format = "d";
		this._colEmployee.DefaultCellStyle = dataGridViewCellStyle11;
		this._colEmployee.HeaderText = "DATE";
		this._colEmployee.Name = "colEmployee";
		this._colEmployee.ReadOnly = true;
		this._colEmployee.Width = 80;
		this._Column2.DataPropertyName = "sender";
		this._Column2.HeaderText = "ISSUED BY";
		this._Column2.Name = "Column2";
		this._Column2.ReadOnly = true;
		this._Column2.Width = 150;
		this._Column1.DataPropertyName = "subject";
		this._Column1.HeaderText = "SUBJECT";
		this._Column1.Name = "Column1";
		this._Column1.ReadOnly = true;
		this._Column1.Width = 200;
		this._colFilePath.DataPropertyName = "file_path";
		this._colFilePath.HeaderText = "FILE PATH";
		this._colFilePath.Name = "colFilePath";
		this._colFilePath.ReadOnly = true;
		this._colFilePath.Visible = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(756, 490);
		base.Controls.Add(this._btnPreviewMemo);
		base.Controls.Add(this._pnlData);
		base.Controls.Add(this._grdEmployee);
		base.Controls.Add(this._grdMemo);
		base.Name = "frmTSFindMemo";
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this._grdMemo, 0);
		base.Controls.SetChildIndex(this._grdEmployee, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this._btnPreviewMemo, 0);
		((System.ComponentModel.ISupportInitialize)this._grdMemo).EndInit();
		((System.ComponentModel.ISupportInitialize)this._grdEmployee).EndInit();
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		base.ResumeLayout(false);
	}

	private void GridDoubleClick(DataGridViewCellEventArgs e)
	{
		if ((e.RowIndex >= 0) & (decimal.Compare(new decimal(e.RowIndex), dblGridCount) < 0))
		{
			modVariable.strShareFindMemo = Conversions.ToString(grdMemo[0, e.RowIndex].Value);
			Close();
		}
	}

	private void GridFill(SqlCommand myCommand)
	{
		DataColumn[] array = new DataColumn[1];
		myDAGrid = new SqlDataAdapter(myCommand);
		myDSGrid.Clear();
		myDAGrid.Fill(myDSGrid, "Memo");
		array[0] = myDSGrid.Tables["Memo"].Columns["form_no"];
		myDSGrid.Tables["Memo"].PrimaryKey = array;
		grdMemo.DataSource = myDSGrid.Tables["Memo"];
		dblGridCount = new decimal(grdMemo.RowCount);
		if (grdMemo.RowCount > 0)
		{
			btnPreviewMemo.Enabled = true;
		}
		else
		{
			btnPreviewMemo.Enabled = false;
		}
	}

	public void GridEmployeeFill(int dblFormNo)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[2];
		if (myDSGrid.Tables.Contains("Memo_Employee"))
		{
			myDSGrid.Tables["Memo_Employee"].Clear();
		}
		myDAGrid = new SqlDataAdapter("SELECT form_no, employee_code, RTRIM(last_name) + ', ' + RTRIM(first_name) + ' ' + RTRIM(middle_name) AS employee_name FROM Memo_Employee INNER JOIN Employee ON Memo_Employee.employee_code = Employee.code WHERE Memo_Employee.form_no = " + Conversions.ToString(dblFormNo), selectConnection);
		myDAGrid.Fill(myDSGrid, "Memo_Employee");
		array[0] = myDSGrid.Tables["Memo_Employee"].Columns["form_no"];
		array[1] = myDSGrid.Tables["Memo_Employee"].Columns["employee_code"];
		myDSGrid.Tables["Memo_Employee"].PrimaryKey = array;
		grdEmployee.DataSource = myDSGrid.Tables["Memo_Employee"];
	}

	private void btnFind_Click(object sender, EventArgs e)
	{
		string text = "";
		if ((Operators.CompareString(txtFirst.Text.Trim(), "", TextCompare: false) == 0) & (Operators.CompareString(txtMiddle.Text.Trim(), "", TextCompare: false) == 0) & (Operators.CompareString(txtLast.Text.Trim(), "", TextCompare: false) == 0))
		{
			text = "SELECT Memo.form_no, RTRIM(memo_no) AS memo_no, [date], RTRIM(sender) AS sender, RTRIM(subject) AS subject, file_path FROM Memo WHERE type = 'N' AND 1=1 ";
			if (Operators.CompareString(txtFormNo.Text.Trim(), "", TextCompare: false) != 0)
			{
				text += " AND Memo.form_no LIKE @form_no ";
			}
			if (Operators.CompareString(txtMemoNo.Text.Trim(), "", TextCompare: false) != 0)
			{
				text += " AND memo_no LIKE @memo_no ";
			}
			if (Operators.CompareString(txtSender.Text.Trim(), "", TextCompare: false) != 0)
			{
				text += " AND sender LIKE @sender ";
			}
			if (Operators.CompareString(txtSubject.Text.Trim(), "", TextCompare: false) != 0)
			{
				text += " AND subject LIKE @subject ";
			}
		}
		else
		{
			text = "SELECT Memo.form_no, RTRIM(memo_no) AS memo_no, [date], RTRIM(sender) AS sender, RTRIM(subject) AS subject, file_path FROM Memo INNER JOIN Memo_Employee ON Memo.form_no = Memo_Employee.form_no INNER JOIN Employee ON Memo_Employee.employee_code = Employee.code WHERE type = 'N' AND 1=1 ";
			if (Operators.CompareString(txtFormNo.Text.Trim(), "", TextCompare: false) != 0)
			{
				text += " AND Memo.form_no LIKE @form_no ";
			}
			if (Operators.CompareString(txtMemoNo.Text.Trim(), "", TextCompare: false) != 0)
			{
				text += " AND memo_no LIKE @memo_no ";
			}
			if (Operators.CompareString(txtSender.Text.Trim(), "", TextCompare: false) != 0)
			{
				text += " AND sender LIKE @sender ";
			}
			if (Operators.CompareString(txtSubject.Text.Trim(), "", TextCompare: false) != 0)
			{
				text += " AND subject LIKE @subject ";
			}
			if (Operators.CompareString(txtFirst.Text.Trim(), "", TextCompare: false) != 0)
			{
				text += " AND first_name LIKE @first_name ";
			}
			if (Operators.CompareString(txtMiddle.Text.Trim(), "", TextCompare: false) != 0)
			{
				text += " AND middle_name LIKE @middle_name ";
			}
			if (Operators.CompareString(txtLast.Text.Trim(), "", TextCompare: false) != 0)
			{
				text += " AND last_name LIKE @last_name ";
			}
		}
		using SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		using SqlCommand sqlCommand = new SqlCommand(text, sqlConnection);
		if (Operators.CompareString(txtFormNo.Text.Trim(), "", TextCompare: false) != 0)
		{
			sqlCommand.Parameters.AddWithValue("@form_no", "%" + txtFormNo.Text.Trim() + "%");
		}
		if (Operators.CompareString(txtMemoNo.Text.Trim(), "", TextCompare: false) != 0)
		{
			sqlCommand.Parameters.AddWithValue("@memo_no", "%" + txtMemoNo.Text.Trim() + "%");
		}
		if (Operators.CompareString(txtSender.Text.Trim(), "", TextCompare: false) != 0)
		{
			sqlCommand.Parameters.AddWithValue("@sender", "%" + txtSender.Text.Trim() + "%");
		}
		if (Operators.CompareString(txtSubject.Text.Trim(), "", TextCompare: false) != 0)
		{
			sqlCommand.Parameters.AddWithValue("@subject", "%" + txtSubject.Text.Trim() + "%");
		}
		if (Operators.CompareString(txtFirst.Text.Trim(), "", TextCompare: false) != 0)
		{
			sqlCommand.Parameters.AddWithValue("@first_name", "%" + txtFirst.Text.Trim() + "%");
		}
		if (Operators.CompareString(txtMiddle.Text.Trim(), "", TextCompare: false) != 0)
		{
			sqlCommand.Parameters.AddWithValue("@middle_name", "%" + txtMiddle.Text.Trim() + "%");
		}
		if (Operators.CompareString(txtLast.Text.Trim(), "", TextCompare: false) != 0)
		{
			sqlCommand.Parameters.AddWithValue("@last_name", "%" + txtLast.Text.Trim() + "%");
		}
		sqlConnection.Open();
		GridFill(sqlCommand);
	}

	private void btnPreviewMemo_Click(object sender, EventArgs e)
	{
		string text = "";
		if (grdMemo.CurrentRow != null)
		{
			text = grdMemo[5, grdMemo.CurrentCell.RowIndex].Value.ToString().Trim();
		}
		try
		{
			if (Operators.CompareString(text, "", TextCompare: false) == 0)
			{
				modMessages.FileNotExistError("File");
			}
			else if (text.StartsWith("http://") || text.StartsWith("https://"))
			{
				Process.Start(new ProcessStartInfo(text)
				{
					UseShellExecute = true
				});
			}
			else if (File.Exists(text))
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

	private void grdMemo_SelectionChanged(object sender, EventArgs e)
	{
		if (grdMemo.CurrentRow != null)
		{
			int dblFormNo = Conversions.ToInteger(grdMemo[0, grdMemo.CurrentCell.RowIndex].Value);
			GridEmployeeFill(dblFormNo);
		}
	}

	private void grdMemo_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		GridDoubleClick(e);
	}
}
