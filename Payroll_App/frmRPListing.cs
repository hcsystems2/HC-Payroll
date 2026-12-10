using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Payroll_App;

[DesignerGenerated]
public class frmRPListing : frmOK
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("grpType")]
	private GroupBox _grpType;

	[CompilerGenerated]
	[AccessedThroughProperty("grpDateRange")]
	private GroupBox _grpDateRange;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbType")]
	private ComboBox _cmbType;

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
	[AccessedThroughProperty("grpEmployee")]
	private GroupBox _grpEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("lblType")]
	private Label _lblType;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDate")]
	private Label _lblDate;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpDate")]
	private DateTimePicker _dtpDate;

	[CompilerGenerated]
	[AccessedThroughProperty("btnSearchEmployee")]
	private ccSearchButton _btnSearchEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("grpFile")]
	private GroupBox _grpFile;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFilePath")]
	private Label _lblFilePath;

	[CompilerGenerated]
	[AccessedThroughProperty("txtFilePath")]
	private ccTextBox _txtFilePath;

	[CompilerGenerated]
	[AccessedThroughProperty("btnSVPath")]
	private Button _btnSVPath;

	[CompilerGenerated]
	[AccessedThroughProperty("sdlgFile")]
	private SaveFileDialog _sdlgFile;

	[CompilerGenerated]
	[AccessedThroughProperty("grpGroupBy")]
	private GroupBox _grpGroupBy;

	[CompilerGenerated]
	[AccessedThroughProperty("optUnofficial")]
	private RadioButton _optUnofficial;

	[CompilerGenerated]
	[AccessedThroughProperty("optAll")]
	private RadioButton _optAll;

	[CompilerGenerated]
	[AccessedThroughProperty("optOfficial")]
	private RadioButton _optOfficial;

	[CompilerGenerated]
	[AccessedThroughProperty("grpOtherCompany")]
	private GroupBox _grpOtherCompany;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbCompany")]
	private ComboBox _cmbCompany;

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
			EventHandler value2 = cmbType_SelectedIndexChanged;
			ComboBox comboBox = _cmbType;
			if (comboBox != null)
			{
				comboBox.SelectedIndexChanged -= value2;
			}
			_cmbType = value;
			comboBox = _cmbType;
			if (comboBox != null)
			{
				comboBox.SelectedIndexChanged += value2;
			}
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

	internal virtual GroupBox grpEmployee
	{
		[CompilerGenerated]
		get
		{
			return _grpEmployee;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpEmployee = value;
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

	internal virtual GroupBox grpFile
	{
		[CompilerGenerated]
		get
		{
			return _grpFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpFile = value;
		}
	}

	internal virtual Label lblFilePath
	{
		[CompilerGenerated]
		get
		{
			return _lblFilePath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblFilePath = value;
		}
	}

	internal virtual ccTextBox txtFilePath
	{
		[CompilerGenerated]
		get
		{
			return _txtFilePath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtFilePath = value;
		}
	}

	internal virtual Button btnSVPath
	{
		[CompilerGenerated]
		get
		{
			return _btnSVPath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnSVPath_Click;
			Button button = _btnSVPath;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnSVPath = value;
			button = _btnSVPath;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual SaveFileDialog sdlgFile
	{
		[CompilerGenerated]
		get
		{
			return _sdlgFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_sdlgFile = value;
		}
	}

	internal virtual GroupBox grpGroupBy
	{
		[CompilerGenerated]
		get
		{
			return _grpGroupBy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpGroupBy = value;
		}
	}

	internal virtual RadioButton optUnofficial
	{
		[CompilerGenerated]
		get
		{
			return _optUnofficial;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optUnofficial = value;
		}
	}

	internal virtual RadioButton optAll
	{
		[CompilerGenerated]
		get
		{
			return _optAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optAll = value;
		}
	}

	internal virtual RadioButton optOfficial
	{
		[CompilerGenerated]
		get
		{
			return _optOfficial;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optOfficial = value;
		}
	}

	internal virtual GroupBox grpOtherCompany
	{
		[CompilerGenerated]
		get
		{
			return _grpOtherCompany;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpOtherCompany = value;
		}
	}

	internal virtual ComboBox cmbCompany
	{
		[CompilerGenerated]
		get
		{
			return _cmbCompany;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbCompany = value;
		}
	}

	public frmRPListing()
	{
		Activated += frmRPListing_Activated;
		Load += frmRPListing_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payroll_App.frmRPListing));
		this._pnlData = new System.Windows.Forms.Panel();
		this._grpGroupBy = new System.Windows.Forms.GroupBox();
		this._optUnofficial = new System.Windows.Forms.RadioButton();
		this._optAll = new System.Windows.Forms.RadioButton();
		this._optOfficial = new System.Windows.Forms.RadioButton();
		this._grpType = new System.Windows.Forms.GroupBox();
		this._lblType = new System.Windows.Forms.Label();
		this._cmbType = new System.Windows.Forms.ComboBox();
		this._grpDateRange = new System.Windows.Forms.GroupBox();
		this._lblDate = new System.Windows.Forms.Label();
		this._dtpDate = new System.Windows.Forms.DateTimePicker();
		this._grpFile = new System.Windows.Forms.GroupBox();
		this._lblFilePath = new System.Windows.Forms.Label();
		this._txtFilePath = new Payroll_App.ccTextBox();
		this._btnSVPath = new System.Windows.Forms.Button();
		this._grpEmployee = new System.Windows.Forms.GroupBox();
		this._btnSearchEmployee = new Payroll_App.ccSearchButton();
		this._lblCodeData = new System.Windows.Forms.Label();
		this._lblCode = new System.Windows.Forms.Label();
		this._lblEmployee = new System.Windows.Forms.Label();
		this._cmbEmployee = new System.Windows.Forms.ComboBox();
		this._sdlgFile = new System.Windows.Forms.SaveFileDialog();
		this._grpOtherCompany = new System.Windows.Forms.GroupBox();
		this._cmbCompany = new System.Windows.Forms.ComboBox();
		this._pnlData.SuspendLayout();
		this._grpGroupBy.SuspendLayout();
		this._grpType.SuspendLayout();
		this._grpDateRange.SuspendLayout();
		this._grpFile.SuspendLayout();
		this._grpEmployee.SuspendLayout();
		this._grpOtherCompany.SuspendLayout();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(472, 251);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(529, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(499, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(481, 25);
		this.btnTitle.Text = " REPORT - LISTING";
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._grpOtherCompany);
		this._pnlData.Controls.Add(this._grpGroupBy);
		this._pnlData.Controls.Add(this._grpType);
		this._pnlData.Controls.Add(this._grpDateRange);
		this._pnlData.Controls.Add(this._grpFile);
		this._pnlData.Controls.Add(this._grpEmployee);
		this._pnlData.Location = new System.Drawing.Point(12, 60);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(540, 185);
		this._pnlData.TabIndex = 0;
		this._grpGroupBy.Controls.Add(this._optUnofficial);
		this._grpGroupBy.Controls.Add(this._optAll);
		this._grpGroupBy.Controls.Add(this._optOfficial);
		this._grpGroupBy.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpGroupBy.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpGroupBy.Location = new System.Drawing.Point(96, 90);
		this._grpGroupBy.Name = "grpGroupBy";
		this._grpGroupBy.Size = new System.Drawing.Size(347, 79);
		this._grpGroupBy.TabIndex = 4;
		this._grpGroupBy.TabStop = false;
		this._grpGroupBy.Text = "Group By";
		this._optUnofficial.AutoSize = true;
		this._optUnofficial.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optUnofficial.ForeColor = System.Drawing.Color.Black;
		this._optUnofficial.Location = new System.Drawing.Point(194, 30);
		this._optUnofficial.Name = "optUnofficial";
		this._optUnofficial.Size = new System.Drawing.Size(103, 19);
		this._optUnofficial.TabIndex = 2;
		this._optUnofficial.Text = "Unofficial Only";
		this._optUnofficial.UseVisualStyleBackColor = true;
		this._optAll.AutoSize = true;
		this._optAll.Checked = true;
		this._optAll.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optAll.ForeColor = System.Drawing.Color.Black;
		this._optAll.Location = new System.Drawing.Point(50, 30);
		this._optAll.Name = "optAll";
		this._optAll.Size = new System.Drawing.Size(39, 19);
		this._optAll.TabIndex = 0;
		this._optAll.TabStop = true;
		this._optAll.Text = "All";
		this._optAll.UseVisualStyleBackColor = true;
		this._optOfficial.AutoSize = true;
		this._optOfficial.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optOfficial.ForeColor = System.Drawing.Color.Black;
		this._optOfficial.Location = new System.Drawing.Point(98, 30);
		this._optOfficial.Name = "optOfficial";
		this._optOfficial.Size = new System.Drawing.Size(90, 19);
		this._optOfficial.TabIndex = 1;
		this._optOfficial.Text = "Official Only";
		this._optOfficial.UseVisualStyleBackColor = true;
		this._grpType.Controls.Add(this._lblType);
		this._grpType.Controls.Add(this._cmbType);
		this._grpType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpType.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpType.Location = new System.Drawing.Point(64, 5);
		this._grpType.Name = "grpType";
		this._grpType.Size = new System.Drawing.Size(281, 79);
		this._grpType.TabIndex = 0;
		this._grpType.TabStop = false;
		this._grpType.Text = "Type";
		this._lblType.BackColor = System.Drawing.Color.Transparent;
		this._lblType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblType.ForeColor = System.Drawing.Color.Black;
		this._lblType.Location = new System.Drawing.Point(17, 19);
		this._lblType.Name = "lblType";
		this._lblType.Size = new System.Drawing.Size(247, 18);
		this._lblType.TabIndex = 407;
		this._lblType.Text = "Type";
		this._lblType.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._cmbType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbType.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbType.DisplayMember = "name";
		this._cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbType.ForeColor = System.Drawing.Color.Black;
		this._cmbType.Items.AddRange(new object[11]
		{
			"Adjustment", "Benefit", "Birthdate", "Employee Employment History List", "Employee Salary Rate List", "Employee Summary Style 1", "Employee Summary Style 2", "Employee Summary Style Excel", "Employee Detail", "Employee Reference",
			"Item"
		});
		this._cmbType.Location = new System.Drawing.Point(17, 41);
		this._cmbType.Name = "cmbType";
		this._cmbType.Size = new System.Drawing.Size(247, 23);
		this._cmbType.TabIndex = 0;
		this._cmbType.ValueMember = "code";
		this._grpDateRange.Controls.Add(this._lblDate);
		this._grpDateRange.Controls.Add(this._dtpDate);
		this._grpDateRange.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpDateRange.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpDateRange.Location = new System.Drawing.Point(351, 5);
		this._grpDateRange.Name = "grpDateRange";
		this._grpDateRange.Size = new System.Drawing.Size(123, 79);
		this._grpDateRange.TabIndex = 1;
		this._grpDateRange.TabStop = false;
		this._grpDateRange.Text = "Date";
		this._lblDate.AutoSize = true;
		this._lblDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDate.ForeColor = System.Drawing.Color.Black;
		this._lblDate.Location = new System.Drawing.Point(44, 21);
		this._lblDate.Name = "lblDate";
		this._lblDate.Size = new System.Drawing.Size(33, 15);
		this._lblDate.TabIndex = 85;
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
		this._dtpDate.Location = new System.Drawing.Point(18, 41);
		this._dtpDate.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
		this._dtpDate.Name = "dtpDate";
		this._dtpDate.Size = new System.Drawing.Size(90, 23);
		this._dtpDate.TabIndex = 0;
		this._grpFile.Controls.Add(this._lblFilePath);
		this._grpFile.Controls.Add(this._txtFilePath);
		this._grpFile.Controls.Add(this._btnSVPath);
		this._grpFile.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpFile.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpFile.Location = new System.Drawing.Point(15, 90);
		this._grpFile.Name = "grpFile";
		this._grpFile.Size = new System.Drawing.Size(510, 79);
		this._grpFile.TabIndex = 3;
		this._grpFile.TabStop = false;
		this._grpFile.Text = "File";
		this._grpFile.Visible = false;
		this._lblFilePath.AutoSize = true;
		this._lblFilePath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFilePath.ForeColor = System.Drawing.Color.Gray;
		this._lblFilePath.Location = new System.Drawing.Point(17, 38);
		this._lblFilePath.Name = "lblFilePath";
		this._lblFilePath.Size = new System.Drawing.Size(54, 15);
		this._lblFilePath.TabIndex = 108;
		this._lblFilePath.Text = "File Path";
		this._txtFilePath.BackColor = System.Drawing.Color.White;
		this._txtFilePath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtFilePath.ForeColor = System.Drawing.Color.Black;
		this._txtFilePath.Location = new System.Drawing.Point(82, 35);
		this._txtFilePath.MaxLength = 500;
		this._txtFilePath.Name = "txtFilePath";
		this._txtFilePath.ReadOnly = true;
		this._txtFilePath.Size = new System.Drawing.Size(377, 23);
		this._txtFilePath.TabIndex = 106;
		this._btnSVPath.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnSVPath.FlatAppearance.BorderSize = 0;
		this._btnSVPath.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnSVPath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnSVPath.ForeColor = System.Drawing.Color.Black;
		this._btnSVPath.Location = new System.Drawing.Point(465, 35);
		this._btnSVPath.Name = "btnSVPath";
		this._btnSVPath.Size = new System.Drawing.Size(30, 23);
		this._btnSVPath.TabIndex = 107;
		this._btnSVPath.Text = "...";
		this._btnSVPath.UseVisualStyleBackColor = false;
		this._grpEmployee.Controls.Add(this._btnSearchEmployee);
		this._grpEmployee.Controls.Add(this._lblCodeData);
		this._grpEmployee.Controls.Add(this._lblCode);
		this._grpEmployee.Controls.Add(this._lblEmployee);
		this._grpEmployee.Controls.Add(this._cmbEmployee);
		this._grpEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpEmployee.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpEmployee.Location = new System.Drawing.Point(15, 90);
		this._grpEmployee.Name = "grpEmployee";
		this._grpEmployee.Size = new System.Drawing.Size(510, 79);
		this._grpEmployee.TabIndex = 2;
		this._grpEmployee.TabStop = false;
		this._grpEmployee.Text = "Employee";
		this._btnSearchEmployee.BackColor = System.Drawing.Color.Transparent;
		this._btnSearchEmployee.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnSearchEmployee.BackgroundImage");
		this._btnSearchEmployee.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnSearchEmployee.FlatAppearance.BorderSize = 0;
		this._btnSearchEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnSearchEmployee.ForeColor = System.Drawing.Color.Black;
		this._btnSearchEmployee.Location = new System.Drawing.Point(82, 40);
		this._btnSearchEmployee.Name = "btnSearchEmployee";
		this._btnSearchEmployee.Size = new System.Drawing.Size(24, 24);
		this._btnSearchEmployee.TabIndex = 0;
		this._btnSearchEmployee.Text = "                                       &S";
		this._btnSearchEmployee.UseVisualStyleBackColor = false;
		this._lblCodeData.BackColor = System.Drawing.Color.White;
		this._lblCodeData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblCodeData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCodeData.ForeColor = System.Drawing.Color.Black;
		this._lblCodeData.Location = new System.Drawing.Point(17, 40);
		this._lblCodeData.Name = "lblCodeData";
		this._lblCodeData.Size = new System.Drawing.Size(59, 23);
		this._lblCodeData.TabIndex = 405;
		this._lblCodeData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblCode.BackColor = System.Drawing.Color.Transparent;
		this._lblCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCode.ForeColor = System.Drawing.Color.Black;
		this._lblCode.Location = new System.Drawing.Point(17, 16);
		this._lblCode.Name = "lblCode";
		this._lblCode.Size = new System.Drawing.Size(59, 21);
		this._lblCode.TabIndex = 406;
		this._lblCode.Text = "Code";
		this._lblCode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblEmployee.BackColor = System.Drawing.Color.Transparent;
		this._lblEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEmployee.ForeColor = System.Drawing.Color.Black;
		this._lblEmployee.Location = new System.Drawing.Point(112, 17);
		this._lblEmployee.Name = "lblEmployee";
		this._lblEmployee.Size = new System.Drawing.Size(383, 21);
		this._lblEmployee.TabIndex = 404;
		this._lblEmployee.Text = "Employee";
		this._lblEmployee.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._cmbEmployee.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbEmployee.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbEmployee.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbEmployee.DisplayMember = "name";
		this._cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbEmployee.ForeColor = System.Drawing.Color.Black;
		this._cmbEmployee.Location = new System.Drawing.Point(112, 41);
		this._cmbEmployee.Name = "cmbEmployee";
		this._cmbEmployee.Size = new System.Drawing.Size(383, 23);
		this._cmbEmployee.TabIndex = 1;
		this._cmbEmployee.ValueMember = "code";
		this._sdlgFile.Filter = "All Files (*.*)|*.*";
		this._grpOtherCompany.Controls.Add(this._cmbCompany);
		this._grpOtherCompany.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpOtherCompany.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpOtherCompany.Location = new System.Drawing.Point(96, 90);
		this._grpOtherCompany.Name = "grpOtherCompany";
		this._grpOtherCompany.Size = new System.Drawing.Size(347, 79);
		this._grpOtherCompany.TabIndex = 5;
		this._grpOtherCompany.TabStop = false;
		this._grpOtherCompany.Text = "Other Company";
		this._cmbCompany.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbCompany.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbCompany.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbCompany.DisplayMember = "name";
		this._cmbCompany.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbCompany.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbCompany.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbCompany.ForeColor = System.Drawing.Color.Black;
		this._cmbCompany.Location = new System.Drawing.Point(19, 29);
		this._cmbCompany.Name = "cmbCompany";
		this._cmbCompany.Size = new System.Drawing.Size(308, 23);
		this._cmbCompany.TabIndex = 111;
		this._cmbCompany.ValueMember = "code";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(565, 286);
		base.Controls.Add(this._pnlData);
		base.Name = "frmRPListing";
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		this._pnlData.ResumeLayout(false);
		this._grpGroupBy.ResumeLayout(false);
		this._grpGroupBy.PerformLayout();
		this._grpType.ResumeLayout(false);
		this._grpDateRange.ResumeLayout(false);
		this._grpDateRange.PerformLayout();
		this._grpFile.ResumeLayout(false);
		this._grpFile.PerformLayout();
		this._grpEmployee.ResumeLayout(false);
		this._grpOtherCompany.ResumeLayout(false);
		base.ResumeLayout(false);
	}

	private void ExcelConvertEmployeeList()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		SqlConnection sqlConnection2 = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand2 = new SqlCommand();
		string text = "";
		string text2 = "";
		int num = 3;
		int num2 = 1;
		string[] array = new string[44]
		{
			"", "A", "B", "C", "D", "E", "F", "G", "H", "I",
			"J", "K", "L", "M", "N", "O", "P", "Q", "R", "S",
			"T", "U", "V", "W", "X", "Y", "Z", "AA", "AB", "AC",
			"AD", "AE", "AF", "AG", "AH", "AI", "AJ", "AK", "AL", "AM",
			"AN", "AO", "AP", "AQ"
		};
		string[] array2 = new string[44]
		{
			"", "", "CODE", "CO. ID.", "ALIAS", "LAST NAME", "FIRST NAME", "MIDDLE NAME", "SUFFIX", "GENDER",
			"BIRTHDATE", "CIVIL STATUS", "PHONE", "EMAIL", "STREET", "CITY/TOWN", "PROVINCE", "ATM NO.", "TIN", "PAGIBIG NO.",
			"PHILHEALTH NO.", "SSS NO.", "UNIFED NO.", "DRIVER LICENSE NO.", "CONTACT NAME", "RELATIONSHIP", "CONTACT NO.", "ADDRESS", "START DATE", "END DATE",
			"STATUS", "DATE", "TYPE", "EEMR", "SALARY", "COLA", "MWE", "REGION", "DEPARTMENT", "COMPANY POSITION",
			"GROUPING", "PER DAY", "PER SEMI", "PER MONTH"
		};
		double[] array3 = new double[44]
		{
			0.0, 6.0, 9.0, 9.0, 13.0, 16.0, 16.0, 16.0, 8.5, 7.3,
			10.0, 13.15, 12.0, 25.0, 40.0, 20.0, 20.0, 20.0, 15.0, 15.0,
			15.0, 15.0, 15.0, 19.0, 20.0, 15.0, 15.0, 18.0, 10.0, 10.0,
			10.0, 12.0, 10.0, 9.0, 10.0, 8.5, 8.5, 8.5, 18.0, 20.0,
			15.0, 15.0, 15.0, 15.0
		};
		string[] array4 = new string[44]
		{
			"", "CENTER", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT", "MIDDLE",
			"MIDDLE", "MIDDLE", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT", "LEFT", "MIDDLE", "MIDDLE",
			"MIDDLE", "MIDDLE", "MIDDLE", "MIDDLE", "LEFT", "LEFT", "LEFT", "LEFT", "MIDDLE", "MIDDLE",
			"MIDDLE", "MIDDLE", "MIDDLE", "RIGHT", "RIGHT", "RIGHT", "MIDDLE", "MIDDLE", "LEFT", "LEFT",
			"MIDDLE", "RIGHT", "RIGHT", "RIGHT"
		};
		bool flag = true;
		text = "SELECT Employee.code, company_id, alias, last_name, first_name, middle_name, suffix, gender, birthdate, CASE civil_status WHEN 'S' THEN 'Single' WHEN 'M' THEN 'Married' WHEN 'W' THEN 'Widowed' END civil_status, phone, email, street, City.name AS city, Province.name As province, atm_no, tin, pagibig, philhealth, sss, unifed, national_id AS driver, emergency_name, emergency_relation, emergency_phone, emergency_address, picture_path FROM Employee INNER JOIN Province ON Employee.province = Province.code INNER JOIN City ON Employee.city = City.code WHERE Employee.code IN (SELECT employee_code FROM Employee_Employment WHERE [start_date] <= '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' AND '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' <= end_date)";
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlConnection2.Open();
		sqlCommand2.Connection = sqlConnection2;
		sqlCommand.CommandText = text;
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		checked
		{
			if (sqlDataReader.Read())
			{
				blnPass = true;
				object objectValue = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Excel.Application"));
				object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Workbooks", new object[0], null, null, null), null, "Add", new object[0], null, null, null));
				object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "Worksheets", new object[1] { 1 }, null, null, null));
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A1" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A1:AQ1" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A2:AQ2" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A3:AQ3" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A2" }, null, null, null), null, "Value", new object[1] { "NO." }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "B2:K2" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "B2" }, null, null, null), null, "Value", new object[1] { "GENERAL INFORMATION" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "L2:M2" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "L2" }, null, null, null), null, "Value", new object[1] { "CONTACT" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "N2:P2" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "N2" }, null, null, null), null, "Value", new object[1] { "CURRENT ADDRESS" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "Q2" }, null, null, null), null, "Value", new object[1] { "BANK" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "R2:W2" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "R2" }, null, null, null), null, "Value", new object[1] { "GOVERNMENT ID" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "X2:AA2" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "X2" }, null, null, null), null, "Value", new object[1] { "EMERGENCY CONTACT" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "AB2:AD2" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "AB2" }, null, null, null), null, "Value", new object[1] { "EMPLOYMENT INFORMATION" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "AE2:AN2" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "AE2" }, null, null, null), null, "Value", new object[1] { "SALARY INFORMATION" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "AO2:AQ2" }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "AO2" }, null, null, null), null, "Value", new object[1] { "DE MINIMIS BENEFIT" }, null, null, OptimisticSet: false, RValueBase: true);
				num = 1;
				do
				{
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "2" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "2" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "2" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "2" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 40 }, null, null, OptimisticSet: false, RValueBase: true);
					num++;
				}
				while (num <= 43);
				num = 1;
				object[] array6;
				bool[] array8;
				do
				{
					object instance = objectValue3;
					object[] array5 = new object[1] { num };
					array6 = array5;
					bool[] array7 = new bool[1] { true };
					array8 = array7;
					object instance2 = NewLateBinding.LateGet(instance, null, "Columns", array5, null, null, array7);
					if (array8[0])
					{
						num = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array6[0]), typeof(int));
					}
					NewLateBinding.LateSetComplex(instance2, null, "ColumnWidth", new object[1] { array3[num] }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "3" }, null, null, null), null, "Value", new object[1] { array2[num] }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "3" }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "3" }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "3" }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "3" }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num] + "3" }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
					num++;
				}
				while (num <= 43);
				num = 4;
				do
				{
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					int num3 = 1;
					do
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num3] + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
						num3++;
					}
					while (num3 <= 43);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { "A" + Conversions.ToString(num) + ":AQ" + Conversions.ToString(num) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					int num4 = 0;
					do
					{
						switch (array4[num4 + 1])
						{
						case "LEFT":
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num4 + 1] + Conversions.ToString(num) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlLeft }, null, null, OptimisticSet: false, RValueBase: true);
							break;
						case "MIDDLE":
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num4 + 1] + Conversions.ToString(num) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
							break;
						case "RIGHT":
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num4 + 1] + Conversions.ToString(num) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlRight }, null, null, OptimisticSet: false, RValueBase: true);
							break;
						}
						int num5 = num4 + 1;
						if (num5 == 1)
						{
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num4 + 1] + Conversions.ToString(num) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num4 + 1] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { num2 }, null, null, OptimisticSet: false, RValueBase: true);
							num2++;
						}
						switch (num4 + 2)
						{
						case 12:
							if (Operators.CompareString(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(num4))), "", TextCompare: false) != 0)
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num4 + 2] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { "'" + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(num4))) }, null, null, OptimisticSet: false, RValueBase: true);
							}
							break;
						case 18:
						case 19:
						case 20:
						case 21:
						case 22:
						case 23:
							if (Operators.CompareString(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(num4))), "", TextCompare: false) != 0)
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num4 + 2] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { "'" + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(num4))) }, null, null, OptimisticSet: false, RValueBase: true);
							}
							break;
						default:
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num4 + 2] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(num4))) }, null, null, OptimisticSet: false, RValueBase: true);
							break;
						}
						num4++;
					}
					while (num4 <= 26);
					text2 = Conversions.ToString(Operators.ConcatenateObject("SELECT start_date, end_date, CASE status WHEN 'O' THEN 'Official' WHEN 'U' THEN 'Unofficial' END AS status FROM Employee_Employment WHERE start_date <= '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' AND '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' <= end_date AND employee_code = ", sqlDataReader.GetValue(0)));
					sqlCommand2.CommandText = text2;
					SqlDataReader sqlDataReader2 = sqlCommand2.ExecuteReader();
					if (sqlDataReader2.Read())
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[28] + Conversions.ToString(num) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[28] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader2.GetValue(0) }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[29] + Conversions.ToString(num) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[29] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader2.GetValue(1) }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[30] + Conversions.ToString(num) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[30] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader2.GetValue(2) }, null, null, OptimisticSet: false, RValueBase: true);
					}
					sqlDataReader2.Close();
					text2 = Conversions.ToString(Operators.ConcatenateObject("SELECT employee_code, [date], [type], eemr, salary, cola, mwe, region, department, company_position, grouping_name, department_code FROM (SELECT ROW_NUMBER() OVER (PARTITION BY employee_code ORDER BY [date] DESC ) AS ranking, employee_code, [date], CASE [type] WHEN 'M' THEN 'Monthly' WHEN 'D' THEN 'Daily' END AS type, eemr, salary, cola, CASE mwe WHEN 'Y' THEN 'Yes' WHEN 'N' THEN 'No' END AS mwe, region, Department.name AS department, company_position, Grouping.name AS grouping_name, Department.code AS department_code FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code INNER JOIN Grouping ON Employee_Salary_Rate.grouping_code = Grouping.code WHERE Employee_Salary_Rate.[date] <= '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "') AS Employee_Salary_Rate WHERE ranking = 1 AND employee_code = ", sqlDataReader.GetValue(0)));
					sqlCommand2.CommandText = text2;
					sqlDataReader2 = sqlCommand2.ExecuteReader();
					if (sqlDataReader2.Read())
					{
						int num6 = 1;
						do
						{
							switch (array4[num6 + 30])
							{
							case "LEFT":
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num6 + 30] + Conversions.ToString(num) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlLeft }, null, null, OptimisticSet: false, RValueBase: true);
								break;
							case "MIDDLE":
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num6 + 30] + Conversions.ToString(num) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
								break;
							case "RIGHT":
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num6 + 30] + Conversions.ToString(num) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlRight }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num6 + 30] + Conversions.ToString(num) }, null, null, null), null, "NumberFormat", new object[1] { "#,##0.00" }, null, null, OptimisticSet: false, RValueBase: true);
								break;
							}
							int num7 = num6 + 30;
							if (unchecked((uint)(num7 - 33)) <= 3u)
							{
								if (modFunctions.GetUserAccessDepartmentIndividual(Conversions.ToInteger(sqlDataReader2.GetValue(11))))
								{
									flag = true;
									NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num6 + 30] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Trim(Conversions.ToString(sqlDataReader2.GetValue(num6))) }, null, null, OptimisticSet: false, RValueBase: true);
								}
								else
								{
									flag = false;
									NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num6 + 30] + Conversions.ToString(num) }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 1 }, null, null, OptimisticSet: false, RValueBase: true);
								}
							}
							else
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num6 + 30] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { Strings.Trim(Conversions.ToString(sqlDataReader2.GetValue(num6))) }, null, null, OptimisticSet: false, RValueBase: true);
							}
							num6++;
						}
						while (num6 <= 10);
					}
					sqlDataReader2.Close();
					text2 = Conversions.ToString(Operators.ConcatenateObject("SELECT SUM(amount) FROM Employee_DeMinimis_Benefit WHERE from_date <= '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' AND '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' <= to_date AND pay_period = 'A' AND employee_code = ", sqlDataReader.GetValue(0)));
					sqlCommand2.CommandText = text2;
					sqlDataReader2 = sqlCommand2.ExecuteReader();
					if (sqlDataReader2.Read())
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[41] + Conversions.ToString(num) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlRight }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[41] + Conversions.ToString(num) }, null, null, null), null, "NumberFormat", new object[1] { "#,##0.00" }, null, null, OptimisticSet: false, RValueBase: true);
						if (flag)
						{
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[41] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader2.GetValue(0) }, null, null, OptimisticSet: false, RValueBase: true);
						}
						else
						{
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[41] + Conversions.ToString(num) }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 1 }, null, null, OptimisticSet: false, RValueBase: true);
						}
					}
					sqlDataReader2.Close();
					text2 = Conversions.ToString(Operators.ConcatenateObject("SELECT SUM(amount) FROM Employee_DeMinimis_Benefit WHERE from_date <= '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' AND '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' <= to_date AND pay_period = 'S' AND employee_code = ", sqlDataReader.GetValue(0)));
					sqlCommand2.CommandText = text2;
					sqlDataReader2 = sqlCommand2.ExecuteReader();
					if (sqlDataReader2.Read())
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[42] + Conversions.ToString(num) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlRight }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[42] + Conversions.ToString(num) }, null, null, null), null, "NumberFormat", new object[1] { "#,##0.00" }, null, null, OptimisticSet: false, RValueBase: true);
						if (flag)
						{
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[42] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader2.GetValue(0) }, null, null, OptimisticSet: false, RValueBase: true);
						}
						else
						{
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[42] + Conversions.ToString(num) }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 1 }, null, null, OptimisticSet: false, RValueBase: true);
						}
					}
					sqlDataReader2.Close();
					text2 = Conversions.ToString(Operators.ConcatenateObject("SELECT SUM(amount) FROM Employee_DeMinimis_Benefit WHERE from_date <= '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' AND '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' <= to_date AND pay_period = 'M' AND employee_code = ", sqlDataReader.GetValue(0)));
					sqlCommand2.CommandText = text2;
					sqlDataReader2 = sqlCommand2.ExecuteReader();
					if (sqlDataReader2.Read())
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[43] + Conversions.ToString(num) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlRight }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[43] + Conversions.ToString(num) }, null, null, null), null, "NumberFormat", new object[1] { "#,##0.00" }, null, null, OptimisticSet: false, RValueBase: true);
						if (flag)
						{
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[43] + Conversions.ToString(num) }, null, null, null), null, "Value", new object[1] { sqlDataReader2.GetValue(0) }, null, null, OptimisticSet: false, RValueBase: true);
						}
						else
						{
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[43] + Conversions.ToString(num) }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 1 }, null, null, OptimisticSet: false, RValueBase: true);
						}
					}
					sqlDataReader2.Close();
					num++;
				}
				while (sqlDataReader.Read());
				object instance3 = objectValue2;
				ccTextBox ccTextBox2;
				object[] array9 = new object[1] { (ccTextBox2 = txtFilePath).Text };
				array6 = array9;
				bool[] array10 = new bool[1] { true };
				array8 = array10;
				NewLateBinding.LateCall(instance3, null, "SaveAs", array9, null, null, array10, IgnoreReturn: true);
				if (array8[0])
				{
					ccTextBox2.Text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array6[0]), typeof(string));
				}
				objectValue3 = null;
				objectValue2 = null;
				NewLateBinding.LateCall(objectValue, null, "Quit", new object[0], null, null, null, IgnoreReturn: true);
				objectValue = null;
				GC.Collect();
			}
			else
			{
				blnPass = false;
			}
			sqlDataReader.Close();
			sqlConnection2.Close();
			sqlConnection.Close();
		}
	}

	public override void ProcessOK()
	{
		frmRPViewerReport frmRPViewerReport2 = new frmRPViewerReport();
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		SqlCommand sqlCommand2 = new SqlCommand();
		string text = "";
		string text2 = "";
		int num = 0;
		blnPass = true;
		txtFilePath.Text = Strings.Replace(txtFilePath.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		DateTime dateTime = new DateTime(dtpDate.Value.Year, dtpDate.Value.Month, 1);
		DateTime dateTime2 = dateTime.AddMonths(1).AddDays(-1.0);
		switch (cmbType.Text.Trim())
		{
		case "Adjustment":
			text2 = "SELECT code, name, type, CASE type WHEN 'O' THEN 'Other' WHEN 'D' THEN 'Advance Goverment Deduction' WHEN 'I' THEN 'Include in Basic Salary' WHEN 'P' THEN 'Permanent Deduction' END AS type_name FROM Adjustment";
			break;
		case "Benefit":
			text2 = "SELECT code, name, type, CASE type WHEN 'D' THEN 'De Minimis Benefit' WHEN 'I' THEN 'Insurance' WHEN 'L' THEN 'Leave' WHEN 'F' THEN 'Other Form Compensation' WHEN 'O' THEN 'Other Benefit' END AS type_name FROM Benefit";
			break;
		case "Birthdate":
			text2 = "SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, gender, birthdate, civil_status, alias, phone, email, Province.name As province, City.name AS city, street, emergency_name, emergency_relation, emergency_phone, emergency_address, atm_no, tin, sss, philhealth, pagibig, unifed, national_id AS driver, picture_path FROM Employee INNER JOIN Province ON Employee.province = Province.code INNER JOIN City ON Employee.city = City.code WHERE Employee.code IN (SELECT employee_code FROM Employee_Employment WHERE [start_date] <= '" + Strings.Format(DateAndTime.Now, "MM/dd/yyyy") + "' AND '" + Strings.Format(DateAndTime.Now, "MM/dd/yyyy") + "' <= end_date) AND MONTH(birthdate) = " + Conversions.ToString(dtpDate.Value.Month);
			break;
		case "Employee Employment History List":
			text2 = "SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix FROM Employee ";
			break;
		case "Employee Salary Rate List":
			text2 = "SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix FROM Employee WHERE Employee.code IN (SELECT employee_code FROM Employee_Employment WHERE [start_date] <= '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' AND '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' <= end_date) ";
			break;
		case "Employee Summary Style 1":
		case "Employee Summary Style 2":
			text2 = "SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, gender, birthdate, civil_status, alias, phone, email, Province.name As province, City.name AS city, street, emergency_name, emergency_relation, emergency_phone, emergency_address, atm_no, tin, sss, philhealth, pagibig, unifed, national_id AS driver, picture_path FROM Employee INNER JOIN Province ON Employee.province = Province.code INNER JOIN City ON Employee.city = City.code WHERE Employee.code IN (SELECT employee_code FROM Employee_Employment WHERE [start_date] <= '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' AND '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' <= end_date)";
			break;
		case "Employee Summary Style Excel":
		{
			text2 = "SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, gender, birthdate, civil_status, alias, phone, email, Province.name As province, City.name AS city, street, emergency_name, emergency_relation, emergency_phone, emergency_address, atm_no, tin, sss, philhealth, pagibig, unifed, national_id AS driver, picture_path FROM Employee INNER JOIN Province ON Employee.province = Province.code INNER JOIN City ON Employee.city = City.code WHERE Employee.code IN (SELECT employee_code FROM Employee_Employment WHERE [start_date] <= '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' AND '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' <= end_date)";
			string strFieldName = lblFilePath.Text;
			ref bool reference = ref blnPass;
			TextBox o = txtFilePath;
			modValidation.NotBlank(strFieldName, ref reference, ref o);
			txtFilePath = (ccTextBox)o;
			break;
		}
		case "Employee Detail":
		{
			num = Conversions.ToInteger(cmbEmployee.SelectedValue);
			text2 = "SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, gender, birthdate, civil_status, alias, phone, email, Province.name As province, City.name AS city, street, emergency_name, emergency_relation, emergency_phone, emergency_address, atm_no, tin, sss, philhealth, pagibig, unifed, national_id AS driver, picture_path FROM Employee INNER JOIN Province ON Employee.province = Province.code INNER JOIN City ON Employee.city = City.code WHERE Employee.code = " + Conversions.ToString(num);
			sqlConnection.Open();
			sqlCommand2.Connection = sqlConnection;
			text = "SELECT department_code FROM (SELECT ROW_NUMBER() OVER (PARTITION BY employee_code ORDER BY [date] DESC ) AS ranking, employee_code, [date], CASE [type] WHEN 'M' THEN 'Monthly' WHEN 'D' THEN 'Daily' END AS type, eemr, salary, cola, CASE mwe WHEN 'Y' THEN 'Yes' WHEN 'N' THEN 'No' END AS mwe, region, Department.name AS department, company_position, Grouping.name AS grouping_name, Department.code AS department_code FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code INNER JOIN Grouping ON Employee_Salary_Rate.grouping_code = Grouping.code WHERE Employee_Salary_Rate.[date] <= '" + Strings.Format(DateAndTime.Now, "MM/dd/yyyy") + "') AS Employee_Salary_Rate WHERE ranking = 1 AND employee_code = " + Conversions.ToString(num);
			sqlCommand2.CommandText = text;
			SqlDataReader sqlDataReader = sqlCommand2.ExecuteReader();
			if (sqlDataReader.Read() && !modFunctions.GetUserAccessDepartmentIndividual(Conversions.ToInteger(sqlDataReader.GetValue(0))))
			{
				blnPass = false;
				modMessages.AccessInfo();
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			break;
		}
		case "Employee Reference":
			text2 = Conversions.ToString(Operators.ConcatenateObject("SELECT employee_code, other_company_code, membership_no FROM Employee_Reference WHERE Employee_Reference.other_company_code = ", cmbCompany.SelectedValue));
			break;
		case "Item":
			text2 = "SELECT code, name, unit_measure, cost, inactive FROM Item";
			break;
		}
		if (!blnPass)
		{
			return;
		}
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = text2;
		SqlDataReader sqlDataReader2 = sqlCommand.ExecuteReader();
		if (!sqlDataReader2.Read())
		{
			blnPass = false;
		}
		else
		{
			blnPass = true;
		}
		sqlDataReader2.Close();
		sqlConnection.Close();
		Enabled = false;
		if (blnPass)
		{
			frmRPViewerReport2.strReportForm = "frmRPListing";
			frmRPViewerReport2.strFormType = "REPORT";
			switch (cmbType.Text.Trim())
			{
			case "Adjustment":
				frmRPViewerReport2.strReportTable = "Adjustment";
				frmRPViewerReport2.strReportType = "Adjustment";
				frmRPViewerReport2.strReportSql = text2;
				frmRPViewerReport2.dblReportArrayNumber = 0m;
				frmRPViewerReport2.blnNeedRunSQL = true;
				break;
			case "Benefit":
				frmRPViewerReport2.strReportTable = "Benefit";
				frmRPViewerReport2.strReportType = "Benefit";
				frmRPViewerReport2.strReportSql = text2;
				frmRPViewerReport2.dblReportArrayNumber = 0m;
				frmRPViewerReport2.blnNeedRunSQL = true;
				break;
			case "Birthdate":
				frmRPViewerReport2.strReportTable = "Employee_Summary";
				frmRPViewerReport2.strReportType = "Birthdate";
				frmRPViewerReport2.strReportSql = text2;
				frmRPViewerReport2.strReportSubTitle = Strings.Format(dtpDate.Value, "MMMM");
				frmRPViewerReport2.dblReportArrayNumber = 0m;
				frmRPViewerReport2.blnNeedRunSQL = true;
				break;
			case "Employee Employment History List":
				if (optAll.Checked)
				{
					frmRPViewerReport2.strReportArraySql[0] = "SELECT employee_code, start_date, end_date, CASE [type] WHEN 'N' THEN 'No Benefit' WHEN 'R' THEN 'Retirement Pay' WHEN 'SC' THEN 'Separation Pay Closure' WHEN 'SR' THEN 'Separation Pay Redundancy' END AS [type], CASE [status] WHEN 'O' THEN 'Official' WHEN 'U' THEN 'Unofficial' END [status] FROM Employee_Employment";
				}
				else if (optOfficial.Checked)
				{
					frmRPViewerReport2.strReportArraySql[0] = "SELECT employee_code, start_date, end_date, CASE [type] WHEN 'N' THEN 'No Benefit' WHEN 'R' THEN 'Retirement Pay' WHEN 'SC' THEN 'Separation Pay Closure' WHEN 'SR' THEN 'Separation Pay Redundancy' END AS [type], CASE [status] WHEN 'O' THEN 'Official' WHEN 'U' THEN 'Unofficial' END [status] FROM Employee_Employment WHERE [status] = 'O'";
				}
				else
				{
					frmRPViewerReport2.strReportArraySql[0] = "SELECT employee_code, start_date, end_date, CASE [type] WHEN 'N' THEN 'No Benefit' WHEN 'R' THEN 'Retirement Pay' WHEN 'SC' THEN 'Separation Pay Closure' WHEN 'SR' THEN 'Separation Pay Redundancy' END AS [type], CASE [status] WHEN 'O' THEN 'Official' WHEN 'U' THEN 'Unofficial' END [status] FROM Employee_Employment WHERE [status] = 'U'";
				}
				frmRPViewerReport2.strReportArrayTable[0] = "Employee_Employment";
				frmRPViewerReport2.strReportArraySql[1] = text2;
				frmRPViewerReport2.strReportArrayTable[1] = "Employee_Name";
				frmRPViewerReport2.dblReportArrayNumber = 1m;
				frmRPViewerReport2.strReportType = "Employee Employment History List";
				frmRPViewerReport2.strReportSubTitle = "As of " + Strings.Format(dtpDate.Value, "MMMM dd, yyyy");
				frmRPViewerReport2.blnNeedRunSQL = true;
				break;
			case "Employee Salary Rate List":
				if (Operators.CompareString(modVariable.strShareUserAccessAllDepartment, "Y", TextCompare: false) == 0)
				{
					frmRPViewerReport2.strReportArraySql[0] = "SELECT employee_code, [date], [type], eemr, salary, cola, mwe, region, department, company_position, grouping_name, department_code FROM (SELECT ROW_NUMBER() OVER (PARTITION BY employee_code ORDER BY [date] DESC ) AS ranking, employee_code, [date], CASE [type] WHEN 'M' THEN 'Monthly' WHEN 'D' THEN 'Daily' END AS type, eemr, salary, cola, CASE mwe WHEN 'Y' THEN 'Yes' WHEN 'N' THEN 'No' END AS mwe, region, Department.name AS department, company_position, Grouping.name AS grouping_name, Department.code AS department_code FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code INNER JOIN Grouping ON Employee_Salary_Rate.grouping_code = Grouping.code WHERE Employee_Salary_Rate.[date] <= '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "') AS Employee_Salary_Rate WHERE ranking = 1 ";
				}
				else
				{
					frmRPViewerReport2.strReportArraySql[0] = "SELECT employee_code, [date], [type], eemr, salary, cola, mwe, region, department, company_position, grouping_name, department_code FROM (SELECT ROW_NUMBER() OVER (PARTITION BY employee_code ORDER BY [date] DESC ) AS ranking, employee_code, [date], CASE [type] WHEN 'M' THEN 'Monthly' WHEN 'D' THEN 'Daily' END AS type, eemr, salary, cola, CASE mwe WHEN 'Y' THEN 'Yes' WHEN 'N' THEN 'No' END AS mwe, region, Department.name AS department, company_position, Grouping.name AS grouping_name, Department.code AS department_code FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code INNER JOIN Grouping ON Employee_Salary_Rate.grouping_code = Grouping.code WHERE Employee_Salary_Rate.[date] <= '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "') AS Employee_Salary_Rate WHERE ranking = 1 AND department_code IN " + modVariable.strShareUserAccessDepartmentCode;
				}
				frmRPViewerReport2.strReportArrayTable[0] = "Employee_Salary_Rate";
				frmRPViewerReport2.strReportArraySql[1] = text2;
				frmRPViewerReport2.strReportArrayTable[1] = "Employee_Name";
				frmRPViewerReport2.strReportArraySql[2] = "SELECT employee_code, SUM(amount) AS amount FROM Employee_DeMinimis_Benefit WHERE from_date <= '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' AND '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' <= to_date AND pay_period = 'A' GROUP BY employee_code";
				frmRPViewerReport2.strReportArrayTable[2] = "Employee_DeMinimis_Per_Day";
				frmRPViewerReport2.strReportArraySql[3] = "SELECT employee_code, SUM(amount) AS amount FROM Employee_DeMinimis_Benefit WHERE from_date <= '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' AND '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' <= to_date AND pay_period = 'S' GROUP BY employee_code";
				frmRPViewerReport2.strReportArrayTable[3] = "Employee_DeMinimis_Per_Semi";
				frmRPViewerReport2.strReportArraySql[4] = "SELECT employee_code, SUM(amount) AS amount FROM Employee_DeMinimis_Benefit WHERE from_date <= '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' AND '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' <= to_date AND pay_period = 'M' GROUP BY employee_code";
				frmRPViewerReport2.strReportArrayTable[4] = "Employee_DeMinimis_Per_Month";
				frmRPViewerReport2.strReportArraySql[5] = "SELECT employee_code, SUM(amount) AS amount FROM Employee_DeMinimis_Benefit WHERE from_date <= '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' AND '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' <= to_date AND pay_period = 'R' GROUP BY employee_code";
				frmRPViewerReport2.strReportArrayTable[5] = "Employee_DeMinimis_Per_Day_Ratio";
				frmRPViewerReport2.strReportArraySql[6] = "SELECT employee_code, SUM(amount) AS amount FROM Employee_DeMinimis_Benefit WHERE from_date <= '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' AND '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' <= to_date AND pay_period = 'H' GROUP BY employee_code";
				frmRPViewerReport2.strReportArrayTable[6] = "Employee_DeMinimis_Per_Holiday_Ratio";
				frmRPViewerReport2.strReportArraySql[7] = "SELECT employee_code, SUM(amount) AS amount FROM Employee_Benefit WHERE from_date <= '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' AND '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' <= to_date AND pay_period = 'A' GROUP BY employee_code";
				frmRPViewerReport2.strReportArrayTable[7] = "Employee_Benefit_Per_Day";
				frmRPViewerReport2.strReportArraySql[8] = "SELECT employee_code, SUM(amount) AS amount FROM Employee_Benefit WHERE from_date <= '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' AND '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' <= to_date AND pay_period = 'S' GROUP BY employee_code";
				frmRPViewerReport2.strReportArrayTable[8] = "Employee_Benefit_Per_Semi";
				frmRPViewerReport2.strReportArraySql[9] = "SELECT employee_code, SUM(amount) AS amount FROM Employee_Benefit WHERE from_date <= '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' AND '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' <= to_date AND pay_period = 'M' GROUP BY employee_code";
				frmRPViewerReport2.strReportArrayTable[9] = "Employee_Benefit_Per_Month";
				frmRPViewerReport2.strReportArraySql[10] = "SELECT employee_code, SUM(amount) AS amount FROM Employee_Benefit WHERE from_date <= '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' AND '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' <= to_date AND pay_period = 'R' GROUP BY employee_code";
				frmRPViewerReport2.strReportArrayTable[10] = "Employee_Benefit_Per_Day_Ratio";
				frmRPViewerReport2.strReportArraySql[11] = "SELECT employee_code, SUM(amount) AS amount FROM Employee_Benefit WHERE from_date <= '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' AND '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' <= to_date AND pay_period = 'H' GROUP BY employee_code";
				frmRPViewerReport2.strReportArrayTable[11] = "Employee_Benefit_Per_Holiday_Ratio";
				frmRPViewerReport2.strReportArraySql[12] = "SELECT employee_code, SUM(amount) AS amount FROM Employee_Benefit_UO WHERE from_date <= '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' AND '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' <= to_date AND pay_period = 'A' GROUP BY employee_code";
				frmRPViewerReport2.strReportArrayTable[12] = "Employee_Benefit_UO_Per_Day";
				frmRPViewerReport2.strReportArraySql[13] = "SELECT employee_code, SUM(amount) AS amount FROM Employee_Benefit_UO WHERE from_date <= '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' AND '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' <= to_date AND pay_period = 'S' GROUP BY employee_code";
				frmRPViewerReport2.strReportArrayTable[13] = "Employee_Benefit_UO_Per_Semi";
				frmRPViewerReport2.strReportArraySql[14] = "SELECT employee_code, SUM(amount) AS amount FROM Employee_Benefit_UO WHERE from_date <= '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' AND '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' <= to_date AND pay_period = 'M' GROUP BY employee_code";
				frmRPViewerReport2.strReportArrayTable[14] = "Employee_Benefit_UO_Per_Month";
				frmRPViewerReport2.strReportArraySql[15] = "SELECT employee_code, SUM(amount) AS amount FROM Employee_Benefit_UO WHERE from_date <= '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' AND '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' <= to_date AND pay_period = 'R' GROUP BY employee_code";
				frmRPViewerReport2.strReportArrayTable[15] = "Employee_Benefit_UO_Per_Day_Ratio";
				frmRPViewerReport2.strReportArraySql[16] = "SELECT employee_code, SUM(amount) AS amount FROM Employee_Benefit_UO WHERE from_date <= '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' AND '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' <= to_date AND pay_period = 'H' GROUP BY employee_code";
				frmRPViewerReport2.strReportArrayTable[16] = "Employee_Benefit_UO_Per_Holiday_Ratio";
				frmRPViewerReport2.dblReportArrayNumber = 16m;
				frmRPViewerReport2.strReportType = "Employee Salary Rate List";
				frmRPViewerReport2.strReportSubTitle = "As of " + Strings.Format(dtpDate.Value, "MMMM dd, yyyy");
				frmRPViewerReport2.blnNeedRunSQL = true;
				break;
			case "Employee Summary Style 1":
				frmRPViewerReport2.strReportTable = "Employee_Summary";
				frmRPViewerReport2.strReportType = "Employee Summary Style 1";
				frmRPViewerReport2.strReportSql = text2;
				frmRPViewerReport2.strReportSubTitle = "As of " + Strings.Format(dtpDate.Value, "MMMM dd, yyyy");
				frmRPViewerReport2.dblReportArrayNumber = 0m;
				frmRPViewerReport2.blnNeedRunSQL = true;
				break;
			case "Employee Summary Style 2":
				frmRPViewerReport2.strReportArraySql[0] = "SELECT employee_code, [date], [type], eemr, salary, cola, mwe, region, department, company_position, grouping_name FROM (SELECT ROW_NUMBER() OVER (PARTITION BY employee_code ORDER BY [date] DESC ) AS ranking, employee_code, [date], CASE [type] WHEN 'M' THEN 'Monthly' WHEN 'D' THEN 'Daily' END AS type, eemr, salary, cola, CASE mwe WHEN 'Y' THEN 'Yes' WHEN 'N' THEN 'No' END AS mwe, region, Department.name AS department, company_position, Grouping.name AS grouping_name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code INNER JOIN Grouping ON Employee_Salary_Rate.grouping_code = Grouping.code WHERE Employee_Salary_Rate.[date] <= '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "') AS Employee_Salary_Rate WHERE ranking = 1";
				frmRPViewerReport2.strReportArrayTable[0] = "Employee_Salary_Rate";
				frmRPViewerReport2.strReportArraySql[1] = text2;
				frmRPViewerReport2.strReportArrayTable[1] = "Employee_Summary";
				frmRPViewerReport2.dblReportArrayNumber = 1m;
				frmRPViewerReport2.strReportType = "Employee Summary Style 2";
				frmRPViewerReport2.strReportSubTitle = "As of " + Strings.Format(dtpDate.Value, "MMMM dd, yyyy");
				frmRPViewerReport2.blnNeedRunSQL = true;
				break;
			case "Employee Summary Style Excel":
				ExcelConvertEmployeeList();
				modMessages.DoneFileInfo();
				break;
			case "Employee Detail":
				frmRPViewerReport2.strReportArraySql[0] = "SELECT employee_code, [date], CASE [type] WHEN 'M' THEN 'Monthly' WHEN 'D' THEN 'Daily' END AS type, eemr, salary, cola, CASE mwe WHEN 'Y' THEN 'Yes' WHEN 'N' THEN 'No' END AS mwe, region, Department.name AS department, company_position, Grouping.name AS grouping_name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code INNER JOIN Grouping ON Employee_Salary_Rate.grouping_code = Grouping.code WHERE Employee_Salary_Rate.employee_code = " + Conversions.ToString(num);
				frmRPViewerReport2.strReportArrayTable[0] = "Employee_Salary_Rate";
				frmRPViewerReport2.strReportArraySql[1] = "SELECT employee_code, [start_date], end_date, CASE [type] WHEN 'N' THEN 'No Benefit' WHEN 'SC' THEN 'Separtion Pay Closure' WHEN 'SR' THEN 'Separation Pay Redundancy' WHEN 'R' THEN 'Retirement Pay' END [type], CASE status WHEN 'O' THEN 'Official' WHEN 'U' THEN 'Unofficial' END status FROM Employee_Employment WHERE Employee_Employment.employee_code = " + Conversions.ToString(num);
				frmRPViewerReport2.strReportArrayTable[1] = "Employee_Employment";
				frmRPViewerReport2.strReportArraySql[2] = "SELECT employee_code, from_date, to_date, Benefit.name AS benefit_name, amount, CASE pay_period WHEN 'A' THEN 'Per Attendance' WHEN 'M' THEN 'Per Month' WHEN 'S' THEN 'Per Semi-Month' END AS pay_period FROM Employee_DeMinimis_Benefit INNER JOIN Benefit ON Employee_DeMinimis_Benefit.benefit_code = Benefit.code WHERE Employee_DeMinimis_Benefit.employee_code = " + Conversions.ToString(num);
				frmRPViewerReport2.strReportArrayTable[2] = "Employee_DeMinimis_Benefit";
				frmRPViewerReport2.strReportArraySql[3] = text2;
				frmRPViewerReport2.strReportArrayTable[3] = "Employee_Summary";
				frmRPViewerReport2.dblReportArrayNumber = 3m;
				frmRPViewerReport2.strReportType = "Employee Detail";
				frmRPViewerReport2.blnNeedRunSQL = true;
				break;
			case "Employee Reference":
				frmRPViewerReport2.strReportArraySql[0] = "SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix FROM Employee";
				frmRPViewerReport2.strReportArrayTable[0] = "Employee_Name";
				frmRPViewerReport2.strReportArraySql[1] = text2;
				frmRPViewerReport2.strReportArrayTable[1] = "Employee_Reference";
				frmRPViewerReport2.dblReportArrayNumber = 1m;
				frmRPViewerReport2.strReportType = "Employee Reference";
				frmRPViewerReport2.blnNeedRunSQL = true;
				break;
			case "Item":
				frmRPViewerReport2.strReportTable = "Item";
				frmRPViewerReport2.strReportType = "Item";
				frmRPViewerReport2.strReportSql = text2;
				frmRPViewerReport2.dblReportArrayNumber = 0m;
				frmRPViewerReport2.blnNeedRunSQL = true;
				break;
			}
			if (Operators.CompareString(cmbType.Text.Trim(), "Employee Summary Style Excel", TextCompare: false) != 0)
			{
				frmRPViewerReport2.Show();
				frmRPViewerReport2.ProcessReport();
			}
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
		frmSearchEmployee2.strCurrentForm = "EMPLOYEE";
		AddOwnedForm(frmSearchEmployee2);
		frmSearchEmployee2.ShowDialog();
	}

	private void btnSearchEmployee_Click(object sender, EventArgs e)
	{
		ProcessSearchEmployee();
	}

	private void btnSVPath_Click(object sender, EventArgs e)
	{
		sdlgFile.FileName = "EmployeeListing.xls";
		if (sdlgFile.ShowDialog() == DialogResult.OK)
		{
			new FileInfo(sdlgFile.FileName);
			txtFilePath.Text = sdlgFile.FileName;
		}
	}

	private void cmbEmployee_SelectedValueChanged(object sender, EventArgs e)
	{
		lblCodeData.Text = Conversions.ToString(cmbEmployee.SelectedValue);
	}

	private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
	{
		switch (cmbType.Text.Trim())
		{
		case "Adjustment":
			grpEmployee.Enabled = false;
			grpDateRange.Enabled = false;
			dtpDate.CustomFormat = "MM/dd/yyyy";
			grpGroupBy.Visible = false;
			grpEmployee.Visible = true;
			grpFile.Visible = false;
			grpOtherCompany.Visible = false;
			break;
		case "Benefit":
			grpEmployee.Enabled = false;
			grpDateRange.Enabled = false;
			dtpDate.CustomFormat = "MM/dd/yyyy";
			grpGroupBy.Visible = false;
			grpEmployee.Visible = true;
			grpFile.Visible = false;
			grpOtherCompany.Visible = false;
			break;
		case "Birthdate":
			grpEmployee.Enabled = false;
			grpDateRange.Enabled = true;
			dtpDate.CustomFormat = "MMMM";
			grpGroupBy.Visible = false;
			grpEmployee.Visible = true;
			grpFile.Visible = false;
			grpOtherCompany.Visible = false;
			break;
		case "Employee Employment History List":
			grpEmployee.Enabled = false;
			grpDateRange.Enabled = false;
			dtpDate.CustomFormat = "MM/dd/yyyy";
			grpGroupBy.Visible = true;
			grpEmployee.Visible = false;
			grpFile.Visible = false;
			grpOtherCompany.Visible = false;
			break;
		case "Employee Salary Rate List":
			grpEmployee.Enabled = false;
			grpDateRange.Enabled = true;
			dtpDate.CustomFormat = "MM/dd/yyyy";
			grpGroupBy.Visible = false;
			grpEmployee.Visible = true;
			grpFile.Visible = false;
			grpOtherCompany.Visible = false;
			break;
		case "Employee Summary Style 1":
		case "Employee Summary Style 2":
			grpEmployee.Enabled = false;
			grpDateRange.Enabled = true;
			dtpDate.CustomFormat = "MM/dd/yyyy";
			grpGroupBy.Visible = false;
			grpEmployee.Visible = true;
			grpFile.Visible = false;
			grpOtherCompany.Visible = false;
			break;
		case "Employee Summary Style Excel":
			grpEmployee.Enabled = false;
			grpDateRange.Enabled = true;
			dtpDate.CustomFormat = "MM/dd/yyyy";
			grpGroupBy.Visible = false;
			grpEmployee.Visible = false;
			grpFile.Visible = true;
			grpOtherCompany.Visible = false;
			break;
		case "Employee Detail":
			grpEmployee.Enabled = true;
			grpDateRange.Enabled = false;
			dtpDate.CustomFormat = "MM/dd/yyyy";
			grpGroupBy.Visible = false;
			grpEmployee.Visible = true;
			grpFile.Visible = false;
			grpOtherCompany.Visible = false;
			break;
		case "Employee Reference":
			grpEmployee.Enabled = false;
			grpDateRange.Enabled = false;
			dtpDate.CustomFormat = "MM/dd/yyyy";
			grpGroupBy.Visible = false;
			grpEmployee.Visible = false;
			grpFile.Visible = false;
			grpOtherCompany.Visible = true;
			break;
		case "Item":
			grpEmployee.Enabled = false;
			grpDateRange.Enabled = false;
			dtpDate.CustomFormat = "MM/dd/yyyy";
			grpGroupBy.Visible = false;
			grpEmployee.Visible = true;
			grpFile.Visible = false;
			grpOtherCompany.Visible = false;
			break;
		}
	}

	private void frmRPListing_Activated(object sender, EventArgs e)
	{
		if (Operators.CompareString(modVariable.strShareSearchCodeNumber, "", TextCompare: false) != 0)
		{
			cmbEmployee.SelectedValue = modVariable.strShareSearchCodeNumber;
		}
	}

	private void frmRPListing_Load(object sender, EventArgs e)
	{
		cmbType.SelectedIndex = 0;
		ComboBox o = cmbEmployee;
		modFunctions.FillGlobalCombo("Employee", ref o, "", "", "");
		cmbEmployee = o;
		o = cmbCompany;
		modFunctions.FillGlobalCombo("Other Company", ref o, "", "", "");
		cmbCompany = o;
		dtpDate.Value = DateAndTime.Now;
	}
}
