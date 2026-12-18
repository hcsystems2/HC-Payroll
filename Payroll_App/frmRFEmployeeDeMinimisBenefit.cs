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
public class frmRFEmployeeDeMinimisBenefit : frmDetail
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
	[AccessedThroughProperty("cmbDeMinimisBenefit")]
	private ComboBox _cmbDeMinimisBenefit;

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

	public frmRFEmployeeDeMinimisBenefit()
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle20 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle21 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle22 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle19 = new System.Windows.Forms.DataGridViewCellStyle();
            this._dtpFrom = new System.Windows.Forms.DateTimePicker();
            this._lblFrom = new System.Windows.Forms.Label();
            this._grdDetail = new System.Windows.Forms.DataGridView();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colToDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBenefit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBenefitName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPayPeriod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPerMonthPayPeriod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmployeeCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._txtAmount = new Payroll_App.ccTextBox();
            this._lblAmount = new System.Windows.Forms.Label();
            this._cmbDeMinimisBenefit = new System.Windows.Forms.ComboBox();
            this._lblBenefit = new System.Windows.Forms.Label();
            this._lblPerMonthPayPeriod = new System.Windows.Forms.Label();
            this._cmbPayPeriod = new System.Windows.Forms.ComboBox();
            this._lblTo = new System.Windows.Forms.Label();
            this._dtpTo = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this._grdDetail)).BeginInit();
            this.SuspendLayout();
            // 
            // btnOK
            // 
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.Location = new System.Drawing.Point(621, 563);
            this.btnOK.TabIndex = 8;
            // 
            // btnClose
            // 
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(709, 12);
            // 
            // btnMinimize
            // 
            this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnMinimize.FlatAppearance.BorderSize = 0;
            this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnMinimize.Location = new System.Drawing.Point(679, 12);
            // 
            // btnTitle
            // 
            this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnTitle.Size = new System.Drawing.Size(661, 25);
            this.btnTitle.Text = "DE MINIMIS BENEFIT";
            // 
            // btnArrowDown
            // 
            this.btnArrowDown.FlatAppearance.BorderSize = 0;
            this.btnArrowDown.Location = new System.Drawing.Point(707, 313);
            this.btnArrowDown.TabIndex = 7;
            // 
            // btnArrowUp
            // 
            this.btnArrowUp.BackgroundImage = null;
            this.btnArrowUp.FlatAppearance.BorderSize = 0;
            this.btnArrowUp.Location = new System.Drawing.Point(707, 283);
            this.btnArrowUp.TabIndex = 6;
            // 
            // _dtpFrom
            // 
            this._dtpFrom.CalendarFont = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._dtpFrom.CalendarForeColor = System.Drawing.Color.Black;
            this._dtpFrom.CalendarMonthBackground = System.Drawing.Color.White;
            this._dtpFrom.CalendarTitleBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(239)))), ((int)(((byte)(173)))));
            this._dtpFrom.CalendarTitleForeColor = System.Drawing.Color.Black;
            this._dtpFrom.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this._dtpFrom.CustomFormat = "MM/dd/yyyy";
            this._dtpFrom.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this._dtpFrom.Location = new System.Drawing.Point(15, 92);
            this._dtpFrom.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
            this._dtpFrom.Name = "_dtpFrom";
            this._dtpFrom.Size = new System.Drawing.Size(95, 23);
            this._dtpFrom.TabIndex = 0;
            // 
            // _lblFrom
            // 
            this._lblFrom.BackColor = System.Drawing.Color.Transparent;
            this._lblFrom.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._lblFrom.Location = new System.Drawing.Point(15, 73);
            this._lblFrom.Name = "_lblFrom";
            this._lblFrom.Size = new System.Drawing.Size(95, 16);
            this._lblFrom.TabIndex = 95;
            this._lblFrom.Text = "From";
            this._lblFrom.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _grdDetail
            // 
            this._grdDetail.AllowUserToAddRows = false;
            this._grdDetail.AllowUserToDeleteRows = false;
            dataGridViewCellStyle12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(236)))));
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle12.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(118)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.Color.White;
            this._grdDetail.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle12;
            this._grdDetail.BackgroundColor = System.Drawing.Color.White;
            this._grdDetail.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(153)))), ((int)(((byte)(51)))));
            dataGridViewCellStyle13.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle13.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle13.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle13.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(153)))), ((int)(((byte)(51)))));
            dataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._grdDetail.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle13;
            this._grdDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this._grdDetail.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDate,
            this.colToDate,
            this.colBenefit,
            this.colBenefitName,
            this.colAmount,
            this.colPayPeriod,
            this.colPerMonthPayPeriod,
            this.colEmployeeCode});
            this._grdDetail.DataMember = "Employee_DeMinimis_Benefit";
            dataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle20.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle20.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle20.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle20.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(118)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle20.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle20.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this._grdDetail.DefaultCellStyle = dataGridViewCellStyle20;
            this._grdDetail.EnableHeadersVisualStyles = false;
            this._grdDetail.GridColor = System.Drawing.Color.White;
            this._grdDetail.Location = new System.Drawing.Point(12, 121);
            this._grdDetail.Name = "_grdDetail";
            this._grdDetail.ReadOnly = true;
            dataGridViewCellStyle21.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle21.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle21.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle21.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle21.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle21.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle21.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._grdDetail.RowHeadersDefaultCellStyle = dataGridViewCellStyle21;
            this._grdDetail.RowHeadersVisible = false;
            dataGridViewCellStyle22.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle22.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle22.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle22.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(118)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle22.SelectionForeColor = System.Drawing.Color.White;
            this._grdDetail.RowsDefaultCellStyle = dataGridViewCellStyle22;
            this._grdDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._grdDetail.Size = new System.Drawing.Size(689, 436);
            this._grdDetail.TabIndex = 5;
            this._grdDetail.TabStop = false;
            // 
            // colDate
            // 
            this.colDate.DataPropertyName = "from_date";
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle14.Format = "MM/dd/yyyy";
            dataGridViewCellStyle14.NullValue = null;
            this.colDate.DefaultCellStyle = dataGridViewCellStyle14;
            this.colDate.HeaderText = "FROM DATE";
            this.colDate.Name = "colDate";
            this.colDate.ReadOnly = true;
            // 
            // colToDate
            // 
            this.colToDate.DataPropertyName = "to_date";
            dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle15.Format = "MM/dd/yyyy";
            dataGridViewCellStyle15.NullValue = null;
            this.colToDate.DefaultCellStyle = dataGridViewCellStyle15;
            this.colToDate.HeaderText = "TO DATE";
            this.colToDate.Name = "colToDate";
            this.colToDate.ReadOnly = true;
            // 
            // colBenefit
            // 
            this.colBenefit.DataPropertyName = "benefit_code";
            dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colBenefit.DefaultCellStyle = dataGridViewCellStyle16;
            this.colBenefit.HeaderText = "BENEFIT";
            this.colBenefit.Name = "colBenefit";
            this.colBenefit.ReadOnly = true;
            this.colBenefit.Visible = false;
            // 
            // colBenefitName
            // 
            this.colBenefitName.DataPropertyName = "benefit_name";
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colBenefitName.DefaultCellStyle = dataGridViewCellStyle17;
            this.colBenefitName.HeaderText = "DE MINIMIS BENEFIT";
            this.colBenefitName.Name = "colBenefitName";
            this.colBenefitName.ReadOnly = true;
            this.colBenefitName.Width = 204;
            // 
            // colAmount
            // 
            this.colAmount.DataPropertyName = "amount";
            dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle18.Format = "N2";
            dataGridViewCellStyle18.NullValue = null;
            this.colAmount.DefaultCellStyle = dataGridViewCellStyle18;
            this.colAmount.HeaderText = "AMOUNT";
            this.colAmount.Name = "colAmount";
            this.colAmount.ReadOnly = true;
            this.colAmount.Width = 80;
            // 
            // colPayPeriod
            // 
            this.colPayPeriod.DataPropertyName = "pay_period";
            this.colPayPeriod.HeaderText = "PAY PERIOD";
            this.colPayPeriod.Name = "colPayPeriod";
            this.colPayPeriod.ReadOnly = true;
            this.colPayPeriod.Visible = false;
            // 
            // colPerMonthPayPeriod
            // 
            this.colPerMonthPayPeriod.DataPropertyName = "pay_period_name";
            dataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colPerMonthPayPeriod.DefaultCellStyle = dataGridViewCellStyle19;
            this.colPerMonthPayPeriod.HeaderText = "PAY PERIOD";
            this.colPerMonthPayPeriod.Name = "colPerMonthPayPeriod";
            this.colPerMonthPayPeriod.ReadOnly = true;
            this.colPerMonthPayPeriod.Width = 175;
            // 
            // colEmployeeCode
            // 
            this.colEmployeeCode.DataPropertyName = "employee_code";
            this.colEmployeeCode.HeaderText = "CODE";
            this.colEmployeeCode.Name = "colEmployeeCode";
            this.colEmployeeCode.ReadOnly = true;
            this.colEmployeeCode.Visible = false;
            this.colEmployeeCode.Width = 5;
            // 
            // _txtAmount
            // 
            this._txtAmount.BackColor = System.Drawing.Color.White;
            this._txtAmount.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtAmount.ForeColor = System.Drawing.Color.Black;
            this._txtAmount.Location = new System.Drawing.Point(422, 92);
            this._txtAmount.MaxLength = 19;
            this._txtAmount.Name = "_txtAmount";
            this._txtAmount.Size = new System.Drawing.Size(75, 23);
            this._txtAmount.TabIndex = 3;
            this._txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // _lblAmount
            // 
            this._lblAmount.BackColor = System.Drawing.Color.Transparent;
            this._lblAmount.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._lblAmount.Location = new System.Drawing.Point(422, 73);
            this._lblAmount.Name = "_lblAmount";
            this._lblAmount.Size = new System.Drawing.Size(75, 15);
            this._lblAmount.TabIndex = 105;
            this._lblAmount.Text = "Amount";
            this._lblAmount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _cmbDeMinimisBenefit
            // 
            this._cmbDeMinimisBenefit.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this._cmbDeMinimisBenefit.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this._cmbDeMinimisBenefit.BackColor = System.Drawing.Color.WhiteSmoke;
            this._cmbDeMinimisBenefit.DisplayMember = "name";
            this._cmbDeMinimisBenefit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbDeMinimisBenefit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._cmbDeMinimisBenefit.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._cmbDeMinimisBenefit.ForeColor = System.Drawing.Color.Black;
            this._cmbDeMinimisBenefit.Location = new System.Drawing.Point(217, 92);
            this._cmbDeMinimisBenefit.Name = "_cmbDeMinimisBenefit";
            this._cmbDeMinimisBenefit.Size = new System.Drawing.Size(199, 23);
            this._cmbDeMinimisBenefit.TabIndex = 2;
            this._cmbDeMinimisBenefit.ValueMember = "code";
            // 
            // _lblBenefit
            // 
            this._lblBenefit.BackColor = System.Drawing.Color.Transparent;
            this._lblBenefit.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._lblBenefit.Location = new System.Drawing.Point(217, 73);
            this._lblBenefit.Name = "_lblBenefit";
            this._lblBenefit.Size = new System.Drawing.Size(199, 16);
            this._lblBenefit.TabIndex = 107;
            this._lblBenefit.Text = "De Minimis Benefit";
            this._lblBenefit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _lblPerMonthPayPeriod
            // 
            this._lblPerMonthPayPeriod.BackColor = System.Drawing.Color.Transparent;
            this._lblPerMonthPayPeriod.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._lblPerMonthPayPeriod.Location = new System.Drawing.Point(514, 72);
            this._lblPerMonthPayPeriod.Name = "_lblPerMonthPayPeriod";
            this._lblPerMonthPayPeriod.Size = new System.Drawing.Size(159, 16);
            this._lblPerMonthPayPeriod.TabIndex = 111;
            this._lblPerMonthPayPeriod.Text = "Pay Period";
            this._lblPerMonthPayPeriod.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _cmbPayPeriod
            // 
            this._cmbPayPeriod.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this._cmbPayPeriod.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this._cmbPayPeriod.BackColor = System.Drawing.Color.WhiteSmoke;
            this._cmbPayPeriod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbPayPeriod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._cmbPayPeriod.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._cmbPayPeriod.ForeColor = System.Drawing.Color.Black;
            this._cmbPayPeriod.Items.AddRange(new object[] {
            "Per Attendance",
            "Per Attendance Ratio",
            "Per Month",
            "Per Semi-Month",
            "Per Holiday Ratio"});
            this._cmbPayPeriod.Location = new System.Drawing.Point(503, 92);
            this._cmbPayPeriod.Name = "_cmbPayPeriod";
            this._cmbPayPeriod.Size = new System.Drawing.Size(170, 23);
            this._cmbPayPeriod.TabIndex = 4;
            // 
            // _lblTo
            // 
            this._lblTo.BackColor = System.Drawing.Color.Transparent;
            this._lblTo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._lblTo.Location = new System.Drawing.Point(116, 73);
            this._lblTo.Name = "_lblTo";
            this._lblTo.Size = new System.Drawing.Size(95, 16);
            this._lblTo.TabIndex = 113;
            this._lblTo.Text = "To";
            this._lblTo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _dtpTo
            // 
            this._dtpTo.CalendarFont = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._dtpTo.CalendarForeColor = System.Drawing.Color.Black;
            this._dtpTo.CalendarMonthBackground = System.Drawing.Color.White;
            this._dtpTo.CalendarTitleBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(239)))), ((int)(((byte)(173)))));
            this._dtpTo.CalendarTitleForeColor = System.Drawing.Color.Black;
            this._dtpTo.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this._dtpTo.CustomFormat = "MM/dd/yyyy";
            this._dtpTo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this._dtpTo.Location = new System.Drawing.Point(116, 92);
            this._dtpTo.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
            this._dtpTo.Name = "_dtpTo";
            this._dtpTo.Size = new System.Drawing.Size(95, 23);
            this._dtpTo.TabIndex = 1;
            // 
            // frmRFEmployeeDeMinimisBenefit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(743, 600);
            this.Controls.Add(this._lblTo);
            this.Controls.Add(this._dtpTo);
            this.Controls.Add(this._cmbPayPeriod);
            this.Controls.Add(this._lblPerMonthPayPeriod);
            this.Controls.Add(this._cmbDeMinimisBenefit);
            this.Controls.Add(this._lblBenefit);
            this.Controls.Add(this._lblAmount);
            this.Controls.Add(this._txtAmount);
            this.Controls.Add(this._grdDetail);
            this.Controls.Add(this._lblFrom);
            this.Controls.Add(this._dtpFrom);
            this.Name = "frmRFEmployeeDeMinimisBenefit";
            this.Controls.SetChildIndex(this._dtpFrom, 0);
            this.Controls.SetChildIndex(this._lblFrom, 0);
            this.Controls.SetChildIndex(this._grdDetail, 0);
            this.Controls.SetChildIndex(this._txtAmount, 0);
            this.Controls.SetChildIndex(this.btnOK, 0);
            this.Controls.SetChildIndex(this.btnTitle, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.btnMinimize, 0);
            this.Controls.SetChildIndex(this.btnArrowUp, 0);
            this.Controls.SetChildIndex(this.btnArrowDown, 0);
            this.Controls.SetChildIndex(this._lblAmount, 0);
            this.Controls.SetChildIndex(this._lblBenefit, 0);
            this.Controls.SetChildIndex(this._cmbDeMinimisBenefit, 0);
            this.Controls.SetChildIndex(this._lblPerMonthPayPeriod, 0);
            this.Controls.SetChildIndex(this._cmbPayPeriod, 0);
            this.Controls.SetChildIndex(this._dtpTo, 0);
            this.Controls.SetChildIndex(this._lblTo, 0);
            ((System.ComponentModel.ISupportInitialize)(this._grdDetail)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

	}

	public void ClearInfo()
	{
		dtpFrom.Value = DateAndTime.Now;
		if (cmbDeMinimisBenefit.Items.Count > 0)
		{
			cmbDeMinimisBenefit.SelectedIndex = 0;
		}
		txtAmount.Clear();
		cmbPayPeriod.SelectedIndex = 0;
		GridDelete();
		GridFill(0m);
	}

	public void LoadCombo()
	{
		ComboBox o = cmbDeMinimisBenefit;
		modFunctions.FillGlobalCombo("De Minimis Benefit", ref o, "", "", "");
		cmbDeMinimisBenefit = o;
	}

	public void GridDelete()
	{
		myDSGrid.Clear();
	}

	public void GridFill(decimal intCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[3];
		myDAGrid = new SqlDataAdapter("SELECT employee_code, from_date, to_date, benefit_code, RTRIM(Benefit.name) AS benefit_name, amount, pay_period, CASE pay_period WHEN 'A' THEN 'Per Attendance' WHEN 'R' THEN 'Per Attendance Ratio' WHEN 'M' THEN 'Per Month' WHEN 'S' THEN 'Per Semi-Month' WHEN 'H' THEN 'Per Holiday Ratio' END AS pay_period_name FROM Employee_DeMinimis_Benefit INNER JOIN Benefit ON Employee_DeMinimis_Benefit.benefit_code = Benefit.code WHERE employee_code = " + Conversions.ToString(intCodeNumber) + " ORDER BY from_date", selectConnection);
		myDAGrid.Fill(myDSGrid, "Employee_DeMinimis_Benefit");
		array[0] = myDSGrid.Tables[0].Columns["employee_code"];
		array[1] = myDSGrid.Tables[0].Columns["from_date"];
		array[2] = myDSGrid.Tables[0].Columns["benefit_code"];
		myDSGrid.Tables[0].PrimaryKey = array;
		grdDetail.DataSource = myDSGrid;
		RefreshButton();
	}

	public void GridUpdatePrimaryKey(int intCode)
	{
		checked
		{
			int num = myDSGrid.Tables["Employee_DeMinimis_Benefit"].Rows.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				myDSGrid.Tables["Employee_DeMinimis_Benefit"].Rows[i][0] = intCode;
			}
		}
	}

	public void FillDatabaseRecord(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		string[] array = new string[3] { "INSERT INTO Employee_DeMinimis_Benefit (employee_code, from_date, to_date, benefit_code, amount, pay_period) VALUES (@employee_code, @from_date, @to_date, @benefit_code, @amount, @pay_period)", "UPDATE Employee_DeMinimis_Benefit SET to_date = @to_date, amount = @amount, pay_period = @pay_period WHERE employee_code = @employee_code AND from_date = @from_date AND benefit_code = @benefit_code", "DELETE Employee_DeMinimis_Benefit WHERE employee_code = @employee_code AND from_date = @from_date AND benefit_code = @benefit_code" };
		int num = 0;
		do
		{
			SqlCommand sqlCommand = new SqlCommand(array[num], myConnection, mySQLTransaction);
			sqlCommand.Parameters.Add("@employee_code", SqlDbType.Int, 4, "employee_code");
			sqlCommand.Parameters.Add("@from_date", SqlDbType.Date, 8, "from_date");
			sqlCommand.Parameters.Add("@to_date", SqlDbType.Date, 8, "to_date");
			sqlCommand.Parameters.Add("@benefit_code", SqlDbType.Int, 4, "benefit_code");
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
			myDAGrid.Update(myDSGrid.GetChanges(), "Employee_DeMinimis_Benefit");
		}
	}

	public override void RecordIn()
	{
		object[] array = new object[3];
		bool flag = true;
		DataTable dataTable = myDSGrid.Tables["Employee_DeMinimis_Benefit"];
		txtAmount.Text = Strings.Replace(txtAmount.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		if (DateTime.Compare(dtpFrom.Value, dtpTo.Value) > 0)
		{
			modMessages.GreaterError("FROM DATE", "TO DATE");
			flag = false;
			dtpFrom.Focus();
		}
		if (cmbDeMinimisBenefit.Items.Count == 0)
		{
			modMessages.BlankError("De Minimis Benefit");
			flag = false;
			cmbDeMinimisBenefit.Focus();
		}
		string strFieldName = lblAmount.Text;
		TextBox o = txtAmount;
		modValidation.NotNumber(strFieldName, ref flag, ref o, blnRequired: true);
		txtAmount = (ccTextBox)o;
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
					if (Conversions.ToBoolean(Operators.AndObject((DateTime.Compare(dtpFrom.Value, dateTime2) <= 0) & (DateTime.Compare(dtpTo.Value, dateTime) >= 0), Operators.CompareObjectEqual(cmbDeMinimisBenefit.SelectedValue, num2, TextCompare: false))))
					{
						modMessages.DateOverlapError(Strings.Format(dtpFrom.Value, "MM/dd/yyyy") + "-" + Strings.Format(dtpTo.Value, "MM/dd/yyyy") + " for " + cmbDeMinimisBenefit.Text.Trim() + " ", Strings.Format(dateTime, "MM/dd/yyyy"), Strings.Format(dateTime2, "MM/dd/yyyy"));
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
			array[2] = RuntimeHelpers.GetObjectValue(cmbDeMinimisBenefit.SelectedValue);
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
			dataRow["benefit_code"] = RuntimeHelpers.GetObjectValue(cmbDeMinimisBenefit.SelectedValue);
			dataRow["benefit_name"] = cmbDeMinimisBenefit.Text.Trim();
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
			cmbDeMinimisBenefit.SelectedIndex = 0;
			txtAmount.Clear();
			cmbPayPeriod.SelectedIndex = 0;
			dtpFrom.Focus();
		}
	}

	public override void RecordOut()
	{
		object[] array = new object[3];
		DataTable dataTable = myDSGrid.Tables["Employee_DeMinimis_Benefit"];
		array[0] = RuntimeHelpers.GetObjectValue(grdDetail[0, grdDetail.CurrentCell.RowIndex].Value);
		array[1] = RuntimeHelpers.GetObjectValue(grdDetail[1, grdDetail.CurrentCell.RowIndex].Value);
		array[2] = RuntimeHelpers.GetObjectValue(grdDetail[3, grdDetail.CurrentCell.RowIndex].Value);
		dtpFrom.Value = Conversions.ToDate(grdDetail[1, grdDetail.CurrentCell.RowIndex].Value);
		dtpTo.Value = Conversions.ToDate(grdDetail[2, grdDetail.CurrentCell.RowIndex].Value);
		cmbDeMinimisBenefit.SelectedValue = RuntimeHelpers.GetObjectValue(grdDetail[3, grdDetail.CurrentCell.RowIndex].Value);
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
		if (cmbDeMinimisBenefit.Items.Count > 0)
		{
			cmbDeMinimisBenefit.SelectedIndex = 0;
		}
		cmbPayPeriod.SelectedIndex = 0;
	}
}
