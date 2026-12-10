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
public class frmRFTableBenefit : frmAUD
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("picLock")]
	private PictureBox _picLock;

	[CompilerGenerated]
	[AccessedThroughProperty("grdTable")]
	private DataGridView _grdTable;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDeMinimisBenefit")]
	private Label _lblDeMinimisBenefit;

	[CompilerGenerated]
	[AccessedThroughProperty("btnArrowDown")]
	private ccArrowDownButton _btnArrowDown;

	[CompilerGenerated]
	[AccessedThroughProperty("btnArrowUp")]
	private ccArrowUpButton _btnArrowUp;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbDeMinimisBenefit")]
	private ComboBox _cmbDeMinimisBenefit;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPeriod")]
	private Label _lblPeriod;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbPeriod")]
	private ComboBox _cmbPeriod;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCodeNumber")]
	private Label _lblCodeNumber;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpDate")]
	private DateTimePicker _dtpDate;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDate")]
	private Label _lblDate;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAmount")]
	private Label _lblAmount;

	[CompilerGenerated]
	[AccessedThroughProperty("txtAmount")]
	private ccTextBox _txtAmount;

	[CompilerGenerated]
	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[CompilerGenerated]
	[AccessedThroughProperty("lblUnusedVacationLeave")]
	private Label _lblUnusedVacationLeave;

	[CompilerGenerated]
	[AccessedThroughProperty("txtUnusedVacationLeave")]
	private ccTextBox _txtUnusedVacationLeave;

	[CompilerGenerated]
	[AccessedThroughProperty("colRefCode")]
	private DataGridViewTextBoxColumn _colRefCode;

	[CompilerGenerated]
	[AccessedThroughProperty("colBenefitCode")]
	private DataGridViewTextBoxColumn _colBenefitCode;

	[CompilerGenerated]
	[AccessedThroughProperty("from_range")]
	private DataGridViewTextBoxColumn _from_range;

	[CompilerGenerated]
	[AccessedThroughProperty("colPeriod")]
	private DataGridViewTextBoxColumn _colPeriod;

	[CompilerGenerated]
	[AccessedThroughProperty("colPeriodName")]
	private DataGridViewTextBoxColumn _colPeriodName;

	[CompilerGenerated]
	[AccessedThroughProperty("colAmount")]
	private DataGridViewTextBoxColumn _colAmount;

	[CompilerGenerated]
	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[CompilerGenerated]
	[AccessedThroughProperty("optYes")]
	private RadioButton _optYes;

	[CompilerGenerated]
	[AccessedThroughProperty("optNo")]
	private RadioButton _optNo;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNote2")]
	private Label _lblNote2;

	private SqlDataAdapter myDAGrid;

	private DataSet myDSGrid;

	private bool blnPass;

	internal virtual PictureBox picLock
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

	protected virtual DataGridView grdTable
	{
		[CompilerGenerated]
		get
		{
			return _grdTable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grdTable = value;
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

	internal virtual ccArrowDownButton btnArrowDown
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

	internal virtual ccArrowUpButton btnArrowUp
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

	internal virtual Label lblPeriod
	{
		[CompilerGenerated]
		get
		{
			return _lblPeriod;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblPeriod = value;
		}
	}

	internal virtual ComboBox cmbPeriod
	{
		[CompilerGenerated]
		get
		{
			return _cmbPeriod;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbPeriod = value;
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

	internal virtual GroupBox GroupBox1
	{
		[CompilerGenerated]
		get
		{
			return _GroupBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_GroupBox1 = value;
		}
	}

	internal virtual Label lblUnusedVacationLeave
	{
		[CompilerGenerated]
		get
		{
			return _lblUnusedVacationLeave;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblUnusedVacationLeave = value;
		}
	}

	internal virtual ccTextBox txtUnusedVacationLeave
	{
		[CompilerGenerated]
		get
		{
			return _txtUnusedVacationLeave;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtUnusedVacationLeave = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colRefCode
	{
		[CompilerGenerated]
		get
		{
			return _colRefCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colRefCode = value;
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

	internal virtual DataGridViewTextBoxColumn from_range
	{
		[CompilerGenerated]
		get
		{
			return _from_range;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_from_range = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colPeriod
	{
		[CompilerGenerated]
		get
		{
			return _colPeriod;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colPeriod = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colPeriodName
	{
		[CompilerGenerated]
		get
		{
			return _colPeriodName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colPeriodName = value;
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

	internal virtual GroupBox GroupBox2
	{
		[CompilerGenerated]
		get
		{
			return _GroupBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_GroupBox2 = value;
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

	internal virtual Label lblNote2
	{
		[CompilerGenerated]
		get
		{
			return _lblNote2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNote2 = value;
		}
	}

	public frmRFTableBenefit()
	{
		Activated += frmRFTablBenefit_Activated;
		Load += frmRFTableSSS_Load;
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
		this._picLock = new System.Windows.Forms.PictureBox();
		this._grdTable = new System.Windows.Forms.DataGridView();
		this._colRefCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colBenefitCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._from_range = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colPeriod = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colPeriodName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._lblDeMinimisBenefit = new System.Windows.Forms.Label();
		this._btnArrowDown = new Payroll_App.ccArrowDownButton();
		this._btnArrowUp = new Payroll_App.ccArrowUpButton();
		this._cmbDeMinimisBenefit = new System.Windows.Forms.ComboBox();
		this._lblPeriod = new System.Windows.Forms.Label();
		this._cmbPeriod = new System.Windows.Forms.ComboBox();
		this._lblCode = new System.Windows.Forms.Label();
		this._lblCodeNumber = new System.Windows.Forms.Label();
		this._dtpDate = new System.Windows.Forms.DateTimePicker();
		this._lblDate = new System.Windows.Forms.Label();
		this._pnlData = new System.Windows.Forms.Panel();
		this._GroupBox2 = new System.Windows.Forms.GroupBox();
		this._optYes = new System.Windows.Forms.RadioButton();
		this._optNo = new System.Windows.Forms.RadioButton();
		this._GroupBox1 = new System.Windows.Forms.GroupBox();
		this._lblUnusedVacationLeave = new System.Windows.Forms.Label();
		this._txtUnusedVacationLeave = new Payroll_App.ccTextBox();
		this._lblAmount = new System.Windows.Forms.Label();
		this._txtAmount = new Payroll_App.ccTextBox();
		this._lblNote2 = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this._picLock).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._grdTable).BeginInit();
		this._pnlData.SuspendLayout();
		this._GroupBox2.SuspendLayout();
		this._GroupBox1.SuspendLayout();
		base.SuspendLayout();
		this.btnAdd.FlatAppearance.BorderSize = 0;
		this.btnAdd.Location = new System.Drawing.Point(231, 310);
		this.btnAdd.TabIndex = 9;
		this.btnUpdate.FlatAppearance.BorderSize = 0;
		this.btnUpdate.Location = new System.Drawing.Point(231, 310);
		this.btnUpdate.TabIndex = 10;
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(790, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(760, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(742, 25);
		this.btnTitle.Text = "REFERENCE - TABLE - BENEFIT";
		this.btnDelete.FlatAppearance.BorderSize = 0;
		this.btnDelete.Location = new System.Drawing.Point(12, 310);
		this.btnDelete.TabIndex = 11;
		this.btnF2.FlatAppearance.BorderSize = 0;
		this.btnF2.Location = new System.Drawing.Point(675, 13);
		this.btnF5.FlatAppearance.BorderSize = 0;
		this.btnF5.Location = new System.Drawing.Point(582, 13);
		this._picLock.BackgroundImage = Payroll_App.My.Resources.Resources.Lock;
		this._picLock.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picLock.Location = new System.Drawing.Point(12, 43);
		this._picLock.Name = "picLock";
		this._picLock.Size = new System.Drawing.Size(36, 36);
		this._picLock.TabIndex = 78;
		this._picLock.TabStop = false;
		this._picLock.Visible = false;
		this._grdTable.AllowUserToAddRows = false;
		this._grdTable.AllowUserToDeleteRows = false;
		dataGridViewCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.Color.White;
		this._grdTable.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
		this._grdTable.BackgroundColor = System.Drawing.Color.White;
		this._grdTable.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdTable.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this._grdTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdTable.Columns.AddRange(this._colRefCode, this._colBenefitCode, this._from_range, this._colPeriod, this._colPeriodName, this._colAmount);
		this._grdTable.DataMember = "Table_Benefit_Detail";
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdTable.DefaultCellStyle = dataGridViewCellStyle3;
		this._grdTable.EnableHeadersVisualStyles = false;
		this._grdTable.GridColor = System.Drawing.Color.White;
		this._grdTable.Location = new System.Drawing.Point(327, 133);
		this._grdTable.Name = "grdTable";
		this._grdTable.ReadOnly = true;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdTable.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
		this._grdTable.RowHeadersVisible = false;
		dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
		this._grdTable.RowsDefaultCellStyle = dataGridViewCellStyle5;
		this._grdTable.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdTable.Size = new System.Drawing.Size(457, 401);
		this._grdTable.TabIndex = 6;
		this._grdTable.TabStop = false;
		this._colRefCode.DataPropertyName = "ref_code";
		this._colRefCode.HeaderText = "REF CODE";
		this._colRefCode.Name = "colRefCode";
		this._colRefCode.ReadOnly = true;
		this._colRefCode.Visible = false;
		this._colBenefitCode.DataPropertyName = "benefit_code";
		this._colBenefitCode.HeaderText = "BENEFIT CODE";
		this._colBenefitCode.Name = "colBenefitCode";
		this._colBenefitCode.ReadOnly = true;
		this._colBenefitCode.Visible = false;
		this._colBenefitCode.Width = 40;
		this._from_range.DataPropertyName = "benefit_name";
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle6.NullValue = null;
		this._from_range.DefaultCellStyle = dataGridViewCellStyle6;
		this._from_range.HeaderText = "NAME";
		this._from_range.Name = "from_range";
		this._from_range.ReadOnly = true;
		this._from_range.Width = 204;
		this._colPeriod.DataPropertyName = "period";
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle7.NullValue = null;
		this._colPeriod.DefaultCellStyle = dataGridViewCellStyle7;
		this._colPeriod.HeaderText = "PERIOD";
		this._colPeriod.Name = "colPeriod";
		this._colPeriod.ReadOnly = true;
		this._colPeriod.Visible = false;
		this._colPeriodName.DataPropertyName = "period_name";
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle8.Format = "N2";
		this._colPeriodName.DefaultCellStyle = dataGridViewCellStyle8;
		this._colPeriodName.HeaderText = "PERIOD";
		this._colPeriodName.Name = "colPeriodName";
		this._colPeriodName.ReadOnly = true;
		this._colAmount.DataPropertyName = "amount";
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle9.Format = "N2";
		this._colAmount.DefaultCellStyle = dataGridViewCellStyle9;
		this._colAmount.HeaderText = "MAX. AMOUNT";
		this._colAmount.Name = "colAmount";
		this._colAmount.ReadOnly = true;
		this._colAmount.Width = 130;
		this._lblDeMinimisBenefit.BackColor = System.Drawing.Color.Transparent;
		this._lblDeMinimisBenefit.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDeMinimisBenefit.Location = new System.Drawing.Point(327, 85);
		this._lblDeMinimisBenefit.Name = "lblDeMinimisBenefit";
		this._lblDeMinimisBenefit.Size = new System.Drawing.Size(199, 16);
		this._lblDeMinimisBenefit.TabIndex = 101;
		this._lblDeMinimisBenefit.Text = "De Minimis Benefit";
		this._lblDeMinimisBenefit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._btnArrowDown.BackgroundImage = Payroll_App.My.Resources.Resources.Arrow_Down;
		this._btnArrowDown.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnArrowDown.FlatAppearance.BorderSize = 0;
		this._btnArrowDown.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnArrowDown.Location = new System.Drawing.Point(790, 326);
		this._btnArrowDown.Name = "btnArrowDown";
		this._btnArrowDown.Size = new System.Drawing.Size(24, 24);
		this._btnArrowDown.TabIndex = 8;
		this._btnArrowDown.UseVisualStyleBackColor = true;
		this._btnArrowUp.BackgroundImage = Payroll_App.My.Resources.Resources.Arrow_Up_Disabled;
		this._btnArrowUp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnArrowUp.Enabled = false;
		this._btnArrowUp.FlatAppearance.BorderSize = 0;
		this._btnArrowUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnArrowUp.Location = new System.Drawing.Point(790, 296);
		this._btnArrowUp.Name = "btnArrowUp";
		this._btnArrowUp.Size = new System.Drawing.Size(24, 24);
		this._btnArrowUp.TabIndex = 7;
		this._btnArrowUp.UseVisualStyleBackColor = true;
		this._cmbDeMinimisBenefit.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbDeMinimisBenefit.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbDeMinimisBenefit.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbDeMinimisBenefit.DisplayMember = "name";
		this._cmbDeMinimisBenefit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbDeMinimisBenefit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbDeMinimisBenefit.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbDeMinimisBenefit.ForeColor = System.Drawing.Color.Black;
		this._cmbDeMinimisBenefit.Location = new System.Drawing.Point(327, 104);
		this._cmbDeMinimisBenefit.Name = "cmbDeMinimisBenefit";
		this._cmbDeMinimisBenefit.Size = new System.Drawing.Size(199, 23);
		this._cmbDeMinimisBenefit.TabIndex = 1;
		this._cmbDeMinimisBenefit.ValueMember = "code";
		this._lblPeriod.BackColor = System.Drawing.Color.Transparent;
		this._lblPeriod.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPeriod.Location = new System.Drawing.Point(532, 86);
		this._lblPeriod.Name = "lblPeriod";
		this._lblPeriod.Size = new System.Drawing.Size(95, 16);
		this._lblPeriod.TabIndex = 96;
		this._lblPeriod.Text = "Period";
		this._lblPeriod.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._cmbPeriod.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbPeriod.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbPeriod.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbPeriod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbPeriod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbPeriod.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbPeriod.ForeColor = System.Drawing.Color.Black;
		this._cmbPeriod.Items.AddRange(new object[3] { "Per Day", "Per Month", "Per Year" });
		this._cmbPeriod.Location = new System.Drawing.Point(532, 104);
		this._cmbPeriod.Name = "cmbPeriod";
		this._cmbPeriod.Size = new System.Drawing.Size(95, 23);
		this._cmbPeriod.TabIndex = 2;
		this._lblCode.AutoSize = true;
		this._lblCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCode.Location = new System.Drawing.Point(13, 15);
		this._lblCode.Name = "lblCode";
		this._lblCode.Size = new System.Drawing.Size(35, 15);
		this._lblCode.TabIndex = 85;
		this._lblCode.Text = "Code";
		this._lblCodeNumber.BackColor = System.Drawing.Color.White;
		this._lblCodeNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblCodeNumber.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCodeNumber.Location = new System.Drawing.Point(57, 12);
		this._lblCodeNumber.Name = "lblCodeNumber";
		this._lblCodeNumber.Size = new System.Drawing.Size(66, 23);
		this._lblCodeNumber.TabIndex = 84;
		this._lblCodeNumber.Text = "NEW";
		this._lblCodeNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._dtpDate.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDate.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpDate.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpDate.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpDate.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpDate.CustomFormat = "MM/dd/yyyy";
		this._dtpDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpDate.Location = new System.Drawing.Point(193, 12);
		this._dtpDate.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
		this._dtpDate.Name = "dtpDate";
		this._dtpDate.Size = new System.Drawing.Size(90, 23);
		this._dtpDate.TabIndex = 0;
		this._lblDate.AutoSize = true;
		this._lblDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDate.Location = new System.Drawing.Point(145, 16);
		this._lblDate.Name = "lblDate";
		this._lblDate.Size = new System.Drawing.Size(33, 15);
		this._lblDate.TabIndex = 83;
		this._lblDate.Text = "Date";
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._GroupBox2);
		this._pnlData.Controls.Add(this._GroupBox1);
		this._pnlData.Controls.Add(this._lblDate);
		this._pnlData.Controls.Add(this._dtpDate);
		this._pnlData.Controls.Add(this._lblCodeNumber);
		this._pnlData.Controls.Add(this._lblCode);
		this._pnlData.Location = new System.Drawing.Point(12, 132);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(299, 172);
		this._pnlData.TabIndex = 0;
		this._GroupBox2.Controls.Add(this._optYes);
		this._GroupBox2.Controls.Add(this._optNo);
		this._GroupBox2.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._GroupBox2.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._GroupBox2.Location = new System.Drawing.Point(16, 104);
		this._GroupBox2.Name = "GroupBox2";
		this._GroupBox2.Size = new System.Drawing.Size(267, 57);
		this._GroupBox2.TabIndex = 2;
		this._GroupBox2.TabStop = false;
		this._GroupBox2.Text = "Leave With Pay include in Basic";
		this._optYes.AutoSize = true;
		this._optYes.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optYes.ForeColor = System.Drawing.Color.Black;
		this._optYes.Location = new System.Drawing.Point(135, 22);
		this._optYes.Name = "optYes";
		this._optYes.Size = new System.Drawing.Size(43, 19);
		this._optYes.TabIndex = 1;
		this._optYes.Text = "Yes";
		this._optYes.UseVisualStyleBackColor = true;
		this._optNo.AutoSize = true;
		this._optNo.Checked = true;
		this._optNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optNo.ForeColor = System.Drawing.Color.Black;
		this._optNo.Location = new System.Drawing.Point(88, 22);
		this._optNo.Name = "optNo";
		this._optNo.Size = new System.Drawing.Size(41, 19);
		this._optNo.TabIndex = 0;
		this._optNo.TabStop = true;
		this._optNo.Text = "No";
		this._optNo.UseVisualStyleBackColor = true;
		this._GroupBox1.Controls.Add(this._lblUnusedVacationLeave);
		this._GroupBox1.Controls.Add(this._txtUnusedVacationLeave);
		this._GroupBox1.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._GroupBox1.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._GroupBox1.Location = new System.Drawing.Point(16, 41);
		this._GroupBox1.Name = "GroupBox1";
		this._GroupBox1.Size = new System.Drawing.Size(267, 57);
		this._GroupBox1.TabIndex = 1;
		this._GroupBox1.TabStop = false;
		this._GroupBox1.Text = "De Minimis Detail";
		this._lblUnusedVacationLeave.BackColor = System.Drawing.Color.Transparent;
		this._lblUnusedVacationLeave.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblUnusedVacationLeave.ForeColor = System.Drawing.Color.Black;
		this._lblUnusedVacationLeave.Location = new System.Drawing.Point(6, 22);
		this._lblUnusedVacationLeave.Name = "lblUnusedVacationLeave";
		this._lblUnusedVacationLeave.Size = new System.Drawing.Size(156, 23);
		this._lblUnusedVacationLeave.TabIndex = 100;
		this._lblUnusedVacationLeave.Text = "Unused Vacation Leave";
		this._lblUnusedVacationLeave.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._txtUnusedVacationLeave.BackColor = System.Drawing.Color.White;
		this._txtUnusedVacationLeave.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtUnusedVacationLeave.ForeColor = System.Drawing.Color.Black;
		this._txtUnusedVacationLeave.Location = new System.Drawing.Point(168, 22);
		this._txtUnusedVacationLeave.MaxLength = 19;
		this._txtUnusedVacationLeave.Name = "txtUnusedVacationLeave";
		this._txtUnusedVacationLeave.Size = new System.Drawing.Size(80, 23);
		this._txtUnusedVacationLeave.TabIndex = 0;
		this._txtUnusedVacationLeave.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblAmount.BackColor = System.Drawing.Color.Transparent;
		this._lblAmount.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAmount.Location = new System.Drawing.Point(633, 86);
		this._lblAmount.Name = "lblAmount";
		this._lblAmount.Size = new System.Drawing.Size(95, 16);
		this._lblAmount.TabIndex = 103;
		this._lblAmount.Text = "Max. Amount";
		this._lblAmount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._txtAmount.BackColor = System.Drawing.Color.White;
		this._txtAmount.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtAmount.ForeColor = System.Drawing.Color.Black;
		this._txtAmount.Location = new System.Drawing.Point(633, 104);
		this._txtAmount.MaxLength = 19;
		this._txtAmount.Name = "txtAmount";
		this._txtAmount.Size = new System.Drawing.Size(95, 23);
		this._txtAmount.TabIndex = 3;
		this._txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblNote2.BackColor = System.Drawing.Color.Transparent;
		this._lblNote2.Font = new System.Drawing.Font("Tahoma", 6.75f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNote2.ForeColor = System.Drawing.Color.Black;
		this._lblNote2.Location = new System.Drawing.Point(3, 518);
		this._lblNote2.Name = "lblNote2";
		this._lblNote2.Size = new System.Drawing.Size(274, 16);
		this._lblNote2.TabIndex = 115;
		this._lblNote2.Text = "Note: LWP if include BASIC is not on Unofficial";
		this._lblNote2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(820, 557);
		base.Controls.Add(this._lblNote2);
		base.Controls.Add(this._lblAmount);
		base.Controls.Add(this._txtAmount);
		base.Controls.Add(this._pnlData);
		base.Controls.Add(this._cmbPeriod);
		base.Controls.Add(this._cmbDeMinimisBenefit);
		base.Controls.Add(this._btnArrowDown);
		base.Controls.Add(this._btnArrowUp);
		base.Controls.Add(this._lblDeMinimisBenefit);
		base.Controls.Add(this._lblPeriod);
		base.Controls.Add(this._picLock);
		base.Controls.Add(this._grdTable);
		base.Name = "frmRFTableBenefit";
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnF5, 0);
		base.Controls.SetChildIndex(this.btnF2, 0);
		base.Controls.SetChildIndex(this._grdTable, 0);
		base.Controls.SetChildIndex(this._picLock, 0);
		base.Controls.SetChildIndex(this._lblPeriod, 0);
		base.Controls.SetChildIndex(this._lblDeMinimisBenefit, 0);
		base.Controls.SetChildIndex(this._btnArrowUp, 0);
		base.Controls.SetChildIndex(this._btnArrowDown, 0);
		base.Controls.SetChildIndex(this._cmbDeMinimisBenefit, 0);
		base.Controls.SetChildIndex(this.btnUpdate, 0);
		base.Controls.SetChildIndex(this.btnAdd, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this.btnDelete, 0);
		base.Controls.SetChildIndex(this._cmbPeriod, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this._txtAmount, 0);
		base.Controls.SetChildIndex(this._lblAmount, 0);
		base.Controls.SetChildIndex(this._lblNote2, 0);
		((System.ComponentModel.ISupportInitialize)this._picLock).EndInit();
		((System.ComponentModel.ISupportInitialize)this._grdTable).EndInit();
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		this._GroupBox2.ResumeLayout(false);
		this._GroupBox2.PerformLayout();
		this._GroupBox1.ResumeLayout(false);
		this._GroupBox1.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public override void AdditionalAdd()
	{
		picLock.Visible = false;
	}

	public override void AdditionalEdit()
	{
		picLock.Visible = false;
	}

	private void ClearInfo()
	{
		lblCodeNumber.Text = "NEW";
		dtpDate.Value = DateAndTime.Now;
		if (cmbDeMinimisBenefit.Items.Count > 0)
		{
			cmbDeMinimisBenefit.SelectedIndex = 0;
		}
		cmbPeriod.SelectedIndex = 0;
		txtAmount.Clear();
		txtUnusedVacationLeave.Clear();
		optNo.Checked = true;
		GridDelete();
		GridFill(0m);
	}

	public override void ModeEnable()
	{
		btnDelete.Enabled = true;
		btnUpdate.Enabled = true;
	}

	public void GridDelete()
	{
		myDSGrid.Clear();
	}

	public void GridFill(decimal intCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[2];
		myDAGrid = new SqlDataAdapter("SELECT ref_code, benefit_code, RTRIM(Benefit.name) AS benefit_name, period, CASE period WHEN 'D' THEN 'Per Day' WHEN 'M' THEN 'Per Month' WHEN 'Y' THEN 'Per Year' END AS period_name, amount FROM Table_Benefit_Detail INNER JOIN Benefit ON Table_Benefit_Detail.benefit_code = Benefit.code WHERE ref_code = " + Conversions.ToString(intCodeNumber) + " ORDER BY Benefit.name", selectConnection);
		myDAGrid.Fill(myDSGrid, "Table_Benefit_Detail");
		array[0] = myDSGrid.Tables[0].Columns["ref_code"];
		array[1] = myDSGrid.Tables[0].Columns["benefit_code"];
		myDSGrid.Tables[0].PrimaryKey = array;
		grdTable.DataSource = myDSGrid;
		RefreshButton();
	}

	public void GridUpdatePrimaryKey(int intCode)
	{
		checked
		{
			int num = myDSGrid.Tables["Table_Benefit_Detail"].Rows.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				myDSGrid.Tables["Table_Benefit_Detail"].Rows[i][0] = intCode;
			}
		}
	}

	public void FillDatabaseRecord(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		string[] array = new string[3] { "INSERT INTO Table_Benefit_Detail (ref_code, benefit_code, period, amount) VALUES (@ref_code, @benefit_code, @period, @amount)", "UPDATE Table_Benefit_Detail SET period = @period, amount = @amount WHERE ref_code = @ref_code AND benefit_code = @benefit_code", "DELETE Table_Benefit_Detail WHERE ref_code = @ref_code AND benefit_code = @benefit_code" };
		int num = 0;
		do
		{
			SqlCommand sqlCommand = new SqlCommand(array[num], myConnection, mySQLTransaction);
			sqlCommand.Parameters.Add("@ref_code", SqlDbType.Int, 4, "ref_code");
			sqlCommand.Parameters.Add("@benefit_code", SqlDbType.Int, 4, "benefit_code");
			sqlCommand.Parameters.Add("@period", SqlDbType.Char, 1, "period");
			sqlCommand.Parameters.Add("@amount", SqlDbType.Money, 8, "amount");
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
			myDAGrid.Update(myDSGrid.GetChanges(), "Table_Benefit_Detail");
		}
	}

	public void RecordIn()
	{
		object[] array = new object[2];
		blnPass = true;
		DataTable dataTable = myDSGrid.Tables["Table_Benefit_Detail"];
		ValidateDetail();
		if (!blnPass || !blnPass)
		{
			return;
		}
		if (btnAdd.Visible)
		{
			array[0] = 0;
		}
		else
		{
			array[0] = lblCodeNumber.Text;
		}
		array[1] = RuntimeHelpers.GetObjectValue(cmbDeMinimisBenefit.SelectedValue);
		DataRow dataRow = dataTable.Rows.Find(array);
		if (dataRow != null)
		{
			modMessages.ItemInError();
			return;
		}
		dataRow = dataTable.NewRow();
		if (btnAdd.Visible)
		{
			dataRow["ref_code"] = 0;
		}
		else
		{
			dataRow["ref_code"] = lblCodeNumber.Text;
		}
		dataRow["benefit_code"] = RuntimeHelpers.GetObjectValue(cmbDeMinimisBenefit.SelectedValue);
		dataRow["benefit_name"] = cmbDeMinimisBenefit.Text.Trim();
		switch (cmbPeriod.Text)
		{
		case "Per Day":
			dataRow["period"] = "D";
			dataRow["period_name"] = "Per Day";
			break;
		case "Per Month":
			dataRow["period"] = "M";
			dataRow["period_name"] = "Per Month";
			break;
		case "Per Year":
			dataRow["period"] = "Y";
			dataRow["period_name"] = "Per Year";
			break;
		}
		dataRow["amount"] = txtAmount.Text.Trim();
		dataTable.Rows.Add(dataRow);
		RefreshButton();
		cmbDeMinimisBenefit.Focus();
	}

	private void RecordOut()
	{
		object[] array = new object[2];
		DataTable dataTable = myDSGrid.Tables["Table_Benefit_Detail"];
		array[0] = RuntimeHelpers.GetObjectValue(grdTable[0, grdTable.CurrentCell.RowIndex].Value);
		array[1] = RuntimeHelpers.GetObjectValue(grdTable[1, grdTable.CurrentCell.RowIndex].Value);
		cmbDeMinimisBenefit.SelectedValue = RuntimeHelpers.GetObjectValue(grdTable[1, grdTable.CurrentCell.RowIndex].Value);
		cmbPeriod.Text = Conversions.ToString(grdTable[4, grdTable.CurrentCell.RowIndex].Value);
		txtAmount.Text = Strings.Format(RuntimeHelpers.GetObjectValue(grdTable[5, grdTable.CurrentCell.RowIndex].Value), "#,###.##");
		dataTable.Rows.Find(array)?.Delete();
		RefreshButton();
		cmbDeMinimisBenefit.Focus();
	}

	public void RefreshButton()
	{
		if (grdTable.RowCount > 0)
		{
			btnArrowUp.Enabled = true;
		}
		else
		{
			btnArrowUp.Enabled = false;
		}
	}

	public override void PressF5()
	{
		ClearInfo();
		ModeAdd();
		dtpDate.Focus();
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
		sqlCommand.CommandText = "SELECT * FROM Table_Benefit WHERE [date] = '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.ExistError("DATE");
			return;
		}
		sqlDataReader.Close();
		myConnection.Close();
		if (modMessages.AddMessage() == 1)
		{
			Enabled = false;
			myConnection.Open();
			sqlCommand.Connection = myConnection;
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.CommandText = "INSERT INTO Table_Benefit ([date], unused_vacation_leave, leave_include_basic) VALUES (@date, @unused_vacation_leave, @leave_include_basic); SELECT SCOPE_IDENTITY()";
			sqlCommand.Parameters.AddWithValue("@date", Strings.Format(dtpDate.Value, "MM/dd/yyyy"));
			sqlCommand.Parameters.AddWithValue("@unused_vacation_leave", Conversions.ToInteger(txtUnusedVacationLeave.Text));
			if (optNo.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@leave_include_basic", "N");
			}
			else
			{
				sqlCommand.Parameters.AddWithValue("@leave_include_basic", "Y");
			}
			lblCodeNumber.Text = Conversions.ToString(sqlCommand.ExecuteScalar());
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
			dtpDate.Focus();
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
			sqlCommand.Connection = myConnection;
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.Parameters.AddWithValue("@code", lblCodeNumber.Text.Trim());
			sqlCommand.CommandText = "DELETE FROM Table_Benefit_Detail WHERE ref_code = @code";
			sqlCommand.ExecuteNonQuery();
			sqlCommand.CommandText = "DELETE FROM Table_Benefit WHERE code = @code";
			sqlCommand.ExecuteNonQuery();
			modFunctions.AddProcess(strAccessForm, 2, Conversions.ToDecimal(lblCodeNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myDSGrid.AcceptChanges();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneDeleteInfo();
			ClearInfo();
			ModeAdd();
			dtpDate.Focus();
		}
	}

	public override void ProcessUpdate()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = myConnection;
		blnPass = true;
		ValidateData();
		if (!blnPass)
		{
			return;
		}
		myConnection.Open();
		sqlCommand.CommandText = "SELECT * FROM Table_Benefit WHERE code <> " + lblCodeNumber.Text.Trim() + " AND [date] = '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.ExistError("DATE");
			return;
		}
		sqlDataReader.Close();
		myConnection.Close();
		if (modMessages.UpdateMessage() == 1)
		{
			Enabled = false;
			myConnection.Open();
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.CommandText = "UPDATE Table_Benefit SET [date] = @date, unused_vacation_leave = @unused_vacation_leave, leave_include_basic = @leave_include_basic WHERE code = @code";
			sqlCommand.Parameters.AddWithValue("@code", lblCodeNumber.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@date", Strings.Format(dtpDate.Value, "MM/dd/yyyy"));
			sqlCommand.Parameters.AddWithValue("@unused_vacation_leave", Conversions.ToInteger(txtUnusedVacationLeave.Text));
			if (optNo.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@leave_include_basic", "N");
			}
			else
			{
				sqlCommand.Parameters.AddWithValue("@leave_include_basic", "Y");
			}
			sqlCommand.ExecuteNonQuery();
			FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
			modFunctions.AddProcess(strAccessForm, 3, Conversions.ToDecimal(lblCodeNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myDSGrid.AcceptChanges();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneUpdateInfo();
			dtpDate.Focus();
		}
	}

	private void ValidateData()
	{
		txtUnusedVacationLeave.Text = Strings.Replace(txtUnusedVacationLeave.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		string strFieldName = lblUnusedVacationLeave.Text;
		ref bool reference = ref blnPass;
		TextBox o = txtUnusedVacationLeave;
		modValidation.NotNumberZeroOK(strFieldName, ref reference, ref o, blnRequired: true, blnFraction: false);
		txtUnusedVacationLeave = (ccTextBox)o;
		if (modFunctions.DeterminePost(dtpDate.Value))
		{
			modMessages.PostError(Conversions.ToDate(Strings.Format(dtpDate.Value, "MM/dd/yyyy")));
			blnPass = false;
		}
	}

	private void ValidateDetail()
	{
		txtAmount.Text = Strings.Replace(txtAmount.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		if (cmbDeMinimisBenefit.Items.Count == 0)
		{
			modMessages.BlankError("De Minimis Benefit");
			blnPass = false;
			cmbDeMinimisBenefit.Focus();
		}
		string strFieldName = lblAmount.Text;
		ref bool reference = ref blnPass;
		TextBox o = txtAmount;
		modValidation.NotNumberZeroOK(strFieldName, ref reference, ref o, blnRequired: true, blnFraction: true);
		txtAmount = (ccTextBox)o;
	}

	private void btnArrowDown_Click(object sender, EventArgs e)
	{
		RecordIn();
	}

	private void btnArrowUp_Click(object sender, EventArgs e)
	{
		RecordOut();
	}

	private void frmRFTablBenefit_Activated(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		if (Operators.CompareString(modVariable.strShareSearchCodeNumber, "", TextCompare: false) != 0)
		{
			ModeEdit();
			ModeEnable();
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandText = "SELECT * FROM Table_Benefit WHERE code = " + modVariable.strShareSearchCodeNumber;
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				lblCodeNumber.Text = Conversions.ToString(sqlDataReader.GetValue(0));
				dtpDate.Value = Conversions.ToDate(Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(1)), "MM/dd/yyyy"));
				txtUnusedVacationLeave.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(2)), "#,##0");
				object value = sqlDataReader.GetValue(3);
				if (Operators.ConditionalCompareObjectEqual(value, "N", TextCompare: false))
				{
					optNo.Checked = true;
				}
				else if (Operators.ConditionalCompareObjectEqual(value, "Y", TextCompare: false))
				{
					optYes.Checked = true;
				}
			}
			sqlDataReader.Close();
			(new string[1])[0] = "Employee";
			(new string[1])[0] = " WHERE position_code = " + modVariable.strShareSearchCodeNumber;
			int num = 0;
			do
			{
				_ = btnDelete.Enabled;
				num = checked(num + 1);
			}
			while (num <= 0);
			sqlConnection.Close();
			GridDelete();
			GridFill(Conversions.ToDecimal(lblCodeNumber.Text.Trim()));
			if (modFunctions.DeterminePost(dtpDate.Value))
			{
				picLock.Visible = true;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
			}
			else
			{
				picLock.Visible = false;
			}
			modVariable.strShareSearchCodeNumber = "";
			txtAmount.Focus();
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

	private void frmRFTableSSS_Load(object sender, EventArgs e)
	{
		txtAmount.lblAssign = lblAmount;
		txtUnusedVacationLeave.lblAssign = lblUnusedVacationLeave;
		ComboBox o = cmbDeMinimisBenefit;
		modFunctions.FillGlobalCombo("De Minimis Benefit", ref o, "", "", "");
		cmbDeMinimisBenefit = o;
		GridFill(0m);
		dtpDate.Value = DateAndTime.Now;
		cmbPeriod.SelectedIndex = 0;
	}
}
