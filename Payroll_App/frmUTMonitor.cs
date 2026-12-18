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
public class frmUTMonitor : frmOK
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpTo")]
	private DateTimePicker _dtpTo;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpFrom")]
	private DateTimePicker _dtpFrom;

	[CompilerGenerated]
	[AccessedThroughProperty("lblEnd")]
	private Label _lblEnd;

	[CompilerGenerated]
	[AccessedThroughProperty("lblStart")]
	private Label _lblStart;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbUser")]
	private ComboBox _cmbUser;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbModule")]
	private ComboBox _cmbModule;

	[CompilerGenerated]
	[AccessedThroughProperty("chkCode")]
	private CheckBox _chkCode;

	[CompilerGenerated]
	[AccessedThroughProperty("chkUser")]
	private CheckBox _chkUser;

	[CompilerGenerated]
	[AccessedThroughProperty("chkDate")]
	private CheckBox _chkDate;

	[CompilerGenerated]
	[AccessedThroughProperty("chkModule")]
	private CheckBox _chkModule;

	[CompilerGenerated]
	[AccessedThroughProperty("grdMonitor")]
	private DataGridView _grdMonitor;

	[CompilerGenerated]
	[AccessedThroughProperty("txtCode")]
	private TextBox _txtCode;

	[CompilerGenerated]
	[AccessedThroughProperty("colDate")]
	private DataGridViewTextBoxColumn _colDate;

	[CompilerGenerated]
	[AccessedThroughProperty("colModule")]
	private DataGridViewTextBoxColumn _colModule;

	[CompilerGenerated]
	[AccessedThroughProperty("colMachine")]
	private DataGridViewTextBoxColumn _colMachine;

	[CompilerGenerated]
	[AccessedThroughProperty("colUser")]
	private DataGridViewTextBoxColumn _colUser;

	[CompilerGenerated]
	[AccessedThroughProperty("colProcess")]
	private DataGridViewTextBoxColumn _colProcess;

	[CompilerGenerated]
	[AccessedThroughProperty("colCode")]
	private DataGridViewTextBoxColumn _colCode;

	private bool blnClose;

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

	internal virtual ComboBox cmbUser
	{
		[CompilerGenerated]
		get
		{
			return _cmbUser;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbUser = value;
		}
	}

	internal virtual ComboBox cmbModule
	{
		[CompilerGenerated]
		get
		{
			return _cmbModule;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbModule = value;
		}
	}

	internal virtual CheckBox chkCode
	{
		[CompilerGenerated]
		get
		{
			return _chkCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = chkDate_CheckedChanged;
			CheckBox checkBox = _chkCode;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
			}
			_chkCode = value;
			checkBox = _chkCode;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkUser
	{
		[CompilerGenerated]
		get
		{
			return _chkUser;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = chkDate_CheckedChanged;
			CheckBox checkBox = _chkUser;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
			}
			_chkUser = value;
			checkBox = _chkUser;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkDate
	{
		[CompilerGenerated]
		get
		{
			return _chkDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = chkDate_CheckedChanged;
			CheckBox checkBox = _chkDate;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
			}
			_chkDate = value;
			checkBox = _chkDate;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkModule
	{
		[CompilerGenerated]
		get
		{
			return _chkModule;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = chkDate_CheckedChanged;
			CheckBox checkBox = _chkModule;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
			}
			_chkModule = value;
			checkBox = _chkModule;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
			}
		}
	}

	protected virtual DataGridView grdMonitor
	{
		[CompilerGenerated]
		get
		{
			return _grdMonitor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grdMonitor = value;
		}
	}

	internal virtual TextBox txtCode
	{
		[CompilerGenerated]
		get
		{
			return _txtCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtCode = value;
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

	internal virtual DataGridViewTextBoxColumn colModule
	{
		[CompilerGenerated]
		get
		{
			return _colModule;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colModule = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colMachine
	{
		[CompilerGenerated]
		get
		{
			return _colMachine;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colMachine = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colUser
	{
		[CompilerGenerated]
		get
		{
			return _colUser;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colUser = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colProcess
	{
		[CompilerGenerated]
		get
		{
			return _colProcess;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colProcess = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colCode
	{
		[CompilerGenerated]
		get
		{
			return _colCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colCode = value;
		}
	}

	public frmUTMonitor()
	{
		Load += frmUTMonitor_Load;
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
		this._pnlData = new System.Windows.Forms.Panel();
		this._chkCode = new System.Windows.Forms.CheckBox();
		this._chkUser = new System.Windows.Forms.CheckBox();
		this._chkDate = new System.Windows.Forms.CheckBox();
		this._chkModule = new System.Windows.Forms.CheckBox();
		this._cmbUser = new System.Windows.Forms.ComboBox();
		this._cmbModule = new System.Windows.Forms.ComboBox();
		this._lblEnd = new System.Windows.Forms.Label();
		this._lblStart = new System.Windows.Forms.Label();
		this._dtpTo = new System.Windows.Forms.DateTimePicker();
		this._dtpFrom = new System.Windows.Forms.DateTimePicker();
		this._grdMonitor = new System.Windows.Forms.DataGridView();
		this._txtCode = new System.Windows.Forms.TextBox();
		this._colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colModule = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colMachine = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colUser = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colProcess = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._pnlData.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._grdMonitor).BeginInit();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(244, 242);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(999, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(969, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(951, 25);
		this.btnTitle.Text = "UTILITY - MONITOR";
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._txtCode);
		this._pnlData.Controls.Add(this._chkCode);
		this._pnlData.Controls.Add(this._chkUser);
		this._pnlData.Controls.Add(this._chkDate);
		this._pnlData.Controls.Add(this._chkModule);
		this._pnlData.Controls.Add(this._cmbUser);
		this._pnlData.Controls.Add(this._cmbModule);
		this._pnlData.Controls.Add(this._lblEnd);
		this._pnlData.Controls.Add(this._lblStart);
		this._pnlData.Controls.Add(this._dtpTo);
		this._pnlData.Controls.Add(this._dtpFrom);
		this._pnlData.Location = new System.Drawing.Point(12, 65);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(312, 171);
		this._pnlData.TabIndex = 0;
		this._chkCode.AutoSize = true;
		this._chkCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkCode.Location = new System.Drawing.Point(18, 132);
		this._chkCode.Name = "chkCode";
		this._chkCode.Size = new System.Drawing.Size(54, 19);
		this._chkCode.TabIndex = 7;
		this._chkCode.Text = "Code";
		this._chkCode.UseVisualStyleBackColor = true;
		this._chkUser.AutoSize = true;
		this._chkUser.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkUser.Location = new System.Drawing.Point(18, 100);
		this._chkUser.Name = "chkUser";
		this._chkUser.Size = new System.Drawing.Size(51, 19);
		this._chkUser.TabIndex = 5;
		this._chkUser.Text = "User";
		this._chkUser.UseVisualStyleBackColor = true;
		this._chkDate.AutoSize = true;
		this._chkDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkDate.Location = new System.Drawing.Point(18, 34);
		this._chkDate.Name = "chkDate";
		this._chkDate.Size = new System.Drawing.Size(52, 19);
		this._chkDate.TabIndex = 0;
		this._chkDate.Text = "Date";
		this._chkDate.UseVisualStyleBackColor = true;
		this._chkModule.AutoSize = true;
		this._chkModule.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkModule.Location = new System.Drawing.Point(18, 68);
		this._chkModule.Name = "chkModule";
		this._chkModule.Size = new System.Drawing.Size(68, 19);
		this._chkModule.TabIndex = 3;
		this._chkModule.Text = "Module";
		this._chkModule.UseVisualStyleBackColor = true;
		this._cmbUser.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbUser.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbUser.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbUser.DisplayMember = "name";
		this._cmbUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbUser.Enabled = false;
		this._cmbUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbUser.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbUser.ForeColor = System.Drawing.Color.Black;
		this._cmbUser.Items.AddRange(new object[4] { "No Benefit", "Separation Pay Closure", "Separation Pay Redundancy", "Retirement Pay" });
		this._cmbUser.Location = new System.Drawing.Point(93, 98);
		this._cmbUser.Name = "cmbUser";
		this._cmbUser.Size = new System.Drawing.Size(196, 23);
		this._cmbUser.TabIndex = 6;
		this._cmbUser.ValueMember = "code";
		this._cmbModule.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbModule.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbModule.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbModule.DisplayMember = "name";
		this._cmbModule.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbModule.DropDownWidth = 250;
		this._cmbModule.Enabled = false;
		this._cmbModule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbModule.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbModule.ForeColor = System.Drawing.Color.Black;
		this._cmbModule.Items.AddRange(new object[4] { "No Benefit", "Separation Pay Closure", "Separation Pay Redundancy", "Retirement Pay" });
		this._cmbModule.Location = new System.Drawing.Point(93, 66);
		this._cmbModule.Name = "cmbModule";
		this._cmbModule.Size = new System.Drawing.Size(196, 23);
		this._cmbModule.TabIndex = 4;
		this._cmbModule.ValueMember = "code";
		this._lblEnd.BackColor = System.Drawing.Color.Transparent;
		this._lblEnd.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEnd.Location = new System.Drawing.Point(194, 14);
		this._lblEnd.Name = "lblEnd";
		this._lblEnd.Size = new System.Drawing.Size(95, 16);
		this._lblEnd.TabIndex = 98;
		this._lblEnd.Text = "End";
		this._lblEnd.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblStart.BackColor = System.Drawing.Color.Transparent;
		this._lblStart.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblStart.Location = new System.Drawing.Point(93, 14);
		this._lblStart.Name = "lblStart";
		this._lblStart.Size = new System.Drawing.Size(95, 16);
		this._lblStart.TabIndex = 97;
		this._lblStart.Text = "Start";
		this._lblStart.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._dtpTo.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpTo.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpTo.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpTo.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpTo.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpTo.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpTo.CustomFormat = "MM/dd/yyyy";
		this._dtpTo.Enabled = false;
		this._dtpTo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpTo.Location = new System.Drawing.Point(194, 34);
		this._dtpTo.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
		this._dtpTo.Name = "dtpTo";
		this._dtpTo.Size = new System.Drawing.Size(95, 23);
		this._dtpTo.TabIndex = 2;
		this._dtpFrom.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpFrom.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpFrom.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpFrom.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpFrom.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpFrom.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpFrom.CustomFormat = "MM/dd/yyyy";
		this._dtpFrom.Enabled = false;
		this._dtpFrom.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpFrom.Location = new System.Drawing.Point(93, 34);
		this._dtpFrom.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
		this._dtpFrom.Name = "dtpFrom";
		this._dtpFrom.Size = new System.Drawing.Size(95, 23);
		this._dtpFrom.TabIndex = 1;
		this._grdMonitor.AllowUserToAddRows = false;
		this._grdMonitor.AllowUserToDeleteRows = false;
		dataGridViewCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.Color.White;
		this._grdMonitor.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
		this._grdMonitor.BackgroundColor = System.Drawing.Color.White;
		this._grdMonitor.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdMonitor.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this._grdMonitor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdMonitor.Columns.AddRange(this._colDate, this._colModule, this._colMachine, this._colUser, this._colProcess, this._colCode);
		this._grdMonitor.DataMember = "Monitor";
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdMonitor.DefaultCellStyle = dataGridViewCellStyle3;
		this._grdMonitor.EnableHeadersVisualStyles = false;
		this._grdMonitor.GridColor = System.Drawing.Color.White;
		this._grdMonitor.Location = new System.Drawing.Point(341, 65);
		this._grdMonitor.Name = "grdMonitor";
		this._grdMonitor.ReadOnly = true;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdMonitor.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
		this._grdMonitor.RowHeadersVisible = false;
		dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
		this._grdMonitor.RowsDefaultCellStyle = dataGridViewCellStyle5;
		this._grdMonitor.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdMonitor.Size = new System.Drawing.Size(677, 610);
		this._grdMonitor.TabIndex = 2;
		this._grdMonitor.TabStop = false;
		this._txtCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtCode.Location = new System.Drawing.Point(93, 130);
		this._txtCode.Name = "txtCode";
		this._txtCode.Size = new System.Drawing.Size(196, 23);
		this._txtCode.TabIndex = 8;
		this._colDate.DataPropertyName = "date";
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle6.Format = "MM/dd/yyyy";
		this._colDate.DefaultCellStyle = dataGridViewCellStyle6;
		this._colDate.HeaderText = "DATE";
		this._colDate.Name = "colDate";
		this._colDate.ReadOnly = true;
		this._colDate.Width = 80;
		this._colModule.DataPropertyName = "module_name";
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._colModule.DefaultCellStyle = dataGridViewCellStyle7;
		this._colModule.HeaderText = "MODULE";
		this._colModule.Name = "colModule";
		this._colModule.ReadOnly = true;
		this._colModule.Width = 200;
		this._colMachine.DataPropertyName = "machine";
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colMachine.DefaultCellStyle = dataGridViewCellStyle8;
		this._colMachine.HeaderText = "MACHINE";
		this._colMachine.Name = "colMachine";
		this._colMachine.ReadOnly = true;
		this._colUser.DataPropertyName = "name";
		this._colUser.HeaderText = "USER";
		this._colUser.Name = "colUser";
		this._colUser.ReadOnly = true;
		this._colProcess.DataPropertyName = "process_type";
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colProcess.DefaultCellStyle = dataGridViewCellStyle9;
		this._colProcess.HeaderText = "PROCESS";
		this._colProcess.Name = "colProcess";
		this._colProcess.ReadOnly = true;
		this._colProcess.Width = 80;
		this._colCode.DataPropertyName = "invoice_no";
		dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colCode.DefaultCellStyle = dataGridViewCellStyle10;
		this._colCode.HeaderText = "CODE";
		this._colCode.Name = "colCode";
		this._colCode.ReadOnly = true;
		this._colCode.Width = 80;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(1035, 700);
		base.Controls.Add(this._grdMonitor);
		base.Controls.Add(this._pnlData);
		base.Name = "frmUTMonitor";
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this._grdMonitor, 0);
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._grdMonitor).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public void GridDelete()
	{
		myDSGrid.Clear();
	}

	public void GridFill(string strSQL)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[1];
		myDAGrid = new SqlDataAdapter(strSQL, selectConnection);
		myDAGrid.Fill(myDSGrid, "Monitor");
		array[0] = myDSGrid.Tables[0].Columns["monitor_no"];
		myDSGrid.Tables[0].PrimaryKey = array;
		grdMonitor.DataSource = myDSGrid;
	}

	public override void ProcessOK()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string text = "";
		string text2 = "";
		bool blnPass = true;
		if (chkCode.Checked)
		{
			TextBox o = txtCode;
			modValidation.NotNumber("CODE", ref blnPass, ref o, blnRequired: true);
			txtCode = o;
		}
		else
		{
			TextBox o = txtCode;
			modValidation.NotNumber("CODE", ref blnPass, ref o, blnRequired: false);
			txtCode = o;
		}
		if (blnPass)
		{
			if (chkDate.Checked)
			{
				text = " [date] BETWEEN '" + Strings.Format(dtpFrom.Value, "MM/dd/yyyy") + " 00:00:00' AND '" + Strings.Format(dtpTo.Value, "MM/dd/yyyy") + " 23:59:59'";
			}
			if (chkModule.Checked)
			{
				text = ((Operators.CompareString(text, "", TextCompare: false) != 0) ? Conversions.ToString(Operators.ConcatenateObject(text + " AND module_code = ", cmbModule.SelectedValue)) : Conversions.ToString(Operators.ConcatenateObject(" module_code = ", cmbModule.SelectedValue)));
			}
			if (chkUser.Checked)
			{
				text = ((Operators.CompareString(text, "", TextCompare: false) != 0) ? Conversions.ToString(Operators.ConcatenateObject(text + " AND employee_code = ", cmbUser.SelectedValue)) : Conversions.ToString(Operators.ConcatenateObject(" employee_code = ", cmbUser.SelectedValue)));
			}
			if (chkCode.Checked)
			{
				text = ((Operators.CompareString(text, "", TextCompare: false) != 0) ? (text + " AND invoice_no = " + txtCode.Text) : (" invoice_no = " + txtCode.Text));
			}
			if (!chkDate.Checked & !chkModule.Checked & !chkUser.Checked & !chkCode.Checked)
			{
				text = "employee_code = 0";
			}
			text2 = "SELECT [date], RTRIM(Module.name) AS module_name, RTRIM(machine) AS machine, RTRIM([User].alias) AS name, CASE process_type WHEN 1 THEN 'Add' WHEN 2 THEN 'Delete' WHEN 3 THEN 'Update' WHEN 4 THEN 'Void' WHEN 5 THEN 'Approve' WHEN 6 THEN 'Reject' WHEN 7 THEN 'Merge' WHEN 8 THEN 'Post' WHEN 9 THEN 'Unpost' WHEN 10 THEN 'Used' WHEN 11 THEN 'Unused' WHEN 12 THEN 'Received' WHEN 13 THEN 'Close' WHEN 14 THEN 'Freezed' WHEN 15 THEN 'Unfreezed' END AS process_type, invoice_no FROM [User] INNER JOIN Monitor ON [User].code = Monitor.employee_code INNER JOIN Module ON Monitor.module_code = Module.code WHERE " + text + " ORDER BY [date], last_name, first_name, middle_name";
			Enabled = false;
			sqlCommand.Connection = sqlConnection;
			sqlConnection.Open();
			sqlCommand.CommandText = text2;
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			blnPass = (sqlDataReader.Read() ? true : false);
			sqlDataReader.Close();
			sqlConnection.Close();
			if (blnPass)
			{
				blnClose = false;
				GridDelete();
				GridFill(text2);
				Enabled = true;
				sqlCommand.Connection = sqlConnection;
				sqlConnection.Open();
				sqlConnection.Close();
			}
			else
			{
				GridDelete();
				GridFill(text2);
				Enabled = true;
			}
		}
	}

	private void frmUTMonitor_Load(object sender, EventArgs e)
	{
		ComboBox o = cmbModule;
		modFunctions.FillGlobalCombo("Module", ref o, "", "", "");
		cmbModule = o;
		o = cmbUser;
		modFunctions.FillGlobalCombo("User", ref o, "", "", "");
		cmbUser = o;
		cmbModule.SelectedIndex = 0;
	}

	private void chkDate_CheckedChanged(object sender, EventArgs e)
	{
		if (chkDate.Checked)
		{
			dtpFrom.Enabled = true;
			dtpTo.Enabled = true;
		}
		else
		{
			dtpFrom.Enabled = false;
			dtpTo.Enabled = false;
		}
		if (chkUser.Checked)
		{
			cmbUser.Enabled = true;
		}
		else
		{
			cmbUser.Enabled = false;
		}
		if (chkModule.Checked)
		{
			cmbModule.Enabled = true;
		}
		else
		{
			cmbModule.Enabled = false;
		}
		if (chkCode.Checked)
		{
			txtCode.Enabled = true;
		}
		else
		{
			txtCode.Enabled = false;
		}
	}
}
