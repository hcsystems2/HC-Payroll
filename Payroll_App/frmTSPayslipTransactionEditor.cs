using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Payroll_App;

[DesignerGenerated]
public class frmTSPayslipTransactionEditor : frmDialogOK
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblReferenceNo")]
	private Label _lblReferenceNo;

	[CompilerGenerated]
	[AccessedThroughProperty("txtReferenceNo")]
	private ccTextBox _txtReferenceNo;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpDate")]
	private DateTimePicker _dtpDate;

	[CompilerGenerated]
	[AccessedThroughProperty("txtMOP")]
	private ccTextBox _txtMOP;

	[CompilerGenerated]
	[AccessedThroughProperty("lblModeofPayment")]
	private Label _lblModeofPayment;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDate")]
	private Label _lblDate;

	public string strBank;

	public string strReferenceNo;

	public DateTime datDate;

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

	internal virtual Label lblReferenceNo
	{
		[CompilerGenerated]
		get
		{
			return _lblReferenceNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblReferenceNo = value;
		}
	}

	internal virtual ccTextBox txtReferenceNo
	{
		[CompilerGenerated]
		get
		{
			return _txtReferenceNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtReferenceNo = value;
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

	internal virtual ccTextBox txtMOP
	{
		[CompilerGenerated]
		get
		{
			return _txtMOP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtMOP = value;
		}
	}

	internal virtual Label lblModeofPayment
	{
		[CompilerGenerated]
		get
		{
			return _lblModeofPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblModeofPayment = value;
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

	public frmTSPayslipTransactionEditor()
	{
		Load += frmTSPayslipTransactionEditor_Load;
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
		this._lblReferenceNo = new System.Windows.Forms.Label();
		this._txtReferenceNo = new Payroll_App.ccTextBox();
		this._dtpDate = new System.Windows.Forms.DateTimePicker();
		this._txtMOP = new Payroll_App.ccTextBox();
		this._lblModeofPayment = new System.Windows.Forms.Label();
		this._lblDate = new System.Windows.Forms.Label();
		this._pnlData.SuspendLayout();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(419, 137);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(475, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(445, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(427, 25);
		this.btnTitle.Text = " PAYSLIP REFERENCE EDITOR";
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._lblReferenceNo);
		this._pnlData.Controls.Add(this._txtReferenceNo);
		this._pnlData.Controls.Add(this._dtpDate);
		this._pnlData.Controls.Add(this._txtMOP);
		this._pnlData.Controls.Add(this._lblModeofPayment);
		this._pnlData.Controls.Add(this._lblDate);
		this._pnlData.Location = new System.Drawing.Point(12, 60);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(487, 71);
		this._pnlData.TabIndex = 0;
		this._lblReferenceNo.BackColor = System.Drawing.Color.Transparent;
		this._lblReferenceNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblReferenceNo.ForeColor = System.Drawing.Color.Black;
		this._lblReferenceNo.Location = new System.Drawing.Point(114, 11);
		this._lblReferenceNo.Name = "lblReferenceNo";
		this._lblReferenceNo.Size = new System.Drawing.Size(200, 16);
		this._lblReferenceNo.TabIndex = 146;
		this._lblReferenceNo.Text = "Reference No. / Transaction No.";
		this._lblReferenceNo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._txtReferenceNo.BackColor = System.Drawing.Color.White;
		this._txtReferenceNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtReferenceNo.ForeColor = System.Drawing.Color.Black;
		this._txtReferenceNo.Location = new System.Drawing.Point(114, 30);
		this._txtReferenceNo.MaxLength = 40;
		this._txtReferenceNo.Name = "txtReferenceNo";
		this._txtReferenceNo.Size = new System.Drawing.Size(200, 23);
		this._txtReferenceNo.TabIndex = 1;
		this._dtpDate.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDate.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpDate.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpDate.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpDate.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpDate.CustomFormat = "MM/dd/yyyy";
		this._dtpDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpDate.Location = new System.Drawing.Point(18, 30);
		this._dtpDate.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
		this._dtpDate.Name = "dtpDate";
		this._dtpDate.Size = new System.Drawing.Size(90, 23);
		this._dtpDate.TabIndex = 0;
		this._dtpDate.Value = new System.DateTime(2017, 10, 19, 0, 0, 0, 0);
		this._txtMOP.BackColor = System.Drawing.Color.White;
		this._txtMOP.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtMOP.ForeColor = System.Drawing.Color.Black;
		this._txtMOP.Location = new System.Drawing.Point(320, 30);
		this._txtMOP.MaxLength = 15;
		this._txtMOP.Name = "txtMOP";
		this._txtMOP.Size = new System.Drawing.Size(147, 23);
		this._txtMOP.TabIndex = 2;
		this._txtMOP.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblModeofPayment.BackColor = System.Drawing.Color.Transparent;
		this._lblModeofPayment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblModeofPayment.ForeColor = System.Drawing.Color.Black;
		this._lblModeofPayment.Location = new System.Drawing.Point(320, 11);
		this._lblModeofPayment.Name = "lblModeofPayment";
		this._lblModeofPayment.Size = new System.Drawing.Size(147, 16);
		this._lblModeofPayment.TabIndex = 145;
		this._lblModeofPayment.Text = "Mode of Payment";
		this._lblModeofPayment.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblDate.BackColor = System.Drawing.Color.Transparent;
		this._lblDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDate.Location = new System.Drawing.Point(18, 11);
		this._lblDate.Name = "lblDate";
		this._lblDate.Size = new System.Drawing.Size(90, 16);
		this._lblDate.TabIndex = 144;
		this._lblDate.Text = "Date";
		this._lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(519, 174);
		base.Controls.Add(this._pnlData);
		base.Name = "frmTSPayslipTransactionEditor";
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		base.ResumeLayout(false);
	}

	public override void ProcessOK()
	{
		blnPass = true;
		txtReferenceNo.Text = Strings.Replace(txtReferenceNo.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtMOP.Text = Strings.Replace(txtMOP.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		string strFieldName = lblReferenceNo.Text;
		ref bool reference = ref blnPass;
		TextBox o = txtReferenceNo;
		modValidation.NotBlank(strFieldName, ref reference, ref o);
		txtReferenceNo = (ccTextBox)o;
		string strFieldName2 = lblModeofPayment.Text;
		ref bool reference2 = ref blnPass;
		o = txtMOP;
		modValidation.NotBlank(strFieldName2, ref reference2, ref o);
		txtMOP = (ccTextBox)o;
		if (blnPass)
		{
			modVariable.blnSharePayslipEditor = true;
			modVariable.strSharePayslipReferenceNo = txtReferenceNo.Text;
			modVariable.strSharePayslipBank = txtMOP.Text;
			modVariable.datSharePayslipReferenceDate = dtpDate.Value;
			Close();
		}
		else
		{
			modVariable.strSharePayslipBank = "";
			modVariable.strSharePayslipReferenceNo = "";
		}
	}

	private void frmTSPayslipTransactionEditor_Load(object sender, EventArgs e)
	{
		txtReferenceNo.Text = Strings.RTrim(strReferenceNo);
		txtMOP.Text = Strings.RTrim(strBank);
		if (!((Operators.CompareString(strBank, "", TextCompare: false) == 0) & (Operators.CompareString(strReferenceNo, "", TextCompare: false) == 0)))
		{
			dtpDate.Value = datDate;
		}
	}
}
