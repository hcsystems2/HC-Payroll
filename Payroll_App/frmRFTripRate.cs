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
public class frmRFTripRate : frmAUD
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDriverTrip")]
	private Label _lblDriverTrip;

	[CompilerGenerated]
	[AccessedThroughProperty("txtDriverTrip")]
	private TextBox _txtDriverTrip;

	[CompilerGenerated]
	[AccessedThroughProperty("lblHelperTrip")]
	private Label _lblHelperTrip;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDate")]
	private Label _lblDate;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpDate")]
	private DateTimePicker _dtpDate;

	[CompilerGenerated]
	[AccessedThroughProperty("txtHelperTrip")]
	private TextBox _txtHelperTrip;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCodeNumber")]
	private Label _lblCodeNumber;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[CompilerGenerated]
	[AccessedThroughProperty("grdTable")]
	private DataGridView _grdTable;

	[CompilerGenerated]
	[AccessedThroughProperty("txtDriverPickUp")]
	private TextBox _txtDriverPickUp;

	[CompilerGenerated]
	[AccessedThroughProperty("txtHelperPickUp")]
	private TextBox _txtHelperPickUp;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDriverPickUp")]
	private Label _lblDriverPickUp;

	[CompilerGenerated]
	[AccessedThroughProperty("lblHelperPickUp")]
	private Label _lblHelperPickUp;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbDestination")]
	private ComboBox _cmbDestination;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDestination")]
	private Label _lblDestination;

	[CompilerGenerated]
	[AccessedThroughProperty("btnArrowDown")]
	private ccArrowDownButton _btnArrowDown;

	[CompilerGenerated]
	[AccessedThroughProperty("btnArrowUp")]
	private ccArrowUpButton _btnArrowUp;

	[CompilerGenerated]
	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[CompilerGenerated]
	[AccessedThroughProperty("txtName")]
	private TextBox _txtName;

	[CompilerGenerated]
	[AccessedThroughProperty("picLock")]
	private PictureBox _picLock;

	[CompilerGenerated]
	[AccessedThroughProperty("colTripCode")]
	private DataGridViewTextBoxColumn _colTripCode;

	[CompilerGenerated]
	[AccessedThroughProperty("colDestinationCode")]
	private DataGridViewTextBoxColumn _colDestinationCode;

	[CompilerGenerated]
	[AccessedThroughProperty("colDestination")]
	private DataGridViewTextBoxColumn _colDestination;

	[CompilerGenerated]
	[AccessedThroughProperty("txtGhostRate")]
	private TextBox _txtGhostRate;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAlias")]
	private Label _lblAlias;

	[CompilerGenerated]
	[AccessedThroughProperty("txtAlias")]
	private TextBox _txtAlias;

	[CompilerGenerated]
	[AccessedThroughProperty("lblTIN")]
	private Label _lblTIN;

	private Collection arrRate;

	private SqlDataAdapter myDAGrid;

	private DataSet myDSGrid;

	private bool blnPass;

	private decimal decNextFrom;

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

	internal virtual Label lblDriverTrip
	{
		[CompilerGenerated]
		get
		{
			return _lblDriverTrip;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDriverTrip = value;
		}
	}

	internal virtual TextBox txtDriverTrip
	{
		[CompilerGenerated]
		get
		{
			return _txtDriverTrip;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtDriverTrip = value;
		}
	}

	internal virtual Label lblHelperTrip
	{
		[CompilerGenerated]
		get
		{
			return _lblHelperTrip;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblHelperTrip = value;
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

	internal virtual TextBox txtHelperTrip
	{
		[CompilerGenerated]
		get
		{
			return _txtHelperTrip;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtHelperTrip = value;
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

	internal virtual TextBox txtDriverPickUp
	{
		[CompilerGenerated]
		get
		{
			return _txtDriverPickUp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtDriverPickUp = value;
		}
	}

	internal virtual TextBox txtHelperPickUp
	{
		[CompilerGenerated]
		get
		{
			return _txtHelperPickUp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtHelperPickUp = value;
		}
	}

	internal virtual Label lblDriverPickUp
	{
		[CompilerGenerated]
		get
		{
			return _lblDriverPickUp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDriverPickUp = value;
		}
	}

	internal virtual Label lblHelperPickUp
	{
		[CompilerGenerated]
		get
		{
			return _lblHelperPickUp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblHelperPickUp = value;
		}
	}

	internal virtual ComboBox cmbDestination
	{
		[CompilerGenerated]
		get
		{
			return _cmbDestination;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbDestination = value;
		}
	}

	internal virtual Label lblDestination
	{
		[CompilerGenerated]
		get
		{
			return _lblDestination;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDestination = value;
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

	internal virtual Label lblName
	{
		[CompilerGenerated]
		get
		{
			return _lblName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblName = value;
		}
	}

	internal virtual TextBox txtName
	{
		[CompilerGenerated]
		get
		{
			return _txtName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtName = value;
		}
	}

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

	internal virtual DataGridViewTextBoxColumn colTripCode
	{
		[CompilerGenerated]
		get
		{
			return _colTripCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colTripCode = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colDestinationCode
	{
		[CompilerGenerated]
		get
		{
			return _colDestinationCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colDestinationCode = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colDestination
	{
		[CompilerGenerated]
		get
		{
			return _colDestination;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colDestination = value;
		}
	}

	internal virtual TextBox txtGhostRate
	{
		[CompilerGenerated]
		get
		{
			return _txtGhostRate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtGhostRate = value;
		}
	}

	internal virtual Label lblAlias
	{
		[CompilerGenerated]
		get
		{
			return _lblAlias;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAlias = value;
		}
	}

	internal virtual TextBox txtAlias
	{
		[CompilerGenerated]
		get
		{
			return _txtAlias;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtAlias = value;
		}
	}

	internal virtual Label lblTIN
	{
		[CompilerGenerated]
		get
		{
			return _lblTIN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblTIN = value;
		}
	}

	public frmRFTripRate()
	{
		Activated += frmRFTripTypeRate_Activated;
		Load += frmRFTableSSS_Load;
		arrRate = new Collection();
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
		this._pnlData = new System.Windows.Forms.Panel();
		this._lblAlias = new System.Windows.Forms.Label();
		this._txtAlias = new System.Windows.Forms.TextBox();
		this._txtGhostRate = new System.Windows.Forms.TextBox();
		this._lblName = new System.Windows.Forms.Label();
		this._txtName = new System.Windows.Forms.TextBox();
		this._txtDriverPickUp = new System.Windows.Forms.TextBox();
		this._txtHelperPickUp = new System.Windows.Forms.TextBox();
		this._lblDriverPickUp = new System.Windows.Forms.Label();
		this._lblHelperPickUp = new System.Windows.Forms.Label();
		this._lblDriverTrip = new System.Windows.Forms.Label();
		this._txtDriverTrip = new System.Windows.Forms.TextBox();
		this._lblHelperTrip = new System.Windows.Forms.Label();
		this._lblDate = new System.Windows.Forms.Label();
		this._dtpDate = new System.Windows.Forms.DateTimePicker();
		this._txtHelperTrip = new System.Windows.Forms.TextBox();
		this._lblCodeNumber = new System.Windows.Forms.Label();
		this._lblCode = new System.Windows.Forms.Label();
		this._grdTable = new System.Windows.Forms.DataGridView();
		this._colTripCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colDestinationCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colDestination = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._cmbDestination = new System.Windows.Forms.ComboBox();
		this._lblDestination = new System.Windows.Forms.Label();
		this._btnArrowDown = new Payroll_App.ccArrowDownButton();
		this._btnArrowUp = new Payroll_App.ccArrowUpButton();
		this._picLock = new System.Windows.Forms.PictureBox();
		this._lblTIN = new System.Windows.Forms.Label();
		this._pnlData.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._grdTable).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._picLock).BeginInit();
		base.SuspendLayout();
		this.btnAdd.FlatAppearance.BorderSize = 0;
		this.btnAdd.Location = new System.Drawing.Point(297, 341);
		this.btnAdd.TabIndex = 5;
		this.btnUpdate.FlatAppearance.BorderSize = 0;
		this.btnUpdate.Location = new System.Drawing.Point(297, 341);
		this.btnUpdate.TabIndex = 6;
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(675, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(645, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(627, 25);
		this.btnDelete.FlatAppearance.BorderSize = 0;
		this.btnDelete.Location = new System.Drawing.Point(26, 341);
		this.btnDelete.TabIndex = 7;
		this.btnF2.FlatAppearance.BorderSize = 0;
		this.btnF2.Location = new System.Drawing.Point(560, 13);
		this.btnF5.FlatAppearance.BorderSize = 0;
		this.btnF5.Location = new System.Drawing.Point(467, 13);
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._lblAlias);
		this._pnlData.Controls.Add(this._txtAlias);
		this._pnlData.Controls.Add(this._txtGhostRate);
		this._pnlData.Controls.Add(this._lblName);
		this._pnlData.Controls.Add(this._txtName);
		this._pnlData.Controls.Add(this._txtDriverPickUp);
		this._pnlData.Controls.Add(this._txtHelperPickUp);
		this._pnlData.Controls.Add(this._lblDriverPickUp);
		this._pnlData.Controls.Add(this._lblHelperPickUp);
		this._pnlData.Controls.Add(this._lblDriverTrip);
		this._pnlData.Controls.Add(this._txtDriverTrip);
		this._pnlData.Controls.Add(this._lblHelperTrip);
		this._pnlData.Controls.Add(this._lblDate);
		this._pnlData.Controls.Add(this._dtpDate);
		this._pnlData.Controls.Add(this._txtHelperTrip);
		this._pnlData.Controls.Add(this._lblCodeNumber);
		this._pnlData.Controls.Add(this._lblCode);
		this._pnlData.Location = new System.Drawing.Point(26, 56);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(351, 279);
		this._pnlData.TabIndex = 0;
		this._lblAlias.AutoSize = true;
		this._lblAlias.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAlias.Location = new System.Drawing.Point(16, 112);
		this._lblAlias.Name = "lblAlias";
		this._lblAlias.Size = new System.Drawing.Size(99, 15);
		this._lblAlias.TabIndex = 134;
		this._lblAlias.Text = "Alias (On Payslip)";
		this._txtAlias.BackColor = System.Drawing.Color.White;
		this._txtAlias.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtAlias.ForeColor = System.Drawing.Color.Black;
		this._txtAlias.Location = new System.Drawing.Point(139, 108);
		this._txtAlias.MaxLength = 30;
		this._txtAlias.Name = "txtAlias";
		this._txtAlias.Size = new System.Drawing.Size(193, 23);
		this._txtAlias.TabIndex = 2;
		this._txtGhostRate.BackColor = System.Drawing.Color.White;
		this._txtGhostRate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtGhostRate.ForeColor = System.Drawing.Color.Black;
		this._txtGhostRate.Location = new System.Drawing.Point(238, 140);
		this._txtGhostRate.MaxLength = 19;
		this._txtGhostRate.Name = "txtGhostRate";
		this._txtGhostRate.Size = new System.Drawing.Size(60, 23);
		this._txtGhostRate.TabIndex = 132;
		this._txtGhostRate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtGhostRate.Visible = false;
		this._lblName.AutoSize = true;
		this._lblName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblName.Location = new System.Drawing.Point(16, 79);
		this._lblName.Name = "lblName";
		this._lblName.Size = new System.Drawing.Size(40, 15);
		this._lblName.TabIndex = 131;
		this._lblName.Text = "Name";
		this._txtName.BackColor = System.Drawing.Color.White;
		this._txtName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtName.ForeColor = System.Drawing.Color.Black;
		this._txtName.Location = new System.Drawing.Point(139, 76);
		this._txtName.MaxLength = 30;
		this._txtName.Name = "txtName";
		this._txtName.Size = new System.Drawing.Size(193, 23);
		this._txtName.TabIndex = 1;
		this._txtDriverPickUp.BackColor = System.Drawing.Color.White;
		this._txtDriverPickUp.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtDriverPickUp.ForeColor = System.Drawing.Color.Black;
		this._txtDriverPickUp.Location = new System.Drawing.Point(139, 208);
		this._txtDriverPickUp.MaxLength = 19;
		this._txtDriverPickUp.Name = "txtDriverPickUp";
		this._txtDriverPickUp.Size = new System.Drawing.Size(60, 23);
		this._txtDriverPickUp.TabIndex = 5;
		this._txtDriverPickUp.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtHelperPickUp.BackColor = System.Drawing.Color.White;
		this._txtHelperPickUp.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtHelperPickUp.ForeColor = System.Drawing.Color.Black;
		this._txtHelperPickUp.Location = new System.Drawing.Point(139, 240);
		this._txtHelperPickUp.MaxLength = 19;
		this._txtHelperPickUp.Name = "txtHelperPickUp";
		this._txtHelperPickUp.Size = new System.Drawing.Size(60, 23);
		this._txtHelperPickUp.TabIndex = 6;
		this._txtHelperPickUp.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblDriverPickUp.AutoSize = true;
		this._lblDriverPickUp.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDriverPickUp.Location = new System.Drawing.Point(16, 211);
		this._lblDriverPickUp.Name = "lblDriverPickUp";
		this._lblDriverPickUp.Size = new System.Drawing.Size(111, 15);
		this._lblDriverPickUp.TabIndex = 127;
		this._lblDriverPickUp.Text = "Driver Pick Up Rate";
		this._lblHelperPickUp.AutoSize = true;
		this._lblHelperPickUp.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblHelperPickUp.Location = new System.Drawing.Point(16, 245);
		this._lblHelperPickUp.Name = "lblHelperPickUp";
		this._lblHelperPickUp.Size = new System.Drawing.Size(114, 15);
		this._lblHelperPickUp.TabIndex = 126;
		this._lblHelperPickUp.Text = "Helper Pick Up Rate";
		this._lblDriverTrip.AutoSize = true;
		this._lblDriverTrip.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDriverTrip.Location = new System.Drawing.Point(16, 143);
		this._lblDriverTrip.Name = "lblDriverTrip";
		this._lblDriverTrip.Size = new System.Drawing.Size(92, 15);
		this._lblDriverTrip.TabIndex = 125;
		this._lblDriverTrip.Text = "Driver Trip Rate";
		this._txtDriverTrip.BackColor = System.Drawing.Color.White;
		this._txtDriverTrip.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtDriverTrip.ForeColor = System.Drawing.Color.Black;
		this._txtDriverTrip.Location = new System.Drawing.Point(139, 140);
		this._txtDriverTrip.MaxLength = 19;
		this._txtDriverTrip.Name = "txtDriverTrip";
		this._txtDriverTrip.Size = new System.Drawing.Size(60, 23);
		this._txtDriverTrip.TabIndex = 3;
		this._txtDriverTrip.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblHelperTrip.AutoSize = true;
		this._lblHelperTrip.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblHelperTrip.Location = new System.Drawing.Point(16, 175);
		this._lblHelperTrip.Name = "lblHelperTrip";
		this._lblHelperTrip.Size = new System.Drawing.Size(95, 15);
		this._lblHelperTrip.TabIndex = 88;
		this._lblHelperTrip.Text = "Helper Trip Rate";
		this._lblDate.AutoSize = true;
		this._lblDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDate.Location = new System.Drawing.Point(16, 48);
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
		this._dtpDate.Location = new System.Drawing.Point(139, 44);
		this._dtpDate.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
		this._dtpDate.Name = "dtpDate";
		this._dtpDate.Size = new System.Drawing.Size(90, 23);
		this._dtpDate.TabIndex = 0;
		this._txtHelperTrip.BackColor = System.Drawing.Color.White;
		this._txtHelperTrip.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtHelperTrip.ForeColor = System.Drawing.Color.Black;
		this._txtHelperTrip.Location = new System.Drawing.Point(139, 172);
		this._txtHelperTrip.MaxLength = 19;
		this._txtHelperTrip.Name = "txtHelperTrip";
		this._txtHelperTrip.Size = new System.Drawing.Size(60, 23);
		this._txtHelperTrip.TabIndex = 4;
		this._txtHelperTrip.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblCodeNumber.BackColor = System.Drawing.Color.White;
		this._lblCodeNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblCodeNumber.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCodeNumber.Location = new System.Drawing.Point(139, 12);
		this._lblCodeNumber.Name = "lblCodeNumber";
		this._lblCodeNumber.Size = new System.Drawing.Size(90, 23);
		this._lblCodeNumber.TabIndex = 84;
		this._lblCodeNumber.Text = "NEW";
		this._lblCodeNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblCode.AutoSize = true;
		this._lblCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCode.Location = new System.Drawing.Point(16, 15);
		this._lblCode.Name = "lblCode";
		this._lblCode.Size = new System.Drawing.Size(35, 15);
		this._lblCode.TabIndex = 85;
		this._lblCode.Text = "Code";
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
		this._grdTable.Columns.AddRange(this._colTripCode, this._colDestinationCode, this._colDestination);
		this._grdTable.DataMember = "Trip_Type_Rate_Location";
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
		this._grdTable.Location = new System.Drawing.Point(383, 105);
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
		this._grdTable.Size = new System.Drawing.Size(286, 202);
		this._grdTable.TabIndex = 2;
		this._grdTable.TabStop = false;
		this._colTripCode.DataPropertyName = "ref_code";
		this._colTripCode.HeaderText = "TRIP NO";
		this._colTripCode.Name = "colTripCode";
		this._colTripCode.ReadOnly = true;
		this._colTripCode.Visible = false;
		this._colDestinationCode.DataPropertyName = "destination_code";
		this._colDestinationCode.HeaderText = "CODE";
		this._colDestinationCode.Name = "colDestinationCode";
		this._colDestinationCode.ReadOnly = true;
		this._colDestinationCode.Visible = false;
		this._colDestination.DataPropertyName = "destination_name";
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._colDestination.DefaultCellStyle = dataGridViewCellStyle6;
		this._colDestination.HeaderText = "DESTINATION";
		this._colDestination.Name = "colDestination";
		this._colDestination.ReadOnly = true;
		this._colDestination.Width = 250;
		this._cmbDestination.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbDestination.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbDestination.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbDestination.DisplayMember = "name";
		this._cmbDestination.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbDestination.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbDestination.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbDestination.ForeColor = System.Drawing.Color.Black;
		this._cmbDestination.Location = new System.Drawing.Point(383, 76);
		this._cmbDestination.Name = "cmbDestination";
		this._cmbDestination.Size = new System.Drawing.Size(250, 23);
		this._cmbDestination.TabIndex = 1;
		this._cmbDestination.ValueMember = "code";
		this._lblDestination.BackColor = System.Drawing.Color.Transparent;
		this._lblDestination.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDestination.Location = new System.Drawing.Point(383, 57);
		this._lblDestination.Name = "lblDestination";
		this._lblDestination.Size = new System.Drawing.Size(250, 16);
		this._lblDestination.TabIndex = 108;
		this._lblDestination.Text = "Destination";
		this._lblDestination.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._btnArrowDown.BackgroundImage = Payroll_App.My.Resources.Resources.Arrow_Down;
		this._btnArrowDown.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnArrowDown.FlatAppearance.BorderSize = 0;
		this._btnArrowDown.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnArrowDown.Location = new System.Drawing.Point(675, 196);
		this._btnArrowDown.Name = "btnArrowDown";
		this._btnArrowDown.Size = new System.Drawing.Size(24, 24);
		this._btnArrowDown.TabIndex = 4;
		this._btnArrowDown.UseVisualStyleBackColor = true;
		this._btnArrowUp.BackgroundImage = Payroll_App.My.Resources.Resources.Arrow_Up_Disabled;
		this._btnArrowUp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnArrowUp.Enabled = false;
		this._btnArrowUp.FlatAppearance.BorderSize = 0;
		this._btnArrowUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnArrowUp.Location = new System.Drawing.Point(675, 166);
		this._btnArrowUp.Name = "btnArrowUp";
		this._btnArrowUp.Size = new System.Drawing.Size(24, 24);
		this._btnArrowUp.TabIndex = 3;
		this._btnArrowUp.UseVisualStyleBackColor = true;
		this._picLock.BackgroundImage = Payroll_App.My.Resources.Resources.Lock;
		this._picLock.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picLock.Location = new System.Drawing.Point(663, 43);
		this._picLock.Name = "picLock";
		this._picLock.Size = new System.Drawing.Size(36, 36);
		this._picLock.TabIndex = 109;
		this._picLock.TabStop = false;
		this._picLock.Visible = false;
		this._lblTIN.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._lblTIN.ForeColor = System.Drawing.Color.Black;
		this._lblTIN.Location = new System.Drawing.Point(383, 310);
		this._lblTIN.Name = "lblTIN";
		this._lblTIN.Size = new System.Drawing.Size(286, 32);
		this._lblTIN.TabIndex = 110;
		this._lblTIN.Text = "Note: Trip Rate will display all which has different name. Same Name will reflex the latest";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(714, 380);
		base.Controls.Add(this._lblTIN);
		base.Controls.Add(this._picLock);
		base.Controls.Add(this._btnArrowDown);
		base.Controls.Add(this._btnArrowUp);
		base.Controls.Add(this._cmbDestination);
		base.Controls.Add(this._lblDestination);
		base.Controls.Add(this._grdTable);
		base.Controls.Add(this._pnlData);
		base.Name = "frmRFTripRate";
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnF5, 0);
		base.Controls.SetChildIndex(this.btnF2, 0);
		base.Controls.SetChildIndex(this.btnUpdate, 0);
		base.Controls.SetChildIndex(this.btnAdd, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this.btnDelete, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this._grdTable, 0);
		base.Controls.SetChildIndex(this._lblDestination, 0);
		base.Controls.SetChildIndex(this._cmbDestination, 0);
		base.Controls.SetChildIndex(this._btnArrowUp, 0);
		base.Controls.SetChildIndex(this._btnArrowDown, 0);
		base.Controls.SetChildIndex(this._picLock, 0);
		base.Controls.SetChildIndex(this._lblTIN, 0);
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._grdTable).EndInit();
		((System.ComponentModel.ISupportInitialize)this._picLock).EndInit();
		base.ResumeLayout(false);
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
		txtName.Clear();
		txtAlias.Clear();
		int num = 2;
		do
		{
			NewLateBinding.LateCall(arrRate[num], null, "Clear", new object[0], null, null, null, IgnoreReturn: true);
			num = checked(num + 1);
		}
		while (num <= 5);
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
		myDAGrid = new SqlDataAdapter("SELECT ref_code, destination_code, RTRIM(Destination.name) AS destination_name FROM Trip_Type_Rate_Location INNER JOIN Destination ON Trip_Type_Rate_Location.destination_code = Destination.code WHERE ref_code = " + Conversions.ToString(intCodeNumber) + " ORDER BY destination_name", selectConnection);
		myDAGrid.Fill(myDSGrid, "Trip_Type_Rate_Location");
		array[0] = myDSGrid.Tables[0].Columns["ref_code"];
		array[1] = myDSGrid.Tables[0].Columns["destination_code"];
		myDSGrid.Tables[0].PrimaryKey = array;
		grdTable.DataSource = myDSGrid;
		RefreshButton();
	}

	public void GridUpdatePrimaryKey(int intCode)
	{
		checked
		{
			int num = myDSGrid.Tables["Trip_Type_Rate_Location"].Rows.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				myDSGrid.Tables["Trip_Type_Rate_Location"].Rows[i][0] = intCode;
			}
		}
	}

	public void FillDatabaseRecord(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		string[] array = new string[3] { "INSERT INTO Trip_Type_Rate_Location (ref_code, destination_code) VALUES (@ref_code, @destination_code)", "UPDATE Trip_Type_Rate_Location SET destination_code = @destination_code WHERE ref_code = @ref_code AND destination_code = @destination_code", "DELETE Trip_Type_Rate_Location WHERE ref_code = @ref_code AND destination_code = @destination_code" };
		int num = 0;
		do
		{
			SqlCommand sqlCommand = new SqlCommand(array[num], myConnection, mySQLTransaction);
			sqlCommand.Parameters.Add("@ref_code", SqlDbType.Int, 4, "ref_code");
			sqlCommand.Parameters.Add("@destination_code", SqlDbType.Int, 4, "destination_code");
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
			myDAGrid.Update(myDSGrid.GetChanges(), "Trip_Type_Rate_Location");
		}
	}

	public void RecordIn()
	{
		object[] array = new object[2];
		blnPass = true;
		DataTable dataTable = myDSGrid.Tables["Trip_Type_Rate_Location"];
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
		array[1] = RuntimeHelpers.GetObjectValue(cmbDestination.SelectedValue);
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
		dataRow["destination_code"] = RuntimeHelpers.GetObjectValue(cmbDestination.SelectedValue);
		dataRow["destination_name"] = cmbDestination.Text.Trim();
		dataTable.Rows.Add(dataRow);
		RefreshButton();
		cmbDestination.Focus();
	}

	private void RecordOut()
	{
		object[] array = new object[2];
		DataTable dataTable = myDSGrid.Tables["Trip_Type_Rate_Location"];
		array[0] = RuntimeHelpers.GetObjectValue(grdTable[0, grdTable.CurrentCell.RowIndex].Value);
		array[1] = RuntimeHelpers.GetObjectValue(grdTable[1, grdTable.CurrentCell.RowIndex].Value);
		cmbDestination.SelectedValue = RuntimeHelpers.GetObjectValue(grdTable[1, grdTable.CurrentCell.RowIndex].Value);
		dataTable.Rows.Find(array)?.Delete();
		RefreshButton();
		cmbDestination.Focus();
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
		sqlCommand.CommandText = "SELECT * FROM Trip_Type_Rate WHERE [date] = '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' AND name = '" + txtName.Text.Trim() + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.ExistError("DATE & NAME");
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
			sqlCommand.CommandText = "INSERT INTO Trip_Type_Rate ([date], name, alias) VALUES (@date, @name, @alias); SELECT SCOPE_IDENTITY()";
			sqlCommand.Parameters.AddWithValue("@date", Strings.Format(dtpDate.Value, "MM/dd/yyyy"));
			sqlCommand.Parameters.AddWithValue("@name", txtName.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@alias", txtAlias.Text.Trim());
			lblCodeNumber.Text = Conversions.ToString(sqlCommand.ExecuteScalar());
			int num = 2;
			do
			{
				sqlCommand.CommandText = "INSERT INTO Trip_Type_Rate_Detail (ref_code, trip_type_code, rate_value) VALUES (@ref_code, @trip_type_code, @rate_value)";
				sqlCommand.Parameters.Clear();
				sqlCommand.Parameters.AddWithValue("@ref_code", lblCodeNumber.Text);
				sqlCommand.Parameters.AddWithValue("@trip_type_code", num);
				sqlCommand.Parameters.AddWithValue("@rate_value", RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(arrRate[num], null, "Text", new object[0], null, null, null)));
				sqlCommand.ExecuteNonQuery();
				num = checked(num + 1);
			}
			while (num <= 5);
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
			sqlCommand.CommandText = "DELETE FROM Trip_Type_Rate_Detail WHERE ref_code = @code";
			sqlCommand.ExecuteNonQuery();
			sqlCommand.CommandText = "DELETE FROM Trip_Type_Rate_Location WHERE ref_code = @code";
			sqlCommand.ExecuteNonQuery();
			sqlCommand.CommandText = "DELETE FROM Trip_Type_Rate WHERE code = @code";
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
		sqlCommand.CommandText = "SELECT * FROM Trip_Type_Rate WHERE code <> " + lblCodeNumber.Text.Trim() + " AND ([date] = '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' AND name = '" + txtName.Text.Trim() + "')";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.ExistError("DATE & NAME");
			return;
		}
		sqlDataReader.Close();
		myConnection.Close();
		if (modMessages.UpdateMessage() == 1)
		{
			Enabled = false;
			myConnection.Open();
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.CommandText = "UPDATE Trip_Type_Rate SET [date] = @date, name = @name, alias = @alias WHERE code = @code";
			sqlCommand.Parameters.AddWithValue("@code", lblCodeNumber.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@date", Strings.Format(dtpDate.Value, "MM/dd/yyyy"));
			sqlCommand.Parameters.AddWithValue("@name", txtName.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@alias", txtAlias.Text.Trim());
			sqlCommand.ExecuteNonQuery();
			int num = 2;
			do
			{
				sqlCommand.Parameters.Clear();
				sqlCommand.CommandText = "UPDATE Trip_Type_Rate_Detail SET rate_value = @rate_value WHERE ref_code = @ref_code AND trip_type_code = @trip_type_code";
				sqlCommand.Parameters.AddWithValue("@ref_code", lblCodeNumber.Text.Trim());
				sqlCommand.Parameters.AddWithValue("@trip_type_code", num);
				sqlCommand.Parameters.AddWithValue("@rate_value", RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(arrRate[num], null, "Text", new object[0], null, null, null)));
				sqlCommand.ExecuteNonQuery();
				num = checked(num + 1);
			}
			while (num <= 5);
			FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
			modFunctions.AddProcess(strAccessForm, 3, Conversions.ToDecimal(lblCodeNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myDSGrid.AcceptChanges();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneUpdateInfo();
			cmbDestination.Focus();
		}
	}

	private void ValidateData()
	{
		string[] array = new string[6] { "", "Ghost Rate", "Driver Trip Rate", "Helper Trip Rate", "Driver Pick Up Rate", "Helper Pick Up Rate" };
		txtName.Text = Strings.Replace(txtName.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		string strFieldName = lblName.Text;
		ref bool reference = ref blnPass;
		TextBox o = txtName;
		modValidation.NotBlank(strFieldName, ref reference, ref o);
		txtName = o;
		int num = 2;
		checked
		{
			do
			{
				NewLateBinding.LateSetComplex(arrRate[num], null, "Text", new object[1] { Strings.Replace(Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(arrRate[num], null, "Text", new object[0], null, null, null), null, "Trim", new object[0], null, null, null)), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text) }, null, null, OptimisticSet: false, RValueBase: true);
				num++;
			}
			while (num <= 5);
			int num2 = 2;
			int num3 = default;
			do
			{
				string strFieldName2 = array[num3];
				ref bool reference2 = ref blnPass;
				o = (TextBox)arrRate[num2];
				modValidation.NotFractionalNumber(strFieldName2, ref reference2, ref o, blnRequired: true, blnFraction: true);
				num2++;
			}
			while (num2 <= 5);
			if (grdTable.RowCount == 0)
			{
				modMessages.BlankItemError("DESTINATION");
				blnPass = false;
				cmbDestination.Focus();
			}
			if (modFunctions.DeterminePost(dtpDate.Value))
			{
				modMessages.PostError(Conversions.ToDate(Strings.Format(dtpDate.Value, "MM/dd/yyyy")));
				blnPass = false;
			}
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

	private void frmRFTripTypeRate_Activated(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		if (Operators.CompareString(modVariable.strShareSearchCodeNumber, "", TextCompare: false) != 0)
		{
			ModeEdit();
			ModeEnable();
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandText = "SELECT * FROM Trip_Type_Rate WHERE code = " + modVariable.strShareSearchCodeNumber;
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				lblCodeNumber.Text = Conversions.ToString(sqlDataReader.GetValue(0));
				dtpDate.Value = Conversions.ToDate(Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(1)), "MM/dd/yyyy"));
				txtName.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2)));
				txtAlias.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3)));
			}
			sqlDataReader.Close();
			sqlCommand.CommandText = "SELECT trip_type_code, rate_value FROM Trip_Type_Rate_Detail WHERE ref_code = " + modVariable.strShareSearchCodeNumber;
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				do
				{
					int index = Conversions.ToInteger(sqlDataReader.GetValue(0));
					NewLateBinding.LateSetComplex(arrRate[index], null, "Text", new object[1] { Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(1)), "0.###") }, null, null, OptimisticSet: false, RValueBase: true);
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			string[] array = new string[1] { "Payroll_Trip" };
			string[] array2 = new string[1] { " WHERE trip_code = " + modVariable.strShareSearchCodeNumber };
			int num = 0;
			do
			{
				if (btnDelete.Enabled)
				{
					sqlCommand.CommandText = "SELECT * FROM " + array[num] + array2[num];
					sqlDataReader = sqlCommand.ExecuteReader();
					if (sqlDataReader.Read())
					{
						btnDelete.Enabled = false;
						sqlDataReader.Close();
						break;
					}
					sqlDataReader.Close();
				}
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
			dtpDate.Focus();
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
		arrRate.Add(txtGhostRate);
		arrRate.Add(txtDriverTrip);
		arrRate.Add(txtHelperTrip);
		arrRate.Add(txtDriverPickUp);
		arrRate.Add(txtHelperPickUp);
		ComboBox o = cmbDestination;
		modFunctions.FillGlobalCombo("Destination", ref o, "", "", "");
		cmbDestination = o;
		GridFill(0m);
		dtpDate.Value = DateAndTime.Now;
	}
}
