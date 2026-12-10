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
public class frmRPBenefitOFC : frmOK
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlType")]
	private Panel _pnlType;

	[CompilerGenerated]
	[AccessedThroughProperty("grpEmploymentStatus")]
	private GroupBox _grpEmploymentStatus;

	[CompilerGenerated]
	[AccessedThroughProperty("optUnofficial")]
	private RadioButton _optUnofficial;

	[CompilerGenerated]
	[AccessedThroughProperty("optOfficial")]
	private RadioButton _optOfficial;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDateRange")]
	private Label _lblDateRange;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDepartment")]
	private Label _lblDepartment;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDateRangeData")]
	private Label _lblDateRangeData;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbDepartment")]
	private ComboBox _cmbDepartment;

	[CompilerGenerated]
	[AccessedThroughProperty("grpType")]
	private GroupBox _grpType;

	[CompilerGenerated]
	[AccessedThroughProperty("optPerDepartment")]
	private RadioButton _optPerDepartment;

	[CompilerGenerated]
	[AccessedThroughProperty("optAll")]
	private RadioButton _optAll;

	[CompilerGenerated]
	[AccessedThroughProperty("grpDate")]
	private GroupBox _grpDate;

	[CompilerGenerated]
	[AccessedThroughProperty("lblToPeriod")]
	private Label _lblToPeriod;

	[CompilerGenerated]
	[AccessedThroughProperty("nudToMonth")]
	private ccNumericUpDown _nudToMonth;

	[CompilerGenerated]
	[AccessedThroughProperty("lblYear")]
	private Label _lblYear;

	[CompilerGenerated]
	[AccessedThroughProperty("nudFromYear")]
	private ccNumericUpDown _nudFromYear;

	[CompilerGenerated]
	[AccessedThroughProperty("nudFromMonth")]
	private ccNumericUpDown _nudFromMonth;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPeriod")]
	private Label _lblPeriod;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNote")]
	private Label _lblNote;

	[CompilerGenerated]
	[AccessedThroughProperty("grpBenefit")]
	private GroupBox _grpBenefit;

	[CompilerGenerated]
	[AccessedThroughProperty("optSingle")]
	private RadioButton _optSingle;

	[CompilerGenerated]
	[AccessedThroughProperty("optAllBenefit")]
	private RadioButton _optAllBenefit;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbBenefit")]
	private ComboBox _cmbBenefit;

	[CompilerGenerated]
	[AccessedThroughProperty("lblBenefit")]
	private Label _lblBenefit;

	private bool blnPass;

	private DateTime datGlobeBeginSelection;

	private DateTime datGlobeEndSelection;

	private DateTime datToBeginSelection;

	private DateTime datToEndSelection;

	private string strCompanyPeriodSchedule;

	private int intCompanyPeriodMonth;

	private int intCompanyPeriodDay;

	private DateTime datGlobeBeginCalendarYear;

	private DateTime datGlobeEndCalendarYear;

	private int intGlobeSelectedPeriodMonth;

	private int intGlobeSelectedPeriodYear;

	private DateTime datGlobeGetStartingYearFromCheckPeriod;

	internal virtual Panel pnlType
	{
		[CompilerGenerated]
		get
		{
			return _pnlType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlType = value;
		}
	}

	internal virtual GroupBox grpEmploymentStatus
	{
		[CompilerGenerated]
		get
		{
			return _grpEmploymentStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpEmploymentStatus = value;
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

	internal virtual Label lblDateRange
	{
		[CompilerGenerated]
		get
		{
			return _lblDateRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDateRange = value;
		}
	}

	internal virtual Label lblDepartment
	{
		[CompilerGenerated]
		get
		{
			return _lblDepartment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDepartment = value;
		}
	}

	internal virtual Label lblDateRangeData
	{
		[CompilerGenerated]
		get
		{
			return _lblDateRangeData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDateRangeData = value;
		}
	}

	internal virtual ComboBox cmbDepartment
	{
		[CompilerGenerated]
		get
		{
			return _cmbDepartment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbDepartment = value;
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

	internal virtual RadioButton optPerDepartment
	{
		[CompilerGenerated]
		get
		{
			return _optPerDepartment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optPerDepartment_CheckedChanged;
			RadioButton radioButton = _optPerDepartment;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optPerDepartment = value;
			radioButton = _optPerDepartment;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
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
			EventHandler value2 = optAll_CheckedChanged;
			RadioButton radioButton = _optAll;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optAll = value;
			radioButton = _optAll;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpDate
	{
		[CompilerGenerated]
		get
		{
			return _grpDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpDate = value;
		}
	}

	internal virtual Label lblToPeriod
	{
		[CompilerGenerated]
		get
		{
			return _lblToPeriod;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblToPeriod = value;
		}
	}

	internal virtual ccNumericUpDown nudToMonth
	{
		[CompilerGenerated]
		get
		{
			return _nudToMonth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = nudToMonth_ValueChanged;
			ccNumericUpDown ccNumericUpDown2 = _nudToMonth;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged -= value2;
			}
			_nudToMonth = value;
			ccNumericUpDown2 = _nudToMonth;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged += value2;
			}
		}
	}

	internal virtual Label lblYear
	{
		[CompilerGenerated]
		get
		{
			return _lblYear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblYear = value;
		}
	}

	internal virtual ccNumericUpDown nudFromYear
	{
		[CompilerGenerated]
		get
		{
			return _nudFromYear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = nudFromYear_ValueChanged;
			ccNumericUpDown ccNumericUpDown2 = _nudFromYear;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged -= value2;
			}
			_nudFromYear = value;
			ccNumericUpDown2 = _nudFromYear;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged += value2;
			}
		}
	}

	internal virtual ccNumericUpDown nudFromMonth
	{
		[CompilerGenerated]
		get
		{
			return _nudFromMonth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = nudFromMonth_ValueChanged;
			ccNumericUpDown ccNumericUpDown2 = _nudFromMonth;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged -= value2;
			}
			_nudFromMonth = value;
			ccNumericUpDown2 = _nudFromMonth;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged += value2;
			}
		}
	}

	internal virtual Label lblPeriod
	{
		[CompilerGenerated]
		get
		{
			return _lblPeriod;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblPeriod = value;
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

	internal virtual GroupBox grpBenefit
	{
		[CompilerGenerated]
		get
		{
			return _grpBenefit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpBenefit = value;
		}
	}

	internal virtual RadioButton optSingle
	{
		[CompilerGenerated]
		get
		{
			return _optSingle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optSingle_CheckedChanged;
			RadioButton radioButton = _optSingle;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optSingle = value;
			radioButton = _optSingle;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optAllBenefit
	{
		[CompilerGenerated]
		get
		{
			return _optAllBenefit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optAllBenefit_CheckedChanged;
			RadioButton radioButton = _optAllBenefit;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optAllBenefit = value;
			radioButton = _optAllBenefit;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual ComboBox cmbBenefit
	{
		[CompilerGenerated]
		get
		{
			return _cmbBenefit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbBenefit = value;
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

	public frmRPBenefitOFC()
	{
		Load += frmRPBenefitOFC_Load;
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
		this._pnlType = new System.Windows.Forms.Panel();
		this._cmbBenefit = new System.Windows.Forms.ComboBox();
		this._lblBenefit = new System.Windows.Forms.Label();
		this._grpBenefit = new System.Windows.Forms.GroupBox();
		this._optAllBenefit = new System.Windows.Forms.RadioButton();
		this._optSingle = new System.Windows.Forms.RadioButton();
		this._grpEmploymentStatus = new System.Windows.Forms.GroupBox();
		this._optUnofficial = new System.Windows.Forms.RadioButton();
		this._optOfficial = new System.Windows.Forms.RadioButton();
		this._lblDateRange = new System.Windows.Forms.Label();
		this._lblDepartment = new System.Windows.Forms.Label();
		this._lblDateRangeData = new System.Windows.Forms.Label();
		this._cmbDepartment = new System.Windows.Forms.ComboBox();
		this._grpType = new System.Windows.Forms.GroupBox();
		this._optPerDepartment = new System.Windows.Forms.RadioButton();
		this._optAll = new System.Windows.Forms.RadioButton();
		this._grpDate = new System.Windows.Forms.GroupBox();
		this._lblToPeriod = new System.Windows.Forms.Label();
		this._nudToMonth = new Payroll_App.ccNumericUpDown();
		this._lblYear = new System.Windows.Forms.Label();
		this._nudFromYear = new Payroll_App.ccNumericUpDown();
		this._nudFromMonth = new Payroll_App.ccNumericUpDown();
		this._lblPeriod = new System.Windows.Forms.Label();
		this._lblNote = new System.Windows.Forms.Label();
		this._pnlType.SuspendLayout();
		this._grpBenefit.SuspendLayout();
		this._grpEmploymentStatus.SuspendLayout();
		this._grpType.SuspendLayout();
		this._grpDate.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._nudToMonth).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._nudFromYear).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._nudFromMonth).BeginInit();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(332, 339);
		this.btnOK.Margin = new System.Windows.Forms.Padding(2);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(388, 12);
		this.btnClose.Margin = new System.Windows.Forms.Padding(2);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(360, 12);
		this.btnMinimize.Margin = new System.Windows.Forms.Padding(2);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Margin = new System.Windows.Forms.Padding(2);
		this.btnTitle.Size = new System.Drawing.Size(344, 25);
		this.btnTitle.Text = " REPORT - BENEFIT";
		this._pnlType.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlType.Controls.Add(this._cmbBenefit);
		this._pnlType.Controls.Add(this._lblBenefit);
		this._pnlType.Controls.Add(this._grpBenefit);
		this._pnlType.Controls.Add(this._grpEmploymentStatus);
		this._pnlType.Controls.Add(this._lblDateRange);
		this._pnlType.Controls.Add(this._lblDepartment);
		this._pnlType.Controls.Add(this._lblDateRangeData);
		this._pnlType.Controls.Add(this._cmbDepartment);
		this._pnlType.Controls.Add(this._grpType);
		this._pnlType.Controls.Add(this._grpDate);
		this._pnlType.Location = new System.Drawing.Point(13, 46);
		this._pnlType.Name = "pnlType";
		this._pnlType.Size = new System.Drawing.Size(399, 288);
		this._pnlType.TabIndex = 0;
		this._cmbBenefit.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbBenefit.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbBenefit.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbBenefit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbBenefit.Enabled = false;
		this._cmbBenefit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbBenefit.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbBenefit.ForeColor = System.Drawing.Color.Black;
		this._cmbBenefit.Items.AddRange(new object[5] { "De Minimis Benefit", "Other Benefit", "Taxable Other Form Compensation", "Benefit UO", "Insurance" });
		this._cmbBenefit.Location = new System.Drawing.Point(100, 220);
		this._cmbBenefit.Name = "cmbBenefit";
		this._cmbBenefit.Size = new System.Drawing.Size(286, 23);
		this._cmbBenefit.TabIndex = 4;
		this._lblBenefit.BackColor = System.Drawing.Color.Transparent;
		this._lblBenefit.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblBenefit.ForeColor = System.Drawing.Color.Gray;
		this._lblBenefit.Location = new System.Drawing.Point(11, 219);
		this._lblBenefit.Name = "lblBenefit";
		this._lblBenefit.Size = new System.Drawing.Size(83, 22);
		this._lblBenefit.TabIndex = 169;
		this._lblBenefit.Text = "Benefit";
		this._lblBenefit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._grpBenefit.Controls.Add(this._optAllBenefit);
		this._grpBenefit.Controls.Add(this._optSingle);
		this._grpBenefit.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpBenefit.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpBenefit.Location = new System.Drawing.Point(14, 14);
		this._grpBenefit.Name = "grpBenefit";
		this._grpBenefit.Size = new System.Drawing.Size(86, 74);
		this._grpBenefit.TabIndex = 0;
		this._grpBenefit.TabStop = false;
		this._grpBenefit.Text = "Benefit";
		this._optAllBenefit.AutoSize = true;
		this._optAllBenefit.Checked = true;
		this._optAllBenefit.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optAllBenefit.ForeColor = System.Drawing.Color.Black;
		this._optAllBenefit.Location = new System.Drawing.Point(12, 19);
		this._optAllBenefit.Name = "optAllBenefit";
		this._optAllBenefit.Size = new System.Drawing.Size(39, 19);
		this._optAllBenefit.TabIndex = 0;
		this._optAllBenefit.TabStop = true;
		this._optAllBenefit.Text = "All";
		this._optAllBenefit.UseVisualStyleBackColor = true;
		this._optSingle.AutoSize = true;
		this._optSingle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optSingle.ForeColor = System.Drawing.Color.Black;
		this._optSingle.Location = new System.Drawing.Point(12, 44);
		this._optSingle.Name = "optSingle";
		this._optSingle.Size = new System.Drawing.Size(57, 19);
		this._optSingle.TabIndex = 1;
		this._optSingle.Text = "Single";
		this._optSingle.UseVisualStyleBackColor = true;
		this._grpEmploymentStatus.Controls.Add(this._optUnofficial);
		this._grpEmploymentStatus.Controls.Add(this._optOfficial);
		this._grpEmploymentStatus.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpEmploymentStatus.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpEmploymentStatus.Location = new System.Drawing.Point(106, 14);
		this._grpEmploymentStatus.Name = "grpEmploymentStatus";
		this._grpEmploymentStatus.Size = new System.Drawing.Size(126, 74);
		this._grpEmploymentStatus.TabIndex = 1;
		this._grpEmploymentStatus.TabStop = false;
		this._grpEmploymentStatus.Text = "Employment Status";
		this._optUnofficial.AutoSize = true;
		this._optUnofficial.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optUnofficial.ForeColor = System.Drawing.Color.Black;
		this._optUnofficial.Location = new System.Drawing.Point(26, 44);
		this._optUnofficial.Name = "optUnofficial";
		this._optUnofficial.Size = new System.Drawing.Size(75, 19);
		this._optUnofficial.TabIndex = 1;
		this._optUnofficial.Text = "Unofficial";
		this._optUnofficial.UseVisualStyleBackColor = true;
		this._optOfficial.AutoSize = true;
		this._optOfficial.Checked = true;
		this._optOfficial.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optOfficial.ForeColor = System.Drawing.Color.Black;
		this._optOfficial.Location = new System.Drawing.Point(26, 19);
		this._optOfficial.Name = "optOfficial";
		this._optOfficial.Size = new System.Drawing.Size(62, 19);
		this._optOfficial.TabIndex = 0;
		this._optOfficial.TabStop = true;
		this._optOfficial.Text = "Official";
		this._optOfficial.UseVisualStyleBackColor = true;
		this._lblDateRange.BackColor = System.Drawing.Color.Transparent;
		this._lblDateRange.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDateRange.ForeColor = System.Drawing.Color.Black;
		this._lblDateRange.Location = new System.Drawing.Point(14, 164);
		this._lblDateRange.Name = "lblDateRange";
		this._lblDateRange.Size = new System.Drawing.Size(372, 16);
		this._lblDateRange.TabIndex = 107;
		this._lblDateRange.Text = "Date Range";
		this._lblDateRange.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblDepartment.BackColor = System.Drawing.Color.Transparent;
		this._lblDepartment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDepartment.ForeColor = System.Drawing.Color.Gray;
		this._lblDepartment.Location = new System.Drawing.Point(11, 253);
		this._lblDepartment.Name = "lblDepartment";
		this._lblDepartment.Size = new System.Drawing.Size(83, 22);
		this._lblDepartment.TabIndex = 168;
		this._lblDepartment.Text = "Department";
		this._lblDepartment.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblDateRangeData.BackColor = System.Drawing.Color.White;
		this._lblDateRangeData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblDateRangeData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDateRangeData.ForeColor = System.Drawing.Color.Black;
		this._lblDateRangeData.Location = new System.Drawing.Point(14, 184);
		this._lblDateRangeData.Name = "lblDateRangeData";
		this._lblDateRangeData.Size = new System.Drawing.Size(372, 23);
		this._lblDateRangeData.TabIndex = 106;
		this._lblDateRangeData.Text = "NEW";
		this._lblDateRangeData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._cmbDepartment.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbDepartment.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbDepartment.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbDepartment.DisplayMember = "name";
		this._cmbDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbDepartment.Enabled = false;
		this._cmbDepartment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbDepartment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbDepartment.ForeColor = System.Drawing.Color.Black;
		this._cmbDepartment.Location = new System.Drawing.Point(100, 253);
		this._cmbDepartment.Name = "cmbDepartment";
		this._cmbDepartment.Size = new System.Drawing.Size(286, 23);
		this._cmbDepartment.TabIndex = 5;
		this._cmbDepartment.ValueMember = "code";
		this._grpType.Controls.Add(this._optPerDepartment);
		this._grpType.Controls.Add(this._optAll);
		this._grpType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpType.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpType.Location = new System.Drawing.Point(241, 14);
		this._grpType.Name = "grpType";
		this._grpType.Size = new System.Drawing.Size(145, 74);
		this._grpType.TabIndex = 2;
		this._grpType.TabStop = false;
		this._grpType.Text = "Department";
		this._optPerDepartment.AutoSize = true;
		this._optPerDepartment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optPerDepartment.ForeColor = System.Drawing.Color.Black;
		this._optPerDepartment.Location = new System.Drawing.Point(15, 44);
		this._optPerDepartment.Name = "optPerDepartment";
		this._optPerDepartment.Size = new System.Drawing.Size(115, 19);
		this._optPerDepartment.TabIndex = 1;
		this._optPerDepartment.Text = "Per Department";
		this._optPerDepartment.UseVisualStyleBackColor = true;
		this._optAll.AutoSize = true;
		this._optAll.Checked = true;
		this._optAll.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optAll.ForeColor = System.Drawing.Color.Black;
		this._optAll.Location = new System.Drawing.Point(15, 19);
		this._optAll.Name = "optAll";
		this._optAll.Size = new System.Drawing.Size(110, 19);
		this._optAll.TabIndex = 0;
		this._optAll.TabStop = true;
		this._optAll.Text = "All Department";
		this._optAll.UseVisualStyleBackColor = true;
		this._grpDate.Controls.Add(this._lblToPeriod);
		this._grpDate.Controls.Add(this._nudToMonth);
		this._grpDate.Controls.Add(this._lblYear);
		this._grpDate.Controls.Add(this._nudFromYear);
		this._grpDate.Controls.Add(this._nudFromMonth);
		this._grpDate.Controls.Add(this._lblPeriod);
		this._grpDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpDate.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpDate.Location = new System.Drawing.Point(14, 94);
		this._grpDate.Name = "grpDate";
		this._grpDate.Size = new System.Drawing.Size(372, 58);
		this._grpDate.TabIndex = 3;
		this._grpDate.TabStop = false;
		this._grpDate.Text = "Date";
		this._lblToPeriod.AutoSize = true;
		this._lblToPeriod.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblToPeriod.ForeColor = System.Drawing.Color.Black;
		this._lblToPeriod.Location = new System.Drawing.Point(252, 25);
		this._lblToPeriod.Name = "lblToPeriod";
		this._lblToPeriod.Size = new System.Drawing.Size(59, 15);
		this._lblToPeriod.TabIndex = 172;
		this._lblToPeriod.Text = "To Month";
		this._nudToMonth.ForeColor = System.Drawing.Color.Black;
		this._nudToMonth.Location = new System.Drawing.Point(317, 20);
		this._nudToMonth.Maximum = new decimal(new int[4] { 12, 0, 0, 0 });
		this._nudToMonth.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this._nudToMonth.Name = "nudToMonth";
		this._nudToMonth.Size = new System.Drawing.Size(42, 23);
		this._nudToMonth.TabIndex = 2;
		this._nudToMonth.Value = new decimal(new int[4] { 12, 0, 0, 0 });
		this._lblYear.AutoSize = true;
		this._lblYear.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblYear.ForeColor = System.Drawing.Color.Black;
		this._lblYear.Location = new System.Drawing.Point(6, 25);
		this._lblYear.Name = "lblYear";
		this._lblYear.Size = new System.Drawing.Size(31, 15);
		this._lblYear.TabIndex = 92;
		this._lblYear.Text = "Year";
		this._nudFromYear.ForeColor = System.Drawing.Color.Black;
		this._nudFromYear.Location = new System.Drawing.Point(43, 20);
		this._nudFromYear.Maximum = new decimal(new int[4] { 2050, 0, 0, 0 });
		this._nudFromYear.Minimum = new decimal(new int[4] { 2016, 0, 0, 0 });
		this._nudFromYear.Name = "nudFromYear";
		this._nudFromYear.Size = new System.Drawing.Size(71, 23);
		this._nudFromYear.TabIndex = 0;
		this._nudFromYear.Value = new decimal(new int[4] { 2050, 0, 0, 0 });
		this._nudFromMonth.ForeColor = System.Drawing.Color.Black;
		this._nudFromMonth.Location = new System.Drawing.Point(204, 20);
		this._nudFromMonth.Maximum = new decimal(new int[4] { 12, 0, 0, 0 });
		this._nudFromMonth.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this._nudFromMonth.Name = "nudFromMonth";
		this._nudFromMonth.Size = new System.Drawing.Size(42, 23);
		this._nudFromMonth.TabIndex = 1;
		this._nudFromMonth.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		this._lblPeriod.AutoSize = true;
		this._lblPeriod.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPeriod.ForeColor = System.Drawing.Color.Black;
		this._lblPeriod.Location = new System.Drawing.Point(120, 25);
		this._lblPeriod.Name = "lblPeriod";
		this._lblPeriod.Size = new System.Drawing.Size(76, 15);
		this._lblPeriod.TabIndex = 105;
		this._lblPeriod.Text = "From Month";
		this._lblNote.BackColor = System.Drawing.Color.Transparent;
		this._lblNote.Font = new System.Drawing.Font("Tahoma", 6.75f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNote.ForeColor = System.Drawing.Color.Black;
		this._lblNote.Location = new System.Drawing.Point(10, 348);
		this._lblNote.Name = "lblNote";
		this._lblNote.Size = new System.Drawing.Size(240, 16);
		this._lblNote.TabIndex = 110;
		this._lblNote.Text = "Note: Module Current Employment is not include here";
		this._lblNote.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(424, 378);
		base.Controls.Add(this._lblNote);
		base.Controls.Add(this._pnlType);
		base.Margin = new System.Windows.Forms.Padding(2);
		base.Name = "frmRPBenefitOFC";
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this._pnlType, 0);
		base.Controls.SetChildIndex(this._lblNote, 0);
		this._pnlType.ResumeLayout(false);
		this._grpBenefit.ResumeLayout(false);
		this._grpBenefit.PerformLayout();
		this._grpEmploymentStatus.ResumeLayout(false);
		this._grpEmploymentStatus.PerformLayout();
		this._grpType.ResumeLayout(false);
		this._grpType.PerformLayout();
		this._grpDate.ResumeLayout(false);
		this._grpDate.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._nudToMonth).EndInit();
		((System.ComponentModel.ISupportInitialize)this._nudFromYear).EndInit();
		((System.ComponentModel.ISupportInitialize)this._nudFromMonth).EndInit();
		base.ResumeLayout(false);
	}

	private void CheckPeriod()
	{
		int[] array = new int[12]
		{
			1, 2, 3, 4, 5, 6, 7, 8, 9, 10,
			11, 12
		};
		int[] array2 = new int[12]
		{
			1, 2, 3, 4, 5, 6, 7, 8, 9, 10,
			11, 12
		};
		int[] array3 = new int[12]
		{
			1, 2, 3, 4, 5, 6, 7, 8, 9, 10,
			11, 12
		};
		int num = (Versioned.IsNumeric(nudFromMonth.Value) ? Convert.ToInt32(nudFromMonth.Value) : 0);
		int num2 = (Versioned.IsNumeric(nudFromYear.Value) ? Convert.ToInt32(nudFromYear.Value) : 0);
		intGlobeSelectedPeriodMonth = num;
		intGlobeSelectedPeriodYear = num2;
		string left = strCompanyPeriodSchedule;
		checked
		{
			if (Operators.CompareString(left, "R", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left, "I", TextCompare: false) == 0)
				{
					int num3 = intCompanyPeriodMonth;
					int num4 = 0;
					int num5 = 0;
					int month = 0;
					int num6 = 0;
					do
					{
						array2[num6] = num3;
						num3 = ((num3 == 12) ? 1 : (num3 + 1));
						num6++;
					}
					while (num6 <= 11);
					num3 = intCompanyPeriodMonth;
					int num7 = 0;
					do
					{
						if ((num7 == 0) & (num3 == 12))
						{
							array3[num7] = -1;
							num3 = 1;
							num4 = 2;
						}
						else if ((num7 > 0) & (num3 == 12))
						{
							array3[num7] = 0;
							if (num4 != 2)
							{
								num4 = 1;
							}
							num3 = 1;
						}
						else
						{
							if ((num4 == 0) | (num4 == 2))
							{
								array3[num7] = 0;
							}
							else
							{
								array3[num7] = 1;
							}
							num3++;
						}
						num7++;
					}
					while (num7 <= 11);
					int num8 = 0;
					do
					{
						if (array[num8] == num)
						{
							month = array2[num8];
							num5 = array3[num8];
						}
						num8++;
					}
					while (num8 <= 11);
					DateTime dateTime = (datGlobeBeginSelection = new DateTime(num2 + num5, month, intCompanyPeriodDay));
					datGlobeEndSelection = dateTime.AddMonths(1);
					datGlobeEndSelection = datGlobeEndSelection.AddDays(-1.0);
					int num9 = Convert.ToInt32(nudFromMonth.Value);
					datGlobeGetStartingYearFromCheckPeriod = datGlobeBeginSelection;
					if (num9 != 1)
					{
						do
						{
							datGlobeGetStartingYearFromCheckPeriod = datGlobeGetStartingYearFromCheckPeriod.AddMonths(-1);
							num9--;
						}
						while (num9 != 1);
					}
				}
			}
			else
			{
				DateTime dateTime = (datGlobeBeginSelection = new DateTime(num2, num, 1));
				datGlobeEndSelection = dateTime.AddMonths(1);
				datGlobeEndSelection = datGlobeEndSelection.AddDays(-1.0);
			}
			lblDateRangeData.Text = Strings.Format(datGlobeBeginSelection, "MMMM dd, yyyy") + " - " + Strings.Format(datToEndSelection, "MMMM dd, yyyy");
		}
	}

	private void CheckEndPeriod()
	{
		int[] array = new int[12]
		{
			1, 2, 3, 4, 5, 6, 7, 8, 9, 10,
			11, 12
		};
		int[] array2 = new int[12]
		{
			1, 2, 3, 4, 5, 6, 7, 8, 9, 10,
			11, 12
		};
		int[] array3 = new int[12]
		{
			1, 2, 3, 4, 5, 6, 7, 8, 9, 10,
			11, 12
		};
		int num = (Versioned.IsNumeric(nudToMonth.Value) ? Convert.ToInt32(nudToMonth.Value) : 0);
		int num2 = (Versioned.IsNumeric(nudFromYear.Value) ? Convert.ToInt32(nudFromYear.Value) : 0);
		string left = strCompanyPeriodSchedule;
		checked
		{
			if (Operators.CompareString(left, "R", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left, "I", TextCompare: false) == 0)
				{
					int num3 = intCompanyPeriodMonth;
					int num4 = 0;
					int num5 = 0;
					int month = 0;
					int num6 = 0;
					do
					{
						array2[num6] = num3;
						num3 = ((num3 == 12) ? 1 : (num3 + 1));
						num6++;
					}
					while (num6 <= 11);
					num3 = intCompanyPeriodMonth;
					int num7 = 0;
					do
					{
						if ((num7 == 0) & (num3 == 12))
						{
							array3[num7] = -1;
							num3 = 1;
							num4 = 2;
						}
						else if ((num7 > 0) & (num3 == 12))
						{
							array3[num7] = 0;
							if (num4 != 2)
							{
								num4 = 1;
							}
							num3 = 1;
						}
						else
						{
							if ((num4 == 0) | (num4 == 2))
							{
								array3[num7] = 0;
							}
							else
							{
								array3[num7] = 1;
							}
							num3++;
						}
						num7++;
					}
					while (num7 <= 11);
					int num8 = 0;
					do
					{
						if (array[num8] == num)
						{
							month = array2[num8];
							num5 = array3[num8];
						}
						num8++;
					}
					while (num8 <= 11);
					DateTime dateTime = (datToBeginSelection = new DateTime(num2 + num5, month, intCompanyPeriodDay));
					datToEndSelection = dateTime.AddMonths(1);
					datToEndSelection = datToEndSelection.AddDays(-1.0);
					int num9 = Convert.ToInt32(nudFromMonth.Value);
					DateTime dateTime2 = datToBeginSelection;
					if (num9 != 1)
					{
						do
						{
							dateTime2 = dateTime2.AddMonths(-1);
							num9--;
						}
						while (num9 != 1);
					}
				}
			}
			else
			{
				DateTime dateTime = (datToBeginSelection = new DateTime(num2, num, 1));
				datToEndSelection = dateTime.AddMonths(1);
				datToEndSelection = datToEndSelection.AddDays(-1.0);
			}
			lblDateRangeData.Text = Strings.Format(datGlobeBeginSelection, "MMMM dd, yyyy") + " - " + Strings.Format(datToEndSelection, "MMMM dd, yyyy");
		}
	}

	private void ProcessForm(ref Form Forms, string strAccessForm)
	{
		if ((Operators.CompareString(modCipher.FindAccess(modVariable.strShareCurrentPosition, strAccessForm, "ADD"), "Y", TextCompare: false) == 0) | (Operators.CompareString(modCipher.FindAccess(modVariable.strShareCurrentPosition, strAccessForm, "UPDATE"), "Y", TextCompare: false) == 0) | (Operators.CompareString(modCipher.FindAccess(modVariable.strShareCurrentPosition, strAccessForm, "DELETE"), "Y", TextCompare: false) == 0))
		{
			AddOwnedForm(Forms);
			Forms.Show();
			Hide();
			return;
		}
		frmPasswordAccess frmPasswordAccess2 = new frmPasswordAccess();
		modVariable.strShareOverwriteAccess = "";
		AddOwnedForm(Forms);
		Forms.AddOwnedForm(frmPasswordAccess2);
		frmPasswordAccess2.strForm = strAccessForm;
		frmPasswordAccess2.strAccess = "ADD";
		frmPasswordAccess2.Show();
		Hide();
	}

	public override void ProcessOK()
	{
		frmRPViewerReport frmRPViewerReport2 = new frmRPViewerReport();
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string text = "";
		string text2 = "";
		blnPass = true;
		if (decimal.Compare(nudToMonth.Value, nudFromMonth.Value) < 0)
		{
			blnPass = false;
			modMessages.DateLaterError("TO MONTH", "FROM MONTH");
			nudFromMonth.Focus();
		}
		if ((optUnofficial.Checked & optSingle.Checked) && Operators.CompareString(cmbBenefit.Text.Trim(), "Benefit UO", TextCompare: false) == 0)
		{
			blnPass = false;
			modMessages.VariableError("There is no Benefit UO for Unofficial");
			cmbBenefit.Focus();
		}
		if (!blnPass)
		{
			return;
		}
		Convert.ToInt32(nudFromMonth.Value);
		Convert.ToInt32(nudToMonth.Value);
		Enabled = false;
		if (optAllBenefit.Checked)
		{
			if (optOfficial.Checked)
			{
				if (optAll.Checked)
				{
					text = "SELECT Payroll.employee_code, 'Other Benefit' AS type, period_month, date_day, Payroll_Other_Benefit.benefit_code, Benefit.name AS benefit_name, Payroll_Other_Benefit.amount FROM Payroll INNER JOIN Payroll_Other_Benefit ON Payroll.ref_code = Payroll_Other_Benefit.ref_code INNER JOIN Benefit ON Payroll_Other_Benefit.benefit_code = Benefit.code WHERE Payroll_Other_Benefit.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "' UNION SELECT Payroll.employee_code, 'De Minimis Benefit' AS type, period_month,  date_day, Payroll_DeMinimis_Benefit.benefit_code, Benefit.name AS benefit_name, Payroll_DeMinimis_Benefit.amount FROM Payroll INNER JOIN Payroll_DeMinimis_Benefit ON Payroll.ref_code = Payroll_DeMinimis_Benefit.ref_code INNER JOIN Benefit ON Payroll_DeMinimis_Benefit.benefit_code = Benefit.code WHERE Payroll_DeMinimis_Benefit.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "' UNION SELECT Payroll.employee_code, 'Taxable Other Form Compensation' AS type, period_month,  date_day, Payroll_Other_Form_Compensation.other_form_compensation_code AS benefit_code, Other_Form_Compensation.name AS benefit_name, Payroll_Other_Form_Compensation.amount FROM Payroll INNER JOIN Payroll_Other_Form_Compensation ON Payroll.ref_code = Payroll_Other_Form_Compensation.ref_code INNER JOIN Other_Form_Compensation ON Payroll_Other_Form_Compensation.other_form_compensation_code = Other_Form_Compensation.code WHERE Payroll_Other_Form_Compensation.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datGlobeEndSelection, "MM/dd/yyyy") + "' UNION SELECT Payroll.employee_code, 'Benefit UO' AS type, period_month,  date_day, Payroll_Benefit_UO.benefit_uo_code AS benefit_code, Benefit_UO.name AS benefit_name, Payroll_Benefit_UO.amount FROM Payroll INNER JOIN Payroll_Benefit_UO ON Payroll.ref_code = Payroll_Benefit_UO.ref_code INNER JOIN Benefit_UO ON Payroll_Benefit_UO.benefit_uo_code = Benefit_UO.code WHERE Payroll_Benefit_UO.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "' UNION SELECT Payroll.employee_code, 'Insurance' AS type, period_month,  date_day, Payroll_Insurance.benefit_code AS benefit_code, Benefit.name AS benefit_name, Payroll_Insurance.amount FROM Payroll INNER JOIN Payroll_Insurance ON Payroll.ref_code = Payroll_Insurance.ref_code INNER JOIN Benefit ON Payroll_Insurance.benefit_code = Benefit.code WHERE Payroll_Insurance.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "'";
				}
				else
				{
					text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT code FROM (SELECT code, RTRIM(RTRIM(last_name) + ', ' + RTRIM(first_name) + ' ' + RTRIM(middle_name) + ' ' + RTRIM(suffix)) AS name FROM Employee WHERE code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE status = 'O' AND '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' <= end_date  AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "' >= [start_date]) AND code IN (SELECT employee_code FROM (SELECT employee_code, ROW_NUMBER() OVER (PARTITION BY employee_code ORDER BY [date] DESC ) AS ranking, department_code FROM Employee_Salary_Rate WHERE [date] <= '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "') AS Employee_Department WHERE ranking = 1 AND department_code = ", cmbDepartment.SelectedValue), ") "), ") AS Employee"));
					text = "SELECT Payroll.employee_code, 'Other Benefit' AS type, period_month,  date_day, Payroll_Other_Benefit.benefit_code, Benefit.name AS benefit_name, Payroll_Other_Benefit.amount FROM Payroll INNER JOIN Payroll_Other_Benefit ON Payroll.ref_code = Payroll_Other_Benefit.ref_code INNER JOIN Benefit ON Payroll_Other_Benefit.benefit_code = Benefit.code WHERE Payroll.employee_code IN (" + text2 + ") AND Payroll_Other_Benefit.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "' UNION SELECT Payroll.employee_code, 'De Minimis Benefit' AS type, period_month,  date_day, Payroll_DeMinimis_Benefit.benefit_code, Benefit.name AS benefit_name, Payroll_DeMinimis_Benefit.amount FROM Payroll INNER JOIN Payroll_DeMinimis_Benefit ON Payroll.ref_code = Payroll_DeMinimis_Benefit.ref_code INNER JOIN Benefit ON Payroll_DeMinimis_Benefit.benefit_code = Benefit.code WHERE Payroll.employee_code IN (" + text2 + ") AND Payroll_DeMinimis_Benefit.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "' UNION SELECT Payroll.employee_code, 'Taxable Other Form Compensation' AS type, period_month,  date_day, Payroll_Other_Form_Compensation.other_form_compensation_code AS benefit_code, Other_Form_Compensation.name AS benefit_name, Payroll_Other_Form_Compensation.amount FROM Payroll INNER JOIN Payroll_Other_Form_Compensation ON Payroll.ref_code = Payroll_Other_Form_Compensation.ref_code INNER JOIN Other_Form_Compensation ON Payroll_Other_Form_Compensation.other_form_compensation_code = Other_Form_Compensation.code WHERE Payroll.employee_code IN (" + text2 + ") AND Payroll_Other_Form_Compensation.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "' UNION SELECT Payroll.employee_code, 'Benefit UO' AS type, period_month,  date_day, Payroll_Benefit_UO.benefit_uo_code AS benefit_code, Benefit_UO.name AS benefit_name, Payroll_Benefit_UO.amount FROM Payroll INNER JOIN Payroll_Benefit_UO ON Payroll.ref_code = Payroll_Benefit_UO.ref_code INNER JOIN Benefit_UO ON Payroll_Benefit_UO.benefit_uo_code = Benefit_UO.code WHERE Payroll.employee_code IN (" + text2 + ") AND Payroll_Benefit_UO.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "' UNION SELECT Payroll.employee_code, 'Insurance' AS type, period_month,  date_day, Payroll_Insurance.benefit_code, Benefit.name AS benefit_name, Payroll_Insurance.amount FROM Payroll INNER JOIN Payroll_Insurance ON Payroll.ref_code = Payroll_Insurance.ref_code INNER JOIN Benefit ON Payroll_Insurance.benefit_code = Benefit.code WHERE Payroll.employee_code IN (" + text2 + ") AND Payroll_Insurance.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "'";
				}
			}
			else if (optAll.Checked)
			{
				text = "SELECT Off_Payroll.employee_code, 'Other Benefit' AS type, period_month,  date_day, Off_Payroll_Other_Benefit.benefit_code, Benefit.name AS benefit_name, Off_Payroll_Other_Benefit.amount FROM Off_Payroll INNER JOIN Off_Payroll_Other_Benefit ON Off_Payroll.ref_code = Off_Payroll_Other_Benefit.ref_code INNER JOIN Benefit ON Off_Payroll_Other_Benefit.benefit_code = Benefit.code WHERE Off_Payroll_Other_Benefit.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "' UNION SELECT Off_Payroll.employee_code, 'De Minimis Benefit' AS type, period_month,  date_day, Off_Payroll_DeMinimis_Benefit.benefit_code, Benefit.name AS benefit_name, Off_Payroll_DeMinimis_Benefit.amount FROM Off_Payroll INNER JOIN Off_Payroll_DeMinimis_Benefit ON Off_Payroll.ref_code = Off_Payroll_DeMinimis_Benefit.ref_code INNER JOIN Benefit ON Off_Payroll_DeMinimis_Benefit.benefit_code = Benefit.code WHERE Off_Payroll_DeMinimis_Benefit.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "' UNION SELECT Off_Payroll.employee_code, 'Taxable Other Form Compensation' AS type, period_month,  date_day, Off_Payroll_Other_Form_Compensation.other_form_compensation_code AS benefit_code, Other_Form_Compensation.name AS benefit_name, Off_Payroll_Other_Form_Compensation.amount FROM Off_Payroll INNER JOIN Off_Payroll_Other_Form_Compensation ON Off_Payroll.ref_code = Off_Payroll_Other_Form_Compensation.ref_code INNER JOIN Other_Form_Compensation ON Off_Payroll_Other_Form_Compensation.other_form_compensation_code = Other_Form_Compensation.code WHERE Off_Payroll_Other_Form_Compensation.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "' UNION SELECT Off_Payroll.employee_code, 'Insurance' AS type, period_month,  date_day, Off_Payroll_Insurance.benefit_code, Benefit.name AS benefit_name, Off_Payroll_Insurance.amount FROM Off_Payroll INNER JOIN Off_Payroll_Insurance ON Off_Payroll.ref_code = Off_Payroll_Insurance.ref_code INNER JOIN Benefit ON Off_Payroll_Insurance.benefit_code = Benefit.code WHERE Off_Payroll_Insurance.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "'";
			}
			else
			{
				text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT code FROM (SELECT code, RTRIM(RTRIM(last_name) + ', ' + RTRIM(first_name) + ' ' + RTRIM(middle_name) + ' ' + RTRIM(suffix)) AS name FROM Employee WHERE code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE status = 'U' AND '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' <= end_date  AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "' >= [start_date]) AND code IN (SELECT employee_code FROM (SELECT employee_code, ROW_NUMBER() OVER (PARTITION BY employee_code ORDER BY [date] DESC ) AS ranking, department_code FROM Employee_Salary_Rate WHERE [date] <= '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "') AS Employee_Department WHERE ranking = 1 AND department_code = ", cmbDepartment.SelectedValue), ") "), ") AS Employee"));
				text = "SELECT Off_Payroll.employee_code, 'Other Benefit' AS type, period_month,  date_day, Off_Payroll_Other_Benefit.benefit_code, Benefit.name AS benefit_name, Off_Payroll_Other_Benefit.amount FROM Off_Payroll INNER JOIN Off_Payroll_Other_Benefit ON Off_Payroll.ref_code = Off_Payroll_Other_Benefit.ref_code INNER JOIN Benefit ON Off_Payroll_Other_Benefit.benefit_code = Benefit.code WHERE Off_Payroll.employee_code IN (" + text2 + ") AND Off_Payroll_Other_Benefit.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "' UNION SELECT Off_Payroll.employee_code, 'De Minimis Benefit' AS type, period_month,  date_day, Off_Payroll_DeMinimis_Benefit.benefit_code, Benefit.name AS benefit_name, Off_Payroll_DeMinimis_Benefit.amount FROM Off_Payroll INNER JOIN Off_Payroll_DeMinimis_Benefit ON Off_Payroll.ref_code = Off_Payroll_DeMinimis_Benefit.ref_code INNER JOIN Benefit ON Off_Payroll_DeMinimis_Benefit.benefit_code = Benefit.code WHERE Off_Payroll.employee_code IN (" + text2 + ") AND Off_Payroll_DeMinimis_Benefit.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "' UNION SELECT Off_Payroll.employee_code, 'Taxable Other Form Compensation' AS type, period_month,  date_day, Off_Payroll_Other_Form_Compensation.other_form_compensation_code AS benefit_code, Other_Form_Compensation.name AS benefit_name, Off_Payroll_Other_Form_Compensation.amount FROM Off_Payroll INNER JOIN Off_Payroll_Other_Form_Compensation ON Off_Payroll.ref_code = Off_Payroll_Other_Form_Compensation.ref_code INNER JOIN Other_Form_Compensation ON Off_Payroll_Other_Form_Compensation.other_form_compensation_code = Other_Form_Compensation.code WHERE Off_Payroll.employee_code IN (" + text2 + ") AND Off_Payroll_Other_Form_Compensation.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "' UNION SELECT Off_Payroll.employee_code, 'Insurance' AS type, period_month,  date_day, Off_Payroll_Insurance.benefit_code, Benefit.name AS benefit_name, Off_Payroll_Insurance.amount FROM Off_Payroll INNER JOIN Off_Payroll_Insurance ON Off_Payroll.ref_code = Off_Payroll_Insurance.ref_code INNER JOIN Benefit ON Off_Payroll_Insurance.benefit_code = Benefit.code WHERE Off_Payroll.employee_code IN (" + text2 + ") AND Off_Payroll_Insurance.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "'";
			}
		}
		else if (optOfficial.Checked)
		{
			if (optAll.Checked)
			{
				switch (cmbBenefit.Text.Trim())
				{
				case "De Minimis Benefit":
					text = "SELECT Payroll.employee_code, 'De Minimis Benefit' AS type, period_month,  date_day, Payroll_DeMinimis_Benefit.benefit_code, Benefit.name AS benefit_name, Payroll_DeMinimis_Benefit.amount FROM Payroll INNER JOIN Payroll_DeMinimis_Benefit ON Payroll.ref_code = Payroll_DeMinimis_Benefit.ref_code INNER JOIN Benefit ON Payroll_DeMinimis_Benefit.benefit_code = Benefit.code WHERE Payroll_DeMinimis_Benefit.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "'";
					break;
				case "Other Benefit":
					text = "SELECT Payroll.employee_code, 'Other Benefit' AS type, period_month,  date_day, Payroll_Other_Benefit.benefit_code, Benefit.name AS benefit_name, Payroll_Other_Benefit.amount FROM Payroll INNER JOIN Payroll_Other_Benefit ON Payroll.ref_code = Payroll_Other_Benefit.ref_code INNER JOIN Benefit ON Payroll_Other_Benefit.benefit_code = Benefit.code WHERE Payroll_Other_Benefit.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "'";
					break;
				case "Taxable Other Form Compensation":
					text = "SELECT Payroll.employee_code, 'Taxable Other Form Compensation' AS type, period_month,  date_day, Payroll_Other_Form_Compensation.other_form_compensation_code AS benefit_code, Other_Form_Compensation.name AS benefit_name, Payroll_Other_Form_Compensation.amount FROM Payroll INNER JOIN Payroll_Other_Form_Compensation ON Payroll.ref_code = Payroll_Other_Form_Compensation.ref_code INNER JOIN Other_Form_Compensation ON Payroll_Other_Form_Compensation.other_form_compensation_code = Other_Form_Compensation.code WHERE Payroll_Other_Form_Compensation.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datGlobeEndSelection, "MM/dd/yyyy") + "'";
					break;
				case "Benefit UO":
					text = "SELECT Payroll.employee_code, 'Benefit UO' AS type, period_month,  date_day, Payroll_Benefit_UO.benefit_uo_code AS benefit_code, Benefit_UO.name AS benefit_name, Payroll_Benefit_UO.amount FROM Payroll INNER JOIN Payroll_Benefit_UO ON Payroll.ref_code = Payroll_Benefit_UO.ref_code INNER JOIN Benefit_UO ON Payroll_Benefit_UO.benefit_uo_code = Benefit_UO.code WHERE Payroll_Benefit_UO.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "'";
					break;
				case "Insurance":
					text = "SELECT Payroll.employee_code, 'Insurance' AS type, period_month,  date_day, Payroll_Insurance.benefit_code, Benefit.name AS benefit_name, Payroll_Insurance.amount FROM Payroll INNER JOIN Payroll_Insurance ON Payroll.ref_code = Payroll_Insurance.ref_code INNER JOIN Benefit ON Payroll_Insurance.benefit_code = Benefit.code WHERE Payroll_Insurance.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "'";
					break;
				}
			}
			else
			{
				text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT code FROM (SELECT code, RTRIM(RTRIM(last_name) + ', ' + RTRIM(first_name) + ' ' + RTRIM(middle_name) + ' ' + RTRIM(suffix)) AS name FROM Employee WHERE code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE status = 'O' AND '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' <= end_date  AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "' >= [start_date]) AND code IN (SELECT employee_code FROM (SELECT employee_code, ROW_NUMBER() OVER (PARTITION BY employee_code ORDER BY [date] DESC ) AS ranking, department_code FROM Employee_Salary_Rate WHERE [date] <= '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "') AS Employee_Department WHERE ranking = 1 AND department_code = ", cmbDepartment.SelectedValue), ") "), ") AS Employee"));
				switch (cmbBenefit.Text.Trim())
				{
				case "De Minimis Benefit":
					text = "SELECT Payroll.employee_code, 'De Minimis Benefit' AS type, period_month,  date_day, Payroll_DeMinimis_Benefit.benefit_code, Benefit.name AS benefit_name, Payroll_DeMinimis_Benefit.amount FROM Payroll INNER JOIN Payroll_DeMinimis_Benefit ON Payroll.ref_code = Payroll_DeMinimis_Benefit.ref_code INNER JOIN Benefit ON Payroll_DeMinimis_Benefit.benefit_code = Benefit.code WHERE Payroll.employee_code IN (" + text2 + ") AND Payroll_DeMinimis_Benefit.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "'";
					break;
				case "Other Benefit":
					text = "SELECT Payroll.employee_code, 'Other Benefit' AS type, period_month,  date_day, Payroll_Other_Benefit.benefit_code, Benefit.name AS benefit_name, Payroll_Other_Benefit.amount FROM Payroll INNER JOIN Payroll_Other_Benefit ON Payroll.ref_code = Payroll_Other_Benefit.ref_code INNER JOIN Benefit ON Payroll_Other_Benefit.benefit_code = Benefit.code WHERE Payroll.employee_code IN (" + text2 + ") AND Payroll_Other_Benefit.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "'";
					break;
				case "Taxable Other Form Compensation":
					text = "SELECT Payroll.employee_code, 'Taxable Other Form Compensation' AS type, period_month,  date_day, Payroll_Other_Form_Compensation.other_form_compensation_code AS benefit_code, Other_Form_Compensation.name AS benefit_name, Payroll_Other_Form_Compensation.amount FROM Payroll INNER JOIN Payroll_Other_Form_Compensation ON Payroll.ref_code = Payroll_Other_Form_Compensation.ref_code INNER JOIN Other_Form_Compensation ON Payroll_Other_Form_Compensation.other_form_compensation_code = Other_Form_Compensation.code WHERE Payroll.employee_code IN (" + text2 + ") AND Payroll_Other_Form_Compensation.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "'";
					break;
				case "Benefit UO":
					text = "SELECT Payroll.employee_code, 'Benefit UO' AS type, period_month,  date_day, Payroll_Benefit_UO.benefit_uo_code AS benefit_code, Benefit_UO.name AS benefit_name, Payroll_Benefit_UO.amount FROM Payroll INNER JOIN Payroll_Benefit_UO ON Payroll.ref_code = Payroll_Benefit_UO.ref_code INNER JOIN Benefit_UO ON Payroll_Benefit_UO.benefit_uo_code = Benefit_UO.code WHERE Payroll.employee_code IN (" + text2 + ") AND Payroll_Benefit_UO.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "'";
					break;
				case "Insurance":
					text = "SELECT Payroll.employee_code, 'Insurance' AS type, period_month,  date_day, Payroll_Insurance.benefit_code, Benefit.name AS benefit_name, Payroll_Insurance.amount FROM Payroll INNER JOIN Payroll_Insurance ON Payroll.ref_code = Payroll_Insurance.ref_code INNER JOIN Benefit ON Payroll_Insurance.benefit_code = Benefit.code WHERE Payroll.employee_code IN (" + text2 + ") AND Payroll_Insurance.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "'";
					break;
				}
			}
		}
		else if (optAll.Checked)
		{
			switch (cmbBenefit.Text.Trim())
			{
			case "De Minimis Benefit":
				text = "SELECT Off_Payroll.employee_code, 'De Minimis Benefit' AS type, period_month,  date_day, Off_Payroll_DeMinimis_Benefit.benefit_code, Benefit.name AS benefit_name, Off_Payroll_DeMinimis_Benefit.amount FROM Off_Payroll INNER JOIN Off_Payroll_DeMinimis_Benefit ON Off_Payroll.ref_code = Off_Payroll_DeMinimis_Benefit.ref_code INNER JOIN Benefit ON Off_Payroll_DeMinimis_Benefit.benefit_code = Benefit.code WHERE Off_Payroll_DeMinimis_Benefit.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "'";
				break;
			case "Other Benefit":
				text = "SELECT Off_Payroll.employee_code, 'Other Benefit' AS type, period_month,  date_day, Off_Payroll_Other_Benefit.benefit_code, Benefit.name AS benefit_name, Off_Payroll_Other_Benefit.amount FROM Off_Payroll INNER JOIN Off_Payroll_Other_Benefit ON Off_Payroll.ref_code = Off_Payroll_Other_Benefit.ref_code INNER JOIN Benefit ON Off_Payroll_Other_Benefit.benefit_code = Benefit.code WHERE Off_Payroll_Other_Benefit.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "'";
				break;
			case "Taxable Other Form Compensation":
				text = "SELECT Off_Payroll.employee_code, 'Taxable Other Form Compensation' AS type, period_month,  date_day, Off_Payroll_Other_Form_Compensation.other_form_compensation_code AS benefit_code, Other_Form_Compensation.name AS benefit_name, Off_Payroll_Other_Form_Compensation.amount FROM Off_Payroll INNER JOIN Off_Payroll_Other_Form_Compensation ON Off_Payroll.ref_code = Off_Payroll_Other_Form_Compensation.ref_code INNER JOIN Other_Form_Compensation ON Off_Payroll_Other_Form_Compensation.other_form_compensation_code = Other_Form_Compensation.code WHERE Off_Payroll_Other_Form_Compensation.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "'";
				break;
			case "Insurance":
				text = "SELECT Off_Payroll.employee_code, 'Insurance' AS type, date_day, Off_Payroll_Insurance.benefit_code, Benefit.name AS benefit_name, Off_Payroll_Insurance.amount FROM Off_Payroll INNER JOIN Off_Payroll_Insurance ON Off_Payroll.ref_code = Off_Payroll_Insurance.ref_code INNER JOIN Benefit ON Off_Payroll_Insurance.benefit_code = Benefit.code WHERE Off_Payroll_Insurance.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "'";
				break;
			}
		}
		else
		{
			text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT code FROM (SELECT code, RTRIM(RTRIM(last_name) + ', ' + RTRIM(first_name) + ' ' + RTRIM(middle_name) + ' ' + RTRIM(suffix)) AS name FROM Employee WHERE code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE status = 'U' AND '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' <= end_date  AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "' >= [start_date]) AND code IN (SELECT employee_code FROM (SELECT employee_code, ROW_NUMBER() OVER (PARTITION BY employee_code ORDER BY [date] DESC ) AS ranking, department_code FROM Employee_Salary_Rate WHERE [date] <= '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "') AS Employee_Department WHERE ranking = 1 AND department_code = ", cmbDepartment.SelectedValue), ") "), ") AS Employee"));
			switch (cmbBenefit.Text.Trim())
			{
			case "De Minimis Benefit":
				text = "SELECT Off_Payroll.employee_code, 'De Minimis Benefit' AS type, period_month,  date_day, Off_Payroll_DeMinimis_Benefit.benefit_code, Benefit.name AS benefit_name, Off_Payroll_DeMinimis_Benefit.amount FROM Off_Payroll INNER JOIN Off_Payroll_DeMinimis_Benefit ON Off_Payroll.ref_code = Off_Payroll_DeMinimis_Benefit.ref_code INNER JOIN Benefit ON Off_Payroll_DeMinimis_Benefit.benefit_code = Benefit.code WHERE Off_Payroll.employee_code IN (" + text2 + ") AND Off_Payroll_DeMinimis_Benefit.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "'";
				break;
			case "Other Benefit":
				text = "SELECT Off_Payroll.employee_code, 'Other Benefit' AS type, period_month,  date_day, Off_Payroll_Other_Benefit.benefit_code, Benefit.name AS benefit_name, Off_Payroll_Other_Benefit.amount FROM Off_Payroll INNER JOIN Off_Payroll_Other_Benefit ON Off_Payroll.ref_code = Off_Payroll_Other_Benefit.ref_code INNER JOIN Benefit ON Off_Payroll_Other_Benefit.benefit_code = Benefit.code WHERE Off_Payroll.employee_code IN (" + text2 + ") AND Off_Payroll_Other_Benefit.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "'";
				break;
			case "Taxable Other Form Compensation":
				text = "SELECT Off_Payroll.employee_code, 'Taxable Other Form Compensation' AS type, period_month,  date_day, Off_Payroll_Other_Form_Compensation.other_form_compensation_code AS benefit_code, Other_Form_Compensation.name AS benefit_name, Off_Payroll_Other_Form_Compensation.amount FROM Off_Payroll INNER JOIN Off_Payroll_Other_Form_Compensation ON Off_Payroll.ref_code = Off_Payroll_Other_Form_Compensation.ref_code INNER JOIN Other_Form_Compensation ON Off_Payroll_Other_Form_Compensation.other_form_compensation_code = Other_Form_Compensation.code WHERE Off_Payroll.employee_code IN (" + text2 + ") AND Off_Payroll_Other_Form_Compensation.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "'";
				break;
			case "Insurance":
				text = "SELECT Off_Payroll.employee_code, 'Insurance' AS type, date_day, period_month,  Off_Payroll_Insurance.benefit_code, Benefit.name AS benefit_name, Off_Payroll_Insurance.amount FROM Off_Payroll INNER JOIN Off_Payroll_Insurance ON Off_Payroll.ref_code = Off_Payroll_Insurance.ref_code INNER JOIN Benefit ON Off_Payroll_Insurance.benefit_code = Benefit.code WHERE Off_Payroll.employee_code IN (" + text2 + ") AND Off_Payroll_Insurance.date_day BETWEEN '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' AND '" + Strings.Format(datToEndSelection, "MM/dd/yyyy") + "'";
				break;
			}
		}
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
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
		if (blnPass)
		{
			frmRPViewerReport2.strReportForm = "frmRPBenefitOFC";
			frmRPViewerReport2.strFormType = "REPORT";
			if (optAll.Checked)
			{
				if (optOfficial.Checked)
				{
					frmRPViewerReport2.strReportSubTitle = "(O) [ALL DEPARTMENT] " + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + " - " + Strings.Format(datToEndSelection, "MM/dd/yyyy");
				}
				else
				{
					frmRPViewerReport2.strReportSubTitle = "(U) [ALL DEPARTMENT] " + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + " - " + Strings.Format(datToEndSelection, "MM/dd/yyyy");
				}
			}
			else
			{
				frmRPViewerReport2.strReportSubTitle = "[" + Strings.UCase(cmbDepartment.Text.Trim()) + "] " + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + " - " + Strings.Format(datToEndSelection, "MM/dd/yyyy");
			}
			frmRPViewerReport2.strReportArraySql[0] = "SELECT Employee.code, last_name, first_name, middle_name, suffix, (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeEndSelection) + "' ORDER BY [date] DESC) AS department_name, (SELECT TOP 1 company_position FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeEndSelection) + "' ORDER BY [date] DESC) AS company_position FROM Employee ";
			frmRPViewerReport2.strReportArrayTable[0] = "Employee";
			frmRPViewerReport2.strReportArraySql[1] = text;
			frmRPViewerReport2.strReportArrayTable[1] = "RPOtherBenefitDate";
			frmRPViewerReport2.dblReportArrayNumber = 1m;
			if (optAllBenefit.Checked)
			{
				frmRPViewerReport2.strReportTitle = "DE MINIMIS BENEFIT, OTHER BENEFIT & TAXABLE OTHER FORM COMPENSATION REPORT";
			}
			else if (optSingle.Checked)
			{
				frmRPViewerReport2.strReportTitle = Strings.UCase(cmbBenefit.Text.Trim()) + " REPORT";
			}
			frmRPViewerReport2.blnNeedRunSQL = true;
			frmRPViewerReport2.Show();
			frmRPViewerReport2.ProcessReport();
			Enabled = true;
		}
		else
		{
			Enabled = true;
			modMessages.NoRecordInfo();
		}
	}

	private void frmRPBenefitOFC_Load(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		if (Operators.CompareString(modVariable.strShareUserAccessAllDepartment, "Y", TextCompare: false) == 0)
		{
			ComboBox o = cmbDepartment;
			modFunctions.FillGlobalCombo("Department", ref o, "", "", "");
			cmbDepartment = o;
		}
		else
		{
			ComboBox o = cmbDepartment;
			modFunctions.FillGlobalCombo("Department", ref o, " WHERE code IN " + modVariable.strShareUserAccessDepartmentCode, "", "");
			cmbDepartment = o;
		}
		nudFromMonth.Value = 1m;
		if (DateAndTime.Now.Year > 2050)
		{
			nudFromYear.Value = 2050m;
		}
		else
		{
			nudFromYear.Value = new decimal(DateAndTime.Now.Year);
		}
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = "SELECT period_schedule, period_other_month, period_other_day FROM Company_Policy WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			strCompanyPeriodSchedule = Conversions.ToString(sqlDataReader.GetValue(0));
			intCompanyPeriodMonth = Conversions.ToInteger(sqlDataReader.GetValue(1));
			intCompanyPeriodDay = Conversions.ToInteger(sqlDataReader.GetValue(2));
		}
		sqlDataReader.Close();
		CheckPeriod();
		CheckEndPeriod();
		cmbBenefit.SelectedIndex = 0;
	}

	private void nudFromMonth_ValueChanged(object sender, EventArgs e)
	{
		CheckPeriod();
	}

	private void nudToMonth_ValueChanged(object sender, EventArgs e)
	{
		CheckEndPeriod();
	}

	private void nudFromYear_ValueChanged(object sender, EventArgs e)
	{
		CheckPeriod();
		CheckEndPeriod();
	}

	private void optAll_CheckedChanged(object sender, EventArgs e)
	{
		if (optAll.Checked)
		{
			cmbDepartment.Enabled = false;
			lblDepartment.ForeColor = Color.Gray;
		}
	}

	private void optPerDepartment_CheckedChanged(object sender, EventArgs e)
	{
		if (optPerDepartment.Checked)
		{
			cmbDepartment.Enabled = true;
			lblDepartment.ForeColor = Color.Black;
		}
	}

	private void optAllBenefit_CheckedChanged(object sender, EventArgs e)
	{
		if (optAllBenefit.Checked)
		{
			lblBenefit.ForeColor = Color.Gray;
			cmbBenefit.Enabled = false;
		}
	}

	private void optSingle_CheckedChanged(object sender, EventArgs e)
	{
		if (optSingle.Checked)
		{
			lblBenefit.ForeColor = Color.Black;
			cmbBenefit.Enabled = true;
		}
	}
}
