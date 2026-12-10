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
public class frmRFEmployeeEmployment : frmDetail
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpStart")]
	private DateTimePicker _dtpStart;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpEnd")]
	private DateTimePicker _dtpEnd;

	[CompilerGenerated]
	[AccessedThroughProperty("lblStart")]
	private Label _lblStart;

	[CompilerGenerated]
	[AccessedThroughProperty("lblEnd")]
	private Label _lblEnd;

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
	[AccessedThroughProperty("lblStatus")]
	private Label _lblStatus;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbStatus")]
	private ComboBox _cmbStatus;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAmount")]
	private Label _lblAmount;

	[CompilerGenerated]
	[AccessedThroughProperty("txtAmount")]
	private ccTextBox _txtAmount;

	[CompilerGenerated]
	[AccessedThroughProperty("lblReason")]
	private Label _lblReason;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbReason")]
	private ComboBox _cmbReason;

	[CompilerGenerated]
	[AccessedThroughProperty("colStart")]
	private DataGridViewTextBoxColumn _colStart;

	[CompilerGenerated]
	[AccessedThroughProperty("colEnd")]
	private DataGridViewTextBoxColumn _colEnd;

	[CompilerGenerated]
	[AccessedThroughProperty("colStatus")]
	private DataGridViewTextBoxColumn _colStatus;

	[CompilerGenerated]
	[AccessedThroughProperty("colStatusName")]
	private DataGridViewTextBoxColumn _colStatusName;

	[CompilerGenerated]
	[AccessedThroughProperty("colType")]
	private DataGridViewTextBoxColumn _colType;

	[CompilerGenerated]
	[AccessedThroughProperty("colTypeName")]
	private DataGridViewTextBoxColumn _colTypeName;

	[CompilerGenerated]
	[AccessedThroughProperty("colAmount")]
	private DataGridViewTextBoxColumn _colAmount;

	[CompilerGenerated]
	[AccessedThroughProperty("colEmployeeCode")]
	private DataGridViewTextBoxColumn _colEmployeeCode;

	[CompilerGenerated]
	[AccessedThroughProperty("colReason")]
	private DataGridViewTextBoxColumn _colReason;

	[CompilerGenerated]
	[AccessedThroughProperty("colReasonName")]
	private DataGridViewTextBoxColumn _colReasonName;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNote")]
	private Label _lblNote;

	[CompilerGenerated]
	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	public int intPublicEmployeeCode;

	public SqlDataAdapter myDAGrid;

	public DataSet myDSGrid;

	private bool blnPass;

	internal virtual DateTimePicker dtpStart
	{
		[CompilerGenerated]
		get
		{
			return _dtpStart;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_dtpStart = value;
		}
	}

	internal virtual DateTimePicker dtpEnd
	{
		[CompilerGenerated]
		get
		{
			return _dtpEnd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_dtpEnd = value;
		}
	}

	internal virtual Label lblStart
	{
		[CompilerGenerated]
		get
		{
			return _lblStart;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblStart = value;
		}
	}

	internal virtual Label lblEnd
	{
		[CompilerGenerated]
		get
		{
			return _lblEnd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblEnd = value;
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
			EventHandler value2 = cmbType_EnabledChanged;
			EventHandler value3 = cmbType_SelectedIndexChanged;
			ComboBox comboBox = _cmbType;
			if (comboBox != null)
			{
				comboBox.EnabledChanged -= value2;
				comboBox.SelectedIndexChanged -= value3;
			}
			_cmbType = value;
			comboBox = _cmbType;
			if (comboBox != null)
			{
				comboBox.EnabledChanged += value2;
				comboBox.SelectedIndexChanged += value3;
			}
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

	public virtual DataGridView grdDetail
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
			EventHandler value2 = cmbStatus_SelectedIndexChanged;
			ComboBox comboBox = _cmbStatus;
			if (comboBox != null)
			{
				comboBox.SelectedIndexChanged -= value2;
			}
			_cmbStatus = value;
			comboBox = _cmbStatus;
			if (comboBox != null)
			{
				comboBox.SelectedIndexChanged += value2;
			}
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

	internal virtual Label lblReason
	{
		[CompilerGenerated]
		get
		{
			return _lblReason;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblReason = value;
		}
	}

	internal virtual ComboBox cmbReason
	{
		[CompilerGenerated]
		get
		{
			return _cmbReason;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbReason = value;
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

	internal virtual DataGridViewTextBoxColumn colReason
	{
		[CompilerGenerated]
		get
		{
			return _colReason;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colReason = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colReasonName
	{
		[CompilerGenerated]
		get
		{
			return _colReasonName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colReasonName = value;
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

	public frmRFEmployeeEmployment()
	{
		Load += frmRFEmployeeEmployment_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payroll_App.frmRFEmployeeEmployment));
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
		this._dtpStart = new System.Windows.Forms.DateTimePicker();
		this._dtpEnd = new System.Windows.Forms.DateTimePicker();
		this._lblStart = new System.Windows.Forms.Label();
		this._lblEnd = new System.Windows.Forms.Label();
		this._cmbType = new System.Windows.Forms.ComboBox();
		this._lblType = new System.Windows.Forms.Label();
		this._grdDetail = new System.Windows.Forms.DataGridView();
		this._colStart = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEnd = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colStatusName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colTypeName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEmployeeCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colReason = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colReasonName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._lblStatus = new System.Windows.Forms.Label();
		this._cmbStatus = new System.Windows.Forms.ComboBox();
		this._lblAmount = new System.Windows.Forms.Label();
		this._txtAmount = new Payroll_App.ccTextBox();
		this._lblReason = new System.Windows.Forms.Label();
		this._cmbReason = new System.Windows.Forms.ComboBox();
		this._lblNote = new System.Windows.Forms.Label();
		this._Label1 = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this._grdDetail).BeginInit();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(787, 563);
		this.btnOK.TabIndex = 9;
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(873, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(843, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(825, 25);
		this.btnTitle.Text = "EMPLOYMENT HISTORY";
		this.btnArrowDown.FlatAppearance.BorderSize = 0;
		this.btnArrowDown.Location = new System.Drawing.Point(873, 342);
		this.btnArrowDown.TabIndex = 8;
		this.btnArrowUp.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnArrowUp.BackgroundImage");
		this.btnArrowUp.FlatAppearance.BorderSize = 0;
		this.btnArrowUp.Location = new System.Drawing.Point(873, 312);
		this.btnArrowUp.TabIndex = 7;
		this._dtpStart.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpStart.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpStart.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpStart.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpStart.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpStart.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpStart.CustomFormat = "MM/dd/yyyy";
		this._dtpStart.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpStart.Location = new System.Drawing.Point(15, 92);
		this._dtpStart.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
		this._dtpStart.Name = "dtpStart";
		this._dtpStart.Size = new System.Drawing.Size(95, 23);
		this._dtpStart.TabIndex = 0;
		this._dtpEnd.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpEnd.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpEnd.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpEnd.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpEnd.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpEnd.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpEnd.CustomFormat = "MM/dd/yyyy";
		this._dtpEnd.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpEnd.Location = new System.Drawing.Point(116, 92);
		this._dtpEnd.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
		this._dtpEnd.Name = "dtpEnd";
		this._dtpEnd.Size = new System.Drawing.Size(95, 23);
		this._dtpEnd.TabIndex = 1;
		this._lblStart.BackColor = System.Drawing.Color.Transparent;
		this._lblStart.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblStart.Location = new System.Drawing.Point(15, 73);
		this._lblStart.Name = "lblStart";
		this._lblStart.Size = new System.Drawing.Size(95, 16);
		this._lblStart.TabIndex = 95;
		this._lblStart.Text = "Start";
		this._lblStart.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblEnd.BackColor = System.Drawing.Color.Transparent;
		this._lblEnd.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEnd.Location = new System.Drawing.Point(116, 73);
		this._lblEnd.Name = "lblEnd";
		this._lblEnd.Size = new System.Drawing.Size(95, 16);
		this._lblEnd.TabIndex = 96;
		this._lblEnd.Text = "End";
		this._lblEnd.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._cmbType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbType.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbType.ForeColor = System.Drawing.Color.Black;
		this._cmbType.Items.AddRange(new object[4] { "No Benefit", "Separation Pay Closure", "Separation Pay Redundancy", "Retirement Pay" });
		this._cmbType.Location = new System.Drawing.Point(336, 92);
		this._cmbType.Name = "cmbType";
		this._cmbType.Size = new System.Drawing.Size(196, 23);
		this._cmbType.TabIndex = 3;
		this._lblType.BackColor = System.Drawing.Color.Transparent;
		this._lblType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblType.Location = new System.Drawing.Point(336, 73);
		this._lblType.Name = "lblType";
		this._lblType.Size = new System.Drawing.Size(196, 16);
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
		this._grdDetail.Columns.AddRange(this._colStart, this._colEnd, this._colStatus, this._colStatusName, this._colType, this._colTypeName, this._colAmount, this._colEmployeeCode, this._colReason, this._colReasonName);
		this._grdDetail.DataMember = "Employee_Employment";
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
		this._grdDetail.Size = new System.Drawing.Size(855, 436);
		this._grdDetail.TabIndex = 6;
		this._grdDetail.TabStop = false;
		this._colStart.DataPropertyName = "start_date";
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle6.Format = "MM/dd/yyyy";
		dataGridViewCellStyle6.NullValue = null;
		this._colStart.DefaultCellStyle = dataGridViewCellStyle6;
		this._colStart.HeaderText = "START";
		this._colStart.Name = "colStart";
		this._colStart.ReadOnly = true;
		this._colEnd.DataPropertyName = "end_date";
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle7.Format = "MM/dd/yyyy";
		this._colEnd.DefaultCellStyle = dataGridViewCellStyle7;
		this._colEnd.HeaderText = "END";
		this._colEnd.Name = "colEnd";
		this._colEnd.ReadOnly = true;
		this._colStatus.DataPropertyName = "status";
		this._colStatus.HeaderText = "STATUS";
		this._colStatus.Name = "colStatus";
		this._colStatus.ReadOnly = true;
		this._colStatus.Visible = false;
		this._colStatusName.DataPropertyName = "status_name";
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colStatusName.DefaultCellStyle = dataGridViewCellStyle8;
		this._colStatusName.HeaderText = "STATUS";
		this._colStatusName.Name = "colStatusName";
		this._colStatusName.ReadOnly = true;
		this._colStatusName.Width = 118;
		this._colType.DataPropertyName = "type";
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colType.DefaultCellStyle = dataGridViewCellStyle9;
		this._colType.HeaderText = "TYPE";
		this._colType.Name = "colType";
		this._colType.ReadOnly = true;
		this._colType.Visible = false;
		this._colTypeName.DataPropertyName = "type_name";
		dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colTypeName.DefaultCellStyle = dataGridViewCellStyle10;
		this._colTypeName.HeaderText = "TYPE";
		this._colTypeName.Name = "colTypeName";
		this._colTypeName.ReadOnly = true;
		this._colTypeName.Width = 200;
		this._colAmount.DataPropertyName = "amount";
		dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle11.Format = "#,##0.00";
		this._colAmount.DefaultCellStyle = dataGridViewCellStyle11;
		this._colAmount.HeaderText = "AMOUNT";
		this._colAmount.Name = "colAmount";
		this._colAmount.ReadOnly = true;
		this._colAmount.Width = 140;
		this._colEmployeeCode.DataPropertyName = "employee_code";
		this._colEmployeeCode.HeaderText = "CODE";
		this._colEmployeeCode.Name = "colEmployeeCode";
		this._colEmployeeCode.ReadOnly = true;
		this._colEmployeeCode.Visible = false;
		this._colEmployeeCode.Width = 5;
		this._colReason.DataPropertyName = "reason_separation";
		dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._colReason.DefaultCellStyle = dataGridViewCellStyle12;
		this._colReason.HeaderText = "REASON SEPARATION";
		this._colReason.Name = "colReason";
		this._colReason.ReadOnly = true;
		this._colReason.Visible = false;
		this._colReason.Width = 160;
		this._colReasonName.DataPropertyName = "reason_name";
		dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._colReasonName.DefaultCellStyle = dataGridViewCellStyle13;
		this._colReasonName.HeaderText = "REASON SEPARATION";
		this._colReasonName.Name = "colReasonName";
		this._colReasonName.ReadOnly = true;
		this._colReasonName.Width = 160;
		this._lblStatus.BackColor = System.Drawing.Color.Transparent;
		this._lblStatus.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblStatus.Location = new System.Drawing.Point(217, 73);
		this._lblStatus.Name = "lblStatus";
		this._lblStatus.Size = new System.Drawing.Size(113, 16);
		this._lblStatus.TabIndex = 100;
		this._lblStatus.Text = "Status";
		this._lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._cmbStatus.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbStatus.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbStatus.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbStatus.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbStatus.ForeColor = System.Drawing.Color.Black;
		this._cmbStatus.Items.AddRange(new object[2] { "Official", "Unofficial" });
		this._cmbStatus.Location = new System.Drawing.Point(217, 92);
		this._cmbStatus.Name = "cmbStatus";
		this._cmbStatus.Size = new System.Drawing.Size(113, 23);
		this._cmbStatus.TabIndex = 2;
		this._lblAmount.BackColor = System.Drawing.Color.Transparent;
		this._lblAmount.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAmount.ForeColor = System.Drawing.Color.Gray;
		this._lblAmount.Location = new System.Drawing.Point(538, 58);
		this._lblAmount.Name = "lblAmount";
		this._lblAmount.Size = new System.Drawing.Size(135, 32);
		this._lblAmount.TabIndex = 105;
		this._lblAmount.Text = "Optional Non-Taxable Amount";
		this._lblAmount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._txtAmount.BackColor = System.Drawing.Color.White;
		this._txtAmount.Enabled = false;
		this._txtAmount.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtAmount.ForeColor = System.Drawing.Color.Black;
		this._txtAmount.Location = new System.Drawing.Point(538, 92);
		this._txtAmount.MaxLength = 19;
		this._txtAmount.Name = "txtAmount";
		this._txtAmount.Size = new System.Drawing.Size(135, 23);
		this._txtAmount.TabIndex = 4;
		this._txtAmount.Text = "0";
		this._txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblReason.BackColor = System.Drawing.Color.Transparent;
		this._lblReason.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblReason.Location = new System.Drawing.Point(679, 73);
		this._lblReason.Name = "lblReason";
		this._lblReason.Size = new System.Drawing.Size(155, 16);
		this._lblReason.TabIndex = 107;
		this._lblReason.Text = "Reason for Separation";
		this._lblReason.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._cmbReason.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbReason.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbReason.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbReason.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbReason.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbReason.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbReason.ForeColor = System.Drawing.Color.Black;
		this._cmbReason.Items.AddRange(new object[5] { "Employed", "Terminated/Resigned", "Transferred", "Retirement", "Death" });
		this._cmbReason.Location = new System.Drawing.Point(679, 92);
		this._cmbReason.Name = "cmbReason";
		this._cmbReason.Size = new System.Drawing.Size(155, 23);
		this._cmbReason.TabIndex = 5;
		this._lblNote.BackColor = System.Drawing.Color.Transparent;
		this._lblNote.Font = new System.Drawing.Font("Tahoma", 6.75f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNote.ForeColor = System.Drawing.Color.Black;
		this._lblNote.Location = new System.Drawing.Point(10, 563);
		this._lblNote.Name = "lblNote";
		this._lblNote.Size = new System.Drawing.Size(335, 16);
		this._lblNote.TabIndex = 111;
		this._lblNote.Text = "Note: Reason for Separation is the tagging for Alphalist System of BIR";
		this._lblNote.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label1.BackColor = System.Drawing.Color.Transparent;
		this._Label1.Font = new System.Drawing.Font("Tahoma", 6.75f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._Label1.ForeColor = System.Drawing.Color.Black;
		this._Label1.Location = new System.Drawing.Point(10, 579);
		this._Label1.Name = "Label1";
		this._Label1.Size = new System.Drawing.Size(335, 16);
		this._Label1.TabIndex = 112;
		this._Label1.Text = "Note: If currently employed, Set End Date to Dec. 31, 8888";
		this._Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(909, 603);
		base.Controls.Add(this._Label1);
		base.Controls.Add(this._lblNote);
		base.Controls.Add(this._lblReason);
		base.Controls.Add(this._cmbReason);
		base.Controls.Add(this._lblAmount);
		base.Controls.Add(this._txtAmount);
		base.Controls.Add(this._lblStatus);
		base.Controls.Add(this._cmbStatus);
		base.Controls.Add(this._grdDetail);
		base.Controls.Add(this._lblType);
		base.Controls.Add(this._cmbType);
		base.Controls.Add(this._lblEnd);
		base.Controls.Add(this._lblStart);
		base.Controls.Add(this._dtpEnd);
		base.Controls.Add(this._dtpStart);
		base.Name = "frmRFEmployeeEmployment";
		base.Controls.SetChildIndex(this._dtpStart, 0);
		base.Controls.SetChildIndex(this._dtpEnd, 0);
		base.Controls.SetChildIndex(this._lblStart, 0);
		base.Controls.SetChildIndex(this._lblEnd, 0);
		base.Controls.SetChildIndex(this._cmbType, 0);
		base.Controls.SetChildIndex(this._lblType, 0);
		base.Controls.SetChildIndex(this._grdDetail, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this.btnArrowUp, 0);
		base.Controls.SetChildIndex(this.btnArrowDown, 0);
		base.Controls.SetChildIndex(this._cmbStatus, 0);
		base.Controls.SetChildIndex(this._lblStatus, 0);
		base.Controls.SetChildIndex(this._txtAmount, 0);
		base.Controls.SetChildIndex(this._lblAmount, 0);
		base.Controls.SetChildIndex(this._cmbReason, 0);
		base.Controls.SetChildIndex(this._lblReason, 0);
		base.Controls.SetChildIndex(this._lblNote, 0);
		base.Controls.SetChildIndex(this._Label1, 0);
		((System.ComponentModel.ISupportInitialize)this._grdDetail).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public void ClearInfo()
	{
		dtpStart.Value = DateAndTime.Now;
		dtpEnd.Value = DateAndTime.Now;
		cmbStatus.SelectedIndex = 0;
		cmbType.SelectedIndex = 0;
		txtAmount.Text = "0";
		cmbReason.SelectedIndex = 0;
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
		myDAGrid = new SqlDataAdapter("SELECT employee_code, [start_date], end_date, status, CASE status WHEN 'O' THEN 'Official' WHEN 'U' THEN 'Unofficial' END AS status_name, type, CASE type WHEN 'N' THEN 'No Benefit' WHEN 'SC' THEN 'Separation Pay Closure' WHEN 'SR' THEN 'Separation Pay Redundancy' WHEN 'R' THEN 'Retirement' END AS type_name, amount, reason_separation, CASE reason_separation WHEN '' THEN 'Employed' WHEN 'T' THEN 'Terminated/Resigned' WHEN 'TR' THEN 'Transferred' WHEN 'R' THEN 'Retirement' WHEN 'D' THEN 'Death' END AS reason_name FROM Employee_Employment WHERE employee_code = " + Conversions.ToString(intCodeNumber) + " ORDER BY [start_date]", selectConnection);
		myDAGrid.Fill(myDSGrid, "Employee_Employment");
		array[0] = myDSGrid.Tables[0].Columns["employee_code"];
		array[1] = myDSGrid.Tables[0].Columns["start_date"];
		myDSGrid.Tables[0].PrimaryKey = array;
		grdDetail.DataSource = myDSGrid;
		RefreshButton();
	}

	public void GridUpdatePrimaryKey(int intCode)
	{
		checked
		{
			int num = myDSGrid.Tables["Employee_Employment"].Rows.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				myDSGrid.Tables["Employee_Employment"].Rows[i][0] = intCode;
			}
		}
	}

	public void FillDatabaseRecord(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		string[] array = new string[3] { "INSERT INTO Employee_Employment (employee_code, [start_date], end_date, status, type, amount, reason_separation) VALUES (@employee_code, @start_date, @end_date, @status, @type, @amount, @reason_separation)", "UPDATE Employee_Employment SET end_date = @end_date, status = @status, type = @type, amount = @amount, reason_separation = @reason_separation WHERE employee_code = @employee_code AND [start_date] = @start_date", "DELETE Employee_Employment WHERE employee_code = @employee_code AND [start_date] = @start_date" };
		int num = 0;
		do
		{
			SqlCommand sqlCommand = new SqlCommand(array[num], myConnection, mySQLTransaction);
			sqlCommand.Parameters.Add("@employee_code", SqlDbType.Int, 4, "employee_code");
			sqlCommand.Parameters.Add("@start_date", SqlDbType.Date, 8, "start_date");
			sqlCommand.Parameters.Add("@end_date", SqlDbType.Date, 8, "end_date");
			sqlCommand.Parameters.Add("@status", SqlDbType.Char, 1, "status");
			sqlCommand.Parameters.Add("@type", SqlDbType.Char, 2, "type");
			sqlCommand.Parameters.Add("@amount", SqlDbType.Money, 8, "amount");
			sqlCommand.Parameters.Add("@reason_separation", SqlDbType.Char, 2, "reason_separation");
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
			myDAGrid.Update(myDSGrid.GetChanges(), "Employee_Employment");
		}
	}

	public override void RecordIn()
	{
		object[] array = new object[2];
		string text = "";
		bool flag = true;
		DataTable dataTable = myDSGrid.Tables["Employee_Employment"];
		dtpStart.Refresh();
		dtpEnd.Refresh();
		if (DateTime.Compare(dtpStart.Value, dtpEnd.Value) > 0)
		{
			modMessages.GreaterError("START DATE", "END DATE");
			flag = false;
			dtpStart.Focus();
		}
		txtAmount.Text = Strings.Replace(txtAmount.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		string strFieldName = lblAmount.Text;
		TextBox o = txtAmount;
		modValidation.NotNumberZeroOK(strFieldName, ref flag, ref o, blnRequired: true, blnFraction: true);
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
					text = Conversions.ToString(grdDetail[4, i].Value);
					if ((DateTime.Compare(dtpStart.Value, dateTime2) <= 0) & (DateTime.Compare(dtpEnd.Value, dateTime) >= 0))
					{
						modMessages.DateOverlapError(Strings.Format(dtpStart.Value, "MM/dd/yyyy") + "-" + Strings.Format(dtpEnd.Value, "MM/dd/yyyy"), Strings.Format(dateTime, "MM/dd/yyyy"), Strings.Format(dateTime2, "MM/dd/yyyy"));
						flag = false;
						break;
					}
					if ((dtpStart.Value.Month == dateTime2.Month) & (dtpStart.Value.Year == dateTime2.Year) & (Operators.CompareString(cmbStatus.Text, text, TextCompare: false) == 0))
					{
						if (DateTime.Compare(dtpStart.Value, dateTime2) > 0)
						{
							modMessages.EmploymentStartMonthError(Strings.Format(dtpStart.Value, "MM/dd/yyyy"), "Previous", Strings.Format(dateTime2, "MM/dd/yyyy"), "END");
						}
						else
						{
							modMessages.EmploymentStartMonthError(Strings.Format(dtpStart.Value, "MM/dd/yyyy"), "Preceding", Strings.Format(dateTime2, "MM/dd/yyyy"), "END");
						}
						flag = false;
						break;
					}
					if ((dtpStart.Value.Month == dateTime.Month) & (dtpStart.Value.Year == dateTime.Year) & (Operators.CompareString(cmbStatus.Text, text, TextCompare: false) == 0))
					{
						if (DateTime.Compare(dtpStart.Value, dateTime) > 0)
						{
							modMessages.EmploymentStartMonthError(Strings.Format(dtpStart.Value, "MM/dd/yyyy"), "Previous", Strings.Format(dateTime, "MM/dd/yyyy"), "START");
						}
						else
						{
							modMessages.EmploymentStartMonthError(Strings.Format(dtpStart.Value, "MM/dd/yyyy"), "Preceding", Strings.Format(dateTime, "MM/dd/yyyy"), "START");
						}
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
			array[1] = Strings.Format(dtpStart.Value, "MM/dd/yyyy");
			DataRow dataRow = dataTable.Rows.Find(array);
			if (dataRow != null)
			{
				modMessages.ItemInError();
				dtpStart.Focus();
				return;
			}
			dataRow = dataTable.NewRow();
			dataRow["employee_code"] = intPublicEmployeeCode;
			dataRow["start_date"] = Strings.Format(dtpStart.Value, "MM/dd/yyyy");
			if (dtpEnd.Checked)
			{
				dataRow["end_date"] = Strings.Format(dtpEnd.Value, "MM/dd/yyyy");
			}
			else
			{
				dataRow["end_date"] = DBNull.Value;
			}
			string left = cmbStatus.Text;
			if (Operators.CompareString(left, "Official", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left, "Unofficial", TextCompare: false) == 0)
				{
					dataRow["status"] = "U";
				}
			}
			else
			{
				dataRow["status"] = "O";
			}
			dataRow["status_name"] = cmbStatus.Text.Trim();
			switch (cmbType.Text)
			{
			case "No Benefit":
				dataRow["type"] = "N";
				break;
			case "Separation Pay Closure":
				dataRow["type"] = "SC";
				break;
			case "Separation Pay Redundancy":
				dataRow["type"] = "SR";
				break;
			case "Retirement Pay":
				dataRow["type"] = "R";
				break;
			}
			switch (cmbReason.Text.Trim())
			{
			case "Employed":
				dataRow["reason_separation"] = "";
				break;
			case "Terminated/Resigned":
				dataRow["reason_separation"] = "T";
				break;
			case "Transferred":
				dataRow["reason_separation"] = "TR";
				break;
			case "Retirement":
				dataRow["reason_separation"] = "R";
				break;
			case "Death":
				dataRow["reason_separation"] = "D";
				break;
			}
			dataRow["reason_name"] = cmbReason.Text.Trim();
			dataRow["type_name"] = cmbType.Text.Trim();
			dataRow["amount"] = txtAmount.Text.Trim();
			dataTable.Rows.Add(dataRow);
			RefreshButton();
			cmbType.SelectedIndex = 0;
			dtpStart.Focus();
		}
	}

	public override void RecordOut()
	{
		object[] array = new object[2];
		DataTable dataTable = myDSGrid.Tables["Employee_Employment"];
		array[0] = RuntimeHelpers.GetObjectValue(grdDetail[0, grdDetail.CurrentCell.RowIndex].Value);
		array[1] = RuntimeHelpers.GetObjectValue(grdDetail[1, grdDetail.CurrentCell.RowIndex].Value);
		dtpStart.Value = Conversions.ToDate(grdDetail[1, grdDetail.CurrentCell.RowIndex].Value);
		dtpEnd.Value = Conversions.ToDate(grdDetail[2, grdDetail.CurrentCell.RowIndex].Value);
		cmbStatus.Text = Conversions.ToString(grdDetail[4, grdDetail.CurrentCell.RowIndex].Value);
		cmbType.Text = Conversions.ToString(grdDetail[6, grdDetail.CurrentCell.RowIndex].Value);
		txtAmount.Text = Conversions.ToString(grdDetail[7, grdDetail.CurrentCell.RowIndex].Value);
		cmbReason.Text = Conversions.ToString(grdDetail[9, grdDetail.CurrentCell.RowIndex].Value);
		dataTable.Rows.Find(array)?.Delete();
		RefreshButton();
		dtpStart.Focus();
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
		grdDetail.Sort(grdDetail.Columns[1], ListSortDirection.Ascending);
	}

	public void ValidateData(ref bool blnPass)
	{
		if (grdDetail.RowCount == 0)
		{
			modMessages.BlankItemError("EMPLOYMENT");
			blnPass = false;
			dtpStart.Focus();
		}
	}

	private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(cmbStatus.Text, "Official", TextCompare: false) == 0)
		{
			cmbType.Enabled = true;
			return;
		}
		cmbType.Text = "No Benefit";
		cmbType.Enabled = false;
		txtAmount.Text = Conversions.ToString(0);
	}

	private void cmbType_EnabledChanged(object sender, EventArgs e)
	{
		if (cmbType.Enabled)
		{
			lblType.Enabled = true;
		}
		else
		{
			lblType.Enabled = false;
		}
	}

	private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(cmbType.Text, "Retirement Pay", TextCompare: false) == 0)
		{
			txtAmount.Enabled = true;
			return;
		}
		txtAmount.Enabled = false;
		txtAmount.Text = Conversions.ToString(0);
	}

	private void frmRFEmployeeEmployment_Load(object sender, EventArgs e)
	{
		txtAmount.lblAssign = lblAmount;
		cmbReason.SelectedIndex = 0;
	}
}
