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
public class frmRFTablePagibig2 : frmAUD
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("picLock")]
	private PictureBox _picLock;

	[CompilerGenerated]
	[AccessedThroughProperty("txtER")]
	private ccTextBox _txtER;

	[CompilerGenerated]
	[AccessedThroughProperty("txtEE")]
	private ccTextBox _txtEE;

	[CompilerGenerated]
	[AccessedThroughProperty("grdTable")]
	private DataGridView _grdTable;

	[CompilerGenerated]
	[AccessedThroughProperty("lblER")]
	private Label _lblER;

	[CompilerGenerated]
	[AccessedThroughProperty("lblEE")]
	private Label _lblEE;

	[CompilerGenerated]
	[AccessedThroughProperty("lblTo")]
	private Label _lblTo;

	[CompilerGenerated]
	[AccessedThroughProperty("txtTo")]
	private ccTextBox _txtTo;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFrom")]
	private Label _lblFrom;

	[CompilerGenerated]
	[AccessedThroughProperty("txtFrom")]
	private ccTextBox _txtFrom;

	[CompilerGenerated]
	[AccessedThroughProperty("btnArrowDown")]
	private ccArrowDownButton _btnArrowDown;

	[CompilerGenerated]
	[AccessedThroughProperty("btnArrowUp")]
	private ccArrowUpButton _btnArrowUp;

	[CompilerGenerated]
	[AccessedThroughProperty("lblMaxShareER")]
	private Label _lblMaxShareER;

	[CompilerGenerated]
	[AccessedThroughProperty("lblMaxShareEE")]
	private Label _lblMaxShareEE;

	[CompilerGenerated]
	[AccessedThroughProperty("txtMaxShareEE")]
	private ccTextBox _txtMaxShareEE;

	[CompilerGenerated]
	[AccessedThroughProperty("txtMaxShareER")]
	private ccTextBox _txtMaxShareER;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("grpIncludeComputation")]
	private GroupBox _grpIncludeComputation;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDate")]
	private Label _lblDate;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpDate")]
	private DateTimePicker _dtpDate;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCodeNumber")]
	private Label _lblCodeNumber;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[CompilerGenerated]
	[AccessedThroughProperty("colRefCode")]
	private DataGridViewTextBoxColumn _colRefCode;

	[CompilerGenerated]
	[AccessedThroughProperty("colBracket")]
	private DataGridViewTextBoxColumn _colBracket;

	[CompilerGenerated]
	[AccessedThroughProperty("from_range")]
	private DataGridViewTextBoxColumn _from_range;

	[CompilerGenerated]
	[AccessedThroughProperty("to_range")]
	private DataGridViewTextBoxColumn _to_range;

	[CompilerGenerated]
	[AccessedThroughProperty("colER")]
	private DataGridViewTextBoxColumn _colER;

	[CompilerGenerated]
	[AccessedThroughProperty("colEE")]
	private DataGridViewTextBoxColumn _colEE;

	private SqlDataAdapter myDAGrid;

	private DataSet myDSGrid;

	private bool blnPass;

	private int intBracket;

	private int intInBetweenBracket;

	private decimal decLastFrom;

	private decimal decLastTo;

	private decimal decNextFrom;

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

	internal virtual ccTextBox txtER
	{
		[CompilerGenerated]
		get
		{
			return _txtER;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtER = value;
		}
	}

	internal virtual ccTextBox txtEE
	{
		[CompilerGenerated]
		get
		{
			return _txtEE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtEE = value;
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

	internal virtual Label lblER
	{
		[CompilerGenerated]
		get
		{
			return _lblER;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblER = value;
		}
	}

	internal virtual Label lblEE
	{
		[CompilerGenerated]
		get
		{
			return _lblEE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblEE = value;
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

	internal virtual ccTextBox txtTo
	{
		[CompilerGenerated]
		get
		{
			return _txtTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtTo = value;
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

	internal virtual ccTextBox txtFrom
	{
		[CompilerGenerated]
		get
		{
			return _txtFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtFrom = value;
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

	internal virtual Label lblMaxShareER
	{
		[CompilerGenerated]
		get
		{
			return _lblMaxShareER;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblMaxShareER = value;
		}
	}

	internal virtual Label lblMaxShareEE
	{
		[CompilerGenerated]
		get
		{
			return _lblMaxShareEE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblMaxShareEE = value;
		}
	}

	internal virtual ccTextBox txtMaxShareEE
	{
		[CompilerGenerated]
		get
		{
			return _txtMaxShareEE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtMaxShareEE = value;
		}
	}

	internal virtual ccTextBox txtMaxShareER
	{
		[CompilerGenerated]
		get
		{
			return _txtMaxShareER;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtMaxShareER = value;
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

	internal virtual GroupBox grpIncludeComputation
	{
		[CompilerGenerated]
		get
		{
			return _grpIncludeComputation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpIncludeComputation = value;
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

	internal virtual DataGridViewTextBoxColumn colBracket
	{
		[CompilerGenerated]
		get
		{
			return _colBracket;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colBracket = value;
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

	internal virtual DataGridViewTextBoxColumn to_range
	{
		[CompilerGenerated]
		get
		{
			return _to_range;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_to_range = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colER
	{
		[CompilerGenerated]
		get
		{
			return _colER;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colER = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colEE
	{
		[CompilerGenerated]
		get
		{
			return _colEE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colEE = value;
		}
	}

	public frmRFTablePagibig2()
	{
		Activated += frmRFTableSSS_Activated;
		Load += frmRFTableSSS_Load;
		myDAGrid = new SqlDataAdapter();
		myDSGrid = new DataSet();
		intBracket = 1;
		intInBetweenBracket = 1;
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
		this._txtER = new Payroll_App.ccTextBox();
		this._txtEE = new Payroll_App.ccTextBox();
		this._grdTable = new System.Windows.Forms.DataGridView();
		this._colRefCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colBracket = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._from_range = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._to_range = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colER = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEE = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._lblER = new System.Windows.Forms.Label();
		this._lblEE = new System.Windows.Forms.Label();
		this._lblTo = new System.Windows.Forms.Label();
		this._txtTo = new Payroll_App.ccTextBox();
		this._lblFrom = new System.Windows.Forms.Label();
		this._txtFrom = new Payroll_App.ccTextBox();
		this._btnArrowDown = new Payroll_App.ccArrowDownButton();
		this._btnArrowUp = new Payroll_App.ccArrowUpButton();
		this._lblMaxShareER = new System.Windows.Forms.Label();
		this._lblMaxShareEE = new System.Windows.Forms.Label();
		this._txtMaxShareEE = new Payroll_App.ccTextBox();
		this._txtMaxShareER = new Payroll_App.ccTextBox();
		this._pnlData = new System.Windows.Forms.Panel();
		this._grpIncludeComputation = new System.Windows.Forms.GroupBox();
		this._lblDate = new System.Windows.Forms.Label();
		this._dtpDate = new System.Windows.Forms.DateTimePicker();
		this._lblCodeNumber = new System.Windows.Forms.Label();
		this._lblCode = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this._picLock).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._grdTable).BeginInit();
		this._pnlData.SuspendLayout();
		this._grpIncludeComputation.SuspendLayout();
		base.SuspendLayout();
		this.btnAdd.FlatAppearance.BorderSize = 0;
		this.btnAdd.Location = new System.Drawing.Point(435, 506);
		this.btnAdd.TabIndex = 9;
		this.btnUpdate.FlatAppearance.BorderSize = 0;
		this.btnUpdate.Location = new System.Drawing.Point(435, 506);
		this.btnUpdate.TabIndex = 10;
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(521, 13);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(491, 13);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(473, 25);
		this.btnTitle.Text = "REFERENCE - TABLE - PAGIBIG";
		this.btnDelete.FlatAppearance.BorderSize = 0;
		this.btnDelete.Location = new System.Drawing.Point(12, 506);
		this.btnDelete.TabIndex = 11;
		this.btnF2.FlatAppearance.BorderSize = 0;
		this.btnF2.Location = new System.Drawing.Point(407, 14);
		this.btnF5.FlatAppearance.BorderSize = 0;
		this.btnF5.Location = new System.Drawing.Point(314, 14);
		this._picLock.BackgroundImage = Payroll_App.My.Resources.Resources.Lock;
		this._picLock.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picLock.Location = new System.Drawing.Point(12, 43);
		this._picLock.Name = "picLock";
		this._picLock.Size = new System.Drawing.Size(36, 36);
		this._picLock.TabIndex = 78;
		this._picLock.TabStop = false;
		this._picLock.Visible = false;
		this._txtER.BackColor = System.Drawing.Color.White;
		this._txtER.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtER.ForeColor = System.Drawing.Color.Black;
		this._txtER.Location = new System.Drawing.Point(216, 242);
		this._txtER.MaxLength = 19;
		this._txtER.Name = "txtER";
		this._txtER.Size = new System.Drawing.Size(125, 23);
		this._txtER.TabIndex = 3;
		this._txtER.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtEE.BackColor = System.Drawing.Color.White;
		this._txtEE.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtEE.ForeColor = System.Drawing.Color.Black;
		this._txtEE.Location = new System.Drawing.Point(347, 242);
		this._txtEE.MaxLength = 19;
		this._txtEE.Name = "txtEE";
		this._txtEE.Size = new System.Drawing.Size(125, 23);
		this._txtEE.TabIndex = 4;
		this._txtEE.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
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
		this._grdTable.Columns.AddRange(this._colRefCode, this._colBracket, this._from_range, this._to_range, this._colER, this._colEE);
		this._grdTable.DataMember = "Table_Pagibig_Detail";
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
		this._grdTable.Location = new System.Drawing.Point(12, 271);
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
		this._grdTable.Size = new System.Drawing.Size(503, 229);
		this._grdTable.TabIndex = 5;
		this._grdTable.TabStop = false;
		this._colRefCode.DataPropertyName = "ref_code";
		this._colRefCode.HeaderText = "REF CODE";
		this._colRefCode.Name = "colRefCode";
		this._colRefCode.ReadOnly = true;
		this._colRefCode.Visible = false;
		this._colBracket.DataPropertyName = "bracket";
		this._colBracket.HeaderText = "BRACKET";
		this._colBracket.Name = "colBracket";
		this._colBracket.ReadOnly = true;
		this._colBracket.Visible = false;
		this._colBracket.Width = 40;
		this._from_range.DataPropertyName = "from_range";
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle6.Format = "N2";
		dataGridViewCellStyle6.NullValue = null;
		this._from_range.DefaultCellStyle = dataGridViewCellStyle6;
		this._from_range.HeaderText = "FROM";
		this._from_range.Name = "from_range";
		this._from_range.ReadOnly = true;
		this._to_range.DataPropertyName = "to_range";
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle7.Format = "N2";
		dataGridViewCellStyle7.NullValue = null;
		this._to_range.DefaultCellStyle = dataGridViewCellStyle7;
		this._to_range.HeaderText = "TO";
		this._to_range.Name = "to_range";
		this._to_range.ReadOnly = true;
		this._colER.DataPropertyName = "employer";
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle8.Format = "N2";
		this._colER.DefaultCellStyle = dataGridViewCellStyle8;
		this._colER.HeaderText = "EMPLOYER SHARE";
		this._colER.Name = "colER";
		this._colER.ReadOnly = true;
		this._colER.Width = 130;
		this._colEE.DataPropertyName = "employee";
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle9.Format = "N2";
		this._colEE.DefaultCellStyle = dataGridViewCellStyle9;
		this._colEE.HeaderText = "EMPLOYEE SHARE";
		this._colEE.Name = "colEE";
		this._colEE.ReadOnly = true;
		this._colEE.Width = 130;
		this._lblER.BackColor = System.Drawing.Color.Transparent;
		this._lblER.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblER.Location = new System.Drawing.Point(216, 224);
		this._lblER.Name = "lblER";
		this._lblER.Size = new System.Drawing.Size(125, 16);
		this._lblER.TabIndex = 95;
		this._lblER.Text = "Employer Share";
		this._lblER.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblEE.BackColor = System.Drawing.Color.Transparent;
		this._lblEE.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEE.Location = new System.Drawing.Point(347, 224);
		this._lblEE.Name = "lblEE";
		this._lblEE.Size = new System.Drawing.Size(125, 16);
		this._lblEE.TabIndex = 96;
		this._lblEE.Text = "Employee Share";
		this._lblEE.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblTo.BackColor = System.Drawing.Color.Transparent;
		this._lblTo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblTo.Location = new System.Drawing.Point(115, 224);
		this._lblTo.Name = "lblTo";
		this._lblTo.Size = new System.Drawing.Size(95, 16);
		this._lblTo.TabIndex = 99;
		this._lblTo.Text = "To";
		this._lblTo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._txtTo.BackColor = System.Drawing.Color.White;
		this._txtTo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtTo.ForeColor = System.Drawing.Color.Black;
		this._txtTo.Location = new System.Drawing.Point(115, 242);
		this._txtTo.MaxLength = 19;
		this._txtTo.Name = "txtTo";
		this._txtTo.Size = new System.Drawing.Size(95, 23);
		this._txtTo.TabIndex = 2;
		this._txtTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblFrom.BackColor = System.Drawing.Color.Transparent;
		this._lblFrom.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFrom.Location = new System.Drawing.Point(12, 224);
		this._lblFrom.Name = "lblFrom";
		this._lblFrom.Size = new System.Drawing.Size(97, 16);
		this._lblFrom.TabIndex = 101;
		this._lblFrom.Text = "From";
		this._lblFrom.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._txtFrom.BackColor = System.Drawing.Color.White;
		this._txtFrom.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtFrom.ForeColor = System.Drawing.Color.Black;
		this._txtFrom.Location = new System.Drawing.Point(12, 242);
		this._txtFrom.MaxLength = 19;
		this._txtFrom.Name = "txtFrom";
		this._txtFrom.Size = new System.Drawing.Size(95, 23);
		this._txtFrom.TabIndex = 1;
		this._txtFrom.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._btnArrowDown.BackgroundImage = Payroll_App.My.Resources.Resources.Arrow_Down;
		this._btnArrowDown.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnArrowDown.FlatAppearance.BorderSize = 0;
		this._btnArrowDown.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnArrowDown.Location = new System.Drawing.Point(521, 379);
		this._btnArrowDown.Name = "btnArrowDown";
		this._btnArrowDown.Size = new System.Drawing.Size(24, 24);
		this._btnArrowDown.TabIndex = 7;
		this._btnArrowDown.UseVisualStyleBackColor = true;
		this._btnArrowUp.BackgroundImage = Payroll_App.My.Resources.Resources.Arrow_Up_Disabled;
		this._btnArrowUp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnArrowUp.Enabled = false;
		this._btnArrowUp.FlatAppearance.BorderSize = 0;
		this._btnArrowUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnArrowUp.Location = new System.Drawing.Point(521, 349);
		this._btnArrowUp.Name = "btnArrowUp";
		this._btnArrowUp.Size = new System.Drawing.Size(24, 24);
		this._btnArrowUp.TabIndex = 6;
		this._btnArrowUp.UseVisualStyleBackColor = true;
		this._lblMaxShareER.AutoSize = true;
		this._lblMaxShareER.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblMaxShareER.ForeColor = System.Drawing.Color.Black;
		this._lblMaxShareER.Location = new System.Drawing.Point(16, 57);
		this._lblMaxShareER.Name = "lblMaxShareER";
		this._lblMaxShareER.Size = new System.Drawing.Size(59, 15);
		this._lblMaxShareER.TabIndex = 109;
		this._lblMaxShareER.Text = "Employer";
		this._lblMaxShareEE.AutoSize = true;
		this._lblMaxShareEE.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblMaxShareEE.ForeColor = System.Drawing.Color.Black;
		this._lblMaxShareEE.Location = new System.Drawing.Point(16, 25);
		this._lblMaxShareEE.Name = "lblMaxShareEE";
		this._lblMaxShareEE.Size = new System.Drawing.Size(61, 15);
		this._lblMaxShareEE.TabIndex = 108;
		this._lblMaxShareEE.Text = "Employee";
		this._txtMaxShareEE.BackColor = System.Drawing.Color.White;
		this._txtMaxShareEE.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtMaxShareEE.ForeColor = System.Drawing.Color.Black;
		this._txtMaxShareEE.Location = new System.Drawing.Point(106, 22);
		this._txtMaxShareEE.MaxLength = 19;
		this._txtMaxShareEE.Name = "txtMaxShareEE";
		this._txtMaxShareEE.Size = new System.Drawing.Size(90, 23);
		this._txtMaxShareEE.TabIndex = 0;
		this._txtMaxShareEE.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtMaxShareER.BackColor = System.Drawing.Color.White;
		this._txtMaxShareER.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtMaxShareER.ForeColor = System.Drawing.Color.Black;
		this._txtMaxShareER.Location = new System.Drawing.Point(106, 54);
		this._txtMaxShareER.MaxLength = 19;
		this._txtMaxShareER.Name = "txtMaxShareER";
		this._txtMaxShareER.Size = new System.Drawing.Size(90, 23);
		this._txtMaxShareER.TabIndex = 1;
		this._txtMaxShareER.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._grpIncludeComputation);
		this._pnlData.Controls.Add(this._lblDate);
		this._pnlData.Controls.Add(this._dtpDate);
		this._pnlData.Controls.Add(this._lblCodeNumber);
		this._pnlData.Controls.Add(this._lblCode);
		this._pnlData.Location = new System.Drawing.Point(41, 85);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(403, 120);
		this._pnlData.TabIndex = 0;
		this._grpIncludeComputation.Controls.Add(this._txtMaxShareEE);
		this._grpIncludeComputation.Controls.Add(this._lblMaxShareER);
		this._grpIncludeComputation.Controls.Add(this._txtMaxShareER);
		this._grpIncludeComputation.Controls.Add(this._lblMaxShareEE);
		this._grpIncludeComputation.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpIncludeComputation.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpIncludeComputation.Location = new System.Drawing.Point(173, 12);
		this._grpIncludeComputation.Name = "grpIncludeComputation";
		this._grpIncludeComputation.Size = new System.Drawing.Size(210, 94);
		this._grpIncludeComputation.TabIndex = 1;
		this._grpIncludeComputation.TabStop = false;
		this._grpIncludeComputation.Text = "Maximum Share (Php)";
		this._lblDate.AutoSize = true;
		this._lblDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDate.Location = new System.Drawing.Point(16, 72);
		this._lblDate.Name = "lblDate";
		this._lblDate.Size = new System.Drawing.Size(33, 15);
		this._lblDate.TabIndex = 83;
		this._lblDate.Text = "Date";
		this._dtpDate.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDate.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpDate.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpDate.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpDate.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpDate.CustomFormat = "MM/dd/yyyy";
		this._dtpDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpDate.Location = new System.Drawing.Point(64, 66);
		this._dtpDate.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
		this._dtpDate.Name = "dtpDate";
		this._dtpDate.Size = new System.Drawing.Size(90, 23);
		this._dtpDate.TabIndex = 0;
		this._lblCodeNumber.BackColor = System.Drawing.Color.White;
		this._lblCodeNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblCodeNumber.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCodeNumber.Location = new System.Drawing.Point(64, 34);
		this._lblCodeNumber.Name = "lblCodeNumber";
		this._lblCodeNumber.Size = new System.Drawing.Size(90, 23);
		this._lblCodeNumber.TabIndex = 84;
		this._lblCodeNumber.Text = "NEW";
		this._lblCodeNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblCode.AutoSize = true;
		this._lblCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCode.Location = new System.Drawing.Point(14, 37);
		this._lblCode.Name = "lblCode";
		this._lblCode.Size = new System.Drawing.Size(35, 15);
		this._lblCode.TabIndex = 85;
		this._lblCode.Text = "Code";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(561, 548);
		base.Controls.Add(this._pnlData);
		base.Controls.Add(this._btnArrowDown);
		base.Controls.Add(this._btnArrowUp);
		base.Controls.Add(this._lblFrom);
		base.Controls.Add(this._txtFrom);
		base.Controls.Add(this._lblTo);
		base.Controls.Add(this._txtTo);
		base.Controls.Add(this._lblEE);
		base.Controls.Add(this._lblER);
		base.Controls.Add(this._txtER);
		base.Controls.Add(this._picLock);
		base.Controls.Add(this._txtEE);
		base.Controls.Add(this._grdTable);
		base.Name = "frmRFTablePagibig2";
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnF5, 0);
		base.Controls.SetChildIndex(this.btnF2, 0);
		base.Controls.SetChildIndex(this._grdTable, 0);
		base.Controls.SetChildIndex(this.btnUpdate, 0);
		base.Controls.SetChildIndex(this.btnAdd, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this.btnDelete, 0);
		base.Controls.SetChildIndex(this._txtEE, 0);
		base.Controls.SetChildIndex(this._picLock, 0);
		base.Controls.SetChildIndex(this._txtER, 0);
		base.Controls.SetChildIndex(this._lblER, 0);
		base.Controls.SetChildIndex(this._lblEE, 0);
		base.Controls.SetChildIndex(this._txtTo, 0);
		base.Controls.SetChildIndex(this._lblTo, 0);
		base.Controls.SetChildIndex(this._txtFrom, 0);
		base.Controls.SetChildIndex(this._lblFrom, 0);
		base.Controls.SetChildIndex(this._btnArrowUp, 0);
		base.Controls.SetChildIndex(this._btnArrowDown, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		((System.ComponentModel.ISupportInitialize)this._picLock).EndInit();
		((System.ComponentModel.ISupportInitialize)this._grdTable).EndInit();
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		this._grpIncludeComputation.ResumeLayout(false);
		this._grpIncludeComputation.PerformLayout();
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
		txtMaxShareEE.Clear();
		txtMaxShareER.Clear();
		txtFrom.Clear();
		txtTo.Clear();
		txtER.Clear();
		txtEE.Clear();
		txtFrom.Enabled = true;
		txtTo.Enabled = true;
		GridDelete();
		GridFill(0m);
		decLastFrom = 0m;
		decLastTo = 0m;
		decNextFrom = 0m;
		intBracket = 1;
		dtpDate.Focus();
	}

	public override void ModeEnable()
	{
		btnDelete.Enabled = true;
		btnUpdate.Enabled = true;
		txtFrom.Enabled = true;
		txtTo.Enabled = true;
		txtFrom.Clear();
		txtTo.Clear();
		txtER.Clear();
		txtEE.Clear();
	}

	public void GridDelete()
	{
		myDSGrid.Clear();
	}

	public void GridFill(decimal intCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[2];
		myDAGrid = new SqlDataAdapter("SELECT ref_code, bracket, from_range, to_range, employer, employee FROM Table_Pagibig_Detail WHERE ref_code = " + Conversions.ToString(intCodeNumber) + " ORDER BY bracket", selectConnection);
		myDAGrid.Fill(myDSGrid, "Table_Pagibig_Detail");
		array[0] = myDSGrid.Tables[0].Columns["ref_code"];
		array[1] = myDSGrid.Tables[0].Columns["bracket"];
		myDSGrid.Tables[0].PrimaryKey = array;
		grdTable.DataSource = myDSGrid;
		RefreshButton();
	}

	public void GridUpdatePrimaryKey(int intCode)
	{
		checked
		{
			int num = myDSGrid.Tables["Table_Pagibig_Detail"].Rows.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				myDSGrid.Tables["Table_Pagibig_Detail"].Rows[i][0] = intCode;
			}
		}
	}

	public void FillDatabaseRecord(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		string[] array = new string[3] { "INSERT INTO Table_Pagibig_Detail (ref_code, bracket, from_range, to_range, employer, employee) VALUES (@ref_code, @bracket, @from_range, @to_range, @employer, @employee)", "UPDATE Table_Pagibig_Detail SET from_range = @from_range, to_range = @to_range, employer = @employer, employee = @employee WHERE ref_code = @ref_code AND bracket = @bracket", "DELETE Table_Pagibig_Detail WHERE ref_code = @ref_code AND bracket = @bracket" };
		int num = 0;
		do
		{
			SqlCommand sqlCommand = new SqlCommand(array[num], myConnection, mySQLTransaction);
			sqlCommand.Parameters.Add("@ref_code", SqlDbType.Int, 4, "ref_code");
			sqlCommand.Parameters.Add("@bracket", SqlDbType.Int, 4, "bracket");
			sqlCommand.Parameters.Add("@from_range", SqlDbType.Money, 8, "from_range");
			sqlCommand.Parameters.Add("@to_range", SqlDbType.Money, 8, "to_range");
			sqlCommand.Parameters.Add("@employer", SqlDbType.Money, 8, "employer");
			sqlCommand.Parameters.Add("@employee", SqlDbType.Money, 8, "employee");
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
			myDAGrid.Update(myDSGrid.GetChanges(), "Table_Pagibig_Detail");
		}
	}

	public void RecordIn()
	{
		object[] array = new object[2];
		blnPass = true;
		DataTable dataTable = myDSGrid.Tables["Table_Pagibig_Detail"];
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
		if (txtTo.Enabled)
		{
			array[1] = intBracket;
		}
		else
		{
			array[1] = intInBetweenBracket;
		}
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
		if (txtTo.Enabled)
		{
			dataRow["bracket"] = intBracket;
		}
		else
		{
			dataRow["bracket"] = intInBetweenBracket;
		}
		dataRow["from_range"] = txtFrom.Text.Trim();
		dataRow["to_range"] = txtTo.Text.Trim();
		dataRow["employer"] = txtER.Text.Trim();
		dataRow["employee"] = txtEE.Text.Trim();
		dataTable.Rows.Add(dataRow);
		checked
		{
			if (txtFrom.Enabled & txtTo.Enabled)
			{
				intBracket++;
				decLastFrom = Conversions.ToDecimal(txtFrom.Text.Trim());
				decLastTo = Conversions.ToDecimal(txtTo.Text.Trim());
				decNextFrom = new decimal(Convert.ToDouble(Conversions.ToDecimal(txtTo.Text.Trim())) + 0.01);
				txtFrom.Text = Strings.Format(decNextFrom, "#,###.##");
				txtFrom.Enabled = false;
			}
			else if (!txtFrom.Enabled & txtTo.Enabled)
			{
				intBracket++;
				decLastFrom = Conversions.ToDecimal(txtFrom.Text.Trim());
				decLastTo = Conversions.ToDecimal(txtTo.Text.Trim());
				decNextFrom = new decimal(Convert.ToDouble(Conversions.ToDecimal(txtTo.Text.Trim())) + 0.01);
				txtFrom.Text = Strings.Format(decNextFrom, "#,###.##");
			}
			else if (!txtFrom.Enabled & !txtTo.Enabled)
			{
				txtFrom.Text = Strings.Format(decNextFrom, "#,###.##");
				txtTo.Enabled = true;
			}
			txtTo.Clear();
			txtER.Clear();
			txtEE.Clear();
			RefreshButton();
			txtTo.Focus();
		}
	}

	private void RecordOut()
	{
		object[] array = new object[2];
		DataTable dataTable = myDSGrid.Tables["Table_Pagibig_Detail"];
		array[0] = RuntimeHelpers.GetObjectValue(grdTable[0, grdTable.CurrentCell.RowIndex].Value);
		array[1] = RuntimeHelpers.GetObjectValue(grdTable[1, grdTable.CurrentCell.RowIndex].Value);
		intInBetweenBracket = Conversions.ToInteger(grdTable[1, grdTable.CurrentCell.RowIndex].Value);
		txtFrom.Text = Strings.Format(RuntimeHelpers.GetObjectValue(grdTable[2, grdTable.CurrentCell.RowIndex].Value), "#,###.##");
		txtTo.Text = Strings.Format(RuntimeHelpers.GetObjectValue(grdTable[3, grdTable.CurrentCell.RowIndex].Value), "#,###.##");
		txtER.Text = Strings.Format(RuntimeHelpers.GetObjectValue(grdTable[4, grdTable.CurrentCell.RowIndex].Value), "#,###.##");
		txtEE.Text = Strings.Format(RuntimeHelpers.GetObjectValue(grdTable[5, grdTable.CurrentCell.RowIndex].Value), "#,###.##");
		dataTable.Rows.Find(array)?.Delete();
		RefreshButton();
		checked
		{
			if (intInBetweenBracket != intBracket - 1)
			{
				txtTo.Enabled = false;
				btnArrowUp.Enabled = false;
			}
			else
			{
				intBracket--;
				if (intBracket == 1)
				{
					decLastFrom = 0m;
					decLastTo = 0m;
					txtFrom.Enabled = true;
				}
				else
				{
					decLastTo = new decimal(Convert.ToDouble(decLastFrom) - 0.01);
					decNextFrom = decLastFrom;
					int num = grdTable.Rows.Count - 1;
					for (int i = 0; i <= num; i++)
					{
						if (Operators.ConditionalCompareObjectEqual(grdTable[1, i].Value, intBracket, TextCompare: false))
						{
							decLastFrom = Conversions.ToDecimal(grdTable[2, i].Value);
						}
					}
				}
			}
			txtTo.Focus();
		}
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
		grdTable.Sort(grdTable.Columns[1], ListSortDirection.Ascending);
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
		sqlCommand.CommandText = "SELECT * FROM Table_Pagibig WHERE [date] = '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "'";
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
			sqlCommand.CommandText = "INSERT INTO Table_Pagibig ([date], first_max, first_percent_er, first_percent_ee, second_max, percent_er, percent_ee, max_share, max_share_ee) VALUES (@date, @first_max, @first_percent_er, @first_percent_ee, @second_max, @percent_er, @percent_ee, @max_share, @max_share_ee); SELECT SCOPE_IDENTITY()";
			sqlCommand.Parameters.AddWithValue("@date", Strings.Format(dtpDate.Value, "MM/dd/yyyy"));
			sqlCommand.Parameters.AddWithValue("@first_max", 0);
			sqlCommand.Parameters.AddWithValue("@first_percent_er", 0);
			sqlCommand.Parameters.AddWithValue("@first_percent_ee", 0);
			sqlCommand.Parameters.AddWithValue("@second_max", 0);
			sqlCommand.Parameters.AddWithValue("@percent_er", 0);
			sqlCommand.Parameters.AddWithValue("@percent_ee", 0);
			sqlCommand.Parameters.AddWithValue("@max_share", txtMaxShareER.Text);
			sqlCommand.Parameters.AddWithValue("@max_share_ee", txtMaxShareEE.Text);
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
			txtTo.Focus();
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
			sqlCommand.CommandText = "DELETE FROM Table_Pagibig_Detail WHERE ref_code = @code";
			sqlCommand.ExecuteNonQuery();
			sqlCommand.CommandText = "DELETE FROM Table_Pagibig WHERE code = @code";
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
		sqlCommand.CommandText = "SELECT * FROM Table_Pagibig WHERE code <> " + lblCodeNumber.Text.Trim() + " AND [date] = '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "'";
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
			sqlCommand.CommandText = "UPDATE Table_Pagibig SET [date] = @date, max_share = @max_share, max_share_ee = @max_share_ee WHERE code = @code";
			sqlCommand.Parameters.AddWithValue("@code", lblCodeNumber.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@date", Strings.Format(dtpDate.Value, "MM/dd/yyyy"));
			sqlCommand.Parameters.AddWithValue("@max_share", txtMaxShareER.Text);
			sqlCommand.Parameters.AddWithValue("@max_share_ee", txtMaxShareEE.Text);
			sqlCommand.ExecuteNonQuery();
			FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
			modFunctions.AddProcess(strAccessForm, 3, Conversions.ToDecimal(lblCodeNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myDSGrid.AcceptChanges();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneUpdateInfo();
			txtTo.Focus();
		}
	}

	private void ValidateData()
	{
		txtMaxShareER.Text = Strings.Replace(txtMaxShareER.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtMaxShareEE.Text = Strings.Replace(txtMaxShareEE.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		string strFieldName = lblMaxShareEE.Text;
		ref bool reference = ref blnPass;
		TextBox o = txtMaxShareEE;
		modValidation.NotNumberZeroOK(strFieldName, ref reference, ref o, blnRequired: true, blnFraction: true);
		txtMaxShareEE = (ccTextBox)o;
		string strFieldName2 = lblMaxShareER.Text;
		ref bool reference2 = ref blnPass;
		o = txtMaxShareER;
		modValidation.NotNumberZeroOK(strFieldName2, ref reference2, ref o, blnRequired: true, blnFraction: true);
		txtMaxShareER = (ccTextBox)o;
		if (!txtTo.Enabled)
		{
			modMessages.RangeReturnError("PAGIBIG");
			blnPass = false;
			txtER.Focus();
		}
		if (grdTable.RowCount == 0)
		{
			modMessages.BlankItemError("TABLE");
			blnPass = false;
			txtFrom.Focus();
		}
		if (modFunctions.DeterminePost(dtpDate.Value))
		{
			modMessages.PostError(Conversions.ToDate(Strings.Format(dtpDate.Value, "MM/dd/yyyy")));
			blnPass = false;
		}
	}

	private void ValidateDetail()
	{
		txtFrom.Text = Strings.Replace(txtFrom.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtTo.Text = Strings.Replace(txtTo.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtER.Text = Strings.Replace(txtER.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtEE.Text = Strings.Replace(txtEE.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		string strFieldName = lblFrom.Text;
		ref bool reference = ref blnPass;
		TextBox o = txtFrom;
		modValidation.NotNumber(strFieldName, ref reference, ref o, blnRequired: true);
		txtFrom = (ccTextBox)o;
		string strFieldName2 = lblTo.Text;
		ref bool reference2 = ref blnPass;
		o = txtTo;
		modValidation.NotNumber(strFieldName2, ref reference2, ref o, blnRequired: true);
		txtTo = (ccTextBox)o;
		string strFieldName3 = lblER.Text;
		ref bool reference3 = ref blnPass;
		o = txtER;
		modValidation.NotPercent(strFieldName3, ref reference3, ref o, blnRequired: true, blnFraction: true);
		txtER = (ccTextBox)o;
		string strFieldName4 = lblEE.Text;
		ref bool reference4 = ref blnPass;
		o = txtEE;
		modValidation.NotPercent(strFieldName4, ref reference4, ref o, blnRequired: true, blnFraction: true);
		txtEE = (ccTextBox)o;
		if (blnPass && txtTo.Enabled && decimal.Compare(Conversions.ToDecimal(txtTo.Text.Trim()), Conversions.ToDecimal(txtFrom.Text.Trim())) < 0)
		{
			modMessages.GreaterError(lblTo.Text, lblFrom.Text);
			blnPass = false;
			txtTo.Focus();
		}
	}

	private void btnArrowDown_Click(object sender, EventArgs e)
	{
		RecordIn();
	}

	private void btnArrowUp_Click(object sender, EventArgs e)
	{
		RecordOut();
	}

	private void frmRFTableSSS_Activated(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		if (Operators.CompareString(modVariable.strShareSearchCodeNumber, "", TextCompare: false) != 0)
		{
			ModeEdit();
			ModeEnable();
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandText = "SELECT * FROM Table_Pagibig WHERE code = " + modVariable.strShareSearchCodeNumber;
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				lblCodeNumber.Text = Conversions.ToString(sqlDataReader.GetValue(0));
				dtpDate.Value = Conversions.ToDate(Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(1)), "MM/dd/yyyy"));
				txtMaxShareER.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(8)), "#,##0.00");
				txtMaxShareEE.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(9)), "#,##0.00");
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
			sqlConnection.Open();
			sqlCommand.CommandText = "SELECT TOP 2 bracket, from_range, to_range FROM Table_Pagibig_Detail WHERE ref_code = " + modVariable.strShareSearchCodeNumber + " ORDER BY bracket DESC";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				intBracket = Conversions.ToInteger(Operators.AddObject(sqlDataReader.GetValue(0), 1));
				decNextFrom = Conversions.ToDecimal(Operators.AddObject(sqlDataReader.GetValue(2), 0.01));
				if (sqlDataReader.Read())
				{
					decLastFrom = Conversions.ToDecimal(sqlDataReader.GetValue(1));
					decLastTo = Conversions.ToDecimal(sqlDataReader.GetValue(2));
				}
				else
				{
					decLastFrom = 0m;
					decLastTo = 0m;
				}
				txtFrom.Enabled = false;
				txtFrom.Text = Strings.Format(decNextFrom, "#,###.##");
			}
			else
			{
				intBracket = 1;
				txtFrom.Enabled = true;
				txtTo.Enabled = true;
				decLastFrom = 0m;
				decLastTo = 0m;
				decNextFrom = 0m;
			}
			sqlDataReader.Close();
			sqlConnection.Close();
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
			txtTo.Focus();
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
		txtFrom.lblAssign = lblFrom;
		txtTo.lblAssign = lblFrom;
		txtER.lblAssign = lblER;
		txtEE.lblAssign = lblEE;
		GridFill(0m);
		dtpDate.Value = DateAndTime.Now;
	}
}
