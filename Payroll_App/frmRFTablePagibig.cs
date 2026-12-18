using System;
using System.ComponentModel;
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
public class frmRFTablePagibig : frmAUD
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("txtER")]
	private ccTextBox _txtER;

	[CompilerGenerated]
	[AccessedThroughProperty("lblEmployer")]
	private Label _lblEmployer;

	[CompilerGenerated]
	[AccessedThroughProperty("txtEE")]
	private ccTextBox _txtEE;

	[CompilerGenerated]
	[AccessedThroughProperty("lblEmployee")]
	private Label _lblEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("txtMaxShareER")]
	private ccTextBox _txtMaxShareER;

	[CompilerGenerated]
	[AccessedThroughProperty("lblMaxShare")]
	private Label _lblMaxShare;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpDate")]
	private DateTimePicker _dtpDate;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDate")]
	private Label _lblDate;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCodeNumber")]
	private Label _lblCodeNumber;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[CompilerGenerated]
	[AccessedThroughProperty("picLock")]
	private PictureBox _picLock;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSecondRange")]
	private Label _lblSecondRange;

	[CompilerGenerated]
	[AccessedThroughProperty("txtSecondMax")]
	private ccTextBox _txtSecondMax;

	[CompilerGenerated]
	[AccessedThroughProperty("lblEmployerFirst")]
	private Label _lblEmployerFirst;

	[CompilerGenerated]
	[AccessedThroughProperty("txtFirstER")]
	private ccTextBox _txtFirstER;

	[CompilerGenerated]
	[AccessedThroughProperty("lblEmployeeFirst")]
	private Label _lblEmployeeFirst;

	[CompilerGenerated]
	[AccessedThroughProperty("txtFirstEE")]
	private ccTextBox _txtFirstEE;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFirstRange")]
	private Label _lblFirstRange;

	[CompilerGenerated]
	[AccessedThroughProperty("txtFirstMax")]
	private ccTextBox _txtFirstMax;

	[CompilerGenerated]
	[AccessedThroughProperty("lblMaxShareER")]
	private Label _lblMaxShareER;

	[CompilerGenerated]
	[AccessedThroughProperty("lblMaxShareEE")]
	private Label _lblMaxShareEE;

	[CompilerGenerated]
	[AccessedThroughProperty("txtMaxShareEE")]
	private ccTextBox _txtMaxShareEE;

	private bool blnPass;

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

	internal virtual Label lblEmployer
	{
		[CompilerGenerated]
		get
		{
			return _lblEmployer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblEmployer = value;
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

	internal virtual Label lblMaxShare
	{
		[CompilerGenerated]
		get
		{
			return _lblMaxShare;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblMaxShare = value;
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

	internal virtual Label lblSecondRange
	{
		[CompilerGenerated]
		get
		{
			return _lblSecondRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblSecondRange = value;
		}
	}

	internal virtual ccTextBox txtSecondMax
	{
		[CompilerGenerated]
		get
		{
			return _txtSecondMax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtSecondMax = value;
		}
	}

	internal virtual Label lblEmployerFirst
	{
		[CompilerGenerated]
		get
		{
			return _lblEmployerFirst;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblEmployerFirst = value;
		}
	}

	internal virtual ccTextBox txtFirstER
	{
		[CompilerGenerated]
		get
		{
			return _txtFirstER;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtFirstER = value;
		}
	}

	internal virtual Label lblEmployeeFirst
	{
		[CompilerGenerated]
		get
		{
			return _lblEmployeeFirst;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblEmployeeFirst = value;
		}
	}

	internal virtual ccTextBox txtFirstEE
	{
		[CompilerGenerated]
		get
		{
			return _txtFirstEE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtFirstEE = value;
		}
	}

	internal virtual Label lblFirstRange
	{
		[CompilerGenerated]
		get
		{
			return _lblFirstRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblFirstRange = value;
		}
	}

	internal virtual ccTextBox txtFirstMax
	{
		[CompilerGenerated]
		get
		{
			return _txtFirstMax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtFirstMax = value;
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

	public frmRFTablePagibig()
	{
		Load += frmRFTableTable_Pagibig_Load;
		Activated += frmRFTablePagibig_Activated;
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
		this._txtER = new Payroll_App.ccTextBox();
		this._lblEmployer = new System.Windows.Forms.Label();
		this._txtEE = new Payroll_App.ccTextBox();
		this._lblEmployee = new System.Windows.Forms.Label();
		this._txtMaxShareER = new Payroll_App.ccTextBox();
		this._lblMaxShare = new System.Windows.Forms.Label();
		this._pnlData = new System.Windows.Forms.Panel();
		this._lblMaxShareER = new System.Windows.Forms.Label();
		this._lblMaxShareEE = new System.Windows.Forms.Label();
		this._txtMaxShareEE = new Payroll_App.ccTextBox();
		this._lblSecondRange = new System.Windows.Forms.Label();
		this._txtSecondMax = new Payroll_App.ccTextBox();
		this._lblEmployerFirst = new System.Windows.Forms.Label();
		this._txtFirstER = new Payroll_App.ccTextBox();
		this._lblEmployeeFirst = new System.Windows.Forms.Label();
		this._txtFirstEE = new Payroll_App.ccTextBox();
		this._lblFirstRange = new System.Windows.Forms.Label();
		this._txtFirstMax = new Payroll_App.ccTextBox();
		this._lblDate = new System.Windows.Forms.Label();
		this._dtpDate = new System.Windows.Forms.DateTimePicker();
		this._lblCodeNumber = new System.Windows.Forms.Label();
		this._lblCode = new System.Windows.Forms.Label();
		this._picLock = new System.Windows.Forms.PictureBox();
		this._pnlData.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._picLock).BeginInit();
		base.SuspendLayout();
		this.btnAdd.FlatAppearance.BorderSize = 0;
		this.btnAdd.Location = new System.Drawing.Point(423, 360);
		this.btnAdd.TabIndex = 1;
		this.btnUpdate.FlatAppearance.BorderSize = 0;
		this.btnUpdate.Location = new System.Drawing.Point(423, 360);
		this.btnUpdate.TabIndex = 2;
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(482, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(452, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(434, 25);
		this.btnTitle.Text = "REFERENCE - TABLE - PAGIBIG";
		this.btnDelete.FlatAppearance.BorderSize = 0;
		this.btnDelete.Location = new System.Drawing.Point(12, 360);
		this.btnDelete.TabIndex = 3;
		this.btnF2.FlatAppearance.BorderSize = 0;
		this.btnF2.Location = new System.Drawing.Point(367, 13);
		this.btnF5.FlatAppearance.BorderSize = 0;
		this.btnF5.Location = new System.Drawing.Point(274, 13);
		this._txtER.BackColor = System.Drawing.Color.White;
		this._txtER.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtER.ForeColor = System.Drawing.Color.Black;
		this._txtER.Location = new System.Drawing.Point(364, 108);
		this._txtER.MaxLength = 5;
		this._txtER.Name = "txtER";
		this._txtER.Size = new System.Drawing.Size(90, 23);
		this._txtER.TabIndex = 5;
		this._txtER.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblEmployer.AutoSize = true;
		this._lblEmployer.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEmployer.Location = new System.Drawing.Point(234, 111);
		this._lblEmployer.Name = "lblEmployer";
		this._lblEmployer.Size = new System.Drawing.Size(113, 15);
		this._lblEmployer.TabIndex = 77;
		this._lblEmployer.Text = "Employer Share (%)";
		this._txtEE.BackColor = System.Drawing.Color.White;
		this._txtEE.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtEE.ForeColor = System.Drawing.Color.Black;
		this._txtEE.Location = new System.Drawing.Point(364, 140);
		this._txtEE.MaxLength = 5;
		this._txtEE.Name = "txtEE";
		this._txtEE.Size = new System.Drawing.Size(90, 23);
		this._txtEE.TabIndex = 6;
		this._txtEE.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblEmployee.AutoSize = true;
		this._lblEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEmployee.Location = new System.Drawing.Point(234, 143);
		this._lblEmployee.Name = "lblEmployee";
		this._lblEmployee.Size = new System.Drawing.Size(115, 15);
		this._lblEmployee.TabIndex = 79;
		this._lblEmployee.Text = "Employee Share (%)";
		this._txtMaxShareER.BackColor = System.Drawing.Color.White;
		this._txtMaxShareER.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtMaxShareER.ForeColor = System.Drawing.Color.Black;
		this._txtMaxShareER.Location = new System.Drawing.Point(134, 230);
		this._txtMaxShareER.MaxLength = 19;
		this._txtMaxShareER.Name = "txtMaxShareER";
		this._txtMaxShareER.Size = new System.Drawing.Size(90, 23);
		this._txtMaxShareER.TabIndex = 8;
		this._txtMaxShareER.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblMaxShare.AutoSize = true;
		this._lblMaxShare.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblMaxShare.Location = new System.Drawing.Point(65, 177);
		this._lblMaxShare.Name = "lblMaxShare";
		this._lblMaxShare.Size = new System.Drawing.Size(128, 15);
		this._lblMaxShare.TabIndex = 81;
		this._lblMaxShare.Text = "Maximum Share (Php)";
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._lblMaxShareER);
		this._pnlData.Controls.Add(this._lblMaxShareEE);
		this._pnlData.Controls.Add(this._txtMaxShareEE);
		this._pnlData.Controls.Add(this._lblSecondRange);
		this._pnlData.Controls.Add(this._txtSecondMax);
		this._pnlData.Controls.Add(this._lblEmployerFirst);
		this._pnlData.Controls.Add(this._txtFirstER);
		this._pnlData.Controls.Add(this._lblEmployeeFirst);
		this._pnlData.Controls.Add(this._txtFirstEE);
		this._pnlData.Controls.Add(this._lblFirstRange);
		this._pnlData.Controls.Add(this._txtFirstMax);
		this._pnlData.Controls.Add(this._lblDate);
		this._pnlData.Controls.Add(this._dtpDate);
		this._pnlData.Controls.Add(this._lblEmployer);
		this._pnlData.Controls.Add(this._txtER);
		this._pnlData.Controls.Add(this._lblEmployee);
		this._pnlData.Controls.Add(this._txtEE);
		this._pnlData.Controls.Add(this._lblMaxShare);
		this._pnlData.Controls.Add(this._txtMaxShareER);
		this._pnlData.Controls.Add(this._lblCodeNumber);
		this._pnlData.Controls.Add(this._lblCode);
		this._pnlData.Location = new System.Drawing.Point(12, 85);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(491, 269);
		this._pnlData.TabIndex = 0;
		this._lblMaxShareER.AutoSize = true;
		this._lblMaxShareER.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblMaxShareER.Location = new System.Drawing.Point(16, 233);
		this._lblMaxShareER.Name = "lblMaxShareER";
		this._lblMaxShareER.Size = new System.Drawing.Size(59, 15);
		this._lblMaxShareER.TabIndex = 97;
		this._lblMaxShareER.Text = "Employer";
		this._lblMaxShareEE.AutoSize = true;
		this._lblMaxShareEE.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblMaxShareEE.Location = new System.Drawing.Point(16, 201);
		this._lblMaxShareEE.Name = "lblMaxShareEE";
		this._lblMaxShareEE.Size = new System.Drawing.Size(61, 15);
		this._lblMaxShareEE.TabIndex = 96;
		this._lblMaxShareEE.Text = "Employee";
		this._txtMaxShareEE.BackColor = System.Drawing.Color.White;
		this._txtMaxShareEE.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtMaxShareEE.ForeColor = System.Drawing.Color.Black;
		this._txtMaxShareEE.Location = new System.Drawing.Point(134, 198);
		this._txtMaxShareEE.MaxLength = 19;
		this._txtMaxShareEE.Name = "txtMaxShareEE";
		this._txtMaxShareEE.Size = new System.Drawing.Size(90, 23);
		this._txtMaxShareEE.TabIndex = 7;
		this._txtMaxShareEE.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblSecondRange.AutoSize = true;
		this._lblSecondRange.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSecondRange.Location = new System.Drawing.Point(234, 79);
		this._lblSecondRange.Name = "lblSecondRange";
		this._lblSecondRange.Size = new System.Drawing.Size(105, 15);
		this._lblSecondRange.TabIndex = 93;
		this._lblSecondRange.Text = "Second Range (<=)";
		this._txtSecondMax.BackColor = System.Drawing.Color.White;
		this._txtSecondMax.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtSecondMax.ForeColor = System.Drawing.Color.Black;
		this._txtSecondMax.Location = new System.Drawing.Point(364, 76);
		this._txtSecondMax.MaxLength = 19;
		this._txtSecondMax.Name = "txtSecondMax";
		this._txtSecondMax.Size = new System.Drawing.Size(90, 23);
		this._txtSecondMax.TabIndex = 4;
		this._txtSecondMax.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblEmployerFirst.AutoSize = true;
		this._lblEmployerFirst.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEmployerFirst.Location = new System.Drawing.Point(16, 112);
		this._lblEmployerFirst.Name = "lblEmployerFirst";
		this._lblEmployerFirst.Size = new System.Drawing.Size(113, 15);
		this._lblEmployerFirst.TabIndex = 90;
		this._lblEmployerFirst.Text = "Employer Share (%)";
		this._txtFirstER.BackColor = System.Drawing.Color.White;
		this._txtFirstER.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtFirstER.ForeColor = System.Drawing.Color.Black;
		this._txtFirstER.Location = new System.Drawing.Point(134, 108);
		this._txtFirstER.MaxLength = 5;
		this._txtFirstER.Name = "txtFirstER";
		this._txtFirstER.Size = new System.Drawing.Size(90, 23);
		this._txtFirstER.TabIndex = 2;
		this._txtFirstER.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblEmployeeFirst.AutoSize = true;
		this._lblEmployeeFirst.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEmployeeFirst.Location = new System.Drawing.Point(16, 144);
		this._lblEmployeeFirst.Name = "lblEmployeeFirst";
		this._lblEmployeeFirst.Size = new System.Drawing.Size(115, 15);
		this._lblEmployeeFirst.TabIndex = 91;
		this._lblEmployeeFirst.Text = "Employee Share (%)";
		this._txtFirstEE.BackColor = System.Drawing.Color.White;
		this._txtFirstEE.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtFirstEE.ForeColor = System.Drawing.Color.Black;
		this._txtFirstEE.Location = new System.Drawing.Point(134, 140);
		this._txtFirstEE.MaxLength = 5;
		this._txtFirstEE.Name = "txtFirstEE";
		this._txtFirstEE.Size = new System.Drawing.Size(90, 23);
		this._txtFirstEE.TabIndex = 3;
		this._txtFirstEE.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblFirstRange.AutoSize = true;
		this._lblFirstRange.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFirstRange.Location = new System.Drawing.Point(16, 79);
		this._lblFirstRange.Name = "lblFirstRange";
		this._lblFirstRange.Size = new System.Drawing.Size(90, 15);
		this._lblFirstRange.TabIndex = 87;
		this._lblFirstRange.Text = "First Range (<=)";
		this._txtFirstMax.BackColor = System.Drawing.Color.White;
		this._txtFirstMax.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtFirstMax.ForeColor = System.Drawing.Color.Black;
		this._txtFirstMax.Location = new System.Drawing.Point(134, 76);
		this._txtFirstMax.MaxLength = 19;
		this._txtFirstMax.Name = "txtFirstMax";
		this._txtFirstMax.Size = new System.Drawing.Size(90, 23);
		this._txtFirstMax.TabIndex = 1;
		this._txtFirstMax.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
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
		this._dtpDate.Location = new System.Drawing.Point(134, 44);
		this._dtpDate.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
		this._dtpDate.Name = "dtpDate";
		this._dtpDate.Size = new System.Drawing.Size(90, 23);
		this._dtpDate.TabIndex = 0;
		this._lblCodeNumber.BackColor = System.Drawing.Color.White;
		this._lblCodeNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblCodeNumber.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCodeNumber.Location = new System.Drawing.Point(134, 12);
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
		this._picLock.BackgroundImage = Payroll_App.My.Resources.Resources.Lock;
		this._picLock.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picLock.Location = new System.Drawing.Point(12, 43);
		this._picLock.Name = "picLock";
		this._picLock.Size = new System.Drawing.Size(36, 36);
		this._picLock.TabIndex = 77;
		this._picLock.TabStop = false;
		this._picLock.Visible = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(518, 400);
		base.Controls.Add(this._picLock);
		base.Controls.Add(this._pnlData);
		base.Name = "frmRFTablePagibig";
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnF5, 0);
		base.Controls.SetChildIndex(this.btnF2, 0);
		base.Controls.SetChildIndex(this.btnUpdate, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this.btnAdd, 0);
		base.Controls.SetChildIndex(this.btnDelete, 0);
		base.Controls.SetChildIndex(this._picLock, 0);
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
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
		txtFirstMax.Clear();
		txtFirstER.Clear();
		txtFirstEE.Clear();
		txtSecondMax.Clear();
		txtER.Clear();
		txtEE.Clear();
		txtMaxShareER.Clear();
		txtMaxShareEE.Clear();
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
		sqlCommand.CommandText = "SELECT code FROM Table_Pagibig WHERE [date] = '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.ExistError("DATE");
			dtpDate.Focus();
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
			sqlCommand.Parameters.AddWithValue("@first_max", txtFirstMax.Text);
			sqlCommand.Parameters.AddWithValue("@first_percent_er", txtFirstER.Text);
			sqlCommand.Parameters.AddWithValue("@first_percent_ee", txtFirstEE.Text);
			sqlCommand.Parameters.AddWithValue("@second_max", txtSecondMax.Text);
			sqlCommand.Parameters.AddWithValue("@percent_er", txtER.Text);
			sqlCommand.Parameters.AddWithValue("@percent_ee", txtEE.Text);
			sqlCommand.Parameters.AddWithValue("@max_share", txtMaxShareER.Text);
			sqlCommand.Parameters.AddWithValue("@max_share_ee", txtMaxShareEE.Text);
			lblCodeNumber.Text = Conversions.ToString(sqlCommand.ExecuteScalar());
			modFunctions.AddProcess(strAccessForm, 1, Conversions.ToDecimal(lblCodeNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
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
			sqlCommand.CommandText = "DELETE FROM Table_Pagibig WHERE code = @code";
			sqlCommand.Parameters.AddWithValue("@code", lblCodeNumber.Text.Trim());
			sqlCommand.ExecuteNonQuery();
			modFunctions.AddProcess(strAccessForm, 2, Conversions.ToDecimal(lblCodeNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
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
			dtpDate.Focus();
			return;
		}
		sqlDataReader.Close();
		myConnection.Close();
		if (modMessages.UpdateMessage() == 1)
		{
			Enabled = false;
			myConnection.Open();
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.CommandText = "UPDATE Table_Pagibig SET date = @date, first_max = @first_max, first_percent_er = @first_percent_er, first_percent_ee = @first_percent_ee, second_max = @second_max, percent_er = @percent_er, percent_ee = @percent_ee, max_share = @max_share, max_share_ee = @max_share_ee WHERE code = @code";
			sqlCommand.Parameters.AddWithValue("@code", lblCodeNumber.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@date", Strings.Format(dtpDate.Value, "MM/dd/yyyy"));
			sqlCommand.Parameters.AddWithValue("@first_max", txtFirstMax.Text);
			sqlCommand.Parameters.AddWithValue("@first_percent_er", txtFirstER.Text);
			sqlCommand.Parameters.AddWithValue("@first_percent_ee", txtFirstEE.Text);
			sqlCommand.Parameters.AddWithValue("@second_max", txtSecondMax.Text);
			sqlCommand.Parameters.AddWithValue("@percent_er", txtER.Text);
			sqlCommand.Parameters.AddWithValue("@percent_ee", txtEE.Text);
			sqlCommand.Parameters.AddWithValue("@max_share", txtMaxShareER.Text);
			sqlCommand.Parameters.AddWithValue("@max_share_ee", txtMaxShareEE.Text);
			sqlCommand.ExecuteNonQuery();
			modFunctions.AddProcess(strAccessForm, 3, Conversions.ToDecimal(lblCodeNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneUpdateInfo();
			dtpDate.Focus();
		}
	}

	private void ValidateData()
	{
		txtFirstMax.Text = Strings.Replace(txtFirstMax.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtFirstEE.Text = Strings.Replace(txtFirstEE.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtFirstER.Text = Strings.Replace(txtFirstER.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtSecondMax.Text = Strings.Replace(txtSecondMax.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtER.Text = Strings.Replace(txtER.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtEE.Text = Strings.Replace(txtEE.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtMaxShareER.Text = Strings.Replace(txtMaxShareER.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtMaxShareEE.Text = Strings.Replace(txtMaxShareEE.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		string strFieldName = lblFirstRange.Text;
		ref bool reference = ref blnPass;
		TextBox o = txtFirstMax;
		modValidation.NotNumberZeroOK(strFieldName, ref reference, ref o, blnRequired: true, blnFraction: true);
		txtFirstMax = (ccTextBox)o;
		string strFieldName2 = lblEmployerFirst.Text;
		ref bool reference2 = ref blnPass;
		o = txtFirstER;
		modValidation.NotPercent(strFieldName2, ref reference2, ref o, blnRequired: true, blnFraction: true);
		txtFirstER = (ccTextBox)o;
		string strFieldName3 = lblEmployeeFirst.Text;
		ref bool reference3 = ref blnPass;
		o = txtFirstEE;
		modValidation.NotPercent(strFieldName3, ref reference3, ref o, blnRequired: true, blnFraction: true);
		txtFirstEE = (ccTextBox)o;
		string strFieldName4 = lblSecondRange.Text;
		ref bool reference4 = ref blnPass;
		o = txtSecondMax;
		modValidation.NotNumberZeroOK(strFieldName4, ref reference4, ref o, blnRequired: true, blnFraction: true);
		txtSecondMax = (ccTextBox)o;
		string strFieldName5 = lblEmployer.Text;
		ref bool reference5 = ref blnPass;
		o = txtER;
		modValidation.NotPercent(strFieldName5, ref reference5, ref o, blnRequired: true, blnFraction: true);
		txtER = (ccTextBox)o;
		string strFieldName6 = lblEmployee.Text;
		ref bool reference6 = ref blnPass;
		o = txtEE;
		modValidation.NotPercent(strFieldName6, ref reference6, ref o, blnRequired: true, blnFraction: true);
		txtEE = (ccTextBox)o;
		string strFieldName7 = lblMaxShare.Text;
		ref bool reference7 = ref blnPass;
		o = txtMaxShareEE;
		modValidation.NotNumberZeroOK(strFieldName7, ref reference7, ref o, blnRequired: true, blnFraction: true);
		txtMaxShareEE = (ccTextBox)o;
		string strFieldName8 = lblMaxShare.Text;
		ref bool reference8 = ref blnPass;
		o = txtMaxShareER;
		modValidation.NotNumberZeroOK(strFieldName8, ref reference8, ref o, blnRequired: true, blnFraction: true);
		txtMaxShareER = (ccTextBox)o;
		if (blnPass && decimal.Compare(Conversions.ToDecimal(txtSecondMax.Text), Conversions.ToDecimal(txtFirstMax.Text)) <= 0)
		{
			modMessages.GreaterError(lblSecondRange.Text, lblFirstRange.Text);
			blnPass = false;
		}
		if (modFunctions.DeterminePost(dtpDate.Value))
		{
			modMessages.PostError(Conversions.ToDate(Strings.Format(dtpDate.Value, "MM/dd/yyyy")));
			blnPass = false;
		}
	}

	private void frmRFTableTable_Pagibig_Load(object sender, EventArgs e)
	{
		txtMaxShareEE.lblAssign = lblMaxShareEE;
		txtMaxShareER.lblAssign = lblMaxShareER;
		txtER.lblAssign = lblEmployer;
		txtEE.lblAssign = lblEmployee;
		dtpDate.Value = DateAndTime.Now;
	}

	private void frmRFTablePagibig_Activated(object sender, EventArgs e)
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
				txtFirstMax.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(2)), "##0.00");
				txtFirstER.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(3)), "##0.##");
				txtFirstEE.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(4)), "##0.##");
				txtSecondMax.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(5)), "##0.##");
				txtER.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(6)), "###.##");
				txtEE.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(7)), "###.##");
				txtMaxShareER.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(8)), "#,###.##");
				txtMaxShareEE.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(9)), "#,###.##");
			}
			sqlDataReader.Close();
			(new string[1])[0] = "";
			int num = 0;
			do
			{
				_ = btnDelete.Enabled;
				num = checked(num + 1);
			}
			while (num <= 0);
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
}
