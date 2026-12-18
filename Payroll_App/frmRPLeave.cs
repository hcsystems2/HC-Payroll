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
public class frmRPLeave : frmOK
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("grdAnnual")]
	private DataGridView _grdAnnual;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("grpEmployee")]
	private GroupBox _grpEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("optIndividualDetail")]
	private RadioButton _optIndividualDetail;

	[CompilerGenerated]
	[AccessedThroughProperty("optSummaryByEmployee")]
	private RadioButton _optSummaryByEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("grpDateRange")]
	private GroupBox _grpDateRange;

	[CompilerGenerated]
	[AccessedThroughProperty("lblToRangeData")]
	private Label _lblToRangeData;

	[CompilerGenerated]
	[AccessedThroughProperty("nudToOtherYear")]
	private ccNumericUpDown _nudToOtherYear;

	[CompilerGenerated]
	[AccessedThroughProperty("nudFromOtherYear")]
	private ccNumericUpDown _nudFromOtherYear;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFromRangeData")]
	private Label _lblFromRangeData;

	[CompilerGenerated]
	[AccessedThroughProperty("nudToOtherMonth")]
	private ccNumericUpDown _nudToOtherMonth;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFrom")]
	private Label _lblFrom;

	[CompilerGenerated]
	[AccessedThroughProperty("lblMonth")]
	private Label _lblMonth;

	[CompilerGenerated]
	[AccessedThroughProperty("lblTo")]
	private Label _lblTo;

	[CompilerGenerated]
	[AccessedThroughProperty("lblYear")]
	private Label _lblYear;

	[CompilerGenerated]
	[AccessedThroughProperty("nudFromOtherMonth")]
	private ccNumericUpDown _nudFromOtherMonth;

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
	[AccessedThroughProperty("optSummaryByDate")]
	private RadioButton _optSummaryByDate;

	[CompilerGenerated]
	[AccessedThroughProperty("optIndividualSummary")]
	private RadioButton _optIndividualSummary;

	[CompilerGenerated]
	[AccessedThroughProperty("optAnnualLeaveIndividual")]
	private RadioButton _optAnnualLeaveIndividual;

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
	[AccessedThroughProperty("optAnnualLeaveAll")]
	private RadioButton _optAnnualLeaveAll;

	[CompilerGenerated]
	[AccessedThroughProperty("grpLeave")]
	private GroupBox _grpLeave;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbLeave")]
	private ComboBox _cmbLeave;

	[CompilerGenerated]
	[AccessedThroughProperty("optSpecific")]
	private RadioButton _optSpecific;

	[CompilerGenerated]
	[AccessedThroughProperty("optAll")]
	private RadioButton _optAll;

	[CompilerGenerated]
	[AccessedThroughProperty("optBoth")]
	private RadioButton _optBoth;

	private bool blnPass;

	private string strCompanyPeriodSchedule;

	private int intCompanyPeriodMonth;

	private int intCompanyPeriodDay;

	private DateTime datGlobeFromBeginSelection;

	private DateTime datGlobeFromEndSelection;

	private int intGlobeFromSelectedPeriodMonth;

	private int intGlobeFromSelectedPeriodYear;

	private DateTime datGlobeGetStartingYearFromCheckPeriod;

	private DateTime datGlobeToBeginSelection;

	private DateTime datGlobeToEndSelection;

	private int intGlobeToSelectedPeriodMonth;

	private int intGlobeToSelectedPeriodYear;

	private DateTime datGlobeToGetStartingYearFromCheckPeriod;

	private DateTime datStartofYear;

	private DateTime datEndofYear;

	private bool blnLeaveReportDay;

	private string strLeaveCondition;

	private SqlDataAdapter myMonthDAGrid;

	private DataSet myMonthDSGrid;

	protected virtual DataGridView grdAnnual
	{
		[CompilerGenerated]
		get
		{
			return _grdAnnual;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grdAnnual = value;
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

	internal virtual RadioButton optIndividualDetail
	{
		[CompilerGenerated]
		get
		{
			return _optIndividualDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optIndividualDetail_CheckedChanged;
			RadioButton radioButton = _optIndividualDetail;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optIndividualDetail = value;
			radioButton = _optIndividualDetail;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optSummaryByEmployee
	{
		[CompilerGenerated]
		get
		{
			return _optSummaryByEmployee;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optAll_CheckedChanged;
			RadioButton radioButton = _optSummaryByEmployee;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optSummaryByEmployee = value;
			radioButton = _optSummaryByEmployee;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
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

	internal virtual Label lblToRangeData
	{
		[CompilerGenerated]
		get
		{
			return _lblToRangeData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblToRangeData = value;
		}
	}

	internal virtual ccNumericUpDown nudToOtherYear
	{
		[CompilerGenerated]
		get
		{
			return _nudToOtherYear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = nudToOtherYear_ValueChanged;
			ccNumericUpDown ccNumericUpDown2 = _nudToOtherYear;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged -= value2;
			}
			_nudToOtherYear = value;
			ccNumericUpDown2 = _nudToOtherYear;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged += value2;
			}
		}
	}

	internal virtual ccNumericUpDown nudFromOtherYear
	{
		[CompilerGenerated]
		get
		{
			return _nudFromOtherYear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = nudOtherYear_ValueChanged;
			ccNumericUpDown ccNumericUpDown2 = _nudFromOtherYear;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged -= value2;
			}
			_nudFromOtherYear = value;
			ccNumericUpDown2 = _nudFromOtherYear;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged += value2;
			}
		}
	}

	internal virtual Label lblFromRangeData
	{
		[CompilerGenerated]
		get
		{
			return _lblFromRangeData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblFromRangeData = value;
		}
	}

	internal virtual ccNumericUpDown nudToOtherMonth
	{
		[CompilerGenerated]
		get
		{
			return _nudToOtherMonth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = nudToOtherMonth_ValueChanged;
			ccNumericUpDown ccNumericUpDown2 = _nudToOtherMonth;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged -= value2;
			}
			_nudToOtherMonth = value;
			ccNumericUpDown2 = _nudToOtherMonth;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged += value2;
			}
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

	internal virtual Label lblMonth
	{
		[CompilerGenerated]
		get
		{
			return _lblMonth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblMonth = value;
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

	internal virtual ccNumericUpDown nudFromOtherMonth
	{
		[CompilerGenerated]
		get
		{
			return _nudFromOtherMonth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = nudOtherMonth_ValueChanged;
			ccNumericUpDown ccNumericUpDown2 = _nudFromOtherMonth;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged -= value2;
			}
			_nudFromOtherMonth = value;
			ccNumericUpDown2 = _nudFromOtherMonth;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged += value2;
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

	internal virtual RadioButton optSummaryByDate
	{
		[CompilerGenerated]
		get
		{
			return _optSummaryByDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optDateSummary_CheckedChanged;
			RadioButton radioButton = _optSummaryByDate;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optSummaryByDate = value;
			radioButton = _optSummaryByDate;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optIndividualSummary
	{
		[CompilerGenerated]
		get
		{
			return _optIndividualSummary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optIndividual_CheckedChanged;
			RadioButton radioButton = _optIndividualSummary;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optIndividualSummary = value;
			radioButton = _optIndividualSummary;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optAnnualLeaveIndividual
	{
		[CompilerGenerated]
		get
		{
			return _optAnnualLeaveIndividual;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optIndividualvs_CheckedChanged;
			RadioButton radioButton = _optAnnualLeaveIndividual;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optAnnualLeaveIndividual = value;
			radioButton = _optAnnualLeaveIndividual;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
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
			EventHandler value2 = optUnofficial_CheckedChanged;
			RadioButton radioButton = _optUnofficial;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optUnofficial = value;
			radioButton = _optUnofficial;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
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
			EventHandler value2 = optOfficial_CheckedChanged;
			RadioButton radioButton = _optOfficial;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optOfficial = value;
			radioButton = _optOfficial;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optAnnualLeaveAll
	{
		[CompilerGenerated]
		get
		{
			return _optAnnualLeaveAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optVSSummary_CheckedChanged;
			RadioButton radioButton = _optAnnualLeaveAll;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optAnnualLeaveAll = value;
			radioButton = _optAnnualLeaveAll;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpLeave
	{
		[CompilerGenerated]
		get
		{
			return _grpLeave;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpLeave = value;
		}
	}

	internal virtual ComboBox cmbLeave
	{
		[CompilerGenerated]
		get
		{
			return _cmbLeave;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbLeave = value;
		}
	}

	internal virtual RadioButton optSpecific
	{
		[CompilerGenerated]
		get
		{
			return _optSpecific;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optSpecific_CheckedChanged;
			RadioButton radioButton = _optSpecific;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optSpecific = value;
			radioButton = _optSpecific;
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
			EventHandler value2 = optAll_CheckedChanged_1;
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

	internal virtual RadioButton optBoth
	{
		[CompilerGenerated]
		get
		{
			return _optBoth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optBoth = value;
		}
	}

	public frmRPLeave()
	{
		Load += frmRPAbsenceTardiness_Load;
		blnPass = true;
		blnLeaveReportDay = false;
		myMonthDAGrid = new SqlDataAdapter();
		myMonthDSGrid = new DataSet();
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
		this._grdAnnual = new System.Windows.Forms.DataGridView();
		this._pnlData = new System.Windows.Forms.Panel();
		this._grpEmploymentStatus = new System.Windows.Forms.GroupBox();
		this._optUnofficial = new System.Windows.Forms.RadioButton();
		this._optOfficial = new System.Windows.Forms.RadioButton();
		this._grpDateRange = new System.Windows.Forms.GroupBox();
		this._lblToRangeData = new System.Windows.Forms.Label();
		this._nudToOtherYear = new Payroll_App.ccNumericUpDown();
		this._nudFromOtherYear = new Payroll_App.ccNumericUpDown();
		this._lblFromRangeData = new System.Windows.Forms.Label();
		this._nudToOtherMonth = new Payroll_App.ccNumericUpDown();
		this._lblFrom = new System.Windows.Forms.Label();
		this._lblMonth = new System.Windows.Forms.Label();
		this._lblTo = new System.Windows.Forms.Label();
		this._lblYear = new System.Windows.Forms.Label();
		this._nudFromOtherMonth = new Payroll_App.ccNumericUpDown();
		this._lblEmployee = new System.Windows.Forms.Label();
		this._lblCodeData = new System.Windows.Forms.Label();
		this._cmbEmployee = new System.Windows.Forms.ComboBox();
		this._lblCode = new System.Windows.Forms.Label();
		this._grpEmployee = new System.Windows.Forms.GroupBox();
		this._optAnnualLeaveAll = new System.Windows.Forms.RadioButton();
		this._optSummaryByDate = new System.Windows.Forms.RadioButton();
		this._optIndividualDetail = new System.Windows.Forms.RadioButton();
		this._optSummaryByEmployee = new System.Windows.Forms.RadioButton();
		this._optIndividualSummary = new System.Windows.Forms.RadioButton();
		this._optAnnualLeaveIndividual = new System.Windows.Forms.RadioButton();
		this._grpLeave = new System.Windows.Forms.GroupBox();
		this._cmbLeave = new System.Windows.Forms.ComboBox();
		this._optSpecific = new System.Windows.Forms.RadioButton();
		this._optAll = new System.Windows.Forms.RadioButton();
		this._optBoth = new System.Windows.Forms.RadioButton();
		((System.ComponentModel.ISupportInitialize)this._grdAnnual).BeginInit();
		this._pnlData.SuspendLayout();
		this._grpEmploymentStatus.SuspendLayout();
		this._grpDateRange.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._nudToOtherYear).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._nudFromOtherYear).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._nudToOtherMonth).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._nudFromOtherMonth).BeginInit();
		this._grpEmployee.SuspendLayout();
		this._grpLeave.SuspendLayout();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(442, 410);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(498, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(468, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(450, 25);
		this.btnTitle.Text = " REPORT - LEAVE";
		this._grdAnnual.AllowUserToAddRows = false;
		this._grdAnnual.AllowUserToDeleteRows = false;
		dataGridViewCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.Color.White;
		this._grdAnnual.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
		this._grdAnnual.BackgroundColor = System.Drawing.Color.White;
		this._grdAnnual.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdAnnual.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this._grdAnnual.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdAnnual.DataMember = "RPLeave";
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdAnnual.DefaultCellStyle = dataGridViewCellStyle3;
		this._grdAnnual.EnableHeadersVisualStyles = false;
		this._grdAnnual.GridColor = System.Drawing.Color.White;
		this._grdAnnual.Location = new System.Drawing.Point(12, 410);
		this._grdAnnual.Name = "grdAnnual";
		this._grdAnnual.ReadOnly = true;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdAnnual.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
		this._grdAnnual.RowHeadersVisible = false;
		dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
		this._grdAnnual.RowsDefaultCellStyle = dataGridViewCellStyle5;
		this._grdAnnual.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdAnnual.Size = new System.Drawing.Size(373, 25);
		this._grdAnnual.TabIndex = 81;
		this._grdAnnual.TabStop = false;
		this._grdAnnual.Visible = false;
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._grpEmploymentStatus);
		this._pnlData.Controls.Add(this._grpDateRange);
		this._pnlData.Controls.Add(this._lblEmployee);
		this._pnlData.Controls.Add(this._lblCodeData);
		this._pnlData.Controls.Add(this._cmbEmployee);
		this._pnlData.Controls.Add(this._lblCode);
		this._pnlData.Controls.Add(this._grpEmployee);
		this._pnlData.Controls.Add(this._grpLeave);
		this._pnlData.Location = new System.Drawing.Point(12, 61);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(510, 343);
		this._pnlData.TabIndex = 0;
		this._grpEmploymentStatus.Controls.Add(this._optBoth);
		this._grpEmploymentStatus.Controls.Add(this._optUnofficial);
		this._grpEmploymentStatus.Controls.Add(this._optOfficial);
		this._grpEmploymentStatus.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpEmploymentStatus.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpEmploymentStatus.Location = new System.Drawing.Point(15, 111);
		this._grpEmploymentStatus.Name = "grpEmploymentStatus";
		this._grpEmploymentStatus.Size = new System.Drawing.Size(114, 101);
		this._grpEmploymentStatus.TabIndex = 1;
		this._grpEmploymentStatus.TabStop = false;
		this._grpEmploymentStatus.Text = "Employment Status";
		this._optUnofficial.AutoSize = true;
		this._optUnofficial.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optUnofficial.ForeColor = System.Drawing.Color.Black;
		this._optUnofficial.Location = new System.Drawing.Point(20, 52);
		this._optUnofficial.Name = "optUnofficial";
		this._optUnofficial.Size = new System.Drawing.Size(75, 19);
		this._optUnofficial.TabIndex = 2;
		this._optUnofficial.Text = "Unofficial";
		this._optUnofficial.UseVisualStyleBackColor = true;
		this._optOfficial.AutoSize = true;
		this._optOfficial.Checked = true;
		this._optOfficial.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optOfficial.ForeColor = System.Drawing.Color.Black;
		this._optOfficial.Location = new System.Drawing.Point(20, 33);
		this._optOfficial.Name = "optOfficial";
		this._optOfficial.Size = new System.Drawing.Size(62, 19);
		this._optOfficial.TabIndex = 0;
		this._optOfficial.TabStop = true;
		this._optOfficial.Text = "Official";
		this._optOfficial.UseVisualStyleBackColor = true;
		this._grpDateRange.Controls.Add(this._lblToRangeData);
		this._grpDateRange.Controls.Add(this._nudToOtherYear);
		this._grpDateRange.Controls.Add(this._nudFromOtherYear);
		this._grpDateRange.Controls.Add(this._lblFromRangeData);
		this._grpDateRange.Controls.Add(this._nudToOtherMonth);
		this._grpDateRange.Controls.Add(this._lblFrom);
		this._grpDateRange.Controls.Add(this._lblMonth);
		this._grpDateRange.Controls.Add(this._lblTo);
		this._grpDateRange.Controls.Add(this._lblYear);
		this._grpDateRange.Controls.Add(this._nudFromOtherMonth);
		this._grpDateRange.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpDateRange.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpDateRange.Location = new System.Drawing.Point(15, 5);
		this._grpDateRange.Name = "grpDateRange";
		this._grpDateRange.Size = new System.Drawing.Size(476, 100);
		this._grpDateRange.TabIndex = 0;
		this._grpDateRange.TabStop = false;
		this._grpDateRange.Text = "Date Range";
		this._lblToRangeData.BackColor = System.Drawing.Color.White;
		this._lblToRangeData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblToRangeData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblToRangeData.ForeColor = System.Drawing.Color.Black;
		this._lblToRangeData.Location = new System.Drawing.Point(182, 64);
		this._lblToRangeData.Name = "lblToRangeData";
		this._lblToRangeData.Size = new System.Drawing.Size(265, 23);
		this._lblToRangeData.TabIndex = 108;
		this._lblToRangeData.Text = "NEW";
		this._lblToRangeData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._nudToOtherYear.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._nudToOtherYear.ForeColor = System.Drawing.Color.Black;
		this._nudToOtherYear.Location = new System.Drawing.Point(74, 64);
		this._nudToOtherYear.Maximum = new decimal(new int[4] { 2050, 0, 0, 0 });
		this._nudToOtherYear.Minimum = new decimal(new int[4] { 2016, 0, 0, 0 });
		this._nudToOtherYear.Name = "nudToOtherYear";
		this._nudToOtherYear.Size = new System.Drawing.Size(49, 21);
		this._nudToOtherYear.TabIndex = 2;
		this._nudToOtherYear.Value = new decimal(new int[4] { 2050, 0, 0, 0 });
		this._nudFromOtherYear.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._nudFromOtherYear.ForeColor = System.Drawing.Color.Black;
		this._nudFromOtherYear.Location = new System.Drawing.Point(74, 28);
		this._nudFromOtherYear.Maximum = new decimal(new int[4] { 2050, 0, 0, 0 });
		this._nudFromOtherYear.Minimum = new decimal(new int[4] { 2016, 0, 0, 0 });
		this._nudFromOtherYear.Name = "nudFromOtherYear";
		this._nudFromOtherYear.Size = new System.Drawing.Size(49, 21);
		this._nudFromOtherYear.TabIndex = 0;
		this._nudFromOtherYear.Value = new decimal(new int[4] { 2050, 0, 0, 0 });
		this._lblFromRangeData.BackColor = System.Drawing.Color.White;
		this._lblFromRangeData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblFromRangeData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFromRangeData.ForeColor = System.Drawing.Color.Black;
		this._lblFromRangeData.Location = new System.Drawing.Point(182, 28);
		this._lblFromRangeData.Name = "lblFromRangeData";
		this._lblFromRangeData.Size = new System.Drawing.Size(265, 23);
		this._lblFromRangeData.TabIndex = 91;
		this._lblFromRangeData.Text = "NEW";
		this._lblFromRangeData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._nudToOtherMonth.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._nudToOtherMonth.ForeColor = System.Drawing.Color.Black;
		this._nudToOtherMonth.Location = new System.Drawing.Point(133, 64);
		this._nudToOtherMonth.Maximum = new decimal(new int[4] { 12, 0, 0, 0 });
		this._nudToOtherMonth.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this._nudToOtherMonth.Name = "nudToOtherMonth";
		this._nudToOtherMonth.Size = new System.Drawing.Size(42, 21);
		this._nudToOtherMonth.TabIndex = 3;
		this._nudToOtherMonth.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		this._lblFrom.AutoSize = true;
		this._lblFrom.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFrom.ForeColor = System.Drawing.Color.Black;
		this._lblFrom.Location = new System.Drawing.Point(29, 30);
		this._lblFrom.Name = "lblFrom";
		this._lblFrom.Size = new System.Drawing.Size(36, 15);
		this._lblFrom.TabIndex = 90;
		this._lblFrom.Text = "From";
		this._lblMonth.AutoSize = true;
		this._lblMonth.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblMonth.ForeColor = System.Drawing.Color.Black;
		this._lblMonth.Location = new System.Drawing.Point(131, 10);
		this._lblMonth.Name = "lblMonth";
		this._lblMonth.Size = new System.Drawing.Size(44, 15);
		this._lblMonth.TabIndex = 106;
		this._lblMonth.Text = "Month";
		this._lblTo.AutoSize = true;
		this._lblTo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblTo.ForeColor = System.Drawing.Color.Black;
		this._lblTo.Location = new System.Drawing.Point(29, 67);
		this._lblTo.Name = "lblTo";
		this._lblTo.Size = new System.Drawing.Size(19, 15);
		this._lblTo.TabIndex = 88;
		this._lblTo.Text = "To";
		this._lblYear.AutoSize = true;
		this._lblYear.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblYear.ForeColor = System.Drawing.Color.Black;
		this._lblYear.Location = new System.Drawing.Point(83, 10);
		this._lblYear.Name = "lblYear";
		this._lblYear.Size = new System.Drawing.Size(31, 15);
		this._lblYear.TabIndex = 107;
		this._lblYear.Text = "Year";
		this._nudFromOtherMonth.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._nudFromOtherMonth.ForeColor = System.Drawing.Color.Black;
		this._nudFromOtherMonth.Location = new System.Drawing.Point(133, 28);
		this._nudFromOtherMonth.Maximum = new decimal(new int[4] { 12, 0, 0, 0 });
		this._nudFromOtherMonth.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this._nudFromOtherMonth.Name = "nudFromOtherMonth";
		this._nudFromOtherMonth.Size = new System.Drawing.Size(42, 21);
		this._nudFromOtherMonth.TabIndex = 1;
		this._nudFromOtherMonth.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		this._lblEmployee.BackColor = System.Drawing.Color.Transparent;
		this._lblEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEmployee.ForeColor = System.Drawing.Color.Gray;
		this._lblEmployee.Location = new System.Drawing.Point(79, 281);
		this._lblEmployee.Name = "lblEmployee";
		this._lblEmployee.Size = new System.Drawing.Size(412, 21);
		this._lblEmployee.TabIndex = 404;
		this._lblEmployee.Text = "Employee";
		this._lblEmployee.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblCodeData.BackColor = System.Drawing.Color.White;
		this._lblCodeData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblCodeData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCodeData.ForeColor = System.Drawing.Color.Black;
		this._lblCodeData.Location = new System.Drawing.Point(14, 305);
		this._lblCodeData.Name = "lblCodeData";
		this._lblCodeData.Size = new System.Drawing.Size(59, 23);
		this._lblCodeData.TabIndex = 405;
		this._lblCodeData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._cmbEmployee.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbEmployee.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbEmployee.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbEmployee.DisplayMember = "name";
		this._cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbEmployee.Enabled = false;
		this._cmbEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbEmployee.ForeColor = System.Drawing.Color.Black;
		this._cmbEmployee.Location = new System.Drawing.Point(79, 305);
		this._cmbEmployee.Name = "cmbEmployee";
		this._cmbEmployee.Size = new System.Drawing.Size(412, 23);
		this._cmbEmployee.TabIndex = 4;
		this._cmbEmployee.ValueMember = "code";
		this._lblCode.BackColor = System.Drawing.Color.Transparent;
		this._lblCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCode.ForeColor = System.Drawing.Color.Black;
		this._lblCode.Location = new System.Drawing.Point(14, 281);
		this._lblCode.Name = "lblCode";
		this._lblCode.Size = new System.Drawing.Size(59, 21);
		this._lblCode.TabIndex = 406;
		this._lblCode.Text = "Code";
		this._lblCode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._grpEmployee.Controls.Add(this._optAnnualLeaveAll);
		this._grpEmployee.Controls.Add(this._optSummaryByDate);
		this._grpEmployee.Controls.Add(this._optIndividualDetail);
		this._grpEmployee.Controls.Add(this._optSummaryByEmployee);
		this._grpEmployee.Controls.Add(this._optIndividualSummary);
		this._grpEmployee.Controls.Add(this._optAnnualLeaveIndividual);
		this._grpEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpEmployee.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpEmployee.Location = new System.Drawing.Point(135, 111);
		this._grpEmployee.Name = "grpEmployee";
		this._grpEmployee.Size = new System.Drawing.Size(356, 101);
		this._grpEmployee.TabIndex = 2;
		this._grpEmployee.TabStop = false;
		this._grpEmployee.Text = "Type";
		this._optAnnualLeaveAll.AutoSize = true;
		this._optAnnualLeaveAll.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optAnnualLeaveAll.ForeColor = System.Drawing.Color.Black;
		this._optAnnualLeaveAll.Location = new System.Drawing.Point(10, 22);
		this._optAnnualLeaveAll.Name = "optAnnualLeaveAll";
		this._optAnnualLeaveAll.Size = new System.Drawing.Size(147, 19);
		this._optAnnualLeaveAll.TabIndex = 0;
		this._optAnnualLeaveAll.Text = "Annual Leave YTD (All)";
		this._optAnnualLeaveAll.UseVisualStyleBackColor = true;
		this._optSummaryByDate.AutoSize = true;
		this._optSummaryByDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optSummaryByDate.ForeColor = System.Drawing.Color.Black;
		this._optSummaryByDate.Location = new System.Drawing.Point(198, 47);
		this._optSummaryByDate.Name = "optSummaryByDate";
		this._optSummaryByDate.Size = new System.Drawing.Size(122, 19);
		this._optSummaryByDate.TabIndex = 4;
		this._optSummaryByDate.Text = "Summary By Date";
		this._optSummaryByDate.UseVisualStyleBackColor = true;
		this._optIndividualDetail.AutoSize = true;
		this._optIndividualDetail.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optIndividualDetail.ForeColor = System.Drawing.Color.Black;
		this._optIndividualDetail.Location = new System.Drawing.Point(10, 72);
		this._optIndividualDetail.Name = "optIndividualDetail";
		this._optIndividualDetail.Size = new System.Drawing.Size(112, 19);
		this._optIndividualDetail.TabIndex = 2;
		this._optIndividualDetail.Text = "Individual Detail";
		this._optIndividualDetail.UseVisualStyleBackColor = true;
		this._optSummaryByEmployee.AutoSize = true;
		this._optSummaryByEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optSummaryByEmployee.ForeColor = System.Drawing.Color.Black;
		this._optSummaryByEmployee.Location = new System.Drawing.Point(198, 72);
		this._optSummaryByEmployee.Name = "optSummaryByEmployee";
		this._optSummaryByEmployee.Size = new System.Drawing.Size(150, 19);
		this._optSummaryByEmployee.TabIndex = 5;
		this._optSummaryByEmployee.Text = "Summary By Employee";
		this._optSummaryByEmployee.UseVisualStyleBackColor = true;
		this._optIndividualSummary.AutoSize = true;
		this._optIndividualSummary.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optIndividualSummary.ForeColor = System.Drawing.Color.Black;
		this._optIndividualSummary.Location = new System.Drawing.Point(198, 22);
		this._optIndividualSummary.Name = "optIndividualSummary";
		this._optIndividualSummary.Size = new System.Drawing.Size(132, 19);
		this._optIndividualSummary.TabIndex = 3;
		this._optIndividualSummary.Text = "Individual Summary";
		this._optIndividualSummary.UseVisualStyleBackColor = true;
		this._optAnnualLeaveIndividual.AutoSize = true;
		this._optAnnualLeaveIndividual.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optAnnualLeaveIndividual.ForeColor = System.Drawing.Color.Black;
		this._optAnnualLeaveIndividual.Location = new System.Drawing.Point(10, 47);
		this._optAnnualLeaveIndividual.Name = "optAnnualLeaveIndividual";
		this._optAnnualLeaveIndividual.Size = new System.Drawing.Size(185, 19);
		this._optAnnualLeaveIndividual.TabIndex = 1;
		this._optAnnualLeaveIndividual.Text = "Annual Leave YTD (Individual)";
		this._optAnnualLeaveIndividual.UseVisualStyleBackColor = true;
		this._grpLeave.Controls.Add(this._cmbLeave);
		this._grpLeave.Controls.Add(this._optSpecific);
		this._grpLeave.Controls.Add(this._optAll);
		this._grpLeave.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpLeave.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpLeave.Location = new System.Drawing.Point(14, 218);
		this._grpLeave.Name = "grpLeave";
		this._grpLeave.Size = new System.Drawing.Size(477, 57);
		this._grpLeave.TabIndex = 3;
		this._grpLeave.TabStop = false;
		this._grpLeave.Text = "Leave";
		this._cmbLeave.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbLeave.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbLeave.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbLeave.DisplayMember = "name";
		this._cmbLeave.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbLeave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbLeave.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbLeave.ForeColor = System.Drawing.Color.Black;
		this._cmbLeave.Location = new System.Drawing.Point(160, 22);
		this._cmbLeave.Name = "cmbLeave";
		this._cmbLeave.Size = new System.Drawing.Size(304, 23);
		this._cmbLeave.TabIndex = 2;
		this._cmbLeave.ValueMember = "code";
		this._optSpecific.AutoSize = true;
		this._optSpecific.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optSpecific.ForeColor = System.Drawing.Color.Black;
		this._optSpecific.Location = new System.Drawing.Point(71, 23);
		this._optSpecific.Name = "optSpecific";
		this._optSpecific.Size = new System.Drawing.Size(65, 19);
		this._optSpecific.TabIndex = 1;
		this._optSpecific.Text = "Specific";
		this._optSpecific.UseVisualStyleBackColor = true;
		this._optAll.AutoSize = true;
		this._optAll.Checked = true;
		this._optAll.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optAll.ForeColor = System.Drawing.Color.Black;
		this._optAll.Location = new System.Drawing.Point(16, 23);
		this._optAll.Name = "optAll";
		this._optAll.Size = new System.Drawing.Size(39, 19);
		this._optAll.TabIndex = 0;
		this._optAll.TabStop = true;
		this._optAll.Text = "All";
		this._optAll.UseVisualStyleBackColor = true;
		this._optBoth.AutoSize = true;
		this._optBoth.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optBoth.ForeColor = System.Drawing.Color.Black;
		this._optBoth.Location = new System.Drawing.Point(20, 72);
		this._optBoth.Name = "optBoth";
		this._optBoth.Size = new System.Drawing.Size(51, 19);
		this._optBoth.TabIndex = 3;
		this._optBoth.Text = "Both";
		this._optBoth.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(540, 449);
		base.Controls.Add(this._grdAnnual);
		base.Controls.Add(this._pnlData);
		base.Name = "frmRPLeave";
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this._grdAnnual, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		((System.ComponentModel.ISupportInitialize)this._grdAnnual).EndInit();
		this._pnlData.ResumeLayout(false);
		this._grpEmploymentStatus.ResumeLayout(false);
		this._grpEmploymentStatus.PerformLayout();
		this._grpDateRange.ResumeLayout(false);
		this._grpDateRange.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._nudToOtherYear).EndInit();
		((System.ComponentModel.ISupportInitialize)this._nudFromOtherYear).EndInit();
		((System.ComponentModel.ISupportInitialize)this._nudToOtherMonth).EndInit();
		((System.ComponentModel.ISupportInitialize)this._nudFromOtherMonth).EndInit();
		this._grpEmployee.ResumeLayout(false);
		this._grpEmployee.PerformLayout();
		this._grpLeave.ResumeLayout(false);
		this._grpLeave.PerformLayout();
		base.ResumeLayout(false);
	}

	private void MonthFill(double dblCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[10];
		myMonthDAGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS ref_code, 0 AS period_year, 0 AS period_month, '' AS payroll_type, 0.0 AS salary_rate, '' AS salary_rate_type, 0 AS day_type_code, CONVERT(date, '01/01/0001') AS [date], 0 AS detail_code, '' AS detail_name, 0.0 AS leave_with_pay, 0.0 AS leave_without_pay, 0.0 AS leave_amount FROM Payroll WHERE ref_code = 0", selectConnection);
		myMonthDAGrid.Fill(myMonthDSGrid, "RPPayroll");
		array[0] = myMonthDSGrid.Tables[0].Columns["employee_code"];
		array[1] = myMonthDSGrid.Tables[0].Columns["ref_code"];
		array[2] = myMonthDSGrid.Tables[0].Columns["period_year"];
		array[3] = myMonthDSGrid.Tables[0].Columns["period_month"];
		array[4] = myMonthDSGrid.Tables[0].Columns["payroll_type"];
		array[5] = myMonthDSGrid.Tables[0].Columns["salary_rate"];
		array[6] = myMonthDSGrid.Tables[0].Columns["salary_rate_type"];
		array[7] = myMonthDSGrid.Tables[0].Columns["day_type_code"];
		array[8] = myMonthDSGrid.Tables[0].Columns["date"];
		array[9] = myMonthDSGrid.Tables[0].Columns["detail_code"];
		myMonthDSGrid.Tables[0].PrimaryKey = array;
		DataColumn[] array2 = new DataColumn[5];
		myMonthDAGrid = new SqlDataAdapter("SELECT 0 AS period_year, 0 AS period_month, 0 AS employee_code, CONVERT(date, '01/01/0001') AS [date], 0 AS detail_code, 0.0 AS leave_with_pay, 0.0 AS leave_without_pay, 0.0 AS leave_amount FROM Employee WHERE code = 0 ", selectConnection);
		myMonthDAGrid.Fill(myMonthDSGrid, "RPLeave");
		array2[0] = myMonthDSGrid.Tables[1].Columns["period_year"];
		array2[1] = myMonthDSGrid.Tables[1].Columns["period_month"];
		array2[2] = myMonthDSGrid.Tables[1].Columns["employee_code"];
		array2[3] = myMonthDSGrid.Tables[1].Columns["date"];
		array2[4] = myMonthDSGrid.Tables[1].Columns["detail_code"];
		myMonthDSGrid.Tables[1].PrimaryKey = array2;
		DataColumn[] array3 = new DataColumn[1];
		if (dblCodeNumber > 0.0)
		{
			myMonthDAGrid = new SqlDataAdapter("SELECT Employee.code, last_name, first_name, middle_name, suffix, (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeToEndSelection) + "' ORDER BY [date] DESC) AS department_name, (SELECT TOP 1 company_position FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeToEndSelection) + "' ORDER BY [date] DESC) AS company_position, (SELECT TOP 1 salary FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeToEndSelection) + "' ORDER BY [date] DESC) AS salary_rate, (SELECT TOP 1 leave_day FROM Employee_Leave WHERE Employee_Leave.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeToEndSelection) + "' ORDER BY [date] DESC) AS annual_leave FROM Employee WHERE code = " + Conversions.ToString(dblCodeNumber), selectConnection);
		}
		else
		{
			myMonthDAGrid = new SqlDataAdapter("SELECT Employee.code, last_name, first_name, middle_name, suffix, (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeToEndSelection) + "' ORDER BY [date] DESC) AS department_name, (SELECT TOP 1 company_position FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeToEndSelection) + "' ORDER BY [date] DESC) AS company_position, (SELECT TOP 1 salary FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeToEndSelection) + "' ORDER BY [date] DESC) AS salary_rate, (SELECT TOP 1 leave_day FROM Employee_Leave WHERE Employee_Leave.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeToEndSelection) + "' ORDER BY [date] DESC) AS annual_leave FROM Employee ", selectConnection);
		}
		myMonthDAGrid.Fill(myMonthDSGrid, "Employee");
		array3[0] = myMonthDSGrid.Tables[2].Columns["code"];
		myMonthDSGrid.Tables[2].PrimaryKey = array3;
		DataColumn[] array4 = new DataColumn[1];
		myMonthDAGrid = new SqlDataAdapter("SELECT code, name FROM Benefit WHERE [type] = 'L' ", selectConnection);
		myMonthDAGrid.Fill(myMonthDSGrid, "Benefit");
		array4[0] = myMonthDSGrid.Tables[3].Columns["code"];
		myMonthDSGrid.Tables[3].PrimaryKey = array4;
	}

	private void MonthGridDelete()
	{
		myMonthDSGrid.Clear();
	}

	private void CheckFromPeriod()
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
		int num = (Versioned.IsNumeric(nudFromOtherMonth.Value) ? Convert.ToInt32(nudFromOtherMonth.Value) : 0);
		int num2 = (Versioned.IsNumeric(nudFromOtherYear.Value) ? Convert.ToInt32(nudFromOtherYear.Value) : 0);
		intGlobeFromSelectedPeriodMonth = num;
		intGlobeFromSelectedPeriodYear = num2;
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
					DateTime dateTime = (datGlobeFromBeginSelection = new DateTime(num2 + num5, month, intCompanyPeriodDay));
					datGlobeFromEndSelection = dateTime.AddMonths(1);
					datGlobeFromEndSelection = datGlobeFromEndSelection.AddDays(-1.0);
					int num9 = Convert.ToInt32(nudFromOtherMonth.Value);
					datGlobeGetStartingYearFromCheckPeriod = datGlobeFromBeginSelection;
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
				DateTime dateTime = (datGlobeFromBeginSelection = new DateTime(num2, num, 1));
				datGlobeFromEndSelection = dateTime.AddMonths(1);
				datGlobeFromEndSelection = datGlobeFromEndSelection.AddDays(-1.0);
			}
			datStartofYear = datGlobeFromBeginSelection;
			lblFromRangeData.Text = Strings.Format(datGlobeFromBeginSelection, "MMMM dd, yyyy") + " - " + Strings.Format(datGlobeFromEndSelection, "MMMM dd, yyyy");
		}
	}

	private void CheckToPeriod()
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
		int num = (Versioned.IsNumeric(nudToOtherMonth.Value) ? Convert.ToInt32(nudToOtherMonth.Value) : 0);
		int num2 = (Versioned.IsNumeric(nudToOtherYear.Value) ? Convert.ToInt32(nudToOtherYear.Value) : 0);
		intGlobeToSelectedPeriodMonth = num;
		intGlobeToSelectedPeriodYear = num2;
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
					DateTime dateTime = (datGlobeToBeginSelection = new DateTime(num2 + num5, month, intCompanyPeriodDay));
					datGlobeToEndSelection = dateTime.AddMonths(1);
					datGlobeToEndSelection = datGlobeToEndSelection.AddDays(-1.0);
					int num9 = Convert.ToInt32(nudFromOtherMonth.Value);
					datGlobeToGetStartingYearFromCheckPeriod = datGlobeToBeginSelection;
					if (num9 != 1)
					{
						do
						{
							datGlobeToGetStartingYearFromCheckPeriod = datGlobeToGetStartingYearFromCheckPeriod.AddMonths(-1);
							num9--;
						}
						while (num9 != 1);
					}
				}
			}
			else
			{
				DateTime dateTime = (datGlobeToBeginSelection = new DateTime(num2, num, 1));
				datGlobeToEndSelection = dateTime.AddMonths(1);
				datGlobeToEndSelection = datGlobeToEndSelection.AddDays(-1.0);
			}
			datEndofYear = datGlobeToEndSelection;
			lblToRangeData.Text = Strings.Format(datGlobeToBeginSelection, "MMMM dd, yyyy") + " - " + Strings.Format(datGlobeToEndSelection, "MMMM dd, yyyy");
		}
	}

	private void CheckCurrentPeriod(int intHereMonth, int intHereYear, ref DateTime datHereFrom, ref DateTime datHereTo)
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
		int num = (Versioned.IsNumeric(intHereMonth) ? intHereMonth : 0);
		int num2 = (Versioned.IsNumeric(intHereYear) ? intHereYear : 0);
		string left = strCompanyPeriodSchedule;
		checked
		{
			if (Operators.CompareString(left, "R", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left, "I", TextCompare: false) != 0)
				{
					return;
				}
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
				DateTime dateTime = (datHereFrom = new DateTime(num2 + num5, month, intCompanyPeriodDay));
				datHereTo = dateTime.AddMonths(1);
				datHereTo = datHereTo.AddDays(-1.0);
				int num9 = intHereMonth;
				datGlobeGetStartingYearFromCheckPeriod = datHereFrom;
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
			else
			{
				DateTime dateTime = (datHereFrom = new DateTime(num2, num, 1));
				datHereTo = dateTime.AddMonths(1);
				datHereTo = datHereTo.AddDays(-1.0);
			}
		}
	}

	public void CheckComputeType(int intEmployeeCode, DateTime datRangeFrom, DateTime datRangeTo, ref int intDayRateCounter, ref int intMonthRateCounter)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		intDayRateCounter = 0;
		intMonthRateCounter = 0;
		sqlCommand.CommandText = "SELECT * FROM (SELECT employee_code, [date] AS from_date, CASE WHEN LEAD ([date]) OVER (PARTITION BY employee_code ORDER BY [date]) IS NULL THEN '12/31/9999' ELSE DATEADD(DAY, -1, LEAD ([date]) OVER (PARTITION BY employee_code ORDER BY [date])) END  AS to_date, [type] FROM Employee_Salary_Rate) AS Employee_Salary_Rate WHERE '" + Conversions.ToString(datRangeFrom) + "' <= to_date AND '" + Conversions.ToString(datRangeTo) + "' >= from_date AND employee_code = " + Conversions.ToString(intEmployeeCode);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		checked
		{
			if (sqlDataReader.Read())
			{
				do
				{
					if (Operators.ConditionalCompareObjectEqual(sqlDataReader.GetValue(3), "D", TextCompare: false))
					{
						intDayRateCounter++;
					}
					else if (Operators.ConditionalCompareObjectEqual(sqlDataReader.GetValue(3), "M", TextCompare: false))
					{
						intMonthRateCounter++;
					}
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			sqlConnection.Close();
		}
	}

	private void ComputeReport(int intConditionEmployeeCode)
	{
		object[] array = new object[5];
		string text = "";
		bool flag = false;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		decimal num5 = 0m;
		decimal num6 = 0m;
		decimal num7 = 0m;
		num = intGlobeFromSelectedPeriodYear;
		num2 = intGlobeFromSelectedPeriodMonth;
		text = ((intConditionEmployeeCode != 0) ? (" AND employee_code = " + Conversions.ToString(intConditionEmployeeCode)) : "");
		checked
		{
			do
			{
				DataTable dataTable = myMonthDSGrid.Tables["RPPayroll"];
				num3 = 0;
				num4 = 0;
				num5 = 0m;
				num6 = 0m;
				num7 = 0m;
				DataRow[] array2 = dataTable.Select("period_year = " + Conversions.ToString(num) + " AND period_month = " + Conversions.ToString(num2) + text, "period_year ASC, period_month ASC, employee_code ASC, detail_code ASC");
				foreach (DataRow dataRow in array2)
				{
					if (num3 == 0)
					{
						num3 = Conversions.ToInteger(dataRow["employee_code"]);
						num4 = Conversions.ToInteger(dataRow["detail_code"]);
					}
					if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectNotEqual(num3, dataRow["employee_code"], TextCompare: false), Operators.CompareObjectNotEqual(num4, dataRow["detail_code"], TextCompare: false))))
					{
						DataTable dataTable2 = myMonthDSGrid.Tables["RPLeave"];
						DateTime dateTime = new DateTime(num, num2, 1);
						array[0] = num;
						array[1] = num2;
						array[2] = num3;
						array[3] = dateTime;
						array[4] = num4;
						DataRow dataRow2 = dataTable2.Rows.Find(array);
						if (dataRow2 == null)
						{
							dataRow2 = dataTable2.NewRow();
							dataRow2["period_year"] = num;
							dataRow2["period_month"] = num2;
							dataRow2["employee_code"] = num3;
							dataRow2["date"] = dateTime;
							dataRow2["detail_code"] = num4;
							dataRow2["leave_with_pay"] = num5;
							dataRow2["leave_without_pay"] = num6;
							dataRow2["leave_amount"] = num7;
							dataTable2.Rows.Add(dataRow2);
						}
						num3 = Conversions.ToInteger(dataRow["employee_code"]);
						num4 = Conversions.ToInteger(dataRow["detail_code"]);
						num5 = 0m;
						num6 = 0m;
						num7 = 0m;
					}
					num5 = Conversions.ToDecimal(Operators.AddObject(num5, dataRow["leave_with_pay"]));
					num6 = Conversions.ToDecimal(Operators.AddObject(num6, dataRow["leave_without_pay"]));
					num7 = Conversions.ToDecimal(Operators.AddObject(num7, dataRow["leave_amount"]));
				}
				if (num3 > 0)
				{
					DataTable dataTable2 = myMonthDSGrid.Tables["RPLeave"];
					DateTime dateTime = new DateTime(num, num2, 1);
					array[0] = num;
					array[1] = num2;
					array[2] = num3;
					array[3] = dateTime;
					array[4] = num4;
					DataRow dataRow2 = dataTable2.Rows.Find(array);
					if (dataRow2 == null)
					{
						dataRow2 = dataTable2.NewRow();
						dataRow2["period_year"] = num;
						dataRow2["period_month"] = num2;
						dataRow2["employee_code"] = num3;
						dataRow2["date"] = dateTime;
						dataRow2["detail_code"] = num4;
						dataRow2["leave_with_pay"] = num5;
						dataRow2["leave_without_pay"] = num6;
						dataRow2["leave_amount"] = num7;
						dataTable2.Rows.Add(dataRow2);
					}
				}
				num2++;
				if (num2 == 13)
				{
					num++;
					num2 = 1;
				}
				if (((num == intGlobeToSelectedPeriodYear) & (num2 > intGlobeToSelectedPeriodMonth)) | (num > intGlobeToSelectedPeriodYear))
				{
					flag = true;
				}
			}
			while (!flag);
			DataRow[] array3 = myMonthDSGrid.Tables["RPLeave"].Select("leave_with_pay = 0 AND leave_without_pay = 0");
			foreach (DataRow dataRow in array3)
			{
				dataRow.Delete();
			}
		}
	}

	private void ComputeReportDate(int intConditionEmployeeCode)
	{
		object[] array = new object[5];
		string text = "";
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		decimal num5 = 0m;
		decimal num6 = 0m;
		decimal num7 = 0m;
		num = intGlobeFromSelectedPeriodYear;
		num2 = intGlobeFromSelectedPeriodMonth;
		text = ((intConditionEmployeeCode != 0) ? (" AND employee_code = " + Conversions.ToString(intConditionEmployeeCode)) : "");
		DataTable dataTable = myMonthDSGrid.Tables["RPPayroll"];
		num3 = 0;
		num4 = 0;
		num5 = 0m;
		num6 = 0m;
		num7 = 0m;
		DataRow[] array2 = dataTable.Select(text, "employee_code ASC, detail_code ASC");
		foreach (DataRow dataRow in array2)
		{
			if (num3 == 0)
			{
				num3 = Conversions.ToInteger(dataRow["employee_code"]);
				num4 = Conversions.ToInteger(dataRow["detail_code"]);
			}
			if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectNotEqual(num3, dataRow["employee_code"], TextCompare: false), Operators.CompareObjectNotEqual(num4, dataRow["detail_code"], TextCompare: false))))
			{
				DataTable dataTable2 = myMonthDSGrid.Tables["RPLeave"];
				DateTime dateTime = new DateTime(num, num2, 1);
				array[0] = num;
				array[1] = num2;
				array[2] = num3;
				array[3] = dateTime;
				array[4] = num4;
				DataRow dataRow2 = dataTable2.Rows.Find(array);
				if (dataRow2 == null)
				{
					dataRow2 = dataTable2.NewRow();
					dataRow2["period_year"] = num;
					dataRow2["period_month"] = num2;
					dataRow2["employee_code"] = num3;
					dataRow2["date"] = dateTime;
					dataRow2["detail_code"] = num4;
					dataRow2["leave_with_pay"] = num5;
					dataRow2["leave_without_pay"] = num6;
					dataRow2["leave_amount"] = num7;
					dataTable2.Rows.Add(dataRow2);
				}
				num3 = Conversions.ToInteger(dataRow["employee_code"]);
				num4 = Conversions.ToInteger(dataRow["detail_code"]);
				num5 = 0m;
				num6 = 0m;
				num7 = 0m;
			}
			num5 = Conversions.ToDecimal(Operators.AddObject(num5, dataRow["leave_with_pay"]));
			num6 = Conversions.ToDecimal(Operators.AddObject(num6, dataRow["leave_without_pay"]));
			num7 = Conversions.ToDecimal(Operators.AddObject(num7, dataRow["leave_amount"]));
		}
		if (num3 > 0)
		{
			DataTable dataTable2 = myMonthDSGrid.Tables["RPLeave"];
			DateTime dateTime = new DateTime(num, num2, 1);
			array[0] = num;
			array[1] = num2;
			array[2] = num3;
			array[3] = dateTime;
			array[4] = num4;
			DataRow dataRow2 = dataTable2.Rows.Find(array);
			if (dataRow2 == null)
			{
				dataRow2 = dataTable2.NewRow();
				dataRow2["period_year"] = num;
				dataRow2["period_month"] = num2;
				dataRow2["employee_code"] = num3;
				dataRow2["date"] = dateTime;
				dataRow2["detail_code"] = num4;
				dataRow2["leave_with_pay"] = num5;
				dataRow2["leave_without_pay"] = num6;
				dataRow2["leave_amount"] = num7;
				dataTable2.Rows.Add(dataRow2);
			}
		}
		DataRow[] array3 = myMonthDSGrid.Tables["RPLeave"].Select("leave_with_pay = 0 AND leave_without_pay = 0");
		foreach (DataRow dataRow in array3)
		{
			dataRow.Delete();
		}
	}

	private void ComputeReportDetail(int intConditionEmployeeCode)
	{
		object[] array = new object[5];
		string text = "";
		bool flag = false;
		int num = 0;
		int num2 = 0;
		num = intGlobeFromSelectedPeriodYear;
		num2 = intGlobeFromSelectedPeriodMonth;
		text = ((intConditionEmployeeCode != 0) ? (" AND employee_code = " + Conversions.ToString(intConditionEmployeeCode)) : "");
		checked
		{
			do
			{
				DataRow[] array2 = myMonthDSGrid.Tables["RPPayroll"].Select("period_year = " + Conversions.ToString(num) + " AND period_month = " + Conversions.ToString(num2) + text);
				foreach (DataRow dataRow in array2)
				{
					DataTable dataTable = myMonthDSGrid.Tables["RPLeave"];
					array[0] = num;
					array[1] = num2;
					array[2] = RuntimeHelpers.GetObjectValue(dataRow["employee_code"]);
					array[3] = RuntimeHelpers.GetObjectValue(dataRow["date"]);
					array[4] = RuntimeHelpers.GetObjectValue(dataRow["detail_code"]);
					DataRow dataRow2 = dataTable.Rows.Find(array);
					if (dataRow2 == null)
					{
						dataRow2 = dataTable.NewRow();
						dataRow2["period_year"] = num;
						dataRow2["period_month"] = num2;
						dataRow2["employee_code"] = RuntimeHelpers.GetObjectValue(dataRow["employee_code"]);
						dataRow2["date"] = RuntimeHelpers.GetObjectValue(dataRow["date"]);
						dataRow2["detail_code"] = RuntimeHelpers.GetObjectValue(dataRow["detail_code"]);
						dataRow2["leave_with_pay"] = RuntimeHelpers.GetObjectValue(dataRow["leave_with_pay"]);
						dataRow2["leave_without_pay"] = RuntimeHelpers.GetObjectValue(dataRow["leave_without_pay"]);
						dataRow2["leave_amount"] = RuntimeHelpers.GetObjectValue(dataRow["leave_amount"]);
						dataTable.Rows.Add(dataRow2);
					}
					else
					{
						modMessages.ExistError("Record");
					}
				}
				num2++;
				if (num2 == 13)
				{
					num++;
					num2 = 1;
				}
				if (((num == intGlobeToSelectedPeriodYear) & (num2 > intGlobeToSelectedPeriodMonth)) | (num > intGlobeToSelectedPeriodYear))
				{
					flag = true;
				}
			}
			while (!flag);
			DataRow[] array3 = myMonthDSGrid.Tables["RPLeave"].Select("leave_with_pay = 0 AND leave_without_pay = 0");
			foreach (DataRow dataRow in array3)
			{
				dataRow.Delete();
			}
		}
	}

	private void ComputeLeave(double dblRefCode, int intEmployeeCode, DateTime datBeginCoverage, DateTime datEndCoverage, string strType)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[10];
		decimal num = 0m;
		string text = "";
		int num2 = 0;
		int num3 = 0;
		decimal d = 0m;
		decimal num4 = 0m;
		string companyPeriodSchedule = modFunctions.GetCompanyPeriodSchedule();
		int num5 = 0;
		string text2 = "";
		decimal num6 = 0m;
		decimal num7 = 0m;
		blnPass = true;
		DataTable dataTable = myMonthDSGrid.Tables["RPPayroll"];
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		int num8 = 0;
		int intDayRateCounter = default;
		int intMonthRateCounter = default;
		do
		{
			DateTime dateTime;
			DateTime dateTime2;
			if (num8 == 0)
			{
				if (Operators.CompareString(companyPeriodSchedule, "R", TextCompare: false) == 0)
				{
					dateTime = datBeginCoverage;
					dateTime2 = datBeginCoverage.AddDays(14.0);
				}
				else
				{
					dateTime = datBeginCoverage;
					dateTime2 = datEndCoverage.AddDays(-15.0);
				}
				CheckComputeType(intEmployeeCode, dateTime, dateTime2, ref intDayRateCounter, ref intMonthRateCounter);
			}
			else
			{
				if (Operators.CompareString(companyPeriodSchedule, "R", TextCompare: false) == 0)
				{
					dateTime = datBeginCoverage.AddDays(15.0);
					dateTime2 = datEndCoverage;
				}
				else
				{
					dateTime = datEndCoverage.AddDays(-14.0);
					dateTime2 = datEndCoverage;
				}
				CheckComputeType(intEmployeeCode, dateTime, dateTime2, ref intDayRateCounter, ref intMonthRateCounter);
			}
			if (Operators.CompareString(strType, "SUMMARY", TextCompare: false) == 0)
			{
				sqlCommand.CommandText = "SELECT Payroll_Leave.ref_code, Payroll_Leave.salary, Payroll_Leave.salary_type, Payroll_Leave.eemr, Payroll_Leave.cola, Payroll_Leave.mwe, Payroll_Leave.benefit_code, Benefit.name, Payroll.period_year, Payroll.period_month, SUM(leave_hour) AS leave_hour FROM Payroll_Leave INNER JOIN Benefit ON Payroll_Leave.benefit_code = Benefit.code INNER JOIN Payroll ON Payroll_Leave.ref_code = Payroll.ref_code WHERE " + strLeaveCondition + " Payroll.employee_code = " + Conversions.ToString(intEmployeeCode) + " AND leave_with_pay = 'Y' AND date_day BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "' GROUP BY Payroll_Leave.ref_code, Payroll_Leave.salary, Payroll_Leave.salary_type, Payroll_Leave.eemr, Payroll_Leave.cola, Payroll_Leave.mwe, benefit_code, Benefit.name, Payroll.period_year, Payroll.period_month";
			}
			else
			{
				sqlCommand.CommandText = "SELECT Payroll_Leave.ref_code, Payroll_Leave.salary, Payroll_Leave.salary_type, Payroll_Leave.eemr, Payroll_Leave.cola, Payroll_Leave.mwe, Payroll_Leave.benefit_code, Benefit.name, Payroll.period_year, Payroll.period_month, leave_hour, Payroll_Leave.date_day FROM Payroll_Leave INNER JOIN Benefit ON Payroll_Leave.benefit_code = Benefit.code INNER JOIN Payroll ON Payroll_Leave.ref_code = Payroll.ref_code WHERE " + strLeaveCondition + " Payroll.employee_code = " + Conversions.ToString(intEmployeeCode) + " AND leave_with_pay = 'Y' AND date_day BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "'";
			}
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				do
				{
					num = Conversions.ToDecimal(sqlDataReader.GetValue(1));
					text = Conversions.ToString(sqlDataReader.GetValue(2));
					num4 = Conversions.ToDecimal(sqlDataReader.GetValue(3));
					Conversions.ToDecimal(sqlDataReader.GetValue(4));
					Conversions.ToString(sqlDataReader.GetValue(5));
					num5 = Conversions.ToInteger(sqlDataReader.GetValue(6));
					text2 = Conversions.ToString(sqlDataReader.GetValue(7));
					num2 = Conversions.ToInteger(sqlDataReader.GetValue(8));
					num3 = Conversions.ToInteger(sqlDataReader.GetValue(9));
					num6 = Conversions.ToDecimal(sqlDataReader.GetValue(10));
					DateTime dateTime3 = ((Operators.CompareString(strType, "SUMMARY", TextCompare: false) != 0) ? Conversions.ToDate(sqlDataReader.GetValue(11)) : Conversions.ToDate(Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy")));
					object value = sqlDataReader.GetValue(2);
					if (Operators.ConditionalCompareObjectEqual(value, "M", TextCompare: false))
					{
						d = Conversions.ToDecimal(Strings.Format(decimal.Divide(decimal.Multiply(num, 12m), num4), "#,###.##"));
					}
					else if (Operators.ConditionalCompareObjectEqual(value, "D", TextCompare: false))
					{
						d = num;
					}
					num7 = decimal.Multiply(d, decimal.Divide(num6, 8m));
					array[0] = intEmployeeCode;
					array[1] = dblRefCode;
					array[2] = num2;
					array[3] = num3;
					array[4] = "PL";
					array[5] = num;
					array[6] = text;
					array[7] = 0;
					if (Operators.CompareString(strType, "SUMMARY", TextCompare: false) == 0)
					{
						array[8] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
					}
					else
					{
						array[8] = dateTime3;
					}
					array[9] = num5;
					DataRow dataRow = dataTable.Rows.Find(array);
					if (dataRow == null)
					{
						dataRow = dataTable.NewRow();
						dataRow["employee_code"] = intEmployeeCode;
						dataRow["ref_code"] = dblRefCode;
						dataRow["period_year"] = num2;
						dataRow["period_month"] = num3;
						dataRow["payroll_type"] = "PL";
						dataRow["salary_rate"] = num;
						dataRow["salary_rate_type"] = text;
						dataRow["day_type_code"] = 0;
						if (Operators.CompareString(strType, "SUMMARY", TextCompare: false) == 0)
						{
							dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
						}
						else
						{
							dataRow["date"] = dateTime3;
						}
						dataRow["detail_code"] = num5;
						dataRow["detail_name"] = text2;
						if (!blnLeaveReportDay)
						{
							dataRow["leave_with_pay"] = num6;
						}
						else
						{
							dataRow["leave_with_pay"] = decimal.Divide(num6, 8m);
						}
						dataRow["leave_without_pay"] = 0;
						dataRow["leave_amount"] = num7;
						dataTable.Rows.Add(dataRow);
					}
					else
					{
						if (!blnLeaveReportDay)
						{
							dataRow["leave_with_pay"] = Operators.AddObject(dataRow["leave_with_pay"], num6);
						}
						else
						{
							dataRow["leave_with_pay"] = Operators.AddObject(dataRow["leave_with_pay"], decimal.Divide(num6, 8m));
						}
						dataRow["leave_amount"] = Operators.AddObject(dataRow["leave_amount"], num7);
					}
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			if (Operators.CompareString(strType, "SUMMARY", TextCompare: false) == 0)
			{
				sqlCommand.CommandText = "SELECT Payroll_Leave.ref_code, Payroll_Leave.salary, Payroll_Leave.salary_type, Payroll_Leave.eemr, Payroll_Leave.cola, Payroll_Leave.mwe, Payroll_Leave.benefit_code, Benefit.name, Payroll.period_year, Payroll.period_month, SUM(leave_hour) AS leave_hour FROM Payroll_Leave INNER JOIN Benefit ON Payroll_Leave.benefit_code = Benefit.code INNER JOIN Payroll ON Payroll_Leave.ref_code = Payroll.ref_code WHERE " + strLeaveCondition + " Payroll.employee_code = " + Conversions.ToString(intEmployeeCode) + " AND leave_with_pay = 'N' AND date_day BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "' GROUP BY Payroll_Leave.ref_code, Payroll_Leave.salary, Payroll_Leave.salary_type, Payroll_Leave.eemr, Payroll_Leave.cola, Payroll_Leave.mwe, benefit_code, Benefit.name, Payroll.period_year, Payroll.period_month";
			}
			else
			{
				sqlCommand.CommandText = "SELECT Payroll_Leave.ref_code, Payroll_Leave.salary, Payroll_Leave.salary_type, Payroll_Leave.eemr, Payroll_Leave.cola, Payroll_Leave.mwe, Payroll_Leave.benefit_code, Benefit.name, Payroll.period_year, Payroll.period_month, leave_hour, Payroll_Leave.date_day FROM Payroll_Leave INNER JOIN Benefit ON Payroll_Leave.benefit_code = Benefit.code INNER JOIN Payroll ON Payroll_Leave.ref_code = Payroll.ref_code WHERE " + strLeaveCondition + " Payroll.employee_code = " + Conversions.ToString(intEmployeeCode) + " AND leave_with_pay = 'N' AND date_day BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "'";
			}
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				do
				{
					num = Conversions.ToDecimal(sqlDataReader.GetValue(1));
					text = Conversions.ToString(sqlDataReader.GetValue(2));
					Conversions.ToDecimal(sqlDataReader.GetValue(4));
					Conversions.ToString(sqlDataReader.GetValue(5));
					num5 = Conversions.ToInteger(sqlDataReader.GetValue(6));
					text2 = Conversions.ToString(sqlDataReader.GetValue(7));
					num2 = Conversions.ToInteger(sqlDataReader.GetValue(8));
					num3 = Conversions.ToInteger(sqlDataReader.GetValue(9));
					num6 = Conversions.ToDecimal(sqlDataReader.GetValue(10));
					DateTime dateTime3 = ((Operators.CompareString(strType, "SUMMARY", TextCompare: false) != 0) ? Conversions.ToDate(sqlDataReader.GetValue(11)) : Conversions.ToDate(Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy")));
					num7 = 0m;
					array[0] = intEmployeeCode;
					array[1] = dblRefCode;
					array[2] = num2;
					array[3] = num3;
					array[4] = "PL";
					array[5] = num;
					array[6] = text;
					array[7] = 0;
					if (Operators.CompareString(strType, "SUMMARY", TextCompare: false) == 0)
					{
						array[8] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
					}
					else
					{
						array[8] = dateTime3;
					}
					array[9] = num5;
					DataRow dataRow = dataTable.Rows.Find(array);
					if (dataRow == null)
					{
						dataRow = dataTable.NewRow();
						dataRow["employee_code"] = intEmployeeCode;
						dataRow["ref_code"] = dblRefCode;
						dataRow["period_year"] = num2;
						dataRow["period_month"] = num3;
						dataRow["payroll_type"] = "PL";
						dataRow["salary_rate"] = num;
						dataRow["salary_rate_type"] = text;
						dataRow["day_type_code"] = 0;
						if (Operators.CompareString(strType, "SUMMARY", TextCompare: false) == 0)
						{
							dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
						}
						else
						{
							dataRow["date"] = dateTime3;
						}
						dataRow["detail_code"] = num5;
						dataRow["detail_name"] = text2;
						dataRow["leave_with_pay"] = 0;
						if (!blnLeaveReportDay)
						{
							dataRow["leave_without_pay"] = num6;
						}
						else
						{
							dataRow["leave_without_pay"] = decimal.Divide(num6, 8m);
						}
						dataRow["leave_amount"] = 0;
						dataTable.Rows.Add(dataRow);
					}
					else if (!blnLeaveReportDay)
					{
						dataRow["leave_without_pay"] = Operators.AddObject(dataRow["leave_without_pay"], num6);
					}
					else
					{
						dataRow["leave_without_pay"] = Operators.AddObject(dataRow["leave_without_pay"], decimal.Divide(num6, 8m));
					}
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			num8 = checked(num8 + 1);
		}
		while (num8 <= 1);
		sqlConnection.Close();
	}

	private void ComputeOffLeave(double dblRefCode, int intEmployeeCode, DateTime datBeginCoverage, DateTime datEndCoverage, string strType)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[10];
		decimal num = 0m;
		string text = "";
		int num2 = 0;
		int num3 = 0;
		decimal d = 0m;
		decimal num4 = 0m;
		string companyPeriodSchedule = modFunctions.GetCompanyPeriodSchedule();
		int num5 = 0;
		string text2 = "";
		decimal num6 = 0m;
		decimal num7 = 0m;
		blnPass = true;
		DataTable dataTable = myMonthDSGrid.Tables["RPPayroll"];
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		int num8 = 0;
		int intDayRateCounter = default;
		int intMonthRateCounter = default;
		do
		{
			DateTime dateTime;
			DateTime dateTime2;
			if (num8 == 0)
			{
				if (Operators.CompareString(companyPeriodSchedule, "R", TextCompare: false) == 0)
				{
					dateTime = datBeginCoverage;
					dateTime2 = datBeginCoverage.AddDays(14.0);
				}
				else
				{
					dateTime = datBeginCoverage;
					dateTime2 = datEndCoverage.AddDays(-15.0);
				}
				CheckComputeType(intEmployeeCode, dateTime, dateTime2, ref intDayRateCounter, ref intMonthRateCounter);
			}
			else
			{
				if (Operators.CompareString(companyPeriodSchedule, "R", TextCompare: false) == 0)
				{
					dateTime = datBeginCoverage.AddDays(15.0);
					dateTime2 = datEndCoverage;
				}
				else
				{
					dateTime = datEndCoverage.AddDays(-14.0);
					dateTime2 = datEndCoverage;
				}
				CheckComputeType(intEmployeeCode, dateTime, dateTime2, ref intDayRateCounter, ref intMonthRateCounter);
			}
			if (Operators.CompareString(strType, "SUMMARY", TextCompare: false) == 0)
			{
				sqlCommand.CommandText = "SELECT Off_Payroll_Leave.ref_code, Off_Payroll_Leave.salary, Off_Payroll_Leave.salary_type, Off_Payroll_Leave.eemr, Off_Payroll_Leave.cola, Off_Payroll_Leave.mwe, Off_Payroll_Leave.benefit_code, Benefit.name, Off_Payroll.period_year, Off_Payroll.period_month, SUM(leave_hour) AS leave_hour FROM Off_Payroll_Leave INNER JOIN Benefit ON Off_Payroll_Leave.benefit_code = Benefit.code INNER JOIN Off_Payroll ON Off_Payroll_Leave.ref_code = Off_Payroll.ref_code WHERE " + strLeaveCondition + " Off_Payroll.employee_code = " + Conversions.ToString(intEmployeeCode) + " AND leave_with_pay = 'Y' AND date_day BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "' GROUP BY Off_Payroll_Leave.ref_code, Off_Payroll_Leave.salary, Off_Payroll_Leave.salary_type, Off_Payroll_Leave.eemr, Off_Payroll_Leave.cola, Off_Payroll_Leave.mwe, benefit_code, Benefit.name, Off_Payroll.period_year, Off_Payroll.period_month";
			}
			else
			{
				sqlCommand.CommandText = "SELECT Off_Payroll_Leave.ref_code, Off_Payroll_Leave.salary, Off_Payroll_Leave.salary_type, Off_Payroll_Leave.eemr, Off_Payroll_Leave.cola, Off_Payroll_Leave.mwe, Off_Payroll_Leave.benefit_code, Benefit.name, Off_Payroll.period_year, Off_Payroll.period_month, leave_hour, Off_Payroll_Leave.date_day FROM Off_Payroll_Leave INNER JOIN Benefit ON Off_Payroll_Leave.benefit_code = Benefit.code INNER JOIN Off_Payroll ON Off_Payroll_Leave.ref_code = Off_Payroll.ref_code WHERE " + strLeaveCondition + " Off_Payroll.employee_code = " + Conversions.ToString(intEmployeeCode) + " AND leave_with_pay = 'Y' AND date_day BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "'";
			}
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				do
				{
					num = Conversions.ToDecimal(sqlDataReader.GetValue(1));
					text = Conversions.ToString(sqlDataReader.GetValue(2));
					num4 = Conversions.ToDecimal(sqlDataReader.GetValue(3));
					Conversions.ToDecimal(sqlDataReader.GetValue(4));
					Conversions.ToString(sqlDataReader.GetValue(5));
					num5 = Conversions.ToInteger(sqlDataReader.GetValue(6));
					text2 = Conversions.ToString(sqlDataReader.GetValue(7));
					num2 = Conversions.ToInteger(sqlDataReader.GetValue(8));
					num3 = Conversions.ToInteger(sqlDataReader.GetValue(9));
					num6 = Conversions.ToDecimal(sqlDataReader.GetValue(10));
					DateTime dateTime3 = ((Operators.CompareString(strType, "SUMMARY", TextCompare: false) != 0) ? Conversions.ToDate(sqlDataReader.GetValue(11)) : Conversions.ToDate(Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy")));
					object value = sqlDataReader.GetValue(2);
					if (Operators.ConditionalCompareObjectEqual(value, "M", TextCompare: false))
					{
						d = Conversions.ToDecimal(Strings.Format(decimal.Divide(decimal.Multiply(num, 12m), num4), "#,###.##"));
					}
					else if (Operators.ConditionalCompareObjectEqual(value, "D", TextCompare: false))
					{
						d = num;
					}
					num7 = decimal.Multiply(d, decimal.Divide(num6, 8m));
					array[0] = intEmployeeCode;
					array[1] = dblRefCode;
					array[2] = num2;
					array[3] = num3;
					array[4] = "PL";
					array[5] = num;
					array[6] = text;
					array[7] = 0;
					if (Operators.CompareString(strType, "SUMMARY", TextCompare: false) == 0)
					{
						array[8] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
					}
					else
					{
						array[8] = dateTime3;
					}
					array[9] = num5;
					DataRow dataRow = dataTable.Rows.Find(array);
					if (dataRow == null)
					{
						dataRow = dataTable.NewRow();
						dataRow["employee_code"] = intEmployeeCode;
						dataRow["ref_code"] = dblRefCode;
						dataRow["period_year"] = num2;
						dataRow["period_month"] = num3;
						dataRow["payroll_type"] = "PL";
						dataRow["salary_rate"] = num;
						dataRow["salary_rate_type"] = text;
						dataRow["day_type_code"] = 0;
						if (Operators.CompareString(strType, "SUMMARY", TextCompare: false) == 0)
						{
							dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
						}
						else
						{
							dataRow["date"] = dateTime3;
						}
						dataRow["detail_code"] = num5;
						dataRow["detail_name"] = text2;
						if (!blnLeaveReportDay)
						{
							dataRow["leave_with_pay"] = num6;
						}
						else
						{
							dataRow["leave_with_pay"] = decimal.Divide(num6, 8m);
						}
						dataRow["leave_without_pay"] = 0;
						dataRow["leave_amount"] = num7;
						dataTable.Rows.Add(dataRow);
					}
					else
					{
						if (!blnLeaveReportDay)
						{
							dataRow["leave_with_pay"] = Operators.AddObject(dataRow["leave_with_pay"], num6);
						}
						else
						{
							dataRow["leave_with_pay"] = Operators.AddObject(dataRow["leave_with_pay"], decimal.Divide(num6, 8m));
						}
						dataRow["leave_amount"] = Operators.AddObject(dataRow["leave_amount"], num7);
					}
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			if (Operators.CompareString(strType, "SUMMARY", TextCompare: false) == 0)
			{
				sqlCommand.CommandText = "SELECT Off_Payroll_Leave.ref_code, Off_Payroll_Leave.salary, Off_Payroll_Leave.salary_type, Off_Payroll_Leave.eemr, Off_Payroll_Leave.cola, Off_Payroll_Leave.mwe, Off_Payroll_Leave.benefit_code, Benefit.name, Off_Payroll.period_year, Off_Payroll.period_month, SUM(leave_hour) AS leave_hour FROM Off_Payroll_Leave INNER JOIN Benefit ON Off_Payroll_Leave.benefit_code = Benefit.code INNER JOIN Off_Payroll ON Off_Payroll_Leave.ref_code = Off_Payroll.ref_code WHERE " + strLeaveCondition + " Off_Payroll.employee_code = " + Conversions.ToString(intEmployeeCode) + " AND leave_with_pay = 'N' AND date_day BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "' GROUP BY Off_Payroll_Leave.ref_code, Off_Payroll_Leave.salary, Off_Payroll_Leave.salary_type, Off_Payroll_Leave.eemr, Off_Payroll_Leave.cola, Off_Payroll_Leave.mwe, benefit_code, Benefit.name, Off_Payroll.period_year, Off_Payroll.period_month";
			}
			else
			{
				sqlCommand.CommandText = "SELECT Off_Payroll_Leave.ref_code, Off_Payroll_Leave.salary, Off_Payroll_Leave.salary_type, Off_Payroll_Leave.eemr, Off_Payroll_Leave.cola, Off_Payroll_Leave.mwe, Off_Payroll_Leave.benefit_code, Benefit.name, Off_Payroll.period_year, Off_Payroll.period_month, leave_hour, Off_Payroll_Leave.date_day FROM Off_Payroll_Leave INNER JOIN Benefit ON Off_Payroll_Leave.benefit_code = Benefit.code INNER JOIN Off_Payroll ON Off_Payroll_Leave.ref_code = Off_Payroll.ref_code WHERE " + strLeaveCondition + " Off_Payroll.employee_code = " + Conversions.ToString(intEmployeeCode) + " AND leave_with_pay = 'N' AND date_day BETWEEN '" + Conversions.ToString(dateTime) + "' AND '" + Conversions.ToString(dateTime2) + "'";
			}
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				do
				{
					num = Conversions.ToDecimal(sqlDataReader.GetValue(1));
					text = Conversions.ToString(sqlDataReader.GetValue(2));
					Conversions.ToDecimal(sqlDataReader.GetValue(4));
					Conversions.ToString(sqlDataReader.GetValue(5));
					num5 = Conversions.ToInteger(sqlDataReader.GetValue(6));
					text2 = Conversions.ToString(sqlDataReader.GetValue(7));
					num2 = Conversions.ToInteger(sqlDataReader.GetValue(8));
					num3 = Conversions.ToInteger(sqlDataReader.GetValue(9));
					num6 = Conversions.ToDecimal(sqlDataReader.GetValue(10));
					DateTime dateTime3 = ((Operators.CompareString(strType, "SUMMARY", TextCompare: false) != 0) ? Conversions.ToDate(sqlDataReader.GetValue(11)) : Conversions.ToDate(Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy")));
					num7 = 0m;
					array[0] = intEmployeeCode;
					array[1] = dblRefCode;
					array[2] = num2;
					array[3] = num3;
					array[4] = "PL";
					array[5] = num;
					array[6] = text;
					array[7] = 0;
					if (Operators.CompareString(strType, "SUMMARY", TextCompare: false) == 0)
					{
						array[8] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
					}
					else
					{
						array[8] = dateTime3;
					}
					array[9] = num5;
					DataRow dataRow = dataTable.Rows.Find(array);
					if (dataRow == null)
					{
						dataRow = dataTable.NewRow();
						dataRow["employee_code"] = intEmployeeCode;
						dataRow["ref_code"] = dblRefCode;
						dataRow["period_year"] = num2;
						dataRow["period_month"] = num3;
						dataRow["payroll_type"] = "PL";
						dataRow["salary_rate"] = num;
						dataRow["salary_rate_type"] = text;
						dataRow["day_type_code"] = 0;
						if (Operators.CompareString(strType, "SUMMARY", TextCompare: false) == 0)
						{
							dataRow["date"] = Strings.Format(new DateTime(1, 1, 1), "MM/dd/yyyy");
						}
						else
						{
							dataRow["date"] = dateTime3;
						}
						dataRow["detail_code"] = num5;
						dataRow["detail_name"] = text2;
						dataRow["leave_with_pay"] = 0;
						if (!blnLeaveReportDay)
						{
							dataRow["leave_without_pay"] = num6;
						}
						else
						{
							dataRow["leave_without_pay"] = decimal.Divide(num6, 8m);
						}
						dataRow["leave_amount"] = 0;
						dataTable.Rows.Add(dataRow);
					}
					else if (!blnLeaveReportDay)
					{
						dataRow["leave_without_pay"] = Operators.AddObject(dataRow["leave_without_pay"], num6);
					}
					else
					{
						dataRow["leave_without_pay"] = Operators.AddObject(dataRow["leave_without_pay"], decimal.Divide(num6, 8m));
					}
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			num8 = checked(num8 + 1);
		}
		while (num8 <= 1);
		sqlConnection.Close();
	}

	public override void ProcessOK()
	{
		frmRPViewerReport frmRPViewerReport2 = new frmRPViewerReport();
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		bool flag = false;
		int num = 0;
		int num2 = 0;
		string text = "";
		string text2 = "";
		string text3 = "";
		blnPass = true;
		if (intGlobeFromSelectedPeriodYear > intGlobeToSelectedPeriodYear)
		{
			modMessages.DateLaterError("TO", "FROM");
			nudFromOtherYear.Focus();
			blnPass = false;
		}
		else if (intGlobeFromSelectedPeriodMonth > intGlobeToSelectedPeriodMonth)
		{
			modMessages.DateLaterError("TO", "FROM");
			nudFromOtherYear.Focus();
			blnPass = false;
		}
		if (!blnPass)
		{
			return;
		}
		blnLeaveReportDay = modFunctions.GetCompanyShowLeavePerDay() != 0;
		Enabled = false;
		MonthGridDelete();
		if (optSummaryByEmployee.Checked | optSummaryByDate.Checked | optAnnualLeaveAll.Checked)
		{
			MonthFill(0.0);
		}
		else
		{
			MonthFill(Conversions.ToDouble(cmbEmployee.SelectedValue));
			Conversions.ToString(Operators.ConcatenateObject(" AND employee_code = ", cmbEmployee.SelectedValue));
		}
		num = intGlobeFromSelectedPeriodYear;
		num2 = intGlobeFromSelectedPeriodMonth;
		if (optAll.Checked)
		{
			strLeaveCondition = "";
		}
		else
		{
			strLeaveCondition = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" benefit_code = ", cmbLeave.SelectedValue), " AND "));
		}
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		checked
		{
			DateTime datHereFrom = default;
			DateTime datHereTo = default;
			do
			{
				CheckCurrentPeriod(num2, num, ref datHereFrom, ref datHereTo);
				if (optOfficial.Checked)
				{
					text2 = "(O) ";
					sqlCommand.CommandText = "SELECT Employee.code, Payroll.ref_code, from_date FROM Payroll INNER JOIN Employee ON Payroll.employee_code = Employee.code WHERE period_month = " + Conversions.ToString(num2) + " AND period_year = " + Conversions.ToString(num);
					SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
					if (sqlDataReader.Read())
					{
						do
						{
							if (optIndividualSummary.Checked | optSummaryByEmployee.Checked)
							{
								ComputeLeave(Conversions.ToDouble(sqlDataReader.GetValue(1)), Conversions.ToInteger(sqlDataReader.GetValue(0)), datHereFrom, datHereTo, "SUMMARY");
							}
							else
							{
								ComputeLeave(Conversions.ToDouble(sqlDataReader.GetValue(1)), Conversions.ToInteger(sqlDataReader.GetValue(0)), datHereFrom, datHereTo, "DETAIL");
							}
						}
						while (sqlDataReader.Read());
					}
					sqlDataReader.Close();
				}
				else
				{
					text2 = "(U) ";
					sqlCommand.CommandText = "SELECT Employee.code, Off_Payroll.ref_code, from_date FROM Off_Payroll INNER JOIN Employee ON Off_Payroll.employee_code = Employee.code WHERE period_month = " + Conversions.ToString(num2) + " AND period_year = " + Conversions.ToString(num);
					SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
					if (sqlDataReader.Read())
					{
						do
						{
							if (optIndividualSummary.Checked | optSummaryByEmployee.Checked)
							{
								ComputeOffLeave(Conversions.ToDouble(sqlDataReader.GetValue(1)), Conversions.ToInteger(sqlDataReader.GetValue(0)), datHereFrom, datHereTo, "SUMMARY");
							}
							else
							{
								ComputeOffLeave(Conversions.ToDouble(sqlDataReader.GetValue(1)), Conversions.ToInteger(sqlDataReader.GetValue(0)), datHereFrom, datHereTo, "DETAIL");
							}
						}
						while (sqlDataReader.Read());
					}
					sqlDataReader.Close();
				}
				num2++;
				if (num2 == 13)
				{
					num++;
					num2 = 1;
				}
				if (((num == intGlobeToSelectedPeriodYear) & (num2 > intGlobeToSelectedPeriodMonth)) | (num > intGlobeToSelectedPeriodYear))
				{
					flag = true;
				}
			}
			while (!flag);
			sqlConnection.Close();
			if (optSummaryByEmployee.Checked)
			{
				ComputeReport(0);
			}
			else if (optSummaryByDate.Checked)
			{
				ComputeReportDate(0);
			}
			else if (optIndividualSummary.Checked)
			{
				ComputeReport(Conversions.ToInteger(cmbEmployee.SelectedValue));
			}
			else if (optIndividualDetail.Checked)
			{
				ComputeReportDetail(Conversions.ToInteger(cmbEmployee.SelectedValue));
			}
			else
			{
				if (optAnnualLeaveIndividual.Checked)
				{
					text3 = ((!optAll.Checked) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" benefit_code = ", cmbLeave.SelectedValue), " AND ")) : " ");
					text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" SELECT period_year, employee_code, benefit_code, Benefit.name AS benefit_name, CASE leave_with_pay WHEN 'N' THEN SUM(leave_hour) / " + Conversions.ToString(8) + " ELSE 0 END AS leave_without_pay, CASE leave_with_pay WHEN 'Y' THEN SUM(leave_hour) / " + Conversions.ToString(8) + " ELSE 0 END AS leave_with_pay FROM Payroll_Leave INNER JOIN Payroll ON Payroll_Leave.ref_code = Payroll.ref_code INNER JOIN Benefit ON Payroll_Leave.benefit_code = Benefit.code WHERE " + text3 + " period_year >= " + Conversions.ToString(nudFromOtherYear.Value) + " AND period_year <= " + Conversions.ToString(nudToOtherYear.Value) + " AND employee_code = ", cmbEmployee.SelectedValue), " GROUP BY period_year, employee_code, benefit_code, Benefit.name, leave_with_pay"));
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
					if (!blnPass)
					{
						Enabled = true;
						modMessages.NoRecordInfo();
						return;
					}
					frmRPViewerReport2.strReportForm = "frmRPLeave";
					frmRPViewerReport2.strReportTable = "Employee_Leave_Detail";
					frmRPViewerReport2.strFormType = "REPORT";
					frmRPViewerReport2.strReportArraySql[0] = Conversions.ToString(Operators.ConcatenateObject("SELECT Employee.code, last_name, first_name, middle_name, suffix, (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeToEndSelection) + "' ORDER BY [date] DESC) AS department_name, (SELECT TOP 1 company_position FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeToEndSelection) + "' ORDER BY [date] DESC) AS company_position, (SELECT TOP 1 salary FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeToEndSelection) + "' ORDER BY [date] DESC) AS salary_rate, [date], leave_day, (SELECT TOP 1 type FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeToEndSelection) + "' ORDER BY [date] DESC) AS salary_type, (SELECT TOP 1 eemr FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeToEndSelection) + "' ORDER BY [date] DESC) AS eemr FROM Employee LEFT JOIN ((SELECT employee_code, [date], leave_day FROM (SELECT ROW_NUMBER() OVER (PARTITION BY employee_code ORDER BY [date] DESC) AS ranking, Employee_Leave.* FROM Employee_Leave WHERE Employee_Leave.[date] <= '" + Strings.Format(datEndofYear, "MM/dd/yyyy") + "') AS Employee_Leave WHERE ranking = 1)) AS Employee_Leave ON Employee.code = Employee_Leave.employee_code WHERE Employee.code = ", cmbEmployee.SelectedValue));
					frmRPViewerReport2.strReportArrayTable[0] = "Employee_Leave";
					frmRPViewerReport2.strReportArraySql[1] = text;
					frmRPViewerReport2.strReportArrayTable[1] = "Employee_Leave_Detail";
					frmRPViewerReport2.dblReportArrayNumber = 1m;
					if (optAll.Checked)
					{
						frmRPViewerReport2.strReportSubTitle = " ALL " + Conversions.ToString(intGlobeFromSelectedPeriodYear);
					}
					else
					{
						frmRPViewerReport2.strReportSubTitle = cmbLeave.Text.Trim() + " - " + Conversions.ToString(intGlobeFromSelectedPeriodYear);
					}
					frmRPViewerReport2.strReportType = "ANNUAL LEAVE YEAR TO DATE INDIVIDUAL";
					frmRPViewerReport2.blnNeedRunSQL = true;
					frmRPViewerReport2.Show();
					frmRPViewerReport2.ProcessReport();
					Enabled = true;
					return;
				}
				if (optAnnualLeaveAll.Checked)
				{
					text3 = ((!optAll.Checked) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" benefit_code = ", cmbLeave.SelectedValue), " AND ")) : " ");
					string text4 = "";
					if (optOfficial.Checked)
					{
						text = "SELECT period_year, employee_code, benefit_code, benefit_name, SUM(leave_without_pay) AS leave_without_pay, SUM(leave_with_pay) AS leave_with_pay FROM ( SELECT period_year, employee_code, benefit_code, Benefit.name AS benefit_name, CASE leave_with_pay WHEN 'N' THEN SUM(leave_hour) / " + Conversions.ToString(8) + " ELSE 0 END AS leave_without_pay, CASE leave_with_pay WHEN 'Y' THEN SUM(leave_hour) / " + Conversions.ToString(8) + " ELSE 0 END AS leave_with_pay FROM Payroll_Leave INNER JOIN Payroll ON Payroll_Leave.ref_code = Payroll.ref_code INNER JOIN Benefit ON Payroll_Leave.benefit_code = Benefit.code WHERE " + text3 + " period_year >= " + Conversions.ToString(nudFromOtherYear.Value) + " AND period_year <= " + Conversions.ToString(nudToOtherYear.Value) + " GROUP BY period_year, employee_code, benefit_code, Benefit.name, leave_with_pay ) AS Employee_Leave_Detail GROUP BY period_year, employee_code, benefit_code, benefit_name";
						text4 = "(O)";
					}
					else if (optUnofficial.Checked)
					{
						text = "SELECT period_year, employee_code, benefit_code, benefit_name, SUM(leave_without_pay) AS leave_without_pay, SUM(leave_with_pay) AS leave_with_pay FROM ( SELECT period_year, employee_code, benefit_code, Benefit.name AS benefit_name, CASE leave_with_pay WHEN 'N' THEN SUM(leave_hour) / " + Conversions.ToString(8) + " ELSE 0 END AS leave_without_pay, CASE leave_with_pay WHEN 'Y' THEN SUM(leave_hour) / " + Conversions.ToString(8) + " ELSE 0 END AS leave_with_pay FROM Off_Payroll_Leave INNER JOIN Off_Payroll ON Off_Payroll_Leave.ref_code = Off_Payroll.ref_code INNER JOIN Benefit ON Off_Payroll_Leave.benefit_code = Benefit.code WHERE " + text3 + " period_year >= " + Conversions.ToString(nudFromOtherYear.Value) + " AND period_year <= " + Conversions.ToString(nudToOtherYear.Value) + " GROUP BY period_year, employee_code, benefit_code, Benefit.name, leave_with_pay ) AS Employee_Leave_Detail GROUP BY period_year, employee_code, benefit_code, benefit_name";
						text4 = "(U)";
					}
					else
					{
						text = "SELECT period_year, employee_code, benefit_code, benefit_name, SUM(leave_without_pay) AS leave_without_pay, SUM(leave_with_pay) AS leave_with_pay FROM ( SELECT period_year, employee_code, benefit_code, Benefit.name AS benefit_name, CASE leave_with_pay WHEN 'N' THEN SUM(leave_hour) / " + Conversions.ToString(8) + " ELSE 0 END AS leave_without_pay, CASE leave_with_pay WHEN 'Y' THEN SUM(leave_hour) / " + Conversions.ToString(8) + " ELSE 0 END AS leave_with_pay FROM Payroll_Leave INNER JOIN Payroll ON Payroll_Leave.ref_code = Payroll.ref_code INNER JOIN Benefit ON Payroll_Leave.benefit_code = Benefit.code WHERE " + text3 + " period_year >= " + Conversions.ToString(nudFromOtherYear.Value) + " AND period_year <= " + Conversions.ToString(nudToOtherYear.Value) + " GROUP BY period_year, employee_code, benefit_code, Benefit.name, leave_with_pay UNION  SELECT period_year, employee_code, benefit_code, Benefit.name AS benefit_name, CASE leave_with_pay WHEN 'N' THEN SUM(leave_hour) / " + Conversions.ToString(8) + " ELSE 0 END AS leave_without_pay, CASE leave_with_pay WHEN 'Y' THEN SUM(leave_hour) / " + Conversions.ToString(8) + " ELSE 0 END AS leave_with_pay FROM Off_Payroll_Leave INNER JOIN Off_Payroll ON Off_Payroll_Leave.ref_code = Off_Payroll.ref_code INNER JOIN Benefit ON Off_Payroll_Leave.benefit_code = Benefit.code WHERE " + text3 + " period_year >= " + Conversions.ToString(nudFromOtherYear.Value) + " AND period_year <= " + Conversions.ToString(nudToOtherYear.Value) + " GROUP BY period_year, employee_code, benefit_code, Benefit.name, leave_with_pay ) AS Employee_Leave_Detail GROUP BY period_year, employee_code, benefit_code, benefit_name";
						text4 = "(B)";
					}
					if (!blnPass)
					{
						Enabled = true;
						modMessages.NoRecordInfo();
						return;
					}
					frmRPViewerReport2.strReportForm = "frmRPLeave";
					frmRPViewerReport2.strReportTable = "Employee_Leave_Detail";
					frmRPViewerReport2.strFormType = "REPORT";
					if (optOfficial.Checked)
					{
						frmRPViewerReport2.strReportArraySql[0] = "SELECT Employee.code, last_name, first_name, middle_name, suffix, (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeToEndSelection) + "' ORDER BY [date] DESC) AS department_name, (SELECT TOP 1 company_position FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeToEndSelection) + "' ORDER BY [date] DESC) AS company_position, (SELECT TOP 1 salary FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeToEndSelection) + "' ORDER BY [date] DESC) AS salary_rate, [date], leave_day, (SELECT TOP 1 type FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeToEndSelection) + "' ORDER BY [date] DESC) AS salary_type, (SELECT TOP 1 eemr FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeToEndSelection) + "' ORDER BY [date] DESC) AS eemr FROM Employee LEFT JOIN ((SELECT employee_code, [date], leave_day FROM (SELECT ROW_NUMBER() OVER (PARTITION BY employee_code ORDER BY [date] DESC) AS ranking, Employee_Leave.* FROM Employee_Leave WHERE Employee_Leave.[date] <= '" + Strings.Format(datEndofYear, "MM/dd/yyyy") + "') AS Employee_Leave WHERE ranking = 1)) AS Employee_Leave ON Employee.code = Employee_Leave.employee_code WHERE Employee.code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE status = 'O' AND '" + Strings.Format(datGlobeFromBeginSelection, "MM/dd/yyyy") + "' <= end_date  AND '" + Strings.Format(datGlobeToEndSelection, "MM/dd/yyyy") + "' >= [start_date])";
					}
					else if (optUnofficial.Checked)
					{
						frmRPViewerReport2.strReportArraySql[0] = "SELECT Employee.code, last_name, first_name, middle_name, suffix, (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeToEndSelection) + "' ORDER BY [date] DESC) AS department_name, (SELECT TOP 1 company_position FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeToEndSelection) + "' ORDER BY [date] DESC) AS company_position, (SELECT TOP 1 salary FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeToEndSelection) + "' ORDER BY [date] DESC) AS salary_rate, [date], leave_day, (SELECT TOP 1 type FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeToEndSelection) + "' ORDER BY [date] DESC) AS salary_type, (SELECT TOP 1 eemr FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeToEndSelection) + "' ORDER BY [date] DESC) AS eemr FROM Employee LEFT JOIN ((SELECT employee_code, [date], leave_day FROM (SELECT ROW_NUMBER() OVER (PARTITION BY employee_code ORDER BY [date] DESC) AS ranking, Employee_Leave.* FROM Employee_Leave WHERE Employee_Leave.[date] <= '" + Strings.Format(datEndofYear, "MM/dd/yyyy") + "') AS Employee_Leave WHERE ranking = 1)) AS Employee_Leave ON Employee.code = Employee_Leave.employee_code WHERE Employee.code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE status = 'U' AND '" + Strings.Format(datGlobeFromBeginSelection, "MM/dd/yyyy") + "' <= end_date  AND '" + Strings.Format(datGlobeToEndSelection, "MM/dd/yyyy") + "' >= [start_date])";
					}
					else
					{
						frmRPViewerReport2.strReportArraySql[0] = "SELECT Employee.code, last_name, first_name, middle_name, suffix, (SELECT TOP 1 Department.name FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeToEndSelection) + "' ORDER BY [date] DESC) AS department_name, (SELECT TOP 1 company_position FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeToEndSelection) + "' ORDER BY [date] DESC) AS company_position, (SELECT TOP 1 salary FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeToEndSelection) + "' ORDER BY [date] DESC) AS salary_rate, [date], leave_day, (SELECT TOP 1 type FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeToEndSelection) + "' ORDER BY [date] DESC) AS salary_type, (SELECT TOP 1 eemr FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Conversions.ToString(datGlobeToEndSelection) + "' ORDER BY [date] DESC) AS eemr FROM Employee LEFT JOIN ((SELECT employee_code, [date], leave_day FROM (SELECT ROW_NUMBER() OVER (PARTITION BY employee_code ORDER BY [date] DESC) AS ranking, Employee_Leave.* FROM Employee_Leave WHERE Employee_Leave.[date] <= '" + Strings.Format(datEndofYear, "MM/dd/yyyy") + "') AS Employee_Leave WHERE ranking = 1)) AS Employee_Leave ON Employee.code = Employee_Leave.employee_code WHERE Employee.code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE '" + Strings.Format(datGlobeFromBeginSelection, "MM/dd/yyyy") + "' <= end_date  AND '" + Strings.Format(datGlobeToEndSelection, "MM/dd/yyyy") + "' >= [start_date])";
					}
					frmRPViewerReport2.strReportArrayTable[0] = "Employee_Leave";
					frmRPViewerReport2.strReportArraySql[1] = text;
					frmRPViewerReport2.strReportArrayTable[1] = "Employee_Leave_Detail";
					frmRPViewerReport2.dblReportArrayNumber = 1m;
					if (optAll.Checked)
					{
						frmRPViewerReport2.strReportSubTitle = text4 + " ALL " + Conversions.ToString(intGlobeFromSelectedPeriodYear);
					}
					else
					{
						frmRPViewerReport2.strReportSubTitle = text4 + " " + cmbLeave.Text.Trim() + " - " + Conversions.ToString(intGlobeFromSelectedPeriodYear);
					}
					frmRPViewerReport2.strReportType = "ANNUAL LEAVE YEAR TO DATE ALL";
					frmRPViewerReport2.blnNeedRunSQL = true;
					frmRPViewerReport2.Show();
					frmRPViewerReport2.ProcessReport();
					Enabled = true;
					return;
				}
			}
			grdAnnual.DataSource = myMonthDSGrid;
			if (grdAnnual.RowCount == 0)
			{
				blnPass = false;
			}
			if (blnPass)
			{
				frmRPViewerReport2.strReportForm = "frmRPLeave";
				frmRPViewerReport2.strReportTable = "RPLeave";
				if (blnLeaveReportDay)
				{
					frmRPViewerReport2.strReportOther = "DAY";
				}
				else
				{
					frmRPViewerReport2.strReportOther = "HOUR";
				}
				frmRPViewerReport2.myPublicDS = myMonthDSGrid;
				frmRPViewerReport2.strFormType = "REPORT";
				if (optSummaryByEmployee.Checked)
				{
					DateTime dateTime = new DateTime(intGlobeFromSelectedPeriodYear, intGlobeFromSelectedPeriodMonth, 1);
					frmRPViewerReport2.strReportSubTitle = string.Concat(str3: Strings.Format(new DateTime(intGlobeToSelectedPeriodYear, intGlobeToSelectedPeriodMonth, 1), "MMMM, yyyy"), str0: text2, str1: Strings.Format(dateTime, "MMMM, yyyy"), str2: " - ");
					frmRPViewerReport2.strReportType = "SUMMARY BY EMPLOYEE";
				}
				else if (optSummaryByDate.Checked)
				{
					DateTime dateTime = new DateTime(intGlobeFromSelectedPeriodYear, intGlobeFromSelectedPeriodMonth, 1);
					frmRPViewerReport2.strReportSubTitle = string.Concat(str3: Strings.Format(new DateTime(intGlobeToSelectedPeriodYear, intGlobeToSelectedPeriodMonth, 1), "MMMM, yyyy"), str0: text2, str1: Strings.Format(dateTime, "MMMM, yyyy"), str2: " - ");
					frmRPViewerReport2.strReportType = "SUMMARY BY DATE";
				}
				else if (optIndividualDetail.Checked)
				{
					DateTime dateTime = new DateTime(intGlobeFromSelectedPeriodYear, intGlobeFromSelectedPeriodMonth, 1);
					frmRPViewerReport2.strReportSubTitle = string.Concat(str3: Strings.Format(new DateTime(intGlobeToSelectedPeriodYear, intGlobeToSelectedPeriodMonth, 1), "MMMM, yyyy"), str0: text2, str1: Strings.Format(dateTime, "MMMM, yyyy"), str2: " - ");
					frmRPViewerReport2.strReportType = "EMPLOYEE DETAIL";
				}
				else if (optIndividualSummary.Checked)
				{
					DateTime dateTime = new DateTime(intGlobeFromSelectedPeriodYear, intGlobeFromSelectedPeriodMonth, 1);
					frmRPViewerReport2.strReportSubTitle = string.Concat(str3: Strings.Format(new DateTime(intGlobeToSelectedPeriodYear, intGlobeToSelectedPeriodMonth, 1), "MMMM, yyyy"), str0: text2, str1: Strings.Format(dateTime, "MMMM, yyyy"), str2: " - ");
					frmRPViewerReport2.strReportType = "INDIVIDUAL SUMMARY";
				}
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
	}

	private void frmRPAbsenceTardiness_Load(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		nudFromOtherMonth.Value = new decimal(DateAndTime.Now.Month);
		if (DateAndTime.Now.Year > 2050)
		{
			nudFromOtherYear.Value = 2050m;
		}
		else
		{
			nudFromOtherYear.Value = new decimal(DateAndTime.Now.Year);
		}
		nudToOtherMonth.Value = new decimal(DateAndTime.Now.Month);
		if (DateAndTime.Now.Year > 2050)
		{
			nudToOtherYear.Value = 2050m;
		}
		else
		{
			nudToOtherYear.Value = new decimal(DateAndTime.Now.Year);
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
		sqlConnection.Close();
		CheckFromPeriod();
		CheckToPeriod();
		ComboBox o = cmbEmployee;
		modFunctions.FillEmployedCombo("Employee", ref o, datGlobeFromBeginSelection, datGlobeToEndSelection, "", "O");
		cmbEmployee = o;
		o = cmbLeave;
		modFunctions.FillGlobalCombo("Leave", ref o, "", "", "");
		cmbLeave = o;
		optAnnualLeaveAll.Checked = true;
	}

	private void cmbEmployee_SelectedValueChanged(object sender, EventArgs e)
	{
		lblCodeData.Text = Conversions.ToString(cmbEmployee.SelectedValue);
	}

	private void nudOtherMonth_ValueChanged(object sender, EventArgs e)
	{
		CheckFromPeriod();
		if (optOfficial.Checked)
		{
			ComboBox o = cmbEmployee;
			modFunctions.FillEmployedCombo("Employee", ref o, datGlobeFromBeginSelection, datGlobeToEndSelection, "", "O");
			cmbEmployee = o;
		}
		else
		{
			ComboBox o = cmbEmployee;
			modFunctions.FillEmployedCombo("Employee", ref o, datGlobeFromBeginSelection, datGlobeToEndSelection, "", "U");
			cmbEmployee = o;
		}
		if (cmbEmployee.Items.Count == 0)
		{
			lblCodeData.Text = "";
		}
	}

	private void nudOtherYear_ValueChanged(object sender, EventArgs e)
	{
		CheckFromPeriod();
		if (optOfficial.Checked)
		{
			ComboBox o = cmbEmployee;
			modFunctions.FillEmployedCombo("Employee", ref o, datGlobeFromBeginSelection, datGlobeToEndSelection, "", "O");
			cmbEmployee = o;
		}
		else
		{
			ComboBox o = cmbEmployee;
			modFunctions.FillEmployedCombo("Employee", ref o, datGlobeFromBeginSelection, datGlobeToEndSelection, "", "U");
			cmbEmployee = o;
		}
		if (cmbEmployee.Items.Count == 0)
		{
			lblCodeData.Text = "";
		}
		if (!nudToOtherYear.Enabled)
		{
			nudToOtherYear.Value = nudFromOtherYear.Value;
		}
	}

	private void nudToOtherYear_ValueChanged(object sender, EventArgs e)
	{
		CheckToPeriod();
		if (optOfficial.Checked)
		{
			ComboBox o = cmbEmployee;
			modFunctions.FillEmployedCombo("Employee", ref o, datGlobeFromBeginSelection, datGlobeToEndSelection, "", "O");
			cmbEmployee = o;
		}
		else
		{
			ComboBox o = cmbEmployee;
			modFunctions.FillEmployedCombo("Employee", ref o, datGlobeFromBeginSelection, datGlobeToEndSelection, "", "U");
			cmbEmployee = o;
		}
		if (cmbEmployee.Items.Count == 0)
		{
			lblCodeData.Text = "";
		}
	}

	private void nudToOtherMonth_ValueChanged(object sender, EventArgs e)
	{
		CheckToPeriod();
		if (optOfficial.Checked)
		{
			ComboBox o = cmbEmployee;
			modFunctions.FillEmployedCombo("Employee", ref o, datGlobeFromBeginSelection, datGlobeToEndSelection, "", "O");
			cmbEmployee = o;
		}
		else
		{
			ComboBox o = cmbEmployee;
			modFunctions.FillEmployedCombo("Employee", ref o, datGlobeFromBeginSelection, datGlobeToEndSelection, "", "U");
			cmbEmployee = o;
		}
		if (cmbEmployee.Items.Count == 0)
		{
			lblCodeData.Text = "";
		}
	}

	private void optAll_CheckedChanged(object sender, EventArgs e)
	{
		if (optSummaryByEmployee.Checked)
		{
			lblEmployee.ForeColor = Color.Gray;
			cmbEmployee.Enabled = false;
			nudFromOtherMonth.Enabled = true;
			nudToOtherMonth.Enabled = true;
			nudToOtherYear.Enabled = true;
			optOfficial.Enabled = true;
			optUnofficial.Enabled = true;
			optAll.Enabled = true;
			optSpecific.Enabled = true;
		}
	}

	private void optDateSummary_CheckedChanged(object sender, EventArgs e)
	{
		if (optSummaryByDate.Checked)
		{
			lblEmployee.ForeColor = Color.Gray;
			cmbEmployee.Enabled = false;
			nudFromOtherMonth.Enabled = true;
			nudToOtherMonth.Enabled = true;
			nudToOtherYear.Enabled = true;
			optOfficial.Enabled = true;
			optUnofficial.Enabled = true;
			optAll.Enabled = true;
			optSpecific.Enabled = true;
		}
	}

	private void optIndividual_CheckedChanged(object sender, EventArgs e)
	{
		if (optIndividualSummary.Checked)
		{
			lblEmployee.ForeColor = Color.Black;
			cmbEmployee.Enabled = true;
			nudFromOtherMonth.Enabled = true;
			nudToOtherMonth.Enabled = true;
			nudToOtherYear.Enabled = true;
			optOfficial.Enabled = true;
			optUnofficial.Enabled = true;
			optAll.Enabled = true;
			optSpecific.Enabled = true;
		}
	}

	private void optIndividualDetail_CheckedChanged(object sender, EventArgs e)
	{
		if (optIndividualDetail.Checked)
		{
			lblEmployee.ForeColor = Color.Black;
			cmbEmployee.Enabled = true;
			nudFromOtherMonth.Enabled = true;
			nudToOtherMonth.Enabled = true;
			nudToOtherYear.Enabled = true;
			optOfficial.Enabled = true;
			optUnofficial.Enabled = true;
			optAll.Enabled = true;
			optSpecific.Enabled = true;
		}
	}

	private void optIndividualvs_CheckedChanged(object sender, EventArgs e)
	{
		if (optAnnualLeaveIndividual.Checked)
		{
			lblEmployee.ForeColor = Color.Black;
			cmbEmployee.Enabled = true;
			nudFromOtherMonth.Value = 1m;
			nudToOtherMonth.Value = 12m;
			nudFromOtherMonth.Enabled = false;
			nudToOtherMonth.Enabled = false;
			nudToOtherYear.Enabled = false;
			optOfficial.Enabled = true;
			optUnofficial.Enabled = true;
			optAll.Enabled = true;
			optSpecific.Enabled = true;
		}
	}

	private void optOfficial_CheckedChanged(object sender, EventArgs e)
	{
		ComboBox o = cmbEmployee;
		modFunctions.FillEmployedCombo("Employee", ref o, datGlobeFromBeginSelection, datGlobeToEndSelection, "", "O");
		cmbEmployee = o;
	}

	private void optUnofficial_CheckedChanged(object sender, EventArgs e)
	{
		ComboBox o = cmbEmployee;
		modFunctions.FillEmployedCombo("Employee", ref o, datGlobeFromBeginSelection, datGlobeToEndSelection, "", "U");
		cmbEmployee = o;
	}

	private void optVSSummary_CheckedChanged(object sender, EventArgs e)
	{
		if (optAnnualLeaveAll.Checked)
		{
			lblEmployee.ForeColor = Color.Gray;
			cmbEmployee.Enabled = false;
			nudFromOtherMonth.Value = 1m;
			nudToOtherMonth.Value = 12m;
			nudFromOtherMonth.Enabled = false;
			nudToOtherMonth.Enabled = false;
			nudToOtherYear.Enabled = false;
			optOfficial.Checked = true;
			optBoth.Enabled = true;
			optAll.Enabled = false;
			optSpecific.Enabled = false;
			optSpecific.Checked = true;
			cmbLeave.SelectedValue = 1;
		}
		else
		{
			optBoth.Enabled = false;
		}
	}

	private void optAll_CheckedChanged_1(object sender, EventArgs e)
	{
		if (optAll.Checked)
		{
			cmbLeave.Enabled = false;
		}
	}

	private void optSpecific_CheckedChanged(object sender, EventArgs e)
	{
		if (optSpecific.Checked)
		{
			cmbLeave.Enabled = true;
		}
	}
}
