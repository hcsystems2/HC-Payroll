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
public class frmRFTableAnnualIncomeTax : frmAUD
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("picLock")]
	private PictureBox _picLock;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDate")]
	private Label _lblDate;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpDate")]
	private DateTimePicker _dtpDate;

	[CompilerGenerated]
	[AccessedThroughProperty("txtTaxDue")]
	private ccTextBox _txtTaxDue;

	[CompilerGenerated]
	[AccessedThroughProperty("txtPercentOver")]
	private ccTextBox _txtPercentOver;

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
	[AccessedThroughProperty("lblTaxDue")]
	private Label _lblTaxDue;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPercentOver")]
	private Label _lblPercentOver;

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
	[AccessedThroughProperty("grpPersonalExemption")]
	private GroupBox _grpPersonalExemption;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPerChildren")]
	private Label _lblPerChildren;

	[CompilerGenerated]
	[AccessedThroughProperty("txtPerChildren")]
	private ccTextBox _txtPerChildren;

	[CompilerGenerated]
	[AccessedThroughProperty("lblMarried")]
	private Label _lblMarried;

	[CompilerGenerated]
	[AccessedThroughProperty("txtMarried")]
	private ccTextBox _txtMarried;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSingle")]
	private Label _lblSingle;

	[CompilerGenerated]
	[AccessedThroughProperty("txtSingle")]
	private ccTextBox _txtSingle;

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

	[CompilerGenerated]
	[AccessedThroughProperty("grpMaximumAmount")]
	private GroupBox _grpMaximumAmount;

	[CompilerGenerated]
	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[CompilerGenerated]
	[AccessedThroughProperty("txtInsurance")]
	private ccTextBox _txtInsurance;

	[CompilerGenerated]
	[AccessedThroughProperty("lblInsurance")]
	private Label _lblInsurance;

	[CompilerGenerated]
	[AccessedThroughProperty("lblOtherBenefit")]
	private Label _lblOtherBenefit;

	[CompilerGenerated]
	[AccessedThroughProperty("txtOtherBenefit")]
	private ccTextBox _txtOtherBenefit;

	[CompilerGenerated]
	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[CompilerGenerated]
	[AccessedThroughProperty("txtAnnualSalaryNonTaxable")]
	private ccTextBox _txtAnnualSalaryNonTaxable;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAnnualSalaryNonTaxable")]
	private Label _lblAnnualSalaryNonTaxable;

	[CompilerGenerated]
	[AccessedThroughProperty("Label3")]
	private Label _Label3;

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

	internal virtual ccTextBox txtTaxDue
	{
		[CompilerGenerated]
		get
		{
			return _txtTaxDue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtTaxDue = value;
		}
	}

	internal virtual ccTextBox txtPercentOver
	{
		[CompilerGenerated]
		get
		{
			return _txtPercentOver;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtPercentOver = value;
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

	internal virtual Label lblTaxDue
	{
		[CompilerGenerated]
		get
		{
			return _lblTaxDue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblTaxDue = value;
		}
	}

	internal virtual Label lblPercentOver
	{
		[CompilerGenerated]
		get
		{
			return _lblPercentOver;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblPercentOver = value;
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

	internal virtual GroupBox grpPersonalExemption
	{
		[CompilerGenerated]
		get
		{
			return _grpPersonalExemption;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpPersonalExemption = value;
		}
	}

	internal virtual Label lblPerChildren
	{
		[CompilerGenerated]
		get
		{
			return _lblPerChildren;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblPerChildren = value;
		}
	}

	internal virtual ccTextBox txtPerChildren
	{
		[CompilerGenerated]
		get
		{
			return _txtPerChildren;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtPerChildren = value;
		}
	}

	internal virtual Label lblMarried
	{
		[CompilerGenerated]
		get
		{
			return _lblMarried;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblMarried = value;
		}
	}

	internal virtual ccTextBox txtMarried
	{
		[CompilerGenerated]
		get
		{
			return _txtMarried;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtMarried = value;
		}
	}

	internal virtual Label lblSingle
	{
		[CompilerGenerated]
		get
		{
			return _lblSingle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblSingle = value;
		}
	}

	internal virtual ccTextBox txtSingle
	{
		[CompilerGenerated]
		get
		{
			return _txtSingle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtSingle = value;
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

	internal virtual GroupBox grpMaximumAmount
	{
		[CompilerGenerated]
		get
		{
			return _grpMaximumAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpMaximumAmount = value;
		}
	}

	internal virtual Label Label2
	{
		[CompilerGenerated]
		get
		{
			return _Label2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label2 = value;
		}
	}

	internal virtual ccTextBox txtInsurance
	{
		[CompilerGenerated]
		get
		{
			return _txtInsurance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtInsurance = value;
		}
	}

	internal virtual Label lblInsurance
	{
		[CompilerGenerated]
		get
		{
			return _lblInsurance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblInsurance = value;
		}
	}

	internal virtual Label lblOtherBenefit
	{
		[CompilerGenerated]
		get
		{
			return _lblOtherBenefit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblOtherBenefit = value;
		}
	}

	internal virtual ccTextBox txtOtherBenefit
	{
		[CompilerGenerated]
		get
		{
			return _txtOtherBenefit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtOtherBenefit = value;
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

	internal virtual ccTextBox txtAnnualSalaryNonTaxable
	{
		[CompilerGenerated]
		get
		{
			return _txtAnnualSalaryNonTaxable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtAnnualSalaryNonTaxable = value;
		}
	}

	internal virtual Label lblAnnualSalaryNonTaxable
	{
		[CompilerGenerated]
		get
		{
			return _lblAnnualSalaryNonTaxable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAnnualSalaryNonTaxable = value;
		}
	}

	internal virtual Label Label3
	{
		[CompilerGenerated]
		get
		{
			return _Label3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label3 = value;
		}
	}

	public frmRFTableAnnualIncomeTax()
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
		this._pnlData = new System.Windows.Forms.Panel();
		this._grpMaximumAmount = new System.Windows.Forms.GroupBox();
		this._txtAnnualSalaryNonTaxable = new Payroll_App.ccTextBox();
		this._lblAnnualSalaryNonTaxable = new System.Windows.Forms.Label();
		this._Label2 = new System.Windows.Forms.Label();
		this._txtInsurance = new Payroll_App.ccTextBox();
		this._lblInsurance = new System.Windows.Forms.Label();
		this._lblOtherBenefit = new System.Windows.Forms.Label();
		this._txtOtherBenefit = new Payroll_App.ccTextBox();
		this._Label1 = new System.Windows.Forms.Label();
		this._Label3 = new System.Windows.Forms.Label();
		this._grpPersonalExemption = new System.Windows.Forms.GroupBox();
		this._lblPerChildren = new System.Windows.Forms.Label();
		this._txtPerChildren = new Payroll_App.ccTextBox();
		this._lblMarried = new System.Windows.Forms.Label();
		this._txtMarried = new Payroll_App.ccTextBox();
		this._lblSingle = new System.Windows.Forms.Label();
		this._txtSingle = new Payroll_App.ccTextBox();
		this._lblDate = new System.Windows.Forms.Label();
		this._dtpDate = new System.Windows.Forms.DateTimePicker();
		this._lblCodeNumber = new System.Windows.Forms.Label();
		this._lblCode = new System.Windows.Forms.Label();
		this._txtTaxDue = new Payroll_App.ccTextBox();
		this._txtPercentOver = new Payroll_App.ccTextBox();
		this._grdTable = new System.Windows.Forms.DataGridView();
		this._colRefCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colBracket = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._from_range = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._to_range = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colER = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEE = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._lblTaxDue = new System.Windows.Forms.Label();
		this._lblPercentOver = new System.Windows.Forms.Label();
		this._lblTo = new System.Windows.Forms.Label();
		this._txtTo = new Payroll_App.ccTextBox();
		this._lblFrom = new System.Windows.Forms.Label();
		this._txtFrom = new Payroll_App.ccTextBox();
		this._btnArrowDown = new Payroll_App.ccArrowDownButton();
		this._btnArrowUp = new Payroll_App.ccArrowUpButton();
		((System.ComponentModel.ISupportInitialize)this._picLock).BeginInit();
		this._pnlData.SuspendLayout();
		this._grpMaximumAmount.SuspendLayout();
		this._grpPersonalExemption.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._grdTable).BeginInit();
		base.SuspendLayout();
		this.btnAdd.FlatAppearance.BorderSize = 0;
		this.btnAdd.Location = new System.Drawing.Point(232, 498);
		this.btnAdd.TabIndex = 9;
		this.btnUpdate.FlatAppearance.BorderSize = 0;
		this.btnUpdate.Location = new System.Drawing.Point(232, 498);
		this.btnUpdate.TabIndex = 10;
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(834, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(804, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(786, 25);
		this.btnTitle.Text = "REFERENCE - TABLE - ANNUAL INCOME TAX";
		this.btnDelete.FlatAppearance.BorderSize = 0;
		this.btnDelete.Location = new System.Drawing.Point(12, 498);
		this.btnDelete.TabIndex = 11;
		this.btnF2.FlatAppearance.BorderSize = 0;
		this.btnF2.Location = new System.Drawing.Point(719, 13);
		this.btnF5.FlatAppearance.BorderSize = 0;
		this.btnF5.Location = new System.Drawing.Point(626, 13);
		this._picLock.BackgroundImage = Payroll_App.My.Resources.Resources.Lock;
		this._picLock.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picLock.Location = new System.Drawing.Point(12, 43);
		this._picLock.Name = "picLock";
		this._picLock.Size = new System.Drawing.Size(36, 36);
		this._picLock.TabIndex = 78;
		this._picLock.TabStop = false;
		this._picLock.Visible = false;
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._grpMaximumAmount);
		this._pnlData.Controls.Add(this._grpPersonalExemption);
		this._pnlData.Controls.Add(this._lblDate);
		this._pnlData.Controls.Add(this._dtpDate);
		this._pnlData.Controls.Add(this._lblCodeNumber);
		this._pnlData.Controls.Add(this._lblCode);
		this._pnlData.Location = new System.Drawing.Point(12, 132);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(300, 360);
		this._pnlData.TabIndex = 0;
		this._grpMaximumAmount.Controls.Add(this._txtAnnualSalaryNonTaxable);
		this._grpMaximumAmount.Controls.Add(this._lblAnnualSalaryNonTaxable);
		this._grpMaximumAmount.Controls.Add(this._Label2);
		this._grpMaximumAmount.Controls.Add(this._txtInsurance);
		this._grpMaximumAmount.Controls.Add(this._lblInsurance);
		this._grpMaximumAmount.Controls.Add(this._lblOtherBenefit);
		this._grpMaximumAmount.Controls.Add(this._txtOtherBenefit);
		this._grpMaximumAmount.Controls.Add(this._Label1);
		this._grpMaximumAmount.Controls.Add(this._Label3);
		this._grpMaximumAmount.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpMaximumAmount.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpMaximumAmount.Location = new System.Drawing.Point(19, 210);
		this._grpMaximumAmount.Name = "grpMaximumAmount";
		this._grpMaximumAmount.Size = new System.Drawing.Size(267, 136);
		this._grpMaximumAmount.TabIndex = 86;
		this._grpMaximumAmount.TabStop = false;
		this._grpMaximumAmount.Text = "Maximum Amount Detail";
		this._txtAnnualSalaryNonTaxable.BackColor = System.Drawing.Color.White;
		this._txtAnnualSalaryNonTaxable.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtAnnualSalaryNonTaxable.ForeColor = System.Drawing.Color.Black;
		this._txtAnnualSalaryNonTaxable.Location = new System.Drawing.Point(168, 96);
		this._txtAnnualSalaryNonTaxable.MaxLength = 19;
		this._txtAnnualSalaryNonTaxable.Name = "txtAnnualSalaryNonTaxable";
		this._txtAnnualSalaryNonTaxable.Size = new System.Drawing.Size(80, 23);
		this._txtAnnualSalaryNonTaxable.TabIndex = 2;
		this._txtAnnualSalaryNonTaxable.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblAnnualSalaryNonTaxable.BackColor = System.Drawing.Color.Transparent;
		this._lblAnnualSalaryNonTaxable.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAnnualSalaryNonTaxable.ForeColor = System.Drawing.Color.Black;
		this._lblAnnualSalaryNonTaxable.Location = new System.Drawing.Point(6, 96);
		this._lblAnnualSalaryNonTaxable.Name = "lblAnnualSalaryNonTaxable";
		this._lblAnnualSalaryNonTaxable.Size = new System.Drawing.Size(164, 23);
		this._lblAnnualSalaryNonTaxable.TabIndex = 106;
		this._lblAnnualSalaryNonTaxable.Text = "Annual Salary Non-Taxable";
		this._lblAnnualSalaryNonTaxable.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label2.BackColor = System.Drawing.Color.Transparent;
		this._Label2.Font = new System.Drawing.Font("Calibri", 6.75f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._Label2.ForeColor = System.Drawing.Color.Black;
		this._Label2.Location = new System.Drawing.Point(6, 74);
		this._Label2.Name = "Label2";
		this._Label2.Size = new System.Drawing.Size(153, 18);
		this._Label2.TabIndex = 104;
		this._Label2.Text = "(6) in 1604CF";
		this._Label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._txtInsurance.BackColor = System.Drawing.Color.White;
		this._txtInsurance.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtInsurance.ForeColor = System.Drawing.Color.Black;
		this._txtInsurance.Location = new System.Drawing.Point(168, 58);
		this._txtInsurance.MaxLength = 19;
		this._txtInsurance.Name = "txtInsurance";
		this._txtInsurance.Size = new System.Drawing.Size(80, 23);
		this._txtInsurance.TabIndex = 1;
		this._txtInsurance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblInsurance.BackColor = System.Drawing.Color.Transparent;
		this._lblInsurance.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblInsurance.ForeColor = System.Drawing.Color.Black;
		this._lblInsurance.Location = new System.Drawing.Point(6, 58);
		this._lblInsurance.Name = "lblInsurance";
		this._lblInsurance.Size = new System.Drawing.Size(164, 23);
		this._lblInsurance.TabIndex = 101;
		this._lblInsurance.Text = "Health && Hospital Insurance";
		this._lblInsurance.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblOtherBenefit.BackColor = System.Drawing.Color.Transparent;
		this._lblOtherBenefit.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblOtherBenefit.ForeColor = System.Drawing.Color.Black;
		this._lblOtherBenefit.Location = new System.Drawing.Point(6, 22);
		this._lblOtherBenefit.Name = "lblOtherBenefit";
		this._lblOtherBenefit.Size = new System.Drawing.Size(156, 23);
		this._lblOtherBenefit.TabIndex = 100;
		this._lblOtherBenefit.Text = "Non-Taxable Other Benefit";
		this._lblOtherBenefit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._txtOtherBenefit.BackColor = System.Drawing.Color.White;
		this._txtOtherBenefit.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtOtherBenefit.ForeColor = System.Drawing.Color.Black;
		this._txtOtherBenefit.Location = new System.Drawing.Point(168, 22);
		this._txtOtherBenefit.MaxLength = 19;
		this._txtOtherBenefit.Name = "txtOtherBenefit";
		this._txtOtherBenefit.Size = new System.Drawing.Size(80, 23);
		this._txtOtherBenefit.TabIndex = 0;
		this._txtOtherBenefit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._Label1.BackColor = System.Drawing.Color.Transparent;
		this._Label1.Font = new System.Drawing.Font("Calibri", 6.75f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._Label1.ForeColor = System.Drawing.Color.Black;
		this._Label1.Location = new System.Drawing.Point(9, 40);
		this._Label1.Name = "Label1";
		this._Label1.Size = new System.Drawing.Size(153, 18);
		this._Label1.TabIndex = 103;
		this._Label1.Text = "(5b) in 1604CF";
		this._Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._Label3.BackColor = System.Drawing.Color.Transparent;
		this._Label3.Font = new System.Drawing.Font("Calibri", 6.75f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._Label3.ForeColor = System.Drawing.Color.Black;
		this._Label3.Location = new System.Drawing.Point(6, 112);
		this._Label3.Name = "Label3";
		this._Label3.Size = new System.Drawing.Size(153, 18);
		this._Label3.TabIndex = 107;
		this._Label3.Text = "Item 23 in 1601-C";
		this._Label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._grpPersonalExemption.Controls.Add(this._lblPerChildren);
		this._grpPersonalExemption.Controls.Add(this._txtPerChildren);
		this._grpPersonalExemption.Controls.Add(this._lblMarried);
		this._grpPersonalExemption.Controls.Add(this._txtMarried);
		this._grpPersonalExemption.Controls.Add(this._lblSingle);
		this._grpPersonalExemption.Controls.Add(this._txtSingle);
		this._grpPersonalExemption.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpPersonalExemption.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpPersonalExemption.Location = new System.Drawing.Point(19, 76);
		this._grpPersonalExemption.Name = "grpPersonalExemption";
		this._grpPersonalExemption.Size = new System.Drawing.Size(267, 128);
		this._grpPersonalExemption.TabIndex = 1;
		this._grpPersonalExemption.TabStop = false;
		this._grpPersonalExemption.Text = "Personal Exemption Detail";
		this._lblPerChildren.AutoSize = true;
		this._lblPerChildren.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPerChildren.ForeColor = System.Drawing.Color.Black;
		this._lblPerChildren.Location = new System.Drawing.Point(6, 91);
		this._lblPerChildren.Name = "lblPerChildren";
		this._lblPerChildren.Size = new System.Drawing.Size(75, 15);
		this._lblPerChildren.TabIndex = 89;
		this._lblPerChildren.Text = "Per Children";
		this._txtPerChildren.BackColor = System.Drawing.Color.White;
		this._txtPerChildren.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtPerChildren.ForeColor = System.Drawing.Color.Black;
		this._txtPerChildren.Location = new System.Drawing.Point(168, 88);
		this._txtPerChildren.MaxLength = 19;
		this._txtPerChildren.Name = "txtPerChildren";
		this._txtPerChildren.Size = new System.Drawing.Size(80, 23);
		this._txtPerChildren.TabIndex = 2;
		this._txtPerChildren.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblMarried.AutoSize = true;
		this._lblMarried.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblMarried.ForeColor = System.Drawing.Color.Black;
		this._lblMarried.Location = new System.Drawing.Point(6, 59);
		this._lblMarried.Name = "lblMarried";
		this._lblMarried.Size = new System.Drawing.Size(51, 15);
		this._lblMarried.TabIndex = 87;
		this._lblMarried.Text = "Married";
		this._txtMarried.BackColor = System.Drawing.Color.White;
		this._txtMarried.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtMarried.ForeColor = System.Drawing.Color.Black;
		this._txtMarried.Location = new System.Drawing.Point(168, 56);
		this._txtMarried.MaxLength = 19;
		this._txtMarried.Name = "txtMarried";
		this._txtMarried.Size = new System.Drawing.Size(80, 23);
		this._txtMarried.TabIndex = 1;
		this._txtMarried.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblSingle.AutoSize = true;
		this._lblSingle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSingle.ForeColor = System.Drawing.Color.Black;
		this._lblSingle.Location = new System.Drawing.Point(6, 25);
		this._lblSingle.Name = "lblSingle";
		this._lblSingle.Size = new System.Drawing.Size(39, 15);
		this._lblSingle.TabIndex = 85;
		this._lblSingle.Text = "Single";
		this._txtSingle.BackColor = System.Drawing.Color.White;
		this._txtSingle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtSingle.ForeColor = System.Drawing.Color.Black;
		this._txtSingle.Location = new System.Drawing.Point(168, 24);
		this._txtSingle.MaxLength = 19;
		this._txtSingle.Name = "txtSingle";
		this._txtSingle.Size = new System.Drawing.Size(80, 23);
		this._txtSingle.TabIndex = 0;
		this._txtSingle.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblDate.AutoSize = true;
		this._lblDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDate.Location = new System.Drawing.Point(16, 50);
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
		this._dtpDate.Location = new System.Drawing.Point(122, 44);
		this._dtpDate.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
		this._dtpDate.Name = "dtpDate";
		this._dtpDate.Size = new System.Drawing.Size(90, 23);
		this._dtpDate.TabIndex = 0;
		this._lblCodeNumber.BackColor = System.Drawing.Color.White;
		this._lblCodeNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblCodeNumber.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCodeNumber.Location = new System.Drawing.Point(122, 12);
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
		this._txtTaxDue.BackColor = System.Drawing.Color.White;
		this._txtTaxDue.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtTaxDue.ForeColor = System.Drawing.Color.Black;
		this._txtTaxDue.Location = new System.Drawing.Point(532, 103);
		this._txtTaxDue.MaxLength = 19;
		this._txtTaxDue.Name = "txtTaxDue";
		this._txtTaxDue.Size = new System.Drawing.Size(125, 23);
		this._txtTaxDue.TabIndex = 3;
		this._txtTaxDue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtPercentOver.BackColor = System.Drawing.Color.White;
		this._txtPercentOver.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtPercentOver.ForeColor = System.Drawing.Color.Black;
		this._txtPercentOver.Location = new System.Drawing.Point(663, 103);
		this._txtPercentOver.MaxLength = 19;
		this._txtPercentOver.Name = "txtPercentOver";
		this._txtPercentOver.Size = new System.Drawing.Size(125, 23);
		this._txtPercentOver.TabIndex = 4;
		this._txtPercentOver.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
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
		this._grdTable.DataMember = "Table_Annual_Tax_Detail";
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
		this._grdTable.Location = new System.Drawing.Point(328, 132);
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
		this._grdTable.Size = new System.Drawing.Size(500, 494);
		this._grdTable.TabIndex = 6;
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
		this._colER.DataPropertyName = "tax_due";
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle8.Format = "N2";
		this._colER.DefaultCellStyle = dataGridViewCellStyle8;
		this._colER.HeaderText = "TAX DUE";
		this._colER.Name = "colER";
		this._colER.ReadOnly = true;
		this._colER.Width = 130;
		this._colEE.DataPropertyName = "percent_over";
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle9.Format = "N2";
		this._colEE.DefaultCellStyle = dataGridViewCellStyle9;
		this._colEE.HeaderText = "PERCENT OVER";
		this._colEE.Name = "colEE";
		this._colEE.ReadOnly = true;
		this._colEE.Width = 130;
		this._lblTaxDue.BackColor = System.Drawing.Color.Transparent;
		this._lblTaxDue.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblTaxDue.Location = new System.Drawing.Point(532, 85);
		this._lblTaxDue.Name = "lblTaxDue";
		this._lblTaxDue.Size = new System.Drawing.Size(125, 16);
		this._lblTaxDue.TabIndex = 95;
		this._lblTaxDue.Text = "Tax Due";
		this._lblTaxDue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblPercentOver.BackColor = System.Drawing.Color.Transparent;
		this._lblPercentOver.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPercentOver.Location = new System.Drawing.Point(663, 85);
		this._lblPercentOver.Name = "lblPercentOver";
		this._lblPercentOver.Size = new System.Drawing.Size(125, 16);
		this._lblPercentOver.TabIndex = 96;
		this._lblPercentOver.Text = "Percent Over";
		this._lblPercentOver.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblTo.BackColor = System.Drawing.Color.Transparent;
		this._lblTo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblTo.Location = new System.Drawing.Point(431, 85);
		this._lblTo.Name = "lblTo";
		this._lblTo.Size = new System.Drawing.Size(95, 16);
		this._lblTo.TabIndex = 99;
		this._lblTo.Text = "To";
		this._lblTo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._txtTo.BackColor = System.Drawing.Color.White;
		this._txtTo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtTo.ForeColor = System.Drawing.Color.Black;
		this._txtTo.Location = new System.Drawing.Point(431, 103);
		this._txtTo.MaxLength = 19;
		this._txtTo.Name = "txtTo";
		this._txtTo.Size = new System.Drawing.Size(95, 23);
		this._txtTo.TabIndex = 2;
		this._txtTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblFrom.BackColor = System.Drawing.Color.Transparent;
		this._lblFrom.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFrom.Location = new System.Drawing.Point(328, 85);
		this._lblFrom.Name = "lblFrom";
		this._lblFrom.Size = new System.Drawing.Size(97, 16);
		this._lblFrom.TabIndex = 101;
		this._lblFrom.Text = "From";
		this._lblFrom.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._txtFrom.BackColor = System.Drawing.Color.White;
		this._txtFrom.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtFrom.ForeColor = System.Drawing.Color.Black;
		this._txtFrom.Location = new System.Drawing.Point(328, 103);
		this._txtFrom.MaxLength = 19;
		this._txtFrom.Name = "txtFrom";
		this._txtFrom.Size = new System.Drawing.Size(95, 23);
		this._txtFrom.TabIndex = 1;
		this._txtFrom.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._btnArrowDown.BackgroundImage = Payroll_App.My.Resources.Resources.Arrow_Down;
		this._btnArrowDown.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnArrowDown.FlatAppearance.BorderSize = 0;
		this._btnArrowDown.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnArrowDown.Location = new System.Drawing.Point(834, 390);
		this._btnArrowDown.Name = "btnArrowDown";
		this._btnArrowDown.Size = new System.Drawing.Size(24, 24);
		this._btnArrowDown.TabIndex = 6;
		this._btnArrowDown.UseVisualStyleBackColor = true;
		this._btnArrowUp.BackgroundImage = Payroll_App.My.Resources.Resources.Arrow_Up_Disabled;
		this._btnArrowUp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnArrowUp.Enabled = false;
		this._btnArrowUp.FlatAppearance.BorderSize = 0;
		this._btnArrowUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnArrowUp.Location = new System.Drawing.Point(834, 360);
		this._btnArrowUp.Name = "btnArrowUp";
		this._btnArrowUp.Size = new System.Drawing.Size(24, 24);
		this._btnArrowUp.TabIndex = 5;
		this._btnArrowUp.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(870, 650);
		base.Controls.Add(this._btnArrowDown);
		base.Controls.Add(this._btnArrowUp);
		base.Controls.Add(this._lblFrom);
		base.Controls.Add(this._txtFrom);
		base.Controls.Add(this._lblTo);
		base.Controls.Add(this._txtTo);
		base.Controls.Add(this._lblPercentOver);
		base.Controls.Add(this._lblTaxDue);
		base.Controls.Add(this._txtTaxDue);
		base.Controls.Add(this._pnlData);
		base.Controls.Add(this._picLock);
		base.Controls.Add(this._txtPercentOver);
		base.Controls.Add(this._grdTable);
		base.Name = "frmRFTableAnnualIncomeTax";
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnF5, 0);
		base.Controls.SetChildIndex(this.btnF2, 0);
		base.Controls.SetChildIndex(this._grdTable, 0);
		base.Controls.SetChildIndex(this._txtPercentOver, 0);
		base.Controls.SetChildIndex(this._picLock, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this._txtTaxDue, 0);
		base.Controls.SetChildIndex(this._lblTaxDue, 0);
		base.Controls.SetChildIndex(this._lblPercentOver, 0);
		base.Controls.SetChildIndex(this._txtTo, 0);
		base.Controls.SetChildIndex(this._lblTo, 0);
		base.Controls.SetChildIndex(this._txtFrom, 0);
		base.Controls.SetChildIndex(this._lblFrom, 0);
		base.Controls.SetChildIndex(this._btnArrowUp, 0);
		base.Controls.SetChildIndex(this._btnArrowDown, 0);
		base.Controls.SetChildIndex(this.btnUpdate, 0);
		base.Controls.SetChildIndex(this.btnAdd, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this.btnDelete, 0);
		((System.ComponentModel.ISupportInitialize)this._picLock).EndInit();
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		this._grpMaximumAmount.ResumeLayout(false);
		this._grpMaximumAmount.PerformLayout();
		this._grpPersonalExemption.ResumeLayout(false);
		this._grpPersonalExemption.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._grdTable).EndInit();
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
		txtSingle.Clear();
		txtMarried.Clear();
		txtPerChildren.Clear();
		txtFrom.Clear();
		txtTo.Clear();
		txtTaxDue.Clear();
		txtPercentOver.Clear();
		txtOtherBenefit.Clear();
		txtInsurance.Clear();
		txtFrom.Enabled = true;
		txtTo.Enabled = true;
		GridDelete();
		GridFill(0m);
		decLastFrom = 0m;
		decLastTo = 0m;
		decNextFrom = 0m;
		intBracket = 1;
	}

	public override void ModeEnable()
	{
		btnDelete.Enabled = true;
		btnUpdate.Enabled = true;
		txtFrom.Enabled = true;
		txtTo.Enabled = true;
		txtFrom.Clear();
		txtTo.Clear();
		txtTaxDue.Clear();
		txtPercentOver.Clear();
	}

	public void GridDelete()
	{
		myDSGrid.Clear();
	}

	public void GridFill(decimal intCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[2];
		myDAGrid = new SqlDataAdapter("SELECT ref_code, bracket, from_range, to_range, tax_due, percent_over FROM Table_Annual_Tax_Detail WHERE ref_code = " + Conversions.ToString(intCodeNumber) + " ORDER BY bracket", selectConnection);
		myDAGrid.Fill(myDSGrid, "Table_Annual_Tax_Detail");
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
			int num = myDSGrid.Tables["Table_Annual_Tax_Detail"].Rows.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				myDSGrid.Tables["Table_Annual_Tax_Detail"].Rows[i][0] = intCode;
			}
		}
	}

	public void FillDatabaseRecord(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		string[] array = new string[3] { "INSERT INTO Table_Annual_Tax_Detail (ref_code, bracket, from_range, to_range, tax_due, percent_over) VALUES (@ref_code, @bracket, @from_range, @to_range, @tax_due, @percent_over)", "UPDATE Table_Annual_Tax_Detail SET from_range = @from_range, to_range = @to_range, tax_due = @tax_due, percent_over = @percent_over WHERE ref_code = @ref_code AND bracket = @bracket", "DELETE Table_Annual_Tax_Detail WHERE ref_code = @ref_code AND bracket = @bracket" };
		int num = 0;
		do
		{
			SqlCommand sqlCommand = new SqlCommand(array[num], myConnection, mySQLTransaction);
			sqlCommand.Parameters.Add("@ref_code", SqlDbType.Int, 4, "ref_code");
			sqlCommand.Parameters.Add("@bracket", SqlDbType.Int, 4, "bracket");
			sqlCommand.Parameters.Add("@from_range", SqlDbType.Money, 8, "from_range");
			sqlCommand.Parameters.Add("@to_range", SqlDbType.Money, 8, "to_range");
			sqlCommand.Parameters.Add("@tax_due", SqlDbType.Money, 8, "tax_due");
			sqlCommand.Parameters.Add("@percent_over", SqlDbType.Money, 8, "percent_over");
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
			myDAGrid.Update(myDSGrid.GetChanges(), "Table_Annual_Tax_Detail");
		}
	}

	public void RecordIn()
	{
		object[] array = new object[2];
		blnPass = true;
		DataTable dataTable = myDSGrid.Tables["Table_Annual_Tax_Detail"];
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
		dataRow["tax_due"] = txtTaxDue.Text.Trim();
		dataRow["percent_over"] = txtPercentOver.Text.Trim();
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
			txtTaxDue.Clear();
			txtPercentOver.Clear();
			RefreshButton();
			txtTo.Focus();
		}
	}

	private void RecordOut()
	{
		object[] array = new object[2];
		DataTable dataTable = myDSGrid.Tables["Table_Annual_Tax_Detail"];
		array[0] = RuntimeHelpers.GetObjectValue(grdTable[0, grdTable.CurrentCell.RowIndex].Value);
		array[1] = RuntimeHelpers.GetObjectValue(grdTable[1, grdTable.CurrentCell.RowIndex].Value);
		intInBetweenBracket = Conversions.ToInteger(grdTable[1, grdTable.CurrentCell.RowIndex].Value);
		txtFrom.Text = Strings.Format(RuntimeHelpers.GetObjectValue(grdTable[2, grdTable.CurrentCell.RowIndex].Value), "#,###.##");
		txtTo.Text = Strings.Format(RuntimeHelpers.GetObjectValue(grdTable[3, grdTable.CurrentCell.RowIndex].Value), "#,###.##");
		txtTaxDue.Text = Strings.Format(RuntimeHelpers.GetObjectValue(grdTable[4, grdTable.CurrentCell.RowIndex].Value), "#,###.##");
		txtPercentOver.Text = Strings.Format(RuntimeHelpers.GetObjectValue(grdTable[5, grdTable.CurrentCell.RowIndex].Value), "#,###.##");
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
		sqlCommand.CommandText = "SELECT * FROM Table_Annual_Tax WHERE [date] = '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "'";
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
			sqlCommand.CommandText = "INSERT INTO Table_Annual_Tax ([date], single, married, per_children, max_other_benefit, max_health_insurance, max_annual_salary_nontaxable) VALUES (@date, @single, @married, @per_children, @max_other_benefit, @max_health_insurance, @max_annual_salary_nontaxable); SELECT SCOPE_IDENTITY()";
			sqlCommand.Parameters.AddWithValue("@date", Strings.Format(dtpDate.Value, "MM/dd/yyyy"));
			sqlCommand.Parameters.AddWithValue("@single", txtSingle.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@married", txtMarried.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@per_children", txtPerChildren.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@max_other_benefit", txtOtherBenefit.Text);
			sqlCommand.Parameters.AddWithValue("@max_health_insurance", txtInsurance.Text);
			sqlCommand.Parameters.AddWithValue("@max_annual_salary_nontaxable", txtAnnualSalaryNonTaxable.Text);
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
			sqlCommand.CommandText = "DELETE FROM Table_Annual_Tax_Detail WHERE ref_code = @code";
			sqlCommand.ExecuteNonQuery();
			sqlCommand.CommandText = "DELETE FROM Table_Annual_Tax WHERE code = @code";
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
		sqlCommand.CommandText = "SELECT * FROM Table_Annual_Tax WHERE code <> " + lblCodeNumber.Text.Trim() + " AND [date] = '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "'";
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
			sqlCommand.CommandText = "UPDATE Table_Annual_Tax SET [date] = @date, single = @single, married = @married, per_children = @per_children, max_other_benefit = @max_other_benefit, max_health_insurance = @max_health_insurance, max_annual_salary_nontaxable = @max_annual_salary_nontaxable WHERE code = @code";
			sqlCommand.Parameters.AddWithValue("@code", lblCodeNumber.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@date", Strings.Format(dtpDate.Value, "MM/dd/yyyy"));
			sqlCommand.Parameters.AddWithValue("@single", txtSingle.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@married", txtMarried.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@per_children", txtPerChildren.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@max_other_benefit", txtOtherBenefit.Text);
			sqlCommand.Parameters.AddWithValue("@max_health_insurance", txtInsurance.Text);
			sqlCommand.Parameters.AddWithValue("@max_annual_salary_nontaxable", txtAnnualSalaryNonTaxable.Text);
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
		txtSingle.Text = Strings.Replace(txtSingle.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtMarried.Text = Strings.Replace(txtMarried.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtPerChildren.Text = Strings.Replace(txtPerChildren.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtOtherBenefit.Text = Strings.Replace(txtOtherBenefit.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtInsurance.Text = Strings.Replace(txtInsurance.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtAnnualSalaryNonTaxable.Text = Strings.Replace(txtAnnualSalaryNonTaxable.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		string strFieldName = lblSingle.Text;
		ref bool reference = ref blnPass;
		TextBox o = txtSingle;
		modValidation.NotNumberZeroOK(strFieldName, ref reference, ref o, blnRequired: true, blnFraction: true);
		txtSingle = (ccTextBox)o;
		string strFieldName2 = lblMarried.Text;
		ref bool reference2 = ref blnPass;
		o = txtMarried;
		modValidation.NotNumberZeroOK(strFieldName2, ref reference2, ref o, blnRequired: true, blnFraction: true);
		txtMarried = (ccTextBox)o;
		string strFieldName3 = lblPerChildren.Text;
		ref bool reference3 = ref blnPass;
		o = txtPerChildren;
		modValidation.NotNumberZeroOK(strFieldName3, ref reference3, ref o, blnRequired: true, blnFraction: true);
		txtPerChildren = (ccTextBox)o;
		string strFieldName4 = lblOtherBenefit.Text;
		ref bool reference4 = ref blnPass;
		o = txtOtherBenefit;
		modValidation.NotNumber(strFieldName4, ref reference4, ref o, blnRequired: true);
		txtOtherBenefit = (ccTextBox)o;
		string strFieldName5 = lblInsurance.Text;
		ref bool reference5 = ref blnPass;
		o = txtInsurance;
		modValidation.NotNumber(strFieldName5, ref reference5, ref o, blnRequired: true);
		txtInsurance = (ccTextBox)o;
		string strFieldName6 = lblAnnualSalaryNonTaxable.Text;
		ref bool reference6 = ref blnPass;
		o = txtAnnualSalaryNonTaxable;
		modValidation.NotNumber(strFieldName6, ref reference6, ref o, blnRequired: true);
		txtAnnualSalaryNonTaxable = (ccTextBox)o;
		if (!txtTo.Enabled)
		{
			modMessages.RangeReturnError("ANNUAL INCOME TAX");
			blnPass = false;
			txtTaxDue.Focus();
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
		txtTaxDue.Text = Strings.Replace(txtTaxDue.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtPercentOver.Text = Strings.Replace(txtPercentOver.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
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
		string strFieldName3 = lblTaxDue.Text;
		ref bool reference3 = ref blnPass;
		o = txtTaxDue;
		modValidation.NotNumberZeroOK(strFieldName3, ref reference3, ref o, blnRequired: true, blnFraction: true);
		txtTaxDue = (ccTextBox)o;
		string strFieldName4 = lblPercentOver.Text;
		ref bool reference4 = ref blnPass;
		o = txtPercentOver;
		modValidation.NotPercent(strFieldName4, ref reference4, ref o, blnRequired: true, blnFraction: true);
		txtPercentOver = (ccTextBox)o;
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
			sqlCommand.CommandText = "SELECT * FROM Table_Annual_Tax WHERE code = " + modVariable.strShareSearchCodeNumber;
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				lblCodeNumber.Text = Conversions.ToString(sqlDataReader.GetValue(0));
				dtpDate.Value = Conversions.ToDate(Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(1)), "MM/dd/yyyy"));
				txtSingle.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(2)), "#,##0.00");
				txtMarried.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(3)), "#,##0.00");
				txtPerChildren.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(4)), "#,##0.00");
				txtOtherBenefit.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(5)), "#,##0.00");
				txtInsurance.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(6)), "#,##0.00");
				txtAnnualSalaryNonTaxable.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(7)), "#,##0.00");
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
			sqlCommand.CommandText = "SELECT TOP 2 bracket, from_range, to_range FROM Table_Annual_Tax_Detail WHERE ref_code = " + modVariable.strShareSearchCodeNumber + " ORDER BY bracket DESC";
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
		txtSingle.lblAssign = lblSingle;
		txtMarried.lblAssign = lblMarried;
		txtPerChildren.lblAssign = lblPerChildren;
		txtOtherBenefit.lblAssign = lblOtherBenefit;
		txtInsurance.lblAssign = lblInsurance;
		txtAnnualSalaryNonTaxable.lblAssign = lblAnnualSalaryNonTaxable;
		txtFrom.lblAssign = lblFrom;
		txtTo.lblAssign = lblFrom;
		txtTaxDue.lblAssign = lblTaxDue;
		txtPercentOver.lblAssign = lblPercentOver;
		GridFill(0m);
		dtpDate.Value = DateAndTime.Now;
	}
}
