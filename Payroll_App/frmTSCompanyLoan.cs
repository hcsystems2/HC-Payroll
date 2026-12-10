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
public class frmTSCompanyLoan : frmAUV
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFormNo")]
	private Label _lblFormNo;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFormNumber")]
	private Label _lblFormNumber;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAmortization")]
	private Label _lblAmortization;

	[CompilerGenerated]
	[AccessedThroughProperty("txtRemark")]
	private ccTextBox _txtRemark;

	[CompilerGenerated]
	[AccessedThroughProperty("lblRemark")]
	private Label _lblRemark;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAmountLoan")]
	private Label _lblAmountLoan;

	[CompilerGenerated]
	[AccessedThroughProperty("txtAmountLoan")]
	private ccTextBox _txtAmountLoan;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpDateGranted")]
	private DateTimePicker _dtpDateGranted;

	[CompilerGenerated]
	[AccessedThroughProperty("txtAmortization")]
	private ccTextBox _txtAmortization;

	[CompilerGenerated]
	[AccessedThroughProperty("lblMiddleName")]
	private Label _lblMiddleName;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDateGranted")]
	private Label _lblDateGranted;

	[CompilerGenerated]
	[AccessedThroughProperty("lblEmployeeCode")]
	private Label _lblEmployeeCode;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbEmployee")]
	private ComboBox _cmbEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpStartDeduction")]
	private DateTimePicker _dtpStartDeduction;

	[CompilerGenerated]
	[AccessedThroughProperty("lblStartDeduction")]
	private Label _lblStartDeduction;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDateSet")]
	private Label _lblDateSet;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPaymentInfo")]
	private Label _lblPaymentInfo;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDate")]
	private Label _lblDate;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDateData")]
	private Label _lblDateData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblUpdateDate")]
	private Label _lblUpdateDate;

	[CompilerGenerated]
	[AccessedThroughProperty("picLock")]
	private PictureBox _picLock;

	[CompilerGenerated]
	[AccessedThroughProperty("lblStatus")]
	private Label _lblStatus;

	[CompilerGenerated]
	[AccessedThroughProperty("lblStatusData")]
	private Label _lblStatusData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFirstDay")]
	private Label _lblFirstDay;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbTypeSchedule")]
	private ComboBox _cmbTypeSchedule;

	[CompilerGenerated]
	[AccessedThroughProperty("lblTypeofSchedule")]
	private Label _lblTypeofSchedule;

	[CompilerGenerated]
	[AccessedThroughProperty("nudFirstDay")]
	private ccNumericUpDown _nudFirstDay;

	[CompilerGenerated]
	[AccessedThroughProperty("grpScheduleAmortization")]
	private GroupBox _grpScheduleAmortization;

	[CompilerGenerated]
	[AccessedThroughProperty("nudSecondDay")]
	private ccNumericUpDown _nudSecondDay;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSecondDay")]
	private Label _lblSecondDay;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbWeek")]
	private ComboBox _cmbWeek;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDayofWeek")]
	private Label _lblDayofWeek;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbValueAmount")]
	private ComboBox _cmbValueAmount;

	[CompilerGenerated]
	[AccessedThroughProperty("lblValueAmount")]
	private Label _lblValueAmount;

	[CompilerGenerated]
	[AccessedThroughProperty("lblClearLoan")]
	private Label _lblClearLoan;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPriorDeduction")]
	private Label _lblPriorDeduction;

	[CompilerGenerated]
	[AccessedThroughProperty("txtPriorDeduction")]
	private ccTextBox _txtPriorDeduction;

	private bool blnPass;

	public DateTime datMonthStartSet;

	public DateTime datMonthEndSet;

	private int intGlobeStatus;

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

	internal virtual Label lblFormNo
	{
		[CompilerGenerated]
		get
		{
			return _lblFormNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblFormNo = value;
		}
	}

	internal virtual Label lblFormNumber
	{
		[CompilerGenerated]
		get
		{
			return _lblFormNumber;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblFormNumber = value;
		}
	}

	internal virtual Label lblAmortization
	{
		[CompilerGenerated]
		get
		{
			return _lblAmortization;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAmortization = value;
		}
	}

	internal virtual ccTextBox txtRemark
	{
		[CompilerGenerated]
		get
		{
			return _txtRemark;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtRemark = value;
		}
	}

	internal virtual Label lblRemark
	{
		[CompilerGenerated]
		get
		{
			return _lblRemark;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblRemark = value;
		}
	}

	internal virtual Label lblAmountLoan
	{
		[CompilerGenerated]
		get
		{
			return _lblAmountLoan;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAmountLoan = value;
		}
	}

	internal virtual ccTextBox txtAmountLoan
	{
		[CompilerGenerated]
		get
		{
			return _txtAmountLoan;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtAmountLoan = value;
		}
	}

	internal virtual DateTimePicker dtpDateGranted
	{
		[CompilerGenerated]
		get
		{
			return _dtpDateGranted;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_dtpDateGranted = value;
		}
	}

	internal virtual ccTextBox txtAmortization
	{
		[CompilerGenerated]
		get
		{
			return _txtAmortization;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtAmortization = value;
		}
	}

	internal virtual Label lblMiddleName
	{
		[CompilerGenerated]
		get
		{
			return _lblMiddleName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblMiddleName = value;
		}
	}

	internal virtual Label lblDateGranted
	{
		[CompilerGenerated]
		get
		{
			return _lblDateGranted;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDateGranted = value;
		}
	}

	internal virtual Label lblEmployeeCode
	{
		[CompilerGenerated]
		get
		{
			return _lblEmployeeCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblEmployeeCode = value;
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

	internal virtual DateTimePicker dtpStartDeduction
	{
		[CompilerGenerated]
		get
		{
			return _dtpStartDeduction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_dtpStartDeduction = value;
		}
	}

	internal virtual Label lblStartDeduction
	{
		[CompilerGenerated]
		get
		{
			return _lblStartDeduction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblStartDeduction = value;
		}
	}

	internal virtual Label lblDateSet
	{
		[CompilerGenerated]
		get
		{
			return _lblDateSet;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDateSet = value;
		}
	}

	internal virtual Label lblPaymentInfo
	{
		[CompilerGenerated]
		get
		{
			return _lblPaymentInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = lblPaymentInfo_Click;
			Label label = _lblPaymentInfo;
			if (label != null)
			{
				label.Click -= value2;
			}
			_lblPaymentInfo = value;
			label = _lblPaymentInfo;
			if (label != null)
			{
				label.Click += value2;
			}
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

	internal virtual Label lblDateData
	{
		[CompilerGenerated]
		get
		{
			return _lblDateData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDateData = value;
		}
	}

	internal virtual Label lblUpdateDate
	{
		[CompilerGenerated]
		get
		{
			return _lblUpdateDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblUpdateDate = value;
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

	internal virtual Label lblStatusData
	{
		[CompilerGenerated]
		get
		{
			return _lblStatusData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblStatusData = value;
		}
	}

	internal virtual Label lblFirstDay
	{
		[CompilerGenerated]
		get
		{
			return _lblFirstDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblFirstDay = value;
		}
	}

	internal virtual ComboBox cmbTypeSchedule
	{
		[CompilerGenerated]
		get
		{
			return _cmbTypeSchedule;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = cmbTypeSchedule_SelectedIndexChanged;
			ComboBox comboBox = _cmbTypeSchedule;
			if (comboBox != null)
			{
				comboBox.SelectedIndexChanged -= value2;
			}
			_cmbTypeSchedule = value;
			comboBox = _cmbTypeSchedule;
			if (comboBox != null)
			{
				comboBox.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label lblTypeofSchedule
	{
		[CompilerGenerated]
		get
		{
			return _lblTypeofSchedule;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblTypeofSchedule = value;
		}
	}

	internal virtual ccNumericUpDown nudFirstDay
	{
		[CompilerGenerated]
		get
		{
			return _nudFirstDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_nudFirstDay = value;
		}
	}

	internal virtual GroupBox grpScheduleAmortization
	{
		[CompilerGenerated]
		get
		{
			return _grpScheduleAmortization;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpScheduleAmortization = value;
		}
	}

	internal virtual ccNumericUpDown nudSecondDay
	{
		[CompilerGenerated]
		get
		{
			return _nudSecondDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_nudSecondDay = value;
		}
	}

	internal virtual Label lblSecondDay
	{
		[CompilerGenerated]
		get
		{
			return _lblSecondDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblSecondDay = value;
		}
	}

	internal virtual ComboBox cmbWeek
	{
		[CompilerGenerated]
		get
		{
			return _cmbWeek;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbWeek = value;
		}
	}

	internal virtual Label lblDayofWeek
	{
		[CompilerGenerated]
		get
		{
			return _lblDayofWeek;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDayofWeek = value;
		}
	}

	internal virtual ComboBox cmbValueAmount
	{
		[CompilerGenerated]
		get
		{
			return _cmbValueAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbValueAmount = value;
		}
	}

	internal virtual Label lblValueAmount
	{
		[CompilerGenerated]
		get
		{
			return _lblValueAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblValueAmount = value;
		}
	}

	internal virtual Label lblClearLoan
	{
		[CompilerGenerated]
		get
		{
			return _lblClearLoan;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = lblClearLoan_Click;
			Label label = _lblClearLoan;
			if (label != null)
			{
				label.Click -= value2;
			}
			_lblClearLoan = value;
			label = _lblClearLoan;
			if (label != null)
			{
				label.Click += value2;
			}
		}
	}

	internal virtual Label lblPriorDeduction
	{
		[CompilerGenerated]
		get
		{
			return _lblPriorDeduction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblPriorDeduction = value;
		}
	}

	internal virtual ccTextBox txtPriorDeduction
	{
		[CompilerGenerated]
		get
		{
			return _txtPriorDeduction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtPriorDeduction = value;
		}
	}

	public frmTSCompanyLoan()
	{
		Activated += frmTSCompanyLoan_Activated;
		Load += frmTSCompanyLoan_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payroll_App.frmTSCompanyLoan));
		this._pnlData = new System.Windows.Forms.Panel();
		this._lblPriorDeduction = new System.Windows.Forms.Label();
		this._txtPriorDeduction = new Payroll_App.ccTextBox();
		this._lblClearLoan = new System.Windows.Forms.Label();
		this._grpScheduleAmortization = new System.Windows.Forms.GroupBox();
		this._cmbValueAmount = new System.Windows.Forms.ComboBox();
		this._lblValueAmount = new System.Windows.Forms.Label();
		this._nudSecondDay = new Payroll_App.ccNumericUpDown();
		this._lblSecondDay = new System.Windows.Forms.Label();
		this._lblTypeofSchedule = new System.Windows.Forms.Label();
		this._nudFirstDay = new Payroll_App.ccNumericUpDown();
		this._cmbTypeSchedule = new System.Windows.Forms.ComboBox();
		this._lblStartDeduction = new System.Windows.Forms.Label();
		this._dtpStartDeduction = new System.Windows.Forms.DateTimePicker();
		this._cmbWeek = new System.Windows.Forms.ComboBox();
		this._lblFirstDay = new System.Windows.Forms.Label();
		this._lblDayofWeek = new System.Windows.Forms.Label();
		this._lblStatus = new System.Windows.Forms.Label();
		this._lblStatusData = new System.Windows.Forms.Label();
		this._lblDateData = new System.Windows.Forms.Label();
		this._lblPaymentInfo = new System.Windows.Forms.Label();
		this._lblAmortization = new System.Windows.Forms.Label();
		this._txtRemark = new Payroll_App.ccTextBox();
		this._lblRemark = new System.Windows.Forms.Label();
		this._lblAmountLoan = new System.Windows.Forms.Label();
		this._txtAmountLoan = new Payroll_App.ccTextBox();
		this._dtpDateGranted = new System.Windows.Forms.DateTimePicker();
		this._txtAmortization = new Payroll_App.ccTextBox();
		this._lblMiddleName = new System.Windows.Forms.Label();
		this._lblDateGranted = new System.Windows.Forms.Label();
		this._lblEmployeeCode = new System.Windows.Forms.Label();
		this._cmbEmployee = new System.Windows.Forms.ComboBox();
		this._lblFormNo = new System.Windows.Forms.Label();
		this._lblFormNumber = new System.Windows.Forms.Label();
		this._lblDate = new System.Windows.Forms.Label();
		this._lblDateSet = new System.Windows.Forms.Label();
		this._lblUpdateDate = new System.Windows.Forms.Label();
		this._picLock = new System.Windows.Forms.PictureBox();
		this._pnlData.SuspendLayout();
		this._grpScheduleAmortization.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._nudSecondDay).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._nudFirstDay).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._picLock).BeginInit();
		base.SuspendLayout();
		this.btnAdd.FlatAppearance.BorderSize = 0;
		this.btnAdd.Location = new System.Drawing.Point(518, 364);
		this.btnAdd.Margin = new System.Windows.Forms.Padding(4);
		this.btnUpdate.FlatAppearance.BorderSize = 0;
		this.btnUpdate.Location = new System.Drawing.Point(517, 364);
		this.btnUpdate.Margin = new System.Windows.Forms.Padding(4);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(573, 12);
		this.btnClose.Margin = new System.Windows.Forms.Padding(4);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(541, 12);
		this.btnMinimize.Margin = new System.Windows.Forms.Padding(4);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Margin = new System.Windows.Forms.Padding(4);
		this.btnTitle.Size = new System.Drawing.Size(521, 25);
		this.btnTitle.Text = "TRANSACTION - COMPANY LOAN";
		this.btnVoid.FlatAppearance.BorderSize = 0;
		this.btnVoid.Location = new System.Drawing.Point(12, 364);
		this.btnVoid.Margin = new System.Windows.Forms.Padding(4);
		this.btnVoid.Text = "&DELETE";
		this.btnArrowDown.FlatAppearance.BorderSize = 0;
		this.btnArrowDown.Location = new System.Drawing.Point(431, 366);
		this.btnArrowDown.Margin = new System.Windows.Forms.Padding(4);
		this.btnArrowDown.Visible = false;
		this.btnArrowUp.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnArrowUp.BackgroundImage");
		this.btnArrowUp.FlatAppearance.BorderSize = 0;
		this.btnArrowUp.Location = new System.Drawing.Point(461, 366);
		this.btnArrowUp.Margin = new System.Windows.Forms.Padding(4);
		this.btnArrowUp.Visible = false;
		this.btnF5.FlatAppearance.BorderSize = 0;
		this.btnF5.Location = new System.Drawing.Point(372, 14);
		this.btnF2.FlatAppearance.BorderSize = 0;
		this.btnF2.Location = new System.Drawing.Point(465, 14);
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._lblPriorDeduction);
		this._pnlData.Controls.Add(this._txtPriorDeduction);
		this._pnlData.Controls.Add(this._lblClearLoan);
		this._pnlData.Controls.Add(this._grpScheduleAmortization);
		this._pnlData.Controls.Add(this._lblStatus);
		this._pnlData.Controls.Add(this._lblStatusData);
		this._pnlData.Controls.Add(this._lblDateData);
		this._pnlData.Controls.Add(this._lblPaymentInfo);
		this._pnlData.Controls.Add(this._lblAmortization);
		this._pnlData.Controls.Add(this._txtRemark);
		this._pnlData.Controls.Add(this._lblRemark);
		this._pnlData.Controls.Add(this._lblAmountLoan);
		this._pnlData.Controls.Add(this._txtAmountLoan);
		this._pnlData.Controls.Add(this._dtpDateGranted);
		this._pnlData.Controls.Add(this._txtAmortization);
		this._pnlData.Controls.Add(this._lblMiddleName);
		this._pnlData.Controls.Add(this._lblDateGranted);
		this._pnlData.Controls.Add(this._lblEmployeeCode);
		this._pnlData.Controls.Add(this._cmbEmployee);
		this._pnlData.Controls.Add(this._lblFormNo);
		this._pnlData.Controls.Add(this._lblFormNumber);
		this._pnlData.Controls.Add(this._lblDate);
		this._pnlData.Location = new System.Drawing.Point(12, 85);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(586, 272);
		this._pnlData.TabIndex = 0;
		this._lblPriorDeduction.AutoSize = true;
		this._lblPriorDeduction.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPriorDeduction.ForeColor = System.Drawing.Color.Black;
		this._lblPriorDeduction.Location = new System.Drawing.Point(17, 175);
		this._lblPriorDeduction.Name = "lblPriorDeduction";
		this._lblPriorDeduction.Size = new System.Drawing.Size(93, 15);
		this._lblPriorDeduction.TabIndex = 393;
		this._lblPriorDeduction.Text = "Prior Deduction";
		this._txtPriorDeduction.BackColor = System.Drawing.Color.White;
		this._txtPriorDeduction.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtPriorDeduction.ForeColor = System.Drawing.Color.Black;
		this._txtPriorDeduction.Location = new System.Drawing.Point(118, 172);
		this._txtPriorDeduction.MaxLength = 19;
		this._txtPriorDeduction.Name = "txtPriorDeduction";
		this._txtPriorDeduction.Size = new System.Drawing.Size(156, 23);
		this._txtPriorDeduction.TabIndex = 3;
		this._txtPriorDeduction.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblClearLoan.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._lblClearLoan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblClearLoan.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblClearLoan.ForeColor = System.Drawing.Color.White;
		this._lblClearLoan.Location = new System.Drawing.Point(190, 12);
		this._lblClearLoan.Name = "lblClearLoan";
		this._lblClearLoan.Size = new System.Drawing.Size(84, 23);
		this._lblClearLoan.TabIndex = 391;
		this._lblClearLoan.Text = "CLEAR LOAN";
		this._lblClearLoan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblClearLoan.Visible = false;
		this._grpScheduleAmortization.Controls.Add(this._cmbValueAmount);
		this._grpScheduleAmortization.Controls.Add(this._lblValueAmount);
		this._grpScheduleAmortization.Controls.Add(this._nudSecondDay);
		this._grpScheduleAmortization.Controls.Add(this._lblSecondDay);
		this._grpScheduleAmortization.Controls.Add(this._lblTypeofSchedule);
		this._grpScheduleAmortization.Controls.Add(this._nudFirstDay);
		this._grpScheduleAmortization.Controls.Add(this._cmbTypeSchedule);
		this._grpScheduleAmortization.Controls.Add(this._lblStartDeduction);
		this._grpScheduleAmortization.Controls.Add(this._dtpStartDeduction);
		this._grpScheduleAmortization.Controls.Add(this._cmbWeek);
		this._grpScheduleAmortization.Controls.Add(this._lblFirstDay);
		this._grpScheduleAmortization.Controls.Add(this._lblDayofWeek);
		this._grpScheduleAmortization.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpScheduleAmortization.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpScheduleAmortization.Location = new System.Drawing.Point(320, 73);
		this._grpScheduleAmortization.Name = "grpScheduleAmortization";
		this._grpScheduleAmortization.Size = new System.Drawing.Size(245, 122);
		this._grpScheduleAmortization.TabIndex = 6;
		this._grpScheduleAmortization.TabStop = false;
		this._grpScheduleAmortization.Text = "Schedule of Amortization";
		this._cmbValueAmount.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbValueAmount.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbValueAmount.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbValueAmount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbValueAmount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbValueAmount.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbValueAmount.ForeColor = System.Drawing.Color.Black;
		this._cmbValueAmount.Items.AddRange(new object[2] { "Whole", "Split" });
		this._cmbValueAmount.Location = new System.Drawing.Point(122, 118);
		this._cmbValueAmount.Name = "cmbValueAmount";
		this._cmbValueAmount.Size = new System.Drawing.Size(114, 23);
		this._cmbValueAmount.TabIndex = 5;
		this._cmbValueAmount.Visible = false;
		this._lblValueAmount.AutoSize = true;
		this._lblValueAmount.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblValueAmount.ForeColor = System.Drawing.Color.Black;
		this._lblValueAmount.Location = new System.Drawing.Point(11, 121);
		this._lblValueAmount.Name = "lblValueAmount";
		this._lblValueAmount.Size = new System.Drawing.Size(85, 15);
		this._lblValueAmount.TabIndex = 130;
		this._lblValueAmount.Text = "Value Amount";
		this._lblValueAmount.Visible = false;
		this._nudSecondDay.ForeColor = System.Drawing.Color.Black;
		this._nudSecondDay.Location = new System.Drawing.Point(191, 87);
		this._nudSecondDay.Maximum = new decimal(new int[4] { 28, 0, 0, 0 });
		this._nudSecondDay.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this._nudSecondDay.Name = "nudSecondDay";
		this._nudSecondDay.Size = new System.Drawing.Size(42, 23);
		this._nudSecondDay.TabIndex = 3;
		this._nudSecondDay.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		this._lblSecondDay.AutoSize = true;
		this._lblSecondDay.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSecondDay.ForeColor = System.Drawing.Color.Black;
		this._lblSecondDay.Location = new System.Drawing.Point(119, 89);
		this._lblSecondDay.Name = "lblSecondDay";
		this._lblSecondDay.Size = new System.Drawing.Size(69, 15);
		this._lblSecondDay.TabIndex = 126;
		this._lblSecondDay.Text = "Second Day";
		this._lblTypeofSchedule.AutoSize = true;
		this._lblTypeofSchedule.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblTypeofSchedule.ForeColor = System.Drawing.Color.Black;
		this._lblTypeofSchedule.Location = new System.Drawing.Point(11, 57);
		this._lblTypeofSchedule.Name = "lblTypeofSchedule";
		this._lblTypeofSchedule.Size = new System.Drawing.Size(99, 15);
		this._lblTypeofSchedule.TabIndex = 122;
		this._lblTypeofSchedule.Text = "Type of Schedule";
		this._nudFirstDay.ForeColor = System.Drawing.Color.Black;
		this._nudFirstDay.Location = new System.Drawing.Point(73, 87);
		this._nudFirstDay.Maximum = new decimal(new int[4] { 28, 0, 0, 0 });
		this._nudFirstDay.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this._nudFirstDay.Name = "nudFirstDay";
		this._nudFirstDay.Size = new System.Drawing.Size(42, 23);
		this._nudFirstDay.TabIndex = 2;
		this._nudFirstDay.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		this._cmbTypeSchedule.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbTypeSchedule.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbTypeSchedule.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbTypeSchedule.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbTypeSchedule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbTypeSchedule.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbTypeSchedule.ForeColor = System.Drawing.Color.Black;
		this._cmbTypeSchedule.Items.AddRange(new object[3] { "Monthly", "Semi-Monthly", "Weekly" });
		this._cmbTypeSchedule.Location = new System.Drawing.Point(119, 54);
		this._cmbTypeSchedule.Name = "cmbTypeSchedule";
		this._cmbTypeSchedule.Size = new System.Drawing.Size(114, 23);
		this._cmbTypeSchedule.TabIndex = 1;
		this._lblStartDeduction.AutoSize = true;
		this._lblStartDeduction.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblStartDeduction.ForeColor = System.Drawing.Color.Black;
		this._lblStartDeduction.Location = new System.Drawing.Point(11, 27);
		this._lblStartDeduction.Name = "lblStartDeduction";
		this._lblStartDeduction.Size = new System.Drawing.Size(93, 15);
		this._lblStartDeduction.TabIndex = 113;
		this._lblStartDeduction.Text = "Deduction Start";
		this._dtpStartDeduction.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpStartDeduction.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpStartDeduction.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpStartDeduction.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpStartDeduction.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpStartDeduction.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpStartDeduction.CustomFormat = "MM/dd/yyyy";
		this._dtpStartDeduction.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpStartDeduction.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpStartDeduction.Location = new System.Drawing.Point(119, 22);
		this._dtpStartDeduction.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
		this._dtpStartDeduction.Name = "dtpStartDeduction";
		this._dtpStartDeduction.Size = new System.Drawing.Size(95, 23);
		this._dtpStartDeduction.TabIndex = 0;
		this._dtpStartDeduction.Value = new System.DateTime(2017, 10, 22, 12, 0, 0, 0);
		this._cmbWeek.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbWeek.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbWeek.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbWeek.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbWeek.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbWeek.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbWeek.ForeColor = System.Drawing.Color.Black;
		this._cmbWeek.Items.AddRange(new object[7] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" });
		this._cmbWeek.Location = new System.Drawing.Point(119, 86);
		this._cmbWeek.Name = "cmbWeek";
		this._cmbWeek.Size = new System.Drawing.Size(111, 23);
		this._cmbWeek.TabIndex = 4;
		this._lblFirstDay.AutoSize = true;
		this._lblFirstDay.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFirstDay.ForeColor = System.Drawing.Color.Black;
		this._lblFirstDay.Location = new System.Drawing.Point(14, 89);
		this._lblFirstDay.Name = "lblFirstDay";
		this._lblFirstDay.Size = new System.Drawing.Size(54, 15);
		this._lblFirstDay.TabIndex = 124;
		this._lblFirstDay.Text = "First Day";
		this._lblDayofWeek.AutoSize = true;
		this._lblDayofWeek.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDayofWeek.ForeColor = System.Drawing.Color.Black;
		this._lblDayofWeek.Location = new System.Drawing.Point(14, 89);
		this._lblDayofWeek.Name = "lblDayofWeek";
		this._lblDayofWeek.Size = new System.Drawing.Size(76, 15);
		this._lblDayofWeek.TabIndex = 129;
		this._lblDayofWeek.Text = "Day of Week";
		this._lblStatus.AutoSize = true;
		this._lblStatus.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblStatus.ForeColor = System.Drawing.Color.Black;
		this._lblStatus.Location = new System.Drawing.Point(17, 241);
		this._lblStatus.Name = "lblStatus";
		this._lblStatus.Size = new System.Drawing.Size(41, 15);
		this._lblStatus.TabIndex = 121;
		this._lblStatus.Text = "Status";
		this._lblStatusData.BackColor = System.Drawing.Color.White;
		this._lblStatusData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblStatusData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblStatusData.ForeColor = System.Drawing.Color.Black;
		this._lblStatusData.Location = new System.Drawing.Point(118, 236);
		this._lblStatusData.Name = "lblStatusData";
		this._lblStatusData.Size = new System.Drawing.Size(103, 23);
		this._lblStatusData.TabIndex = 5;
		this._lblStatusData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblDateData.BackColor = System.Drawing.Color.White;
		this._lblDateData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblDateData.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDateData.ForeColor = System.Drawing.Color.Black;
		this._lblDateData.Location = new System.Drawing.Point(472, 17);
		this._lblDateData.Name = "lblDateData";
		this._lblDateData.Size = new System.Drawing.Size(93, 18);
		this._lblDateData.TabIndex = 118;
		this._lblDateData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblPaymentInfo.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._lblPaymentInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblPaymentInfo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPaymentInfo.ForeColor = System.Drawing.Color.Black;
		this._lblPaymentInfo.Location = new System.Drawing.Point(227, 236);
		this._lblPaymentInfo.Name = "lblPaymentInfo";
		this._lblPaymentInfo.Size = new System.Drawing.Size(90, 23);
		this._lblPaymentInfo.TabIndex = 7;
		this._lblPaymentInfo.Text = "Payment Info";
		this._lblPaymentInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblPaymentInfo.Visible = false;
		this._lblAmortization.AutoSize = true;
		this._lblAmortization.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAmortization.ForeColor = System.Drawing.Color.Black;
		this._lblAmortization.Location = new System.Drawing.Point(17, 208);
		this._lblAmortization.Name = "lblAmortization";
		this._lblAmortization.Size = new System.Drawing.Size(79, 15);
		this._lblAmortization.TabIndex = 112;
		this._lblAmortization.Text = "Amortization";
		this._txtRemark.BackColor = System.Drawing.Color.White;
		this._txtRemark.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtRemark.ForeColor = System.Drawing.Color.Black;
		this._txtRemark.Location = new System.Drawing.Point(118, 108);
		this._txtRemark.MaxLength = 30;
		this._txtRemark.Name = "txtRemark";
		this._txtRemark.Size = new System.Drawing.Size(196, 23);
		this._txtRemark.TabIndex = 1;
		this._lblRemark.AutoSize = true;
		this._lblRemark.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblRemark.ForeColor = System.Drawing.Color.Black;
		this._lblRemark.Location = new System.Drawing.Point(17, 111);
		this._lblRemark.Name = "lblRemark";
		this._lblRemark.Size = new System.Drawing.Size(49, 15);
		this._lblRemark.TabIndex = 110;
		this._lblRemark.Text = "Remark";
		this._lblAmountLoan.AutoSize = true;
		this._lblAmountLoan.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAmountLoan.ForeColor = System.Drawing.Color.Black;
		this._lblAmountLoan.Location = new System.Drawing.Point(17, 143);
		this._lblAmountLoan.Name = "lblAmountLoan";
		this._lblAmountLoan.Size = new System.Drawing.Size(81, 15);
		this._lblAmountLoan.TabIndex = 109;
		this._lblAmountLoan.Text = "Amount Loan";
		this._txtAmountLoan.BackColor = System.Drawing.Color.White;
		this._txtAmountLoan.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtAmountLoan.ForeColor = System.Drawing.Color.Black;
		this._txtAmountLoan.Location = new System.Drawing.Point(119, 140);
		this._txtAmountLoan.MaxLength = 19;
		this._txtAmountLoan.Name = "txtAmountLoan";
		this._txtAmountLoan.Size = new System.Drawing.Size(102, 23);
		this._txtAmountLoan.TabIndex = 2;
		this._txtAmountLoan.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._dtpDateGranted.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDateGranted.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpDateGranted.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpDateGranted.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpDateGranted.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpDateGranted.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpDateGranted.CustomFormat = "MM/dd/yyyy";
		this._dtpDateGranted.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDateGranted.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpDateGranted.Location = new System.Drawing.Point(119, 76);
		this._dtpDateGranted.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
		this._dtpDateGranted.Name = "dtpDateGranted";
		this._dtpDateGranted.Size = new System.Drawing.Size(95, 23);
		this._dtpDateGranted.TabIndex = 0;
		this._dtpDateGranted.Value = new System.DateTime(2017, 10, 22, 12, 0, 0, 0);
		this._txtAmortization.BackColor = System.Drawing.Color.White;
		this._txtAmortization.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtAmortization.ForeColor = System.Drawing.Color.Black;
		this._txtAmortization.Location = new System.Drawing.Point(119, 204);
		this._txtAmortization.MaxLength = 19;
		this._txtAmortization.Name = "txtAmortization";
		this._txtAmortization.Size = new System.Drawing.Size(102, 23);
		this._txtAmortization.TabIndex = 4;
		this._txtAmortization.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblMiddleName.AutoSize = true;
		this._lblMiddleName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblMiddleName.ForeColor = System.Drawing.Color.Black;
		this._lblMiddleName.Location = new System.Drawing.Point(17, 47);
		this._lblMiddleName.Name = "lblMiddleName";
		this._lblMiddleName.Size = new System.Drawing.Size(61, 15);
		this._lblMiddleName.TabIndex = 107;
		this._lblMiddleName.Text = "Employee";
		this._lblDateGranted.AutoSize = true;
		this._lblDateGranted.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDateGranted.ForeColor = System.Drawing.Color.Black;
		this._lblDateGranted.Location = new System.Drawing.Point(17, 79);
		this._lblDateGranted.Name = "lblDateGranted";
		this._lblDateGranted.Size = new System.Drawing.Size(33, 15);
		this._lblDateGranted.TabIndex = 106;
		this._lblDateGranted.Text = "Date";
		this._lblEmployeeCode.BackColor = System.Drawing.Color.White;
		this._lblEmployeeCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblEmployeeCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEmployeeCode.ForeColor = System.Drawing.Color.Black;
		this._lblEmployeeCode.Location = new System.Drawing.Point(119, 44);
		this._lblEmployeeCode.Name = "lblEmployeeCode";
		this._lblEmployeeCode.Size = new System.Drawing.Size(65, 23);
		this._lblEmployeeCode.TabIndex = 111;
		this._lblEmployeeCode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._cmbEmployee.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbEmployee.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbEmployee.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbEmployee.DisplayMember = "name";
		this._cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbEmployee.ForeColor = System.Drawing.Color.Black;
		this._cmbEmployee.Location = new System.Drawing.Point(182, 44);
		this._cmbEmployee.Name = "cmbEmployee";
		this._cmbEmployee.Size = new System.Drawing.Size(383, 23);
		this._cmbEmployee.TabIndex = 0;
		this._cmbEmployee.ValueMember = "code";
		this._lblFormNo.AutoSize = true;
		this._lblFormNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFormNo.ForeColor = System.Drawing.Color.Black;
		this._lblFormNo.Location = new System.Drawing.Point(17, 15);
		this._lblFormNo.Name = "lblFormNo";
		this._lblFormNo.Size = new System.Drawing.Size(58, 15);
		this._lblFormNo.TabIndex = 85;
		this._lblFormNo.Text = "Form No.";
		this._lblFormNumber.BackColor = System.Drawing.Color.White;
		this._lblFormNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblFormNumber.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFormNumber.ForeColor = System.Drawing.Color.Black;
		this._lblFormNumber.Location = new System.Drawing.Point(118, 12);
		this._lblFormNumber.Name = "lblFormNumber";
		this._lblFormNumber.Size = new System.Drawing.Size(66, 23);
		this._lblFormNumber.TabIndex = 86;
		this._lblFormNumber.Text = "NEW";
		this._lblFormNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblDate.AutoSize = true;
		this._lblDate.Font = new System.Drawing.Font("Calibri Light", 8.25f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDate.Location = new System.Drawing.Point(492, 4);
		this._lblDate.Name = "lblDate";
		this._lblDate.Size = new System.Drawing.Size(55, 13);
		this._lblDate.TabIndex = 119;
		this._lblDate.Text = "Entry Date";
		this._lblDateSet.BackColor = System.Drawing.Color.Black;
		this._lblDateSet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblDateSet.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDateSet.ForeColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._lblDateSet.Location = new System.Drawing.Point(12, 60);
		this._lblDateSet.Name = "lblDateSet";
		this._lblDateSet.Size = new System.Drawing.Size(130, 23);
		this._lblDateSet.TabIndex = 87;
		this._lblDateSet.Text = "September 20, 2017";
		this._lblDateSet.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblUpdateDate.AutoSize = true;
		this._lblUpdateDate.Font = new System.Drawing.Font("Calibri Light", 8.25f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._lblUpdateDate.ForeColor = System.Drawing.Color.Gray;
		this._lblUpdateDate.Location = new System.Drawing.Point(387, 69);
		this._lblUpdateDate.Name = "lblUpdateDate";
		this._lblUpdateDate.Size = new System.Drawing.Size(0, 13);
		this._lblUpdateDate.TabIndex = 120;
		this._picLock.BackgroundImage = Payroll_App.My.Resources.Resources.Lock;
		this._picLock.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picLock.Location = new System.Drawing.Point(148, 47);
		this._picLock.Name = "picLock";
		this._picLock.Size = new System.Drawing.Size(36, 36);
		this._picLock.TabIndex = 121;
		this._picLock.TabStop = false;
		this._picLock.Visible = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(610, 400);
		base.Controls.Add(this._picLock);
		base.Controls.Add(this._lblUpdateDate);
		base.Controls.Add(this._lblDateSet);
		base.Controls.Add(this._pnlData);
		base.Margin = new System.Windows.Forms.Padding(4);
		base.Name = "frmTSCompanyLoan";
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnF5, 0);
		base.Controls.SetChildIndex(this.btnF2, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this.btnUpdate, 0);
		base.Controls.SetChildIndex(this.btnAdd, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this.btnVoid, 0);
		base.Controls.SetChildIndex(this.btnArrowUp, 0);
		base.Controls.SetChildIndex(this.btnArrowDown, 0);
		base.Controls.SetChildIndex(this._lblDateSet, 0);
		base.Controls.SetChildIndex(this._lblUpdateDate, 0);
		base.Controls.SetChildIndex(this._picLock, 0);
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		this._grpScheduleAmortization.ResumeLayout(false);
		this._grpScheduleAmortization.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._nudSecondDay).EndInit();
		((System.ComponentModel.ISupportInitialize)this._nudFirstDay).EndInit();
		((System.ComponentModel.ISupportInitialize)this._picLock).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public override void AdditionalAdd()
	{
		lblPaymentInfo.Visible = false;
	}

	public override void AdditionalEdit()
	{
		lblPaymentInfo.Visible = true;
	}

	private void ClearInfo()
	{
		picLock.Visible = false;
		lblFormNumber.Text = "NEW";
		lblDateData.Text = "";
		lblUpdateDate.Text = "";
		lblClearLoan.Visible = false;
		lblDateSet.Visible = true;
		ComboBox o = cmbEmployee;
		modFunctions.FillEmployedCombo("Employee", ref o, datMonthStartSet, datMonthEndSet, "", "O");
		cmbEmployee = o;
		if (cmbEmployee.Items.Count > 0)
		{
			cmbEmployee.SelectedIndex = 0;
		}
		else
		{
			lblEmployeeCode.Text = "";
		}
		dtpDateGranted.Value = DateAndTime.Now;
		txtRemark.Clear();
		dtpStartDeduction.Value = DateAndTime.Now;
		txtAmortization.Clear();
		txtAmountLoan.Clear();
		txtPriorDeduction.Clear();
		lblStatus.Text = "Status";
		lblStatusData.Text = "";
		lblStatusData.BackColor = Color.White;
		cmbTypeSchedule.SelectedIndex = 0;
		cmbWeek.SelectedIndex = 0;
	}

	public override void PressF5()
	{
		ClearInfo();
		ModeAdd();
		cmbEmployee.Focus();
	}

	public override void ProcessAdd()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		blnPass = true;
		ValidateData();
		if (!blnPass || modMessages.AddMessage() != 1)
		{
			return;
		}
		Enabled = false;
		myConnection.Open();
		sqlCommand.Connection = myConnection;
		SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
		sqlCommand.CommandText = "INSERT INTO Company_Loan (entry_date, employee_code, date_granted, remark, start_deduction, amount_loan, prior_deduction, amortization, amount_paid, type_schedule, first_day, second_day, day_week, value_amount, status, approved_by, encoded_by) VALUES (@entry_date, @employee_code, @date_granted, @remark, @start_deduction, @amount_loan, @prior_deduction, @amortization, @amount_paid, @type_schedule, @first_day, @second_day, @day_week, @value_amount, @status, @approved_by, @encoded_by); SELECT SCOPE_IDENTITY()";
		sqlCommand.Parameters.AddWithValue("@entry_date", Strings.Format(DateAndTime.Now, "MM/dd/yyyy"));
		lblDateData.Text = Strings.Format(DateAndTime.Now, "MM/dd/yyyy");
		sqlCommand.Parameters.AddWithValue("@employee_code", RuntimeHelpers.GetObjectValue(cmbEmployee.SelectedValue));
		sqlCommand.Parameters.AddWithValue("@date_granted", Strings.Format(dtpDateGranted.Value, "MM/dd/yyyy"));
		sqlCommand.Parameters.AddWithValue("@remark", txtRemark.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@start_deduction", Strings.Format(dtpStartDeduction.Value, "MM/dd/yyyy"));
		sqlCommand.Parameters.AddWithValue("@amount_loan", txtAmountLoan.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@prior_deduction", txtPriorDeduction.Text.Trim());
		if (txtAmortization.Text.Trim().Length == 0)
		{
			sqlCommand.Parameters.AddWithValue("@amortization", 0);
		}
		else
		{
			sqlCommand.Parameters.AddWithValue("@amortization", txtAmortization.Text.Trim());
		}
		if (txtPriorDeduction.Text.Trim().Length == 0)
		{
			sqlCommand.Parameters.AddWithValue("@amount_paid", 0);
		}
		else
		{
			sqlCommand.Parameters.AddWithValue("@amount_paid", txtPriorDeduction.Text.Trim());
		}
		sqlCommand.Parameters.AddWithValue("@status", 0);
		switch (cmbTypeSchedule.Text)
		{
		case "Monthly":
			sqlCommand.Parameters.AddWithValue("@type_schedule", "M");
			sqlCommand.Parameters.AddWithValue("@first_day", nudFirstDay.Value);
			sqlCommand.Parameters.AddWithValue("@second_day", 0);
			sqlCommand.Parameters.AddWithValue("@day_week", 0);
			sqlCommand.Parameters.AddWithValue("@value_amount", "W");
			break;
		case "Semi-Monthly":
		{
			sqlCommand.Parameters.AddWithValue("@type_schedule", "S");
			sqlCommand.Parameters.AddWithValue("@first_day", nudFirstDay.Value);
			sqlCommand.Parameters.AddWithValue("@second_day", nudSecondDay.Value);
			sqlCommand.Parameters.AddWithValue("@day_week", 0);
			string left2 = cmbValueAmount.Text;
			if (Operators.CompareString(left2, "Whole", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left2, "Split", TextCompare: false) == 0)
				{
					sqlCommand.Parameters.AddWithValue("@value_amount", "S");
				}
			}
			else
			{
				sqlCommand.Parameters.AddWithValue("@value_amount", "W");
			}
			break;
		}
		case "Weekly":
		{
			sqlCommand.Parameters.AddWithValue("@type_schedule", "W");
			sqlCommand.Parameters.AddWithValue("@first_day", 0);
			sqlCommand.Parameters.AddWithValue("@second_day", 0);
			switch (cmbWeek.Text)
			{
			case "Monday":
				sqlCommand.Parameters.AddWithValue("@day_week", 1);
				break;
			case "Tuesday":
				sqlCommand.Parameters.AddWithValue("@day_week", 2);
				break;
			case "Wednesday":
				sqlCommand.Parameters.AddWithValue("@day_week", 3);
				break;
			case "Thursday":
				sqlCommand.Parameters.AddWithValue("@day_week", 4);
				break;
			case "Friday":
				sqlCommand.Parameters.AddWithValue("@day_week", 5);
				break;
			case "Saturday":
				sqlCommand.Parameters.AddWithValue("@day_week", 6);
				break;
			case "Sunday":
				sqlCommand.Parameters.AddWithValue("@day_week", 7);
				break;
			}
			string left = cmbValueAmount.Text;
			if (Operators.CompareString(left, "Whole", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left, "Split", TextCompare: false) == 0)
				{
					sqlCommand.Parameters.AddWithValue("@value_amount", "S");
				}
			}
			else
			{
				sqlCommand.Parameters.AddWithValue("@value_amount", "W");
			}
			break;
		}
		}
		sqlCommand.Parameters.AddWithValue("@approved_by", 0);
		sqlCommand.Parameters.AddWithValue("@encoded_by", Conversions.ToInteger(modVariable.strShareCurrentEmployee));
		lblFormNumber.Text = Conversions.ToString(sqlCommand.ExecuteScalar());
		modFunctions.AddProcess(strAccessForm, 1, Conversions.ToDecimal(lblFormNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
		mySQLTransaction.Commit();
		myConnection.Close();
		Enabled = true;
		modMessages.DoneAddInfo();
		ModeEnable();
		ModeEdit();
		cmbEmployee.Focus();
	}

	public override void ProcessVoid()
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
			sqlCommand.CommandText = "DELETE FROM Company_Loan WHERE form_no = @form_no";
			sqlCommand.Parameters.AddWithValue("@form_no", lblFormNumber.Text.Trim());
			sqlCommand.ExecuteNonQuery();
			modFunctions.AddProcess(strAccessForm, 2, Conversions.ToDecimal(lblFormNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneDeleteInfo();
			ClearInfo();
			ModeAdd();
			cmbEmployee.Focus();
		}
	}

	public override void ProcessUpdate()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = myConnection;
		blnPass = true;
		ValidateData();
		if (!blnPass || modMessages.UpdateMessage() != 1)
		{
			return;
		}
		Enabled = false;
		myConnection.Open();
		SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
		sqlCommand.CommandText = "UPDATE Company_Loan SET employee_code = @employee_code, date_granted = @date_granted, remark = @remark, start_deduction = @start_deduction, amount_loan = @amount_loan, prior_deduction = @prior_deduction, amortization = @amortization, type_schedule = @type_schedule, first_day = @first_day, second_day = @second_day, day_week = @day_week, value_amount = @value_amount, updated_date = @updated_date, encoded_by = @encoded_by WHERE form_no = @form_no";
		sqlCommand.Parameters.AddWithValue("@updated_date", DateAndTime.Now);
		lblUpdateDate.Text = "UD " + Strings.Format(DateAndTime.Now, "MM/dd/yyyy hh:mm:ss");
		sqlCommand.Parameters.AddWithValue("@form_no", lblFormNumber.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@employee_code", RuntimeHelpers.GetObjectValue(cmbEmployee.SelectedValue));
		sqlCommand.Parameters.AddWithValue("@date_granted", Strings.Format(dtpDateGranted.Value, "MM/dd/yyyy"));
		sqlCommand.Parameters.AddWithValue("@remark", txtRemark.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@start_deduction", Strings.Format(dtpStartDeduction.Value, "MM/dd/yyyy"));
		sqlCommand.Parameters.AddWithValue("@amount_loan", txtAmountLoan.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@prior_deduction", txtPriorDeduction.Text.Trim());
		if (txtAmortization.Text.Trim().Length == 0)
		{
			sqlCommand.Parameters.AddWithValue("@amortization", 0);
		}
		else
		{
			sqlCommand.Parameters.AddWithValue("@amortization", txtAmortization.Text.Trim());
		}
		switch (cmbTypeSchedule.Text)
		{
		case "Monthly":
			sqlCommand.Parameters.AddWithValue("@type_schedule", "M");
			sqlCommand.Parameters.AddWithValue("@first_day", nudFirstDay.Value);
			sqlCommand.Parameters.AddWithValue("@second_day", 0);
			sqlCommand.Parameters.AddWithValue("@day_week", 0);
			sqlCommand.Parameters.AddWithValue("@value_amount", "W");
			break;
		case "Semi-Monthly":
		{
			sqlCommand.Parameters.AddWithValue("@type_schedule", "S");
			sqlCommand.Parameters.AddWithValue("@first_day", nudFirstDay.Value);
			sqlCommand.Parameters.AddWithValue("@second_day", nudSecondDay.Value);
			sqlCommand.Parameters.AddWithValue("@day_week", 0);
			string left2 = cmbValueAmount.Text;
			if (Operators.CompareString(left2, "Whole", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left2, "Split", TextCompare: false) == 0)
				{
					sqlCommand.Parameters.AddWithValue("@value_amount", "S");
				}
			}
			else
			{
				sqlCommand.Parameters.AddWithValue("@value_amount", "W");
			}
			break;
		}
		case "Weekly":
		{
			sqlCommand.Parameters.AddWithValue("@type_schedule", "W");
			sqlCommand.Parameters.AddWithValue("@first_day", 0);
			sqlCommand.Parameters.AddWithValue("@second_day", 0);
			switch (cmbWeek.Text)
			{
			case "Monday":
				sqlCommand.Parameters.AddWithValue("@day_week", 1);
				break;
			case "Tuesday":
				sqlCommand.Parameters.AddWithValue("@day_week", 2);
				break;
			case "Wednesday":
				sqlCommand.Parameters.AddWithValue("@day_week", 3);
				break;
			case "Thursday":
				sqlCommand.Parameters.AddWithValue("@day_week", 4);
				break;
			case "Friday":
				sqlCommand.Parameters.AddWithValue("@day_week", 5);
				break;
			case "Saturday":
				sqlCommand.Parameters.AddWithValue("@day_week", 6);
				break;
			case "Sunday":
				sqlCommand.Parameters.AddWithValue("@day_week", 7);
				break;
			}
			string left = cmbValueAmount.Text;
			if (Operators.CompareString(left, "Whole", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left, "Split", TextCompare: false) == 0)
				{
					sqlCommand.Parameters.AddWithValue("@value_amount", "S");
				}
			}
			else
			{
				sqlCommand.Parameters.AddWithValue("@value_amount", "W");
			}
			break;
		}
		}
		if (txtPriorDeduction.Text.Trim().Length == 0)
		{
			sqlCommand.Parameters.AddWithValue("@amount_paid", 0);
		}
		else
		{
			sqlCommand.Parameters.AddWithValue("@amount_paid", txtPriorDeduction.Text.Trim());
		}
		sqlCommand.Parameters.AddWithValue("@encoded_by", Conversions.ToInteger(modVariable.strShareCurrentEmployee));
		sqlCommand.ExecuteNonQuery();
		modFunctions.AddProcess(strAccessForm, 3, Conversions.ToDecimal(lblFormNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
		mySQLTransaction.Commit();
		myConnection.Close();
		Enabled = true;
		modMessages.DoneUpdateInfo();
		cmbEmployee.Focus();
	}

	private void ValidateData()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		txtRemark.Text = Strings.Replace(txtRemark.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtAmountLoan.Text = Strings.Replace(txtAmountLoan.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtPriorDeduction.Text = Strings.Replace(txtPriorDeduction.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtAmortization.Text = Strings.Replace(txtAmortization.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		if (cmbEmployee.Items.Count == 0)
		{
			modMessages.BlankError("EMPLOYEE");
			blnPass = false;
			cmbEmployee.Focus();
		}
		string strFieldName = lblDateGranted.Text;
		ref bool reference = ref blnPass;
		DateTimePicker o = dtpDateGranted;
		modValidation.NotDateLater(strFieldName, ref reference, ref o);
		dtpDateGranted = o;
		string strFieldName2 = lblRemark.Text;
		ref bool reference2 = ref blnPass;
		TextBox o2 = txtRemark;
		modValidation.NotBlank(strFieldName2, ref reference2, ref o2);
		txtRemark = (ccTextBox)o2;
		string strFieldName3 = lblDateGranted.Text;
		string strFieldName4 = lblStartDeduction.Text;
		ref bool reference3 = ref blnPass;
		o = dtpDateGranted;
		DateTimePicker j = dtpStartDeduction;
		modValidation.NotDateLater2(strFieldName3, strFieldName4, ref reference3, ref o, ref j);
		dtpStartDeduction = j;
		dtpDateGranted = o;
		string strFieldName5 = lblAmountLoan.Text;
		ref bool reference4 = ref blnPass;
		o2 = txtAmountLoan;
		modValidation.NotNumber(strFieldName5, ref reference4, ref o2, blnRequired: true);
		txtAmountLoan = (ccTextBox)o2;
		string strFieldName6 = lblPriorDeduction.Text;
		ref bool reference5 = ref blnPass;
		o2 = txtPriorDeduction;
		modValidation.NotNumberZeroOK(strFieldName6, ref reference5, ref o2, blnRequired: true, blnFraction: true);
		txtPriorDeduction = (ccTextBox)o2;
		string strFieldName7 = lblAmortization.Text;
		ref bool reference6 = ref blnPass;
		o2 = txtAmortization;
		modValidation.NotNumber(strFieldName7, ref reference6, ref o2, blnRequired: true);
		txtAmortization = (ccTextBox)o2;
		if (Operators.CompareString(cmbTypeSchedule.Text, "Semi-Monthly", TextCompare: false) == 0 && decimal.Compare(nudFirstDay.Value, nudSecondDay.Value) == 0)
		{
			blnPass = false;
			modMessages.SameValueError("First Day & Second Day");
			nudFirstDay.Focus();
		}
		if (blnPass)
		{
			if (decimal.Compare(Conversions.ToDecimal(txtPriorDeduction.Text), Conversions.ToDecimal(txtAmountLoan.Text)) > 0)
			{
				modMessages.GreaterError("AMOUNT LOAN", "PRIOR DEDUCTION");
				blnPass = false;
				txtAmountLoan.Focus();
			}
			if (decimal.Compare(Conversions.ToDecimal(txtAmortization.Text), Conversions.ToDecimal(txtAmountLoan.Text)) > 0)
			{
				modMessages.GreaterError("AMOUNT LOAN", "AMORTIZATION");
				blnPass = false;
				txtAmountLoan.Focus();
			}
		}
		if (blnPass & (cmbEmployee.Items.Count > 0))
		{
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT employee_code FROM Employee_Employment WHERE status = 'O' AND employee_code = ", cmbEmployee.SelectedValue), " AND '"), Strings.Format(dtpDateGranted.Value, "MM/dd/yyyy")), "' >= [start_date] AND '"), Strings.Format(dtpDateGranted.Value, "MM/dd/yyyy")), "' <= end_date"));
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (!sqlDataReader.Read())
			{
				modMessages.EmployedNotError(cmbEmployee.Text.Trim(), "DATE GRANTED [" + Strings.Format(dtpDateGranted.Value, "MM/dd/yyyy") + "]");
				dtpDateGranted.Focus();
				blnPass = false;
			}
			sqlDataReader.Close();
			sqlConnection.Close();
		}
		if (modFunctions.DeterminePost(dtpDateGranted.Value))
		{
			modMessages.PostError(dtpDateGranted.Value);
			blnPass = false;
		}
	}

	private void cmbEmployee_SelectedValueChanged(object sender, EventArgs e)
	{
		lblEmployeeCode.Text = Conversions.ToString(cmbEmployee.SelectedValue);
	}

	private void cmbTypeSchedule_SelectedIndexChanged(object sender, EventArgs e)
	{
		switch (cmbTypeSchedule.Text)
		{
		case "Monthly":
			lblFirstDay.Visible = true;
			lblSecondDay.Visible = true;
			nudFirstDay.Visible = true;
			nudSecondDay.Visible = true;
			lblFirstDay.ForeColor = Color.Black;
			lblSecondDay.ForeColor = Color.Gray;
			lblDayofWeek.Visible = false;
			nudFirstDay.Enabled = true;
			nudSecondDay.Enabled = false;
			cmbWeek.Visible = false;
			cmbValueAmount.Text = "Whole";
			cmbValueAmount.Enabled = false;
			break;
		case "Semi-Monthly":
			lblFirstDay.Visible = true;
			lblSecondDay.Visible = true;
			nudFirstDay.Visible = true;
			nudSecondDay.Visible = true;
			lblFirstDay.ForeColor = Color.Black;
			lblSecondDay.ForeColor = Color.Black;
			lblDayofWeek.Visible = false;
			nudFirstDay.Enabled = true;
			nudSecondDay.Enabled = true;
			cmbWeek.Visible = false;
			cmbValueAmount.Text = "Whole";
			cmbValueAmount.Enabled = false;
			break;
		case "Weekly":
			lblFirstDay.Visible = false;
			lblSecondDay.Visible = false;
			lblDayofWeek.Visible = true;
			nudFirstDay.Visible = false;
			nudSecondDay.Visible = false;
			cmbWeek.Visible = true;
			cmbValueAmount.Text = "Whole";
			cmbValueAmount.Enabled = false;
			break;
		}
	}

	private void frmTSCompanyLoan_Activated(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		SqlConnection sqlConnection2 = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand2 = new SqlCommand();
		string text = "";
		string text2 = Conversions.ToString(0);
		if (Operators.CompareString(modVariable.strShareSearchCodeNumber, "", TextCompare: false) != 0)
		{
			ModeEdit();
			ModeEnable();
			text = " UNION SELECT code, RTRIM(RTRIM(last_name) + ', ' + RTRIM(first_name) + ' ' + RTRIM(middle_name) + ' ' + RTRIM(suffix)) AS name FROM Employee INNER JOIN Company_Loan ON Employee.code = Company_Loan.employee_code WHERE form_no = " + modVariable.strShareSearchCodeNumber;
			ComboBox o = cmbEmployee;
			modFunctions.FillEmployedCombo("Employee", ref o, Conversions.ToDate("01/01/0001"), Conversions.ToDate("01/01/0001"), text, "O");
			cmbEmployee = o;
			lblDateSet.Visible = false;
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlCommand2.Connection = sqlConnection2;
			sqlCommand.CommandText = "SELECT * FROM Company_Loan WHERE form_no = " + modVariable.strShareSearchCodeNumber;
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				lblFormNumber.Text = Conversions.ToString(sqlDataReader.GetValue(0));
				lblDateData.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(1)), "MM/dd/yyyy");
				cmbEmployee.SelectedValue = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(2));
				dtpDateGranted.Value = Conversions.ToDate(sqlDataReader.GetValue(3));
				txtRemark.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4)));
				dtpStartDeduction.Value = Conversions.ToDate(sqlDataReader.GetValue(5));
				txtAmountLoan.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(6)), "#,##0.00");
				txtPriorDeduction.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(7)), "#,##0.00");
				txtAmortization.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(8)), "#,##0.00");
				object value = sqlDataReader.GetValue(10);
				if (Operators.ConditionalCompareObjectEqual(value, "M", TextCompare: false))
				{
					cmbTypeSchedule.Text = "Monthly";
					nudFirstDay.Value = Conversions.ToDecimal(sqlDataReader.GetValue(11));
				}
				else if (Operators.ConditionalCompareObjectEqual(value, "S", TextCompare: false))
				{
					cmbTypeSchedule.Text = "Semi-Monthly";
					nudFirstDay.Value = Conversions.ToDecimal(sqlDataReader.GetValue(11));
					nudSecondDay.Value = Conversions.ToDecimal(sqlDataReader.GetValue(12));
				}
				else if (Operators.ConditionalCompareObjectEqual(value, "W", TextCompare: false))
				{
					cmbTypeSchedule.Text = "Weekly";
					object value2 = sqlDataReader.GetValue(13);
					if (Operators.ConditionalCompareObjectEqual(value2, 1, TextCompare: false))
					{
						cmbWeek.Text = "Monday";
					}
					else if (Operators.ConditionalCompareObjectEqual(value2, 2, TextCompare: false))
					{
						cmbWeek.Text = "Tuesday";
					}
					else if (Operators.ConditionalCompareObjectEqual(value2, 3, TextCompare: false))
					{
						cmbWeek.Text = "Wednesday";
					}
					else if (Operators.ConditionalCompareObjectEqual(value2, 4, TextCompare: false))
					{
						cmbWeek.Text = "Thursday";
					}
					else if (Operators.ConditionalCompareObjectEqual(value2, 5, TextCompare: false))
					{
						cmbWeek.Text = "Friday";
					}
					else if (Operators.ConditionalCompareObjectEqual(value2, 6, TextCompare: false))
					{
						cmbWeek.Text = "Saturday";
					}
					else if (Operators.ConditionalCompareObjectEqual(value2, 7, TextCompare: false))
					{
						cmbWeek.Text = "Sunday";
					}
				}
				object value3 = sqlDataReader.GetValue(14);
				if (Operators.ConditionalCompareObjectEqual(value3, "W", TextCompare: false))
				{
					cmbValueAmount.Text = "Whole";
				}
				else if (Operators.ConditionalCompareObjectEqual(value3, "S", TextCompare: false))
				{
					cmbValueAmount.Text = "Split";
				}
				intGlobeStatus = Conversions.ToInteger(sqlDataReader.GetValue(15));
				if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(sqlDataReader.GetValue(15), 1, TextCompare: false), Operators.CompareObjectEqual(sqlDataReader.GetValue(15), -1, TextCompare: false))))
				{
					sqlConnection2.Open();
					sqlCommand2.CommandText = Conversions.ToString(Operators.ConcatenateObject("SELECT alias FROM [User] WHERE code = ", sqlDataReader.GetValue(16)));
					SqlDataReader sqlDataReader2 = sqlCommand2.ExecuteReader();
					if (sqlDataReader2.Read())
					{
						text2 = Strings.Trim(Conversions.ToString(sqlDataReader2.GetValue(0)));
					}
					sqlDataReader2.Close();
					sqlConnection2.Close();
				}
				switch (intGlobeStatus)
				{
				case 0:
					lblStatus.Text = "Status";
					lblStatusData.Text = "Pending";
					lblStatusData.BackColor = Color.White;
					lblStatusData.ForeColor = Color.Black;
					lblClearLoan.Visible = false;
					break;
				case 1:
					lblStatus.Text = "Approved";
					lblStatusData.Text = text2;
					lblStatusData.BackColor = Color.Green;
					lblStatusData.ForeColor = Color.White;
					if (Operators.ConditionalCompareObjectNotEqual(sqlDataReader.GetValue(6), sqlDataReader.GetValue(9), TextCompare: false))
					{
						if ((Operators.CompareString(modCipher.FindAccess(modVariable.strShareCurrentPosition, "Transaction - Company Clear Loan", "ADD"), "Y", TextCompare: false) == 0) | (Operators.CompareString(modCipher.FindAccess(modVariable.strShareCurrentPosition, "Transaction - SSS Clear Loan", "UPDATE"), "Y", TextCompare: false) == 0) | (Operators.CompareString(modCipher.FindAccess(modVariable.strShareCurrentPosition, "Transaction - SSS Clear Loan", "DELETE"), "Y", TextCompare: false) == 0))
						{
							lblClearLoan.Visible = true;
						}
						else
						{
							lblClearLoan.Visible = false;
						}
					}
					else
					{
						lblClearLoan.Visible = false;
					}
					break;
				case -1:
					lblStatus.Text = "Rejected";
					lblStatusData.Text = text2;
					lblStatusData.BackColor = Color.Maroon;
					lblStatusData.ForeColor = Color.White;
					lblClearLoan.Visible = false;
					break;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(18))))
				{
					lblUpdateDate.Text = "";
				}
				else
				{
					lblUpdateDate.Text = "UD " + Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(18)), "MM/dd/yyyy hh:mm:ss");
				}
			}
			sqlDataReader.Close();
			string[] array = new string[1] { "Payroll_Loan" };
			int num = 0;
			do
			{
				if (btnVoid.Enabled)
				{
					sqlCommand.CommandText = "SELECT form_no FROM " + array[num] + " WHERE loan_type = 'C' AND form_no = " + modVariable.strShareSearchCodeNumber;
					sqlDataReader = sqlCommand.ExecuteReader();
					if (sqlDataReader.Read())
					{
						btnUpdate.Enabled = false;
						btnVoid.Enabled = false;
						sqlDataReader.Close();
						break;
					}
					sqlDataReader.Close();
				}
				num = checked(num + 1);
			}
			while (num <= 0);
			if ((intGlobeStatus == 1) | (intGlobeStatus == -1) | (intGlobeStatus == 3))
			{
				btnUpdate.Enabled = false;
				btnVoid.Enabled = false;
			}
			sqlConnection.Close();
			if (modFunctions.DeterminePost(dtpDateGranted.Value))
			{
				picLock.Visible = true;
				btnUpdate.Enabled = false;
				btnVoid.Enabled = false;
			}
			else
			{
				picLock.Visible = false;
			}
			modVariable.strShareSearchCodeNumber = "";
			cmbEmployee.Focus();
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
				ProcessVoid();
			}
			modVariable.strShareFormAccess = "";
		}
	}

	private void frmTSCompanyLoan_Load(object sender, EventArgs e)
	{
		txtRemark.lblAssign = lblRemark;
		txtAmountLoan.lblAssign = lblAmountLoan;
		txtAmortization.lblAssign = lblAmortization;
		lblDateSet.Text = Strings.Format(datMonthStartSet, "MMMM, yyyy");
		ComboBox o = cmbEmployee;
		modFunctions.FillEmployedCombo("Employee", ref o, datMonthStartSet, datMonthEndSet, "", "O");
		cmbEmployee = o;
		dtpDateGranted.Value = DateAndTime.Now;
		dtpStartDeduction.Value = DateAndTime.Now;
		cmbTypeSchedule.SelectedIndex = 0;
		cmbWeek.SelectedIndex = 0;
	}

	private void lblPaymentInfo_Click(object sender, EventArgs e)
	{
		frmTSPaymentInfo frmTSPaymentInfo2 = new frmTSPaymentInfo();
		AddOwnedForm(frmTSPaymentInfo2);
		frmTSPaymentInfo2.strFormType = "C";
		frmTSPaymentInfo2.dblFormNo = Conversions.ToDecimal(lblFormNumber.Text);
		frmTSPaymentInfo2.ShowDialog();
	}

	private void lblCloseLoan_Click(object sender, EventArgs e)
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		blnPass = true;
		if (Operators.CompareString(modCipher.FindAccess(modVariable.strShareCurrentPosition, "Transaction - Close Loan", "ADD"), "Y", TextCompare: false) == 0)
		{
			blnPass = true;
		}
		else
		{
			blnPass = false;
		}
		if (blnPass && modMessages.AddMessage() == 1)
		{
			Enabled = false;
			myConnection.Open();
			sqlCommand.Connection = myConnection;
			SqlTransaction mySQLTransaction = myConnection.BeginTransaction();
			sqlCommand.CommandText = "UPDATE Company_Loan SET updated_date = @updated_date, amount_paid = amount_loan, encoded_by = @encoded_by FROM Company_Loan WHERE form_no = @form_no";
			lblUpdateDate.Text = " UD - " + Strings.Format(DateAndTime.Now, "MM/dd/yyyy hh:mm:ss tt");
			sqlCommand.Parameters.AddWithValue("@updated_date", DateAndTime.Now);
			sqlCommand.Parameters.AddWithValue("@form_no", lblFormNumber.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@encoded_by", modVariable.strShareCurrentEmployee);
			sqlCommand.Transaction = mySQLTransaction;
			sqlCommand.ExecuteNonQuery();
			modFunctions.AddProcess("Transaction - Close Loan", 1, Conversions.ToDecimal(lblFormNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneUpdateInfo();
			ModeEnable();
			ModeEdit();
			btnVoid.Enabled = false;
			btnUpdate.Enabled = false;
		}
	}

	private void lblClearLoan_Click(object sender, EventArgs e)
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = myConnection;
		blnPass = true;
		if (blnPass && modMessages.ClearLoanMessage() == 1)
		{
			Enabled = false;
			myConnection.Open();
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.CommandText = "UPDATE Company_Loan SET status = 3, amount_paid = amount_loan, updated_date = @updated_date, encoded_by = @encoded_by WHERE form_no = @form_no";
			sqlCommand.Parameters.AddWithValue("@updated_date", DateAndTime.Now);
			lblUpdateDate.Text = "UD " + Strings.Format(DateAndTime.Now, "MM/dd/yyyy hh:mm:ss");
			sqlCommand.Parameters.AddWithValue("@form_no", lblFormNumber.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@encoded_by", Conversions.ToInteger(modVariable.strShareCurrentEmployee));
			sqlCommand.ExecuteNonQuery();
			modFunctions.AddProcess("Transaction - Company Clear Loan", 1, Conversions.ToDecimal(lblFormNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myConnection.Close();
			lblStatus.Text = "Cleared";
			myConnection.Open();
			sqlCommand.CommandText = "SELECT alias FROM [User] WHERE code = " + Conversions.ToString(Conversions.ToInteger(modVariable.strShareCurrentEmployee));
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				lblStatusData.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0)));
			}
			sqlDataReader.Close();
			myConnection.Close();
			lblStatusData.BackColor = Color.Orange;
			lblStatusData.ForeColor = Color.White;
			lblClearLoan.Visible = false;
			Enabled = true;
			modMessages.LoanClearInfo();
			cmbEmployee.Focus();
		}
	}
}
