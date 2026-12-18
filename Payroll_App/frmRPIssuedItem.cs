using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Payroll_App;

[DesignerGenerated]
public class frmRPIssuedItem : frmOK
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("grpDateRange")]
	private GroupBox _grpDateRange;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFrom")]
	private Label _lblFrom;

	[CompilerGenerated]
	[AccessedThroughProperty("lblTo")]
	private Label _lblTo;

	[CompilerGenerated]
	[AccessedThroughProperty("lblEmployee")]
	private Label _lblEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCodeData")]
	private Label _lblCodeData;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbEmployee")]
	private ComboBox _cmbEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpTo")]
	private DateTimePicker _dtpTo;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpFrom")]
	private DateTimePicker _dtpFrom;

	[CompilerGenerated]
	[AccessedThroughProperty("btnSearchEmployee")]
	private ccSearchButton _btnSearchEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("grpType")]
	private GroupBox _grpType;

	[CompilerGenerated]
	[AccessedThroughProperty("optEmployee")]
	private RadioButton _optEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("optItem")]
	private RadioButton _optItem;

	[CompilerGenerated]
	[AccessedThroughProperty("lblProduct")]
	private Label _lblProduct;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbItem")]
	private ComboBox _cmbItem;

	[CompilerGenerated]
	[AccessedThroughProperty("lblItemCode")]
	private Label _lblItemCode;

	[CompilerGenerated]
	[AccessedThroughProperty("optDate")]
	private RadioButton _optDate;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlEmployee")]
	private Panel _pnlEmployee;

	private bool blnPass;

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

	internal virtual GroupBox grpDateRange
	{
		[CompilerGenerated]
		get
		{
			return _grpDateRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpDateRange = value;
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

	internal virtual Label lblCodeData
	{
		[CompilerGenerated]
		get
		{
			return _lblCodeData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCodeData = value;
		}
	}

	internal virtual ComboBox cmbEmployee
	{
		[CompilerGenerated]
		get
		{
			return _cmbEmployee;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = cmbEmployee_SelectedValueChanged;
			ComboBox comboBox = _cmbEmployee;
			if (comboBox != null)
			{
				comboBox.SelectedValueChanged -= value2;
			}
			_cmbEmployee = value;
			comboBox = _cmbEmployee;
			if (comboBox != null)
			{
				comboBox.SelectedValueChanged += value2;
			}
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

	internal virtual ccSearchButton btnSearchEmployee
	{
		[CompilerGenerated]
		get
		{
			return _btnSearchEmployee;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnSearchEmployee_Click;
			ccSearchButton ccSearchButton2 = _btnSearchEmployee;
			if (ccSearchButton2 != null)
			{
				ccSearchButton2.Click -= value2;
			}
			_btnSearchEmployee = value;
			ccSearchButton2 = _btnSearchEmployee;
			if (ccSearchButton2 != null)
			{
				ccSearchButton2.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpType
	{
		[CompilerGenerated]
		get
		{
			return _grpType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpType = value;
		}
	}

	internal virtual RadioButton optEmployee
	{
		[CompilerGenerated]
		get
		{
			return _optEmployee;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optEmployee_CheckedChanged;
			RadioButton radioButton = _optEmployee;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optEmployee = value;
			radioButton = _optEmployee;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optItem
	{
		[CompilerGenerated]
		get
		{
			return _optItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optItem_CheckedChanged;
			RadioButton radioButton = _optItem;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optItem = value;
			radioButton = _optItem;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label lblProduct
	{
		[CompilerGenerated]
		get
		{
			return _lblProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblProduct = value;
		}
	}

	internal virtual ComboBox cmbItem
	{
		[CompilerGenerated]
		get
		{
			return _cmbItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = cmbItem_SelectedValueChanged;
			ComboBox comboBox = _cmbItem;
			if (comboBox != null)
			{
				comboBox.SelectedValueChanged -= value2;
			}
			_cmbItem = value;
			comboBox = _cmbItem;
			if (comboBox != null)
			{
				comboBox.SelectedValueChanged += value2;
			}
		}
	}

	internal virtual Label lblItemCode
	{
		[CompilerGenerated]
		get
		{
			return _lblItemCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblItemCode = value;
		}
	}

	internal virtual RadioButton optDate
	{
		[CompilerGenerated]
		get
		{
			return _optDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optDate_CheckedChanged;
			RadioButton radioButton = _optDate;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optDate = value;
			radioButton = _optDate;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual Panel pnlEmployee
	{
		[CompilerGenerated]
		get
		{
			return _pnlEmployee;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlEmployee = value;
		}
	}

	public frmRPIssuedItem()
	{
		Activated += frmRPIssuedItem_Activated;
		Load += frmRPIssuedItem_Load;
		blnPass = true;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payroll_App.frmRPIssuedItem));
		this._pnlData = new System.Windows.Forms.Panel();
		this._btnSearchEmployee = new Payroll_App.ccSearchButton();
		this._lblCodeData = new System.Windows.Forms.Label();
		this._lblCode = new System.Windows.Forms.Label();
		this._grpDateRange = new System.Windows.Forms.GroupBox();
		this._dtpTo = new System.Windows.Forms.DateTimePicker();
		this._dtpFrom = new System.Windows.Forms.DateTimePicker();
		this._lblFrom = new System.Windows.Forms.Label();
		this._lblTo = new System.Windows.Forms.Label();
		this._grpType = new System.Windows.Forms.GroupBox();
		this._optDate = new System.Windows.Forms.RadioButton();
		this._optEmployee = new System.Windows.Forms.RadioButton();
		this._optItem = new System.Windows.Forms.RadioButton();
		this._cmbEmployee = new System.Windows.Forms.ComboBox();
		this._lblEmployee = new System.Windows.Forms.Label();
		this._cmbItem = new System.Windows.Forms.ComboBox();
		this._lblProduct = new System.Windows.Forms.Label();
		this._lblItemCode = new System.Windows.Forms.Label();
		this._pnlEmployee = new System.Windows.Forms.Panel();
		this._pnlData.SuspendLayout();
		this._grpDateRange.SuspendLayout();
		this._grpType.SuspendLayout();
		this._pnlEmployee.SuspendLayout();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(448, 238);
		this.btnOK.Margin = new System.Windows.Forms.Padding(4);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(505, 12);
		this.btnClose.Margin = new System.Windows.Forms.Padding(4);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(473, 12);
		this.btnMinimize.Margin = new System.Windows.Forms.Padding(4);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Margin = new System.Windows.Forms.Padding(4);
		this.btnTitle.Size = new System.Drawing.Size(453, 25);
		this.btnTitle.Text = " REPORT - ISSUED ITEM";
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._grpDateRange);
		this._pnlData.Controls.Add(this._grpType);
		this._pnlData.Controls.Add(this._pnlEmployee);
		this._pnlData.Location = new System.Drawing.Point(12, 61);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(516, 170);
		this._pnlData.TabIndex = 0;
		this._btnSearchEmployee.BackColor = System.Drawing.Color.Transparent;
		this._btnSearchEmployee.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnSearchEmployee.BackgroundImage");
		this._btnSearchEmployee.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnSearchEmployee.FlatAppearance.BorderSize = 0;
		this._btnSearchEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnSearchEmployee.ForeColor = System.Drawing.Color.Black;
		this._btnSearchEmployee.Location = new System.Drawing.Point(65, 35);
		this._btnSearchEmployee.Name = "btnSearchEmployee";
		this._btnSearchEmployee.Size = new System.Drawing.Size(24, 24);
		this._btnSearchEmployee.TabIndex = 2;
		this._btnSearchEmployee.Text = "                                       &S";
		this._btnSearchEmployee.UseVisualStyleBackColor = false;
		this._lblCodeData.BackColor = System.Drawing.Color.White;
		this._lblCodeData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblCodeData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCodeData.ForeColor = System.Drawing.Color.Black;
		this._lblCodeData.Location = new System.Drawing.Point(0, 38);
		this._lblCodeData.Name = "lblCodeData";
		this._lblCodeData.Size = new System.Drawing.Size(59, 23);
		this._lblCodeData.TabIndex = 405;
		this._lblCodeData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblCode.BackColor = System.Drawing.Color.Transparent;
		this._lblCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCode.ForeColor = System.Drawing.Color.Black;
		this._lblCode.Location = new System.Drawing.Point(0, 12);
		this._lblCode.Name = "lblCode";
		this._lblCode.Size = new System.Drawing.Size(59, 21);
		this._lblCode.TabIndex = 406;
		this._lblCode.Text = "Code";
		this._lblCode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._grpDateRange.Controls.Add(this._dtpTo);
		this._grpDateRange.Controls.Add(this._dtpFrom);
		this._grpDateRange.Controls.Add(this._lblFrom);
		this._grpDateRange.Controls.Add(this._lblTo);
		this._grpDateRange.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpDateRange.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpDateRange.Location = new System.Drawing.Point(15, 11);
		this._grpDateRange.Name = "grpDateRange";
		this._grpDateRange.Size = new System.Drawing.Size(284, 78);
		this._grpDateRange.TabIndex = 0;
		this._grpDateRange.TabStop = false;
		this._grpDateRange.Text = "Date Range";
		this._dtpTo.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpTo.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpTo.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpTo.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpTo.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpTo.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpTo.CustomFormat = "MM/dd/yyyy";
		this._dtpTo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpTo.Location = new System.Drawing.Point(180, 33);
		this._dtpTo.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
		this._dtpTo.Name = "dtpTo";
		this._dtpTo.Size = new System.Drawing.Size(90, 23);
		this._dtpTo.TabIndex = 1;
		this._dtpTo.Value = new System.DateTime(2017, 10, 19, 0, 0, 0, 0);
		this._dtpFrom.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpFrom.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpFrom.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpFrom.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpFrom.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpFrom.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpFrom.CustomFormat = "MM/dd/yyyy";
		this._dtpFrom.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpFrom.Location = new System.Drawing.Point(59, 33);
		this._dtpFrom.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
		this._dtpFrom.Name = "dtpFrom";
		this._dtpFrom.Size = new System.Drawing.Size(90, 23);
		this._dtpFrom.TabIndex = 0;
		this._dtpFrom.Value = new System.DateTime(2017, 10, 19, 0, 0, 0, 0);
		this._lblFrom.AutoSize = true;
		this._lblFrom.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFrom.ForeColor = System.Drawing.Color.Black;
		this._lblFrom.Location = new System.Drawing.Point(15, 37);
		this._lblFrom.Name = "lblFrom";
		this._lblFrom.Size = new System.Drawing.Size(36, 15);
		this._lblFrom.TabIndex = 90;
		this._lblFrom.Text = "From";
		this._lblTo.AutoSize = true;
		this._lblTo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblTo.ForeColor = System.Drawing.Color.Black;
		this._lblTo.Location = new System.Drawing.Point(155, 37);
		this._lblTo.Name = "lblTo";
		this._lblTo.Size = new System.Drawing.Size(19, 15);
		this._lblTo.TabIndex = 88;
		this._lblTo.Text = "To";
		this._grpType.Controls.Add(this._optDate);
		this._grpType.Controls.Add(this._optEmployee);
		this._grpType.Controls.Add(this._optItem);
		this._grpType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpType.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpType.Location = new System.Drawing.Point(305, 11);
		this._grpType.Name = "grpType";
		this._grpType.Size = new System.Drawing.Size(188, 78);
		this._grpType.TabIndex = 1;
		this._grpType.TabStop = false;
		this._grpType.Text = "Group By";
		this._optDate.AutoSize = true;
		this._optDate.Checked = true;
		this._optDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optDate.ForeColor = System.Drawing.Color.Black;
		this._optDate.Location = new System.Drawing.Point(26, 24);
		this._optDate.Name = "optDate";
		this._optDate.Size = new System.Drawing.Size(51, 19);
		this._optDate.TabIndex = 0;
		this._optDate.TabStop = true;
		this._optDate.Text = "Date";
		this._optDate.UseVisualStyleBackColor = true;
		this._optEmployee.AutoSize = true;
		this._optEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optEmployee.ForeColor = System.Drawing.Color.Black;
		this._optEmployee.Location = new System.Drawing.Point(26, 49);
		this._optEmployee.Name = "optEmployee";
		this._optEmployee.Size = new System.Drawing.Size(79, 19);
		this._optEmployee.TabIndex = 1;
		this._optEmployee.Text = "Employee";
		this._optEmployee.UseVisualStyleBackColor = true;
		this._optItem.AutoSize = true;
		this._optItem.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optItem.ForeColor = System.Drawing.Color.Black;
		this._optItem.Location = new System.Drawing.Point(112, 23);
		this._optItem.Name = "optItem";
		this._optItem.Size = new System.Drawing.Size(51, 19);
		this._optItem.TabIndex = 2;
		this._optItem.Text = "Item";
		this._optItem.UseVisualStyleBackColor = true;
		this._cmbEmployee.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbEmployee.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbEmployee.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbEmployee.DisplayMember = "name";
		this._cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbEmployee.ForeColor = System.Drawing.Color.Black;
		this._cmbEmployee.Location = new System.Drawing.Point(95, 36);
		this._cmbEmployee.Name = "cmbEmployee";
		this._cmbEmployee.Size = new System.Drawing.Size(383, 23);
		this._cmbEmployee.TabIndex = 3;
		this._cmbEmployee.ValueMember = "code";
		this._lblEmployee.BackColor = System.Drawing.Color.Transparent;
		this._lblEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEmployee.ForeColor = System.Drawing.Color.Black;
		this._lblEmployee.Location = new System.Drawing.Point(95, 12);
		this._lblEmployee.Name = "lblEmployee";
		this._lblEmployee.Size = new System.Drawing.Size(383, 21);
		this._lblEmployee.TabIndex = 404;
		this._lblEmployee.Text = "Employee";
		this._lblEmployee.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._cmbItem.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbItem.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbItem.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbItem.DisplayMember = "name";
		this._cmbItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbItem.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbItem.ForeColor = System.Drawing.Color.Black;
		this._cmbItem.Location = new System.Drawing.Point(95, 38);
		this._cmbItem.Name = "cmbItem";
		this._cmbItem.Size = new System.Drawing.Size(383, 23);
		this._cmbItem.TabIndex = 4;
		this._cmbItem.ValueMember = "code";
		this._cmbItem.Visible = false;
		this._lblProduct.BackColor = System.Drawing.Color.Transparent;
		this._lblProduct.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblProduct.Location = new System.Drawing.Point(95, 13);
		this._lblProduct.Name = "lblProduct";
		this._lblProduct.Size = new System.Drawing.Size(383, 21);
		this._lblProduct.TabIndex = 410;
		this._lblProduct.Text = "Item";
		this._lblProduct.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblProduct.Visible = false;
		this._lblItemCode.BackColor = System.Drawing.Color.White;
		this._lblItemCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblItemCode.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblItemCode.Location = new System.Drawing.Point(0, 38);
		this._lblItemCode.Name = "lblItemCode";
		this._lblItemCode.Size = new System.Drawing.Size(59, 23);
		this._lblItemCode.TabIndex = 411;
		this._lblItemCode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblItemCode.Visible = false;
		this._pnlEmployee.Controls.Add(this._btnSearchEmployee);
		this._pnlEmployee.Controls.Add(this._lblCode);
		this._pnlEmployee.Controls.Add(this._cmbItem);
		this._pnlEmployee.Controls.Add(this._lblCodeData);
		this._pnlEmployee.Controls.Add(this._lblProduct);
		this._pnlEmployee.Controls.Add(this._lblEmployee);
		this._pnlEmployee.Controls.Add(this._lblItemCode);
		this._pnlEmployee.Controls.Add(this._cmbEmployee);
		this._pnlEmployee.Location = new System.Drawing.Point(15, 95);
		this._pnlEmployee.Name = "pnlEmployee";
		this._pnlEmployee.Size = new System.Drawing.Size(478, 70);
		this._pnlEmployee.TabIndex = 76;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(542, 276);
		base.Controls.Add(this._pnlData);
		base.Margin = new System.Windows.Forms.Padding(4);
		base.Name = "frmRPIssuedItem";
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		this._pnlData.ResumeLayout(false);
		this._grpDateRange.ResumeLayout(false);
		this._grpDateRange.PerformLayout();
		this._grpType.ResumeLayout(false);
		this._grpType.PerformLayout();
		this._pnlEmployee.ResumeLayout(false);
		base.ResumeLayout(false);
	}

	public override void ProcessOK()
	{
		frmRPViewerReport frmRPViewerReport2 = new frmRPViewerReport();
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string text = "";
		string text2 = "";
		blnPass = true;
		DateTime dateTime = Conversions.ToDate(Strings.Format(dtpFrom.Value, "MM/dd/yyyy"));
		DateTime dateTime2 = Conversions.ToDate(Strings.Format(dtpTo.Value, "MM/dd/yyyy"));
		if (DateTime.Compare(dateTime, dateTime2) > 0)
		{
			blnPass = false;
			modMessages.DateEarlyError("FROM", "TO");
			dtpFrom.Focus();
		}
		if (!blnPass)
		{
			return;
		}
		text2 = "CONVERT(date, [date])  BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "'";
		if (optDate.Checked)
		{
			text = "SELECT * FROM Issue_Item WHERE state <> 1 AND " + text2;
		}
		else
		{
			text = ((!optEmployee.Checked) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT * FROM Issue_Item_Detail INNER JOIN Issue_Item ON Issue_Item_Detail.form_no = Issue_Item.form_no WHERE Issue_Item_Detail.item_code = ", cmbItem.SelectedValue), " AND state <> 1 AND "), text2)) : Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT * FROM Issue_Item WHERE employee_code = ", cmbEmployee.SelectedValue), " AND state <> 1 AND "), text2)));
		}
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = text;
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (!sqlDataReader.Read())
		{
			blnPass = false;
		}
		else
		{
			blnPass = true;
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		Enabled = false;
		if (blnPass)
		{
			frmRPViewerReport2.strReportForm = "frmRPIssuedItem";
			frmRPViewerReport2.strReportSubTitle = "(" + Strings.Format(dtpFrom.Value, "MM/dd/yyyy") + "-" + Strings.Format(dtpTo.Value, "MM/dd/yyyy") + ")";
			if (optDate.Checked)
			{
				frmRPViewerReport2.strReportType = "DATE";
				frmRPViewerReport2.strReportArraySql[0] = "SELECT form_no, date, RTRIM(Employee.last_name) + ', ' + RTRIM(Employee.first_name) + ' ' + RTRIM(Employee.middle_name) + ' ' + RTRIM(Employee.suffix) AS employee_name, RTRIM(remark) AS remark, total_amount, CASE state WHEN 0 THEN '' WHEN 1 THEN '' END AS state, RTRIM([User].alias) AS encoded_by FROM Issue_Item INNER JOIN Employee ON Issue_Item.employee_code = Employee.code INNER JOIN [User] ON Issue_Item.encoded_by = [User].code WHERE state <> 1 AND " + text2;
				frmRPViewerReport2.strReportArrayTable[0] = "Issue_Item";
				frmRPViewerReport2.strReportArraySql[1] = "SELECT Issue_Item_Detail.form_no, item_code, Item.name AS item_name, unit_measure, qty, Issue_Item_Detail.cost, amount, Issue_Item_Detail.remark FROM Item INNER JOIN Issue_Item_Detail ON Item.code = Issue_Item_Detail.item_code INNER JOIN Issue_Item ON Issue_Item_Detail.form_no = Issue_Item.form_no WHERE state <> 1 AND " + text2;
				frmRPViewerReport2.strReportArrayTable[1] = "Issue_Item_Detail";
			}
			else if (optEmployee.Checked)
			{
				frmRPViewerReport2.strReportType = "EMPLOYEE";
				frmRPViewerReport2.strReportArraySql[0] = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT form_no, date, RTRIM(Employee.last_name) + ', ' + RTRIM(Employee.first_name) + ' ' + RTRIM(Employee.middle_name) + ' ' + RTRIM(Employee.suffix) AS employee_name, RTRIM(remark) AS remark, total_amount, CASE state WHEN 0 THEN '' WHEN 1 THEN '' END AS state, RTRIM([User].alias) AS encoded_by FROM Issue_Item INNER JOIN Employee ON Issue_Item.employee_code = Employee.code INNER JOIN [User] ON Issue_Item.encoded_by = [User].code WHERE employee_code = ", cmbEmployee.SelectedValue), " AND state <> 1 AND "), text2));
				frmRPViewerReport2.strReportArrayTable[0] = "Issue_Item";
				frmRPViewerReport2.strReportArraySql[1] = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT Issue_Item_Detail.form_no, item_code, Item.name AS item_name, unit_measure, qty, Issue_Item_Detail.cost, amount, Issue_Item_Detail.remark FROM Item INNER JOIN Issue_Item_Detail ON Item.code = Issue_Item_Detail.item_code INNER JOIN Issue_Item ON Issue_Item_Detail.form_no = Issue_Item.form_no WHERE employee_code = ", cmbEmployee.SelectedValue), " AND state <> 1 AND "), text2));
				frmRPViewerReport2.strReportArrayTable[1] = "Issue_Item_Detail";
			}
			else
			{
				frmRPViewerReport2.strReportType = "ITEM";
				frmRPViewerReport2.strReportArraySql[0] = "SELECT form_no, date, RTRIM(Employee.last_name) + ', ' + RTRIM(Employee.first_name) + ' ' + RTRIM(Employee.middle_name) + ' ' + RTRIM(Employee.suffix) AS employee_name, RTRIM(remark) AS remark, total_amount, CASE state WHEN 0 THEN '' WHEN 1 THEN '' END AS state, RTRIM([User].alias) AS encoded_by FROM Issue_Item INNER JOIN Employee ON Issue_Item.employee_code = Employee.code INNER JOIN [User] ON Issue_Item.encoded_by = [User].code WHERE state <> 1 AND " + text2;
				frmRPViewerReport2.strReportArrayTable[0] = "Issue_Item";
				frmRPViewerReport2.strReportArraySql[1] = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT Issue_Item_Detail.form_no, item_code, Item.name AS item_name, unit_measure, qty, Issue_Item_Detail.cost, amount, Issue_Item_Detail.remark FROM Item INNER JOIN Issue_Item_Detail ON Item.code = Issue_Item_Detail.item_code INNER JOIN Issue_Item ON Issue_Item_Detail.form_no = Issue_Item.form_no WHERE Issue_Item_Detail.item_code = ", cmbItem.SelectedValue), " AND state <> 1 AND "), text2));
				frmRPViewerReport2.strReportArrayTable[1] = "Issue_Item_Detail";
			}
			frmRPViewerReport2.dblReportArrayNumber = 1m;
			frmRPViewerReport2.strFormType = "REPORT";
			frmRPViewerReport2.blnNeedRunSQL = true;
			frmRPViewerReport2.Show();
			frmRPViewerReport2.ProcessReport();
		}
		else
		{
			Enabled = true;
			modMessages.NoRecordInfo();
		}
		Enabled = true;
	}

	private void ProcessSearchEmployee()
	{
		frmSearchEmployee frmSearchEmployee2 = new frmSearchEmployee();
		frmSearchEmployee2.strCurrentForm = "ISSUE ITEM";
		AddOwnedForm(frmSearchEmployee2);
		frmSearchEmployee2.ShowDialog();
	}

	private void btnSearchEmployee_Click(object sender, EventArgs e)
	{
		ProcessSearchEmployee();
	}

	private void cmbEmployee_SelectedValueChanged(object sender, EventArgs e)
	{
		lblCodeData.Text = Conversions.ToString(cmbEmployee.SelectedValue);
	}

	private void cmbItem_SelectedValueChanged(object sender, EventArgs e)
	{
		if (cmbItem.Items.Count > 0)
		{
			lblItemCode.Text = Conversions.ToString(cmbItem.SelectedValue);
		}
		else
		{
			lblItemCode.Text = "";
		}
	}

	private void frmRPIssuedItem_Activated(object sender, EventArgs e)
	{
		if (Operators.CompareString(modVariable.strShareSearchEmployeeCodeNumber, "", TextCompare: false) != 0)
		{
			cmbEmployee.SelectedValue = modVariable.strShareSearchEmployeeCodeNumber;
			modVariable.strShareSearchEmployeeCodeNumber = "";
		}
	}

	private void frmRPIssuedItem_Load(object sender, EventArgs e)
	{
		ComboBox o = cmbEmployee;
		modFunctions.FillGlobalCombo("Employee", ref o, "", "", "");
		cmbEmployee = o;
		o = cmbItem;
		modFunctions.FillGlobalCombo("Item", ref o, "", "", "");
		cmbItem = o;
		dtpFrom.Value = DateAndTime.Now;
		dtpTo.Value = DateAndTime.Now;
	}

	private void optDate_CheckedChanged(object sender, EventArgs e)
	{
		if (optDate.Checked)
		{
			pnlEmployee.Enabled = false;
		}
	}

	private void optEmployee_CheckedChanged(object sender, EventArgs e)
	{
		if (optEmployee.Checked)
		{
			pnlEmployee.Enabled = true;
			lblCodeData.Visible = true;
			lblEmployee.Visible = true;
			cmbEmployee.Visible = true;
			btnSearchEmployee.Visible = true;
			lblItemCode.Visible = false;
			lblProduct.Visible = false;
			cmbItem.Visible = false;
		}
	}

	private void optItem_CheckedChanged(object sender, EventArgs e)
	{
		if (optItem.Checked)
		{
			pnlEmployee.Enabled = true;
			lblCodeData.Visible = false;
			lblEmployee.Visible = false;
			cmbEmployee.Visible = false;
			btnSearchEmployee.Visible = false;
			lblItemCode.Visible = true;
			lblProduct.Visible = true;
			cmbItem.Visible = true;
		}
	}
}
