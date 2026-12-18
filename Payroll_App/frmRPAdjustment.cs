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
public class frmRPAdjustment : frmOK
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("grpEmployee")]
	private GroupBox _grpEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("optDetail")]
	private RadioButton _optDetail;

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
	[AccessedThroughProperty("lblAdjustment")]
	private Label _lblAdjustment;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCodeData")]
	private Label _lblCodeData;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbAdjustment")]
	private ComboBox _cmbAdjustment;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[CompilerGenerated]
	[AccessedThroughProperty("optSummary")]
	private RadioButton _optSummary;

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
	[AccessedThroughProperty("dtpTo")]
	private DateTimePicker _dtpTo;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpFrom")]
	private DateTimePicker _dtpFrom;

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

	internal virtual RadioButton optDetail
	{
		[CompilerGenerated]
		get
		{
			return _optDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optDetail = value;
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

	internal virtual Label lblAdjustment
	{
		[CompilerGenerated]
		get
		{
			return _lblAdjustment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAdjustment = value;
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

	internal virtual ComboBox cmbAdjustment
	{
		[CompilerGenerated]
		get
		{
			return _cmbAdjustment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = cmbAdjustment_SelectedIndexChanged;
			ComboBox comboBox = _cmbAdjustment;
			if (comboBox != null)
			{
				comboBox.SelectedIndexChanged -= value2;
			}
			_cmbAdjustment = value;
			comboBox = _cmbAdjustment;
			if (comboBox != null)
			{
				comboBox.SelectedIndexChanged += value2;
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

	internal virtual RadioButton optSummary
	{
		[CompilerGenerated]
		get
		{
			return _optSummary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optSummary = value;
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

	public frmRPAdjustment()
	{
		Load += frmRPAdjustment_Load;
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
		this._pnlData = new System.Windows.Forms.Panel();
		this._grpEmploymentStatus = new System.Windows.Forms.GroupBox();
		this._optUnofficial = new System.Windows.Forms.RadioButton();
		this._optOfficial = new System.Windows.Forms.RadioButton();
		this._grpDateRange = new System.Windows.Forms.GroupBox();
		this._dtpTo = new System.Windows.Forms.DateTimePicker();
		this._dtpFrom = new System.Windows.Forms.DateTimePicker();
		this._lblFrom = new System.Windows.Forms.Label();
		this._lblTo = new System.Windows.Forms.Label();
		this._lblAdjustment = new System.Windows.Forms.Label();
		this._lblCodeData = new System.Windows.Forms.Label();
		this._cmbAdjustment = new System.Windows.Forms.ComboBox();
		this._lblCode = new System.Windows.Forms.Label();
		this._grpEmployee = new System.Windows.Forms.GroupBox();
		this._optDetail = new System.Windows.Forms.RadioButton();
		this._optSummary = new System.Windows.Forms.RadioButton();
		this._pnlData.SuspendLayout();
		this._grpEmploymentStatus.SuspendLayout();
		this._grpDateRange.SuspendLayout();
		this._grpEmployee.SuspendLayout();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(322, 257);
		this.btnOK.Margin = new System.Windows.Forms.Padding(4);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(378, 13);
		this.btnClose.Margin = new System.Windows.Forms.Padding(4);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(348, 13);
		this.btnMinimize.Margin = new System.Windows.Forms.Padding(4);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Margin = new System.Windows.Forms.Padding(4);
		this.btnTitle.Size = new System.Drawing.Size(328, 25);
		this.btnTitle.Text = " REPORT - ADJUSTMENT";
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._grpEmploymentStatus);
		this._pnlData.Controls.Add(this._grpDateRange);
		this._pnlData.Controls.Add(this._lblAdjustment);
		this._pnlData.Controls.Add(this._lblCodeData);
		this._pnlData.Controls.Add(this._cmbAdjustment);
		this._pnlData.Controls.Add(this._lblCode);
		this._pnlData.Controls.Add(this._grpEmployee);
		this._pnlData.Location = new System.Drawing.Point(12, 61);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(390, 189);
		this._pnlData.TabIndex = 0;
		this._grpEmploymentStatus.Controls.Add(this._optUnofficial);
		this._grpEmploymentStatus.Controls.Add(this._optOfficial);
		this._grpEmploymentStatus.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpEmploymentStatus.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpEmploymentStatus.Location = new System.Drawing.Point(15, 70);
		this._grpEmploymentStatus.Name = "grpEmploymentStatus";
		this._grpEmploymentStatus.Size = new System.Drawing.Size(177, 50);
		this._grpEmploymentStatus.TabIndex = 1;
		this._grpEmploymentStatus.TabStop = false;
		this._grpEmploymentStatus.Text = "Employment Status";
		this._optUnofficial.AutoSize = true;
		this._optUnofficial.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optUnofficial.ForeColor = System.Drawing.Color.Black;
		this._optUnofficial.Location = new System.Drawing.Point(85, 22);
		this._optUnofficial.Name = "optUnofficial";
		this._optUnofficial.Size = new System.Drawing.Size(75, 19);
		this._optUnofficial.TabIndex = 2;
		this._optUnofficial.Text = "Unofficial";
		this._optUnofficial.UseVisualStyleBackColor = true;
		this._optOfficial.AutoSize = true;
		this._optOfficial.Checked = true;
		this._optOfficial.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optOfficial.ForeColor = System.Drawing.Color.Black;
		this._optOfficial.Location = new System.Drawing.Point(17, 22);
		this._optOfficial.Name = "optOfficial";
		this._optOfficial.Size = new System.Drawing.Size(62, 19);
		this._optOfficial.TabIndex = 0;
		this._optOfficial.TabStop = true;
		this._optOfficial.Text = "Official";
		this._optOfficial.UseVisualStyleBackColor = true;
		this._grpDateRange.Controls.Add(this._dtpTo);
		this._grpDateRange.Controls.Add(this._dtpFrom);
		this._grpDateRange.Controls.Add(this._lblFrom);
		this._grpDateRange.Controls.Add(this._lblTo);
		this._grpDateRange.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpDateRange.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpDateRange.Location = new System.Drawing.Point(15, 5);
		this._grpDateRange.Name = "grpDateRange";
		this._grpDateRange.Size = new System.Drawing.Size(360, 59);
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
		this._dtpTo.Location = new System.Drawing.Point(224, 24);
		this._dtpTo.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
		this._dtpTo.Name = "dtpTo";
		this._dtpTo.Size = new System.Drawing.Size(95, 23);
		this._dtpTo.TabIndex = 1;
		this._dtpFrom.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpFrom.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpFrom.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpFrom.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpFrom.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpFrom.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpFrom.CustomFormat = "MM/dd/yyyy";
		this._dtpFrom.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpFrom.Location = new System.Drawing.Point(91, 24);
		this._dtpFrom.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
		this._dtpFrom.Name = "dtpFrom";
		this._dtpFrom.Size = new System.Drawing.Size(95, 23);
		this._dtpFrom.TabIndex = 0;
		this._lblFrom.AutoSize = true;
		this._lblFrom.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFrom.ForeColor = System.Drawing.Color.Black;
		this._lblFrom.Location = new System.Drawing.Point(43, 28);
		this._lblFrom.Name = "lblFrom";
		this._lblFrom.Size = new System.Drawing.Size(36, 15);
		this._lblFrom.TabIndex = 90;
		this._lblFrom.Text = "From";
		this._lblTo.AutoSize = true;
		this._lblTo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblTo.ForeColor = System.Drawing.Color.Black;
		this._lblTo.Location = new System.Drawing.Point(199, 28);
		this._lblTo.Name = "lblTo";
		this._lblTo.Size = new System.Drawing.Size(19, 15);
		this._lblTo.TabIndex = 88;
		this._lblTo.Text = "To";
		this._lblAdjustment.BackColor = System.Drawing.Color.Transparent;
		this._lblAdjustment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAdjustment.ForeColor = System.Drawing.Color.Black;
		this._lblAdjustment.Location = new System.Drawing.Point(80, 125);
		this._lblAdjustment.Name = "lblAdjustment";
		this._lblAdjustment.Size = new System.Drawing.Size(295, 21);
		this._lblAdjustment.TabIndex = 404;
		this._lblAdjustment.Text = "Adjustment";
		this._lblAdjustment.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblCodeData.BackColor = System.Drawing.Color.White;
		this._lblCodeData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblCodeData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCodeData.ForeColor = System.Drawing.Color.Black;
		this._lblCodeData.Location = new System.Drawing.Point(15, 149);
		this._lblCodeData.Name = "lblCodeData";
		this._lblCodeData.Size = new System.Drawing.Size(59, 23);
		this._lblCodeData.TabIndex = 405;
		this._lblCodeData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._cmbAdjustment.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbAdjustment.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbAdjustment.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbAdjustment.DisplayMember = "name";
		this._cmbAdjustment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbAdjustment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbAdjustment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbAdjustment.ForeColor = System.Drawing.Color.Black;
		this._cmbAdjustment.Location = new System.Drawing.Point(80, 149);
		this._cmbAdjustment.Name = "cmbAdjustment";
		this._cmbAdjustment.Size = new System.Drawing.Size(295, 23);
		this._cmbAdjustment.TabIndex = 3;
		this._cmbAdjustment.ValueMember = "code";
		this._lblCode.BackColor = System.Drawing.Color.Transparent;
		this._lblCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCode.ForeColor = System.Drawing.Color.Black;
		this._lblCode.Location = new System.Drawing.Point(15, 125);
		this._lblCode.Name = "lblCode";
		this._lblCode.Size = new System.Drawing.Size(59, 21);
		this._lblCode.TabIndex = 406;
		this._lblCode.Text = "Code";
		this._lblCode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._grpEmployee.Controls.Add(this._optDetail);
		this._grpEmployee.Controls.Add(this._optSummary);
		this._grpEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpEmployee.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpEmployee.Location = new System.Drawing.Point(198, 70);
		this._grpEmployee.Name = "grpEmployee";
		this._grpEmployee.Size = new System.Drawing.Size(177, 50);
		this._grpEmployee.TabIndex = 2;
		this._grpEmployee.TabStop = false;
		this._grpEmployee.Text = "Type";
		this._optDetail.AutoSize = true;
		this._optDetail.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optDetail.ForeColor = System.Drawing.Color.Black;
		this._optDetail.Location = new System.Drawing.Point(101, 22);
		this._optDetail.Name = "optDetail";
		this._optDetail.Size = new System.Drawing.Size(57, 19);
		this._optDetail.TabIndex = 2;
		this._optDetail.Text = "Detail";
		this._optDetail.UseVisualStyleBackColor = true;
		this._optSummary.AutoSize = true;
		this._optSummary.Checked = true;
		this._optSummary.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optSummary.ForeColor = System.Drawing.Color.Black;
		this._optSummary.Location = new System.Drawing.Point(18, 22);
		this._optSummary.Name = "optSummary";
		this._optSummary.Size = new System.Drawing.Size(77, 19);
		this._optSummary.TabIndex = 0;
		this._optSummary.TabStop = true;
		this._optSummary.Text = "Summary";
		this._optSummary.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(415, 290);
		base.Controls.Add(this._pnlData);
		base.Margin = new System.Windows.Forms.Padding(4);
		base.Name = "frmRPAdjustment";
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		this._pnlData.ResumeLayout(false);
		this._grpEmploymentStatus.ResumeLayout(false);
		this._grpEmploymentStatus.PerformLayout();
		this._grpDateRange.ResumeLayout(false);
		this._grpDateRange.PerformLayout();
		this._grpEmployee.ResumeLayout(false);
		this._grpEmployee.PerformLayout();
		base.ResumeLayout(false);
	}

	public override void ProcessOK()
	{
		frmRPViewerReport frmRPViewerReport2 = new frmRPViewerReport();
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string text = "";
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		text = (sqlCommand.CommandText = (optOfficial.Checked ? ((!optSummary.Checked) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT Payroll_Adjustment.ref_code, Payroll.employee_code, date_day, adjustment_code, Adjustment.name AS adjustment_name, remark, amount FROM Payroll_Adjustment INNER JOIN Payroll ON Payroll_Adjustment.ref_code = Payroll.ref_code INNER JOIN Adjustment ON Payroll_Adjustment.adjustment_code = Adjustment.code WHERE adjustment_code = '", cmbAdjustment.SelectedValue), "' AND date_day BETWEEN '"), Strings.Format(dtpFrom.Value, "MM/dd/yyyy")), "' AND '"), Strings.Format(dtpTo.Value, "MM/dd/yyyy")), "'")) : Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT Payroll_Adjustment.ref_code, Payroll.employee_code, '01/01/1900' AS date_day, adjustment_code, Adjustment.name AS adjustment_name, '' AS remark, SUM(amount) AS amount FROM Payroll_Adjustment INNER JOIN Payroll ON Payroll_Adjustment.ref_code = Payroll.ref_code INNER JOIN Adjustment ON Payroll_Adjustment.adjustment_code = Adjustment.code WHERE adjustment_code = '", cmbAdjustment.SelectedValue), "' AND date_day BETWEEN '"), Strings.Format(dtpFrom.Value, "MM/dd/yyyy")), "' AND '"), Strings.Format(dtpTo.Value, "MM/dd/yyyy")), "' GROUP BY Payroll_Adjustment.ref_code, Payroll.employee_code, adjustment_code, Adjustment.name"))) : ((!optSummary.Checked) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT Off_Payroll_Adjustment.ref_code, Off_Payroll.employee_code, date_day, adjustment_code, Adjustment.name AS adjustment_name, remark, amount FROM Off_Payroll_Adjustment INNER JOIN Off_Payroll ON Off_Payroll_Adjustment.ref_code = Off_Payroll.ref_code INNER JOIN Adjustment ON Off_Payroll_Adjustment.adjustment_code = Adjustment.code WHERE adjustment_code = '", cmbAdjustment.SelectedValue), "' AND date_day BETWEEN '"), Strings.Format(dtpFrom.Value, "MM/dd/yyyy")), "' AND '"), Strings.Format(dtpTo.Value, "MM/dd/yyyy")), "'")) : Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT Off_Payroll_Adjustment.ref_code, Off_Payroll.employee_code, '01/01/1900' AS date_day, adjustment_code, Adjustment.name AS adjustment_name, '' AS remark, SUM(amount) AS amount FROM Off_Payroll_Adjustment INNER JOIN Off_Payroll ON Off_Payroll_Adjustment.ref_code = Off_Payroll.ref_code INNER JOIN Adjustment ON Off_Payroll_Adjustment.adjustment_code = Adjustment.code WHERE adjustment_code = '", cmbAdjustment.SelectedValue), "' AND date_day BETWEEN '"), Strings.Format(dtpFrom.Value, "MM/dd/yyyy")), "' AND '"), Strings.Format(dtpTo.Value, "MM/dd/yyyy")), "' GROUP BY Off_Payroll_Adjustment.ref_code, Off_Payroll.employee_code, adjustment_code, Adjustment.name")))));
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
			frmRPViewerReport2.strReportForm = "frmRPAdjustment";
			frmRPViewerReport2.strFormType = "REPORT";
			frmRPViewerReport2.strReportArraySql[0] = text;
			frmRPViewerReport2.strReportArrayTable[0] = "Payroll_Adjustment";
			frmRPViewerReport2.strReportArraySql[1] = "SELECT code, last_name, first_name, middle_name, suffix FROM Employee";
			frmRPViewerReport2.strReportArrayTable[1] = "Employee";
			frmRPViewerReport2.dblReportArrayNumber = 1m;
			if (optSummary.Checked)
			{
				frmRPViewerReport2.strReportType = "SUMMARY";
				frmRPViewerReport2.strReportTitle = "Adjustment Summary Report";
			}
			else
			{
				frmRPViewerReport2.strReportType = "DETAIL";
				frmRPViewerReport2.strReportTitle = "Adjustment Detail Report";
			}
			if (optOfficial.Checked)
			{
				frmRPViewerReport2.strReportSubTitle = "(U) " + Strings.Format(dtpFrom.Value, "MMMM dd, yyyy") + " - " + Strings.Format(dtpTo.Value, "MMMM dd, yyyy");
			}
			else
			{
				frmRPViewerReport2.strReportSubTitle = "(O) " + Strings.Format(dtpFrom.Value, "MMMM dd, yyyy") + " - " + Strings.Format(dtpTo.Value, "MMMM dd, yyyy");
			}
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

	private void cmbAdjustment_SelectedIndexChanged(object sender, EventArgs e)
	{
		lblCodeData.Text = Conversions.ToString(cmbAdjustment.SelectedValue);
	}

	private void frmRPAdjustment_Load(object sender, EventArgs e)
	{
		ComboBox o = cmbAdjustment;
		modFunctions.FillGlobalCombo("Adjustment", ref o, "", "", "");
		cmbAdjustment = o;
	}
}
