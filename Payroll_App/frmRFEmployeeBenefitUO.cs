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
public class frmRFEmployeeBenefitUO : frmDetail
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpFrom")]
	private DateTimePicker _dtpFrom;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFrom")]
	private Label _lblFrom;

	[CompilerGenerated]
	[AccessedThroughProperty("grdDetail")]
	private DataGridView _grdDetail;

	[CompilerGenerated]
	[AccessedThroughProperty("txtAmount")]
	private ccTextBox _txtAmount;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAmount")]
	private Label _lblAmount;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbBenefitUO")]
	private ComboBox _cmbBenefitUO;

	[CompilerGenerated]
	[AccessedThroughProperty("lblBenefit")]
	private Label _lblBenefit;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPerMonthPayPeriod")]
	private Label _lblPerMonthPayPeriod;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbPayPeriod")]
	private ComboBox _cmbPayPeriod;

	[CompilerGenerated]
	[AccessedThroughProperty("lblTo")]
	private Label _lblTo;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpTo")]
	private DateTimePicker _dtpTo;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNote")]
	private Label _lblNote;

	[CompilerGenerated]
	[AccessedThroughProperty("colDate")]
	private DataGridViewTextBoxColumn _colDate;

	[CompilerGenerated]
	[AccessedThroughProperty("colToDate")]
	private DataGridViewTextBoxColumn _colToDate;

	[CompilerGenerated]
	[AccessedThroughProperty("colBenefit")]
	private DataGridViewTextBoxColumn _colBenefit;

	[CompilerGenerated]
	[AccessedThroughProperty("colBenefitName")]
	private DataGridViewTextBoxColumn _colBenefitName;

	[CompilerGenerated]
	[AccessedThroughProperty("colAmount")]
	private DataGridViewTextBoxColumn _colAmount;

	[CompilerGenerated]
	[AccessedThroughProperty("colPayPeriod")]
	private DataGridViewTextBoxColumn _colPayPeriod;

	[CompilerGenerated]
	[AccessedThroughProperty("colPerMonthPayPeriod")]
	private DataGridViewTextBoxColumn _colPerMonthPayPeriod;

	[CompilerGenerated]
	[AccessedThroughProperty("colEmployeeCode")]
	private DataGridViewTextBoxColumn _colEmployeeCode;

	public int intPublicEmployeeCode;

	public SqlDataAdapter myDAGrid;

	public DataSet myDSGrid;

	private bool blnPass;

	internal virtual DateTimePicker dtpFrom
	{
		[CompilerGenerated]
		get
		{
			return _dtpFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_dtpFrom = value;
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

	internal virtual ComboBox cmbBenefitUO
	{
		[CompilerGenerated]
		get
		{
			return _cmbBenefitUO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbBenefitUO = value;
		}
	}

	internal virtual Label lblBenefit
	{
		[CompilerGenerated]
		get
		{
			return _lblBenefit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblBenefit = value;
		}
	}

	internal virtual Label lblPerMonthPayPeriod
	{
		[CompilerGenerated]
		get
		{
			return _lblPerMonthPayPeriod;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblPerMonthPayPeriod = value;
		}
	}

	internal virtual ComboBox cmbPayPeriod
	{
		[CompilerGenerated]
		get
		{
			return _cmbPayPeriod;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbPayPeriod = value;
		}
	}

	internal virtual Label lblTo
	{
		[CompilerGenerated]
		get
		{
			return _lblTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblTo = value;
		}
	}

	internal virtual DateTimePicker dtpTo
	{
		[CompilerGenerated]
		get
		{
			return _dtpTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_dtpTo = value;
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

	internal virtual DataGridViewTextBoxColumn colToDate
	{
		[CompilerGenerated]
		get
		{
			return _colToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colToDate = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colBenefit
	{
		[CompilerGenerated]
		get
		{
			return _colBenefit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colBenefit = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colBenefitName
	{
		[CompilerGenerated]
		get
		{
			return _colBenefitName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colBenefitName = value;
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

	internal virtual DataGridViewTextBoxColumn colPayPeriod
	{
		[CompilerGenerated]
		get
		{
			return _colPayPeriod;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colPayPeriod = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colPerMonthPayPeriod
	{
		[CompilerGenerated]
		get
		{
			return _colPerMonthPayPeriod;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colPerMonthPayPeriod = value;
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

	public frmRFEmployeeBenefitUO()
	{
		Load += frmRFEmployeeBenefitDetail_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payroll_App.frmRFEmployeeBenefitUO));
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
		this._dtpFrom = new System.Windows.Forms.DateTimePicker();
		this._lblFrom = new System.Windows.Forms.Label();
		this._grdDetail = new System.Windows.Forms.DataGridView();
		this._colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colToDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colBenefit = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colBenefitName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colPayPeriod = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colPerMonthPayPeriod = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEmployeeCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._txtAmount = new Payroll_App.ccTextBox();
		this._lblAmount = new System.Windows.Forms.Label();
		this._cmbBenefitUO = new System.Windows.Forms.ComboBox();
		this._lblBenefit = new System.Windows.Forms.Label();
		this._lblPerMonthPayPeriod = new System.Windows.Forms.Label();
		this._cmbPayPeriod = new System.Windows.Forms.ComboBox();
		this._lblTo = new System.Windows.Forms.Label();
		this._dtpTo = new System.Windows.Forms.DateTimePicker();
		this._lblNote = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this._grdDetail).BeginInit();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(621, 563);
		this.btnOK.TabIndex = 8;
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(709, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(679, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(661, 25);
		this.btnTitle.Text = "BENEFIT - UO";
		this.btnArrowDown.FlatAppearance.BorderSize = 0;
		this.btnArrowDown.Location = new System.Drawing.Point(707, 313);
		this.btnArrowDown.TabIndex = 7;
		this.btnArrowUp.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnArrowUp.BackgroundImage");
		this.btnArrowUp.FlatAppearance.BorderSize = 0;
		this.btnArrowUp.Location = new System.Drawing.Point(707, 283);
		this.btnArrowUp.TabIndex = 6;
		this._dtpFrom.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpFrom.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpFrom.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpFrom.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpFrom.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpFrom.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpFrom.CustomFormat = "MM/dd/yyyy";
		this._dtpFrom.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpFrom.Location = new System.Drawing.Point(15, 92);
		this._dtpFrom.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
		this._dtpFrom.Name = "dtpFrom";
		this._dtpFrom.Size = new System.Drawing.Size(95, 23);
		this._dtpFrom.TabIndex = 0;
		this._lblFrom.BackColor = System.Drawing.Color.Transparent;
		this._lblFrom.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFrom.Location = new System.Drawing.Point(15, 73);
		this._lblFrom.Name = "lblFrom";
		this._lblFrom.Size = new System.Drawing.Size(95, 16);
		this._lblFrom.TabIndex = 95;
		this._lblFrom.Text = "From";
		this._lblFrom.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
		this._grdDetail.Columns.AddRange(this._colDate, this._colToDate, this._colBenefit, this._colBenefitName, this._colAmount, this._colPayPeriod, this._colPerMonthPayPeriod, this._colEmployeeCode);
		this._grdDetail.DataMember = "Employee_Benefit_UO";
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
		this._grdDetail.Size = new System.Drawing.Size(689, 436);
		this._grdDetail.TabIndex = 5;
		this._grdDetail.TabStop = false;
		this._colDate.DataPropertyName = "from_date";
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle6.Format = "MM/dd/yyyy";
		dataGridViewCellStyle6.NullValue = null;
		this._colDate.DefaultCellStyle = dataGridViewCellStyle6;
		this._colDate.HeaderText = "FROM DATE";
		this._colDate.Name = "colDate";
		this._colDate.ReadOnly = true;
		this._colToDate.DataPropertyName = "to_date";
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle7.Format = "MM/dd/yyyy";
		dataGridViewCellStyle7.NullValue = null;
		this._colToDate.DefaultCellStyle = dataGridViewCellStyle7;
		this._colToDate.HeaderText = "TO DATE";
		this._colToDate.Name = "colToDate";
		this._colToDate.ReadOnly = true;
		this._colBenefit.DataPropertyName = "benefit_uo_code";
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colBenefit.DefaultCellStyle = dataGridViewCellStyle8;
		this._colBenefit.HeaderText = "BENEFIT";
		this._colBenefit.Name = "colBenefit";
		this._colBenefit.ReadOnly = true;
		this._colBenefit.Visible = false;
		this._colBenefitName.DataPropertyName = "benefit_uo_name";
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._colBenefitName.DefaultCellStyle = dataGridViewCellStyle9;
		this._colBenefitName.HeaderText = "BENEFIT UO";
		this._colBenefitName.Name = "colBenefitName";
		this._colBenefitName.ReadOnly = true;
		this._colBenefitName.Width = 204;
		this._colAmount.DataPropertyName = "amount";
		dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle10.Format = "N2";
		dataGridViewCellStyle10.NullValue = null;
		this._colAmount.DefaultCellStyle = dataGridViewCellStyle10;
		this._colAmount.HeaderText = "AMOUNT";
		this._colAmount.Name = "colAmount";
		this._colAmount.ReadOnly = true;
		this._colAmount.Width = 80;
		this._colPayPeriod.DataPropertyName = "pay_period";
		this._colPayPeriod.HeaderText = "PAY PERIOD";
		this._colPayPeriod.Name = "colPayPeriod";
		this._colPayPeriod.ReadOnly = true;
		this._colPayPeriod.Visible = false;
		this._colPerMonthPayPeriod.DataPropertyName = "pay_period_name";
		dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._colPerMonthPayPeriod.DefaultCellStyle = dataGridViewCellStyle11;
		this._colPerMonthPayPeriod.HeaderText = "PAY PERIOD";
		this._colPerMonthPayPeriod.Name = "colPerMonthPayPeriod";
		this._colPerMonthPayPeriod.ReadOnly = true;
		this._colPerMonthPayPeriod.Width = 175;
		this._colEmployeeCode.DataPropertyName = "employee_code";
		this._colEmployeeCode.HeaderText = "CODE";
		this._colEmployeeCode.Name = "colEmployeeCode";
		this._colEmployeeCode.ReadOnly = true;
		this._colEmployeeCode.Visible = false;
		this._colEmployeeCode.Width = 5;
		this._txtAmount.BackColor = System.Drawing.Color.White;
		this._txtAmount.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtAmount.ForeColor = System.Drawing.Color.Black;
		this._txtAmount.Location = new System.Drawing.Point(422, 92);
		this._txtAmount.MaxLength = 19;
		this._txtAmount.Name = "txtAmount";
		this._txtAmount.Size = new System.Drawing.Size(75, 23);
		this._txtAmount.TabIndex = 3;
		this._txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblAmount.BackColor = System.Drawing.Color.Transparent;
		this._lblAmount.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAmount.Location = new System.Drawing.Point(422, 73);
		this._lblAmount.Name = "lblAmount";
		this._lblAmount.Size = new System.Drawing.Size(75, 15);
		this._lblAmount.TabIndex = 105;
		this._lblAmount.Text = "Amount";
		this._lblAmount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._cmbBenefitUO.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbBenefitUO.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbBenefitUO.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbBenefitUO.DisplayMember = "name";
		this._cmbBenefitUO.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbBenefitUO.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbBenefitUO.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbBenefitUO.ForeColor = System.Drawing.Color.Black;
		this._cmbBenefitUO.Location = new System.Drawing.Point(217, 92);
		this._cmbBenefitUO.Name = "cmbBenefitUO";
		this._cmbBenefitUO.Size = new System.Drawing.Size(199, 23);
		this._cmbBenefitUO.TabIndex = 2;
		this._cmbBenefitUO.ValueMember = "code";
		this._lblBenefit.BackColor = System.Drawing.Color.Transparent;
		this._lblBenefit.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblBenefit.Location = new System.Drawing.Point(217, 73);
		this._lblBenefit.Name = "lblBenefit";
		this._lblBenefit.Size = new System.Drawing.Size(199, 16);
		this._lblBenefit.TabIndex = 107;
		this._lblBenefit.Text = "Benefit UO";
		this._lblBenefit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblPerMonthPayPeriod.BackColor = System.Drawing.Color.Transparent;
		this._lblPerMonthPayPeriod.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPerMonthPayPeriod.Location = new System.Drawing.Point(514, 72);
		this._lblPerMonthPayPeriod.Name = "lblPerMonthPayPeriod";
		this._lblPerMonthPayPeriod.Size = new System.Drawing.Size(159, 16);
		this._lblPerMonthPayPeriod.TabIndex = 111;
		this._lblPerMonthPayPeriod.Text = "Pay Period";
		this._lblPerMonthPayPeriod.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._cmbPayPeriod.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbPayPeriod.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbPayPeriod.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbPayPeriod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbPayPeriod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbPayPeriod.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbPayPeriod.ForeColor = System.Drawing.Color.Black;
		this._cmbPayPeriod.Items.AddRange(new object[5] { "Per Attendance", "Per Attendance Ratio", "Per Month", "Per Semi-Month", "Per Holiday Ratio" });
		this._cmbPayPeriod.Location = new System.Drawing.Point(503, 92);
		this._cmbPayPeriod.Name = "cmbPayPeriod";
		this._cmbPayPeriod.Size = new System.Drawing.Size(170, 23);
		this._cmbPayPeriod.TabIndex = 4;
		this._lblTo.BackColor = System.Drawing.Color.Transparent;
		this._lblTo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblTo.Location = new System.Drawing.Point(116, 73);
		this._lblTo.Name = "lblTo";
		this._lblTo.Size = new System.Drawing.Size(95, 16);
		this._lblTo.TabIndex = 113;
		this._lblTo.Text = "To";
		this._lblTo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._dtpTo.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpTo.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpTo.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpTo.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpTo.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpTo.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpTo.CustomFormat = "MM/dd/yyyy";
		this._dtpTo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpTo.Location = new System.Drawing.Point(116, 92);
		this._dtpTo.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
		this._dtpTo.Name = "dtpTo";
		this._dtpTo.Size = new System.Drawing.Size(95, 23);
		this._dtpTo.TabIndex = 1;
		this._lblNote.BackColor = System.Drawing.Color.Transparent;
		this._lblNote.Font = new System.Drawing.Font("Tahoma", 6.75f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNote.ForeColor = System.Drawing.Color.Maroon;
		this._lblNote.Location = new System.Drawing.Point(10, 560);
		this._lblNote.Name = "lblNote";
		this._lblNote.Size = new System.Drawing.Size(366, 16);
		this._lblNote.TabIndex = 114;
		this._lblNote.Text = "Note: Per Attendance Ratio Rule (If attendance less than 4 hour it will divide 1/2)";
		this._lblNote.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(743, 600);
		base.Controls.Add(this._lblNote);
		base.Controls.Add(this._lblTo);
		base.Controls.Add(this._dtpTo);
		base.Controls.Add(this._cmbPayPeriod);
		base.Controls.Add(this._lblPerMonthPayPeriod);
		base.Controls.Add(this._cmbBenefitUO);
		base.Controls.Add(this._lblBenefit);
		base.Controls.Add(this._lblAmount);
		base.Controls.Add(this._txtAmount);
		base.Controls.Add(this._grdDetail);
		base.Controls.Add(this._lblFrom);
		base.Controls.Add(this._dtpFrom);
		base.Name = "frmRFEmployeeBenefitUO";
		base.Controls.SetChildIndex(this._dtpFrom, 0);
		base.Controls.SetChildIndex(this._lblFrom, 0);
		base.Controls.SetChildIndex(this._grdDetail, 0);
		base.Controls.SetChildIndex(this._txtAmount, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this.btnArrowUp, 0);
		base.Controls.SetChildIndex(this.btnArrowDown, 0);
		base.Controls.SetChildIndex(this._lblAmount, 0);
		base.Controls.SetChildIndex(this._lblBenefit, 0);
		base.Controls.SetChildIndex(this._cmbBenefitUO, 0);
		base.Controls.SetChildIndex(this._lblPerMonthPayPeriod, 0);
		base.Controls.SetChildIndex(this._cmbPayPeriod, 0);
		base.Controls.SetChildIndex(this._dtpTo, 0);
		base.Controls.SetChildIndex(this._lblTo, 0);
		base.Controls.SetChildIndex(this._lblNote, 0);
		((System.ComponentModel.ISupportInitialize)this._grdDetail).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public void ClearInfo()
	{
		dtpFrom.Value = DateAndTime.Now;
		if (cmbBenefitUO.Items.Count > 0)
		{
			cmbBenefitUO.SelectedIndex = 0;
		}
		txtAmount.Clear();
		cmbPayPeriod.SelectedIndex = 0;
		GridDelete();
		GridFill(0m);
	}

	public void LoadCombo()
	{
		ComboBox o = cmbBenefitUO;
		modFunctions.FillGlobalCombo("Benefit UO", ref o, "", "", "");
		cmbBenefitUO = o;
	}

	public void GridDelete()
	{
		myDSGrid.Clear();
	}

	public void GridFill(decimal intCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[3];
		myDAGrid = new SqlDataAdapter("SELECT employee_code, from_date, to_date, benefit_uo_code, RTRIM(Benefit_UO.name) AS benefit_uo_name, amount, pay_period, CASE pay_period WHEN 'A' THEN 'Per Attendance' WHEN 'M' THEN 'Per Month' WHEN 'R' THEN 'Per Attendance Ratio' WHEN 'S' THEN 'Per Semi-Month' WHEN 'H' THEN 'Per Holiday Ratio' END AS pay_period_name FROM Employee_Benefit_UO INNER JOIN Benefit_UO ON Employee_Benefit_UO.benefit_uo_code = Benefit_UO.code WHERE employee_code = " + Conversions.ToString(intCodeNumber) + " ORDER BY from_date", selectConnection);
		myDAGrid.Fill(myDSGrid, "Employee_Benefit_UO");
		array[0] = myDSGrid.Tables[0].Columns["employee_code"];
		array[1] = myDSGrid.Tables[0].Columns["from_date"];
		array[2] = myDSGrid.Tables[0].Columns["benefit_uo_code"];
		myDSGrid.Tables[0].PrimaryKey = array;
		grdDetail.DataSource = myDSGrid;
		RefreshButton();
	}

	public void GridUpdatePrimaryKey(int intCode)
	{
		checked
		{
			int num = myDSGrid.Tables["Employee_Benefit_UO"].Rows.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				myDSGrid.Tables["Employee_Benefit_UO"].Rows[i][0] = intCode;
			}
		}
	}

	public void FillDatabaseRecord(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		string[] array = new string[3] { "INSERT INTO Employee_Benefit_UO (employee_code, from_date, to_date, benefit_uo_code, amount, pay_period) VALUES (@employee_code, @from_date, @to_date, @benefit_uo_code, @amount, @pay_period)", "UPDATE Employee_Benefit_UO SET to_date = @to_date, amount = @amount, pay_period = @pay_period WHERE employee_code = @employee_code AND from_date = @from_date AND benefit_uo_code = @benefit_uo_code", "DELETE Employee_Benefit_UO WHERE employee_code = @employee_code AND from_date = @from_date AND benefit_uo_code = @benefit_uo_code" };
		int num = 0;
		do
		{
			SqlCommand sqlCommand = new SqlCommand(array[num], myConnection, mySQLTransaction);
			sqlCommand.Parameters.Add("@employee_code", SqlDbType.Int, 4, "employee_code");
			sqlCommand.Parameters.Add("@from_date", SqlDbType.Date, 8, "from_date");
			sqlCommand.Parameters.Add("@to_date", SqlDbType.Date, 8, "to_date");
			sqlCommand.Parameters.Add("@benefit_uo_code", SqlDbType.Int, 4, "benefit_uo_code");
			sqlCommand.Parameters.Add("@amount", SqlDbType.Money, 8, "amount");
			sqlCommand.Parameters.Add("@pay_period", SqlDbType.Char, 1, "pay_period");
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
			myDAGrid.Update(myDSGrid.GetChanges(), "Employee_Benefit_UO");
		}
	}

	public override void RecordIn()
	{
		object[] array = new object[3];
		bool flag = true;
		DataTable dataTable = myDSGrid.Tables["Employee_Benefit_UO"];
		txtAmount.Text = Strings.Replace(txtAmount.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		if (DateTime.Compare(dtpFrom.Value, dtpTo.Value) > 0)
		{
			modMessages.GreaterError("FROM DATE", "TO DATE");
			flag = false;
			dtpFrom.Focus();
		}
		if (cmbBenefitUO.Items.Count == 0)
		{
			modMessages.BlankError("Benefit UO");
			flag = false;
			cmbBenefitUO.Focus();
		}
		if (Operators.CompareString(modVariable.strPrimaryDatabase, "[PayrollApp Potato]", TextCompare: false) == 0)
		{
			string strFieldName = lblAmount.Text;
			TextBox o = txtAmount;
			modValidation.NotNumberNegativeOK(strFieldName, ref flag, ref o, blnRequired: true);
			txtAmount = (ccTextBox)o;
		}
		else
		{
			string strFieldName2 = lblAmount.Text;
			TextBox o = txtAmount;
			modValidation.NotNumber(strFieldName2, ref flag, ref o, blnRequired: true);
			txtAmount = (ccTextBox)o;
		}
		checked
		{
			if (btnArrowUp.Enabled)
			{
				int num = grdDetail.RowCount - 1;
				for (int i = 0; i <= num; i++)
				{
					DateTime dateTime = Conversions.ToDate(grdDetail[1, i].Value);
					DateTime dateTime2 = Conversions.ToDate(grdDetail[2, i].Value);
					int num2 = Conversions.ToInteger(grdDetail[3, i].Value);
					if (Conversions.ToBoolean(Operators.AndObject((DateTime.Compare(dtpFrom.Value, dateTime2) <= 0) & (DateTime.Compare(dtpTo.Value, dateTime) >= 0), Operators.CompareObjectEqual(cmbBenefitUO.SelectedValue, num2, TextCompare: false))))
					{
						modMessages.DateOverlapError(Strings.Format(dtpFrom.Value, "MM/dd/yyyy") + "-" + Strings.Format(dtpTo.Value, "MM/dd/yyyy") + " for " + cmbBenefitUO.Text.Trim() + " ", Strings.Format(dateTime, "MM/dd/yyyy"), Strings.Format(dateTime2, "MM/dd/yyyy"));
						flag = false;
						break;
					}
				}
			}
			if (!flag)
			{
				return;
			}
			array[0] = intPublicEmployeeCode;
			array[1] = Strings.Format(dtpFrom.Value, "MM/dd/yyyy");
			array[2] = RuntimeHelpers.GetObjectValue(cmbBenefitUO.SelectedValue);
			DataRow dataRow = dataTable.Rows.Find(array);
			if (dataRow != null)
			{
				modMessages.ItemInError();
				dtpFrom.Focus();
				return;
			}
			dataRow = dataTable.NewRow();
			dataRow["employee_code"] = intPublicEmployeeCode;
			dataRow["from_date"] = Strings.Format(dtpFrom.Value, "MM/dd/yyyy");
			dataRow["to_date"] = Strings.Format(dtpTo.Value, "MM/dd/yyyy");
			dataRow["benefit_uo_code"] = RuntimeHelpers.GetObjectValue(cmbBenefitUO.SelectedValue);
			dataRow["benefit_uo_name"] = cmbBenefitUO.Text.Trim();
			dataRow["amount"] = txtAmount.Text.Trim();
			switch (cmbPayPeriod.Text)
			{
			case "Per Attendance":
				dataRow["pay_period"] = "A";
				dataRow["pay_period_name"] = "Per Attendance";
				break;
			case "Per Attendance Ratio":
				dataRow["pay_period"] = "R";
				dataRow["pay_period_name"] = "Per Attendance Ratio";
				break;
			case "Per Month":
				dataRow["pay_period"] = "M";
				dataRow["pay_period_name"] = "Per Month";
				break;
			case "Per Semi-Month":
				dataRow["pay_period"] = "S";
				dataRow["pay_period_name"] = "Per Semi-Month";
				break;
			case "Per Holiday Ratio":
				dataRow["pay_period"] = "H";
				dataRow["pay_period_name"] = "Per Holiday Ratio";
				break;
			}
			dataTable.Rows.Add(dataRow);
			RefreshButton();
			dtpFrom.Value = DateAndTime.Now;
			cmbBenefitUO.SelectedIndex = 0;
			txtAmount.Clear();
			cmbPayPeriod.SelectedIndex = 0;
			dtpFrom.Focus();
		}
	}

	public override void RecordOut()
	{
		object[] array = new object[3];
		DataTable dataTable = myDSGrid.Tables["Employee_Benefit_UO"];
		array[0] = RuntimeHelpers.GetObjectValue(grdDetail[0, grdDetail.CurrentCell.RowIndex].Value);
		array[1] = RuntimeHelpers.GetObjectValue(grdDetail[1, grdDetail.CurrentCell.RowIndex].Value);
		array[2] = RuntimeHelpers.GetObjectValue(grdDetail[3, grdDetail.CurrentCell.RowIndex].Value);
		dtpFrom.Value = Conversions.ToDate(grdDetail[1, grdDetail.CurrentCell.RowIndex].Value);
		dtpTo.Value = Conversions.ToDate(grdDetail[2, grdDetail.CurrentCell.RowIndex].Value);
		cmbBenefitUO.SelectedValue = RuntimeHelpers.GetObjectValue(grdDetail[3, grdDetail.CurrentCell.RowIndex].Value);
		txtAmount.Text = Strings.Format(RuntimeHelpers.GetObjectValue(grdDetail[5, grdDetail.CurrentCell.RowIndex].Value), "#,###.##");
		cmbPayPeriod.Text = Conversions.ToString(grdDetail[7, grdDetail.CurrentCell.RowIndex].Value);
		dataTable.Rows.Find(array)?.Delete();
		RefreshButton();
		dtpFrom.Focus();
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

	private void frmRFEmployeeBenefitDetail_Load(object sender, EventArgs e)
	{
		if (cmbBenefitUO.Items.Count > 0)
		{
			cmbBenefitUO.SelectedIndex = 0;
		}
		cmbPayPeriod.SelectedIndex = 0;
	}
}
